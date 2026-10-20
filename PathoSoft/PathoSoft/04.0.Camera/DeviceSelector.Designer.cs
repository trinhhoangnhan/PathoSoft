namespace PathoSoft
{
    partial class DeviceSelector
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
            this.deviceGrid = new DevExpress.XtraGrid.GridControl();
            this.deviceView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDeviceName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.deviceGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deviceView)).BeginInit();
            this.SuspendLayout();
            // 
            // deviceGrid
            // 
            this.deviceGrid.Location = new System.Drawing.Point(10, 9);
            this.deviceGrid.MainView = this.deviceView;
            this.deviceGrid.Name = "deviceGrid";
            this.deviceGrid.Size = new System.Drawing.Size(420, 130);
            this.deviceGrid.TabIndex = 0;
            this.deviceGrid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.deviceView});
            this.deviceGrid.DoubleClick += new System.EventHandler(this.deviceGrid_DoubleClick);
            // 
            // deviceView
            // 
            this.deviceView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDeviceName});
            this.deviceView.GridControl = this.deviceGrid;
            this.deviceView.Name = "deviceView";
            this.deviceView.OptionsBehavior.AutoPopulateColumns = false;
            this.deviceView.OptionsBehavior.Editable = false;
            this.deviceView.OptionsFind.AlwaysVisible = true;
            this.deviceView.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.deviceView.OptionsFind.FindFilterColumns = "*";
            this.deviceView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.deviceView.OptionsSelection.MultiSelect = false;
            this.deviceView.OptionsView.ShowGroupPanel = false;
            // 
            // colDeviceName
            // 
            this.colDeviceName.Caption = "Tên thiết bị";
            this.colDeviceName.FieldName = "DeviceName";
            this.colDeviceName.Name = "colDeviceName";
            this.colDeviceName.Visible = true;
            this.colDeviceName.VisibleIndex = 0;
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(244, 146);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(90, 30);
            this.okButton.TabIndex = 1;
            this.okButton.Text = "Đồng ý";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(340, 146);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(90, 30);
            this.cancelButton.TabIndex = 2;
            this.cancelButton.Text = "Hủy";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // DeviceSelector
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(440, 185);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.deviceGrid);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DeviceSelector";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn thiết bị camera";
            ((System.ComponentModel.ISupportInitialize)(this.deviceGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deviceView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private DevExpress.XtraGrid.GridControl deviceGrid;
        private DevExpress.XtraGrid.Views.Grid.GridView deviceView;
        private DevExpress.XtraGrid.Columns.GridColumn colDeviceName;
    }
}
