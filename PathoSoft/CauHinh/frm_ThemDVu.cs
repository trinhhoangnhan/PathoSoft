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
using DTO;

namespace PathoSoft
{
    public partial class frm_ThemDVu : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemDVu()
        {
            InitializeComponent();
            KhoiTaoNutDongBoHIS();
        }

        private SimpleButton btnDongBoHIS;

        private void KhoiTaoNutDongBoHIS()
        {
            btnDongBoHIS = new SimpleButton();
            btnDongBoHIS.Name = "btnDongBoHIS";
            btnDongBoHIS.Text = "Đồng bộ HIS";
            btnDongBoHIS.Location = new Point(795, 145);
            btnDongBoHIS.Size = new Size(140, 47);
            btnDongBoHIS.Anchor = AnchorStyles.Top;
            btnDongBoHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            btnDongBoHIS.Click += btnDongBoHIS_Click;
            panelControl1.Controls.Add(btnDongBoHIS);
        }

        private void btnDongBoHIS_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Đồng bộ danh mục dịch vụ từ HIS?\r\n" +
                    "Dịch vụ chưa có giá sẽ được tạo giá 0 cho đối tác 100.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                CnPKham();
                HISSyncResultDTO result = HISIntegrationBUS.DongBoDichVu(conpk);
                btnRefet_Click(sender, e);
                XtraMessageBox.Show(result.ToString(), "Đồng bộ dịch vụ HIS");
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

            grdDSDV.DataSource = GetThongTinSearchBUS.GetDMDichVu(conpk);
            comDDCoDinh.Properties.DataSource = GetThongTinSearchBUS.GetMDDungDichCD(conpk);
            comLoaiDvu.Properties.DataSource = GetThongTinSearchBUS.GetAllLoai(conpk);

