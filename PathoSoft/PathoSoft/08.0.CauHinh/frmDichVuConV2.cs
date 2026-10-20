// File: PathoSoft/08.0.CauHinh/frmDichVuConV2.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Separate Designer and BUS-only UI; keep child defaults and restore saved selections after refresh.

using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using BUS;
using DTO;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace PathoSoft
{
    public partial class frmDichVuConV2 : XtraForm
    {
        private DataTable parents;
        private DataSet catalog;
        private bool loading;
        private int currentId;

        public frmDichVuConV2() { InitializeComponent(); }

        private void frmDichVuConV2_Load(object sender, EventArgs e)
        { Safe(() => { LoadData(); NewItem(sender, e); }); }

        private void LoadData()
        {
            object selectedParent = comDichVuGoc.EditValue;
            DataSet next = DichVuConV2BUS.GetCatalogData();
            DataSet previous = catalog;
            catalog = next;
            loading = true;
            try
            {
                parents = catalog.Tables["DichVuGoc"];
                comDichVuGoc.Properties.DataSource = parents;
                comDichVuGoc.EditValue = selectedParent;
                comLoaiV2.Properties.DataSource = catalog.Tables["LoaiV2"];
                comDDCoDinh.Properties.DataSource = catalog.Tables["DungDichCoDinh"];
                comNoiThucHien.Properties.DataSource = catalog.Tables["NoiThucHien"];
                comKichThuocSaoChep.Properties.DataSource = catalog.Tables["KichThuocMau"];
                comHoaChatNhuom.Properties.Items.Clear();
                foreach (DataRow marker in catalog.Tables["HoaChatNhuom"].Rows)
                    comHoaChatNhuom.Properties.Items.Add(new CheckedListBoxItem(
                        marker["IDMarker"], Convert.ToString(marker["TenMarker"])));
                grdDichVuCon.DataSource = catalog.Tables["DichVuCon"];
            }
            finally
            {
                loading = false;
                if (previous != null) previous.Dispose();
            }
            if (currentId > 0)
            {
                int handle = gvDichVuCon.LocateByValue("IDDichVuConV2", currentId);
                if (handle >= 0) { gvDichVuCon.FocusedRowHandle = handle; LoadRow(); }
            }
            else if (selectedParent != null) CopyParent();
        }

        private static int Int(DataRow row, string column)
        { return row[column] == DBNull.Value ? 0 : Convert.ToInt32(row[column]); }

        private void CopyParent()
        {
            if (parents == null) return;
            foreach (DataRow row in parents.Rows)
            {
                if (!string.Equals(Convert.ToString(row["DVuCode"]), Convert.ToString(comDichVuGoc.EditValue), StringComparison.OrdinalIgnoreCase)) continue;
                txtTenDichVuCon.Text = Convert.ToString(row["TenDVu"]); txtTenNgan.Text = Convert.ToString(row["TenDV_Short"]);
                comDDCoDinh.EditValue = row["IDDDCoDinh"] == DBNull.Value ? null : row["IDDDCoDinh"];
                comNoiThucHien.EditValue = row["IDNoiThucHien"] == DBNull.Value ? null : row["IDNoiThucHien"];
                comKichThuocSaoChep.EditValue = row["IDKichThuocMauMacDinh"] == DBNull.Value ? null : row["IDKichThuocMauMacDinh"];
                comHoaChatNhuom.SetEditValue(Convert.ToString(row["IDMarkerMacDinh"]).Replace(",", ", "));
                numDonGia.Value = row["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(row["DonGia"]);
                break;
            }
        }
        private void NewItem(object sender, EventArgs e)
        {
            currentId = 0; txtMaDichVuCon.Text = string.Empty; txtTenDichVuCon.Text = string.Empty; txtTenNgan.Text = string.Empty;
            comLoaiV2.EditValue = null; comDDCoDinh.EditValue = null; comNoiThucHien.EditValue = null; comKichThuocSaoChep.EditValue = null;
            comHoaChatNhuom.SetEditValue(string.Empty); txtNoiThucHienMoTa.Text = string.Empty; numDonGia.Value = 0; numThuTu.Value = 0;
            chkMacDinh.Checked = false; chkNgung.Checked = false;
            CopyParent(); txtMaDichVuCon.Focus();
        }
        private void LoadRow()
        {
            DataRow row = gvDichVuCon.GetFocusedDataRow(); if (row == null) return;
            loading = true;
            try
            {
                currentId = Int(row,"IDDichVuConV2"); comDichVuGoc.EditValue = row["DVuCode"];
                txtMaDichVuCon.Text = Convert.ToString(row["MaDichVuCon"]); txtTenDichVuCon.Text = Convert.ToString(row["TenDVu"]);
                txtTenNgan.Text = Convert.ToString(row["TenDV_Short"]); comLoaiV2.EditValue = row["IDLoaiV2"] == DBNull.Value ? null : row["IDLoaiV2"];
                comDDCoDinh.EditValue = row["IDDDCoDinh"] == DBNull.Value ? null : row["IDDDCoDinh"];
                comNoiThucHien.EditValue = row["IDNoiThucHien"] == DBNull.Value ? null : row["IDNoiThucHien"];
                comKichThuocSaoChep.EditValue = row["IDKichThuocMauMacDinh"] == DBNull.Value ? null : row["IDKichThuocMauMacDinh"];
                comHoaChatNhuom.SetEditValue(Convert.ToString(row["IDMarkerMacDinh"]).Replace(",", ", "));
                txtNoiThucHienMoTa.Text = Convert.ToString(row["NoiThucHienMoTa"]);
                numDonGia.Value = row["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(row["DonGia"]);
                numThuTu.Value = Int(row,"ThuTu"); chkMacDinh.Checked = Convert.ToBoolean(row["MacDinh"]);
                chkNgung.Checked = Convert.ToBoolean(row["Xoa"]);
            }
            finally { loading = false; }
        }
        private void SaveItem(object sender, EventArgs e)
        {
            Safe(() =>
            {
                var ids = new List<string>();
                foreach (CheckedListBoxItem item in comHoaChatNhuom.Properties.Items)
                    if (item.CheckState == CheckState.Checked) ids.Add(Convert.ToString(item.Value));
                var itemToSave = new DichVuConV2DTO
                {
                    IDDichVuConV2 = currentId, MaDichVuCon = txtMaDichVuCon.Text, DVuCode = Convert.ToString(comDichVuGoc.EditValue),
                    TenDVu = txtTenDichVuCon.Text, TenDV_Short = txtTenNgan.Text, IDLoaiV2 = Uit.it_Parse.ToInteger(comLoaiV2.EditValue),
                    IDDDCoDinh = Uit.it_Parse.ToInteger(comDDCoDinh.EditValue), IDMarkerMacDinh = string.Join(",", ids),
                    IDNoiThucHien = Uit.it_Parse.ToInteger(comNoiThucHien.EditValue), IDKichThuocMauMacDinh = Uit.it_Parse.ToInteger(comKichThuocSaoChep.EditValue),
                    NoiThucHienMoTa = txtNoiThucHienMoTa.Text, DonGia = numDonGia.Value, MacDinh = chkMacDinh.Checked,
                    ThuTu = Decimal.ToInt32(numThuTu.Value), Xoa = chkNgung.Checked
                };
                currentId = DichVuConV2BUS.Save(itemToSave);
                LoadData();
                XtraMessageBox.Show(this,"Đã lưu dịch vụ con V2.","Danh mục GPB");
            });
        }

        private void comDichVuGoc_EditValueChanged(object sender, EventArgs e)
        { if (!loading && currentId == 0) Safe(CopyParent); }
        private void gvDichVuCon_RowClick(object sender, RowClickEventArgs e)
        { if (!loading && e.RowHandle >= 0) Safe(LoadRow); }
        private void gvDichVuCon_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        { if (!loading && e.FocusedRowHandle >= 0) Safe(LoadRow); }
        private void btnTaiLai_Click(object sender, EventArgs e) { Safe(LoadData); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (catalog != null) { catalog.Dispose(); catalog = null; }
            base.OnFormClosed(e);
        }
        private void Safe(Action action)
        {
            try { action(); }
            catch (Exception ex)
            { XtraMessageBox.Show(this, ex.Message, "Danh mục dịch vụ tại khoa GPB", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void frmDichVuConV2_SizeChanged(object sender, EventArgs e)
        {
            if (pnlThongTin == null || pnlThaoTac == null) return;
            int listHeight = Math.Max(150, Font.Height * 12);
            int available = Math.Max(Font.Height * 5, ClientSize.Height - pnlThaoTac.Height - listHeight);
            int height = Math.Min(pnlThongTin.MaximumSize.Height, available);
            if (height > 0 && pnlThongTin.Height != height) pnlThongTin.Height = height;
        }
    }
}
