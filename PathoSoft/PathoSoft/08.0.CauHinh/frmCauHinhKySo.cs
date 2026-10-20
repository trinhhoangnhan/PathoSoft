// File: PathoSoft/08.0.CauHinh/frmCauHinhKySo.cs
// Version: v2026.10.14.18
// Updated: 2026-10-14
// Changes: Point the signing account documentation to the independent admin mapping screen; preserve global configuration behavior.

using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Infrastructure;

namespace PathoSoft
{
    public partial class frmCauHinhKySo : XtraForm
    {
        public frmCauHinhKySo()
        {
            InitializeComponent();
        }

        private void frmCauHinhKySo_Load(object sender, EventArgs e)
        {
            LoadConfiguration();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadConfiguration();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DigitalSignatureConfigurationDTO item = ReadFromForm();
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    DigitalSignatureBUS.SaveGlobalConfiguration(item, UserDTO.LoginName, connection);
                }
                SetStatus("Đã lưu cấu hình ký số vào database.", false);
                XtraMessageBox.Show("Đã lưu cấu hình ký số.", "Ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể lưu cấu hình ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnKiemTra_Click(object sender, EventArgs e)
        {
            btnKiemTra.Enabled = false;
            try
            {
                DigitalSignatureConfigurationDTO item = ReadFromForm();
                bool sslSettingNotSaved;
                // Tài khoản người ký được admin quản lý trong frmCauHinhMappingKySo.
                // Chỉ lấy bản đã lưu để kiểm tra kết nối, không ghi đè thông tin user.
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    DigitalSignatureConfigurationDTO current =
                        DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, connection);
                    sslSettingNotSaved = current.AllowInvalidSsl != item.AllowInvalidSsl;
                    // Kiểm tra bằng tài khoản SSO hệ thống đang hiển thị trên form.
                    item.SsoUserName = current.SsoUserName;
                    item.SsoPassword = current.SsoPassword;
                    item.MappingType = current.MappingType;
                    item.MappingUserId = current.MappingUserId;
                    item.UserFullName = current.UserFullName;
                    item.CCCD = current.CCCD;
                    item.SignatureType = current.SignatureType;
                    item.SignatureUserName = current.SignatureUserName;
                    item.SignaturePassword = current.SignaturePassword;
                    item.UserIsActive = current.UserIsActive;
                }
                SetStatus("Đang đăng nhập SSO và lấy hồ sơ người ký...", false);
                using (DigitalSignatureClient client = new DigitalSignatureClient(item))
                {
                    string signer = await client.TestConnectionAsync();
                    string saveReminder = sslSettingNotSaved
                        ? "\nTùy chọn SSL trên màn hình chưa lưu. Bấm Lưu trước khi ký và phát hành."
                        : string.Empty;
                    SetStatus("Kết nối thành công. Người ký: " + signer + saveReminder,
                        sslSettingNotSaved);
                    XtraMessageBox.Show("Kết nối cổng ký số thành công.\nNgười ký: " + signer +
                        saveReminder,
                        "Ký số", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                SetStatus("Kết nối thất bại: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể kết nối cổng ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnKiemTra.Enabled = true;
            }
        }

        private void btnKiemTraThuMuc_Click(object sender, EventArgs e)
        {
            try
            {
                DigitalSignatureConfigurationDTO item = ReadFromForm();
                SignedPdfStorage.TestConnection(item.SignedPdfRootPath,
                    item.FileShareUserName, item.FileSharePassword);
                SetStatus("Kết nối thư mục lưu PDF ký số thành công.", false);
                XtraMessageBox.Show("Kết nối thư mục lưu PDF ký số thành công.", "Ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetStatus("Không kết nối được thư mục PDF: " + ex.Message, true);
                XtraMessageBox.Show(ex.Message, "Không thể kết nối thư mục PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadConfiguration()
        {
            try
            {
                DigitalSignatureConfigurationDTO item;
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    item = DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, connection);
                }
                WriteToForm(item);
                SetStatus("Đã tải cấu hình ký số cho tài khoản " + UserDTO.LoginName + ".", false);
            }
            catch (Exception ex)
            {
                SetStatus("Không tải được cấu hình: " + ex.Message, true);
            }
        }

        private DigitalSignatureConfigurationDTO ReadFromForm()
        {
            int timeout;
            int percent;
            int page;
            int cancelReason;
            if (!int.TryParse(txtTimeout.Text, out timeout)) timeout = 120;
            if (!int.TryParse(txtPercent.Text, out percent)) percent = 100;
            if (!int.TryParse(txtPage.Text, out page)) page = 1;
            if (!int.TryParse(txtCancelReason.Text, out cancelReason) || cancelReason < 0)
                throw new ArgumentException("Mã lý do hủy ký phải là số nguyên không âm.");

            return new DigitalSignatureConfigurationDTO
            {
                SsoApiUrl = txtSsoApi.Text.Trim(), HsmApiUrl = txtHsmApi.Text.Trim(),
                SystemSsoUserName = txtSystemSsoUser.Text.Trim(),
                SystemSsoPassword = txtSystemSsoPassword.Text,
                CancelReasonCode = cancelReason,
                ClientId = txtClientId.Text.Trim(), ClientSecret = txtClientSecret.Text,
                Scope = txtScope.Text.Trim(), AppSignature = txtAppSignature.Text.Trim(),
                Reason = txtReason.Text.Trim(), PositionIsFindText = chkFindText.Checked,
                SignaturePosition = txtPosition.Text.Trim(), IsInitialSignature = chkInitial.Checked,
                SignaturePercent = percent, SignaturePage = page,
                SignatureCoordinates = txtCoordinates.Text.Trim(),
                AllowInvalidSsl = chkAllowInvalidSsl.Checked, TimeoutSeconds = timeout,
                IsActive = chkActive.Checked,
                SignedPdfRootPath = txtSignedRoot.Text.Trim(),
                FileShareUserName = txtShareUser.Text.Trim(),
                FileSharePassword = txtSharePassword.Text,
                SignedFileNamePattern = txtFilePattern.Text.Trim()
            };
        }

        private void WriteToForm(DigitalSignatureConfigurationDTO item)
        {
            txtSsoApi.Text = item.SsoApiUrl; txtHsmApi.Text = item.HsmApiUrl;
            txtSystemSsoUser.Text = item.SystemSsoUserName;
            txtSystemSsoPassword.Text = item.SystemSsoPassword;
            txtCancelReason.Text = item.CancelReasonCode.ToString();
            txtClientId.Text = item.ClientId; txtClientSecret.Text = item.ClientSecret;
            txtScope.Text = item.Scope; txtAppSignature.Text = item.AppSignature;
            txtReason.Text = item.Reason; chkFindText.Checked = item.PositionIsFindText;
            txtPosition.Text = item.SignaturePosition; chkInitial.Checked = item.IsInitialSignature;
            txtPercent.Text = item.SignaturePercent.ToString(); txtPage.Text = item.SignaturePage.ToString();
            txtCoordinates.Text = item.SignatureCoordinates;
            chkAllowInvalidSsl.Checked = item.AllowInvalidSsl; txtTimeout.Text = item.TimeoutSeconds.ToString();
            chkActive.Checked = item.IsActive;
            txtSignedRoot.Text = item.SignedPdfRootPath;
            txtShareUser.Text = item.FileShareUserName;
            txtSharePassword.Text = item.FileSharePassword;
            txtFilePattern.Text = item.SignedFileNamePattern;
        }

        private void SetStatus(string message, bool error)
        {
            lblStatus.Text = message;
            lblStatus.Appearance.ForeColor = error ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
            lblStatus.Appearance.Options.UseForeColor = true;
        }
    }
}
