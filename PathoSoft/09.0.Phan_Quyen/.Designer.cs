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
            this.cboFunction = new System.Windows.Forms.ComboBox();
            this.grdActions = new DevExpress.XtraGrid.GridControl();
            this.viewActions = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIsChecked = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colActionName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colControlName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEventName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colActionCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsExistsInDb = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnSelectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnUnselectAll = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewActions)).BeginInit();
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
            this.grdActions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdActions.Location = new System.Drawing.Point(12, 44);
            this.grdActions.MainView = this.viewActions;
            this.grdActions.Name = "grdActions";
            this.grdActions.Size = new System.Drawing.Size(960, 545);
            this.grdActions.TabIndex = 4;
            this.grdActions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewActions});
            // 
            // viewActions
            // 
            this.viewActions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIsChecked,
            this.colActionName,
            this.colControlName,
            this.colEventName,
            this.colActionCode,
            this.colIsExistsInDb});
            this.viewActions.GridControl = this.grdActions;
            this.viewActions.Name = "viewActions";
            this.viewActions.OptionsBehavior.AutoPopulateColumns = false;
            this.viewActions.OptionsFind.AlwaysVisible = true;
            this.viewActions.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.viewActions.OptionsFind.FindFilterColumns = "*";
            this.viewActions.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewActions.OptionsView.ShowAutoFilterRow = true;
            this.viewActions.OptionsView.ShowGroupPanel = false;
            this.viewActions.OptionsView.ShowIndicator = false;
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
            // colActionName
            // 
            this.colActionName.Caption = "Tên action";
            this.colActionName.FieldName = "ActionName";
            this.colActionName.Name = "colActionName";
            this.colActionName.OptionsColumn.AllowEdit = false;
            this.colActionName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colActionName.Visible = true;
            this.colActionName.VisibleIndex = 1;
            this.colActionName.Width = 220;
            // 
            // colControlName
            // 
            this.colControlName.Caption = "SimpleButton";
            this.colControlName.FieldName = "ControlName";
            this.colControlName.Name = "colControlName";
            this.colControlName.OptionsColumn.AllowEdit = false;
            this.colControlName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colControlName.Visible = true;
            this.colControlName.VisibleIndex = 2;
            this.colControlName.Width = 180;
            // 
            // colEventName
            // 
            this.colEventName.Caption = "Event";
            this.colEventName.FieldName = "EventName";
            this.colEventName.Name = "colEventName";
            this.colEventName.OptionsColumn.AllowEdit = false;
            this.colEventName.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colEventName.Visible = true;
            this.colEventName.VisibleIndex = 3;
            this.colEventName.Width = 80;
            // 
            // colActionCode
            // 
            this.colActionCode.Caption = "ActionCode";
            this.colActionCode.FieldName = "ActionCode";
            this.colActionCode.Name = "colActionCode";
            this.colActionCode.OptionsColumn.AllowEdit = false;
            this.colActionCode.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colActionCode.Visible = true;
            this.colActionCode.VisibleIndex = 4;
            this.colActionCode.Width = 300;
            // 
            // colIsExistsInDb
            // 
            this.colIsExistsInDb.Caption = "Đã có DB";
            this.colIsExistsInDb.FieldName = "IsExistsInDB";
            this.colIsExistsInDb.Name = "colIsExistsInDb";
            this.colIsExistsInDb.OptionsColumn.AllowEdit = false;
            this.colIsExistsInDb.OptionsColumn.ReadOnly = true;
            this.colIsExistsInDb.Visible = true;
            this.colIsExistsInDb.VisibleIndex = 5;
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
            this.Text = "Action SimpleButton cho form";
            this.Load += new System.EventHandler(this.FrmFunctionAction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewActions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cboFunction;
        private DevExpress.XtraGrid.GridControl grdActions;
        private DevExpress.XtraGrid.Views.Grid.GridView viewActions;
        private DevExpress.XtraGrid.Columns.GridColumn colIsChecked;
        private DevExpress.XtraGrid.Columns.GridColumn colActionName;
        private DevExpress.XtraGrid.Columns.GridColumn colControlName;
        private DevExpress.XtraGrid.Columns.GridColumn colEventName;
        private DevExpress.XtraGrid.Columns.GridColumn colActionCode;
        private DevExpress.XtraGrid.Columns.GridColumn colIsExistsInDb;
        private DevExpress.XtraEditors.SimpleButton btnSelectAll;
        private DevExpress.XtraEditors.SimpleButton btnUnselectAll;
        private DevExpress.XtraEditors.SimpleButton btnSave;
    }
}
