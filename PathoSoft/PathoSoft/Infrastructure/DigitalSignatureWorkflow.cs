// File: PathoSoft/Infrastructure/DigitalSignatureWorkflow.cs
// Version: v2026.10.17.45
// Updated: 2026-10-17
// Changes: Authorize GPB/FNA signing against the saved reviewer and selected reviewer; keep login-owned HSM configuration and PAP authorization.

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
            string signatureMarker, bool requireHisOrder = false)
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
                bool requiresReviewer = string.Equals(loaiKetQua, "GPB", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(loaiKetQua, "FNA", StringComparison.OrdinalIgnoreCase);
                if (requiresReviewer)
                {
                    // GPB/FNA: the active login signs with its own HSM mapping as the saved reviewer.
                    if (access.IsSigned || !ResultDoctorAccessGuard.IsCurrentReviewer(access, local) ||
                        !string.Equals((maBacSiKetLuan ?? string.Empty).Trim(),
                            (access.ReviewerId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException(
                            "Chỉ tài khoản của bác sĩ duyệt đã lưu trên kết quả chưa ký mới được ký và phát hành. " +
                            "Hãy kiểm tra và lưu bác sĩ duyệt trước khi ký.");
                }
                else if (!access.HasResult || access.IsSigned ||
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

            bool hasHisOrder = (context.IDChiDinh.HasValue && context.IDChiDinh.Value > 0) ||
                (context.IDChiTietChiDinh.HasValue && context.IDChiTietChiDinh.Value > 0);
            if (idChiDinh > 0 &&
                (!context.IDChiDinh.HasValue || context.IDChiDinh.Value != idChiDinh))
                throw new InvalidOperationException(
                    "Không tìm thấy dữ liệu tiếp nhận theo IDChiDinh " + idChiDinh + ".");
            if (hasHisOrder && (!context.IDChiDinh.HasValue || context.IDChiDinh.Value <= 0))
                throw new InvalidOperationException(
                    "Chỉ định HIS chưa có IDChiDinh. Vui lòng tiếp nhận lại dữ liệu HIS trước khi ký.");
            if ((requireHisOrder || hasHisOrder) &&
                (!context.IDChiTietChiDinh.HasValue || context.IDChiTietChiDinh.Value <= 0))
                throw new InvalidOperationException(
                    "Chỉ định HIS chưa có IDChiTietChiDinh. Chưa ký PDF; cần bổ sung thông tin tiếp nhận HIS trước khi ký và phát hành.");
            if (hasHisOrder && context.NguoiTao <= 0)
                throw new InvalidOperationException("Không xác định được UserID người ký để cập nhật HIS.");
            if (hasHisOrder &&
                (context.IDChiDinh.Value > int.MaxValue ||
                 context.IDChiTietChiDinh.Value > int.MaxValue))
                throw new InvalidOperationException(
                    "IDChiDinh hoặc IDChiDinhChiTiet vượt phạm vi int của SP HIS.");
            int maBacSiKetLuanHIS;
            if (hasHisOrder &&
                (!int.TryParse(maBacSiKetLuan, out maBacSiKetLuanHIS) ||
                 maBacSiKetLuanHIS <= 0))
                throw new InvalidOperationException(
                    "Mã bác sĩ thực hiện (comBacSi / GPB_DM_BACSI.IDBS) phải là số nguyên dương để cập nhật HIS.");

            // HIS connection/procedure checks run off the UI thread.
            string hisTarget = string.Empty;
            if (hasHisOrder)
            {
                hisTarget = await Task.Run(() =>
                {
                    using (SqlConnection his = HISDatabase.OpenConnection())
                    {
                        HISIntegrationBUS.ValidateDigitalSignaturePublishConnection(his);
                        return "server: " + his.DataSource + "; database: " + his.Database;
                    }
                }).ConfigureAwait(false);
            }

            string signedLocalPath = Path.Combine(Path.GetDirectoryName(unsignedPdfPath),
                SafeFileName(soTieuBan) + "_signed.pdf");
            DigitalSignatureResultDTO signed;
            using (DigitalSignatureClient signatureClient = new DigitalSignatureClient(configuration))
                signed = await signatureClient.SignPdfAsync(unsignedPdfPath, signedLocalPath).ConfigureAwait(false);
            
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
            string publishStep = "phát hành kết quả tại GPB";
            try
            {
                if (hasHisOrder)
                {
                    publishStep = "mở kết nối HIS";
                    using (SqlConnection his = HISDatabase.OpenConnection())
                    {
                        hisTarget = "server: " + his.DataSource + "; database: " + his.Database;
                        publishStep = "cập nhật URL PDF trên HIS";
                        Logger.Info("Ký & phát hành " + loaiKetQua + " | SoTieuBan=" + soTieuBan +
                            " | HIS_GPB_CapNhatURL_PDFKySo | IDChiDinh=" + context.IDChiDinh.Value +
                            " | IDChiDinhChiTiet=" + context.IDChiTietChiDinh.Value);
                        HISIntegrationBUS.CapNhatURLPdfKySo(
                            context.IDChiDinh.Value,
                            context.IDChiTietChiDinh.Value,
                            context.NguoiTao,
                            archivedPath,
                            null,
                            false,
                            his);
                        publishStep = "cập nhật trạng thái hoàn thành kết quả trên HIS";
                        Logger.Info("Ký & phát hành " + loaiKetQua + " | SoTieuBan=" + soTieuBan +
                            " | HIS_GPB_HoanThanhKetQua | IDChiTietChiDinh=" + context.IDChiTietChiDinh.Value);
                        HISIntegrationBUS.HoanThanhKetQua(
                            context.IDChiTietChiDinh.Value,
                            maBacSiKetLuan,
                            his);
                    }
                    hisCompleted = true;
                    Logger.Info("Ký & phát hành " + loaiKetQua + " | SoTieuBan=" + soTieuBan +
                        " | cập nhật URL PDF và hoàn thành HIS thành công | " + hisTarget);
                    hisMessage =
                        "Đã cập nhật URL PDF ký số và trạng thái hoàn thành kết quả vào HIS.";
                }
                else
                    hisMessage = "Hồ sơ nội bộ không có chỉ định HIS; không gọi cập nhật URL PDF.";

                publishStep = "phát hành kết quả tại GPB";
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    DigitalSignatureBUS.MarkPublished(soTieuBan, loaiKetQua,UserDTO.LoginName, local);
                    publishStep = "cập nhật log ký số tại GPB";
                    DigitalSignatureBUS.UpdateHisStatus(logId, hisCompleted, hisMessage, local);
                }
            }
            catch (Exception ex)
            {
                string failureMessage = "PDF đã ký nhưng lỗi ở bước " + publishStep +
                    (hasHisOrder ? " (HIS " + hisTarget + ")" : string.Empty) +
                    ": " + ex.Message;
                if (hisCompleted)
                    failureMessage += " HIS đã cập nhật thành công; cần kiểm tra trạng thái/log tại GPB.";

                // Log ký số thuộc GPB. Lỗi ghi log không được che mất lỗi phát hành gốc.
                try
                {
                    using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                    {
                        local.Open();
                        DigitalSignatureBUS.UpdateHisStatus(logId, hisCompleted, failureMessage, local);
                    }
                }
                catch (Exception logException)
                {
                    Logger.Error("Không ghi được trạng thái lỗi vào log ký số GPB.", logException);
                    failureMessage += " Không ghi được log GPB: " + logException.Message;
                }
                Logger.Error(failureMessage, ex);
                throw new InvalidOperationException(failureMessage, ex);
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
