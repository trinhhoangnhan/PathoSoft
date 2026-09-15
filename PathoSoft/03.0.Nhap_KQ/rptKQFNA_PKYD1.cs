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
        }

        private void xrTableCell7_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            picLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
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
