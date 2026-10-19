// File: PathoSoft/08.0.CauHinh/frm_ThemDVu.cs
// Version: v2026.10.18.1
// Updated: 2026-10-18
// Changes: Explain preservation of root service keys and department child settings during HIS synchronization.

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
using DevExpress.XtraEditors.Controls;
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
        }

        private void btnDongBoHIS_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Đồng bộ danh mục dịch vụ từ HIS?\r\n" +
                    "Chỉ dữ liệu có trạng thái \"Đang sử dụng\" được đồng bộ.\r\n" +
                    "Giữ nguyên mã dịch vụ và các cấu hình dịch vụ con GPB đã khai báo.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                CnPKham();
                HISSyncResultDTO result;
                using (SqlConnection conHis = HISDatabase.OpenConnection())
                {
                    result = HISIntegrationBUS.DongBoDichVu(conHis, conpk);
                }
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
            comNoiThucHienMacDinh.Properties.DataSource = DanhMucTiepNhanBUS.GetDanhSach(
                LoaiDanhMucTiepNhan.NoiThucHien, false, conpk);
            comKichThuocMauMacDinh.Properties.DataSource = DanhMucTiepNhanBUS.GetDanhSach(
                LoaiDanhMucTiepNhan.KichThuocMau, false, conpk);
            LoadHoaChatNhuomMacDinh();

            // Tạo mới phải xóa lựa chọn cũ, tránh sao chép mặc định từ dịch vụ trước.
            dr = null;
            txtTenDvuShort.Text = string.Empty;
            comDDCoDinh.EditValue = null;
            comLoaiDvu.EditValue = null;
            comNoiThucHienMacDinh.EditValue = null;
            comKichThuocMauMacDinh.EditValue = null;
            comHoaChatNhuomMacDinh.SetEditValue(string.Empty);

            txtMaDV.Text = "";
            txtTenDVu.Text = "";
            lblFlatDaCo.Text = "0";
        }


        private void LoadHoaChatNhuomMacDinh()
        {
            using (var command = new SqlCommand("USP_LayDanhSachMarker", conpk))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TinhTrang", SqlDbType.Int).Value = 0;
                var table = new DataTable();
                adapter.Fill(table);
                comHoaChatNhuomMacDinh.Properties.Items.Clear();
                foreach (DataRow row in table.Rows)
                {
                    string text = string.Format("{0} - {1}", row["IDMarker"], row["TenMarker"]);
                    comHoaChatNhuomMacDinh.Properties.Items.Add(
                        new CheckedListBoxItem(row["IDMarker"], text));
                }
            }
        }

        private string GetHoaChatNhuomMacDinh()
        {
            var ids = new List<string>();
            foreach (CheckedListBoxItem item in comHoaChatNhuomMacDinh.Properties.Items)
                if (item.CheckState == CheckState.Checked && item.Value != null)
                    ids.Add(Convert.ToString(item.Value));
            return string.Join(",", ids);
        }

        private void AddThamSoMacDinhDichVu(SqlCommand command)
        {
            int noiThucHien = Uit.it_Parse.ToInteger(comNoiThucHienMacDinh.EditValue);
            command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value =
                noiThucHien > 0 ? (object)noiThucHien : DBNull.Value;
            int kichThuocMau = Uit.it_Parse.ToInteger(comKichThuocMauMacDinh.EditValue);
            command.Parameters.Add("@IDKichThuocMauMacDinh", SqlDbType.Int).Value =
                kichThuocMau > 0 ? (object)kichThuocMau : DBNull.Value;
            string markerIds = GetHoaChatNhuomMacDinh();
            command.Parameters.Add("@IDMarkerMacDinh", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(markerIds) ? (object)DBNull.Value : markerIds;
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

            if (GetHoaChatNhuomMacDinh().Length > 500)
            {
                XtraMessageBox.Show("Danh sách hóa chất nhuộm mặc định vượt quá 500 ký tự.");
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
                                + "\n           ,IDDDCoDinh              "
                                + "\n           ,IDNoiThucHien           "
                                + "\n           ,IDMarkerMacDinh          "
                                + "\n           ,IDKichThuocMauMacDinh )  "          
                                + "\n     VALUES                        "
                                + "\n           (@DVuCode               "
                                + "\n           ,@TenDVu                "
                                + "\n           ,@TenDV_Short           "
                                + "\n           ,@IDLoaiDVu             "
                                + "\n           ,@IDDDCoDinh             "
                                + "\n           ,@IDNoiThucHien          "
                                + "\n           ,@IDMarkerMacDinh         "
                                + "\n           ,@IDKichThuocMauMacDinh ) ";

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
                        AddThamSoMacDinhDichVu(cmd);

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
            if (!CheckPreSave()) return;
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
                                     + "\n   , [IDNoiThucHien]  = @IDNoiThucHien "
                                     + "\n   , [IDMarkerMacDinh] = @IDMarkerMacDinh "
                                     + "\n   , [IDKichThuocMauMacDinh] = @IDKichThuocMauMacDinh "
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
                            AddThamSoMacDinhDichVu(cmd);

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
                comNoiThucHienMacDinh.EditValue = dr["IDNoiThucHien"] == DBNull.Value
                    ? null : dr["IDNoiThucHien"];
                comKichThuocMauMacDinh.EditValue = dr["IDKichThuocMauMacDinh"] == DBNull.Value
                    ? null : dr["IDKichThuocMauMacDinh"];
                comHoaChatNhuomMacDinh.SetEditValue(string.Join(", ", Array.ConvertAll(
                    Convert.ToString(dr["IDMarkerMacDinh"]).Split(
                        new[] { ',' }, StringSplitOptions.RemoveEmptyEntries), id => id.Trim())));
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
            DataTable dt = (DataTable)grdDSDV.DataSource;
            DialogResult dr = saveFileDialog1.ShowDialog();
            string path = "";
            if (dr == DialogResult.OK)
            {
                path = saveFileDialog1.FileName;
                grdDSDV.ExportToXlsx(path);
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
            TextEdit txt = sender as TextEdit;
            if (txt == null) return;
            txtTenDvuShort.Text = txt.Text;
        } 
    }
}
