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
        }

        public void SetHeaderData(string logoPath, string headerText, bool visible)
        {
            xrPictureBox1.Image = visible
                ? PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(logoPath)
                : null;
            xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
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

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            // Ensure logo fits and keeps aspect ratio
            xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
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
    }
}
