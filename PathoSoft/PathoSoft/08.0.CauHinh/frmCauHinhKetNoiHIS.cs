// File: PathoSoft/08.0.CauHinh/frmCauHinhKetNoiHIS.cs
// Version: v2026.10.17.40
// Updated: 2026-10-17
// Changes: Configure HIS and GPB independently on the existing screen; retain per-connection drafts and existing config save workflow.

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class frmCauHinhKetNoiHIS : XtraForm
    {
        private const string HisConnectionKey = "ConnectHIS";
        private const string GpbConnectionKey = "ConnectPhkham";
        private string _selectedConnectionKey = HisConnectionKey;
        private bool _loadingFields;
        private readonly Dictionary<string, ConnectionDraft> _drafts =
            new Dictionary<string, ConnectionDraft>();

        private sealed class ConnectionDraft
        {
            public string Server = string.Empty;
            public string Database = string.Empty;
            public string UserName = string.Empty;
            public string Password = string.Empty;
            public string Timeout = "15";
            public bool WindowsAuthentication;
            public bool Encrypt;
            public bool TrustServerCertificate = true;
            public string OriginalConnectionString = string.Empty;
        }

        private string TenKetNoi
        {
            get { return _selectedConnectionKey == GpbConnectionKey ? "GPB" : "HIS"; }
        }

        public frmCauHinhKetNoiHIS()
        {
            InitializeComponent();
        }

        private void frmCauHinhKetNoiHIS_Load(object sender, EventArgs e)
        {
            TaiCauHinhTuTep();
        }

        private void radKetNoi_EditValueChanged(object sender, EventArgs e)
        {
            if (_loadingFields) return;
            GhiNhanBanNhap();
            _selectedConnectionKey = Convert.ToString(radKetNoi.EditValue) == GpbConnectionKey
                ? GpbConnectionKey : HisConnectionKey;

            ConnectionDraft draft;
            if (_drafts.TryGetValue(_selectedConnectionKey, out draft))
            {
                HienThiBanNhap(draft);
                HienThiTrangThai("Đang cấu hình kết nối " + TenKetNoi +
                    ". Kiểm tra kết nối trước khi lưu.", false);
            }
            else
            {
                TaiCauHinhTuTep();
            }
        }

        private void chkWindowsAuthentication_CheckedChanged(object sender, EventArgs e)
        {
            txtUserName.Enabled = !chkWindowsAuthentication.Checked;
            txtPassword.Enabled = !chkWindowsAuthentication.Checked;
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
                HienThiTrangThai("Kết nối " + TenKetNoi + " thành công tới database " + databaseName + ".", false);
                XtraMessageBox.Show("Kết nối " + TenKetNoi + " thành công.", "Kết nối " + TenKetNoi,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HienThiTrangThai("Kết nối " + TenKetNoi + " thất bại: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể kết nối " + TenKetNoi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool saved = false;
            try
            {
                string connectionString = TaoChuoiKetNoi();
                KiemTraHaiDatabaseKhacNhau(connectionString);
                KiemTraKetNoi(connectionString);
                LuuCauHinh(_selectedConnectionKey, connectionString);
                saved = true;
                _drafts[_selectedConnectionKey].OriginalConnectionString = connectionString;

                // Kiểm tra lại bằng đúng bộ đọc cấu hình mà các BUS/DAO đang dùng.
                string effectiveConnectionString = _selectedConnectionKey == HisConnectionKey
                    ? PathoSoftDatabase.GetHisConnectionString()
                    : PathoSoftDatabase.GetConnectionString();
                string databaseName = KiemTraKetNoi(effectiveConnectionString);
                string message = "Đã lưu kết nối " + TenKetNoi + " tới database " + databaseName +
                    " trong PathoSoft.exe.config.";
                if (_selectedConnectionKey == GpbConnectionKey)
                    message += Environment.NewLine +
                        "Vui lòng mở lại PathoSoft để các màn hình sử dụng kết nối GPB mới.";
                else
                    message += Environment.NewLine + "Kết nối HIS mới đã được áp dụng.";

                HienThiTrangThai(message, false);
                XtraMessageBox.Show(message, "Cấu hình " + TenKetNoi,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string message = saved
                    ? "Đã lưu cấu hình " + TenKetNoi + " nhưng kiểm tra lại kết nối chưa thành công: "
                    : "Không thể lưu cấu hình " + TenKetNoi + ": ";
                HienThiTrangThai(message + ex.Message, true);
                XtraMessageBox.Show(message + ex.Message, "Cấu hình " + TenKetNoi,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GhiNhanBanNhap()
        {
            ConnectionDraft draft;
            if (!_drafts.TryGetValue(_selectedConnectionKey, out draft))
            {
                draft = new ConnectionDraft();
                _drafts[_selectedConnectionKey] = draft;
            }
            draft.Server = txtServer.Text;
            draft.Database = txtDatabase.Text;
            draft.UserName = txtUserName.Text;
            draft.Password = txtPassword.Text;
            draft.Timeout = txtConnectTimeout.Text;
            draft.WindowsAuthentication = chkWindowsAuthentication.Checked;
            draft.Encrypt = chkEncrypt.Checked;
            draft.TrustServerCertificate = chkTrustServerCertificate.Checked;
        }

        private void HienThiBanNhap(ConnectionDraft draft)
        {
            _loadingFields = true;
            try
            {
                groupConnection.Text = "Thông tin SQL Server " + TenKetNoi;
                lblServer.Text = "Máy chủ " + TenKetNoi + ":";
                lblDatabase.Text = "Database " + TenKetNoi + ":";
                btnLuu.Text = _selectedConnectionKey == GpbConnectionKey ? "Lưu cấu hình GPB" : "Lưu và áp dụng";
                txtServer.Text = draft.Server;
                txtDatabase.Text = draft.Database;
                txtUserName.Text = draft.UserName;
                txtPassword.Text = draft.Password;
                txtConnectTimeout.Text = draft.Timeout;
                chkWindowsAuthentication.Checked = draft.WindowsAuthentication;
                chkEncrypt.Checked = draft.Encrypt;
                chkTrustServerCertificate.Checked = draft.TrustServerCertificate;
                chkWindowsAuthentication_CheckedChanged(this, EventArgs.Empty);
            }
            finally
            {
                _loadingFields = false;
            }
        }

        private void TaiCauHinhTuTep()
        {
            ConnectionDraft draft;
            try
            {
                string connectionString = _selectedConnectionKey == HisConnectionKey
                    ? PathoSoftDatabase.GetHisConnectionString()
                    : PathoSoftDatabase.GetConnectionString();
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
                draft = new ConnectionDraft
                {
                    Server = builder.DataSource,
                    Database = builder.InitialCatalog,
                    UserName = builder.IntegratedSecurity ? string.Empty : builder.UserID,
                    Password = builder.IntegratedSecurity ? string.Empty : builder.Password,
                    Timeout = builder.ConnectTimeout.ToString(),
                    WindowsAuthentication = builder.IntegratedSecurity,
                    Encrypt = builder.Encrypt,
                    TrustServerCertificate = builder.TrustServerCertificate,
                    OriginalConnectionString = connectionString
                };
                _drafts[_selectedConnectionKey] = draft;
                HienThiBanNhap(draft);
                HienThiTrangThai("Đã đọc cấu hình " + TenKetNoi + " từ " +
                    Application.ExecutablePath + ".config", false);
            }
            catch (Exception ex)
            {
                draft = new ConnectionDraft();
                if (_selectedConnectionKey == GpbConnectionKey)
                    draft.Database = PathoSoftDatabase.DatabaseName;
                _drafts[_selectedConnectionKey] = draft;
                HienThiBanNhap(draft);
                HienThiTrangThai("Chưa đọc được cấu hình " + TenKetNoi + ": " + ex.Message, true);
            }
        }

        private string TaoChuoiKetNoi()
        {
            GhiNhanBanNhap();
            if (string.IsNullOrWhiteSpace(txtServer.Text))
                throw new InvalidOperationException("Vui lòng nhập tên hoặc địa chỉ SQL Server " + TenKetNoi + ".");
            if (string.IsNullOrWhiteSpace(txtDatabase.Text))
                throw new InvalidOperationException("Vui lòng nhập tên database " + TenKetNoi + ".");

            int timeout;
            if (!int.TryParse(txtConnectTimeout.Text, out timeout) || timeout < 1 || timeout > 300)
                throw new InvalidOperationException("Thời gian chờ phải là số từ 1 đến 300 giây.");
            if (!chkWindowsAuthentication.Checked && string.IsNullOrWhiteSpace(txtUserName.Text))
                throw new InvalidOperationException("Vui lòng nhập tài khoản SQL Server " + TenKetNoi + ".");

            // Giữ các tùy chọn hiện có như MultipleActiveResultSets khi sửa cấu hình.
            string original = _drafts[_selectedConnectionKey].OriginalConnectionString;
            SqlConnectionStringBuilder builder = string.IsNullOrWhiteSpace(original)
                ? new SqlConnectionStringBuilder() : new SqlConnectionStringBuilder(original);
            builder.DataSource = txtServer.Text.Trim();
            builder.InitialCatalog = txtDatabase.Text.Trim();
            builder.IntegratedSecurity = chkWindowsAuthentication.Checked;
            builder.ConnectTimeout = timeout;
            builder.Encrypt = chkEncrypt.Checked;
            builder.TrustServerCertificate = chkTrustServerCertificate.Checked;
            builder.ApplicationName = "PathoSoft";
            if (builder.IntegratedSecurity)
            {
                builder.Remove("User ID");
                builder.Remove("Password");
            }
            else
            {
                builder.UserID = txtUserName.Text.Trim();
                builder.Password = txtPassword.Text;
            }
            return builder.ConnectionString;
        }

        private void KiemTraHaiDatabaseKhacNhau(string connectionString)
        {
            string otherConnectionString;
            try
            {
                otherConnectionString = _selectedConnectionKey == HisConnectionKey
                    ? PathoSoftDatabase.GetConnectionString()
                    : PathoSoftDatabase.GetHisConnectionString();
            }
            catch (InvalidOperationException)
            {
                // Cho phép khai báo độc lập nếu kết nối còn lại chưa được cấu hình.
                return;
            }
            SqlConnectionStringBuilder current = new SqlConnectionStringBuilder(connectionString);
            SqlConnectionStringBuilder other = new SqlConnectionStringBuilder(otherConnectionString);
            if (string.Equals(current.DataSource, other.DataSource, StringComparison.OrdinalIgnoreCase)
                && string.Equals(current.InitialCatalog, other.InitialCatalog, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Kết nối HIS và GPB đang trỏ cùng server/database. " +
                    "Vui lòng chọn đúng database cho từng kết nối.");
        }

        private static string KiemTraKetNoi(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT DB_NAME()", connection))
                    return Convert.ToString(command.ExecuteScalar());
            }
        }

        private static void LuuCauHinh(string connectionKey, string connectionString)
        {
            if (connectionKey != HisConnectionKey && connectionKey != GpbConnectionKey)
                throw new ArgumentException("Loại kết nối không hợp lệ.", "connectionKey");

            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            ConnectionStringsSection section = config.ConnectionStrings;
            ConnectionStringSettings settings = section.ConnectionStrings[connectionKey];
            if (settings == null)
                section.ConnectionStrings.Add(new ConnectionStringSettings(
                    connectionKey, connectionString, "System.Data.SqlClient"));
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
                ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
            lblTrangThai.Appearance.Options.UseForeColor = true;
        }
    }
}
