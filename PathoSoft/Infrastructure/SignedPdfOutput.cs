// File: PathoSoft/Infrastructure/SignedPdfOutput.cs
// Version: v2026.10.13.4
// Updated: 2026-10-13
// Changes: Determine unsigned/signed output from local GPB flags before loading signature logs/settings; keep signed PDFs authoritative.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    /// <summary>Chọn đúng PDF đã ký khi kết quả đang có isKySo=1.</summary>
    public static class SignedPdfOutput
    {
        private static bool IsResultSigned(string specimen, string type, SqlConnection local)
        {
            string sql;
            switch ((type ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "GPB":
                    sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB " +
                        "WHERE SoTieuBan=@stb AND Lan=2 AND ISNULL(isKySo,0)<>0) THEN 1 ELSE 0 END";
                    break;
                case "FNA":
                    sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB " +
                        "WHERE SoTieuBan=@stb AND Lan=3 AND ISNULL(isKySo,0)<>0) THEN 1 ELSE 0 END";
                    break;
                case "PAP":
                    sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP " +
                        "WHERE SoTieuBan=@stb AND ISNULL(isKySo,0)<>0) THEN 1 ELSE 0 END";
                    break;
                default:
                    throw new ArgumentException("Loại kết quả không hợp lệ.", "type");
            }
            using (SqlCommand command = new SqlCommand(sql, local))
            {
                command.Parameters.Add("@stb", SqlDbType.VarChar, 20).Value = specimen.Trim();
                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            }
        }

        public static bool ShowIfSigned(string soTieuBan, string loaiKetQua,
            IWin32Window owner, bool printOnOpen)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return false;

            SignedPdfOutputDTO signed;
            DigitalSignatureConfigurationDTO configuration;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                // Read only the local result flag first. An unsigned report does not
                // need the digital-signature log, settings, archived PDF or HIS.
                if (!IsResultSigned(soTieuBan, loaiKetQua, local)) return false;
                signed = DigitalSignatureBUS.GetSignedPdfOutput(soTieuBan, loaiKetQua, local);
                if (!signed.IsSigned)
                    throw new InvalidOperationException("Trạng thái ký số vừa thay đổi. Vui lòng tải lại kết quả.");
                configuration = DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, local);
            }

            // Bản lưu HIS là bản chính khi có chỉ định; hồ sơ nội bộ dùng file ký cục bộ.
            // isKySo=1 mà thiếu file/log thì báo lỗi, tuyệt đối không dựng report chưa ký.
            string path = string.IsNullOrWhiteSpace(signed.ArchivedPdfPath)
                ? signed.SignedPdfPath : signed.ArchivedPdfPath;
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidOperationException(
                    "Kết quả có trạng thái đã ký nhưng không tìm thấy đường dẫn PDF đã ký trong nhật ký.");

            byte[] pdf = SignedPdfStorage.ReadSignedPdf(path,
                configuration.FileShareUserName, configuration.FileSharePassword);
            using (frmSignedPdfPreview preview = new frmSignedPdfPreview(pdf, printOnOpen))
                preview.ShowDialog(owner);
            return true;
        }
    }
}
