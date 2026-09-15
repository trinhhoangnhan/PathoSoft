using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DTO;

namespace PathoSoft
{
    public partial class frm_HC_DanhMucNSX : DevExpress.XtraEditors.XtraForm
    {
        private readonly HC_DMNhaSanXuat_BUS nsxBUS = new HC_DMNhaSanXuat_BUS();
        private SqlConnection conpk;
        private bool isAdding = false;
        private bool isEditing = false;
        public static string _strConnectPK;
       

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

        public frm_HC_DanhMucNSX()
        {
            InitializeComponent();
            // Gọi hàm CnPKham() để mở kết nối SQL
            CnPKham();            
        }

        private void frmHC_DanhMucNCC_Load(object sender, EventArgs e)
        {
            try
            {
                LoadGridData();
                ResetForm();
                isAdding = false;
                isEditing = false;
                UpdateButtonState();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Tải dữ liệu vào GridControl
        /// </summary>
        private void LoadGridData()
        {
            gridControlNSX.DataSource = nsxBUS.HC_GetDanhMucNSX_BUS(conpk);
        }

        /// <summary>
        /// Reset form về trạng thái ban đầu
        /// </summary>
        private void ResetForm()
        {
            txtMaNSX.Text = string.Empty;
            txtTenNSX.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            txtSoDT.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMaSoThue.Text = string.Empty;
            chkTrangThai.Checked = false; // Mặc định là hoạt động (0)
            chkTrangThai.Checked = true;
            dtpNgayTao.DateTime = DateTime.Now;
            txtMaNSX.Enabled = false; // Luôn vô hiệu hóa
            isAdding = false;
            isEditing = false;
            UpdateButtonState();
           
          
        }

        private void UpdateButtonState()
        {
            btnLamMoi.Visible = true;
            btnThem.Visible = true;
            btnHuy.Visible = true;
            btnThoat.Visible = true;

            btnLamMoi.Enabled = true;
            btnThem.Enabled = true;
            btnHuy.Enabled = true;
            btnThoat.Enabled = true;

            if (isAdding)
            {
                btnLuu.Visible = true;
                btnLuu.Enabled = true;

                btnXoa.Visible = false;
                btnXoa.Enabled = false;
                return;
            }

            if (isEditing)
            {
                btnXoa.Visible = true;
                btnXoa.Enabled = true;

                btnLuu.Visible = true;
                btnLuu.Enabled = true;
                return;
            }

            btnXoa.Visible = true;
            btnXoa.Enabled = false;

            btnLuu.Visible = true;
            btnLuu.Enabled = false;
        }

      

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                ResetForm();
                isAdding = true;
                isEditing = false;
                UpdateButtonState();

                txtMaNSX.Enabled = true;
                txtTenNSX.Enabled = true;
                txtDiaChi.Enabled = true;
                txtSoDT.Enabled = true;
                txtEmail.Enabled = true;
                txtMaSoThue.Enabled = true;
                chkTrangThai.Enabled = true;
                chkTrangThai.Checked = true;
                dtpNgayTao.Enabled = true;
                txtMaNSX.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chuẩn bị thêm mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            bool isChanged = false;
            try
            {
                isAdding = false;
                isEditing = false;

                if (string.IsNullOrWhiteSpace(txtMaNSX.Text))
                {
                    XtraMessageBox.Show("Vui lòng chọn nhà sản xuất để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show("Bạn có chắc muốn xóa nhà sản xuất này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (nsxBUS.HC_XoaNSX_BUS(txtMaNSX.Text.Trim(), conpk))
                    {
                        isChanged = true;
                        XtraMessageBox.Show("Xóa nhà sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (isChanged)
                {
                    LoadGridData();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void gridViewDVT_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            //try
            //{
            //    if (gridViewNCC.FocusedRowHandle >= 0)
            //    {
            //        DataRow row = gridViewNCC.GetDataRow(gridViewNCC.FocusedRowHandle);
            //        txtMaNCC.Text = row["MA_NHA_CUNG_CAP"].ToString();
            //        txtTenNCC.Text = row["TEN_NHA_CUNG_CAP"].ToString();
            //        txtDiaChi.Text = row["DIA_CHI"].ToString();
            //        txtSoDT.Text = row["SO_DIEN_THOAI"].ToString();
            //        txtEmail.Text = row["EMAIL"].ToString();
            //        txtMaSoThue.Text = row["MA_SO_THUE"].ToString();
            //        chkTrangThai.Checked = Convert.ToInt32(row["TRANG_THAI"]) == 1;
            //        dtpNgayTao.DateTime = Convert.ToDateTime(row["NGAY_TAO"]);
            //        txtMaNCC.Enabled = false;
            //        isAdding = false;
            //        isEditing = false;
            //        SetButtonState(true, true, false); // Bật Thêm, Sửa, Xóa; tắt Lưu
            //    }
            //}
            //catch (Exception ex)
            //{
            //    XtraMessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        /// <summary>
        /// Kiểm tra dữ liệu đầu vào
        /// </summary>
        private bool ValidateInput()
        {
           
            if (string.IsNullOrEmpty(txtTenNSX.Text))
            {
                XtraMessageBox.Show("Tên nhà sản xuất không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNSX.Focus();
                return false;
            }
            if (!string.IsNullOrEmpty(txtSoDT.Text) && !System.Text.RegularExpressions.Regex.IsMatch(txtSoDT.Text, @"^\d+$"))
            {
                XtraMessageBox.Show("Số điện thoại chỉ được chứa số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDT.Focus();
                return false;
            }
            return true;
        }

        private void txtSoDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNSX.Text))
                {
                    XtraMessageBox.Show("Vui lòng chọn nhà sản xuất để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isAdding = false;
                isEditing = true;
                UpdateButtonState();
              
                txtMaNSX.Enabled = false;
                txtTenNSX.Enabled = true;
                txtDiaChi.Enabled = true;
                txtSoDT.Enabled = true;
                txtEmail.Enabled = true;
                txtMaSoThue.Enabled = true;
                chkTrangThai.Enabled = true;
                dtpNgayTao.Enabled = true;
                txtTenNSX.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chuẩn bị sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool isChanged = false;
            try
            {
                if (!isAdding && !isEditing)
                {
                    XtraMessageBox.Show("Bạn chưa chọn thao tác thêm hoặc sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!ValidateInput())
                {
                    return;
                }

                HC_DMNhaSanXuat_DTO nsx = new HC_DMNhaSanXuat_DTO
                {
                    MaNhaSanXuat = txtMaNSX.Text.Trim(),
                    TenNhaSanXuat = txtTenNSX.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = txtSoDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MaSoThue = txtMaSoThue.Text.Trim(),
                    TrangThai = chkTrangThai.Checked ? 0 : 1
                };

                if (isAdding)
                {
                    if (nsxBUS.HC_ThemNSX_BUS(nsx, conpk))
                    {
                        isChanged = true;
                        txtMaNSX.Text = nsx.MaNhaSanXuat;
                        XtraMessageBox.Show("Thêm nhà sản xuất thành công! Mã: " + nsx.MaNhaSanXuat, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
                else if (isEditing)
                {
                    if (nsxBUS.HC_SuaNSX_BUS(conpk, nsx))
                    {
                        isChanged = true;
                        XtraMessageBox.Show("Cập nhật nhà sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetForm();
                    }
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (isChanged)
                {
                    LoadGridData();
                }
            }
        }

        private void gridControlNCC_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridViewNSX.FocusedRowHandle >= 0)
                {
                    DataRow row = gridViewNSX.GetDataRow(gridViewNSX.FocusedRowHandle);
                    if (row == null)
                    {
                        return;
                    }

                    txtMaNSX.Text = row["MaNhaSanXuat"].ToString();
                    txtTenNSX.Text = row["TenNhaSanXuat"].ToString();
                    txtDiaChi.Text = row["DiaChi"].ToString();
                    txtSoDT.Text = row["SoDienThoai"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtMaSoThue.Text = row["MaSoThue"].ToString();
                    chkTrangThai.Checked = Convert.ToInt32(row["TrangThai"]) == 0;

                    txtMaNSX.Enabled = false;
                    isAdding = false;
                    isEditing = true;
                    UpdateButtonState();
                  
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            frmHC_DanhMucNCC_Load(sender, e);
        }
    }
}