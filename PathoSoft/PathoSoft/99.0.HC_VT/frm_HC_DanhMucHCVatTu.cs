using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DTO;
using BUS;
using System.Drawing;

namespace PathoSoft
{
    /// <summary>
    /// Form quản lý danh mục hàng hóa
    /// Mục đích: Cung cấp giao diện người dùng để thêm, sửa, xóa, import CSV và làm mới danh mục hàng hóa
    /// </summary>
    public partial class frmHC_DanhMucHangHoa : DevExpress.XtraEditors.XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private HC_DanhMucHangHoa_BUS hangHoaBUS = new HC_DanhMucHangHoa_BUS();
        private HC_DanhMucHangHoa_DTO currentHangHoa = new HC_DanhMucHangHoa_DTO();

        public frmHC_DanhMucHangHoa()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Lấy chuỗi kết nối database
        /// </summary>
        public void getConnectStringPK()
        {
            string sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = sConnection;
        }

        /// <summary>
        /// Mở kết nối database
        /// </summary>
        public void CnPKham()
        {
            try
            {
                if (conpk != null && conpk.State == ConnectionState.Open)
                {
                    return;
                }
                if (conpk != null && conpk.State != ConnectionState.Closed)
                {
                    conpk.Close();
                    conpk.Dispose();
                }
                getConnectStringPK();
                conpk = new SqlConnection(_strConnectPK);
                conpk.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi mở kết nối database: " + ex.Message);
            }
        }

