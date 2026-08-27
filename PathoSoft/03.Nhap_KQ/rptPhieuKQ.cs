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
            ConfigureGrossImageSection();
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
            if (barSoHS.Text == "")
                barSoHS.Visible = false;
            else
                barSoHS.Visible = true;

        }

        private void txtSoBN_BeforePrint(object sender, CancelEventArgs e)
        {
            if (txtSoBN.Text == "")
                xrLabel7.Visible = false;
            else
                xrLabel7.Visible = true;
            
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

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            // Ensure logo fits within control bounds and keeps aspect ratio
            picLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            picLogo.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            if (logoFooter != null)
            {
                logoFooter.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
                logoFooter.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            }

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
            catch
            {
                // Ignore image re-encode issues; sizing will still prevent overflow
            }
        }
    }
}
