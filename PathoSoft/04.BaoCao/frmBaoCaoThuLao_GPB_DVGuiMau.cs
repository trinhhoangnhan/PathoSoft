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
    public partial class frmBaoCaoThuLao_GPB_DVGuiMau : DevExpress.XtraEditors.XtraForm
    {
        public frmBaoCaoThuLao_GPB_DVGuiMau()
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

            string maDViGui = Uit.it_Parse.ToString(comDVGuiMau.EditValue.ToString());
 
            dsXacNhan dsSoQLy = new dsXacNhan();
            DataTable SoCa = new DataTable();

            DataTable rptData = new DataTable();
            double TongTriGia = 0;
            DataRow drAdd;            
          
            switch ( Loai )
            {
                case 1://tong hop ket qua

                    rptData = ThongKeBUS.BC_ThuLaoDviGui_TH(TuNgay, DenNgay, maDViGui, conpk);
                    if (rptData == null)
                        return;

                    for (int i = 0; i < rptData.Rows.Count; i++)
                    {
                        drAdd = dsSoQLy.dtBCThuLaoDvgui_TH.NewRow();
                        drAdd["DVuCode"] = rptData.Rows[i]["DVuCode"];
                        drAdd["TenDVu"] = rptData.Rows[i]["TenDVu"];
                        drAdd["DonGia"] = rptData.Rows[i]["SoTien"];
                        drAdd["DonGia"] = rptData.Rows[i]["SoTien"];
                        drAdd["SlgNgTru"] = rptData.Rows[i]["Slg"];
                        drAdd["SlgMau"] = rptData.Rows[i]["SlgMau"];
                        drAdd["ThanhTien"] = rptData.Rows[i]["ThanhTien"];
                        
                        drAdd["DvGuiMau"] = rptData.Rows[i]["IDDViGuiMau"];
                        drAdd["TenDonViGui"] = comDVGuiMau.Text;
                        dsSoQLy.dtBCThuLaoDvgui_TH.Rows.Add(drAdd);
                    }

                  
                    rptBCThuLao_DVGuiMau_TH rpt_BCThuLao_TH = new rptBCThuLao_DVGuiMau_TH();
                    DateTime date1 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                    DateTime date21 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                 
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
                    rpt_BCThuLao_TH.lblBacSi.Text = "Theo đơn vị gửi mẫu: " + comDVGuiMau.Text.ToUpper();
                    rpt_BCThuLao_TH.txtNguoiKy.Text = "Trưởng khoa giải phẫu bệnh";
                   
                   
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
                case 2: // TỔNG HỢP ĐỐI CHIẾU
                    {
                        rptData = ThongKeBUS.BC_ThuLaoDviGui_TH(TuNgay, DenNgay, maDViGui, conpk);
                        if (rptData == null)
                            return;

                        for (int i = 0; i < rptData.Rows.Count; i++)
                        {
                            drAdd = dsSoQLy.dtBCThuLao_TH.NewRow();
                            drAdd["DVuCode"] = rptData.Rows[i]["DVuCode"];
                            drAdd["TenDVu"] = rptData.Rows[i]["TenDVu"].ToString().ToLowerInvariant();
                            drAdd["DonGia"] = rptData.Rows[i]["SoTien"];
                            drAdd["DonGia"] = rptData.Rows[i]["SoTien"];
                            drAdd["SlgNgTru"] = rptData.Rows[i]["Slg"];
                            drAdd["SlgMau"] = rptData.Rows[i]["SlgMau"];
                            drAdd["TriGiaNgTru"] = rptData.Rows[i]["ThanhTien"];

                            drAdd["DvGuiMau"] = rptData.Rows[i]["IDDViGuiMau"];
                            drAdd["TenDonViGui"] = comDVGuiMau.Text;
                            dsSoQLy.dtBCThuLao_TH.Rows.Add(drAdd);
                        }

                        rptBCThuLao_DoiChieu_TH rpt = new rptBCThuLao_DoiChieu_TH();

                        DateTime dFrom = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime dTo = DateTime.Parse(dateDenNgay.EditValue.ToString());

                        // =========================
                        // HEADER – NGÀY THÁNG
                        // =========================
                        rpt.txtNgayBaoCao.Text =
                            "Ngày " + dTo.Day.ToString("00") +
                            " tháng " + dTo.Month.ToString("00") +
                            " năm " + dTo.Year;

                        rpt.txtNgayDoiChieu.Text =
                            $"Hai bên cùng đối chiếu số liệu hoạt động từ ngày {dFrom:dd/MM/yyyy} đến ngày {dTo:dd/MM/yyyy} như sau:";

                        rpt.lblGioIn.Text = "Giờ in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                        // =========================
                        // THÔNG TIN ĐỐI TÁC (BÊN A)
                        // =========================
                        DataTable dtDonVi = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
                        DataRow[] drDV = dtDonVi.Select($"MaDonVi = '{maDViGui}'");

                        if (drDV.Length > 0)
                        {
                            rpt.txtThongTinHD.Text = Convert.ToString(drDV[0]["ThongTinHD"]);
                            rpt.txtTenDoiTac.Text = Convert.ToString(drDV[0]["TenDoiTac"]).ToUpper();
                            rpt.txtDCBenA.Text = Convert.ToString(drDV[0]["DCBenA"]);
                            rpt.txtDTBenA.Text = Convert.ToString(drDV[0]["DienThoaiBenA"]);
                            rpt.txtDaiDienBenA.Text = Convert.ToString(drDV[0]["DaiDienBenA"]);
                            rpt.txtChucVuBenA.Text = Convert.ToString(drDV[0]["ChucVuBenA"]);
                        }
                        else
                        {
                            rpt.txtThongTinHD.Text = "";
                            rpt.txtTenDoiTac.Text = "";
                            rpt.txtDCBenA.Text = "";
                            rpt.txtDTBenA.Text = "";
                            rpt.txtDaiDienBenA.Text = "";
                            rpt.txtChucVuBenA.Text = "";
                        }    

                            // =========================
                            // CĂN CỨ – TIÊU ĐỀ
                            // =========================                       
                            rpt.txtCanCu.Text =
                                $"- Căn cứ tình hình hoạt động từ ngày {dFrom:dd/MM/yyyy} đến ngày {dTo:dd/MM/yyyy}.";

                        // =========================
                        // NGƯỜI KÝ
                        // =========================
                        //rpt.txtNguoiKy.Text = "ĐẠI DIỆN CÁC BÊN KÝ XÁC NHẬN";

                        // =========================
                        // DATASOURCE
                        // =========================
                        rpt.DataSource = dsSoQLy;

                        rpt.ShowPreview();
                        break;
                    }

                case 4://chi tiet theo kq      
                    SoCa = ThongKeBUS.BC_ThuLao_DVGui_CT(TuNgay, DenNgay, maDViGui, conpk);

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
                            drAdd["GioiTinh"] = SoCa.Rows[i]["gioi"];
                            drAdd["NgayNop"] = SoCa.Rows[i]["NgayNop"];
                            drAdd["LoaiBN"] = SoCa.Rows[i]["LoaiBN"];
                            drAdd["NgayNhan"] = SoCa.Rows[i]["NgayNhan"];
                            
                            drAdd["SlgMau"] = SoCa.Rows[i]["SlgMau"];

                            drAdd["TenDVu"] = SoCa.Rows[i]["TenDVu"];
                            drAdd["DonGia"] = Uit.it_Parse.ToInteger( SoCa.Rows[i]["DonGia"],true);
                            drAdd["Slg"] = SoCa.Rows[i]["Slg"];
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

                        rptThuLao_KQ_CT.txtNguoiKy.Text = "Người lập phiếu";
                        rptThuLao_KQ_CT.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        rptThuLao_KQ_CT.lblTitle.Text = "THỐNG KÊ CHI TIẾT THỰC HIỆN GIẢI PHẪU BỆNH";
                        rptThuLao_KQ_CT.lblDoiTuongTK.Text = "Theo đơn vị gửi mẫu: " + comDVGuiMau.Text.ToUpper();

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
                case 3://chi tiet theo kq V2
                    SoCa = ThongKeBUS.BC_ThuLao_DVGui_CT(TuNgay, DenNgay, maDViGui, conpk);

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
                            drAdd["GioiTinh"] = SoCa.Rows[i]["gioi"];
                            drAdd["NgayNop"] = SoCa.Rows[i]["NgayNop"];
                            drAdd["LoaiBN"] = SoCa.Rows[i]["LoaiBN"];
                            drAdd["NgayNhan"] = SoCa.Rows[i]["NgayNhan"];

                            drAdd["SlgMau"] = SoCa.Rows[i]["SlgMau"];

                            drAdd["TenDVu"] = Convert.ToString(SoCa.Rows[i]["TenDVu"]).ToLower();
                            drAdd["DonGia"] = Uit.it_Parse.ToInteger(SoCa.Rows[i]["DonGia"], true);
                            drAdd["Slg"] = SoCa.Rows[i]["Slg"];
                            drAdd["DVuCode"] = SoCa.Rows[i]["DVuCode"];
                            drAdd["ThanhTien"] = SoCa.Rows[i]["ThanhTien"];

                            drAdd["ChatBP"] = SoCa.Rows[i]["ChatBP"];

                            dsSoQLy.dtBCThuLao_DviGuiCT.Rows.Add(drAdd);
                        }

                        rptBCThuLao_KQ_CT_V2 rpt  = new rptBCThuLao_KQ_CT_V2();
                        DateTime date4 = DateTime.Parse(dateTuNgay.EditValue.ToString());
                        DateTime date24 = DateTime.Parse(dateDenNgay.EditValue.ToString());
                        if (date4 == date24)
                        {
                            rpt.txtNgayBaoCao.Text = "Ngày " + date4.Day.ToString("00")
                                     + " tháng " + date4.Month.ToString("00")
                                     + " năm " + date4.Year;
                        }
                        else
                        {
                            rpt.txtNgayBaoCao.Text = "Từ ngày " + date4.Day.ToString("00")
                                    + "/" + date4.Month.ToString("00")
                                    + "/" + date4.Year
                                    + " đến ngày " + date24.Day.ToString("00")
                                    + "/" + date24.Month.ToString("00")
                                    + "/" + date24.Year;
                        }

                        rpt.txtNguoiKy.Text = "Người lập phiếu";
                        rpt.lblGioIn.Text = "Giờ In: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        rpt.lblTitle.Text = "THỐNG KÊ CHI TIẾT THỰC HIỆN GIẢI PHẪU BỆNH";
                        rpt.lblDoiTuongTK.Text = "Theo đơn vị gửi mẫu: " + comDVGuiMau.Text.ToUpper();

                        DataTable dtGBP_BieuNgu2 = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);
                        if (dtGBP_BieuNgu2 != null)
                        {
                            rpt.lblBenhVien.Text = Convert.ToString(dtGBP_BieuNgu2.Rows[0]["GiaTri"]);
                        }

                        DataTable dtGPB_DiaChi2 = GetThongTinSearchBUS.GetURLHinh("GPB_DiaChi", conpk);
                        if (dtGBP_BieuNgu2 != null)
                        {
                            rpt.lblDCBenhVien.Text = Convert.ToString(dtGPB_DiaChi2.Rows[0]["GiaTri"]);
                        }

                        rpt.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");


                        rpt.DataSource = dsSoQLy;
                        rpt.ShowPreview();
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
                       
            DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            DataView dv = dtDV.DefaultView;
            dv.RowFilter = "LoaiDV IN (100, 102)";
            DataTable filteredDt = dv.ToTable();

            comDVGuiMau.Properties.DataSource = filteredDt;
            comDVGuiMau.EditValue = "yd1";
        }

        private DataTable GetSampleDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("STT", typeof(int));
            dt.Columns.Add("Ngày nhận", typeof(DateTime));
            dt.Columns.Add("Mã BN", typeof(string));
            dt.Columns.Add("Mã KH", typeof(string));
            dt.Columns.Add("Họ và tên", typeof(string));
            dt.Columns.Add("Năm sinh", typeof(int));
            dt.Columns.Add("Tên dịch vụ", typeof(string));
            dt.Columns.Add("Loại mẫu", typeof(string));
            dt.Columns.Add("Số lượng mẫu", typeof(int));
            dt.Columns.Add("Giá tiền", typeof(decimal));
            dt.Columns.Add("Thành tiền", typeof(decimal));
            dt.Columns.Add("Ghi chú", typeof(string));


            string TuNgay
                   = DateTime.Parse(dateTuNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string DenNgay
                    = DateTime.Parse(dateDenNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string maDViGui = Uit.it_Parse.ToString(comDVGuiMau.EditValue.ToString());

            DataTable rptData = new DataTable();
            rptData = ThongKeBUS.BC_ThuLao_DVGui_CT(TuNgay, DenNgay, maDViGui, conpk);
            if (rptData == null)
                return rptData;

            DataRow drAdd;       
            int STT = 1;
            for (int i = 0; i < rptData.Rows.Count; i++)
            {
                drAdd = dt.NewRow();
                drAdd["STT"] = rptData.Rows[i]["STT"];
                drAdd["Ngày nhận"] = rptData.Rows[i]["NgayNhan"];
                drAdd["Mã BN"] = rptData.Rows[i]["SoHS"];
                drAdd["Mã KH"] = rptData.Rows[i]["SoTieuBan"];

                drAdd["Họ và tên"] = rptData.Rows[i]["HoTen"];

                drAdd["Năm sinh"] = rptData.Rows[i]["NamSinh"];
                drAdd["Tên dịch vụ"] = rptData.Rows[i]["TenDVu"];
                drAdd["Loại mẫu"] = rptData.Rows[i]["ChatBP"];
                drAdd["Số lượng mẫu"] = rptData.Rows[i]["SlgMau"];
                drAdd["Giá tiền"] = rptData.Rows[i]["DonGia"];
                drAdd["Thành tiền"] = rptData.Rows[i]["ThanhTien"];
                drAdd["Ghi chú"] = rptData.Rows[i]["GhiChu"];

                dt.Rows.Add(drAdd);
            }


            return dt;
        }

        //private void btnExcel_Click(object sender, EventArgs e)
        //{
        //    // Lấy DataTable (thay bằng DataTable thật của bạn)
        //    DataTable dt = GetSampleDataTable();

        //    if (dt == null || dt.Rows.Count == 0)
        //    {
        //        MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    // Tạo SaveFileDialog để chọn nơi lưu file
        //    SaveFileDialog saveFileDialog = new SaveFileDialog
        //    {
        //        Filter = "Excel Files|*.xls",
        //        Title = "Lưu file Excel",
        //        FileName = "DanhSachMau_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xls"
        //    };

        //    if (saveFileDialog.ShowDialog() != DialogResult.OK)
        //        return;

        //    Excel.Application excelApp = null;
        //    Excel.Workbook workbook = null;
        //    Excel.Worksheet worksheet = null;

        //    try
        //    {
        //        // Khởi tạo ứng dụng Excel
        //        excelApp = new Excel.Application();
        //        excelApp.Visible = false; // Không hiển thị Excel
        //        workbook = excelApp.Workbooks.Add(Type.Missing);
        //        worksheet = (Excel.Worksheet)workbook.ActiveSheet;
        //        worksheet.Name = "DanhSachMau";

        //        // Ghi tiêu đề cột
        //        for (int i = 0; i < dt.Columns.Count; i++)
        //        {
        //            worksheet.Cells[1, i + 1] = dt.Columns[i].ColumnName;
        //            worksheet.Cells[1, i + 1].Font.Bold = true;
        //        }

        //        // Ghi dữ liệu
        //        for (int row = 0; row < dt.Rows.Count; row++)
        //        {
        //            for (int col = 0; col < dt.Columns.Count; col++)
        //            {
        //                object value = dt.Rows[row][col];
        //                if (value != DBNull.Value)
        //                {
        //                    worksheet.Cells[row + 2, col + 1] = value;
        //                }
        //            }
        //        }

        //        // Định dạng cột
        //        // Ngày nhận (cột 2)
        //        worksheet.Columns[2].NumberFormat = "dd/mm/yyyy";
        //        // Số lượng mẫu (cột 9)
        //        worksheet.Columns[9].NumberFormat = "0";
        //        // Giá tiền, Thành tiền (cột 10, 11)
        //        worksheet.Columns[10].NumberFormat = "#,##0";
        //        worksheet.Columns[11].NumberFormat = "#,##0";

        //        // Tự động điều chỉnh độ rộng cột
        //        worksheet.Columns.AutoFit();

        //        // Lưu file
        //        workbook.SaveAs(saveFileDialog.FileName, Excel.XlFileFormat.xlWorkbookNormal);
        //        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        // Đóng Excel
        //        if (worksheet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
        //        if (workbook != null)
        //        {
        //            workbook.Close(false);
        //            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
        //        }
        //        if (excelApp != null)
        //        {
        //            excelApp.Quit();
        //            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
        //        }
        //    }
        //}


        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            DataTable dt = GetSampleDataTable();
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string TuNgay
                    = DateTime.Parse(dateTuNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            string DenNgay
                    = DateTime.Parse(dateDenNgay.EditValue.ToString()).ToString("yyyy-MM-dd");

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                Title = "Lưu file CSV",
                FileName = "DanhSachMau_"+ comDVGuiMau.Text + "_" + TuNgay + "_" + DenNgay + ".csv"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFileDialog.FileName, false, System.Text.Encoding.UTF8))
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sw.Write("\"" + dt.Columns[i].ColumnName + "\"");
                        if (i < dt.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            object value = row[i];
                            string cell = value == DBNull.Value ? "" : value.ToString();
                            cell = cell.Replace("\"", "\"\"");
                            sw.Write("\"" + cell + "\"");
                            if (i < dt.Columns.Count - 1) 
                                sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }
                MessageBox.Show("Xuất file CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}