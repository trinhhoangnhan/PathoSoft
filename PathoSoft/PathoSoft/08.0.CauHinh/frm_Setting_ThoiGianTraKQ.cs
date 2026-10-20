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
    public partial class frm_Setting_ThoiGianTraKQ : DevExpress.XtraEditors.XtraForm
    {
        public frm_Setting_ThoiGianTraKQ()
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
        private void frm_ThoiGianTraKQ_Load(object sender, EventArgs e)
        {
            CnPKham();

            
            txtSoNgay.Text = "";
            txtGhiChu.Text = "";
            datTu.EditValue = DateTime.Now;
            datDen.EditValue = DateTime.Now;
            graTinhTrang.EditValue = 1;
            lblFlatDaCo.Text = "0";

            comDichVu.Properties.DataSource = GetThongTinSearchBUS.GetDMDichVu(conpk);

            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            //comDSDoiTac.EditValue = 100;


            grdDSDV.DataSource = GetThongTinSearchBUS.GetSetting_SONGAYTRAKQ_LAME(Uit.it_Parse.ToInteger(comDSDoiTac.EditValue), conpk);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblFlatDaCo.Text == "1")
                {
                    MessageBox.Show("ĐV gửi mẫu này đã tồn tại không thêm mới được!");
                }
                else
                {
                    string sql = "\nINSERT INTO dbo.GPB_Setting_SONGAYTRAKQ_LAME"
                                + "\n           (DVuCode            "
                                + "\n           ,[IDDoiTac]         "
                                + "\n           ,[SoNgayTraKQ]           "
                                + "\n           ,[BatDau]           "
                                + "\n           ,[KetThuc]          "
                                + "\n           ,[ApDung]           "
                                + "\n           ,[GhiChu]          )"
                                + "\n     VALUES                    "
                                + "\n           (@DVuCode           "
                                + "\n           ,@IDDoiTac          "
                                + "\n           ,@SoNgayTraKQ            "
                                + "\n           ,@BatDau            "
                                + "\n           ,@KetThuc           "                              
                                + "\n           ,@ApDung            "
                                + "\n           ,@GhiChu          ) ";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                        Ma_Param.Value = comDichVu.EditValue.ToString();

                        var IDDoiTac_Param = new SqlParameter("IDDoiTac", SqlDbType.Int);
                        IDDoiTac_Param.Value = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                        var SoNgayTraKQ_Param = new SqlParameter("SoNgayTraKQ", SqlDbType.Int);
                        SoNgayTraKQ_Param.Value = Uit.it_Parse.ToInteger(txtSoNgay.Text);

                        var Tu_Param = new SqlParameter("BatDau", SqlDbType.DateTime);
                        Tu_Param.Value = Uit.it_Parse.ToDateTime(datTu.EditValue);

                        var Den_Param = new SqlParameter("KetThuc", SqlDbType.DateTime);
                        Den_Param.Value = Uit.it_Parse.ToDateTime(datDen.EditValue);

                        var ApDung_Param = new SqlParameter("ApDung", SqlDbType.SmallInt);
                        ApDung_Param.Value = Uit.it_Parse.ToInteger(graTinhTrang.EditValue);

                        var GhiChu_Param = new SqlParameter("GhiChu", SqlDbType.NVarChar);
                        GhiChu_Param.Value = txtGhiChu.Text.ToString();

                        cmd.Parameters.Add(Ma_Param);
                        cmd.Parameters.Add(IDDoiTac_Param);
                        cmd.Parameters.Add(SoNgayTraKQ_Param);
                        cmd.Parameters.Add(Tu_Param);
                        cmd.Parameters.Add(Den_Param);
                        cmd.Parameters.Add(ApDung_Param);
                        cmd.Parameters.Add(GhiChu_Param);

                        var results = cmd.ExecuteNonQuery();

                        if (results == 1)
                        {
                            MessageBox.Show("Thêm biểu setting số ngày trả kết quả thành công!");
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm được biểu setting số ngày trả kết quả đã chọn");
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
        private void btnXoa_Click(object sender, EventArgs e)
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
                        MessageBox.Show("ĐV gửi mẫu này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "update [dbo].[GPB_Setting_SONGAYTRAKQ_LAME]"
                                    + "\n SET [ApDung] = 0 , CDateDel = getdate(), CHostDel = host_name()"
                                    + "\n WHERE DVuCode = @DVuCode and IDDoiTac = @IDDoiTac and IDCHKLame = @IDCHKLame";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                            Ma_Param.Value = comDichVu.EditValue.ToString();

                            var IDDoiTac_Param = new SqlParameter("IDDoiTac", SqlDbType.Int);
                            IDDoiTac_Param.Value = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                            var IDCHKLame_Param = new SqlParameter("IDCHKLame", SqlDbType.Int);
                            IDCHKLame_Param.Value = Uit.it_Parse.ToInteger(lblIDCHKLame.Text);

                          
                            cmd.Parameters.Add(Ma_Param);
                            cmd.Parameters.Add(IDDoiTac_Param);
                            cmd.Parameters.Add(IDCHKLame_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Xoá DV thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Xoá được dịch vụ đang chọn!");
                            }
                        }
                    }
                   
               }
               catch (System.Exception ex)
               {
               	
               }
               
           }
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            if (dr != null)
            {
                try
                {
                    if (lblFlatDaCo.Text == "0")
                    {
                        MessageBox.Show("ĐV này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "\nUPDATE [dbo].[GPB_Setting_SONGAYTRAKQ_LAME]"
                                     + "\n   SET [SoNgayTraKQ] = @SoNgayTraKQ, BatDau = @BatDau, KetThuc = @KetThuc, GhiChu=@GhiChu, ApDung =@ApDung , CDateUpd=getdate(), CHostUpd =host_name() "
                                     + "\n WHERE DVuCode = @DVuCode and IDDoiTac = @IDDoiTac and IDCHKLame = @IDCHKLame";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                            Ma_Param.Value = comDichVu.EditValue.ToString();

                            var IDDoiTac_Param = new SqlParameter("IDDoiTac", SqlDbType.Int);
                            IDDoiTac_Param.Value = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                            var IDCHKLame_Param = new SqlParameter("IDCHKLame", SqlDbType.Int);
                            IDCHKLame_Param.Value = Uit.it_Parse.ToInteger(lblIDCHKLame.Text);

                            var SoNgayTraKQ_Param = new SqlParameter("SoNgayTraKQ", SqlDbType.Int);
                            SoNgayTraKQ_Param.Value = Uit.it_Parse.ToInteger(txtSoNgay.Text);

                            var Tu_Param = new SqlParameter("BatDau", SqlDbType.DateTime);
                            Tu_Param.Value = Uit.it_Parse.ToDateTime(datTu.EditValue);

                            var Den_Param = new SqlParameter("KetThuc", SqlDbType.DateTime);
                            Den_Param.Value = Uit.it_Parse.ToDateTime(datDen.EditValue);

                            var ApDung_Param = new SqlParameter("ApDung", SqlDbType.SmallInt);
                            ApDung_Param.Value = Uit.it_Parse.ToInteger(graTinhTrang.EditValue);

                            var GhiChu_Param = new SqlParameter("GhiChu", SqlDbType.NVarChar);
                            GhiChu_Param.Value = txtGhiChu.Text.ToString();

                            cmd.Parameters.Add(Ma_Param);
                            cmd.Parameters.Add(IDDoiTac_Param);
                            cmd.Parameters.Add(IDCHKLame_Param);
                            cmd.Parameters.Add(SoNgayTraKQ_Param);
                            cmd.Parameters.Add(Tu_Param);
                            cmd.Parameters.Add(Den_Param);
                            cmd.Parameters.Add(ApDung_Param);
                            cmd.Parameters.Add(GhiChu_Param);
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Cập nhật thông tin thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật thông tin!");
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
                comDSDoiTac.EditValue   = Uit.it_Parse.ToInteger(dr["IDDoiTac"].ToString());
                comDichVu.EditValue     = dr["DVuCode"].ToString();
                txtSoNgay.Text          = Uit.it_Parse.ToInteger(dr["SoNgayTraKQ"]).ToString("#");
                datTu.EditValue         = Uit.it_Parse.ToDateTime(dr["BatDau"]);
                datDen.EditValue        = Uit.it_Parse.ToDateTime(dr["KetThuc"]);
                graTinhTrang.EditValue  = Uit.it_Parse.ToInteger(dr["ApDung"]);
                txtGhiChu.Text          = dr["GhiChu"].ToString();
                lblIDCHKLame.Text           = dr["IDCHKLame"].ToString();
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
            frm_ThoiGianTraKQ_Load(sender, e);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
            saveFileDialog.FileName = "setting-theo-doi-lame-" + comDSDoiTac.Text + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                grdDSDV.ExportToXlsx(saveFileDialog.FileName);
                MessageBox.Show("File Excel đã được xuất thành công!", "Thông báo");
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
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {               
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comDSDoiTac_EditValueChanged(object sender, EventArgs e)
        {
            int IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
            grdDSDV.DataSource = GetThongTinSearchBUS.GetSetting_SONGAYTRAKQ_LAME(IDDoiTac, conpk);
            lblFlatDaCo.Text = "0"; 
        }

        private void comDichVu_EditValueChanged(object sender, EventArgs e)
        {
            lblFlatDaCo.Text = "0";
        }
    }
}
