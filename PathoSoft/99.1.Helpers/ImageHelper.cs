using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using DevExpress.XtraEditors;

namespace PathoSoft.Helpers
{
    public static class ImageHelper
    {
        public static Bitmap SafeLoadBitmap(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return null;

            try
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var img = Image.FromStream(fs, true, true))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Tạo bản sao ảnh độc lập với stream/file nguồn để DevExpress report
        /// có thể dựng trang in sau khi stream nguồn đã được đóng.
        /// </summary>
        public static Bitmap SafeCloneBitmap(Image source)
        {
            if (source == null)
                return null;

            try
            {
                return new Bitmap(source);
            }
            catch
            {
                return null;
            }
        }

        public static bool EnsureDir(string dir)
        {
            try { if (!Directory.Exists(dir)) Directory.CreateDirectory(dir); return true; } catch { return false; }
        }

        public static void ReplacePictureImage(PictureEdit pic, Image newImg)
        {
            try
            {
                var old = pic.Image;
                if (!object.ReferenceEquals(old, newImg) && old != null)
                {
                    try { old.Dispose(); } catch { }
                }
                pic.Image = newImg;
            }
            catch { pic.Image = newImg; }
        }

        public static void ClearPicture(ref PictureEdit pic, ref Bitmap bmp)
        {
            try
            {
                if (bmp != null) { try { bmp.Dispose(); } catch { } bmp = null; }
                var old = pic.Image; pic.Image = null; try { old?.Dispose(); } catch { }
                pic.Refresh();
            }
            catch { }
        }

        public static bool TrySaveJpeg(Image image, string path)
        {
            try { image.Save(path, ImageFormat.Jpeg); return true; } catch { return false; }
        }

        public static bool TryCopy(string src, string dest, bool overwrite = true)
        {
            try { File.Copy(src, dest, overwrite); return true; } catch { return false; }
        }

        public static bool TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); return true; } catch { return false; }
        }

        // New: Resize into fixed canvas and save as JPEG with quality
        public static Bitmap ResizeToCanvas(Image src, int targetWidth, int targetHeight, Color background)
        {
            if (src == null) return null;
            var dst = new Bitmap(targetWidth, targetHeight, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(dst))
            {
                g.Clear(background);
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                float s = Math.Min((float)targetWidth / src.Width, (float)targetHeight / src.Height);
                int w = Math.Max(1, (int)Math.Round(src.Width * s));
                int h = Math.Max(1, (int)Math.Round(src.Height * s));
                int x = (targetWidth - w) / 2;
                int y = (targetHeight - h) / 2;
                var destRect = new Rectangle(x, y, w, h);
                g.DrawImage(src, destRect, new Rectangle(0, 0, src.Width, src.Height), GraphicsUnit.Pixel);
            }
            return dst;
        }

        public static bool SaveJpegWithQuality(Image image, string path, long quality)
        {
            try
            {
                var enc = GetJpegEncoder();
                if (enc == null)
                {
                    image.Save(path, ImageFormat.Jpeg);
                    return true;
                }
                using (var ep = new EncoderParameters(1))
                {
                    ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                    image.Save(path, enc, ep);
                }
                return true;
            }
            catch { return false; }
        }

        public static bool SaveResizedJpeg(Image image, string path, int targetWidth, int targetHeight, long quality = 80, Color? background = null)
        {
            if (image == null) return false;
            var bg = background ?? Color.Black; // match preview background
            Bitmap resized = null;
            try
            {
                resized = ResizeToCanvas(image, targetWidth, targetHeight, bg);
                return SaveJpegWithQuality(resized, path, Math.Max(1, Math.Min(100, quality)));
            }
            catch { return false; }
            finally { try { resized?.Dispose(); } catch { } }
        }

        private static ImageCodecInfo GetJpegEncoder()
        {
            try
            {
                var codecs = ImageCodecInfo.GetImageEncoders();
                foreach (var c in codecs)
                {
                    if (c.MimeType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase))
                        return c;
                }
            }
            catch { }
            return null;
        }
    }
}