        private void frmHC_DanhMucHangHoa_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                LoadGridData();
                // Load dữ liệu ban đầu nếu grid có dữ liệu
                if (viewDSHangHoa.RowCount > 0)
                {
                    viewDSHangHoa.FocusedRowHandle = -1; // Chọn dòng đầu tiên
                    UpdateControlsFromGrid(); // Cập nhật control
                }
                LoadComboBoxes();
                ResetForm();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmHC_DanhMucHangHoa_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conpk != null && conpk.State != ConnectionState.Closed)
            {
                conpk.Close();
                conpk.Dispose();
            }
        }

        /// <summary>
        /// Tải dữ liệu vào GridControl
        /// </summary>
        private void LoadGridData()
        {
            DataTable dt = hangHoaBUS.HC_GetDanhMucHangHoa_BUS(conpk, -1); // Lấy tất cả trạng thái
            gridDSHangHoa.DataSource = dt;
        }

        /// <summary>
        /// Tải dữ liệu vào các ComboBox
        /// </summary>
        private void LoadComboBoxes()
        {
            // Tải danh sách đơn vị tính cấp 1
            DataTable dtDVT1 = new HC_DanhMucDonViTinh_BUS().HC_GetDMDonViTinhByCapAndTrangThai_BUS(conpk, 1,0);
            ComDVT1.Properties.DataSource = dtDVT1;
            //ComDVT1.Properties.DisplayMember = "TenDonViTinh";
            //ComDVT1.Properties.ValueMember = "MaDonViTinh";

            // Tải danh sách đơn vị tính nhỏ nhất
            DataTable dtDVTNhoNhat = new HC_DanhMucDonViTinh_BUS().HC_GetDMDonViTinhByCapAndTrangThai_BUS(conpk, 2,0);
            lueDonViTinhNhoNhat.Properties.DataSource = dtDVTNhoNhat;
            //lueDonViTinhNhoNhat.Properties.DisplayMember = "TenDonViTinh";
            //lueDonViTinhNhoNhat.Properties.ValueMember = "MaDonViTinh";

            // Tải danh sách phân loại
            DataTable dtPhanLoai = new HC_DMPhanLoai_BUS().HC_GetDanhMucPhanLoai_BUS(conpk);
            comPhanLoai.Properties.DataSource = dtPhanLoai;
            //comPhanLoai.Properties.DisplayMember = "TenPhanLoai";
            //comPhanLoai.Properties.ValueMember = "MaPhanLoai";

            // Tải danh sách nhà sản xuất
            DataTable dtNSX = new HC_DMNhaSanXuat_BUS().HC_GetDanhMucNSX_BUS(conpk);
            comNSX.Properties.DataSource = dtNSX;
            //comNSX.Properties.DisplayMember = "TenNhaSanXuat";
            //comNSX.Properties.ValueMember = "MaNhaSanXuat";

            // Tải danh sách nhà cung cấp
            DataTable dtNCC = new HC_DMNhaCungCap_BUS().HC_GetDanhMucNCC_BUS(conpk);
            ComNCC.Properties.DataSource = dtNCC;
            //ComNCC.Properties.DisplayMember = "TenNhaCungCap";
            //ComNCC.Properties.ValueMember = "MaNhaCungCap";
        }

        /// <summary>
        /// Làm mới form
        /// </summary>
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            currentHangHoa = new HC_DanhMucHangHoa_DTO();
            txtMaHoachatVattu.Text = string.Empty;
            txtTen.Text = string.Empty;
            ComDVT1.EditValue = null;
            lueDonViTinhNhoNhat.EditValue = null;
            comPhanLoai.EditValue = null;
            comNSX.EditValue = null;
            ComNCC.EditValue = null;
            txtMoTa.Text = string.Empty;
            chkTrangThai.Checked = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        /// <summary>
        /// Kiểm tra dữ liệu nhập vào trước khi thêm hàng hóa
        /// </summary>
        private bool ValidateHangHoaInput(HC_DanhMucHangHoa_DTO hangHoa)
        {
            try
            {
                // Kiểm tra các trường bắt buộc
                if (string.IsNullOrEmpty(hangHoa.TenHangHoa))
                {
                    XtraMessageBox.Show("Tên hàng hóa không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTen.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(hangHoa.MaDonViTinh))
                {
                    XtraMessageBox.Show("Mã đơn vị tính không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ComDVT1.Focus();
                    return false;
                }

                if (hangHoa.PhanLoaiHangHoa <= 0)
                {
                    XtraMessageBox.Show("Mã phân loại không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    comPhanLoai.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(hangHoa.MaNhaSanXuat))
                {
                    XtraMessageBox.Show("Mã nhà sản xuất không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    comNSX.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(hangHoa.MaNhaCungCap))
                {
                    XtraMessageBox.Show("Mã nhà cung cấp không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ComNCC.Focus();
                    return false;
                }


                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi kiểm tra dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Thêm mới hàng hóa
        /// </summary>
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                HC_DanhMucHangHoa_DTO hangHoa = GetHangHoaFromForm();
                // Kiểm tra dữ liệu trước khi thêm
                if (!ValidateHangHoaInput(hangHoa))
                    return;
                if (string.IsNullOrEmpty(hangHoa.MaHangHoa))
                {
                    hangHoa.MaHangHoa = hangHoaBUS.HC_SinhMaHangHoa_BUS(conpk, Convert.ToInt32(comPhanLoai.EditValue));
                }

               

                hangHoaBUS.HC_InsDanhMucHangHoa_BUS(conpk, hangHoa);
                LoadGridData();
                ResetForm();
                XtraMessageBox.Show("Thêm hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi thêm hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cập nhật hàng hóa
        /// </summary>
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                HC_DanhMucHangHoa_DTO hangHoa = GetHangHoaFromForm();
                hangHoaBUS.HC_UpdDanhMucHangHoa_BUS(conpk, hangHoa);
                LoadGridData();
                ResetForm();
                XtraMessageBox.Show("Cập nhật hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi cập nhật hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xóa hàng hóa
        /// </summary>
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = XtraMessageBox.Show("Bạn có chắc chắn muốn ngừng sử dụng hàng hóa này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    hangHoaBUS.HC_DelDanhMucHangHoa_BUS(conpk, txtMaHoachatVattu.Text);
                    LoadGridData();
                    ResetForm();
                    XtraMessageBox.Show("Ngừng sử dụng hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi xóa hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Thoát form
        /// </summary>
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Import dữ liệu từ CSV
        /// </summary>
        private void btnImportCSV_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "CSV Files (*.csv)|*.csv";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string jsonData = ConvertCSVToJson(openFileDialog.FileName);
                    using (SqlCommand cmd = new SqlCommand("USP_HC_ThemHangHoaTuCSV", conpk))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HangHoaList", jsonData);
                        cmd.ExecuteNonQuery();
                    }
                    LoadGridData();
                    XtraMessageBox.Show("Import CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi import CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Chuyển dữ liệu CSV sang JSON
        /// </summary>
        private string ConvertCSVToJson(string filePath)
        {
            // Đọc file CSV và chuyển thành JSON
            // Code xử lý đọc CSV và tạo JSON tương ứng với cấu trúc bảng GPB_HCDM_HANGHOA
            // (Cần thêm thư viện xử lý CSV như CsvHelper, nhưng vì .NET 3.5 hạn chế, cần custom code)
            // Đây là ví dụ đơn giản, cần triển khai chi tiết tùy theo định dạng CSV
            return "{}"; // Placeholder, cần triển khai thêm logic đọc CSV
        }

        /// <summary>
        /// Lấy dữ liệu từ form vào DTO
        /// </summary>
        private HC_DanhMucHangHoa_DTO GetHangHoaFromForm()
        {
            var editValue = lueDonViTinhNhoNhat.EditValue;
            HC_DanhMucHangHoa_DTO hangHoa = new HC_DanhMucHangHoa_DTO
            {

                MaHangHoa = txtMaHoachatVattu.Text,
                TenHangHoa = txtTen.Text,
                TenKhac ="",
                MaDonViTinh = Uit.it_Parse.ToString( ComDVT1.EditValue),
                MaDonViTinhNhoNhat = editValue != null ? Uit.it_Parse.ToString(editValue)  : null,
                PhanLoaiHangHoa = Uit.it_Parse.ToInteger(comPhanLoai.EditValue),
                MaNhaSanXuat = Uit.it_Parse.ToString(comNSX.EditValue),
                MaNhaCungCap = Uit.it_Parse.ToString(ComNCC.EditValue),
                ViTriLuuKho = "",
                TrangThai = chkTrangThai.Checked ? 0 : 1,
                MoTa = txtMoTa.Text
            };
            return hangHoa;
        }

        
        private void gridViewDSHangHoa_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            
        }

        /// <summary>
        /// Mở form thêm đơn vị tính cấp 1
        /// </summary>
        private void btnThemDVT1_Click(object sender, EventArgs e)
        {
            frm_HC_DanhMucDonViTinh frm = new frm_HC_DanhMucDonViTinh();
            frm.ShowDialog();
            LoadComboBoxes();
        }

        /// <summary>
        /// Mở form thêm đơn vị tính cấp 2
        /// </summary>
        private void btnThemDVT2_Click(object sender, EventArgs e)
        {
            frm_HC_DanhMucDonViTinh frm = new frm_HC_DanhMucDonViTinh();
            frm.ShowDialog();
            LoadComboBoxes();
        }

        /// <summary>
        /// Mở form thêm nhà cung cấp
        /// </summary>
        private void btnNCC_Click(object sender, EventArgs e)
        {
            frm_HC_DanhMucNCC frm = new frm_HC_DanhMucNCC();
            frm.ShowDialog();
            LoadComboBoxes();
        }

        /// <summary>
        /// Mở form thêm nhà sản xuất
        /// </summary>
        private void btnNSX_Click(object sender, EventArgs e)
        {
            //frmHC_DanhMucNSX frm = new frmHC_DanhMucNSX();
            //frm.ShowDialog();
            //LoadComboBoxes();
        }
               
        /// <summary>
        /// Tùy chỉnh hiển thị GridView (tô đỏ chữ, nền xám cho trạng thái ngừng sử dụng)
        /// </summary>
        private void viewDSHangHoa_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                DataRow row = viewDSHangHoa.GetDataRow(e.RowHandle);
                if (Convert.ToInt32(row["TrangThai"]) == 1)
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Silver;
                }
            }
        }

        /// <summary>
        /// Cập nhật thông tin từ dòng được chọn trên grid lên các control
        /// </summary>
        private void UpdateControlsFromGrid()
        {
            try
            {
                if (viewDSHangHoa.FocusedRowHandle >= 0)
                {
                    DataRow row = viewDSHangHoa.GetDataRow(viewDSHangHoa.FocusedRowHandle);
                    if (row != null)
                    {
                        txtMaHoachatVattu.Text = row["MaHangHoa"].ToString();
                        txtTen.Text = row["TenHangHoa"].ToString();
                        //txtTenKhac.Text = row["TenKhac"].ToString();
                        ComDVT1.EditValue = row["MaDonViTinh"].ToString();
                        lueDonViTinhNhoNhat.EditValue = row["MaDonViTinhNhoNhat"].ToString();
                        comPhanLoai.EditValue = Convert.ToInt32(row["PhanLoaiHangHoa"]);
                        comNSX.EditValue = row["MaNhaSanXuat"].ToString();
                        ComNCC.EditValue = row["MaNhaCungCap"].ToString();
                        //txtViTriLuuKho.Text = row["ViTriLuuKho"].ToString();
                        chkTrangThai.Checked = Convert.ToInt32(row["TrangThai"]) == 0;
                        txtMoTa.Text = row["MoTa"].ToString();

                        btnThem.Enabled = false;
                        btnSua.Enabled = true;
                        btnXoa.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi cập nhật control: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Sự kiện chọn hàng hóa từ GridView
        /// </summary>
        private void viewDSHangHoa_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            
        }

        private void gridDSHangHoa_Click(object sender, EventArgs e)
        {
            UpdateControlsFromGrid();
        }

        private void frmHC_DanhMucHangHoa_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (conpk != null && conpk.State != ConnectionState.Closed)
            {
                conpk.Close();
                conpk.Dispose();
            }
        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}