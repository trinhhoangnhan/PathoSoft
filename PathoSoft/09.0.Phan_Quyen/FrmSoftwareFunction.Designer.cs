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
            this.grdFunctions = new DevExpress.XtraGrid.GridControl();
            this.viewFunctions = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsChecked = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategoryName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPageName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colControlName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsExistsInDB = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnScan = new DevExpress.XtraEditors.SimpleButton();
            this.btnSelectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnUnselectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnDeleteAll = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdFunctions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFunctions)).BeginInit();
            this.SuspendLayout();
            // 
            // grdFunctions
            // 
            this.grdFunctions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdFunctions.Location = new System.Drawing.Point(12, 48);
            this.grdFunctions.MainView = this.viewFunctions;
            this.grdFunctions.Name = "grdFunctions";
            this.grdFunctions.Size = new System.Drawing.Size(960, 540);
            this.grdFunctions.TabIndex = 5;
            this.grdFunctions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewFunctions});
            // 
            // viewFunctions
            // 
            this.viewFunctions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIsChecked,
            this.colFunctionType,
            this.colCategoryName,
            this.colPageName,
            this.colGroupName,
            this.colFunctionName,
            this.colControlName,
            this.colIsExistsInDB});
            this.viewFunctions.GridControl = this.grdFunctions;
            this.viewFunctions.Name = "viewFunctions";
            this.viewFunctions.OptionsBehavior.AutoExpandAllGroups = true;
            this.viewFunctions.OptionsBehavior.AutoPopulateColumns = false;
            this.viewFunctions.OptionsFind.AlwaysVisible = true;
            this.viewFunctions.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.viewFunctions.OptionsFind.FindFilterColumns = "CategoryName;PageName;GroupName;FunctionName;ControlName";
            this.viewFunctions.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewFunctions.OptionsView.ShowAutoFilterRow = true;
            this.viewFunctions.OptionsView.ShowGroupPanel = false;
            this.viewFunctions.OptionsView.ShowGroupedColumns = false;
            this.viewFunctions.OptionsView.ShowIndicator = false;
            this.viewFunctions.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.viewFunctions_CellValueChanging);
            // 
            // colIsChecked
            // 
            this.colIsChecked.Caption = "Chọn";
            this.colIsChecked.FieldName = "IsChecked";
            this.colIsChecked.Name = "colIsChecked";
            this.colIsChecked.Visible = true;
            this.colIsChecked.VisibleIndex = 0;
            this.colIsChecked.Width = 50;
            // 
            // colFunctionType
            // 
            this.colFunctionType.Caption = "Loại";
            this.colFunctionType.FieldName = "FunctionType";
            this.colFunctionType.Name = "colFunctionType";
            this.colFunctionType.OptionsColumn.AllowEdit = false;
            this.colFunctionType.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colFunctionType.Width = 85;
            // 
            // colCategoryName
            // 
            this.colCategoryName.Caption = "Phân hệ";
            this.colCategoryName.FieldName = "CategoryName";
            this.colCategoryName.GroupIndex = 0;
            this.colCategoryName.Name = "colCategoryName";
            this.colCategoryName.OptionsColumn.AllowEdit = false;
            this.colCategoryName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colCategoryName.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            this.colCategoryName.Width = 135;
            // 
            // colPageName
            // 
            this.colPageName.Caption = "Trang";
            this.colPageName.FieldName = "PageName";
            this.colPageName.GroupIndex = 1;
            this.colPageName.Name = "colPageName";
            this.colPageName.OptionsColumn.AllowEdit = false;
            this.colPageName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colPageName.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            this.colPageName.Width = 135;
            // 
            // colGroupName
            // 
            this.colGroupName.Caption = "Nhóm";
            this.colGroupName.FieldName = "GroupName";
            this.colGroupName.GroupIndex = 2;
            this.colGroupName.Name = "colGroupName";
            this.colGroupName.OptionsColumn.AllowEdit = false;
            this.colGroupName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colGroupName.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            this.colGroupName.Width = 135;
            // 
            // colFunctionName
            // 
            this.colFunctionName.Caption = "Tên chức năng";
            this.colFunctionName.FieldName = "FunctionName";
            this.colFunctionName.Name = "colFunctionName";
            this.colFunctionName.OptionsColumn.AllowEdit = false;
            this.colFunctionName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colFunctionName.Visible = true;
            this.colFunctionName.VisibleIndex = 1;
            this.colFunctionName.Width = 220;
            // 
            // colControlName
            // 
            this.colControlName.Caption = "Control";
            this.colControlName.FieldName = "ControlName";
            this.colControlName.Name = "colControlName";
            this.colControlName.OptionsColumn.AllowEdit = false;
            this.colControlName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colControlName.Visible = true;
            this.colControlName.VisibleIndex = 2;
            this.colControlName.Width = 145;
            // 
            // colIsExistsInDB
            // 
            this.colIsExistsInDB.Caption = "Đã có DB";
            this.colIsExistsInDB.FieldName = "IsExistsInDB";
            this.colIsExistsInDB.Name = "colIsExistsInDB";
            this.colIsExistsInDB.OptionsColumn.AllowEdit = false;
            this.colIsExistsInDB.OptionsColumn.ReadOnly = true;
            this.colIsExistsInDB.Visible = true;
            this.colIsExistsInDB.VisibleIndex = 3;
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
            ((System.ComponentModel.ISupportInitialize)(this.viewFunctions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl grdFunctions;
        private DevExpress.XtraGrid.Views.Grid.GridView viewFunctions;
        private DevExpress.XtraGrid.Columns.GridColumn colIsChecked;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionType;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoryName;
        private DevExpress.XtraGrid.Columns.GridColumn colPageName;
        private DevExpress.XtraGrid.Columns.GridColumn colGroupName;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionName;
        private DevExpress.XtraGrid.Columns.GridColumn colControlName;
        private DevExpress.XtraGrid.Columns.GridColumn colIsExistsInDB;
        private DevExpress.XtraEditors.SimpleButton btnScan;
        private DevExpress.XtraEditors.SimpleButton btnSelectAll;
        private DevExpress.XtraEditors.SimpleButton btnUnselectAll;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnDeleteAll;
    }
}
