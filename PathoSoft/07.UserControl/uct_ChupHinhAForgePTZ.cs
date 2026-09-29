using AForge.Video;
using AForge.Video.DirectShow;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Infrastructure;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class uct_ChupHinhAForgePTZ : UserControl
    {
        private FilterInfoCollection _videoDevices;
        private VideoCaptureDevice _videoSource;

        private readonly object _frameLock = new object();
        private Bitmap _currentFrame;

        private bool isStarting = false;
        private bool isConnected = false;
        private string _pendingSelectedCameraName = string.Empty;
        private bool _isInitializingPtz = false;
        private int _imageBrightness = 0;
        private bool _flipVerticalImage = false;

        private PtzPropertyState _panState = new PtzPropertyState(CameraControlProperty.Pan);
        private PtzPropertyState _tiltState = new PtzPropertyState(CameraControlProperty.Tilt);
        private PtzPropertyState _zoomState = new PtzPropertyState(CameraControlProperty.Zoom);
        private PtzPropertyState _focusState = new PtzPropertyState(CameraControlProperty.Focus);

        public event EventHandler<Image> SnapshotCaptured;
        public event EventHandler CameraConnected;
        public event EventHandler CameraDisconnected;

        public bool IsConnected
        {
            get { return isConnected; }
        }

        /// <summary>
        /// Tên camera đang chọn. Giữ cùng tên property với uct_ChupHinhDev để form chính ít phải sửa code.
        /// </summary>
        public string SelectedCameraName
        {
            get
            {
                if (cboCamera.EditValue == null) return string.Empty;
                return Convert.ToString(cboCamera.EditValue);
            }
            set
            {
                _pendingSelectedCameraName = value ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(_pendingSelectedCameraName)
                    && cboCamera.Properties.Items.Contains(_pendingSelectedCameraName))
                {
                    cboCamera.EditValue = _pendingSelectedCameraName;
                }
            }
        }

        /// <summary>
        /// Cho phép form cha lấy tên camera đang kết nối thực tế.
        /// </summary>
        public string ConnectedCameraName { get; private set; }

        /// <summary>
        /// Độ sáng áp dụng vào ảnh preview và ảnh chụp.
        /// Giá trị từ -100 đến 100. 0 = không chỉnh.
        /// Đây là xử lý trên Bitmap, không phụ thuộc driver camera.
        /// </summary>
        public int ImageBrightness
        {
            get { return _imageBrightness; }
            set { _imageBrightness = ClampImageBrightness(value); }
        }

        /// <summary>
        /// Lật dọc ảnh preview và ảnh chụp.
        /// Dùng RotateFlip trên Bitmap đã clone sẵn để hạn chế ảnh hưởng hiệu năng.
        /// </summary>
        public bool FlipVerticalImage
        {
            get { return _flipVerticalImage; }
            set { _flipVerticalImage = value; }
        }

        public uct_ChupHinhAForgePTZ()
        {
            InitializeComponent();
        }

        public void RefreshCameraList()
        {
            string currentCameraName = SelectedCameraName;
            if (string.IsNullOrWhiteSpace(currentCameraName))
                currentCameraName = _pendingSelectedCameraName;

            cboCamera.Properties.Items.BeginUpdate();
            try
            {
                cboCamera.Properties.Items.Clear();
                _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                foreach (FilterInfo device in _videoDevices)
                {
                    cboCamera.Properties.Items.Add(device.Name);
                }

                if (cboCamera.Properties.Items.Count == 0)
                {
                    SetStatus("Không tìm thấy camera", false);
                    btnConnect.Enabled = false;
                    SetPtzEnabled(false);
                    return;
                }

                btnConnect.Enabled = true;

                if (!string.IsNullOrWhiteSpace(currentCameraName)
                    && cboCamera.Properties.Items.Contains(currentCameraName))
                {
                    cboCamera.EditValue = currentCameraName;
                }
                else
                {
                    string logitechName = FindPreferredCameraName();
                    cboCamera.EditValue = !string.IsNullOrWhiteSpace(logitechName)
                        ? logitechName
                        : cboCamera.Properties.Items[0].ToString();
                }

                SetStatus("Sẵn sàng - chưa kết nối", false);
            }
            finally
            {
                cboCamera.Properties.Items.EndUpdate();
            }
        }

        public bool ConnectCamera()
        {
            if (isStarting)
                return false;

            try
            {
                isStarting = true;

                if (_videoDevices == null || _videoDevices.Count == 0)
                    RefreshCameraList();

                if (_videoDevices == null || _videoDevices.Count == 0)
                {
                    DisconnectCamera();
                    XtraMessageBox.Show(this, "Không tìm thấy thiết bị camera!", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string selectedCameraName = SelectedCameraName;
                FilterInfo selectedDevice = FindDeviceByName(selectedCameraName) ?? _videoDevices[0];

                if (cboCamera.Properties.Items.Contains(selectedDevice.Name))
                    cboCamera.EditValue = selectedDevice.Name;

                DisconnectCamera(false);

                _videoSource = new VideoCaptureDevice(selectedDevice.MonikerString);
                SelectBestResolution(_videoSource);

                _videoSource.NewFrame += VideoSource_NewFrame;
                _videoSource.Start();

                isConnected = true;
                ConnectedCameraName = selectedDevice.Name;
                btnConnect.Text = "Ngắt kết nối";
                SetStatus("Đã kết nối: " + selectedDevice.Name, true);

                InitPtzRanges();
                CameraConnected?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (Exception ex)
            {
                isConnected = false;
                btnConnect.Text = "Kết nối";
                SetStatus("Lỗi kết nối camera", false);
                SetPtzEnabled(false);
                XtraMessageBox.Show(this, "Không thể khởi động luồng video\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                isStarting = false;
            }
        }

        public void DisconnectCamera()
        {
            DisconnectCamera(true);
        }

        private void DisconnectCamera(bool raiseEvent)
        {
            try
            {
                if (_videoSource != null)
                {
                    _videoSource.NewFrame -= VideoSource_NewFrame;

                    if (_videoSource.IsRunning)
                    {
                        _videoSource.SignalToStop();
                        _videoSource.WaitForStop();
                    }

                    _videoSource = null;
                }
            }
            catch
            {
                // Bỏ qua lỗi khi camera đã được Windows giải phóng.
            }
            finally
            {
                lock (_frameLock)
                {
                    if (_currentFrame != null)
                    {
                        _currentFrame.Dispose();
                        _currentFrame = null;
                    }
                }

                if (picPreview.Image != null)
                {
                    Image oldImage = picPreview.Image;
                    picPreview.Image = null;
                    oldImage.Dispose();
                }

                isConnected = false;
                ConnectedCameraName = string.Empty;
                btnConnect.Text = "Kết nối";
                SetStatus("Đã ngắt kết nối", false);
                SetPtzEnabled(false);

                if (raiseEvent)
                    CameraDisconnected?.Invoke(this, EventArgs.Empty);
            }
        }

        public Bitmap CaptureImage()
        {
            try
            {
                if (!isConnected)
                {
                    XtraMessageBox.Show(this, "Camera chưa được kết nối. Vui lòng bấm Kết nối trước khi chụp hình.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                Bitmap snapshot = null;
                lock (_frameLock)
                {
                    if (_currentFrame != null)
                        snapshot = (Bitmap)_currentFrame.Clone();
                }

                if (snapshot != null)
                {
                    snapshot = ApplyImageTransforms(snapshot);

                    SnapshotCaptured?.Invoke(this, snapshot);
                }

                return snapshot;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể chụp hình\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public bool SaveSnapshot(string filePath)
        {
            Bitmap snapshot = null;
            try
            {
                snapshot = CaptureImage();
                if (snapshot == null)
                    return false;

                string folder = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                snapshot.Save(filePath, ImageFormat.Jpeg);
                return File.Exists(filePath);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể lưu hình\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (snapshot != null)
                    snapshot.Dispose();
            }
        }

        public bool SaveSnapshot(ImageStorageSettingDTO setting, DateTime imageDate,
            string fileName, out string savedPath)
        {
            savedPath = string.Empty;
            try
            {
                string filePath = ImageStorageService.EnsureStorageFilePath(
                    setting, imageDate, fileName);
                if (!SaveSnapshot(filePath)) return false;

                savedPath = filePath;
                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không thể lưu hình\n" + ex.Message,
                    "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Gắn cụm nút PTZ ra panel ngoài, ví dụ: pnlDieuKienCamera trên frmTech_1_MoTaDaiThe.
        /// Khi gọi hàm này, panel PTZ nội bộ của control sẽ được ẩn để tránh trùng giao diện.
        /// </summary>
        public void AttachPtzPanel(Control hostPanel)
        {
            if (hostPanel == null) return;

            pnlPtzInternal.Visible = false;
            hostPanel.Controls.Clear();
            BuildPtzControls(hostPanel);
            SetPtzEnabled(isConnected);
            SyncPtzUiValues();
        }

        /// <summary>
        /// Nếu muốn test usercontrol độc lập thì giữ panel PTZ nội bộ.
        /// </summary>
        public void UseInternalPtzPanel()
        {
            pnlPtzInternal.Visible = true;
            pnlPtzInternal.Controls.Clear();
            BuildPtzControls(pnlPtzInternal);
            SetPtzEnabled(isConnected);
            SyncPtzUiValues();
        }

        private void uct_ChupHinhAForgePTZ_Load(object sender, EventArgs e)
        {
            UseInternalPtzPanel();
            RefreshCameraList();
        }

        private void uct_ChupHinhAForgePTZ_Disposed(object sender, EventArgs e)
        {
            DisconnectCamera(false);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (isConnected)
                DisconnectCamera();

            RefreshCameraList();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (isConnected)
                DisconnectCamera();
            else
                ConnectCamera();
        }

        private void cboCamera_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isStarting) return;
            _pendingSelectedCameraName = SelectedCameraName;
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frameForPreview = null;
            try
            {
                using (Bitmap frame = (Bitmap)eventArgs.Frame.Clone())
                {
                    lock (_frameLock)
                    {
                        if (_currentFrame != null)
                            _currentFrame.Dispose();
                        _currentFrame = (Bitmap)frame.Clone();
                    }

                    frameForPreview = (Bitmap)frame.Clone();
                }

                if (picPreview.IsDisposed)
                {
                    if (frameForPreview != null) frameForPreview.Dispose();
                    return;
                }

                frameForPreview = ApplyImageTransforms(frameForPreview);

                if (picPreview.InvokeRequired)
                {
                    picPreview.BeginInvoke(new Action<Bitmap>(SetPreviewImage), frameForPreview);
                }
                else
                {
                    SetPreviewImage(frameForPreview);
                }
            }
            catch
            {
                if (frameForPreview != null)
                    frameForPreview.Dispose();
            }
        }

        private void SetPreviewImage(Bitmap frame)
        {
            if (frame == null) return;

            Image oldImage = picPreview.Image;
            picPreview.Image = frame;
            if (oldImage != null)
                oldImage.Dispose();
        }

        private void SelectBestResolution(VideoCaptureDevice source)
        {
            if (source == null || source.VideoCapabilities == null || source.VideoCapabilities.Length == 0)
                return;

            // Ưu tiên Full HD 1920x1080, nếu không có thì lấy độ phân giải lớn nhất.
            var fullHd = source.VideoCapabilities
                .FirstOrDefault(x => x.FrameSize.Width == 1920 && x.FrameSize.Height == 1080);

            if (fullHd != null)
            {
                source.VideoResolution = fullHd;
                return;
            }

            var best = source.VideoCapabilities
                .OrderByDescending(x => x.FrameSize.Width * x.FrameSize.Height)
                .FirstOrDefault();

            if (best != null)
                source.VideoResolution = best;
        }

        private FilterInfo FindDeviceByName(string cameraName)
        {
            if (_videoDevices == null || _videoDevices.Count == 0)
                return null;

            if (string.IsNullOrWhiteSpace(cameraName))
                return null;

            foreach (FilterInfo device in _videoDevices)
            {
                if (string.Equals(device.Name, cameraName, StringComparison.OrdinalIgnoreCase))
                    return device;
            }

            return null;
        }

        private string FindPreferredCameraName()
        {
            if (_videoDevices == null || _videoDevices.Count == 0)
                return string.Empty;

            foreach (FilterInfo device in _videoDevices)
            {
                string name = device.Name ?? string.Empty;
                if (name.IndexOf("Logitech", StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("PTZ", StringComparison.OrdinalIgnoreCase) >= 0)
                    return device.Name;
            }

            return string.Empty;
        }

        internal void SetImageBrightnessFromPtzPanel(int value)
        {
            ImageBrightness = value;
        }

        internal void SetFlipVerticalFromPtzPanel(bool enabled)
        {
            FlipVerticalImage = enabled;
        }

        private int ClampImageBrightness(int value)
        {
            if (value < -100) return -100;
            if (value > 100) return 100;
            return value;
        }

        private Bitmap ApplyImageTransforms(Bitmap source)
        {
            if (source == null) return null;

            Bitmap result = ApplyBrightness(source, ImageBrightness);
            if (!object.ReferenceEquals(result, source))
                source.Dispose();

            // Lật dọc chỉ chạy khi người dùng bật. RotateFlip xử lý in-place trên Bitmap hiện có,
            // không tạo thêm Bitmap mới nên nhẹ hơn so với tự duyệt pixel từng frame.
            if (FlipVerticalImage && result != null)
                result.RotateFlip(RotateFlipType.RotateNoneFlipY);

            return result;
        }

        private Bitmap ApplyBrightness(Bitmap source, int brightness)
        {
            if (source == null) return null;
            brightness = ClampImageBrightness(brightness);

            if (brightness == 0)
                return source;

            float b = brightness / 100f;
            Bitmap result = new Bitmap(source.Width, source.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            result.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            using (Graphics g = Graphics.FromImage(result))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                ColorMatrix matrix = new ColorMatrix(new float[][]
                {
                    new float[] {1, 0, 0, 0, 0},
                    new float[] {0, 1, 0, 0, 0},
                    new float[] {0, 0, 1, 0, 0},
                    new float[] {0, 0, 0, 1, 0},
                    new float[] {b, b, b, 0, 1}
                });

                attributes.SetColorMatrix(matrix);
                g.DrawImage(
                    source,
                    new Rectangle(0, 0, result.Width, result.Height),
                    0,
                    0,
                    source.Width,
                    source.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }

            return result;
        }

        private void SetStatus(string message, bool connected)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = connected ? Color.Green : Color.DarkRed;
        }
    }
}
