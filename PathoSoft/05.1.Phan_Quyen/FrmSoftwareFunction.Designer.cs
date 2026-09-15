namespace PathoSoft
{
    partial class FrmSoftwareFunction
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
            this.grdFunctions = new System.Windows.Forms.DataGridView();
            this.colIsChecked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colFunctionType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPageName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFunctionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colControlName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsExistsInDB = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnScan = new DevExpress.XtraEditors.SimpleButton();
            this.btnSelectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnUnselectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteAll = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdFunctions)).BeginInit();
            this.SuspendLayout();
            // 
            // grdFunctions
            // 
            this.grdFunctions.AllowUserToAddRows = false;
            this.grdFunctions.AllowUserToDeleteRows = false;
            this.grdFunctions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdFunctions.AutoGenerateColumns = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdFunctions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdFunctions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdFunctions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIsChecked,
            this.colFunctionType,
            this.colCategoryName,
            this.colPageName,
            this.colGroupName,
            this.colFunctionName,
            this.colControlName,
            this.colIsExistsInDB});
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdFunctions.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdFunctions.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdFunctions.Location = new System.Drawing.Point(12, 48);
            this.grdFunctions.Name = "grdFunctions";
            this.grdFunctions.Size = new System.Drawing.Size(960, 540);
            this.grdFunctions.TabIndex = 5;
            // 
            // colIsChecked
            // 
            this.colIsChecked.DataPropertyName = "IsChecked";
            this.colIsChecked.HeaderText = "Chọn";
            this.colIsChecked.Name = "colIsChecked";
            this.colIsChecked.Width = 50;
            // 
            // colFunctionType
            // 
            this.colFunctionType.DataPropertyName = "FunctionType";
            this.colFunctionType.HeaderText = "Loại";
            this.colFunctionType.Name = "colFunctionType";
            this.colFunctionType.Width = 90;
            // 
            // colCategoryName
            // 
            this.colCategoryName.DataPropertyName = "CategoryName";
            this.colCategoryName.HeaderText = "Category";
            this.colCategoryName.Name = "colCategoryName";
            this.colCategoryName.Width = 150;
            // 
            // colPageName
            // 
            this.colPageName.DataPropertyName = "PageName";
            this.colPageName.HeaderText = "Page";
            this.colPageName.Name = "colPageName";
            this.colPageName.Width = 150;
            // 
            // colGroupName
            // 
            this.colGroupName.DataPropertyName = "GroupName";
            this.colGroupName.HeaderText = "Group";
            this.colGroupName.Name = "colGroupName";
            this.colGroupName.Width = 150;
            // 
            // colFunctionName
            // 
            this.colFunctionName.DataPropertyName = "FunctionName";
            this.colFunctionName.HeaderText = "Tên chức năng";
            this.colFunctionName.Name = "colFunctionName";
            this.colFunctionName.Width = 220;
            // 
            // colControlName
            // 
            this.colControlName.DataPropertyName = "ControlName";
            this.colControlName.HeaderText = "Control";
            this.colControlName.Name = "colControlName";
            this.colControlName.Width = 150;
            // 
            // colIsExistsInDB
            // 
            this.colIsExistsInDB.DataPropertyName = "IsExistsInDB";
            this.colIsExistsInDB.HeaderText = "Đã có DB";
            this.colIsExistsInDB.Name = "colIsExistsInDB";
            this.colIsExistsInDB.ReadOnly = true;
            this.colIsExistsInDB.Width = 70;
            // 
            // btnScan
            // 
            this.btnScan.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnScan.Appearance.Options.UseFont = true;
            this.btnScan.Location = new System.Drawing.Point(12, 12);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(70, 27);
            this.btnScan.TabIndex = 0;
            this.btnScan.Text = "Quét";
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnSelectAll.Appearance.Options.UseFont = true;
            this.btnSelectAll.Location = new System.Drawing.Point(92, 12);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(90, 27);
            this.btnSelectAll.TabIndex = 1;
            this.btnSelectAll.Text = "Chọn tất cả";
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnUnselectAll
            // 
            this.btnUnselectAll.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnUnselectAll.Appearance.Options.UseFont = true;
            this.btnUnselectAll.Location = new System.Drawing.Point(192, 12);
            this.btnUnselectAll.Name = "btnUnselectAll";
            this.btnUnselectAll.Size = new System.Drawing.Size(90, 27);
            this.btnUnselectAll.TabIndex = 2;
            this.btnUnselectAll.Text = "Bỏ chọn";
            this.btnUnselectAll.Click += new System.EventHandler(this.btnUnselectAll_Click);
            // 
            // btnSave
            // 
            this.btnSave.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnSave.Appearance.Options.UseFont = true;
            this.btnSave.Location = new System.Drawing.Point(292, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 27);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnDeleteAll.Appearance.Options.UseFont = true;
            this.btnDeleteAll.Location = new System.Drawing.Point(372, 12);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(90, 27);
            this.btnDeleteAll.TabIndex = 4;
            this.btnDeleteAll.Text = "Xóa tất cả";
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            // 
            // FrmSoftwareFunction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Controls.Add(this.btnDeleteAll);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUnselectAll);
            this.Controls.Add(this.btnSelectAll);
            this.Controls.Add(this.btnScan);
            this.Controls.Add(this.grdFunctions);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "FrmSoftwareFunction";
            this.Text = "Thêm chức năng phần mềm";
            this.Load += new System.EventHandler(this.FrmSoftwareFunction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdFunctions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grdFunctions;
        private DevExpress.XtraEditors.SimpleButton btnScan;
        private DevExpress.XtraEditors.SimpleButton btnSelectAll;
        private DevExpress.XtraEditors.SimpleButton btnUnselectAll;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnDeleteAll;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFunctionType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPageName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFunctionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colControlName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsExistsInDB;
    }
}
