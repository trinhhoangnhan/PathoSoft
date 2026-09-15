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
    public partial class frm_ThemDVGui : DevExpress.XtraEditors.XtraForm
    {
        public frm_ThemDVGui()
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
            btnDongBoHIS.Location = new Point(805, 92);
            btnDongBoHIS.Size = new Size(140, 47);
            btnDongBoHIS.Anchor = AnchorStyles.Top;
            btnDongBoHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            btnDongBoHIS.Click += btnDongBoHIS_Click;
            panelControl1.Controls.Add(btnDongBoHIS);
        }

        private void btnDongBoHIS_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Đồng bộ danh mục khoa/phòng HIS vào đơn vị gửi mẫu?\r\n" +
                    "Dữ liệu đồng bộ dùng Loại đơn vị = 102 và Đối tác = 100.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                CnPKham();
                DTO.HISSyncResultDTO result = HISIntegrationBUS.DongBoKhoaPhong(conpk);
                btnRefet_Click(sender, e);
                XtraMessageBox.Show(result.ToString(), "Đồng bộ khoa/phòng HIS");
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
        private void frm_ThemDonVi_Load(object sender, EventArgs e)
        {
            CnPKham();
            
            grdDSDV.DataSource = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);

            comDSDoiTac.EditValue = 100;
            txtTenDonVi.Text = "";
            txtMaDV.Text = "";
            lblFlatDaCo.Text = "0";

            DataTable table = new DataTable();
            table.Columns.Add("Value", typeof(int));
            table.Columns.Add("DisplayText", typeof(string));

            table.Rows.Add(100, "Đơn vị gửi mẫu");
            table.Rows.Add(101, "Đơn vị chỉ định");
            table.Rows.Add(102, "Cả hai");

            comLoaiDonVi.Properties.DataSource = table;
            comLoaiDonVi.Properties.DisplayMember = "DisplayText";
            comLoaiDonVi.Properties.ValueMember = "Value";
        }

        bool CheckExitsKey(string Key)
        {
            DataTable dt = (DataTable)grdDSDV.DataSource;
            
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

        private bool CheckPreSave()
        {
            bool RsCheck = true;
            string MaDV = txtMaDV.Text.Trim();
            if (string.IsNullOrEmpty(MaDV))
            {
                MessageBox.Show("Trường mã đơn vị không được để trống.");
                return false;
            }
            string TenDonVi = txtTenDonVi.Text.Trim();

            if (TenDonVi.Length < 10)
            {
                MessageBox.Show("Tên đơn vị phải có ít nhất 10 ký tự.");
                return false;
            }
            if (comLoaiDonVi.EditValue == null || string.IsNullOrEmpty(comLoaiDonVi.EditValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn Loại đơn vị.");
                comLoaiDonVi.Focus();
                return false;
            }

            if (comDSDoiTac.EditValue == null || string.IsNullOrEmpty(comDSDoiTac.EditValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn đối tác.");
                comDSDoiTac.Focus();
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
                    string sql = "\nINSERT INTO dbo.GPB_DVGUIMAU"
                                + "\n           (MaDonVi            "
                                + "\n           ,TenDonVi           "
                                + "\n           ,LoaiDV             "
                                + "\n           ,IDDoiTac           "
                                + "\n           ,NgungSD)           "
                                + "\n     VALUES                    "
                                + "\n           (@MaDonVi           "
                                + "\n           ,@TenDonVi          "
                                + "\n           ,@LoaiDV                  "
                                + "\n           ,@IDDoiTac                  "
                                + "\n           ,0)                 ";

                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
                    {
                        var MaBS_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                        MaBS_Param.Value = txtMaDV.Text.ToString().ToUpper();

                        var HoaTen_Param = new SqlParameter("TenDonVi", SqlDbType.NVarChar);
                        HoaTen_Param.Value = txtTenDonVi.Text.ToString().ToUpperInvariant(); 

                        var LoaiDV_Param = new SqlParameter("LoaiDV", SqlDbType.Int);
                        LoaiDV_Param.Value = Uit.it_Parse.ToInteger(comLoaiDonVi.EditValue);

                        var IDDoiTac_Param = new SqlParameter("IDDoiTac", SqlDbType.Int);
                        IDDoiTac_Param.Value = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                        cmd.Parameters.Add(MaBS_Param);
                        cmd.Parameters.Add(HoaTen_Param);
                        cmd.Parameters.Add(LoaiDV_Param);
                        cmd.Parameters.Add(IDDoiTac_Param);

                        var results = cmd.ExecuteNonQuery();
                        if (results == 1)
                        {
                            MessageBox.Show("Thêm đơn vị thành công!");
                            btnRefet_Click(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không thêm được đơn vị!");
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
                        MessageBox.Show("Đơn vị gửi mẫu này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "DELETE FROM [dbo].[GPB_DVGUIMAU] WHERE MaDonVi = @MaDonVi";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaBS_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                            MaBS_Param.Value = txtMaDV.Text.ToString().ToUpper();
                          
                            cmd.Parameters.Add(MaBS_Param);
                           
                            var results = cmd.ExecuteNonQuery();

                            if (results == 1)
                            {
                                MessageBox.Show("Xoá đơn vị thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Xoá được đơn vị!");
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
                        MessageBox.Show("Đơn vị này chưa tồn tại nên không cập nhật được!");
                    }
                    else
                    {
                        string sql = "\nUPDATE [dbo].[GPB_DVGUIMAU]"
                                     + "\n   SET [TenDonVi] = @TenDonVi     "
                                     + "\n , [LoaiDV]       = @LoaiDV       "
                                     + "\n , [IDDoiTac]     = @IDDoiTac     "
                                     + "\n WHERE [MaDonVi]  = @MaDonVi      ";

                        using (SqlCommand cmd = new SqlCommand(sql, conpk))
                        {
                            var MaDV_Param = new SqlParameter("MaDonVi", SqlDbType.NVarChar);
                            MaDV_Param.Value = txtMaDV.Text.ToString().ToUpper();

                            var TenDonVi_Param = new SqlParameter("TenDonVi", SqlDbType.NVarChar);
                            TenDonVi_Param.Value = txtTenDonVi.Text.ToString().ToUpperInvariant(); ;

                            var LoaiDV_Param = new SqlParameter("LoaiDV", SqlDbType.Int);
                            LoaiDV_Param.Value = Uit.it_Parse.ToInteger(comLoaiDonVi.EditValue);

                            var IDDoiTac_Param = new SqlParameter("IDDoiTac", SqlDbType.Int);
                            IDDoiTac_Param.Value = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                            cmd.Parameters.Add(MaDV_Param);
                            cmd.Parameters.Add(TenDonVi_Param);
                            cmd.Parameters.Add(LoaiDV_Param);
                            cmd.Parameters.Add(IDDoiTac_Param);

                            var results = cmd.ExecuteNonQuery();
                            if (results == 1)
                            {
                                MessageBox.Show("Cập nhật thông tin ĐV thành công!");
                                btnRefet_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Không Cập nhật thông tin đơn vị!");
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
                txtMaDV.Text = dr["MaDonVi"].ToString();
                txtTenDonVi.Text = dr["TenDonVi"].ToString();
                comDSDoiTac.EditValue = Uit.it_Parse.ToInteger(dr["IDDoiTac"].ToString());
                comLoaiDonVi.EditValue = Uit.it_Parse.ToInteger(dr["LoaiDV"].ToString());
                lblFlatDaCo.Text = "1";
            }
            else
            {
                txtMaDV.Text = "";
                txtTenDonVi.Text = "";
                comDSDoiTac.EditValue = 0;
                comLoaiDonVi.EditValue = 0;
                lblFlatDaCo.Text = "0";
            }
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
    }
}
