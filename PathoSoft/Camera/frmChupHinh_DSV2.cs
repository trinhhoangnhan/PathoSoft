// frmChupHinh_DSV2.cs - Cập nhật để xóa txtdosang và lưu độ phân giải
using BUS;
using DevExpress.Data.Camera;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Camera;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmChupHinh_DSV2 : DevExpress.XtraEditors.XtraForm
    {
        public frmChupHinh_DSV2()
        {
            InitializeComponent();
        }
        public frmChupHinh_DSV2(string _sotieuban, int _isCl)
        {
            InitializeComponent();
            sotieuban = _sotieuban;
            isCl = _isCl;
        }

        private string pathTemp = "";
        public string sThuGoc = "";
        private Bitmap bmHinh1 = null;
        private Bitmap bmHinh2 = null;
        public string sotieuban = "";
        public string DVuCode = "";
        public string sophieu = "";
        public int isCl = 0;
        private int flag = 0;
        private int[] isImg = new int[4] { 0, 0, 0, 0 };
        public delegate void DelegeChupH(object sender, object data);
        public event DelegeChupH thoatEven;

        public static string _strConnectPK;
        private System.Data.SqlClient.SqlConnection conpk;
        private string settingsFilePath = $"{Application.StartupPath}\\settingCam.sys";

        // Lớp để lưu trữ cài đặt camera
        private class CameraSettings
        {
            public string CameraName { get; set; }
            public int? Brightness { get; set; }
            public int? Contrast { get; set; }
            public int? Saturation { get; set; }
            public int? Hue { get; set; }
            public Size? Resolution { get; set; }
        }

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == System.Data.ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new System.Data.SqlClient.SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        public void getPathStrHinh(System.Data.SqlClient.SqlConnection conpk)
        {
            string strPathHinh = "";
            System.Data.DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, conpk);
            if (dtUrl != null && dtUrl.Rows.Count > 0)
            {
                strPathHinh = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }
            sThuGoc = strPathHinh;
        }

        private void frmChupHinh_DSV2_Load(object sender, EventArgs e)
        {
            try
            {
                txtsohs.Text = "";
                txtsobn.Text = "";
                txtSoTieuBan.Text = sotieuban;
                txtdiachi.Text = "";
                txtGioi.Text = "";
                txtHoTen.Text = "";
                txttendv.Text = "";
                txtTuoi.Text = "";
                CnPKham();
                getPathStrHinh(conpk);
                pathTemp = $"{Application.StartupPath}\\PictureTemp";

                if (!Directory.Exists(pathTemp))
                {
                    Directory.CreateDirectory(pathTemp);
                }
                if (isCl == 1)
                {
                    txtSoTieuBan.Enabled = false;
                    btnNext.Visible = false;
                    btnPrevious.Visible = false;
                    btngo.Visible = false;
                    btngo_Click(sender, e);
                }
                else
                {
                    txtSoTieuBan.Enabled = true;
                }
                if (!string.IsNullOrEmpty(txtSoTieuBan.Text))
                {
                    btngo_Click(sender, e);
                }
                LoadCameraSettings();
                PopulateCameraList();
                InitializeCamera();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH {ex.Message}", "Thông Báo");
            }
        }

        private void PopulateCameraList()
        {
            cboCamera.Properties.Items.Clear();
            var devices = CameraControl.GetDevices();
            foreach (var device in devices)
            {
                cboCamera.Properties.Items.Add(device.Name);
            }
        }

        private void LoadCameraSettings()
        {
            try
            {
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    var settingsList = JsonConvert.DeserializeObject<List<CameraSettings>>(json) ?? new List<CameraSettings>();
                    var selectedCamera = settingsList.FirstOrDefault(s => s.CameraName == cboCamera.Text);
                    if (selectedCamera != null)
                    {
                        cboCamera.Text = selectedCamera.CameraName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải cài đặt camera: {ex.Message}", "Thông Báo");
            }
        }

        private void SaveCameraSettings()
        {
            try
            {
                var settingsList = new List<CameraSettings>();
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    settingsList = JsonConvert.DeserializeObject<List<CameraSettings>>(json) ?? new List<CameraSettings>();
                }

                var currentSettings = new CameraSettings
                {
                    CameraName = cboCamera.Text,
                    Brightness = cameraControl.VideoSettings?.Brightness?.Value,
                    Contrast = cameraControl.VideoSettings?.Contrast?.Value,
                    Saturation = cameraControl.VideoSettings?.Saturation?.Value,
                    Hue = cameraControl.VideoSettings?.Hue?.Value,
                    Resolution = cameraControl.Device?.Resolution
                };

                var existing = settingsList.FirstOrDefault(s => s.CameraName == cboCamera.Text);
                if (existing != null)
                {
                    settingsList.Remove(existing);
                }
                settingsList.Add(currentSettings);

                string updatedJson = JsonConvert.SerializeObject(settingsList, Formatting.Indented);
                File.WriteAllText(settingsFilePath, updatedJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu cài đặt camera: {ex.Message}", "Thông Báo");
            }
        }

        private void InitializeCamera()
        {
            try
            {
                var devices = CameraControl.GetDevices();
                if (devices.Count == 0)
                {
                    MessageBox.Show(this, "Không tìm thấy thiết bị camera!", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                string selectedCameraName = cboCamera.Text;
                var selectedDevice = devices.FirstOrDefault(d => d.Name == selectedCameraName) ?? devices[0];
                cboCamera.Text = selectedDevice.Name;
                cameraControl.Device = new CameraDevice(selectedDevice);
                cameraControl.Start();

                // Thông báo người dùng thiết lập độ phân giải qua dialog Settings
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    var settingsList = JsonConvert.DeserializeObject<List<CameraSettings>>(json) ?? new List<CameraSettings>();
                    var settings = settingsList.FirstOrDefault(s => s.CameraName == selectedDevice.Name);
                    
                    //if (settings?.Resolution != null)
                    //{
                    //    MessageBox.Show($"Độ phân giải đã lưu: {settings.Resolution.Value.Width}x{settings.Resolution.Value.Height}. Vui lòng sử dụng nút Settings trên CameraControl để thiết lập lại nếu cần.", "Thông Báo");
                    //}
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(this, $"Không thể khởi động luồng video\n{ee.Message}", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void cboCamera_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cameraControl.Stop();
                var devices = CameraControl.GetDevices();
                var selectedDevice = devices.FirstOrDefault(d => d.Name == cboCamera.Text);
                if (selectedDevice != null)
                {
                    cameraControl.Device = new CameraDevice(selectedDevice);
                    cameraControl.Start();

                    // Thông báo người dùng thiết lập độ phân giải qua dialog Settings
                    if (File.Exists(settingsFilePath))
                    {
                        string json = File.ReadAllText(settingsFilePath);
                        var settingsList = JsonConvert.DeserializeObject<List<CameraSettings>>(json) ?? new List<CameraSettings>();
                        var settings = settingsList.FirstOrDefault(s => s.CameraName == cboCamera.Text);
                        if (settings?.Resolution != null)
                        {
                            MessageBox.Show($"Độ phân giải đã lưu: {settings.Resolution.Value.Width}x{settings.Resolution.Value.Height}. Vui lòng sử dụng nút Settings trên CameraControl để thiết lập lại nếu cần.", "Thông Báo");
                        }
                        else
                        {
                            SaveCameraSettings(); // Tạo mới cài đặt cho camera
                        }
                    }
                    else
                    {
                        SaveCameraSettings(); // Tạo file và lưu cài đặt
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chuyển đổi camera: {ex.Message}", "Thông Báo");
            }
        }

        public void ReloadImage(string urlTemp, string urlSer)
        {
            string[] words = txtsobn.Text.Split(new string[] { "*" }, StringSplitOptions.None);
            string sobn = words.Length > 1 ? $"{words[0]}_{words[1]}" : txtsobn.Text;
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = dtPL.Rows.Count > 0 ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;

            string urlLocal1 = NhomPL == 1 && isCl == 1
                ? $"{urlTemp}x100_{txtSoTieuBan.Text}_{isCl}.jpg"
                : $"{urlTemp}x100_{txtSoTieuBan.Text}.jpg";
            string urlServ1 = NhomPL == 1 && isCl == 1
                ? $"{urlSer}x100_{txtSoTieuBan.Text}_{isCl}.jpg"
                : $"{urlSer}x100_{txtSoTieuBan.Text}.jpg";

            if (File.Exists(urlLocal1))
            {
                LoadHinh(pic100, urlLocal1);
            }
            else if (File.Exists(urlServ1))
            {
                LoadHinh(pic100, urlServ1);
            }
            else
            {
                ClearHinh(1);
                if (pic100.Name == "pic100")
                {
                    bmHinh1 = null;
                    pic100.EditValue = null;
                }
            }

            string urlLocal2 = NhomPL == 1 && isCl == 1
                ? $"{urlTemp}\\x400_{txtSoTieuBan.Text}_{isCl}.jpg"
                : $"{urlTemp}x400_{txtSoTieuBan.Text}.jpg";
            string urlServ2 = NhomPL == 1 && isCl == 1
                ? $"{urlSer}\\x400_{txtSoTieuBan.Text}_{isCl}.jpg"
                : $"{urlSer}x400_{txtSoTieuBan.Text}.jpg";

            if (File.Exists(urlLocal2))
            {
                LoadHinh(pic400, urlLocal2);
            }
            else if (File.Exists(urlServ2))
            {
                LoadHinh(pic400, urlServ2);
            }
            else
            {
                ClearHinh(2);
                if (pic400.Name == "pic400")
                {
                    bmHinh2 = null;
                    pic400.EditValue = null;
                }
            }
        }

        private void frmChupHinh_DSV2_Thoat_Click(object sender, EventArgs e)
        {
            try
            {
                ClearHinh(0);
                thoatEven?.Invoke(this, isImg);
                cameraControl.Stop();
                SaveCameraSettings();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH- {ex.Message}", "Thông Báo");
            }
        }

        private void ClearHinh(int NumHinh)
        {
            if (NumHinh == 1 || NumHinh == 0)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic100.EditValue = null;
                    pic100.Refresh();
                }
            }
            if (NumHinh == 2 || NumHinh == 0)
            {
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic400.EditValue = null;
                    pic400.Refresh();
                }
            }
        }

        private void LuuImage(string PreName, int imgTimes)
        {
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = dtPL.Rows.Count > 0 ? int.Parse(dtPL.Rows[0]["IDLoai"].ToString()) : 0;

            string pathHinh1Ser = "";
            string pathStr = "";

            if (NhomPL == 1 && isCl == 1)
            {
                pathStr = $"{pathTemp}{PreName}{sotieuban}_{isCl}.jpg";
                pathHinh1Ser = $"{UrlSave}{PreName}{sotieuban}_{isCl}.jpg";
            }
            else
            {
                pathStr = $"{pathTemp}{PreName}{sotieuban}.jpg";
                pathHinh1Ser = $"{UrlSave}{PreName}{sotieuban}.jpg";
            }

            if (imgTimes == 1 && pic100.EditValue != null)
            {
                ((Image)pic100.EditValue).Save(pathStr, ImageFormat.Jpeg);
                LoadHinh(pic100, pathStr);
            }
            if (imgTimes == 2 && pic400.EditValue != null)
            {
                ((Image)pic400.EditValue).Save(pathStr, ImageFormat.Jpeg);
                pic400.EditValue = null;
                LoadHinh(pic400, pathStr);
            }

            if (File.Exists(pathStr))
            {
                flag = 1;
                isImg[0] = 1;
                if (!Directory.Exists(sThuGoc))
                {
                    Directory.CreateDirectory(sThuGoc);
                }
                if (File.Exists(pathHinh1Ser))
                {
                    File.Delete(pathHinh1Ser);
                }
                File.Copy(pathStr, pathHinh1Ser);
                File.Delete(pathStr);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                ClearHinh(1);
                LuuImage("\\x100_", 1);
                ClearHinh(2);
                LuuImage("\\x400_", 2);
                SaveCameraSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH- {ex.Message}", "Thông Báo");
                return;
            }
            finally
            {
                flag = 1;
                thoatEven?.Invoke(this, isImg);
            }
        }

        private void xoaHinh(string path, PictureEdit edit)
        {
            if (File.Exists(path))
            {
                if (edit.Name == "pic100")
                {
                    if (bmHinh1 != null)
                    {
                        bmHinh1.Dispose();
                        pic100.EditValue = null;
                    }
                    File.Delete(path);
                }
                if (edit.Name == "pic400")
                {
                    if (bmHinh2 != null)
                    {
                        bmHinh2.Dispose();
                        pic400.EditValue = null;
                    }
                    File.Delete(path);
                }
            }
        }

        private void LoadHinh(PictureEdit edit, string pathStr)
        {
            if (File.Exists(pathStr))
            {
                using (Stream stream = File.Open(pathStr, FileMode.Open, FileAccess.Read, FileShare.Delete))
                {
                    if (edit.Name == "pic100")
                    {
                        bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                        edit.EditValue = bmHinh1;
                    }
                    else if (edit.Name == "pic400")
                    {
                        bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                        edit.EditValue = bmHinh2;
                    }
                }
            }
        }

        private void btnChupHinh_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap snapshot = cameraControl.TakeSnapshot();
                if (snapshot != null)
                {
                    Image old = (Image)pic100.EditValue;
                    pic100.EditValue = snapshot;
                    if (old != null)
                        old.Dispose();
                    LuuImage("\\x100_", 1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH {ex.Message}", "Thông Báo");
                return;
            }
        }

        private void btnChupHinhX400_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap snapshot = cameraControl.TakeSnapshot();
                if (snapshot != null)
                {
                    Image old = (Image)pic400.EditValue;
                    pic400.EditValue = snapshot;
                    if (old != null)
                        old.Dispose();
                    LuuImage("\\x400_", 2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH {ex.Message}", "Thông Báo");
                return;
            }
        }

        private void frmChupHinh_DSV2_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F9)
                {
                    btnChupHinh_Click(sender, e);
                }
                else if (e.KeyCode == Keys.F10)
                {
                    btnChupHinhX400_Click(sender, e);
                }
                else if (e.KeyCode == Keys.F11)
                {
                    btnLuu_Click(sender, e);
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    frmChupHinh_DSV2_Thoat_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CH- {ex.Message}", "Thông Báo");
            }
        }

        public string Right(string value, int length)
        {
            return string.IsNullOrEmpty(value) ? "" : value.Substring(value.Length - length);
        }

        public string Left(string value, int length)
        {
            return string.IsNullOrEmpty(value) ? "" : value.Substring(0, length);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTieuBan.Text))
                return;
            int numCur = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
            if (numCur >= 1)
                btnPrevious.Enabled = true;
            int numNext = numCur + 1;
            string pre = isCl == 1 ? Left(txtSoTieuBan.Text, 5) : Left(txtSoTieuBan.Text, 4);
            txtSoTieuBan.Text = isCl == 1 ? $"{pre}{numNext:0000}" : $"{pre}{numNext:00000}";
            btngo_Click(sender, e);
        }

        private void CreateDir(DateTime NgNhan)
        {
            DateTime dt = NgNhan == default ? DateTime.Today : NgNhan;
            string namthang = $"{dt.Year}{dt.Month:00}";
            string urlNam = $"{sThuGoc}\\{namthang.Substring(0, 4)}";
            string urlThang = $"{urlNam}\\{namthang.Substring(2, 4)}";

            Directory.CreateDirectory(urlNam);
            Directory.CreateDirectory(urlThang);
            UrlSave = $"{urlThang}\\";
        }

        private string UrlSave = "";
        private void btngo_Click(object sender, EventArgs e)
        {
            string SoTieuBan = txtSoTieuBan.Text;
            if (string.IsNullOrEmpty(SoTieuBan))
                return;

            DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
            if (dt?.Rows.Count > 0)
            {
                btnChupHinh.Enabled = true;
                btnChupHinhX400.Enabled = true;
                btnLuu.Enabled = true;

                DateTime NgayNhan = DateTime.Parse(dt.Rows[0]["ngaynhan"].ToString());
                CreateDir(NgayNhan);

                txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                txtTuoi.Text = $"{dt.Rows[0]["namsinh"]} ({dt.Rows[0]["tuoi"]} Tuổi)";
                txtGioi.Text = dt.Rows[0]["gioi"].ToString();
                txtdiachi.Text = dt.Rows[0]["DiaChi"].ToString();
                txttendv.Text = dt.Rows[0]["tendvu"].ToString();
                txtsohs.Text = dt.Rows[0]["SoHS"].ToString();
                txtsobn.Text = dt.Rows[0]["SoBN"].ToString();
                sotieuban = txtSoTieuBan.Text;
                DVuCode = dt.Rows[0]["dvucode"].ToString();
                ReloadImage(pathTemp, UrlSave);

                pathTemp = $"{Application.StartupPath}\\PictureTemp";
                Directory.CreateDirectory(pathTemp);
            }
            else
            {
                txtHoTen.Text = "";
                txtTuoi.Text = "";
                txtGioi.Text = "";
                txtdiachi.Text = "";
                txttendv.Text = "";
                txtsohs.Text = "";
                txtsobn.Text = "";
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoTieuBan.Text))
                return;
            int numCur = int.Parse(Right(txtSoTieuBan.Text, hensu.LengTeBao));
            if (numCur <= 2)
                btnPrevious.Enabled = false;
            int numPrev = numCur - 1;
            string pre = isCl == 1 ? Left(txtSoTieuBan.Text, 5) : Left(txtSoTieuBan.Text, 4);
            txtSoTieuBan.Text = isCl == 1 ? $"{pre}{numPrev:0000}" : $"{pre}{numPrev:00000}";
            btngo_Click(sender, e);
        }

        private void txtSoTieuBan_Validated(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
        }

        private void txtSoTieuBan_Validating(object sender, CancelEventArgs e)
        {
            txtSoTieuBan.Text = txtSoTieuBan.Text.ToUpper();
        }

        private void pic100_Click(object sender, EventArgs e)
        {
            if (btnChupHinh.Enabled)
            {
                btnChupHinh_Click(sender, e);
            }
        }

        private void pic400_Click(object sender, EventArgs e)
        {
            if (btnChupHinhX400.Enabled)
            {
                btnChupHinhX400_Click(sender, e);
            }
        }

        private void frmChupHinh_DSV2_Activated(object sender, EventArgs e)
        {
            InitializeCamera();
        }

        private void frmChupHinh_DSV2_FormClosed(object sender, FormClosedEventArgs e)
        {
            cameraControl.Stop();
            SaveCameraSettings();
        }

        private void labelControl19_Click(object sender, EventArgs e)
        {

        }

        private void cboCamera_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                cameraControl.Stop();
                var devices = CameraControl.GetDevices();
                var selectedDevice = devices.FirstOrDefault(d => d.Name == cboCamera.Text);
                if (selectedDevice != null)
                {
                    cameraControl.Device = new CameraDevice(selectedDevice);
                    cameraControl.Start();

                    // Thông báo người dùng thiết lập độ phân giải qua dialog Settings
                    if (File.Exists(settingsFilePath))
                    {
                        string json = File.ReadAllText(settingsFilePath);
                        var settingsList = JsonConvert.DeserializeObject<List<CameraSettings>>(json) ?? new List<CameraSettings>();
                        var settings = settingsList.FirstOrDefault(s => s.CameraName == cboCamera.Text);
                        if (settings?.Resolution != null)
                        {
                            lblResolution.Text = $"Độ phân giải đã lưu: {settings.Resolution.Value.Width}x{settings.Resolution.Value.Height}";
                        }
                        else
                        {
                            SaveCameraSettings(); // Tạo mới cài đặt cho camera
                        }
                    }
                    else
                    {
                        SaveCameraSettings(); // Tạo file và lưu cài đặt
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chuyển đổi camera: {ex.Message}", "Thông Báo");
            }
        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {



        }

        private void txtSTTCam_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}