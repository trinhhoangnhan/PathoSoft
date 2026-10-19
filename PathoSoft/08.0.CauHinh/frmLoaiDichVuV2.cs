// File: PathoSoft/08.0.CauHinh/frmLoaiDichVuV2.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Designer-based type editor with BUS-only data access and readable GPB/FNA/PAP captions.

using System;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace PathoSoft
{
    public partial class frmLoaiDichVuV2 : XtraForm
    {
        private int id;
        private bool loading;
        public frmLoaiDichVuV2() { InitializeComponent(); }

        private void frmLoaiDichVuV2_Load(object sender, EventArgs e)
        { Safe(() => { LoadData(); NewItem(); }); }
        private void LoadData()
        {
            DataTable data = DichVuConV2BUS.GetLoai(true);
            loading = true;
            try { grdLoai.DataSource = data; }
            finally { loading = false; }
            if (id > 0)
            {
                int handle = gvLoai.LocateByValue("IDLoaiV2", id);
                if (handle >= 0) { gvLoai.FocusedRowHandle = handle; LoadRow(); }
            }
        }
        private void NewItem()
        {
            id = 0;
            txtMaLoai.Properties.ReadOnly = false;
            txtMaLoai.Text = string.Empty;
            txtTenLoai.Text = string.Empty;
            txtKyHieu.Text = string.Empty;
            numChuSo.Value = 5;
            comManHinh.EditValue = null;
            chkNgung.Checked = false;
            txtMaLoai.Focus();
        }
        private void LoadRow()
        {
            DataRow row = gvLoai.GetFocusedDataRow();
            if (row == null) return;
            id = Convert.ToInt32(row["IDLoaiV2"]);
            txtMaLoai.Properties.ReadOnly = true;
            txtMaLoai.Text = Convert.ToString(row["MaLoai"]);
            txtTenLoai.Text = Convert.ToString(row["TenLoai"]);
            txtKyHieu.Text = Convert.ToString(row["KyHieu"]);
            numChuSo.Value = Convert.ToDecimal(row["LengSTB"]);
            comManHinh.EditValue = Convert.ToString(row["ManHinhNhapKQ"]);
            chkNgung.Checked = Convert.ToInt32(row["TrangThai"]) != 0;
        }
        private void Save()
        {
            var item = new LoaiDichVuV2DTO
            {
                IDLoaiV2 = id, MaLoai = txtMaLoai.Text, TenLoai = txtTenLoai.Text, KyHieu = txtKyHieu.Text,
                LengSTB = Decimal.ToInt16(numChuSo.Value), ManHinhNhapKQ = Convert.ToString(comManHinh.EditValue),
                TrangThai = (short)(chkNgung.Checked ? 1 : 0)
            };
            id = DichVuConV2BUS.SaveLoai(item);
            txtMaLoai.Properties.ReadOnly = true;
            LoadData();
            XtraMessageBox.Show(this, "Đã lưu loại và quy tắc số V2.", "Loại dịch vụ V2");
        }
        private void btnThemMoi_Click(object sender, EventArgs e) { NewItem(); }
        private void btnLuu_Click(object sender, EventArgs e) { Safe(Save); }
        private void btnTaiLai_Click(object sender, EventArgs e) { Safe(LoadData); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        private void gvLoai_RowClick(object sender, RowClickEventArgs e)
        { if (!loading && e.RowHandle >= 0) Safe(LoadRow); }
        private void gvLoai_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        { if (!loading && e.FocusedRowHandle >= 0) Safe(LoadRow); }
        private void gvLoai_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName != "ManHinhNhapKQ") return;
            string value = Convert.ToString(e.Value);
            if (value == DanhMucSoTieuBanBUS.ManHinhGPB) e.DisplayText = "GPB";
            else if (value == DanhMucSoTieuBanBUS.ManHinhFNA) e.DisplayText = "FNA";
            else if (value == DanhMucSoTieuBanBUS.ManHinhPAP) e.DisplayText = "PAP";
        }
        private void Safe(Action action)
        {
            try { action(); }
            catch (Exception ex)
            { XtraMessageBox.Show(this, ex.Message, "Loại dịch vụ V2", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void frmLoaiDichVuV2_SizeChanged(object sender, EventArgs e)
        {
            if (pnlThongTin == null || pnlThaoTac == null) return;
            int listHeight = Math.Max(150, Font.Height * 12);
            int available = Math.Max(Font.Height * 5, ClientSize.Height - pnlThaoTac.Height - listHeight);
            int height = Math.Min(pnlThongTin.MaximumSize.Height, available);
            if (height > 0 && pnlThongTin.Height != height) pnlThongTin.Height = height;
        }
    }
}
