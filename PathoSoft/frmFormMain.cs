// File: PathoSoft/frmFormMain.cs
// Version: v2026.10.14.18
// Updated: 2026-10-14
// Changes: Open the independent admin signing-user mapping screen from its own menu item.

using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PathoSoft
{

    
   
    public partial class frmFromMain : XtraForm
    {
        private readonly MainFormPermissionService _permissionService;
        private bool _isSigningOut;
        public frmFromMain()
        {
            InitializeComponent();
            _permissionService = new MainFormPermissionService();
            this.MdiChildActivate += frmFromMain_MdiChildActivate;
        }
        public frmFromMain(UserDTO currentUser)
        {
            InitializeComponent();
            _permissionService = new MainFormPermissionService();
            this.MdiChildActivate += frmFromMain_MdiChildActivate;
            
        }

        string connString = @"";
        SqlConnection sqlConnMain;
        public delegate void DlgSingOut(object sender, Object data);
        public event DlgSingOut SignOutEven;

        private void btnChupHinh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmChupHinh_DS frm = new frmChupHinh_DS();
            frm.Show();
        }

        private void btnTiepNhan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTiepNhan frm = new frmTiepNhan();
            frm.FormClosed += RefreshSoMaxAfterChildClosed;
            frm.Show();
        }

        private void btnPAP_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKQTeBaoPAP frm = new frmKQTeBaoPAP();
            frm.Show();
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
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }



        /// <summary>
        /// Hiển thị danh sách số tiếp theo từ GPB_SOMAX vào grbSoMax.
        /// Dữ liệu lấy qua BUS để giữ đúng mô hình UI -> BUS -> DAO.
        /// </summary>
        private void LoadDanhSachSoMax()
        {
            try
            {
                CnPKham();
                DataTable dt = TTXacNhanBUS.GetDanhSachSoTiepTheo(conpk);
                grdSoMaxSummary.DataSource = dt;
                grbSoMax.Text = dt == null || dt.Rows.Count == 0
                    ? "SỐ TIÊU BẢN TIẾP THEO - CHƯA CÓ DỮ LIỆU"
                    : "SỐ TIÊU BẢN TIẾP THEO";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Không tải được danh sách GPB_SOMAX: " + ex.Message);
                grdSoMaxSummary.DataSource = null;
                grbSoMax.Text = "SỐ TIÊU BẢN TIẾP THEO - KHÔNG TẢI ĐƯỢC DỮ LIỆU";
            }
        }

        /// <summary>
        /// Chỉ hiển thị grbSoMax khi đang ở màn hình chính.
        /// Khi có MDI child (ví dụ màn hình Đại thể) thì ẩn để không phủ lên form con.
        /// </summary>
        private void UpdateSoMaxVisibility()
        {
            if (grbSoMax == null)
                return;

            bool showSoMax = this.ActiveMdiChild == null;
            grbSoMax.Visible = showSoMax;

            if (showSoMax)
            {
                grbSoMax.BringToFront();
            }
        }

        private void frmFromMain_MdiChildActivate(object sender, EventArgs e)
        {
            UpdateSoMaxVisibility();

            // Khi đóng MDI child và quay lại màn hình chính, cập nhật lại số mới nhất.
            if (this.ActiveMdiChild == null)
            {
                LoadDanhSachSoMax();
            }
        }

        /// <summary>
        /// Sau khi đóng màn hình Tiếp nhận/Đã tiếp nhận, tải lại số max
        /// để frmFromMain luôn hiển thị số tiếp theo mới nhất.
        /// </summary>
        private void RefreshSoMaxAfterChildClosed(object sender, FormClosedEventArgs e)
        {
            if (this.ActiveMdiChild == null)
            {
                LoadDanhSachSoMax();
                UpdateSoMaxVisibility();
            }
        }

        private void frmFromMain_Load(object sender, EventArgs e)
        {
            getConnectStringPK();
            CnPKham();
            DataTable dtsetting = new DataTable();
            dtsetting = GetThongTinSearchBUS.GetURLHinh("GBP_BieuNgu", conpk);

            setAPPVer(conpk);

            // Hiển thị số tiêu bản tiếp theo ngay khi mở màn hình chính.
            LoadDanhSachSoMax();
            UpdateSoMaxVisibility();

            conpk.Close();
            
            if(dtsetting !=null)
                if (dtsetting.Rows.Count >0)
                {
                    string ExecutablePath = Application.ExecutablePath.ToString();

                    FileInfo oFileInfo = new FileInfo(ExecutablePath);
                    string sFileInfo = " Ver: " + oFileInfo.LastWriteTime.ToString("dd/MM/yyy HH:mm");
                    //lblInfor.Text =string.Concat("Bạn đang đăng nhập tại phòng khám: \n", dtsetting.Rows[0]["GiaTri"].ToString());
                    this.Text = string.Concat("Phần mềm GPB ", dtsetting.Rows[0]["GiaTri"].ToString(), sFileInfo);
                }

            _permissionService.ApplyUserFunctionPermissionFromDb(ribbonControl1, null);
            barDangXuat.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            groupNguoiDung.Visible = true;
            pageHeThong.Visible = true;
        }

        private void setAPPVer(SqlConnection conpk)
        {
            string ExecutablePath = Application.ExecutablePath.ToString();

            FileInfo oFileInfo = new FileInfo(ExecutablePath);
            //lblInfo.Text = "Ver: " + oFileInfo.LastWriteTime.ToString("dd/MM/yyy HH:mm");

            using (SqlCommand cmd = new SqlCommand("EXEC sp_set_session_context @key, @value", conpk))
            {
                cmd.Parameters.AddWithValue("@key", "AppVersion");
                cmd.Parameters.AddWithValue("@value", oFileInfo.LastWriteTime.ToString("dd/MM/yyy HH:mm")); // hoặc đọc từ file cấu hình
                cmd.ExecuteNonQuery();
            }
        }

        private void frmMayIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_MayIn frm = new frm_MayIn();
            frm.Show();
        }

        private void barCauHinhKetNoiHIS_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmCauHinhKetNoiHIS frm = new frmCauHinhKetNoiHIS())
            {
                frm.ShowDialog(this);
            }
        }

        private void barCauHinhMappingKySo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                using (frmCauHinhMappingKySo frm = new frmCauHinhMappingKySo())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError("Mở cấu hình mapping ký số", ex);
            }
        }

        private void barCauHinhKySo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmCauHinhKySo frm = new frmCauHinhKySo())
            {
                frm.ShowDialog(this);
            }
        }

        private void barCauHinhLuuTruHinh_ItemClick(object sender,
            DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmCauHinhLuuTruHinh frm = new frmCauHinhLuuTruHinh())
            {
                frm.ShowDialog(this);
            }
        }

        private void barNhanVienGPB_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmNhanVienGPB frm = new frmNhanVienGPB())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnVietTat_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_VietTat frm = new frm_VietTat();
            frm.Show();
        }

        private void btnChupHinh2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmChupHinh_AF frm = new frmChupHinh_AF();
            frm.Show();
        }

     
        private void btnNhapKQFNA_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKetQuaFNA frm = new frmKetQuaFNA();
            frm.Show();
        }

        private void btnKQGPB_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmKetQuaGPB frm = new frmKetQuaGPB();
            frm.Show();
        }

        private void btnThuLaoKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLao_GPB frm = new frmBaoCaoThuLao_GPB();
            
            frm.Show();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLaoXN frm = new frmBaoCaoThuLaoXN();
            frm.Show();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmUser frm = new frmUser();
            frm.Show();
        }

        private void btnMatKhau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau();
            frm.Show();
        }

        private void barDangXuat_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (XtraMessageBox.Show(
                    "Bạn có chắc chắn muốn đăng xuất và quay lại màn hình đăng nhập?",
                    "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _isSigningOut = true;
            Form[] openedForms = Application.OpenForms.Cast<Form>().ToArray();
            foreach (Form openedForm in openedForms)
            {
                if (!ReferenceEquals(openedForm, this) && !(openedForm is frm_Login))
                {
                    openedForm.Close();
                }
            }

            bool hasFormNotClosed = Application.OpenForms.Cast<Form>().Any(
                openedForm => !ReferenceEquals(openedForm, this) &&
                    !(openedForm is frm_Login));
            if (hasFormNotClosed)
            {
                _isSigningOut = false;
                XtraMessageBox.Show(
                    "Còn màn hình chưa đóng nên chưa thể đăng xuất.",
                    "Đăng xuất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            UserDTO.Id = null;
            UserDTO.Name = null;
            UserDTO.LoginName = null;
            UserDTO.MaDonVi = null;
            UserDTO.TenDonVi = null;
            AppRuntimeContext.CurrentLoginName = null;

            DlgSingOut signOutHandler = SignOutEven;
            if (signOutHandler != null)
            {
                signOutHandler(this, new[] { hensu.OUT, 0 });
                return;
            }

            Hide();
            new frm_Login().Show();
            Close();
        }

        private void frmFromMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isSigningOut)
            {
                return;
            }

            Environment.Exit(0);
        }

        private void frmFromMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isSigningOut)
            {
                Environment.Exit(0);
            }
        }

        private void btnThemBSCD_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemBsCD frm = new frm_ThemBsCD();
            frm.Show();
        }

        private void btnThemDVGui_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemDVGui frm = new frm_ThemDVGui();
            frm.Show();
        }

        private void barBCThuLaoTheoDVGuiMau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLao_GPB_DVGuiMau frm = new frmBaoCaoThuLao_GPB_DVGuiMau();

            frm.Show();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLao_GPB_BSTH frm = new frmBaoCaoThuLao_GPB_BSTH();

            frm.Show();
        }

        private void btnTKThuLaoBSCD_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoThuLao_GPB_BSCD frm = new frmBaoCaoThuLao_GPB_BSCD();

            frm.Show();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemDVu frm = new frm_ThemDVu();

            frm.Show();
        }

        private void barGiaDVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_GiaDVu frm  = new frm_GiaDVu();

            frm.Show(); 
        }

        private void barLoaiDichVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            new frmLoaiDichVu().ShowDialog(this);
            LoadDanhSachSoMax();
        }

        private void barPhanLoaiDichVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            new frmPhanLoaiDichVu().ShowDialog(this);
        }

        private void barSoMax_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            new frmSoMax().ShowDialog(this);
            LoadDanhSachSoMax();
        }

        private void barNoiThucHien_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmDanhMucTiepNhan frm = new frmDanhMucTiepNhan(
                LoaiDanhMucTiepNhan.NoiThucHien))
            {
                frm.ShowDialog(this);
            }
        }

        private void barKichThuocMau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (frmDanhMucTiepNhan frm = new frmDanhMucTiepNhan(
                LoaiDanhMucTiepNhan.KichThuocMau))
            {
                frm.ShowDialog(this);
            }
        }

        private void barThemPPMo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemPPMo frm = new frm_ThemPPMo();

            frm.Show();
        }

        private void barXemLog_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogHistoryForm frm = new LogHistoryForm();
            frm.Show();
        }

        private void barADDSaler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_ThemNVSale frm = new frm_ThemNVSale();
            frm.Show();
        }

        private void barDMHoaChat_VatTu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmHC_DanhMucHangHoa frm = new frmHC_DanhMucHangHoa();
            frm.Show();
        }

        private void barDVT_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_DanhMucDonViTinh frm = new frm_HC_DanhMucDonViTinh();
            frm.Show();
        }

        private void barTyLeQuyDoi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //frmHC_DMDVT_QuyDoi frm = new frmHC_DMDVT_QuyDoi();
            //frm.Show();
        }

        private void barNCC_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_DanhMucNCC frm = new frm_HC_DanhMucNCC();
            frm.Show();
        }

        private void barPPThanhToan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barPR_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
        }

        private void bbiChupHinhV2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmChupHinh_DSV2 frm = new frmChupHinh_DSV2();
            frm.Show();
        }

        private void bbtPhieuDatHang_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_PhieuDatHang frm = new frm_HC_PhieuDatHang();
            frm.Show();
        }

        private void barScanKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmScanfileKQ frm = new frmScanfileKQ();    
            frm.Show(); 
        }

        private void barToupCam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FrmChupHinhToupCam frm = new FrmChupHinhToupCam();  
            frm.Show(); 
        }

        private void barTheodoiLam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTheoDoiLame frm = new frmTheoDoiLame();
            frm.Show();
        }

        private void barSettingTGTKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Setting_ThoiGianTraKQ frm = new frm_Setting_ThoiGianTraKQ();    
            frm.Show();
        }

        private void barDMTyLeQuyDoi_Lot_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barHeSoQuyChuan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiThanhToan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiHoaDon_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiCongNo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiDinhMuc_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiNhapKho_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_NhapKho frm = new frm_HC_NhapKho();
            frm.Show();
        }

        private void bbiXuatKho_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_XuatKho frm = new frm_HC_XuatKho();
            frm.Show();
        }

        private void bbiKiemKe_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiChotKy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiTheKho_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void bbiXemTon_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_XemTonKho frm = new frm_HC_XemTonKho();
            frm.Show();
        }

        private void bbiTech_1_MoTaDaiThe_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                // grbSoMax thuộc frmFromMain nên phải ẩn trước khi mở MDI child,
                // nếu không control này có thể phủ lên màn hình Đại thể.
                grbSoMax.Visible = false;

                frmTech_1_MoTaDaiThe frm = new frmTech_1_MoTaDaiThe();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Show();
            }
            catch
            {
                UpdateSoMaxVisibility();
                throw;
            }
        }

        private void Tech_2_XuLyMo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTech_2_XuLyMo frm = new frmTech_2_XuLyMo();
            frm.Show();
        }

        private void bbiTech_3_DucMau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTech_3_DucMau frm = new frmTech_3_DucMau();
            frm.Show();
        }

        private void bbiTech_4_CatLoc_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTech_4_CatLoc frm = new frmTech_4_CatLoc();
            frm.Show();
        }

        private void bbiTech_5_Nhuom_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTech_5_Nhuom frm = new frmTech_5_Nhuom();
            frm.Show();
        }

        private void bbiTech_BC_CheckPoint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTech_BC_CheckPoint frm = new frmTech_BC_CheckPoint();    
            frm.Show();
        }

        private void bbiBCNVSale_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmBaoCaoTheoNVSaley frm = new frmBaoCaoTheoNVSaley();
            frm.Show();
        }

        private void barDM_NSX_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_DanhMucNSX frm = new frm_HC_DanhMucNSX();  
            frm.Show();
        }

        private void btnPhanQuyen_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                using (FrmUserPermission frm = new FrmUserPermission())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError("Mở màn hình phân quyền", ex);
            }
        }

        private void btnSyncMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                using (FrmSoftwareFunction frm = new FrmSoftwareFunction())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError("Đồng bộ menu", ex);
            }
        }

        private void btnSyncAction_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                using (FrmFunctionAction frm = new FrmFunctionAction())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError("Đồng bộ action", ex);
            }
        }

        private void btnCopyQuyen_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                using (FrmCopyUserPermission frm = new FrmCopyUserPermission())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowError("Mở màn hình copy quyền", ex);
            }
        }

        private void barTimKiemKetQua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                frmTimKiemKQTiepNhan frm = new frmTimKiemKQTiepNhan();
                frm.Show();
            }
            catch (Exception ex)
            {
                ShowError("Mở Tìm kiếm KQ / tiếp nhận", ex);
            }
        }

        private void barDashboardLab_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                frmDashboardLab frm = new frmDashboardLab();
                frm.Show();
            }
            catch (Exception ex)
            {
                ShowError("Mở Dashboard LAB", ex);
            }
        }

        private void ShowError(string actionName, Exception ex)
        {
            XtraMessageBox.Show(this,
                string.Format("{0} lỗi: {1}", actionName, ex.Message),
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void bar_HC_PhieuDeXuat_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_HC_PhieuDeXuat frm = new frm_HC_PhieuDeXuat();
            frm.Show();
        }

        private void barTempDaiThe_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }
    }
}
