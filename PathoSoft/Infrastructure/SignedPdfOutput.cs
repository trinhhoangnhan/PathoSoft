using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    /// <summary>Chọn đúng PDF đã ký khi kết quả đang có isKySo=1.</summary>
    public static class SignedPdfOutput
    {
        public static bool ShowIfSigned(string soTieuBan, string loaiKetQua,
            IWin32Window owner, bool printOnOpen)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return false;

            SignedPdfOutputDTO signed;
            DigitalSignatureConfigurationDTO configuration;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                signed = DigitalSignatureBUS.GetSignedPdfOutput(soTieuBan, loaiKetQua, local);
                if (!signed.IsSigned) return false;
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
