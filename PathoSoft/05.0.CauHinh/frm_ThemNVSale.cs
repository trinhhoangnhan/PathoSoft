using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using BUS;
using DevExpress.XtraGrid.Views.Grid;
using System.Data.SqlClient;
using System.Diagnostics;

namespace PathoSoft
{
    public partial class frm_ThemNVSale : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemNVSale()
        {
            InitializeComponent();
        }

        public static string _strConnectPK;
        SqlConnection conpk;
        private NhanVienService_BUS bll = new NhanVienService_BUS();
        private int maNhanVienDaChon = 0;


        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private DataRow dr = null;
        private void frm_ThemDonVi_Load(object sender, EventArgs e)
        {
            CnPKham();
            TaiDanhSachNhanVien();

            txtHoTen.Text = "";
            txtEmail.Text = "";
            txtDienThoai.Text = "";
            txtTyLe.Text = "";
            dtpNgayBatDau.DateTime = DateTime.Today;
            dtpNgayKetThuc.DateTime = DateTime.Today;
        }

        private void TaiDanhSachNhanVien()
        {
            DataTable dtNhanVien = bll.LayDanhSachNhanVienBanHang(conpk);
           
            foreach (DataRow row in dtNhanVien.Rows)
            {
                int maNhanVien = Convert.ToInt32(row["MA_NHANVIEN"]);
                DataTable dtTyLe = bll.LayDanhSachTyLeChietKhau(maNhanVien, conpk);
                // Lấy tỷ lệ chiết khấu hiện tại (ngày kết thúc là null hoặc lớn hơn hiện tại)
                foreach (DataRow tyLeRow in dtTyLe.Rows)
                {
                    if (tyLeRow["NGAY_KETTHUC"] == DBNull.Value || Convert.ToDateTime(tyLeRow["NGAY_KETTHUC"]) >= DateTime.Today)
                    {
                        row["TY_LE"] = tyLeRow["TY_LE"];
                        row["NGAY_BATDAU"] = tyLeRow["NGAY_BATDAU"];
                        row["NGAY_KETTHUC"] = tyLeRow["NGAY_KETTHUC"];
                        break;
                    }
                }
            }
            gcNhanVien.DataSource = dtNhanVien;
            //gcvNhanVien.DataSource = dtNhanVien;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtHoTen.Text) || txtHoTen.Text.Trim().Length == 0 ||
                    string.IsNullOrEmpty(txtEmail.Text) || txtEmail.Text.Trim().Length == 0)
                    throw new ArgumentException("Họ tên và email là bắt buộc.");

                // Thêm nhân viên và lấy mã nhân viên mới
                int maNhanVienMoi = bll.ThemNhanVienBanHang(txtHoTen.Text, txtEmail.Text, txtDienThoai.Text, conpk );

                // Thêm tỷ lệ chiết khấu nếu có
                if (!string.IsNullOrEmpty(txtTyLe.Text) && txtTyLe.Text.Trim().Length > 0)
                {
                    decimal tyLe = Convert.ToDecimal(txtTyLe.Text);
                    DateTime? ngayKetThuc = dtpNgayKetThuc.DateTime.Date == DateTime.Today ? (DateTime?)null : dtpNgayKetThuc.DateTime;
                    bll.ThemTyLeChietKhau(maNhanVienMoi, tyLe, dtpNgayBatDau.DateTime, ngayKetThuc, conpk );
                }

                TaiDanhSachNhanVien();
                XtraMessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoTen.Text = "";
                txtEmail.Text = "";
                txtDienThoai.Text = "";
                txtTyLe.Text = "";
                dtpNgayBatDau.DateTime = DateTime.Today;
                dtpNgayKetThuc.DateTime = DateTime.Today;
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
     
