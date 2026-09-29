namespace PathoSoft
{
    partial class frmCauHinhLuuTruHinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupStorage = new DevExpress.XtraEditors.GroupControl();
            this.lblFolderPath = new DevExpress.XtraEditors.LabelControl();
            this.txtFolderPath = new DevExpress.XtraEditors.TextEdit();
            this.lblWindowsUser = new DevExpress.XtraEditors.LabelControl();
            this.txtWindowsUser = new DevExpress.XtraEditors.TextEdit();
            this.lblWindowsPassword = new DevExpress.XtraEditors.LabelControl();
            this.txtWindowsPassword = new DevExpress.XtraEditors.TextEdit();
            this.lblCauTruc = new DevExpress.XtraEditors.LabelControl();
            this.lblTrangThai = new DevExpress.XtraEditors.LabelControl();
            this.btnKiemTra = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupStorage)).BeginInit();
            this.groupStorage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolderPath.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsPassword.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupStorage
            // 
            this.groupStorage.Controls.Add(this.lblFolderPath);
            this.groupStorage.Controls.Add(this.txtFolderPath);
            this.groupStorage.Controls.Add(this.lblWindowsUser);
            this.groupStorage.Controls.Add(this.txtWindowsUser);
            this.groupStorage.Controls.Add(this.lblWindowsPassword);
            this.groupStorage.Controls.Add(this.txtWindowsPassword);
            this.groupStorage.Controls.Add(this.lblCauTruc);
            this.groupStorage.Location = new System.Drawing.Point(16, 16);
            this.groupStorage.Name = "groupStorage";
            this.groupStorage.Size = new System.Drawing.Size(718, 217);
            this.groupStorage.TabIndex = 0;
            this.groupStorage.Text = "Thư mục lưu trữ hình GPB";
            // 
            // lblFolderPath
            // 
            this.lblFolderPath.Location = new System.Drawing.Point(24, 49);
            this.lblFolderPath.Name = "lblFolderPath";
            this.lblFolderPath.Size = new System.Drawing.Size(99, 16);
            this.lblFolderPath.TabIndex = 0;
            this.lblFolderPath.Text = "Thư mục gốc:";
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.Location = new System.Drawing.Point(173, 45);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.Size = new System.Drawing.Size(515, 22);
            this.txtFolderPath.TabIndex = 1;
            // 
            // lblWindowsUser
            // 
            this.lblWindowsUser.Location = new System.Drawing.Point(24, 91);
            this.lblWindowsUser.Name = "lblWindowsUser";
            this.lblWindowsUser.Size = new System.Drawing.Size(128, 16);
            this.lblWindowsUser.TabIndex = 2;
            this.lblWindowsUser.Text = "Tài khoản Windows:";
            // 
            // txtWindowsUser
            // 
            this.txtWindowsUser.Location = new System.Drawing.Point(173, 87);
            this.txtWindowsUser.Name = "txtWindowsUser";
            this.txtWindowsUser.Size = new System.Drawing.Size(515, 22);
            this.txtWindowsUser.TabIndex = 3;
            // 
            // lblWindowsPassword
            // 
            this.lblWindowsPassword.Location = new System.Drawing.Point(24, 133);
            this.lblWindowsPassword.Name = "lblWindowsPassword";
            this.lblWindowsPassword.Size = new System.Drawing.Size(67, 16);
            this.lblWindowsPassword.TabIndex = 4;
            this.lblWindowsPassword.Text = "Mật khẩu:";
            // 
            // txtWindowsPassword
            // 
            this.txtWindowsPassword.Location = new System.Drawing.Point(173, 129);
            this.txtWindowsPassword.Name = "txtWindowsPassword";
            this.txtWindowsPassword.Properties.UseSystemPasswordChar = true;
            this.txtWindowsPassword.Size = new System.Drawing.Size(515, 22);
            this.txtWindowsPassword.TabIndex = 5;
            // 
            // lblCauTruc
            // 
            this.lblCauTruc.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblCauTruc.Appearance.Options.UseForeColor = true;
            this.lblCauTruc.Location = new System.Drawing.Point(173, 174);
            this.lblCauTruc.Name = "lblCauTruc";
            this.lblCauTruc.Size = new System.Drawing.Size(360, 16);
            this.lblCauTruc.TabIndex = 6;
            this.lblCauTruc.Text = @"Cấu trúc lưu: {thư mục gốc}\yyyy\yyMM\{tên file}";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Appearance.Options.UseTextOptions = true;
            this.lblTrangThai.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTrangThai.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTrangThai.Location = new System.Drawing.Point(20, 245);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(710, 42);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "Trạng thái cấu hình lưu trữ hình";
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.Location = new System.Drawing.Point(20, 302);
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new System.Drawing.Size(150, 36);
            this.btnKiemTra.TabIndex = 2;
            this.btnKiemTra.Text = "Kiểm tra kết nối";
            this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(184, 302);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(150, 36);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu và áp dụng";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.Location = new System.Drawing.Point(348, 302);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new System.Drawing.Size(150, 36);
            this.btnTaiLai.TabIndex = 4;
            this.btnTaiLai.Text = "Tải lại từ DB";
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            // 
            // btnDong
            // 
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(512, 302);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(218, 36);
            this.btnDong.TabIndex = 5;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmCauHinhLuuTruHinh
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(750, 360);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnTaiLai);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.groupStorage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhLuuTruHinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấu hình lưu trữ hình";
            this.Load += new System.EventHandler(this.frmCauHinhLuuTruHinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupStorage)).EndInit();
            this.groupStorage.ResumeLayout(false);
            this.groupStorage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolderPath.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsPassword.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupStorage;
        private DevExpress.XtraEditors.LabelControl lblFolderPath;
        private DevExpress.XtraEditors.TextEdit txtFolderPath;
        private DevExpress.XtraEditors.LabelControl lblWindowsUser;
        private DevExpress.XtraEditors.TextEdit txtWindowsUser;
        private DevExpress.XtraEditors.LabelControl lblWindowsPassword;
        private DevExpress.XtraEditors.TextEdit txtWindowsPassword;
        private DevExpress.XtraEditors.LabelControl lblCauTruc;
        private DevExpress.XtraEditors.LabelControl lblTrangThai;
        private DevExpress.XtraEditors.SimpleButton btnKiemTra;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnTaiLai;
        private DevExpress.XtraEditors.SimpleButton btnDong;
    }
}
