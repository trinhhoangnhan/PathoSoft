using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PathoSoft
{
    public partial class frmPopupChiTietPhieuPR : XtraForm
    {
        private string _strConnectPK;
        private SqlConnection conpk;
        public frmPopupChiTietPhieuPR(DataRow phieuRow, string strConnectPK)
        {
            InitializeComponent();
            _strConnectPK = strConnectPK;
            LoadPhieuInfo(phieuRow);
            LoadChiTietPhieu(phieuRow);
        }

        private void LoadPhieuInfo(DataRow row)
        {
            if (row == null) return;
            txtMahieu.Text = row["MaPhieuDeXuat"].ToString();
            txtMoTa.Text = row["MoTa"].ToString();
            txtGhiChu.Text = row["GhiChu"].ToString();
            txtTrangThai.Text = row.Table.Columns.Contains("TrangThaiText") ? row["TrangThaiText"].ToString() : row["TrangThai"].ToString();
            if (row.Table.Columns.Contains("ThoiGianNhanHang") && row["ThoiGianNhanHang"] != DBNull.Value)
                dtptgMuonNhan.EditValue = Convert.ToDateTime(row["ThoiGianNhanHang"]);
            else
                dtptgMuonNhan.EditValue = null;
        }

        private void LoadChiTietPhieu(DataRow row)
        {
            if (row == null) return;
            string maPhieu = row["MaPhieuDeXuat"].ToString();
            try
            {
                using (conpk = new SqlConnection(_strConnectPK))
                {
                    conpk.Open();
                    using (SqlCommand cmd = new SqlCommand("USP_HC_LayChiTietPhieuDeXuat", conpk))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieu);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dtCT = new DataTable();
                        da.Fill(dtCT);
                        gridDSHangHoa.DataSource = dtCT;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy chi tiết phiếu đề xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