        public static void DanhSoThuTu(RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle < 0)
                    e.Info.DisplayText = "";
                else
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
            else
            {
                e.Info.DisplayText = "STT";
            }
            e.Info.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            conpk.Close();
            this.Close();
        }


        private void gvVietTat_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnRefet_Click(object sender, EventArgs e)
        {
            frm_ThemDonVi_Load(sender, e);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.SaveFileDialog saveFileDialog1;
            DataTable dt = (DataTable)gcNhanVien.DataSource;

            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            DialogResult dr = saveFileDialog1.ShowDialog();
            if (dr == DialogResult.OK)
            
                saveFileDialog1.Filter = "All files (*.*) | *.xlsx";
                string path = saveFileDialog1.FileName;
               
                gcNhanVien.ExportToXlsx(path);
                Process.Start(path);
        }

        private void frm_ThemBsCD_FormClosing(object sender, FormClosingEventArgs e)
        {
            conpk.Close();
        }

        private void lblFlatDaCo_TextChanged(object sender, EventArgs e)
        {
            LabelControl lbl = new LabelControl();
            lbl = (LabelControl)sender;
            if (lbl.Text == "0")
            {
                txtHoTen.Enabled = true;
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                txtHoTen.Enabled = false;
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void gcNhanVien_Click(object sender, EventArgs e)
        {
            if (gvNhanVien.FocusedRowHandle >= 0)
            {
                DataRow row = gvNhanVien.GetDataRow(gvNhanVien.FocusedRowHandle);
                maNhanVienDaChon = Convert.ToInt32(row["MA_NHANVIEN"]);
                txtHoTen.Text = row["HO_TEN"].ToString();
                txtEmail.Text = row["EMAIL"].ToString();
                txtDienThoai.Text = row["DIEN_THOAI"].ToString();
                txtTyLe.Text = row["TY_LE"] != DBNull.Value ? row["TY_LE"].ToString() : "";
                if (row["NGAY_BATDAU"] != DBNull.Value)
                    dtpNgayBatDau.DateTime = Convert.ToDateTime(row["NGAY_BATDAU"]);
                if (row["NGAY_KETTHUC"] != DBNull.Value)
                    dtpNgayKetThuc.DateTime = Convert.ToDateTime(row["NGAY_KETTHUC"]);
                else
                    dtpNgayKetThuc.DateTime = DateTime.Today;
            }
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            try
            {
                if (maNhanVienDaChon <= 0)
                    throw new ArgumentException("Vui lòng chọn nhân viên để cập nhật.");

                // Cập nhật thông tin nhân viên
                bll.CapNhatNhanVienBanHang(maNhanVienDaChon, txtHoTen.Text, txtEmail.Text, txtDienThoai.Text, conpk);

                // Cập nhật hoặc thêm tỷ lệ chiết khấu
                if (!string.IsNullOrEmpty(txtTyLe.Text) && txtTyLe.Text.Trim().Length > 0)
                {
                    decimal tyLe = Convert.ToDecimal(txtTyLe.Text);
                    DateTime? ngayKetThuc = dtpNgayKetThuc.DateTime.Date == DateTime.Today ? (DateTime?)null : dtpNgayKetThuc.DateTime;
                    // Kiểm tra xem nhân viên đã có tỷ lệ chiết khấu hiện tại chưa
                    DataTable dtTyLe = bll.LayDanhSachTyLeChietKhau(maNhanVienDaChon, conpk);
                    bool daCoTyLeHienTai = false;
                    int maTyLe = 0;
                    foreach (DataRow row in dtTyLe.Rows)
                    {
                        if (row["NGAY_KETTHUC"] == DBNull.Value || Convert.ToDateTime(row["NGAY_KETTHUC"]) >= DateTime.Today)
                        {
                            daCoTyLeHienTai = true;
                            maTyLe = Convert.ToInt32(row["MA_TYLE"]);
                            break;
                        }
                    }
                    if (daCoTyLeHienTai)
                        bll.CapNhatTyLeChietKhau(maTyLe, tyLe, dtpNgayBatDau.DateTime, ngayKetThuc, conpk);
                    else
                        bll.ThemTyLeChietKhau(maNhanVienDaChon, tyLe, dtpNgayBatDau.DateTime, ngayKetThuc, conpk);
                }

                TaiDanhSachNhanVien();
                XtraMessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem nhân viên đã được chọn chưa
                if (maNhanVienDaChon <= 0)
                {
                    throw new ArgumentException("Vui lòng chọn nhân viên để xóa.");
                }

                // Xác nhận hành động xóa
                if (XtraMessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này? Tất cả tỷ lệ chiết khấu liên quan sẽ bị xóa.",
                                        "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return; // Người dùng hủy hành động xóa
                }

                // Gọi phương thức xóa nhân viên
                bll.XoaNhanVienBanHang(maNhanVienDaChon, conpk);

                // Làm mới danh sách nhân viên
                TaiDanhSachNhanVien();

                // Hiển thị thông báo thành công
                XtraMessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa các trường nhập
                txtHoTen.Text = "";
                txtEmail.Text = "";
                txtDienThoai.Text = "";
                txtTyLe.Text = "";
                dtpNgayBatDau.DateTime = DateTime.Today;
                dtpNgayKetThuc.DateTime = DateTime.Today;
                maNhanVienDaChon = 0;
            }
            catch (ArgumentException ex)
            {
                // Xử lý lỗi do người dùng (ví dụ: chưa chọn nhân viên)
                XtraMessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi hệ thống (ví dụ: lỗi cơ sở dữ liệu)
                XtraMessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }     
        } 
    }
}