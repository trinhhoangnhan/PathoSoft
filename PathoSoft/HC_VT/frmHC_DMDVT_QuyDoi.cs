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
    public partial class frmHC_DMDVT_QuyDoi : DevExpress.XtraEditors.XtraForm
    {

        private DMDonViTinh_BUS dtuBUS = new DMDonViTinh_BUS();
        private bool isEditing = false;
        private bool isAdding = false;
        public static string _strConnectPK;
        SqlConnection conpk;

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

        public frmHC_DMDVT_QuyDoi()
        {
            InitializeComponent();
            // Gọi hàm CnPKham() để mở kết nối SQL
            CnPKham();

            // Load dữ liệu
            LoadData();
            btnLuu.Enabled = false; // Ẩn nút Lưu ban đầu
        }

        // Load dữ liệu vào GridView và LookUpEdit
        private void LoadData()
        {
            try
            {
                if (dtuBUS == null)
                    throw new Exception("Đối tượng nghiệp vụ chưa được khởi tạo.");

                    // Load danh sách tỷ lệ quy đổi
                    DataTable dtTyLe = dtuBUS.GetTyLeQuyDoi(conpk);
                    if (dtTyLe == null)
                        throw new Exception("Không thể lấy danh sách tỷ lệ quy đổi.");
                    gridControlTyLe.DataSource = dtTyLe;

                    //// Load danh sách đơn vị tính
                    //DataTable dtDVT = dtuBUS.GetDanhMucDonViTinh(conpk);
                    //if (dtDVT == null)
                    //    throw new Exception("Không thể lấy danh sách đơn vị tính.");

                    //if (dtDVT.Columns.Contains("MA_DON_VI_TINH") && dtDVT.Columns.Contains("TEN_DON_VI_TINH"))
                    //{
                    //    lookupDVTCha.Properties.DataSource = dtDVT;
                    //    lookupDVTCha.Properties.DisplayMember = "TEN_DON_VI_TINH";
                    //    lookupDVTCha.Properties.ValueMember = "MA_DON_VI_TINH";
                    //    lookupDVTCon.Properties.DataSource = dtDVT;
                    //    lookupDVTCon.Properties.DisplayMember = "TEN_DON_VI_TINH";
                    //    lookupDVTCon.Properties.ValueMember = "MA_DON_VI_TINH";
                    //}
                    //else
                    //{
                    //    throw new Exception("Dữ liệu đơn vị tính không chứa cột MA_DON_VI_TINH hoặc TEN_DON_VI_TINH.");
                    //}
            
                    // Lấy đơn vị tính cấp 1 cho ĐVT Cha
                    DataTable dtDVTCha = dtuBUS.GetDanhMucDonViTinhTheoCap(1, conpk);
                    if (dtDVTCha == null || dtDVTCha.Rows.Count == 0)
                        throw new Exception("Không thể lấy danh sách đơn vị tính cấp 1.");
                    if (!dtDVTCha.Columns.Contains("MA_DON_VI_TINH") || !dtDVTCha.Columns.Contains("TEN_DON_VI_TINH"))
                        throw new Exception("Dữ liệu đơn vị tính cấp 1 không hợp lệ.");
                    lookupDVTCha.Properties.DataSource = dtDVTCha;
                    lookupDVTCha.Properties.DisplayMember = "TEN_DON_VI_TINH";
                    lookupDVTCha.Properties.ValueMember = "MA_DON_VI_TINH";

                    // Lấy đơn vị tính cấp 2 cho ĐVT Con
                    DataTable dtDVTCon = dtuBUS.GetDanhMucDonViTinhTheoCap(2, conpk);
                    if (dtDVTCon == null || dtDVTCon.Rows.Count == 0)
                        throw new Exception("Không thể lấy danh sách đơn vị tính cấp 2.");
                    if (!dtDVTCon.Columns.Contains("MA_DON_VI_TINH") || !dtDVTCon.Columns.Contains("TEN_DON_VI_TINH"))
                        throw new Exception("Dữ liệu đơn vị tính cấp 2 không hợp lệ.");
                    lookupDVTCon.Properties.DataSource = dtDVTCon;
                    lookupDVTCon.Properties.DisplayMember = "TEN_DON_VI_TINH";
                    lookupDVTCon.Properties.ValueMember = "MA_DON_VI_TINH";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lookupDVTCha_Validating(object sender, CancelEventArgs e)
        {
            if (lookupDVTCha.EditValue == null && isEditing)
            {
                e.Cancel = true;
                MessageBox.Show("Đơn vị tính cha là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lookupDVTCon_Validating(object sender, CancelEventArgs e)
        {
            if (lookupDVTCon.EditValue == null && isEditing)
            {
                e.Cancel = true;
                MessageBox.Show("Đơn vị tính con là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void spinTyLe_Validating(object sender, CancelEventArgs e)
        {
            if (spinTyLe.Value <= 0 && isEditing)
            {
                e.Cancel = true;
                MessageBox.Show("Tỷ lệ quy đổi phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gridViewTyLe_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            try
            {
                if (gridViewTyLe.FocusedRowHandle >= 0)
                {
                    lookupDVTCha.EditValue = gridViewTyLe.GetRowCellValue(e.FocusedRowHandle, "MA_DON_VI_CHA");
                    lookupDVTCon.EditValue = gridViewTyLe.GetRowCellValue(e.FocusedRowHandle, "MA_DON_VI_CON");
                    spinTyLe.Value = Convert.ToDecimal(gridViewTyLe.GetRowCellValue(e.FocusedRowHandle, "TY_LE_QUY_DOI"));
                    txtMoTa.Text = gridViewTyLe.GetRowCellValue(e.FocusedRowHandle, "MO_TA").ToString();
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn tỷ lệ quy đổi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isEditing = true;
            isAdding = true;
            lookupDVTCha.EditValue = null;
            lookupDVTCon.EditValue = null;
            spinTyLe.Value = 0;
            txtMoTa.Text = string.Empty;
            //gridViewTyLe.FocusedRowHandle = -1; // Bỏ chọn dòng
            btnLuu.Enabled = true;
            this.Text = "Thêm tỷ lệ quy đổi";
            lookupDVTCha.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (gridViewTyLe.FocusedRowHandle < 0)
            {
                MessageBox.Show("Vui lòng chọn một tỷ lệ để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isEditing = true;
            isAdding = false;
            btnLuu.Enabled = true;
            this.Text = "Sửa tỷ lệ quy đổi";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridViewTyLe.FocusedRowHandle < 0)
                {
                    MessageBox.Show("Vui lòng chọn một tỷ lệ để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTyLe = gridViewTyLe.GetRowCellValue(gridViewTyLe.FocusedRowHandle, "MA_TY_LE").ToString();
                if (string.IsNullOrEmpty(maTyLe))
                {
                    MessageBox.Show("Mã tỷ lệ không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa tỷ lệ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool result = dtuBUS.XoaTyLeQuyDoi(maTyLe, conpk);
                    if (result)
                    {
                        MessageBox.Show("Xóa tỷ lệ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa tỷ lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tỷ lệ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                HC_TyLeQuyDoi_DTO tyLe = new HC_TyLeQuyDoi_DTO
                {
                    MaTyLe = isAdding ? null : (gridViewTyLe.GetRowCellValue(gridViewTyLe.FocusedRowHandle, "MA_TY_LE") != null ? gridViewTyLe.GetRowCellValue(gridViewTyLe.FocusedRowHandle, "MA_TY_LE").ToString() : null),
                    MaDonViCha = lookupDVTCha.EditValue != null ? lookupDVTCha.EditValue.ToString() : null,
                    MaDonViCon = lookupDVTCon.EditValue != null ? lookupDVTCon.EditValue.ToString() : null,
                    TyLeQuyDoi = spinTyLe.Value,
                    MoTa = txtMoTa.Text
                };
                bool result;
                if (isAdding)
                    result = dtuBUS.ThemTyLeQuyDoi(tyLe, conpk);
                else
                    result = dtuBUS.SuaTyLeQuyDoi(tyLe, conpk);

                if (result)
                {
                    MessageBox.Show(isAdding ? "Thêm tỷ lệ thành công." : "Sửa tỷ lệ thành công.", 
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    isEditing = false;
                    isAdding = false;
                    btnLuu.Enabled = false;
                    this.Text = "Quản lý tỷ lệ quy đổi";
                }
                else
                {
                    MessageBox.Show(isAdding ? "Không thể thêm tỷ lệ." : "Không thể sửa tỷ lệ.", 
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tỷ lệ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            isEditing = false;
            isAdding = false;
            btnLuu.Visible = false;
            this.Text = "Quản lý tỷ lệ quy đổi";
            if (gridViewTyLe.FocusedRowHandle >= 0)
                gridViewTyLe_FocusedRowChanged(null, new FocusedRowChangedEventArgs(-1, gridViewTyLe.FocusedRowHandle));
            else
            {
                lookupDVTCha.EditValue = null;
                lookupDVTCon.EditValue = null;
                spinTyLe.Value = 0;
                txtMoTa.Text = string.Empty;
            }
        }

        // Kiểm tra dữ liệu đầu vào
        private bool ValidateInput()
        {
            if (lookupDVTCha.EditValue == null)
            {
                MessageBox.Show("Đơn vị tính cha là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lookupDVTCha.Focus();
                return false;
            }
            if (lookupDVTCon.EditValue == null)
            {
                MessageBox.Show("Đơn vị tính con là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lookupDVTCon.Focus();
                return false;
            }
            if (spinTyLe.Value <= 0)
            {
                MessageBox.Show("Tỷ lệ quy đổi phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                spinTyLe.Focus();
                return false;
            }
            return true;
        }

        private void frmHC_DMDVT_QuyDoi_Load(object sender, EventArgs e)
        {
           
        }
    }
}