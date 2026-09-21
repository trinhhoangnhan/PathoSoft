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
                    DigitalSignatureBUS.SaveConfiguration(item, UserDTO.LoginName, connection);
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
                SetStatus("Đang đăng nhập SSO và lấy hồ sơ người ký...", false);
                using (DigitalSignatureClient client = new DigitalSignatureClient(item))
                {
                    string signer = await client.TestConnectionAsync();
                    SetStatus("Kết nối thành công. Người ký: " + signer, false);
                    XtraMessageBox.Show("Kết nối cổng ký số thành công.\nNgười ký: " + signer,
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
            int signatureType;
            if (!int.TryParse(txtTimeout.Text, out timeout)) timeout = 120;
            if (!int.TryParse(txtPercent.Text, out percent)) percent = 100;
            if (!int.TryParse(txtPage.Text, out page)) page = 1;

            return new DigitalSignatureConfigurationDTO
            {
                SsoApiUrl = txtSsoApi.Text.Trim(), HsmApiUrl = txtHsmApi.Text.Trim(),
                ClientId = txtClientId.Text.Trim(), ClientSecret = txtClientSecret.Text,
                Scope = txtScope.Text.Trim(), AppSignature = txtAppSignature.Text.Trim(),
                Reason = txtReason.Text.Trim(), PositionIsFindText = chkFindText.Checked,
                SignaturePosition = txtPosition.Text.Trim(), IsInitialSignature = chkInitial.Checked,
                SignaturePercent = percent, SignaturePage = page,
                SignatureCoordinates = txtCoordinates.Text.Trim(),
                AllowInvalidSsl = chkAllowInvalidSsl.Checked, TimeoutSeconds = timeout,
                IsActive = chkActive.Checked, LoginName = txtLoginName.Text.Trim(),
                SsoUserName = txtSsoUserName.Text.Trim(), SsoPassword = txtSsoPassword.Text,
                MappingType = txtMappingType.Text.Trim(), MappingUserId = txtMappingUserId.Text.Trim(),
                UserFullName = txtUserFullName.Text.Trim(), CCCD = txtCCCD.Text.Trim(),
                SignatureType = int.TryParse(txtSignatureType.Text, out signatureType)
                    ? (int?)signatureType : null,
                SignatureUserName = txtSignatureUserName.Text.Trim(),
                SignaturePassword = txtSignaturePassword.Text,
                UserIsActive = chkUserActive.Checked
            };
        }

        private void WriteToForm(DigitalSignatureConfigurationDTO item)
        {
            txtSsoApi.Text = item.SsoApiUrl; txtHsmApi.Text = item.HsmApiUrl;
            txtClientId.Text = item.ClientId; txtClientSecret.Text = item.ClientSecret;
            txtScope.Text = item.Scope; txtAppSignature.Text = item.AppSignature;
            txtReason.Text = item.Reason; chkFindText.Checked = item.PositionIsFindText;
            txtPosition.Text = item.SignaturePosition; chkInitial.Checked = item.IsInitialSignature;
            txtPercent.Text = item.SignaturePercent.ToString(); txtPage.Text = item.SignaturePage.ToString();
            txtCoordinates.Text = item.SignatureCoordinates;
            chkAllowInvalidSsl.Checked = item.AllowInvalidSsl; txtTimeout.Text = item.TimeoutSeconds.ToString();
            chkActive.Checked = item.IsActive; txtLoginName.Text = item.LoginName;
            txtSsoUserName.Text = item.SsoUserName; txtSsoPassword.Text = item.SsoPassword;
            txtMappingType.Text = item.MappingType; txtMappingUserId.Text = item.MappingUserId;
            txtUserFullName.Text = item.UserFullName; txtCCCD.Text = item.CCCD;
            txtSignatureType.Text = item.SignatureType.HasValue ? item.SignatureType.Value.ToString() : string.Empty;
            txtSignatureUserName.Text = item.SignatureUserName;
            txtSignaturePassword.Text = item.SignaturePassword; chkUserActive.Checked = item.UserIsActive;
        }

        private void SetStatus(string message, bool error)
        {
            lblStatus.Text = message;
            lblStatus.Appearance.ForeColor = error ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
            lblStatus.Appearance.Options.UseForeColor = true;
        }
    }
}
