// File: PathoSoft/08.0.CauHinh/frm_Login.cs
// Version: v2026.10.19.9
// Updated: 2026-10-19
// Changes: End the startup message loop after a normal main close; retain sign-out and honor cancelled main closure without forced process exit.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using BUS;
using DTO;
using System.Diagnostics;
using System.Reflection;
using System.IO;
using System.Threading;
using System.Net;
using System.Net.Mail;
using System.Linq;
using System.Runtime.InteropServices;
using System.IO.Compression;
using DevExpress.Utils.Zip;

namespace PathoSoft
{
    public partial class frm_Login : DevExpress.XtraEditors.XtraForm
    {
        string _strArr = "";
        public frm_Login()
        {
            InitializeComponent();
        }
        public frm_Login(string strArr)
        {
            InitializeComponent();
            _strArr = strArr;
        }

        const int WM_NCHITTEST = 0x84;
        const int HTCLIENT = 0x1;
        const int HTCAPTION = 0x2;

        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            if (message.Msg == WM_NCHITTEST && (int)message.Result == HTCLIENT)
                message.Result = (IntPtr)HTCAPTION;
        }

        frmFromMain frm;
        private bool _isClosingLogin;

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                ClearLoginMessage();

                if (!KiemTra())
                {
                    return;
                }

                btnDangNhap.Enabled = false;
                Cursor = Cursors.WaitCursor;
                SetLoginStatus("Đang kiểm tra đăng nhập...", "Vui lòng chờ trong giây lát.", Color.DarkGoldenrod);

                string loginName = Convert.ToString(txtTenDN.Text).Trim();
                string password = Convert.ToString(txtMatKhau.Text);

                // Giữ logic mã hóa mật khẩu đang dùng ở màn hình cũ.
                // Nếu cột GPB_PQ_User.Passwork đang lưu mật khẩu dạng plain text thì đổi encryptedPassword = password.
                string encryptedPassword = Uit.it_Encryt.EncryptMD5(password, true);

                DataTable dt = LayThongTinDangNhap(loginName, encryptedPassword);

