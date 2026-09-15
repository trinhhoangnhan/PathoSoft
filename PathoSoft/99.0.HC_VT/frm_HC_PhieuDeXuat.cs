// Artifact ID: e3c579de-9d15-43c7-afc0-962c9dc758af
// Artifact Version ID: 6a8b9c0d-4e5f-4c6a-9b7c-3d4e5f6a7b8c

// Lớp: frmHC_PhieuDeXuat
// Mô tả: Lớp này đại diện cho form quản lý phiếu đề xuất mua hàng trong hệ thống quản lý kho.
// Form này xử lý giao diện và logic để tạo mới, chỉnh sửa, xóa, duyệt và tìm kiếm phiếu đề xuất.
// Sử dụng các điều khiển DevExpress (grid, editor, button) để hiển thị và thao tác dữ liệu.
// Tương tác với cơ sở dữ liệu thông qua các stored procedure để thực hiện các thao tác CRUD.
// Các tính năng chính:
// - Tải và hiển thị danh sách phiếu đề xuất.
// - Tạo phiếu đề xuất mới với mã tự động.
// - Thêm, sửa, xóa chi tiết phiếu (hàng hóa) dựa trên trạng thái dòng (RowState).
//- Tìm kiếm phiếu theo khoảng thời gian.
//- Duyệt, hủy duyệt, chuyển duyệt, hủy chuyển duyệt, in phiếu đề xuất.
// - Quản lý bảng tạm để lưu chi tiết hàng hóa trước khi lưu vào cơ sở dữ liệu.
// Phụ thuộc: Lớp BUS (tầng xử lý nghiệp vụ), DTO (đối tượng truyền dữ liệu), các thành phần DevExpress.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using System.Drawing;
using System.Linq;
using BUS;
using DTO;

namespace PathoSoft
{
    public partial class frm_HC_PhieuDeXuat : DevExpress.XtraEditors.XtraForm
    {
        // Trường: _strConnectPK
        // Mô tả: Lưu chuỗi kết nối đến cơ sở dữ liệu.
        private string _strConnectPK;

        // Trường: conpk
        // Mô tả: Đối tượng SqlConnection dùng để thực hiện các thao tác với cơ sở dữ liệu.
        private SqlConnection conpk;

        // Trường: phieuDeXuatBUS
        // Mô tả: Đối tượng nghiệp vụ để xử lý các thao tác liên quan đến phiếu đề xuất.
        private HC_PhieuDeXuat_BUS phieuDeXuatBUS = new HC_PhieuDeXuat_BUS();

        // Trường: hangHoaBUS
        // Mô tả: Đối tượng nghiệp vụ để xử lý các thao tác liên quan đến hàng hóa.
        private HC_DanhMucHangHoa_BUS hangHoaBUS = new HC_DanhMucHangHoa_BUS();

        // Trường: nhaCungCapBUS
        // Mô tả: Đối tượng nghiệp vụ để xử lý các thao tác liên quan đến nhà cung cấp.
        private HC_DMNhaCungCap_BUS nhaCungCapBUS = new HC_DMNhaCungCap_BUS();

        // Trường: dtHangHoaTemp
        // Mô tả: Bảng tạm (DataTable) để lưu chi tiết hàng hóa trước khi lưu vào cơ sở dữ liệu.
        // Các cột: MaHangHoa, TenHangHoa, SoLuong, TenDonViTinh, TenDonViTinhNhoNhat, TenNhaSanXuat, TenPhanLoai, RowState.
        private DataTable dtHangHoaTemp;

        // Trường: phieuOriginal
        // Mô tả: Đối tượng DTO lưu thông tin phiếu đề xuất gốc để so sánh hoặc khôi phục.
        private HC_PhieuDeXuat_DTO phieuOriginal;

        // Biến cờ ghi nhận là phiếu mới hay phiếu đã tồn tại.
        private bool isNew = false;

        // Constructor: frmHC_PhieuDeXuat
        // Mô tả: Khởi tạo form, thiết lập bảng tạm cho chi tiết hàng hóa và khởi tạo đối tượng DTO gốc.
        public frm_HC_PhieuDeXuat()
        {
            InitializeComponent();
            dtHangHoaTemp = new DataTable();
            dtHangHoaTemp.Columns.Add("MaHangHoa", typeof(string));
            dtHangHoaTemp.Columns.Add("TenHangHoa", typeof(string));
            dtHangHoaTemp.Columns.Add("SoLuong", typeof(decimal));
            dtHangHoaTemp.Columns.Add("SlgTon", typeof(decimal));
            dtHangHoaTemp.Columns.Add("DonGia", typeof(decimal));
            dtHangHoaTemp.Columns.Add("ThanhTien", typeof(double));
            dtHangHoaTemp.Columns.Add("NCC", typeof(int));
            dtHangHoaTemp.Columns.Add("CDate", typeof(DateTime));
            dtHangHoaTemp.Columns.Add("CHost", typeof(string));
            dtHangHoaTemp.Columns.Add("GhiChuHH", typeof(string)); // Thêm cột ghi chú hàng hóa
            dtHangHoaTemp.Columns.Add("TenDonViTinh", typeof(string));
            dtHangHoaTemp.Columns.Add("TenDonViTinhNhoNhat", typeof(string));
            dtHangHoaTemp.Columns.Add("TenNhaSanXuat", typeof(string));
            dtHangHoaTemp.Columns.Add("TenPhanLoai", typeof(string));
            dtHangHoaTemp.Columns.Add("RowState", typeof(string));
            phieuOriginal = new HC_PhieuDeXuat_DTO();
        }

        // Phương thức: getConnectStringPK
        // Mô tả: Lấy chuỗi kết nối đến cơ sở dữ liệu từ phương thức tiện ích.
        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        // Phương thức: CnPKham
        // Mô tả: Thiết lập hoặc tái thiết lập kết nối đến cơ sở dữ liệu.
        // Đảm bảo kết nối được mở trước khi thực hiện các thao tác.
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
                XtraMessageBox.Show("Lỗi mở kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: frmHC_PhieuDeXuat_Load
        // Mô tả: Xử lý sự kiện khi form được tải.
        // Khởi tạo kết nối, tải danh sách phiếu, hàng hóa, nhà cung cấp, đặt ngày mặc định, làm mới form và gán các xử lý sự kiện.
        private void frmHC_PhieuDeXuat_Load(object sender, EventArgs e)
        {
            CnPKham();
            LoadDanhSachPhieu();
            LoadDanhMucHangHoa();
            LoadDanhMucNhaCungCap();
            dateTuNgay.EditValue = DateTime.Now;
            dateDenNgay.EditValue = DateTime.Now;
            ResetForm();
            viewDSHangHoa.OptionsBehavior.Editable = true;
        }

        // Xử lý sự kiện: frmHC_PhieuDeXuat_FormClosing
        // Mô tả: Xử lý sự kiện khi form đóng, đóng và giải phóng kết nối cơ sở dữ liệu nếu đang mở.
        private void frmHC_PhieuDeXuat_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (conpk != null && conpk.State != ConnectionState.Closed)
            {
                conpk.Close();
                conpk.Dispose();
            }
        }

