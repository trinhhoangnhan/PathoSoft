namespace PathoSoft
{
    partial class FrmDeviceNotAllowed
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
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblGuide = new DevExpress.XtraEditors.LabelControl();
            this.memoInfo = new DevExpress.XtraEditors.MemoEdit();
            this.btnCopy = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.memoInfo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseForeColor = true;
            this.lblTitle.Location = new System.Drawing.Point(22, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(370, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Máy tính chưa được cấp quyền sử dụng";
            // 
            // lblGuide
            // 
            this.lblGuide.Location = new System.Drawing.Point(22, 54);
            this.lblGuide.Name = "lblGuide";
            this.lblGuide.Size = new System.Drawing.Size(621, 16);
            this.lblGuide.TabIndex = 1;
            this.lblGuide.Text = "Vui lòng copy thông tin bên dưới và gửi cho quản trị hệ thống để được cấp quyền sử dụng.";
            // 
            // memoInfo
            // 
            this.memoInfo.Location = new System.Drawing.Point(22, 86);
            this.memoInfo.Name = "memoInfo";
            this.memoInfo.Properties.ReadOnly = true;
            this.memoInfo.Size = new System.Drawing.Size(760, 338);
            this.memoInfo.TabIndex = 2;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(552, 442);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(110, 32);
            this.btnCopy.TabIndex = 3;
            this.btnCopy.Text = "Copy thông tin";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(672, 442);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FrmDeviceNotAllowed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 493);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.memoInfo);
            this.Controls.Add(this.lblGuide);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDeviceNotAllowed";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thiết bị chưa được cấp quyền";
            this.Load += new System.EventHandler(this.FrmDeviceNotAllowed_Load);
            ((System.ComponentModel.ISupportInitialize)(this.memoInfo.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblGuide;
        private DevExpress.XtraEditors.MemoEdit memoInfo;
        private DevExpress.XtraEditors.SimpleButton btnCopy;
        private DevExpress.XtraEditors.SimpleButton btnClose;
    }
}
