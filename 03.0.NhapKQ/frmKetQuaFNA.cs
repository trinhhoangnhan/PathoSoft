// File: PathoSoft/03.0.NhapKQ/frmKetQuaFNA.cs
// Version: v2026.10.10.10
// Updated: 2026-10-10
// Changes: Cache SignedPdfRootPath on form load, construct the PNG path using the current PTV ID and set the public report picture directly during data binding.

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
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            strPathHinh = setting.RootPath;
        }

        public delegate void MyDelege2(object sender, Object data);
        public event MyDelege2 thoatEven;

        private int[] isImg= new int[4]{0,0,0,0};
        private MemoEdit edit;
        private DataView dvVietTat = null;
        private PictureEdit _pictureDangChon;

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
            if (!MayChangeResult()) return;
            string sotieuban = txtSoTieuBan.Text;
            if (string.IsNullOrWhiteSpace(sotieuban))
                throw new InvalidOperationException("Chưa có số tiêu bản để lưu hình.");

            if (string.IsNullOrWhiteSpace(pathTemp))
                pathTemp = Path.Combine(Application.StartupPath, "PictureTemp");
            Directory.CreateDirectory(pathTemp);

            string fileName = PreName.TrimStart('\\', '/') + sotieuban + ".jpg";
            string pathStr = Path.Combine(pathTemp, fileName);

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
                CnPKham();
                ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
                string savedPath = ImageStorageService.CopyFile(
                    pathStr, setting, GetImageStorageDate(), fileName);
                sThuMucLuu = Path.GetDirectoryName(savedPath);
                try
                {
                    File.Delete(pathStr);
                }
                catch { }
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
            if (!MayChangeResult()) return;
            try
            {
                if (_pictureDangChon == null) return;
                if (string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                    throw new InvalidOperationException("Chưa có số tiêu bản để lưu hình.");

                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Chọn hình";
                    dialog.Filter = "File hình|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff|Tất cả file|*.*";
                    dialog.Multiselect = false;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;

                    LoadHinh(_pictureDangChon, dialog.FileName);
                    bool isFirstImage = ReferenceEquals(_pictureDangChon, pic1);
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

        private void loadComboBox()
        {          

            DataTable dtBSCD = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
    
            //list phau thuat vien
            comPTV.Properties.DataSource = dtBSCD;
            DataTable dtbs = GetThongTinSearchBUS.GetGPBPersonnelByRole(true, conpk);
            comBacSi.Properties.DataSource = dtbs;
            combsDuyetKQ.Properties.DataSource = dtbs.Copy();
            comKTV.Properties.DataSource = GetThongTinSearchBUS.GetGPBPersonnelByRole(false, conpk);
            DataTable dtDVi = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDonVi.Properties.DataSource = dtDVi;
                       
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = 100;
            // Màn hình trống vẫn chọn bác sĩ của user; kết quả đã lưu
            // được loadKQ/RefreshHuyKySo gán từ dữ liệu thực tế.
            if (string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                SetDefaultBacSiDangNhap();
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
            txtNghe.Text = Xn.DienThoai;
            txtSoHS.Text = Xn.SoHS;
            SetThongTinChiDinh(Xn);
            txtDichVu.Text = Xn.TenDVu;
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
            resultAccessGuard.Restore();
            //load lai kq
            DataTable dt = KQBUS.GetKetQua(GetSoBenhNhan(), txtSoHS.Text, txtSoTieuBan.Text,3, conpk);          
            if (dt.Rows.Count > 0)
            {
                comBacSi.EditValue  = dt.Rows[0]["IDBacSiTH"].ToString();              
                comKTV.EditValue    = dt.Rows[0]["IDKTV"].ToString();
                txtSoTieuBan.Text   = dt.Rows[0]["SoTieuBan"].ToString();
                txtSlgMauNhan.Text = dt.Columns.Contains("SlgMau") &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["SlgMau"]))
                    ? Convert.ToString(dt.Rows[0]["SlgMau"])
                    : Math.Max(1, Xn == null ? 1 : Xn.SlgMau).ToString();
                txtSlgBlock.Text = dt.Columns.Contains("SlgMauCat") &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["SlgMauCat"]))
                    ? Convert.ToString(dt.Rows[0]["SlgMauCat"])
                    : "1";
                txtSlgLam.Text = dt.Columns.Contains("SoLam") &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["SoLam"]))
                    ? Convert.ToString(dt.Rows[0]["SoLam"])
                    : "1";
              
                //neu da co ket qua
                if (dt.Rows[0]["KQDaiThe_Uni"].ToString() != "" 
                    || dt.Rows[0]["KQViThe_Uni"].ToString() != " ")
                {
                    
                    SetResultEditorsReadOnly(true);
                    btnLuuKetQua.Enabled    = false;
                    btnSuaKQ.Enabled        = true;
                    btnSuaKQ.Visible        = true;
                    btnCapnhat.Visible      = false;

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
                txtSlgMauNhan.Text = Math.Max(1, Xn == null ? 1 : Xn.SlgMau).ToString();
                txtSlgBlock.Text = "1";
                txtSlgLam.Text = "1";
                comBacSi.EditValue = null;
                SetDefaultBacSiDangNhap();
                comKTV.EditValue = 0;
                //set so tieu ban Cyy-XXXXX
                if (ByTB != 1)
                    txtSoTieuBan.Text = Xn.SoTieuBan;
            }                       
            RefreshHuyKySo();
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
                Hinh1 = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(pathHinhDaLuu_x100);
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
                Hinh2 = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(pathHinhDaLuu_x400);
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
            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(edit, bm);
        }

        private void LoadHinh()
        {
            //load lai hinh kq
            LoadLaiHinhKQ(txtSoTieuBan.Text, pic1, pic2, ref bmHinh1, ref bmHinh2);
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
            try
            {
                //urlLogin = "https://dakhoabuudien.vncare.vn/vnpthis/RestService";
                //urlService = "https://dakhoabuudien.vncare.vn/vnpthis/AjaxService";
                CnPKham();
                LoadDoctorSignatureStorage();
                getPathStrHinh();
                TryCreateDirForLoading();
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
            CnPKham();
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            strPathHinh = setting.RootPath;
            sThuMucLuu = ImageStorageService.EnsureStorageFolder(
                setting, GetImageStorageDate());
        }

        private void TryCreateDirForLoading()
        {
            CnPKham();
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            strPathHinh = setting.RootPath;

            string folder;
            sThuMucLuu = ImageStorageService.TryEnsureStorageFolder(
                setting, GetImageStorageDate(), out folder)
                ? folder
                : string.Empty;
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
            if (!MayChangeResult()) return;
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
                kq.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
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
                kq.SoLam = Math.Max(0, Uit.it_Parse.ToInteger(txtSlgLam.Text));
                kq.SoMauCat = Math.Max(0, Uit.it_Parse.ToInteger(txtSlgBlock.Text));
                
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
                    SetResultEditorsReadOnly(true);
                    flagLuu = 1;
                    flagKQ = 1;
                    RefreshHuyKySo();
               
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
                if (Infrastructure.SignedPdfOutput.ShowIfSigned(
                    txtSoTieuBan.Text, "FNA", this, true)) return;
                if (flagKQ == 0)
                {
                    XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                }
                else if (flagLuu == 1)
                {
                    using (rptKQFNA rptKQ = new rptKQFNA())
                    {
                        if (SerDataToReport(rptKQ) != 0)
                        {
                            XtraMessageBox.Show("Bạn chưa nhập kết luận!", "Thông báo");
                            return;
                        }
                        rptKQ.Print();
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
            var state = ResultDoctorAccessGuard.Read(specimen, "FNA", conpk);
            if (!state.HasResult) return true;
            bool owner = ResultDoctorAccessGuard.IsCurrentDoctor(state, conpk);
            if (!state.IsSigned && owner)
            {
                // Keep the doctor in the database authoritative even if a combo was edited.
                comBacSi.EditValue = state.DoctorId;
                Infrastructure.ResultOverrideService.SetAuditActor(conpk);
                return true;
            }
            var profile = Infrastructure.ResultOverrideService.GetProfile(conpk);
            string message = Infrastructure.ResultOverrideService.MayTakeover(state, profile)
                ? "Kết quả cần được tiếp quản trước khi sửa. Hãy dùng nút Ghi đè kết quả và ghi lý do."
                : ResultDoctorAccessGuard.DeniedMessage(state, owner);
            XtraMessageBox.Show(message, "Quyền thao tác kết quả",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void SetResultEditorsReadOnly(bool readOnly)
        {
            pnlKQ.Enabled = true;
            pnlKQ_ENG.Enabled = true;
            txtDaiThe_VIE.Properties.ReadOnly = readOnly;
            txtViThe_VIE.Properties.ReadOnly = readOnly;
            txtKetLuan_VIE.Properties.ReadOnly = readOnly;
            txtDaiThe_ENG.Properties.ReadOnly = readOnly;
            txtViThe_ENG.Properties.ReadOnly = readOnly;
            txtKetLuan_ENG.Properties.ReadOnly = readOnly;
        }

        private void RefreshHuyKySo()
        {
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(specimen))
            {
                resultAccessGuard.Restore();
                SetResultEditorsReadOnly(false);
                btnKyVaPhatHanh.Visible = true;
                btnHuyKySo.Visible = false;
                btnHuyKySo.Enabled = false;
                btnGhiDe.Enabled = false;
                return;
            }
            var state = ResultDoctorAccessGuard.Read(specimen, "FNA", conpk);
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
            SetResultEditorsReadOnly(restricted || cDate.Date < DateTime.Today ||
                (state.HasResult && !btnCapnhat.Visible));
            resultAccessGuard.SetLocked(this, restricted,
                btnPrintRevew, btnInKQ, btnThoat, btngo, btnPrevious, btnNext,
                state.IsSigned && owner ? btnHuyKySo : null,
                mayTakeover ? btnGhiDe : null);
            btnGhiDe.Enabled = mayTakeover;
            btnKyVaPhatHanh.Visible = !state.IsSigned;
            btnHuyKySo.Visible = state.IsSigned;
            btnKyVaPhatHanh.Enabled = state.HasResult && !state.IsSigned && owner &&
                flagKQ == 1 && flagLuu == 1 &&
                NhanVienGPBBUS.CanUseDigitalSignature(UserDTO.LoginName, conpk);
            btnHuyKySo.Enabled = state.IsSigned && owner &&
                Infrastructure.DigitalSignatureCancellation.CanCancel(specimen, "FNA");
            btnPrintRevew.Enabled = state.HasResult;
            btnInKQ.Enabled = state.HasResult;
            comBacSi.Enabled = !state.HasResult;
            combsDuyetKQ.Enabled = !state.IsSigned && (!state.HasResult || owner);

            string notice = state.HasResult && !owner
                ? specimen + ":" + state.DoctorId + ":" + state.IsSigned : null;
            if (notice != null && !string.Equals(lastDoctorNotice, notice,
                StringComparison.OrdinalIgnoreCase))
            {
                lastDoctorNotice = notice;
                XtraMessageBox.Show(mayTakeover
                    ? "Bác sĩ thực hiện khác với tài khoản đang đăng nhập. Hãy dùng nút Ghi đè kết quả để tiếp quản và ghi nhật ký trước khi sửa."
                    : ResultDoctorAccessGuard.DeniedMessage(state, owner),
                    "Quyền thao tác kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (notice == null) lastDoctorNotice = null;
        }

        private async void btnGhiDe_Click(object sender, EventArgs e)
        {
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            var state = ResultDoctorAccessGuard.Read(specimen, "FNA", conpk);
            var profile = Infrastructure.ResultOverrideService.GetProfile(conpk);
            if (!Infrastructure.ResultOverrideService.MayTakeover(state, profile))
            {
                XtraMessageBox.Show("Quyền ghi đè hoặc trạng thái kết quả đã thay đổi. Vui lòng tải lại.",
                    "Ghi đè kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshHuyKySo();
                return;
            }
            string warning = state.IsSigned
                ? "Kết quả đã ký số. Hệ thống sẽ thử hủy HSM, xóa PDF và rút phát hành HIS/GPB trước khi tiếp quản; vẫn thực hiện khi HSM báo lỗi. Tiếp tục?"
                : "Tiếp quản kết quả của bác sĩ khác? Bản gốc sẽ được lưu để tra soát và hoàn tác.";
            if (XtraMessageBox.Show(warning, "Xác nhận ghi đè",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            string reason = Convert.ToString(XtraInputBox.Show(
                "Nhập lý do ghi đè kết quả:", "Lý do ghi đè", ""));
            if (string.IsNullOrWhiteSpace(reason)) return;
            btnGhiDe.Enabled = false;
            string cancellationWarning = null;
            try
            {
                long auditId = await Infrastructure.ResultOverrideService.TakeoverAsync(
                    specimen, "FNA", reason, state.DoctorId,
                    warningText => cancellationWarning = warningText);
                loadKQ();
                RefreshHuyKySo();
                XtraMessageBox.Show("Đã tiếp quản kết quả cho bác sĩ đang đăng nhập. Mã nhật ký: " + auditId +
                    "\r\nCác chỉnh sửa tiếp theo được ghi vào nhật ký đối soát." +
                    (string.IsNullOrEmpty(cancellationWarning) ? string.Empty : "\r\n" + cancellationWarning),
                    "Ghi đè kết quả", MessageBoxButtons.OK,
                    string.IsNullOrEmpty(cancellationWarning) ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Ghi đè kết quả FNA chưa hoàn tất.", ex);
                try { RefreshHuyKySo(); }
                catch (Exception refreshError)
                {
                    Infrastructure.Logger.Error("Không tải lại được trạng thái FNA sau lỗi ghi đè.", refreshError);
                }
                XtraMessageBox.Show(ex.Message,
                    "Ghi đè chưa hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnHuyKySo_Click(object sender, EventArgs e)
        {
            var signedState = ResultDoctorAccessGuard.Read(
                txtSoTieuBan.Text, "FNA", conpk);
            if (!signedState.HasResult || !signedState.IsSigned ||
                !ResultDoctorAccessGuard.IsCurrentDoctor(signedState, conpk))
            {
                XtraMessageBox.Show("Chỉ bác sĩ thực hiện của kết quả đã ký số mới được hủy ký.",
                    "Quyền hủy ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (XtraMessageBox.Show("Xóa PDF ký số và rút phát hành kết quả này? Hệ thống vẫn tiếp tục nếu HSM báo lỗi.",
                "Xác nhận hủy ký", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;
            btnHuyKySo.Enabled = false;
            try
            {
                var cancellation = await Infrastructure.DigitalSignatureCancellation.CancelAsync(
                    txtSoTieuBan.Text, "FNA");
                loadKQ();
                XtraMessageBox.Show(cancellation.Message,
                    "Ký số", MessageBoxButtons.OK,
                    cancellation.HsmCancelled ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                RefreshHuyKySo();
                XtraMessageBox.Show(ex.Message +
                    "\r\nNếu bước hủy đã được ghi nhận, hãy nhấn lại nút để hoàn tất các bước còn thiếu.",
                    "Hủy ký số chưa hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnKyVaPhatHanh_Click(object sender, EventArgs e)
        {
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
                        GetIDChiDinhKySo(), txtSoTieuBan.Text, "FNA", pdfPath,
                        Convert.ToString(comBacSi.EditValue),
                        "chuky");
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
        }

        public void SetHeaderReport(rptKQFNA rptKQ)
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
            string logoPath = Application.StartupPath + Convert.ToString(row["URL_Logo"]);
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
                logoPath,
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

        private string ResolvePPNhuom(DataRow resultRow)
        {
            if (resultRow == null || !resultRow.Table.Columns.Contains("IDPPNhuom"))
                return string.Empty;

            string id = Convert.ToString(resultRow["IDPPNhuom"]).Trim();
            DataTable methods = GetThongTinSearchBUS.GetDSPPNhuom(conpk);
            if (methods == null) return id;
            foreach (DataRow method in methods.Rows)
            {
                if (string.Equals(Convert.ToString(method["IDPPNhuom"]).Trim(), id,
                    StringComparison.OrdinalIgnoreCase))
                    return Convert.ToString(method["TenPPNhuom"]);
            }
            return id;
        }

        private int SerDataToReport(rptKQFNA rptKQ)
        {
            DateTime cdate = DateTime.Today;
            DataTable dt = KQBUS.GetKetQua(GetSoBenhNhan(), txtSoHS.Text, txtSoTieuBan.Text, 3, conpk);
            SetHeaderReport(rptKQ);

            if (dt.Rows.Count > 0)
            {
                DataRow result = dt.Rows[0];
                rptKQ.txtSoTieuBan.Text = Convert.ToString(result["SoTieuBan"]).ToUpper();
                rptKQ.txtDiaChi.Text = Convert.ToString(result["DiaChi"]);
                rptKQ.txtchatbenhpham.Text = Convert.ToString(result["KQDaiThe_Uni"]);
                rptKQ.txtvithe.Text = Convert.ToString(result["KQViThe_Uni"]);
                rptKQ.txtketluan.Text = Convert.ToString(result["KetLuan_Uni"]);
                rptKQ.txtPPNhuom.Text = ResolvePPNhuom(result);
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
            // MaBenhNhan từ HIS được lưu tại SoHS.
            rptKQ.SetSoBienNhan(!string.IsNullOrWhiteSpace(Xn.SoHS)
                ? Xn.SoHS.Trim() : (Xn.SoBN ?? string.Empty).Trim());
            rptKQ.txthoten.Text = (Xn.HoTen ?? string.Empty).ToUpper();
            rptKQ.SetGioiTinh(gioi);
            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString();
            rptKQ.txtTraiBenh.Text = comDonVi.Text;
            //rptKQ.txtchatBP.Text = Xn.ChatBP;
            rptKQ.txtViTriLayMau.Text = Xn.ViTriLayMau;
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text = FormatSampleDate(Xn.NgayLayMau);
            rptKQ.txtptv.Text = comPTV.Text;
            rptKQ.txtngaynhanmau.Text = FormatSampleDate(Xn.NgayNhan);
           
            rptKQ.piclan1.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic1.Image);
            rptKQ.piclan2.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic2.Image);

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
            rptKQ.txtbsthuchien.Text = comBacSi.Text;
            rptKQ.txtBSDuyetKQ.Text = combsDuyetKQ.Text;
            if (dtBS != null && dtBS.Rows.Count > 0)
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh"]) + " " +
                                                           Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_VN"]);
            }
            Bitmap signatureImage = LoadDoctorSignatureImage(comPTV.EditValue);
            rptKQ.picBSCD_HinhChuKy.Image = signatureImage;
            rptKQ.picBSCD_HinhChuKy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            rptKQ.picBSCD_HinhChuKy.Visible = signatureImage != null;
            if (signatureImage != null)
                rptKQ.Disposed += (sender, args) => signatureImage.Dispose();
            return 0;
        }

        private int SerDataToReport(rptKQFNA_PKYD1 rptKQ)
        {
            DateTime cdate = DateTime.Today, cdate2 = DateTime.Today;
            DataTable dt = KQBUS.GetKetQua(GetSoBenhNhan(), txtSoHS.Text, txtSoTieuBan.Text, 3, conpk);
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
            rptKQ.txthoten.Text = Xn.HoTen.ToUpper();
            rptKQ.txtGioiTinh.Text = gioi;
            rptKQ.txttuoi.Text = dt.Rows[0]["NamSinh"].ToString();
                                       // + "(" + dt.Rows[0]["Tuoi"].ToString() + " Tuổi)";
            //rptKQ.txtnghe.Text = Xn.Nghe;
            rptKQ.txtchuandoan.Text = Xn.ChuanDoan;
            rptKQ.txtngaylaymau.Text = FormatSampleDate(Xn.NgayLayMau);
            //rptKQ.txtptv.Text           = comPTV.Text;
            //rptKQ.txtbscd.Text          = combscd.Text;
            rptKQ.txtptv.Text = comPTV.Text;
            rptKQ.txtngaynhanmau.Text = FormatSampleDate(Xn.NgayNhan);

            rptKQ.piclan1.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic1.Image);
            rptKQ.piclan2.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic2.Image);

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
            if (dtBS != null && dtBS.Rows.Count > 0)
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh"]) + " " +
                                                           Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_VN"]);
            }
            Bitmap signatureImage = LoadDoctorSignatureImage(comPTV.EditValue);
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
                    txtSoTieuBan.Text, "FNA", this, false)) return;
                if (flagKQ != 0 && flagLuu != 0)
                {
                    if (Uit.it_Parse.ToInteger(comDSDoiTac.EditValue) == 108)
                    {
                        using (rptKQFNA_PKYD1 rptKQyd1 = new rptKQFNA_PKYD1())
                        {
                            int rs = SerDataToReport(rptKQyd1);
                            if (rs != 0)
                            {
                                MessageBox.Show("Bạn chưa nhập kết luận!", "Thông Báo");
                                return;
                            }
                            rptKQyd1.ShowPreviewDialog();
                        }
                    }
                    else
                    {
                        using (rptKQFNA rptKQ = new rptKQFNA())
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
            if (!MayChangeResult()) return;
            try
            {
                flagLuu = 0;
             
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
                SetResultEditorsReadOnly(false);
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
            if (!MayChangeResult()) return;
            //try
            //{
            //    //xoa database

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
            if (!MayChangeResult()) return;
            try
            {
                kq.SoBN = Xn.SoBN;
                kq.IDBacSiTH = Uit.it_Parse.ToString(comBacSi.EditValue);
                kq.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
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
                kq.SoLam = Math.Max(0, Uit.it_Parse.ToInteger(txtSlgLam.Text));
                             
                kq.IDNguoiCat = "0";
                kq.NgayCat = DateTime.Now;
                kq.NgayLenLam = DateTime.Now;
                kq.IDPPNhuom = "1";
               
                kq.IDKTV = Uit.it_Parse.ToString(comKTV.EditValue); ;
                kq.SoLamHM = 0;
                kq.SoMauCat = Math.Max(0, Uit.it_Parse.ToInteger(txtSlgBlock.Text));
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
                    SetResultEditorsReadOnly(true);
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
                SetResultEditorsReadOnly(true);
            }
            else 
            {
                ptnButtonLXS.Enabled = true;                
                btnChupHinh.Enabled = true;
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
            if (!MayChangeResult()) return;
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
            if (!MayChangeResult()) return;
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

                    Xn.SoBN         = dt.Rows[0]["SoBN"].ToString();

                    Xn.SoNV = dt.Columns.Contains("sonhapvien")
                        ? Convert.ToString(dt.Rows[0]["sonhapvien"])
                        : string.Empty;
                    Xn.IDChiDinh = GetNullableInt64(dt.Rows[0], "IDChiDinh");
                    Xn.IDChiTietChiDinh = GetNullableInt64(dt.Rows[0], "IDChiTietChiDinh");
                    SetThongTinChiDinh(Xn);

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
                    Xn.NgayNhan = Uit.it_Parse.ToDateTime(dt.Rows[0]["ngaynhan"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
                    Xn.ChatBP = dt.Columns.Contains("ChatBP") ? Convert.ToString(dt.Rows[0]["ChatBP"]) : string.Empty;
                    Xn.ViTriLayMau = dt.Columns.Contains("ViTriLayMau") ? Convert.ToString(dt.Rows[0]["ViTriLayMau"]) : string.Empty;
                    Xn.SlgMau = dt.Columns.Contains("SlgMau") &&
                        !string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["SlgMau"]))
                        ? Uit.it_Parse.ToInteger(dt.Rows[0]["SlgMau"])
                        : 1;
                    txtSlgMauNhan.Text = Math.Max(1, Xn.SlgMau).ToString();

                    comDonVi.EditValue = dt.Rows[0]["madonvi"].ToString();

                    Xn.DVuCode = dt.Rows[0]["dvucode"].ToString();
                    lblDVCode.Text = Xn.DVuCode;
                    lblLoaiBN.Text = dt.Rows[0]["LoaiBN"].ToString();

                    lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime(dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
                    TryCreateDirForLoading();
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
            if (!MayChangeResult()) return;
            DialogResult result = MessageBox.Show(" Bạn có muốn xóa kết quả không ?"
                , "Thông báo", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            bool daXoaLocal = false;
            try
            {
                string soTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim();
                long idChiTietChiDinh;
                string maBacSi;
                bool coChiDinhHIS = HISIntegrationBUS.KiemTraThongTinXoaKetQuaHIS(
                    soTieuBan, 3, conpk, out idChiTietChiDinh, out maBacSi);

                if (!KQBUS.DeleteKQ(soTieuBan, conpk))
                    throw new InvalidOperationException("Không xóa được kết quả FNA trong database.");
                daXoaLocal = true;

                if (!KQBUS.UpdateXacNhan(GetSoBenhNhan(), soTieuBan, 3, hensu.CHUAKQ, conpk))
                    throw new InvalidOperationException("Không cập nhật được trạng thái nhận mẫu trong GPB.");

                if (coChiDinhHIS)
                {
                    using (SqlConnection conHis = HISDatabase.OpenConnection())
                        HISIntegrationBUS.XoaKetQua(
                            idChiTietChiDinh, maBacSi, conHis);
                }

                MessageBox.Show("đã xóa xong!");
                btngo_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show((daXoaLocal
                    ? "Kết quả FNA đã xóa trong GPB; trạng thái HIS có thể chưa được cập nhật. Cần đối soát chỉ định trước khi thao tác tiếp.\r\n\r\n"
                    : "Không thể xóa kết quả.\r\n\r\n") + ex.Message,
                    "Lỗi xóa kết quả", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
