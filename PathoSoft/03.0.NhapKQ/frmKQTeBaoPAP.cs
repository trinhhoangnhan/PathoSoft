using BUS;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Camera;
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
    public partial class frmKQTeBaoPAP : DevExpress.XtraEditors.XtraForm
    {
        public frmKQTeBaoPAP()
        {
            InitializeComponent();
            initControl(this);
            ByTB = 1;
        }
        public frmKQTeBaoPAP(string sotieuban)
        {
            InitializeComponent();
            initControl(this);
            ByTB = 1;
            txtSoTieuBan.Text = sotieuban;

        }
        public frmKQTeBaoPAP(TTXacNhanDTO xnf)
        {
            InitializeComponent();
            Xn = xnf;
            initControl(this);
        }

        TTXacNhanDTO _xn;
        public TTXacNhanDTO Xn
        {
            get { return _xn; }
            set { _xn = value; }
        }
        #region camera
        #endregion

        private TTKetQuaPAPDTO kqPAP = new TTKetQuaPAPDTO();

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

        private DataView dvVietTat = null;

        //dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
        private int[] dataTran = new int[4];
        private static string strPathHinh = "";
        public void getPathStrHinh()
        {
            strPathHinh = "";
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh("GPB_URLChupHinh", conpk);
            if (dtUrl != null)
            {
                strPathHinh = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }

            DataTable dtsetting = new DataTable();
            dtsetting = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);

            if (dtsetting != null)
                if (dtsetting.Rows.Count > 0)
                {
                    this.Text = string.Concat("Nhập kết quả PAP cho ", dtsetting.Rows[0]["GiaTri"].ToString());
                }
        }

        public delegate void MyDelege2(object sender, Object data);
        public event MyDelege2 thoatEven;

        private int[] isImg= new int[4]{0,0,0,0};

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

        private void loadComboBox()
        {
            DataTable dtbs                      = GetThongTinSearchBUS.SearchDSBacSi(conpk);
            comBacSi.Properties.DataSource      = dtbs;
            comKTV.Properties.DataSource        = GetThongTinSearchBUS.SearchDSKTV(conpk);
            comDVChiDinh.Properties.DataSource  = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comPTVien.Properties.DataSource     = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);

            comDSDoiTac.Properties.DataSource   = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue               = 100;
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
            txtDienThoai.Text   = Xn.DienThoai;
            txtSoHS.Text        = Xn.SoHS;
            txtSoBN.Text        = Xn.SoBN;
            txtDichVu.Text      = Xn.TenDVu;
            
            txtDVChiDinh.Text   = comDVChiDinh.Text;
            txtChuanDoan.Text   = Xn.ChuanDoan;
            loadComboBox();
            txtSoTieuBan.Text   = Xn.SoTieuBan;
            lblLoaiBN.Text      = Xn.LoaiBN.ToString();
            lblDVCode.Text      = Xn.DVuCode;
        }
                
        private void loadKQ()
        {          
            //load lai kq
            DataTable dt = KQBUS.GetKetQuaPAP(txtSoTieuBan.Text, txtSoHS.Text, conpk);
            DataTable dtListBenh = GetThongTinSearchBUS.GetDsBenhPAP(conpk);
            
            if (dt.Rows.Count > 0)//da co kq
            {
                comBacSi.EditValue  = dt.Rows[0]["IDBacSiTH"].ToString();
                comKTV.EditValue    = dt.Rows[0]["IDKTV"].ToString();
                txtSoTieuBan.Text   = dt.Rows[0]["SoTieuBan"].ToString();
                int IDDoiTac = Uit.it_Parse.ToInteger(dt.Rows[0]["IDDoiTac"]);
                if (IDDoiTac == 0)
                    comDSDoiTac.EditValue = 100;
                else
                    comDSDoiTac.EditValue = IDDoiTac;
                //neu da co ket qua
                if (dt.Rows[0]["KetLuan"].ToString() != "")
                {                    
                    // enable/disable theo logic
                    UpdateResultActionButtons(true);
                    //set lai check cac loai benh
                    int IDBenhkq    =    0;
                    int IDBenh      =   -1;
                    int IDNhomkq    =   0;
                    int IDNhom      =   -1;
                    int idloaiBP    =   0;
                    for (int i = 0; i < dtListBenh.Rows.Count; i++)
                    {                        
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            idloaiBP = int.Parse(dt.Rows[j]["LoaiBenhPham"].ToString());

                            IDBenh = int.Parse(dtListBenh.Rows[i]["IDBenh"].ToString());
                            IDBenhkq = int.Parse(dt.Rows[j]["IDBenh"].ToString());

                            IDNhom = int.Parse(dtListBenh.Rows[i]["IDNhomBenh"].ToString());
                            IDNhomkq = int.Parse(dt.Rows[j]["IDNhomBenh"].ToString());
                            if ((IDBenh == IDBenhkq) && (IDNhom == IDNhomkq))
                            {
                                dtListBenh.Rows[i]["Chon"] = 1;
                            }
                        }
                    }
                    //set lai ket luan
                    txtKetLuan1.SetRtf( "");
                    txtKetLuan1.SetRtf(dt.Rows[0]["KetLuanRtf"].ToString()); 
                  
                    radLoaiBenhPham.EditValue = idloaiBP;
                    lan = 1;
                    isImg[0] = 1;
                    Xn.KQ1 = txtSoTieuBan.Text;
                    //control cho truong hop da co ket qua
                    btnSuaKQ.Visible = true;
                    btnCapnhat.Visible = false;
                }
                else
                {
                    for (int i = 0; i < dtListBenh.Rows.Count; i++)
                    {
                        dtListBenh.Rows[i]["Chon"] = 0;
                    }
                    txtKetLuan1.SetRtf("");
                    // chỉ enable nút lưu khi chưa có kết quả
                    UpdateResultActionButtons(false);
                }
               
            }
            else//neu chua co ket qua
            {
                lan = 1;
                txtKetLuan1.SetRtf("");

                // chỉ enable nút lưu khi chưa có kết quả
                UpdateResultActionButtons(false);

                //btnCapnhat.Visible = false;
                //pnlKQ.Enabled = true;
                //set so tieu ban Pyy-XXXXX
                if(ByTB != 1)
                    txtSoTieuBan.Text = Xn.SoTieuBan;

                for (int i = 0; i < dtListBenh.Rows.Count; i++)
                {
                    dtListBenh.Rows[i]["Chon"] = 0;
                }
            }
            gridConListBenh.DataSource = dtListBenh;
            gridVDSBenh.ExpandAllGroups();
        }
        private void processPhatHanh(bool status)
        {
            btnCapnhat.Enabled = status;
            btnLuuKetQua.Enabled = status;
            btnCapnhat.Enabled = status;
            btnSuaKQ.Enabled = status;
        }

        // Control result action buttons per user logic
        private void UpdateResultActionButtons(bool hasResult)
        {
            // Save only when there is no result
            btnLuuKetQua.Enabled = !hasResult;

            // Edit enabled when there is result
            btnSuaKQ.Enabled = !btnLuuKetQua.Enabled;

            // Update button should only be enabled in edit mode (handled in btnSuaKQ_Click)
            btnCapnhat.Enabled = !btnLuuKetQua.Enabled;

            btnXoatKQ.Enabled = !btnLuuKetQua.Enabled;

            // Printing-related buttons enabled when has result
            btnInKQ.Enabled = !btnLuuKetQua.Enabled;
            btnPrintRevew.Enabled = !btnLuuKetQua.Enabled;

        }
        private void setDataToForm()
        {
            //load lai thong tin hanh chinh cua benh nhan
            loadTTHC();
            //load lai ket qua cho benh nhan
            loadKQ();           
        }
       
        private void LoadHinh(PictureEdit edit, ref Bitmap bm)
        {
            edit.Image = bm;
        }
        
        string path = "";
        private void LoadLaiHinhKQ(string lanthu, PictureEdit pic1, PictureEdit pic2
                                    , ref Bitmap Hinh1, ref Bitmap Hinh2)
        {
            string pathTemp_x100 = Application.StartupPath + "\\PictureTemp"  + "\\x100_" 
                                   + lanthu.ToString() + ".jpg";
            //x100
            if (File.Exists(pathTemp_x100))
            {
                if (!File.Exists(sThuMucLuu  + "\\x100_" + lanthu.ToString() + ".jpg"))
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
                + "\\PictureTemp"  + "\\x400_" + lanthu.ToString() + ".jpg";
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
        
        private void LoadHinh()
        {
            //load lai hinh kq
            LoadLaiHinhKQ(txtSoTieuBan.Text, pic1, pic2, ref bmHinh1, ref bmHinh2);
        }

        public string DVuCode = "";
        private string pathTemp = "";
        public string sThuGoc = "";
        
        double br = 0;
        double ct = 0;
        Bitmap img;
        //void finalFrame_NewFrame(object sender, NewFrameEventArgs eventArgs)
        //{
        //    img = (Bitmap)eventArgs.Frame.Clone();
        //    pictureBox1.Image = img;

        //    img = null;
        //}
        internal class ConnInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string result { get; set; }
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
                //radLoaiBenhPham.EditValue = 1;
              
                CnPKham();
                getPathStrHinh();
                CreateDir();
                if (ByTB != 1)
                {
                    setDataToForm();
                    ptnByTB.Visible = false;
                    txtSoTieuBan.Enabled = false;
                }
                loadComboBox();
                LoadHinh();

                if (txtKetLuan1.Text != "")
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
                frmChupHinh_AF frmHinh = new frmChupHinh_AF(txtSoTieuBan.Text, 0);
                //frmHinh.sThuMucLuu = this.sThuMucLuu;
                frmHinh.thoatEven += new frmChupHinh_AF.DelegeChupH(frm_thoatEven);
                frmHinh.sophieu = Xn.SoBN;

                frmHinh.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        /// <summary>
        /// clear hinh tren picbox
        /// </summary>
        /// <param name="NumHinh">1: hinh 1; 2: hinh; 0: all</param>
        private void ClearHinh(int NumHinh)
        {
            if (NumHinh == 1)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic1.Image = null;
                    pic1.Refresh();
                }
            }
            else if (NumHinh == 2)
            {
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic2.Image = null;
                    pic2.Refresh();
                }
            }
            else if (NumHinh == 0)
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                    pic1.Image = null;
                    pic1.Refresh();
                }
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
                    pic2.Image = null;
                    pic2.Refresh();
                }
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

        private void btnXoatKQ_Click(object sender, EventArgs e)
        {
            btnXoaKQ_Click(sender, e);
        }

        private void CreateDir()
        {
            string goc = strPathHinh;
            DateTime dt;
            if (Xn != null)
                dt = Uit.it_Parse.ToDateTime( Xn.NgayNhan);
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
            // Clear previous errors
            ErrorProvider.ClearErrors();

            bool ok = true;

            // 1) Kết luận bắt buộc
            if (txtKetLuan1.GetPlainText().Trim() == "")
            {
                ErrorProvider.SetError(txtKetLuan1, "Bạn phải nhập kết luận!");
                ok = false;
            }

            // 2) Phải chọn Đối tác
            if (comDSDoiTac.EditValue == null || string.IsNullOrWhiteSpace(Convert.ToString(comDSDoiTac.EditValue)))
            {
                ErrorProvider.SetError(comDSDoiTac, "Bạn phải chọn đối tác!");
                ok = false;
            }

            // 3) Phải chọn Bác sĩ
            if (comBacSi.EditValue == null || string.IsNullOrWhiteSpace(Convert.ToString(comBacSi.EditValue)))
            {
                ErrorProvider.SetError(comBacSi, "Bạn phải chọn bác sĩ thực hiện!");
                ok = false;
            }

            // 4) Phải chọn Loại bệnh phẩm
            if (radLoaiBenhPham.EditValue == null || string.IsNullOrWhiteSpace(Convert.ToString(radLoaiBenhPham.EditValue)))
            {
                ErrorProvider.SetError(radLoaiBenhPham, "Bạn phải chọn loại bệnh phẩm!");
                ok = false;
            }

            // 5) Phải check ít nhất 1 giá trị trong gridConListBenh
            try
            {
                DataTable dtkq = gridConListBenh.DataSource as DataTable;
                int selectedCount = 0;
                if (dtkq != null)
                {
                    foreach (DataRow r in dtkq.Rows)
                    {
                        int val;
                        if (int.TryParse(Convert.ToString(r["Chon"]), out val) && val == 1)
                            selectedCount++;
                    }
                }
                if (selectedCount == 0)
                {
                    MessageBox.Show("Bạn phải chọn ít nhất một kết quả bệnh trong danh sách!", "Thông Báo");
                    ok = false;
                }
            }
            catch
            {
                // If data source invalid, treat as not selected
                MessageBox.Show("Bạn phải chọn ít nhất một kết quả bệnh trong danh sách!", "Thông Báo");
                ok = false;
            }

            return ok;
        }

        internal class ResInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string ngay { get; set; }
            public string result { get; set; }
        }

        private void btnLuuKetQua_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckSave())
                {

                    this.ketqua = 1;
                    ///kiem tra ket qua truoc khi luu
                    ///set value ket qua                
                    kqPAP.SoBN          = txtSoBN.Text;
                    kqPAP.SoHS          = txtSoHS.Text;
                    kqPAP.SoTBan        = txtSoTieuBan.Text;
                    kqPAP.KetLuan       = txtKetLuan1.GetPlainText();
                    kqPAP.KetLuanRtf    = txtKetLuan1.GetRtf() ;
                    kqPAP.IDBacSiTH     = comBacSi.EditValue.ToString();
                    kqPAP.IDKTV         = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham  = int.Parse(radLoaiBenhPham.EditValue.ToString());

                    kqPAP.Host      = Uit.it_Computer.ComputerName().ToString();
                    kqPAP.UserName  = UserDTO.LoginName.ToString();
                    kqPAP.CDate     = DateTime.Today;
                    kqPAP.pDate     = DateTime.Now;
                    kqPAP.IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
                    Boolean rs = false;      
             
                    DataTable dtkq = new DataTable();
                    dtkq = (DataTable)gridConListBenh.DataSource;

                    // Kiểm tra có ít nhất một dòng được chọn
                    int selectedCount = 0;
                    foreach (DataRow r in dtkq.Rows)
                    {
                        int val;
                        if (int.TryParse(Convert.ToString(r["Chon"]), out val) && val == 1)
                            selectedCount++;
                    }
                    if (selectedCount == 0)
                    {
                        MessageBox.Show("Bạn phải chọn kết quả", "Thông báo");
                        return;
                    }

                    kqPAP.IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
                    //insert master
                    rs = KQBUS.InsertKetQuaPAP(kqPAP, conpk); 
                    if (rs)
                    {
                        rs = false;
                        //insert detail: tất cả các dòng được chọn
                        int IDBenh =0;
                        int IDNhom =0;
                        foreach (DataRow row in dtkq.Rows)
                        {
                            int chon;
                            if (int.TryParse(Convert.ToString(row["Chon"]), out chon) && chon == 1)
                            {
                                IDBenh = int.Parse(row["IDBenh"].ToString());
                                IDNhom = int.Parse(row["IDNhomBenh"].ToString());
                                KQBUS.InsertKetQuaPAP_dtl(kqPAP.SoTBan, IDBenh, IDNhom, conpk);
                            }
                        }
                        //apdate vao table xac nhan                     
                        rs = KQBUS.UpdateXacNhan(kqPAP.SoBN, kqPAP.SoTBan, 1, hensu.DACOKQ, conpk);
                        
                        if (rs)
                        {
                            dataTran[0] = lan;
                            if (lan >= 1)
                                dataTran[1] = 1;
                        }
                        // Cập nhật trạng thái nút theo logic
                        UpdateResultActionButtons(true);
                        //pnlKQ.Enabled = false;
                                               
                        flagLuu = 1;
                        flagKQ = 1;
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }           
        }

        //public string uriString = "";
        //string UUID = "";
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="trangthai"></param>
        ///// <returns></returns>
        //ResInfo updTrangThaiBN(int trangthai)
        //{
        //    string responseValue = "";
        //    ResInfo resultReq = null;
        //    string reqData = "";
        //    //Danh mục khoa phòng chỉ định
        //    uriString = urlService;
        //    reqData = makeUpdParam(UUID, "LISSvc", "LISGP_Update_Result"
        //                            , txtKetLuan1.Text
        //                            , trangthai
        //                            , txtSoBN.Text
        //                            , lblNgayChiDinh.Text
        //                            , new String[] {
        //                                            lblDVCode.Text,     //maxn
        //                                            txtKetLuan1.Text,   //ketqua
        //                                            "",                 //ketquahtml
        //                                            txtKetLuan1.Text,   //ketluan
        //                                            "",                 //ghichu
        //                                            DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
        //                                            "CT.1.79023.000111",//mamay
        //                                            comBacSi.EditValue.ToString(),//mabacsithuchien
        //                                            comBacSi.Text,      //bacsithuchien
        //                                            });
        //    responseValue = sendRequest(reqData);
        //    resultReq = JsonConvert.DeserializeObject<ResInfo>(responseValue);
        //    return resultReq;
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
        //                    + "\"" + ngayThang + "\",[{";//ngay chi dinh
        //    if (listParam.Length > 0)
        //    {
        //        strParam += "\"maxn\": \"" + listParam[0] + "\",";
        //        strParam += "\"ketqua\": \"" + listParam[1] + "\",";
        //        strParam += "\"ketquahtml\": \"" + listParam[2] + "\",";
        //        strParam += "\"ketluan\": \"" + listParam[3] + "\",";
        //        strParam += "\"ghichu\": \"" + listParam[4] + "\",";
        //        strParam += "\"thoigiantra\": \"" + listParam[5] + "\",";
        //        strParam += "\"mamay\": \"" + listParam[6] + "\",";
        //        strParam += "\"mabacsithuchien\": \"" + listParam[7] + "\",";
        //        strParam += "\"bacsithuchien\": \"" + listParam[8] + "\",";
        //        strParam += "\"tgthuchien\": \"" + listParam[5] + "\",";
        //        strParam += "\"mabsduyet\": \"" + listParam[7] + "\",";
        //        strParam += "\"bsduyet\": \"" + listParam[8] + "\"";
        //    }
        //    strParam += "}]," +
        //        "\"" + Resutl + "\"," +
        //        "\"" + Status + "\"" +
        //        "]" +
        //        "}";

        //    return strParam;
        //}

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
                    rptKQPAP rptKQ = new rptKQPAP();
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
                using (rptKQPAP report = new rptKQPAP())
                {
                    if (SerDataToReport(report) != 0)
                        throw new InvalidOperationException("Bạn chưa nhập kết luận.");
                    report.ExportToPdf(pdfPath);
                }
                DigitalSignaturePublishResultDTO result =
                    await Infrastructure.DigitalSignatureWorkflow.SignAndPublishAsync(
                        txtSoTieuBan.Text, "PAP", pdfPath);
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

        private void checkKQ(rptKQPAP rptKQ, DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int loaiBP = int.Parse(dt.Rows[i]["LoaiBenhPham"].ToString());
                int IDNhomBenh = int.Parse(dt.Rows[i]["IDNhomBenh"].ToString());
                int IDBenh = int.Parse(dt.Rows[i]["IDBenh"].ToString());
                if (loaiBP == 1)
                {
                    rptKQ.chknhungdich.Checked = true;
                }
                else if (loaiBP == 2)
                {
                    rptKQ.chkthuongquy.Checked = true;
                }
                else if (loaiBP == 3)
                {
                    rptKQ.chkThinprep.Checked = true;
                }
                else
                {
                    rptKQ.chkKhac.Checked = true;
                }    
                switch (IDNhomBenh)
                {
                    case 5:
                        switch (IDBenh)
                        {
                            case 2:
                                rptKQ.txt12.Checked = true;
                                break;
                            case 3:
                                rptKQ.txt13.Checked = true;
                                break;
                            case 4:
                                rptKQ.txt14.Checked = true;
                                break;
                            case 5:
                                rptKQ.txt15.Checked = true;
                                break;
                            case 6:
                                rptKQ.txt16.Checked = true;
                                break;
                            case 28:
                                rptKQ.txt28.Checked = true;
                                break;
                        }
                        break;
                    case 2:
                        switch (IDBenh)
                        {
                            case 7:
                                rptKQ.txt27.Checked = true;
                                break;
                            case 8:
                                rptKQ.txt210.Checked = true;
                                break;
                            case 9:
                                rptKQ.txt211.Checked = true;
                                break;
                            case 10:
                                rptKQ.txt212.Checked = true;
                                break;
                            case 11:
                                rptKQ.txt213.Checked = true;
                                break;
                            case 12:
                                rptKQ.txt214.Checked = true;
                                break;
                        }
                        break;
                    case 3:
                        switch (IDBenh)
                        {
                            case 18:
                                rptKQ.txt318.Checked = true;
                                break;
                            case 23:
                                rptKQ.txt323.Checked = true;
                                break;
                            case 24:
                                rptKQ.txt324.Checked = true;
                                break;
                            case 25:
                                rptKQ.txt325.Checked = true;
                                break;
                            case 26:
                                rptKQ.txt326.Checked = true;
                                break;
                            case 27:
                                rptKQ.txt327.Checked = true;
                                break;

                        }
                        break;
                    case 4:
                        switch (IDBenh)
                        {
                            case 13:
                                rptKQ.txt415.Checked = true;
                                break;
                            case 14:
                                rptKQ.txt416.Checked = true;
                                break;
                            case 15:
                                rptKQ.txt417.Checked = true;
                                break;
                            case 16:
                                rptKQ.txt418.Checked = true;
                                break;
                            case 17:
                                rptKQ.txt419.Checked = true;
                                break;
                            case 29:
                                rptKQ.txt31.Checked = true;
                                break;
                            case 30:
                                rptKQ.txt420.Checked = true;
                                break;
                            case 31:
                                rptKQ.txt421.Checked = true;
                                break;

                        }
                        break;

                }
            }
        }

        public void SetHeaderReport(rptKQPAP rptKQ)
        {
            int IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

            DataTable dtHDInfo = GetThongTinSearchBUS.GetDSDoiTac_ID(IDDoiTac, conpk);

            rptKQ.lblphanhoi.Text = Convert.ToString(dtHDInfo.Rows[0]["PhanHoi"]);

            string startupPath = Application.StartupPath;
            string urllogo = Convert.ToString(dtHDInfo.Rows[0]["URL_Logo"]);

            rptKQ.picLogo.Image = new Bitmap(Application.StartupPath + urllogo);
            rptKQ.picLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;  

            if (chkKoHeader.CheckState == CheckState.Checked)
            {
                rptKQ.picLogo.Visible = false;
                rptKQ.lblphanhoi.Visible = false;
            }
            else
            {
                rptKQ.picLogo.Visible = true;
                rptKQ.lblphanhoi.Visible = true;
            }
        }

        private int SerDataToReport(rptKQPAP rptKQ)
        {
            DateTime cdate = DateTime.Today, cdate2 = DateTime.Today;
            DataTable dt = KQBUS.GetKetQuaPAP(txtSoTieuBan.Text,txtSoHS.Text, conpk);

            SetHeaderReport(rptKQ);

            if (dt.Rows.Count > 0)
            {
                rptKQ.txtSoHS.Text      = txtSoHS.Text.ToUpper();
                rptKQ.txtSoPhieu.Text   = txtSoBN.Text.ToUpper();
                rptKQ.barSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.txtDiaChi.Text    = dt.Rows[0]["DiaChi"].ToString();
                rptKQ.txtketluan.Rtf    = dt.Rows[0]["KetLuanRtf"].ToString()==""? dt.Rows[0]["KetLuan"].ToString() : dt.Rows[0]["KetLuanRtf"].ToString();
                rptKQ.txtbslaymau.Text  = comPTVien.Text.ToString();
                rptKQ.txtChatBP.Text    = Xn.ChatBP;
                rptKQ.txtDVChiDinh.Text = comDVChiDinh.Text;
                //rptKQ.picLogo.Image = new Bitmap(Application.StartupPath + "//images//logo.png");
                checkKQ(rptKQ, dt);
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

            rptKQ.txthoten.Text = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text = Xn.Para;
            rptKQ.txtDienThoai.Text = Xn.DienThoai;
            rptKQ.txtChatBP.Text = Xn.ChatBP;
            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString();
                                //+ "(" + dt.Rows[0]["Tuoi"].ToString() + " Tuổi)";
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text = Uit.it_Parse.ToDateTime(Xn.NgayLayMau).ToString("dd/MM/yyyy");
            rptKQ.txtngaynhanmau.Text = Uit.it_Parse.ToDateTime(Xn.NgayNhan).ToString("dd/MM/yyyy");

            if (txtKetLuan1.GetPlainText() == "")
            {
                return 1;
            }

            rptKQ.piclan1.Image = pic1.Image;
            rptKQ.piclan2.Image = pic2.Image;
            cdate = DateTime.Parse(dt.Rows[0]["CDate"].ToString());
            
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

            rptKQ.txtngaygioin.Text = DateTime.Now.ToString("dd/MM/yyyy, HH:mm:ss");
            rptKQ.txtbsthuchien.Text = comBacSi.Text;
            //rptKQ.txtketluan.Rtf = kqPAP.KetLuanRtf;   
            return 0;
        }

        private void btnPrintRevew_Click(object sender, EventArgs e)
        {
            try
            {
                if (flagKQ != 0 && flagLuu != 0)
                {
                    rptKQPAP rptKQ = new rptKQPAP();
                    int rs = SerDataToReport(rptKQ);
                    if (rs != 0)
                    {
                        MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                        return;
                    }
                    rptKQ.ShowPreviewDialog();
                    //UpdatePhatHanh(1);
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
                // Disconnect camera to release native resources promptly
                try { ucl_ToupcamViewerControl1?.Disconnect(); } catch { }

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
               
        /// <summary>
        /// xoa hinh kho xoa ketqua
        /// </summary>
        /// <param name="kqLan">hinh ket qua lan thu i</param>
        /// <param name="loaiHinh">loai hinh x100 hay x400</param>
        private void xoaHinh(ref PictureEdit picXoa, ref Bitmap hinhXoa
                            , string kqLan, string loaiHinh)
        {
            string urlServer = sThuMucLuu +"\\" + loaiHinh + "_" + kqLan + ".jpg";
            string urlLocal = Application.StartupPath + "\\PictureTemp"
                                   + "\\" + loaiHinh + "_" + kqLan + ".jpg";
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
            try
            {
                //xoa database
                bool rs = KQBUS.DeleteKQPAP(txtSoBN.Text, conpk);

                if (rs)
                {
                    //xoa hinh
                    //xoaHinh(ref picCL1, ref bmHinh1, txtsotieuban.Text, "X100");
                    //xoaHinh(ref picCL2, ref bmHinh2, txtsotieuban.Text, "X400");
                    //xoa detail
                    bool rsdel = false;
                    rsdel = KQBUS.DeleteKQPAP_dtl(txtSoBN.Text, conpk);

                    //update xac nhan
                    bool kqup = false;
                    kqup = KQBUS.UpdateXacNhan(txtSoBN.Text,txtSoTieuBan.Text, 0, 1, conpk);
                    if (kqup)
                    {
                        //dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
                        dataTran[0] = 0;
                        dataTran[1] = 1;
                        flagLuu = 0;
                        flagKQ = 0;
                        btngo_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnSuaKQ_Click(object sender, EventArgs e)
        {
            try
            {
                flagLuu = 0;
                //pnlKQ.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
                // Enable Update only in edit mode
                btnCapnhat.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckSave())
                {
                    kqPAP.SoBN              = txtSoBN.Text;
                    kqPAP.KetLuan           = txtKetLuan1.GetPlainText();
                    kqPAP.KetLuanRtf        = txtKetLuan1.GetRtf();
                    kqPAP.IDBacSiTH         = comBacSi.EditValue.ToString();
                    kqPAP.IDKTV             = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham      = int.Parse(radLoaiBenhPham.EditValue.ToString());
                    kqPAP.SoTBan            = txtSoTieuBan.Text;
                    kqPAP.Host              = Uit.it_Computer.ComputerName().ToString();
                    kqPAP.UserName          = UserDTO.LoginName.ToString();
                    kqPAP.CDate             = DateTime.Today;
                    kqPAP.pDate             = DateTime.Now;
                    kqPAP.IDDoiTac          = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
                    //kiem tra cho ke qua nao khong
                    DataTable dtListBenh    = GetThongTinSearchBUS.GetDsBenhPAP(conpk);//ds cac benh
                    
                    //kiem tra luoi kq
                    DataTable dtkq = new DataTable();
                    dtkq = (DataTable)gridConListBenh.DataSource;

                    int selectedCount = 0;
                    foreach (DataRow r in dtkq.Rows)
                    {
                        int val;
                        if (int.TryParse(Convert.ToString(r["Chon"]), out val) && val == 1)
                            selectedCount++;
                    }
                    if (selectedCount == 0)
                    {
                        MessageBox.Show("Bạn phải chon kết quả bệnh!!!", "Thông Báo");
                        frmKetQua_Load(sender, e);
                        btnCapnhat.Visible = false;
                        btnSuaKQ.Visible = true;
                        return;
                    }
                    else//update master
                    {
                        bool rsUpMas = false;
                        kqPAP.IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
                        rsUpMas = KQBUS.UpdateKetQuaPAP(kqPAP, conpk);
                    }
                    //cap nhat cac ket qua detail
                    bool rsdel = false;
                    rsdel = KQBUS.DeleteKQPAP_dtl(txtSoTieuBan.Text, conpk);
                    if (rsdel)
                    {                        
                        bool rsins = true;
                        foreach (DataRow row in dtkq.Rows)
                        {
                            int chon;
                            if (int.TryParse(Convert.ToString(row["Chon"]), out chon) && chon == 1)
                            {
                                int IDBenh = int.Parse(row["IDBenh"].ToString());
                                int IDNhomBenh = int.Parse(row["IDNhomBenh"].ToString());
                                rsins &= KQBUS.InsertKetQuaPAP_dtl(txtSoTieuBan.Text, IDBenh
                                                                        , IDNhomBenh, conpk);
                            }
                        }
                        if (rsins)
                        { 
                            btnSuaKQ.Visible = true;
                            btnCapnhat.Visible = false;
                           // pnlKQ.Enabled = false;
                            flagLuu = 1;
                            flagKQ = 1;
                            // đã có kết quả -> bật các nút khác, tắt lưu
                            UpdateResultActionButtons(true);
                        }
                           
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void frmKetQua_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    if (btnCapnhat.Enabled == true)
                        btnCapnhat_Click(sender, e);
                    break;
                case Keys.F3:
                    if (btnSuaKQ.Enabled == true)
                        btnSuaKQ_Click(sender, e);
                    break;
                case Keys.F4:
                    if (btnLuuKetQua.Enabled == true)
                    {
                        btnLuuKetQua_Click(sender, e);
                    }
                    
                    break;
                case Keys.F8:
                    btnInKQ_Click(sender, e);
                    break;
                case Keys.F9:
                    btnChupHinhX100_Click(sender, e);
                    break;
                case Keys.F10:
                    btnChupHinhX400_Click(sender, e);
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
                xoaHinh(ref pic1, ref bmHinh1, txtSoTieuBan.Text, "X100");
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
                xoaHinh(ref pic2, ref bmHinh2, txtSoTieuBan.Text, "X400");
            }
            catch (Exception ex)
            {
                MessageBox.Show("CH- " + ex.Message, "Thông Báo");
            }
        }

        private void txtKetLuan1_Leave(object sender, EventArgs e)
        {
            //this.txtKetLuan1.Properties.Appearance.BackColor = System.Drawing.Color.White;
            //this.txtKetLuan1.Properties.Appearance.Options.UseBackColor = true;
        }

        private void txtKetLuan1_Enter(object sender, EventArgs e)
        {
            //this.txtKetLuan1.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(211)))));
            //this.txtKetLuan1.Properties.Appearance.Options.UseBackColor = true;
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
            DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {                 
                    txtSoHS.Text = dt.Rows[0]["SoHS"].ToString();
                    Xn.SoHS = txtSoHS.Text;
                    txtSoBN.Text = dt.Rows[0]["SoBN"].ToString();
                    Xn.SoBN = dt.Rows[0]["SoBN"].ToString();
                   
                    Xn.SoNV = dt.Rows[0]["sonhapvien"].ToString();
                    txtHoTen.Text = dt.Rows[0]["HoTen"].ToString();
                    Xn.HoTen = dt.Rows[0]["HoTen"].ToString();
                    txtGioi.Text = dt.Rows[0]["gioi"].ToString();
                    Xn.Gioi = dt.Rows[0]["GioiTinh"].ToString();
                    txtTuoi.Text = dt.Rows[0]["namsinh"].ToString();
                                 //+ "(" + dt.Rows[0]["tuoi"].ToString() + " Tuổi)";
                    Xn.NamSinh = dt.Rows[0]["namsinh"].ToString();
                    Xn.Tuoi = dt.Rows[0]["tuoi"].ToString();

                    txtDichVu.Text = dt.Rows[0]["tendvu"].ToString();
                    Xn.TenDVu = dt.Rows[0]["tendvu"].ToString();

                    txtDienThoai.Text = dt.Rows[0]["DienThoai"].ToString();
                    Xn.DienThoai = dt.Rows[0]["DienThoai"].ToString();   

                    txtChuanDoan.Text = dt.Rows[0]["chandoan"].ToString();
                    Xn.ChuanDoan = dt.Rows[0]["chandoan"].ToString();

                    Xn.NgayLayMau = dt.Rows[0]["ngaylaymau"].ToString();
                    Xn.NgayNhan = dt.Rows[0]["ngaynhan"].ToString();
                    Xn.DVuCode = dt.Rows[0]["dvucode"].ToString();

                    txtPara.Text = dt.Rows[0]["para"].ToString();
                    Xn.Para = dt.Rows[0]["para"].ToString();
                    
                    Xn.ChatBP = dt.Rows[0]["chatbp"].ToString();

                    comDVChiDinh.EditValue = dt.Rows[0]["DViChiDinh"].ToString();
                    comPTVien.EditValue = dt.Rows[0]["ptvid"].ToString();
                    
                    lblDVCode.Text = Xn.DVuCode;
                    lblLoaiBN.Text = dt.Rows[0]["LoaiBN"].ToString();
                    lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime( dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
                    CreateDir();
                    flagKQ = 1;
                    flagLuu = 1;
                    ReloadImage(pathTemp, sThuMucLuu);
                    //tao folder tam tren local de luu hinh
                    string[] words = txtSoBN.Text.Split(new string[] { "*" }, StringSplitOptions.None);
                    string stb = "";
                    if (words.Length > 1)
                        stb = words[0] + "_" + words[1];
                    else
                        stb = txtSoBN.Text;
                    comDSDoiTac.EditValue = dt.Rows[0]["IDDoiTac"].ToString(); 

                    pathTemp = Application.StartupPath + "\\PictureTemp";

                    if (!Directory.Exists(pathTemp))
                    {
                        Directory.CreateDirectory(pathTemp);
                    }
                }
                else
                {
                    initControl(this);                   
                }
            }
            
            LoadHinh();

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

        private void LoadHinh_FromURL(PictureEdit edit, string pathStr)
        {
            if (File.Exists(pathStr))
            {
                if (edit.Name == "pic100")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh1 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh1;
                }

                if (edit.Name == "pic400")
                {
                    Stream stream = File.Open(pathStr, FileMode.Open,
                    FileAccess.Read, FileShare.Delete);
                    bmHinh2 = (Bitmap)Bitmap.FromStream(stream);
                    stream.Close();
                    edit.Image = bmHinh2;
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlTemp">url tren may local</param>
        /// <param name="urlSer">url tren may server</param>
        public void ReloadImage(string urlTemp, string urlSer)
        {
            // Ensure local temp directory exists
            if (string.IsNullOrWhiteSpace(urlTemp))
            {
                urlTemp = Path.Combine(Application.StartupPath, "PictureTemp");
            }
            if (!Directory.Exists(urlTemp))
            {
                try { Directory.CreateDirectory(urlTemp); } catch { }
            }

            // load hinh x100
            string urlLocal1 = Path.Combine(urlTemp, $"x100_{txtSoTieuBan.Text}.jpg");
            string urlServ1 = string.IsNullOrWhiteSpace(urlSer) ? string.Empty : Path.Combine(urlSer, $"x100_{txtSoTieuBan.Text}.jpg");

            if (File.Exists(urlLocal1))
            {
                LoadHinh_FromURL(pic1, urlLocal1);
            }
            else if (!string.IsNullOrWhiteSpace(urlServ1) && File.Exists(urlServ1))
            {
                LoadHinh_FromURL(pic1, urlServ1);
            }
            else
            {
                ClearHinh(1);
                if (pic1.Name == "pic100")
                {
                    bmHinh1 = null;
                    pic1.Image = null;
                }
            }

            // load hinh x400
            string urlLocal2 = Path.Combine(urlTemp, $"x400_{txtSoTieuBan.Text}.jpg");
            string urlServ2 = string.IsNullOrWhiteSpace(urlSer) ? string.Empty : Path.Combine(urlSer, $"x400_{txtSoTieuBan.Text}.jpg");

            if (File.Exists(urlLocal2))
            {
                LoadHinh_FromURL(pic2, urlLocal2);
            }
            else if (!string.IsNullOrWhiteSpace(urlServ2) && File.Exists(urlServ2))
            {
                LoadHinh_FromURL(pic2, urlServ2);
            }
            else
            {
                ClearHinh(2);
                if (pic2.Name == "pic400")
                {
                    bmHinh2 = null;
                    pic2.Image = null;
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _seq.Next();
           
            btngo_Click(sender, e);
            
        }

        private void txtsotieuban_Validated(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            dvVietTat = VietTatBUS.GetVietTatAll( conpk).DefaultView;
            dvVietTat.Sort = "ChuTat";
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
                   
                    if(dvVietTat[id]["NoiDung2_uni"].ToString().Trim()!="")
                        replaceText = dvVietTat[id]["NoiDung2_uni"].ToString().ToUpper();
                    else
                        replaceText = dvVietTat[id]["NoiDung1_uni"].ToString();

                    resultText = originalText.Substring(0, head) + replaceText + originalText.Substring(tail + 1);
                    textBox.Text = resultText;
                    textBox.SelectionStart = tail + 2 + replaceText.Length - tempText.Length;
                    textBox.ScrollToCaret();
                }
            }
        }

        // Overload for new rich-text uclInputText editor
        public void LookUpAndReplace(ref uclInputText textBox)
        {
            if (textBox == null) return;

            string originalText = textBox.GetPlainText() ?? string.Empty;
            if (originalText.Length == 0) return;

            int tail = Math.Max(0, textBox.SelectionStart - 2);
            int head = tail;

            // Find the start of the word (break at space or newline)
            while (head >= 0 && head < originalText.Length)
            {
                string ch = originalText.Substring(head, 1);
                if (ch == " " || ch == "\n") break;
                head--;
            }
            head++;

            if (tail >= head && tail < originalText.Length)
            {
                string tempText = originalText.Substring(head, tail - head + 1);
                int id = dvVietTat?.Find(tempText) ?? -1;
                if (id >= 0)
                {
                    string replaceText = string.Empty;
                    var nd2 = Convert.ToString(dvVietTat[id]["NoiDung2_uni"]).Trim();
                    var nd1 = Convert.ToString(dvVietTat[id]["NoiDung1_uni"]);
                    replaceText = !string.IsNullOrEmpty(nd2) ? nd2.ToUpper() : nd1;

                    string resultText = originalText.Substring(0, head) + replaceText + originalText.Substring(tail + 1);
                    textBox.PlainText = resultText;

                    // Move caret to after replaced text, preserving spacing logic from legacy code
                    int newCaret = tail + 2 + replaceText.Length - tempText.Length;
                    textBox.SelectionStart = Math.Max(0, Math.Min(newCaret, resultText.Length));
                    textBox.ScrollToCaret();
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

        private void txtKetLuan1_KeyUp(object sender, KeyEventArgs e)
        {
            // Support new uclInputText control (rich text) while keeping legacy behavior
            if (e.Control) return;
            try
            {
                if (e.KeyCode == Keys.Space)
                {
                    // Determine editor type
                    if (sender is uclInputText rtfEdit)
                    {
                        string text = rtfEdit.GetPlainText() ?? string.Empty;
                        int vt = Math.Max(0, rtfEdit.SelectionStart - 1);
                        if (text.TrimEnd().Length >= 2)
                        {
                            string tutat = TuVietTat(text, vt);
                            if (tutat.Length >= 2)
                            {
                                LookUpAndReplace(ref rtfEdit);
                            }
                        }
                    }
                    else if (sender is MemoEdit memo)
                    {
                        string text = memo.Text;
                        int vt = memo.SelectionStart - 1;
                        if (text.TrimEnd().Length >= 2)
                        {
                            string tutat = TuVietTat(text, vt);
                            if (tutat.Length >= 2)
                            {
                                LookUpAndReplace(ref memo);
                            }
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Không gõ tắt được!");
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
        private int p100 = 0, p400 = 0;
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
          
            DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(DVuCode, conpk);
            int NhomPL = 0;
            if (dtPL.Rows.Count > 0)
                NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());

            pathStr = pathTemp + PreName + sotieuban + ".jpg";          
            pathHinh1Ser = ThuMucLuu + PreName + sotieuban + ".jpg";
            
            try
            {
                // save image to temp directory
                if (imgTimes == 1 && pic1.Image != null)
                {
                    pic1.Image.Save(pathStr, ImageFormat.Jpeg);
                }
                else if (imgTimes == 2 && pic2.Image != null)
                {
                    pic2.Image.Save(pathStr, ImageFormat.Jpeg);
                }

                if (File.Exists(pathStr))
                {
                    isImg[0] = 1;
                    if (!Directory.Exists(ThuMucLuu))
                    {
                        Directory.CreateDirectory(ThuMucLuu);
                    }
                    if (File.Exists(pathHinh1Ser))
                    {
                        File.Delete(pathHinh1Ser);
                    }
                    File.Copy(pathStr, pathHinh1Ser, true);
                }
            }
            finally
            {
                try { if (File.Exists(pathStr)) File.Delete(pathStr); } catch { }
                // Free references to images to minimize memory
                if (imgTimes == 1)
                {
                    var tmp = pic1.Image; pic1.Image = pic1.Image; // keep assigned; do not null UI
                    // no dispose here as PictureEdit owns it; we disposed old images elsewhere
                }
                else if (imgTimes == 2)
                {
                    var tmp2 = pic2.Image; pic2.Image = pic2.Image;
                }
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
                    if (old != null) old.Dispose();

                    LuuImage("\\x400_", 2);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi chụp hình: {ex.Message}");
            }
        }

        private void radLoaiBenhPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pic1_EditValueChanged(object sender, EventArgs e)
        {
            // No heavy work here to keep UI responsive; placeholder for future hooks
        }
    }
}
