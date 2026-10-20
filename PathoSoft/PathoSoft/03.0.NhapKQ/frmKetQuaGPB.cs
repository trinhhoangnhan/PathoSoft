// File: PathoSoft/03.0.NhapKQ/frmKetQuaGPB.cs
// Version: v2026.10.19.8
// Updated: 2026-10-19
// Changes: Authenticate/read result images in bounded background workers; guard stale/manual/disposed requests and incomplete report images.

using AForge.Video;
using AForge.Video.DirectShow;
using BUS;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Designer;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Camera;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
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
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using PathoSoft.Infrastructure;

namespace PathoSoft
{
    public partial class frmKetQuaGPB : DevExpress.XtraEditors.XtraForm
    {
        public frmKetQuaGPB()
        {
            InitializeComponent();
           
            ByTB = 1;
        }
        TTXacNhanDTO _xn;
        public TTXacNhanDTO Xn
        {
            get { return _xn; }
            set { _xn = value; }
        }

        private TTKetQuaDTO kq = new TTKetQuaDTO();

        string _sThuMucLuu;
        public string sThuMucLuu
        {
            get { return _sThuMucLuu; }
            set { _sThuMucLuu = value; }
        }

        public frmKetQuaGPB(TTXacNhanDTO xnf)
        {
            InitializeComponent();
            Xn = xnf;
            
        }

        public frmKetQuaGPB(string sotieuban)
        {
            InitializeComponent();
            txtSoTieuBan.Text = sotieuban;
            ByTB = 1;
        }

        //1: nhập kết quả theo số tiêu bản
        //0: nhâp kết quả theo cách truyền thống
        private int ByTB = 0;

        private Bitmap bmHinh1 = null;
        private Bitmap bmHinh2 = null;
        private int ketqua = 0;
        private int flagLuu = 1;
        private int flagKQ = 0;
        private int lan = 0;
        public int isCL = 0;
        private DateTime cDate = DateTime.Today;//ngay xac nha cua ket qua
  
        private int[] dataTran = new int[4];//dataTran[0]: lan ; dataTran[1]: 1=reload 0=No reload
        private static string strPathHinh = "";
        public static string _strConnectPM;
        SqlConnection conpm;
        private MemoEdit edit;
        private DataView dvVietTat = null;
        private PictureEdit _pictureDangChon;

        // ==================== Camera Callbacks ====================
       
        // ==================== Camera & Runtime State ====================

        // ==================== Settings Model ====================

        // ==================== Camera UI ====================
             
        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
        public void getConnectStringPMo()
        {
            string _sConnection = Uit.it_Conn.getConnectString("ConnectPhMo");
            _strConnectPM = _sConnection;
        }

        public void CnPMo()
        {
            if (conpm == null || conpm.State == ConnectionState.Closed)
            {
                getConnectStringPMo();
                conpm = new System.Data.SqlClient.SqlConnection();
                conpm = Uit.it_Conn.getConnect(_strConnectPM);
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
        public delegate void MyDelege2(object sender, Object data);
        public event MyDelege2 thoatEven;

        private int[] isImg= new int[4]{0,0,0,0};

        public void getPathStrHinh()
        {
            ImageStorageSettingDTO setting = GetResultImageSetting();
            strPathHinh = setting.RootPath;

            DataTable dtsetting = new DataTable();
            dtsetting = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);
        
            if (dtsetting != null)
                if (dtsetting.Rows.Count > 0)
                {                    
                    this.Text = string.Concat("Phần mềm GPB ", dtsetting.Rows[0]["GiaTri"].ToString());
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

        int IDBS = 0;
        private void loadComboBox()
        {
            if (resultLookupsLoaded) return;
            DataTable dtbs = GetThongTinSearchBUS.GetGPBPersonnelByRole(true, conpk);
            comBacSi.Properties.DataSource = dtbs;
            combsDuyetKQ.Properties.DataSource = dtbs.Copy();
            comKTV.Properties.DataSource = GetThongTinSearchBUS.GetGPBPersonnelByRole(false, conpk);
            comKTV.EditValue = 1;

            //DataTable dtBSCD = GetThongTinSearchBUS.SearchDSBacSiCD(conpk);
            //combscd.Properties.DataSource   = dtBSCD;
            comPTV.Properties.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);

            DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDVChiDinh.Properties.DataSource = dtDV;
            comDVGuiMau.Properties.DataSource = dtDV;

            DataTable dtPPNhuom = new DataTable ();
            dtPPNhuom = GetThongTinSearchBUS.GetDSPPNhuom(conpk);
            comPPNhuom.Properties.DataSource        = dtPPNhuom;
            comPPNhuom.Properties.DisplayMember     = "TenPPNhuom";
            comPPNhuom.Properties.ValueMember       = "IDPPNhuom";
            comPPNhuom.Properties.SeparatorChar     = ';';
            //setdefaut value pp Nhuom is H&E
            comPPNhuom.SetEditValue(1);
            // Disable the H&E item.
            if (comPPNhuom.Properties.Items.Count > 0)
                comPPNhuom.Properties.Items[0].Enabled = false;
            DataTable dtNgCat = dtbs.Copy();
            comNguoiCatLoc.Properties.DataSource    = dtNgCat;
            datNgayCatLoc.DateTime                  = DateTime.Now.Date;
            datNgayLenLam.DateTime                  = DateTime.Now.Date;
            //end add            

            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = 100;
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
            combsDuyetKQ.EditValue = comBacSi.EditValue;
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
            txtSDT.Text = Xn.DienThoai;
            txtSoHS.Text = Xn.SoHS;
            SetThongTinChiDinh(Xn);
            txtDichVu.Text = Xn.TenDVu;
            txtDVChiDinh.Text = Xn.TenDViChiDinh;
            txtChuanDoan.Text = Xn.ChuanDoan;
            PPMo.Text = Xn.PPMo.ToString();
            PTVien.Text = Xn.PTVien.ToString();
            string doctorCode = string.IsNullOrWhiteSpace(Xn.IDBacSiCD) || Xn.IDBacSiCD.Trim() == "0"
                ? (Xn.PTVien ?? string.Empty).Trim() : Xn.IDBacSiCD.Trim();
            comPTV.EditValue = doctorCode.Length == 0 ? null : (object)doctorCode;
            txtSoTieuBan.Text = Xn.SoTieuBan;
        }
       
        private void processPhatHanh(bool status)
        {
            btnCapnhat.Enabled = status;          
            btnLuuKetQua.Enabled = status;
            btnCapnhat.Enabled = status;
            btnSuaKQ.Enabled = status;
            if (UserDTO.LoginName == "K13-011")
            {               
                btnLuuKetQua.Enabled = true;
                btnCapnhat.Enabled = true;
                btnSuaKQ.Enabled = true;
            }
        }

        DateTime cDateKQ;
        string IDBacSiTH = "0";
        private void loadKQ()
        {
            resultAccessGuard.Restore();
            memoGhiChuNoiBo.Text = string.Empty;
            memoGhiChuNoiBo.Properties.ReadOnly = true;
            ptnButtonLXS.Enabled = true;            
            //load lai kq
            //lan = 2 la gpb 1 la cat lanh
            DataTable dt = TraceResultLoad("result.query", () => KQBUS.GetKetQua(GetSoBenhNhan(),txtSoHS.Text,txtSoTieuBan.Text, 2, conpk));          
            if (dt.Rows.Count > 0)
            {
                string dait, vt, kl;

                vt = dt.Rows[0]["KQViThe_Uni"].ToString();
                if (vt == "NNull")
                    vt = "";
                dait = dt.Rows[0]["KQDaiThe_Uni"].ToString();
                if (dait == "NNull")
                    dait = "";
                kl = dt.Rows[0]["KetLuan_Uni"].ToString();
                if (kl == "NNull")
                    kl = "";
                cDateKQ = Uit.it_Parse.ToDateTime(dt.Rows[0]["CDate"]);

                IDBacSiTH               = dt.Rows[0]["IDBacSiTH"].ToString();
                comBacSi.EditValue      = IDBacSiTH;

                comKTV.EditValue        = dt.Rows[0]["IDKTV"].ToString();
                txtSoTieuBan.Text       = dt.Rows[0]["SoTieuBan"].ToString();
                cDate                   = DateTime.Parse(dt.Rows[0]["CDate"].ToString());
                comDSDoiTac.EditValue   = Uit.it_Parse.ToInteger(dt.Rows[0]["IDDoiTac"]);
                //pnlKQ.Enabled           = false;
                btnLuuKetQua.Enabled    = false;
                txtViThe_VIE.Text       = vt;
                txtDaiThe_VIE.Text      = dait;
                txtKetLuan_VIE.Text     = kl;

                txtViThe_ENG.Text       = dt.Rows[0]["KQViThe"].ToString();
                txtDaiThe_ENG.Text      = dt.Rows[0]["KQDaiThe"].ToString();
                txtKetLuan_ENG.Text     = dt.Rows[0]["KetLuan"].ToString();
                
                lan                     = 1;
                isImg[0]                = 1;
                Xn.KQ1                  = txtSoTieuBan.Text;
                //add 23.01.2015
                if (dt.Rows[0]["IDNguoiCat"].ToString() != "")
                    comNguoiCatLoc.EditValue = Uit.it_Parse.ToString(dt.Rows[0]["IDNguoiCat"].ToString());
                else
                    comNguoiCatLoc.EditValue = "0";

                txtSlgMauNhan.Text = dt.Columns.Contains("SlgMau") &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["SlgMau"]))
                    ? Convert.ToString(dt.Rows[0]["SlgMau"])
                    : Math.Max(1, Xn == null ? 1 : Xn.SlgMau).ToString();

                if (dt.Rows[0]["SoLam"].ToString() != "")
                    txtSlgLam.Text = dt.Rows[0]["SoLam"].ToString();
                else
                    txtSlgLam.Text = "1";

                if (dt.Rows[0]["SoLamHM"].ToString() != "")
                    txtSoLamHM.Text = dt.Rows[0]["SoLamHM"].ToString();
                else
                    txtSoLamHM.Text = "0";

                datNgayCatLoc.EditValue = SafeDate(SafeColumnValue(dt.Rows[0], "NgayCat"));
                datNgayLenLam.EditValue = SafeDate(SafeColumnValue(dt.Rows[0], "NgayLenLam"));

                if (dt.Rows[0]["IDPPNhuom"].ToString() != "")
                    comPPNhuom.SetEditValue(dt.Rows[0]["IDPPNhuom"].ToString());
                else
                    comPPNhuom.SetEditValue(1);

                if (dt.Columns.Contains("SlgMauCat") &&
                    dt.Rows[0]["SlgMauCat"].ToString() != "")
                {
                    txtSlgBlock.Text = dt.Rows[0]["SlgMauCat"].ToString();
                }
                else
                    txtSlgBlock.Text = "1";
                            
                //control cho truong hop da co ket qua
                btnSuaKQ.Visible = true;
                btnCapnhat.Visible = false;
                btnSuaKQ.Enabled = true;
                flagLuu = 1;
                flagKQ = 1;            
              
                //check quyền của bác sĩ
                int isPhatHanh = Uit.it_Parse.ToInteger(dt.Rows[0]["isPhatHanh"]);
            }
            else//neu chua co ket qua
            {
                lan = 1;
                txtDaiThe_VIE.Text = "";
                txtViThe_VIE.Text = "";
                txtKetLuan_VIE.Text = "";

                txtDaiThe_ENG.Text = "";
                txtViThe_ENG.Text = "";
                txtKetLuan_ENG.Text = "";

                btnLuuKetQua.Enabled = true;
                btnSuaKQ.Enabled = false;
                //control cho truong hop chua co ket qua
                btnSuaKQ.Visible = true;
                btnCapnhat.Visible = false;
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                flagLuu = 0;
                flagKQ = 0;
              

                if (DateTime.Today.DayOfWeek == DayOfWeek.Monday)
                {
                    datNgayCatLoc.DateTime = DateTime.Now.Date.AddDays(-3);
                }
                comPPNhuom.SetEditValue(1);
                
                txtSlgLam.Text = "1";
                txtSlgBlock.Text = "1";
                txtSlgMauNhan.Text = Math.Max(1, Xn == null ? 1 : Xn.SlgMau).ToString();
                SetDefaultBacSiDangNhap();
                //txtSoLamHM.Text = "0";
                //set so tieu ban Byy-XXXXX
                if(ByTB!=1)
                    txtSoTieuBan.Text = Xn.SoTieuBan;
            }           
            // Every entry path (open, search, navigation, reload) reads the saved gross case by specimen.
            LoadMoTaDaiTheForKetQuaGPB(txtSoTieuBan.Text, flagKQ == 0);
            memoGhiChuNoiBo.Text = NhanMauBoSungBUS.Get(txtSoTieuBan.Text).GhiChuNoiBo;
            TraceResultLoad("result.permissions", RefreshHuyKySo);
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
        private void LoadLaiHinhKQ(string SoTieuBan, PictureEdit pic1, PictureEdit pic2
                                    , ref Bitmap Hinh1, ref Bitmap Hinh2)
        {
            string specimen = (SoTieuBan ?? string.Empty).Trim();
            Hinh1 = null;
            Hinh2 = null;
            LoadHinh(pic1, ref Hinh1);
            LoadHinh(pic2, ref Hinh2);
            QueueResultMicroscopicImages(specimen);
        }

        /// <summary>
        /// Load hình đại thể theo cấu trúc mới:
        ///   {Root}\yyyy\yyMM\DT{SoTieuBan}\TenFile
        /// Ưu tiên 2 hình đã được chọn in trong GPB_TECH_MoTaDaiThe_HinhAnh.
        /// Nếu dữ liệu DB cũ/chưa đầy đủ thì fallback sang tên file cũ và các file ảnh
        /// thực tế đang có trong thư mục DT{SoTieuBan}.
        /// </summary>
        private void LoadLaiHinhDT(string soTieuBan)
        {
            ClearGrossImagesOnResultForm();

            string so = (soTieuBan ?? string.Empty).Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(so)) return;

            try
            {
                CnPKham();
                if (string.IsNullOrWhiteSpace(strPathHinh))
                    getPathStrHinh();

                // Xác định đúng thư mục năm/tháng theo Ngày nhận của hồ sơ hiện tại.
                EnsureGrossImageStoragePathForReading();
                if (string.IsNullOrWhiteSpace(sThuMucLuu)) return;

                // Luồng chuẩn: lấy đúng hai hình đã được chọn in từ DB.
                if (TryLoadSelectedGrossImagesFromDatabase(so))
                    return;

                // Fallback cho dữ liệu cũ hoặc trường hợp DB chưa lưu tên hình.
                LoadLegacyGrossImages(so);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load hình ảnh đại thể: " + ex.Message, "Thông báo");
            }
        }

