// File: PathoSoft/08.0.CauHinh/frmSoMax.cs
// Version: v2026.10.18.7
// Updated: 2026-10-18
// Changes: Reload the actual reusable next number and explain synchronized counter/reservation reset; distinguish saved-but-refresh-failed.

using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DTO;
using System;
using System.Data;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmSoMax : XtraForm
    {
        private DataTable _series;
        private DataTable _counters;
        private bool _loading;

        public frmSoMax() { InitializeComponent(); }


        private void frmSoMax_Load(object sender, EventArgs e)
        {
            try
            {
                numNam.Value = DichVuConV2BUS.GetNamHeThong();
                LoadData();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void LoadData()
        {
            string selected = Convert.ToString(cboDaySo.EditValue);
            _loading = true;
            try
            {
                _series = DichVuConV2BUS.GetLoai(false);
                _counters = DichVuConV2BUS.GetSoMax();
                cboDaySo.Properties.DataSource = _series;
                cboDaySo.EditValue = null;
                foreach (DataRow row in _series.Rows)
                    if (string.Equals(Convert.ToString(row["MaDaySo"]), selected, StringComparison.OrdinalIgnoreCase))
                        cboDaySo.EditValue = row["MaDaySo"];
                if (cboDaySo.EditValue == null && _series.Rows.Count > 0)
                    cboDaySo.EditValue = _series.Rows[0]["MaDaySo"];
                grdSoMax.DataSource = _counters;
            }
            finally { _loading = false; }
            UpdateEditors();
        }

        private DataRow SelectedSeries()
        {
            string code = Convert.ToString(cboDaySo.EditValue);
            if (_series != null)
                foreach (DataRow row in _series.Rows)
                    if (string.Equals(Convert.ToString(row["MaDaySo"]), code, StringComparison.OrdinalIgnoreCase)) return row;
            return null;
        }

        private void UpdateEditors()
        {
            if (_loading) return;
            DataRow series = SelectedSeries();
            _loading = true;
            try
            {
                txtTenDaySo.Text = series == null ? string.Empty : Convert.ToString(series["TenDaySo"]);
                txtFormat.Text = series == null ? string.Empty : Convert.ToString(series["FormatSTB"]);
                txtDoDai.Text = series == null ? string.Empty : Convert.ToString(series["LengSTB"]);
                numSoMax.Value = 0;
                txtDaCap.Text = "0";
                if (series != null && _counters != null)
                    foreach (DataRow row in _counters.Rows)
                        if (Convert.ToString(row["MaDaySo"]) == Convert.ToString(series["MaDaySo"]) &&
                            Convert.ToInt32(row["Nam"]) == Decimal.ToInt32(numNam.Value))
                        {
                            numSoMax.Value = Convert.ToDecimal(row["SoMax"]);
                            txtDaCap.Text = Convert.ToString(row["SoDaCap"]);
                            break;
                        }
                btnLuu.Enabled = series != null;
                btnXoa.Enabled = series != null;
            }
            finally { _loading = false; }
            UpdateNextNumber();
        }

        private void cboDaySo_EditValueChanged(object sender, EventArgs e) { UpdateEditors(); }
        private void numNam_EditValueChanged(object sender, EventArgs e) { UpdateEditors(); }
        private void numSoMax_EditValueChanged(object sender, EventArgs e) { if (!_loading) UpdateNextNumber(); }
        private void UpdateNextNumber()
        {
            // Before saving show max+1 as a starting point; after reload show the actual available number.
            txtSoTiepTheo.Text = (numSoMax.Value + 1).ToString("0");
            if (_counters == null) return;
            string series = Convert.ToString(cboDaySo.EditValue);
            int year = Decimal.ToInt32(numNam.Value);
            foreach (DataRow row in _counters.Rows)
                if (string.Equals(Convert.ToString(row["MaDaySo"]), series, StringComparison.OrdinalIgnoreCase) &&
                    Convert.ToInt32(row["Nam"]) == year && Convert.ToDecimal(row["SoMax"]) == numSoMax.Value)
                {
                    txtSoTiepTheo.Text = row["SoTiepTheo"] == DBNull.Value
                        ? "Đã hết số" : Convert.ToString(row["SoTiepTheo"]);
                    return;
                }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool saved = false;
            try
            {
                DataRow series = SelectedSeries();
                if (series == null) throw new InvalidOperationException("Hãy chọn dãy số.");
                SoMaxDTO item = new SoMaxDTO
                {
                    MaDaySo = Convert.ToString(series["MaDaySo"]),
                    Nam = Decimal.ToInt16(numNam.Value),
                    SoMax = Decimal.ToInt64(numSoMax.Value),
                    TenLoaiSo = txtTenDaySo.Text.Trim()
                };
                DichVuConV2BUS.SaveSoMax(item);
                saved = true;
                LoadData();
                XtraMessageBox.Show(this, "Đã ghi đè Số max và Mốc đã cấp = " + item.SoMax +
                    " cho dãy " + item.MaDaySo + " năm " + item.Nam + "." +
                    "\r\nCác số đặt chỗ lớn hơn mốc, không còn hồ sơ hoặc lịch sử ký số, đã được giải phóng và lưu lịch sử." +
                    "\r\nSố tiếp theo khả dụng: " + txtSoTiepTheo.Text + ".", "Số Max",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!saved) ShowError(ex);
                else XtraMessageBox.Show(this,
                    "Database đã ghi đè xong, nhưng chưa tải lại được thông tin bộ đếm. Hãy bấm Làm mới để kiểm tra." +
                    "\r\n\r\n" + ex.Message, "Đã ghi đè số max",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow series = SelectedSeries();
                if (series == null) return;
                string code = Convert.ToString(series["MaDaySo"]);
                short year = Decimal.ToInt16(numNam.Value);
                if (XtraMessageBox.Show(this, "Xóa bộ đếm " + code + " năm " + year +
                    "? Chỉ xóa được bộ đếm chưa cấp số.", "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;
                DichVuConV2BUS.DeleteSoMax(code, year);
                LoadData();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { LoadData(); } catch (Exception ex) { ShowError(ex); }
        }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        private void gvSoMax_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            LoadCounterRow(e.FocusedRowHandle);
        }
        private void gvSoMax_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            LoadCounterRow(e.RowHandle);
        }
        private void LoadCounterRow(int rowHandle)
        {
            if (_loading || rowHandle < 0) return;
            DataRow row = gvSoMax.GetDataRow(rowHandle);
            if (row == null) return;
            _loading = true;
            try
            {
                cboDaySo.EditValue = row["MaDaySo"];
                numNam.Value = Convert.ToDecimal(row["Nam"]);
            }
            finally { _loading = false; }
            UpdateEditors();
        }
        private void ShowError(Exception ex)
        {
            XtraMessageBox.Show(this, ex.Message, "Không thể cập nhật Số Max",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void frmSoMax_SizeChanged(object sender, EventArgs e)
        {
            if (pnlThongTin == null || pnlThaoTac == null) return;
            int listHeight = Math.Max(150, Font.Height * 12);
            int available = Math.Max(Font.Height * 5, ClientSize.Height - pnlThaoTac.Height - listHeight);
            int height = Math.Min(pnlThongTin.MaximumSize.Height, available);
            if (height > 0 && pnlThongTin.Height != height) pnlThongTin.Height = height;
        }
    }
}
