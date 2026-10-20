using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using DevExpress.XtraEditors;
using BUS;
using DTO;
using System.Data.SqlClient;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace PathoSoft
{
    public partial class frm_HC_DanhMucNCC : DevExpress.XtraEditors.XtraForm
    {
        private HC_DMNhaCungCap_BUS nccBUS = new HC_DMNhaCungCap_BUS();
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

        public frm_HC_DanhMucNCC()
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
            gridControlNCC.DataSource = nccBUS.HC_GetDanhMucNCC_BUS(conpk);
        }

        /// <summary>
        /// Reset form về trạng thái ban đầu
        /// </summary>
        private void ResetForm()
        {
            txtMaNCC.Text = string.Empty;
            txtTenNCC.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            txtSoDT.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMaSoThue.Text = string.Empty;
            chkTrangThai.Checked = false; // Mặc định là hoạt động (0)
            dtpNgayTao.DateTime = DateTime.Now;
            txtMaNCC.Enabled = false; // Luôn vô hiệu hóa
            isAdding = false;
            isEditing = false;
            SetButtonState(true, true, false); // Bật Thêm, Xóa; tắt Lưu
            txtTenNCC.Enabled = false;
            txtDiaChi.Enabled = false;
            txtSoDT.Enabled = false;
            txtEmail.Enabled = false;
            txtMaSoThue.Enabled = false;
            //chkTrangThai.Enabled = false;
            dtpNgayTao.Enabled = false;
        }

        /// <summary>
        /// Cài đặt trạng thái các nút
        /// </summary>
        private void SetButtonState(bool themEnabled, bool xoaEnabled, bool luuEnabled)
        {
            btnThem.Enabled = themEnabled;
            //btnSua.Enabled = xoaEnabled; // btnSua dùng chung trạng thái với btnXoa
            btnXoa.Enabled = xoaEnabled;
            btnLuu.Enabled = luuEnabled;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                ResetForm();
                isAdding = true;
                isEditing = false;
                
                SetButtonState(false, false, true); // Tắt Thêm, Sửa, Xóa; bật Lưu
                txtTenNCC.Enabled = true;
                txtDiaChi.Enabled = true;
                txtSoDT.Enabled = true;
                txtEmail.Enabled = true;
                txtMaSoThue.Enabled = true;
                chkTrangThai.Enabled = true;
                dtpNgayTao.Enabled = true;
                txtTenNCC.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chuẩn bị thêm mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
             try
            {
                if (string.IsNullOrEmpty(txtMaNCC.Text))
                {
                    XtraMessageBox.Show("Vui lòng chọn nhà cung cấp để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (nccBUS.HC_XoaNCC_BUS(txtMaNCC.Text.Trim(), conpk))
                    {
                        XtraMessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGridData();
                        ResetForm();
                        
                    }
                    btnLamMoi_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(txtTenNCC.Text))
            {
                XtraMessageBox.Show("Tên nhà cung cấp không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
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
                if (string.IsNullOrEmpty(txtMaNCC.Text))
                {
                    XtraMessageBox.Show("Vui lòng chọn nhà cung cấp để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                isAdding = false;
                isEditing = true;
                SetButtonState(false, false, true); // Tắt Thêm, Sửa, Xóa; bật Lưu
                txtTenNCC.Enabled = true;
                txtDiaChi.Enabled = true;
                txtSoDT.Enabled = true;
                txtEmail.Enabled = true;
                txtMaSoThue.Enabled = true;
                chkTrangThai.Enabled = true;
                dtpNgayTao.Enabled = true;
                txtTenNCC.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chuẩn bị sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) 
                    return;

                HC_NhaCungCap_DTO ncc = new HC_NhaCungCap_DTO
                {
                    MaNhaCungCap = txtMaNCC.Text.Trim(), // Sẽ được sinh tự động ở BUS nếu thêm
                    TenNhaCungCap = txtTenNCC.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = txtSoDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MaSoThue = txtMaSoThue.Text.Trim(),
                    TrangThai = chkTrangThai.Checked ? 1 : 0, // 1 = Ngừng sử dụng, 0 = Hoạt động
                    
                };

                if (isAdding)
                {
                    if (nccBUS.HC_ThemNCC_BUS(ncc, conpk))
                    {
                        XtraMessageBox.Show(string.Format("Thêm nhà cung cấp thành công! Mã: {0}", ncc.MaNhaCungCap), 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //XtraMessageBox.Show("Thêm nhà cung cấp thành công! Mã: {ncc.MaNhaCungCap}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGridData();
                        ResetForm();
                    }
                }
                else if (isEditing)
                {
                    ncc.MaNhaCungCap = txtMaNCC.Text.Trim(); // Giữ mã cũ khi sửa
                    if (nccBUS.HC_SuaNCC_BUS(conpk, ncc ))
                    {
                        XtraMessageBox.Show("Sửa nhà cung cấp thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGridData();
                        ResetForm();
                    }
                }
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridControlNCC_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridViewNCC.FocusedRowHandle >= 0)
                {
                    DataRow row = gridViewNCC.GetDataRow(gridViewNCC.FocusedRowHandle);
                    txtMaNCC.Text = row["MaNhaCungCap"].ToString();
                    txtTenNCC.Text = row["TenNhaCungCap"].ToString();
                    txtDiaChi.Text = row["DiaChi"].ToString();
                    txtSoDT.Text = row["SoDienThoai"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtMaSoThue.Text = row["MaSoThue"].ToString();
                    // TrangThai: 0 = Hoạt động, 1 = Ngừng sử dụng
                    chkTrangThai.Checked = Convert.ToInt32(row["TrangThai"]) == 1;
                    txtMaNCC.Enabled = false;
                    isAdding = false;
                    isEditing = false;
                    SetButtonState(true, true, true); // Bật Thêm, Sửa, Xóa; tắt Lưu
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