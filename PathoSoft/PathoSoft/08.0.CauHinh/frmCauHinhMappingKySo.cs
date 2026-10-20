// File: PathoSoft/08.0.CauHinh/frmCauHinhMappingKySo.cs
// Version: v2026.10.14.18
// Updated: 2026-10-14
// Changes: Independent permission-checked admin mapping editor with a searchable user selector and separate target/actor identities.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class frmCauHinhMappingKySo : XtraForm
    {
        private bool loadingUsers;
        private string loadedLoginName;

        public frmCauHinhMappingKySo()
        {
            InitializeComponent();
        }

        private string ActorLoginName
        {
            get { return (UserDTO.LoginName ?? string.Empty).Trim(); }
        }

        private string SelectedLoginName
        {
            get { return Convert.ToString(cboUser.EditValue).Trim(); }
        }

        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString());
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private void frmCauHinhMappingKySo_Load(object sender, EventArgs e)
        {
            try
            {
                ReloadUsers();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Không mở được Mapping ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void ClearMapping()
        {
            loadedLoginName = null;
            groupMapping.Enabled = false;
            btnLuu.Enabled = false;
            txtLoginName.Text = string.Empty;
            txtMappingType.Text = "HISLogin";
            txtMappingUserId.Text = string.Empty;
            txtUserFullName.Text = string.Empty;
            txtCCCD.Text = string.Empty;
            txtSignatureType.Text = string.Empty;
            txtSignatureUserName.Text = string.Empty;
            txtSignaturePassword.Text = string.Empty;
            txtSsoUserName.Text = string.Empty;
            txtSsoPassword.Text = string.Empty;
            chkUserActive.Checked = true;
        }

        private void ReloadUsers()
        {
            string selectedLogin = SelectedLoginName;
            ClearMapping();
            loadingUsers = true;
            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    DataTable users = DigitalSignatureBUS.GetMappingUsersForAdmin(ActorLoginName, connection);
                    cboUser.Properties.DataSource = users;
                    cboUser.Properties.ValueMember = "LoginName";
                    cboUser.Properties.DisplayMember = "LoginName";
                    cboUser.EditValue = null;
                    foreach (DataRow row in users.Rows)
                    {
                        if (string.Equals(Convert.ToString(row["LoginName"]), selectedLogin,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            cboUser.EditValue = selectedLogin;
                            break;
                        }
                    }
                }
            }
            finally
            {
                loadingUsers = false;
            }
            if (SelectedLoginName.Length > 0)
                LoadSelectedUser();
            else
                SetStatus("Chọn người dùng cần cấu hình mapping ký số.", false);
        }

        private void cboUser_EditValueChanged(object sender, EventArgs e)
        {
            if (loadingUsers) return;
            try { LoadSelectedUser(); }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
                XtraMessageBox.Show(this, ex.Message, "Không tải được mapping ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSelectedUser()
        {
            string selectedLogin = SelectedLoginName;
            // Clear before reading: failed loads must never expose/save the previous user's mapping.
            ClearMapping();
            if (selectedLogin.Length == 0)
            {
                SetStatus("Chọn người dùng cần cấu hình mapping ký số.", false);
                return;
            }
            DigitalSignatureConfigurationDTO item;
            using (SqlConnection connection = OpenConnection())
            {
                item = DigitalSignatureBUS.GetUserMappingForAdmin(selectedLogin, ActorLoginName, connection);
            }
            DataRowView selected = cboUser.GetSelectedDataRow() as DataRowView;
            string selectedFullName = selected == null ? selectedLogin : Convert.ToString(selected["FullName"]);
            txtLoginName.Text = selectedLogin;
            txtMappingType.Text = item.MappingType;
            txtMappingUserId.Text = item.MappingUserId;
            txtUserFullName.Text = string.IsNullOrWhiteSpace(item.UserFullName) ? selectedFullName : item.UserFullName;
            txtCCCD.Text = item.CCCD;
            txtSignatureType.Text = item.SignatureType.HasValue ? item.SignatureType.Value.ToString() : string.Empty;
            txtSignatureUserName.Text = item.SignatureUserName;
            txtSignaturePassword.Text = item.SignaturePassword;
            txtSsoUserName.Text = string.IsNullOrWhiteSpace(item.SsoPassword) ? string.Empty : item.SsoUserName;
            txtSsoPassword.Text = item.SsoPassword;
            chkUserActive.Checked = item.UserIsActive;
            loadedLoginName = selectedLogin;
            groupMapping.Enabled = true;
            btnLuu.Enabled = true;
            SetStatus("Đang cấu hình ký số cho: " + selectedLogin, false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string selectedLogin = SelectedLoginName;
            if (string.IsNullOrWhiteSpace(loadedLoginName) ||
                !string.Equals(selectedLogin, loadedLoginName, StringComparison.OrdinalIgnoreCase))
            {
                XtraMessageBox.Show(this, "Vui lòng chọn và tải đúng người dùng cần mapping.",
                    "Mapping ký số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnLuu.Enabled = false;
            try
            {
                string typeText = txtSignatureType.Text.Trim();
                int signatureType = 0;
                if (typeText.Length > 0 && (!int.TryParse(typeText, out signatureType) || signatureType <= 0))
                    throw new ArgumentException("Signature type phải là số nguyên dương hoặc để trống.");
                DigitalSignatureConfigurationDTO item = new DigitalSignatureConfigurationDTO
                {
                    LoginName = selectedLogin,
                    MappingType = txtMappingType.Text.Trim(),
                    MappingUserId = txtMappingUserId.Text.Trim(),
                    UserFullName = txtUserFullName.Text.Trim(),
                    CCCD = txtCCCD.Text.Trim(),
                    SignatureType = typeText.Length == 0 ? (int?)null : signatureType,
                    SignatureUserName = txtSignatureUserName.Text.Trim(),
                    SignaturePassword = txtSignaturePassword.Text,
                    SsoUserName = txtSsoUserName.Text.Trim(),
                    SsoPassword = txtSsoPassword.Text,
                    UserIsActive = chkUserActive.Checked
                };
                using (SqlConnection connection = OpenConnection())
                {
                    DigitalSignatureBUS.SaveUserMappingForAdmin(item, ActorLoginName, connection);
                }
                DataRowView selected = cboUser.GetSelectedDataRow() as DataRowView;
                if (selected != null)
                {
                    selected["HasMapping"] = true;
                    selected["MappingIsActive"] = item.UserIsActive;
                }
                SetStatus("Đã lưu mapping ký số cho: " + selectedLogin, false);
                XtraMessageBox.Show(this, "Đã lưu mapping ký số cho người dùng " + selectedLogin + ".",
                    "Mapping ký số", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
                XtraMessageBox.Show(this, ex.Message, "Không lưu được mapping ký số",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLuu.Enabled = !string.IsNullOrWhiteSpace(loadedLoginName);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try { ReloadUsers(); }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
                XtraMessageBox.Show(this, ex.Message, "Không tải được danh sách người dùng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMappingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (txtMappingType.Text)
            {
                case "HISUserId": txtMappingUserId.ToolTip = "Sys_Users.User_Id (số nguyên dương)"; break;
                case "HISNhanVienId": txtMappingUserId.ToolTip = "NhanVien.Nhanvien_Id (số nguyên dương)"; break;
                case "HISPatientId": txtMappingUserId.ToolTip = "DM_BenhNhan.BenhNhan_Id (số nguyên dương)"; break;
                case "HINNOUserId": txtMappingUserId.ToolTip = "Mã tài khoản Portal"; break;
                default: txtMappingUserId.ToolTip = "Sys_Users.User_Code (tên đăng nhập HIS)"; break;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetStatus(string message, bool error)
        {
            lblStatus.Text = message;
            lblStatus.Appearance.ForeColor = error ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
            lblStatus.Appearance.Options.UseForeColor = true;
        }
    }
}
