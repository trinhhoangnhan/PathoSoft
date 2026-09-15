using BUS;
using DevExpress.CodeParser.Diagnostics;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PathoSoft
{
    

    public partial class frm_HC_PhieuDatHang : DevExpress.XtraEditors.XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private readonly HC_PhieuDeXuat_BUS phieuDeXuatBUS = new HC_PhieuDeXuat_BUS();
        private readonly HC_PhieuDatHang_BUS phieuDatHangBUS = new HC_PhieuDatHang_BUS();
        private readonly HC_DMNhaCungCap_BUS nccBUS = new HC_DMNhaCungCap_BUS();

        // Constructor: frmHC_PhieuDatHang
        // Mô tả: Khởi tạo form và các thành phần giao diện.
        public frm_HC_PhieuDatHang()
        {
            InitializeComponent();
        }

        // Phương thức: getConnectStringPK
        // Mô tả: Lấy chuỗi kết nối đến cơ sở dữ liệu từ phương thức tiện ích.
        private void getConnectStringPK()
        {
            _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
        }

        // Phương thức: CnPKham
        // Mô tả: Thiết lập hoặc tái thiết lập kết nối đến cơ sở dữ liệu.
        private void CnPKham()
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
                XtraMessageBox.Show($"Lỗi mở kết nối database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: LoadDanhMucNhaCungCap
        // Mô tả: Tải danh sách nhà cung cấp từ cơ sở dữ liệu và gắn vào comNCC và comNCC_S.
        private void LoadDanhMucNhaCungCap()
        {
            try
            {
                // Thiết lập kết nối cơ sở dữ liệu
                CnPKham();

                // Lấy dữ liệu từ BUS
                DataTable dt = nccBUS.HC_GetDanhMucNCC_BUS(conpk);
                if (dt == null || dt.Rows.Count == 0)
                    return;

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
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải danh sách nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức: ConfigureGridDSHangHoa
        // Mô tả: Cấu hình gridDSHangHoa để hiển thị và cho phép chỉnh sửa cột DonGia với định dạng phân cách phần nghìn và font chữ.
        private void ConfigureGridDSHangHoa()
        {
            try
            {
                // Đảm bảo gridDSHangHoa có thể chỉnh sửa
                viewDSHangHoa.OptionsBehavior.Editable = true;

                // Tạo RepositoryItemTextEdit cho cột DonGia để kiểm soát nhập liệu
                RepositoryItemTextEdit textEditDonGia = new RepositoryItemTextEdit();
                textEditDonGia.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
                textEditDonGia.Mask.EditMask = "n2"; // Định dạng số, cho phép 2 chữ số thập phân
                textEditDonGia.Mask.UseMaskAsDisplayFormat = true;

                // Sự kiện Validating để chỉ cho phép nhập số
                textEditDonGia.Validating += (sender, e) =>
                {
                    var edit = sender as BaseEdit;
                    if (edit == null || edit.EditValue == null || string.IsNullOrWhiteSpace(edit.EditValue.ToString()))
                    {
                        e.Cancel = true;
                        XtraMessageBox.Show("Đơn giá không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!decimal.TryParse(edit.EditValue.ToString(), out decimal value) || value < 0)
                    {
                        e.Cancel = true;
                        XtraMessageBox.Show("Vui lòng nhập đơn giá là số không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                // Thêm cột DonGia nếu chưa có
                GridColumn colDonGia = viewDSHangHoa.Columns["DonGia"];
                if (colDonGia == null)
                {
                    colDonGia = new GridColumn
                    {
                        FieldName = "DonGia",
                        Caption = "Đơn Giá",
                        Visible = true,
                        VisibleIndex = viewDSHangHoa.Columns.Count
                    };
                    viewDSHangHoa.Columns.Add(colDonGia);
                }

                // Định dạng cột DonGia
                colDonGia.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colDonGia.DisplayFormat.FormatString = "#,##0.##"; // Phân cách phần nghìn
                colDonGia.AppearanceCell.Font = new Font(viewDSHangHoa.Appearance.Row.Font.FontFamily, viewDSHangHoa.Appearance.Row.Font.Size + 2, FontStyle.Regular); // Tăng font size +2
                colDonGia.AppearanceCell.ForeColor = Color.Purple; // Màu tím
                colDonGia.ColumnEdit = textEditDonGia; // Gắn RepositoryItemTextEdit để kiểm soát nhập liệu

                // Đảm bảo các cột khác cần thiết
                if (!viewDSHangHoa.Columns.Any(c => c.FieldName == "MaPhieuDeXuat"))
                {
                    GridColumn colMaPhieuDeXuat = new GridColumn
                    {
                        FieldName = "MaPhieuDeXuat",
                        Caption = "Mã Phiếu Đề Xuất",
                        Visible = true,
                        VisibleIndex = 0
                    };
                    viewDSHangHoa.Columns.Add(colMaPhieuDeXuat);
                }
                if (!viewDSHangHoa.Columns.Any(c => c.FieldName == "MaHangHoa"))
                {
                    GridColumn colMaHangHoa = new GridColumn
                    {
                        FieldName = "MaHangHoa",
                        Caption = "Mã Hàng Hóa",
                        Visible = true,
                        VisibleIndex = 1
                    };
                    viewDSHangHoa.Columns.Add(colMaHangHoa);
                }
                if (!viewDSHangHoa.Columns.Any(c => c.FieldName == "SoLuong"))
                {
                    GridColumn colSoLuong = new GridColumn
                    {
                        FieldName = "SoLuong",
                        Caption = "Số Lượng",
                        Visible = true,
                        VisibleIndex = 2
                    };
                    viewDSHangHoa.Columns.Add(colSoLuong);
                }

                viewDSHangHoa.OptionsView.ColumnAutoWidth = false;
                viewDSHangHoa.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi cấu hình gridDSHangHoa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
              

        // Xử lý sự kiện: frmHC_PhieuDatHang_Load
        // Mô tả: Khởi tạo form, thiết lập giá trị mặc định cho các điều khiển, tải danh sách nhà cung cấp, và đặt trạng thái nút.
        private void frmHC_PhieuDatHang_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                // Set default values for date controls
                DateTime now = DateTime.Now;
                DateTime prevDay = now.AddDays(-1);

                // Tab phiếu đề xuất
                dateTuNgay.EditValue = prevDay;
                dateDenNgay.EditValue = now;

                // Tab phiếu mua hàng
                dattungay2.EditValue = prevDay;
                datdenNgay2.EditValue = now;

                // Thông tin chi tiết (mong muốn nhận hàng)
                dtptgMuonNhan.EditValue = now;

                // Load danh mục nhà cung cấp
                LoadDanhMucNhaCungCap();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: frmHC_PhieuDatHang_FormClosing
        // Mô tả: Hiển thị hộp thoại xác nhận khi đóng form.
        private void frmHC_PhieuDatHang_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = XtraMessageBox.Show(
                "Bạn có chắc chắn muốn thoát khỏi màn hình này?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        // Xử lý sự kiện: btnLamMoi_Click
        // Mô tả: Reset tất cả các control trên form và thiết lập trạng thái nút về ban đầu.
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            DateTime prevDay = now.AddDays(-1);
            DateTime oneWeekLater = now.AddDays(7);

            dateTuNgay.EditValue = prevDay;
            dateDenNgay.EditValue = now;
            txtMahieu.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtTrangThai.EditValue = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
            dtptgMuonNhan.EditValue = oneWeekLater;
            comNCC.EditValue = null;

            dattungay2.EditValue = prevDay;
            datdenNgay2.EditValue = now;
            txtMaPhieu_S.Text = string.Empty;
            txtMoTa_S.Text = string.Empty;
            txtGhiChu_S.Text = string.Empty;
            txtTrangThai_S.Text = string.Empty;
            datTGNhan_S.EditValue = null;
            comNCC_S.EditValue = null;

            gridDSPhieuPR.DataSource = null;
            gridDSHangHoa.DataSource = null;
            gridDSPhieuDatHang.DataSource = null;
            gridNoiDungPhieuDatHang.DataSource = null;

            LoadDanhMucNhaCungCap();
            ConfigureGridDSHangHoa();
            SetButtonStateByTrangThai( TrangThaiDonDatHang.KhoiTao);

            XtraMessageBox.Show("Đã làm mới form thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xử lý sự kiện: btnLuu_Click
        // Mô tả: Lưu phiếu đặt hàng sử dụng mô hình 3 lớp, cập nhật mã phiếu và trạng thái nút.
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra hợp lệ
                if (comNCC.EditValue == null)
                {
                    XtraMessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    comNCC.Focus();
                    return;
                }
                if (dtptgMuonNhan.EditValue == null)
                {
                    XtraMessageBox.Show("Vui lòng nhập thời gian mong muốn nhận hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnHuyDatHang.Focus();
                    return;
                }
                DataTable dtHangHoa = gridDSHangHoa.DataSource as DataTable;
                if (dtHangHoa == null || dtHangHoa.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Danh sách hàng hóa không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra xem tất cả các dòng có DonGia hợp lệ
                foreach (DataRow dr in dtHangHoa.Rows)
                {
                    if (dr["DonGia"] == DBNull.Value || Convert.ToDecimal(dr["DonGia"]) <= 0)
                    {
                        XtraMessageBox.Show("Vui lòng nhập đơn giá hợp lệ cho tất cả hàng hóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                HC_PhieuDatHang_DTO dto = new HC_PhieuDatHang_DTO
                {
                    MaNhaCungCap = comNCC.EditValue.ToString(),
                    NgayDatHang = DateTime.Now,
                    NgayGiaoHangDuKien = Convert.ToDateTime(dtptgMuonNhan.EditValue),
                    NguoiTao = Environment.UserName,
                    MoTa = txtMoTa.Text,
                    GhiChu = txtGhiChu.Text,
                    TrangThai = 0
                };

                string maDonDatHang = phieuDatHangBUS.ThemPhieuDatHang(dto, dtHangHoa);
                txtMahieu.Text = maDonDatHang;
                //SetButtonState(0);
                SetButtonStateByTrangThai(TrangThaiDonDatHang.KhoiTao);

                XtraMessageBox.Show($"Lưu phiếu đặt hàng {maDonDatHang} thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi lưu phiếu đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: btnXoaPhieu_Click
        // Mô tả: Xử lý xóa phiếu đặt hàng (hiện tại để trống).
        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            phieuDatHangBUS.XoaPhieuDatHang(txtMaPhieu_S.Text); 
        }

        // Xử lý sự kiện: btnThoat_Click
        // Mô tả: Đóng form khi nhấn nút Thoát.
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Xử lý sự kiện: gridDSPhieuPR_Click
        // Mô tả: Hiển thị chi tiết phiếu đề xuất khi nhấp vào gridDSPhieuPR.
        private void gridDSPhieuPR_Click(object sender, EventArgs e)
        {
            //if (viewDSPhieuPR.FocusedRowHandle < 0) return;
            //DataRow row = viewDSPhieuPR.GetDataRow(viewDSPhieuPR.FocusedRowHandle);
            //if (row == null) return;
            //var popup = new frmPopupChiTietPhieuPR(row, _strConnectPK);
            //popup.ShowDialog();
        }

        // Phương thức: GetTrangThaiText
        // Mô tả: Chuyển trạng thái số sang văn bản mô tả.
        private string GetTrangThaiText(TrangThaiDonDatHang trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiDonDatHang.KhoiTao: return "Khởi tạo";
                case TrangThaiDonDatHang.ChuyenDuyet: return "Chuyển duyệt";
                case TrangThaiDonDatHang.DuyetMua: return "Đã duyệt";
                case TrangThaiDonDatHang.DatHang: return "Đã đặt hàng";
                case TrangThaiDonDatHang.DaMuaHang: return "Đã mua hàng";
                case TrangThaiDonDatHang.TuChoi: return "Từ chối";
                default: return string.Empty;
            }
        }

        // Xử lý sự kiện: btnTimPhieuPR_Click
        // Mô tả: Tìm kiếm danh sách phiếu đề xuất đã duyệt theo khoảng thời gian.
        private void btnTimPhieuPR_Click(object sender, EventArgs e)
        {
            try
            {
                if (dateTuNgay.EditValue == null || dateDenNgay.EditValue == null)
                {
                    XtraMessageBox.Show("Vui lòng nhập đầy đủ Từ ngày và Đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime tuNgay = Convert.ToDateTime(dateTuNgay.EditValue).Date;
                DateTime denNgay = Convert.ToDateTime(dateDenNgay.EditValue).Date;

                if (tuNgay > denNgay)
                {
                    XtraMessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CnPKham();
                using (SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TrangThai", 2);
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }

                    gridDSPhieuPR.DataSource = dt;
                    viewDSPhieuPR.OptionsView.ColumnAutoWidth = false;
                    viewDSPhieuPR.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tìm kiếm phiếu đề xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: gridDSPhieuDatHang_Click
        // Mô tả: Xử lý khi nhấp vào gridDSPhieuDatHang (hiện tại để trống).
        //private void gridDSPhieuDatHang_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
        //            return;

        //        DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
        //        if (row == null) return;

        //        string maDonDatHang = SafeGetString(row, "MaDonDatHang");
        //        if (string.IsNullOrEmpty(maDonDatHang)) return;

        //        // Load header vào các control chi tiết (tab bên phải)
        //        txtMaPhieu_S.Text = maDonDatHang;
        //        comNCC_S.EditValue = SafeGetString(row, "MaNhaCungCap");
        //        txtMoTa_S.Text = SafeGetString(row, "MoTa");
        //        txtGhiChu_S.Text = SafeGetString(row, "GhiChu");

        //        if (row.Table.Columns.Contains("NgayGiaoHangDuKien") && row["NgayGiaoHangDuKien"] != DBNull.Value)
        //            datTGNhan_S.EditValue = Convert.ToDateTime(row["NgayGiaoHangDuKien"]);
        //        else
        //            datTGNhan_S.EditValue = null;

        //        TrangThaiDonDatHang trangThai = SafeGetTrangThai(row, "TrangThai");
        //        txtTrangThai_S.Text = GetTrangThaiText_ForDonDatHang(trangThai);

        //        // Set trạng thái button theo bảng yêu cầu
        //        SetButtonStateByTrangThai(trangThai);

        //        // Load chi tiết đơn đặt hàng vào gridNoiDungPhieuDatHang
        //        DataTable dtCT = phieuDatHangBUS.GetChiTietDonDatHang(maDonDatHang);
        //        gridNoiDungPhieuDatHang.DataSource = dtCT;
        //        if (viewNoiDungPhieuDatHang != null)
        //        {
        //            viewNoiDungPhieuDatHang.OptionsView.ColumnAutoWidth = false;

        //            if (viewNoiDungPhieuDatHang.Columns["SoLuong"] != null)
        //            {
        //                viewNoiDungPhieuDatHang.Columns["SoLuong"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        //                viewNoiDungPhieuDatHang.Columns["SoLuong"].DisplayFormat.FormatString = "#,##0.####";
        //            }
        //            if (viewNoiDungPhieuDatHang.Columns["DonGia"] != null)
        //            {
        //                viewNoiDungPhieuDatHang.Columns["DonGia"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        //                viewNoiDungPhieuDatHang.Columns["DonGia"].DisplayFormat.FormatString = "#,##0";
        //            }
        //            if (viewNoiDungPhieuDatHang.Columns["ThanhTien"] != null)
        //            {
        //                viewNoiDungPhieuDatHang.Columns["ThanhTien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        //                viewNoiDungPhieuDatHang.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0";
        //            }

        //            viewNoiDungPhieuDatHang.BestFitColumns();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        XtraMessageBox.Show("Lỗi khi hiển thị thông tin phiếu đặt hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void FormatNumericColumn(GridView view, string fieldName, string format)
        {
            if (view.Columns[fieldName] == null) return;

            view.Columns[fieldName].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            view.Columns[fieldName].DisplayFormat.FormatString = format;
        }

        private void gridDSPhieuDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                    return;

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                // ===== 1. Header =====
                txtMaPhieu_S.Text = SafeGetString(row, "MaDonDatHang");
                comNCC_S.EditValue = SafeGetString(row, "MaNhaCungCap");
                txtMoTa_S.Text = SafeGetString(row, "MoTa");
                txtGhiChu_S.Text = SafeGetString(row, "GhiChu");

                if (row.Table.Columns.Contains("NgayGiaoHangDuKien") && row["NgayGiaoHangDuKien"] != DBNull.Value)
                    datTGNhan_S.EditValue = Convert.ToDateTime(row["NgayGiaoHangDuKien"]);
                else
                    datTGNhan_S.EditValue = null;

                // ===== 2. Trạng thái (DÙNG ENUM) =====
                TrangThaiDonDatHang trangThai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                txtTrangThai_S.Text = GetTrangThaiText(trangThai);
                SetButtonStateByTrangThai(trangThai);

                // ===== 3. Load chi tiết =====
                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (!string.IsNullOrEmpty(maDonDatHang))
                {
                    DataTable dtCT = phieuDatHangBUS.GetChiTietDonDatHang(maDonDatHang);
                    gridNoiDungPhieuDatHang.DataSource = dtCT;

                    if (viewNoiDungPhieuDatHang != null)
                    {
                        viewNoiDungPhieuDatHang.OptionsView.ColumnAutoWidth = false;

                        FormatNumericColumn(viewNoiDungPhieuDatHang, "SoLuong", "#,##0.####");
                        FormatNumericColumn(viewNoiDungPhieuDatHang, "DonGia", "#,##0");
                        FormatNumericColumn(viewNoiDungPhieuDatHang, "ThanhTien", "#,##0");

                        viewNoiDungPhieuDatHang.BestFitColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi hiển thị thông tin phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Map trạng thái đơn đặt hàng sang text (logic mới: 0 khởi tạo, 1 chuyển duyệt, 2 duyệt mua, 3 mua hàng)
        private string GetTrangThaiText_ForDonDatHang(TrangThaiDonDatHang trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiDonDatHang.KhoiTao: return "Khởi tạo";
                case TrangThaiDonDatHang.ChuyenDuyet: return "Chuyển duyệt";
                case TrangThaiDonDatHang.DuyetMua: return "Duyệt mua";
                case TrangThaiDonDatHang.DatHang: return "Đặt hàng";
                case TrangThaiDonDatHang.DaMuaHang: return "Đã mua";
                case TrangThaiDonDatHang.TuChoi: return "Từ chối";
                default: return string.Empty;
            }
        }

        // Set trạng thái button theo yêu cầu cho đơn đặt hàng
        // Trang thái: 0: Khởi tạo, 1: Chuyển duyệt, 2: Duyệt mua,
        //             3: Đặt hàng, 4: Đã mua, 5: Từ chối
        private void SetButtonStateByTrangThai(TrangThaiDonDatHang trangThai)
        {
            // ===== 1. Luôn bật =====
            btnLamMoi.Enabled = true;
            btnThoat.Enabled = true;

            // ===== 2. Mặc định TẮT toàn bộ nghiệp vụ =====
            btnXoaPhieu.Enabled = false;
            btnChuyenDuyet.Enabled = false;
            btnHuyChuyenDuyet.Enabled = false;
            btnDuyetPhieu.Enabled = false;
            btnHuyDuyet.Enabled = false;
            btnInPhieuDatHang.Enabled = false;
            btnTuChoi.Enabled = false;
            btnDatHang.Enabled = false;
            btnHuyDatHang.Enabled = false;
            btnLuu.Enabled = false;
            // ===== 3. Enable theo trạng thái =====
            switch (trangThai)
            {
                case TrangThaiDonDatHang.KhoiTao:
                    // Được
                    btnXoaPhieu.Enabled = true;
                    btnChuyenDuyet.Enabled = true;
                    btnChuyenDuyet.Visible = true;
                    btnLuu.Enabled = true;
                    // Không được: các nút còn lại
                    break;

                case TrangThaiDonDatHang.ChuyenDuyet:
                    // Được
                    btnHuyChuyenDuyet.Enabled = false;
                    btnDuyetPhieu.Enabled = true;
                    btnDuyetPhieu.Visible = true;
                  
                    btnTuChoi.Enabled = true;
                    btnInPhieuDatHang.Enabled = true;
                    // Không được: xoá, chuyển duyệt, huỷ duyệt
                    break;

                case TrangThaiDonDatHang.DuyetMua:
                    // Được
                    btnHuyDuyet.Enabled = true;
                    btnChuyenDuyet.Visible = false;
                    btnDuyetPhieu.Visible = false;
                    btnDatHang.Visible = true;
                    btnInPhieuDatHang.Enabled = true;
                    btnDatHang.Enabled = true;
                    // Không được: xoá, chuyển duyệt, huỷ chuyển duyệt, duyệt
                    break;

                case TrangThaiDonDatHang.DatHang:                
                    // Được
                    btnInPhieuDatHang.Enabled = true;
                    btnDatHang.Visible = false;
                    btnHuyDatHang.Enabled = true;
                    // Không được: các nút khác
                    break;
                case TrangThaiDonDatHang.DaMuaHang:
                    btnInPhieuDatHang.Enabled = true;
                    break;

                case TrangThaiDonDatHang.TuChoi:
                    // Được
                    btnInPhieuDatHang.Enabled = true;
                    // Không được: các nút khác
                    break;
            }
        }



        // Xử lý sự kiện: btnTimPhieuDatHang_Click
        // Mô tả: Tìm kiếm danh sách phiếu đặt hàng theo khoảng thời gian dùng USP_HC_GetDonDatHang_ByDate.
        private void btnTimPhieuDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? tuNgay = null;
                DateTime? denNgay = null;

                if (dattungay2.EditValue != null)
                    tuNgay = Convert.ToDateTime(dattungay2.EditValue).Date;

                if (datdenNgay2.EditValue != null)
                    denNgay = Convert.ToDateTime(datdenNgay2.EditValue).Date;

                if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value > denNgay.Value)
                {
                    XtraMessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = phieuDatHangBUS.GetDanhSachPhieuDatHang_ByDate(tuNgay, denNgay);
                gridDSPhieuDatHang.DataSource = dt;

                // Định dạng cột
                var view = viewDSPhieuDatHang;
                if (view != null)
                {
                    view.OptionsView.ColumnAutoWidth = false;

                    if (view.Columns["NgayDatHang"] != null)
                    {
                        view.Columns["NgayDatHang"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                        view.Columns["NgayDatHang"].DisplayFormat.FormatString = "dd/MM/yyyy";
                    }
                    if (view.Columns["NgayGiaoHangDuKien"] != null)
                    {
                        view.Columns["NgayGiaoHangDuKien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                        view.Columns["NgayGiaoHangDuKien"].DisplayFormat.FormatString = "dd/MM/yyyy";
                    }
                    if (view.Columns["NgayDuyet"] != null)
                    {
                        view.Columns["NgayDuyet"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                        view.Columns["NgayDuyet"].DisplayFormat.FormatString = "dd/MM/yyyy";
                    }

                    if (view.Columns["TrangThai"] != null)
                    {
                        view.Columns["TrangThai"].Caption = "Trạng thái";
                    }
                    if (view.Columns["TrangThaiThanhToan"] != null)
                    {
                        view.Columns["TrangThaiThanhToan"].Caption = "TT Thanh Toán";
                    }

                   // view.BestFitColumns();
                }

                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Không tìm thấy phiếu đặt hàng trong khoảng thời gian đã chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tìm kiếm phiếu đặt hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện: gridNoiDungPhieuDatHang_Click
        // Mô tả: Xử lý khi nhấp vào gridNoiDungPhieuDatHang (hiện tại để trống).
        private void gridNoiDungPhieuDatHang_Click(object sender, EventArgs e)
        {

        }

        // Xử lý sự kiện: btnDuyetPhieu_Click
        // Mô tả: Xử lý duyệt phiếu đặt hàng (hiện tại để trống).
        private void btnDuyetPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần duyệt.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrWhiteSpace(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.ChuyenDuyet)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được duyệt phiếu khi trạng thái là Chuyển duyệt.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn duyệt phiếu đặt hàng này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái sang DUYỆT MUA =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.DuyetMua,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Duyệt phiếu đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.DuyetMua);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.DuyetMua);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi duyệt phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // Xử lý sự kiện: btnTuChoi_Click
        // Mô tả: Xử lý từ chối phiếu đặt hàng (hiện tại để trống).
        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần từ chối.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrWhiteSpace(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.ChuyenDuyet)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được từ chối phiếu khi trạng thái là Chuyển duyệt.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn từ chối phiếu đặt hàng này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái sang TỪ CHỐI =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.TuChoi,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Từ chối phiếu đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.TuChoi);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.TuChoi);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi từ chối phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // Xử lý sự kiện: btnInPhieuDatHang_Click
        // Mô tả: Xử lý in phiếu đặt hàng (hiện tại để trống).
        private void btnInPhieuDatHang_Click(object sender, EventArgs e)
        {

        }

        // Xử lý sự kiện: btnHuyDuyet_Click
        // Mô tả: Xử lý hủy duyệt phiếu đặt hàng (hiện tại để trống).
        private void btnHuyDuyet_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần huỷ duyệt.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrWhiteSpace(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại (ENUM + DataRow) =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.DuyetMua)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được huỷ duyệt khi phiếu ở trạng thái Duyệt mua.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn huỷ duyệt phiếu đặt hàng này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái về CHUYỂN DUYỆT =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.ChuyenDuyet,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Huỷ duyệt phiếu đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.ChuyenDuyet);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.ChuyenDuyet);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi huỷ duyệt phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // Helper: Lấy giá trị an toàn
        private string SafeGetString(DataRow row, string col)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(col)) return string.Empty;
                var v = row[col];
                return v != null && v != DBNull.Value ? v.ToString() : string.Empty;
            }
            catch { return string.Empty; }
        }
        private int SafeGetInt(DataRow row, string col)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(col)) return 0;
                var v = row[col];
                if (v == null || v == DBNull.Value) return 0;
                int.TryParse(v.ToString(), out int i);
                return i;
            }
            catch { return 0; }
        }
        private TrangThaiDonDatHang SafeGetTrangThai(GridView view, string columnName)
        {
            try
            {
                if (view == null || view.FocusedRowHandle < 0)
                    return TrangThaiDonDatHang.KhoiTao;

                object value = view.GetFocusedRowCellValue(columnName);
                if (value == null || value == DBNull.Value)
                    return TrangThaiDonDatHang.KhoiTao;

                int intValue = Convert.ToInt32(value);

                if (!Enum.IsDefined(typeof(TrangThaiDonDatHang), intValue))
                    return TrangThaiDonDatHang.KhoiTao;

                return (TrangThaiDonDatHang)intValue;
            }
            catch
            {
                return TrangThaiDonDatHang.KhoiTao;
            }
        }

        private decimal SafeGetDecimal(DataRow row, string col)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(col)) return 0m;
                var v = row[col];
                if (v == null || v == DBNull.Value) return 0m;
                decimal.TryParse(v.ToString(), out decimal d);
                return d;
            }
            catch { return 0m; }
        }
        private double SafeGetDouble(DataRow row, string col)
        {
            try
            {
                if (row == null || !row.Table.Columns.Contains(col)) return 0.0;
                var v = row[col];
                if (v == null || v == DBNull.Value) return 0.0;
                double.TryParse(v.ToString(), out double d);
                return d;
            }
            catch { return 0.0; }
        }

        // Helper: Cập nhật header phiếu đặt hàng từ dòng PR
        private void LoadPhieuHeaderFromPRRow(DataRow prRow)
        {
            try
            {
                // Mã phiếu PR chỉ để tham chiếu, mã phiếu đặt hàng tạo sau khi lưu
                txtMoTa.Text = SafeGetString(prRow, "MoTa");
                txtGhiChu.Text = SafeGetString(prRow, "GhiChu");

                // Thời gian mong muốn nhận
                if (prRow.Table.Columns.Contains("ThoiGianNhanHang") && prRow["ThoiGianNhanHang"] != DBNull.Value)
                    dtptgMuonNhan.EditValue = Convert.ToDateTime(prRow["ThoiGianNhanHang"]);
                else
                    dtptgMuonNhan.EditValue = DateTime.Now.AddDays(7);

                // Nhà cung cấp nếu có trong PR
                if (prRow.Table.Columns.Contains("MaNCC") && prRow["MaNCC"] != DBNull.Value)
                    comNCC.EditValue = prRow["MaNCC"].ToString();

                // Trạng thái hiển thị
                txtTrangThai.EditValue = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
                SetButtonStateByTrangThai(TrangThaiDonDatHang.KhoiTao);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi cập nhật thông tin phiếu từ PR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper: Merge chi tiết PR vào gridDSHangHoa với tránh trùng và bổ sung DonGia/ThanhTien
        private void MergeChiTietPRToHangHoa(DataTable dtCT, string maPhieuDeXuat)
        {
            // Chuẩn hóa schema cần thiết
            if (!dtCT.Columns.Contains("MaPhieuDeXuat")) dtCT.Columns.Add("MaPhieuDeXuat", typeof(string));
            if (!dtCT.Columns.Contains("DonGia")) dtCT.Columns.Add("DonGia", typeof(decimal));
            if (!dtCT.Columns.Contains("ThanhTien")) dtCT.Columns.Add("ThanhTien", typeof(double));

            // Điền mặc định DonGia = 0, ThanhTien = SoLuong*DonGia
            foreach (DataRow r in dtCT.Rows)
            {
                r["MaPhieuDeXuat"] = maPhieuDeXuat;
                if (r["DonGia"] == DBNull.Value) r["DonGia"] = 0m;
                decimal dg = SafeGetDecimal(r, "DonGia");
                decimal sl = SafeGetDecimal(r, "SoLuong");
                r["ThanhTien"] = (double)(sl * dg);
            }

            // DataSource hiện tại
            DataTable dtGrid = gridDSHangHoa.DataSource as DataTable;
            if (dtGrid == null)
            {
                // Tạo bản sao để đảm bảo schema giữ nguyên
                dtGrid = dtCT.Copy();
                gridDSHangHoa.DataSource = dtGrid;
            }
            else
            {
                // Đảm bảo các cột bắt buộc tồn tại
                string[] requiredCols = { "MaPhieuDeXuat", "MaHangHoa", "TenHangHoa", "SoLuong", "DonGia", "ThanhTien" };
                foreach (string col in requiredCols)
                {
                    if (!dtGrid.Columns.Contains(col))
                    {
                        Type t = typeof(string);
                        if (col == "SoLuong") t = typeof(decimal);
                        if (col == "DonGia") t = typeof(decimal);
                        if (col == "ThanhTien") t = typeof(double);
                        dtGrid.Columns.Add(col, t);
                    }
                }

                // Gộp theo MaHangHoa, nếu trùng thì cộng dồn SoLuong, giữ DonGia hiện tại nếu > 0
                foreach (DataRow src in dtCT.Rows)
                {
                    string maHH = SafeGetString(src, "MaHangHoa");
                    if (string.IsNullOrEmpty(maHH)) continue;

                    var existing = dtGrid.Select($"MaHangHoa = '{maHH.Replace("'", "''")}'");
                    if (existing.Length == 0)
                    {
                        dtGrid.ImportRow(src);
                    }
                    else
                    {
                        DataRow dst = existing[0];
                        decimal slSrc = SafeGetDecimal(src, "SoLuong");
                        decimal slDst = SafeGetDecimal(dst, "SoLuong");
                        decimal dgSrc = SafeGetDecimal(src, "DonGia");
                        decimal dgDst = SafeGetDecimal(dst, "DonGia");

                        dst["SoLuong"] = slDst + slSrc;
                        // Ưu tiên đơn giá đã có nếu > 0, nếu chưa thì lấy từ src nếu > 0
                        if (dgDst <= 0 && dgSrc > 0)
                            dst["DonGia"] = dgSrc;

                        decimal dgFinal = SafeGetDecimal(dst, "DonGia");
                        dst["ThanhTien"] = (double)((slDst + slSrc) * dgFinal);
                    }
                }
                gridDSHangHoa.DataSource = dtGrid;
            }

            // Cấu hình hiển thị sau khi gộp
            ConfigureGridDSHangHoa();
        }

        // Event: checkbox chọn/bỏ chọn PR -> thêm/xóa chi tiết hàng hóa tương ứng
        private void chkitem_Chon_CheckedChanged(object sender, EventArgs e)
        {
            var checkEdit = sender as CheckEdit;
            if (viewDSPhieuPR.FocusedRowHandle < 0) return;
            DataRow prRow = viewDSPhieuPR.GetDataRow(viewDSPhieuPR.FocusedRowHandle);
            if (prRow == null) return;

            string maPhieu = SafeGetString(prRow, "MaPhieuDeXuat");
            DataTable dtGrid = gridDSHangHoa.DataSource as DataTable;

            if (checkEdit != null && checkEdit.Checked)
            {
                try
                {
                    // Cập nhật header phiếu đặt hàng từ PR
                    LoadPhieuHeaderFromPRRow(prRow);

                    // Lấy chi tiết PR từ DB
                    CnPKham();
                    using (SqlCommand cmd = new SqlCommand("USP_HC_LayChiTietPhieuDeXuat", conpk))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);

                        DataTable dtCT = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dtCT);
                        }

                        // Gộp chi tiết vào gridDSHangHoa
                        MergeChiTietPRToHangHoa(dtCT, maPhieu);
                    }

                    // Đảm bảo format hiển thị đẹp
                    viewDSHangHoa.OptionsView.ColumnAutoWidth = false;
                    viewDSHangHoa.BestFitColumns();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Lỗi khi thêm chi tiết từ PR: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (checkEdit != null && !checkEdit.Checked)
            {
                try
                {
                    // Xóa các dòng thuộc PR này khỏi gridDSHangHoa
                    if (dtGrid != null && dtGrid.Rows.Count > 0)
                    {
                        var rowsToRemove = dtGrid.Select($"MaPhieuDeXuat = '{maPhieu.Replace("'", "''")}'");
                        foreach (var dr in rowsToRemove)
                        {
                            dtGrid.Rows.Remove(dr);
                        }
                        dtGrid.AcceptChanges();
                        gridDSHangHoa.DataSource = dtGrid;

                        // Nếu không còn hàng hóa, cũng làm sạch một số control liên quan
                        if (dtGrid.Rows.Count == 0)
                        {
                            txtMoTa.Text = string.Empty;
                            txtGhiChu.Text = string.Empty;
                            comNCC.EditValue = null;
                            txtTrangThai.EditValue = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
                        }

                        viewDSHangHoa.BestFitColumns();
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Lỗi khi xóa chi tiết PR khỏi danh sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnChuyenDuyet_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra đã chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần chuyển duyệt.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrEmpty(maDonDatHang))
                {
                    XtraMessageBox.Show("Không xác định được mã phiếu.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại phiếu =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại (ENUM) =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.KhoiTao)
                {
                    XtraMessageBox.Show(
                        $"Không thể chuyển duyệt.\nTrạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Chuyển trạng thái sang CHUYỂN DUYỆT =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.ChuyenDuyet,
                    Environment.UserName,
                    out thongBao
                );

                // ===== b4. Thông báo kết quả =====
                if (!ketQua)
                {
                    XtraMessageBox.Show(thongBao,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                XtraMessageBox.Show("Chuyển duyệt phiếu đặt hàng thành công.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ===== b5. Load lại danh sách phiếu =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b6. Set lại trạng thái button =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.ChuyenDuyet);

                // ===== b7. Set lại trạng thái hiển thị =====
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.ChuyenDuyet);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi chuyển duyệt phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnHuyChuyenDuyet_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần huỷ chuyển duyệt.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrEmpty(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.ChuyenDuyet)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được huỷ chuyển duyệt khi phiếu ở trạng thái Chuyển duyệt.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận người dùng =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn huỷ chuyển duyệt phiếu này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái về KHỞI TẠO =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.KhoiTao,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Huỷ chuyển duyệt phiếu đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.KhoiTao);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi huỷ chuyển duyệt phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần thực hiện đặt hàng.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrWhiteSpace(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.DuyetMua)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được đặt hàng khi phiếu ở trạng thái Duyệt mua.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn chuyển phiếu này sang trạng thái Đặt hàng không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái sang ĐẶT HÀNG =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.DatHang,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Chuyển trạng thái Đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.DatHang);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.DatHang);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi thực hiện đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnHuyDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== b0. Kiểm tra chọn phiếu =====
                if (viewDSPhieuDatHang == null || viewDSPhieuDatHang.FocusedRowHandle < 0)
                {
                    XtraMessageBox.Show(
                        "Vui lòng chọn phiếu đặt hàng cần huỷ đặt hàng.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = viewDSPhieuDatHang.GetDataRow(viewDSPhieuDatHang.FocusedRowHandle);
                if (row == null) return;

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (string.IsNullOrWhiteSpace(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Không xác định được mã phiếu.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b1. Kiểm tra tồn tại =====
                if (!phieuDatHangBUS.KiemTraTonTai(maDonDatHang))
                {
                    XtraMessageBox.Show(
                        "Phiếu đặt hàng không tồn tại hoặc đã bị xóa.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b2. Kiểm tra trạng thái hiện tại =====
                TrangThaiDonDatHang trangThaiHienTai = SafeGetTrangThai(viewDSPhieuDatHang, "TrangThai");

                if (trangThaiHienTai != TrangThaiDonDatHang.DatHang)
                {
                    XtraMessageBox.Show(
                        $"Chỉ được huỷ đặt hàng khi phiếu ở trạng thái Đặt hàng.\n" +
                        $"Trạng thái hiện tại: {GetTrangThaiText(trangThaiHienTai)}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn huỷ đặt hàng phiếu này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== b4. Chuyển trạng thái về DUYỆT MUA =====
                string thongBao;
                bool ketQua = phieuDatHangBUS.ChuyenTrangThai(
                    maDonDatHang,
                    (int)TrangThaiDonDatHang.DuyetMua,
                    Environment.UserName,
                    out thongBao
                );

                if (!ketQua)
                {
                    XtraMessageBox.Show(
                        thongBao,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ===== b5. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Huỷ đặt hàng thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ===== b6. Reload danh sách =====
                btnTimPhieuDatHang_Click(sender, e);

                // ===== b7. Set lại UI =====
                SetButtonStateByTrangThai(TrangThaiDonDatHang.DuyetMua);
                txtTrangThai_S.Text = GetTrangThaiText(TrangThaiDonDatHang.DuyetMua);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi huỷ đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void panelControl6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}