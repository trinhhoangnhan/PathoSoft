// File: PathoSoft/08.0.CauHinh/frmPhanLoaiDichVu.cs
// Version: v2026.10.16.28
// Updated: 2026-10-16
// Changes: Allow configuration rows to share a series code; blank codes resolve automatically by format.

using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmPhanLoaiDichVu : XtraForm
    {
        private DataTable _dichVu;
        private bool _dangNapDuLieu;
        private bool _dangCapNhatChon;
        private int _idCauHinhSTB;

        public frmPhanLoaiDichVu()
        {
            InitializeComponent();
        }

        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(
                DTO.PathoSoftDatabase.GetConnectionString());
            connection.Open();
            return connection;
        }

        private void frmPhanLoaiDichVu_Load(object sender, EventArgs e)
        {
            ReloadAll();
        }

        private void ReloadAll()
        {
            try
            {
                LoadDanhMucCauHinh();
                LoadLoaiDichVu();
                LoadDichVuVaCauHinh();
                NewCauHinh();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không tải được dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLoaiDichVu()
        {
            int? idDangChon = GetSelectedLoaiId();
            DataTable data;
            using (SqlConnection connection = OpenConnection())
                data = DanhMucSoTieuBanBUS.GetLoaiDichVu(connection, false);

            _dangNapDuLieu = true;
            try
            {
                cboLoaiDichVu.DataSource = data;
                cboLoaiDichVu.DisplayMember = "TenLoai";
                cboLoaiDichVu.ValueMember = "IDLoai";

                if (idDangChon.HasValue &&
                    data.Select("IDLoai = " + idDangChon.Value).Length > 0)
                    cboLoaiDichVu.SelectedValue = idDangChon.Value;
                else if (data.Rows.Count > 0)
                    cboLoaiDichVu.SelectedIndex = 0;
                else
                    cboLoaiDichVu.SelectedIndex = -1;
            }
            finally
            {
                _dangNapDuLieu = false;
            }

            UpdateThongTinLoai();
        }

        private void LoadDanhMucCauHinh()
        {
            using (SqlConnection connection = OpenConnection())
            {
                DataTable noiThucHien = DanhMucTiepNhanBUS.GetDanhSach(
                    LoaiDanhMucTiepNhan.NoiThucHien, false, connection);
                cboNoiThucHien.DataSource = CreateLookupTable(
                    noiThucHien, "IDNoiThucHien", "TenNoiThucHien");
                cboNoiThucHien.DisplayMember = "Ten";
                cboNoiThucHien.ValueMember = "ID";

                cboNoiThucHienDichVu.DataSource = CreateLookupTable(
                    noiThucHien, "IDNoiThucHien", "TenNoiThucHien");
            cboNoiThucHienDichVu.DisplayMember = "Ten";
            cboNoiThucHienDichVu.ValueMember = "ID";

            DataTable kichThuocMau = DanhMucTiepNhanBUS.GetDanhSach(
                    LoaiDanhMucTiepNhan.KichThuocMau, false, connection);
                cboKichThuocMau.DataSource = CreateLookupTable(
                    kichThuocMau, "IDKichThuocMau", "TenKichThuocMau");
                cboKichThuocMau.DisplayMember = "Ten";
                cboKichThuocMau.ValueMember = "ID";
            }
        }

        private static DataTable CreateLookupTable(
            DataTable source, string idColumn, string nameColumn)
        {
            DataTable result = new DataTable();
            result.Columns.Add("ID", typeof(int));
            result.Columns.Add("Ten", typeof(string));
            result.Rows.Add(0, "Không check");

            if (source == null)
                return result;

            foreach (DataRow row in source.Rows)
                result.Rows.Add(Convert.ToInt32(row[idColumn]),
                    Convert.ToString(row[nameColumn]));
            return result;
        }

        private int? GetSelectedLoaiId()
        {
            object value = cboLoaiDichVu.SelectedValue;
            if (value == null || value == DBNull.Value || value is DataRowView)
                return null;

            int id;
            return int.TryParse(Convert.ToString(value), out id) && id > 0
                ? (int?)id
                : null;
        }

        private void LoadDichVuVaCauHinh()
        {
            int? idLoai = GetSelectedLoaiId();
            if (!idLoai.HasValue)
            {
                _dichVu = null;
                gcDichVu.DataSource = null;
                gcCauHinh.DataSource = null;
                lblThongKe.Text = "Chưa có loại dịch vụ";
                lblSoCauHinh.Text = "0 cấu hình";
                return;
            }

            using (SqlConnection connection = OpenConnection())
            {
                _dichVu = DanhMucSoTieuBanBUS.GetDichVuPhanLoai(
                    idLoai.Value, connection);
                gcDichVu.DataSource = _dichVu;

                LoadCauHinh(idLoai.Value, connection);
            }

            UpdateThongKe();
        }

        private void LoadCauHinh(int idLoai, SqlConnection connection)
        {
            DataTable cauHinh = DanhMucSoTieuBanBUS.GetCauHinhSoTieuBan(
                idLoai, chkBaoGomNgung.Checked, connection);
            if (!cauHinh.Columns.Contains("TenTrangThai"))
                cauHinh.Columns.Add("TenTrangThai", typeof(string));
            foreach (DataRow row in cauHinh.Rows)
            {
                if (row["TenNoiThucHien"] == DBNull.Value)
                    row["TenNoiThucHien"] = "Không check";
                if (row["TenKichThuocMau"] == DBNull.Value)
                    row["TenKichThuocMau"] = "Không check";
                row["TenTrangThai"] = Convert.ToInt32(row["TrangThai"]) == 0
                    ? "Đang sử dụng"
                    : "Ngưng";
            }
            gcCauHinh.DataSource = cauHinh;
            lblSoCauHinh.Text = string.Format("{0} cấu hình hiển thị",
                cauHinh.Rows.Count);
        }

        private void UpdateThongTinLoai()
        {
            DataRowView selected = cboLoaiDichVu.SelectedItem as DataRowView;
            if (selected == null)
            {
                lblManHinhGiaTri.Text = "-";
                return;
            }

            lblManHinhGiaTri.Text = Convert.ToString(
                selected.Row["ManHinhNhapKQ"]);
        }

        private void UpdateThongKe()
        {
            if (_dichVu == null)
            {
                lblThongKe.Text = "0 dịch vụ";
                return;
            }

            int daChon = 0;
            foreach (DataRow row in _dichVu.Rows)
            {
                if (row["IsSelected"] != DBNull.Value &&
                    Convert.ToBoolean(row["IsSelected"]))
                    daChon++;
            }

            lblThongKe.Text = string.Format(
                "Đã chọn {0}/{1} dịch vụ", daChon, _dichVu.Rows.Count);
        }

        private void cboLoaiDichVu_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_dangNapDuLieu)
                return;

            try
            {
                UpdateThongTinLoai();
                LoadDichVuVaCauHinh();
                NewCauHinh();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không tải được phân loại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grdDichVu_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRow row = grdDichVu.GetDataRow(e.FocusedRowHandle);
            if (row == null) return;
            cboNoiThucHienDichVu.SelectedValue = row["IDNoiThucHien"] == DBNull.Value
                ? 0 : Convert.ToInt32(row["IDNoiThucHien"]);
        }

        private void btnLuuNoiThucHienDichVu_Click(object sender, EventArgs e)
        {
            DataRow row = grdDichVu.GetFocusedDataRow();
            if (row == null) { XtraMessageBox.Show("Hãy chọn một dịch vụ."); return; }
            int id = Convert.ToInt32(cboNoiThucHienDichVu.SelectedValue);
            try
            {
                using (SqlConnection connection = OpenConnection())
                    DanhMucSoTieuBanBUS.SaveServiceExecutionLocation(
                        Convert.ToString(row["DVuCode"]), id > 0 ? (int?)id : null,
                        connection);
                LoadDichVuVaCauHinh();
                XtraMessageBox.Show("Đã lưu nơi thực hiện riêng cho dịch vụ.");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không lưu được nơi thực hiện",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int? idLoai = GetSelectedLoaiId();
            if (_dichVu == null || !idLoai.HasValue)
                return;

            grdDichVu.CloseEditor();
            grdDichVu.UpdateCurrentRow();

            List<string> selected = new List<string>();
            int soDichVuChuyenLoai = 0;
            foreach (DataRow row in _dichVu.Rows)
            {
                bool isSelected = row["IsSelected"] != DBNull.Value &&
                    Convert.ToBoolean(row["IsSelected"]);
                if (!isSelected)
                    continue;

                selected.Add(Convert.ToString(row["DVuCode"]));
                if (row["IDLoaiDVu"] != DBNull.Value &&
                    Convert.ToInt32(row["IDLoaiDVu"]) != idLoai.Value)
                    soDichVuChuyenLoai++;
            }

            if (soDichVuChuyenLoai > 0)
            {
                DialogResult answer = XtraMessageBox.Show(
                    string.Format(
                        "Có {0} dịch vụ đang thuộc loại khác. Bạn có muốn chuyển sang loại đang chọn không?",
                        soDichVuChuyenLoai),
                    "Xác nhận chuyển phân loại",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                    return;
            }

            try
            {
                using (SqlConnection connection = OpenConnection())
                    DanhMucSoTieuBanBUS.SavePhanLoaiDichVu(
                        idLoai.Value, selected, connection);

                XtraMessageBox.Show("Đã lưu phân loại dịch vụ.", "PathoSoft");
                LoadDichVuVaCauHinh();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không lưu được phân loại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetAllSelected(bool selected)
        {
            if (_dichVu == null)
                return;

            grdDichVu.CloseEditor();
            _dangCapNhatChon = true;
            try
            {
                foreach (DataRow row in _dichVu.Rows)
                    row["IsSelected"] = selected;
            }
            finally
            {
                _dangCapNhatChon = false;
            }
            UpdateThongKe();
        }

        private void btnChonTatCa_Click(object sender, EventArgs e)
        {
            SetAllSelected(true);
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            SetAllSelected(false);
        }

        private void grdDichVu_CellValueChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (!_dangCapNhatChon && e.Column == colChon)
                UpdateThongKe();
        }

        private void repositoryItemCheckEdit1_EditValueChanged(
            object sender, EventArgs e)
        {
            grdDichVu.PostEditor();
        }

        private static int GetComboId(System.Windows.Forms.ComboBox combo)
        {
            if (combo.SelectedValue == null ||
                combo.SelectedValue == DBNull.Value ||
                combo.SelectedValue is DataRowView)
                return 0;

            int id;
            return int.TryParse(Convert.ToString(combo.SelectedValue), out id)
                ? id
                : 0;
        }

        private void NewCauHinh()
        {
            _idCauHinhSTB = 0;
            if (cboNoiThucHien.Items.Count > 0)
                cboNoiThucHien.SelectedValue = 0;
            if (cboKichThuocMau.Items.Count > 0)
                cboKichThuocMau.SelectedValue = 0;
            txtMaDaySo.Text = string.Empty;
            DataRowView loai = cboLoaiDichVu.SelectedItem as DataRowView;
            txtCauHinhFormat.Text = loai == null ? "YY00000" : Convert.ToString(loai["FormatSTB"]);
            cboCauHinhTrangThai.SelectedIndex = 0;
            txtCauHinhGhiChu.Clear();
            UpdateDoDaiFormat();
        }

        private void UpdateDoDaiFormat()
        {
            lblDoDaiGiaTri.Text = DanhMucSoTieuBanBUS.LayDoDaiSoChay(
                txtCauHinhFormat.Text).ToString();
        }

        private void txtCauHinhFormat_TextChanged(object sender, EventArgs e)
        {
            UpdateDoDaiFormat();
        }

        private void grdCauHinh_RowClick(
            object sender,
            DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            DataRow row = grdCauHinh.GetDataRow(e.RowHandle);
            if (row == null)
                return;

            _idCauHinhSTB = Convert.ToInt32(row["IDCauHinhSTB"]);
            cboNoiThucHien.SelectedValue = row["IDNoiThucHien"] == DBNull.Value
                ? 0
                : Convert.ToInt32(row["IDNoiThucHien"]);
            cboKichThuocMau.SelectedValue = row["IDKichThuocMau"] == DBNull.Value
                ? 0
                : Convert.ToInt32(row["IDKichThuocMau"]);
            txtMaDaySo.Text = Convert.ToString(row["MaDaySo"]);
            txtCauHinhFormat.Text = Convert.ToString(row["FormatSTB"]);
            cboCauHinhTrangThai.SelectedIndex = Convert.ToInt32(row["TrangThai"]);
            txtCauHinhGhiChu.Text = Convert.ToString(row["GhiChu"]);
            UpdateDoDaiFormat();
        }

        private void btnCauHinhMoi_Click(object sender, EventArgs e)
        {
            NewCauHinh();
        }

        private void btnCauHinhLuu_Click(object sender, EventArgs e)
        {
            int? idLoai = GetSelectedLoaiId();
            if (!idLoai.HasValue)
                return;

            int idNoiThucHien = GetComboId(cboNoiThucHien);
            int idKichThuocMau = GetComboId(cboKichThuocMau);
            CauHinhSoTieuBanDTO item = new CauHinhSoTieuBanDTO
            {
                IDCauHinhSTB = _idCauHinhSTB,
                MaDaySo = txtMaDaySo.Text,
                IDLoai = idLoai.Value,
                IDNoiThucHien = idNoiThucHien > 0
                    ? (int?)idNoiThucHien
                    : null,
                IDKichThuocMau = idKichThuocMau > 0
                    ? (int?)idKichThuocMau
                    : null,
                FormatSTB = txtCauHinhFormat.Text,
                TrangThai = Convert.ToInt16(
                    Math.Max(cboCauHinhTrangThai.SelectedIndex, 0)),
                GhiChu = txtCauHinhGhiChu.Text
            };

            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    _idCauHinhSTB = DanhMucSoTieuBanBUS.SaveCauHinhSoTieuBan(
                        item, connection);
                    LoadCauHinh(idLoai.Value, connection);
                    DataTable savedConfigurations = gcCauHinh.DataSource as DataTable;
                    if (savedConfigurations != null)
                        foreach (DataRow savedRow in savedConfigurations.Rows)
                            if (Convert.ToInt32(savedRow["IDCauHinhSTB"]) == _idCauHinhSTB)
                            {
                                txtMaDaySo.Text = Convert.ToString(savedRow["MaDaySo"]);
                                break;
                            }
                }
                XtraMessageBox.Show("Đã lưu cấu hình số tiêu bản.", "PathoSoft");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không lưu được cấu hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCauHinhXoa_Click(object sender, EventArgs e)
        {
            int? idLoai = GetSelectedLoaiId();
            if (_idCauHinhSTB <= 0 || !idLoai.HasValue)
            {
                XtraMessageBox.Show("Hãy chọn cấu hình cần ngưng sử dụng.");
                return;
            }

            if (XtraMessageBox.Show(
                    "Ngưng sử dụng cấu hình số tiêu bản đang chọn?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    DanhMucSoTieuBanBUS.DeleteCauHinhSoTieuBan(
                        _idCauHinhSTB, connection);
                    LoadCauHinh(idLoai.Value, connection);
                }
                NewCauHinh();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không ngưng được cấu hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkBaoGomNgung_CheckedChanged(object sender, EventArgs e)
        {
            int? idLoai = GetSelectedLoaiId();
            if (!idLoai.HasValue)
                return;

            try
            {
                using (SqlConnection connection = OpenConnection())
                    LoadCauHinh(idLoai.Value, connection);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không tải được cấu hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ReloadAll();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
