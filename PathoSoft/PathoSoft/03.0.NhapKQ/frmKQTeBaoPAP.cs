// File: PathoSoft/03.0.NhapKQ/frmKQTeBaoPAP.cs
// Version: v2026.10.19.8
// Updated: 2026-10-19
// Changes: Authenticate/read result images in bounded background workers; guard stale/manual/disposed requests and incomplete report images.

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
using System.ComponentModel;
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
using PathoSoft.Infrastructure;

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
            ImageStorageSettingDTO setting = GetResultImageSetting();
            strPathHinh = setting.RootPath;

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
        private PictureEdit _pictureDangChon;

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
            if (resultLookupsLoaded) return;
            DataTable dtbs = GetThongTinSearchBUS.GetGPBPersonnelByRole(true, conpk);
            comBacSi.Properties.DataSource = dtbs;
            combsDuyetKQ.Properties.DataSource = dtbs.Copy();
            comKTV.Properties.DataSource = GetThongTinSearchBUS.GetGPBPersonnelByRole(false, conpk);
            comDVChiDinh.Properties.DataSource  = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comPTVien.Properties.DataSource     = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);

            comDSDoiTac.Properties.DataSource   = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue               = 100;
            // Màn hình trống vẫn chọn bác sĩ của user; kết quả đã lưu
            // được loadKQ/RefreshHuyKySo gán từ dữ liệu thực tế.
            if (string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                SetDefaultBacSiDangNhap();
            resultLookupsLoaded = true;
        }

        private void SetDefaultBacSiDangNhap()
        {
            string idBacSi = NhanVienGPBBUS.GetIDBacSiByLoginName(
                UserDTO.LoginName, conpk);
            comBacSi.EditValue = string.IsNullOrWhiteSpace(idBacSi)
                ? null
                : (object)idBacSi;
        }

        private void SetThongTinChiDinh(TTXacNhanDTO thongTin)
        {
            txtIDChiDinh.Text = thongTin != null && thongTin.IDChiDinh.HasValue
                ? thongTin.IDChiDinh.Value.ToString()
                : string.Empty;
            txtIDChiTietChiDinh.Text = thongTin != null && thongTin.IDChiTietChiDinh.HasValue
                ? thongTin.IDChiTietChiDinh.Value.ToString()
                : string.Empty;
            txtMaVaoVien.Text = thongTin == null ? string.Empty : (thongTin.SoNV ?? string.Empty);
        }

        private string GetSoBenhNhan()
        {
            return Xn == null ? string.Empty : (Xn.SoBN ?? string.Empty);
        }

        private long GetIDChiDinhKySo()
        {
            long idChiDinh;
            if (!long.TryParse((txtIDChiDinh.Text ?? string.Empty).Trim(), out idChiDinh) ||
                idChiDinh <= 0)
                throw new InvalidOperationException(
                    "Không xác định được IDChiDinh để ký số. Vui lòng kiểm tra dữ liệu tiếp nhận HIS.");
            return idChiDinh;
        }

        private static long? GetNullableInt64(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) ||
                row[columnName] == DBNull.Value)
                return null;
            long value;
            return long.TryParse(Convert.ToString(row[columnName]), out value) && value > 0
                ? (long?)value
                : null;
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
            SetThongTinChiDinh(Xn);
            txtDichVu.Text      = Xn.TenDVu;
            
            txtDVChiDinh.Text   = comDVChiDinh.Text;
            txtChuanDoan.Text   = Xn.ChuanDoan;
            txtSoTieuBan.Text   = Xn.SoTieuBan;
            lblLoaiBN.Text      = Xn.LoaiBN.ToString();
            lblDVCode.Text      = Xn.DVuCode;
        }
                
        private void loadKQ()
        {
            resultAccessGuard.Restore();
            memoGhiChuNoiBo.Text = string.Empty;
            memoGhiChuNoiBo.Properties.ReadOnly = true;          
            //load lai kq
            DataTable dt = TraceResultLoad("result.query", () => KQBUS.GetKetQuaPAP(txtSoTieuBan.Text, txtSoHS.Text, conpk));
            DataTable dtListBenh = GetThongTinSearchBUS.GetDsBenhPAP(conpk);
            
            if (dt.Rows.Count > 0)//da co kq
            {
                radioGroup1.EditValue = dt.Columns.Contains("ChatLuongPhet") &&
                    dt.Rows[0]["ChatLuongPhet"] != DBNull.Value &&
                    Convert.ToInt32(dt.Rows[0]["ChatLuongPhet"]) == 0 ? 0 : 1;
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
                flagLuu = 0;
                flagKQ = 0;
                btnSuaKQ.Visible = true;
                btnCapnhat.Visible = false;
                txtKetLuan1.ReadOnly = false;
                radioGroup1.EditValue = 1;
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
                SetDefaultBacSiDangNhap();
            }
            gridConListBenh.DataSource = dtListBenh;
            gridVDSBenh.ExpandAllGroups();
            memoGhiChuNoiBo.Text = NhanMauBoSungBUS.Get(txtSoTieuBan.Text).GhiChuNoiBo;
            TraceResultLoad("result.permissions", RefreshHuyKySo);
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
            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bm);
        }
        
        string path = "";
        private void LoadLaiHinhKQ(string lanthu, PictureEdit pic1, PictureEdit pic2
                                    , ref Bitmap Hinh1, ref Bitmap Hinh2)
        {
            string specimen = (lanthu ?? string.Empty).Trim();
            Hinh1 = null;
            Hinh2 = null;
            LoadHinh(pic1, ref Hinh1);
            LoadHinh(pic2, ref Hinh2);
            QueueResultMicroscopicImages(specimen);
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
        private string signedPdfRootPath = string.Empty;
        private string signedPdfShareUserName = string.Empty;
        private string signedPdfSharePassword = string.Empty;

        private void LoadDoctorSignatureStorage()
        {
            DigitalSignatureConfigurationDTO configuration =
                DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, conpk);
            signedPdfRootPath = (configuration.SignedPdfRootPath ?? string.Empty).Trim();
            signedPdfShareUserName = configuration.FileShareUserName;
            signedPdfSharePassword = configuration.FileSharePassword;
        }

        private Bitmap LoadDoctorSignatureImage(object ptvId)
        {
            string doctorCode = Convert.ToString(ptvId).Trim();
            if (string.IsNullOrWhiteSpace(doctorCode) ||
                string.Equals(doctorCode, "NULL", StringComparison.OrdinalIgnoreCase))
                return null;
            if (string.IsNullOrWhiteSpace(signedPdfRootPath))
                throw new InvalidOperationException("Chưa có SignedPdfRootPath để đọc ảnh chữ ký bác sĩ chỉ định.");
            string imagePath = Path.Combine(signedPdfRootPath, "NhanVien_HinhChuKy", doctorCode + ".png");
            try
            {
                byte[] bytes = SignedPdfStorage.ReadDoctorSignatureImageFile(
                    imagePath, signedPdfRootPath, signedPdfShareUserName, signedPdfSharePassword);
                if (bytes == null)
                {
                    Logger.Warn("Không có ảnh chữ ký bác sĩ chỉ định mã " + doctorCode + "; path=" + imagePath);
                    return null;
                }
                // Clone để ảnh vẫn dùng được khi stream đọc đã đóng; không giữ khóa file PNG.
                using (MemoryStream stream = new MemoryStream(bytes, false))
                using (Image image = Image.FromStream(stream, true, true))
                    return new Bitmap(image);
            }
            catch (Exception ex)
            {
                Logger.Error("Đọc ảnh chữ ký bác sĩ chỉ định mã " + doctorCode + "; path=" + imagePath, ex);
                throw new InvalidOperationException("Không thể đọc ảnh chữ ký bác sĩ chỉ định mã " +
                    doctorCode + " tại " + imagePath + ". " + ex.Message, ex);
            }
        }

        private void frmKetQua_Load(object sender, EventArgs e)
        {
            InitializeBackgroundResultImages();
            try
            {
                RunResultLoad(() => TraceResultLoad("form.open.total", () =>
                {
                    TraceResultLoad("connect.gpb", CnPKham);
                    TraceResultLoad("settings.signature", LoadDoctorSignatureStorage);
                    TraceResultLoad("settings.images", getPathStrHinh);
                    TraceResultLoad("lookups", loadComboBox);
                    if (ByTB != 1 && Xn != null)
                    {
                        loadTTHC();
                        ptnByTB.Visible = false;
                        txtSoTieuBan.Enabled = false;
                    }
                    // btngo_Click owns the single receiving/result/image load for this specimen.
                    btngo_Click(sender, e);
                    if (string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                    {
                        RefreshHuyKySo();
                        btnKyVaPhatHanh.Enabled = false;
                    }
                    if (dvVietTat == null)
                    {
                        dvVietTat = TraceResultLoad("lookups.abbreviations", () => VietTatBUS.GetVietTatAll(conpk)).DefaultView;
                        dvVietTat.Sort = "ChuTat";
                    }
                    if (_seq == null)
                        _seq = new SequenceManager(txtSoTieuBan, btnPrevious, allowExpand: true, minValue: 1);
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông Báo");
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
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void CreateDir()
        {
            CnPKham();
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            strPathHinh = setting.RootPath;
            sThuMucLuu = ImageStorageService.EnsureStorageFolder(
                setting, GetImageStorageDate());
        }

        private void TryCreateDirForLoading()
        {
            PrepareResultImageFolder(GetImageStorageDate());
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

            if (radioGroup1.EditValue == null ||
                string.IsNullOrWhiteSpace(Convert.ToString(radioGroup1.EditValue)))
            {
                ErrorProvider.SetError(radioGroup1, "Bạn phải chọn chất lượng phết!");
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

        private int GetChatLuongPhetValue()
        {
            return Uit.it_Parse.ToInteger(radioGroup1.EditValue) == 0 ? 0 : 1;
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {
            radioGroup1.Focus();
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
            if (!MayChangeResult()) return;
            try
            {
                if (CheckSave())
                {

                    this.ketqua = 1;
                    ///kiem tra ket qua truoc khi luu
                    ///set value ket qua                
                    kqPAP.SoBN          = GetSoBenhNhan();
                    kqPAP.SoHS          = txtSoHS.Text;
                    kqPAP.SoTBan        = txtSoTieuBan.Text;
                    kqPAP.KetLuan       = txtKetLuan1.GetPlainText();
                    kqPAP.KetLuanRtf    = txtKetLuan1.GetRtf() ;
                    kqPAP.IDBacSiTH = comBacSi.EditValue.ToString();
                    kqPAP.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
                    kqPAP.IDKTV         = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham  = int.Parse(radLoaiBenhPham.EditValue.ToString());
                    kqPAP.ChatLuongPhet = GetChatLuongPhetValue();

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
                    kqPAP.GhiChuNoiBo = memoGhiChuNoiBo.Text;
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
                    RefreshHuyKySo();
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
                if (Infrastructure.SignedPdfOutput.ShowIfSigned(
                    txtSoTieuBan.Text, "PAP", this, true)) return;
                if (flagKQ == 0)
                {
                    XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                }
                else if (flagLuu == 1)
                {
                    using (rptKQPAP rptKQ = new rptKQPAP())
                    {
                        if (SerDataToReport(rptKQ) != 0)
                        {
                            XtraMessageBox.Show("Bạn chưa nhập kết luận!", "Thông báo");
                            return;
                        }
                        rptKQ.ShowPreviewDialog();
                    }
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

        private static string FormatSampleDate(string value)
        {
            DateTime parsed;
            return DateTime.TryParse(value, out parsed)
                ? parsed.ToString("dd/MM/yyyy HH:mm") : string.Empty;
        }

        private readonly ResultDoctorAccessGuard resultAccessGuard =
            new ResultDoctorAccessGuard();
        private string lastDoctorNotice;

        private bool MayChangeResult()
        {
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(specimen)) return true;
            var state = ResultDoctorAccessGuard.Read(specimen, "PAP", conpk);
            if (!state.HasResult) return true;
            bool owner = ResultDoctorAccessGuard.IsCurrentDoctor(state, conpk);
            if (!state.IsSigned && owner)
            {
                // Check access against the saved doctor; preserve the user's selection for saving.
                Infrastructure.ResultOverrideService.SetAuditActor(conpk);
                return true;
            }
            var profile = Infrastructure.ResultOverrideService.GetProfile(conpk);
            string message = state.IsSigned && Infrastructure.ResultOverrideService.MayTakeover(state, profile)
                ? "Kết quả cần được tiếp quản trước khi sửa. Hãy dùng nút Huỹ ký số và ghi lý do."
                : ResultDoctorAccessGuard.DeniedMessage(state, owner);
            XtraMessageBox.Show(message, "Quyền thao tác kết quả",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void RefreshHuyKySo()
        {
            // Doctor selections stay editable for every result state, including an empty form.
            comBacSi.Enabled = true;
            comBacSi.Properties.ReadOnly = false;
            combsDuyetKQ.Enabled = true;
            combsDuyetKQ.Properties.ReadOnly = false;

            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(specimen))
            {
                btnXoatKQ.Enabled = false;
                resultAccessGuard.Restore();
                txtKetLuan1.ReadOnly = false;
                memoGhiChuNoiBo.Properties.ReadOnly = false;
                btnKyVaPhatHanh.Visible = true;
                btnGhiDe.Visible = false;
                btnGhiDe.Enabled = false;
                return;
            }
            var state = ResultDoctorAccessGuard.Read(specimen, "PAP", conpk);
            bool owner = ResultDoctorAccessGuard.IsCurrentDoctor(state, conpk);
            combsDuyetKQ.EditValue = state.HasResult &&
                !string.IsNullOrWhiteSpace(state.ReviewerId)
                    ? (object)state.ReviewerId : null;
            if (state.HasResult)
                comBacSi.EditValue = state.DoctorId;
            else
                SetDefaultBacSiDangNhap();

            var profile = Infrastructure.ResultOverrideService.GetProfile(conpk);
            bool mayTakeover = Infrastructure.ResultOverrideService.MayTakeover(state, profile);
            bool restricted = state.HasResult && (state.IsSigned || !owner);
            txtKetLuan1.ReadOnly = restricted || (state.HasResult && !btnCapnhat.Visible);
            memoGhiChuNoiBo.Properties.ReadOnly = txtKetLuan1.ReadOnly;
            resultAccessGuard.SetLocked(this, restricted,
                btnPrintRevew, btnInKQ, btnThoat, btngo, btnPrevious, btnNext,
                mayTakeover ? btnGhiDe : null);
            btnGhiDe.Enabled = mayTakeover;
            btnXoatKQ.Enabled = !dangXoaKetQua && !dangKyKetQua && state.HasResult && !state.IsSigned && owner;
            btnKyVaPhatHanh.Visible = !state.IsSigned;
            btnGhiDe.Visible = state.IsSigned;
            btnKyVaPhatHanh.Enabled = !dangKyKetQua && !dangXoaKetQua && state.HasResult && !state.IsSigned && owner &&
                flagKQ == 1 && flagLuu == 1 &&
                NhanVienGPBBUS.CanUseDigitalSignature(UserDTO.LoginName, conpk);
            btnPrintRevew.Enabled = state.HasResult;
            btnInKQ.Enabled = state.HasResult;

            string notice = state.HasResult && !owner
                ? specimen + ":" + state.DoctorId + ":" + state.IsSigned : null;
            if (notice != null && !string.Equals(lastDoctorNotice, notice,
                StringComparison.OrdinalIgnoreCase))
            {
                lastDoctorNotice = notice;
                XtraMessageBox.Show(state.IsSigned && mayTakeover
                    ? "Bác sĩ thực hiện khác với tài khoản đang đăng nhập. Hãy dùng nút Huỹ ký số để tiếp quản và ghi nhật ký trước khi sửa."
                    : ResultDoctorAccessGuard.DeniedMessage(state, owner),
                    "Quyền thao tác kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (notice == null) lastDoctorNotice = null;
        }

        private async void btnGhiDe_Click(object sender, EventArgs e)
        {
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            var state = ResultDoctorAccessGuard.Read(specimen, "PAP", conpk);
            var profile = Infrastructure.ResultOverrideService.GetProfile(conpk);
            if (!Infrastructure.ResultOverrideService.MayTakeover(state, profile))
            {
                XtraMessageBox.Show("Quyền hủy ký số hoặc trạng thái kết quả đã thay đổi. Vui lòng tải lại.",
                    "Huỹ ký số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshHuyKySo();
                return;
            }
            string warning = state.IsSigned
                ? "Kết quả đã ký số. Hệ thống sẽ thử hủy HSM, xóa PDF và rút phát hành HIS/GPB trước khi tiếp quản; vẫn thực hiện khi HSM báo lỗi. Tiếp tục?"
                : "Tiếp quản kết quả của bác sĩ khác? Bản gốc sẽ được lưu để tra soát và hoàn tác.";
            if (XtraMessageBox.Show(warning, "Xác nhận hủy ký số",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            string reason = Convert.ToString(XtraInputBox.Show(
                "Nhập lý do hủy ký số:", "Lý do hủy ký số", ""));
            if (string.IsNullOrWhiteSpace(reason)) return;
            btnGhiDe.Enabled = false;
            string cancellationWarning = null;
            try
            {
                long auditId = await Infrastructure.ResultOverrideService.TakeoverAsync(
                    specimen, "PAP", reason, state.DoctorId,
                    warningText => cancellationWarning = warningText);
                loadKQ();
                RefreshHuyKySo();
                XtraMessageBox.Show("Đã tiếp quản kết quả cho bác sĩ đang đăng nhập. Mã nhật ký: " + auditId +
                    "\r\nCác chỉnh sửa tiếp theo được ghi vào nhật ký đối soát." +
                    (string.IsNullOrEmpty(cancellationWarning) ? string.Empty : "\r\n" + cancellationWarning),
                    "Huỹ ký số", MessageBoxButtons.OK,
                    string.IsNullOrEmpty(cancellationWarning) ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Ghi đè kết quả PAP chưa hoàn tất.", ex);
                try { RefreshHuyKySo(); }
                catch (Exception refreshError)
                {
                    Infrastructure.Logger.Error("Không tải lại được trạng thái PAP sau lỗi ghi đè.", refreshError);
                }
                XtraMessageBox.Show(ex.Message,
                    "Hủy ký số chưa hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnKyVaPhatHanh_Click(object sender, EventArgs e)
        {
            if (!ResultImagesReadyForAction()) return;
            if (dangKyKetQua || dangXoaKetQua) return;
            if (!MayChangeResult()) return;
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

            dangKyKetQua = true;
            btnXoatKQ.Enabled = false;
            btnKyVaPhatHanh.Enabled = false;
            try
            {
                DigitalSignaturePublishResultDTO result =
                    await frmChoKySo.RunAsync(this, async () =>
                    {
                        string pdfPath = Infrastructure.DigitalSignatureWorkflow.GetUnsignedPdfPath(txtSoTieuBan.Text);
                        using (rptKQPAP report = new rptKQPAP())
                        {
                            if (SerDataToReport(report) != 0)
                                throw new InvalidOperationException("Bạn chưa nhập kết luận.");
                            report.ExportToPdf(pdfPath);
                        }
                        return await Infrastructure.DigitalSignatureWorkflow.SignAndPublishAsync(
                            GetIDChiDinhKySo(), txtSoTieuBan.Text, "PAP", pdfPath,
                            Convert.ToString(comBacSi.EditValue), "chuky");
                    });
                processPhatHanh(false);
                RefreshHuyKySo();
                XtraMessageBox.Show("Ký và phát hành thành công.\r\nPDF đã ký: " +
                    (result.HasHisOrder ? result.ArchivedFilePath : result.SignedFilePath) +
                    (result.HasHisOrder
                        ? "\r\nĐã lưu PDF, cập nhật URL ký số và hoàn thành kết quả trên HIS."
                        : "\r\nHồ sơ nội bộ không có chỉ định HIS."),
                        "Ký số", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                RefreshHuyKySo();
                XtraMessageBox.Show(ex.Message, "Ký và phát hành thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangKyKetQua = false;
                if (!IsDisposed && !Disposing)
                {
                    try { RefreshHuyKySo(); }
                    catch (Exception ex) { Infrastructure.Logger.Error("Không tải lại được trạng thái sau ký số.", ex); }
                }
            }
        }

        private void checkKQ(rptKQPAP rptKQ, DataTable dt)
        {
            DataRow firstRow = dt.Rows[0];
            int quality;
            if (!dt.Columns.Contains("ChatLuongPhet") ||
                !int.TryParse(Convert.ToString(firstRow["ChatLuongPhet"]), out quality))
                quality = 1;
            rptKQ.SetChatLuongPhet(quality != 0);

            int loaiBenhPham;
            if (!int.TryParse(Convert.ToString(firstRow["LoaiBenhPham"]), out loaiBenhPham))
                loaiBenhPham = 0;
            rptKQ.chknhungdich.Checked = loaiBenhPham == 1;
            rptKQ.chkthuongquy.Checked = loaiBenhPham == 2;
            rptKQ.chkThinprep.Checked = loaiBenhPham == 3;
            rptKQ.chkKhac.Checked = loaiBenhPham != 1 && loaiBenhPham != 2 && loaiBenhPham != 3;

            // Các ID là khóa của GPB_BENHPAP. Không suy ra vị trí in từ IDNhomBenh:
            // nhóm trong kết quả cũ có thể khác nhóm 2/3 trong danh mục mới.
            var diseaseBoxes = new Dictionary<int, XRCheckBox>
            {
                { 2, rptKQ.txt12 }, { 3, rptKQ.txt13 },
                { 4, rptKQ.txt14 }, { 5, rptKQ.txt15 },
                { 6, rptKQ.txt16 }, { 33, rptKQ.txt28 },
                { 34, rptKQ.txt415 }, { 36, rptKQ.txt417 },
                { 37, rptKQ.txt418 }, { 39, rptKQ.txt416 },
                { 40, rptKQ.txt420 },
                { 42, rptKQ.txt27 }, { 43, rptKQ.txt210 },
                { 44, rptKQ.txt211 }, { 45, rptKQ.txt212 },
                { 46, rptKQ.txt213 },
                { 47, rptKQ.txt318 }, { 48, rptKQ.xrCheckBox3 },
                { 49, rptKQ.xrCheckBox4 }, { 51, rptKQ.xrCheckBox5 },
                { 52, rptKQ.txt214 }, { 53, rptKQ.txt323 },
                { 54, rptKQ.txt324 }, { 55, rptKQ.txt325 },
                { 56, rptKQ.txt326 }, { 57, rptKQ.txt327 }
            };

            foreach (XRCheckBox box in diseaseBoxes.Values)
                box.Checked = false;

            foreach (DataRow row in dt.Rows)
            {
                int idBenh;
                XRCheckBox box;
                if (int.TryParse(Convert.ToString(row["IDBenh"]), out idBenh) &&
                    diseaseBoxes.TryGetValue(idBenh, out box))
                    box.Checked = true;
            }
        }

        public void SetHeaderReport(rptKQPAP rptKQ)
        {
            int IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
            DataTable dtHDInfo = GetThongTinSearchBUS.GetDSDoiTac_ID(IDDoiTac, conpk);
            if (dtHDInfo == null || dtHDInfo.Rows.Count == 0)
            {
                rptKQ.SetHeaderData(
                    string.Empty, string.Empty, string.Empty, string.Empty, false);
                return;
            }

            DataRow row = dtHDInfo.Rows[0];
            string tenDoiTac = row.Table.Columns.Contains("FullName")
                ? Convert.ToString(row["FullName"]).Trim() : string.Empty;
            if (tenDoiTac.Length == 0 && row.Table.Columns.Contains("TenDoiTac"))
                tenDoiTac = Convert.ToString(row["TenDoiTac"]).Trim();
            string diaChi = row.Table.Columns.Contains("DiaChi")
                ? Convert.ToString(row["DiaChi"]).Trim() : string.Empty;
            string dienThoai = row.Table.Columns.Contains("DienThoai")
                ? Convert.ToString(row["DienThoai"]).Trim() : string.Empty;
            string thongTinLienHe = dienThoai.Length > 0
                ? "Điện thoại: " + dienThoai : string.Empty;

            rptKQ.SetHeaderData(
                Application.StartupPath + Convert.ToString(row["URL_Logo"]),
                tenDoiTac,
                diaChi,
                thongTinLienHe,
                true);
        }

        private static string BuildReportHeaderText(DataRow row)
        {
            List<string> lines = new List<string>();
            string fullName = row.Table.Columns.Contains("FullName") ? Convert.ToString(row["FullName"]).Trim() : string.Empty;
            string address = row.Table.Columns.Contains("DiaChi") ? Convert.ToString(row["DiaChi"]).Trim() : string.Empty;
            string phone = row.Table.Columns.Contains("DienThoai") ? Convert.ToString(row["DienThoai"]).Trim() : string.Empty;
            if (fullName.Length > 0) lines.Add(fullName);
            if (address.Length > 0) lines.Add(address);
            if (phone.Length > 0) lines.Add("Điện thoại: " + phone);
            return string.Join(Environment.NewLine, lines.ToArray());
        }

        private int SerDataToReport(rptKQPAP rptKQ)
        {
            RequireResultImagesReadyForReport();
            DateTime cdate = DateTime.Today;
            DataTable dt = KQBUS.GetKetQuaPAP(txtSoTieuBan.Text,txtSoHS.Text, conpk);

            SetHeaderReport(rptKQ);

            if (dt.Rows.Count > 0)
            {
                rptKQ.txtSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString().ToUpper();
                rptKQ.SetPublicationNumber(NhanMauBoSungBUS.Get(
                    Convert.ToString(dt.Rows[0]["SoTieuBan"])).LanBanHanhPAP);
                // MaBenhNhan từ HIS được lưu tại SoHS.
                rptKQ.SetSoBienNhan(!string.IsNullOrWhiteSpace(Xn.SoHS)
                    ? Xn.SoHS.Trim() : (Xn.SoBN ?? string.Empty).Trim());
                rptKQ.txtDiaChi.Text    = dt.Rows[0]["DiaChi"].ToString();
                string rtf = dt.Columns.Contains("KetLuanRtf")
                    ? Convert.ToString(dt.Rows[0]["KetLuanRtf"]) : string.Empty;
                if (!string.IsNullOrWhiteSpace(rtf) &&
                    rtf.TrimStart().StartsWith(@"{\rtf", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        rptKQ.txtketluan.Rtf = rtf;
                    }
                    catch (Exception)
                    {
                        rptKQ.txtketluan.Text = Convert.ToString(dt.Rows[0]["KetLuan"]);
                    }
                }
                else
                    rptKQ.txtketluan.Text = Convert.ToString(dt.Rows[0]["KetLuan"]);
                rptKQ.txtBSChiDinh.Text = comPTVien.Text;
                rptKQ.lblBSCD.Text = comPTVien.Text;
                rptKQ.txtNgayChiDinh.Text = lblNgayChiDinh.Text;
                rptKQ.txtDVChiDinh.Text = comDVChiDinh.Text;
                checkKQ(rptKQ, dt);
            }
            else
            {
                return 1;
            }

            rptKQ.txthoten.Text = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text = Xn.Para;
            // These columns come from GPB_NHANMAU joined by this result's SoTieuBan.
            // Preserve the recorded age; do not recalculate it at preview/signing time.
            string namSinhNhanMau = Convert.ToString(dt.Rows[0]["NamSinh"]).Trim();
            string tuoiNhanMau = Convert.ToString(dt.Rows[0]["Tuoi"]).Trim();
            rptKQ.txttuoi.Text = tuoiNhanMau.Length == 0 ? namSinhNhanMau
                : namSinhNhanMau + " (" + tuoiNhanMau + ")";
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan; 
            rptKQ.txtngaylaymau.Text = FormatSampleDate(Xn.NgayLayMau);
            rptKQ.txtngaynhanmau.Text = FormatSampleDate(Xn.NgayNhan);

            if (txtKetLuan1.GetPlainText() == "")
            {
                return 1;
            }

            rptKQ.piclan1.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic1.Image);
            rptKQ.piclan2.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic2.Image);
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
            Bitmap signatureImage = LoadDoctorSignatureImage(comPTVien.EditValue);
            rptKQ.picBSCD_HinhChuKy.Image = signatureImage;
            rptKQ.picBSCD_HinhChuKy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            rptKQ.picBSCD_HinhChuKy.Visible = signatureImage != null;
            if (signatureImage != null)
                rptKQ.Disposed += (sender, args) => signatureImage.Dispose();
            return 0;
        }

        private void btnPrintRevew_Click(object sender, EventArgs e)
        {
            try
            {
                if (Infrastructure.SignedPdfOutput.ShowIfSigned(
                    txtSoTieuBan.Text, "PAP", this, false)) return;
                if (flagKQ != 0 && flagLuu != 0)
                {
                    using (rptKQPAP rptKQ = new rptKQPAP())
                    {
                        int rs = SerDataToReport(rptKQ);
                        if (rs != 0)
                        {
                            MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                            return;
                        }
                        rptKQ.ShowPreviewDialog();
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
            if (dangKyKetQua && !Enabled)
            {
                e.Cancel = true;
                return;
            }
            if (e.CloseReason == CloseReason.UserClosing &&
                XtraMessageBox.Show(this, "Bạn có muốn thoát màn hình nhập kết quả không?",
                    "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            InvalidateResultImageLoads();
            try
            {
                ClearHinh(ref pic1, ref bmHinh1);
                ClearHinh(ref pic2, ref bmHinh2);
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
        /// Xóa hình vi thể đang chọn.
        /// </summary>
        /// <param name="kqLan">hinh ket qua lan thu i</param>
        /// <param name="loaiHinh">loai hinh x100 hay x400</param>
        private void xoaHinh(ref PictureEdit picXoa, ref Bitmap hinhXoa
                            , string kqLan, string loaiHinh)
        {
            using (ImageStorageService.EnterImageWriteScope())
            {
                MarkResultImageManualChange(picXoa);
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
        }

        private bool dangXoaKetQua;
        private bool dangKyKetQua;

        private async void btnXoatKQ_Click(object sender, EventArgs e)
        {
            if (dangXoaKetQua || dangKyKetQua) return;
            bool wasEnabled = Enabled;
            Infrastructure.ResultDeletionResult deletion = null;
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            try
            {
                if (specimen.Length == 0)
                {
                    XtraMessageBox.Show(this, "Vui lòng chọn số tiêu bản cần xóa kết quả.",
                        "Xóa kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!MayChangeResult()) return;
                if (XtraMessageBox.Show(this,
                    "Xóa toàn bộ kết quả PAP của số tiêu bản " + specimen + "?",
                    "Xác nhận xóa kết quả", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                dangXoaKetQua = true;
                Enabled = false;
                UseWaitCursor = true;
                deletion = await Infrastructure.ResultDeletion.DeleteAsync(
                    specimen, "PAP", UserDTO.LoginName);
                if (IsDisposed || Disposing) return;

                dataTran[0] = 0;
                dataTran[1] = 1;
                flagLuu = 0;
                flagKQ = 0;
                XtraMessageBox.Show(this, deletion.Message, "Xóa kết quả",
                    MessageBoxButtons.OK, deletion.HasWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                txtSoTieuBan.Text = specimen;
                btngo_Click(sender, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Xóa kết quả PAP | SoTieuBan=" + specimen +
                    (deletion == null ? string.Empty : " | LogID=" + deletion.LogID), ex);
                if (!IsDisposed && !Disposing)
                    XtraMessageBox.Show(this,
                        (deletion == null ? "Không hoàn tất thao tác xóa kết quả." :
                            "Đã xóa kết quả nhưng chưa tải lại được form. Mã log: " + deletion.LogID) +
                        "\r\n\r\n" + ex.Message,
                        "Xóa kết quả", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (dangXoaKetQua)
                {
                    dangXoaKetQua = false;
                    if (!IsDisposed && !Disposing)
                    {
                        UseWaitCursor = false;
                        Enabled = wasEnabled;
                        try { RefreshHuyKySo(); }
                        catch (Exception ex)
                        {
                            btnXoatKQ.Enabled = false;
                            Infrastructure.Logger.Error("Không tải lại được trạng thái nút xóa PAP.", ex);
                        }
                    }
                }
            }
        }

        private void btnSuaKQ_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            try
            {
                flagLuu = 0;
                //pnlKQ.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
                // Enable Update only in edit mode
                btnCapnhat.Enabled = true;
                txtKetLuan1.ReadOnly = false;
                memoGhiChuNoiBo.Properties.ReadOnly = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            try
            {
                if (CheckSave())
                {
                    kqPAP.SoBN              = GetSoBenhNhan();
                    kqPAP.KetLuan           = txtKetLuan1.GetPlainText();
                    kqPAP.KetLuanRtf        = txtKetLuan1.GetRtf();
                    kqPAP.IDBacSiTH = comBacSi.EditValue.ToString();
                    kqPAP.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
                    kqPAP.IDKTV             = comKTV.EditValue.ToString();
                    kqPAP.LoaiBenhPham      = int.Parse(radLoaiBenhPham.EditValue.ToString());
                    kqPAP.ChatLuongPhet     = GetChatLuongPhetValue();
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
                        kqPAP.GhiChuNoiBo = memoGhiChuNoiBo.Text;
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
                            txtKetLuan1.ReadOnly = true;
                            memoGhiChuNoiBo.Properties.ReadOnly = true;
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
            if (!MayChangeResult()) return;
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
            if (!MayChangeResult()) return;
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
            RunResultLoad(() => TraceResultLoad("specimen.total", () =>
            {
                string SoTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(SoTieuBan))
                    return;
                if (MdiTabService.ActivateExistingResult(this, SoTieuBan))
                {
                    // The target is already open: keep this tab's current patient and unsaved editor text.
                    txtSoTieuBan.Text = MdiTabService.GetCurrentSpecimen(this);
                    return;
                }
                txtSoTieuBan.Text = SoTieuBan;
                InvalidateResultImageLoads();
                Xn = new TTXacNhanDTO();
                Xn.SoTieuBan = SoTieuBan;
                DataTable dt = TraceResultLoad("receiving.query", () => GetThongTinSearchBUS.SearchDaXacNhanBySoTB(SoTieuBan, conpk));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {                 
                        txtSoHS.Text = dt.Rows[0]["SoHS"].ToString();
                        Xn.SoHS = txtSoHS.Text;
                        Xn.SoBN = dt.Rows[0]["SoBN"].ToString();
                        Xn.SoNV = dt.Columns.Contains("sonhapvien")
                            ? Convert.ToString(dt.Rows[0]["sonhapvien"])
                            : string.Empty;
                        Xn.IDChiDinh = GetNullableInt64(dt.Rows[0], "IDChiDinh");
                        Xn.IDChiTietChiDinh = GetNullableInt64(dt.Rows[0], "IDChiTietChiDinh");
                        SetThongTinChiDinh(Xn);
    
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
                        Xn.ViTriLayMau = dt.Columns.Contains("ViTriLayMau")
                            ? Convert.ToString(dt.Rows[0]["ViTriLayMau"])
                            : string.Empty;
    
                        txtPara.Text = dt.Rows[0]["para"].ToString();
                        Xn.Para = dt.Rows[0]["para"].ToString();
                        
                        Xn.ChatBP = dt.Rows[0]["chatbp"].ToString();
    
                        comDVChiDinh.EditValue = dt.Rows[0]["DViChiDinh"].ToString();
                        comPTVien.EditValue = dt.Rows[0]["ptvid"].ToString();
                        Xn.TenBSChiDinh = comPTVien.Text;
                        
                        lblDVCode.Text = Xn.DVuCode;
                        lblLoaiBN.Text = dt.Rows[0]["LoaiBN"].ToString();
                        lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime( dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
                        TryCreateDirForLoading();
                        flagKQ = 1;
                        flagLuu = 1;
                        //tao folder tam tren local de luu hinh
                        string[] words = GetSoBenhNhan().Split(new string[] { "*" }, StringSplitOptions.None);
                        string stb = "";
                        if (words.Length > 1)
                            stb = words[0] + "_" + words[1];
                        else
                            stb = GetSoBenhNhan();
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
                
                TraceResultLoad("images.result", LoadHinh);
    
                TraceResultLoad("result.bind.total", loadKQ);
                MdiTabService.SetResultSpecimen(this, SoTieuBan);
            }));
        }

        private void LoadHinh(PictureEdit edit, string pathStr)
        {
            Bitmap loadedBitmap = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(pathStr);
            if (loadedBitmap == null)
                return;

            if (edit.Name == "pic1")
            {
                bmHinh1 = loadedBitmap;
                PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bmHinh1);
            }

            if (edit.Name == "pic2")
            {
                bmHinh2 = loadedBitmap;
                PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bmHinh2);
            }
        }

        private void LoadHinh_FromURL(PictureEdit edit, string pathStr)
        {
            Bitmap loadedBitmap = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(pathStr);
            if (loadedBitmap == null)
                return;

            if (edit.Name == "pic100")
            {
                bmHinh1 = loadedBitmap;
                PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bmHinh1);
            }

            if (edit.Name == "pic400")
            {
                bmHinh2 = loadedBitmap;
                PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bmHinh2);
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
            if (!MayChangeResult()) return;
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
            if (!MayChangeResult()) return;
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
            using (ImageStorageService.EnterImageWriteScope())
            {
                if (!MayChangeResult()) return;
                string sotieuban = txtSoTieuBan.Text;
                if (string.IsNullOrWhiteSpace(sotieuban))
                    throw new InvalidOperationException("Chưa có số tiêu bản để lưu hình.");

                if (string.IsNullOrWhiteSpace(pathTemp))
                    pathTemp = Path.Combine(Application.StartupPath, "PictureTemp");
                Directory.CreateDirectory(pathTemp);

                string fileName = PreName.TrimStart('\\', '/') + sotieuban + ".jpg";
                string pathStr = Path.Combine(pathTemp, fileName);
            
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
                        CnPKham();
                        ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
                        string savedPath = ImageStorageService.CopyFile(
                            pathStr, setting, GetImageStorageDate(), fileName);
                        sThuMucLuu = Path.GetDirectoryName(savedPath);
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
        }

        private DateTime GetImageStorageDate()
        {
            DateTime imageDate;
            return Xn != null && DateTime.TryParse(Xn.NgayNhan, out imageDate)
                ? imageDate
                : DateTime.Today;
        }

        private void contextMenuHinh_Opening(object sender, CancelEventArgs e)
        {
            _pictureDangChon = contextMenuHinh.SourceControl as PictureEdit;
            e.Cancel = _pictureDangChon == null;
        }

        private void mnuLoadHinh_Click(object sender, EventArgs e)
        {
            LoadResultImageFromFile(_pictureDangChon);
        }

        private void LoadResultImageFromFile(PictureEdit picture)
        {
            if (!MayChangeResult()) return;
            try
            {
                if (!ReferenceEquals(picture, pic1) && !ReferenceEquals(picture, pic2)) return;
                if (string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                    throw new InvalidOperationException("Chưa có số tiêu bản để lưu hình.");

                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Chọn hình";
                    dialog.Filter = "File hình|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff|Tất cả file|*.*";
                    dialog.Multiselect = false;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;

                    // Decode before replacing the current image; a bad file must not save the old image again.
                    Bitmap loadedImage = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(dialog.FileName);
                    if (loadedImage == null)
                        throw new InvalidOperationException("Không thể đọc file hình đã chọn. Vui lòng chọn file hình hợp lệ.");

                    bool isFirstImage = ReferenceEquals(picture, pic1);
                    if (isFirstImage)
                    {
                        bmHinh1 = loadedImage;
                        LoadHinh(pic1, ref bmHinh1);
                    }
                    else
                    {
                        bmHinh2 = loadedImage;
                        LoadHinh(pic2, ref bmHinh2);
                    }
                    LuuImage(isFirstImage ? "\\x100_" : "\\x400_", isFirstImage ? 1 : 2);
                    XtraMessageBox.Show("Đã tải và lưu hình thành công.", "Hình kết quả",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không thể tải hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pic1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (ucl_ToupcamViewerControl1 == null || !ucl_ToupcamViewerControl1.IsConnected)
                {
                    LoadResultImageFromFile(pic1);
                    return;
                }

                if (!MayChangeResult()) return;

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
                    LoadResultImageFromFile(pic2);
                    return;
                }

                if (!MayChangeResult()) return;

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
    
        // Each open/search uses one scoped image setting/session; a later search reads fresh settings.
        private int resultLoadDepth;
        private bool resultLookupsLoaded;
        private ImageStorageSettingDTO resultLoadImageSetting;
        private List<string> resultLoadTimings;

        private void RunResultLoad(Action action)
        {
            bool outerLoad = resultLoadDepth == 0;
            if (outerLoad)
            {
                resultLoadImageSetting = null;
                resultLoadTimings = new List<string>();
            }
            resultLoadDepth++;
            try { action(); }
            finally
            {
                resultLoadDepth--;
                if (outerLoad)
                {
                    // Do not retain share credentials beyond this load operation.
                    resultLoadImageSetting = null;
                    List<string> timings = resultLoadTimings;
                    resultLoadTimings = null;
                    if (timings != null && timings.Count > 0)
                        Logger.Info(string.Join(Environment.NewLine, timings));
                }
            }
        }

        private T TraceResultLoad<T>(string step, Func<T> action)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            bool completed = false;
            try
            {
                T value = action();
                completed = true;
                return value;
            }
            finally
            {
                watch.Stop();
                string timing = "[RESULT-LOAD] form=" + GetType().Name +
                    "; specimen=" + (txtSoTieuBan.Text ?? string.Empty).Trim() +
                    "; step=" + step + "; elapsedMs=" + watch.ElapsedMilliseconds +
                    "; completed=" + completed;
                if (resultLoadDepth > 0 && resultLoadTimings != null)
                    resultLoadTimings.Add(timing);
                else
                    Logger.Info(timing);
            }
        }

        private void TraceResultLoad(string step, Action action)
        {
            TraceResultLoad<object>(step, () => { action(); return null; });
        }

        private ImageStorageSettingDTO GetResultImageSetting()
        {
            if (resultLoadDepth > 0 && resultLoadImageSetting != null)
                return resultLoadImageSetting;
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            if (resultLoadDepth > 0) resultLoadImageSetting = setting;
            return setting;
        }

        private void PrepareResultImageFolder(DateTime imageDate)
        {
            CnPKham();
            ImageStorageSettingDTO setting = GetResultImageSetting();
            strPathHinh = setting.RootPath;
            try
            {
                sThuMucLuu = ImageStorageService.GetStorageFolderPath(setting, imageDate);
            }
            catch (ArgumentException ex)
            {
                sThuMucLuu = string.Empty;
                Logger.Warn("[RESULT-LOAD] form=" + GetType().Name + "; step=images.path; errorType=" + ex.GetType().Name);
            }
        }

        

        private bool resultImageHooksInstalled;
        private bool resultImageFormClosed;
        private int resultImageUpdateDepth;
        private int resultMicroVersion, resultFirstEditVersion, resultSecondEditVersion;
        private bool resultMicroPending;
        private CancellationTokenSource resultMicroCancellation;
        

        private void InitializeBackgroundResultImages()
        {
            if (resultImageHooksInstalled) return;
            resultImageHooksInstalled = true;
            txtSoTieuBan.TextChanged += (sender, args) => InvalidateResultImageLoads();
            pic1.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultFirstEditVersion++; };
            pic2.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultSecondEditVersion++; };
            
            Disposed += (sender, args) =>
            {
                resultImageFormClosed = true;
                InvalidateResultImageLoads();
            };
        }

        private void InvalidateResultImageLoads()
        {
            resultMicroVersion++;
            resultMicroPending = false;
            if (resultMicroCancellation != null)
            {
                resultMicroCancellation.Cancel();
                resultMicroCancellation = null;
            }
            
        }

        private ResultImageReadRequest CaptureResultImageReadRequest(string specimen)
        {
            ImageStorageSettingDTO source = GetResultImageSetting();
            return new ResultImageReadRequest
            {
                Specimen = specimen,
                StartupPath = Application.StartupPath,
                ImageDate = GetImageStorageDate(),
                Setting = new ImageStorageSettingDTO
                {
                    RootPath = source.RootPath,
                    WindowsUserName = source.WindowsUserName,
                    WindowsPassword = source.WindowsPassword,
                    Description = source.Description
                }
            };
        }

        private bool IsCurrentResultImageRequest(string specimen)
        {
            return !resultImageFormClosed && !IsDisposed && !Disposing &&
                string.Equals((txtSoTieuBan.Text ?? string.Empty).Trim(), specimen,
                    StringComparison.OrdinalIgnoreCase);
        }

        private void MarkResultImageManualChange(PictureEdit picture)
        {
            // Deleting an already-empty placeholder may raise no EditValueChanged event.
            if (ReferenceEquals(picture, pic1)) resultFirstEditVersion++;
            if (ReferenceEquals(picture, pic2)) resultSecondEditVersion++;
        }

        private void QueueResultMicroscopicImages(string specimen)
        {
            resultMicroVersion++;
            if (resultMicroCancellation != null) resultMicroCancellation.Cancel();
            resultMicroCancellation = null;
            resultMicroPending = false;
            if (string.IsNullOrWhiteSpace(specimen) || resultImageFormClosed || IsDisposed || Disposing) return;
            ResultImageReadRequest request = CaptureResultImageReadRequest(specimen);
            var cancellation = new CancellationTokenSource();
            resultMicroCancellation = cancellation;
            resultMicroPending = true;
            CompleteResultMicroscopicImagesAsync(request, resultMicroVersion,
                resultFirstEditVersion, resultSecondEditVersion, cancellation);
        }

        private async void CompleteResultMicroscopicImagesAsync(ResultImageReadRequest request,
            int version, int firstEditVersion, int secondEditVersion, CancellationTokenSource cancellation)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                // Await resumes on the WinForms UI context. The worker sees only this immutable snapshot.
                using (ResultImageReadResult images = await ResultImageReadService.ReadAsync(request, cancellation.Token))
                {
                    if (cancellation.IsCancellationRequested || version != resultMicroVersion ||
                        !IsCurrentResultImageRequest(request.Specimen)) return;
                    resultImageUpdateDepth++;
                    try
                    {
                        // A manual/camera edit while loading always wins, independently for each slot.
                        if (firstEditVersion == resultFirstEditVersion)
                        {
                            bmHinh1 = images.First;
                            images.First = null;
                            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(pic1, bmHinh1);
                        }
                        if (secondEditVersion == resultSecondEditVersion)
                        {
                            bmHinh2 = images.Second;
                            images.Second = null;
                            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(pic2, bmHinh2);
                        }
                        
                    }
                    finally { resultImageUpdateDepth--; }
                    LogBackgroundResultImages(request.Specimen, "microscopic", images, watch.ElapsedMilliseconds);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Logger.Warn("[RESULT-IMAGES] form=" + GetType().Name + "; specimen=" + request.Specimen +
                    "; stage=microscopic; errorType=" + ex.GetType().Name);
            }
            finally
            {
                if (version == resultMicroVersion)
                {
                    resultMicroPending = false;
                    if (ReferenceEquals(resultMicroCancellation, cancellation)) resultMicroCancellation = null;
                }
                cancellation.Dispose();
                // Credentials belong only to this operation, not to the form or auth cache.
                request.Setting.WindowsPassword = null;
                request.Setting.WindowsUserName = null;
            }
        }

        private void LogBackgroundResultImages(string specimen, string stage, ResultImageReadResult images, long elapsedMs)
        {
            Logger.Info("[RESULT-IMAGES] form=" + GetType().Name + "; specimen=" + specimen +
                "; stage=" + stage + "; elapsedMs=" + elapsedMs +
                "; authenticationMs=" + images.AuthenticationElapsedMs +
                "; authenticationErrorType=" + (images.AuthenticationErrorType ?? string.Empty) +
                "; authenticationErrorCode=" + images.AuthenticationErrorCode +
                "; readErrorType=" + (images.ReadErrorType ?? string.Empty));
        }

        private void RequireResultImagesReadyForReport()
        {
            if (resultMicroPending )
                throw new InvalidOperationException(
                    "Hình ảnh kết quả đang được tải từ thư mục lưu trữ. Vui lòng chờ tải xong rồi xem/in hoặc ký số.");
        }

        private bool ResultImagesReadyForAction()
        {
            try { RequireResultImagesReadyForReport(); return true; }
            catch (InvalidOperationException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Đang tải hình ảnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

    }
}
