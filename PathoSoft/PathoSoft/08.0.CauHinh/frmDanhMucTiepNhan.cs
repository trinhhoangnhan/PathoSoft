using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmDanhMucTiepNhan : XtraForm
    {
        private readonly LoaiDanhMucTiepNhan _loaiDanhMuc;
        private int _selectedId;

        public frmDanhMucTiepNhan()
            : this(LoaiDanhMucTiepNhan.NoiThucHien)
        {
        }

        public frmDanhMucTiepNhan(LoaiDanhMucTiepNhan loaiDanhMuc)
        {
            _loaiDanhMuc = loaiDanhMuc;
            InitializeComponent();
        }

        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(
                PathoSoftDatabase.GetConnectionString());
            connection.Open();
            return connection;
        }

        private void frmDanhMucTiepNhan_Load(object sender, EventArgs e)
        {
            bool isNoiThucHien = _loaiDanhMuc == LoaiDanhMucTiepNhan.NoiThucHien;
            Text = isNoiThucHien
                ? "Danh mục nơi thực hiện"
                : "Danh mục kích thước mẫu";
            lblTieuDe.Text = Text;
            lblMa.Text = isNoiThucHien ? "Mã nơi:" : "Mã kích thước:";
            lblTen.Text = isNoiThucHien ? "Nơi thực hiện:" : "Kích thước mẫu:";

            LoadData();
            NewItem();
        }

        private void LoadData()
        {
            using (SqlConnection connection = OpenConnection())
            {
                grdDanhMuc.DataSource = DanhMucTiepNhanBUS.GetDanhSach(
                    _loaiDanhMuc, true, connection);
            }
        }

        private void NewItem()
        {
            _selectedId = 0;
            txtMa.Text = string.Empty;
            txtTen.Text = string.Empty;
            cboTrangThai.SelectedIndex = 0;
            chkMacDinh.Checked = false;
            txtMa.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NewItem();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DanhMucTiepNhanDTO dto = new DanhMucTiepNhanDTO
                {
                    ID = _selectedId,
                    Ma = txtMa.Text,
                    Ten = txtTen.Text,
                    TrangThai = Convert.ToInt16(Math.Max(cboTrangThai.SelectedIndex, 0)),
                    MacDinh = chkMacDinh.Checked
                };

                using (SqlConnection connection = OpenConnection())
                {
                    _selectedId = DanhMucTiepNhanBUS.Save(
                        _loaiDanhMuc, dto, connection);
                }

                LoadData();
                XtraMessageBox.Show("Đã lưu dữ liệu.", "PathoSoft",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không lưu được dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
                return;

            if (XtraMessageBox.Show(
                    "Dữ liệu sẽ ngưng sử dụng và không còn xuất hiện trên màn hình tiếp nhận. Tiếp tục?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    if (!DanhMucTiepNhanBUS.Delete(_loaiDanhMuc, _selectedId, connection))
                        throw new InvalidOperationException("Không cập nhật được trạng thái danh mục.");
                }

                LoadData();
                NewItem();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không xóa được dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gvDanhMuc_RowClick(object sender, RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            DataRow row = gvDanhMuc.GetDataRow(e.RowHandle);
            if (row == null)
                return;

            _selectedId = Convert.ToInt32(row["ID"]);
            txtMa.Text = Convert.ToString(row["Ma"]);
            txtTen.Text = Convert.ToString(row["Ten"]);
            cboTrangThai.SelectedIndex = Convert.ToInt32(row["TrangThai"]);
            chkMacDinh.Checked = row.Table.Columns.Contains("MacDinh") &&
                row["MacDinh"] != DBNull.Value && Convert.ToBoolean(row["MacDinh"]);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
