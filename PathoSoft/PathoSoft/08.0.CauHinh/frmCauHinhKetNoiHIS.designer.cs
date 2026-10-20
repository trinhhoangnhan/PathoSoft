// File: PathoSoft/08.0.CauHinh/frmCauHinhKetNoiHIS.designer.cs
// Version: v2026.10.17.40
// Updated: 2026-10-17
// Changes: Add a DevExpress HIS/GPB selector while preserving the existing SQL fields and actions.

namespace PathoSoft
{
    partial class frmCauHinhKetNoiHIS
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
            this.radKetNoi = new DevExpress.XtraEditors.RadioGroup();
            this.groupConnection = new DevExpress.XtraEditors.GroupControl();
            this.lblServer = new DevExpress.XtraEditors.LabelControl();
            this.txtServer = new DevExpress.XtraEditors.TextEdit();
            this.lblDatabase = new DevExpress.XtraEditors.LabelControl();
            this.txtDatabase = new DevExpress.XtraEditors.TextEdit();
            this.chkWindowsAuthentication = new DevExpress.XtraEditors.CheckEdit();
            this.lblUserName = new DevExpress.XtraEditors.LabelControl();
            this.txtUserName = new DevExpress.XtraEditors.TextEdit();
            this.lblPassword = new DevExpress.XtraEditors.LabelControl();
            this.txtPassword = new DevExpress.XtraEditors.TextEdit();
            this.chkEncrypt = new DevExpress.XtraEditors.CheckEdit();
            this.chkTrustServerCertificate = new DevExpress.XtraEditors.CheckEdit();
            this.lblConnectTimeout = new DevExpress.XtraEditors.LabelControl();
            this.txtConnectTimeout = new DevExpress.XtraEditors.TextEdit();
            this.lblSeconds = new DevExpress.XtraEditors.LabelControl();
            this.lblTrangThai = new DevExpress.XtraEditors.LabelControl();
            this.btnKiemTraKetNoi = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.radKetNoi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupConnection)).BeginInit();
            this.groupConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtServer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDatabase.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkWindowsAuthentication.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkEncrypt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrustServerCertificate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtConnectTimeout.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // radKetNoi
            //
            this.radKetNoi.EditValue = "ConnectHIS";
            this.radKetNoi.Location = new System.Drawing.Point(16, 14);
            this.radKetNoi.Name = "radKetNoi";
            this.radKetNoi.Properties.Columns = 2;
            this.radKetNoi.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                new DevExpress.XtraEditors.Controls.RadioGroupItem("ConnectHIS", "Kết nối HIS"),
                new DevExpress.XtraEditors.Controls.RadioGroupItem("ConnectPhkham", "Kết nối GPB")});
            this.radKetNoi.Size = new System.Drawing.Size(628, 42);
            this.radKetNoi.TabIndex = 0;
            this.radKetNoi.EditValueChanged += new System.EventHandler(this.radKetNoi_EditValueChanged);
            // 
            // groupConnection
            // 
            this.groupConnection.Controls.Add(this.lblServer);
            this.groupConnection.Controls.Add(this.txtServer);
            this.groupConnection.Controls.Add(this.lblDatabase);
            this.groupConnection.Controls.Add(this.txtDatabase);
            this.groupConnection.Controls.Add(this.chkWindowsAuthentication);
            this.groupConnection.Controls.Add(this.lblUserName);
            this.groupConnection.Controls.Add(this.txtUserName);
            this.groupConnection.Controls.Add(this.lblPassword);
            this.groupConnection.Controls.Add(this.txtPassword);
            this.groupConnection.Controls.Add(this.chkEncrypt);
            this.groupConnection.Controls.Add(this.chkTrustServerCertificate);
            this.groupConnection.Controls.Add(this.lblConnectTimeout);
            this.groupConnection.Controls.Add(this.txtConnectTimeout);
            this.groupConnection.Controls.Add(this.lblSeconds);
            this.groupConnection.Location = new System.Drawing.Point(16, 70);
            this.groupConnection.Name = "groupConnection";
            this.groupConnection.Size = new System.Drawing.Size(628, 325);
            this.groupConnection.TabIndex = 1;
            this.groupConnection.Text = "Thông tin SQL Server HIS";
            // 
            // lblServer
            // 
            this.lblServer.Location = new System.Drawing.Point(28, 48);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(87, 16);
            this.lblServer.TabIndex = 0;
            this.lblServer.Text = "Máy chủ HIS:";
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(170, 44);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(425, 22);
            this.txtServer.TabIndex = 1;
            // 
            // lblDatabase
            // 
            this.lblDatabase.Location = new System.Drawing.Point(28, 88);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(88, 16);
            this.lblDatabase.TabIndex = 2;
            this.lblDatabase.Text = "Database HIS:";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(170, 84);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(425, 22);
            this.txtDatabase.TabIndex = 3;
            // 
            // chkWindowsAuthentication
            // 
            this.chkWindowsAuthentication.Location = new System.Drawing.Point(168, 121);
            this.chkWindowsAuthentication.Name = "chkWindowsAuthentication";
            this.chkWindowsAuthentication.Properties.Caption = "Dùng Windows Authentication";
            this.chkWindowsAuthentication.Size = new System.Drawing.Size(240, 24);
            this.chkWindowsAuthentication.TabIndex = 4;
            this.chkWindowsAuthentication.CheckedChanged += new System.EventHandler(this.chkWindowsAuthentication_CheckedChanged);
            // 
            // lblUserName
            // 
            this.lblUserName.Location = new System.Drawing.Point(28, 164);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(108, 16);
            this.lblUserName.TabIndex = 5;
            this.lblUserName.Text = "Tài khoản SQL:";
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(170, 160);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(425, 22);
            this.txtUserName.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(28, 204);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(67, 16);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(170, 200);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Properties.UseSystemPasswordChar = true;
            this.txtPassword.Size = new System.Drawing.Size(425, 22);
            this.txtPassword.TabIndex = 8;
            // 
            // chkEncrypt
            // 
            this.chkEncrypt.Location = new System.Drawing.Point(168, 236);
            this.chkEncrypt.Name = "chkEncrypt";
            this.chkEncrypt.Properties.Caption = "Encrypt";
            this.chkEncrypt.Size = new System.Drawing.Size(100, 24);
            this.chkEncrypt.TabIndex = 9;
            // 
            // chkTrustServerCertificate
            // 
            this.chkTrustServerCertificate.Location = new System.Drawing.Point(299, 236);
            this.chkTrustServerCertificate.Name = "chkTrustServerCertificate";
            this.chkTrustServerCertificate.Properties.Caption = "Trust Server Certificate";
            this.chkTrustServerCertificate.Size = new System.Drawing.Size(210, 24);
            this.chkTrustServerCertificate.TabIndex = 10;
            // 
            // lblConnectTimeout
            // 
            this.lblConnectTimeout.Location = new System.Drawing.Point(28, 280);
            this.lblConnectTimeout.Name = "lblConnectTimeout";
            this.lblConnectTimeout.Size = new System.Drawing.Size(92, 16);
            this.lblConnectTimeout.TabIndex = 11;
            this.lblConnectTimeout.Text = "Thời gian chờ:";
            // 
            // txtConnectTimeout
            // 
            this.txtConnectTimeout.EditValue = "15";
            this.txtConnectTimeout.Location = new System.Drawing.Point(170, 276);
            this.txtConnectTimeout.Name = "txtConnectTimeout";
            this.txtConnectTimeout.Properties.Mask.EditMask = "d";
            this.txtConnectTimeout.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtConnectTimeout.Size = new System.Drawing.Size(86, 22);
            this.txtConnectTimeout.TabIndex = 12;
            // 
            // lblSeconds
            // 
            this.lblSeconds.Location = new System.Drawing.Point(266, 280);
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Size = new System.Drawing.Size(30, 16);
            this.lblSeconds.TabIndex = 13;
            this.lblSeconds.Text = "giây";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Appearance.Options.UseTextOptions = true;
            this.lblTrangThai.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTrangThai.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTrangThai.Location = new System.Drawing.Point(20, 407);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(624, 50);
            this.lblTrangThai.TabIndex = 2;
            this.lblTrangThai.Text = "Trạng thái cấu hình kết nối";
            // 
            // btnKiemTraKetNoi
            // 
            this.btnKiemTraKetNoi.Location = new System.Drawing.Point(20, 474);
            this.btnKiemTraKetNoi.Name = "btnKiemTraKetNoi";
            this.btnKiemTraKetNoi.Size = new System.Drawing.Size(150, 36);
            this.btnKiemTraKetNoi.TabIndex = 3;
            this.btnKiemTraKetNoi.Text = "Kiểm tra kết nối";
            this.btnKiemTraKetNoi.Click += new System.EventHandler(this.btnKiemTraKetNoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(184, 474);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 36);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu và áp dụng";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.Location = new System.Drawing.Point(328, 474);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new System.Drawing.Size(130, 36);
            this.btnTaiLai.TabIndex = 5;
            this.btnTaiLai.Text = "Tải lại từ file";
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            // 
            // btnDong
            // 
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Location = new System.Drawing.Point(472, 474);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(170, 36);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmCauHinhKetNoiHIS
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(660, 532);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnTaiLai);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnKiemTraKetNoi);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.groupConnection);
            this.Controls.Add(this.radKetNoi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhKetNoiHIS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấu hình kết nối HIS / GPB";
            this.Load += new System.EventHandler(this.frmCauHinhKetNoiHIS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radKetNoi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupConnection)).EndInit();
            this.groupConnection.ResumeLayout(false);
            this.groupConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtServer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDatabase.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkWindowsAuthentication.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkEncrypt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrustServerCertificate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtConnectTimeout.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.RadioGroup radKetNoi;
        private DevExpress.XtraEditors.GroupControl groupConnection;
        private DevExpress.XtraEditors.LabelControl lblServer;
        private DevExpress.XtraEditors.TextEdit txtServer;
        private DevExpress.XtraEditors.LabelControl lblDatabase;
        private DevExpress.XtraEditors.TextEdit txtDatabase;
        private DevExpress.XtraEditors.CheckEdit chkWindowsAuthentication;
        private DevExpress.XtraEditors.LabelControl lblUserName;
        private DevExpress.XtraEditors.TextEdit txtUserName;
        private DevExpress.XtraEditors.LabelControl lblPassword;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.CheckEdit chkEncrypt;
        private DevExpress.XtraEditors.CheckEdit chkTrustServerCertificate;
        private DevExpress.XtraEditors.LabelControl lblConnectTimeout;
        private DevExpress.XtraEditors.TextEdit txtConnectTimeout;
        private DevExpress.XtraEditors.LabelControl lblSeconds;
        private DevExpress.XtraEditors.LabelControl lblTrangThai;
        private DevExpress.XtraEditors.SimpleButton btnKiemTraKetNoi;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnTaiLai;
        private DevExpress.XtraEditors.SimpleButton btnDong;
    }
}
