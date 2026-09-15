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
    public partial class frm_ThemPPMo : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemPPMo()
        {
            InitializeComponent();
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

            DataTable dtPPMO = GetThongTinSearchBUS.SearchPPMo(conpk);
            grdDSDV.DataSource = null;
            if(dtPPMO!=null)
                if (dtPPMO.Rows.Count > 0)
                {
                    grdDSDV.DataSource = dtPPMO;
                }
            txtMa.Text = "";
            txtTen.Text = "";
            lblFlatDaCo.Text = "0";
        }

        private bool CheckPreSave()
        {
            bool RsCheck = true;
            string MaDV = txtMa.Text.Trim();
            if (string.IsNullOrEmpty(MaDV))
            {
                MessageBox.Show("Trường mã phương pháp mỗ không được để trống.");
                return false;
            }
            string TenDonVi = txtTen.Text.Trim();

            if (TenDonVi.Length < 10)
            {
                MessageBox.Show("Tên phương pháp mỗ phải có ít nhất 10 ký tự.");
                return false;
            }
           
            return RsCheck;

        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckPreSave() == false)
                {
                    return;
                }
                if (lblFlatDaCo.Text == "1")
                {
                    MessageBox.Show("ĐV gửi mẫu này đã tồn tại không thêm mới được!");
                }
                else
                {
                    string sql = "\nINSERT INTO dbo.utb_DM_PPMo"
                                + "\n           (MaSo              "
                                + "\n           ,TenPhuongPhapMo )          "                            
                                + "\n     VALUES                    "
                                + "\n           (@MaSo             "
                                + "\n           ,@TenPhuongPhapMo          )";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var Ma_Param = new SqlParameter("MaSo", SqlDbType.VarChar);
                        Ma_Param.Value = txtMa.Text.ToString().ToUpper();

                        var Ten_Param = new SqlParameter("TenPhuongPhapMo", SqlDbType.NVarChar);
                        Ten_Param.Value = txtTen.Text.ToString().ToUpperInvariant(); ;

                        cmd.Parameters.Add(Ma_Param);
                        cmd.Parameters.Add(Ten_Param);
                        var results = cmd.ExecuteNonQuery();

                        if (results == 1)
                        {
                            MessageBox.Show("Thêm Phương pháp mổ thành công!");
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm Phương pháp mổ được!");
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
                        MessageBox.Show("PP mổ này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "update [dbo].[utb_DM_PPMo] SET [TinhTrang] =1 WHERE MaSo = @MaSo";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("MaSo", SqlDbType.VarChar);
                            Ma_Param.Value = txtMa.Text.ToString().ToUpper();
                          
                            cmd.Parameters.Add(Ma_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Xoá PP mổ thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Xoá được PP mổ đang chọn!");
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
                        MessageBox.Show("PP mổ này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "\nUPDATE [dbo].[utb_DM_PPMo]"
                                     + "\n   SET [TenPhuongPhapMo] = @TenPhuongPhapMo "
                                     + "\n WHERE [MaSo] = @MaSo       ";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("MaSo", SqlDbType.VarChar);
                            Ma_Param.Value = txtMa.Text.ToString().ToUpper();

                            var Ten_Param = new SqlParameter("TenPhuongPhapMo", SqlDbType.NVarChar);
                            Ten_Param.Value = txtTen.Text.ToString().ToUpperInvariant(); ;

                            cmd.Parameters.Add(Ma_Param);
                            cmd.Parameters.Add(Ten_Param);
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Cập nhật thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật được");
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
            dr = gvDSDV.GetFocusedDataRow();
            if (dr != null)
            {
                txtMa.Text = dr["MaSo"].ToString();
                txtTen.Text = dr["TenPhuongPhapMo"].ToString();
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
            System.Windows.Forms.SaveFileDialog saveFileDialog1;
            DataTable dt = (DataTable)grdDSDV.DataSource;

            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            DialogResult dr = saveFileDialog1.ShowDialog();
            if (dr == DialogResult.OK)
            
                saveFileDialog1.Filter = "All files (*.*) | *.xlsx";
                string path = saveFileDialog1.FileName;
               
                grdDSDV.ExportToXlsx(path);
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
                txtMa.Enabled = true;
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                txtMa.Enabled = false;
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        } 
    }
}