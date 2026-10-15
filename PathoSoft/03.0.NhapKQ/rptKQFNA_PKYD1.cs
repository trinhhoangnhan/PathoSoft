// File: PathoSoft/03.0.NhapKQ/rptKQFNA_PKYD1.cs
// Version: v2026.10.13.1
// Updated: 2026-10-13
// Changes: Preserve logo control height and derive width from the loaded original image aspect ratio; use ZoomImage for preview, print and signed PDF.

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class rptKQFNA_PKYD1 : DevExpress.XtraReports.UI.XtraReport
    {
        public rptKQFNA_PKYD1()
        {
            InitializeComponent();
            ConfigureLogoSize();
        }

        private void xrTableCell7_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void ConfigureLogoSize()
        {
            float aspectRatio = 300F / 73F;
            Image logo = picLogo.Image;
            if (logo != null && logo.Height > 0)
                aspectRatio = (float)logo.Width / logo.Height;

            // Giữ nguyên chiều cao; chiều rộng theo tỷ lệ ảnh logo gốc.
            picLogo.WidthF = picLogo.HeightF * aspectRatio;
            picLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            picLogo.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
        }

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            ConfigureLogoSize();
            picLogo.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            try
            {
                var img = picLogo.Image;
                if (img == null) return;
                if (Math.Abs(img.HorizontalResolution - 96f) > 0.1f || Math.Abs(img.VerticalResolution - 96f) > 0.1f)
                {
                    using (var bmp = new Bitmap(img))
                    {
                        bmp.SetResolution(96f, 96f);
                        picLogo.Image = (Image)bmp.Clone();
                    }
                }
            }
            catch { }
        }
    }
}
