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
    
    public partial class frm_HC_XemTonKho : DevExpress.XtraEditors.XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private readonly HC_TonKho_BUS tonKhoBUS = new HC_TonKho_BUS();
        private readonly HC_PhieuDeXuat_BUS phieuDeXuatBUS = new HC_PhieuDeXuat_BUS();
        private readonly HC_PhieuDatHang_BUS phieuDatHangBUS = new HC_PhieuDatHang_BUS();
        private readonly HC_DMNhaCungCap_BUS nccBUS = new HC_DMNhaCungCap_BUS();
             
        // Constructor: frmHC_PhieuDatHang
        // Mô tả: Khởi tạo form và các thành phần giao diện.
        public frm_HC_XemTonKho()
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
                viewTonKho.OptionsBehavior.Editable = true;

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
                GridColumn colDonGia = viewTonKho.Columns["DonGia"];
                if (colDonGia == null)
                {
                    colDonGia = new GridColumn
                    {
                        FieldName = "DonGia",
                        Caption = "Đơn Giá",
                        Visible = true,
                        VisibleIndex = viewTonKho.Columns.Count
                    };
                    viewTonKho.Columns.Add(colDonGia);
                }

                // Định dạng cột DonGia
                colDonGia.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                colDonGia.DisplayFormat.FormatString = "#,##0.##"; // Phân cách phần nghìn
                colDonGia.AppearanceCell.Font = new Font(viewTonKho.Appearance.Row.Font.FontFamily, viewTonKho.Appearance.Row.Font.Size + 2, FontStyle.Regular); // Tăng font size +2
                colDonGia.AppearanceCell.ForeColor = Color.Purple; // Màu tím
                colDonGia.ColumnEdit = textEditDonGia; // Gắn RepositoryItemTextEdit để kiểm soát nhập liệu

                // Định dạng cột thành tiền
                viewTonKho.Columns["ThanhTien"].DisplayFormat.FormatType =
                                                    DevExpress.Utils.FormatType.Numeric;
                viewTonKho.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0.##";

                // Đảm bảo các cột khác cần thiết
              
                if (!viewTonKho.Columns.Any(c => c.FieldName == "MaHangHoa"))
                {
                    GridColumn colMaHangHoa = new GridColumn
                    {
                        FieldName = "MaHangHoa",
                        Caption = "Mã Hàng Hóa",
                        Visible = true,
                        VisibleIndex = 1
                    };
                    viewTonKho.Columns.Add(colMaHangHoa);
                }
                if (!viewTonKho.Columns.Any(c => c.FieldName == "SoLuong"))
                {
                    GridColumn colSoLuong = new GridColumn
                    {
                        FieldName = "SoLuong",
                        Caption = "Số Lượng",
                        Visible = true,
                        VisibleIndex = 2
                    };
                    viewTonKho.Columns.Add(colSoLuong);
                }

                viewTonKho.OptionsView.ColumnAutoWidth = false;
                viewTonKho.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi cấu hình gridDSHangHoa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                      
         
            txtTenHangHoa.Text = string.Empty;
                        
            comNCC.EditValue = null;
      
                    
            txtThanhTien.EditValue = 0m;
            txtTienThue.EditValue = 0m;
            txtTienThanhToan.EditValue = 0m;
            txtSlgTon.EditValue = 0m;
            txtHanDung.Text = string.Empty;
            txtLot.Text = string.Empty;

            ApplyPanelNumberFormats();
            txtSlgTon.EditValue = 0m;
            txtHanDung.Text = string.Empty;
            txtLot.Text = string.Empty;

            ApplyPanelNumberFormats();
                     
            LoadDanhMucNhaCungCap();
            ConfigureGridDSHangHoa();
            LoadTonKhoToGrid();
            
        }

        private void LoadTonKhoToGrid()
        {
            try
            {
                DataTable source = tonKhoBUS.GetTonKhoChiTietChoXuatKho(
                    maKho: null,
                    tuKhoa: null);

                DataTable dt = BuildTonKhoGridData(source);
                gridTonKho.DataSource = dt;

                if (viewTonKho.Columns["SoLuong"] != null)
                {
                    viewTonKho.Columns["SoLuong"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewTonKho.Columns["SoLuong"].DisplayFormat.FormatString = "#,##0.####";
                }

                if (viewTonKho.Columns["NgayHetHan"] != null)
                {
                    viewTonKho.Columns["NgayHetHan"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                    viewTonKho.Columns["NgayHetHan"].DisplayFormat.FormatString = "dd-MM-yyyy";
                }

                if (viewTonKho.Columns["Thue"] != null)
                {
                    viewTonKho.Columns["Thue"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewTonKho.Columns["Thue"].DisplayFormat.FormatString = "#,##0.##";
                }

                if (viewTonKho.Columns["DonGia"] != null)
                {
                    viewTonKho.Columns["DonGia"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewTonKho.Columns["DonGia"].DisplayFormat.FormatString = "#,##0.##";
                }

                if (viewTonKho.Columns["ThanhTien"] != null)
                {
                    viewTonKho.Columns["ThanhTien"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewTonKho.Columns["ThanhTien"].DisplayFormat.FormatString = "#,##0.##";
                }

                if (viewTonKho.Columns["ThanhToan"] != null)
                {
                    viewTonKho.Columns["ThanhToan"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    viewTonKho.Columns["ThanhToan"].DisplayFormat.FormatString = "#,##0.##";
                }

                decimal tongThanhTien = dt.AsEnumerable().Sum(r => GetDecimalValue(r, "ThanhTien"));
                decimal tongTienThue = dt.AsEnumerable().Sum(r => GetDecimalValue(r, "ThanhTien") * GetDecimalValue(r, "Thue") / 100m);
                decimal tongThanhToan = dt.AsEnumerable().Sum(r => GetDecimalValue(r, "ThanhToan"));

                txtThanhTien.EditValue = tongThanhTien;
                txtTienThue.EditValue = tongTienThue;
                txtTienThanhToan.EditValue = tongThanhToan;
                ApplyPanelNumberFormats();

                viewTonKho.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải dữ liệu tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetStringValue(DataRow row, string colName)
        {
            if (row == null || !row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[colName]);
        }

        private static decimal GetDecimalValue(DataRow row, string colName)
        {
            if (row == null || !row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return 0m;

            decimal value;
            return decimal.TryParse(Convert.ToString(row[colName]), out value) ? value : 0m;
        }

        private static DateTime? GetDateValue(DataRow row, string colName)
        {
            if (row == null || !row.Table.Columns.Contains(colName) || row[colName] == DBNull.Value)
                return null;

            DateTime value;
            return DateTime.TryParse(Convert.ToString(row[colName]), out value) ? (DateTime?)value.Date : null;
        }

        private DataTable BuildTonKhoGridData(DataTable source)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowState", typeof(string));
            dt.Columns.Add("MaHangHoa", typeof(string));
            dt.Columns.Add("TenHangHoa", typeof(string));
            dt.Columns.Add("SoLuong", typeof(decimal));
            dt.Columns.Add("NgayHetHan", typeof(DateTime));
            dt.Columns.Add("LoHang", typeof(string));
            dt.Columns.Add("Thue", typeof(decimal));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("TenDonViTinh", typeof(string));
            dt.Columns.Add("ThanhTien", typeof(decimal));
            dt.Columns.Add("ThanhToan", typeof(decimal));
            dt.Columns.Add("MaNhaCungCap", typeof(string));
            dt.Columns.Add("TenNhaSanXuat", typeof(string));
            dt.Columns.Add("TenNhaCungCap", typeof(string));

            if (source == null)
                return dt;

            foreach (DataRow s in source.Rows)
            {
                DataRow r = dt.NewRow();

                decimal soLuong = GetDecimalValue(s, "SoLuongTon");
                decimal thue = GetDecimalValue(s, "ThueSuat");
                decimal donGia = GetDecimalValue(s, "DonGiaSauThue");
                if (donGia <= 0m)
                    donGia = GetDecimalValue(s, "DonGiaTruocThue");

                decimal thanhTien = soLuong * donGia;
                decimal thanhToan = thanhTien + (thanhTien * thue / 100m);

                r["RowState"] = "N";
                r["MaHangHoa"] = GetStringValue(s, "MaHangHoa");
                r["TenHangHoa"] = GetStringValue(s, "TenHangHoa");
                r["SoLuong"] = soLuong;
                r["NgayHetHan"] = GetDateValue(s, "NgayHetHan").HasValue
                    ? (object)GetDateValue(s, "NgayHetHan").Value
                    : DBNull.Value;
                r["LoHang"] = GetStringValue(s, "LoHang");
                r["Thue"] = thue;
                r["DonGia"] = donGia;
                r["TenDonViTinh"] = GetStringValue(s, "TenDonViTinh");
                r["ThanhTien"] = thanhTien;
                r["ThanhToan"] = thanhToan;
                r["MaNhaCungCap"] = GetStringValue(s, "MaNhaCungCap");
                r["TenNhaSanXuat"] = GetStringValue(s, "TenNhaSanXuat");
                r["TenNhaCungCap"] = GetStringValue(s, "TenNhaCungCap");

                dt.Rows.Add(r);
            }

            return dt;
        }

        private void ApplyPanelNumberFormats()
        {
            txtSlgTon.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtSlgTon.Properties.DisplayFormat.FormatString = "#,##0.####";
            txtSlgTon.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtSlgTon.Properties.EditFormat.FormatString = "#,##0.####";

            txtThanhTien.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtThanhTien.Properties.DisplayFormat.FormatString = "#,##0.##";
            txtThanhTien.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtThanhTien.Properties.EditFormat.FormatString = "#,##0.##";

            txtTienThue.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThue.Properties.DisplayFormat.FormatString = "#,##0.##";
            txtTienThue.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThue.Properties.EditFormat.FormatString = "#,##0.##";

            txtTienThanhToan.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThanhToan.Properties.DisplayFormat.FormatString = "#,##0.##";
            txtTienThanhToan.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtTienThanhToan.Properties.EditFormat.FormatString = "#,##0.##";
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
      
        private void gridTonKho_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow row = viewTonKho.GetFocusedDataRow();
                if (row == null)
                    return;

                txtTenHangHoa.Text = GetStringValue(row, "TenHangHoa");
                txtLot.Text = GetStringValue(row, "LoHang");

                DateTime? hanDung = GetDateValue(row, "NgayHetHan");
                txtHanDung.Text = hanDung.HasValue ? hanDung.Value.ToString("dd-MM-yyyy") : string.Empty;

                txtSlgTon.EditValue = GetDecimalValue(row, "SoLuong");
                txtThanhTien.EditValue = GetDecimalValue(row, "ThanhTien");

                decimal thue = GetDecimalValue(row, "Thue");
                decimal thanhTien = GetDecimalValue(row, "ThanhTien");
                decimal tienThue = thanhTien * thue / 100m;
                txtTienThue.EditValue = tienThue;

                decimal thanhToan = GetDecimalValue(row, "ThanhToan");
                if (thanhToan <= 0m)
                    thanhToan = thanhTien + tienThue;
                txtTienThanhToan.EditValue = thanhToan;

                string maNcc = GetStringValue(row, "MaNhaCungCap");
                if (!string.IsNullOrWhiteSpace(maNcc))
                    comNCC.EditValue = maNcc;
                else
                    comNCC.EditValue = null;

                ApplyPanelNumberFormats();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải thông tin tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmHC_XemTonKho_Load(object sender, EventArgs e)
        {
            InitializeFormControls();
        }
    }
}