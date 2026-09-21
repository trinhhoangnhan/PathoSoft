using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmSoMax : XtraForm
    {
        public frmSoMax() { InitializeComponent(); }
        private SqlConnection OpenConnection() { SqlConnection c = new SqlConnection(PathoSoftDatabase.GetConnectionString()); c.Open(); return c; }
        private void frmSoMax_Load(object sender, EventArgs e) { using (SqlConnection c = OpenConnection()) { DataTable t = DanhMucSoTieuBanBUS.GetLoaiDichVu(c, false); cboLoai.DataSource = t; cboLoai.DisplayMember = "TenLoai"; cboLoai.ValueMember = "IDLoai"; } numNam.Value = Convert.ToInt32(DateTime.Today.ToString("yy")); LoadData(); }
        private void LoadData() { using (SqlConnection c = OpenConnection()) grdSoMax.DataSource = DanhMucSoTieuBanBUS.GetSoMax(c); }
        private void cboLoai_SelectedValueChanged(object sender, EventArgs e) { if (cboLoai.SelectedItem is DataRowView) txtTenLoai.Text = Convert.ToString(((DataRowView)cboLoai.SelectedItem)["TenLoai"]); }
        private void btnLuu_Click(object sender, EventArgs e) { try { if (cboLoai.SelectedValue == null || cboLoai.SelectedValue is DataRowView) return; SoMaxDTO item = new SoMaxDTO { LoaiSo = Convert.ToInt16(cboLoai.SelectedValue), Nam = Decimal.ToInt16(numNam.Value), Thang = Decimal.ToInt16(numThang.Value), SoMax = Decimal.ToInt64(numSoMax.Value), TenLoaiSo = txtTenLoai.Text }; using (SqlConnection c = OpenConnection()) DanhMucSoTieuBanBUS.SaveSoMax(item, c); LoadData(); } catch (Exception ex) { XtraMessageBox.Show(ex.Message); } }
        private void btnXoa_Click(object sender, EventArgs e) { if (cboLoai.SelectedValue == null || cboLoai.SelectedValue is DataRowView) return; if (XtraMessageBox.Show("Xóa cấu hình số max đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return; using (SqlConnection c = OpenConnection()) DanhMucSoTieuBanBUS.DeleteSoMax(Convert.ToInt16(cboLoai.SelectedValue), c); LoadData(); }
        private void btnLamMoi_Click(object sender, EventArgs e) { LoadData(); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        private void gvSoMax_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (e.FocusedRowHandle < 0)
                return;

            cboLoai.SelectedValue = gvSoMax.GetRowCellValue(e.FocusedRowHandle, colLoaiSo);
            numNam.Value = Convert.ToDecimal(gvSoMax.GetRowCellValue(e.FocusedRowHandle, colNam));
            numThang.Value = Convert.ToDecimal(gvSoMax.GetRowCellValue(e.FocusedRowHandle, colThang));
            numSoMax.Value = Convert.ToDecimal(gvSoMax.GetRowCellValue(e.FocusedRowHandle, colSoMax));
            txtTenLoai.Text = Convert.ToString(gvSoMax.GetRowCellValue(e.FocusedRowHandle, colTenLoaiSo));
        }
    }
}
