// File: PathoSoft/frmFormMain.cs
// Version: v2026.10.19.10
// Updated: 2026-10-19
// Changes: Start silent background image-share authentication at main load; cancel its lifecycle after accepted close while retaining v2026.10.19.9 shutdown handling.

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
        private bool _imageAuthenticationWarmupStarted;
        private System.Threading.CancellationTokenSource _imageAuthenticationWarmupCancellation;
        public frmFromMain()
        {
            InitializeComponent();
            _permissionService = new MainFormPermissionService();
        }
        public frmFromMain(UserDTO currentUser)
        {
            InitializeComponent();
            _permissionService = new MainFormPermissionService();
            
        }

        string connString = @"";
        SqlConnection sqlConnMain;
        public delegate void DlgSingOut(object sender, Object data);
        public event DlgSingOut SignOutEven;

        private void btnChupHinh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmChupHinh_DS>();
        }

        private void btnTiepNhan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTiepNhan>();
        }

        private void btnPAP_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmKQTeBaoPAP>();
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
                DataTable dt = DichVuConV2BUS.GetSummary(conpk);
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

            bool showSoMax = ActiveMdiChild == null &&
                !MdiChildren.Any(child => !child.IsDisposed && !child.Disposing && child.Visible);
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

        // Start once per main, without awaiting settings/SMB on the UI thread.
        // The service owns its GPB connection and primes the same cache used by children.
        private async void StartImageAuthenticationWarmup()
        {
            if (_imageAuthenticationWarmupStarted || IsDisposed || Disposing) return;
            _imageAuthenticationWarmupStarted = true;
            var cancellation = new System.Threading.CancellationTokenSource();
            _imageAuthenticationWarmupCancellation = cancellation;
            Disposed += MainImageAuthenticationDisposed;
            try
            {
                await Infrastructure.ImageStorageService.WarmUpAuthenticationAsync(cancellation.Token);
            }
            catch (OperationCanceledException)
            {
                // Accepted main close/sign-out: the service suppresses remaining steps.
            }
            catch (Exception)
            {
                // The service logs safe timing/error diagnostics. Authentication failure
                // must not interrupt main load; child image workers retain their retry path.
            }
            finally
            {
                if (ReferenceEquals(_imageAuthenticationWarmupCancellation, cancellation))
                    _imageAuthenticationWarmupCancellation = null;
                cancellation.Dispose();
            }
        }

        private void StopImageAuthenticationWarmup()
        {
            var cancellation = _imageAuthenticationWarmupCancellation;
            if (cancellation != null) cancellation.Cancel();
        }

        private void MainImageAuthenticationDisposed(object sender, EventArgs e)
        {
            StopImageAuthenticationWarmup();
        }

        private void frmFromMain_Load(object sender, EventArgs e)
        {
            StartImageAuthenticationWarmup();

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
                    this.Text = string.Concat("Phần mềm GPB ", dtsetting.Rows[0]["GiaTri"].ToString());
                }

            this.Text = this.Text + " | User: " + UserDTO.LoginName + " | Ver: " +
                System.Diagnostics.FileVersionInfo.GetVersionInfo(Application.ExecutablePath).FileVersion;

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
            OpenMdiForm<frm_MayIn>();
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
            OpenMdiForm<frm_VietTat>();
        }

        private void btnChupHinh2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmChupHinh_AF>();
        }

     
        private void btnNhapKQFNA_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmKetQuaFNA>();
        }

        private void btnKQGPB_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmKetQuaGPB>();
        }

        private void btnThuLaoKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoThuLao_GPB>();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoThuLaoXN>();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmUser>();
        }

        private void btnMatKhau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmDoiMatKhau>();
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
            // MDI child cancellation is propagated to this event by WinForms.
            // Do not call Environment.Exit, Application.Exit or Close again here.
            if (e.Cancel || _isSigningOut)
                return;

            // Allow the current close request to finish. The startup login owns application lifetime.
        }

        private void frmFromMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            StopImageAuthenticationWarmup();

            // This event is reached only after closing has been accepted.
            // The startup login's main-closed handler decides whether to end its message loop.
            SqlConnection[] connections = new[] { conpk, sqlConnMain };
            conpk = null;
            sqlConnMain = null;
            foreach (SqlConnection connection in connections.Where(item => item != null).Distinct())
            {
                try { connection.Dispose(); }
                catch (Exception ex)
                {
                    Infrastructure.Logger.Error("Không giải phóng được kết nối khi đóng màn hình chính.", ex);
                }
            }
        }

        private void btnThemBSCD_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_ThemBsCD>();
        }

        private void btnThemDVGui_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_ThemDVGui>();
        }

        private void barBCThuLaoTheoDVGuiMau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoThuLao_GPB_DVGuiMau>();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoThuLao_GPB_BSTH>();
        }

        private void btnTKThuLaoBSCD_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoThuLao_GPB_BSCD>();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_ThemDVu>();
        }

        private void barGiaDVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_GiaDVu>(); 
        }

        private void barLoaiDichVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmLoaiDichVuV2>();
        }

        private void barPhanLoaiDichVu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmDichVuConV2>();
        }

        private void barSoMax_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmSoMax>();
        }

        private void OpenMdiForm<T>() where T : Form, new()
        {
            Form existing = MdiTabService.FindOpenForm(this, typeof(T));
            if (existing != null)
            {
                MdiTabService.Activate(existing);
                return;
            }

            T form = new T();
            try
            {
                grbSoMax.Visible = false;
                if (MdiTabService.IsResultForm(form))
                    MdiTabService.PrepareResult(form, this, string.Empty);
                else
                    form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.FormClosed += RefreshSoMaxAfterChildClosed;
                form.Show();
            }
            catch
            {
                form.Dispose();
                UpdateSoMaxVisibility();
                throw;
            }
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
            OpenMdiForm<frm_ThemPPMo>();
        }

        private void barXemLogKySo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try { OpenMdiForm<frmXemLogKySo>(); }
            catch (Exception ex) { ShowError("Mở log ký số", ex); }
        }

        private void barXemLog_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<LogHistoryForm>();
        }

        private void barADDSaler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_ThemNVSale>();
        }

        private void barDMHoaChat_VatTu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmHC_DanhMucHangHoa>();
        }

        private void barDVT_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_HC_DanhMucDonViTinh>();
        }

        private void barTyLeQuyDoi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //frmHC_DMDVT_QuyDoi frm = new frmHC_DMDVT_QuyDoi();
            //frm.Show();
        }

        private void barNCC_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_HC_DanhMucNCC>();
        }

        private void barPPThanhToan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barPR_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
        }

        private void bbiChupHinhV2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmChupHinh_DSV2>();
        }

        private void bbtPhieuDatHang_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_HC_PhieuDatHang>();
        }

        private void barScanKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmScanfileKQ>(); 
        }

        private void barToupCam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<FrmChupHinhToupCam>(); 
        }

        private void barTheodoiLam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTheoDoiLame>();
        }

        private void barSettingTGTKQ_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_Setting_ThoiGianTraKQ>();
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
            OpenMdiForm<frm_HC_NhapKho>();
        }

        private void bbiXuatKho_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_HC_XuatKho>();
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
            OpenMdiForm<frm_HC_XemTonKho>();
        }

        private void bbiTech_1_MoTaDaiThe_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                // grbSoMax thuộc frmFromMain nên phải ẩn trước khi mở MDI child,
                // nếu không control này có thể phủ lên màn hình Đại thể.
                grbSoMax.Visible = false;

                OpenMdiForm<frmTech_1_MoTaDaiThe>();
            }
            catch
            {
                UpdateSoMaxVisibility();
                throw;
            }
        }

        private void Tech_2_XuLyMo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTech_2_XuLyMo>();
        }

        private void bbiTech_3_DucMau_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTech_3_DucMau>();
        }

        private void bbiTech_4_CatLoc_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTech_4_CatLoc>();
        }

        private void bbiTech_5_Nhuom_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTech_5_Nhuom>();
        }

        private void bbiTech_BC_CheckPoint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmTech_BC_CheckPoint>();
        }

        private void bbiBCNVSale_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frmBaoCaoTheoNVSaley>();
        }

        private void barDM_NSX_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            OpenMdiForm<frm_HC_DanhMucNSX>();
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
                OpenMdiForm<FrmSoftwareFunction>();
            }
            catch (Exception ex)
            {
                ShowError("Đồng bộ menu", ex);
            }
        }

        internal void RefreshMenuPermissions()
        {
            _permissionService.ApplyUserFunctionPermissionFromDb(ribbonControl1, null);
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
                OpenMdiForm<frmTimKiemKQTiepNhan>();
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
                OpenMdiForm<frmDashboardLab>();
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
            OpenMdiForm<frm_HC_PhieuDeXuat>();
        }

        private void barTempDaiThe_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }
    }
}
