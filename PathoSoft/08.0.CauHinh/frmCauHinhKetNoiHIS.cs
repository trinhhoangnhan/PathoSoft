using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class frmCauHinhKetNoiHIS : XtraForm
    {
        public frmCauHinhKetNoiHIS()
        {
            InitializeComponent();
        }

        private void frmCauHinhKetNoiHIS_Load(object sender, EventArgs e)
        {
            TaiCauHinhTuTep();
        }

        private void chkWindowsAuthentication_CheckedChanged(object sender, EventArgs e)
        {
            bool dungTaiKhoanSql = !chkWindowsAuthentication.Checked;
            txtUserName.Enabled = dungTaiKhoanSql;
            txtPassword.Enabled = dungTaiKhoanSql;
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            TaiCauHinhTuTep();
        }

        private void btnKiemTraKetNoi_Click(object sender, EventArgs e)
        {
            try
            {
                string databaseName = KiemTraKetNoi(TaoChuoiKetNoi());
                HienThiTrangThai("Kết nối thành công tới database " + databaseName + ".", false);
                XtraMessageBox.Show("Kết nối HIS thành công.", "Kết nối HIS",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HienThiTrangThai("Kết nối thất bại: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể kết nối HIS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = TaoChuoiKetNoi();
                KiemTraKetNoi(connectionString);
                LuuCauHinh(connectionString);

                // Doc lai bang dung duong ket noi ma cac BUS/DAO HIS dang su dung.
                using (SqlConnection connection = HISDatabase.OpenConnection())
                {
                    HienThiTrangThai(
                        "Đã lưu và áp dụng ConnectHIS tới " + connection.Database + ".", false);
                }

                XtraMessageBox.Show(
                    "Đã cập nhật ConnectHIS trong PathoSoft.exe.config và áp dụng ngay.",
                    "Cấu hình HIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HienThiTrangThai("Không thể lưu cấu hình: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Lỗi cấu hình HIS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TaiCauHinhTuTep()
        {
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(
                    PathoSoftDatabase.GetHisConnectionString());

                txtServer.Text = builder.DataSource;
                txtDatabase.Text = builder.InitialCatalog;
                chkWindowsAuthentication.Checked = builder.IntegratedSecurity;
                txtUserName.Text = builder.IntegratedSecurity ? string.Empty : builder.UserID;
                txtPassword.Text = builder.IntegratedSecurity ? string.Empty : builder.Password;
                chkEncrypt.Checked = builder.Encrypt;
                chkTrustServerCertificate.Checked = builder.TrustServerCertificate;
                txtConnectTimeout.Text = builder.ConnectTimeout.ToString();
                chkWindowsAuthentication_CheckedChanged(this, EventArgs.Empty);

                HienThiTrangThai(
                    "Đã đọc ConnectHIS từ " + Application.ExecutablePath + ".config", false);
            }
            catch (Exception ex)
            {
                txtServer.Text = string.Empty;
                txtDatabase.Text = string.Empty;
                txtUserName.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtConnectTimeout.Text = "15";
                chkWindowsAuthentication.Checked = false;
                chkEncrypt.Checked = false;
                chkTrustServerCertificate.Checked = true;
                chkWindowsAuthentication_CheckedChanged(this, EventArgs.Empty);
                HienThiTrangThai("Chưa đọc được ConnectHIS: " + ex.Message, true);
            }
        }

        private string TaoChuoiKetNoi()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                throw new InvalidOperationException("Vui lòng nhập tên hoặc địa chỉ SQL Server HIS.");
            }

            if (string.IsNullOrWhiteSpace(txtDatabase.Text))
            {
                throw new InvalidOperationException("Vui lòng nhập tên database HIS.");
            }

            int timeout;
            if (!int.TryParse(txtConnectTimeout.Text, out timeout) || timeout < 1 || timeout > 300)
            {
                throw new InvalidOperationException("Thời gian chờ phải là số từ 1 đến 300 giây.");
            }

            if (!chkWindowsAuthentication.Checked && string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                throw new InvalidOperationException("Vui lòng nhập tài khoản SQL Server HIS.");
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = txtServer.Text.Trim(),
                InitialCatalog = txtDatabase.Text.Trim(),
                IntegratedSecurity = chkWindowsAuthentication.Checked,
                ConnectTimeout = timeout,
                Encrypt = chkEncrypt.Checked,
                TrustServerCertificate = chkTrustServerCertificate.Checked,
                ApplicationName = "PathoSoft"
            };

            if (!builder.IntegratedSecurity)
            {
                builder.UserID = txtUserName.Text.Trim();
                builder.Password = txtPassword.Text;
            }

            return builder.ConnectionString;
        }

        private static string KiemTraKetNoi(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT DB_NAME()", connection))
                {
                    object databaseName = command.ExecuteScalar();
                    return Convert.ToString(databaseName);
                }
            }
        }

        private static void LuuCauHinh(string connectionString)
        {
            Configuration config =
                ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            ConnectionStringsSection section = config.ConnectionStrings;
            ConnectionStringSettings settings = section.ConnectionStrings["ConnectHIS"];

            if (settings == null)
            {
                section.ConnectionStrings.Add(new ConnectionStringSettings(
                    "ConnectHIS", connectionString, "System.Data.SqlClient"));
            }
            else
            {
                settings.ConnectionString = connectionString;
                settings.ProviderName = "System.Data.SqlClient";
            }

            section.SectionInformation.ForceSave = true;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("connectionStrings");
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
