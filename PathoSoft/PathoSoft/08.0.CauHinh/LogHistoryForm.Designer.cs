namespace PathoSoft
{
    partial class LogHistoryForm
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
            this.filterGroup = new DevExpress.XtraEditors.GroupControl();
            this.lblSoTieuBan = new DevExpress.XtraEditors.LabelControl();
            this.txtSoTieuBan = new DevExpress.XtraEditors.TextEdit();
            this.lblActionType = new DevExpress.XtraEditors.LabelControl();
            this.cmbActionType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblStartDate = new DevExpress.XtraEditors.LabelControl();
            this.dtpStartDate = new DevExpress.XtraEditors.DateEdit();
            this.lblEndDate = new DevExpress.XtraEditors.LabelControl();
            this.dtpEndDate = new DevExpress.XtraEditors.DateEdit();
            this.btnFilter = new DevExpress.XtraEditors.SimpleButton();
            this.btnClearFilter = new DevExpress.XtraEditors.SimpleButton();
            this.currentDataGroup = new DevExpress.XtraEditors.GroupControl();
            this.gridCurrentData = new DevExpress.XtraGrid.GridControl();
            this.gridViewCurrentData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.logGroup = new DevExpress.XtraEditors.GroupControl();
            this.gridLogs = new DevExpress.XtraGrid.GridControl();
            this.gridViewLogs = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.detailsGroup = new DevExpress.XtraEditors.GroupControl();
            this.rtbDetails = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.filterGroup)).BeginInit();
            this.filterGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoTieuBan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbActionType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpStartDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpStartDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEndDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEndDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.currentDataGroup)).BeginInit();
            this.currentDataGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCurrentData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCurrentData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logGroup)).BeginInit();
            this.logGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.detailsGroup)).BeginInit();
            this.detailsGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // filterGroup
            // 
            this.filterGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filterGroup.Controls.Add(this.lblSoTieuBan);
            this.filterGroup.Controls.Add(this.txtSoTieuBan);
            this.filterGroup.Controls.Add(this.lblActionType);
            this.filterGroup.Controls.Add(this.cmbActionType);
            this.filterGroup.Controls.Add(this.lblStartDate);
            this.filterGroup.Controls.Add(this.dtpStartDate);
            this.filterGroup.Controls.Add(this.lblEndDate);
            this.filterGroup.Controls.Add(this.dtpEndDate);
            this.filterGroup.Controls.Add(this.btnFilter);
            this.filterGroup.Controls.Add(this.btnClearFilter);
            this.filterGroup.Location = new System.Drawing.Point(10, 10);
            this.filterGroup.Name = "filterGroup";
            this.filterGroup.Size = new System.Drawing.Size(960, 100);
            this.filterGroup.TabIndex = 0;
            this.filterGroup.Text = "Bộ lọc";
            // 
            // lblSoTieuBan
            // 
            this.lblSoTieuBan.Location = new System.Drawing.Point(10, 34);
            this.lblSoTieuBan.Name = "lblSoTieuBan";
            this.lblSoTieuBan.Size = new System.Drawing.Size(75, 16);
            this.lblSoTieuBan.TabIndex = 0;
            this.lblSoTieuBan.Text = "Số tiêu bản:";
            // 
            // txtSoTieuBan
            // 
            this.txtSoTieuBan.Location = new System.Drawing.Point(90, 30);
            this.txtSoTieuBan.Name = "txtSoTieuBan";
            this.txtSoTieuBan.Size = new System.Drawing.Size(150, 22);
            this.txtSoTieuBan.TabIndex = 1;
            // 
            // lblActionType
            // 
            this.lblActionType.Location = new System.Drawing.Point(250, 34);
            this.lblActionType.Name = "lblActionType";
            this.lblActionType.Size = new System.Drawing.Size(77, 16);
            this.lblActionType.TabIndex = 2;
            this.lblActionType.Text = "Loại thao tác:";
            // 
            // cmbActionType
            // 
            this.cmbActionType.Location = new System.Drawing.Point(330, 30);
            this.cmbActionType.Name = "cmbActionType";
            this.cmbActionType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbActionType.Properties.Items.AddRange(new object[] {
            "",
            "UPDATE",
            "DELETE"});
            this.cmbActionType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbActionType.Size = new System.Drawing.Size(150, 22);
            this.cmbActionType.TabIndex = 3;
            // 
            // lblStartDate
            // 
            this.lblStartDate.Location = new System.Drawing.Point(490, 34);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(50, 16);
            this.lblStartDate.TabIndex = 4;
            this.lblStartDate.Text = "Từ ngày:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.EditValue = null;
            this.dtpStartDate.Location = new System.Drawing.Point(570, 30);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpStartDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpStartDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dtpStartDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpStartDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dtpStartDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpStartDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dtpStartDate.Size = new System.Drawing.Size(150, 22);
            this.dtpStartDate.TabIndex = 5;
            // 
            // lblEndDate
            // 
            this.lblEndDate.Location = new System.Drawing.Point(730, 34);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(58, 16);
            this.lblEndDate.TabIndex = 6;
            this.lblEndDate.Text = "Đến ngày:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.EditValue = null;
            this.dtpEndDate.Location = new System.Drawing.Point(810, 30);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpEndDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpEndDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dtpEndDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpEndDate.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dtpEndDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtpEndDate.Properties.Mask.EditMask = "dd/MM/yyyy";
            this.dtpEndDate.Size = new System.Drawing.Size(150, 22);
            this.dtpEndDate.TabIndex = 7;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(810, 62);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(75, 25);
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Text = "Lọc";
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Location = new System.Drawing.Point(890, 62);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(75, 25);
            this.btnClearFilter.TabIndex = 9;
            this.btnClearFilter.Text = "Xóa lọc";
            this.btnClearFilter.Click += new System.EventHandler(this.BtnClearFilter_Click);
            // 
            // currentDataGroup
            // 
            this.currentDataGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.currentDataGroup.Controls.Add(this.gridCurrentData);
            this.currentDataGroup.Location = new System.Drawing.Point(10, 120);
            this.currentDataGroup.Name = "currentDataGroup";
            this.currentDataGroup.Size = new System.Drawing.Size(960, 150);
            this.currentDataGroup.TabIndex = 1;
            this.currentDataGroup.Text = "Dữ liệu hiện tại";
            // 
            // gridCurrentData
            // 
            this.gridCurrentData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCurrentData.Location = new System.Drawing.Point(2, 28);
            this.gridCurrentData.MainView = this.gridViewCurrentData;
            this.gridCurrentData.Name = "gridCurrentData";
            this.gridCurrentData.Size = new System.Drawing.Size(956, 120);
            this.gridCurrentData.TabIndex = 0;
            this.gridCurrentData.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewCurrentData});
            // 
            // gridViewCurrentData
            // 
            this.gridViewCurrentData.GridControl = this.gridCurrentData;
            this.gridViewCurrentData.Name = "gridViewCurrentData";
            this.gridViewCurrentData.OptionsBehavior.Editable = false;
            this.gridViewCurrentData.OptionsSelection.MultiSelect = false;
            this.gridViewCurrentData.OptionsView.ShowGroupPanel = false;
            // 
            // logGroup
            // 
            this.logGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.logGroup.Controls.Add(this.gridLogs);
            this.logGroup.Location = new System.Drawing.Point(10, 280);
            this.logGroup.Name = "logGroup";
            this.logGroup.Size = new System.Drawing.Size(960, 200);
            this.logGroup.TabIndex = 2;
            this.logGroup.Text = "Danh sách log";
            // 
            // gridLogs
            // 
            this.gridLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLogs.Location = new System.Drawing.Point(2, 28);
            this.gridLogs.MainView = this.gridViewLogs;
            this.gridLogs.Name = "gridLogs";
            this.gridLogs.Size = new System.Drawing.Size(956, 170);
            this.gridLogs.TabIndex = 0;
            this.gridLogs.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewLogs});
            // 
            // gridViewLogs
            // 
            this.gridViewLogs.GridControl = this.gridLogs;
            this.gridViewLogs.Name = "gridViewLogs";
            this.gridViewLogs.OptionsBehavior.Editable = false;
            this.gridViewLogs.OptionsSelection.MultiSelect = false;
            this.gridViewLogs.OptionsView.ShowGroupPanel = false;
            this.gridViewLogs.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.GridViewLogs_FocusedRowChanged);
            // 
            // detailsGroup
            // 
            this.detailsGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.detailsGroup.Controls.Add(this.rtbDetails);
            this.detailsGroup.Location = new System.Drawing.Point(10, 490);
            this.detailsGroup.Name = "detailsGroup";
            this.detailsGroup.Size = new System.Drawing.Size(960, 270);
            this.detailsGroup.TabIndex = 3;
            this.detailsGroup.Text = "Chi tiết thay đổi";
            // 
            // rtbDetails
            // 
            this.rtbDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDetails.Location = new System.Drawing.Point(2, 28);
            this.rtbDetails.Name = "rtbDetails";
            this.rtbDetails.ReadOnly = true;
            this.rtbDetails.Size = new System.Drawing.Size(956, 240);
            this.rtbDetails.TabIndex = 0;
            this.rtbDetails.Text = "";
            // 
            // LogHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 770);
            this.Controls.Add(this.detailsGroup);
            this.Controls.Add(this.logGroup);
            this.Controls.Add(this.currentDataGroup);
            this.Controls.Add(this.filterGroup);
            this.MinimumSize = new System.Drawing.Size(1000, 800);
            this.Name = "LogHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lịch sử thay đổi GPB_KETQUAGPB";
            this.Load += new System.EventHandler(this.LogHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.filterGroup)).EndInit();
            this.filterGroup.ResumeLayout(false);
            this.filterGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoTieuBan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbActionType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpStartDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpStartDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEndDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpEndDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.currentDataGroup)).EndInit();
            this.currentDataGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCurrentData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewCurrentData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logGroup)).EndInit();
            this.logGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.detailsGroup)).EndInit();
            this.detailsGroup.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl filterGroup;
        private DevExpress.XtraEditors.LabelControl lblSoTieuBan;
        private DevExpress.XtraEditors.TextEdit txtSoTieuBan;
        private DevExpress.XtraEditors.LabelControl lblActionType;
        private DevExpress.XtraEditors.ComboBoxEdit cmbActionType;
        private DevExpress.XtraEditors.LabelControl lblStartDate;
        private DevExpress.XtraEditors.DateEdit dtpStartDate;
        private DevExpress.XtraEditors.LabelControl lblEndDate;
        private DevExpress.XtraEditors.DateEdit dtpEndDate;
        private DevExpress.XtraEditors.SimpleButton btnFilter;
        private DevExpress.XtraEditors.SimpleButton btnClearFilter;
        private DevExpress.XtraEditors.GroupControl currentDataGroup;
        private DevExpress.XtraGrid.GridControl gridCurrentData;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewCurrentData;
        private DevExpress.XtraEditors.GroupControl logGroup;
        private DevExpress.XtraGrid.GridControl gridLogs;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewLogs;
        private DevExpress.XtraEditors.GroupControl detailsGroup;
        private System.Windows.Forms.RichTextBox rtbDetails;
    }
}
