using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class frmUser : XtraForm
    {
        private int _userId;
        private bool _loading;

        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            ReloadData();
            ClearForm();
        }

        private void ReloadData()
        {
            using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                connection.Open();
                DataTable employees = NhanVienGPBBUS.GetDangSuDung(connection);
                cboNhanVien.Properties.DataSource = employees;
                cboNhanVien.Properties.ValueMember = "IDBS";
                cboNhanVien.Properties.DisplayMember = "HoTen";
                grdUser.DataSource = NhanVienGPBBUS.GetUsers(connection);
            }
        }

        private void ClearForm()
        {
            _loading = true;
            _userId = 0;
            cboNhanVien.EditValue = null;
            txtUserID.Text = string.Empty;
            txtMatKhau.Text = string.Empty;
            txtTenUser.Text = string.Empty;
            txtPhanLoai.Text = string.Empty;
            txtCDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            chkTinhTrang.Checked = true;
            chkChoPhepGhiDe.Checked = false;
            txtUserID.Properties.ReadOnly = false;
            _loading = false;
        }

        private void cboNhanVien_EditValueChanged(object sender, EventArgs e)
        {
            if (_loading || cboNhanVien.EditValue == null) return;
            DataRowView selected = cboNhanVien.GetSelectedDataRow() as DataRowView;
            if (selected == null) return;
            txtTenUser.Text = Convert.ToString(selected["HoTen"]);
            txtPhanLoai.Text = Convert.ToString(selected["TenPhanLoai"]);
            chkChoPhepGhiDe.Enabled = selected["ChoPhepGhiDe"] != DBNull.Value &&
                Convert.ToBoolean(selected["ChoPhepGhiDe"]);
            if (!chkChoPhepGhiDe.Enabled) chkChoPhepGhiDe.Checked = false;
            if (_userId == 0)
            {
                txtUserID.Text = TaoTenDangNhap(Convert.ToString(selected["HoTen"]));
            }
        }

        private static string TaoTenDangNhap(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return string.Empty;

            string normalized = hoTen.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder plain = new StringBuilder(normalized.Length);
            foreach (char character in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(character);
                if (category == UnicodeCategory.NonSpacingMark) continue;
                if (character == 'đ') plain.Append('d');
                else if (character == 'Đ') plain.Append('D');
                else if (char.IsLetterOrDigit(character) || char.IsWhiteSpace(character))
                    plain.Append(character);
            }

            string[] parts = plain.ToString().Normalize(NormalizationForm.FormC)
                .Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return string.Empty;

            StringBuilder loginName = new StringBuilder(parts[parts.Length - 1].ToLowerInvariant());
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (parts[i].Length > 0)
                    loginName.Append(char.ToLowerInvariant(parts[i][0]));
            }
            return loginName.ToString();
        }

        private void gvUser_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRow row = gvUser.GetFocusedDataRow();
            if (row == null) return;
            _loading = true;
            _userId = Convert.ToInt32(row["UserID"]);
            cboNhanVien.EditValue = row["IDBS"] == DBNull.Value ? null : row["IDBS"];
            txtUserID.Text = Convert.ToString(row["LoginName"]);
            txtMatKhau.Text = string.Empty;
            txtTenUser.Text = Convert.ToString(row["FullName"]);
            txtPhanLoai.Text = Convert.ToString(row["TenPhanLoai"]);
            txtCDate.Text = row["CreatedDate"] == DBNull.Value ? string.Empty
                : Convert.ToDateTime(row["CreatedDate"]).ToString("dd/MM/yyyy HH:mm");
            chkTinhTrang.Checked = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]);
            chkChoPhepGhiDe.Checked = row["ChoPhepGhiDe"] != DBNull.Value && Convert.ToBoolean(row["ChoPhepGhiDe"]);
            chkChoPhepGhiDe.Enabled = row["QuyenGhiDeNhanSu"] != DBNull.Value && Convert.ToBoolean(row["QuyenGhiDeNhanSu"]);
            txtUserID.Properties.ReadOnly = true;
            _loading = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Tên này được lưu đồng thời vào LoginName và UserName; mã nhân viên lấy từ danh mục GPB.
                string loginName = txtUserID.Text.Trim();
                string encrypted = string.IsNullOrWhiteSpace(txtMatKhau.Text) ? null
                    : Uit.it_Encryt.EncryptMD5(txtMatKhau.Text, true);
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    NhanVienGPBBUS.SaveUser(new GPBUserDTO
                    {
                        UserID = _userId,
                        IDBS = Convert.ToString(cboNhanVien.EditValue),
                        LoginName = loginName,
                        PasswordHash = encrypted,
                        IsActive = chkTinhTrang.Checked,
                        ChoPhepGhiDe = chkChoPhepGhiDe.Checked,
                        UpdatedBy = UserDTO.LoginName
                    }, connection);
                }
                XtraMessageBox.Show(_userId == 0 ? "Đã tạo tài khoản." : "Đã cập nhật tài khoản.",
                    "Người dùng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không thể lưu người dùng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (_userId <= 0)
            {
                XtraMessageBox.Show("Chưa chọn tài khoản cần ngưng.");
                return;
            }
            if (XtraMessageBox.Show("Ngưng sử dụng tài khoản đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    NhanVienGPBBUS.DeactivateUser(_userId, UserDTO.LoginName, connection);
                }
                ReloadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không thể ngưng tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { ClearForm(); }
        private void btnThoat_Click(object sender, EventArgs e) { Close(); }
    }
}
