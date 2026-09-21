namespace PathoSoft
{
    partial class frmCauHinhKySo
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupApi = new DevExpress.XtraEditors.GroupControl();
            this.txtReason = new DevExpress.XtraEditors.MemoEdit();
            this.chkActive = new DevExpress.XtraEditors.CheckEdit();
            this.chkAllowInvalidSsl = new DevExpress.XtraEditors.CheckEdit();
            this.txtTimeout = new DevExpress.XtraEditors.TextEdit();
            this.txtAppSignature = new DevExpress.XtraEditors.TextEdit();
            this.txtScope = new DevExpress.XtraEditors.TextEdit();
            this.txtClientSecret = new DevExpress.XtraEditors.TextEdit();
            this.txtClientId = new DevExpress.XtraEditors.TextEdit();
            this.txtHsmApi = new DevExpress.XtraEditors.TextEdit();
            this.txtSsoApi = new DevExpress.XtraEditors.TextEdit();
            this.groupUser = new DevExpress.XtraEditors.GroupControl();
            this.chkUserActive = new DevExpress.XtraEditors.CheckEdit();
            this.txtSignaturePassword = new DevExpress.XtraEditors.TextEdit();
            this.txtSignatureUserName = new DevExpress.XtraEditors.TextEdit();
            this.txtSignatureType = new DevExpress.XtraEditors.TextEdit();
            this.txtCCCD = new DevExpress.XtraEditors.TextEdit();
            this.txtUserFullName = new DevExpress.XtraEditors.TextEdit();
            this.txtMappingUserId = new DevExpress.XtraEditors.TextEdit();
            this.txtMappingType = new DevExpress.XtraEditors.TextEdit();
            this.txtSsoPassword = new DevExpress.XtraEditors.TextEdit();
            this.txtSsoUserName = new DevExpress.XtraEditors.TextEdit();
            this.txtLoginName = new DevExpress.XtraEditors.TextEdit();
            this.groupPosition = new DevExpress.XtraEditors.GroupControl();
            this.chkInitial = new DevExpress.XtraEditors.CheckEdit();
            this.chkFindText = new DevExpress.XtraEditors.CheckEdit();
            this.txtCoordinates = new DevExpress.XtraEditors.TextEdit();
            this.txtPage = new DevExpress.XtraEditors.TextEdit();
            this.txtPercent = new DevExpress.XtraEditors.TextEdit();
            this.txtPosition = new DevExpress.XtraEditors.TextEdit();
            this.lblStatus = new DevExpress.XtraEditors.LabelControl();
            this.btnKiemTra = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupApi)).BeginInit(); this.groupApi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtReason.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllowInvalidSsl.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimeout.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAppSignature.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtScope.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtClientSecret.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtClientId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHsmApi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSsoApi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupUser)).BeginInit(); this.groupUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkUserActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSignaturePassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSignatureUserName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSignatureType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCCCD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserFullName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMappingUserId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMappingType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSsoPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSsoUserName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoginName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupPosition)).BeginInit(); this.groupPosition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkInitial.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCoordinates.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPage.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPercent.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPosition.Properties)).BeginInit();
            this.SuspendLayout();
            // groupApi
            this.groupApi.Controls.Add(this.txtReason); this.groupApi.Controls.Add(this.chkActive);
            this.groupApi.Controls.Add(this.chkAllowInvalidSsl); this.groupApi.Controls.Add(this.txtTimeout);
            this.groupApi.Controls.Add(this.txtAppSignature); this.groupApi.Controls.Add(this.txtScope);
            this.groupApi.Controls.Add(this.txtClientSecret); this.groupApi.Controls.Add(this.txtClientId);
            this.groupApi.Controls.Add(this.txtHsmApi); this.groupApi.Controls.Add(this.txtSsoApi);
            AddLabel(this.groupApi, "SSO API:", 20, 42); AddLabel(this.groupApi, "HSM API:", 20, 76);
            AddLabel(this.groupApi, "Client ID:", 20, 110); AddLabel(this.groupApi, "Client secret:", 20, 144);
            AddLabel(this.groupApi, "Scope:", 20, 178); AddLabel(this.groupApi, "AppSignature:", 20, 212);
            AddLabel(this.groupApi, "Timeout (giây):", 20, 246); AddLabel(this.groupApi, "Lý do ký:", 20, 286);
            this.groupApi.Location = new System.Drawing.Point(12, 12); this.groupApi.Name = "groupApi";
            this.groupApi.Size = new System.Drawing.Size(480, 438); this.groupApi.Text = "Cấu hình cổng ký số BV175";
            SetText(this.txtSsoApi, 130, 39, 330); SetText(this.txtHsmApi, 130, 73, 330);
            SetText(this.txtClientId, 130, 107, 330); SetText(this.txtClientSecret, 130, 141, 330);
            this.txtClientSecret.Properties.UseSystemPasswordChar = true;
            SetText(this.txtScope, 130, 175, 330); SetText(this.txtAppSignature, 130, 209, 330);
            SetText(this.txtTimeout, 130, 243, 90);
            this.chkAllowInvalidSsl.Location = new System.Drawing.Point(235, 242); this.chkAllowInvalidSsl.Properties.Caption = "Cho phép SSL nội bộ";
            this.chkAllowInvalidSsl.Size = new System.Drawing.Size(190, 24);
            this.txtReason.Location = new System.Drawing.Point(130, 280); this.txtReason.Size = new System.Drawing.Size(330, 105);
            this.chkActive.Location = new System.Drawing.Point(128, 395); this.chkActive.Properties.Caption = "Cấu hình đang sử dụng";
            this.chkActive.Size = new System.Drawing.Size(190, 24);
            // groupUser
            this.groupUser.Controls.Add(this.chkUserActive); this.groupUser.Controls.Add(this.txtSignaturePassword);
            this.groupUser.Controls.Add(this.txtSignatureUserName); this.groupUser.Controls.Add(this.txtSignatureType);
            this.groupUser.Controls.Add(this.txtCCCD); this.groupUser.Controls.Add(this.txtUserFullName);
            this.groupUser.Controls.Add(this.txtMappingUserId); this.groupUser.Controls.Add(this.txtMappingType);
            this.groupUser.Controls.Add(this.txtSsoPassword); this.groupUser.Controls.Add(this.txtSsoUserName);
            this.groupUser.Controls.Add(this.txtLoginName);
            string[] userLabels = { "Login PathoSoft:", "Tài khoản SSO:", "Mật khẩu SSO:", "Mapping type:", "Mapping user ID:", "Họ tên người ký:", "CCCD:", "Signature type:", "Tài khoản HSM:", "Mật khẩu HSM:" };
            for (int i = 0; i < userLabels.Length; i++) AddLabel(this.groupUser, userLabels[i], 18, 42 + i * 34);
            this.groupUser.Location = new System.Drawing.Point(504, 12); this.groupUser.Name = "groupUser";
            this.groupUser.Size = new System.Drawing.Size(480, 438); this.groupUser.Text = "Tài khoản ký của người dùng hiện tại";
            DevExpress.XtraEditors.TextEdit[] userTexts = { this.txtLoginName, this.txtSsoUserName, this.txtSsoPassword,
                this.txtMappingType, this.txtMappingUserId, this.txtUserFullName, this.txtCCCD,
                this.txtSignatureType, this.txtSignatureUserName, this.txtSignaturePassword };
            for (int i = 0; i < userTexts.Length; i++) SetText(userTexts[i], 145, 39 + i * 34, 315);
            this.txtLoginName.Properties.ReadOnly = true;
            this.txtSsoPassword.Properties.UseSystemPasswordChar = true;
            this.txtSignaturePassword.Properties.UseSystemPasswordChar = true;
            this.chkUserActive.Location = new System.Drawing.Point(143, 388); this.chkUserActive.Properties.Caption = "Tài khoản đang sử dụng";
            this.chkUserActive.Size = new System.Drawing.Size(190, 24);
            // groupPosition
            this.groupPosition.Controls.Add(this.chkInitial); this.groupPosition.Controls.Add(this.chkFindText);
            this.groupPosition.Controls.Add(this.txtCoordinates); this.groupPosition.Controls.Add(this.txtPage);
            this.groupPosition.Controls.Add(this.txtPercent); this.groupPosition.Controls.Add(this.txtPosition);
            AddLabel(this.groupPosition, "Chuỗi/vị trí tìm:", 20, 43); AddLabel(this.groupPosition, "Tỷ lệ (%):", 20, 79);
            AddLabel(this.groupPosition, "Trang ký:", 245, 79); AddLabel(this.groupPosition, "Tọa độ x,y:", 460, 79);
            this.groupPosition.Location = new System.Drawing.Point(12, 461); this.groupPosition.Name = "groupPosition";
            this.groupPosition.Size = new System.Drawing.Size(972, 132); this.groupPosition.Text = "Vị trí chữ ký trên PDF";
            SetText(this.txtPosition, 132, 40, 560); SetText(this.txtPercent, 132, 76, 90);
            SetText(this.txtPage, 310, 76, 90); SetText(this.txtCoordinates, 555, 76, 137);
            this.chkFindText.Location = new System.Drawing.Point(715, 39); this.chkFindText.Properties.Caption = "Tìm theo chuỗi";
            this.chkFindText.Size = new System.Drawing.Size(150, 24);
            this.chkInitial.Location = new System.Drawing.Point(715, 75); this.chkInitial.Properties.Caption = "Chữ ký nháy";
            this.chkInitial.Size = new System.Drawing.Size(150, 24);
            // actions
            this.lblStatus.Location = new System.Drawing.Point(16, 614); this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(10, 16); this.lblStatus.Text = "...";
            this.btnKiemTra.Location = new System.Drawing.Point(504, 606); this.btnKiemTra.Size = new System.Drawing.Size(135, 35);
            this.btnKiemTra.Text = "Kiểm tra kết nối"; this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            this.btnLuu.Location = new System.Drawing.Point(648, 606); this.btnLuu.Size = new System.Drawing.Size(105, 35);
            this.btnLuu.Text = "Lưu"; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnTaiLai.Location = new System.Drawing.Point(762, 606); this.btnTaiLai.Size = new System.Drawing.Size(105, 35);
            this.btnTaiLai.Text = "Tải lại"; this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            this.btnDong.Location = new System.Drawing.Point(876, 606); this.btnDong.Size = new System.Drawing.Size(105, 35);
            this.btnDong.Text = "Đóng"; this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(996, 656); this.Controls.Add(this.btnDong); this.Controls.Add(this.btnTaiLai);
            this.Controls.Add(this.btnLuu); this.Controls.Add(this.btnKiemTra); this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.groupPosition); this.Controls.Add(this.groupUser); this.Controls.Add(this.groupApi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.MinimizeBox = false; this.Name = "frmCauHinhKySo"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấu hình ký số BV175"; this.Load += new System.EventHandler(this.frmCauHinhKySo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupApi)).EndInit(); this.groupApi.ResumeLayout(false); this.groupApi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtReason.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.chkActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllowInvalidSsl.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtTimeout.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAppSignature.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtScope.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtClientSecret.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtClientId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHsmApi.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtSsoApi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupUser)).EndInit(); this.groupUser.ResumeLayout(false); this.groupUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkUserActive.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtSignaturePassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSignatureUserName.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtSignatureType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCCCD.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtUserFullName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMappingUserId.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtMappingType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSsoPassword.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtSsoUserName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoginName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupPosition)).EndInit(); this.groupPosition.ResumeLayout(false); this.groupPosition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkInitial.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.chkFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCoordinates.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtPage.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPercent.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtPosition.Properties)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private static void AddLabel(DevExpress.XtraEditors.GroupControl parent, string text, int x, int y)
        {
            DevExpress.XtraEditors.LabelControl label = new DevExpress.XtraEditors.LabelControl();
            label.Location = new System.Drawing.Point(x, y); label.Text = text; parent.Controls.Add(label);
        }

        private static void SetText(DevExpress.XtraEditors.TextEdit edit, int x, int y, int width)
        {
            edit.Location = new System.Drawing.Point(x, y); edit.Size = new System.Drawing.Size(width, 22);
        }

        private DevExpress.XtraEditors.GroupControl groupApi, groupUser, groupPosition;
        private DevExpress.XtraEditors.TextEdit txtSsoApi, txtHsmApi, txtClientId, txtClientSecret, txtScope, txtAppSignature, txtTimeout;
        private DevExpress.XtraEditors.MemoEdit txtReason;
        private DevExpress.XtraEditors.CheckEdit chkActive, chkAllowInvalidSsl;
        private DevExpress.XtraEditors.TextEdit txtLoginName, txtSsoUserName, txtSsoPassword, txtMappingType, txtMappingUserId, txtUserFullName, txtCCCD;
        private DevExpress.XtraEditors.TextEdit txtSignatureType, txtSignatureUserName, txtSignaturePassword;
        private DevExpress.XtraEditors.CheckEdit chkUserActive, chkFindText, chkInitial;
        private DevExpress.XtraEditors.TextEdit txtPosition, txtPercent, txtPage, txtCoordinates;
        private DevExpress.XtraEditors.LabelControl lblStatus;
        private DevExpress.XtraEditors.SimpleButton btnKiemTra, btnLuu, btnTaiLai, btnDong;
    }
}
