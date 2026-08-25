namespace PathoSoft
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Windows.Forms;
    using DevExpress.XtraEditors;
    using DevExpress.XtraGrid.Views.Grid;
    using BUS;
    using DTO;
    using global::BUS;

    // Form quản lý danh mục đơn vị tính
    public partial class frm_HC_DanhMucDonViTinh : XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private HC_DanhMucDonViTinh_BUS bus = new HC_DanhMucDonViTinh_BUS();
    
        private bool isEditMode = false;

        public frm_HC_DanhMucDonViTinh()
        {
            InitializeComponent();
        }

        // Lấy chuỗi kết nối
        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        // Mở kết nối database
        public void CnPKham()
        {
            try
            {
                // Nếu kết nối đã tồn tại và đang mở, không làm gì
                if (conpk != null && conpk.State == ConnectionState.Open)
                {
                    return;
                }
                // Nếu kết nối tồn tại nhưng không ở trạng thái Closed, đóng và giải phóng
                if (conpk != null && conpk.State != ConnectionState.Closed)
                {
                    conpk.Close();
                    conpk.Dispose();
                }
                // Tạo kết nối mới
                getConnectStringPK();
                conpk = new SqlConnection(_strConnectPK);
                conpk.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi mở kết nối database: " + ex.Message);
            }
        }

        // Load dữ liệu khi form khởi động
        private void frmHC_DanhMucDonViTinh_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                ResetForm();
                LoadGrid();
                LoadGridLookUp();
                
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khởi tạo form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load dữ liệu vào grid
        private void LoadGrid()
        {
            DataTable dt = bus.HC_GetDMDonViTinh_BUS(conpk, null);
            // Thêm cột hiển thị tiếng Việt cho CapDonViTinh và TrangThai
            dt.Columns.Add("CapDonViTinhText", typeof(string));
            dt.Columns.Add("TrangThaiText", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                int capDonViTinh = Convert.ToInt32(row["CapDonViTinh"]);
                row["CapDonViTinhText"] = capDonViTinh == 1 ? "Cấp 1" : "Cấp nhỏ nhất";
                int trangThai = Convert.ToInt32(row["TrangThai"]);
                row["TrangThaiText"] = trangThai == 0 ? "Đang sử dụng" : "Ngừng sử dụng";
            }
            gridControl.DataSource = dt;
        }

        // Load dữ liệu vào GridLookUpEdit cấp đơn vị tính
        private void LoadGridLookUp()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Value", typeof(int));
            dt.Columns.Add("Name", typeof(string));

            // Đổ dữ liệu từ enum CapDonViTinh
            dt.Rows.Add(1, "Cấp 1");
            dt.Rows.Add(2, "Cấp nhỏ nhất");

            gridLookUpEditCapDonViTinh.Properties.DataSource = dt;
            gridLookUpEditCapDonViTinh.Properties.ValueMember = "Value";
            gridLookUpEditCapDonViTinh.Properties.DisplayMember = "Name";
            gridLookUpEditCapDonViTinh.Properties.View.Columns.Clear();
            gridLookUpEditCapDonViTinh.Properties.View.Columns.AddField("Name").Visible = true;
            gridLookUpEditCapDonViTinh.Properties.View.Columns["Name"].Caption = "Cấp đơn vị tính";
            gridLookUpEditCapDonViTinh.Properties.NullText = "";
            gridLookUpEditCapDonViTinh.Properties.AutoComplete = true;
            gridLookUpEditCapDonViTinh.Properties.ImmediatePopup = true;
            gridLookUpEditCapDonViTinh.EditValue = 1; // Mặc định chọn "Cấp 1"
        }

        // Reset form về trạng thái ban đầu
        private void ResetForm()
        {
            txtMaDonViTinh.Text = bus.HC_GenerateMaDonViTinh_BUS(conpk);
            txtTenDonViTinh.Text = "";
            gridLookUpEditCapDonViTinh.EditValue = 1; // Mặc định chọn "Cấp 1"
            chkTrangThai.Checked = true;
            txtMoTa.Text = "";
            isEditMode = false;
            txtMaDonViTinh.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Xử lý nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                HC_DanhMucDonViTinh_DTO dvt = new HC_DanhMucDonViTinh_DTO();
                dvt.MaDonViTinh = txtMaDonViTinh.Text;
                dvt.TenDonViTinh = txtTenDonViTinh.Text;
                dvt.CapDonViTinh = Convert.ToInt32(gridLookUpEditCapDonViTinh.EditValue); // Lấy giá trị từ GridLookUpEdit
                dvt.TrangThai = chkTrangThai.Checked ? 0 : 1;
                dvt.MoTa = txtMoTa.Text;
                bus.HC_InsDMDonViTinh_BUS(conpk, dvt);
                LoadGrid();
                ResetForm();
                XtraMessageBox.Show("Thêm đơn vị tính thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isEditMode)
                {
                    if (gridView.FocusedRowHandle >= 0)
                    {
                        isEditMode = true;
                        txtMaDonViTinh.Enabled = false;
                        btnThem.Enabled = false;
                        btnXoa.Enabled = false;
                    }
                    else
                    {
                        XtraMessageBox.Show("Vui lòng chọn một đơn vị tính để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    HC_DanhMucDonViTinh_DTO dvt = new HC_DanhMucDonViTinh_DTO();
                    dvt.MaDonViTinh = txtMaDonViTinh.Text;
                    dvt.TenDonViTinh = txtTenDonViTinh.Text;
                    dvt.CapDonViTinh = Convert.ToInt32(gridLookUpEditCapDonViTinh.EditValue); // Lấy giá trị từ GridLookUpEdit
                    dvt.TrangThai = chkTrangThai.Checked ? 0 : 1;
                    dvt.MoTa = txtMoTa.Text;
                    bus.HC_UpdDMDonViTinh_BUS(conpk, dvt);
                    LoadGrid();
                    ResetForm();
                    XtraMessageBox.Show("Sửa đơn vị tính thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridView.FocusedRowHandle >= 0)
                {
                    string maDonViTinh = gridView.GetFocusedRowCellValue("MaDonViTinh").ToString();
                    if (XtraMessageBox.Show("Bạn có chắc muốn xóa đơn vị tính " + maDonViTinh + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        bus.HC_DelDMDonViTinh_BUS(conpk, maDonViTinh);
                        LoadGrid();
                        ResetForm();
                        XtraMessageBox.Show("Xóa đơn vị tính thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    XtraMessageBox.Show("Vui lòng chọn một đơn vị tính để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Bỏ qua
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // Xử lý nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (conpk != null && conpk.State == ConnectionState.Open)
                {
                    conpk.Close();
                    conpk.Dispose();
                    conpk = null;
                }
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi đóng form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý chọn dòng trên grid
        private void gridView_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle >= 0)
            {
                txtMaDonViTinh.Text = gridView.GetRowCellValue(e.FocusedRowHandle, "MaDonViTinh").ToString();
                txtTenDonViTinh.Text = gridView.GetRowCellValue(e.FocusedRowHandle, "TenDonViTinh").ToString();
                gridLookUpEditCapDonViTinh.EditValue = Convert.ToInt32(gridView.GetRowCellValue(e.FocusedRowHandle, "CapDonViTinh"));
                chkTrangThai.Checked = Convert.ToInt32(gridView.GetRowCellValue(e.FocusedRowHandle, "TrangThai")) == 0;
                object moTa = gridView.GetRowCellValue(e.FocusedRowHandle, "MoTa");
                txtMoTa.Text = moTa != null ? moTa.ToString() : "";
            }
        }

        // Đóng form
        private void frmHC_DanhMucDonViTinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (conpk != null && conpk.State == ConnectionState.Open)
                {
                    conpk.Close();
                    conpk.Dispose();
                    conpk = null;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi đóng form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridControl_Click(object sender, EventArgs e)
        {

        }
    }
}