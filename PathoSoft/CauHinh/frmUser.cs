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
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
        }

        public static string _strConnectPK;
        SqlConnection conpk;
        private bool _isLoadingUser;

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            CnPKham();
            LoadUserList();
            ClearFormForNewUser();
        }

        private void ClearFormForNewUser()
        {
            _isLoadingUser = true;
            txtUserID.Text = string.Empty;
            txtMatKhau.Text = string.Empty;
            txtTenUser.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtCDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            chkTinhTrang.Checked = true;
            txtMatKhau.Enabled = true;
            btnThem.Text = "Thêm";
            lstUser.UnSelectAll();
            _isLoadingUser = false;

            txtUserID.Focus();
        }

        private void LoadUserList()
        {
            const string sql = @"SELECT LoginName
                                 FROM dbo.GPB_PQ_User
                                 ORDER BY LoginName";

            using (SqlDataAdapter da = new SqlDataAdapter(sql, conpk))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                lstUser.DataSource = dt;
                lstUser.DisplayMember = "LoginName";
                lstUser.ValueMember = "LoginName";
            }
        }

        private void LoadUserDetail(string userId)
        {
            DataTable dt = GetUserById(userId);

            if (dt.Rows.Count <= 0)
            {
                btnThem.Text = "Thêm";
                txtMatKhau.Text = "";
                txtTenUser.Text = "";
                txtGhiChu.Text = "";
                txtCDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                chkTinhTrang.Checked = true;
                txtMatKhau.Enabled = true;
                return;
            }

            btnThem.Text = "Cập nhật";
            txtMatKhau.Text = Uit.it_Encryt.DecryptMD5(dt.Rows[0]["Passwork"].ToString(), true);
            txtTenUser.Text = dt.Rows[0]["FullName"] == DBNull.Value ? string.Empty : dt.Rows[0]["FullName"].ToString();
            txtGhiChu.Text = dt.Rows[0]["UpdatedBy"] == DBNull.Value ? string.Empty : dt.Rows[0]["UpdatedBy"].ToString();
            txtCDate.Text = dt.Rows[0]["CreatedDate"] == DBNull.Value ? DateTime.Now.ToString("dd/MM/yyyy HH:mm") : Convert.ToDateTime(dt.Rows[0]["CreatedDate"]).ToString("dd/MM/yyyy HH:mm");
            chkTinhTrang.Checked = dt.Rows[0]["IsActive"] != DBNull.Value && Convert.ToBoolean(dt.Rows[0]["IsActive"]);
            txtMatKhau.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string UserID = txtUserID.Text.Trim();
                string MatKhau = Uit.it_Encryt.EncryptMD5(txtMatKhau.Text, true);
                string TenUser = txtTenUser.Text.Trim();
                string ghiChu = txtGhiChu.Text.Trim();
                int tinhTrang = chkTinhTrang.Checked ? 0 : 1;
                DateTime cDate;

                if (string.IsNullOrWhiteSpace(UserID))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập.");
                    txtUserID.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(TenUser))
                {
                    MessageBox.Show("Vui lòng nhập tên người dùng.");
                    txtTenUser.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu.");
                    txtMatKhau.Focus();
                    return;
                }

                //if (!DateTime.TryParse(txtCDate.Text, out cDate))
                //{
                //    MessageBox.Show("Ngày tạo không hợp lệ.");
                //    txtCDate.Focus();
                //    return;
                //}

                DataTable dt = new DataTable();
                dt = KQBUS.check_User(UserID, conpk);
                bool rs;
                if (dt.Rows.Count > 0)
                {
                    
                    rs = KQBUS.upd_User(UserID, MatKhau, TenUser, tinhTrang, ghiChu, conpk);
                    if (rs)
                    {
                       
                        MessageBox.Show("Cập nhật người dùng thành công");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật người dùng thất bại");
                    }
                }
                else
                {
                    
                    rs = KQBUS.ins_User(UserID, MatKhau, TenUser,  tinhTrang, ghiChu, conpk);
                    if (rs)
                    {
                       
                        MessageBox.Show("Thêm người dùng thành công");
                    }
                    else
                    {
                        MessageBox.Show("Thêm người dùng thất bại");
                    }
                }               
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);                
            }
        }

        private void ReloadUserUI(string userId)
        {
            LoadUserList();

            _isLoadingUser = true;
            txtUserID.Text = userId;
            lstUser.SelectedValue = userId;
            _isLoadingUser = false;

            LoadUserDetail(userId);
        }

        private DataTable GetUserById(string userId)
        {
            const string sql = @"SELECT UserID, LoginName, UserName, FullName, CreatedDate, IsActive, UpdatedBy, Passwork
                                 FROM dbo.GPB_PQ_User
                                 WHERE LoginName = @UserID";

            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.VarChar, 50).Value = userId;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
   
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtUserID_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = txtUserID.Text.Trim();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    MessageBox.Show("Vui lòng nhập người dùng cần xóa.");
                    txtUserID.Focus();
                    return;
                }

                DataTable dt = KQBUS.check_User(userId, conpk);
                if (dt.Rows.Count <= 0)
                {
                    MessageBox.Show("Người dùng không tồn tại.");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa người dùng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                using (SqlTransaction tran = conpk.BeginTransaction())
                {
                    try
                    {
                        int userPkId = GetUserPkIdByLoginName(userId, conpk, tran);
                        if (userPkId <= 0)
                        {
                            throw new Exception("Không tìm thấy người dùng.");
                        }

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserActionPermission WHERE UserID = @UserID", conpk, tran))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userPkId);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserFunctionPermission WHERE UserID = @UserID", conpk, tran))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userPkId);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_User WHERE LoginName = @UserID", conpk, tran))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            int affected = cmd.ExecuteNonQuery();
                            if (affected <= 0)
                            {
                                throw new Exception("Không xóa được người dùng.");
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("Xóa người dùng và phân quyền liên quan thành công.");
                txtUserID.Text = string.Empty;
                txtMatKhau.Text = string.Empty;
                txtTenUser.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                txtCDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                chkTinhTrang.Checked = true;
                txtMatKhau.Enabled = true;
                btnThem.Text = "Thêm";
                LoadUserList();
                ClearFormForNewUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearFormForNewUser();
        }

        private void txtUserID_Validated(object sender, EventArgs e)
        {
            if (_isLoadingUser)
            {
                return;
            }

            string UserID = txtUserID.Text.Trim();
            LoadUserDetail(UserID);
        }

        private void lstUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUser.SelectedValue == null)
            {
                return;
            }

            string userId = lstUser.SelectedValue.ToString();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            _isLoadingUser = true;
            txtUserID.Text = userId;
            _isLoadingUser = false;
            LoadUserDetail(userId);
        }

        private int GetUserPkIdByLoginName(string loginName, SqlConnection connection, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT UserID FROM dbo.GPB_PQ_User WHERE LoginName = @LoginName", connection, tran))
            {
                cmd.Parameters.AddWithValue("@LoginName", loginName);
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }
    }
}
