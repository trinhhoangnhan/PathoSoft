// File: PathoSoft/03.0.NhapKQ/rptPhieuKQ.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Bind the publication text to lblKetQuanLan; retain the current report layout and doctor display policy.

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class rptPhieuKQ : DevExpress.XtraReports.UI.XtraReport
    {
        public rptPhieuKQ()
        {
            InitializeComponent();
            ConfigureLogoSize();
            ConfigureGrossImageSection();
        }

        /// <summary>
        /// So sánh mã bác sĩ đã lưu, tên là fallback. Trùng bác sĩ chỉ in BS duyệt.
        /// Mỗi lần gán đều phục hồi Visible nếu hai bác sĩ khác nhau.
        /// </summary>
        public void SetResultDoctors(string readerName, string reviewerName, string readerDisplayName)
        {
            SetResultDoctors(readerName, reviewerName, readerDisplayName, null, null);
        }

        public void SetResultDoctors(string readerName, string reviewerName, string readerDisplayName,
            string readerId, string reviewerId)
        {
            txtbsthuchien.Text = readerDisplayName ?? readerName ?? string.Empty;
            txtBSDuyetKQ.Text = reviewerName ?? string.Empty;
            string reader = NormalizeResultDoctorName(readerName);
            string reviewer = NormalizeResultDoctorName(reviewerName);
            bool haveIds = !string.IsNullOrWhiteSpace(readerId) && !string.IsNullOrWhiteSpace(reviewerId);
            bool sameDoctor = haveIds
                ? string.Equals(readerId.Trim(), reviewerId.Trim(), StringComparison.OrdinalIgnoreCase)
                : reader.Length > 0 && string.Equals(reader, reviewer, StringComparison.OrdinalIgnoreCase);
            txtbsthuchien.Visible = !sameDoctor;
            txtBSDuyetKQ.Visible = true;
        }

        public void SetPublicationNumber(long publicationNumber)
        {
            if (publicationNumber < 1) throw new ArgumentOutOfRangeException(nameof(publicationNumber));
            lblKetQuanLan.Text = "Kết quả ban hành lần " + publicationNumber.ToString();
        }

        private static string NormalizeResultDoctorName(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                value ?? string.Empty, @"\s+", " ").Trim();
        }

        public void SetHeaderData(string logoPath, string headerText, bool visible)
        {
            xrPictureBox1.Image = visible
                ? PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(logoPath)
                : null;
            ConfigureLogoSize();
            xrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            xrPictureBox1.Visible = visible && xrPictureBox1.Image != null;
            XRRichText headerControl = FindControl("xrRichText1", true) as XRRichText;
            if (headerControl != null)
            {
                headerControl.Text = headerText ?? string.Empty;
                headerControl.Visible = visible && !string.IsNullOrWhiteSpace(headerText);
            }

            SetPartnerHeaderValue("txtTenDoiTac", string.Empty, false);
            SetPartnerHeaderValue("txtDCDoiTac", string.Empty, false);
            SetPartnerHeaderValue("txtTTLienHe", string.Empty, false);
        }

        /// <summary>
        /// Overload tương thích với phiên bản cấu hình header tách riêng tên đơn vị,
        /// địa chỉ và thông tin liên hệ.
        /// </summary>
        public void SetHeaderData(string logoPath, string tenDoiTac, string diaChi,
            string thongTinLienHe, bool visible)
        {
            SetHeaderData(logoPath, string.Empty, visible);
            SetPartnerHeaderValue("txtTenDoiTac", tenDoiTac, visible);
            SetPartnerHeaderValue("txtDCDoiTac", diaChi, visible);
            SetPartnerHeaderValue("txtTTLienHe", thongTinLienHe, visible);
        }

        private void SetPartnerHeaderValue(string controlName, string value, bool visible)
        {
            XRLabel label = FindControl(controlName, true) as XRLabel;
            if (label == null)
                return;

            label.Text = value ?? string.Empty;
            label.Visible = visible && !string.IsNullOrWhiteSpace(value);
        }

        public void SetSoBienNhan(string soBienNhan)
        {
            XRLabel label = FindControl("xrLabel13", true) as XRLabel;
            if (label != null)
                label.Text = soBienNhan ?? string.Empty;
        }
        
        private void txtketluan2_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            //if (e.PageIndex > 0)
            //{
            //    xrTable4.Visible = true;
            //}
            //else
            //{
            //    xrTable4.Visible = false;
            //}
            
        }

        private void txtketqualan_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            //XRLabel lbl = (XRLabel)sender;
            //int i = e.PageIndex;
            //if (e.PageIndex > 0)
            //{
            //    xrTable4.Visible = true;
            //    this.xrTable4.LocationFloat = new DevExpress.Utils.PointFloat(3.000005F, 0F);
            //    this.piclan1.LocationFloat = new DevExpress.Utils.PointFloat(50.60675F, 36.6F);
            //    this.piclan2.LocationFloat = new DevExpress.Utils.PointFloat(369.5F, 36.6F);
            //}
            //else
            //    xrTable4.Visible = false;

        }

        private void GroupHeader2_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void logoFooter_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void barSoHS_BeforePrint(object sender, CancelEventArgs e)
        {
        }

        private void txtSoBN_BeforePrint(object sender, CancelEventArgs e)
        {
        }


        /// <summary>
        /// Cấu hình vùng hình đại thể trên report.
        /// GroupHeader4 là band chứa picDT1/picDT2 trong designer.
        /// Nếu không có hình đại thể thì band này sẽ bị ẩn để report không chừa khoảng trống.
        /// </summary>
        private void ConfigureGrossImageSection()
        {
            try
            {
                if (picDT1 != null)
                {
                    picDT1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
                    picDT1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
                }

                if (picDT2 != null)
                {
                    picDT2.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
                    picDT2.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
                }

                if (GroupHeader4 != null)
                {
                    GroupHeader4.BeforePrint -= GroupHeader4_BeforePrint;
                    GroupHeader4.BeforePrint += GroupHeader4_BeforePrint;
                }
            }
            catch
            {
                // Không chặn quá trình in nếu control report ở version DevExpress khác.
            }
        }

        private void GroupHeader4_BeforePrint(object sender, CancelEventArgs e)
        {
            bool hasImage = HasGrossImage();
            if (GroupHeader4 != null)
                GroupHeader4.Visible = hasImage;

            if (e != null)
                e.Cancel = !hasImage;
        }

        private bool HasGrossImage()
        {
            return (picDT1 != null && picDT1.Image != null)
                || (picDT2 != null && picDT2.Image != null);
        }

        /// <summary>
        /// Gán hình đại thể vào report từ Image đang có trên form.
        /// Dùng khi frmKetQuaGPB đã load hình đại thể được chọn in vào picDT1/picDT2.
        /// </summary>
        public void SetGrossImages(Image image1, Image image2)
        {
            SetPictureImage(picDT1, image1);
            SetPictureImage(picDT2, image2);
            ApplyGrossImageVisibility();
        }

        /// <summary>
        /// Gán hình đại thể vào report từ đường dẫn file.
        /// Dùng khi cần load trực tiếp từ file ảnh đã lưu trên server.
        /// </summary>
        public void SetGrossImagePaths(string imagePath1, string imagePath2)
        {
            Image image1 = null;
            Image image2 = null;

            try
            {
                image1 = LoadImageFromPath(imagePath1);
                image2 = LoadImageFromPath(imagePath2);
                SetGrossImages(image1, image2);
            }
            finally
            {
                if (image1 != null) image1.Dispose();
                if (image2 != null) image2.Dispose();
            }
        }

        /// <summary>
        /// Xóa hình đại thể khỏi report và ẩn band hình đại thể.
        /// </summary>
        public void ClearGrossImages()
        {
            SetPictureImage(picDT1, null);
            SetPictureImage(picDT2, null);
            ApplyGrossImageVisibility();
        }

        private void SetPictureImage(XRPictureBox pictureBox, Image source)
        {
            if (pictureBox == null) return;

            Image old = pictureBox.Image;
            pictureBox.Image = null;
            if (old != null)
                old.Dispose();

            if (source == null)
            {
                pictureBox.Visible = false;
                return;
            }

            pictureBox.Image = CloneImageForReport(source);
            pictureBox.Visible = true;
            pictureBox.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            pictureBox.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
        }

        private Image CloneImageForReport(Image source)
        {
            using (Bitmap bmp = new Bitmap(source))
            {
                try
                {
                    bmp.SetResolution(96f, 96f);
                }
                catch
                {
                    // Bỏ qua nếu ảnh không set được DPI.
                }

                return (Image)bmp.Clone();
            }
        }

        private Image LoadImageFromPath(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath)) return null;
            if (!File.Exists(imagePath)) return null;

            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image img = Image.FromStream(fs))
            {
                return CloneImageForReport(img);
            }
        }

        private void ApplyGrossImageVisibility()
        {
            bool has1 = picDT1 != null && picDT1.Image != null;
            bool has2 = picDT2 != null && picDT2.Image != null;
            bool hasAny = has1 || has2;

            if (picDT1 != null) picDT1.Visible = has1;
            if (picDT2 != null) picDT2.Visible = has2;

            if (GroupHeader4 != null)
                GroupHeader4.Visible = hasAny;
        }

        private void ConfigureLogoSize()
        {
            float aspectRatio = 478F / 80F;
            Image logo = xrPictureBox1.Image;
            if (logo != null && logo.Height > 0)
                aspectRatio = (float)logo.Width / logo.Height;

            // Giữ nguyên chiều cao; chiều rộng theo tỷ lệ ảnh logo gốc.
            xrPictureBox1.WidthF = xrPictureBox1.HeightF * aspectRatio;
            xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            xrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
        }

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            // Ensure logo fits within control bounds and keeps aspect ratio
            ConfigureLogoSize();
            xrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;

            try
            {
                var img = xrPictureBox1.Image;
                if (img == null) return;

                if (Math.Abs(img.HorizontalResolution - 96f) > 0.1f || Math.Abs(img.VerticalResolution - 96f) > 0.1f)
                {
                    using (var bmp = new Bitmap(img))
                    {
                        bmp.SetResolution(96f, 96f);
                        xrPictureBox1.Image = (Image)bmp.Clone();
                    }
                }
            }
            catch
            {
                // Ignore image re-encode issues; sizing will still prevent overflow
            }
        }

        public void SetClinicalInfo(DTO.ResultClinicalInfoDTO info)
        {
            info = info ?? new DTO.ResultClinicalInfoDTO();
            txtTenDichVuHIS.Text = "Dịch vụ xét nghiệm (HIS): " + info.TenDichVuHIS;
            txtMaQuyTrinh.Text = "Mã số quy trình: " + info.MaQuyTrinh;
            txtViTriLayMau.Text = info.ViTriLayMau;
            txtNguoiCatLoc.Text = info.TenBacSiPhauTich;
            txtKTVPhauTich.Text = info.TenKTVPhauTich;
        }
    }
}
