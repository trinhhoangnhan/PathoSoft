using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class rptKQPAP : DevExpress.XtraReports.UI.XtraReport
    {
        public rptKQPAP()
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
            SetLabelText("xrLabel7", soBienNhan);
        }

        public void SetChatLuongPhet(bool datYeuCau)
        {
            SetCheckBoxValue("xrCheckBox1", datYeuCau);
            SetCheckBoxValue("xrCheckBox2", !datYeuCau);
        }

        private void SetLabelText(string controlName, string value)
        {
            XRLabel label = FindControl(controlName, true) as XRLabel;
            if (label != null)
                label.Text = value ?? string.Empty;
        }

        private void SetCheckBoxValue(string controlName, bool value)
        {
            XRCheckBox checkBox = FindControl(controlName, true) as XRCheckBox;
            if (checkBox != null)
                checkBox.Checked = value;
        }

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            // Ensure logo fits and keeps aspect ratio
            xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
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
                // ignore errors, sizing will still prevent overflow
            }
        }
    }
}