            txtMaDV.Text = "";
            txtTenDVu.Text = "";
            lblFlatDaCo.Text = "0";
        }


        private bool CheckPreSave()
        {
            bool RsCheck = true;
            string dvucode = txtMaDV.Text.Trim();
            if (string.IsNullOrEmpty(dvucode))
            {
                MessageBox.Show("Trường mã dịch vụ không được để trống.");
                return false;
            }
            string tenDichVu = txtTenDVu.Text.Trim();

            if (tenDichVu.Length < 10)
            {
                MessageBox.Show("Tên dịch vụ phải có ít nhất 10 ký tự.");
                return false;
            }
            if (comLoaiDvu.EditValue == null || string.IsNullOrEmpty(comLoaiDvu.EditValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn Loại dịch vụ.");
                comLoaiDvu.Focus();
                return false;
            }

            if (comDDCoDinh.EditValue == null || string.IsNullOrEmpty(comDDCoDinh.EditValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn Dung dịch cố định.");
                comDDCoDinh.Focus();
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
                    string sql = "\nINSERT INTO dbo.GPB_DICHVU"
                                + "\n           (DVuCode                "
                                + "\n           ,TenDVu                 "
                                + "\n           ,TenDV_Short            "
                                + "\n           ,IDLoaiDVu              "
                                + "\n           ,IDDDCoDinh )           "          
                                + "\n     VALUES                        "
                                + "\n           (@DVuCode               "
                                + "\n           ,@TenDVu                "
                                + "\n           ,@TenDV_Short           "
                                + "\n           ,@IDLoaiDVu             "
                                + "\n           ,@IDDDCoDinh          ) ";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                        Ma_Param.Value = txtMaDV.Text.ToString().ToUpper();

                        var Ten_Param = new SqlParameter("TenDVu", SqlDbType.NVarChar);
                        Ten_Param.Value = txtTenDVu.Text.ToString().ToUpperInvariant();

                        var TenDV_Short_Param = new SqlParameter("TenDV_Short", SqlDbType.NVarChar);
                        TenDV_Short_Param.Value = txtTenDvuShort.Text.ToString().ToUpperInvariant();

                        var DDCoDinh_Param = new SqlParameter("IDDDCoDinh", SqlDbType.Int);
                        DDCoDinh_Param.Value = Uit.it_Parse.ToInteger(comDDCoDinh.EditValue);

                        var IDLoaiDVu_Param = new SqlParameter("IDLoaiDVu", SqlDbType.Int);
                        IDLoaiDVu_Param.Value = Uit.it_Parse.ToInteger(comLoaiDvu.EditValue);

                        cmd.Parameters.Add(Ma_Param);
                        cmd.Parameters.Add(Ten_Param);
                        cmd.Parameters.Add(TenDV_Short_Param);
                        cmd.Parameters.Add(DDCoDinh_Param);
                        cmd.Parameters.Add(IDLoaiDVu_Param);

                        var results = cmd.ExecuteNonQuery();

                        if (results == 1)
                        {
                            var dto = new PhanLoaiDVUDTO
                            {
                                DvuCode = txtMaDV.Text.Trim(),
                                IDLoai = int.Parse(comLoaiDvu.EditValue.ToString())
                            };

                            if (GetThongTinSearchBUS.InsertPhanLoaiDV(dto,conpk))
                            {
                                MessageBox.Show("Thêm đơn vị gửi mẫu thành công!");
                            }
                            else
                            {
                                MessageBox.Show("Thêm phân loại dịch vụ thất bại!");
                            }
                            
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm được ĐV gửi mẫu!");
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
                        MessageBox.Show("ĐV gửi mẫu này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string dvucode = txtMaDV.Text.Trim();

                        string sql = "update [dbo].[GPB_DICHVU] SET xoa =1 WHERE DVuCode = @DVuCode";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                            Ma_Param.Value = txtMaDV.Text.ToString().ToUpper();
                          
                            cmd.Parameters.Add(Ma_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                if (GetThongTinSearchBUS.DeletePhanLoaiDV(dvucode,conpk))
                                {
                                    MessageBox.Show("Xoá DV thành công!");
                                }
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

        private void simSA_Click(object sender, EventArgs e)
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
                        string sql = "\nUPDATE [dbo].[GPB_DICHVU]           "
                                     + "\n   SET [TenDVu]       = @TenDVu         "
                                     + "\n   , [TenDV_Short]    = @TenDV_Short   "
                                     + "\n   , [IDDDCoDinh]     = @IDDDCoDinh   "
                                     + "\n   , [IDLoaiDVu]      = @IDLoaiDVu     "
                                     + "\n WHERE [DVuCode]      = @DVuCode       ";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var Ma_Param = new SqlParameter("DVuCode", SqlDbType.VarChar);
                            Ma_Param.Value = txtMaDV.Text.ToString().ToUpper();

                            var TenDV_Short_Param = new SqlParameter("TenDV_Short", SqlDbType.NVarChar);
                            TenDV_Short_Param.Value = txtTenDvuShort.Text.ToString().ToUpperInvariant();

                            var Ten_Param = new SqlParameter("TenDVu", SqlDbType.NVarChar);
                            Ten_Param.Value = txtTenDVu.Text.ToString().ToUpperInvariant();

                            var DDCoDinh_Param = new SqlParameter("IDDDCoDinh", SqlDbType.Int);
                            DDCoDinh_Param.Value = Uit.it_Parse.ToInteger(comDDCoDinh.EditValue);


                            var IDLoaiDVu_Param = new SqlParameter("IDLoaiDVu", SqlDbType.Int);
                            IDLoaiDVu_Param.Value = Uit.it_Parse.ToInteger(comLoaiDvu.EditValue);

                            cmd.Parameters.Add(Ma_Param);
                            cmd.Parameters.Add(Ten_Param);
                            cmd.Parameters.Add(TenDV_Short_Param);
                            cmd.Parameters.Add(DDCoDinh_Param);
                            cmd.Parameters.Add(IDLoaiDVu_Param);

                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                var dto = new PhanLoaiDVUDTO
                                {
                                    DvuCode = txtMaDV.Text.Trim(),
                                    IDLoai = int.Parse(comLoaiDvu.EditValue.ToString())
                                };

                                if (GetThongTinSearchBUS.UpdatePhanLoaiDV(dto,conpk))
                                {
                                    MessageBox.Show("Cập nhật thông tin ĐV thành công!");
                                }
                                else
                                {
                                    MessageBox.Show("Cập nhật phân loại dịch vụ thất bại!");
                                }
                                
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật thông tin ĐV!");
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
                txtMaDV.Text = dr["DVuCode"].ToString();
                txtTenDVu.Text = dr["TenDVuFull"].ToString();
                txtTenDvuShort.Text = dr["TenDVu"].ToString();
                comDDCoDinh.EditValue = Uit.it_Parse.ToInteger(dr["IDDDCoDinh"].ToString());
                comLoaiDvu.EditValue = Uit.it_Parse.ToInteger(dr["IDLoaiDVu"].ToString());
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
                txtMaDV.Enabled = true;
                btnThem.Enabled = true;
                btnUpd.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                txtMaDV.Enabled = false;
                btnThem.Enabled = false;
                btnUpd.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void txtTenDVu_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = new TextEdit();
            txt = (TextEdit)sender;
            txtTenDvuShort.Text = txt.Text;
        } 
    }
}
