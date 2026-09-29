using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    public static class DigitalSignatureWorkflow
    {
        public static string GetUnsignedPdfPath(string soTieuBan)
        {
            string directory = Path.Combine(System.Windows.Forms.Application.StartupPath, "temppdf");
            Directory.CreateDirectory(directory);
            return Path.Combine(directory, SafeFileName(soTieuBan) + ".pdf");
        }

        public static async Task<DigitalSignaturePublishResultDTO> SignAndPublishAsync(
            long idChiDinh, string soTieuBan, string loaiKetQua,
            string unsignedPdfPath, string maBacSiKetLuan,
            string signatureMarker)
        {
            DigitalSignatureConfigurationDTO configuration;
            HISDigitalSignatureContextDTO context;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                configuration = DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, local);
                context = DigitalSignatureBUS.GetHisContext(idChiDinh, soTieuBan, local);
                if (!NhanVienGPBBUS.CanUseDigitalSignature(UserDTO.LoginName, local))
                    throw new InvalidOperationException(
                        "Chỉ bác sĩ, bác sĩ trưởng khoa hoặc kỹ thuật viên GPB được cấp chữ ký số mới có thể ký.");
                ResultDoctorAccessDTO access = DigitalSignatureBUS.GetResultDoctorAccess(
                    soTieuBan, loaiKetQua, local);
                string currentDoctor = NhanVienGPBBUS.GetIDBacSiByLoginName(
                    UserDTO.LoginName, local);
                if (!access.HasResult || access.IsSigned ||
                    !string.Equals(access.DoctorId, currentDoctor,
                        StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(maBacSiKetLuan, currentDoctor,
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Chỉ bác sĩ thực hiện đang sở hữu kết quả chưa ký mới có thể ký và phát hành.");
            }

            if (!configuration.IsActive || !configuration.UserIsActive)
                throw new InvalidOperationException("Cấu hình ký số hoặc tài khoản người ký đang ngưng sử dụng.");

            if (!string.IsNullOrWhiteSpace(signatureMarker))
            {
                configuration.PositionIsFindText = true;
                configuration.SignaturePosition = signatureMarker.Trim();
            }

            bool hasHisOrder = context.IDChiTietChiDinh.HasValue &&
                context.IDChiTietChiDinh.Value > 0;
            if (idChiDinh > 0 &&
                (!context.IDChiDinh.HasValue || context.IDChiDinh.Value != idChiDinh))
                throw new InvalidOperationException(
                    "Không tìm thấy dữ liệu tiếp nhận theo IDChiDinh " + idChiDinh + ".");
            if (hasHisOrder && (!context.IDChiDinh.HasValue || context.IDChiDinh.Value <= 0))
                throw new InvalidOperationException(
                    "Chỉ định HIS chưa có IDChiDinh. Vui lòng tiếp nhận lại dữ liệu HIS trước khi ký.");
            if (hasHisOrder && context.NguoiTao <= 0)
                throw new InvalidOperationException("Không xác định được UserID người ký để cập nhật HIS.");
            int maBacSiKetLuanHIS;
            if (hasHisOrder &&
                (!int.TryParse(maBacSiKetLuan, out maBacSiKetLuanHIS) ||
                 maBacSiKetLuanHIS <= 0))
                throw new InvalidOperationException(
                    "Mã bác sĩ thực hiện (comBacSi / GPB_DM_BACSI.IDBS) phải là số nguyên dương để cập nhật HIS.");

            string signedLocalPath = Path.Combine(Path.GetDirectoryName(unsignedPdfPath),
                SafeFileName(soTieuBan) + "_signed.pdf");
            DigitalSignatureResultDTO signed;
            using (DigitalSignatureClient signatureClient = new DigitalSignatureClient(configuration))
                signed = await signatureClient.SignPdfAsync(unsignedPdfPath, signedLocalPath);

            DateTime signedAt = DateTime.Now;
            string archivedPath = string.Empty;
            if (hasHisOrder)
            {
                string specimenCode = string.IsNullOrWhiteSpace(context.CodeBenhPham)
                    ? soTieuBan : context.CodeBenhPham;
                archivedPath = SignedPdfStorage.ArchiveSignedPdf(signedLocalPath,
                    configuration.SignedPdfRootPath,
                    configuration.FileShareUserName,
                    configuration.FileSharePassword,
                    configuration.SignedFileNamePattern,
                    context.IDChiTietChiDinh.Value,
                    specimenCode,
                    signedAt);
            }

            long logId;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                logId = DigitalSignatureBUS.InsertLog(new DigitalSignatureLogDTO
                {
                    SoTieuBan = soTieuBan,
                    LoaiKetQua = loaiKetQua,
                    IDChiTietChiDinh = context.IDChiTietChiDinh,
                    UnsignedPdfPath = unsignedPdfPath,
                    SignedPdfPath = signedLocalPath,
                    ArchivedPdfPath = archivedPath,
                    SignedUUID = signed.SignedUUID,
                    SignedFileUUID = signed.SignedFileUUID,
                    SignatureType = signed.SignatureType,
                    BillCode = signed.BillCode,
                    BillDate = signed.BillDate,
                    Certificate = signed.Certificate,
                    ResponseCode = signed.ResponseCode,
                    ResponseMessage = signed.ResponseMessage,
                    IsSignedSuccess = signed.IsSignedSuccess,
                    HisCompleted = false,
                    CreatedBy = UserDTO.LoginName
                }, local);
            }

            bool hisCompleted = false;
            string hisMessage;
            try
            {
                if (hasHisOrder)
                {
                    using (SqlConnection his = HISDatabase.OpenConnection())
                    {
                        HISIntegrationBUS.CapNhatURLPdfKySo(
                            context.IDChiDinh.Value,
                            context.IDChiTietChiDinh.Value,
                            context.NguoiTao,
                            archivedPath,
                            null,
                            false,
                            his);
                        HISIntegrationBUS.HoanThanhKetQua(
                            context.IDChiTietChiDinh.Value,
                            maBacSiKetLuan,
                            his);
                    }
                    hisCompleted = true;
                    hisMessage =
                        "Đã cập nhật URL PDF ký số và trạng thái hoàn thành kết quả vào HIS.";
                }
                else
                    hisMessage = "Hồ sơ nội bộ không có chỉ định HIS; không gọi cập nhật URL PDF.";

                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    DigitalSignatureBUS.MarkPublished(soTieuBan, loaiKetQua,
                        UserDTO.LoginName, local);
                    DigitalSignatureBUS.UpdateHisStatus(logId, hisCompleted, hisMessage, local);
                }
            }
            catch (Exception ex)
            {
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    DigitalSignatureBUS.UpdateHisStatus(logId, false,
                        "PDF đã ký nhưng chưa phát hành do cập nhật HIS lỗi: " + ex.Message, local);
                }
                throw new InvalidOperationException(
                    "PDF đã ký nhưng kết quả chưa được phát hành vì cập nhật HIS thất bại: " +
                    ex.Message, ex);
            }

            return new DigitalSignaturePublishResultDTO
            {
                SignatureResult = signed,
                HasHisOrder = hasHisOrder,
                HisCompleted = hisCompleted,
                SignedFilePath = signedLocalPath,
                ArchivedFilePath = archivedPath
            };
        }

        private static string SafeFileName(string value)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string result = new string((value ?? "ketqua")
                .Select(x => invalid.Contains(x) ? '_' : x).ToArray());
            return string.IsNullOrWhiteSpace(result) ? "ketqua" : result;
        }
    }
}
