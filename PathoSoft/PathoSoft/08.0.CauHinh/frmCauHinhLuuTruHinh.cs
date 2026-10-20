using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Infrastructure;

namespace PathoSoft
{
    public partial class frmCauHinhLuuTruHinh : XtraForm
    {
        public frmCauHinhLuuTruHinh()
        {
            InitializeComponent();
        }

        private void frmCauHinhLuuTruHinh_Load(object sender, EventArgs e)
        {
            TaiCauHinh();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            TaiCauHinh();
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            try
            {
                ImageStorageSettingDTO setting = DocTrenManHinh();
                ImageStorageService.TestConnection(setting);
                HienThiTrangThai("Kết nối thư mục lưu trữ hình thành công.", false);
                XtraMessageBox.Show("Kết nối thư mục lưu trữ hình thành công.",
                    "Lưu trữ hình", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HienThiTrangThai("Kết nối thất bại: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể kết nối thư mục hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                ImageStorageSettingDTO setting = DocTrenManHinh();
                ImageStorageService.TestConnection(setting);

                using (SqlConnection connection =
                    new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    ImageStorageSettingBUS.Save(setting, connection);
                }

                HienThiTrangThai("Đã lưu và áp dụng cấu hình lưu trữ hình.", false);
                XtraMessageBox.Show("Đã lưu cấu hình lưu trữ hình vào hệ thống.",
                    "Lưu trữ hình", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HienThiTrangThai("Không thể lưu cấu hình: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Lỗi cấu hình lưu trữ hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TaiCauHinh()
        {
            try
            {
                using (SqlConnection connection =
                    new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(connection);
                    txtFolderPath.Text = setting.RootPath;
                    txtWindowsUser.Text = setting.WindowsUserName;
                    txtWindowsPassword.Text = setting.WindowsPassword;
                }

                HienThiTrangThai("Đã đọc GPB_URLChupHinh từ utb_SYS_ThamSo.", false);
            }
            catch (Exception ex)
            {
                txtFolderPath.Text = string.Empty;
                txtWindowsUser.Text = string.Empty;
                txtWindowsPassword.Text = string.Empty;
                HienThiTrangThai("Không đọc được cấu hình: " + ex.Message, true);
            }
        }

        private ImageStorageSettingDTO DocTrenManHinh()
        {
            ImageStorageSettingDTO setting = new ImageStorageSettingDTO
            {
                RootPath = txtFolderPath.Text,
                WindowsUserName = txtWindowsUser.Text,
                WindowsPassword = txtWindowsPassword.Text,
                Description = "Thư mục lưu trữ hình GPB"
            };
            ImageStorageSettingBUS.Validate(setting);
            return setting;
        }

        private void HienThiTrangThai(string message, bool isError)
        {
            lblTrangThai.Text = message;
            lblTrangThai.Appearance.ForeColor = isError
                ? System.Drawing.Color.Firebrick
                : System.Drawing.Color.DarkGreen;
            lblTrangThai.Appearance.Options.UseForeColor = true;
        }
    }
}
