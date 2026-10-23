// File: PathoSoft/03.0.NhapKQ/rptKQFNA.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Bind the publication text to lblKetQuanLan; retain the current report layout and doctor display policy.

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class rptKQFNA : DevExpress.XtraReports.UI.XtraReport
    {
        public rptKQFNA()
        {
            InitializeComponent();
            ConfigureLogoSize();
        }

        /// <summary>
        /// So sánh tên gốc trước khi ghép chức danh. Khi trùng tên, chỉ in BS đọc.
        /// Mỗi lần gán đều phục hồi Visible nếu hai bác sĩ khác nhau.
        /// </summary>
        public void SetResultDoctors(string readerName, string reviewerName, string readerDisplayName)
        {
            txtbsthuchien.Text = readerDisplayName ?? readerName ?? string.Empty;
            txtBSDuyetKQ.Text = reviewerName ?? string.Empty;
            string reader = NormalizeResultDoctorName(readerName);
            string reviewer = NormalizeResultDoctorName(reviewerName);
            bool sameDoctor = reader.Length > 0 &&
                string.Equals(reader, reviewer, StringComparison.OrdinalIgnoreCase);
            //txtBSDuyetKQ.Visible = !sameDoctor;
            txtbsthuchien.Visible = !sameDoctor;
        }

        private static string NormalizeResultDoctorName(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                value ?? string.Empty, @"\s+", " ").Trim();
        }

        public void SetPublicationNumber(long publicationNumber)
        {
            if (publicationNumber < 1) throw new ArgumentOutOfRangeException(nameof(publicationNumber));
            lblKetQuanLan.Text = "Kết quả ban hành lần " + publicationNumber.ToString();
        }

        public void SetHeaderData(string logoPath, string headerText, bool visible)
        {
            xrPictureBox1.Image = visible
                ? PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(logoPath)
                : null;
            ConfigureLogoSize();
            xrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            xrPictureBox1.Visible = visible && xrPictureBox1.Image != null;
            XRRichText legacyHeader = FindControl("xrRichText1", true) as XRRichText;
            if (legacyHeader != null)
            {
                legacyHeader.Text = headerText ?? string.Empty;
                legacyHeader.Visible = visible && !string.IsNullOrWhiteSpace(headerText);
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
            SetLabelText("xrLabel13", soBienNhan);
        }

        public void SetGioiTinh(string gioiTinh)
        {
            SetLabelText("xrLabel7", gioiTinh);
        }

        private void SetLabelText(string controlName, string value)
        {
            XRLabel label = FindControl(controlName, true) as XRLabel;
            if (label != null)
                label.Text = value ?? string.Empty;
        }

        private void xrTableCell7_BeforePrint(object sender, CancelEventArgs e)
        {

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
            // Ensure logo fits and keeps aspect ratio
            ConfigureLogoSize();
            xrPictureBox1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            //if (logoFooter != null)
            //{
            //    logoFooter.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            //    logoFooter.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            //}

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
                // ignore errors
            }
        }

        public void SetClinicalInfo(DTO.ResultClinicalInfoDTO info)
        {
            info = info ?? new DTO.ResultClinicalInfoDTO();
            txtTenDichVuHIS.Text = "Dịch vụ xét nghiệm (HIS): " + info.TenDichVuHIS;
            txtMaQuyTrinh.Text = "Mã số quy trình: " + info.MaQuyTrinh;
            txtViTriLayMau.Text = info.ViTriLayMau;
        }
    }
}
