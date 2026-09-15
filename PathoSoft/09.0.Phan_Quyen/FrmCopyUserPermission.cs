using System;
using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class FrmCopyUserPermission : XtraForm
    {
        private readonly CopyUserPermissionBus _bus;

        public FrmCopyUserPermission()
        {
            InitializeComponent();
            _bus = new CopyUserPermissionBus();
        }

        private void FrmCopyUserPermission_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            ExecuteCopy();
        }

        private void LoadUsers()
        {
            try
            {
                UserPermissionBus userBus = new UserPermissionBus();
                DataTable users = userBus.GetAllUsers();

                cboSourceUser.DataSource = users.Copy();
                cboSourceUser.DisplayMember = "UserName";
                cboSourceUser.ValueMember = "UserID";

                cboTargetUser.DataSource = users;
                cboTargetUser.DisplayMember = "UserName";
                cboTargetUser.ValueMember = "UserID";
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách user", ex);
            }
        }

        private bool ValidateBeforeCopy(out CopyUserPermissionDto dto, out string message)
        {
            dto = new CopyUserPermissionDto
            {
                SourceUserID = ParseInt(cboSourceUser.SelectedValue),
                TargetUserID = ParseInt(cboTargetUser.SelectedValue),
                CopyFunctionPermission = chkCopyFunction.Checked,
                CopyActionPermission = chkCopyAction.Checked,
                ReplaceExistingPermission = chkReplace.Checked,
                CreatedBy = Environment.UserName ?? string.Empty
            };

            return _bus.ValidateCopy(dto, out message);
        }

        private void ExecuteCopy()
        {
            try
            {
                CopyUserPermissionDto dto;
                string message;
                if (!ValidateBeforeCopy(out dto, out message))
                {
                    ShowInfo(message);
                    return;
                }

                DialogResult confirm = XtraMessageBox.Show(this,
                    "Xác nhận copy quyền?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                int result = _bus.ExecuteCopy(dto);
                ShowInfo(string.Format("Copy quyền thành công: {0} dòng.", result));
            }
            catch (Exception ex)
            {
                ShowError("Copy quyền", ex);
            }
        }

        private int ParseInt(object value)
        {
            int result;
            if (value == null)
            {
                return 0;
            }

            return int.TryParse(value.ToString(), out result) ? result : 0;
        }

        private void ShowInfo(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string actionName, Exception ex)
        {
            XtraMessageBox.Show(this,
                string.Format("{0} lỗi: {1}", actionName, ex.Message),
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
