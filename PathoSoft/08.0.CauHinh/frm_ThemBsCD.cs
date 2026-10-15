// File: PathoSoft/08.0.CauHinh/frm_ThemBsCD.cs
// Version: v2026.10.10.9
// Updated: 2026-10-10
// Changes: Show final signature image counts and a bounded error list; log every skipped image without interrupting the batch.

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
using PathoSoft.Infrastructure;

namespace PathoSoft
{
    public partial class frm_ThemBsCD : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemBsCD()
        {
            InitializeComponent();
        }

        private void btnDongBoHIS_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Đồng bộ danh mục bác sĩ từ HIS vào PathoSoft?\r\n" +
                    "Chỉ dữ liệu có trạng thái \"Đang sử dụng\" được đồng bộ.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                CnPKham();
                DTO.HISSyncResultDTO result;
                using (SqlConnection conHis = DTO.HISDatabase.OpenConnection())
                {
                    DTO.DigitalSignatureConfigurationDTO configuration =
                        DigitalSignatureBUS.GetConfiguration(DTO.UserDTO.LoginName, conpk);
                    result = HISIntegrationBUS.DongBoBacSi(conHis, conpk,
                        item => SignedPdfStorage.SaveDoctorSignatureImage(
                            item.NhanVienHinhChuKyBase64, item.MaBacSi,
                            configuration.SignedPdfRootPath,
                            configuration.FileShareUserName, configuration.FileSharePassword));
                }
                foreach (string imageError in result.LoiHinhChuKy)
                    Logger.Warn("Đồng bộ ảnh chữ ký bác sĩ HIS: " + imageError);
                btnRefet_Click(sender, e);
                string message = result.ToString();
                if (result.LoiHinhChuKy.Count > 0)
                {
                    int displayedErrors = Math.Min(10, result.LoiHinhChuKy.Count);
                    message += "\r\n\r\nCác ảnh đã bỏ qua:\r\n" +
                        string.Join("\r\n", result.LoiHinhChuKy.GetRange(0, displayedErrors));
                    if (displayedErrors < result.LoiHinhChuKy.Count)
                        message += "\r\n... còn " + (result.LoiHinhChuKy.Count - displayedErrors) + " ảnh lỗi.";
                    message += "\r\nThông tin danh mục bác sĩ vẫn được đồng bộ. Chi tiết lỗi ảnh xem log ứng dụng.";
                }
                XtraMessageBox.Show(message, "Đồng bộ bác sĩ HIS", MessageBoxButtons.OK,
                    result.LoiHinhChuKy.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Lỗi đồng bộ HIS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnThemNhanVienHIS_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Thêm/cập nhật GPB_DM_NHANVIEN từ danh mục bác sĩ HIS?\r\n" +
                    "Chỉ bác sĩ có trạng thái \"Đang sử dụng\" được xử lý.",
                    "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                CnPKham();
                DTO.HISSyncResultDTO result;
                using (SqlConnection conHis = DTO.HISDatabase.OpenConnection())
                {
                    result = HISIntegrationBUS.DongBoNhanVienTuBacSi(
                        conHis, conpk);
                }

                XtraMessageBox.Show(string.Format(
                        "Đã xử lý {0} bác sĩ HIS. Thêm mới: {1}; cập nhật: {2}; " +
                        "bỏ qua do thiếu dữ liệu hoặc mã dài quá 10 ký tự: {3}.",
                        result.TongSo, result.ThemMoi,
                        result.CapNhat, result.BoQua),
                    "Thêm nhân viên nhận mẫu", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Lỗi thêm nhân viên từ HIS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public static string _strConnectPK;
        SqlConnection conpk;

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
        private void frm_VietTat_Load(object sender, EventArgs e)
        {
            CnPKham();
            grdDSBS.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
            txtHoTenBS.Text = "";
            txtMaBS.Text = "";
            lblFlatDaCo.Text = "0";
        }

        bool CheckExitsKey(string Key)
        {
            DataTable dt = (DataTable)grdDSBS.DataSource;
            
            var rs = from row in dt.AsEnumerable()
                     where row["ChuTat"].ToString().Trim().CompareTo(Key)==0
                    select row;
            //var query = dt.AsEnumerable();

            //query = query.Where(r => ((string)r["ChuTat"]).Contains(Key));

            //var queryFinal = from q in query
            //                 select new {FullName = q.Field<string>("ChuTat")};
            //string s = queryFinal.ToString();
            int numrow = 0;
            DataView view = rs.AsDataView();
            
            if (view.Count >0)
            {
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {

                string MaBS = txtMaBS.Text.Trim();
                if (string.IsNullOrEmpty(MaBS))
                {
                    MessageBox.Show("Trường mã bác sĩ không được để trống.");
                    return;
                }
                string tenbs = txtHoTenBS.Text.Trim();

                if (tenbs.Length < 10)
                {
                    MessageBox.Show("Tên bác sĩ phải có ít nhất 10 ký tự.");
                    return;
                }
                if (lblFlatDaCo.Text == "1")
                {
                    MessageBox.Show("Bác sĩ này đã tồn tại không thêm mới được!");
                }
                else
                {
                    string sql = "\nINSERT INTO dbo.utb_DM_BacSi_BV"
                                + "\n           (MaBSi              "
                                + "\n           ,TenBacSi           "
                                + "\n           ,TinhTrang)         "
                                + "\n     VALUES                    "
                                + "\n           (@MaBSi             "
                                + "\n           ,@TenBacSi          "
                                + "\n           ,0)                 ";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var MaBS_Param = new SqlParameter("MaBSi", SqlDbType.NVarChar);
                        MaBS_Param.Value = txtMaBS.Text.ToString().ToUpper();
                        var HoaTen_Param = new SqlParameter("TenBacSi", SqlDbType.NVarChar);
                        HoaTen_Param.Value = txtHoTenBS.Text.ToString().ToUpperInvariant(); ;

                        cmd.Parameters.Add(MaBS_Param);
                        cmd.Parameters.Add(HoaTen_Param);
                        var results = cmd.ExecuteNonQuery();

                        if (results == 1)
                        {
                            MessageBox.Show("Thêm bác sĩ thành công!");
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm được bác sĩ!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }
        //Xóa
        private void simXA_Click(object sender, EventArgs e)
        {
            DialogResult rs = XtraMessageBox.Show(
                                 "Bạn có chắc là muốn xóa nội dung này không",
                                  "Xóa", MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Warning);
           if (rs == DialogResult.Yes)
           {
               try
               {
                   if (lblFlatDaCo.Text == "0")
                    {
                        MessageBox.Show("Bác sĩ này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "DELETE FROM [dbo].[utb_DM_BacSi_BV] WHERE MaBSi = @MaBSi";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaBS_Param = new SqlParameter("MaBSi", SqlDbType.NVarChar);
                            MaBS_Param.Value = txtMaBS.Text.ToString().ToUpper();
                          
                            cmd.Parameters.Add(MaBS_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Xoá bác sĩ thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Xoá được bác sĩ!");
                            }
                        }
                    }
                   
               }
               catch (System.Exception ex)
               {
               	
               }
               
           }
        }

        private void simSA_Click(object sender, EventArgs e)
        {
            if (dr != null)
            {
                try
                {
                    if (lblFlatDaCo.Text == "0")
                    {
                        MessageBox.Show("Bác sĩ này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "\nUPDATE [dbo].[utb_DM_BacSi_BV]"
                                     + "\n   SET [TenBacSi] = @TenBacSi "
                                     + "\n WHERE [MaBSi] = @MaBSi       ";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaBS_Param = new SqlParameter("MaBSi", SqlDbType.NVarChar);
                            MaBS_Param.Value = txtMaBS.Text.ToString().ToUpper();
                            var HoaTen_Param = new SqlParameter("TenBacSi", SqlDbType.NVarChar);
                            HoaTen_Param.Value = txtHoTenBS.Text.ToString().ToUpperInvariant(); ;

                            cmd.Parameters.Add(MaBS_Param);
                            cmd.Parameters.Add(HoaTen_Param);
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Cập nhật thông tin bác sĩ thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật thông tin bác sĩ!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message);
                }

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

        private void grdVietTat_Click(object sender, EventArgs e)
        {
            dr = gvDSBS.GetFocusedDataRow();
            if (dr != null)
            {
                txtMaBS.Text = dr["MaBSi"].ToString();
                txtHoTenBS.Text = dr["HoTen"].ToString();
                lblFlatDaCo.Text = "1";
            }
            else
            {
                lblFlatDaCo.Text = "0";
            }
        }

        private void gvVietTat_CustomDrawRowIndicator(object sender, DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnRefet_Click(object sender, EventArgs e)
        {
            frm_VietTat_Load(sender, e);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)grdDSBS.DataSource;
            DialogResult dr = saveFileDialog1.ShowDialog();
            string path = "";
            if (dr == DialogResult.OK)
            {
                path = saveFileDialog1.FileName;

                grdDSBS.ExportToXlsx(path);
                Process.Start(path);
            }  
                
                
        }

        private void frm_ThemBsCD_FormClosing(object sender, FormClosingEventArgs e)
        {
            conpk.Close();
        }

        private void lblFlatDaCo_TextChanged(object sender, EventArgs e)
        {
            LabelControl lbl = sender as LabelControl;
            if (lbl == null) return;
            if (lbl.Text == "0")
            {
                txtMaBS.Enabled = true;
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                txtMaBS.Enabled = false;
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        } 
    }
}
