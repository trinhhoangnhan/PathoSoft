// File: PathoSoft/09.0.Phan_Quyen/FrmFunctionAction.Designer.cs
// Version: v2026.10.18.14
// Updated: 2026-10-18
// Changes: Canonical Designer declares cboFunction as SearchLookUpEdit, binds EditValueChanged, and docks panels while anchoring child controls.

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
            this.components = new System.ComponentModel.Container();
            this.pnlToolbar = new DevExpress.XtraEditors.PanelControl();
            this.pnlContent = new DevExpress.XtraEditors.PanelControl();
            this.cboFunction = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewFunctions = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colFunctionCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionForm = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionCategory = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionPage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFunctionGroup = new DevExpress.XtraGrid.Columns.GridColumn();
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
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlContent)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboFunction.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFunctions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewActions)).BeginInit();
            this.SuspendLayout();
            //
            // pnlToolbar
            //
            this.pnlToolbar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlToolbar.Controls.Add(this.cboFunction);
            this.pnlToolbar.Controls.Add(this.btnSelectAll);
            this.pnlToolbar.Controls.Add(this.btnUnselectAll);
            this.pnlToolbar.Controls.Add(this.btnSave);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(984, 44);
            this.pnlToolbar.TabIndex = 0;
            //
            // pnlContent
            //
            this.pnlContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlContent.Controls.Add(this.grdActions);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 44);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(984, 557);
            this.pnlContent.TabIndex = 1;
            //
            // cboFunction
            //
            this.cboFunction.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.cboFunction.Location = new System.Drawing.Point(12, 12);
            this.cboFunction.Name = "cboFunction";
            this.cboFunction.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cboFunction.Properties.Appearance.Options.UseFont = true;
            this.cboFunction.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboFunction.Properties.DisplayMember = "FunctionName";
            this.cboFunction.Properties.NullText = "-- Chọn chức năng --";
            // Default cho phép Find Panel tìm trên các cột đã khai báo, với điều kiện Contains bên dưới.
            this.cboFunction.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Default;
            this.cboFunction.Properties.PopupFormSize = new System.Drawing.Size(1000, 360);
            this.cboFunction.Properties.PopupView = this.viewFunctions;
            this.cboFunction.Properties.ValueMember = "FunctionID";
            this.cboFunction.Size = new System.Drawing.Size(500, 22);
            this.cboFunction.TabIndex = 0;
            this.cboFunction.EditValueChanged += new System.EventHandler(this.cboFunction_EditValueChanged);
            //
            // viewFunctions
            //
            this.viewFunctions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colFunctionCode,
            this.colFunctionName,
            this.colFunctionForm,
            this.colFunctionCategory,
            this.colFunctionPage,
            this.colFunctionGroup});
            this.viewFunctions.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewFunctions.Name = "viewFunctions";
            this.viewFunctions.OptionsBehavior.AutoPopulateColumns = false;
            this.viewFunctions.OptionsBehavior.Editable = false;
            this.viewFunctions.OptionsFind.AlwaysVisible = true;
            this.viewFunctions.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.viewFunctions.OptionsFind.FindFilterColumns = "FunctionCode;FunctionName;FormName;CategoryName;PageName;GroupName";
            this.viewFunctions.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewFunctions.OptionsView.ShowGroupPanel = false;
            this.viewFunctions.OptionsView.ShowIndicator = false;
            //
            // colFunctionCode
            //
            this.colFunctionCode.Caption = "Mã chức năng";
            this.colFunctionCode.FieldName = "FunctionCode";
            this.colFunctionCode.Name = "colFunctionCode";
            this.colFunctionCode.Visible = true;
            this.colFunctionCode.VisibleIndex = 0;
            this.colFunctionCode.Width = 140;
            //
            // colFunctionName
            //
            this.colFunctionName.Caption = "Tên chức năng";
            this.colFunctionName.FieldName = "FunctionName";
            this.colFunctionName.Name = "colFunctionName";
            this.colFunctionName.Visible = true;
            this.colFunctionName.VisibleIndex = 1;
            this.colFunctionName.Width = 220;
            //
            // colFunctionForm
            //
            this.colFunctionForm.Caption = "Form";
            this.colFunctionForm.FieldName = "FormName";
            this.colFunctionForm.Name = "colFunctionForm";
            this.colFunctionForm.Visible = true;
            this.colFunctionForm.VisibleIndex = 2;
            this.colFunctionForm.Width = 210;
            //
            // colFunctionCategory
            //
            this.colFunctionCategory.Caption = "Danh mục";
            this.colFunctionCategory.FieldName = "CategoryName";
            this.colFunctionCategory.Name = "colFunctionCategory";
            this.colFunctionCategory.Visible = true;
            this.colFunctionCategory.VisibleIndex = 3;
            this.colFunctionCategory.Width = 120;
            //
            // colFunctionPage
            //
            this.colFunctionPage.Caption = "Trang menu";
            this.colFunctionPage.FieldName = "PageName";
            this.colFunctionPage.Name = "colFunctionPage";
            this.colFunctionPage.Visible = true;
            this.colFunctionPage.VisibleIndex = 4;
            this.colFunctionPage.Width = 120;
            //
            // colFunctionGroup
            //
            this.colFunctionGroup.Caption = "Nhóm menu";
            this.colFunctionGroup.FieldName = "GroupName";
            this.colFunctionGroup.Name = "colFunctionGroup";
            this.colFunctionGroup.Visible = true;
            this.colFunctionGroup.VisibleIndex = 5;
            this.colFunctionGroup.Width = 160;
            // 
            // grdActions
            // 
            this.grdActions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdActions.Location = new System.Drawing.Point(12, 0);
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
            this.colControlName.Caption = "Control";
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
            this.btnSelectAll.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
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
            this.btnUnselectAll.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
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
            this.btnSave.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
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
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlToolbar);
            this.MinimumSize = new System.Drawing.Size(850, 450);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "FrmFunctionAction";
            this.Text = "Đồng bộ action của màn hình";
            this.Load += new System.EventHandler(this.FrmFunctionAction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cboFunction.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFunctions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdActions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewActions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToolbar)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlContent)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlToolbar;
        private DevExpress.XtraEditors.PanelControl pnlContent;
        private DevExpress.XtraEditors.SearchLookUpEdit cboFunction;
        private DevExpress.XtraGrid.Views.Grid.GridView viewFunctions;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionCode;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionName;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionForm;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionCategory;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionPage;
        private DevExpress.XtraGrid.Columns.GridColumn colFunctionGroup;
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
