using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.Linq;
using System.Linq;
using BUS;
using DTO;
using System.Data.SqlClient;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class frmBaoCaoThuLao_GPB_BSCD : DevExpress.XtraEditors.XtraForm
    {
        public frmBaoCaoThuLao_GPB_BSCD()
        {
            InitializeComponent();
        }
		
        private DataTable JoinDataTables(DataTable t1, DataTable t2, params Func<DataRow, DataRow, bool>[] joinOn)
        {
            DataTable result = new DataTable();
            foreach (DataColumn col in t1.Columns)
            {
                if (result.Columns[col.ColumnName] == null)
                    result.Columns.Add(col.ColumnName, col.DataType);
            }
            foreach (DataColumn col in t2.Columns)
            {
                if (result.Columns[col.ColumnName] == null)
                    result.Columns.Add(col.ColumnName, col.DataType);
            }
            foreach (DataRow row1 in t1.Rows)
            {
                var joinRows = t2.AsEnumerable().Where(row2 =>
                {
                    foreach (var parameter in joinOn)
                    {
                        if (!parameter(row1, row2)) return false;
                    }
                    return true;
                });
                foreach (DataRow fromRow in joinRows)
                {
                    DataRow insertRow = result.NewRow();
                    foreach (DataColumn col1 in t1.Columns)
                    {
                        insertRow[col1.ColumnName] = row1[col1.ColumnName];
                    }
                    foreach (DataColumn col2 in t2.Columns)
                    {
                        insertRow[col2.ColumnName] = fromRow[col2.ColumnName];
                    }
                    result.Rows.Add(insertRow);
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            int Loai = Convert.ToInt32(radLoaiBaoCao.EditValue);
            string TuNgay
                    = DateTime.Parse(dateTuNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string DenNgay
                    = DateTime.Parse(dateDenNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string BSCD = Uit.it_Parse.ToString(comPTV.EditValue.ToString());
 
            dsXacNhan dsSoQLy = new dsXacNhan();
            DataTable SoCa = new DataTable();

            DataTable rptData = new DataTable();
            double TongTriGia = 0;
            DataRow drAdd;            
          
            switch ( Loai )
            {
                case 1://tong hop ket qua

                    rptData = ThongKeBUS.BC_ThuLaoBacSiCD_TH(TuNgay, DenNgay, BSCD, conpk);
                    if (rptData == null)
                        return;

                    for (int i = 0; i < rptData.Rows.Count; i++)
                    {
                        drAdd = dsSoQLy.dtBCThuLaoDvgui_TH.NewRow();
                        drAdd["DVuCode"] = rptData.Rows[i]["DVuCode"];
                        drAdd["TenDVu"] = rptData.Rows[i]["TenDVu"];
                        drAdd["DonGia"] = rptData.Rows[i]["DonGia"];
                        drAdd["ThanhTien"] = rptData.Rows[i]["ThanhTien"];
                        drAdd["SlgNgTru"] = rptData.Rows[i]["Slg"];
                        drAdd["SlgMau"] = rptData.Rows[i]["SlgMau"];
                   

                        dsSoQLy.dtBCThuLaoDvgui_TH.Rows.Add(drAdd);
                    }

                  
                    rptBCThuLao_DVGuiMau_TH rpt_BCThuLao_TH = new rptBCThuLao_DVGuiMau_TH();
                    DateTime date1 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                    DateTime date21 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                    rpt_BCThuLao_TH.lblBacSi.Text = "THEO BÁC SĨ CHỈ ĐỊNH: " + comPTV.Text.ToString().ToUpper();
                    rpt_BCThuLao_TH.lblBacSi.Visible = true;
                    if (date1 == date21)
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Ngày " + date1.Day.ToString("00")
                                 + " tháng " + date1.Month.ToString("00")
                                 + " năm " + date1.Year;
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNgayBaoCao.Text = "Từ ngày " + date1.Day.ToString("00")
                                + "/" + date1.Month.ToString("00")
                                + "/" + date1.Year
                                + " đến ngày " + date21.Day.ToString("00")
                                + "/" + date21.Month.ToString("00")
                                + "/" + date21.Year;
                    }

                    rpt_BCThuLao_TH.txtNgayBC.Text = "Ngày " + DateTime.Now.Day.ToString("00")
                                 + " tháng " + DateTime.Now.Month.ToString("00")
                                 + " năm " + DateTime.Now.Year;

                    rpt_BCThuLao_TH.txtTongGiaTri1.Text = TongTriGia.ToString("###,##");
                    rpt_BCThuLao_TH.txtTitle.Text = "THỐNG KÊ TỔNG HỢP THỰC HIỆN GIẢI PHẪU BỆNH";

                    if (UserDTO.MaDonVi == "B4")
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Người lập phiếu";
                    }
                    else
                    {
                        rpt_BCThuLao_TH.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                    }

                   
                    rpt_BCThuLao_TH.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                  
                    DataTable dtGBP_BieuNgu = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);
                    if (dtGBP_BieuNgu != null)
                    {
                        rpt_BCThuLao_TH.lblBenhVien.Text = Convert.ToString(dtGBP_BieuNgu.Rows[0]["GiaTri"]);
                    }

                    DataTable dtGPB_DiaChi = GetThongTinSearchBUS.GetURLHinh("GPB_DiaChi", conpk);
                    if (dtGPB_DiaChi != null)
                    {
                        rpt_BCThuLao_TH.lblDCBenhVien.Text = Convert.ToString(dtGPB_DiaChi.Rows[0]["GiaTri"]);
                    }

                    rpt_BCThuLao_TH.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");

                    rpt_BCThuLao_TH.DataSource = dsSoQLy;
                                       
                    rpt_BCThuLao_TH.ShowPreview();
                    
                    break;
                case 4://chi tiet theo kq      
                    SoCa = ThongKeBUS.BC_ThuLao_BSCD_CT(TuNgay, DenNgay, BSCD, conpk);

                    if (SoCa != null)
                    {

                        for (int i = 0; i < SoCa.Rows.Count; i++)
                        {
                            drAdd = dsSoQLy.dtBCThuLao_DviGuiCT.NewRow();
                            drAdd["SoHS"] = SoCa.Rows[i]["SoHS"];
                            drAdd["SoBN"] = SoCa.Rows[i]["SoBN"];
                            drAdd["SoTieuBan"] = SoCa.Rows[i]["SoTieuBan"];
                            drAdd["HoTen"] = SoCa.Rows[i]["HoTen"];
                            drAdd["NamSinh"] = SoCa.Rows[i]["NamSinh"];
                            drAdd["NgayNop"] = SoCa.Rows[i]["NgayNop"];
                            drAdd["LoaiBN"] = SoCa.Rows[i]["LoaiBN"];
                            drAdd["NgayNhan"] = SoCa.Rows[i]["NgayNhan"];
                            drAdd["NgayKQ"] = SoCa.Rows[i]["NgayKQ"];
                            drAdd["GioiTinh"] = SoCa.Rows[i]["gioi"];
                            drAdd["TenDVu"] = SoCa.Rows[i]["TenDVu"];
                            drAdd["DonGia"] = SoCa.Rows[i]["DonGia"];
                            drAdd["Slg"] = SoCa.Rows[i]["Slg"];
                            drAdd["SlgMau"] = SoCa.Rows[i]["SlgMau"];
                            drAdd["DVuCode"] = SoCa.Rows[i]["DVuCode"];

                            drAdd["ThanhTien"] = SoCa.Rows[i]["ThanhTien"];

                            drAdd["ChatBP"] = SoCa.Rows[i]["ChatBP"];

                            dsSoQLy.dtBCThuLao_DviGuiCT.Rows.Add(drAdd);
                        }

                        rptBCThuLao_KQ_CT rptThuLao_KQ_CT = new rptBCThuLao_KQ_CT();
                        DateTime date4 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime date24 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                        if (date4 == date24)
                        {
                            rptThuLao_KQ_CT.txtNgayBaoCao.Text = "Ngày " + date4.Day.ToString("00")
                                     + " tháng " + date4.Month.ToString("00")
                                     + " năm " + date4.Year;
                        }
                        else
                        {
                            rptThuLao_KQ_CT.txtNgayBaoCao.Text = "Từ ngày " + date4.Day.ToString("00")
                                    + "/" + date4.Month.ToString("00")
                                    + "/" + date4.Year
                                    + " đến ngày " + date24.Day.ToString("00")
                                    + "/" + date24.Month.ToString("00")
                                    + "/" + date24.Year;
                        }
                        
                        if (UserDTO.MaDonVi == "B4")
                        {
                            rptThuLao_KQ_CT.txtNguoiKy.Text = "Người lập phiếu";
                        }
                        else
                        {
                            rptThuLao_KQ_CT.txtNguoiKy.Text = "Phụ trách khoa giải phẫu bệnh";
                        }
                        rptThuLao_KQ_CT.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        rptThuLao_KQ_CT.lblTitle.Text = "THỐNG KÊ CHI TIẾT THỰC HIỆN GIẢI PHẪU BỆNH";
                        rptThuLao_KQ_CT.lblDoiTuongTK.Text = "THEO BÁC SĨ CHỈ ĐỊNH: " + comPTV.Text.ToUpper() ;
                        DataTable dtGBP_BieuNgu2 = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);
                        if (dtGBP_BieuNgu2 != null)
                        {
                            rptThuLao_KQ_CT.lblBenhVien.Text = Convert.ToString(dtGBP_BieuNgu2.Rows[0]["GiaTri"]);
                        }

                        DataTable dtGPB_DiaChi2 = GetThongTinSearchBUS.GetURLHinh("GPB_DiaChi", conpk);
                        if (dtGBP_BieuNgu2 != null)
                        {
                            rptThuLao_KQ_CT.lblDCBenhVien.Text = Convert.ToString(dtGPB_DiaChi2.Rows[0]["GiaTri"]);
                        }

                        rptThuLao_KQ_CT.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");

                        
                        rptThuLao_KQ_CT.DataSource = dsSoQLy;
                        rptThuLao_KQ_CT.ShowPreview();
                    }
                    break;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static string _strConnectPK;
        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();

            _strConnectPK = _sConnection;
        }

        SqlConnection conpk;
        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private void frmBaoCaoThuLao_GPB_Load(object sender, EventArgs e)
        {
            CnPKham();

            dateTuNgay.DateTime = DateTime.Now.Date;
            dateDenNgay.DateTime = DateTime.Now.Date;
            radLoaiBaoCao.EditValue = 1;

            DataTable dtLoaiDVu = new DataTable();
            dtLoaiDVu.Columns.Add("IDLoai", typeof(int));
            dtLoaiDVu.Columns.Add("TenLoai", typeof(string));

            DataRow dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.FS;
             dr["TenLoai"] = "Cắt lạnh";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.GPB;
             dr["TenLoai"] = "Giải phẫu bệnh";
             dtLoaiDVu.Rows.Add(dr);

            dr = dtLoaiDVu.NewRow();
            dr["IDLoai"] = hensu.HMMD;
            dr["TenLoai"] = "Hóa mô miễn dịch";
            dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.PAP;
             dr["TenLoai"] = "PAP";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = hensu.FNA;
             dr["TenLoai"] = "FNA";
             dtLoaiDVu.Rows.Add(dr);

             dr = dtLoaiDVu.NewRow();
             dr["IDLoai"] = 9;
             dr["TenLoai"] = "Tất cả";
             dtLoaiDVu.Rows.Add(dr);

             DataTable dtbs = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk); 
             comPTV.Properties.DataSource = dtbs;
             comPTV.EditValue = 1000;
        }

    }
}