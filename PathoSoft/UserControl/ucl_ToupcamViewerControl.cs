using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;
using PathoSoft.Helpers;

namespace PathoSoft
{
    // A standalone UserControl to connect, preview and capture images from Toupcam
    // No patient/annotation/business logic
    public partial class ucl_ToupcamViewerControl : UserControl
    {
        private enum PreviewScaleMode
        {
            Fit,        // keep aspect, letterbox (current old behavior)
            Fill,       // keep aspect, cover control (crop overflow) => avoids black bars
            Stretch,    // distort to fill
            Original    // no scale, top-left
        }

        [Browsable(true), Category("Display"), Description("Preview scaling mode"), DefaultValue(PreviewScaleMode.Fill)]
        private PreviewScaleMode PreviewMode { get; set; } = PreviewScaleMode.Fill;

        private Toupcam camera;
        private readonly List<Toupcam.DeviceV2> cameraDevices = new List<Toupcam.DeviceV2>();
        private bool isConnected;

        private Bitmap bmp_;
        private readonly object bmp_lock_ = new object();
        private int lastInvalidateTick_ = 0;
        private const int PreviewThrottleMs_ = 33; // ~30 fps

        private readonly AutoResetEvent stillWait_ = new AutoResetEvent(false);
        private readonly object stillLock_ = new object();
        private Bitmap lastStillBmp_;

        // Image settings (ported from FrmChupHinhToupCam ToolStrip menu functionality)
        private struct ImageAdjustments
        {
            public int Saturation;
            public int Brightness;
            public int Contrast;
            public int Gamma;
        }
        private ImageAdjustments imgAdj_ = new ImageAdjustments
        {
            Saturation = 128,
            Brightness = 0,
            Contrast = 0,
            Gamma = 100
        };

        // Save options
        [Browsable(true), Category("Save"), Description("Target width when saving resized JPEG"), DefaultValue(1000)]
        public int SaveTargetWidth { get; set; } = 1000;

        [Browsable(true), Category("Save"), Description("Target height when saving resized JPEG"), DefaultValue(800)]
        public int SaveTargetHeight { get; set; } = 800;

        [Browsable(true), Category("Save"), Description("JPEG quality (1-100) when saving resized image"), DefaultValue(80L)]
        public long SaveJpegQuality { get; set; } = 80;

        public bool IsConnected => isConnected;
        public Bitmap LastCapturedImage { get; private set; }

        // Allow host to set/get image adjustments programmatically
        [Browsable(true), Category("Camera"), Description("Saturation value for camera (Toupcam range)")]
        public int Saturation
        {
            get => imgAdj_.Saturation;
            set { imgAdj_.Saturation = value; ApplyImageAdjustmentsToCamera(); }
        }
        [Browsable(true), Category("Camera"), Description("Brightness value for camera (Toupcam range)")]
        public int Brightness
        {
            get => imgAdj_.Brightness;
            set { imgAdj_.Brightness = value; ApplyImageAdjustmentsToCamera(); }
        }
        [Browsable(true), Category("Camera"), Description("Contrast value for camera (Toupcam range)")]
        public int Contrast
        {
            get => imgAdj_.Contrast;
            set { imgAdj_.Contrast = value; ApplyImageAdjustmentsToCamera(); }
        }
        [Browsable(true), Category("Camera"), Description("Gamma value for camera (Toupcam range)")]
        public int Gamma
        {
            get => imgAdj_.Gamma;
            set { imgAdj_.Gamma = value; ApplyImageAdjustmentsToCamera(); }
        }

        public event EventHandler<EventArgs> Connected;
        public event EventHandler<EventArgs> Disconnected;
        public event EventHandler<BitmapCapturedEventArgs> ImageCaptured;
        public event EventHandler<string> ErrorOccurred;

