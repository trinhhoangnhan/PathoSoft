// Version: v2026.10.20.2
namespace PathoSoft
{
    partial class frmCapNhatPhanMem
    {
        private System.ComponentModel.IContainer components;
        private DevExpress.XtraLayout.LayoutControl layout;
        private DevExpress.XtraLayout.LayoutControlGroup root;
        private DevExpress.XtraEditors.MemoEdit memoStatus;
        private DevExpress.XtraEditors.SimpleButton btnCheck;
        private DevExpress.XtraEditors.SimpleButton btnDownload;
        private DevExpress.XtraEditors.SimpleButton btnInstall;
        private DevExpress.XtraEditors.SimpleButton btnLog;
        private DevExpress.XtraEditors.SimpleButton btnLater;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layout = new DevExpress.XtraLayout.LayoutControl { Dock = System.Windows.Forms.DockStyle.Fill };
            root = new DevExpress.XtraLayout.LayoutControlGroup { EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True, GroupBordersVisible = false };
            layout.Root = root; SuspendLayout();
            memoStatus = new DevExpress.XtraEditors.MemoEdit { Name = "memoStatus" };
            memoStatus.Properties.ReadOnly = true;
            layout.Controls.Add(memoStatus);
            root.AddItem("", memoStatus).TextVisible = false;
            btnCheck = new DevExpress.XtraEditors.SimpleButton { Name = "btnCheck" };
            btnCheck.Text = "Kiểm tra cập nhật";
            btnCheck.Enabled = false;
            layout.Controls.Add(btnCheck);
            root.AddItem("", btnCheck).TextVisible = false;
            btnDownload = new DevExpress.XtraEditors.SimpleButton { Name = "btnDownload" };
            btnDownload.Text = "Tải về";
            btnDownload.Enabled = false;
            layout.Controls.Add(btnDownload);
            root.AddItem("", btnDownload).TextVisible = false;
            btnInstall = new DevExpress.XtraEditors.SimpleButton { Name = "btnInstall" };
            btnInstall.Text = "Cập nhật và mở lại";
            btnInstall.Enabled = false;
            layout.Controls.Add(btnInstall);
            root.AddItem("", btnInstall).TextVisible = false;
            btnLog = new DevExpress.XtraEditors.SimpleButton { Name = "btnLog" };
            btnLog.Text = "Xem log";
            btnLog.Enabled = false;
            layout.Controls.Add(btnLog);
            root.AddItem("", btnLog).TextVisible = false;
            btnLater = new DevExpress.XtraEditors.SimpleButton { Name = "btnLater" };
            btnLater.Text = "Để sau";
            layout.Controls.Add(btnLater);
            root.AddItem("", btnLater).TextVisible = false;
            Text = "Cập nhật phần mềm"; Name = "frmCapNhatPhanMem"; AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(980, 650); MinimumSize = new System.Drawing.Size(700, 540);
            Controls.Add(layout);
            Load += Form_Load;
            FormClosed += Form_Closed;
            btnCheck.Click += btnCheck_Click;
            btnDownload.Click += btnDownload_Click;
            btnInstall.Click += btnInstall_Click;
            btnLog.Click += btnLog_Click;
            btnLater.Click += btnLater_Click;
            ResumeLayout(false);
        }
    }
}
