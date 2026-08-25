using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frm_HC_XuatKho : DevExpress.XtraEditors.XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        private readonly BUS.HC_TonKho_BUS tonKhoBUS = new BUS.HC_TonKho_BUS();
        private readonly BUS.HC_DMNhaCungCap_BUS nccBUS = new BUS.HC_DMNhaCungCap_BUS();

        public frm_HC_XuatKho()
        {
            InitializeComponent();
        }

        private void getConnectStringPK()
        {
            _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
        }

        private void CnPKham()
        {
            try
            {
                if (conpk != null && conpk.State == ConnectionState.Open)
                    return;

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

        private void LoadDanhMucNhaCungCap()
        {
            try
            {
                CnPKham();

                DataTable dt = nccBUS.HC_GetDanhMucNCC_BUS(conpk);
                comNCC.Properties.DataSource = dt;
                comNCC.Properties.DisplayMember = "TenNhaCungCap";
                comNCC.Properties.ValueMember = "MaNhaCungCap";
                comNCC.Properties.NullText = "Chọn NCC";
                comNCC.Properties.PopupFormMinSize = new Size(500, 300);
                comNCC.Properties.TextEditStyle = TextEditStyles.Standard;
                comNCC.Properties.ImmediatePopup = true;

                comNCC.Properties.View.OptionsView.ShowColumnHeaders = true;
                comNCC.Properties.View.OptionsView.ShowIndicator = false;
                comNCC.Properties.View.OptionsView.ColumnAutoWidth = false;
                comNCC.Properties.View.OptionsView.ShowAutoFilterRow = true;

                comNCC.Properties.PopulateViewColumns();

                if (comNCC.Properties.View.Columns["MaNhaCungCap"] != null)
                {
                    comNCC.Properties.View.Columns["MaNhaCungCap"].Caption = "Mã NCC";
                    comNCC.Properties.View.Columns["MaNhaCungCap"].VisibleIndex = 0;
                    comNCC.Properties.View.Columns["MaNhaCungCap"].Width = 120;
                }

                if (comNCC.Properties.View.Columns["TenNhaCungCap"] != null)
                {
                    comNCC.Properties.View.Columns["TenNhaCungCap"].Caption = "Tên nhà cung cấp";
                    comNCC.Properties.View.Columns["TenNhaCungCap"].VisibleIndex = 1;
                    comNCC.Properties.View.Columns["TenNhaCungCap"].Width = 320;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi tải danh mục nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHangHoaTonKhoToCombo()
        {
            try
            {
                DataTable dt = tonKhoBUS.GetTonKhoChiTietChoXuatKho(
                    maKho: null,
                    tuKhoa: null);

                comHangHoa.Properties.DataSource = dt;
                comHangHoa.Properties.DisplayMember = "TenHangHoa";
                comHangHoa.Properties.ValueMember = "MaHangHoa";
                comHangHoa.Properties.NullText = "Hàng hoá";
                comHangHoa.Properties.PopupFormMinSize = new Size(900, 320);
                comHangHoa.Properties.TextEditStyle = TextEditStyles.Standard;
                comHangHoa.Properties.ImmediatePopup = true;
                comHangHoa.Properties.PopulateViewColumns();

                var view = comHangHoa.Properties.View;
                view.OptionsView.ShowColumnHeaders = true;
                view.OptionsView.ShowIndicator = false;
                view.OptionsView.ColumnAutoWidth = false;
                view.OptionsView.ShowAutoFilterRow = true;

                if (view.Columns["MaHangHoa"] != null)
                    view.Columns["MaHangHoa"].Visible = false;

                if (view.Columns["TenHangHoa"] != null)
                {
                    view.Columns["TenHangHoa"].Caption = "Tên hàng";
                    view.Columns["TenHangHoa"].VisibleIndex = 0;
                    view.Columns["TenHangHoa"].Width = 360;
                }

                if (view.Columns["LoHang"] != null)
                {
                    view.Columns["LoHang"].Caption = "Lot";
                    view.Columns["LoHang"].VisibleIndex = 1;
                    view.Columns["LoHang"].Width = 150;
                }

                if (view.Columns["NgayHetHan"] != null)
                {
                    view.Columns["NgayHetHan"].Caption = "Date";
                    view.Columns["NgayHetHan"].VisibleIndex = 2;
                    view.Columns["NgayHetHan"].Width = 110;
                    view.Columns["NgayHetHan"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                    view.Columns["NgayHetHan"].DisplayFormat.FormatString = "dd/MM/yyyy";
                }

                if (view.Columns["SoLuongTon"] != null)
                {
                    view.Columns["SoLuongTon"].Caption = "SLG tồn";
                    view.Columns["SoLuongTon"].VisibleIndex = 3;
                    view.Columns["SoLuongTon"].Width = 100;
                    view.Columns["SoLuongTon"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    view.Columns["SoLuongTon"].DisplayFormat.FormatString = "#,##0.##";
                }

                if (view.Columns["TenNhaSanXuat"] != null)
                {
                    view.Columns["TenNhaSanXuat"].Caption = "Hãng sản xuất";
                    view.Columns["TenNhaSanXuat"].VisibleIndex = 4;
                    view.Columns["TenNhaSanXuat"].Width = 220;
                }

                if (view.Columns["ThueSuat"] != null)
                {
                    view.Columns["ThueSuat"].Caption = "Thuế suất (%)";
                    view.Columns["ThueSuat"].VisibleIndex = 5;
                    view.Columns["ThueSuat"].Width = 110;
                    view.Columns["ThueSuat"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    view.Columns["ThueSuat"].DisplayFormat.FormatString = "#,##0.##";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải danh sách hàng hóa tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataRow GetSelectedHangHoaRow()
        {
            var view = comHangHoa.Properties.View;
            DataRow row = view?.GetFocusedDataRow();

            if (row == null && comHangHoa.EditValue != null)
            {
                var dataRowView = comHangHoa.Properties.GetRowByKeyValue(comHangHoa.EditValue) as DataRowView;
                row = dataRowView?.Row;
            }

            return row;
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

        private bool ValidateSoLuongXuatInput(out decimal soLuongXuat)
        {
            soLuongXuat = 0m;

            DataRow row = GetSelectedHangHoaRow();
            if (row == null)
            {
                XtraMessageBox.Show("Vui lòng chọn vật tư/hàng hoá trước khi nhập số lượng xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(Convert.ToString(txtSlg.EditValue), out soLuongXuat))
                decimal.TryParse(txtSlg.Text, out soLuongXuat);

            if (soLuongXuat <= 0)
            {
                XtraMessageBox.Show("Số lượng xuất phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string maHangHoa = GetStringValue(row, "MaHangHoa");
            string loHang = GetStringValue(row, "LoHang");
            DateTime? ngayHetHan = GetDateValue(row, "NgayHetHan");
            string maKho = GetStringValue(row, "MaKho");

            decimal tongSoLuongTon;
            string thongBao;
            bool hopLe = tonKhoBUS.ValidateSoLuongXuat(maHangHoa, loHang, ngayHetHan, maKho, soLuongXuat, out tongSoLuongTon, out thongBao);

            if (!hopLe)
            {
                XtraMessageBox.Show(thongBao, "Kiểm tra tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void txtSlg_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            decimal soLuongXuat;
            if (!ValidateSoLuongXuatInput(out soLuongXuat))
            {
                e.Cancel = true;
            }
        }

        private DataRow FindHangHoaRowInComboData(DataRow chiTietRow)
        {
            DataTable dtCombo = comHangHoa.Properties.DataSource as DataTable;
            if (dtCombo == null || chiTietRow == null)
                return null;

            string maHangHoa = GetStringValue(chiTietRow, "MaHangHoa");
            string loHang = GetStringValue(chiTietRow, "LoHang");
            string maKho = GetStringValue(chiTietRow, "MaKho");
            DateTime? ngayHetHan = GetDateValue(chiTietRow, "NgayHetHan");

            DataRow byMaHang = null;

            foreach (DataRow row in dtCombo.Rows)
            {
                if (!string.Equals(GetStringValue(row, "MaHangHoa"), maHangHoa, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (byMaHang == null)
                    byMaHang = row;

                bool sameLo = string.Equals(GetStringValue(row, "LoHang"), loHang, StringComparison.OrdinalIgnoreCase);
                bool sameKho = string.IsNullOrWhiteSpace(maKho)
                    || string.Equals(GetStringValue(row, "MaKho"), maKho, StringComparison.OrdinalIgnoreCase);

                DateTime? ngayCombo = GetDateValue(row, "NgayHetHan");
                bool sameDate = (!ngayHetHan.HasValue && !ngayCombo.HasValue)
                                || (ngayHetHan.HasValue && ngayCombo.HasValue && ngayHetHan.Value.Date == ngayCombo.Value.Date);

                if (sameLo && sameKho && sameDate)
                    return row;
            }

            return byMaHang;
        }

        private void LoadThongTinHangHoaFromRow(DataRow row)
        {
            if (row == null)
                return;

            txtPhanLoai.Text = GetStringValue(row, "TenPhanLoai");
            txtDVT1.Text = GetStringValue(row, "TenDonViTinh");
            txtDVT2.Text = GetStringValue(row, "TenDonViTinhNhoNhat");
            txtHangSX.Text = GetStringValue(row, "TenNhaSanXuat");

            string maNcc = GetStringValue(row, "MaNhaCungCap");
            if (!string.IsNullOrWhiteSpace(maNcc))
                comNCC.EditValue = maNcc;

            decimal donGia = GetDecimalValue(row, "DonGiaSauThue");
            if (donGia <= 0)
                donGia = GetDecimalValue(row, "DonGiaTruocThue");
            if (donGia <= 0)
                donGia = GetDecimalValue(row, "DonGia");

            if (donGia > 0)
                txtDonGia.EditValue = donGia;

            decimal soLuong = GetDecimalValue(row, "SoLuong");
            if (soLuong > 0)
                txtSlg.EditValue = soLuong;

            txtDonGia.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtDonGia.Properties.DisplayFormat.FormatString = "#,##0.##";
            txtDonGia.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtDonGia.Properties.EditFormat.FormatString = "#,##0.##";
        }

        private void LoadThongTinHangHoaDaChon()
        {
            DataRow row = GetSelectedHangHoaRow();
            if (row == null)
                return;

            LoadThongTinHangHoaFromRow(row);
        }

        private void comHangHoa_EditValueChanged(object sender, EventArgs e)
        {
            LoadThongTinHangHoaDaChon();
        }

        private string BuildDienGiaiInput()
        {
            string dienGiai = txtMoTa.Text;            
            return dienGiai;
        }

        private string GetCurrentMaPhieuXuatKho()
        {
            string maPhieu = txtMahieu.Text;
            if (!string.IsNullOrWhiteSpace(maPhieu))
                return maPhieu.Trim();

            DataRow row = viewDSPhieuXuat.GetFocusedDataRow();
            if (row == null)
                return string.Empty;

            maPhieu = GetStringValue(row, "MaPhieuXuatKho");
            if (string.IsNullOrWhiteSpace(maPhieu))
                maPhieu = GetStringValue(row, "MaPhieuNhapKho");

            return maPhieu;
        }

        private void ApplyButtonStateByTrangThai(string trangThaiText)
        {
            btnLamMoi.Enabled = true;
            btnThoat.Enabled = true;

            //btnLuu.Enabled = true;
            btnXoaPhieu.Enabled = false;
            btnCapNhat.Enabled = false;
            btnXuatKho.Enabled = false;

            string status = (trangThaiText ?? string.Empty).Trim();

            if (string.Equals(status, "Đã lưu", StringComparison.OrdinalIgnoreCase))
            {
                btnLuu.Enabled = false;
                btnXoaPhieu.Enabled = true;
                btnCapNhat.Enabled = true;
                btnXuatKho.Enabled = true;
                
            }

            else if (string.Equals(status, "Đã xuất kho", StringComparison.OrdinalIgnoreCase))
            {
                btnLuu.Enabled = false;
                btnCapNhat.Enabled = false;
                btnXuatKho.Enabled = false;
            }
            else
            {
                btnLuu.Enabled = true;
                btnXoaPhieu.Enabled = false;
                btnCapNhat.Enabled = false;
                btnXuatKho.Enabled = false;
            }    
        }

        private void ResetThongTinPhieuForm()
        {
            txtMahieu.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtGhiChuHH.Text = string.Empty;
            txtTrangThai.Text = string.Empty;

            txtPhanLoai.Text = string.Empty;
            txtDVT1.Text = string.Empty;
            txtDVT2.Text = string.Empty;
            txtHangSX.Text = string.Empty;
            txtSlg.EditValue = null;
            txtDonGia.EditValue = null;
            comHangHoa.EditValue = null;
            comNCC.EditValue = null;

            gridNDPhieuXuat.DataSource = null;
            viewNDPhieuXuat.RefreshData();

            ApplyButtonStateByTrangThai(string.Empty);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = gridNDPhieuXuat.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Chưa có dữ liệu chi tiết để lưu phiếu xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string dienGiai = BuildDienGiaiInput();
                string nguoiLapPhieu = Environment.UserName;
                string maPhieu = tonKhoBUS.SavePhieuXuatKho(dt, dienGiai, nguoiLapPhieu, null);

                txtMahieu.Text = maPhieu;
                XtraMessageBox.Show($"Lưu phiếu xuất thành công: {maPhieu}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTrangThai.Text = "Đã lưu";
                ApplyButtonStateByTrangThai(txtTrangThai.Text);
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi lưu phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DateTime? GetDateEditValue(DateEdit dateEdit)
        {
            if (dateEdit == null || dateEdit.EditValue == null || dateEdit.EditValue == DBNull.Value)
                return null;

            DateTime d;
            return DateTime.TryParse(Convert.ToString(dateEdit.EditValue), out d) ? (DateTime?)d.Date : null;
        }

        private DataTable BuildGridPhieuXuatData(DataTable source)
        {
            DataTable dt = source == null ? new DataTable() : source.Copy();

            if (!dt.Columns.Contains("MaPhieuNhapKho"))
                dt.Columns.Add("MaPhieuNhapKho", typeof(string));

            if (!dt.Columns.Contains("MoTa"))
                dt.Columns.Add("MoTa", typeof(string));

            if (!dt.Columns.Contains("GhiChu"))
                dt.Columns.Add("GhiChu", typeof(string));

            if (!dt.Columns.Contains("TrangThaiText"))
                dt.Columns.Add("TrangThaiText", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                if (string.IsNullOrWhiteSpace(Convert.ToString(row["MaPhieuNhapKho"])) && dt.Columns.Contains("MaPhieuXuatKho"))
                    row["MaPhieuNhapKho"] = Convert.ToString(row["MaPhieuXuatKho"]);

                if (string.IsNullOrWhiteSpace(Convert.ToString(row["MoTa"])) && dt.Columns.Contains("DienGiai"))
                    row["MoTa"] = Convert.ToString(row["DienGiai"]);

                if (string.IsNullOrWhiteSpace(Convert.ToString(row["TrangThaiText"])))
                {
                    int trangThai = 0;
                    if (dt.Columns.Contains("TrangThai") && row["TrangThai"] != DBNull.Value)
                        int.TryParse(Convert.ToString(row["TrangThai"]), out trangThai);

                    switch (trangThai)
                    {
                        case 0: row["TrangThaiText"] = "Khởi tạo"; break;
                        case 1: row["TrangThaiText"] = "Đã lưu"; break;
                        case 2: row["TrangThaiText"] = "Đã xuất kho"; break;
                        default: row["TrangThaiText"] = "Không xác định"; break;
                    }
                }
            }

            return dt;
        }

        private void LoadDanhSachPhieuXuat()
        {
            try
            {
                DateTime? tuNgay = GetDateEditValue(datTuNgay2);
                DateTime? denNgay = GetDateEditValue(datDenNgay2);

                if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value > denNgay.Value)
                {
                    XtraMessageBox.Show("Từ ngày không được lớn hơn đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable raw = tonKhoBUS.GetDanhSachPhieuXuat(tuNgay, denNgay, null);
                DataTable viewData = BuildGridPhieuXuatData(raw);

                gridDSPhieuXuat.DataSource = viewData;
                viewDSPhieuXuat.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải danh sách phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmHC_XuatKho_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            datTuNgay2.EditValue = new DateTime(now.Year, now.Month, 1);
            datDenNgay2.EditValue = now.Date;

            LoadDanhMucNhaCungCap();
            LoadHangHoaTonKhoToCombo();
            LoadDanhSachPhieuXuat();
            ApplyButtonStateByTrangThai(string.Empty);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ResetThongTinPhieuForm();

                if (viewDSPhieuXuat != null)
                    viewDSPhieuXuat.ClearSelection();

                DateTime now = DateTime.Now;
                datTuNgay2.EditValue = new DateTime(now.Year, now.Month, 1);
                datDenNgay2.EditValue = now.Date;

                LoadDanhMucNhaCungCap();
                LoadHangHoaTonKhoToCombo();
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi làm mới dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhieu = GetCurrentMaPhieuXuatKho();
                if (string.IsNullOrWhiteSpace(maPhieu))
                {
                    XtraMessageBox.Show("Vui lòng chọn phiếu xuất cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult rs = XtraMessageBox.Show(
                    $"Bạn có chắc muốn xóa phiếu xuất '{maPhieu}' không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs != DialogResult.Yes)
                    return;

                tonKhoBUS.DeletePhieuXuatKho(maPhieu);
                XtraMessageBox.Show("Xóa phiếu xuất thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetThongTinPhieuForm();
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi xóa phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhieu = GetCurrentMaPhieuXuatKho();
                if (string.IsNullOrWhiteSpace(maPhieu))
                {
                    XtraMessageBox.Show("Vui lòng chọn phiếu xuất cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = gridNDPhieuXuat.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Phiếu xuất chưa có chi tiết để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string dienGiai = BuildDienGiaiInput();
                string nguoiXuat = Environment.UserName;
                tonKhoBUS.UpdatePhieuXuatKho(maPhieu, dt, dienGiai, nguoiXuat);

                XtraMessageBox.Show("Cập nhật phiếu xuất thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTrangThai.Text = "Đã lưu";
                ApplyButtonStateByTrangThai(txtTrangThai.Text);
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi cập nhật phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInPhieuDatHang_Click(object sender, EventArgs e)
        {

        }

        private void gridDSPhieuXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow row = viewDSPhieuXuat.GetFocusedDataRow();
                if (row == null)
                    return;

                string maPhieuXuatKho = GetStringValue(row, "MaPhieuXuatKho");
                if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                    maPhieuXuatKho = GetStringValue(row, "MaPhieuNhapKho");

                if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                    return;

                LoadThongTinPhieuXuatTuDong(row);

                DataTable dtChiTiet = tonKhoBUS.GetChiTietPhieuXuat(maPhieuXuatKho);
                string maKho = GetStringValue(row, "MaKho");
                DataTable dtBind = BuildGridChiTietPhieuXuatData(dtChiTiet, maKho);

                ApplyButtonStateByTrangThai(txtTrangThai.Text);
                gridNDPhieuXuat.DataSource = dtBind;
                viewNDPhieuXuat.RefreshData();
                viewNDPhieuXuat.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải thông tin phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetTrangThaiPhieuXuatText(object trangThaiObj)
        {
            int trangThai = 0;
            if (trangThaiObj != null && trangThaiObj != DBNull.Value)
                int.TryParse(Convert.ToString(trangThaiObj), out trangThai);

            switch (trangThai)
            {
                case 0: return "Khởi tạo";
                case 1: return "Đã lưu";
                case 2: return "Đã xuất kho";
                default: return "Không xác định";
            }
        }

        private DataTable BuildGridChiTietPhieuXuatData(DataTable source, string maKho)
        {
            DataTable dt = source == null ? new DataTable() : source.Copy();

            if (!dt.Columns.Contains("RowState")) dt.Columns.Add("RowState", typeof(string));
            if (!dt.Columns.Contains("MaKho")) dt.Columns.Add("MaKho", typeof(string));
            if (!dt.Columns.Contains("SoLuong")) dt.Columns.Add("SoLuong", typeof(decimal));
            if (!dt.Columns.Contains("Thue")) dt.Columns.Add("Thue", typeof(decimal));
            if (!dt.Columns.Contains("TenNhaSanXuat")) dt.Columns.Add("TenNhaSanXuat", typeof(string));
            if (!dt.Columns.Contains("TenDonViTinh")) dt.Columns.Add("TenDonViTinh", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                row["RowState"] = "N";
                row["MaKho"] = maKho;

                if (row["SoLuong"] == DBNull.Value && dt.Columns.Contains("SoLuongXuat") && row["SoLuongXuat"] != DBNull.Value)
                    row["SoLuong"] = Convert.ToDecimal(row["SoLuongXuat"]);

                DataRow rowFromCombo = FindHangHoaRowInComboData(row);
                if (rowFromCombo != null)
                {
                    if ((row["Thue"] == DBNull.Value || Convert.ToDecimal(row["Thue"]) <= 0m) && rowFromCombo.Table.Columns.Contains("ThueSuat"))
                        row["Thue"] = GetDecimalValue(rowFromCombo, "ThueSuat");

                    if ((row["DonGia"] == DBNull.Value || Convert.ToDecimal(row["DonGia"]) <= 0m))
                    {
                        decimal donGia = GetDecimalValue(rowFromCombo, "DonGiaSauThue");
                        if (donGia <= 0m)
                            donGia = GetDecimalValue(rowFromCombo, "DonGiaTruocThue");
                        if (donGia > 0m)
                            row["DonGia"] = donGia;
                    }

                    if (string.IsNullOrWhiteSpace(Convert.ToString(row["TenNhaSanXuat"])) && rowFromCombo.Table.Columns.Contains("TenNhaSanXuat"))
                        row["TenNhaSanXuat"] = GetStringValue(rowFromCombo, "TenNhaSanXuat");

                    if (string.IsNullOrWhiteSpace(Convert.ToString(row["TenDonViTinh"])) && rowFromCombo.Table.Columns.Contains("TenDonViTinh"))
                        row["TenDonViTinh"] = GetStringValue(rowFromCombo, "TenDonViTinh");
                }

                if (row["Thue"] == DBNull.Value)
                    row["Thue"] = 0m;
            }

            return dt;
        }

        private void LoadThongTinPhieuXuatTuDong(DataRow row)
        {
            if (row == null)
                return;

            string maPhieuXuatKho = GetStringValue(row, "MaPhieuXuatKho");
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                maPhieuXuatKho = GetStringValue(row, "MaPhieuNhapKho");

            txtMahieu.Text = maPhieuXuatKho;
            txtMoTa.Text = GetStringValue(row, "DienGiai");
            if (string.IsNullOrWhiteSpace(txtMoTa.Text))
                txtMoTa.Text = GetStringValue(row, "MoTa");

            txtGhiChuHH.Text = GetStringValue(row, "GhiChu");
            txtTrangThai.Text = GetTrangThaiPhieuXuatText(row.Table.Columns.Contains("TrangThai") ? row["TrangThai"] : null);
        }

        private DataTable GetOrCreateChiTietXuatDataTable()
        {
            DataTable dt = gridNDPhieuXuat.DataSource as DataTable;
            if (dt != null)
                return dt;

            dt = new DataTable();
            dt.Columns.Add("RowState", typeof(string));
            dt.Columns.Add("MaKho", typeof(string));
            dt.Columns.Add("MaPhieuNhapKho", typeof(string));
            dt.Columns.Add("MaHangHoa", typeof(string));
            dt.Columns.Add("TenHangHoa", typeof(string));
            dt.Columns.Add("SoLuong", typeof(decimal));
            dt.Columns.Add("NgayHetHan", typeof(DateTime));
            dt.Columns.Add("LoHang", typeof(string));
            dt.Columns.Add("Thue", typeof(decimal));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("TenDonViTinh", typeof(string));
            dt.Columns.Add("ThanhTien", typeof(decimal));
            dt.Columns.Add("TenNhaSanXuat", typeof(string));

            gridNDPhieuXuat.DataSource = dt;
            return dt;
        }

        private static DateTime? NormalizeDate(DateTime? value)
        {
            return value.HasValue ? value.Value.Date : (DateTime?)null;
        }

        private DataRow FindExistedChiTietRow(DataTable dt, string maHangHoa, string loHang, DateTime? ngayHetHan)
        {
            DateTime? ngayHetHanDate = NormalizeDate(ngayHetHan);

            foreach (DataRow r in dt.Rows)
            {
                string ma = Convert.ToString(r["MaHangHoa"]);
                string lo = Convert.ToString(r["LoHang"]);
                DateTime? ngay = r["NgayHetHan"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(r["NgayHetHan"]).Date;

                bool sameDate = (!ngayHetHanDate.HasValue && !ngay.HasValue)
                                || (ngayHetHanDate.HasValue && ngay.HasValue && ngayHetHanDate.Value == ngay.Value);

                if (string.Equals(ma, maHangHoa, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(lo ?? string.Empty, loHang ?? string.Empty, StringComparison.OrdinalIgnoreCase)
                    && sameDate)
                {
                    return r;
                }
            }

            return null;
        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhieu = GetCurrentMaPhieuXuatKho();
                if (string.IsNullOrWhiteSpace(maPhieu))
                {
                    XtraMessageBox.Show("Vui lòng chọn phiếu xuất cần thực hiện xuất kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.Equals(txtTrangThai.Text, "Đã xuất kho", StringComparison.OrdinalIgnoreCase))
                {
                    XtraMessageBox.Show("Phiếu này đã xuất kho, không thể thực hiện lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = gridNDPhieuXuat.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    XtraMessageBox.Show("Phiếu xuất chưa có chi tiết để xuất kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult rs = XtraMessageBox.Show(
                    $"Xác nhận xuất kho cho phiếu '{maPhieu}'?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rs != DialogResult.Yes)
                    return;

                string maKho = string.Empty;

                foreach (DataRow row in dt.Rows)
                {
                    string maKhoRow = GetStringValue(row, "MaKho");
                    if (string.IsNullOrWhiteSpace(maKhoRow))
                        throw new Exception("Thiếu mã kho trong chi tiết phiếu xuất.");

                    if (string.IsNullOrWhiteSpace(maKho))
                        maKho = maKhoRow;
                    else if (!string.Equals(maKho, maKhoRow, StringComparison.OrdinalIgnoreCase))
                        throw new Exception("Một phiếu xuất chỉ hỗ trợ một mã kho.");

                    string maHangHoa = GetStringValue(row, "MaHangHoa");
                    if (string.IsNullOrWhiteSpace(maHangHoa))
                        throw new Exception("Thiếu mã hàng hóa trong chi tiết phiếu xuất.");

                    decimal soLuongXuat = GetDecimalValue(row, "SoLuong");
                    if (soLuongXuat <= 0)
                        soLuongXuat = GetDecimalValue(row, "SoLuongXuat");
                    if (soLuongXuat <= 0)
                        throw new Exception($"Số lượng xuất không hợp lệ cho hàng hóa {maHangHoa}.");

                    string loHang = GetStringValue(row, "LoHang");
                    if (!string.IsNullOrWhiteSpace(loHang))
                        tonKhoBUS.XuatKhoTheoLo(maKho, maHangHoa, loHang, soLuongXuat);
                    else
                        tonKhoBUS.XuatKhoFEFO(maKho, maHangHoa, soLuongXuat);
                }

                tonKhoBUS.CapNhatTrangThaiPhieuXuatKho(maPhieu, 2, Environment.UserName);

                txtTrangThai.Text = "Đã xuất kho";
                ApplyButtonStateByTrangThai(txtTrangThai.Text);
                XtraMessageBox.Show("Xuất kho thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadHangHoaTonKhoToCombo();
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi xuất kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnThemHangHoa_Click(object sender, EventArgs e)
        {
            decimal soLuongXuat;
            if (!ValidateSoLuongXuatInput(out soLuongXuat))
                return;

            DataRow selected = GetSelectedHangHoaRow();
            if (selected == null)
            {
                XtraMessageBox.Show("Chưa chọn hàng hoá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKho = GetStringValue(selected, "MaKho");
            string maPhieuNhapKho = GetStringValue(selected, "MaPhieuNhapKho");
            string maHangHoa = GetStringValue(selected, "MaHangHoa");
            string tenHangHoa = GetStringValue(selected, "TenHangHoa");
            string loHang = GetStringValue(selected, "LoHang");
            DateTime? ngayHetHan = GetDateValue(selected, "NgayHetHan");
            string tenDonViTinh = GetStringValue(selected, "TenDonViTinh");
            string tenNhaSanXuat = GetStringValue(selected, "TenNhaSanXuat");
            decimal donGia = GetDecimalValue(selected, "DonGiaSauThue");
            if (donGia <= 0)
                donGia = GetDecimalValue(selected, "DonGiaTruocThue");
            decimal thueSuat = GetDecimalValue(selected, "ThueSuat");

            DataTable dt = GetOrCreateChiTietXuatDataTable();
            DataRow existed = FindExistedChiTietRow(dt, maHangHoa, loHang, ngayHetHan);

            if (existed != null)
            {
                decimal slgCu = existed["SoLuong"] == DBNull.Value ? 0m : Convert.ToDecimal(existed["SoLuong"]);
                decimal slgMoi = slgCu + soLuongXuat;

                existed["SoLuong"] = slgMoi;
                existed["Thue"] = thueSuat;
                existed["DonGia"] = donGia;
                existed["ThanhTien"] = slgMoi * donGia;
                if (string.IsNullOrWhiteSpace(Convert.ToString(existed["RowState"])))
                    existed["RowState"] = "U";
            }
            else
            {
                DataRow row = dt.NewRow();
                row["RowState"] = "I";
                row["MaKho"] = maKho;
                row["MaPhieuNhapKho"] = maPhieuNhapKho;
                row["MaHangHoa"] = maHangHoa;
                row["TenHangHoa"] = tenHangHoa;
                row["SoLuong"] = soLuongXuat;
                row["NgayHetHan"] = ngayHetHan.HasValue ? (object)ngayHetHan.Value.Date : DBNull.Value;
                row["LoHang"] = loHang;
                row["Thue"] = thueSuat;
                row["DonGia"] = donGia;
                row["TenDonViTinh"] = tenDonViTinh;
                row["ThanhTien"] = soLuongXuat * donGia;
                row["TenNhaSanXuat"] = tenNhaSanXuat;
                dt.Rows.Add(row);
            }

            viewNDPhieuXuat.RefreshData();
        }
              
        private void btnTimPhieu_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhieuXuat();
        }

        private static string GetStringPrefer(DataRow primary, DataRow fallback, string colName)
        {
            string value = GetStringValue(primary, colName);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
            return GetStringValue(fallback, colName);
        }

        private static decimal GetDecimalPrefer(DataRow primary, DataRow fallback, string colName)
        {
            decimal value = GetDecimalValue(primary, colName);
            if (value > 0m)
                return value;
            return GetDecimalValue(fallback, colName);
        }

        private void gridNDPhieuXuat_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow chiTietRow = viewNDPhieuXuat.GetFocusedDataRow();
                if (chiTietRow == null)
                    return;

                DataRow rowFromCombo = FindHangHoaRowInComboData(chiTietRow);

                string maHangHoa = GetStringPrefer(rowFromCombo, chiTietRow, "MaHangHoa");
                if (!string.IsNullOrWhiteSpace(maHangHoa))
                    comHangHoa.EditValue = maHangHoa;

                txtPhanLoai.Text = GetStringPrefer(rowFromCombo, chiTietRow, "TenPhanLoai");
                txtDVT1.Text = GetStringPrefer(rowFromCombo, chiTietRow, "TenDonViTinh");
                txtDVT2.Text = GetStringPrefer(rowFromCombo, chiTietRow, "TenDonViTinhNhoNhat");
                txtHangSX.Text = GetStringPrefer(rowFromCombo, chiTietRow, "TenNhaSanXuat");

                string maNcc = GetStringPrefer(rowFromCombo, chiTietRow, "MaNhaCungCap");
                comNCC.EditValue = string.IsNullOrWhiteSpace(maNcc) ? null : (object)maNcc;

                decimal donGia = GetDecimalPrefer(rowFromCombo, chiTietRow, "DonGiaSauThue");
                if (donGia <= 0m)
                    donGia = GetDecimalPrefer(rowFromCombo, chiTietRow, "DonGiaTruocThue");
                if (donGia <= 0m)
                    donGia = GetDecimalPrefer(rowFromCombo, chiTietRow, "DonGia");
                txtDonGia.EditValue = donGia;

                decimal soLuongXuat = GetDecimalValue(chiTietRow, "SoLuong");
                if (soLuongXuat <= 0m)
                    soLuongXuat = GetDecimalValue(chiTietRow, "SoLuongXuat");
                txtSlg.EditValue = soLuongXuat;

                txtGhiChuHH.Text = GetStringValue(chiTietRow, "GhiChuHH");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi tải thông tin hàng hóa từ dòng chi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}