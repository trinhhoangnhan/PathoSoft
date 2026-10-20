using DevExpress.Data.Camera;
using DevExpress.XtraEditors.Camera;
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
    public partial class uct_ChupHinhDev : UserControl
    {
        private bool isStarting = false;
        private bool isConnected = false;

        public event EventHandler<Image> SnapshotCaptured;
        public event EventHandler CameraConnected;
        public event EventHandler CameraDisconnected;

        public bool IsConnected
        {
            get { return isConnected; }
        }

        public string SelectedCameraName
        {
            get { return cboCamera.SelectedItem == null ? string.Empty : cboCamera.SelectedItem.ToString(); }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && cboCamera.Items.Contains(value))
                {
                    cboCamera.SelectedItem = value;
                }
            }
        }

        public uct_ChupHinhDev()
        {
            InitializeComponent();
        }

        public void RefreshCameraList()
        {
            string currentCameraName = SelectedCameraName;

            cboCamera.BeginUpdate();
            try
            {
                cboCamera.Items.Clear();
                var devices = CameraControl.GetDevices();

                foreach (var device in devices)
                {
                    cboCamera.Items.Add(device.Name);
                }

                if (cboCamera.Items.Count == 0)
                {
                    SetStatus("Không tìm thấy camera", false);
                    btnConnect.Enabled = false;
                    return;
                }

                btnConnect.Enabled = true;

                if (!string.IsNullOrWhiteSpace(currentCameraName) && cboCamera.Items.Contains(currentCameraName))
                {
                    cboCamera.SelectedItem = currentCameraName;
                }
                else
                {
                    cboCamera.SelectedIndex = 0;
                }

                SetStatus("Sẵn sàng - chưa kết nối", false);
            }
            finally
            {
                cboCamera.EndUpdate();
            }
        }

        public bool ConnectCamera()
        {
            if (isStarting)
                return false;

            try
            {
                isStarting = true;

                var devices = CameraControl.GetDevices();
                if (devices == null || devices.Count == 0)
                {
                    DisconnectCamera();
                    MessageBox.Show("Không tìm thấy thiết bị camera!", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string selectedCameraName = SelectedCameraName;
                var selectedDevice = devices.FirstOrDefault(d => d.Name == selectedCameraName) ?? devices[0];

                if (cboCamera.Items.Contains(selectedDevice.Name))
                {
                    cboCamera.SelectedItem = selectedDevice.Name;
                }

                if (isConnected)
                {
                    cameraControl.Stop();
                    isConnected = false;
                }

                cameraControl.Device = new CameraDevice(selectedDevice);
                cameraControl.Start();

                isConnected = true;
                btnConnect.Text = "Ngắt kết nối";
                SetStatus("Đã kết nối: " + selectedDevice.Name, true);
                CameraConnected?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (Exception ex)
            {
                isConnected = false;
                btnConnect.Text = "Kết nối";
                SetStatus("Lỗi kết nối camera", false);
                MessageBox.Show("Không thể khởi động luồng video\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            finally
            {
                isStarting = false;
            }
        }

        public void DisconnectCamera()
        {
            try
            {
                if (cameraControl != null)
                {
                    cameraControl.Stop();
                }
            }
            catch
            {
                // Bỏ qua lỗi khi camera đã bị hệ điều hành giải phóng.
            }
            finally
            {
                isConnected = false;
                btnConnect.Text = "Kết nối";
                SetStatus("Đã ngắt kết nối", false);
                CameraDisconnected?.Invoke(this, EventArgs.Empty);
            }
        }

        public Bitmap CaptureImage()
        {
            try
            {
                if (!isConnected)
                {
                    MessageBox.Show("Camera chưa được kết nối. Vui lòng bấm Kết nối trước khi chụp hình.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                Bitmap snapshot = cameraControl.TakeSnapshot();
                if (snapshot != null)
                {
                    SnapshotCaptured?.Invoke(this, snapshot);
                }
                return snapshot;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể chụp hình\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                {
                    Directory.CreateDirectory(folder);
                }

                snapshot.Save(filePath, ImageFormat.Jpeg);
                return File.Exists(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu hình\n" + ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Không thể lưu hình\n" + ex.Message,
                    "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void SetStatus(string message, bool connected)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = connected ? Color.Green : Color.DarkRed;
        }
    }
}
