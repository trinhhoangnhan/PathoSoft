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
            string soTieuBan, string loaiKetQua, string unsignedPdfPath)
        {
            DigitalSignatureConfigurationDTO configuration;
            long? idChiTietChiDinh;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                configuration = DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, local);
                idChiTietChiDinh = HISIntegrationBUS.GetIDChiTietChiDinh(soTieuBan, local);
            }
            if (!configuration.IsActive || !configuration.UserIsActive)
                throw new InvalidOperationException("Cấu hình ký số hoặc tài khoản người ký đang ngưng sử dụng.");

            string signedPath = Path.Combine(Path.GetDirectoryName(unsignedPdfPath),
                SafeFileName(soTieuBan) + "_signed.pdf");
            DigitalSignatureResultDTO signed;
            using (DigitalSignatureClient signatureClient = new DigitalSignatureClient(configuration))
                signed = await signatureClient.SignPdfAsync(unsignedPdfPath, signedPath);

            long logId;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                logId = DigitalSignatureBUS.InsertLog(new DigitalSignatureLogDTO
                {
                    SoTieuBan = soTieuBan,
                    LoaiKetQua = loaiKetQua,
                    IDChiTietChiDinh = idChiTietChiDinh,
                    UnsignedPdfPath = unsignedPdfPath,
                    SignedPdfPath = signedPath,
                    SignedUUID = signed.SignedUUID,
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
                // Chỉ phát hành local sau khi đã nhận và lưu PDF ký thành công.
                DigitalSignatureBUS.MarkPublished(soTieuBan, loaiKetQua, UserDTO.LoginName, local);
            }

            bool hisCompleted = false;
            string hisMessage;
            try
            {
                if (idChiTietChiDinh.HasValue)
                {
                    using (SqlConnection his = HISDatabase.OpenConnection())
                    using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                    {
                        local.Open();
                        hisCompleted = HISIntegrationBUS.HoanThanhKetQuaTheoSoTieuBan(
                            soTieuBan, his, local);
                    }
                    hisMessage = hisCompleted ? "Đã gọi HIS_GPB_HoanThanhKetQua thành công."
                        : "Không cập nhật được trạng thái HIS.";
                }
                else
                    hisMessage = "Hồ sơ nội bộ không có IDChiTietChiDinh; không gọi HIS.";

                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    DigitalSignatureBUS.UpdateHisStatus(logId, hisCompleted, hisMessage, local);
                }
            }
            catch (Exception ex)
            {
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    DigitalSignatureBUS.UpdateHisStatus(logId, false,
                        "PDF đã ký và kết quả local đã phát hành; cập nhật HIS lỗi: " + ex.Message, local);
                }
                throw new InvalidOperationException(
                    "PDF đã ký và kết quả đã phát hành trên PathoSoft, nhưng cập nhật HIS thất bại: " +
                    ex.Message, ex);
            }

            return new DigitalSignaturePublishResultDTO
            {
                SignatureResult = signed,
                HasHisOrder = idChiTietChiDinh.HasValue,
                HisCompleted = hisCompleted,
                SignedFilePath = signedPath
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
