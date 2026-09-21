using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmLoaiDichVu : XtraForm
    {
        private bool _isNew;
        public frmLoaiDichVu() { InitializeComponent(); }
        private SqlConnection OpenConnection() { SqlConnection c = new SqlConnection(PathoSoftDatabase.GetConnectionString()); c.Open(); return c; }

        private void frmLoaiDichVu_Load(object sender, EventArgs e)
        {
            cboManHinhNhapKQ.Items.AddRange(new object[]
            {
                DanhMucSoTieuBanBUS.ManHinhFNA,
                DanhMucSoTieuBanBUS.ManHinhGPB,
                DanhMucSoTieuBanBUS.ManHinhPAP
            });
            LoadData();
            NewItem();
        }
        private void LoadData()
        {
            using (SqlConnection c = OpenConnection()) gcLoai.DataSource = DanhMucSoTieuBanBUS.GetLoaiDichVu(c, true);
        }
        private void NewItem()
        {
            _isNew = true;
            txtIDLoai.ReadOnly = false;
            txtIDLoai.Value = 1; txtTenLoai.Clear(); txtGhiChu.Clear(); txtMaSo.Clear();
            cboTrangThai.SelectedIndex = 0; numLengSTB.Value = 5; txtFormatSTB.Text = "YY00000"; txtTableKetQua.Clear();
            cboManHinhNhapKQ.SelectedItem = DanhMucSoTieuBanBUS.ManHinhGPB;
        }
        private LoaiDichVuDTO ReadItem()
        {
            return new LoaiDichVuDTO { IDLoai = Decimal.ToInt32(txtIDLoai.Value), TenLoai = txtTenLoai.Text,
                GhiChu = txtGhiChu.Text, MaSo = txtMaSo.Text, TrangThai = (short)Math.Max(cboTrangThai.SelectedIndex, 0),
                LengSTB = Decimal.ToInt16(numLengSTB.Value), FormatSTB = txtFormatSTB.Text,
                TableKetQua = txtTableKetQua.Text,
                ManHinhNhapKQ = Convert.ToString(cboManHinhNhapKQ.SelectedItem) };
        }
        private void btnMoi_Click(object sender, EventArgs e) { NewItem(); }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try { using (SqlConnection c = OpenConnection()) DanhMucSoTieuBanBUS.SaveLoaiDichVu(ReadItem(), _isNew, c); LoadData(); _isNew = false; txtIDLoai.ReadOnly = true; XtraMessageBox.Show("Đã lưu loại dịch vụ."); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Không lưu được", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void btnNgung_Click(object sender, EventArgs e)
        {
            try { using (SqlConnection c = OpenConnection()) DanhMucSoTieuBanBUS.StopLoaiDichVu(Decimal.ToInt32(txtIDLoai.Value), c); LoadData(); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message); }
        }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        private void grdLoai_RowClick(
            object sender,
            DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0) return;

            DataRow row = grdLoai.GetDataRow(e.RowHandle);
            if (row == null) return;

            txtIDLoai.Value = Convert.ToDecimal(row["IDLoai"]);
            txtIDLoai.ReadOnly = true;
            txtTenLoai.Text = Convert.ToString(row["TenLoai"]);
            txtGhiChu.Text = Convert.ToString(row["GhiChu"]);
            txtMaSo.Text = Convert.ToString(row["MaSo"]);
            cboTrangThai.SelectedIndex = Convert.ToInt32(row["TrangThai"]);
            numLengSTB.Value = Convert.ToDecimal(row["LengSTB"]);
            txtFormatSTB.Text = Convert.ToString(row["FormatSTB"]);
            txtTableKetQua.Text = Convert.ToString(row["TableKetQua"]);
            cboManHinhNhapKQ.SelectedItem = Convert.ToString(row["ManHinhNhapKQ"]);
            if (cboManHinhNhapKQ.SelectedIndex < 0)
                cboManHinhNhapKQ.SelectedItem = DanhMucSoTieuBanBUS.ManHinhGPB;
            _isNew = false;
        }
    }
}
