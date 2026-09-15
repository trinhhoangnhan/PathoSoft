using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmTimKiemKQTiepNhan : XtraForm
    {
        private string _strConnectPK;
        private SqlConnection _conpk;

        public frmTimKiemKQTiepNhan()
        {
            InitializeComponent();
        }

        private void frmTimKiemKQTiepNhan_Load(object sender, EventArgs e)
        {
            try
            {
                SetDefaultDateRange();
                OpenConnection();
                LoadDoiTac();
                LoadDonViGuiMau(null);
                gridKetQua.DataSource = CreateEmptyResultTable();
                UpdateDetail();
            }
            catch (Exception ex)
            {
                ShowError("Khởi tạo màn hình tìm kiếm", ex);
            }
        }

        private void OpenConnection()
        {
            if (string.IsNullOrWhiteSpace(_strConnectPK))
                _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();

            if (_conpk == null || _conpk.State == ConnectionState.Closed)
                _conpk = Uit.it_Conn.getConnect(_strConnectPK);
        }

        private void LoadDoiTac()
        {
            OpenConnection();
            DataTable dt = GetThongTinSearchBUS.GetDSDoiTac(_conpk);

            if (!dt.Columns.Contains("TenHienThi"))
                dt.Columns.Add("TenHienThi", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string fullName = Convert.ToString(row["FullName"]);
                string tenDoiTac = Convert.ToString(row["TenDoiTac"]);
                row["TenHienThi"] = string.IsNullOrWhiteSpace(fullName) ? tenDoiTac : fullName;
            }

            cboDoiTac.Properties.DataSource = dt;
            cboDoiTac.Properties.ValueMember = "IDDoiTac";
            cboDoiTac.Properties.DisplayMember = "TenHienThi";
            cboDoiTac.EditValue = null;
        }

        private void LoadDonViGuiMau(int? idDoiTac)
        {
            OpenConnection();
            DataTable dt;

            if (idDoiTac.HasValue)
                dt = DonVi_BUS.GetDonViByDoiTac(idDoiTac.Value, _conpk);
            else
                dt = GetThongTinSearchBUS.SearchDonViGuiMau(_conpk);

            cboDonViGuiMau.Properties.DataSource = dt;
            cboDonViGuiMau.Properties.ValueMember = "MaDonVi";
            cboDonViGuiMau.Properties.DisplayMember = "TenDonVi";
            cboDonViGuiMau.EditValue = null;
        }

        private void cboDoiTac_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (cboDoiTac.EditValue != null && int.TryParse(Convert.ToString(cboDoiTac.EditValue), out id))
                    LoadDonViGuiMau(id);
                else
                    LoadDonViGuiMau(null);
            }
            catch (Exception ex)
            {
                ShowError("Nạp danh sách đơn vị gửi mẫu", ex);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            ExecuteSearch();
        }

        private void ExecuteSearch()
        {
            try
            {
                TimKiemKQTiepNhanDTO filter = BuildFilter();
                if (!ValidateDateRange(filter))
                    return;

                if (!filter.HasAnyCondition())
                {
                    XtraMessageBox.Show(this,
                        "Vui lòng nhập ít nhất một điều kiện tìm kiếm.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    txtTuKhoa.Focus();
                    return;
                }

                OpenConnection();
                Cursor previousCursor = Cursor.Current;
                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    DataTable result = TimKiemKQTiepNhanBUS.TimKiem(filter, _conpk);
                    gridKetQua.DataSource = result;
                    lblSoLuong.Text = string.Format("Tìm thấy {0:#,##0} hồ sơ", result.Rows.Count);
                    viewKetQua.BestFitColumns();
                    LimitColumnWidths();
                    UpdateDetail();
                }
                finally
                {
                    Cursor.Current = previousCursor;
                }
            }
            catch (Exception ex)
            {
                ShowError("Tìm kiếm kết quả/tiếp nhận", ex);
            }
        }

        private TimKiemKQTiepNhanDTO BuildFilter()
        {
            TimKiemKQTiepNhanDTO dto = new TimKiemKQTiepNhanDTO();
            dto.TuKhoa = txtTuKhoa.Text;
            dto.KetQua = txtKetQua.Text;
            dto.TenBenhNhan = txtTenBenhNhan.Text;
            dto.ChanDoan = txtChanDoan.Text;
            dto.IDDViGuiMau = cboDonViGuiMau.EditValue == null
                ? null
                : Convert.ToString(cboDonViGuiMau.EditValue);

            int idDoiTac;
            if (cboDoiTac.EditValue != null && int.TryParse(Convert.ToString(cboDoiTac.EditValue), out idDoiTac))
                dto.IDDoiTac = idDoiTac;

            if (datTuNgay.EditValue != null)
                dto.TuNgay = Convert.ToDateTime(datTuNgay.EditValue).Date;

            if (datDenNgay.EditValue != null)
                dto.DenNgay = Convert.ToDateTime(datDenNgay.EditValue).Date;

            return dto;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.EditValue = null;
            txtKetQua.EditValue = null;
            txtTenBenhNhan.EditValue = null;
            txtChanDoan.EditValue = null;
            cboDoiTac.EditValue = null;
            cboDonViGuiMau.EditValue = null;
            SetDefaultDateRange();
            gridKetQua.DataSource = CreateEmptyResultTable();
            lblSoLuong.Text = "Chưa thực hiện tìm kiếm";
            UpdateDetail();
            txtTuKhoa.Focus();
        }


        private void SetDefaultDateRange()
        {
            // Mặc định tra cứu 30 ngày gần nhất, bao gồm ngày hiện tại.
            datTuNgay.EditValue = DateTime.Today.AddDays(-30);
            datDenNgay.EditValue = DateTime.Today;
        }

        private bool ValidateDateRange(TimKiemKQTiepNhanDTO filter)
        {
            if (filter == null)
                return false;

            if (filter.TuNgay.HasValue && filter.DenNgay.HasValue
                && filter.TuNgay.Value.Date > filter.DenNgay.Value.Date)
            {
                XtraMessageBox.Show(this,
                    "Từ ngày không được lớn hơn Đến ngày.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                datTuNgay.Focus();
                return false;
            }

            return true;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (viewKetQua.RowCount <= 0)
            {
                XtraMessageBox.Show(this, "Không có dữ liệu để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                dialog.FileName = "TimKiem_KetQua_TiepNhan.xlsx";
                dialog.Title = "Xuất kết quả tìm kiếm";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    gridKetQua.ExportToXlsx(dialog.FileName);
                    XtraMessageBox.Show(this,
                        "Đã xuất file:\n" + dialog.FileName,
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ShowError("Xuất Excel", ex);
                }
            }
        }

        private void txtDieuKien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteSearch();
            }
        }

        private void viewKetQua_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            UpdateDetail();
        }

        private void UpdateDetail()
        {
            if (viewKetQua == null || viewKetQua.FocusedRowHandle < 0)
            {
                memChiTietKetQua.EditValue = null;
                return;
            }

            object value = viewKetQua.GetFocusedRowCellValue("KetQuaTongHop");
            memChiTietKetQua.Text = value == null || value == DBNull.Value
                ? string.Empty
                : Convert.ToString(value);
        }

        private void gridKetQua_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GridView view = gridKetQua.MainView as GridView;
                if (view == null || view.FocusedRowHandle < 0)
                    return;

                string soTieuBan = Convert.ToString(view.GetFocusedRowCellValue("SoTieuBan"));
                if (string.IsNullOrWhiteSpace(soTieuBan))
                    return;

                int idLoai;
                int.TryParse(Convert.ToString(view.GetFocusedRowCellValue("IDLoai")), out idLoai);

                Form form;
                if (idLoai == hensu.PAP)
                    form = new frmKQTeBaoPAP(soTieuBan);
                else if (idLoai == hensu.FNA)
                    form = new frmKetQuaFNA(soTieuBan);
                else
                    form = new frmKetQuaGPB(soTieuBan);

                form.Show();
            }
            catch (Exception ex)
            {
                ShowError("Mở hồ sơ kết quả", ex);
            }
        }

        private void viewKetQua_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator && e.RowHandle >= 0)
                e.Info.DisplayText = (e.RowHandle + 1).ToString();
        }

        private void LimitColumnWidths()
        {
            if (colKetQuaTongHop.Width > 420) colKetQuaTongHop.Width = 420;
            if (colChanDoan.Width > 260) colChanDoan.Width = 260;
            if (colTenDVu.Width > 240) colTenDVu.Width = 240;
            if (colTenDonVi.Width > 230) colTenDonVi.Width = 230;
            if (colTenDoiTac.Width > 230) colTenDoiTac.Width = 230;
            if (colHoTen.Width > 190) colHoTen.Width = 190;
        }

        private static DataTable CreateEmptyResultTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("SoTieuBan", typeof(string));
            table.Columns.Add("HoTen", typeof(string));
            table.Columns.Add("NamSinh", typeof(int));
            table.Columns.Add("GioiTinhHienThi", typeof(string));
            table.Columns.Add("TenDVu", typeof(string));
            table.Columns.Add("NgayNhan", typeof(DateTime));
            table.Columns.Add("ChuanDoan", typeof(string));
            table.Columns.Add("TenDonVi", typeof(string));
            table.Columns.Add("TenDoiTac", typeof(string));
            table.Columns.Add("LoaiKetQua", typeof(string));
            table.Columns.Add("TrangThaiKetQua", typeof(string));
            table.Columns.Add("ThoiGianCapNhatKetQua", typeof(DateTime));
            table.Columns.Add("KetQuaTongHop", typeof(string));
            table.Columns.Add("SoHS", typeof(string));
            table.Columns.Add("SoBN", typeof(string));
            table.Columns.Add("DVuCode", typeof(string));
            table.Columns.Add("IDLoai", typeof(int));
            return table;
        }

        private void ShowError(string action, Exception ex)
        {
            XtraMessageBox.Show(this,
                action + " lỗi: " + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_conpk != null)
            {
                _conpk.Dispose();
                _conpk = null;
            }
            base.OnFormClosed(e);
        }
    }
}
