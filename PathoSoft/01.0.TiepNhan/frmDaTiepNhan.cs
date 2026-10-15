// File: PathoSoft/01.0.TiepNhan/frmDaTiepNhan.cs
// Version: v2026.10.14.12
// Updated: 2026-10-14
// Changes: Disable and recheck receiving-information updates when any corresponding result is signed or published; handle SQL rejection.

using BUS;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb; // Added for reading MDB files

namespace PathoSoft
{
    public partial class frmDaTiepNhan : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmDaTiepNhan()
        {
            InitializeComponent();
            initControl(this);          
        }

        public frmDaTiepNhan(int sel)
        {
            InitializeComponent();
            initControl(this);           
            select = sel;
        }
        private int select;     
        private static string strPathHinh = "";
        private bool firtLoad = true;//flag danh dau lau dau tien load len
        private int[] dataRes = new int[3];
        int maxSoXanh;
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

        public void getPathStrHinh()
        {
            string _sConnection = Uit.it_Conn.getConnectString("pathStrHinh");
            strPathHinh = _sConnection;
        }

        private void initControl(Control ctrl)
        {
            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl.Tag == "text")
            {
                ctrl.Text = ".";
            }

            // Xử lý các điều kiểm một cách đệ quy.
            // Điều này cần thiết khi có một điều kiểm chứa nhiều 
            // điều kiểm khác (ví dụ, khi bạn sử dụng Panel, 
            // GroupBox, hoặc điều kiểm container nào khác).
            foreach (Control ctrlChild in ctrl.Controls)
            {
                initControl(ctrlChild);
            }
        }

        /// <summary>
        /// Lấy danh sách theo trạng thái đang chọn trên màn hình Đã tiếp nhận.
        /// Quy ước trạng thái:
        /// 0 = Chưa xác nhận  -> GPB_DSYEUCAUDVU.TrangThai = 0
        /// 1 = Đã nhận        -> GPB_NHANMAU.bKetQua1 = 0
        /// 2 = Đã có KQ       -> GPB_NHANMAU.bKetQua1 = 1
        /// </summary>
        private DataTable getDSBenhNhan(int nLoaiBN, int trangThai)
        {
            GetThongTinSearchDTO tt = new GetThongTinSearchDTO();
            tt.STuNgay = DateTime.Parse(datTuNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDenNgay = DateTime.Parse(datDenNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDichVu = "";
            tt.BTinhTrang = trangThai;

            switch (trangThai)
            {
                case 0:
                    // Dữ liệu đã import nhưng chưa được tiếp nhận.
                    return GetThongTinSearchBUS.GetDSChuaXacNhan(
                        tt.STuNgay, tt.SDenNgay, nLoaiBN, conpk);

                case 2:
                    // Đã tiếp nhận và đã có kết quả.
                    return GetThongTinSearchBUS.GetDSDaXacNhan(
                        tt.STuNgay, tt.SDenNgay, nLoaiBN, 1, conpk);

                case 1:
                default:
                    // Giữ đúng hành vi cũ của frmDaTiepNhan: đã nhận nhưng chưa có kết quả.
                    return GetThongTinSearchBUS.GetDSDaXacNhan(
                        tt.STuNgay, tt.SDenNgay, nLoaiBN, 0, conpk);
            }
        }

        /// <summary>
        /// Load lại GridView theo radio trạng thái hiện tại.
        /// </summary>
        private void LoadDanhSachTheoTrangThai()
        {
            if (datTuNgay.EditValue == null || datDenNgay.EditValue == null)
                return;

            CnPKham();

            int loaiBenh = 1; // Giữ nguyên logic tìm hiện tại của form.
            int trangThai = Uit.it_Parse.ToInteger(radTrangThaiGetData.EditValue);

            DataTable dtKQ = getDSBenhNhan(loaiBenh, trangThai);
            gridMain.DataSource = dtKQ;
        }

        private void radTrangThaiGetData_EditValueChanged(object sender, EventArgs e)
        {
            if (firtLoad)
                return;

            LoadDanhSachTheoTrangThai();
        }

        DataRow drForcus;
        public TTXacNhanDTO setDataXacNhan()
        {           
            TTXacNhanDTO xn = new TTXacNhanDTO();

            xn.SoHS = Uit.it_SQL.ToSQLString(txtSoHS.Text, false);
            xn.SoBN = Uit.it_SQL.ToSQLString(txtSoBN.Text, false);
            xn.SoNV = Uit.it_SQL.ToSQLString("", false);
            //xn.LoaiBN   = Uit.it_SQL.ToSQLString(graLoaiBenhNhan.EditValue.ToString(), true);
            xn.HoTen = Uit.it_SQL.ToSQLString_Uni(txtHoTen.Text, false);
            xn.NamSinh  = Uit.it_SQL.ToSQLNum(txtTuoi.Text);
            xn.Tuoi     = Uit.it_SQL.ToSQLNum(txtTuoi.Text);
            xn.Gioi = Uit.it_SQL.ToSQLBIT(radGioiTinh.EditValue, false);
            xn.Nghe = Uit.it_SQL.ToSQLString_Uni("-", false);
            xn.Diachi = Uit.it_SQL.ToSQLString_Uni(txtdiachi.Text, false);

            xn.Slg          = Uit.it_SQL.ToSQLNum(txtSlgMau.Text);
            xn.NgayDongTien = Uit.it_SQL.ToSQLString(datNgayLayMau.EditValue, false);
            string date     = Uit.it_SQL.ToSQLString(Uit.it_Parse.ToDateTime(datNgayLayMau.EditValue).ToString("yyyy-MM-dd"), false);
            xn.NgayLayMau   = date;
            date = Uit.it_SQL.ToSQLString(Uit.it_Parse.ToDateTime(datNgayNhanMau.EditValue).ToString("yyyy-MM-dd"), false);
            xn.NgayNhan     = date;

            xn.ChuanDoan = Uit.it_SQL.ToSQLString_Uni(txtChuanDoan.Text, false);
            
            xn.ChatBP = Uit.it_SQL.ToSQLString_Uni(txtChatBP.Text, false);
            xn.DViChiDinh = Uit.it_SQL.ToSQLString(comDVChiDinh.EditValue, false);
            xn.TenDViChiDinh = Uit.it_SQL.ToSQLString_Uni(comDVChiDinh.Text, false);

            xn.PTVien = Uit.it_SQL.ToSQLString_Uni(comPTV.EditValue, false);

            xn.IDBacSiCD    = Uit.it_SQL.ToSQLNum(0);

            xn.IDDViGuiMau = Uit.it_SQL.ToSQLString(comDVLayMau.EditValue.ToString(), false);

            xn.ThanhTien = Uit.it_Parse.ToInteger(lblDonGia.Text);// *Uit.it_Parse.ToInteger(txtSlgMau.Text);

            xn.SoTieuBan = Uit.it_SQL.ToSQLString(txtSoTieuBan.Text, false);
            xn.DVuCode      = Uit.it_SQL.ToSQLString(comDichVu.EditValue);// hensu.DVcode;
            xn.IDDviTHien = Uit.it_SQL.ToSQLString(hensu.DVThucHien, false);
            xn.DienThoai = Uit.it_SQL.ToSQLString(txtSoDT.Text, false);
            xn.NgayGioCDMau = Uit.it_SQL.ToSQLString(txtNgayGioCoDinh.Text, false);
            xn.Para         = Uit.it_SQL.ToSQLString(txtPara.Text, false);

            string ExecutablePath = Application.ExecutablePath.ToString();
            FileInfo oFileInfo = new FileInfo(ExecutablePath);           
            xn.Ver = Uit.it_SQL.ToSQLString("Ver: " + oFileInfo.LastWriteTime.ToString("dd/MM/yyy HH:mm"));

            if (txtSlgMau.Text != "")
            {
                xn.SlgMau = Uit.it_Parse.ToInteger(txtSlgMau.Text);
            }
            else
            {
                xn.SlgMau =1;
            }

            if (comDDCoDinh.EditValue != "")
            {
                xn.DDCoDinhMau = Uit.it_SQL.ToSQLNum(comDDCoDinh.EditValue);
            }
            else
            {
                xn.DDCoDinhMau = Uit.it_SQL.ToSQLNum(0);
            }
            xn.PPMo         = Uit.it_SQL.ToSQLString(comPPMo.EditValue);
            xn.Slg          = Uit.it_SQL.ToSQLNum(1);
            xn.Lanmo        = Uit.it_SQL.ToSQLNum(1);
            xn.Nghe = Uit.it_SQL.ToSQLString_Uni("-", false);
            xn.NgayChiDinh  = "NULL";

            xn.DoiTuong     = Uit.it_Parse.ToInteger(graLoaiBenhNhan.EditValue);//9: miễn phí, 1: thu phí
            xn.DonGia       = Uit.it_Parse.ToInteger(lblDonGia.Text);
            xn.ThanhTien    = Uit.it_Parse.ToInteger(lblDonGia.Text);
            xn.IDDoiTac     = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
            xn.IDNhanVienSale = Uit.it_Parse.ToInteger(comSale.EditValue);
            xn.TyleCK = Uit.it_Parse.ToInteger(lblTyLeCK.Text);
            xn.DienGiaiPPMo = Uit.it_SQL.ToSQLString_Uni(txtDienGiaiPPMo.Text, false);
            return xn;
        }

        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        public void TaoSo()
        {           
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = DateTime.Today.Month;
            string sox = "";
            DataTable dtMax = TTXacNhanBUS.GetMax(hensu.SoXanh, nam, thang, conpk);
            if (dtMax != null)
            {
                if (dtMax.Rows.Count > 0)
                {
                    maxSoXanh = int.Parse(dtMax.Rows[0]["SoMax"].ToString()) + 1;
                    sox = dtMax.Rows[0]["Thang"].ToString()
                        + "." + maxSoXanh.ToString("0000");
                }
                else
                {
                    maxSoXanh = 1;
                    sox = thang.ToString("00") + "." + maxSoXanh.ToString("0000");
                }
            }
           
        }
        private NhanVienService_BUS bll = new NhanVienService_BUS();
        /// <summary>
        /// frmMain_Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_Load(object sender, EventArgs e)
        {
            CnPKham();
            //urlLogin = "https://dakhoabuudien.vncare.vn/vnpthis/RestService";
            //urlService = "https://dakhoabuudien.vncare.vn/vnpthis/AjaxService";
            //set ngay thang nam
            datTuNgay.DateTime = DateTime.Now.Date;
            datDenNgay.DateTime = DateTime.Now.Date;
            radGioiTinh.EditValue = 0;
            comDVLayMau.Properties.DataSource   = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDDCoDinh.Properties.DataSource   = GetThongTinSearchBUS.GetMDDungDichCD(conpk);
            comDichVu.Properties.DataSource     = GetThongTinSearchBUS.GetDMDichVu(conpk);
            comPTV.Properties.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
            DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDVChiDinh.Properties.DataSource = dtDV;
            comPPMo.Properties.DataSource = GetThongTinSearchBUS.SearchPPMo(conpk);

            comPPMo.Properties.DataSource = GetThongTinSearchBUS.SearchPPMo(conpk);
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = 100;

            comSale.Properties.DataSource = bll.LayDanhSachNhanVienBanHang(conpk);

            LoadDanhSachMarker();
            SetSelectedMarkersByIDString("2");

            // Mặc định giữ đúng hành vi cũ của frmDaTiepNhan: lấy danh sách Đã nhận.
            radTrangThaiGetData.EditValue = 1;
            firtLoad = false;
            LoadDanhSachTheoTrangThai();


            ////thông tin kết nối API
            ////1.	Đăng nhập
            //uriString = urlLogin;
            //string reqData = makeLoginParam("doLogin"
            //                                , new String[] { "{?=call prc_login(?2S,?3S)}"
            //                                                    , "BVBDHCM.GPB"
            //                                                    , "Vnpt@123" });
            //string responseValue = "";
            //int error_code = -1;
            //ConnInfo resultReq = null;
            //do
            //{
            //    responseValue = sendRequest(reqData);
            //    resultReq = JsonConvert.DeserializeObject<ConnInfo>(responseValue);
            //    error_code = Uit.it_Parse.ToInteger(resultReq.error_code);
            //} while (error_code != 0);
            //JObject rss = JObject.Parse(resultReq.result);
            //UUID = (string)rss["UUID"];

            ////Đăng ký sử dụng LISSvc
            //uriString = urlService;
            //reqData = makeRegisterParam(UUID, "AjaxSvc", "register", new String[] { "LISSvc" });
            //responseValue = sendRequest(reqData);
        }

        private void SetSelectedMarkersByIDString(string idString)
        {
            try
            {
                // Xóa các lựa chọn hiện tại
                for (int i = 0; i < comHoaChatNhuom.Properties.Items.Count; i++)
                {
                    comHoaChatNhuom.Properties.Items[i].CheckState = CheckState.Unchecked;
                }

                if (string.IsNullOrEmpty(idString)) return;

                // Phân tách chuỗi IDMarker thành mảng
                string[] markerIDs = idString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                // Đánh dấu các item tương ứng
                foreach (string id in markerIDs)
                {
                    string trimmedId = id.Trim(); // Loại bỏ khoảng trắng
                    for (int i = 0; i < comHoaChatNhuom.Properties.Items.Count; i++)
                    {
                        if (comHoaChatNhuom.Properties.Items[i].Value?.ToString() == trimmedId)
                        {
                            comHoaChatNhuom.Properties.Items[i].CheckState = CheckState.Checked;
                            break;
                        }
                    }
                }

                // Cập nhật hiển thị
                comHoaChatNhuom.RefreshEditValue();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi set giá trị Marker: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm lấy danh sách ValueMember (IDMarker) của các item được chọn
        private string GetSelectedMarkerIDs()
        {
            string checkedItemsObj = "";
            try
            {
                // Lấy các item được chọn
                checkedItemsObj = comHoaChatNhuom.Properties.GetCheckedItems().ToString();

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách IDMarker được chọn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return checkedItemsObj;
        }

        // Hàm load dữ liệu từ Stored Procedure vào comHoaChatNhuom
        private void LoadDanhSachMarker()
        {
            try
            {
                CnPKham(); // Mở kết nối
                using (SqlCommand cmd = new SqlCommand("USP_LayDanhSachMarker", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TinhTrang", 0); // Lấy tất cả trạng thái hoặc truyền giá trị cụ thể nếu cần

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Gán dữ liệu vào comHoaChatNhuom
                        comHoaChatNhuom.Properties.DataSource = dt;
                        comHoaChatNhuom.Properties.DisplayMember = "TenMarker"; // Hiển thị tên Marker
                        comHoaChatNhuom.Properties.ValueMember = "IDMarker"; // Giá trị là IDMarker

                        // Xóa các mục hiện tại trong Items
                        comHoaChatNhuom.Properties.Items.Clear();

                        // Thêm các mục vào Items với thông tin tùy chỉnh
                        foreach (DataRow row in dt.Rows)
                        {
                            string displayText = $"{row["IDMarker"]} - {row["TenMarker"]} ({row["MoTa"]})";
                            comHoaChatNhuom.Properties.Items.Add(new CheckedListBoxItem(row["IDMarker"], displayText));
                        }

                        // Đặt giá trị mặc định
                        comHoaChatNhuom.Properties.NullText = "Chọn Marker";
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách Marker: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="func"></param>
        ///// <param name="listParam"></param>
        ///// <returns></returns>
        //public String makeLoginParam(String func, params String[] listParam)
        //{
        //    String strParam = "{\"func\":\"" + func + "\",\"uuid\":\"\",\"params\":[";
        //    if (listParam.Length > 0)
        //    {
        //        for (int i = 0; i < listParam.Length - 1; i++)
        //        {
        //            strParam += "\"" + listParam[i] + "\",";
        //        }
        //        strParam += "\"" + listParam[listParam.Length - 1] + "\"";
        //    }
        //    strParam += "]}";

        //    return strParam;
        //}

        //public String makeRegisterParam(string uuid, string classname
        //                                , string func, params String[] listParam)
        //{
        //    String strParam = "{\"class\":\"" + classname + "\","
        //                    + "\"func\":\"" + func + "\","
        //                    + "\"uuid\":\"" + uuid + "\",\"params\":[";
        //    if (listParam.Length > 0)
        //    {
        //        for (int i = 0; i < listParam.Length - 1; i++)
        //        {
        //            strParam += "\"" + listParam[i] + "\",";
        //        }
        //        strParam += "\"" + listParam[listParam.Length - 1] + "\"";
        //    }
        //    strParam += "]}";

        //    return strParam;
        //}

        //public String makeUpdParam(string uuid, string classname,
        //                            string func, string Resutl, int Status,
        //                            string Sophieu, string ngayThang, params String[] listParam)
        //{
        //    String strParam = "{"
        //                    + "\"class\": \"" + classname + "\","
        //                    + "\"func\": \"" + func + "\","
        //                    + "\"uuid\": \"" + uuid + "\","
        //                    + "\"params\": ["
        //                    + "\"" + Sophieu + "\","
        //                    + "\"" + ngayThang + "\",[";
        //    if (listParam.Length > 0)
        //    {
        //        for (int i = 0; i < listParam.Length - 1; i++)
        //        {
        //            strParam += "\"" + listParam[i] + "\",";
        //        }
        //        strParam += "\"" + listParam[listParam.Length - 1] + "\"";
        //    }
        //    strParam += "]," +
        //        "\"" + Resutl + "\"," +
        //        "\"" + Status + "\"" +
        //        "]" +
        //        "}";

        //    return strParam;
        //}

        //public CookieContainer cookie = new CookieContainer();
        //public string sendRequest(string reqData)
        //{
        //    HttpWebRequest request = null;
        //    HttpWebResponse response = null;
        //    if (uriString != null)
        //    {
        //        if (!String.IsNullOrEmpty(reqData))
        //        {
        //            request = (HttpWebRequest)WebRequest.Create(uriString);
        //            request.CookieContainer = cookie;
        //            request.Method = "POST";
        //            request.ContentLength = 0;
        //            request.ContentType = "Text/plain; charset=utf-8";
        //            var encoding = new UTF8Encoding();
        //            var bytes = Encoding.GetEncoding("UTF-8").GetBytes(reqData);
        //            request.ContentLength = bytes.Length;
        //            request.ServerCertificateValidationCallback
        //                = delegate (object sender, X509Certificate certificate
        //                            , X509Chain chain, SslPolicyErrors sslPolicyErrors)
        //                {
        //                    return true;
        //                };
        //            request.ServicePoint.Expect100Continue = false;
        //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //            using (var writeStream = request.GetRequestStream())
        //            {
        //                writeStream.Write(bytes, 0, bytes.Length);
        //            }
        //        }

        //        using (response = (HttpWebResponse)request.GetResponse())
        //        {
        //            var responseValue = String.Empty;

        //            if (response.StatusCode != HttpStatusCode.OK)
        //            {
        //                var message = String.Format("Request failed. Received HTTP {0}", response.StatusCode); throw new ApplicationException(message);
        //            }

        //            // grab the response 
        //            using (var responseStream = response.GetResponseStream())
        //            {
        //                if (responseStream != null)
        //                    using (var reader = new StreamReader(responseStream))
        //                    {
        //                        responseValue = reader.ReadToEnd();
        //                    }
        //            }
        //            return responseValue;
        //        }
        //    }
        //    else
        //    {
        //        Console.Write("-----------Loi ket noi kiem tra lai endpoint---------");
        //    }
        //    return null;
        //}

        void frm_thoatEven(object sender, object data)
        {
            dataRes = (int[])data;
            if ((int)dataRes[0] == 1)
            {
                lblKQ1.Text = "true";
            }
            else if ((int)dataRes[0] == 2)
            {
                lblKQ2.Text = "true";
            }
            else
            {
                lblKQ1.Text = "false";
                lblKQ2.Text = "false";
            }
            if ((int)dataRes[1] == 1)
            {
                lblReload.Text = "true";
                ReLoadForm(sender);
            }
        }
        
        private void btnThoat_Click(object sender, EventArgs e)
        {
            //Uit.it_Conn.disConnect();
            this.Close();
        }


        internal class ResInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string ngay { get; set; }
            public string result { get; set; }
        }

        internal class ConnInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string result { get; set; }
        }
        public string uriString = "";
        public string urlLogin = "";
        public string urlService = "";
        string UUID = "";

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachTheoTrangThai();
        }

        //ResInfo updTrangThaiBN(string trangthai)
        //{
        //    string responseValue = "";
        //    ResInfo resultReq = null;
        //    string reqData = "";
        //    //Danh mục khoa phòng chỉ định
        //    uriString = urlService;
        //    reqData = makeRegisterParam(UUID, "LISSvc", "LIS_Receive_Sample"
        //                            , new String[] {
        //                                            txtSoBN.Text,//@sophieu 
        //                                            txtSoTieuBan.Text,//@barcode 
        //                                            lblNgayChiDinh.Text,//@ngaychidinh 
        //                                            DateTime.Now.ToString("dd/MM/yyyy"),//@ngaytiepnhan 
        //                                            DateTime.Now.ToString("HH:mm"),//@giotiepnhan                                                   
        //                                            trangthai,//@trangthai 
        //                        });
        //    responseValue = sendRequest(reqData);
        //    resultReq = JsonConvert.DeserializeObject<ResInfo>(responseValue);
        //    //ResInfo rs = Uit.it_Parse.ToInteger( resultReq.error_code);
        //    return resultReq;
        //}        

        bool checkXacNhan()
        {
            bool rs = true;
            //
            if ((string)txtSoTieuBan.Text == "")
            {
                dxErrorProvider1.SetError(txtSoTieuBan, "Xin hãy chọn dịch vụ!");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)comDVLayMau.EditValue == "")
            {
                dxErrorProvider1.SetError(comDVLayMau, "Xin hãy chọn đơn vị gửi mẩu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtSoHS.Text == "")
            {
                dxErrorProvider1.SetError(txtSoHS, "Xin hãy nhập mã bệnh nhân");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtSoBN.Text == "")
            {
                dxErrorProvider1.SetError(txtSoBN, "Xin hãy nhập số biên lai");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtChuanDoan.Text == "")
            {
                dxErrorProvider1.SetError(txtChuanDoan, "Xin hãy nhập chẩn đoán");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtChatBP.Text == "")
            {
                dxErrorProvider1.SetError(txtChatBP, "Xin hãy nhập chất bệnh phẩm");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)txtSlgMau.Text == "")
            {
                dxErrorProvider1.SetError(txtSlgMau, "Xin hãy nhập số lượng mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)comDichVu.EditValue == "")
            {
                dxErrorProvider1.SetError(comDichVu, "Xin hãy nhập số lượng mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)comDVLayMau.EditValue == "")
            {
                dxErrorProvider1.SetError(comDVLayMau, "Xin hãy chọn đơn vị lấy mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if (Uit.it_Parse.ToString(comDDCoDinh.EditValue) == "")
            {
                dxErrorProvider1.SetError(comDDCoDinh, "Xin hãy chọn dung dịch cố định mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            } 

            return rs;
        }

        /// <summary>
        /// Ham tao so tieu ban cho cac chung tu theo quy uoc:
        /// GPB: Byy-xxxxx; PAP: Pyy-xxxxx; 
        /// FNA: Cyy-xxxxx; Cat Lanh: FSyy-xxxx;
        /// </summary>
        /// <param name="loaiSo">FS = 3;GPB = 4;PAP = 5;FNA = 6;</param>
        /// <param name="leng">Cat lanh = 4; GPB,PAP,FNA: 5</param>
        /// <returns>chuoi so tieu ban thoe quy uoc tren</returns>
        public string TaoSoTB(int loaiSo, int leng)
        {
            int soTB = 0;
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = 0;
            string sox = "";
            string ssoTB = "";
            DataTable dtMax = TTXacNhanBUS.GetMax(loaiSo, nam, thang, conpk);
            if (dtMax != null)
            {
                if (dtMax.Rows.Count > 0)
                {
                    soTB = int.Parse(dtMax.Rows[0]["SoMax"].ToString()) + 1;

                    if(leng==4)
                        ssoTB = soTB.ToString("0000");
                    else
                        ssoTB = soTB.ToString("00000");
                    sox = dtMax.Rows[0]["KyHieu"].ToString()
                        + dtMax.Rows[0]["Nam"].ToString()
                        +"-" + ssoTB;
                }
                else
                {
                    dtMax = TTXacNhanBUS.GetMax(loaiSo, nam-1, thang, conpk);
                    soTB = 1;
                    if (leng == 4)
                        ssoTB = soTB.ToString("0000");
                    else
                        ssoTB = soTB.ToString("00000");
                    sox = dtMax.Rows[0]["KyHieu"].ToString()
                        + nam + "-" + ssoTB;
                }
            }
            return sox;
        }
        
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {               
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                string MaDonVi = DTO.UserDTO.MaDonVi;
                int LoaiBN = 1;// int.Parse(graLoaiBenhNhan.EditValue.ToString());
                
                if (LuuXacNhanMau(xn))
                {                 
                    // INSERT nhận mẫu và cập nhật số đã hoàn tất trong cùng transaction.
                }
                else
                {
                    throw new InvalidOperationException(
                        "Không ghi được dữ liệu tiếp nhận. Số tiêu bản chưa được cập nhật.");
                }
                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private bool LuuXacNhanMau(TTXacNhanDTO xn)
        {
            int loaiSTB = int.Parse(txtLoaiBenhPham.Text);
            int doDaiSo = loaiSTB == 3 ? hensu.LengSoCatLanh : hensu.LengTeBao;
            int maxTB = int.Parse(Right(txtSoTieuBan.Text, doDaiSo));
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = DateTime.Today.Month;

            return TTXacNhanBUS.XacNhanMau(
                xn, loaiSTB, nam, thang, maxTB, true, conpk);
        }

        private bool dangBoXacNhan;

        private async void btnBoXacNhan_Click(object sender, EventArgs e)
        {
            if (dangBoXacNhan) return;
            string soTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim();
            try
            {
                if (soTieuBan.Length == 0)
                    throw new InvalidOperationException("Chưa chọn số tiêu bản cần bỏ xác nhận.");
                CnPKham();
                TrangThaiTiepNhanDTO state = TTXacNhanBUS.GetTrangThaiTiepNhan(soTieuBan, conpk);
                if (!state.TonTai)
                    throw new InvalidOperationException("Hồ sơ tiếp nhận không còn tồn tại.");
                if (state.CoKetQua || state.DaPhatHanh)
                    throw new InvalidOperationException("Số tiêu bản đã có kết quả, không được bỏ xác nhận.");
                if (MessageBox.Show(this, "Bỏ xác nhận số tiêu bản " + soTieuBan +
                    "?\r\nDữ liệu nhận mẫu, đại thể, block và hình ảnh liên quan sẽ bị xóa.",
                    "Xác nhận bỏ tiếp nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                dangBoXacNhan = true;
                btnBoXacNhan.Enabled = false;
                var result = await Infrastructure.ReceivingCancellation.CancelAsync(
                    soTieuBan, state.IDChiTietChiDinh ?? 0, UserDTO.Id);
                if (IsDisposed || Disposing) return;
                try { btnTim_Click(sender, e); }
                catch (Exception reloadError)
                {
                    Infrastructure.Logger.Error("Đã bỏ xác nhận GPB nhưng không tải lại danh sách. SoTieuBan=" + soTieuBan, reloadError);
                }
                MessageBox.Show(this, result.Message, "Bỏ xác nhận", MessageBoxButtons.OK,
                    result.HasImageWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Bỏ xác nhận danh sách nhận mẫu | SoTieuBan=" + soTieuBan, ex);
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, "Không thể bỏ xác nhận",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangBoXacNhan = false;
                if (!IsDisposed && !Disposing)
                {
                    try
                    {
                        var state = TTXacNhanBUS.GetTrangThaiTiepNhan(
                            (txtSoTieuBan.Text ?? string.Empty).Trim(), conpk);
                        btnBoXacNhan.Enabled = state.TonTai && !state.CoKetQua && !state.DaPhatHanh;
                    }
                    catch (Exception refreshError) { Infrastructure.Logger.Error("Không tải lại được nút bỏ xác nhận.", refreshError); }
                }
            }
        }

        private void gridMain_Click(object sender, EventArgs e)
        {
            btnUpdInf_BN.Enabled = false;
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr != null)
                {
                    //set value to information panel
                    txtSoHS.Text        = dr["sohs"].ToString();
                    txtSoBN.Text        = dr["sobn"].ToString();
                    string dvcode       = dr["dvucode"].ToString();
                    comDichVu.EditValue = dvcode;
                    txtHoTen.Text       = dr["hoten"].ToString();
                    txtTuoi.Text    = dr["namsinh"].ToString();
                                       // + "(" + dr["tuoi"].ToString() + " Tuổi)";
                    lblNam.Text         = dr["namsinh"].ToString();
                    lblGioi.Text        = dr["gioi"].ToString();
                    txtNamSinh.Text = dr["namsinh"].ToString();
                                       // + "(" + dr["tuoi"].ToString() + " Tuổi)";
                    txtSlgMau.Text      = dr["SoluongBP"].ToString(); 
                    //txtSoNVien.Text     = dr["sonhapvien"].ToString();
                    txtdiachi.Text      = dr["diachi"].ToString();
                    txtChatBP.Text      = dr["chatbp"].ToString();
                    txtPara.Text        = dr["para"].ToString();
                    lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime(dr["NgayChiDInh"]).ToString("dd/MM/yyyy");
                    if (dr["ngaylaymau"].ToString() != "")
                    {
                        datNgayLayMau.EditValue =
                            DateTime.Parse(dr["ngaylaymau"].ToString()).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        datNgayLayMau.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    if (dr["NgayNhan"].ToString() != "")
                    {
                        datNgayNhanMau.EditValue =
                            DateTime.Parse(dr["NgayNhan"].ToString()).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        datNgayNhanMau.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    if (Uit.it_Parse.ToBoolean(dr["gioi"].ToString()) == true)
                    {
                        radGioiTinh.EditValue = 1;
                    }
                    else
                    {
                        radGioiTinh.EditValue = 0;
                    }

                    txtSoDT.Text            = dr["DienThoai"].ToString();
                    lblngaygui.Text         = dr["ngaynhan"].ToString();
                    lblngaylay.Text         = dr["ngaylaymau"].ToString();
                    comDVLayMau.EditValue   = dr["IDDViGuiMau"].ToString();
                    comPTV.EditValue        = dr["ptvid"].ToString();
                    comDDCoDinh.EditValue   = dr["IDdungdichcd"].ToString();
                    txtSoTieuBan.Text       = dr["SoTieuBan"].ToString();
                    var cancellationState = TTXacNhanBUS.GetTrangThaiTiepNhan(txtSoTieuBan.Text, conpk);
                    btnUpdInf_BN.Enabled = cancellationState.TonTai && !cancellationState.DaPhatHanh;
                    btnBoXacNhan.Enabled = !dangBoXacNhan && cancellationState.TonTai &&
                        !cancellationState.CoKetQua && !cancellationState.DaPhatHanh;
                    txtChuanDoan.Text       = dr["chandoan"].ToString();
                    comDVChiDinh.EditValue       = dr["madonvi"].ToString();

                    comDichVu.Text = dr["dvucode"].ToString();
                    comPPMo.EditValue = dr["ppmoid"].ToString();
                    txtSlgMau.Text = dr["SlgMau"].ToString();
                    comDSDoiTac.EditValue = Uit.it_Parse.ToInteger(dr["IDDoiTac"].ToString());
                    lblDonGia.Text = Uit.it_Parse.ToInteger(dr["DonGia"].ToString()).ToString("#,#");
                    graLoaiBenhNhan.EditValue = Uit.it_Parse.ToInteger(dr["DoiTuong"]);
                    comSale.EditValue = dr["IDNhanVienSale"].ToString();
                    lblTyLeCK.Text = dr["TyleCK"].ToString();
                    txtDienGiaiPPMo.Text = dr["DienGiaiPPMo"].ToString();

                    // Cập nhật hiển thị comHoaChatNhuom
                    for (int i = 0; i < comHoaChatNhuom.Properties.Items.Count; i++)
                    {
                        comHoaChatNhuom.Properties.Items[i].CheckState = CheckState.Unchecked;
                    }
                    comHoaChatNhuom.EditValue = dr["IDMarker"].ToString();
                    comHoaChatNhuom.RefreshEditValue();
                }                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void gridMain_KeyUp(object sender, KeyEventArgs e)
        {
            gridMain_Click( sender,  e);
        }

        private void ReLoadForm(object sender)
        {
            EventArgs e = new EventArgs ();
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_TextChanged(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_Validated(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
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

        private void griddsBenhNhan_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            txtSoTieuBan.Enabled = true;
        }

        private void btnNhapTin_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr == null)
                {
                    return;
                }
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                if (LuuXacNhanMau(xn))
                {
                    ////update process
                    //int nLoaiBN = int.Parse(graLoaiBenhNhan.EditValue.ToString());
                    //TTXacNhanBUS.UpdateProcess(xn.SoBN, xn.SoHS, xn.SoNV
                    //                           , xn.DVuCode, true, nLoaiBN, conpk, UserDTO.MaDonVi);
                 
                    // INSERT nhận mẫu và cập nhật số đã hoàn tất trong cùng transaction.
                }
                else
                {
                    throw new InvalidOperationException(
                        "Không ghi được dữ liệu tiếp nhận. Số tiêu bản chưa được cập nhật.");
                }
                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        //private void graLoaiBenhNhan_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (graLoaiBenhNhan.EditValue.ToString() == "2")
        //    {
        //        lblNgayTao.Visible = true;
        //        lblNgayTaotime.Visible = true;
        //    }
        //    else
        //    {
        //        lblNgayTao.Visible = false;
        //        lblNgayTaotime.Visible = false;
        //    }
        //}

        private void btnNhapKetQua_Click(object sender, EventArgs e)
        {

        }

        void CreSoTieuBan()
        {
            // tao so tieu ban(So Do)                        
            string SoTieuBan = "";
            txtmaxTB.Text = "0";
            string dvcode = comDichVu.EditValue.ToString();
            if (dvcode == "")
                return;
            //get loai
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(dvcode, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());
            switch (NhomPL)
            {
                case 1://CL
                    SoTieuBan = TaoSoTB(hensu.FS, hensu.LengSoCatLanh);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengSoCatLanh);
                    txtLoaiBenhPham.Text = hensu.FS.ToString();
                    break;
                case 2://GPB
                    SoTieuBan = TaoSoTB(hensu.GPB, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.GPB.ToString();
                    break;
                case 3://FNA
                    SoTieuBan = TaoSoTB(hensu.FNA, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.FNA.ToString();
                    break;
                case 4://PAP
                    SoTieuBan = TaoSoTB(hensu.PAP, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.PAP.ToString();
                    comDVLayMau.EditValue = "DR";
                    break;
                case 7://hmmd
                    SoTieuBan = TaoSoTB(hensu.HMMD, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.HMMD.ToString();
                    break;
                case 8://nhuom dat biet
                    SoTieuBan = TaoSoTB(hensu.SPG, hensu.LengTeBao);
                    txtmaxTB.Text = Right(SoTieuBan, hensu.LengTeBao);
                    txtLoaiBenhPham.Text = hensu.SPG.ToString();
                    break;
            }

            txtSoTieuBan.Text = SoTieuBan;
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            CreSoTieuBan();
            initControl(this);
            dxErrorProvider1.ClearErrors();
        }

        private void comDichVu_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit selectedRows = (SearchLookUpEdit)sender;
            DataRowView dr = (DataRowView)selectedRows.Properties.View.GetRow(selectedRows.Properties.GetIndexByKeyValue(selectedRows.EditValue));
            if (dr != null)
            {
                lblDVCode.Text = dr.Row[0].ToString();
                //lblDonGia.Text = dr.Row[2].ToString();
                //lblSoTien.Text = Uit.it_Parse.ToInteger(dr.Row[2]).ToString("#,#");
                //CreSoTieuBan();
            }
            else
            {
                lblDVCode.Text = "";
                
            }
            
        }

        private void btnUpdInf_BN_Click(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                var state = TTXacNhanBUS.GetTrangThaiTiepNhan(
                    (txtSoTieuBan.Text ?? string.Empty).Trim(), conpk);
                if (!state.TonTai || state.DaPhatHanh)
                {
                    btnUpdInf_BN.Enabled = false;
                    MessageBox.Show(state.TonTai
                        ? "Số tiêu bản đã ký số hoặc phát hành kết quả nên không được cập nhật thông tin."
                        : "Không tìm thấy hồ sơ tiếp nhận cần cập nhật.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var xn = setDataXacNhan();
                if (TTXacNhanBUS.Upd_TT_BenhNhan(xn, conpk))
                {
                    MessageBox.Show("Update thành công");
                    btnTim_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                btnUpdInf_BN.Enabled = false;
                MessageBox.Show("Không cập nhật được thông tin tiếp nhận.\r\n\r\n" + ex.Message,
                    "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            string fileName = "";
            SaveFileDialog oSaveFileDialog = new SaveFileDialog();
            oSaveFileDialog.Filter = "All files (*.*) | *.*";
            if (oSaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                fileName = oSaveFileDialog.FileName;
                //string extesion = Path.GetExtension(fileName);
                //switch (extesion)
                //{
                //    case ".txt"://do something here 
                //        break;
                //    case ".xls"://do something here 
                //        break;
                //    default://do something here
                //        break;
                //}
                gridMain.ExportToXlsx(fileName);
            }
            
        }

        private void groupControl2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comDVChiDinh_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void comSale_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra EditValue
                if (comSale.EditValue == null)
                {
                    lblTyLeCK.Text = "N/A";
                    return;
                }

                int maNhanVien;
                // Ép kiểu EditValue thành int (MA_NHANVIEN)
                if (!int.TryParse(comSale.EditValue.ToString(), out  maNhanVien))
                {
                    XtraMessageBox.Show("Giá trị nhân viên không hợp lệ.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblTyLeCK.Text = "N/A";
                    return;
                }
                SearchLookUpEdit selectedRows = (SearchLookUpEdit)sender;
                DataRowView dr = (DataRowView)selectedRows.Properties.View.GetRow(selectedRows.Properties.GetIndexByKeyValue(selectedRows.EditValue));
                if (dr != null)
                {
                    lblTyLeCK.Text = dr.Row["TY_LE"].ToString();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format("Lỗi khi hiển thị tỷ lệ chiết khấu: {0}", ex.Message),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTyLeCK.Text = "N/A";
            }
        }

        private void ShowPopupCombo(object sender, EventArgs e)
        {
            // Ép kiểu sender về ComboBoxEdit
            SearchLookUpEdit combo = sender as SearchLookUpEdit;

            // Kiểm tra nếu dropdown chưa được mở
            if (combo != null && !combo.IsPopupOpen)
            {
                combo.ShowPopup(); // Mở danh sách dropdown
            }
        }

        private void SafeAssignText(DataRowView dr, string columnName, TextEdit target)
        {
            try
            {
                if (target == null) return;
                if (dr.Row.Table.Columns.Contains(columnName))
                {
                    var val = dr[columnName];
                    target.Text = val == DBNull.Value ? string.Empty : val.ToString();
                }
            }
            catch { }
        }
        private void comBNNgoai_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Thử ép kiểu về SearchLookUpEdit giống các handler khác trong form
                var selectedRows = sender as SearchLookUpEdit;
                if (selectedRows == null)
                {
                    return; // Không hỗ trợ kiểu control khác
                }

                var idx = selectedRows.Properties.GetIndexByKeyValue(selectedRows.EditValue);
                if (idx < 0) return;
                DataRowView dr = selectedRows.Properties.View.GetRow(idx) as DataRowView;
                if (dr == null) return;

                // Map một số cột thường dùng nếu tồn tại
                SafeAssignText(dr, "tenbn", txtHoTen);
                SafeAssignText(dr, "para", txtPara);
                SafeAssignText(dr, "sohoso", txtSoHS);
                SafeAssignText(dr, "idbn", txtSoBN);
                SafeAssignText(dr, "namsinh", txtTuoi);
                SafeAssignText(dr, "sodt", txtSoDT);
                txtChatBP.Text = "Cổ tử cung trong và Cổ tử cung Ngoài";
                // diachi: nếu trống thì thay bằng tenpk
                if (txtdiachi != null)
                {
                    string diachi = dr.Row.Table.Columns.Contains("diachi") && dr["diachi"] != DBNull.Value ? dr["diachi"].ToString() : string.Empty;
                    if (string.IsNullOrWhiteSpace(diachi))
                    {
                        string tenpk = dr.Row.Table.Columns.Contains("tenpk") && dr["tenpk"] != DBNull.Value ? dr["tenpk"].ToString() : string.Empty;
                        txtdiachi.Text = tenpk;
                    }
                    else
                    {
                        txtdiachi.Text = diachi;
                    }
                }

                SafeAssignText(dr, "chandoan", txtChuanDoan);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi chọn dữ liệu từ MDB: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đọc một bảng từ file MDB với fallback giữa ACE và JET providers
        private DataTable LoadTableFromMdb(string mdbPath, string tableName)
        {
            // Ưu tiên ACE, fallback JET (tùy driver được cài trên máy)
            string[] providers = new[]
            {
                $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={mdbPath};Persist Security Info=False;",
                $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbPath};Persist Security Info=False;"
            };

            foreach (var connStr in providers)
            {
                try
                {
                    using (var conn = new OleDbConnection(connStr))
                    using (var cmd = new OleDbCommand($"SELECT * FROM [{tableName}]", conn))
                    using (var da = new OleDbDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        conn.Open();
                        da.Fill(dt);
                        if (dt.Columns.Count > 0)
                            return dt; // thành công
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"OleDb provider failed: {ex.Message}");
                    // Thử provider tiếp theo
                }
            }

            return null;
        }

        // Tạo cột _Display để hiển thị đẹp trong combobox nếu có các cột quen thuộc
        private void EnsureDisplayColumns(DataTable dt)
        {
            try
            {
                if (dt == null) return;
                if (!dt.Columns.Contains("_Display"))
                    dt.Columns.Add("_Display", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    // Ưu tiên ghép HoTen + (NamSinh) + SoBN/SoHS + SoTieuBan nếu có
                    string hoTen = SafeGet(row, "HoTen");
                    string namSinh = SafeGet(row, "NamSinh");
                    string soBN = SafeGet(row, "SoBN");
                    string soHS = SafeGet(row, "SoHS");
                    string soTB = SafeGet(row, "SoTieuBan");

                    string display = hoTen;
                    if (!string.IsNullOrWhiteSpace(namSinh)) display += $" ({namSinh})";
                    if (!string.IsNullOrWhiteSpace(soBN)) display += $" - BN:{soBN}";
                    else if (!string.IsNullOrWhiteSpace(soHS)) display += $" - HS:{soHS}";
                    if (!string.IsNullOrWhiteSpace(soTB)) display += $" - STB:{soTB}";

                    // Nếu vẫn rỗng, fallback về giá trị cột đầu tiên
                    if (string.IsNullOrWhiteSpace(display))
                        display = row[0]?.ToString() ?? string.Empty;

                    row["_Display"] = display;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"EnsureDisplayColumns error: {ex.Message}");
            }
        }

        private string SafeGet(DataRow row, string col)
        {
            return row.Table.Columns.Contains(col) && row[col] != DBNull.Value ? row[col].ToString() : string.Empty;
        }

        private string FirstExistingColumn(DataTable dt, IEnumerable<string> candidates)
        {
            foreach (var c in candidates)
            {
                if (dt.Columns.Contains(c)) return c;
            }
            return null;
        }


        private void btnLoadFileMDF_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Title = "Chọn file MDB để tải dữ liệu";
                    dlg.Filter = "Access Database (*.mdb)|*.mdb|All files (*.*)|*.*";
                    dlg.Multiselect = false;

                    if (dlg.ShowDialog(this) != DialogResult.OK)
                        return;

                    string filePath = dlg.FileName;
                    if (!File.Exists(filePath))
                    {
                        XtraMessageBox.Show("File không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Đọc bảng KetQuaPapMear từ file MDB
                    DataTable dt = LoadTableFromMdb(filePath, "KetQuaPapMear");
                    if (dt == null || dt.Rows.Count == 0)
                    {
                        XtraMessageBox.Show("Không tìm thấy dữ liệu trong bảng KetQuaPapMear.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Tạo cột hiển thị thân thiện nếu có thể
                    EnsureDisplayColumns(dt);

                    // Gán nguồn dữ liệu vào comBNNgoai (hỗ trợ LookUpEdit/SearchLookUpEdit)
                    if (comBNNgoai != null)
                    {
                        comBNNgoai.Properties.DataSource = dt;

                        // Ưu tiên các cột khóa/giá trị phổ biến nếu tồn tại
                        string valueMember = FirstExistingColumn(dt, new[] { "SoBN", "SoHS", "ID", "SoTieuBan" }) ?? dt.Columns[0].ColumnName;
                        string displayMember = dt.Columns.Contains("_Display") ? "_Display" : (FirstExistingColumn(dt, new[] { "HoTen", "SoTieuBan", "SoBN", "SoHS" }) ?? valueMember);

                        comBNNgoai.Properties.ValueMember = valueMember;
                        comBNNgoai.Properties.DisplayMember = displayMember;

                        // Một số cấu hình UI cơ bản (nếu là SearchLookUpEdit/LookUpEdit)
                        try
                        {
                            comBNNgoai.Properties.NullText = "Chọn bệnh nhân (từ MDB)";
                            comBNNgoai.Properties.ImmediatePopup = true;
                        }
                        catch { /* bỏ qua nếu control không hỗ trợ thuộc tính này */ }

                        // Tự động hiển thị popup cho người dùng chọn
                        try { comBNNgoai.ShowPopup(); } catch { }

                        XtraMessageBox.Show($"Đã nạp {dt.Rows.Count} dòng từ file MDB.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        XtraMessageBox.Show("Control comBNNgoai không tồn tại trên form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi đọc file MDB: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridMain_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                var view = griddsBenhNhan; // main view
                int rowHandle = view.FocusedRowHandle;
                if (rowHandle < 0) return;

                // Lấy SoTieuBan & IDLoai từ datasource
                object soTieuBanObj = view.GetRowCellValue(rowHandle, "SoTieuBan");
                object idLoaiObj = view.GetRowCellValue(rowHandle, "IDLoai");
                if (soTieuBanObj == null || soTieuBanObj == DBNull.Value) return;
                string soTieuBan = soTieuBanObj.ToString();
                int idLoai = 0;
                if (idLoaiObj != null && idLoaiObj != DBNull.Value)
                    int.TryParse(idLoaiObj.ToString(), out idLoai);

                CnPKham();
                string manHinhNhapKQ = DanhMucSoTieuBanBUS.GetManHinhNhapKetQua(
                    idLoai, conpk);
                Form frmKQ = KetQuaFormFactory.Create(
                    manHinhNhapKQ, idLoai, soTieuBan);
                if (frmKQ != null)
                    frmKQ.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }
        //private void comDVChiDinh_Enter(object sender, EventArgs e)
        //{
        //    ShowPopupCombo(object sender)
        //}

    }
}
