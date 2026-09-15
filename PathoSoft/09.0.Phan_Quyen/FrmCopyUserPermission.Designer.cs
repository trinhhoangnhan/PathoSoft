namespace PathoSoft
{
    partial class FrmCopyUserPermission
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
            this.cboSourceUser = new System.Windows.Forms.ComboBox();
            this.cboTargetUser = new System.Windows.Forms.ComboBox();
            this.chkCopyFunction = new System.Windows.Forms.CheckBox();
            this.chkCopyAction = new System.Windows.Forms.CheckBox();
            this.chkReplace = new System.Windows.Forms.CheckBox();
            this.btnCopy = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // cboSourceUser
            // 
            this.cboSourceUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSourceUser.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cboSourceUser.FormattingEnabled = true;
            this.cboSourceUser.Location = new System.Drawing.Point(24, 24);
            this.cboSourceUser.Name = "cboSourceUser";
            this.cboSourceUser.Size = new System.Drawing.Size(320, 22);
            this.cboSourceUser.TabIndex = 0;
            // 
            // cboTargetUser
            // 
            this.cboTargetUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTargetUser.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cboTargetUser.FormattingEnabled = true;
            this.cboTargetUser.Location = new System.Drawing.Point(24, 64);
            this.cboTargetUser.Name = "cboTargetUser";
            this.cboTargetUser.Size = new System.Drawing.Size(320, 22);
            this.cboTargetUser.TabIndex = 1;
            // 
            // chkCopyFunction
            // 
            this.chkCopyFunction.AutoSize = true;
            this.chkCopyFunction.Checked = true;
            this.chkCopyFunction.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCopyFunction.Font = new System.Drawing.Font("Tahoma", 9F);
            this.chkCopyFunction.Location = new System.Drawing.Point(24, 104);
            this.chkCopyFunction.Name = "chkCopyFunction";
            this.chkCopyFunction.Size = new System.Drawing.Size(141, 18);
            this.chkCopyFunction.TabIndex = 2;
            this.chkCopyFunction.Text = "Copy quyền chức năng";
            this.chkCopyFunction.UseVisualStyleBackColor = true;
            // 
            // chkCopyAction
            // 
            this.chkCopyAction.AutoSize = true;
            this.chkCopyAction.Checked = true;
            this.chkCopyAction.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCopyAction.Font = new System.Drawing.Font("Tahoma", 9F);
            this.chkCopyAction.Location = new System.Drawing.Point(24, 132);
            this.chkCopyAction.Name = "chkCopyAction";
            this.chkCopyAction.Size = new System.Drawing.Size(111, 18);
            this.chkCopyAction.TabIndex = 3;
            this.chkCopyAction.Text = "Copy quyền action";
            this.chkCopyAction.UseVisualStyleBackColor = true;
            // 
            // chkReplace
            // 
            this.chkReplace.AutoSize = true;
            this.chkReplace.Checked = true;
            this.chkReplace.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkReplace.Font = new System.Drawing.Font("Tahoma", 9F);
            this.chkReplace.Location = new System.Drawing.Point(24, 160);
            this.chkReplace.Name = "chkReplace";
            this.chkReplace.Size = new System.Drawing.Size(220, 18);
            this.chkReplace.TabIndex = 4;
            this.chkReplace.Text = "Ghi đè quyền đang có của user đích";
            this.chkReplace.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            this.btnCopy.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnCopy.Appearance.Options.UseFont = true;
            this.btnCopy.Location = new System.Drawing.Point(24, 196);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(120, 27);
            this.btnCopy.TabIndex = 5;
            this.btnCopy.Text = "Thực hiện copy";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // FrmCopyUserPermission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 250);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.chkReplace);
            this.Controls.Add(this.chkCopyAction);
            this.Controls.Add(this.chkCopyFunction);
            this.Controls.Add(this.cboTargetUser);
            this.Controls.Add(this.cboSourceUser);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "FrmCopyUserPermission";
            this.Text = "Copy quyền cho user";
            this.Load += new System.EventHandler(this.FrmCopyUserPermission_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cboSourceUser;
        private System.Windows.Forms.ComboBox cboTargetUser;
        private System.Windows.Forms.CheckBox chkCopyFunction;
        private System.Windows.Forms.CheckBox chkCopyAction;
        private System.Windows.Forms.CheckBox chkReplace;
        private DevExpress.XtraEditors.SimpleButton btnCopy;
    }
}