        // Xử lý sự kiện: viewDSHangHoa_RowCellStyle
        // Mô tả: Tùy chỉnh kiểu hiển thị ô trong lưới hàng hóa dựa trên trạng thái dòng (RowState).
        // - Added: Màu xanh.
        // - Modified: Màu đỏ.
        // - Deleted: Màu xám.
        private void viewDSHangHoa_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                GridView View = sender as GridView;
                if (e.RowHandle >= 0)
                {
                    DataRowView drw = (DataRowView)viewDSHangHoa.GetRow(e.RowHandle);
                    if (drw == null)
                        return;
                    string rowState = drw.Row["RowState"].ToString() == "" ? "UnChanged" : drw.Row["RowState"].ToString();
                    if (rowState == "Added")
                    {
                        e.Appearance.ForeColor = Color.Green;
                    }
                    else if (rowState == "Modified")
                    {
                        e.Appearance.ForeColor = Color.Red;
                    }
                    else if (rowState == "Deleted")
                    {
                        e.Appearance.BackColor = Color.Gray;
                    }
                }
            }
            catch (Exception ex)
            {
                Uit.it_Msg.Error("viewDSHangHoa_RowCellStyle " + ex.Message);
            }
        }

        // Xử lý sự kiện: viewDSPhieuPR_RowCellStyle
        // Mô tả: Tùy chỉnh kiểu hiển thị ô trong lưới phiếu đề xuất dựa trên trạng thái (TrangThai).
        // - 0 (Khởi tạo): Màu xanh.
        // - 1 (Chuyển duyệt): Màu tím.
        // - 2 (Đã duyệt): Màu đỏ đậm.
        // - Khác: Màu hồng nhạt.
        private void viewDSPhieuPR_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                GridView View = sender as GridView;
                if (e.RowHandle >= 0)
                {
                    DataRowView drw = (DataRowView)viewDSPhieuPR.GetRow(e.RowHandle);
                    if (drw == null)
                        return;
                    int trangThai;
                    if (int.TryParse(drw.Row["TrangThai"].ToString(), out trangThai))
                    {
                        if (trangThai == 0)
                        {
                            e.Appearance.ForeColor = Color.Green;
                        }
                        else if (trangThai == 1)
                        {
                            e.Appearance.ForeColor = Color.Purple;
                        }
                        else if (trangThai == 2)
                        {
                            e.Appearance.ForeColor = Color.DarkRed;
                        }
                        else
                        {
                            e.Appearance.BackColor = Color.LightCoral;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Uit.it_Msg.Error("viewDSPhieuPR_RowCellStyle " + ex.Message);
            }
        }

        // Xử lý sự kiện: viewDSPhieuPR_CustomColumnDisplayText
        // Mô tả: Tùy chỉnh văn bản hiển thị cho cột TrangThai, chuyển đổi trạng thái số thành văn bản mô tả.
        private void viewDSPhieuPR_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "TrangThai" && e.Value != null)
            {
                int trangThai;
                if (int.TryParse(e.Value.ToString(), out trangThai))
                {
                    e.DisplayText = GetTrangThaiText(trangThai);
                }
            }
        }

        // Phương thức: LoadDanhSachPhieu
        // Mô tả: Tải danh sách phiếu đề xuất từ cơ sở dữ liệu bằng USP_HC_LayDanhSachPhieuDeXuat và gắn vào gridDSPhieuPR.
        private void LoadDanhSachPhieu()
        {
            try
            {
                DataTable dt = phieuDeXuatBUS.HC_GetDanhSachPhieuDeXuat_BUS(conpk, -1);
                gridDSPhieuPR.DataSource = dt;

                // Cấu hình hiển thị các cột giá và thành tiền (kiểm tra tồn tại trước)
                if (viewDSPhieuPR.Columns["DonGia"] != null)
                {
                    viewDSPhieuPR.Columns["DonGia"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["DonGia"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSPhieuPR.Columns["ThanhTien"] != null)
                {
                    viewDSPhieuPR.Columns["ThanhTien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSPhieuPR.Columns["SlgTon"] != null)
                {
                    viewDSPhieuPR.Columns["SlgTon"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["SlgTon"].DisplayFormat.FormatString = "#,##0.####";
                }
                
                viewDSPhieuPR.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: LoadDanhMucHangHoa
        // Mô tả: Tải danh sách hàng hóa từ cơ sở dữ liệu bằng USP_HC_LayDanhSachHangHoa và gắn vào comHangHoa.
        private void LoadDanhMucHangHoa()
        {
            try
            {
                DataTable dt = hangHoaBUS.HC_GetDanhMucHangHoa_BUS(conpk, 0);
                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Danh mục hàng hóa rỗng hoặc chưa được nạp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                comHangHoa.Properties.DataSource = dt;
                comHangHoa.Properties.DisplayMember = "TenHangHoa";
                comHangHoa.Properties.ValueMember = "MaHangHoa";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: LoadDanhMucNhaCungCap
        // Mô tả: Tải danh sách nhà cung cấp từ cơ sở dữ liệu và gắn vào comNCC.
        private void LoadDanhMucNhaCungCap()
        {
            try
            {
                // Thiết lập kết nối cơ sở dữ liệu
                CnPKham();

                // Lấy dữ liệu từ BUS
                DataTable dt = nhaCungCapBUS.HC_GetDanhMucNCC_BUS(conpk);
                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Không có dữ liệu nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Gán nguồn dữ liệu cho combobox
                comNCC.Properties.DataSource = dt;
                comNCC.Properties.DisplayMember = "TenNhaCungCap";
                comNCC.Properties.ValueMember = "MaNhaCungCap";

                // Cấu hình hiển thị cho combobox
                comNCC.Properties.PopupFormMinSize = new Size(500, 300);
                comNCC.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
                comNCC.Properties.ImmediatePopup = true;

                // Cấu hình view
                comNCC.Properties.View.OptionsView.ShowColumnHeaders = true;
                comNCC.Properties.View.OptionsView.ShowIndicator = false;
                comNCC.Properties.View.OptionsView.ColumnAutoWidth = false;

                // Tự động resize columns
                comNCC.Properties.PopulateViewColumns();

                // Làm mới combobox
                comNCC.Properties.View.RefreshData();
                
                System.Diagnostics.Debug.WriteLine($"Đã load {dt.Rows.Count} nhà cung cấp vào comNCC");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải danh sách nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: ResetForm
        // Mô tả: Làm mới form về trạng thái ban đầu, sinh mã phiếu mới, xóa các điều khiển và đặt trạng thái nút.
        private void ResetForm()
        {
            txtMahieu.Text = phieuDeXuatBUS.HC_SinhMaPhieuDeXuat_BUS(conpk);
            comNCC.EditValue = null;
            // Không reset DataSource của comNCC để giữ dữ liệu nhà cung cấp
            // comNCC.Properties.DataSource = null; // Bỏ dòng này
            dtptgMuonNhan.EditValue = null;
            txtMoTa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtTrangThai.Text = GetTrangThaiText(0);
            comHangHoa.EditValue = null;
            txtSlg.Text = string.Empty;
            txtDVT1.Text = string.Empty;
            txtDVT2.Text = string.Empty;
            txtHangSX.Text = string.Empty;
            txtPhanLoai.Text = string.Empty;
            txtGhiChuHH.Text = string.Empty; // Thêm xóa ghi chú hàng hóa
            dtHangHoaTemp.Clear();
            gridDSHangHoa.DataSource = dtHangHoaTemp;
            gridDSPhieuPR.DataSource = null;
            LoadDanhSachPhieu();
            phieuOriginal = new HC_PhieuDeXuat_DTO();
            SetButtonState(0);
            isNew = true;
        }

        // Phương thức: ClearFormInfo
        // Mô tả: Xóa thông tin trên các điều khiển của form, giữ nguyên mã phiếu.
        private void ClearFormInfo()
        {
            comNCC.EditValue = null;
            // Không reset DataSource của comNCC để giữ dữ liệu nhà cung cấp
            // comNCC.Properties.DataSource = null; // Bỏ dòng này
            dtptgMuonNhan.EditValue = null;
            txtMoTa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtTrangThai.Text = GetTrangThaiText(0);
            comHangHoa.EditValue = null;
            txtSlg.Text = string.Empty;
            txtDVT1.Text = string.Empty;
            txtDVT2.Text = string.Empty;
            txtHangSX.Text = string.Empty;
            txtPhanLoai.Text = string.Empty;
            txtGhiChuHH.Text = string.Empty; // Thêm xóa ghi chú hàng hóa
            dtHangHoaTemp.Clear();
            gridDSHangHoa.DataSource = dtHangHoaTemp;
            gridDSPhieuPR.DataSource = null;
            LoadDanhSachPhieu();
            phieuOriginal = new HC_PhieuDeXuat_DTO();
            SetButtonState(0);
        }

        // Phương thức: SetButtonState
        // Mô tả: Kích hoạt hoặc vô hiệu hóa các nút dựa trên trạng thái phiếu (TrangThai).
        private void SetButtonState(int trangThai)
        {
            btnLuu.Enabled = trangThai == 0;
            btnXoa.Enabled = trangThai == 0;
            btnChuyenDuyet.Enabled = trangThai == 0;
            btnDuyet.Enabled = trangThai == 1;
            btnHuyChuyenDuyet.Enabled = trangThai == 1;
            btnHuyDuyet.Enabled = trangThai == 2;
            btnInPR.Enabled = trangThai == 1 || trangThai == 2;
            txtMahieu.Properties.ReadOnly = true;
            comNCC.Properties.ReadOnly = trangThai != 0;
            dtptgMuonNhan.Properties.ReadOnly = trangThai != 0;
            txtMoTa.Properties.ReadOnly = trangThai != 0;
            txtGhiChu.Properties.ReadOnly = trangThai != 0;
            comHangHoa.Properties.ReadOnly = trangThai != 0;
            txtSlg.Properties.ReadOnly = trangThai != 0;
            txtGhiChuHH.Properties.ReadOnly = trangThai != 0; // Thêm control ghi chú hàng hóa
            viewDSHangHoa.OptionsBehavior.Editable = trangThai == 0;
        }

        // Xử lý sự kiện: gridDSPhieuPR_Click
        // Mô tả: Xử lý khi người dùng nhấp vào lưới phiếu đề xuất, tải chi tiết phiếu vào các điều khiển và lưới hàng hóa.
        private void gridDSPhieuPR_Click(object sender, EventArgs e)
        {
            if (viewDSPhieuPR.FocusedRowHandle >= 0)
            {
                try
                {
                    // Xóa các điều khiển liên quan đến hàng hóa
                    ClearControlsHangHoa();
                    isNew = false;

                    DataRow row = viewDSPhieuPR.GetDataRow(viewDSPhieuPR.FocusedRowHandle);
                    
                    // Load thông tin header phiếu
                    LoadPhieuHeaderInfo(row);
                    
                    // Load chi tiết phiếu vào grid
                    LoadChiTietPhieuToGrid(row["MaPhieuDeXuat"].ToString());
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi load thông tin phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Phương thức: ClearControlsHangHoa
        // Mô tả: Xóa các control liên quan đến hàng hóa
        private void ClearControlsHangHoa()
        {
            comHangHoa.EditValue = null;
            txtSlg.Text = string.Empty;
            txtDVT1.Text = string.Empty;
            txtDVT2.Text = string.Empty;
            txtHangSX.Text = string.Empty;
            txtPhanLoai.Text = string.Empty;
            txtGhiChuHH.Text = string.Empty; // Thêm xóa ghi chú hàng hóa
        }

        // Phương thức: LoadPhieuHeaderInfo
        // Mô tả: Load thông tin header của phiếu đề xuất
        private void LoadPhieuHeaderInfo(DataRow row)
        {
            txtMahieu.Text = row["MaPhieuDeXuat"].ToString();
            comNCC.EditValue = row["MaNCC"] != DBNull.Value ? row["MaNCC"].ToString() : null;
            
            if (row["ThoiGianNhanHang"] != DBNull.Value)
            {
                dtptgMuonNhan.EditValue = Convert.ToDateTime(row["ThoiGianNhanHang"]);
            }
            else
            {
                dtptgMuonNhan.EditValue = null;
            }
            
            txtMoTa.Text = row["MoTa"].ToString();
            txtGhiChu.Text = row["GhiChu"].ToString();
            txtTrangThai.Text = GetTrangThaiText(Convert.ToInt32(row["TrangThai"]));
            int trangThai = Convert.ToInt32(row["TrangThai"]);
            SetButtonState(trangThai);

            // Lưu thông tin gốc để so sánh
            SaveOriginalPhieuInfo(row, trangThai);
        }

        // Phương thức: SaveOriginalPhieuInfo
        // Mô tả: Lưu thông tin phiếu gốc để so sánh hoặc khôi phục
        private void SaveOriginalPhieuInfo(DataRow row, int trangThai)
        {
            phieuOriginal.MaPhieuDeXuat = row["MaPhieuDeXuat"].ToString();
            phieuOriginal.MaNCC = row["MaNCC"] != DBNull.Value ? row["MaNCC"].ToString() : null;
            phieuOriginal.NguoiDeXuat = row["NguoiDeXuat"].ToString();
            phieuOriginal.ThoiGianDeXuat = Convert.ToDateTime(row["ThoiGianDeXuat"]);
            phieuOriginal.ThoiGianNhanHang = row["ThoiGianNhanHang"] != DBNull.Value ? Convert.ToDateTime(row["ThoiGianNhanHang"]) : (DateTime?)null;
            phieuOriginal.NguoiChuyen = row["NguoiChuyen"] != DBNull.Value ? row["NguoiChuyen"].ToString() : null;
            phieuOriginal.ThoiGianChuyen = row["ThoiGianChuyen"] != DBNull.Value ? Convert.ToDateTime(row["ThoiGianChuyen"]) : (DateTime?)null;
            phieuOriginal.NguoiDuyet = row["NguoiDuyet"] != DBNull.Value ? row["NguoiDuyet"].ToString() : null;
            phieuOriginal.ThoiGianDuyet = row["ThoiGianDuyet"] != DBNull.Value ? Convert.ToDateTime(row["ThoiGianDuyet"]) : (DateTime?)null;
            phieuOriginal.MoTa = row["MoTa"].ToString();
            phieuOriginal.GhiChu = row["GhiChu"].ToString();
            phieuOriginal.TrangThai = trangThai;
        }

        // Phương thức: LoadChiTietPhieuToGrid
        // Mô tả: Load chi tiết phiếu đề xuất vào grid với đầy đủ thông tin mới
        private void LoadChiTietPhieuToGrid(string maPhieuDeXuat)
        {
            try
            {
                DataTable dt = phieuDeXuatBUS.HC_GetChiTietPhieuDeXuat_BUS(conpk, maPhieuDeXuat);
                dtHangHoaTemp.Clear();
                
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = dtHangHoaTemp.NewRow();
                    
                    // Load thông tin cơ bản
                    newRow["MaHangHoa"] = SafeGetValue(dr, "MaHangHoa");
                    newRow["TenHangHoa"] = SafeGetValue(dr, "TenHangHoa");
                    newRow["SoLuong"] = SafeGetDecimal(dr, "SoLuong");
                    
                    // Load thông tin mới từ cấu trúc bảng
                    newRow["SlgTon"] = SafeGetDecimal(dr, "SlgTon");
                    newRow["DonGia"] = SafeGetInt(dr, "DonGia");
                    newRow["ThanhTien"] = SafeGetDouble(dr, "ThanhTien");
                    newRow["NCC"] = SafeGetInt(dr, "NCC");
                    //newRow["CDate"] = SafeGetDateTime(dr, "CDate");
                    newRow["CHost"] = SafeGetValue(dr, "CHost");
                    newRow["GhiChuHH"] = SafeGetValue(dr, "GhiChuHH"); // Load ghi chú hàng hóa
                    
                    // Load thông tin hiển thị
                    newRow["TenDonViTinh"] = SafeGetValue(dr, "TenDonViTinh");
                    newRow["TenDonViTinhNhoNhat"] = SafeGetValue(dr, "TenDonViTinhNhoNhat");
                    newRow["TenNhaSanXuat"] = SafeGetValue(dr, "TenNhaSanXuat");
                    newRow["TenPhanLoai"] = SafeGetValue(dr, "TenPhanLoai");
                    newRow["RowState"] = "Unchanged";
                    
                    dtHangHoaTemp.Rows.Add(newRow);
                }
                
                gridDSHangHoa.DataSource = dtHangHoaTemp;
                ConfigureGridDisplayFormat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy chi tiết phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: SafeGetValue
        // Mô tả: Lấy giá trị string an toàn từ DataRow
        private string SafeGetValue(DataRow row, string columnName)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(columnName)) 
                    return string.Empty;
                
                var value = row[columnName];
                return value != null && value != DBNull.Value ? value.ToString() : string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi SafeGetValue({columnName}): {ex.Message}");
                return string.Empty;
            }
        }

        // Phương thức: SafeGetDecimal
        // Mô tả: Lấy giá trị decimal an toàn từ DataRow
        private decimal SafeGetDecimal(DataRow row, string columnName)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(columnName)) 
                    return 0m;
                
                var value = row[columnName];
                if (value == null || value == DBNull.Value) 
                    return 0m;
                
                if (decimal.TryParse(value.ToString(), out decimal result))
                    return result;
                
                return 0m;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi SafeGetDecimal({columnName}): {ex.Message}");
                return 0m;
            }
        }

        // Phương thức: SafeGetInt
        // Mô tả: Lấy giá trị int an toàn từ DataRow
        private int SafeGetInt(DataRow row, string columnName)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(columnName)) 
                    return 0;
                
                var value = row[columnName];
                if (value == null || value == DBNull.Value) 
                    return 0;
                
                if (int.TryParse(value.ToString(), out int result))
                    return result;
                
                return 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi SafeGetInt({columnName}): {ex.Message}");
                return 0;
            }
        }

        // Phương thức: SafeGetDouble
        // Mô tả: Lấy giá trị double an toàn từ DataRow
        private double SafeGetDouble(DataRow row, string columnName)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(columnName)) 
                    return 0.0;
                
                var value = row[columnName];
                if (value == null || value == DBNull.Value) 
                    return 0.0;
                
                if (double.TryParse(value.ToString(), out double result))
                    return result;
                
                return 0.0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi SafeGetDouble({columnName}): {ex.Message}");
                return 0.0;
            }
        }

        // Phương thức: SafeGetDateTime
        // Mô tả: Lấy giá trị DateTime an toàn từ DataRow
        private DateTime SafeGetDateTime(DataRow row, string columnName)
        {
            return row[columnName] != DBNull.Value ? Convert.ToDateTime(row[columnName]) : DateTime.Now;
        }

        // Phương thức: ConfigureGridDisplayFormat
        // Mô tả: Cấu hình định dạng hiển thị cho grid chi tiết hàng hóa
        private void ConfigureGridDisplayFormat()
        {
            try
            {
                // Kiểm tra tồn tại cột trước khi định dạng
                if (viewDSHangHoa.Columns["DonGia"] != null)
                {
                    viewDSHangHoa.Columns["DonGia"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSHangHoa.Columns["DonGia"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSHangHoa.Columns["ThanhTien"] != null)
                {
                    viewDSHangHoa.Columns["ThanhTien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSHangHoa.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSHangHoa.Columns["SlgTon"] != null)
                {
                    viewDSHangHoa.Columns["SlgTon"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSHangHoa.Columns["SlgTon"].DisplayFormat.FormatString = "#,##0.####";
                }
                
                if (viewDSHangHoa.Columns["SoLuong"] != null)
                {
                    viewDSHangHoa.Columns["SoLuong"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSHangHoa.Columns["SoLuong"].DisplayFormat.FormatString = "#,##0.####";
                }

                // Cấu hình hiển thị cột GhiChuHH
                if (viewDSHangHoa.Columns["GhiChuHH"] != null)
                {
                    viewDSHangHoa.Columns["GhiChuHH"].Caption = "Ghi chú HH";
                    viewDSHangHoa.Columns["GhiChuHH"].Visible = true;
                    viewDSHangHoa.Columns["GhiChuHH"].Width = 150;
                }

                // Ẩn các cột không cần thiết hiển thị
                if (viewDSHangHoa.Columns["RowState"] != null)
                    viewDSHangHoa.Columns["RowState"].Visible = false;
                
                if (viewDSHangHoa.Columns["CDate"] != null)
                    viewDSHangHoa.Columns["CDate"].Visible = false;
                    
                if (viewDSHangHoa.Columns["CHost"] != null)
                    viewDSHangHoa.Columns["CHost"].Visible = false;

                viewDSHangHoa.BestFitColumns();
            }
            catch (Exception ex)
            {
                // Log lỗi nhưng không hiển thị cho user vì không ảnh hưởng chức năng chính
                System.Diagnostics.Debug.WriteLine("Lỗi cấu hình định dạng grid: " + ex.Message);
            }
        }

        // Xử lý sự kiện: btnThemHangHoa_Click
        // Mô tả: Xử lý khi nhấn nút Thêm hàng hóa, thêm hoặc cập nhật hàng hóa vào bảng tạm dtHangHoaTemp.
        private void btnThemHangHoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure any pending editor changes are committed before you read control values
                viewDSHangHoa.PostEditor();
                viewDSHangHoa.UpdateCurrentRow();

                if (comHangHoa.EditValue == null)
                {
                    XtraMessageBox.Show("Vui lòng chọn một mặt hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal soLuong;
                if (!decimal.TryParse(txtSlg.Text, out soLuong) || soLuong < 0)
                {
                    XtraMessageBox.Show("Số lượng phải là số hợp lệ và không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSlg.Text = "1";
                    return;
                }

                // Keep DonGia consistent with the DataTable column type (int). If you prefer decimal, change the column type.
                decimal donGiaDecimal;
                if (!decimal.TryParse(txtDonGia.Text, out donGiaDecimal) || donGiaDecimal < 0)
                {
                    XtraMessageBox.Show("Đơn giá phải là số hợp lệ và không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGia.Text = "0";
                    return;
                }
                int donGia = (int)Math.Round(donGiaDecimal, MidpointRounding.AwayFromZero);

                DataTable dtHangHoa = (DataTable)comHangHoa.Properties.DataSource;
                if (dtHangHoa == null)
                {
                    XtraMessageBox.Show("Danh mục hàng hóa không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow[] hangHoaRows = dtHangHoa.Select("MaHangHoa = '" + comHangHoa.EditValue.ToString() + "'");
                if (hangHoaRows.Length == 0)
                {
                    XtraMessageBox.Show("Không tìm thấy hàng hóa với MaHangHoa = " + comHangHoa.EditValue.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow hangHoa = hangHoaRows[0];
                string maHangHoa = hangHoa["MaHangHoa"].ToString();
                DataRow[] existingRows = dtHangHoaTemp.Select("MaHangHoa = '" + maHangHoa + "'");

                if (existingRows.Length > 0)
                {
                    if (XtraMessageBox.Show("Mặt hàng đã tồn tại trong danh sách. Bạn có muốn ghi đè không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }

                    DataRow row = existingRows[0];
                    string rowState = row["RowState"] != null ? row["RowState"].ToString() : string.Empty;

                    if (soLuong == 0)
                    {
                        row["RowState"] = "Deleted";
                        row.Delete();
                    }
                    else
                    {
                        // Unified update path
                        row["SoLuong"] = soLuong;
                        row["DonGia"] = donGia;
                        row["ThanhTien"] = (double)(soLuong * donGia);
                        row["NCC"] = GetSafeNCCValue();
                        row["CDate"] = DateTime.Now;
                        row["CHost"] = Uit.it_Computer.ComputerName();
                        row["GhiChuHH"] = txtGhiChuHH.Text;

                        if (rowState == "Added")
                            row["RowState"] = "Added";
                        else
                            row["RowState"] = "Modified";
                    }

                    // Focus the updated/remaining row
                    for (int i = 0; i < dtHangHoaTemp.Rows.Count; i++)
                    {
                        if (dtHangHoaTemp.Rows[i].RowState != DataRowState.Deleted && dtHangHoaTemp.Rows[i] == row)
                        {
                            viewDSHangHoa.FocusedRowHandle = i;
                            break;
                        }
                    }
                }
                else if (soLuong > 0)
                {
                    DataRow row = dtHangHoaTemp.NewRow();
                    row["MaHangHoa"] = maHangHoa;
                    row["TenHangHoa"] = SafeGetValue(hangHoa, "TenHangHoa");
                    row["SoLuong"] = soLuong;
                    row["TenDonViTinh"] = SafeGetValue(hangHoa, "TenDonViTinh");
                    row["TenDonViTinhNhoNhat"] = SafeGetValue(hangHoa, "TenDonViTinhNhoNhat");
                    row["TenNhaSanXuat"] = SafeGetValue(hangHoa, "TenNhaSanXuat");
                    row["TenPhanLoai"] = SafeGetValue(hangHoa, "TenPhanLoai");
                    row["RowState"] = "Added";

                    row["SlgTon"] = 0m;
                    row["DonGia"] = donGia;
                    row["ThanhTien"] = (double)(soLuong * donGia);
                    row["NCC"] = GetSafeNCCValue();
                    row["GhiChuHH"] = txtGhiChuHH.Text;

                    dtHangHoaTemp.Rows.Add(row);
                    viewDSHangHoa.FocusedRowHandle = dtHangHoaTemp.Rows.Count - 1;
                }

                // Rebind and refresh GridView
                if (gridDSHangHoa.DataSource != dtHangHoaTemp)
                    gridDSHangHoa.DataSource = dtHangHoaTemp;

                ConfigureGridDisplayFormat();

                // Ensure the view redraws with new values
                viewDSHangHoa.RefreshData();
                viewDSHangHoa.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi thêm hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine("Chi tiết lỗi btnThemHangHoa_Click: " + ex.ToString());
            }
        }

        // Phương thức: GetSafeNCCValue
        // Mô tả: Lấy giá trị nhà cung cấp an toàn
        private int GetSafeNCCValue()
        {
            try
            {
                if (comNCC.EditValue != null)
                {
                    if (int.TryParse(comNCC.EditValue.ToString(), out int nccValue))
                    {
                        return nccValue;
                    }
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        // Xử lý sự kiện: btnTim_Click
        // Mô tả: Xử lý tìm kiếm phiếu đề xuất theo khoảng thời gian (dateTuNgay, dateDenNgay).
        private void btnTim_Click(object sender, EventArgs e)
        {
            if (dateTuNgay.EditValue == null || dateDenNgay.EditValue == null)
            {
                XtraMessageBox.Show("Vui lòng nhập đầy đủ ngày bắt đầu và ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tuNgay = Convert.ToDateTime(dateTuNgay.EditValue).Date;
            DateTime denNgay = Convert.ToDateTime(dateDenNgay.EditValue).Date;

            if (tuNgay > denNgay)
            {
                XtraMessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = phieuDeXuatBUS.HC_TimKiemPhieuDeXuat_BUS(conpk, tuNgay, denNgay);
                gridDSPhieuPR.DataSource = dt;
                
                // Định dạng các cột số liệu (kiểm tra tồn tại trước)
                if (viewDSPhieuPR.Columns["DonGia"] != null)
                {
                    viewDSPhieuPR.Columns["DonGia"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["DonGia"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSPhieuPR.Columns["ThanhTien"] != null)
                {
                    viewDSPhieuPR.Columns["ThanhTien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0";
                }
                
                if (viewDSPhieuPR.Columns["SlgTon"] != null)
                {
                    viewDSPhieuPR.Columns["SlgTon"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewDSPhieuPR.Columns["SlgTon"].DisplayFormat.FormatString = "#,##0.####";
                }
                
                viewDSPhieuPR.BestFitColumns();
                viewDSPhieuPR.RefreshData();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tìm kiếm phiếu đề xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: viewDSHangHoa_RowUpdated
        // Mô tả: Xử lý khi một dòng trong lưới hàng hóa được cập nhật, kiểm tra hợp lệ và cập nhật trạng thái dòng.
        private void viewDSHangHoa_RowUpdated(object sender, RowObjectEventArgs e)
        {
            try
            {
                DataRow row = viewDSHangHoa.GetDataRow(viewDSHangHoa.FocusedRowHandle);
                if (row == null) return;

                // Kiểm tra mã hàng hóa
                if (row["MaHangHoa"] == DBNull.Value || string.IsNullOrEmpty(row["MaHangHoa"].ToString()))
                {
                    XtraMessageBox.Show("Vui lòng chọn hàng hóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row.Delete();
                    return;
                }

                // Kiểm tra số lượng
                decimal soLuong;
                if (!decimal.TryParse(row["SoLuong"].ToString(), out soLuong) || soLuong < 0)
                {
                    XtraMessageBox.Show("Số lượng phải là số hợp lệ và không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row["SoLuong"] = 1;
                    return;
                }

                // Xử lý khi số lượng = 0
                if (soLuong == 0)
                {
                    row["RowState"] = "Deleted";
                    return;
                }

                // Cập nhật trạng thái dòng
                UpdateRowState(row);

                // Tính lại thành tiền
                RecalculateThanhTien(row);

                // Cập nhật các control hiển thị
                UpdateControlsFromRowData(row);

                // Refresh display format
                ConfigureGridDisplayFormat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi cập nhật dòng hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: UpdateRowState
        // Mô tả: Cập nhật trạng thái dòng dựa trên thay đổi
        private void UpdateRowState(DataRow row)
        {
            if (row["RowState"] != null && row["RowState"].ToString() == "Unchanged")
            {
                row["RowState"] = "Modified";
            }
        }

        // Phương thức: RecalculateThanhTien
        // Mô tả: Tính lại thành tiền khi số lượng hoặc đơn giá thay đổi
        private void RecalculateThanhTien(DataRow row)
        {
            try
            {
                decimal soLuong = SafeGetDecimal(row, "SoLuong");
                int donGia = SafeGetInt(row, "DonGia");
                
                double thanhTien = (double)(soLuong * donGia);
                row["ThanhTien"] = thanhTien;
                
                // Cập nhật thông tin audit
                row["CDate"] = DateTime.Now;
                row["CHost"] = Uit.it_Computer.ComputerName();
                
                System.Diagnostics.Debug.WriteLine($"Tính lại thành tiền: SL={soLuong}, DG={donGia}, TT={thanhTien}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi tính toán thành tiền: " + ex.Message);
                // Đặt giá trị mặc định nếu có lỗi
                row["ThanhTien"] = 0.0;
            }
        }

        // Phương thức: UpdateControlsFromRowData
        // Mô tả: Cập nhật các control từ dữ liệu dòng hiện tại
        private void UpdateControlsFromRowData(DataRow row)
        {
            try
            {
                txtSlg.Text = SafeGetDecimal(row, "SoLuong").ToString();
                comHangHoa.EditValue = SafeGetValue(row, "MaHangHoa");
                txtDVT1.Text = SafeGetValue(row, "TenDonViTinh");
                txtDVT2.Text = SafeGetValue(row, "TenDonViTinhNhoNhat");
                txtHangSX.Text = SafeGetValue(row, "TenNhaSanXuat");
                txtPhanLoai.Text = SafeGetValue(row, "TenPhanLoai");
                txtGhiChuHH.Text = SafeGetValue(row, "GhiChuHH"); // Cập nhật ghi chú hàng hóa
                
                // Cập nhật nhà cung cấp
                int nccId = SafeGetInt(row, "NCC");
                if (nccId > 0)
                {
                    comNCC.EditValue = nccId;
                }
                else
                {
                    string nhaCungCap = GetNhaCungCap(SafeGetValue(row, "MaHangHoa"));
                    comNCC.EditValue = !string.IsNullOrEmpty(nhaCungCap) ? nhaCungCap : null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi cập nhật control: " + ex.Message);
            }
        }

        // Xử lý sự kiện: btnInPR_Click
        // Mô tả: Xử lý in phiếu đề xuất (chưa được triển khai hoàn chỉnh).
        private void btnInPR_Click(object sender, EventArgs e)
        {
            XtraMessageBox.Show("Chức năng in phiếu đang được phát triển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xử lý sự kiện: btnLamMoi_Click
        // Mô tả: Làm mới form khi nhấn nút Làm mới.
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            isNew = true;
        }

        // Xử lý sự kiện: btnXoa_Click
        // Mô tả: Xử lý xóa phiếu đề xuất khi nhấn nút Xóa, chỉ áp dụng cho phiếu ở trạng thái Khởi tạo.
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMahieu.Text))
            {
                XtraMessageBox.Show("Vui lòng chọn phiếu để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Bạn có chắc chắn muốn xóa phiếu " + txtMahieu.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand("USP_HC_XoaPhieuDeXuat", conpk))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaPhieuDeXuat", txtMahieu.Text);
                        cmd.ExecuteNonQuery();
                    }
                    LoadDanhSachPhieu();
                    ResetForm();
                    XtraMessageBox.Show("Xóa phiếu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi xóa phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Xử lý sự kiện: btnLuu_Click
        // Mô tả: Xử lý lưu phiếu đề xuất và chi tiết khi nhấn nút Lưu.
        // - Nếu isNew = true: Sinh mã phiếu mới bằng USP_HC_SinhMaPhieuDeXuat, sau đó gọi USP_HC_ThemPhieuDeXuat để thêm phiếu.
        // - Nếu isNew = false: Gọi USP_HC_SuaPhieuDeXuat để cập nhật phiếu.
        // - Với chi tiết phiếu: Lặp qua bảng tạm dtHangHoaTemp:
        //   - RowState = "Added": Thêm mới chi tiết bằng HC_InsPhieuDeXuatCT_BUS.
        //   - RowState = "Modified": Sửa chi tiết bằng HC_UpdPhieuDeXuatCT_BUS.
        //   - RowState = "Deleted": Xóa chi tiết bằng HC_DelPhieuDeXuatCT_BUS.
        // - Làm mới bảng tạm và giao diện sau khi lưu.
        // - Xử lý lỗi nếu thiếu tham số hoặc lưu thất bại.
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo đối tượng phiếu đề xuất
                HC_PhieuDeXuat_DTO phieu = new HC_PhieuDeXuat_DTO
                {
                    MaNCC =  null,
                    NguoiDeXuat = Environment.UserName,
                    ThoiGianDeXuat = DateTime.Now.Date,
                    ThoiGianNhanHang = dtptgMuonNhan.EditValue != null ? Convert.ToDateTime(dtptgMuonNhan.EditValue).Date : (DateTime?)null,
                    MoTa = txtMoTa.Text,
                    GhiChu = txtGhiChu.Text,
                    TrangThai = 0
                };

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(phieu.NguoiDeXuat))
                {
                    XtraMessageBox.Show("Vui lòng nhập người đề xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra xem bảng tạm có hàng hóa nào không
                if (dtHangHoaTemp.Rows.Count == 0 || dtHangHoaTemp.Rows.Cast<DataRow>().All(row => row.RowState == DataRowState.Deleted))
                {
                    XtraMessageBox.Show("Vui lòng thêm ít nhất một mặt hàng vào phiếu đề xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maPhieu = txtMahieu.Text;

                using (SqlConnection conn = new SqlConnection(_strConnectPK))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        if (isNew)
                        {
                            // Tạo phiếu mới: Sinh mã phiếu
                            using (SqlCommand cmd = new SqlCommand("USP_HC_SinhMaPhieuDeXuat", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@MaPhieuDeXuat", SqlDbType.NVarChar, 50).Direction = ParameterDirection.Output;
                                cmd.ExecuteNonQuery();
                                maPhieu = cmd.Parameters["@MaPhieuDeXuat"].Value.ToString();
                            }

                            // Kiểm tra mã phiếu đã tồn tại chưa (để tránh trùng lặp)
                            using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat", conn, trans))
                            {
                                checkCmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);
                                int count = (int)checkCmd.ExecuteScalar();
                                if (count > 0)
                                {
                                    throw new Exception("Mã phiếu đã tồn tại. Vui lòng thử lại.");
                                }
                            }

                            // Thêm phiếu mới
                            using (SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDeXuat", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);
                                //cmd.Parameters.AddWithValue("@MaNCC", (object)phieu.MaNCC ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@NguoiDeXuat", phieu.NguoiDeXuat);
                                cmd.Parameters.AddWithValue("@ThoiGianDeXuat", phieu.ThoiGianDeXuat);
                                cmd.Parameters.AddWithValue("@ThoiGianNhanHang", phieu.ThoiGianNhanHang ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@MoTa", phieu.MoTa ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@GhiChu", phieu.GhiChu ?? (object)DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Kiểm tra trạng thái phiếu trước khi sửa
                            using (SqlCommand checkCmd = new SqlCommand("SELECT TrangThai FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat", conn, trans))
                            {
                                checkCmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);
                                checkCmd.Transaction = trans;
                                object result = checkCmd.ExecuteScalar();
                                if (result == null)
                                {
                                    throw new Exception("Phiếu đề xuất không tồn tại.");
                                }
                                int trangThai = Convert.ToInt32(result);
                                if (trangThai != 0)
                                {
                                    throw new Exception("Chỉ có thể sửa phiếu ở trạng thái Khởi tạo.");
                                }
                            }

                            // Sửa phiếu tồn tại
                            using (SqlCommand cmd = new SqlCommand("USP_HC_SuaPhieuDeXuat", conn, trans))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);
                                cmd.Parameters.AddWithValue("@MaNCC", (object)phieu.MaNCC ?? DBNull.Value);
                            
                                cmd.Parameters.AddWithValue("@NguoiDeXuat", phieu.NguoiDeXuat);
                                cmd.Parameters.AddWithValue("@ThoiGianDeXuat", phieu.ThoiGianDeXuat);
                                cmd.Parameters.AddWithValue("@ThoiGianNhanHang", phieu.ThoiGianNhanHang ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@MoTa", phieu.MoTa ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@GhiChu", phieu.GhiChu ?? (object)DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Xử lý chi tiết phiếu từ bảng tạm
                        foreach (DataRow row in dtHangHoaTemp.Rows)
                        {
                            if (row.RowState == DataRowState.Deleted) 
                                continue;

                            string maHangHoa = SafeGetValue(row, "MaHangHoa");
                            if (string.IsNullOrEmpty(maHangHoa)) 
                                continue;

                            decimal soLuong = SafeGetDecimal(row, "SoLuong");
                            string rowState = SafeGetValue(row, "RowState");

                            HC_PhieuDeXuatCT_DTO chiTiet = new HC_PhieuDeXuatCT_DTO
                            {
                                MaPhieuDeXuat = maPhieu,
                                MaHangHoa   = maHangHoa,
                                SoLuong     = soLuong,
                                // Thêm các trường mới với xử lý an toàn
                                SlgTon      = SafeGetDecimal(row, "SlgTon"),
                                DonGia      = SafeGetInt(row, "DonGia"),
                                ThanhTien   = SafeGetDouble(row, "ThanhTien"),
                                NCC         = SafeGetInt(row, "NCC"),                            
                                GhiChuHH    = SafeGetValue(row, "GhiChuHH") // Thêm ghi chú hàng hóa
                            };

                            System.Diagnostics.Debug.WriteLine($"Xử lý chi tiết: {maHangHoa}, SL={soLuong}, State={rowState}");

                            if (rowState == "Added")
                            {
                                phieuDeXuatBUS.HC_InsPhieuDeXuatCT_BUS(conn, trans, chiTiet);
                            }
                            else if (rowState == "Modified")
                            {
                                phieuDeXuatBUS.HC_UpdPhieuDeXuatCT_BUS(conn, trans, chiTiet);
                            }
                            else if (rowState == "Deleted")
                            {
                                phieuDeXuatBUS.HC_DelPhieuDeXuatCT_BUS(conn, trans, chiTiet.MaPhieuDeXuat, chiTiet.MaHangHoa);
                            }
                        }

                        trans.Commit();

                        // Cập nhật giao diện sau khi lưu
                        dtHangHoaTemp.AcceptChanges();
                        LoadDanhSachPhieu();
                        if (isNew)
                        {
                            txtMahieu.Text = phieuDeXuatBUS.HC_SinhMaPhieuDeXuat_BUS(conpk);
                            ClearFormInfo();
                            isNew = true;
                        }
                        XtraMessageBox.Show("Lưu phiếu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi cụ thể từ stored procedure
                string message = ex.Message.Contains("50000") ? "Lỗi từ stored procedure: " + ex.Message : "Lỗi khi lưu phiếu: " + ex.Message;
                XtraMessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnChuyenDuyet_Click
        // Mô tả: Xử lý chuyển duyệt phiếu đề xuất khi nhấn nút Chuyển duyệt.
        // Gọi phương thức HC_ChuyenDuyetPhieuDeXuat_BUS với mã phiếu và người chuyển (Environment.UserName).
        private void btnChuyenDuyet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMahieu.Text))
            {
                XtraMessageBox.Show("Vui lòng chọn phiếu để chuyển duyệt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Kiểm tra trạng thái phiếu trước khi chuyển duyệt
                using (SqlConnection conn = new SqlConnection(_strConnectPK))
                {
                    conn.Open();
                    using (SqlCommand checkCmd = new SqlCommand("SELECT TrangThai FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaPhieuDeXuat", txtMahieu.Text);
                        object result = checkCmd.ExecuteScalar();
                        if (result == null)
                        {
                            throw new Exception("Phiếu đề xuất không tồn tại.");
                        }
                        int trangThai = Convert.ToInt32(result);
                        if (trangThai != 0)
                        {
                            throw new Exception("Chỉ có thể chuyển duyệt phiếu ở trạng thái Khởi tạo.");
                        }
                    }

                    // Gọi phương thức BUS để chuyển duyệt
                    phieuDeXuatBUS.HC_ChuyenDuyetPhieuDeXuat_BUS(conn, txtMahieu.Text, Environment.UserName);
                    LoadDanhSachPhieu();
                    SetButtonState(1);
                    txtTrangThai.Text = GetTrangThaiText(1);
                    XtraMessageBox.Show("Chuyển duyệt thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi chuyển duyệt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnHuyChuyenDuyet_Click
        // Mô tả: Xử lý hủy chuyển duyệt phiếu đề xuất khi nhấn nút Hủy Chuyển duyệt.
        private void btnHuyChuyenDuyet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMahieu.Text))
            {
                XtraMessageBox.Show("Vui lòng chọn phiếu để hủy chuyển duyệt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_strConnectPK))
                {
                    conn.Open();
                    phieuDeXuatBUS.HC_HuyChuyenDuyetPhieuDeXuat_BUS(conn, txtMahieu.Text);
                    LoadDanhSachPhieu();
                    SetButtonState(0);
                    txtTrangThai.Text = GetTrangThaiText(0);
                    XtraMessageBox.Show("Hủy chuyển duyệt thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi hủy chuyển duyệt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnDuyet_Click
        // Mô tả: Xử lý duyệt phiếu đề xuất khi nhấn nút Duyệt.
        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMahieu.Text))
            {
                XtraMessageBox.Show("Vui lòng chọn phiếu để duyệt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                phieuDeXuatBUS.HC_DuyetPhieuDeXuat_BUS(conpk, txtMahieu.Text, Environment.UserName);
                LoadDanhSachPhieu();
                SetButtonState(2);
                txtTrangThai.Text = GetTrangThaiText(2);
                XtraMessageBox.Show("Duyệt phiếu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi duyệt phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnHuyDuyet_Click
        // Mô tả: Xử lý hủy duyệt phiếu đề xuất khi nhấn nút Hủy Duyệt.
        private void btnHuyDuyet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMahieu.Text))
            {
                XtraMessageBox.Show("Vui lòng chọn phiếu để hủy duyệt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                phieuDeXuatBUS.HC_HuyDuyetPhieuDeXuat_BUS(conpk, txtMahieu.Text);
                LoadDanhSachPhieu();
                SetButtonState(1);
                txtTrangThai.Text = GetTrangThaiText(1);
                XtraMessageBox.Show("Hủy duyệt thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi hủy duyệt: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnThoat_Click
        // Mô tả: Đóng form khi nhấn nút Thoát.
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Xử lý sự kiện: txtSlg_KeyUp
        // Mô tả: Kiểm tra số lượng nhập vào khi người dùng nhập vào txtSlg, đảm bảo là số không âm.
        private void txtSlg_KeyUp(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSlg.Text))
            {
                decimal soLuong;
                if (!decimal.TryParse(txtSlg.Text, out soLuong) || soLuong < 0)
                {
                    XtraMessageBox.Show("Số lượng phải là số không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSlg.Text = string.Empty;
                }
            }
        }

        // Phương thức: GetTrangThaiText
        // Mô tả: Chuyển đổi trạng thái số thành văn bản mô tả.
        // - 0: Khởi tạo
        // - 1: Chuyển duyệt
        // - 2: Đã duyệt
        // - 3: Đã đặt hàng
        // - 4: Đã mua hàng
        private string GetTrangThaiText(int trangThai)
        {
            switch (trangThai)
            {
                case 0: return "Khởi tạo";
                case 1: return "Chuyển duyệt";
                case 2: return "Đã duyệt";
                case 3: return "Đã đặt hàng";
                case 4: return "Đã mua hàng";
                default: return string.Empty;
            }
        }

        // Xử lý sự kiện: gridDSHangHoa_Click
        // Mô tả: Xử lý khi người dùng nhấp vào lưới hàng hóa, hiển thị thông tin hàng hóa vào các điều khiển.
        private void gridDSHangHoa_Click(object sender, EventArgs e)
        {
            if (viewDSHangHoa.FocusedRowHandle >= 0)
            {
                try
                {
                    DataRow row = viewDSHangHoa.GetDataRow(viewDSHangHoa.FocusedRowHandle);
                    if (row == null) return;

                    // Load thông tin cơ bản
                    comHangHoa.EditValue = SafeGetValue(row, "MaHangHoa");
                    txtSlg.Text = SafeGetDecimal(row, "SoLuong").ToString();
                    
                    // Load thông tin chi tiết
                    txtDVT1.Text = SafeGetValue(row, "TenDonViTinh");
                    txtDVT2.Text = SafeGetValue(row, "TenDonViTinhNhoNhat");
                    txtHangSX.Text = SafeGetValue(row, "TenNhaSanXuat");
                    txtPhanLoai.Text = SafeGetValue(row, "TenPhanLoai");
                    txtGhiChuHH.Text = SafeGetValue(row, "GhiChuHH"); // Load ghi chú hàng hóa
                    txtDonGia.Text = SafeGetValue(row, "DonGia"); // Load đơn giá
                    //txtThanhTien.Text = SafeGetValue(row, "ThanhTien"); // Load thành tiền  
                    // Load nhà cung cấp - ưu tiên từ dữ liệu hiện tại, fallback về danh mục
                    int nccId = SafeGetInt(row, "NCC");
                    if (nccId > 0)
                    {
                        comNCC.EditValue = nccId;
                    }
                    else
                    {
                        // Fallback: lấy từ danh mục hàng hóa
                        string nhaCungCap = GetNhaCungCap(SafeGetValue(row, "MaHangHoa"));
                        comNCC.EditValue = !string.IsNullOrEmpty(nhaCungCap) ? nhaCungCap : null;
                    }

                    // Hiển thị thông tin bổ sung nếu có control tương ứng
                    ShowAdditionalInfo(row);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Lỗi khi hiển thị thông tin hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Phương thức: ShowAdditionalInfo
        // Mô tả: Hiển thị thông tin bổ sung về giá, tồn kho (nếu có control tương ứng)
        private void ShowAdditionalInfo(DataRow row)
        {
            try
            {
                // Hiển thị thông tin giá và thành tiền nếu có control
                decimal donGia = SafeGetDecimal(row, "DonGia");
                double thanhTien = SafeGetDouble(row, "ThanhTien");
                decimal slgTon = SafeGetDecimal(row, "SlgTon");
                
                // Có thể thêm các control để hiển thị thông tin này
                // VD: txtDonGia.Text = donGia.ToString("#,##0");
                // VD: txtThanhTien.Text = thanhTien.ToString("#,##0");
                // VD: txtSoLuongTon.Text = slgTon.ToString("#,##0.####");
                
                // Log thông tin để debug (có thể bỏ trong production)
                System.Diagnostics.Debug.WriteLine($"Hàng hóa: {SafeGetValue(row, "TenHangHoa")} - Giá: {donGia:N0} - Tồn: {slgTon:N4}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi hiển thị thông tin bổ sung: " + ex.Message);
            }
        }

        // Phương thức: GetNhaCungCap
        // Mô tả: Lấy mã nhà cung cấp dựa trên mã hàng hóa từ danh mục hàng hóa.
        private string GetNhaCungCap(string maHangHoa)
        {
            try
            {
                DataTable dt = hangHoaBUS.HC_GetDanhMucHangHoa_BUS(conpk, 0);
                DataRow[] rows = dt.Select("MaHangHoa = '" + maHangHoa + "'");
                if (rows.Length > 0)
                {
                    return rows[0]["MaNhaCungCap"] != DBNull.Value ? rows[0]["MaNhaCungCap"].ToString() : string.Empty;
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        // Xử lý sự kiện: comHangHoa_EditValueChanged
        // Mô tả: Cập nhật các điều khiển liên quan khi người dùng chọn một hàng hóa từ comHangHoa.
        private void comHangHoa_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (comHangHoa.EditValue != null)
                {
                    DataRowView row = comHangHoa.GetSelectedDataRow() as DataRowView;
                    if (row != null)
                    {
                        txtDVT1.Text = row["TenDonViTinh"].ToString();
                        txtDVT2.Text = row["TenDonViTinhNhoNhat"].ToString();
                        txtHangSX.Text = row["TenNhaSanXuat"].ToString();
                        txtPhanLoai.Text = row["TenPhanLoai"].ToString();
                        //comNCC.EditValue = row["MaNhaCungCap"].ToString();
                        txtSlg.Text = "1";
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi load thông tin hàng hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDVT1.Text = string.Empty;
                txtDVT2.Text = string.Empty;
                txtHangSX.Text = string.Empty;
                txtPhanLoai.Text = string.Empty;
                comNCC.EditValue = null;
                txtSlg.Text = "1";
            }
        }

        // Phương thức: RefreshNhaCungCap
        // Mô tả: Làm mới dữ liệu nhà cung cấp trong combobox
        public void RefreshNhaCungCap()
        {
            try
            {
                object currentValue = comNCC.EditValue; // Lưu giá trị hiện tại
                LoadDanhMucNhaCungCap(); // Load lại dữ liệu
                comNCC.EditValue = currentValue; // Khôi phục giá trị đã chọn (nếu còn tồn tại)
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi làm mới danh sách nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: comNCC_EditValueChanged
        // Mô tả: Xử lý khi người dùng thay đổi lượt chọn nhà cung cấp
        private void comNCC_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (comNCC.EditValue != null)
                {
                    // Có thể thêm logic xử lý khi nhà cung cấp thay đổi
                    System.Diagnostics.Debug.WriteLine($"Đã chọn nhà cung cấp: {comNCC.EditValue}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi trong comNCC_EditValueChanged: {ex.Message}");
            }
        }

        // Xử lý sự kiện: labelControl2_Click
        // Mô tả: Xử lý khi click vào label (có thể dùng để refresh hoặc các chức năng khác)
        private void labelControl2_Click(object sender, EventArgs e)
        {
            // Có thể thêm logic xử lý tại đây nếu cần
        }
    }
}