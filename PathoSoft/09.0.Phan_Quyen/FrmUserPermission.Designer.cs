namespace PathoSoft
{
    partial class FrmUserPermission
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.grdPermission = new System.Windows.Forms.DataGridView();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdPermission)).BeginInit();
            this.SuspendLayout();
            // 
            // cboUser
            // 
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(12, 12);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(420, 26);
            this.cboUser.TabIndex = 0;
            this.cboUser.SelectedIndexChanged += new System.EventHandler(this.cboUser_SelectedIndexChanged);
            // 
            // grdPermission
            // 
            this.grdPermission.AllowUserToAddRows = false;
            this.grdPermission.AllowUserToDeleteRows = false;
            this.grdPermission.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdPermission.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdPermission.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdPermission.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdPermission.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdPermission.Location = new System.Drawing.Point(12, 44);
            this.grdPermission.Name = "grdPermission";
            this.grdPermission.RowHeadersWidth = 51;
            this.grdPermission.Size = new System.Drawing.Size(960, 545);
            this.grdPermission.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnSave.Appearance.Options.UseFont = true;
            this.btnSave.Location = new System.Drawing.Point(450, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(151, 27);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Lưu phân quyền";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmUserPermission
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grdPermission);
            this.Controls.Add(this.cboUser);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "FrmUserPermission";
            this.Text = "Phân quyền cho user";
            this.Load += new System.EventHandler(this.FrmUserPermission_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdPermission)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.DataGridView grdPermission;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNodeType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNodeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNodeCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParentNodeId;
    }
}
