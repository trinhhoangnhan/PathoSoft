namespace PathoSoft
{
    partial class FrmFunctionAction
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
            this.cboFunction = new System.Windows.Forms.ComboBox();
            this.grdActions = new System.Windows.Forms.DataGridView();
            this.colIsChecked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colActionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colControlName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsExistsInDb = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnSelectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnUnselectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).BeginInit();
            this.SuspendLayout();
            // 
            // cboFunction
            // 
            this.cboFunction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFunction.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cboFunction.FormattingEnabled = true;
            this.cboFunction.Location = new System.Drawing.Point(12, 12);
            this.cboFunction.Name = "cboFunction";
            this.cboFunction.Size = new System.Drawing.Size(500, 22);
            this.cboFunction.TabIndex = 0;
            this.cboFunction.SelectedIndexChanged += new System.EventHandler(this.cboFunction_SelectedIndexChanged);
            // 
            // grdActions
            // 
            this.grdActions.AllowUserToAddRows = false;
            this.grdActions.AllowUserToDeleteRows = false;
            this.grdActions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdActions.AutoGenerateColumns = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdActions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdActions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdActions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIsChecked,
            this.colActionName,
            this.colControlName,
            this.colEventName,
            this.colActionCode,
            this.colIsExistsInDb});
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdActions.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdActions.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdActions.Location = new System.Drawing.Point(12, 44);
            this.grdActions.Name = "grdActions";
            this.grdActions.Size = new System.Drawing.Size(960, 545);
            this.grdActions.TabIndex = 4;
            // 
            // colIsChecked
            // 
            this.colIsChecked.DataPropertyName = "IsChecked";
            this.colIsChecked.HeaderText = "Chọn";
            this.colIsChecked.Name = "colIsChecked";
            this.colIsChecked.Width = 50;
            // 
            // colActionName
            // 
            this.colActionName.DataPropertyName = "ActionName";
            this.colActionName.HeaderText = "Tên action";
            this.colActionName.Name = "colActionName";
            this.colActionName.Width = 250;
            // 
            // colControlName
            // 
            this.colControlName.DataPropertyName = "ControlName";
            this.colControlName.HeaderText = "Control";
            this.colControlName.Name = "colControlName";
            this.colControlName.Width = 200;
            // 
            // colEventName
            // 
            this.colEventName.DataPropertyName = "EventName";
            this.colEventName.HeaderText = "Event";
            this.colEventName.Name = "colEventName";
            this.colEventName.Width = 120;
            // 
            // colActionCode
            // 
            this.colActionCode.DataPropertyName = "ActionCode";
            this.colActionCode.HeaderText = "ActionCode";
            this.colActionCode.Name = "colActionCode";
            this.colActionCode.Width = 280;
            // 
            // colIsExistsInDb
            // 
            this.colIsExistsInDb.DataPropertyName = "IsExistsInDB";
            this.colIsExistsInDb.HeaderText = "Đã có DB";
            this.colIsExistsInDb.Name = "colIsExistsInDb";
            this.colIsExistsInDb.ReadOnly = true;
            this.colIsExistsInDb.Width = 70;
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnSelectAll.Appearance.Options.UseFont = true;
            this.btnSelectAll.Location = new System.Drawing.Point(530, 10);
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
            this.btnUnselectAll.Location = new System.Drawing.Point(630, 10);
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
            this.btnSave.Location = new System.Drawing.Point(730, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 27);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmFunctionAction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 601);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUnselectAll);
            this.Controls.Add(this.btnSelectAll);
            this.Controls.Add(this.grdActions);
            this.Controls.Add(this.cboFunction);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "FrmFunctionAction";
            this.Text = "Thêm action cho form";
            this.Load += new System.EventHandler(this.FrmFunctionAction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboFunction;
        private System.Windows.Forms.DataGridView grdActions;
        private DevExpress.XtraEditors.SimpleButton btnSelectAll;
        private DevExpress.XtraEditors.SimpleButton btnUnselectAll;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colControlName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActionCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsExistsInDb;
    }
}

