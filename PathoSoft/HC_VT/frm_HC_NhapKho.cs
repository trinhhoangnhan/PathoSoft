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
    
    public partial class frm_HC_NhapKho : DevExpress.XtraEditors.XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private readonly HC_PhieuDeXuat_BUS phieuDeXuatBUS = new HC_PhieuDeXuat_BUS();
        private readonly HC_PhieuDatHang_BUS phieuDatHangBUS = new HC_PhieuDatHang_BUS();
        private readonly HC_DMNhaCungCap_BUS nccBUS = new HC_DMNhaCungCap_BUS();

        private DevExpress.XtraGrid.GridControl gridDSPhieuPO => gridDSPhieuDatHang;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDSPhieuPO => viewDSPhieuDatHang;
        private DevExpress.XtraGrid.GridControl gridNDPhieuPO => gridNDPhieuDatHang;
        private DevExpress.XtraGrid.Views.Grid.GridView viewNDPhieuPO => viewNDPhieuDatHang;

        // Constructor: frmHC_PhieuDatHang
        // Mô tả: Khởi tạo form và các thành phần giao diện.
        public frm_HC_NhapKho()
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
                viewNDPhieuDatHang.OptionsBehavior.Editable = true;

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
                GridColumn colDonGia = viewNDPhieuDatHang.Columns["DonGia"];
                if (colDonGia == null)
                {
                    colDonGia = new GridColumn
                    {
                        FieldName = "DonGia",
                        Caption = "Đơn Giá",
                        Visible = true,
                        VisibleIndex = viewNDPhieuDatHang.Columns.Count
                    };
                    viewNDPhieuDatHang.Columns.Add(colDonGia);
                }

                // Định dạng cột DonGia
                colDonGia.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colDonGia.DisplayFormat.FormatString = "#,##0.##"; // Phân cách phần nghìn
                colDonGia.AppearanceCell.Font = new Font(viewNDPhieuDatHang.Appearance.Row.Font.FontFamily, viewNDPhieuDatHang.Appearance.Row.Font.Size + 2, FontStyle.Regular); // Tăng font size +2
                colDonGia.AppearanceCell.ForeColor = Color.Purple; // Màu tím
                colDonGia.ColumnEdit = textEditDonGia; // Gắn RepositoryItemTextEdit để kiểm soát nhập liệu

                // Định dạng cột thành tiền
                viewNDPhieuNhap.Columns["ThanhTien"].DisplayFormat.FormatType =
                                                    DevExpress.Utils.FormatType.Numeric;
                viewNDPhieuNhap.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0.##";

                // Đảm bảo các cột khác cần thiết
                if (!viewNDPhieuDatHang.Columns.Any(c => c.FieldName == "MaDonDatHang"))
                {
                    GridColumn colMaPhieuDeXuat = new GridColumn
                    {
                        FieldName = "MaDonDatHang",
                        Caption = "Mã phiếu đặt hàng",
                        Visible = true,
                        VisibleIndex = 0
                    };
                    viewNDPhieuDatHang.Columns.Add(colMaPhieuDeXuat);
                }
                if (!viewNDPhieuDatHang.Columns.Any(c => c.FieldName == "MaHangHoa"))
                {
                    GridColumn colMaHangHoa = new GridColumn
                    {
                        FieldName = "MaHangHoa",
                        Caption = "Mã Hàng Hóa",
                        Visible = true,
                        VisibleIndex = 1
                    };
                    viewNDPhieuDatHang.Columns.Add(colMaHangHoa);
                }
                if (!viewNDPhieuDatHang.Columns.Any(c => c.FieldName == "SoLuong"))
                {
                    GridColumn colSoLuong = new GridColumn
                    {
                        FieldName = "SoLuong",
                        Caption = "Số Lượng",
                        Visible = true,
                        VisibleIndex = 2
                    };
                    viewNDPhieuDatHang.Columns.Add(colSoLuong);
                }

                viewNDPhieuDatHang.OptionsView.ColumnAutoWidth = false;
                viewNDPhieuDatHang.BestFitColumns();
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
                datTuNgay2.EditValue = prevDay;
                datDenNgay2.EditValue = now;

                // Thông tin chi tiết (mong muốn nhận hàng)
                dtptgMuonNhan.EditValue = now;

                // Load danh mục nhà cung cấp
                LoadDanhMucNhaCungCap();

                FormatTongTienControls();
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

        // Xử lý sự kiện: btnLam Moi_Click
        // Mô tả: Reset tất cả các control trên form và thiết lập trạng thái nút về ban đầu.
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            InitializeFormControls();
            //XtraMessageBox.Show("Đã làm mới form thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeFormControls()
        {
            DateTime now = DateTime.Now;
            DateTime prevDay = now.AddDays(-1);
            DateTime oneWeekLater = now.AddDays(7);

            dateTuNgay.EditValue = prevDay;
            dateDenNgay.EditValue = now;
            txtMaDonDatHang.Text = string.Empty;
            txtMaDonDatHang2.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtTrangThai.EditValue = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
            dtptgMuonNhan.EditValue = oneWeekLater;
            comNCC.EditValue = null;
            txtMaPhieuNhapKho.Text = string.Empty;

            datTuNgay2.EditValue = prevDay;
            datDenNgay2.EditValue = now;
            txtMaPhieuNhap.Text = string.Empty;
            txtMoTa_S.Text = string.Empty;
            txtGhiChu_S.Text = string.Empty;
            txtTrangThai_S.Text = string.Empty;
            datTGNhan_S.EditValue = null;
            comNCC_S.EditValue = null;

            txtThanhTien.EditValue = 0m;
            txtTienThue.EditValue = 0m;
            txtTienThanhToan.EditValue = 0m;

            gridDSPhieuPO.DataSource = null;
            gridNDPhieuPO.DataSource = null;
            gridDSPhieuNhap.DataSource = null;
            gridNDPhieuNhap.DataSource = null;

            LoadDanhMucNhaCungCap();
            ConfigureGridDSHangHoa();
            SetButtonStateByTrangThai(TrangThaiDonDatHang.KhoiTao);
            SetButtonStateByTrangThaiPhieuNhap(TrangThaiPhieuNhap.KhoiTao);
        }

        private DataTable CreateCTDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("MaHangHoa", typeof(string));
            dt.Columns.Add("SoLuongNhap", typeof(decimal));
            dt.Columns.Add("LoHang", typeof(string));
            dt.Columns.Add("NgayHetHan", typeof(string));
            dt.Columns.Add("DonGiaTruocThue", typeof(decimal));
            dt.Columns.Add("ThueSuat", typeof(decimal));
            dt.Columns.Add("TienThue", typeof(decimal));
            dt.Columns.Add("ThanhTienTruocThue", typeof(decimal));
            dt.Columns.Add("ThanhTienSauThue", typeof(decimal));

            return dt;
        }

        private string FormatNgayHetHan(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (value is DateTime dtValue)
                return dtValue.ToString("yyMMdd");

            string input = value.ToString().Trim();
            if (string.IsNullOrEmpty(input))
                return null;

            if (!input.All(char.IsDigit))
                return null;

            // ===== YYMM =====
            if (input.Length == 4)
            {
                int month;
                if (!int.TryParse(input.Substring(2, 2), out month))
                    return null;

                if (month < 1 || month > 12)
                    return null;

                return input;
            }

            // ===== YYMMDD =====
            if (input.Length == 6)
            {
                DateTime dt;
                if (!DateTime.TryParseExact(
                        input,
                        "yyMMdd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out dt))
                {
                    return null;
                }

                return input;
            }

            return null;
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== 1. VALIDATE =====
                if (string.IsNullOrWhiteSpace(txtMaDonDatHang.Text))
                {
                    XtraMessageBox.Show("Chưa chọn đơn đặt hàng.", "Thông báo");
                    return;
                }

                if (viewNDPhieuPO == null || viewNDPhieuPO.DataRowCount == 0)
                {
                    XtraMessageBox.Show("Chưa có chi tiết nhập kho.", "Thông báo");
                    return;
                }

                // ===== 2. TẠO DATATABLE DETAIL (TVP) =====
                DataTable dtCT = CreateCTDataTable();

                for (int i = 0; i < viewNDPhieuPO.DataRowCount; i++)
                {
                    DataRow row = viewNDPhieuPO.GetDataRow(i);
                    if (row == null) continue;

                    string loHang = row.Table.Columns.Contains("LoHang")
                        ? Convert.ToString(row["LoHang"]).Trim()
                        : string.Empty;

                    if (string.IsNullOrWhiteSpace(loHang))
                    {
                        XtraMessageBox.Show(
                            $"Dòng {i + 1}: Lot không được để trống.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    object ngayHetHanValue = row.Table.Columns.Contains("NgayHetHan")
                        ? row["NgayHetHan"]
                        : null;

                    string ngayHetHan = FormatNgayHetHan(ngayHetHanValue);
                    if (string.IsNullOrWhiteSpace(ngayHetHan))
                    {
                        XtraMessageBox.Show(
                            $"Dòng {i + 1}: Date không hợp lệ. Chỉ chấp nhận định dạng YYMM hoặc YYMMDD.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    decimal soLuong = Convert.ToDecimal(row["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(row["DonGia"]);
                    decimal thue = row["Thue"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Thue"]);

                    decimal thanhTien = soLuong * donGia;
                    decimal tienThue = thanhTien * thue;
                    decimal thanhToan = thanhTien + tienThue;

                    dtCT.Rows.Add(
                        row["MaHangHoa"].ToString(),
                        soLuong,
                        loHang,
                        ngayHetHan,
                        donGia,
                        thue,
                        tienThue,
                        thanhTien,
                        thanhToan
                    );
                }

                if (dtCT.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Danh sách chi tiết rỗng.", "Thông báo");
                    return;
                }

                // ===== 3. GỌI BUS LƯU PHIẾU NHẬP =====
                HC_PhieuNhapKho_BUS bus = new HC_PhieuNhapKho_BUS();

                string maPhieuNhapKho = bus.Insert(
                    txtMaDonDatHang.Text.Trim(),
                    Environment.UserName,
                    txtMoTa.Text,
                    txtGhiChu.Text,
                    dtCT
                );

                // ===== 4. HIỂN THỊ KẾT QUẢ =====
                txtMaPhieuNhapKho.Text = maPhieuNhapKho;

                XtraMessageBox.Show(
                    "Lưu phiếu nhập kho thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                InitializeFormControls();
                btnTimPhieuPO_Click(sender, e);

                // ===== 5. KHÓA CHỨC NĂNG SAU LƯU =====
                btnLuu.Enabled = false;
                btnXoaPhieu.Enabled = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi lưu phiếu nhập kho:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== 1. Kiểm tra đã chọn phiếu =====
                if (string.IsNullOrWhiteSpace(txtMaPhieuNhap.Text))
                {
                    XtraMessageBox.Show(
                        "Chưa chọn phiếu nhập kho.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ===== 2. Lấy trạng thái hiện tại =====
                TrangThaiPhieuNhap trangThai = SafeGetTrangThaiPhieuNhap(
                                            gridDSPhieuNhap.MainView is GridView gv &&
                                            gv.FocusedRowHandle >= 0
                                                ? gv.GetDataRow(gv.FocusedRowHandle)?["TrangThai"]
                                                : null
                                            );

                // ===== 3. Chỉ cho xoá khi Khởi tạo =====
                if (trangThai != TrangThaiPhieuNhap.KhoiTao)
                {
                    XtraMessageBox.Show(
                        "Chỉ được xoá phiếu nhập kho ở trạng thái Khởi tạo.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ===== 4. Xác nhận người dùng =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn xoá phiếu nhập kho này?\n" +
                    "Dữ liệu sẽ bị xoá và trạng thái đơn đặt hàng sẽ được rollback.",
                    "Xác nhận xoá",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== 5. Gọi BUS xoá phiếu =====
                HC_PhieuNhapKho_BUS bus = new HC_PhieuNhapKho_BUS();
                bus.HuyPhieuNhapKho(txtMaPhieuNhap.Text.Trim());

                // ===== 6. Thông báo thành công =====
                XtraMessageBox.Show(
                    "Xoá phiếu nhập kho thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // ===== 7. Reload danh sách & reset form =====
                btnTimPhieuNhap_Click(sender, e);
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Không thể xoá phiếu nhập kho:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void FormatNumericColumn(GridView view, string fieldName, string format)
        {
            if (view.Columns[fieldName] == null) return;

            view.Columns[fieldName].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            view.Columns[fieldName].DisplayFormat.FormatString = format;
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
            btnInPhieuDatHang.Enabled = false;
            btnNhapKho.Enabled = false;        
            btnLuu.Enabled = false;
            // ===== 3. Enable theo trạng thái =====
            switch (trangThai)
            {
                case TrangThaiDonDatHang.KhoiTao:
                    // Được
                    btnXoaPhieu.Enabled = true;                  
                    btnLuu.Enabled = true;
                    // Không được: các nút còn lại
                    break;

                case TrangThaiDonDatHang.ChuyenDuyet:
                    // Được                  
                    btnNhapKho.Enabled = true;
                    btnInPhieuDatHang.Enabled = true;
                    // Không được: 
                    break;

                case TrangThaiDonDatHang.DuyetMua:
                           
                    btnInPhieuDatHang.Enabled = true;
              
                    // Không được: xoá, chuyển duyệt, huỷ chuyển duyệt, duyệt
                    break;

                case TrangThaiDonDatHang.DatHang:                
                    // Được
                    btnInPhieuDatHang.Enabled = true;                 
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

  
        // Xử lý sự kiện: gridNoiDungPhieuDatHang_Click
        // Mô tả: Xử lý khi nhấp vào gridNoiDungPhieuDatHang (hiện tại để trống).
        private void gridNoiDungPhieuDatHang_Click(object sender, EventArgs e)
        {

        }
        

        // Xử lý sự kiện: btnInPhieuDatHang_Click
        // Mô tả: Xử lý in phiếu đặt hàng (hiện tại để trống).
        private void btnInPhieuDatHang_Click(object sender, EventArgs e)
        {
            MessageBox.Show("In phiếu đặt hàng đang được phát triển", "Thông báo", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);    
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

        private void btnTimPhieuPO_Click(object sender, EventArgs e)
        {
            try
            {
                ResetThongTinPhieuDatHang();

                DateTime? tuNgay = null;
                DateTime? denNgay = null;

                if (dateTuNgay.EditValue != null)
                    tuNgay = Convert.ToDateTime(dateTuNgay.EditValue).Date;

                if (dateDenNgay.EditValue != null)
                    denNgay = Convert.ToDateTime(dateDenNgay.EditValue).Date;

                // ===== Trạng thái: ĐÃ ĐẶT HÀNG =====
                TrangThaiDonDatHang trangThai = TrangThaiDonDatHang.DatHang;

                DataTable dt = phieuDatHangBUS.GetDanhSachPhieuDatHang_ByDate_TrangThai(
                    tuNgay,
                    denNgay,
                    (int?)trangThai
                );

                gridDSPhieuPO.DataSource = dt;

                if (viewDSPhieuPO != null)
                {
                    viewDSPhieuPO.BestFitColumns();
                    viewDSPhieuPO.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi tìm phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ResetThongTinPhieuDatHang()
        {
            txtMaDonDatHang.Text = string.Empty;
            txtMaPhieuNhapKho.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtTrangThai.Text = GetTrangThaiText(TrangThaiDonDatHang.KhoiTao);
            comNCC.EditValue = null;

            dtptgMuonNhan.EditValue = null;

            txtThanhTien.EditValue = 0m;
            txtTienThue.EditValue = 0m;
            txtTienThanhToan.EditValue = 0m;

            gridNDPhieuPO.DataSource = null;
            if (viewNDPhieuPO != null)
            {
                viewNDPhieuPO.ClearSelection();
            }

            SetButtonStateByTrangThai(TrangThaiDonDatHang.KhoiTao);
        }

        private void FormatTongTienControls()
        {
            txtThanhTien.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtThanhTien.Properties.DisplayFormat.FormatString = "#,##0.0#";
            txtThanhTien.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtThanhTien.Properties.EditFormat.FormatString = "#,##0.0#";
            txtThanhTien.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            txtThanhTien.Properties.Mask.EditMask = "#,##0.0#";
            txtThanhTien.Properties.Mask.UseMaskAsDisplayFormat = true;

            txtTienThue.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThue.Properties.DisplayFormat.FormatString = "#,##0.0#";
            txtTienThue.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThue.Properties.EditFormat.FormatString = "#,##0.0#";
            txtTienThue.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            txtTienThue.Properties.Mask.EditMask = "#,##0.0#";
            txtTienThue.Properties.Mask.UseMaskAsDisplayFormat = true;

            txtTienThanhToan.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThanhToan.Properties.DisplayFormat.FormatString = "#,##0.0#";
            txtTienThanhToan.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThanhToan.Properties.EditFormat.FormatString = "#,##0.0#";
            txtTienThanhToan.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            txtTienThanhToan.Properties.Mask.EditMask = "#,##0.0#";
            txtTienThanhToan.Properties.Mask.UseMaskAsDisplayFormat = true;
        }

        private void gridDSPhieuPO_Click(object sender, EventArgs e)
        {
            try
            {
                if (viewDSPhieuPO == null || viewDSPhieuPO.FocusedRowHandle < 0)
                    return;

                DataRow row = viewDSPhieuPO.GetDataRow(viewDSPhieuPO.FocusedRowHandle);
                if (row == null)
                    return;

                txtMaDonDatHang.Text = SafeGetString(row, "MaDonDatHang");
                comNCC.EditValue = SafeGetString(row, "MaNhaCungCap");
                txtMoTa.Text = SafeGetString(row, "MoTa");
                txtGhiChu.Text = SafeGetString(row, "GhiChu");

                if (row.Table.Columns.Contains("NgayGiaoHangDuKien") && row["NgayGiaoHangDuKien"] != DBNull.Value)
                    dtptgMuonNhan.EditValue = Convert.ToDateTime(row["NgayGiaoHangDuKien"]);
                else
                    dtptgMuonNhan.EditValue = null;

                TrangThaiDonDatHang trangThai = SafeGetTrangThai(viewDSPhieuPO, "TrangThai");
                txtTrangThai.Text = GetTrangThaiText(trangThai);

                string maDonDatHang = SafeGetString(row, "MaDonDatHang");
                if (!string.IsNullOrEmpty(maDonDatHang))
                {
                    DataTable dtCT = phieuDatHangBUS.GetChiTietDonDatHang(maDonDatHang);
                    gridNDPhieuPO.DataSource = dtCT;
                    TinhTongTien_PhieuPO();

                    if (viewNDPhieuPO != null)
                    {
                        viewNDPhieuPO.OptionsView.ColumnAutoWidth = false;

                        FormatNumericColumn(viewNDPhieuPO, "SoLuong", "#,#0");
                        FormatNumericColumn(viewNDPhieuPO, "DonGia", "#,#0");
                        FormatNumericColumn(viewNDPhieuPO, "ThanhTien", "#,#0");
                        FormatNumericColumn(viewNDPhieuPO, "ThanhToan", "#,#0");
                        FormatNumericColumn(viewNDPhieuPO, "Thue", "#,#0");
                        viewNDPhieuPO.BestFitColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show( "Lỗi khi hiển thị thông tin phiếu đặt hàng:\n" + ex.Message,
                                    "Lỗi",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
        }

        private void gridNDPhieuPO_Click(object sender, EventArgs e)
        {
        }

        private TrangThaiPhieuNhap SafeGetTrangThaiPhieuNhap(object value)
        {
            if (value == null || value == DBNull.Value)
                return TrangThaiPhieuNhap.KhoiTao;

            int i;
            if (int.TryParse(value.ToString(), out i) &&
                Enum.IsDefined(typeof(TrangThaiPhieuNhap), i))
            {
                return (TrangThaiPhieuNhap)i;
            }

            return TrangThaiPhieuNhap.KhoiTao;
        }

        private void btnTimPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? tuNgay = datTuNgay2.EditValue != null
                    ? datTuNgay2.DateTime.Date
                    : (DateTime?)null;

                DateTime? denNgay = datDenNgay2.EditValue != null
                    ? datDenNgay2.DateTime.Date
                    : (DateTime?)null;

                if (tuNgay.HasValue && denNgay.HasValue && tuNgay > denNgay)
                {
                    XtraMessageBox.Show(
                        "Từ ngày không được lớn hơn đến ngày.",
                        "Thông báo"
                    );
                    return;
                }

                // ===== GỌI BUS =====
                HC_PhieuNhapKho_BUS bus = new HC_PhieuNhapKho_BUS();
                DataTable dt = bus.GetList(tuNgay, denNgay, null);

                // ===== THÊM CỘT TEXT TRẠNG THÁI =====
                if (!dt.Columns.Contains("TrangThaiText"))
                    dt.Columns.Add("TrangThaiText", typeof(string));

                // ===== CONVERT TRẠNG THÁI =====
                foreach (DataRow row in dt.Rows)
                {
                    row["TrangThaiText"] =
                        GetTrangThaiPhieuNhapText(row["TrangThai"]);
                }

                // ===== FILL GRID =====
                gridDSPhieuNhap.DataSource = dt;

                GridView view = gridDSPhieuNhap.MainView as GridView;
                if (view != null)
                {
                    // Ẩn cột INT
                    if (view.Columns["TrangThai"] != null)
                        view.Columns["TrangThai"].Visible = false;

                    // Đổi caption cột TEXT
                    if (view.Columns["TrangThaiText"] != null)
                        view.Columns["TrangThaiText"].Caption = "Trạng thái";

                    view.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi tải danh sách phiếu nhập kho:\n" + ex.Message,
                    "Lỗi"
                );
            }
        }

        private string GetTrangThaiPhieuNhapText(object value)
        {
            TrangThaiPhieuNhap trangThai = TrangThaiPhieuNhap.KhoiTao;

            if (value != null && value != DBNull.Value)
            {
                int i;
                if (int.TryParse(value.ToString(), out i) &&
                    Enum.IsDefined(typeof(TrangThaiPhieuNhap), i))
                {
                    trangThai = (TrangThaiPhieuNhap)i;
                }
            }

            switch (trangThai)
            {
                case TrangThaiPhieuNhap.NhapKho:
                    return "Đã nhập kho";
                case TrangThaiPhieuNhap.KhoiTao:
                default:
                    return "Khởi tạo";
            }
        }

        private void LoadChiTietPhieuNhap(string maPhieuNhap)
        {
            HC_PhieuNhapKho_BUS bus = new HC_PhieuNhapKho_BUS();
            DataTable dt = bus.GetDetail(maPhieuNhap);

            gridNDPhieuNhap.DataSource = dt;

            GridView view = gridNDPhieuNhap.MainView as GridView;
            if (view != null)
            {
                view.BestFitColumns();
                view.ClearSelection();
            }
        }

        private void SetButtonStateByTrangThaiPhieuNhap( TrangThaiPhieuNhap trangThai)
        {
            //btnLuu.Enabled = trangThai == TrangThaiPhieuNhap.KhoiTao;
            btnNhapKho.Enabled = trangThai == TrangThaiPhieuNhap.KhoiTao;
            btnCapNhat.Enabled = trangThai == TrangThaiPhieuNhap.KhoiTao;
            //btnIn.Enabled = true;
            btnXoaPhieu.Enabled = trangThai == TrangThaiPhieuNhap.KhoiTao;
        }

        private void gridDSPhieuNhap_Click(object sender, EventArgs e)
        {
            GridView view = gridDSPhieuNhap.MainView as GridView;
            if (view == null || view.FocusedRowHandle < 0) return;

            DataRow row = view.GetDataRow(view.FocusedRowHandle);
            if (row == null) return;

            // ===== Header =====
            txtMaPhieuNhap.Text = row["MaPhieuNhapKho"]?.ToString();
            txtMaDonDatHang2.Text = row["MaDonDatHang"]?.ToString();

            if (row["NgayTao"] != DBNull.Value)
                datTGNhan_S.DateTime = Convert.ToDateTime(row["NgayTao"]);
            else
                datTGNhan_S.EditValue = null;

            txtMoTa_S.Text = row["MoTa"]?.ToString();
            txtGhiChu_S.Text = row["GhiChu"]?.ToString();

            txtTrangThai_S.Text = GetTrangThaiPhieuNhapText(row["TrangThai"]);

            TrangThaiPhieuNhap trangThai = SafeGetTrangThaiPhieuNhap(row["TrangThai"]);
            SetButtonStateByTrangThaiPhieuNhap(trangThai);

            // ===== LOAD DETAIL =====
            LoadChiTietPhieuNhap(txtMaPhieuNhap.Text);
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== 1. Kiểm tra chọn phiếu =====
                if (string.IsNullOrWhiteSpace(txtMaPhieuNhap.Text))
                {
                    XtraMessageBox.Show(
                        "Chưa chọn phiếu nhập kho.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ===== 2. Kiểm tra trạng thái =====
                TrangThaiPhieuNhap trangThai =
                    SafeGetTrangThaiPhieuNhap(txtTrangThai_S.Tag);

                if (trangThai != TrangThaiPhieuNhap.KhoiTao)
                {
                    XtraMessageBox.Show(
                        "Chỉ được nhập kho phiếu ở trạng thái Khởi tạo.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ===== 3. Xác nhận =====
                if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn nhập kho phiếu này?\n" +
                    "Sau khi nhập kho sẽ không thể chỉnh sửa.",
                    "Xác nhận nhập kho",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // ===== 4. Lấy chi tiết phiếu nhập =====
                GridView viewCT = gridNDPhieuNhap.MainView as GridView;
                if (viewCT == null || viewCT.RowCount == 0)
                {
                    XtraMessageBox.Show(
                        "Phiếu nhập kho chưa có chi tiết.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                HC_TonKho_BUS tonKhoBus = new HC_TonKho_BUS();
                string maKho = "Kho01";

                if (string.IsNullOrWhiteSpace(maKho))
                    throw new Exception("Chưa chọn kho nhập.");

                string maPhieuNhapKho = txtMaPhieuNhap.Text.Trim();
                string ngayNhap = DateTime.Now.ToString("yyyyMMdd");

                // ===== 5. Nhập kho từng dòng =====
                for (int i = 0; i < viewCT.RowCount; i++)
                {
                    string maHangHoa = viewCT.GetRowCellValue(i, "MaHangHoa")?.ToString();
                    string loHang = viewCT.GetRowCellValue(i, "LoHang")?.ToString();
                    string ngayHetHan = viewCT.GetRowCellValue(i, "NgayHetHan")?.ToString();

                    decimal soLuongNhap = Convert.ToDecimal(
                        viewCT.GetRowCellValue(i, "SoLuong") ?? 0
                    );

                    if (soLuongNhap <= 0)
                        continue;

                    tonKhoBus.NhapKho(
                        maKho,
                        maHangHoa,
                        maPhieuNhapKho,
                        loHang,
                        ngayHetHan,
                        ngayNhap,
                        soLuongNhap
                    );
                }

                // ===== 6. Update trạng thái phiếu nhập =====
                HC_PhieuNhapKho_BUS pnkBus = new HC_PhieuNhapKho_BUS();
                pnkBus.UpdateTrangThai(
                    maPhieuNhapKho,
                    (int)TrangThaiPhieuNhap.NhapKho
                );

                // ===== 7. Thông báo =====
                XtraMessageBox.Show(
                    "Nhập kho thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // ===== 8. Reload UI =====
                btnTimPhieuNhap_Click(sender, e);
                SetButtonStateByTrangThaiPhieuNhap(TrangThaiPhieuNhap.NhapKho);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi nhập kho:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void textItemThue_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                GridView view = gridNDPhieuDatHang.FocusedView as GridView;
                if (view == null || view.FocusedRowHandle < 0) return;

                // Cập nhật giá trị đang nhập
                if (view.ActiveEditor != null)
                {
                    view.SetRowCellValue(
                        view.FocusedRowHandle,
                        "Thue",
                        view.ActiveEditor.EditValue
                    );
                }

                ReCalcThanhTien_ThanhToan();
            }
            catch
            {
                // ignore
            }
        }

        private void TinhTongTienPhieuNhap()
        {
            GridView view = gridNDPhieuNhap.MainView as GridView;
            if (view == null) return;

            decimal tongThanhTien = 0;
            decimal tongTienThue = 0;
            decimal tongThanhToan = 0;

            for (int i = 0; i < view.RowCount; i++)
            {
                tongThanhTien += Convert.ToDecimal(view.GetRowCellValue(i, "ThanhTien") ?? 0);
                tongTienThue += Convert.ToDecimal(view.GetRowCellValue(i, "TienThue") ?? 0);
                tongThanhToan += Convert.ToDecimal(view.GetRowCellValue(i, "ThanhToan") ?? 0);
            }

            txtThanhTien.EditValue = tongThanhTien;
            txtTienThue.EditValue = tongTienThue;
            txtTienThanhToan.EditValue = tongThanhToan;
        }


        private void TinhTongTien_PhieuPO()
        {
            try
            {
                GridView view = gridNDPhieuDatHang.MainView as GridView;
                if (view == null || view.RowCount == 0)
                {
                    txtThanhTien.EditValue = 0;
                    txtTienThue.EditValue = 0;
                    txtTienThanhToan.EditValue = 0;
                    return;
                }

                decimal tongThanhTien = 0;
                decimal tongTienThue = 0;
                decimal tongThanhToan = 0;

                for (int i = 0; i < view.DataRowCount; i++)
                {
                    int rowHandle = view.GetVisibleRowHandle(i);
                    if (rowHandle < 0) continue;

                    // ===== Thành tiền =====
                    object objThanhTien = view.GetRowCellValue(rowHandle, "ThanhTien");
                    if (objThanhTien != null && objThanhTien != DBNull.Value)
                    {
                        decimal value;
                        if (decimal.TryParse(objThanhTien.ToString(), out value))
                            tongThanhTien += value;
                    }

                    // ===== Thuế (TIỀN THUẾ, không phải % thuế) =====
                    object objThue = view.GetRowCellValue(rowHandle, "Thue");
                    if (objThue != null && objThue != DBNull.Value)
                    {
                        decimal value;
                        if (decimal.TryParse(objThue.ToString(), out value))
                            tongTienThue += value;
                    }

                    // ===== Thanh toán =====
                    object objThanhToan = view.GetRowCellValue(rowHandle, "ThanhToan");
                    if (objThanhToan != null && objThanhToan != DBNull.Value)
                    {
                        decimal value;
                        if (decimal.TryParse(objThanhToan.ToString(), out value))
                            tongThanhToan += value;
                    }
                }

                // ===== Gán ra textbox =====
                txtThanhTien.EditValue = tongThanhTien;
                txtTienThue.EditValue = tongTienThue;
                txtTienThanhToan.EditValue = tongThanhToan;
            }
            catch
            {
                txtThanhTien.EditValue = 0;
                txtTienThue.EditValue = 0;
                txtTienThanhToan.EditValue = 0;
            }
        }

        private void ReCalcThanhTien_ThanhToan()
        {
            GridView view = gridNDPhieuDatHang.FocusedView as GridView;
            if (view == null || view.FocusedRowHandle < 0) return;

            int rowHandle = view.FocusedRowHandle;

            decimal soLuong = 0;
            decimal donGia = 0;
            decimal thue = 0;

            // ===== Số lượng =====
            object objSL = view.GetRowCellValue(rowHandle, "SoLuong");
            if (objSL != null && objSL != DBNull.Value)
                decimal.TryParse(objSL.ToString(), out soLuong);

            // ===== Đơn giá =====
            object objDG = view.GetRowCellValue(rowHandle, "DonGia");
            if (objDG != null && objDG != DBNull.Value)
                decimal.TryParse(objDG.ToString(), out donGia);

            // ===== Thuế =====
            object objThue = view.GetRowCellValue(rowHandle, "Thue");
            if (objThue != null && objThue != DBNull.Value)
                decimal.TryParse(objThue.ToString(), out thue);

            // ===== Thành tiền =====
            decimal thanhTien = 0;
            if (soLuong > 0 && donGia > 0)
                thanhTien = soLuong * donGia;

            // ===== Thanh toán =====
            decimal thanhToan = 0;
            if (thanhTien > 0 && thue >= 0)
                thanhToan = thanhTien + (thanhTien * thue)/100;

            // ===== Gán lại =====
            view.SetRowCellValue(rowHandle, "ThanhTien", thanhTien);
            view.SetRowCellValue(rowHandle, "ThanhToan", thanhToan);

            TinhTongTien_PhieuPO();
        }


        private void textItemSLg_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                GridView view = gridNDPhieuDatHang.FocusedView as GridView;
                if (view == null || view.FocusedRowHandle < 0) return;

                // Cập nhật giá trị đang nhập
                if (view.ActiveEditor != null)
                {
                    view.SetRowCellValue(
                        view.FocusedRowHandle,
                        "SoLuong",
                        view.ActiveEditor.EditValue
                    );
                }

                ReCalcThanhTien_ThanhToan();
            }
            catch
            {
                // ignore
            }
        }

        private void textItemDonGia_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                GridView view = gridNDPhieuDatHang.FocusedView as GridView;
                if (view == null || view.FocusedRowHandle < 0) return;

                // Cập nhật giá trị đang nhập
                if (view.ActiveEditor != null)
                {
                    view.SetRowCellValue(
                        view.FocusedRowHandle,
                        "DonGia",
                        view.ActiveEditor.EditValue
                    );
                }

                ReCalcThanhTien_ThanhToan();
            }
            catch
            {
                // ignore
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== 1. Kiểm tra phiếu =====
                if (string.IsNullOrWhiteSpace(txtMaPhieuNhap.Text))
                {
                    XtraMessageBox.Show("Chưa chọn phiếu nhập kho.", "Thông báo");
                    return;
                }

                TrangThaiPhieuNhap trangThai =
                    SafeGetTrangThaiPhieuNhap(txtTrangThai_S.Tag);

                if (trangThai != TrangThaiPhieuNhap.KhoiTao)
                {
                    XtraMessageBox.Show(
                        "Chỉ được cập nhật phiếu nhập kho ở trạng thái Khởi tạo.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ===== 2. Update HEADER =====
                HC_PhieuNhapKho_DTO dto = new HC_PhieuNhapKho_DTO
                {
                    MaPhieuNhapKho = txtMaPhieuNhap.Text.Trim(),
                    MoTa = txtMoTa_S.Text.Trim(),
                    GhiChu = txtGhiChu_S.Text.Trim(),
                    NgayTao = datTGNhan_S.DateTime
                };

                HC_PhieuNhapKho_BUS bus = new HC_PhieuNhapKho_BUS();
                bus.Update(dto);

                // ===== 3. Update DETAIL =====
                GridView view = gridNDPhieuNhap.MainView as GridView;
                if (view != null)
                {
                    HC_PhieuNhapKho_CT_BUS busCT = new HC_PhieuNhapKho_CT_BUS();

                    for (int i = 0; i < view.RowCount; i++)
                    {
                        HC_PhieuNhapKho_CT_DTO ct = new HC_PhieuNhapKho_CT_DTO
                        {
                            MaPhieuNhapKho = dto.MaPhieuNhapKho,
                            MaHangHoa = view.GetRowCellValue(i, "MaHangHoa")?.ToString(),
                            SoLuongNhap = Convert.ToDecimal(view.GetRowCellValue(i, "SoLuong") ?? 0),
                            DonGiaTruocThue = Convert.ToDecimal(view.GetRowCellValue(i, "DonGia") ?? 0),
                            ThueSuat = Convert.ToDecimal(view.GetRowCellValue(i, "Thue") ?? 0),
                            TienThue = Convert.ToDecimal(view.GetRowCellValue(i, "TienThue") ?? 0),
                            ThanhTienTruocThue = Convert.ToDecimal(view.GetRowCellValue(i, "ThanhTien") ?? 0),
                            ThanhTienSauThue = Convert.ToDecimal(view.GetRowCellValue(i, "ThanhToan") ?? 0),
                            LoHang = view.GetRowCellValue(i, "LoHang")?.ToString(),
                            NgayHetHan = FormatNgayHetHan(view.GetRowCellValue(i, "NgayHetHan"))
                        };

                        busCT.Update(ct);
                    }
                }

                // ===== 4. Thông báo =====
                XtraMessageBox.Show(
                    "Cập nhật phiếu nhập kho thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // ===== 5. Reload =====
                btnTimPhieuNhap_Click(sender, e);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi cập nhật phiếu nhập kho:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void TinhTienDong(GridView view, int rowHandle)
        {
            if (rowHandle < 0) return;

            decimal soLuong = Convert.ToDecimal(view.GetRowCellValue(rowHandle, "SoLuong") ?? 0);
            decimal donGia = Convert.ToDecimal(view.GetRowCellValue(rowHandle, "DonGia") ?? 0);
            decimal thue = Convert.ToDecimal(view.GetRowCellValue(rowHandle, "Thue") ?? 0);

            decimal thanhTien = soLuong * donGia;
            decimal tienThue = thanhTien * (thue / 100);
            decimal thanhToan = thanhTien + tienThue;

            view.SetRowCellValue(rowHandle, "ThanhTien", thanhTien);
            view.SetRowCellValue(rowHandle, "TienThue", tienThue);
            view.SetRowCellValue(rowHandle, "ThanhToan", thanhToan);
        }

        private void viewNDPhieuPO_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "SoLuong"
                || e.Column.FieldName == "DonGia"
                || e.Column.FieldName == "Thue")
            {
                GridView view = sender as GridView;
                TinhTienDong(view, e.RowHandle);

                // Tính tổng tiền cho header
                TinhTongTienPhieuNhap();
            }
        }

        private void ItemSLgNhap_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void ItemDate_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void ItemLot_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void ItemThue_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void ItemThanhToan_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void ItemThanhTien_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void TextSoLuong_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void viewNDPhieuNhap_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "SoLuong"
                || e.Column.FieldName == "DonGia"
                || e.Column.FieldName == "Thue")
            {
                GridView view = sender as GridView;
                TinhTienDong(view, e.RowHandle);

                // Tính tổng tiền cho header
                TinhTongTienPhieuNhap();
            }
        }

        private void btnTimPhieuDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? tuNgay = null;
                DateTime? denNgay = null;

                if (dateTuNgay.EditValue != null)
                    tuNgay = Convert.ToDateTime(dateTuNgay.EditValue).Date;

                if (dateDenNgay.EditValue != null)
                    denNgay = Convert.ToDateTime(dateDenNgay.EditValue).Date;

                // ===== Trạng thái: ĐÃ ĐẶT HÀNG =====
                TrangThaiDonDatHang trangThai = TrangThaiDonDatHang.DatHang;

                DataTable dt = phieuDatHangBUS.GetDanhSachPhieuDatHang_ByDate_TrangThai(
                    tuNgay,
                    denNgay,
                    (int?)trangThai
                );

                gridDSPhieuDatHang.DataSource = dt;

                if (viewDSPhieuDatHang != null)
                {
                    //viewDSPhieuDatHang.BestFitColumns();
                    viewDSPhieuDatHang.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Lỗi khi tìm phiếu đặt hàng:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}