        public ucl_ToupcamViewerControl()
        {
            InitializeComponent();
            // Ensure disconnect when handle destroyed (design-mode safe)
            this.HandleDestroyed += (s, e) =>
            {
                if (!this.RecreatingHandle)
                {
                    try { DisconnectInternal(); } catch { }
                }
            };
            RefreshCameraList();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { DisconnectInternal(); } catch { }

                lock (bmp_lock_)
                {
                    bmp_?.Dispose();
                    bmp_ = null;
                }

                try { stillWait_?.Set(); } catch { }
                try { stillWait_?.Dispose(); } catch { }

                try { LastCapturedImage?.Dispose(); } catch { }
                LastCapturedImage = null;

                lock (stillLock_)
                {
                    try { lastStillBmp_?.Dispose(); } catch { }
                    lastStillBmp_ = null;
                }

                try { components?.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }

        private void SetStatus(string text)
        {
            try
            {
                if (lblStatus.InvokeRequired)
                {
                    lblStatus.BeginInvoke((Action)(() => lblStatus.Text = text));
                }
                else
                {
                    lblStatus.Text = text;
                }
            }
            catch { }
        }

        public void RefreshCameraList()
        {
            try
            {
                cboCamera.Items.Clear();
                cameraDevices.Clear();
                var devs = Toupcam.EnumV2();
                if (devs != null)
                {
                    foreach (var d in devs)
                    {
                        cameraDevices.Add(d);
                        cboCamera.Items.Add(d.displayname);
                    }
                    if (cboCamera.Items.Count > 0)
                    {
                        cboCamera.SelectedIndex = 0;
                    }
                }
                UpdateUiState();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                SetStatus($"Error: {ex.Message}");
            }
        }

        private void UpdateUiState()
        {
            btnConnect.Text = isConnected ? "Disconnect" : "Connect";
            cboCamera.Enabled = !isConnected;
            btnRefresh.Enabled = !isConnected;
            // No Snap button in the control UI; host forms call Capture APIs directly
        }

        private void ToggleConnect()
        {
            if (!isConnected)
            {
                ConnectSelected();
            }
            else
            {
                DisconnectInternal();
            }
        }

        private void ConnectSelected()
        {
            try
            {
                if (cboCamera.SelectedIndex < 0 || cboCamera.SelectedIndex >= cameraDevices.Count)
                {
                    SetStatus("Select a camera");
                    return;
                }
                var dev = cameraDevices[cboCamera.SelectedIndex];

                // Ensure previous camera closed (defensive)
                try { camera?.Close(); } catch { }
                camera = null;

                camera = Toupcam.Open(dev.id);
                if (camera == null)
                {
                    throw new InvalidOperationException("Cannot open camera");
                }

                lock (bmp_lock_)
                {
                    bmp_?.Dispose();
                    bmp_ = null;
                }
                lastInvalidateTick_ = 0;

                camera.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(Camera_EventCallback));
                isConnected = true;
                SetStatus("Connected");
                UpdateUiState();
                ApplyImageAdjustmentsToCamera(); // apply current settings
                Connected?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                try { camera?.Close(); } catch { }
                camera = null;
                isConnected = false;
                UpdateUiState();
                ErrorOccurred?.Invoke(this, ex.Message);
                SetStatus($"Connect error: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            DisconnectInternal();
        }

        private void DisconnectInternal()
        {
            try
            {
                camera?.Close();
            }
            catch { }
            finally
            {
                camera = null;
                isConnected = false;
                UpdateUiState();
                SetStatus("Disconnected");
                Disconnected?.Invoke(this, EventArgs.Empty);
            }

            // Release preview bitmap
            lock (bmp_lock_)
            {
                if (bmp_ != null)
                {
                    try { bmp_.Dispose(); } catch { }
                    bmp_ = null;
                }
            }

            // Release last still image and last captured
            lock (stillLock_)
            {
                if (lastStillBmp_ != null)
                {
                    try { lastStillBmp_.Dispose(); } catch { }
                    lastStillBmp_ = null;
                }
            }
            if (LastCapturedImage != null)
            {
                try { LastCapturedImage.Dispose(); } catch { }
                LastCapturedImage = null;
            }

            try { pbPreview?.Invalidate(); } catch { }
        }

        private void Camera_EventCallback(Toupcam.eEVENT evt)
        {
            if (evt == Toupcam.eEVENT.EVENT_IMAGE)
            {
                int w, h;
                camera.get_Size(out w, out h);
                if (w <= 0 || h <= 0) return;

                lock (bmp_lock_)
                {
                    if (bmp_ == null || bmp_.Width != w || bmp_.Height != h)
                    {
                        bmp_?.Dispose();
                        bmp_ = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                    }
                    var data = bmp_.LockBits(new Rectangle(0, 0, bmp_.Width, bmp_.Height), ImageLockMode.WriteOnly, bmp_.PixelFormat);
                    uint oW, oH;
                    camera.PullImage(data.Scan0, 24, out oW, out oH);
                    bmp_.UnlockBits(data);
                }

                int now = Environment.TickCount;
                if (now - lastInvalidateTick_ >= PreviewThrottleMs_)
                {
                    lastInvalidateTick_ = now;
                    try
                    {
                        pbPreview.BeginInvoke((Action)(() => pbPreview.Invalidate()));
                    }
                    catch { }
                }
            }
            else if (evt == Toupcam.eEVENT.EVENT_STILLIMAGE)
            {
                try
                {
                    Toupcam.FrameInfoV4 info = new Toupcam.FrameInfoV4();
                    if (camera.PullImage(IntPtr.Zero, 1, 24, 0, out info))
                    {
                        var sbmp = new Bitmap((int)info.v3.width, (int)info.v3.height, PixelFormat.Format24bppRgb);
                        BitmapData bd = null;
                        bool ok = false;
                        try
                        {
                            bd = sbmp.LockBits(new Rectangle(0, 0, sbmp.Width, sbmp.Height), ImageLockMode.WriteOnly, sbmp.PixelFormat);
                            ok = camera.PullImage(bd.Scan0, 1, 24, bd.Stride, out info);
                        }
                        finally
                        {
                            if (bd != null) sbmp.UnlockBits(bd);
                        }
                        if (ok)
                        {
                            lock (stillLock_)
                            {
                                lastStillBmp_?.Dispose();
                                lastStillBmp_ = sbmp; // transfer ownership
                                sbmp = null;
                            }
                        }
                        if (sbmp != null)
                        {
                            try { sbmp.Dispose(); } catch { }
                        }
                    }
                }
                catch { }
                finally
                {
                    try { stillWait_.Set(); } catch { }
                }
            }
        }

        private void pbPreview_Paint(object sender, PaintEventArgs e)
        {
            Bitmap b = null;
            lock (bmp_lock_)
            {
                if (bmp_ != null)
                {
                    try { b = (Bitmap)bmp_.Clone(); } catch { }
                }
            }
            if (b == null) return;

            try
            {
                switch (PreviewMode)
                {
                    case PreviewScaleMode.Original:
                        e.Graphics.DrawImage(b, 0, 0);
                        break;
                    case PreviewScaleMode.Stretch:
                        e.Graphics.DrawImage(b, new Rectangle(0, 0, pbPreview.ClientSize.Width, pbPreview.ClientSize.Height));
                        break;
                    case PreviewScaleMode.Fill:
                        DrawFill(b, e.Graphics, pbPreview.ClientSize);
                        break;
                    case PreviewScaleMode.Fit:
                    default:
                        var rc = GetDestRectFit(b.Width, b.Height, pbPreview.ClientSize);
                        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                        e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                        e.Graphics.DrawImage(b, rc);
                        break;
                }
            }
            finally
            {
                try { b.Dispose(); } catch { }
            }
        }

        private static Rectangle GetDestRectFit(int imgW, int imgH, Size client)
        {
            if (imgW <= 0 || imgH <= 0 || client.Width <= 0 || client.Height <= 0) return Rectangle.Empty;
            float imageAspect = (float)imgW / imgH;
            float controlAspect = (float)client.Width / client.Height;
            int width, height, xOff, yOff;
            if (imageAspect > controlAspect)
            {
                width = client.Width;
                height = (int)Math.Round(width / imageAspect);
                xOff = 0;
                yOff = (client.Height - height) / 2;
            }
            else
            {
                height = client.Height;
                width = (int)Math.Round(height * imageAspect);
                xOff = (client.Width - width) / 2;
                yOff = 0;
            }
            return new Rectangle(xOff, yOff, width, height);
        }

        private static void DrawFill(Bitmap src, Graphics g, Size client)
        {
            if (src.Width <= 0 || src.Height <= 0 || client.Width <= 0 || client.Height <= 0) return;
            float scale = Math.Max((float)client.Width / src.Width, (float)client.Height / src.Height);
            int drawW = (int)Math.Ceiling(src.Width * scale);
            int drawH = (int)Math.Ceiling(src.Height * scale);
            int x = (client.Width - drawW) / 2;
            int y = (client.Height - drawH) / 2;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.DrawImage(src, new Rectangle(x, y, drawW, drawH)); // cropped by clip region
        }

        // Capture a still image; returns a new Bitmap you own (dispose when done)
        public Bitmap Snap(int timeoutMs = 5000)
        {
            if (camera == null || !isConnected)
            {
                throw new InvalidOperationException("Camera is not connected");
            }

            uint stillIndex = 0;
            if (camera.StillResolutionNumber > 0)
            {
                if (stillIndex >= camera.StillResolutionNumber)
                    stillIndex = camera.StillResolutionNumber - 1;

                lock (stillLock_)
                {
                    lastStillBmp_?.Dispose();
                    lastStillBmp_ = null;
                }
                stillWait_.Reset();
                if (!camera.Snap(stillIndex))
                {
                    throw new InvalidOperationException("Cannot trigger still image");
                }
                if (!stillWait_.WaitOne(timeoutMs))
                {
                    throw new TimeoutException("Timeout waiting for still image");
                }
                Bitmap captured = null;
                lock (stillLock_)
                {
                    if (lastStillBmp_ != null)
                    {
                        captured = lastStillBmp_;
                        lastStillBmp_ = null; // transfer ownership
                    }
                }
                if (captured == null)
                {
                    throw new InvalidOperationException("No still image received");
                }
                return captured; // caller owns
            }
            else
            {
                // Fallback: pull the current frame
                int w, h;
                camera.get_Size(out w, out h);
                if (w <= 0 || h <= 0) throw new InvalidOperationException("Invalid frame size");
                var b = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                uint oW, oH;
                bool ok = camera.PullImage(data.Scan0, 24, out oW, out oH);
                b.UnlockBits(data);
                if (!ok)
                {
                    throw new InvalidOperationException("Cannot pull image");
                }
                return b; // caller owns
            }
        }

        // Public API for host forms: capture, RESIZE, update LastCapturedImage, raise ImageCaptured
        public Bitmap CaptureAndNotify(int timeoutMs = 5000)
        {
            try
            {
                var original = Snap(timeoutMs);
                Bitmap resized = null;
                try
                {
                    // Resize to configured size for consistent storage/memory
                    resized = ImageHelper.ResizeToCanvas(original, SaveTargetWidth, SaveTargetHeight, Color.Black);
                }
                finally
                {
                    try { original.Dispose(); } catch { }
                }

                var old = LastCapturedImage;
                LastCapturedImage = resized; // retain resized instance

                // Notify with a clone to avoid ownership conflicts
                Bitmap eventCopy = null;
                try { eventCopy = (Bitmap)resized.Clone(); } catch { }
                if (eventCopy != null)
                {
                    try { ImageCaptured?.Invoke(this, new BitmapCapturedEventArgs(eventCopy)); }
                    catch { try { eventCopy.Dispose(); } catch { } }
                }

                if (old != null)
                {
                    try { old.Dispose(); } catch { }
                }

                // Return a clone so caller owns independent instance of the resized image
                try { return (Bitmap)resized.Clone(); } catch { return resized; }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
                SetStatus($"Snap error: {ex.Message}");
                throw;
            }
        }

        // Overload: capture, resize as above, and save JPEG with configured quality
        public Bitmap CaptureAndNotify(string savePath, int timeoutMs = 5000)
        {
            var bmp = CaptureAndNotify(timeoutMs); // resized clone for caller
            try
            {
                // Ensure directory exists
                try
                {
                    var dir = System.IO.Path.GetDirectoryName(savePath);
                    if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                        System.IO.Directory.CreateDirectory(dir);
                }
                catch { }

                // Save JPEG with configured quality (no additional resize)
                ImageHelper.SaveJpegWithQuality(bmp, savePath, Math.Max(1, Math.Min(100, SaveJpegQuality)));
            }
            catch { }
            return bmp;
        }

        // Optional helper to save last captured image (original size/format)
        public void SaveLastCaptured(string path, ImageFormat format = null)
        {
            if (LastCapturedImage == null) throw new InvalidOperationException("No captured image");
            format = format ?? ImageFormat.Jpeg;
            LastCapturedImage.Save(path, format);
        }

        // New: Save last captured image resized using configured properties
        public bool SaveLastCapturedResized(string path)
        {
            if (LastCapturedImage == null) throw new InvalidOperationException("No captured image");
            try
            {
                return ImageHelper.SaveResizedJpeg(LastCapturedImage, path, SaveTargetWidth, SaveTargetHeight, SaveJpegQuality, null);
            }
            catch { return false; }
        }

        // Also keep parameterized overload if callers want custom sizes
        public bool SaveLastCapturedResized(string path, int targetWidth, int targetHeight, long quality, Color? background = null)
        {
            if (LastCapturedImage == null) throw new InvalidOperationException("No captured image");
            try
            {
                return ImageHelper.SaveResizedJpeg(LastCapturedImage, path, targetWidth, targetHeight, quality, background);
            }
            catch { return false; }
        }

        // Open settings dialog similar to FrmChupHinhToupCam ToolStrip "Cài đặt hình ảnh..."
        public void OpenImageSettingsDialog()
        {
            ShowImageSettingsDialog();
        }

        private void ShowImageSettingsDialog()
        {
            using (var f = new Form())
            using (var lblSat = new Label())
            using (var tbSat = new TrackBar())
            using (var lblBri = new Label())
            using (var tbBri = new TrackBar())
            using (var lblCon = new Label())
            using (var tbCon = new TrackBar())
            using (var lblGam = new Label())
            using (var tbGam = new TrackBar())
            using (var btnOk = new Button())
            using (var btnCancel = new Button())
            {
                // Ensure Unicode-safe rendering with a font that supports Vietnamese
                f.AutoScaleMode = AutoScaleMode.Font;
                f.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
                f.Text = "Cài đặt hình ảnh";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MinimizeBox = false;
                f.MaximizeBox = false;
                f.ShowInTaskbar = false;
                f.ClientSize = new Size(420, 300);

                // Labels use GDI+ text rendering to avoid legacy GDI issues with Unicode on some systems
                lblSat.UseCompatibleTextRendering = true;
                lblBri.UseCompatibleTextRendering = true;
                lblCon.UseCompatibleTextRendering = true;
                lblGam.UseCompatibleTextRendering = true;

                int xLabel = 10;
                int xBar = 120;
                int y = 15;
                int dy = 55;
                int wBar = 260;
                lblSat.Text = "Saturation";
                lblSat.SetBounds(xLabel, y, 100, 22);
                tbSat.SetBounds(xBar, y - 5, wBar, 40);
                tbSat.TickFrequency = 16;
                y += dy;
                lblBri.Text = "Brightness";
                lblBri.SetBounds(xLabel, y, 100, 22);
                tbBri.SetBounds(xBar, y - 5, wBar, 40);
                tbBri.TickFrequency = 16;
                y += dy;
                lblCon.Text = "Contrast";
                lblCon.SetBounds(xLabel, y, 100, 22);
                tbCon.SetBounds(xBar, y - 5, wBar, 40);
                tbCon.TickFrequency = 16;
                y += dy;
                lblGam.Text = "Gamma";
                lblGam.SetBounds(xLabel, y, 100, 22);
                tbGam.SetBounds(xBar, y - 5, wBar, 40);
                tbGam.TickFrequency = 10;
                y += dy;
                btnOk.Text = "OK";
                btnOk.SetBounds(220, y, 80, 28);
                btnCancel.Text = "Hủy"; // Vietnamese text
                btnCancel.SetBounds(310, y, 80, 28);
                f.Controls.AddRange(new Control[] { lblSat, tbSat, lblBri, tbBri, lblCon, tbCon, lblGam, tbGam, btnOk, btnCancel });

                try { tbSat.Minimum = Toupcam.SATURATION_MIN; tbSat.Maximum = Toupcam.SATURATION_MAX; }
                catch { tbSat.Minimum = 0; tbSat.Maximum = 255; }
                try { tbBri.Minimum = Toupcam.BRIGHTNESS_MIN; tbBri.Maximum = Toupcam.BRIGHTNESS_MAX; }
                catch { tbBri.Minimum = -64; tbBri.Maximum = 64; }
                try { tbCon.Minimum = Toupcam.CONTRAST_MIN; tbCon.Maximum = Toupcam.CONTRAST_MAX; }
                catch { tbCon.Minimum = -100; tbCon.Maximum = 100; }
                try { tbGam.Minimum = Toupcam.GAMMA_MIN; tbGam.Maximum = Toupcam.GAMMA_MAX; }
                catch { tbGam.Minimum = 20; tbGam.Maximum = 180; }

                tbSat.Value = Clamp(imgAdj_.Saturation, tbSat.Minimum, tbSat.Maximum);
                tbBri.Value = Clamp(imgAdj_.Brightness, tbBri.Minimum, tbBri.Maximum);
                tbCon.Value = Clamp(imgAdj_.Contrast, tbCon.Minimum, tbCon.Maximum);
                tbGam.Value = Clamp(imgAdj_.Gamma, tbGam.Minimum, tbGam.Maximum);

                btnOk.DialogResult = DialogResult.OK;
                btnCancel.DialogResult = DialogResult.Cancel;
                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;

                EventHandler applyLive = (s, e) =>
                {
                    imgAdj_.Saturation = tbSat.Value;
                    imgAdj_.Brightness = tbBri.Value;
                    imgAdj_.Contrast = tbCon.Value;
                    imgAdj_.Gamma = tbGam.Value;
                    ApplyImageAdjustmentsToCamera();
                };
                tbSat.Scroll += applyLive;
                tbBri.Scroll += applyLive;
                tbCon.Scroll += applyLive;
                tbGam.Scroll += applyLive;

                if (f.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    imgAdj_.Saturation = tbSat.Value;
                    imgAdj_.Brightness = tbBri.Value;
                    imgAdj_.Contrast = tbCon.Value;
                    imgAdj_.Gamma = tbGam.Value;
                    ApplyImageAdjustmentsToCamera();
                }
            }
        }

        private void ApplyImageAdjustmentsToCamera()
        {
            if (camera == null || !isConnected) return;
            try { camera.put_Saturation(Clamp(imgAdj_.Saturation, Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX)); } catch { }
            try { camera.put_Brightness(Clamp(imgAdj_.Brightness, Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX)); } catch { }
            try { camera.put_Contrast(Clamp(imgAdj_.Contrast, Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX)); } catch { }
            try { camera.put_Gamma(Clamp(imgAdj_.Gamma, Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX)); } catch { }
        }

        private static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        // Event handlers wired in Designer
        private void btnRefresh_Click(object sender, EventArgs e) => RefreshCameraList();
        private void btnConnect_Click(object sender, EventArgs e) => ToggleConnect();
        private void miImageSettings_Click(object sender, EventArgs e) => OpenImageSettingsDialog();
    }

    public sealed class BitmapCapturedEventArgs : EventArgs
    {
        public BitmapCapturedEventArgs(Bitmap bmp)
        {
            Image = bmp;
        }
        public Bitmap Image { get; }
    }
}
