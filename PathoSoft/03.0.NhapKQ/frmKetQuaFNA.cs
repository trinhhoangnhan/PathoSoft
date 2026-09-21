using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DShowNET;
using DShowNET.Device;
using DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmKetQuaFNA : DevExpress.XtraEditors.XtraForm
    {
        public frmKetQuaFNA()
        {
            InitializeComponent();
            initControl(this);
            ByTB = 1;
        }
        TTXacNhanDTO _xn;
        public TTXacNhanDTO Xn
        {
            get { return _xn; }
            set { _xn = value; }
        }

        public frmKetQuaFNA(string sotieuban)
        {
            InitializeComponent();
            initControl(this);
            txtSoTieuBan.Text = sotieuban;
            ByTB = 1;
        }
        internal class ResInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string ngay { get; set; }
            public string result { get; set; }
        }

        private TTKetQuaDTO kq = new TTKetQuaDTO();

        string _sThuMucLuu;
        public string sThuMucLuu
        {
            get { return _sThuMucLuu; }
            set { _sThuMucLuu = value; }
        }
        //1: nhập kết quả theo số tiêu bản
        //0: nhâp kết quả theo cách truyền thống
        private int ByTB = 0;

        private Bitmap bmHinh1 = null;
        private Bitmap bmHinh2 = null;
        private Bitmap bmHinh3 = null;
        private Bitmap bmHinh4 = null;
        private int ketqua = 0;
        private int flagLuu = 1;
        private int flagKQ = 0;
        private int lan = 0;
        private DateTime cDate = DateTime.Today;//ngay xac nha cua ket qua
        private DateTime cDate2 = DateTime.Today;//ngay xac nha cua ket qua
        private int[] dataTran = new int[4];//dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
        private static string strPathHinh = "";
        public void getPathStrHinh()
        {
            strPathHinh = "";
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, conpk);
            if (dtUrl != null)
            {
                strPathHinh = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }
        }

        public delegate void MyDelege2(object sender, Object data);
        public event MyDelege2 thoatEven;

        private int[] isImg= new int[4]{0,0,0,0};
        private MemoEdit edit;
        private DataView dvVietTat = null;

        public frmKetQuaFNA(TTXacNhanDTO xnf)
        {
            InitializeComponent();
            Xn = xnf;
            initControl(this);
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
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

        private void initControl(Control ctrl)
        {

            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl.Tag == "text")
            {
                ctrl.Text = "";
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

        #region init_camera


        #endregion

        private void LuuImage(string PreName, int imgTimes)
        {
            string sotieuban = txtSoTieuBan.Text;
            string[] words = txtSoBN.Text.Split(new string[] { "*" }, StringSplitOptions.None);
            string sobn = "";
            if (words.Length > 1)
                sobn = words[0] + "_" + words[1];
            else
                sobn = txtSoBN.Text;

            string ThuMucLuu = sThuMucLuu;

            string pathHinh1Ser = "";
            string pathStr = "";
        
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(lblDVCode.Text, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());

            pathStr = pathTemp + PreName + sotieuban + ".jpg";
          
            pathHinh1Ser = ThuMucLuu + PreName + sotieuban + ".jpg";

            //save image to temp directory
            if (imgTimes == 1)
            {
                if (pic1.Image != null)
                {
                    pic1.Image.Save(pathStr, ImageFormat.Jpeg);                    
                    LoadHinh(pic1, pathStr); ;
                }
            }
            if (imgTimes == 2)
            {
                if (pic2.Image != null)
                {
                    pic2.Image.Save(pathStr, ImageFormat.Jpeg);                   
                    pic2.Image = null;
                    LoadHinh(pic2, pathStr);
                }
            }

            if (File.Exists(pathStr))
            {
                isImg[0] = 1;
                /// if not exists directory then create directory
                if (!Directory.Exists(ThuMucLuu))
                {
                    Directory.CreateDirectory(ThuMucLuu);
                }
                ///delete if exists
                if (File.Exists(pathHinh1Ser))
                {
                    File.Delete(pathHinh1Ser);
                }
                //copy hinh to server
                File.Copy(pathStr, pathHinh1Ser);

                ///delete file local
                File.Delete(pathStr);
            }
        }

        private void loadComboBox()
        {          

            DataTable dtBSCD = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
    
            //list phau thuat vien
            comPTV.Properties.DataSource = dtBSCD;
            DataTable dtbs = GetThongTinSearchBUS.SearchDSBacSi(conpk);
            comBacSi.Properties.DataSource = dtbs;
            comKTV.Properties.DataSource = GetThongTinSearchBUS.SearchDSKTV(conpk);
            DataTable dtDVi = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDonVi.Properties.DataSource = dtDVi;
            comDViGuiMau.Properties.DataSource = dtDVi;
                       
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = 100;
        }

        private void loadTTHC()
        {
            //set thong tin hanh chinh cua benh nha
            txtHoTen.Text = Xn.HoTen;
            int Tuoi = DateTime.Today.Year - Convert.ToInt32(Xn.NamSinh);
            txtTuoi.Text = Xn.NamSinh.ToString();
            if (Uit.it_Parse.ToBoolean(Xn.Gioi) == true)
                txtGioi.Text = "Nam";
            else
                txtGioi.Text = "Nữ";
            txtNghe.Text = Xn.DienThoai;
            txtSoHS.Text = Xn.SoHS;
            txtSoBN.Text = Xn.SoBN;
            txtDichVu.Text = Xn.TenDVu;
            txtSoNVien.Text = Xn.SoNV;
            txtChuanDoan.Text = Xn.ChuanDoan;
            IDBacSiCD.Text = Xn.IDBacSiCD.ToString();
            PTVien.Text = Xn.PTVien.ToString();
            loadComboBox();
            txtSoTieuBan.Text = Xn.SoTieuBan;
        }

        private void processPhatHanh(bool status)
        {
            btnCapnhat.Enabled = status;
            btnLuuKetQua.Enabled = status;
            btnCapnhat.Enabled = status;
            btnSuaKQ.Enabled = status;
        }

        private void loadKQ()
        {
            //load lai kq
            DataTable dt = KQBUS.GetKetQua(txtSoBN.Text, txtSoHS.Text, txtSoTieuBan.Text,3, conpk);          
            if (dt.Rows.Count > 0)
            {
                comBacSi.EditValue  = dt.Rows[0]["IDBacSiTH"].ToString();              
                comKTV.EditValue    = dt.Rows[0]["IDKTV"].ToString();
                txtSoTieuBan.Text   = dt.Rows[0]["SoTieuBan"].ToString();
              
                //neu da co ket qua
                if (dt.Rows[0]["KQDaiThe_Uni"].ToString() != "" 
                    || dt.Rows[0]["KQViThe_Uni"].ToString() != " ")
                {
                    
                    pnlKQ.Enabled           = false;
                    pnlKQ_ENG.Enabled       = false;                   
                    btnLuuKetQua.Enabled    = false;
                    btnSuaKQ.Enabled        = true;

                    txtDaiThe_VIE.Text  = dt.Rows[0]["KQDaiThe_Uni"].ToString();
                    txtViThe_VIE.Text   = dt.Rows[0]["KQViThe_Uni"].ToString();
                    txtKetLuan_VIE.Text = dt.Rows[0]["KetLuan_Uni"].ToString();

                    txtDaiThe_ENG.Text  = dt.Rows[0]["KQDaiThe"].ToString().Trim();
                    txtViThe_ENG.Text   = dt.Rows[0]["KQViThe"].ToString().Trim();
                    txtKetLuan_ENG.Text = dt.Rows[0]["KetLuan"].ToString().Trim();
                    //txtGhiChu.Text = dt.Rows[0]["GhiChu"].ToString();
                    lan         = 1;
                    isImg[0]    = 1;
                    Xn.KQ1      = txtSoTieuBan.Text;
                }
                else
                {
                    btnSuaKQ.Enabled = false;
                }
              
            }
            else//neu chua co ket qua
            {
                lan = 1;
                txtDaiThe_VIE.Text = string.Empty;
                txtViThe_VIE.Text = string.Empty;
                txtKetLuan_VIE.Text = string.Empty;
                txtDaiThe_VIE.Text = string.Empty;
                txtViThe_VIE.Text = string.Empty;
                txtKetLuan_VIE.Text = string.Empty;

                txtDaiThe_ENG.Text = string.Empty;
                txtViThe_ENG.Text = string.Empty;
                txtKetLuan_ENG.Text = string.Empty;
                txtDaiThe_ENG.Text = string.Empty;
                txtViThe_ENG.Text = string.Empty;
                txtKetLuan_ENG.Text = string.Empty;

                //txtGhiChu.Text = "";
                btnLuuKetQua.Enabled = true;
                btnSuaKQ.Enabled = false;
                //control cho truong hop chua co ket qua                                                                                                                                                              
                btnSuaKQ.Visible = true;
                btnCapnhat.Visible = false;
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                flagLuu = 0;
                flagKQ = 0;
                comBacSi.EditValue = 0;
                comKTV.EditValue = 0;
                //set so tieu ban Cyy-XXXXX
                if (ByTB != 1)
                    txtSoTieuBan.Text = Xn.SoTieuBan;
            }                       
        }

        private void setDataToForm()
        {
            //load lai thong tin hanh chinh cua benh nhan
            loadTTHC();
            //load lai ket qua cho benh nhan
            loadKQ();           
        }


        private void LoadHinh(PictureEdit edit, string pathStr)
        {
            if (File.Exists(pathStr))
            {
                if (edit.Name == "pic1")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh1;
                }

                if (edit.Name == "pic2")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh2;
                }
            }

        }

        string path = "";
     
        private string pathTemp = "";
        public string sThuGoc = "";
        
        Bitmap img;
        internal class ConnInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string result { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="func"></param>
        /// <param name="listParam"></param>
        /// <returns></returns>
        public String makeLoginParam(String func, params String[] listParam)
        {
            String strParam = "{\"func\":\"" + func + "\",\"uuid\":\"\",\"params\":[";
            if (listParam.Length > 0)
            {
                for (int i = 0; i < listParam.Length - 1; i++)
                {
                    strParam += "\"" + listParam[i] + "\",";
                }
                strParam += "\"" + listParam[listParam.Length - 1] + "\"";
            }
            strParam += "]}";

            return strParam;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uuid"></param>
        /// <param name="classname"></param>
        /// <param name="func"></param>
        /// <param name="listParam"></param>
        /// <returns></returns>
        public String makeRegisterParam(string uuid, string classname
                                        , string func, params String[] listParam)
        {
            String strParam = "{\"class\":\"" + classname + "\","
                            + "\"func\":\"" + func + "\","
                            + "\"uuid\":\"" + uuid + "\",\"params\":[";
            if (listParam.Length > 0)
            {
                for (int i = 0; i < listParam.Length - 1; i++)
                {
                    strParam += "\"" + listParam[i] + "\",";
                }
                strParam += "\"" + listParam[listParam.Length - 1] + "\"";
            }
            strParam += "]}";

            return strParam;
        }

        private void LoadLaiHinhKQ(string lanthu, PictureEdit pic1, PictureEdit pic2
                                   , ref Bitmap Hinh1, ref Bitmap Hinh2)
        {
            string pathTemp_x100 = Application.StartupPath + "\\PictureTemp" + "\\x100_"
                                   + lanthu.ToString() + ".jpg";
            //x100
            if (File.Exists(pathTemp_x100))
            {
                if (!File.Exists(sThuMucLuu + "\\x100_" + lanthu.ToString() + ".jpg"))
                {
                    File.Copy(pathTemp_x100, sThuMucLuu + "\\"
                        + "\\x100_" + lanthu.ToString() + ".jpg");
                }
            }

            string pathHinhDaLuu_x100 = sThuMucLuu
                + "\\x100_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathHinhDaLuu_x100))
            {
                Stream stream = File.Open(pathHinhDaLuu_x100, FileMode.Open,
                FileAccess.Read, FileShare.Delete);
                Bitmap m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();
                Hinh1 = m_Bitmap;
                LoadHinh(pic1, ref Hinh1);
            }
            else
            {
                Hinh1 = null;
                LoadHinh(pic1, ref Hinh1);
            }
            //x400
            string pathTemp_x400 = Application.StartupPath
                + "\\PictureTemp" + "\\x400_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathTemp_x400))
            {
                if (!File.Exists(sThuMucLuu + "\\x400_" + lanthu.ToString() + ".jpg"))
                {
                    File.Copy(pathTemp_x400, sThuMucLuu +
                        "\\x400_" + lanthu.ToString() + ".jpg");
                }
            }

            string pathHinhDaLuu_x400 = sThuMucLuu + "\\x400_" + lanthu.ToString() + ".jpg";
            if (File.Exists(pathHinhDaLuu_x400))
            {
                Stream stream = File.Open(pathHinhDaLuu_x400, FileMode.Open,
                FileAccess.Read, FileShare.Delete);
                Bitmap m_Bitmap = (Bitmap)Bitmap.FromStream(stream);
                stream.Close();
                Hinh2 = m_Bitmap;
                LoadHinh(pic2, ref Hinh2);
            }
            else
            {
                Hinh2 = null;
                LoadHinh(pic2, ref Hinh2);
            }
        }

        private void LoadHinh(PictureEdit edit, ref Bitmap bm)
        {
            edit.Image = bm;
        }

        private void LoadHinh()
        {
            //load lai hinh kq
            LoadLaiHinhKQ(txtSoTieuBan.Text, pic1, pic2, ref bmHinh1, ref bmHinh2);
        }

        public string urlLogin = "";
        public string urlService = "";
        private SequenceManager _seq;
        private void frmKetQua_Load(object sender, EventArgs e)
        {
            try
            {
                //urlLogin = "https://dakhoabuudien.vncare.vn/vnpthis/RestService";
                //urlService = "https://dakhoabuudien.vncare.vn/vnpthis/AjaxService";
                CnPKham();
                getPathStrHinh();
                CreateDir();
                if (ByTB != 1)
                {
                    setDataToForm();
                    //ptnByTB.Visible = false;
                }                
                loadComboBox();
               
                LoadHinh();
                if (txtKetLuan_VIE.Text != "")
                    flagKQ = 1;
                btngo_Click(sender, e);
                dvVietTat = VietTatBUS.GetVietTatAll(conpk).DefaultView;
                dvVietTat.Sort = "ChuTat";
                _seq = new SequenceManager(txtSoTieuBan, btnPrevious, allowExpand: true, minValue: 1);
                ///***++++++++++++++++++phan của chuc nang chup hinh++++++++++++++++++++++++++++*/

                ///***+++++++++++++END phan của chuc nang chup hinh+++++++++++++++++++++++++++++++++*/
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        } 

        void frm_thoatEven(object sender, object data)
        {
            LoadHinh();
            isImg = (int[])data;
        }

        private void btnChupHinh_Click(object sender, EventArgs e)
        {
            try
            {
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void ClearHinh(ref PictureEdit pic, ref Bitmap hinh)
        {
            if (hinh != null)
            {
                hinh.Dispose();
                hinh = null;
                pic.Image = null;
                pic.Refresh();                
            }            
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ == 0)
                {
                    DialogResult result = MessageBox.Show("Bạn Chưa lưu kết quả./n" +
                        " Bạn có muốn lưu kết quả không ?", "Thông báo", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        btnLuuKetQua_Click(sender, e);
                    }
                }
                ClearHinh(ref pic1,ref bmHinh1);
                ClearHinh(ref pic2, ref bmHinh2);
               
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }          
        }

        private void CreateDir()
        {
            string goc = strPathHinh;
            DateTime dt;
            if (Xn != null)
                dt = Uit.it_Parse.ToDateTime(Xn.NgayNhan);
            else
                dt = DateTime.Today;
            string namthang = dt.Year.ToString() + Uit.it_String.Right("0" + dt.Month.ToString(), 2);
            if (!Directory.Exists(goc + "\\" + namthang.Substring(0, 4)))
            {
                Directory.CreateDirectory(goc + "\\" + namthang.Substring(0, 4));
            }
            if (!Directory.Exists(goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4)))
            {
                Directory.CreateDirectory(goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4));
            }
            this.sThuMucLuu = goc + "\\" + namthang.Substring(0, 4) + "\\" + namthang.Substring(2, 4);
        }

        private bool CheckSave()
        {  
            if (txtViThe_VIE.Text == "")
            {
                ErrorProvider.SetError(txtViThe_VIE, "Bạn phải nhập thông tin cho mô tả đại thể!");
                return false;
            }
            else
                ErrorProvider.ClearErrors();
            
            return true;
        }

        private void btnLuuKetQua_Click(object sender, EventArgs e)
        {
            try
            {
                this.ketqua = 1;
                //kiem tra ket qua truoc khi luu
                //set value ket qua                
                kq.SoBN = Xn.SoBN;
                if (comBacSi.EditValue.ToString() == "")
                {
                    MessageBox.Show("Bạn phải chọn bác sĩ thực hiện!", "Thông báo");
                    return;
                }
                kq.IDBacSiTH = Uit.it_Parse.ToString(comBacSi.EditValue);
                if (comKTV.EditValue.ToString() == "")
                {
                    kq.IDKTV = "0";
                    return;
                }
                else
                {
                    kq.IDKTV = Uit.it_Parse.ToString(comKTV.EditValue);
                }                   
            
                kq.CDate = DateTime.Today;
                kq.SoTBan = txtSoTieuBan.Text;
                Boolean rs = false;
                kq.LoaiKQ = hensu.FNA;

                kq.KQDaiThe =  txtDaiThe_VIE.Text;
                kq.KQViThe =  txtViThe_VIE.Text;
                kq.KetLuan =  txtKetLuan_VIE.Text;

                kq.KQDaiThe_ENG = txtDaiThe_ENG.Text;
                kq.KQViThe_ENG = txtViThe_ENG.Text;
                kq.KetLuan_ENG = txtKetLuan_ENG.Text;

                kq.UrlHinh1 = path;
                kq.Host = Uit.it_Computer.ComputerName().ToString();
                kq.UserName = UserDTO.LoginName.ToString();
                kq.Lan = 3;
                kq.SoLam = 0;
                
                kq.IDNguoiCat = "0";
                kq.NgayCat = DateTime.Now;
                kq.NgayLenLam = DateTime.Now;
                kq.IDPPNhuom = "0";
                kq.SoLamHM = 0;
                //kq.GhiChu = txtGhiChu.Text;
                rs = KQBUS.InsertKetQua(kq,conpk);

                if (rs)
                {
                    rs = false;
                    if (!kq.KQDaiThe.Equals(""))
                        rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 1, hensu.DACOKQ, conpk);
                    if (rs)
                    {
                        dataTran[0] = lan;
                        if (lan >= 1)
                            dataTran[1] = 1;
                    }
                    btnLuuKetQua.Enabled = false;
                    btnSuaKQ.Enabled = true;
                    pnlKQ.Enabled = false;
                    pnlKQ_ENG.Enabled = false;
                    flagLuu = 1;
                    flagKQ = 1;
               
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }           
        }

        private void btnInKQ_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ == 0)
                {
                    XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                }
                else if (flagLuu == 1)
                {
                    rptKQFNA rptKQ = new rptKQFNA();
                    SerDataToReport(rptKQ);
                    rptKQ.Print();
                    CapNhatHoanThanhKetQuaHIS();
                }
                else
                {
                    XtraMessageBox.Show("Chưa lưu kết quả!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private async void btnKyVaPhatHanh_Click(object sender, EventArgs e)
        {
            if (flagKQ == 0)
            {
                XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                return;
            }
            if (flagLuu != 1)
            {
                XtraMessageBox.Show("Chưa lưu kết quả!", "Thông báo");
                return;
            }

            btnKyVaPhatHanh.Enabled = false;
            try
            {
                string pdfPath = Infrastructure.DigitalSignatureWorkflow.GetUnsignedPdfPath(txtSoTieuBan.Text);
                if (Uit.it_Parse.ToInteger(comDSDoiTac.EditValue) == 108)
                {
                    using (rptKQFNA_PKYD1 report = new rptKQFNA_PKYD1())
                    {
                        if (SerDataToReport(report) != 0)
                            throw new InvalidOperationException("Bạn chưa nhập kết luận.");
                        report.ExportToPdf(pdfPath);
                    }
                }
                else
                {
                    using (rptKQFNA report = new rptKQFNA())
                    {
                        if (SerDataToReport(report) != 0)
                            throw new InvalidOperationException("Bạn chưa nhập kết luận.");
                        report.ExportToPdf(pdfPath);
                    }
                }
                DigitalSignaturePublishResultDTO result =
                    await Infrastructure.DigitalSignatureWorkflow.SignAndPublishAsync(
                        txtSoTieuBan.Text, "FNA", pdfPath);
                processPhatHanh(false);
                XtraMessageBox.Show("Ký và phát hành thành công.\r\nPDF đã ký: " +
                    result.SignedFilePath + (result.HasHisOrder
                        ? "\r\nĐã cập nhật trạng thái hoàn thành sang HIS."
                        : "\r\nHồ sơ nội bộ không có chỉ định HIS."),
                    "Ký số", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                btnKyVaPhatHanh.Enabled = true;
                XtraMessageBox.Show(ex.Message, "Ký và phát hành thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatHoanThanhKetQuaHIS()
        {
            try
            {
                using (SqlConnection conHis = HISDatabase.OpenConnection())
                {
                    HISIntegrationBUS.HoanThanhKetQuaTheoSoTieuBan(
                        txtSoTieuBan.Text, conHis, conpk);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Kết quả đã được in nhưng chưa cập nhật được trạng thái trả kết quả sang HIS. " +
                    "Có thể in/phát hành lại để thử lại.\r\n\r\n" + ex.Message,
                    "Cảnh báo kết nối HIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        public void SetHeaderReport(rptKQFNA rptKQ)
        {
            int IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
            
            DataTable dtHDInfo = GetThongTinSearchBUS.GetDSDoiTac_ID(IDDoiTac, conpk);
            if (dtHDInfo == null || dtHDInfo.Rows.Count == 0)
            {
                MessageBox.Show("Bạn phải chọn đối tác");
                return;
            }
            //else
            //{
            //    if (Convert.ToString(dtHDInfo.Rows[0]["PhanHoi"]).Trim().Length > 0)
            //    {
            //       // rptKQ.lblphanhoi.Text = Convert.ToString(dtHDInfo.Rows[0]["PhanHoi"]);
            //        //rptKQ.lblphanhoi.Visible = true;
            //    }
            //    else
            //    {
            //        //rptKQ.lblphanhoi.Visible = false;
            //    }
            //}

            string startupPath = Application.StartupPath;
            string urllogo = Convert.ToString(dtHDInfo.Rows[0]["URL_Logo"]);
            string urlFooter = Convert.ToString(dtHDInfo.Rows[0]["ULR_Khac"]);

            rptKQ.picLogo.Image = new Bitmap(Application.StartupPath + urllogo);

            if (File.Exists(Application.StartupPath + urlFooter))
            {
                //rptKQ.logoFooter.Visible = true;
                rptKQ.ReportFooter.HeightF = 170;
                //rptKQ.logoFooter.Image = new Bitmap(Application.StartupPath + urlFooter);
               // rptKQ.lblphanhoi.Visible = false;
            }
            else
            {
                //rptKQ.logoFooter.Visible = false;
                rptKQ.ReportFooter.HeightF = 170;
                //rptKQ.lblphanhoi.Visible = true;
            }
            
            if (chkKoHeader.CheckState == CheckState.Checked)
            {
                rptKQ.picLogo.Visible = false;               
            }
            else
            {
                rptKQ.picLogo.Visible = true;                
            }
        }

        private int SerDataToReport(rptKQFNA rptKQ)
        {
            DateTime cdate = DateTime.Today, cdate2 = DateTime.Today;
            DataTable dt = KQBUS.GetKetQua(txtSoBN.Text, txtSoHS.Text, txtSoTieuBan.Text, 3, conpk);
            SetHeaderReport(rptKQ);

            if (dt.Rows.Count > 0)
            {
                rptKQ.txtSoTieuBan.Text         = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.barSoTieuBan.Text         = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.txtDiaChi.Text            = dt.Rows[0]["DiaChi"].ToString();
                rptKQ.txtDViChiDinh.Text        = comDonVi.Text;
                rptKQ.txtchatbenhpham.Text      = dt.Rows[0]["KQDaiThe_Uni"].ToString();
                rptKQ.txtvithe.Text             = dt.Rows[0]["KQViThe_Uni"].ToString();
                string skl                      = dt.Rows[0]["KetLuan_Uni"].ToString();
                if (skl.Trim().Equals(""))
                {
                    rptKQ.txtketluan.Text = "";
                    //rptKQ.lblketLuan.Visible = false;
                }
                else
                    rptKQ.txtketluan.Text = dt.Rows[0]["KetLuan_Uni"].ToString();
               
            }
            else
            {
                return 1;
            }
            string gioi = "";
            if (Uit.it_Parse.ToBoolean(Xn.Gioi))
                gioi = "Nam";
            else
                gioi = "Nữ";
            if(dt.Rows[0]["KQDaiThe"].ToString().Trim().Length>0)
                rptKQ.txtchatbenhpham_ENG.Text  = dt.Rows[0]["KQDaiThe"].ToString().Trim();
            else
                rptKQ.GroupDaiTheEng.Visible = false;

            rptKQ.txtvithe_ENG.Text         = dt.Rows[0]["KQViThe"].ToString().Trim();
            rptKQ.txtketluan_ENG.Text       = dt.Rows[0]["KetLuan"].ToString().Trim();

            rptKQ.barSoHS.Text          = Xn.SoHS;
            rptKQ.txtSoBN.Text          = Xn.SoBN;
            //rptKQ.txtDViChiDinh.Text    = comDViGuiMau.Text;
            rptKQ.txthoten.Text         = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text      = gioi;
            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString();
                                        //+ "(" + dt.Rows[0]["Tuoi"].ToString() + " Tuổi)";
            rptKQ.txtnghe.Text          = Xn.Nghe;
            rptKQ.txtchuandoan.Text     = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text    = Uit.it_Parse.ToDateTime(Xn.NgayLayMau).ToString("dd/MM/yyyy");
            //rptKQ.txtptv.Text           = comPTV.Text;
            //rptKQ.txtbscd.Text          = combscd.Text;
            rptKQ.txtptv.Text           = comPTV.Text;
            rptKQ.txtngaynhanmau.Text   = Uit.it_Parse.ToDateTime(Xn.NgayNhan).ToString("dd/MM/yyyy");
           
            rptKQ.piclan1.Image = pic1.Image;
            rptKQ.piclan2.Image = pic2.Image;

            string dayUpdate = dt.Rows[0]["CDateUpdate"].ToString();
            if (dayUpdate != "")
            {
                cdate = DateTime.Parse(dayUpdate);
            }
            else
            {
                cdate = DateTime.Parse(dt.Rows[0]["CDate"].ToString());
            }
            rptKQ.txtngaythang.Text = "Ngày " + cdate.Day.ToString("00") +
                                  " Tháng " + cdate.Month.ToString("00") +
                                  " Năm " + cdate.Year.ToString("0000");
          
            if (rptKQ.piclan1.Image == null)
            {
                rptKQ.piclan1.Visible = false;
            }
            if (rptKQ.piclan2.Image == null)
            {
                rptKQ.piclan2.Visible = false;
            }
          
            //rptKQ.txtbsthuchien.Text = comBacSi.Text;
            string IDBSTH = Uit.it_Parse.ToString(comBacSi.EditValue);
            DataTable dtBS = GetThongTinSearchBUS.SearchDSBacSi_ID(IDBSTH, conpk);
            if (chkBSEng.Checked == true)
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_EN"]) + " " +
                                            Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh_En"]);
            }
            else
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh"]) + " " +
                                                           Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_VN"]);
            }
            return 0;
        }

        private int SerDataToReport(rptKQFNA_PKYD1 rptKQ)
        {
            DateTime cdate = DateTime.Today, cdate2 = DateTime.Today;
            DataTable dt = KQBUS.GetKetQua(txtSoBN.Text, txtSoHS.Text, txtSoTieuBan.Text, 3, conpk);
            //SetHeaderReport(rptKQ);

            if (dt.Rows.Count > 0)
            {
                rptKQ.txtSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                //rptKQ.barSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
                rptKQ.txtDViChiDinh.Text = comDonVi.Text;
                rptKQ.txtchatbenhpham.Text = dt.Rows[0]["KQDaiThe_Uni"].ToString();
                rptKQ.txtvithe.Text = dt.Rows[0]["KQViThe_Uni"].ToString();
                string skl = dt.Rows[0]["KetLuan_Uni"].ToString();
                if (skl.Trim().Equals(""))
                {
                    rptKQ.txtketluan.Text = "";
                    //rptKQ.lblketLuan.Visible = false;
                }
                else
                    rptKQ.txtketluan.Text = dt.Rows[0]["KetLuan_Uni"].ToString();

            }
            else
            {
                return 1;
            }
            string gioi = "";
            if (Uit.it_Parse.ToBoolean(Xn.Gioi))
                gioi = "Nam";
            else
                gioi = "Nữ";
            //rptKQ.txtchatbenhpham_ENG.Text = dt.Rows[0]["KQDaiThe"].ToString();
            //rptKQ.txtvithe_ENG.Text = dt.Rows[0]["KQViThe"].ToString();
            //rptKQ.txtketluan_ENG.Text = dt.Rows[0]["KetLuan"].ToString();

            rptKQ.barSoHS.Text = Xn.SoHS;
            rptKQ.txtSoBN.Text = Xn.SoBN;
            //rptKQ.txtDViChiDinh.Text    = comDViGuiMau.Text;
            rptKQ.txthoten.Text = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text = gioi;
            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString();
                                       // + "(" + dt.Rows[0]["Tuoi"].ToString() + " Tuổi)";
            //rptKQ.txtnghe.Text = Xn.Nghe;
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text = Uit.it_Parse.ToDateTime(Xn.NgayLayMau).ToString("dd/MM/yyyy");
            //rptKQ.txtptv.Text           = comPTV.Text;
            //rptKQ.txtbscd.Text          = combscd.Text;
            rptKQ.txtptv.Text = comPTV.Text;
            rptKQ.txtngaynhanmau.Text = Uit.it_Parse.ToDateTime(Xn.NgayNhan).ToString("dd/MM/yyyy HH:mm");

            rptKQ.piclan1.Image = pic1.Image;
            rptKQ.piclan2.Image = pic2.Image;

            string dayUpdate = dt.Rows[0]["CDateUpdate"].ToString();
            if (dayUpdate != "")
            {
                cdate = DateTime.Parse(dayUpdate);
            }
            else
            {
                cdate = DateTime.Parse(dt.Rows[0]["CDate"].ToString());
            }
            rptKQ.txtngaythang.Text = "Ngày " + cdate.Day.ToString("00") +
                                  " Tháng " + cdate.Month.ToString("00") +
                                  " Năm " + cdate.Year.ToString("0000");

            if (rptKQ.piclan1.Image == null)
            {
                rptKQ.piclan1.Visible = false;
            }
            if (rptKQ.piclan2.Image == null)
            {
                rptKQ.piclan2.Visible = false;
            }

            //rptKQ.txtbsthuchien.Text = comBacSi.Text;
            string IDBSTH = Uit.it_Parse.ToString(comBacSi.EditValue);
            DataTable dtBS = GetThongTinSearchBUS.SearchDSBacSi_ID(IDBSTH, conpk);
            if (chkBSEng.Checked == true)
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_EN"]) + " " +
                                            Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh_En"]);
            }
            else
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh"]) + " " +
                                                           Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_VN"]);
            }
            return 0;
        }

        private void btnPrintRevew_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ != 0 && flagLuu != 0)
                {
                    if (Uit.it_Parse.ToInteger(comDSDoiTac.EditValue) == 108)
                    {
                        rptKQFNA_PKYD1 rptKQyd1 = new rptKQFNA_PKYD1();
                        int rs = SerDataToReport(rptKQyd1);
                        if (rs != 0)
                        {
                            MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                            return;
                        }
                        rptKQyd1.ShowPreview();   
                    }
                    else
                    {
                        rptKQFNA rptKQ = new rptKQFNA();
                        int rs = SerDataToReport(rptKQ);
                        if (rs != 0)
                        {
                            MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                            return;
                        }
                        rptKQ.ShowPreview();   
                    }
                                     
                }
                else
                {
                    DevExpress.LookAndFeel.UserLookAndFeel lookAndFeel = new DevExpress.LookAndFeel.UserLookAndFeel(this);
                    XtraMessageBox.Show(lookAndFeel, "Chưa lưu kết quả.\nBạn phải lưu kết quả trước");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void frmKetQua_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                

                if (thoatEven != null)
                {
                    thoatEven(this, dataTran);
                }
            }
            catch
            {
                // Bỏ qua lỗi khi đóng form
            }
        }

        private void btnSuaKQ_Click(object sender, EventArgs e)
        {
            try
            {
                flagLuu = 0;
             
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        /// <summary>
        /// xoa hinh kho xoa ketqua
        /// </summary>
        /// <param name="kqLan">hinh ket qua lan thu i</param>
        /// <param name="loaiHinh">loai hinh x100 hay x400</param>
        private void xoaHinh(ref PictureEdit picXoa, ref Bitmap hinhXoa
                            , string kqLan, string loaiHinh)
        {
            string urlServer = sThuMucLuu  + "\\" + loaiHinh + "_" + kqLan + ".jpg";
            string urlLocal = Application.StartupPath + "\\PictureTemp" + "\\" + loaiHinh + "_" + kqLan + ".jpg";
            if (File.Exists(urlServer))
            {
                //clear hinh
                ClearHinh(ref picXoa, ref hinhXoa);
                //xoa hinh
                File.Delete(urlServer);
            }
            if (File.Exists(urlLocal))
            {
                //clear hinh
                ClearHinh(ref picXoa, ref hinhXoa);
                //xoa hinh
                File.Delete(urlLocal);
            }
        }

        private void btnXoaKQ_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    //xoa database
            //    bool rs = KQBUS.DeleteKQ(txtSoBN.Text,txtsotieuban.Text);

            //    if (rs)
            //    {
            //        //xoa hinh
            //        //xoaHinh(ref picCL1, ref bmHinh1, txtsotieuban.Text.Trim(), "X100");
            //        //xoaHinh(ref picCL2, ref bmHinh2, txtsotieuban.Text.Trim(), "X400");
                  
            //        //update xac nhan
            //        bool kqup = false;
            //        kqup = KQBUS.UpdateXacNhan(Xn.SoBN, "0", 1);
            //        if (kqup)
            //        {
            //            //dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
            //            dataTran[0] = 0;
            //            dataTran[1] = 1;
            //            flagLuu = 0;
            //            flagKQ = 0;
            //            btngo_Click(sender, e);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message.ToString(),"Thông Báo");
            //}           
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            try
            {
                kq.SoBN = Xn.SoBN;
                kq.IDBacSiTH = Uit.it_Parse.ToString(comBacSi.EditValue);
                kq.CDate = DateTime.Now;

                Boolean rs = false;
                kq.KQDaiThe =  txtDaiThe_VIE.Text;
                kq.KQViThe = txtViThe_VIE.Text;
                kq.KetLuan = txtKetLuan_VIE.Text;

                kq.KQDaiThe_ENG =txtDaiThe_ENG.Text;
                kq.KQViThe_ENG = txtViThe_ENG.Text;
                kq.KetLuan_ENG =txtKetLuan_ENG.Text;

                kq.SoTBan = txtSoTieuBan.Text;
                kq.UserName = UserDTO.LoginName.ToString();
                kq.CDate = DateTime.Now;
                kq.UrlHinh2 = path;
                kq.Lan = 3;
                // add 23.01.2015
                kq.SoLam = 0;
                             
                kq.IDNguoiCat = "0";
                kq.NgayCat = DateTime.Now;
                kq.NgayLenLam = DateTime.Now;
                kq.IDPPNhuom = "1";
               
                kq.IDKTV = Uit.it_Parse.ToString(comKTV.EditValue); ;
                kq.SoLamHM = 0;
                kq.SoMauCat = 0;
                rs = KQBUS.UpdateKetQua(kq, conpk);

                ////update status to his
                //ResInfo rsUpda = updTrangThaiBN(2);
                //lblMess.Text = rsUpda.error_code.ToString();
                if (rs == false)
                {
                    MessageBox.Show("Cập nhật thất bại!!", "Thông Báo");
                    return;
                }
                if (rs)
                {
                    if (!kq.KQDaiThe.Equals(""))
                        rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 1, hensu.DACOKQ, conpk);
                    btnSuaKQ.Visible = true;
                    btnCapnhat.Visible = false;
                    pnlKQ.Enabled = false;
                    pnlKQ_ENG.Enabled = false;
                    flagLuu = 1;
                    flagKQ = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void tabKQ_SelectedPageChanging(object sender, DevExpress.XtraTab.TabPageChangingEventArgs e)
        {
            tabKQ_SelectedPageChanged(sender,e);
        }

        private void tabKQ_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            int ss1 = 0;            
            ss1 = DateTime.Compare(cDate, DateTime.Today);
            if (ss1 < 0)//qua ngay
            {
                ptnButtonLXS.Enabled = false;               
                btnChupHinh.Enabled = false;
                pnlKQ.Enabled = false;
                pnlKQ_ENG.Enabled = false;
            }
            else 
            {
                ptnButtonLXS.Enabled = true;                
                btnChupHinh.Enabled = true;
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                btnLuuKetQua.Enabled = false;
            } 
        }

        private void frmKetQua_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    SendKeys.Send("{TAB}");
                    btnCapnhat_Click(sender, e);
                    break;
                case Keys.F3:
                    if (btnLuuKetQua.Enabled == true)
                    {
                        SendKeys.Send("{TAB}");
                        btnLuuKetQua_Click(sender, e);
                    }
                    break;
                case Keys.F4:
                    if (btnSuaKQ.Enabled == true)
                        btnSuaKQ_Click(sender, e);
                    break;
                case Keys.F9:
                    btnInKQ_Click(sender, e);
                    break;
             
                case Keys.F12:
                    if (!txtSoTieuBan.Text.Trim().Equals(""))
                    {
                        btnNext_Click(sender, e);
                        SendKeys.Send("{TAB}");
                    }
                    break;
                case Keys.F11:                  
                    if (!txtSoTieuBan.Text.Trim().Equals("") && btnPrevious.Enabled == true)
                        btnPrevious_Click(sender, e);
                    break;
            } 
        }

        private void btnXoaH1_Click(object sender, EventArgs e)
        {
            try
            {
                xoaHinh(ref pic1, ref bmHinh1, txtSoTieuBan.Text.Trim(), "X100");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH- " + ex.Message, "Thông Báo");
            }
        }

        private void btnXoaH2_Click(object sender, EventArgs e)
        {
            try
            {
                xoaHinh(ref pic2, ref bmHinh2, txtSoTieuBan.Text.Trim(), "X400");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH- " + ex.Message, "Thông Báo");
            }
        }

        private void txtViThe1_Leave(object sender, EventArgs e)
        {
            this.txtViThe_VIE.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.txtViThe_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtViThe1_Enter(object sender, EventArgs e)
        {
            this.txtViThe_VIE.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.txtViThe_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtDaiThe1_Enter(object sender, EventArgs e)
        {
            this.txtDaiThe_VIE.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.txtDaiThe_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtDaiThe1_Leave(object sender, EventArgs e)
        {
            this.txtDaiThe_VIE.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.txtDaiThe_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtKetLuan1_Leave(object sender, EventArgs e)
        {
            this.txtKetLuan_VIE.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.txtKetLuan_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtKetLuan1_Enter(object sender, EventArgs e)
        {
            this.txtKetLuan_VIE.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            this.txtKetLuan_VIE.Properties.Appearance.Options.UseBackColor = true;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            _seq.Previous();

            btngo_Click(sender, e);     
        }

        private void btngo_Click(object sender, EventArgs e)
        {
            string SoTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(SoTieuBan))
                return;
            txtSoTieuBan.Text = SoTieuBan;
            Xn = new TTXacNhanDTO();
            DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan,conpk);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    txtSoHS.Text    = dt.Rows[0]["SoHS"].ToString();
                    Xn.SoHS         = txtSoHS.Text;

                    txtSoBN.Text    = dt.Rows[0]["SoBN"].ToString();
                    Xn.SoBN         = dt.Rows[0]["SoBN"].ToString();

                    txtSoNVien.Text = dt.Rows[0]["sonhapvien"].ToString();
                    Xn.SoNV         = dt.Rows[0]["sonhapvien"].ToString();

                    txtHoTen.Text   = dt.Rows[0]["HoTen"].ToString();
                    Xn.HoTen        = dt.Rows[0]["HoTen"].ToString();

                    txtGioi.Text    = dt.Rows[0]["gioi"].ToString();
                    Xn.Gioi         = dt.Rows[0]["GioiTinh"].ToString();

                    txtTuoi.Text = dt.Rows[0]["namsinh"].ToString();
                                    //+ "(" + dt.Rows[0]["tuoi"].ToString() + " Tuổi)";
                    Xn.NamSinh      = dt.Rows[0]["namsinh"].ToString();
                    Xn.Tuoi         = dt.Rows[0]["tuoi"].ToString();

                    txtDichVu.Text      = dt.Rows[0]["tendvu"].ToString();
                    Xn.TenDVu           = dt.Rows[0]["tendvu"].ToString();

                    txtNghe.Text        = dt.Rows[0]["DienThoai"].ToString();
                    Xn.Nghe             = dt.Rows[0]["DienThoai"].ToString();

                    txtChuanDoan.Text   = dt.Rows[0]["chandoan"].ToString();
                    Xn.ChuanDoan        = dt.Rows[0]["chandoan"].ToString();

                    comPTV.EditValue    = dt.Rows[0]["ptvid"].ToString();

                    Xn.NgayLayMau       = dt.Rows[0]["ngaylaymau"].ToString();
                    Xn.NgayNhan = Uit.it_Parse.ToDateTime(dt.Rows[0]["ngaynhan"].ToString()).ToString("yyyy-MM-dd");
                    comDViGuiMau.EditValue = dt.Rows[0]["IDDViGuiMau"].ToString();

                    comDonVi.EditValue = dt.Rows[0]["madonvi"].ToString();

                    Xn.DVuCode = dt.Rows[0]["dvucode"].ToString();
                    lblDVCode.Text = Xn.DVuCode;
                    lblLoaiBN.Text = dt.Rows[0]["LoaiBN"].ToString();

                    lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime(dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
                    CreateDir();
                    flagLuu = 1;
                    flagKQ = 1;
                }
                else
                {
                    initControl(this);
                    //return;
                }
            }
            LoadHinh();
            loadKQ();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _seq.Next();

            btngo_Click(sender, e);     
        }

        /// <summary>
        /// Lay chuoi tu phai sang theo leng truyen vao
        /// </summary>
        /// <param name="value">chuoi can cat</param>
        /// <param name="length">chieu dai can cat</param>
        /// <returns>chuoi can cat</returns>
        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }
        /// <summary>
        /// hàm lấy chuỗi từ trái sang
        /// </summary>
        /// <param name="value">giá trị của chuỗi cần cắt</param>
        /// <param name="length">chiều dài cảu chuỗi con</param>
        /// <returns>cuối cần lấy</returns>
        public string Left(string value, int length)
        {
            return value.Substring(0, length);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dvVietTat = VietTatBUS.GetVietTatAll(conpk).DefaultView;
            dvVietTat.Sort = "ChuTat";
        }

        private void txtViThe1_Validated(object sender, EventArgs e)
        {
            string vithe = txtViThe_VIE.Text;
            string[] words = vithe.Split(new string[] { "\r\n\r\n", "KEÁT LUAÄN:" }, StringSplitOptions.None);
            if (words.Length == 3)
            {
                txtViThe_VIE.Text = words[0];
                txtKetLuan_VIE.Text = words[2].Trim();
            }
        }

        private void txtsotieuban_Validated(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
            txtSoTieuBan.Text = txtSoTieuBan.Text.ToUpper();
        }

        public void LookUpAndReplace(ref MemoEdit textBox)
        {

            textBox.AutoSizeInLayoutControl = true;

            string originalText, resultText, tempText;
            int head, tail;
            tail = textBox.SelectionStart - 2;
            head = tail;
            originalText = textBox.Text;
            while (head >= 0 && originalText.Substring(head, 1) != " " && originalText.Substring(head, 1) != "\n") head--;
            head++;
            if (tail >= head)
            {
                tempText = originalText.Substring(head, tail - head + 1);
                int id = dvVietTat.Find(tempText);
                if (id >= 0)
                {
                    string replaceText = "";
                    if (textBox.Tag == "vithe")
                    {
                        if (head == 0)
                        {
                            txtKetLuan_VIE.Text = "";
                        }
                        txtKetLuan_VIE.Text += dvVietTat[id]["NoiDung2_uni"].ToString() + Environment.NewLine;
                    }
                    replaceText = dvVietTat[id]["NoiDung1_uni"].ToString();

                    resultText = originalText.Substring(0, head) + replaceText + originalText.Substring(tail + 1);
                    textBox.Text = resultText;
                    textBox.SelectionStart = tail + 2 + replaceText.Length - tempText.Length;
                    edit.ScrollToCaret();
                }
            }
        }
        public string TuVietTat(string text, int vt)
        {
            try
            {
                text = text.Substring(0, vt);
                if (text.Length > 0)
                {
                    string[] a = text.Split(' ', '\n');
                    string word = a[a.Length - 1];

                    return word;
                }
                else
                    return "";
            }
            catch
            {
                return "";
            }
        }
        private void txtDaiThe1_KeyUp(object sender, KeyEventArgs e)
        {
            edit = sender as MemoEdit;
            if (e.Control)
                return;
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Space:
                        {
                            string text = edit.Text;
                            int vt = edit.SelectionStart - 1;
                            if (text.TrimEnd().Length >= 2)
                            {
                                string tutat = TuVietTat(text, vt);
                                if (tutat.Length >= 2)
                                {
                                    LookUpAndReplace(ref edit);
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không gõ tắt được!");
            }
        }
        private void txtViThe1_KeyUp(object sender, KeyEventArgs e)
        {
            edit = sender as MemoEdit;
            if (e.Control)
                return;
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Space:
                        {
                            string text = edit.Text;
                            int vt = edit.SelectionStart - 1;
                            if (text.TrimEnd().Length >= 2)
                            {
                                string tutat = TuVietTat(text, vt);
                                if (tutat.Length >= 2)
                                {
                                    LookUpAndReplace(ref edit);
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không gõ tắt được!");
            }
        }
        private void txtKetLuan1_KeyUp(object sender, KeyEventArgs e)
        {
            edit = sender as MemoEdit;
            if (e.Control)
                return;
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Space:
                        {
                            string text = edit.Text;
                            int vt = edit.SelectionStart - 1;
                            if (text.TrimEnd().Length >= 2)
                            {
                                string tutat = TuVietTat(text, vt);
                                if (tutat.Length >= 2)
                                {
                                    LookUpAndReplace(ref edit);
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không gõ tắt được!");
            }
        }        
        private void UpdatePhatHanh(int TinhTrang)
        {
            
            string SoTieuBan = txtSoTieuBan.Text.ToUpper();
            bool ok = false;

            string sp = "UPDATE dbo.GPB_KETQUAGPB           \n"
                    + "SET 						            \n"
                    + "    isPhatHanh = " + TinhTrang + "	\n"
                    + "WHERE 					            \n"
                    + "	SoTieuBan	= '" + SoTieuBan + "'	\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp);
        }
        private void btnChupHinhX100_Click(object sender, EventArgs e)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }
        }

        private void btnChupHinhX400_Click(object sender, EventArgs e)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH" + ex.Message.ToString(), "Thông Báo");
                return;
            }
        }
        private void pic1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (ucl_ToupcamViewerControl1 == null || !ucl_ToupcamViewerControl1.IsConnected)
                {
                    XtraMessageBox.Show("Camera chưa kết nối.");
                    return;
                }

                using (var captured = ucl_ToupcamViewerControl1.CaptureAndNotify(5000))
                {
                    if (captured == null)
                    {
                        XtraMessageBox.Show("Không nhận được ảnh tĩnh");
                        return;
                    }

                    Image old = pic1.Image;
                    pic1.Image = (Bitmap)captured.Clone();
                    if (old != null) old.Dispose();

                    LuuImage("\\x100_", 1);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi chụp hình: {ex.Message}");
            }
        }

        private void pic2_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (ucl_ToupcamViewerControl1 == null || !ucl_ToupcamViewerControl1.IsConnected)
                {
                    XtraMessageBox.Show("Camera chưa kết nối.");
                    return;
                }
                using (var captured = ucl_ToupcamViewerControl1.CaptureAndNotify(5000))
                {
                    if (captured == null)
                    {
                        XtraMessageBox.Show("Không nhận được ảnh tĩnh");
                        return;
                    }
                    Image old = pic2.Image;
                    pic2.Image = (Bitmap)captured.Clone();
                    if (old != null) 
                        old.Dispose();
                    LuuImage("\\x400_", 2);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi chụp hình: {ex.Message}");
            }

        }

        private void btnXoatKQ_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(" Bạn có muốn xóa kết quả không ?"
                , "Thông báo", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                //xóa kết quả
                KQBUS.DeleteKQ(txtSoTieuBan.Text, conpk);

                //update table xac nhan
                KQBUS.UpdateXacNhan(txtSoBN.Text, txtSoTieuBan.Text, 3, hensu.CHUAKQ, conpk);

                MessageBox.Show("đã xóa xong!");
                btngo_Click(sender, e);
            }
        }

        #region Camera
        // ==================== Camera Callbacks ====================


        // ==================== Camera & Runtime State ====================


        // ==================== Settings Model ====================

        // ==================== Camera UI ====================
        #endregion
    }
}
