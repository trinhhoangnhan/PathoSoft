// Version: v2026.10.20.2
namespace PathoSoft
{
    partial class frmCauHinhAutoUpdate
    {
        private System.ComponentModel.IContainer components;
        private DevExpress.XtraLayout.LayoutControl layout;
        private DevExpress.XtraLayout.LayoutControlGroup root;
        private DevExpress.XtraEditors.CheckEdit chkEnabled;
        private DevExpress.XtraEditors.TextEdit txtSource;
        private DevExpress.XtraEditors.SimpleButton btnBrowse;
        private DevExpress.XtraEditors.TextEdit txtChannel;
        private DevExpress.XtraEditors.SpinEdit spinInterval;
        private DevExpress.XtraEditors.CheckEdit chkStartup;
        private DevExpress.XtraEditors.CheckEdit chkDownload;
        private DevExpress.XtraEditors.CheckEdit chkNext;
        private DevExpress.XtraEditors.CheckEdit chkWindows;
        private DevExpress.XtraEditors.TextEdit txtUser;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.SimpleButton btnTest;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layout = new DevExpress.XtraLayout.LayoutControl { Dock = System.Windows.Forms.DockStyle.Fill };
            root = new DevExpress.XtraLayout.LayoutControlGroup { EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True, GroupBordersVisible = false };
            layout.Root = root; SuspendLayout();
            chkEnabled = new DevExpress.XtraEditors.CheckEdit { Name = "chkEnabled" };
            chkEnabled.Properties.Caption = "Bật kiểm tra cập nhật";
            layout.Controls.Add(chkEnabled);
            root.AddItem("", chkEnabled).TextVisible = false;
            txtSource = new DevExpress.XtraEditors.TextEdit { Name = "txtSource" };
            layout.Controls.Add(txtSource);
            root.AddItem("Thư mục nguồn phát hành", txtSource).TextVisible = true;
            btnBrowse = new DevExpress.XtraEditors.SimpleButton { Name = "btnBrowse" };
            btnBrowse.Text = "Chọn thư mục";
            layout.Controls.Add(btnBrowse);
            root.AddItem("", btnBrowse).TextVisible = false;
            txtChannel = new DevExpress.XtraEditors.TextEdit { Name = "txtChannel" };
            txtChannel.Text = "stable";
            layout.Controls.Add(txtChannel);
            root.AddItem("Kênh phát hành", txtChannel).TextVisible = true;
            spinInterval = new DevExpress.XtraEditors.SpinEdit { Name = "spinInterval" };
            spinInterval.Properties.MinValue = 5;
            spinInterval.Properties.MaxValue = 1440;
            spinInterval.Properties.IsFloatValue = false;
            spinInterval.Value = 30;
            layout.Controls.Add(spinInterval);
            root.AddItem("Chu kỳ kiểm tra (phút)", spinInterval).TextVisible = true;
            chkStartup = new DevExpress.XtraEditors.CheckEdit { Name = "chkStartup" };
            chkStartup.Properties.Caption = "Kiểm tra nền khi mở main";
            layout.Controls.Add(chkStartup);
            root.AddItem("", chkStartup).TextVisible = false;
            chkDownload = new DevExpress.XtraEditors.CheckEdit { Name = "chkDownload" };
            chkDownload.Properties.Caption = "Tải trước bản cập nhật";
            layout.Controls.Add(chkDownload);
            root.AddItem("", chkDownload).TextVisible = false;
            chkNext = new DevExpress.XtraEditors.CheckEdit { Name = "chkNext" };
            chkNext.Properties.Caption = "Tự cài gói đã tải khi mở lần tiếp theo";
            layout.Controls.Add(chkNext);
            root.AddItem("", chkNext).TextVisible = false;
            chkWindows = new DevExpress.XtraEditors.CheckEdit { Name = "chkWindows" };
            chkWindows.Properties.Caption = "Dùng tài khoản Windows hiện tại";
            layout.Controls.Add(chkWindows);
            root.AddItem("", chkWindows).TextVisible = false;
            txtUser = new DevExpress.XtraEditors.TextEdit { Name = "txtUser" };
            layout.Controls.Add(txtUser);
            root.AddItem("Tài khoản nguồn (domain\\user)", txtUser).TextVisible = true;
            txtPassword = new DevExpress.XtraEditors.TextEdit { Name = "txtPassword" };
            txtPassword.Properties.UseSystemPasswordChar = true;
            layout.Controls.Add(txtPassword);
            root.AddItem("Mật khẩu mới (để trống giữ mật khẩu cũ)", txtPassword).TextVisible = true;
            btnTest = new DevExpress.XtraEditors.SimpleButton { Name = "btnTest" };
            btnTest.Text = "Kiểm tra nguồn";
            btnTest.Enabled = false;
            layout.Controls.Add(btnTest);
            root.AddItem("", btnTest).TextVisible = false;
            btnSave = new DevExpress.XtraEditors.SimpleButton { Name = "btnSave" };
            btnSave.Text = "Lưu cấu hình";
            btnSave.Enabled = false;
            layout.Controls.Add(btnSave);
            root.AddItem("", btnSave).TextVisible = false;
            Text = "Cấu hình AutoUpdate"; Name = "frmCauHinhAutoUpdate"; AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(980, 650); MinimumSize = new System.Drawing.Size(700, 540);
            Controls.Add(layout);
            Load += Form_Load;
            btnBrowse.Click += btnBrowse_Click;
            btnSave.Click += btnSave_Click;
            btnTest.Click += btnTest_Click;
            chkWindows.CheckedChanged += chkWindows_CheckedChanged;
            ResumeLayout(false);
        }
    }
}
