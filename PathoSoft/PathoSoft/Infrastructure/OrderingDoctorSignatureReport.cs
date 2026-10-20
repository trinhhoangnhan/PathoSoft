// File: PathoSoft/Infrastructure/OrderingDoctorSignatureReport.cs
// Version: v2026.10.10.7
// Updated: 2026-10-10
// Changes: Load the ordering doctor PNG using its saved path and configured SMB credentials; apply StretchImage before signing PDF.

using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using BUS;
using DTO;
using DevExpress.XtraReports.UI;

namespace PathoSoft.Infrastructure
{
    public static class OrderingDoctorSignatureReport
    {
        public static void Apply(XtraReport report, string soTieuBan, SqlConnection localConnection)
        {
            if (report == null) throw new ArgumentNullException("report");
            XRPictureBox picture = report.FindControl("picBSCD_HinhChuKy", true) as XRPictureBox;
            if (picture == null)
                throw new InvalidOperationException("Mẫu báo cáo thiếu picBSCD_HinhChuKy để chèn chữ ký bác sĩ chỉ định.");
            picture.Image = null;
            picture.Visible = false;
            picture.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;

            // Mã bác sĩ chỉ định lấy từ hồ sơ nhận mẫu đã lưu, không lấy bác sĩ đọc kết quả trên form.
            OrderingDoctorSignatureDTO doctor = HISIntegrationBUS.GetOrderingDoctorSignature(soTieuBan, localConnection);
            if (string.IsNullOrWhiteSpace(doctor.MaBacSi) || string.IsNullOrWhiteSpace(doctor.FilePath))
                return; // HIS không có ảnh: để trống, không dùng PNG cũ còn sót trên thư mục.
            try
            {
                DigitalSignatureConfigurationDTO configuration =
                    DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, localConnection);
                string expectedPath = SignedPdfStorage.BuildDoctorSignaturePath(
                    configuration.SignedPdfRootPath, doctor.MaBacSi);
                if (!string.Equals(Path.GetFullPath(doctor.FilePath), expectedPath, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Đường dẫn ảnh trong danh mục không khớp thư mục ký số đang cấu hình. Hãy đồng bộ lại bác sĩ HIS.");
                byte[] bytes = SignedPdfStorage.ReadDoctorSignatureImage(
                    configuration.SignedPdfRootPath, doctor.MaBacSi,
                    configuration.FileShareUserName, configuration.FileSharePassword);
                Bitmap bitmap;
                using (MemoryStream stream = new MemoryStream(bytes, false))
                using (Image image = Image.FromStream(stream, true, true))
                    bitmap = new Bitmap(image);
                // Bitmap độc lập với stream, còn sống đến khi báo cáo hoàn tất export/dispose.
                report.Disposed += (sender, args) => bitmap.Dispose();
                picture.Image = bitmap;
                picture.Visible = true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Không thể đọc ảnh chữ ký bác sĩ chỉ định mã " +
                    doctor.MaBacSi + ". Kiểm tra ảnh và đồng bộ lại danh mục bác sĩ HIS. " + ex.Message, ex);
            }
        }
    }
}
