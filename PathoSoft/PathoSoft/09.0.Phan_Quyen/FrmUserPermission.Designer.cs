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
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.grdPermission = new DevExpress.XtraGrid.GridControl();
            this.viewPermission = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsChecked = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategoryName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPageName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGroupName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNodeName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNodeType = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNodeCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdPermission)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPermission)).BeginInit();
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
            this.grdPermission.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdPermission.Location = new System.Drawing.Point(12, 44);
            this.grdPermission.MainView = this.viewPermission;
            this.grdPermission.Name = "grdPermission";
            this.grdPermission.Size = new System.Drawing.Size(960, 545);
            this.grdPermission.TabIndex = 2;
            this.grdPermission.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewPermission});
            // 
            // viewPermission
            // 
            this.viewPermission.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIsChecked,
            this.colCategoryName,
            this.colPageName,
            this.colGroupName,
            this.colFunctionName,
            this.colNodeName,
            this.colNodeType,
            this.colNodeCode
            });
            this.viewPermission.GridControl = this.grdPermission;
            this.viewPermission.Name = "viewPermission";
            this.viewPermission.OptionsBehavior.AutoExpandAllGroups = true;
            this.viewPermission.OptionsBehavior.AutoPopulateColumns = false;
            this.viewPermission.OptionsFind.AlwaysVisible = true;
            this.viewPermission.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.viewPermission.OptionsFind.FindFilterColumns = "CategoryName;PageName;GroupName;FunctionName;PermissionName;NodeType;NodeCode";
            this.viewPermission.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewPermission.OptionsView.ShowAutoFilterRow = true;
            this.viewPermission.OptionsView.ShowGroupPanel = false;
            this.viewPermission.OptionsView.ShowGroupedColumns = false;
            this.viewPermission.OptionsView.ShowIndicator = false;
            this.viewPermission.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.viewPermission_CellValueChanging);
            // 
            // colIsChecked
            // 
            this.colIsChecked.Caption = "Chọn";
            this.colIsChecked.FieldName = "IsChecked";
            this.colIsChecked.Name = "colIsChecked";
            this.colIsChecked.Visible = true;
            this.colIsChecked.VisibleIndex = 0;
            this.colIsChecked.Width = 60;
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
            // 
            // colFunctionName
            // 
            this.colFunctionName.Caption = "Chức năng";
            this.colFunctionName.FieldName = "FunctionName";
            this.colFunctionName.GroupIndex = 3;
            this.colFunctionName.Name = "colFunctionName";
            this.colFunctionName.OptionsColumn.AllowEdit = false;
            this.colFunctionName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colFunctionName.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            // 
            // colNodeType
            // 
            this.colNodeType.Caption = "Loại quyền";
            this.colNodeType.FieldName = "NodeType";
            this.colNodeType.Name = "colNodeType";
            this.colNodeType.OptionsColumn.AllowEdit = false;
            this.colNodeType.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colNodeType.Visible = true;
            this.colNodeType.VisibleIndex = 2;
            this.colNodeType.Width = 100;
            // 
            // colNodeName
            // 
            this.colNodeName.Caption = "Quyền / Action";
            this.colNodeName.FieldName = "PermissionName";
            this.colNodeName.Name = "colNodeName";
            this.colNodeName.OptionsColumn.AllowEdit = false;
            this.colNodeName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colNodeName.Visible = true;
            this.colNodeName.VisibleIndex = 1;
            this.colNodeName.Width = 420;
            // 
            // colNodeCode
            // 
            this.colNodeCode.Caption = "Mã quyền";
            this.colNodeCode.FieldName = "NodeCode";
            this.colNodeCode.Name = "colNodeCode";
            this.colNodeCode.OptionsColumn.AllowEdit = false;
            this.colNodeCode.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colNodeCode.Visible = true;
            this.colNodeCode.VisibleIndex = 3;
            this.colNodeCode.Width = 320;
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
            ((System.ComponentModel.ISupportInitialize)(this.viewPermission)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboUser;
        private DevExpress.XtraGrid.GridControl grdPermission;
        private DevExpress.XtraGrid.Views.Grid.GridView viewPermission;
        private DevExpress.XtraGrid.Columns.GridColumn colIsChecked;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoryName;
        private DevExpress.XtraGrid.Columns.GridColumn colPageName;
        private DevExpress.XtraGrid.Columns.GridColumn colGroupName;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionName;
        private DevExpress.XtraGrid.Columns.GridColumn colNodeName;
        private DevExpress.XtraGrid.Columns.GridColumn colNodeType;
        private DevExpress.XtraGrid.Columns.GridColumn colNodeCode;
        private DevExpress.XtraEditors.SimpleButton btnSave;
    }
}