        private bool TryLoadSelectedGrossImagesFromDatabase(string soTieuBan)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return false;

            CnPKham();
            DataTable data = KetQuaDaiTheBUS.GetImagesForKetQuaGPB(soTieuBan, conpk);
            if (data == null || data.Rows.Count == 0) return false;

            LoadSelectedGrossImagesToResultForm(data.Rows[0], soTieuBan);
            // A saved gross case with no selected print image must remain empty.
            // Do not substitute arbitrary files from its folder.
            return true;
        }

        private void LoadLegacyGrossImages(string soTieuBan)
        {
            var request = CaptureResultImageReadRequest((soTieuBan ?? string.Empty).Trim().ToUpperInvariant());
            request.HasGrossRecord = false;
            QueueResultGrossImages(request);
        }

        private void EnsureGrossImageStoragePath()
        {
            DateTime imageDate = DateTime.Today;
            DateTime parsedDate;
            if (Xn != null && DateTime.TryParse(Xn.NgayNhan, out parsedDate))
                imageDate = parsedDate;

            SetGrossImageStoragePath(imageDate);
        }

        private void SetGrossImageStoragePath(DateTime imageDate)
        {
            if (imageDate == default(DateTime))
                imageDate = DateTime.Today;
            CnPKham();
            ImageStorageSettingDTO setting = ImageStorageSettingBUS.Get(conpk);
            strPathHinh = setting.RootPath;
            sThuMucLuu = ImageStorageService.EnsureStorageFolder(setting, imageDate);
        }

        private IEnumerable<string> GetGrossImageFolderCandidates(string soTieuBan)
        {
            HashSet<string> returned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> candidates = new List<string>();

            if (!string.IsNullOrWhiteSpace(sThuMucLuu))
                candidates.Add(Path.Combine(sThuMucLuu, "DT" + soTieuBan));

            // Fallback dữ liệu cũ từng lưu trực tiếp dưới thư mục gốc.
            if (!string.IsNullOrWhiteSpace(strPathHinh))
                candidates.Add(Path.Combine(strPathHinh, "DT" + soTieuBan));

            candidates.Add(Path.Combine(Application.StartupPath, "PictureTemp", "DT" + soTieuBan));

            foreach (string candidate in candidates)
            {
                if (string.IsNullOrWhiteSpace(candidate)) continue;
                if (returned.Add(candidate)) yield return candidate;
            }
        }

        private bool TryLoadGrossImageFromPaths(PictureEdit pictureEdit, IEnumerable<string> paths)
        {
            if (pictureEdit == null || paths == null) return false;

            foreach (string imagePath in paths)
            {
                if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath)) continue;

                try
                {
                    using (Stream stream = File.Open(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Image image = Image.FromStream(stream))
                    {
                        pictureEdit.Image = (Image)image.Clone();
                    }
                    return true;
                }
                catch
                {
                    // File hỏng/đang bị khóa: tiếp tục thử đường dẫn kế tiếp.
                }
            }

