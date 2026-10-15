// File: PathoSoft/08.0.CauHinh/frmDoiMatKhau.cs
// Version: v2026.10.14.18
// Updated: 2026-10-14
// Changes: Remove signing account operations from password change; preserve password verification/encryption/update behavior.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed || conpk.State == ConnectionState.Broken)
            {
                getConnectStringPK();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private void EnsureConnectionOpen()
        {
            if (conpk == null)
            {
                CnPKham();
            }

            if (conpk.State == ConnectionState.Broken)
            {
                conpk.Close();
            }

            if (conpk.State != ConnectionState.Open)
            {
                conpk.Open();
            }
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                txtUserID.Text = UserDTO.LoginName;
                txtTenUser.Text = UserDTO.Name;
                txtMatKhau.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối dữ liệu.\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string loginName = GetCurrentLoginName();
                string matKhauCu = Convert.ToString(txtMatKhau.Text);
                string matKhauMoi = Convert.ToString(txtMatKhauMoi.Text);
                string matKhauMoi2 = Convert.ToString(txtMatKhauMoi2.Text);

                if (!KiemTraDuLieu(loginName, matKhauCu, matKhauMoi, matKhauMoi2))
                {
                    return;
                }

                // Giữ logic mã hóa mật khẩu cũ đang dùng ở màn hình login.
                // Nếu cột GPB_PQ_User.Passwork đang lưu mật khẩu plain text thì thay encrypted = password.
                string matKhauCuMD5 = Uit.it_Encryt.EncryptMD5(matKhauCu, true);
                string matKhauMoiMD5 = Uit.it_Encryt.EncryptMD5(matKhauMoi, true);

                if (!KiemTraMatKhauHienTai(loginName, matKhauCuMD5))
                {
                    MessageBox.Show("Mật khẩu hiện tại không đúng hoặc tài khoản đã ngưng sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }

                int soDongCapNhat = CapNhatMatKhau(loginName, matKhauCuMD5, matKhauMoiMD5);

                if (soDongCapNhat > 0)
                {
                    MessageBox.Show("Cập nhật mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMatKhau.Text = string.Empty;
                    txtMatKhauMoi.Text = string.Empty;
                    txtMatKhauMoi2.Text = string.Empty;
                    txtMatKhau.Focus();
                }
                else
                {
                    MessageBox.Show("Không cập nhật được mật khẩu. Vui lòng kiểm tra lại tài khoản hoặc mật khẩu hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật mật khẩu.\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetCurrentLoginName()
        {
            string loginName = Convert.ToString(UserDTO.LoginName).Trim();
            if (string.IsNullOrWhiteSpace(loginName))
            {
                loginName = Convert.ToString(txtUserID.Text).Trim();
            }
            return loginName;
        }

        private bool KiemTraDuLieu(string loginName, string matKhauCu, string matKhauMoi, string matKhauMoi2)
        {
            if (string.IsNullOrWhiteSpace(loginName))
            {
                MessageBox.Show("Không xác định được tên đăng nhập hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauCu))
            {
                MessageBox.Show("Chưa nhập mật khẩu hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi))
            {
                MessageBox.Show("Chưa nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi2))
            {
                MessageBox.Show("Chưa nhập lại mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi2.Focus();
                return false;
            }

            if (matKhauMoi != matKhauMoi2)
            {
                MessageBox.Show("Mật khẩu mới không trùng khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi2.SelectAll();
                txtMatKhauMoi2.Focus();
                return false;
            }

            if (matKhauCu == matKhauMoi)
            {
                MessageBox.Show("Mật khẩu mới không được trùng với mật khẩu hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.SelectAll();
                txtMatKhauMoi.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check mật khẩu hiện tại theo bảng mới dbo.GPB_PQ_User.
        /// Dùng SqlCommand + Parameters để chống SQL Injection.
        /// </summary>
        private bool KiemTraMatKhauHienTai(string loginName, string matKhauCuMD5)
        {
            CnPKham();
            EnsureConnectionOpen();

            using (SqlCommand cmd = conpk.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
SELECT COUNT(1)
FROM dbo.GPB_PQ_User
WHERE IsActive = 1
  AND LoginName = @LoginName
  AND Passwork = @Passwork;";

                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = loginName;
                cmd.Parameters.Add("@Passwork", SqlDbType.VarChar, 255).Value = matKhauCuMD5;

                object result = cmd.ExecuteScalar();
                int count = 0;
                if (result != null && result != DBNull.Value)
                {
                    int.TryParse(result.ToString(), out count);
                }
                return count > 0;
            }
        }

        /// <summary>
        /// Cập nhật mật khẩu vào bảng mới dbo.GPB_PQ_User.
        /// WHERE có kèm mật khẩu cũ để tránh cập nhật sai nếu mật khẩu đã thay đổi ở nơi khác.
        /// </summary>
        private int CapNhatMatKhau(string loginName, string matKhauCuMD5, string matKhauMoiMD5)
        {
            CnPKham();
            EnsureConnectionOpen();

            using (SqlCommand cmd = conpk.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
UPDATE dbo.GPB_PQ_User
SET Passwork = @NewPasswork,
    UpdatedDate = GETDATE(),
    UpdatedBy = @UpdatedBy
WHERE IsActive = 1
  AND LoginName = @LoginName
  AND Passwork = @OldPasswork;";

                cmd.Parameters.Add("@NewPasswork", SqlDbType.VarChar, 255).Value = matKhauMoiMD5;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = loginName;
                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = loginName;
                cmd.Parameters.Add("@OldPasswork", SqlDbType.VarChar, 255).Value = matKhauCuMD5;

                return cmd.ExecuteNonQuery();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMatKhau_Validated(object sender, EventArgs e)
        {
            try
            {
                string matKhauCu = Convert.ToString(txtMatKhau.Text);
                if (!string.IsNullOrWhiteSpace(matKhauCu))
                {
                    string loginName = GetCurrentLoginName();
                    string matKhauCuMD5 = Uit.it_Encryt.EncryptMD5(matKhauCu, true);

                    if (!KiemTraMatKhauHienTai(loginName, matKhauCuMD5))
                    {
                        MessageBox.Show("Mật khẩu hiện tại không đúng hoặc tài khoản đã ngưng sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhau.SelectAll();
                        txtMatKhau.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra mật khẩu hiện tại.\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
