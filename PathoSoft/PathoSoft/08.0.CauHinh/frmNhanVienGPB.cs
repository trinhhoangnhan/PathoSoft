using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class frmNhanVienGPB : XtraForm
    {
        public frmNhanVienGPB()
        {
            InitializeComponent();
        }

        private void frmNhanVienGPB_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        private void ReloadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    DataTable phanLoai = NhanVienGPBBUS.GetPhanLoai(connection);
                    cboPhanLoai.Properties.DataSource = phanLoai;
                    cboPhanLoai.Properties.ValueMember = "IDPhanLoaiNhanVien";
                    cboPhanLoai.Properties.DisplayMember = "TenPhanLoai";
                    grdToanVien.DataSource = NhanVienGPBBUS.GetNguonChuaChon(connection);
                    grdGPB.DataSource = NhanVienGPBBUS.GetDanhSach(connection);
                }
                ClearEditor();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không tải được danh sách nhân viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gvToanVien_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRow row = gvToanVien.GetFocusedDataRow();
            if (row == null) return;
            txtNhanVien.Text = Convert.ToString(row["HoTen"]);
            if (cboPhanLoai.EditValue == null && cboPhanLoai.Properties.GetDataSourceValue(
                "IDPhanLoaiNhanVien", 0) != null)
                cboPhanLoai.EditValue = cboPhanLoai.Properties.GetDataSourceValue(
                    "IDPhanLoaiNhanVien", 0);
            chkCoChuKySo.Checked = false;
            chkChoPhepGhiDe.Checked = false;
        }

        private void gvGPB_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRow row = gvGPB.GetFocusedDataRow();
            if (row == null) return;
            txtNhanVien.Text = Convert.ToString(row["HoTen"]);
            cboPhanLoai.EditValue = row["IDPhanLoaiNhanVien"];
            chkCoChuKySo.Checked = row["CoChuKySo"] != DBNull.Value &&
                Convert.ToBoolean(row["CoChuKySo"]);
            chkChoPhepGhiDe.Checked = row["ChoPhepGhiDe"] != DBNull.Value &&
                Convert.ToBoolean(row["ChoPhepGhiDe"]);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DataRow row = gvToanVien.GetFocusedDataRow();
            if (row == null)
            {
                XtraMessageBox.Show("Vui lòng chọn một nhân viên trong danh sách toàn viện.");
                return;
            }
            Execute(delegate(SqlConnection connection)
            {
                NhanVienGPBBUS.Add(CreateItem(Convert.ToString(row["IDBS"])),
                    UserDTO.LoginName, connection);
            }, "Đã thêm nhân viên vào danh sách GPB.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            DataRow row = gvGPB.GetFocusedDataRow();
            if (row == null)
            {
                XtraMessageBox.Show("Vui lòng chọn nhân viên GPB cần cập nhật.");
                return;
            }
            Execute(delegate(SqlConnection connection)
            {
                NhanVienGPBBUS.Update(CreateItem(Convert.ToString(row["IDBS"])),
                    UserDTO.LoginName, connection);
            }, "Đã cập nhật phân loại, chữ ký số và quyền ghi đè.");
        }

        private void btnBo_Click(object sender, EventArgs e)
        {
            DataRow row = gvGPB.GetFocusedDataRow();
            if (row == null)
            {
                XtraMessageBox.Show("Vui lòng chọn nhân viên GPB cần bỏ.");
                return;
            }
            if (XtraMessageBox.Show(
                "Bỏ nhân viên khỏi GPB sẽ đồng thời ngưng tài khoản đăng nhập tương ứng. Tiếp tục?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Execute(delegate(SqlConnection connection)
            {
                NhanVienGPBBUS.Remove(Convert.ToString(row["IDBS"]),
                    UserDTO.LoginName, connection);
            }, "Đã bỏ nhân viên khỏi danh sách GPB và ngưng tài khoản liên quan.");
        }

        private NhanVienGPBDTO CreateItem(string idBS)
        {
            return new NhanVienGPBDTO
            {
                IDBS = idBS,
                IDPhanLoaiNhanVien = cboPhanLoai.EditValue == null
                    ? 0 : Convert.ToInt32(cboPhanLoai.EditValue),
                CoChuKySo = chkCoChuKySo.Checked,
                ChoPhepGhiDe = chkChoPhepGhiDe.Checked
            };
        }

        private void Execute(Action<SqlConnection> action, string successMessage)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    connection.Open();
                    action(connection);
                }
                XtraMessageBox.Show(successMessage, "Nhân viên GPB",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadData();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không thể cập nhật nhân viên GPB",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearEditor()
        {
            txtNhanVien.Text = string.Empty;
            cboPhanLoai.EditValue = null;
            chkCoChuKySo.Checked = false;
            chkChoPhepGhiDe.Checked = false;
        }

        private void btnTaiLai_Click(object sender, EventArgs e) { ReloadData(); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}