                if (dt.Rows.Count > 0)
                {
                    UserDTO.Id = Convert.ToString(dt.Rows[0]["Id"]);
                    UserDTO.LoginName = Convert.ToString(dt.Rows[0]["LoginName"]);
                    UserDTO.Name = Convert.ToString(dt.Rows[0]["Name"]);
                    UserDTO.MaDonVi = "D<";
                    UserDTO.TenDonVi = "Khoa Giải Phẫu Bệnh";
                    AppRuntimeContext.CurrentLoginName = UserDTO.LoginName;

                    SetLoginStatus("Đăng nhập thành công", "Xin chào " + UserDTO.Name + ".", Color.Green);

                    // Ẩn form đăng nhập
                    this.Hide();

                    // Kiểm tra nếu form main đã được khởi tạo
                    if (frm == null || frm.IsDisposed)
                    {
                        frm = new frmFromMain(null);
                        frm.SignOutEven += new frmFromMain.DlgSingOut(frm_SingOutEven);
                        frm.FormClosed += MainForm_FormClosed;
                    }

                    // Hiển thị form main
                    if (!frm.Visible)
                    {
                        frm.Show();
                    }
                    else
                    {
                        frm.BringToFront();
                    }
                }
                else
                {
                    SetLoginStatus("Đăng nhập thất bại", "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã ngưng hoạt động.", Color.DarkRed);
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                SetLoginStatus("Lỗi đăng nhập", "Không thể đăng nhập: " + ex.Message, Color.DarkRed);
                XtraMessageBox.Show("Đăng nhập không thành công.\n" + ex.Message, "Thông Báo");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDangNhap.Enabled = true;
            }
        }

        /// <summary>
        /// Đọc thông tin đăng nhập từ bảng phân quyền mới GPB_PQ_User.
        /// Sử dụng SqlCommand + Parameters để chống SQL Injection.
        /// </summary>
        private DataTable LayThongTinDangNhap(string loginName, string encryptedPassword)
        {
            DataTable dt = new DataTable();

            CnPKham();
            EnsureConnectionOpen();

            using (SqlCommand cmd = conpk.CreateCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"
                SELECT TOP (1)
                        UserID AS Id,
                        LoginName AS LoginName,
                        COALESCE(
                            NULLIF(LTRIM(RTRIM(FullName)), N''),
                            NULLIF(LTRIM(RTRIM(UserName)), N''),
                            LoginName
                        ) AS Name
                FROM dbo.GPB_PQ_User
                WHERE IsActive = 1
                    AND LoginName = @LoginName
                    AND Passwork = @Passwork;";

                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 255).Value = loginName;
                cmd.Parameters.Add("@Passwork", SqlDbType.VarChar, 255).Value = encryptedPassword;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private void EnsureConnectionOpen()
        {
            if (conpk == null)
            {
                CnPKham();
            }

            if (conpk.State == ConnectionState.Broken)
            {
                conpk.Close();
            }

            if (conpk.State != ConnectionState.Open)
            {
                conpk.Open();
            }
        }

        private void SetLoginStatus(string status, string message, Color color)
        {
            if (lblTrangThaiDangNhap != null)
            {
                lblTrangThaiDangNhap.Text = "Trạng thái: " + status;
                lblTrangThaiDangNhap.Appearance.ForeColor = color;
            }

            if (lblThongBao != null)
            {
                lblThongBao.Text = message;
                lblThongBao.Appearance.ForeColor = color;
            }

            // Giữ tương thích với label cũ nếu còn được dùng trong form.
            if (lbThongBao != null)
            {
                lbThongBao.Text = message;
                lbThongBao.Appearance.ForeColor = color;
            }
        }

        private void ClearLoginMessage()
        {
            if (lblThongBao != null)
            {
                lblThongBao.Text = string.Empty;
            }
            if (lbThongBao != null)
            {
                lbThongBao.Text = string.Empty;
            }
        }

        void frm_SingOutEven(object sender, object data)
        {
            int[] arrData = new int[2];
            arrData = (int[])data;
            switch ((int)arrData[0])
            {
                case hensu.OUT:
                    frmFromMain signedOutMain = frm;
                    frm = null;
                    if (signedOutMain != null && !signedOutMain.IsDisposed)
                    {
                        signedOutMain.SignOutEven -= new frmFromMain.DlgSingOut(frm_SingOutEven);
                        signedOutMain.FormClosed -= MainForm_FormClosed;
                        signedOutMain.Close();
                        signedOutMain.Dispose();
                    }
                    txtMatKhau.Text = string.Empty;
                    SetLoginStatus("Chưa đăng nhập", "Bạn đã đăng xuất. Vui lòng đăng nhập lại.", Color.DimGray);
                    this.Show();
                    txtTenDN.Focus();
                    break;
                default://defalt is exit
                    if ((int)arrData[1] == 1)
                    {
                        // Nếu yêu cầu thoát ứng dụng, đóng cả form login
                        this.Close();
                    }
                    break;
            }
        }

        private bool KiemTra()
        {
            if (string.IsNullOrWhiteSpace(Convert.ToString(txtTenDN.Text)))
            {
                txtTenDN.Focus();
                SetLoginStatus("Thiếu thông tin", "Chưa nhập tên đăng nhập.", Color.DarkRed);
                return false;
            }
            if (string.IsNullOrWhiteSpace(Convert.ToString(txtMatKhau.Text)))
            {
                txtMatKhau.Focus();
                SetLoginStatus("Thiếu thông tin", "Chưa nhập mật khẩu.", Color.DarkRed);
                return false;
            }
            return true;
        }

        private void frm_Login_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnDangNhap_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                SetLoginStatus("Lỗi đăng nhập", "Đăng nhập không thành công: " + ex.Message, Color.DarkRed);
                XtraMessageBox.Show("Đăng nhập không thành công \n"
                    + ex.Message.ToString(), "Thông Báo");
            }
        }

        public static string _strConnectPK;
        SqlConnection conpk;

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed || conpk.State == ConnectionState.Broken)
            {
                getConnectStringPK();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            try
            {
                CnPKham();
                SetLoginStatus("Chưa đăng nhập", "Vui lòng nhập tài khoản và mật khẩu.", Color.DimGray);
                txtTenDN.Focus();
            }
            catch (Exception ex)
            {
                SetLoginStatus("Lỗi kết nối", "Không thể kết nối dữ liệu: " + ex.Message, Color.DarkRed);
                XtraMessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void frm_Login_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // frm_Login is Application.Run's startup form; closing it ends the UI loop normally.
            Close();
        }

        private void frm_Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Main is already closed/accepted by OnFormClosing or by the application exit sequence.
            // Never re-enter main.Close/Dispose from FormClosed.
            frmFromMain main = frm;
            frm = null;
            if (main != null)
            {
                main.SignOutEven -= new frmFromMain.DlgSingOut(frm_SingOutEven);
                main.FormClosed -= MainForm_FormClosed;
            }
            SqlConnection connection = conpk;
            conpk = null;
            try
            {
                if (connection != null) connection.Dispose();
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Không giải phóng được kết nối khi đóng màn hình đăng nhập.", ex);
            }
            // Program.Main runs this form; no Environment.Exit or nested Application.Exit is needed.
        }

        private void btnDangNhap_Enter(object sender, EventArgs e)
        {
            btnDangNhap_Click(sender, e);
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmFromMain closedMain = sender as frmFromMain;
            if (closedMain == null) return;
            closedMain.FormClosed -= MainForm_FormClosed;
            closedMain.SignOutEven -= new frmFromMain.DlgSingOut(frm_SingOutEven);

            // Sign-out clears/detaches the old main before closing it; it must keep login alive.
            if (!ReferenceEquals(frm, closedMain)) return;
            frm = null;
            if (_isClosingLogin || IsDisposed || Disposing) return;
            // Application.Exit already closes every form and supports cancellation as one operation.
            if (e.CloseReason == CloseReason.ApplicationExitCall) return;

            // Clear the reference before closing login so its close handler cannot re-enter main.Close.
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || _isClosingLogin || e.CloseReason == CloseReason.ApplicationExitCall) return;

            // Also support a direct close request on the startup login while main is still open.
            _isClosingLogin = true;
            try
            {
                frmFromMain main = frm;
                if (main != null && !main.IsDisposed && !main.Disposing)
                {
                    main.Close();
                    if (!main.IsDisposed && !main.Disposing)
                        e.Cancel = true; // A child/main cancelled: retain the startup message loop.
                }
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                Infrastructure.Logger.Error("Không hoàn tất thao tác đóng ứng dụng.", ex);
            }
            finally
            {
                _isClosingLogin = false;
            }
        }
    }
}