            return false;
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
            InitializeBackgroundResultImages();
            try
            {
                RunResultLoad(() => TraceResultLoad("form.open.total", () =>
                {
                    urlLogin = hensu.URLLOGIN;
                    urlService = hensu.URLLOGIN;
                    combsDuyetKQ.EditValueChanged -= combsDuyetKQ_SignaturePermissionsChanged;
                    combsDuyetKQ.EditValueChanged += combsDuyetKQ_SignaturePermissionsChanged;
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

        private void btnLuuKetQua_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            try
            {               
                this.ketqua = 1;
                //kiem tra ket qua truoc khi luu
                //set value ket qua 
                if (comBacSi.EditValue.ToString() == "")
                {
                    MessageBox.Show("Bạn phải chọn bác sĩ thực hiện!", "Thông báo");
                    return;
                }

                if (comDSDoiTac.EditValue.ToString() == "")
                {
                    MessageBox.Show("Bạn phải chọn Đối tác thực hiện!", "Thông báo");
                    return;
                }
                kq.IDBacSiTH = comBacSi.EditValue.ToString();
                kq.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
                if (comKTV.EditValue.ToString() == "")
                {
                    kq.IDKTV = "0";
                    return;
                }
                else{
                    kq.IDKTV = comKTV.EditValue.ToString();
                }
                kq.SoBN     = Xn.SoBN;
                kq.CDate    = DateTime.Today;
                kq.SoTBan   = txtSoTieuBan.Text;
                Boolean rs  = false;
                if(Left(txtSoTieuBan.Text,1) == hensu.TienToHMMD)
                {
                    kq.LoaiKQ = hensu.HMMD;
                    kq.Lan = 1;
                }
                else
                {
                    kq.LoaiKQ = hensu.GPB;
                    kq.Lan = 2;
                }

                kq.KQDaiThe     = txtDaiThe_VIE.Text;
                kq.KQViThe      = txtViThe_VIE.Text ;
                kq.KetLuan      = txtKetLuan_VIE.Text ;

                kq.KQDaiThe_ENG = txtDaiThe_ENG.Text;
                kq.KQViThe_ENG  = txtViThe_ENG.Text ;
                kq.KetLuan_ENG  = txtKetLuan_ENG.Text ;

                kq.UrlHinh1 = path;
                kq.Host     = Uit.it_Computer.ComputerName().ToString();
                kq.UserName = UserDTO.LoginName.ToString();
                
                kq.GhiChu   = "";
               
                kq.SoLam = Convert.ToInt32(txtSlgLam.Text);
                kq.SoMauCat = Convert.ToInt32(txtSlgBlock.Text);
                if (comNguoiCatLoc.EditValue.ToString() == "")
                {
                    kq.IDNguoiCat = "0";
                    return;
                }
                else
                    kq.IDNguoiCat = Uit.it_Parse.ToString(comNguoiCatLoc.EditValue.ToString());
                
                kq.NgayCat      = (DateTime)datNgayCatLoc.EditValue;
                kq.NgayLenLam   = (DateTime)datNgayLenLam.EditValue;
                kq.IDPPNhuom    = GetStringChecked();
                kq.SoLamHM      = 0;
                kq.DoiTac       = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);

                //chèn kết quả xuống DB
                kq.GhiChuNoiBo = memoGhiChuNoiBo.Text;
                rs              = KQBUS.InsertKetQua(kq, conpk);
             
                string SoNhapVien   = Xn.SoNV;
                string SoTieuBan    = txtSoTieuBan.Text;
                int Lan             = kq.Lan;
                                              
                if (rs)
                {                    
                    rs = false;
                    DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(Xn.DVuCode, conpk);
                    int NhomPL = 0;
                    if (dtPL.Rows.Count > 0)
                        NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());
                   
                    if (NhomPL == 1)
                    {                        
                        if (!kq.KQDaiThe.Equals(""))
                            rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 2, hensu.DACOKQ, conpk);
                    }
                    else
                    {
                        if (!kq.KQDaiThe.Equals(""))
                            rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 1, hensu.DACOKQ, conpk);                       
                    }

                    if (rs)
                    {
                        dataTran[0] = lan;
                        if (lan >= 1)
                            dataTran[1] = 1;
                    }     
                    LockMoTaDaiTheAfterSaveKetQuaGPB();
                    btnLuuKetQua.Enabled = false;
                    btnSuaKQ.Enabled = true;
                    SetResultEditorsReadOnly(true);
                    flagLuu = 1;
                    flagKQ = 1;
                    RefreshHuyKySo();
                    ////update status to his
                    //ResInfo rsUpda = updTrangThaiBN(2);
                    txtSoTieuBan.Focus();                    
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
                    txtSoTieuBan.Text, "GPB", this, true)) return;
                if (flagKQ == 0)
                {
                    XtraMessageBox.Show("Chưa có kết quả!", "Thông báo");
                }
                else if (flagLuu == 1)
                {
                    using (rptPhieuKQ rptKQ = new rptPhieuKQ())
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
            var state = ResultDoctorAccessGuard.Read(specimen, "GPB", conpk);
            if (!state.HasResult) return true;
            bool owner = ResultDoctorAccessGuard.IsCurrentDoctor(state, conpk, includeReviewer: true);
            if (!state.IsSigned && owner)
            {
                // Check access against the saved doctor; preserve the user's selection for saving.
                Infrastructure.ResultOverrideService.SetAuditActor(conpk);
                return true;
            }
            string message = state.IsSigned && ResultDoctorAccessGuard.IsCurrentReviewer(state, conpk)
                ? "Kết quả đã ký số. Hãy dùng nút Huỹ ký số và ghi lý do trước khi sửa."
                : ResultAccessDeniedMessage(state, owner);
            XtraMessageBox.Show(message, "Quyền thao tác kết quả",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private static string ResultAccessDeniedMessage(
            ResultDoctorAccessDTO state, bool owner)
        {
            return state.IsSigned && owner
                ? "Kết quả đã ký số. Nội dung kết quả chỉ đọc trên màn hình này."
                : ResultDoctorAccessGuard.DeniedMessage(state, owner, includeReviewer: true);
        }

        private void SetResultEditorsReadOnly(bool readOnly)
        {
            memoGhiChuNoiBo.Properties.ReadOnly = readOnly;
            pnlKQ.Enabled = true;
            pnlKQ_ENG.Enabled = true;
            txtDaiThe_VIE.Properties.ReadOnly = readOnly;
            txtViThe_VIE.Properties.ReadOnly = readOnly;
            txtKetLuan_VIE.Properties.ReadOnly = readOnly;
            txtDaiThe_ENG.Properties.ReadOnly = readOnly;
            txtViThe_ENG.Properties.ReadOnly = readOnly;
            txtKetLuan_ENG.Properties.ReadOnly = readOnly;
        }

        private ResultDoctorAccessDTO signatureAccessState;

        private bool IsReviewerForSignature(ResultDoctorAccessDTO state)
        {
            return ResultDoctorAccessGuard.IsCurrentReviewer(state, conpk) &&
                string.Equals(Convert.ToString(combsDuyetKQ.EditValue).Trim(),
                    (state.ReviewerId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private void RefreshSignatureButtons()
        {
            btnKyVaPhatHanh.Enabled = false;
            btnGhiDe.Enabled = false;
            if (signatureAccessState == null || !signatureAccessState.HasResult ||
                dangKyKetQua || dangXoaKetQua || !IsReviewerForSignature(signatureAccessState)) return;
            btnGhiDe.Enabled = signatureAccessState.IsSigned;
            btnKyVaPhatHanh.Enabled = !signatureAccessState.IsSigned && flagKQ == 1 && flagLuu == 1 &&
                NhanVienGPBBUS.CanUseDigitalSignature(UserDTO.LoginName, conpk);
        }

        private void combsDuyetKQ_SignaturePermissionsChanged(object sender, EventArgs e)
        {
            if (resultLoadDepth > 0) return;
            try { RefreshSignatureButtons(); }
            catch (Exception ex)
            {
                btnKyVaPhatHanh.Enabled = false;
                btnGhiDe.Enabled = false;
                Infrastructure.Logger.Error("Không kiểm tra được quyền ký/hủy ký theo bác sĩ duyệt.", ex);
            }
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
                SetResultEditorsReadOnly(false);
                signatureAccessState = null;
                btnKyVaPhatHanh.Visible = true;
                btnKyVaPhatHanh.Enabled = false;
                btnGhiDe.Visible = false;
                btnGhiDe.Enabled = false;
                return;
            }
            var state = ResultDoctorAccessGuard.Read(specimen, "GPB", conpk);
            signatureAccessState = state;
            bool mayOperate = ResultDoctorAccessGuard.IsCurrentDoctor(state, conpk, includeReviewer: true);
            if (state.HasResult)
            {
                comBacSi.EditValue = state.DoctorId;
                combsDuyetKQ.EditValue = string.IsNullOrWhiteSpace(state.ReviewerId)
                    ? null : (object)state.ReviewerId;
            }
            else
                SetDefaultBacSiDangNhap();

            bool mayCancel = state.IsSigned && IsReviewerForSignature(state);
            bool restricted = state.HasResult && (state.IsSigned || !mayOperate);
            SetResultEditorsReadOnly(restricted || (state.HasResult && !btnCapnhat.Visible));
            resultAccessGuard.SetLocked(this, restricted,
                btnPrintRevew, btnInKQ, btnThoat, btngo, btnPrevious, btnNext,
                mayCancel ? btnGhiDe : null);
            btnXoatKQ.Enabled = !dangXoaKetQua && !dangKyKetQua && state.HasResult && !state.IsSigned && mayOperate;
            btnKyVaPhatHanh.Visible = !state.IsSigned;
            btnGhiDe.Visible = state.IsSigned;
            RefreshSignatureButtons();
            btnPrintRevew.Enabled = state.HasResult;
            btnInKQ.Enabled = state.HasResult;

            string notice = state.HasResult && !mayOperate
                ? specimen + ":" + state.DoctorId + ":" + state.IsSigned : null;
            if (notice != null && !string.Equals(lastDoctorNotice, notice,
                StringComparison.OrdinalIgnoreCase))
            {
                lastDoctorNotice = notice;
                XtraMessageBox.Show(ResultAccessDeniedMessage(state, mayOperate),
                    "Quyền thao tác kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (notice == null) lastDoctorNotice = null;
        }

        private async void btnGhiDe_Click(object sender, EventArgs e)
        {
            if (dangKyKetQua || dangXoaKetQua) return;
            string specimen = (txtSoTieuBan.Text ?? string.Empty).Trim();
            try
            {
                var state = ResultDoctorAccessGuard.Read(specimen, "GPB", conpk);
                if (!state.HasResult || !state.IsSigned || !IsReviewerForSignature(state))
                {
                    XtraMessageBox.Show("Tài khoản đang đăng nhập phải khớp bác sĩ duyệt đã lưu và đang chọn để hủy ký số.",
                        "Huỹ ký số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (XtraMessageBox.Show(
                    "Hệ thống sẽ thử hủy HSM, xóa PDF và rút phát hành HIS/GPB; vẫn thực hiện khi HSM báo lỗi. Tiếp tục?",
                    "Xác nhận hủy ký số", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                string reason = Convert.ToString(XtraInputBox.Show(
                    "Nhập lý do hủy ký số:", "Lý do hủy ký số", ""));
                if (string.IsNullOrWhiteSpace(reason)) return;
                dangKyKetQua = true;
                btnXoatKQ.Enabled = false;
                btnKyVaPhatHanh.Enabled = false;
                btnGhiDe.Enabled = false;
                var cancellation = await Infrastructure.DigitalSignatureCancellation.CancelAsync(
                    specimen, "GPB", reason);
                loadKQ();
                XtraMessageBox.Show(cancellation.Message, "Huỹ ký số", MessageBoxButtons.OK,
                    string.IsNullOrEmpty(cancellation.Warning) ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Hủy ký số kết quả GPB chưa hoàn tất.", ex);
                XtraMessageBox.Show(ex.Message,
                    "Hủy ký số chưa hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangKyKetQua = false;
                if (!IsDisposed && !Disposing)
                {
                    try { RefreshHuyKySo(); }
                    catch (Exception ex) { Infrastructure.Logger.Error("Không tải lại được trạng thái sau hủy ký số.", ex); }
                }
            }
        }

        private async void btnKyVaPhatHanh_Click(object sender, EventArgs e)
        {
            if (!ResultImagesReadyForAction()) return;
            if (dangKyKetQua || dangXoaKetQua) return;
            if (!MayChangeResult()) return;
            var signatureState = ResultDoctorAccessGuard.Read(
                (txtSoTieuBan.Text ?? string.Empty).Trim(), "GPB", conpk);
            if (!IsReviewerForSignature(signatureState))
            {
                XtraMessageBox.Show("Tài khoản đang đăng nhập phải khớp bác sĩ duyệt đã lưu và đang chọn để ký số. " +
                    "Hãy kiểm tra và lưu bác sĩ duyệt trước khi ký.",
                    "Quyền ký số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
                        using (rptPhieuKQ report = new rptPhieuKQ())
                        {
                            if (SerDataToReport(report) != 0)
                                throw new InvalidOperationException("Bạn chưa nhập kết luận.");
                            report.ExportToPdf(pdfPath);
                        }
                        return await Infrastructure.DigitalSignatureWorkflow.SignAndPublishAsync(
                            GetIDChiDinhKySo(), txtSoTieuBan.Text, "GPB", pdfPath,
                            Convert.ToString(combsDuyetKQ.EditValue), "chuky");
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

        public void SetHeaderReport(rptPhieuKQ rptKQ)
        {
            int IDDoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
            DataTable dtHDInfo = GetThongTinSearchBUS.GetDSDoiTac_ID(IDDoiTac, conpk);
            if (dtHDInfo == null || dtHDInfo.Rows.Count == 0)
            {
                rptKQ.SetHeaderData(
                    string.Empty, string.Empty, string.Empty, string.Empty, false);
                rptKQ.lblphanhoi.Visible = false;
                rptKQ.PageFooter.Visible = false;
                return;
            }

            DataRow row = dtHDInfo.Rows[0];
            bool showHeader = true;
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
                showHeader);

            string feedback = Convert.ToString(row["PhanHoi"]).Trim();
            rptKQ.lblphanhoi.Text = feedback;
            rptKQ.lblphanhoi.Visible = showHeader && feedback.Length > 0;
            rptKQ.PageFooter.Visible = rptKQ.lblphanhoi.Visible;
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

        private string GetTenDungDichCoDinhBenhPham(string soTieuBan, out string viTriLayMau)
        {
            viTriLayMau = string.Empty;
            if (string.IsNullOrWhiteSpace(soTieuBan))
                return string.Empty;

            // Đọc theo số tiêu bản đang in, không dùng DTO nhận mẫu của dòng khác.
            CnPKham();
            const string sql = @"
SELECT dd.TenDungDichCD, nm.ViTriLayMau
FROM dbo.GPB_NHANMAU AS nm
LEFT JOIN dbo.utb_DM_GPB_DungDichCD AS dd
    ON dd.IDDungDichCD = nm.DDCoDinhMau
WHERE nm.SoTieuBan = @SoTieuBan;";
            using (SqlCommand command = new SqlCommand(sql, conpk))
            {
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 20).Value = soTieuBan.Trim();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return string.Empty;
                    viTriLayMau = Convert.ToString(reader["ViTriLayMau"]);
                    return Convert.ToString(reader["TenDungDichCD"]).Trim();
                }
            }
        }

        private string ResolvePPNhuom(DataRow resultRow)
        {
            if (resultRow == null || !resultRow.Table.Columns.Contains("IDPPNhuom"))
                return string.Empty;

            string savedIds = Convert.ToString(resultRow["IDPPNhuom"]).Trim();
            if (string.IsNullOrWhiteSpace(savedIds))
                return string.Empty;

            CnPKham();
            using (DataTable methods = new DataTable())
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT IDPPNhuom, TenPPNhuom FROM dbo.GPB_DM_PPNHUOM;", conpk))
            {
                // Khi in lại, vẫn tra tên phương pháp cũ đã ngừng sử dụng.
                adapter.Fill(methods);
                Dictionary<int, string> methodNames = new Dictionary<int, string>();
                foreach (DataRow method in methods.Rows)
                    methodNames[Convert.ToInt32(method["IDPPNhuom"])] =
                        Convert.ToString(method["TenPPNhuom"]).Trim();

                List<string> names = new List<string>();
                HashSet<string> addedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string item in savedIds.Split(new char[] { ';', ',' },
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    int id;
                    string name;
                    if (int.TryParse(item.Trim(), out id)
                        && methodNames.TryGetValue(id, out name)
                        && !string.IsNullOrWhiteSpace(name)
                        && addedNames.Add(name))
                    {
                        names.Add(name);
                    }
                }
                // Không in mã không tra được thành tên lên tờ kết quả.
                return string.Join("; ", names.ToArray());
            }
        }

        private static void SetGpbPublicationData(rptPhieuKQ report, string soTieuBan, int lan)
        {
            // Always read saved identities and completed cancellations for this report specimen.
            NhanMauBoSungDTO data = NhanMauBoSungBUS.Get(soTieuBan, lan);
            report.SetResultDoctors(data.TenBacSiDocGPB, data.TenBacSiDuyetGPB,
                data.TenHienThiBacSiDocGPB, data.IDBacSiDocGPB, data.IDBacSiDuyetGPB);
            report.SetPublicationNumber(data.LanBanHanhGPB);
        }

        public int SerDataToReport(rptPhieuKQ rptKQ)
        {
            RequireResultImagesReadyForReport();
            DateTime cdate = DateTime.Today;
            SetHeaderReport(rptKQ);

            DataTable dt = KQBUS.GetKetQua(GetSoBenhNhan(),txtSoHS.Text,txtSoTieuBan.Text,2, conpk);
            if (dt.Rows.Count > 0)
            {

                rptKQ.txtSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString();
                //rptKQ.barSoTieuBan.Text = dt.Rows[0]["SoTieuBan"].ToString();
                rptKQ.txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
                string dait, kl;
                dait = dt.Rows[0]["KQDaiThe_Uni"].ToString();
                if (dait == "NNull")
                    dait = "";

                rptKQ.txtdaithe.Text = dait;
                rptKQ.txtVithe.Text = dt.Rows[0]["KQViThe_Uni"].ToString();
                string skl = dt.Rows[0]["KetLuan_Uni"].ToString();
                if (skl.Trim().Equals("") || skl.Trim().Equals("NNull"))
                {
                    rptKQ.txtketluan.Text = "";
                    rptKQ.txtketluan.Visible = false;
                }
                else
                {
                    rptKQ.txtketluan.Text = dt.Rows[0]["KetLuan_Uni"].ToString();
                }

                rptKQ.txtTraiBenh.Text = comDVGuiMau.Text;
                string viTriLayMau;
                rptKQ.txtDDCoDinhBenhPham.Text = GetTenDungDichCoDinhBenhPham(
                    Convert.ToString(dt.Rows[0]["SoTieuBan"]), out viTriLayMau);
                rptKQ.txtViTriLayMau.Text = viTriLayMau;
                rptKQ.txtPPNhuom.Text = ResolvePPNhuom(dt.Rows[0]);
               
                rptKQ.txtNguoiCatLoc.Text = comNguoiCatLoc.Text;
                if (dt.Rows[0]["NgayCat"].ToString() != "" && comNguoiCatLoc.Text != "  Bệnh viện khác")
                    rptKQ.txtNgayCat.Text = Convert.ToDateTime(dt.Rows[0]["NgayCat"].ToString()).ToString("dd/MM/yyyy");
                else
                     rptKQ.txtNgayCat.Text ="";

                rptKQ.txtNguoiLamTB.Text = comKTV.Text;
                if (dt.Rows[0]["NgayLenLam"].ToString() != "" && comNguoiCatLoc.Text != "  Bệnh viện khác")
                    rptKQ.txtNgayLam.Text = Convert.ToDateTime(dt.Rows[0]["NgayLenLam"].ToString()).ToString("dd/MM/yyyy");
                else
                    rptKQ.txtNgayLam.Text = "";

                if (dt.Rows[0]["SlgMau"].ToString() != "")
                    rptKQ.txtSoMau.Text = dt.Rows[0]["SlgMau"].ToString();
                else
                    rptKQ.txtSoMau.Text = "-1";

                string soLam = dt.Rows[0]["SoLam"].ToString();
                rptKQ.txtSoLam.Text = soLam;
                rptKQ.xrLabel26.Text = soLam;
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
            rptKQ.txtGioiTinh.Text  = gioi;
            // These columns come from GPB_NHANMAU joined by this result's SoTieuBan.
            // Preserve the recorded age; do not recalculate it at preview/signing time.
            string namSinhNhanMau = Convert.ToString(dt.Rows[0]["NamSinh"]).Trim();
            string tuoiNhanMau = Convert.ToString(dt.Rows[0]["Tuoi"]).Trim();
            rptKQ.txttuoi.Text = tuoiNhanMau.Length == 0 ? namSinhNhanMau
                : namSinhNhanMau + " (" + tuoiNhanMau + ")";
            rptKQ.txtchuandoan.Text     = Xn.ChuanDoan; 
            rptKQ.txtngaylaymau.Text    = FormatSampleDate(Xn.NgayLayMau);
            rptKQ.txtptv.Text           = comPTV.Text;
            rptKQ.lblBSCD.Text = comPTV.Text;
            rptKQ.txtngaynhanmau.Text   = FormatSampleDate(Xn.NgayNhan);

            // Clone the already-loaded form images; do not authenticate/read SMB again while building a report.
            rptKQ.piclan1.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic1.Image);
            rptKQ.piclan2.Image = PathoSoft.Helpers.ImageHelper.SafeCloneBitmap(pic2.Image);

            if (rptKQ.piclan1.Image == null)
            {
                rptKQ.piclan1.Visible = false;
            }
            if (rptKQ.piclan2.Image == null)
            {
                rptKQ.piclan2.Visible = false; 
            }
            // Load hình đại thể đã được chọn in vào report kết quả.
            // Hình đại thể đã được load lên picDT1/picDT2 trên form ở btngo_Click
            // cho cả trường hợp đã có KQ hoặc chưa có KQ GPB.
            ApplyGrossImagesToKetQuaReport(rptKQ);

            //set ngay tháng ký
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
          
           
            //rptKQ.txtngaygioin.Text = DateTime.Now.ToString("dd/MM/yyyy, HH:mm:ss");
            rptKQ.txtbsthuchien.Text = comBacSi.Text;

            string IDBSTH = Uit.it_Parse.ToString(comBacSi.EditValue);
            DataTable dtBS = GetThongTinSearchBUS.SearchDSBacSi_ID(IDBSTH, conpk);

            if (dtBS != null && dtBS.Rows.Count > 0)
            {
                rptKQ.txtbsthuchien.Text = Uit.it_Parse.ToString(dtBS.Rows[0]["ChucDanh"]) + " " +
                                                           Uit.it_Parse.ToString(dtBS.Rows[0]["HoTen_VN"]);
            }
            SetGpbPublicationData(rptKQ, txtSoTieuBan.Text, 2);
            Bitmap signatureImage = LoadDoctorSignatureImage(comPTV.EditValue);
            rptKQ.picBSCD_HinhChuKy.Image = signatureImage;
            rptKQ.picBSCD_HinhChuKy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            rptKQ.picBSCD_HinhChuKy.Visible = signatureImage != null;
            if (signatureImage != null)
                rptKQ.Disposed += (sender, args) => signatureImage.Dispose();
            return 0;
        }
        /// <summary>
        /// Gán hình đại thể đang có trên form vào report kết quả.
        /// Dùng chung cho Xem trước và In kết quả vì cả hai luồng đều gọi SerDataToReport(rptKQ).
        /// Nếu không có hình, rptPhieuKQ sẽ tự ẩn GroupHeader4 chứa picDT1/picDT2.
        /// </summary>
        private void ApplyGrossImagesToKetQuaReport(rptPhieuKQ rptKQ)
        {
            if (rptKQ == null) return;

            Image grossImage1 = (picDT1 != null) ? picDT1.Image : null;
            Image grossImage2 = (picDT2 != null) ? picDT2.Image : null;

            rptKQ.SetGrossImages(grossImage1, grossImage2);
        }

        public static byte[] ImageToBinary(string imagePath)
        {
            FileStream fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            byte[] buffer = new byte[fileStream.Length];
            fileStream.Read(buffer, 0, (int)fileStream.Length);
            fileStream.Close();
            return buffer;
        }

        private void btnPrintRevew_Click(object sender, EventArgs e)
        {
            try
            {
                if (Infrastructure.SignedPdfOutput.ShowIfSigned(
                    txtSoTieuBan.Text, "GPB", this, false)) return;
                if (flagKQ != 0 && flagLuu != 0)
                {
                    using (rptPhieuKQ rptKQ = new rptPhieuKQ())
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
                    DevExpress.LookAndFeel.UserLookAndFeel lookAndFeel 
                                    = new DevExpress.LookAndFeel.UserLookAndFeel(this);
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
                if (thoatEven != null)
                {
                    thoatEven(this, dataTran);

                }
                conpk.Close();
            }
            catch 
            { 
                //ignore
            }
            finally
            {
                if (bmHinh1 != null)
                {
                    bmHinh1.Dispose();
                    bmHinh1 = null;
                }
                if (bmHinh2 != null)
                {
                    bmHinh2.Dispose();
                    bmHinh2 = null;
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
                    "Xóa toàn bộ kết quả GPB của số tiêu bản " + specimen + "?",
                    "Xác nhận xóa kết quả", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                dangXoaKetQua = true;
                Enabled = false;
                UseWaitCursor = true;
                deletion = await Infrastructure.ResultDeletion.DeleteAsync(
                    specimen, "GPB", UserDTO.LoginName);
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
                Infrastructure.Logger.Error("Xóa kết quả GPB | SoTieuBan=" + specimen +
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
                            Infrastructure.Logger.Error("Không tải lại được trạng thái nút xóa GPB.", ex);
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
             
                pnlKQ.Enabled = true;
                pnlKQ_ENG.Enabled = true;
                btnLuuKetQua.Enabled = false;
                btnSuaKQ.Visible = false;
                btnCapnhat.Visible = true;
                btnCapnhat.Enabled = true;
                SetResultEditorsReadOnly(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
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
                string urlServer = sThuMucLuu + "\\" + loaiHinh + "_" + kqLan + ".jpg";
                string urlLocal = Application.StartupPath + "\\PictureTemp" +
                                       "\\" + loaiHinh + "_" + kqLan + ".jpg";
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

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            try
            {
                kq.SoBN = Xn.SoBN;
                kq.IDBacSiTH = comBacSi.EditValue.ToString();
                kq.IDBacSiDuyet = Convert.ToString(combsDuyetKQ.EditValue);
                kq.CDate = DateTime.Today;

                Boolean rs      = false;
                kq.KQDaiThe     = txtDaiThe_VIE.Text;
                kq.KQViThe      = txtViThe_VIE.Text;
                kq.KetLuan      = txtKetLuan_VIE.Text;

                kq.KQDaiThe_ENG = txtDaiThe_ENG.Text ;
                kq.KQViThe_ENG  = txtViThe_ENG.Text ;
                kq.KetLuan_ENG  = txtKetLuan_ENG.Text;

                kq.SoTBan       = txtSoTieuBan.Text;
                kq.Host         = Uit.it_Computer.ComputerName().ToString();
                kq.UserName     = UserDTO.LoginName.ToString();
                kq.CDate        = DateTime.Now;
                kq.Lan          = 2;
                kq.UrlHinh2     = path;
                kq.SoLam        = Convert.ToInt32(txtSlgLam.Text);
                kq.SoMauCat     = Convert.ToInt32(txtSlgBlock.Text);
                
                if (comNguoiCatLoc.EditValue.ToString() == "")
                {
                    kq.IDNguoiCat = "0";
                    return;
                }
                else
                {
                    kq.IDNguoiCat = Uit.it_Parse.ToString(comNguoiCatLoc.EditValue.ToString());
                }
                
                kq.NgayCat = (DateTime)datNgayCatLoc.EditValue;
                kq.NgayLenLam = (DateTime)datNgayLenLam.EditValue;
                kq.IDPPNhuom = GetStringChecked();
                if (comKTV.EditValue.ToString() == "")
                {
                    kq.IDKTV = "0";
                    return;
                }
                else
                {
                    kq.IDKTV = comKTV.EditValue.ToString();
                }
                kq.SoLamHM = int.Parse(txtSoLamHM.Text);
                kq.SoMauCat = int.Parse(txtSlgBlock.Text);

                kq.DoiTac = Uit.it_Parse.ToInteger(comDSDoiTac.EditValue);
                //update kết quả xuống DB
                kq.GhiChuNoiBo = memoGhiChuNoiBo.Text;
                rs = KQBUS.UpdateKetQua(kq, conpk);
                     
                if (rs )
                {
                    rs = false;
                    DataTable dtPL = GetThongTinSearchBUS.SearchPhanLoaiDV(Xn.DVuCode, conpk);
                    int NhomPL = 0;
                    if (dtPL.Rows.Count > 0)
                        NhomPL = int.Parse(dtPL.Rows[0]["IDLoai"].ToString());
                   
                    if (NhomPL == 1)
                    {
                        if (!kq.KQDaiThe.Equals(""))
                            rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 2, hensu.DACOKQ, conpk);
                    }
                    else
                    {
                        if (!kq.KQDaiThe.Equals(""))
                            rs = KQBUS.UpdateXacNhan(kq.SoBN, kq.SoTBan, 1, hensu.DACOKQ, conpk);
                    }
                  
                    LockMoTaDaiTheAfterSaveKetQuaGPB();
                    btnSuaKQ.Visible = true;
                    btnCapnhat.Visible = false;
                    SetResultEditorsReadOnly(true);
                    flagLuu = 1;
                    flagKQ = 1;
                    txtSoTieuBan.Focus();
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
                case Keys.F10:
                    //btnRpt1_Click(sender, e);
                    break;
                case Keys.F12:
                    if (!txtSoTieuBan.Text.Trim().Equals(""))
                    {
                        btnNext_Click(sender, e);
                        SendKeys.Send("{TAB}");
                    }
                    break;
                case Keys.F11:
                    if (!txtSoTieuBan.Text.Trim().Equals("") && btnPrevious.Enabled ==true)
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
            txtViThe1_Validated( sender,  e);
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

        /// <summary>
        /// Lay chuoi tu phai sang theo leng truyen vao
        /// </summary>
        /// <param name="value">chuoi can cat</param>
        /// <param name="length">chieu dai can cat</param>
        /// <returns>chuoi can cat</returns>
        public string Right(string value, int length)
        {
            if (value != "" && value.Length >= length)
                return value.Substring(value.Length - length);
            return "0";
        }
        /// <summary>
        /// hàm lấy chuỗi từ trái sang
        /// </summary>
        /// <param name="value">giá trị của chuỗi cần cắt</param>
        /// <param name="length">chiều dài cảu chuỗi con</param>
        /// <returns>cuỗi cần lấy</returns>
        public string Left(string value, int length)
        {
            if (value != "" && value.Length >= length)
                return value.Substring(0, length);
            return "0";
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
                //chkNoHMMD.Checked = false;
                //chkHMMD.Checked = false;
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
    
                        txtTuoi.Text    = dt.Rows[0]["namsinh"].ToString();
                                       // + "(" + dt.Rows[0]["tuoi"].ToString() + " Tuổi)";
                        Xn.NamSinh      = dt.Rows[0]["namsinh"].ToString();
                        Xn.Tuoi         = dt.Rows[0]["tuoi"].ToString();
    
                        txtDichVu.Text  = dt.Rows[0]["tendvu"].ToString();
                        Xn.TenDVu       = dt.Rows[0]["tendvu"].ToString();
    
                        txtSDT.Text     = dt.Rows[0]["DienThoai"].ToString();
                        Xn.DienThoai    = txtSDT.Text;
    
                        Xn.Nghe         = dt.Rows[0]["Nghe"].ToString();
                        lblNghe.Text    = dt.Rows[0]["Nghe"].ToString();
    
                        //txtDVChiDinh.Text   = dt.Rows[0]["tendonvi"].ToString();
                        Xn.TenDViChiDinh    = dt.Rows[0]["madonvi"].ToString();
    
                        txtChuanDoan.Text   = dt.Rows[0]["chandoan"].ToString();
                        Xn.ChuanDoan        = dt.Rows[0]["chandoan"].ToString();
                        
                        if (dt.Rows[0]["SlgMau"].ToString() != "")
                        {
                            Xn.SlgMau = Uit.it_Parse.ToInteger(dt.Rows[0]["SlgMau"].ToString());
                        }      
                        else
                            Xn.SlgMau = 1;
    
                        txtSlgMauNhan.Text = Math.Max(1, Xn.SlgMau).ToString();
                        comPTV.EditValue = string.IsNullOrWhiteSpace(Convert.ToString(dt.Rows[0]["MaBacSiChiDinh"]))
                            ? null : (object)Convert.ToString(dt.Rows[0]["MaBacSiChiDinh"]).Trim();
                        Xn.IDBacSiCD = Convert.ToString(dt.Rows[0]["MaBacSiChiDinh"]);
                        Xn.PTVien = dt.Columns.Contains("ptvid") ? Convert.ToString(dt.Rows[0]["ptvid"]) : string.Empty;
    
                        Xn.NgayLayMau       = Uit.it_Parse.ToDateTime( dt.Rows[0]["ngaylaymau"]).ToString("yyyy-MM-dd HH:mm:ss");
                        Xn.NgayNhan         = Uit.it_Parse.ToDateTime(dt.Rows[0]["ngaynhan"]).ToString("yyyy-MM-dd HH:mm:ss");
                        Xn.DVuCode          = dt.Rows[0]["dvucode"].ToString();
                        lblChatBP.Text      = dt.Rows[0]["ChatBP"].ToString();
                        Xn.ChatBP           = lblChatBP.Text;
                        Xn.ViTriLayMau      = dt.Columns.Contains("ViTriLayMau")
                            ? Convert.ToString(dt.Rows[0]["ViTriLayMau"])
                            : string.Empty;
                        Xn.DDCoDinhMau      = dt.Columns.Contains("DDCoDinhMau")
                            ? Convert.ToString(dt.Rows[0]["DDCoDinhMau"])
                            : string.Empty;
    
                        comDVGuiMau.EditValue = dt.Rows[0]["IDDViGuiMau"].ToString();
                        comDVChiDinh.EditValue  = dt.Rows[0]["madonvi"].ToString();
    
                        txtSDT.Text         = dt.Rows[0]["DienThoai"].ToString();
                        lblNghe.Text        = dt.Rows[0]["Nghe"].ToString();                    
                        flagLuu             = 1;
                        flagKQ              = 1;
                        lblDVCode.Text      = Xn.DVuCode;
                        lblLoaiBN.Text      = dt.Rows[0]["LoaiBN"].ToString();
                                        
                        Xn.LoaiBN           = Uit.it_Parse.ToString(dt.Rows[0]["LoaiBN"]);
                        lblNgayChiDinh.Text = Uit.it_Parse.ToDateTime(dt.Rows[0]["NgayChiDInh"]).ToString("dd/MM/yyyy");
    
                        comDSDoiTac.EditValue = Uit.it_Parse.ToInteger(dt.Rows[0]["IDDoiTac"].ToString());
    
                        TryCreateDirForLoading();
                    }
                    else
                    {
                        string empty = string.Empty;
                        txtSoHS.Text = empty;
                        Xn.SoHS = empty;
    
                        Xn.SoBN = empty;
    
                        Xn.SoNV = empty;
                        Xn.IDChiDinh = null;
                        Xn.IDChiTietChiDinh = null;
                        SetThongTinChiDinh(Xn);
    
                        txtHoTen.Text = empty;
                        Xn.HoTen = empty;
    
                        txtGioi.Text = empty;
                        Xn.Gioi = empty;
    
                        txtTuoi.Text = empty;
                        Xn.NamSinh = empty;
                        Xn.Tuoi = empty;
    
                        txtDichVu.Text = empty;
                        Xn.TenDVu = empty;
    
                        txtSDT.Text = empty;
                        Xn.DienThoai = empty;
    
                        Xn.Nghe = empty;
                        lblNghe.Text = empty;
    
                        //txtDVChiDinh.Text   = dt.Rows[0]["tendonvi"].ToString();
                        Xn.TenDViChiDinh = empty;
    
                        txtChuanDoan.Text = empty;
                        Xn.ChuanDoan = empty;
    
                       
                        Xn.SlgMau = 0;
    
                        txtSlgMauNhan.Text = empty;
                        txtSlgBlock.Text = empty;
                        txtSlgLam.Text = empty;
    
                        comPTV.EditValue = empty;
    
                        Xn.NgayLayMau = empty;
                        Xn.NgayNhan = empty;
                        Xn.DVuCode = empty;
                        lblChatBP.Text = empty;
    
                        comDVGuiMau.EditValue = empty;
                        comDVChiDinh.EditValue = empty;
    
                        txtSDT.Text = empty;
                        lblNghe.Text = empty;
                        flagLuu = 1;
                        flagKQ = 1;
                        lblDVCode.Text = empty;
                        lblLoaiBN.Text = empty;
    
                        Xn.LoaiBN = empty;
                        lblNgayChiDinh.Text = empty;
    
                        comDSDoiTac.EditValue = empty;
                    }
                }
                TraceResultLoad("images.result", LoadHinh);
                TraceResultLoad("result.bind.total", loadKQ);
                MdiTabService.SetResultSpecimen(this, SoTieuBan);
    
                // Gross data and selected images are loaded once, inside loadKQ.
            }));
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _seq.Next();
            btngo_Click(sender, e);           
        }

        private void txtsotieuban_Validated(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
            txtSoTieuBan.Text = txtSoTieuBan.Text.ToUpper();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            dvVietTat = VietTatBUS.GetVietTatAll(conpk).DefaultView;
            dvVietTat.Sort = "ChuTat";
        }

        private void txtViThe1_Validated(object sender, EventArgs e)
        {
            string vithe = txtViThe_VIE.Text;
            string[] words = vithe.Split(new string[] { "\r\n\r\n", "KEÁT LUAÄN:" }, StringSplitOptions.None);
            if (words.Length >= 3)
            {
                txtViThe_VIE.Text = words[0];              
                for (int i = 1; i < words.Length; i++)
                {
                    txtKetLuan_VIE.Text = txtKetLuan_VIE.Text + words[i] + "\r\n";
                }
                
            }           
        }

        private List<string> GetChecked()
        {
            List<string> check = new List<string>();
            string checkedString = Convert.ToString(comPPNhuom.Properties.GetCheckedItems());
            if ((checkedString.Length > 0))
            {
                check.AddRange(checkedString.Split(new char[] { ';' }));
            }
            return check;
        }

        private string GetStringChecked()
        {            
            string checkedString = Convert.ToString(comPPNhuom.Properties.GetCheckedItems());

            return checkedString;
        }

        private void BindataToReport(rptPhieuKQ rptKQ, DataRow dr)
        {
            string url_1 = "";
            string url_2 = "";
            string gioi = "";
            DateTime cdate = DateTime.Today;
            rptKQ.txtSoTieuBan.Text = dr["SoTieuBan"].ToString();
            rptKQ.txtDiaChi.Text = dr["DiaChi"].ToString();
            string dait, kl;
            dait = dr["KQDaiThe"].ToString();
            if (dait == "NNull")
                dait = "";

            rptKQ.txtdaithe.Text = dait;
            
            string vt = dr["KQViThe"].ToString();
            rptKQ.txtVithe.Text = vt;

            if (vt == "NNull")
            {
                rptKQ.txtVithe.Text = "";
                //rptKQ.lblViThe.Visible = false;
            }

            string skl = dr["KetLuan"].ToString();
            if (dait == "NNull")
                skl = "";
            if (skl.Trim().Equals("") || skl.Trim().Equals("NNull"))
            {
                rptKQ.txtketluan.Text = "";
                //rptKQ.txtketluan2.Text = "";
                rptKQ.txtketluan.Visible = false;
            }
            else
            {
                rptKQ.txtketluan.Text = dr["KetLuan"].ToString();
                //rptKQ.txtketluan2.Text = dr["KetLuan"].ToString();
            }
            rptKQ.txtTraiBenh.Text = dr.Table.Columns.Contains("TenDViGuiMau")
                ? Convert.ToString(dr["TenDViGuiMau"])
                : string.Empty;
            string viTriLayMau;
            rptKQ.txtDDCoDinhBenhPham.Text = GetTenDungDichCoDinhBenhPham(
                Convert.ToString(dr["SoTieuBan"]), out viTriLayMau);
            rptKQ.txtViTriLayMau.Text = viTriLayMau;

            if (Convert.ToBoolean(dr["GioiTinh"].ToString()))
                gioi = "Nam";
            else
                gioi = "Nữ";

            string maYTe = dr.Table.Columns.Contains("SoHS")
                ? Convert.ToString(dr["SoHS"]).Trim() : string.Empty;
            string soHoSo = dr.Table.Columns.Contains("SoBN")
                ? Convert.ToString(dr["SoBN"]).Trim() : string.Empty;
            rptKQ.SetSoBienNhan(!string.IsNullOrWhiteSpace(maYTe) ? maYTe : soHoSo);
            rptKQ.txthoten.Text = dr["HoTen"].ToString();
            rptKQ.txtGioiTinh.Text = gioi;
            // These columns come from GPB_NHANMAU joined by this result's SoTieuBan.
            // Preserve the recorded age; do not recalculate it at preview/signing time.
            string namSinhNhanMau = Convert.ToString(dr["NamSinh"]).Trim();
            string tuoiNhanMau = Convert.ToString(dr["Tuoi"]).Trim();
            rptKQ.txttuoi.Text = tuoiNhanMau.Length == 0 ? namSinhNhanMau
                : namSinhNhanMau + " (" + tuoiNhanMau + ")";
            rptKQ.txtchuandoan.Text = dr["ChuanDoan"].ToString();
            DateTime ngaylm = new DateTime();
            ngaylm = Convert.ToDateTime(dr["NgayLayMau"].ToString());
            rptKQ.txtngaylaymau.Text = ngaylm.ToString("dd/MM/yyyy HH:mm");
            // Report theo DataRow đọc bác sĩ chỉ định của chính hồ sơ nhận mẫu đang in.
            DataTable receiving = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(
                Convert.ToString(dr["SoTieuBan"]), conpk);
            if (receiving == null || receiving.Rows.Count == 0)
                throw new InvalidOperationException("Không lấy được thông tin bác sĩ chỉ định của hồ sơ nhận mẫu.");
            string reportDoctorCode = Convert.ToString(receiving.Rows[0]["MaBacSiChiDinh"]).Trim();
            string reportDoctorName = Convert.ToString(receiving.Rows[0]["TenBacSiChiDinhNhanMau"]);
            rptKQ.txtptv.Text = reportDoctorName;
            rptKQ.lblBSCD.Text = reportDoctorName;

            cdate = DateTime.Parse(dr["CDate"].ToString());
            rptKQ.txtngaythang.Text = "Ngày " + cdate.Day.ToString("00") +
                                  " Tháng " + cdate.Month.ToString("00") +
                                  " Năm " + cdate.Year.ToString("0000");

            DateTime ngaynhan = new DateTime();
            ngaynhan = Convert.ToDateTime(dr["NgayNhan"].ToString());
            rptKQ.txtngaynhanmau.Text = ngaynhan.ToString("dd/MM/yyyy HH:mm");

            //PP nhuom
            rptKQ.txtPPNhuom.Text = ResolvePPNhuom(dr);

            if (dr["SlgMau"].ToString() != "")
                rptKQ.txtSoMau.Text = dr["SlgMau"].ToString();
            else
                rptKQ.txtSoMau.Text = "1";
            string soLam = dr["SoLam"].ToString();
            rptKQ.txtSoLam.Text = soLam;
            rptKQ.xrLabel26.Text = soLam;
            rptKQ.txtNguoiCatLoc.Text = dr["HoTenCat"].ToString();
            if(dr["NgayCat"].ToString()!="")
                rptKQ.txtNgayCat.Text = Convert.ToDateTime(dr["NgayCat"]).ToString("dd/MM/yyyy");
            else
                rptKQ.txtNgayCat.Text ="";

            rptKQ.txtNguoiLamTB.Text = dr["HoTenKTV"].ToString();

            if (dr["NgayLenLam"].ToString() != "")
                rptKQ.txtNgayLam.Text = Convert.ToDateTime(dr["NgayLenLam"]).ToString("dd/MM/yyyy");
            else
                rptKQ.txtNgayLam.Text = "";
            
            string STB = dr["SoTieuBan"].ToString();
            CnPKham();
            ImageStorageSettingDTO reportSetting = ImageStorageSettingBUS.Get(conpk);
            string reportImageFolder = ImageStorageService.EnsureStorageFolder(
                reportSetting, ngaynhan);
            url_1 = Path.Combine(reportImageFolder, "x100_" + STB + ".jpg");
            url_2 = Path.Combine(reportImageFolder, "x400_" + STB + ".jpg");

            if (File.Exists(url_1))
                rptKQ.piclan1.Image = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(url_1);
            else
                rptKQ.piclan1.Visible = false;

            if (File.Exists(url_2))
                rptKQ.piclan2.Image = PathoSoft.Helpers.ImageHelper.SafeLoadBitmap(url_2);
            else
                rptKQ.piclan2.Visible = false;

            if (rptKQ.piclan1.Image == null)
            {
                rptKQ.piclan1.Visible = false;
            }
            if (rptKQ.piclan2.Image == null)
            {
                rptKQ.piclan2.Visible = false;
            }
            //rptKQ.txtngaygioin.Text = DateTime.Now.ToString("dd/MM/yyyy, hh:mm:ss");
            SetGpbPublicationData(rptKQ, Convert.ToString(dr["SoTieuBan"]),
                dr.Table.Columns.Contains("Lan") ? Convert.ToInt32(dr["Lan"]) : 2);
                     
            if (dr["SlgMau"].ToString() != "")
                rptKQ.txtSoMau.Text = dr["SlgMau"].ToString();
            else
                rptKQ.txtSoMau.Text = "";

            Bitmap signatureImage = LoadDoctorSignatureImage(reportDoctorCode);
            rptKQ.picBSCD_HinhChuKy.Image = signatureImage;
            rptKQ.picBSCD_HinhChuKy.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            rptKQ.picBSCD_HinhChuKy.Visible = signatureImage != null;
            if (signatureImage != null)
                rptKQ.Disposed += (sender, args) => signatureImage.Dispose();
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
                        if (head ==0)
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
                    + "     isPhatHanh = " + TinhTrang + "	\n"
                    + "    ,isKySo = " + TinhTrang + "	\n"
                    + "WHERE 					            \n"
                    + "     SoTieuBan	= '" + SoTieuBan + "'\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp);

            //-- update table xac nhan
            sp = "UPDATE dbo.GPB_NHANVATPHAM                \n"
                    + "SET 						            \n"
                    + "     NgayTraKQ   = CONVERT(VARCHAR(10), GETDATE(), 120)	\n"
                    + "     ,NgayKetQua = CONVERT(VARCHAR(10), GETDATE(), 120)	\n"
                    + "     ,DVNhanKQ   = DViChiDinh 	    \n"                    
                    + "WHERE 					            \n"
                    + "     SoTieuBan	= '" + SoTieuBan + "'\n";
            ok = Uit.it_SQL.ExecuteNonQuery(sp);
        }
        
        private void btnGoKQ_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            UpdatePhatHanh(0);
            processPhatHanh(false);
            MessageBox.Show("Gỡ kết quả hành công");
        }

        public string DVuCode = "";
        private string pathTemp = "";
        public string sThuGoc = "";

        private FilterInfoCollection captureDriver;
        private VideoCaptureDevice finalFrame;

        //private int p100 = 0, p400 = 0;

        double br = 0;
        double ct = 0;
      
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

        internal class ResInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string ngay { get; set; }
            public string result { get; set; }

        }
        #region "Connect API"


        private void btnHinhDaiThe1_Click(object sender, EventArgs e)
        {
            AddGrossImageFromResultScreen(1, picDT1);
        }

        private void btnHinhDaiThe2_Click(object sender, EventArgs e)
        {
            AddGrossImageFromResultScreen(2, picDT2);
        }

        /// <summary>
        /// Thêm hình đại thể từ màn hình nhập kết quả theo cùng quy ước với màn hình chụp đại thể:
        /// - Lưu file tại Root\\yyyy\\yyMM\\DT{SoTieuBan}.
        /// - Tên file DT{SoTieuBan}{STT:00}.jpg.
        /// - Resize tối đa Full HD và lưu JPEG chất lượng 90%.
        /// - Ghi vào GPB_TECH_MoTaDaiThe_HinhAnh; DB chỉ lưu tên file.
        /// - Hình thêm ở ô 1/2 mặc định lần lượt là IN_DAI_THE_1/IN_DAI_THE_2 để in kết quả.
        /// </summary>
        private void AddGrossImageFromResultScreen(int printSlot, PictureEdit targetPicture)
        {
            if (!MayChangeResult()) return;
            if (printSlot != 1 && printSlot != 2)
                throw new ArgumentOutOfRangeException("printSlot");

            string soTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(soTieuBan))
            {
                MessageBox.Show("Vui lòng nhập số tiêu bản trước khi thêm hình đại thể.", "Thông báo");
                txtSoTieuBan.Focus();
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = printSlot == 1 ? "Chọn hình đại thể in số 1" : "Chọn hình đại thể in số 2";
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                dialog.Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string savedFilePath = string.Empty;
                SqlTransaction transaction = null;
                try
                {
                    CnPKham();
                    if (conpk == null)
                        throw new InvalidOperationException("Không khởi tạo được kết nối cơ sở dữ liệu.");
                    if (conpk.State != ConnectionState.Open)
                        conpk.Open();

                    if (string.IsNullOrWhiteSpace(strPathHinh))
                        getPathStrHinh();

                    transaction = conpk.BeginTransaction(IsolationLevel.Serializable);
                    long moTaDaiTheID = EnsureGrossDescriptionForResultImage(soTieuBan, transaction);
                    DateTime grossImageDate = GetGrossImageDate(moTaDaiTheID, transaction);
                    SetGrossImageStoragePath(grossImageDate);

                    if (string.IsNullOrWhiteSpace(sThuMucLuu))
                        throw new InvalidOperationException("Chưa cấu hình thư mục lưu hình URLHINH_CONF.");

                    string grossFolder = Path.Combine(sThuMucLuu, "DT" + soTieuBan);
                    Directory.CreateDirectory(grossFolder);

                    int imageCount = GetGrossImageCount(moTaDaiTheID, transaction);
                    if (imageCount >= 12)
                        throw new InvalidOperationException("Số tiêu bản này đã có đủ 12 hình đại thể. Vui lòng xóa bớt hình tại màn hình mô tả đại thể trước khi thêm mới.");

                    int thuTu = GetNextGrossImageOrder(moTaDaiTheID, transaction);
                    string fileName;
                    do
                    {
                        fileName = string.Format("DT{0}{1:00}.jpg", soTieuBan, thuTu);
                        savedFilePath = Path.Combine(grossFolder, fileName);
                        if (File.Exists(savedFilePath)) thuTu++;
                    }
                    while (File.Exists(savedFilePath));

                    using (Image sourceImage = LoadImageWithoutLock(dialog.FileName))
                    {
                        SaveGrossImageAsFullHD(sourceImage, savedFilePath);
                    }

                    string loaiHinh = "IN_DAI_THE_" + printSlot;
                    string currentUser = GetCurrentResultUser();

                    // Một vị trí in chỉ có một hình. Hình cũ vẫn còn trong danh sách đại thể,
                    // nhưng được bỏ cờ chọn in để hình vừa thêm trở thành hình in mặc định.
                    using (SqlCommand clearPrintCommand = new SqlCommand(@"
UPDATE dbo.GPB_TECH_MoTaDaiThe_HinhAnh
SET LoaiHinh = NULL,
    NguoiSua = @NguoiSua,
    NgaySua = GETDATE()
WHERE MoTaDaiTheID = @MoTaDaiTheID
  AND IsDeleted = 0
  AND LoaiHinh = @LoaiHinh;", conpk, transaction))
                    {
                        clearPrintCommand.Parameters.Add("@NguoiSua", SqlDbType.NVarChar, 50).Value = (object)currentUser ?? DBNull.Value;
                        clearPrintCommand.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                        clearPrintCommand.Parameters.Add("@LoaiHinh", SqlDbType.NVarChar, 50).Value = loaiHinh;
                        clearPrintCommand.ExecuteNonQuery();
                    }

                    using (SqlCommand insertImageCommand = new SqlCommand(@"
INSERT INTO dbo.GPB_TECH_MoTaDaiThe_HinhAnh
(
    MoTaDaiTheID,
    BlockID,
    SoTieuBan,
    SoTieuBanTam,
    LoaiHinh,
    TenFile,
    DuongDanFile,
    MoTa,
    ThuTu,
    IsDeleted,
    NguoiTao,
    NgayTao
)
VALUES
(
    @MoTaDaiTheID,
    NULL,
    @SoTieuBan,
    NULL,
    @LoaiHinh,
    @TenFile,
    @DuongDanFile,
    @MoTa,
    @ThuTu,
    0,
    @NguoiTao,
    GETDATE()
);", conpk, transaction))
                    {
                        insertImageCommand.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                        insertImageCommand.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = soTieuBan;
                        insertImageCommand.Parameters.Add("@LoaiHinh", SqlDbType.NVarChar, 50).Value = loaiHinh;
                        insertImageCommand.Parameters.Add("@TenFile", SqlDbType.NVarChar, 255).Value = fileName;
                        insertImageCommand.Parameters.Add("@DuongDanFile", SqlDbType.NVarChar, 1000).Value = fileName;
                        insertImageCommand.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500).Value = "Thêm từ màn hình nhập kết quả GPB";
                        insertImageCommand.Parameters.Add("@ThuTu", SqlDbType.Int).Value = thuTu;
                        insertImageCommand.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50).Value = (object)currentUser ?? DBNull.Value;
                        insertImageCommand.ExecuteNonQuery();
                    }

                    // Giữ đúng quy ước của màn hình đại thể: hình in 1 luôn đứng trước hình in 2,
                    // các hình còn lại xếp sau. Nhờ vậy ReIndexPrintImageLoaiHinh() ở màn hình
                    // đại thể không làm đảo hai hình vừa chọn khi dữ liệu được mở/lưu lại.
                    NormalizeGrossImageOrder(moTaDaiTheID, transaction);

                    transaction.Commit();
                    transaction.Dispose();
                    transaction = null;

                    isImg[0] = 1;
                    LoadLaiHinhDT(soTieuBan);

                    // Fallback hiển thị trực tiếp nếu SP lấy hình được chọn in chưa được cập nhật ở DB.
                    if (targetPicture != null && targetPicture.Image == null && File.Exists(savedFilePath))
                        TryLoadGrossImageFromPaths(targetPicture, new string[] { savedFilePath });
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        try { transaction.Rollback(); }
                        catch { }
                        transaction.Dispose();
                    }

                    // Không để lại file rác nếu DB không ghi thành công.
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(savedFilePath) && File.Exists(savedFilePath))
                            File.Delete(savedFilePath);
                    }
                    catch { }

                    MessageBox.Show("Lỗi thêm hình đại thể: " + ex.Message, "Thông báo");
                }
            }
        }

        private long EnsureGrossDescriptionForResultImage(string soTieuBan, SqlTransaction transaction)
        {
            using (SqlCommand findCommand = new SqlCommand(@"
SELECT TOP 1 MoTaDaiTheID
FROM dbo.GPB_TECH_MoTaDaiThe WITH (UPDLOCK, HOLDLOCK)
WHERE IsDeleted = 0
  AND (SoTieuBan = @SoTieuBan OR SoTieuBanTam = @SoTieuBan)
ORDER BY MoTaDaiTheID DESC;", conpk, transaction))
            {
                findCommand.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = soTieuBan;
                object existing = findCommand.ExecuteScalar();
                if (existing != null && existing != DBNull.Value)
                    return Convert.ToInt64(existing);
            }

            DateTime ngayNhan = DateTime.Today;
            DateTime parsed;
            if (Xn != null && DateTime.TryParse(Xn.NgayNhan, out parsed))
                ngayNhan = parsed;

            string currentUser = GetCurrentResultUser();
            using (SqlCommand insertCommand = new SqlCommand(@"
INSERT INTO dbo.GPB_TECH_MoTaDaiThe
(
    SoTieuBan,
    SoTieuBanTam,
    TrangThaiSoTieuBan,
    SoHS,
    SoBN,
    DVuCode,
    TenDichVu,
    HoTen,
    NamSinh,
    Tuoi,
    GioiTinh,
    NgayNhanMau,
    NgayMoTa,
   
    MoTaTongHop,
    TrangThaiXuLy,
    IsLocked,
    IsDeleted,
    NguoiTao,
    NgayTao,
    MayTao
)
VALUES
(
    @SoTieuBan,
    NULL,
    1,
    @SoHS,
    @SoBN,
    @DVuCode,
    @TenDichVu,
    @HoTen,
    @NamSinh,
    @Tuoi,
    @GioiTinh,
    @NgayNhanMau,
    GETDATE(),   
    @MoTaTongHop,
    2,
    0,
    0,
    @NguoiTao,
    GETDATE(),
    @MayTao
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", conpk, transaction))
            {
                insertCommand.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = soTieuBan;
                insertCommand.Parameters.Add("@SoHS", SqlDbType.NVarChar, 50).Value = DbValue(txtSoHS.Text);
                insertCommand.Parameters.Add("@SoBN", SqlDbType.NVarChar, 50).Value = DbValue(GetSoBenhNhan());
                insertCommand.Parameters.Add("@DVuCode", SqlDbType.NVarChar, 50).Value = DbValue(lblDVCode.Text);
                insertCommand.Parameters.Add("@TenDichVu", SqlDbType.NVarChar, 500).Value = DbValue(txtDichVu.Text);
                insertCommand.Parameters.Add("@HoTen", SqlDbType.NVarChar, 250).Value = DbValue(txtHoTen.Text);
                insertCommand.Parameters.Add("@NamSinh", SqlDbType.NVarChar, 20).Value = DbValue(txtTuoi.Text);
                insertCommand.Parameters.Add("@Tuoi", SqlDbType.NVarChar, 50).Value = DbValue(Xn == null ? string.Empty : Xn.Tuoi);
                insertCommand.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 20).Value = DbValue(txtGioi.Text);
                insertCommand.Parameters.Add("@NgayNhanMau", SqlDbType.DateTime).Value = ngayNhan;
                insertCommand.Parameters.Add("@NguoiMoTaID", SqlDbType.NVarChar, 50).Value = DbValue(DTO.UserDTO.Id);
                insertCommand.Parameters.Add("@NguoiMoTa", SqlDbType.NVarChar, 250).Value = DbValue(currentUser);
                insertCommand.Parameters.Add("@MoTaTongHop", SqlDbType.NVarChar, -1).Value = DbValue(txtDaiThe_VIE.Text);
                insertCommand.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50).Value = DbValue(currentUser);
                insertCommand.Parameters.Add("@MayTao", SqlDbType.NVarChar, 250).Value = DbValue(Environment.MachineName);
                return Convert.ToInt64(insertCommand.ExecuteScalar());
            }
        }

        private DateTime GetGrossImageDate(long moTaDaiTheID, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT NgayNhanMau
FROM dbo.GPB_TECH_MoTaDaiThe
WHERE MoTaDaiTheID = @MoTaDaiTheID;", conpk, transaction))
            {
                command.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                object value = command.ExecuteScalar();
                if (value != null && value != DBNull.Value)
                    return Convert.ToDateTime(value);
            }

            DateTime parsed;
            if (Xn != null && DateTime.TryParse(Xn.NgayNhan, out parsed))
                return parsed;
            return DateTime.Today;
        }

        private int GetGrossImageCount(long moTaDaiTheID, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT COUNT(1)
FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh WITH (UPDLOCK, HOLDLOCK)
WHERE MoTaDaiTheID = @MoTaDaiTheID
  AND IsDeleted = 0;", conpk, transaction))
            {
                command.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private int GetNextGrossImageOrder(long moTaDaiTheID, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT ISNULL(MAX(ThuTu), 0) + 1
FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh WITH (UPDLOCK, HOLDLOCK)
WHERE MoTaDaiTheID = @MoTaDaiTheID
  AND IsDeleted = 0;", conpk, transaction))
            {
                command.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void NormalizeGrossImageOrder(long moTaDaiTheID, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand(@"
;WITH OrderedImages AS
(
    SELECT h.HinhAnhID,
           ROW_NUMBER() OVER
           (
               ORDER BY CASE h.LoaiHinh
                            WHEN N'IN_DAI_THE_1' THEN 0
                            WHEN N'IN_DAI_THE_2' THEN 1
                            ELSE 2
                        END,
                        h.ThuTu,
                        h.HinhAnhID
           ) AS NewThuTu
    FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh h
    WHERE h.MoTaDaiTheID = @MoTaDaiTheID
      AND h.IsDeleted = 0
)
UPDATE h
SET h.ThuTu = o.NewThuTu
FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh h
INNER JOIN OrderedImages o ON o.HinhAnhID = h.HinhAnhID;", conpk, transaction))
            {
                command.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                command.ExecuteNonQuery();
            }
        }

        private Image LoadImageWithoutLock(string filePath)
        {
            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image image = Image.FromStream(stream))
            {
                return new Bitmap(image);
            }
        }

        private void SaveGrossImageAsFullHD(Image source, string filePath)
        {
            if (source == null) throw new ArgumentNullException("source");

            using (Bitmap resized = ResizeGrossImageToFullHD(source))
            {
                SaveGrossJpeg(resized, filePath, 90L);
            }
        }

        private Bitmap ResizeGrossImageToFullHD(Image source)
        {
            const int maxWidth = 1920;
            const int maxHeight = 1080;

            if (source.Width <= 0 || source.Height <= 0)
                return new Bitmap(source);

            double ratio = Math.Min((double)maxWidth / source.Width, (double)maxHeight / source.Height);
            if (ratio > 1.0) ratio = 1.0;

            int width = Math.Max(1, (int)Math.Round(source.Width * ratio));
            int height = Math.Max(1, (int)Math.Round(source.Height * ratio));
            Bitmap result = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            if (source.HorizontalResolution > 0 && source.VerticalResolution > 0)
                result.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.Clear(Color.White);
                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                graphics.DrawImage(source, new Rectangle(0, 0, width, height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel);
            }

            return result;
        }

        private void SaveGrossJpeg(Image image, string filePath, long quality)
        {
            ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders()
                .FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);

            if (codec == null)
            {
                image.Save(filePath, ImageFormat.Jpeg);
                return;
            }

            using (EncoderParameters parameters = new EncoderParameters(1))
            {
                parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                image.Save(filePath, codec, parameters);
            }
        }

        private string GetCurrentResultUser()
        {
            if (!string.IsNullOrWhiteSpace(DTO.UserDTO.Name)) return DTO.UserDTO.Name;
            if (!string.IsNullOrWhiteSpace(DTO.UserDTO.LoginName)) return DTO.UserDTO.LoginName;
            return Environment.UserName;
        }

        private object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private void picDT1_Click(object sender, EventArgs e)
        {
            btnHinhDaiThe1_Click(sender, e);
        }

        private void picDT2_Click(object sender, EventArgs e)
        {
            btnHinhDaiThe2_Click(sender, e);
        }

        private void labelControl11_Click(object sender, EventArgs e)
        {

        }

        private void comDVChiDinh_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void btnXoaHinh1_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            DeleteGrossPrintImageFromResultScreen(1, picDT1);
        }

        private void btnXoaHinh2_Click(object sender, EventArgs e)
        {
            if (!MayChangeResult()) return;
            DeleteGrossPrintImageFromResultScreen(2, picDT2);
        }

        private void DeleteGrossPrintImageFromResultScreen(int printSlot, PictureEdit targetPicture)
        {
            if (!MayChangeResult()) return;
            if (printSlot != 1 && printSlot != 2)
                throw new ArgumentOutOfRangeException("printSlot");

            string soTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(soTieuBan)) return;

            DialogResult confirm = MessageBox.Show(
                "Bạn có muốn xóa hình đại thể được chọn in số " + printSlot + " không?",
                "Xác nhận xóa hình",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            SqlTransaction transaction = null;
            string physicalPath = string.Empty;
            try
            {
                CnPKham();
                if (conpk == null)
                    throw new InvalidOperationException("Không khởi tạo được kết nối cơ sở dữ liệu.");
                if (conpk.State != ConnectionState.Open)
                    conpk.Open();

                string loaiHinh = "IN_DAI_THE_" + printSlot;
                transaction = conpk.BeginTransaction(IsolationLevel.Serializable);

                long moTaDaiTheID = 0;
                long hinhAnhID = 0;
                string tenFile = string.Empty;
                string duongDanFile = string.Empty;
                DateTime? ngayNhan = null;

                using (SqlCommand findCommand = new SqlCommand(@"
SELECT TOP 1
       m.MoTaDaiTheID,
       m.NgayNhanMau,
       h.HinhAnhID,
       h.TenFile,
       h.DuongDanFile
FROM dbo.GPB_TECH_MoTaDaiThe m WITH (UPDLOCK, HOLDLOCK)
INNER JOIN dbo.GPB_TECH_MoTaDaiThe_HinhAnh h WITH (UPDLOCK, HOLDLOCK)
        ON h.MoTaDaiTheID = m.MoTaDaiTheID
WHERE m.IsDeleted = 0
  AND h.IsDeleted = 0
  AND (m.SoTieuBan = @SoTieuBan OR m.SoTieuBanTam = @SoTieuBan)
  AND h.LoaiHinh = @LoaiHinh
ORDER BY m.MoTaDaiTheID DESC, h.ThuTu, h.HinhAnhID;", conpk, transaction))
                {
                    findCommand.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = soTieuBan;
                    findCommand.Parameters.Add("@LoaiHinh", SqlDbType.NVarChar, 50).Value = loaiHinh;
                    using (SqlDataReader reader = findCommand.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            transaction.Rollback();
                            transaction.Dispose();
                            transaction = null;
                            ClearPictureEditImage(targetPicture);
                            return;
                        }

                        moTaDaiTheID = Convert.ToInt64(reader["MoTaDaiTheID"]);
                        hinhAnhID = Convert.ToInt64(reader["HinhAnhID"]);
                        tenFile = Convert.ToString(reader["TenFile"]);
                        duongDanFile = Convert.ToString(reader["DuongDanFile"]);
                        if (reader["NgayNhanMau"] != DBNull.Value)
                            ngayNhan = Convert.ToDateTime(reader["NgayNhanMau"]);
                    }
                }

                if (ngayNhan.HasValue)
                    SetGrossImageStoragePath(ngayNhan.Value);
                else
                    EnsureGrossImageStoragePath();

                string fileNameOrPath = !string.IsNullOrWhiteSpace(duongDanFile) ? duongDanFile : tenFile;
                physicalPath = ResolveGrossImagePath(fileNameOrPath, soTieuBan, string.Empty, soTieuBan);

                string currentUser = GetCurrentResultUser();
                using (SqlCommand deleteCommand = new SqlCommand(@"
UPDATE dbo.GPB_TECH_MoTaDaiThe_HinhAnh
SET IsDeleted = 1,
    LoaiHinh = NULL,
    NguoiSua = @NguoiSua,
    NgaySua = GETDATE()
WHERE HinhAnhID = @HinhAnhID;", conpk, transaction))
                {
                    deleteCommand.Parameters.Add("@NguoiSua", SqlDbType.NVarChar, 50).Value = DbValue(currentUser);
                    deleteCommand.Parameters.Add("@HinhAnhID", SqlDbType.BigInt).Value = hinhAnhID;
                    deleteCommand.ExecuteNonQuery();
                }

                // Khi xóa hình in 1, hình in 2 còn lại được đẩy lên hình in 1,
                // đúng với quy tắc chọn tối đa 2 hình của màn hình đại thể.
                if (printSlot == 1)
                {
                    using (SqlCommand promoteCommand = new SqlCommand(@"
UPDATE dbo.GPB_TECH_MoTaDaiThe_HinhAnh
SET LoaiHinh = N'IN_DAI_THE_1',
    NguoiSua = @NguoiSua,
    NgaySua = GETDATE()
WHERE MoTaDaiTheID = @MoTaDaiTheID
  AND IsDeleted = 0
  AND LoaiHinh = N'IN_DAI_THE_2';", conpk, transaction))
                    {
                        promoteCommand.Parameters.Add("@NguoiSua", SqlDbType.NVarChar, 50).Value = DbValue(currentUser);
                        promoteCommand.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID;
                        promoteCommand.ExecuteNonQuery();
                    }
                }

                NormalizeGrossImageOrder(moTaDaiTheID, transaction);
                transaction.Commit();
                transaction.Dispose();
                transaction = null;

                try
                {
                    if (!string.IsNullOrWhiteSpace(physicalPath) && File.Exists(physicalPath))
                        File.Delete(physicalPath);
                }
                catch (Exception fileEx)
                {
                    MessageBox.Show("Đã xóa dữ liệu hình nhưng chưa xóa được file vật lý: " + fileEx.Message, "Thông báo");
                }

                LoadLaiHinhDT(soTieuBan);
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try { transaction.Rollback(); }
                    catch { }
                    transaction.Dispose();
                }
                MessageBox.Show("Lỗi xóa hình đại thể: " + ex.Message, "Thông báo");
            }
        }

        internal class ConnInfo
        {
            public string error_code { get; set; }
            public string error_msg { get; set; }
            public string result { get; set; }
        }
        #endregion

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

        private void pic2_DockChanged(object sender, EventArgs e)
        {

        }


        #region GPB_TECH_MoTaDaiThe integration v4.18

        private bool _isLoadingDaiTheFromTech = false;

        private string SafeString(object value)
        {
            return value == null || value == System.DBNull.Value ? string.Empty : value.ToString();
        }

        private object SafeColumnValue(System.Data.DataRow row, string columnName)
        {
            if (row == null || row.Table == null || string.IsNullOrWhiteSpace(columnName))
                return null;

            return row.Table.Columns.Contains(columnName) ? row[columnName] : null;
        }

        private int SafeInt(object value, int defaultValue = 0)
        {
            int result;
            return int.TryParse(SafeString(value), out result) ? result : defaultValue;
        }

        private System.DateTime? SafeDate(object value)
        {
            System.DateTime result;
            if (System.DateTime.TryParse(SafeString(value), out result))
                return result;
            return null;
        }

        /// <summary>
        /// Load mô tả đại thể từ GPB_TECH_MoTaDaiThe vào màn hình kết quả GPB.
        /// Dùng cùng dữ liệu đã lưu với màn hình đại thể; chỉ điền nội dung khi chưa có kết quả GPB.
        /// </summary>
        private void LoadMoTaDaiTheForKetQuaGPB(string soTieuBan, bool isNewResult)
        {
            if (_isLoadingDaiTheFromTech) return;

            ClearGrossImagesOnResultForm();
            string specimen = (soTieuBan ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(specimen)) return;

            if (isNewResult)
            {
                // Never retain the previous patient's cutter or dates when no gross case exists.
                comNguoiCatLoc.EditValue = "0";
                datNgayCatLoc.EditValue = DateTime.Today.DayOfWeek == DayOfWeek.Monday
                    ? DateTime.Today.AddDays(-3) : DateTime.Today;
                datNgayLenLam.EditValue = DateTime.Today;
            }

            try
            {
                _isLoadingDaiTheFromTech = true;
                CnPKham();
                System.Data.DataTable dt = TraceResultLoad("gross.query", () => BUS.KetQuaDaiTheBUS.GetForKetQuaGPB(specimen, conpk));
                if (dt == null || dt.Rows.Count == 0)
                {
                    LoadLaiHinhDT(specimen);
                    return;
                }

                System.Data.DataRow dr = dt.Rows[0];
                EnsureGrossCutterInLookup(dr);
                if (isNewResult)
                    txtDaiThe_VIE.Text = SafeString(SafeColumnValue(dr, "MoTaTongHop"));

                // Preserve the existing mapping: header SLgBlock -> blocks and initial slides.
                int slgBlock = SafeInt(SafeColumnValue(dr, "SLgBlock"), 0);
                if (slgBlock <= 0)
                    slgBlock = SafeInt(SafeColumnValue(dr, "TongSoLuongBlock"), 1);
                if (slgBlock <= 0) slgBlock = 1;

                int slgMau = SafeInt(SafeColumnValue(dr, "SLgMau"), 0);
                if (slgMau <= 0)
                    slgMau = SafeInt(SafeColumnValue(dr, "SoLuongMau"), 1);
                if (slgMau <= 0) slgMau = 1;

                if (isNewResult || SafeInt(txtSlgBlock.Text) <= 0)
                    txtSlgBlock.Text = slgBlock.ToString();
                if (isNewResult || SafeInt(txtSlgLam.Text) <= 0)
                    txtSlgLam.Text = slgBlock.ToString();
                // Result SPs return receiving.SlgMau; the screen must show the saved gross sample count.
                txtSlgMauNhan.Text = slgMau.ToString();

                if (isNewResult)
                {
                    System.DateTime? ngayMoTa = SafeDate(SafeColumnValue(dr, "NgayMoTa"));
                    if (ngayMoTa.HasValue)
                        datNgayCatLoc.EditValue = ngayMoTa.Value;

                    string idNguoiLam = SafeString(SafeColumnValue(dr, "IDNguoiLamDaiThe")).Trim();
                    comNguoiCatLoc.EditValue = string.IsNullOrWhiteSpace(idNguoiLam) ? "0" : idNguoiLam;
                }

                // Bind images from the SAME header, without looking up another gross record.
                LoadSelectedGrossImagesToResultForm(dr, specimen);
            }
            catch (System.Exception ex)
            {
                Logger.Error("Nạp đại thể cho kết quả GPB; SoTieuBan=" + specimen, ex);
                MessageBox.Show("Không thể nạp đầy đủ dữ liệu đại thể của số tiêu bản "
                    + specimen + ": " + ex.Message, "Thông báo");
            }
            finally
            {
                _isLoadingDaiTheFromTech = false;
            }
        }

        private void EnsureGrossCutterInLookup(DataRow grossRow)
        {
            string id = SafeString(SafeColumnValue(grossRow, "IDNguoiLamDaiThe")).Trim();
            string name = SafeString(SafeColumnValue(grossRow, "TenNguoiLamDaiThe")).Trim();
            if (id.Length == 0 || name.Length == 0) return;

            DataTable people = comNguoiCatLoc.Properties.DataSource as DataTable;
            if (people != null)
            {
                foreach (DataRow person in people.Rows)
                    if (string.Equals(SafeString(SafeColumnValue(person, "IDNhanVien")).Trim(),
                        id, StringComparison.OrdinalIgnoreCase)) return;
            }

            // Gross entry can reference a technician or inactive employee missing from the doctor-only lookup.
            // Add only this saved employee to this control; do not change result/signing doctor lists.
            DataTable lookup = new DataTable();
            lookup.Columns.Add("IDNhanVien", typeof(string));
            lookup.Columns.Add("HoTen", typeof(string));
            if (people != null)
                foreach (DataRow person in people.Rows)
                    lookup.Rows.Add(SafeString(SafeColumnValue(person, "IDNhanVien")),
                        SafeString(SafeColumnValue(person, "HoTen")));
            lookup.Rows.Add(id, name);
            object selected = comNguoiCatLoc.EditValue;
            comNguoiCatLoc.Properties.DataSource = lookup;
            comNguoiCatLoc.EditValue = selected;
        }

        private void LoadSelectedGrossImagesToResultForm(System.Data.DataRow dr, string soDaiTheDangNhap)
        {
            ClearGrossImagesOnResultForm();
            if (dr == null) return;
            var request = CaptureResultImageReadRequest((soDaiTheDangNhap ?? string.Empty).Trim().ToUpperInvariant());
            request.HasGrossRecord = true;
            request.OfficialSpecimen = SafeString(SafeColumnValue(dr, "SoTieuBan"));
            request.TemporarySpecimen = SafeString(SafeColumnValue(dr, "SoTieuBanTam"));
            request.GrossFile1 = SafeString(SafeColumnValue(dr, "HinhIn1File"));
            if (string.IsNullOrWhiteSpace(request.GrossFile1))
                request.GrossFile1 = SafeString(SafeColumnValue(dr, "HinhIn1DuongDanFile"));
            request.GrossFile2 = SafeString(SafeColumnValue(dr, "HinhIn2File"));
            if (string.IsNullOrWhiteSpace(request.GrossFile2))
                request.GrossFile2 = SafeString(SafeColumnValue(dr, "HinhIn2DuongDanFile"));
            request.ImageDate = SafeDate(SafeColumnValue(dr, "NgayNhanMau"))
                ?? SafeDate(SafeColumnValue(dr, "NgayMoTa")) ?? GetImageStorageDate();
            QueueResultGrossImages(request);
        }

        /// <summary>
        /// v4.23: Load riêng 2 hình đại thể được chọn in từ GPB_TECH_MoTaDaiThe_HinhAnh.
        /// Hàm này được gọi cho cả hai trường hợp: số tiêu bản đã có hoặc chưa có kết quả GPB.
        /// Không load/ghi đè phần text mô tả đại thể, số mẫu, ngày cắt lọc, người cắt lọc.
        /// </summary>
        private void LoadSelectedGrossImagesForAnyKetQuaGPB(string soTieuBan)
        {
            LoadLaiHinhDT(soTieuBan);
        }


        private void ClearGrossImagesOnResultForm()
        {
            ClearPictureEditImage(picDT1);
            ClearPictureEditImage(picDT2);
        }


        private bool LoadGrossImageToPicture(DevExpress.XtraEditors.PictureEdit pictureEdit,
                                             string fileNameOrPath,
                                             string soTieuBan,
                                             string soTieuBanTam,
                                             string soDaiTheDangNhap)
        {
            if (pictureEdit == null || string.IsNullOrWhiteSpace(fileNameOrPath)) return false;

            string imagePath = ResolveGrossImagePath(fileNameOrPath, soTieuBan, soTieuBanTam, soDaiTheDangNhap);
            if (string.IsNullOrWhiteSpace(imagePath)) return false;

            try
            {
                using (System.IO.Stream stream = System.IO.File.Open(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
                using (System.Drawing.Image image = System.Drawing.Image.FromStream(stream))
                {
                    pictureEdit.Image = (System.Drawing.Image)image.Clone();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string ResolveGrossImagePath(string fileNameOrPath, string soTieuBan, string soTieuBanTam, string soDaiTheDangNhap)
        {
            if (string.IsNullOrWhiteSpace(fileNameOrPath)) return string.Empty;
            if (System.IO.Path.IsPathRooted(fileNameOrPath) && System.IO.File.Exists(fileNameOrPath)) return fileNameOrPath;

            string fileName = System.IO.Path.GetFileName(fileNameOrPath);
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;

            if (string.IsNullOrWhiteSpace(strPathHinh)) getPathStrHinh();
            if (string.IsNullOrWhiteSpace(sThuMucLuu))
                EnsureGrossImageStoragePathForReading();

            string[] candidateSo = new string[] { soDaiTheDangNhap, soTieuBan, soTieuBanTam, txtSoTieuBan.Text };
            HashSet<string> checkedSo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string rawSo in candidateSo)
            {
                string so = (rawSo ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(so) || !checkedSo.Add(so)) continue;
                if (!string.IsNullOrWhiteSpace(sThuMucLuu))
                {
                    string path = System.IO.Path.Combine(sThuMucLuu, "DT" + so, fileName);
                    if (System.IO.File.Exists(path)) return path;
                }
            }

            if (!string.IsNullOrWhiteSpace(sThuMucLuu))
            {
                string oldPath = System.IO.Path.Combine(sThuMucLuu, fileName);
                if (System.IO.File.Exists(oldPath)) return oldPath;
            }

            checkedSo.Clear();
            foreach (string rawSo in candidateSo)
            {
                string so = (rawSo ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(so) || !checkedSo.Add(so)) continue;

                if (!string.IsNullOrWhiteSpace(strPathHinh))
                {
                    string rootLegacyPath = System.IO.Path.Combine(strPathHinh, "DT" + so, fileName);
                    if (System.IO.File.Exists(rootLegacyPath)) return rootLegacyPath;
                }

                string localFolderPath = System.IO.Path.Combine(Application.StartupPath, "PictureTemp", "DT" + so, fileName);
                if (System.IO.File.Exists(localFolderPath)) return localFolderPath;
            }

            string localOldPath = System.IO.Path.Combine(Application.StartupPath, "PictureTemp", fileName);
            if (System.IO.File.Exists(localOldPath)) return localOldPath;

            return string.Empty;
        }

        private void ClearPictureEditImage(DevExpress.XtraEditors.PictureEdit pictureEdit)
        {
            try
            {
                System.Drawing.Image old = pictureEdit.Image;
                pictureEdit.Image = null;
                if (old != null) old.Dispose();
            }
            catch
            {
                pictureEdit.Image = null;
            }
        }

        private void LockMoTaDaiTheAfterSaveKetQuaGPB()
        {
            try
            {
                string soDaiThe = txtSoTieuBan.Text.Trim();
                string soTieuBanChinhThuc = txtSoTieuBan.Text.Trim();
                if (string.IsNullOrWhiteSpace(soDaiThe) || string.IsNullOrWhiteSpace(soTieuBanChinhThuc)) return;

                CnPKham();
                string nguoiSua = DTO.UserDTO.Name;
                if (string.IsNullOrWhiteSpace(nguoiSua)) nguoiSua = DTO.UserDTO.LoginName;

                // SP sẽ update SoTieuBan, TrangThaiSoTieuBan nếu đang 0 thì thành 2,
                // đồng thời khóa dữ liệu đại thể sau khi kết quả GPB đã lưu.
                BUS.KetQuaDaiTheBUS.LockAfterKetQuaGPB(soDaiThe, soTieuBanChinhThuc, nguoiSua, conpk);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Kết quả GPB đã lưu/cập nhật, nhưng lỗi khóa mô tả đại thể: " + ex.Message, "Thông báo");
            }
        }

        #endregion

        private void txtSoDaiiThe_EditValueChanged(object sender, EventArgs e)
        {
            // v4.18: Không còn load mô tả đại thể tại event này.
            // Việc load đại thể được thực hiện trong btngo_Click, sau khi xác định số tiêu bản chưa có kết quả GPB.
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

        

        private void EnsureGrossImageStoragePathForReading()
        {
            PrepareResultImageFolder(GetImageStorageDate());
        }

        private void SetGrossImageStoragePathForReading(DateTime imageDate)
        {
            PrepareResultImageFolder(imageDate == default(DateTime) ? DateTime.Today : imageDate);
        }

        private bool resultImageHooksInstalled;
        private bool resultImageFormClosed;
        private int resultImageUpdateDepth;
        private int resultMicroVersion, resultFirstEditVersion, resultSecondEditVersion;
        private bool resultMicroPending;
        private CancellationTokenSource resultMicroCancellation;
        private int resultGrossVersion, resultGrossFirstEditVersion, resultGrossSecondEditVersion;
        private bool resultGrossPending;
        private CancellationTokenSource resultGrossCancellation;

        private void InitializeBackgroundResultImages()
        {
            if (resultImageHooksInstalled) return;
            resultImageHooksInstalled = true;
            txtSoTieuBan.TextChanged += (sender, args) => InvalidateResultImageLoads();
            pic1.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultFirstEditVersion++; };
            pic2.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultSecondEditVersion++; };
            picDT1.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultGrossFirstEditVersion++; };
            picDT2.EditValueChanged += (sender, args) => { if (resultImageUpdateDepth == 0) resultGrossSecondEditVersion++; };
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
            resultGrossVersion++;
            resultGrossPending = false;
            if (resultGrossCancellation != null)
            {
                resultGrossCancellation.Cancel();
                resultGrossCancellation = null;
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
            if (resultMicroPending || resultGrossPending)
                throw new InvalidOperationException(
                    "Hình ảnh kết quả đang được tải từ thư mục lưu trữ. Vui lòng chờ tải xong rồi xem/in hoặc ký số.");
        }

        private void QueueResultGrossImages(ResultImageReadRequest request)
        {
            resultGrossVersion++;
            if (resultGrossCancellation != null) resultGrossCancellation.Cancel();
            resultGrossCancellation = null;
            resultGrossPending = false;
            if (resultImageFormClosed || IsDisposed || Disposing) return;
            request.Gross = true;
            request.LegacyGrossFile1 = hensu.PreFix_DT1 + "_" + hensu.LANGPB + "_" + request.Specimen + ".jpg";
            request.LegacyGrossFile2 = hensu.PreFix_DT2 + "_" + hensu.LANGPB + "_" + request.Specimen + ".jpg";
            // No selected print images in an existing gross case: stay empty without authenticating.
            if (request.HasGrossRecord && string.IsNullOrWhiteSpace(request.GrossFile1) &&
                string.IsNullOrWhiteSpace(request.GrossFile2)) return;
            var cancellation = new CancellationTokenSource();
            resultGrossCancellation = cancellation;
            resultGrossPending = true;
            CompleteResultGrossImagesAsync(request, resultGrossVersion,
                resultGrossFirstEditVersion, resultGrossSecondEditVersion, cancellation);
        }

        private async void CompleteResultGrossImagesAsync(ResultImageReadRequest request,
            int version, int firstEditVersion, int secondEditVersion, CancellationTokenSource cancellation)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                using (ResultImageReadResult images = await ResultImageReadService.ReadAsync(request, cancellation.Token))
                {
                    if (cancellation.IsCancellationRequested || version != resultGrossVersion ||
                        !IsCurrentResultImageRequest(request.Specimen)) return;
                    resultImageUpdateDepth++;
                    try
                    {
                        if (firstEditVersion == resultGrossFirstEditVersion)
                        {
                            var image = images.First;
                            images.First = null;
                            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(picDT1, image);
                        }
                        if (secondEditVersion == resultGrossSecondEditVersion)
                        {
                            var image = images.Second;
                            images.Second = null;
                            PathoSoft.Helpers.ImageHelper.ReplacePictureImage(picDT2, image);
                        }
                    }
                    finally { resultImageUpdateDepth--; }
                    LogBackgroundResultImages(request.Specimen, "gross", images, watch.ElapsedMilliseconds);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Logger.Warn("[RESULT-IMAGES] form=" + GetType().Name + "; specimen=" + request.Specimen +
                    "; stage=gross; errorType=" + ex.GetType().Name);
            }
            finally
            {
                if (version == resultGrossVersion)
                {
                    resultGrossPending = false;
                    if (ReferenceEquals(resultGrossCancellation, cancellation)) resultGrossCancellation = null;
                }
                cancellation.Dispose();
                request.Setting.WindowsPassword = null;
                request.Setting.WindowsUserName = null;
            }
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
