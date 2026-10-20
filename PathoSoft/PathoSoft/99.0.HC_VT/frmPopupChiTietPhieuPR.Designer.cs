namespace PathoSoft
{
    partial class frmPopupChiTietPhieuPR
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
        private void InitializeComponent()
        {
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.comNCC = new DevExpress.XtraEditors.GridLookUpEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtTrangThai = new DevExpress.XtraEditors.TextEdit();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.dtptgMuonNhan = new DevExpress.XtraEditors.DateEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.txtGhiChu = new DevExpress.XtraEditors.TextEdit();
            this.lblMaHoachatVattu = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.txtMahieu = new DevExpress.XtraEditors.TextEdit();
            this.txtMoTa = new DevExpress.XtraEditors.TextEdit();
            this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
            this.gridDSHangHoa = new DevExpress.XtraGrid.GridControl();
            this.viewDSHangHoa = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn22 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn23 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn24 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.itemComDMHangHoa = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comNCC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtptgMuonNhan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtptgMuonNhan.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMahieu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
            this.groupControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDSHangHoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDSHangHoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemComDMHangHoa)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.panelControl2);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Margin = new System.Windows.Forms.Padding(4);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(1119, 185);
            this.groupControl1.TabIndex = 89;
            this.groupControl1.Text = "Thông tin chi tiết";
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.comNCC);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Controls.Add(this.txtTrangThai);
            this.panelControl2.Controls.Add(this.labelControl8);
            this.panelControl2.Controls.Add(this.dtptgMuonNhan);
            this.panelControl2.Controls.Add(this.labelControl7);
            this.panelControl2.Controls.Add(this.labelControl6);
            this.panelControl2.Controls.Add(this.txtGhiChu);
            this.panelControl2.Controls.Add(this.lblMaHoachatVattu);
            this.panelControl2.Controls.Add(this.labelControl5);
            this.panelControl2.Controls.Add(this.txtMahieu);
            this.panelControl2.Controls.Add(this.txtMoTa);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(2, 28);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1115, 155);
            this.panelControl2.TabIndex = 83;
            // 
            // comNCC
            // 
            this.comNCC.EditValue = "Chọn đơn vị tính";
            this.comNCC.Location = new System.Drawing.Point(148, 6);
            this.comNCC.Margin = new System.Windows.Forms.Padding(4);
            this.comNCC.Name = "comNCC";
            this.comNCC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.comNCC.Properties.Appearance.Options.UseFont = true;
            this.comNCC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comNCC.Properties.DisplayMember = "TenNhaCungCap";
            this.comNCC.Properties.NullText = "Chọn NCC";
            this.comNCC.Properties.PopupView = this.gridView2;
            this.comNCC.Properties.ValueMember = "MaNhaCungCap";
            this.comNCC.Size = new System.Drawing.Size(837, 28);
            this.comNCC.TabIndex = 112;
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn16,
            this.gridColumn17,
            this.gridColumn8,
            this.gridColumn9});
            this.gridView2.DetailHeight = 431;
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "Mã";
            this.gridColumn16.FieldName = "MaPhieuDeXuat";
            this.gridColumn16.MinWidth = 23;
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 0;
            this.gridColumn16.Width = 122;
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "Người đề xuất";
            this.gridColumn17.FieldName = "NguoiDeXuat";
            this.gridColumn17.MinWidth = 23;
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn17.Visible = true;
            this.gridColumn17.VisibleIndex = 1;
            this.gridColumn17.Width = 140;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Mô tả";
            this.gridColumn8.FieldName = "MoTa";
            this.gridColumn8.MinWidth = 23;
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 2;
            this.gridColumn8.Width = 296;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "GhiChu";
            this.gridColumn9.FieldName = "GhiChu";
            this.gridColumn9.MinWidth = 23;
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 3;
            this.gridColumn9.Width = 304;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(38, 10);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(106, 20);
            this.labelControl2.TabIndex = 111;
            this.labelControl2.Text = "Phiếu đề xuât:";
            // 
            // txtTrangThai
            // 
            this.txtTrangThai.EditValue = "";
            this.txtTrangThai.Enabled = false;
            this.txtTrangThai.Location = new System.Drawing.Point(823, 113);
            this.txtTrangThai.Margin = new System.Windows.Forms.Padding(4);
            this.txtTrangThai.Name = "txtTrangThai";
            this.txtTrangThai.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtTrangThai.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtTrangThai.Properties.Appearance.Options.UseFont = true;
            this.txtTrangThai.Properties.Appearance.Options.UseForeColor = true;
            this.txtTrangThai.Properties.ReadOnly = true;
            this.txtTrangThai.Size = new System.Drawing.Size(162, 30);
            this.txtTrangThai.TabIndex = 104;
            this.txtTrangThai.Tag = "";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(690, 118);
            this.labelControl8.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(125, 20);
            this.labelControl8.TabIndex = 96;
            this.labelControl8.Text = "Trạng thái phiếu:";
            // 
            // dtptgMuonNhan
            // 
            this.dtptgMuonNhan.EditValue = null;
            this.dtptgMuonNhan.EnterMoveNextControl = true;
            this.dtptgMuonNhan.Location = new System.Drawing.Point(849, 42);
            this.dtptgMuonNhan.Margin = new System.Windows.Forms.Padding(4);
            this.dtptgMuonNhan.Name = "dtptgMuonNhan";
            this.dtptgMuonNhan.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.dtptgMuonNhan.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dtptgMuonNhan.Properties.Appearance.Options.UseFont = true;
            this.dtptgMuonNhan.Properties.Appearance.Options.UseForeColor = true;
            this.dtptgMuonNhan.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.dtptgMuonNhan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtptgMuonNhan.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtptgMuonNhan.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
            this.dtptgMuonNhan.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtptgMuonNhan.Properties.EditFormat.FormatString = "dd/MM/yyyy";
            this.dtptgMuonNhan.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dtptgMuonNhan.Properties.MaskSettings.Set("mask", "dd/MM/yyyy");
            this.dtptgMuonNhan.Size = new System.Drawing.Size(136, 28);
            this.dtptgMuonNhan.TabIndex = 95;
            this.dtptgMuonNhan.Tag = "";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(609, 44);
            this.labelControl7.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(235, 24);
            this.labelControl7.TabIndex = 94;
            this.labelControl7.Text = "TG nhận hàng mong muốn:";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(31, 118);
            this.labelControl6.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(59, 20);
            this.labelControl6.TabIndex = 93;
            this.labelControl6.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.EditValue = "";
            this.txtGhiChu.Location = new System.Drawing.Point(99, 113);
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(4);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtGhiChu.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtGhiChu.Properties.Appearance.Options.UseFont = true;
            this.txtGhiChu.Properties.Appearance.Options.UseForeColor = true;
            this.txtGhiChu.Size = new System.Drawing.Size(567, 30);
            this.txtGhiChu.TabIndex = 92;
            this.txtGhiChu.Tag = "text";
            // 
            // lblMaHoachatVattu
            // 
            this.lblMaHoachatVattu.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblMaHoachatVattu.Appearance.Options.UseFont = true;
            this.lblMaHoachatVattu.Location = new System.Drawing.Point(12, 46);
            this.lblMaHoachatVattu.Margin = new System.Windows.Forms.Padding(4);
            this.lblMaHoachatVattu.Name = "lblMaHoachatVattu";
            this.lblMaHoachatVattu.Size = new System.Drawing.Size(84, 20);
            this.lblMaHoachatVattu.TabIndex = 46;
            this.lblMaHoachatVattu.Text = "Mã phiếu: *";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(44, 82);
            this.labelControl5.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(47, 20);
            this.labelControl5.TabIndex = 46;
            this.labelControl5.Text = "Mô tả:";
            // 
            // txtMahieu
            // 
            this.txtMahieu.EditValue = "";
            this.txtMahieu.Location = new System.Drawing.Point(99, 41);
            this.txtMahieu.Margin = new System.Windows.Forms.Padding(4);
            this.txtMahieu.Name = "txtMahieu";
            this.txtMahieu.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtMahieu.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtMahieu.Properties.Appearance.Options.UseFont = true;
            this.txtMahieu.Properties.Appearance.Options.UseForeColor = true;
            this.txtMahieu.Properties.ReadOnly = true;
            this.txtMahieu.Size = new System.Drawing.Size(183, 30);
            this.txtMahieu.TabIndex = 0;
            this.txtMahieu.Tag = "text";
            // 
            // txtMoTa
            // 
            this.txtMoTa.EditValue = "";
            this.txtMoTa.Location = new System.Drawing.Point(99, 77);
            this.txtMoTa.Margin = new System.Windows.Forms.Padding(4);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtMoTa.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txtMoTa.Properties.Appearance.Options.UseFont = true;
            this.txtMoTa.Properties.Appearance.Options.UseForeColor = true;
            this.txtMoTa.Size = new System.Drawing.Size(886, 30);
            this.txtMoTa.TabIndex = 7;
            this.txtMoTa.Tag = "text";
            // 
            // groupControl3
            // 
            this.groupControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupControl3.Appearance.Options.UseFont = true;
            this.groupControl3.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 11F);
            this.groupControl3.AppearanceCaption.Options.UseFont = true;
            this.groupControl3.Controls.Add(this.gridDSHangHoa);
            this.groupControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl3.Location = new System.Drawing.Point(0, 185);
            this.groupControl3.Margin = new System.Windows.Forms.Padding(4);
            this.groupControl3.Name = "groupControl3";
            this.groupControl3.Size = new System.Drawing.Size(1119, 406);
            this.groupControl3.TabIndex = 91;
            this.groupControl3.Text = "Nội dung phiếu PR";
            // 
            // gridDSHangHoa
            // 
            this.gridDSHangHoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDSHangHoa.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.gridDSHangHoa.Location = new System.Drawing.Point(2, 28);
            this.gridDSHangHoa.MainView = this.viewDSHangHoa;
            this.gridDSHangHoa.Margin = new System.Windows.Forms.Padding(4);
            this.gridDSHangHoa.Name = "gridDSHangHoa";
            this.gridDSHangHoa.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.itemComDMHangHoa});
            this.gridDSHangHoa.Size = new System.Drawing.Size(1115, 376);
            this.gridDSHangHoa.TabIndex = 50;
            this.gridDSHangHoa.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewDSHangHoa});
            // 
            // viewDSHangHoa
            // 
            this.viewDSHangHoa.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.Empty.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.viewDSHangHoa.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.viewDSHangHoa.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.EvenRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.EvenRow.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.EvenRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.FilterPanel.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FilterPanel.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.viewDSHangHoa.Appearance.FixedLine.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.FocusedCell.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FocusedCell.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(171)))), ((int)(((byte)(177)))));
            this.viewDSHangHoa.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.FocusedRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FocusedRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.viewDSHangHoa.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.FooterPanel.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.FooterPanel.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.viewDSHangHoa.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.viewDSHangHoa.Appearance.GroupButton.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.GroupButton.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.viewDSHangHoa.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.viewDSHangHoa.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.GroupFooter.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.GroupFooter.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.GroupPanel.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.GroupPanel.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.viewDSHangHoa.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.viewDSHangHoa.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.GroupRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.GroupRow.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.GroupRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.viewDSHangHoa.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.viewDSHangHoa.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.viewDSHangHoa.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.Options.UseFont = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.viewDSHangHoa.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.viewDSHangHoa.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.viewDSHangHoa.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.viewDSHangHoa.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(211)))), ((int)(((byte)(215)))));
            this.viewDSHangHoa.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.viewDSHangHoa.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.viewDSHangHoa.Appearance.HorzLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.viewDSHangHoa.Appearance.HorzLine.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.HorzLine.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.OddRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.OddRow.Options.UseBorderColor = true;
            this.viewDSHangHoa.Appearance.OddRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.viewDSHangHoa.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.viewDSHangHoa.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.viewDSHangHoa.Appearance.Preview.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.Preview.Options.UseFont = true;
            this.viewDSHangHoa.Appearance.Preview.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.Row.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.Row.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.viewDSHangHoa.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.RowSeparator.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(201)))), ((int)(((byte)(207)))));
            this.viewDSHangHoa.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.viewDSHangHoa.Appearance.SelectedRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.SelectedRow.Options.UseForeColor = true;
            this.viewDSHangHoa.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.viewDSHangHoa.Appearance.TopNewRow.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.viewDSHangHoa.Appearance.VertLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.viewDSHangHoa.Appearance.VertLine.Options.UseBackColor = true;
            this.viewDSHangHoa.Appearance.VertLine.Options.UseBorderColor = true;
            this.viewDSHangHoa.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn25,
            this.gridColumn7,
            this.gridColumn22,
            this.gridColumn23,
            this.gridColumn24});
            this.viewDSHangHoa.DetailHeight = 431;
            this.viewDSHangHoa.GridControl = this.gridDSHangHoa;
            this.viewDSHangHoa.Name = "viewDSHangHoa";
            this.viewDSHangHoa.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.viewDSHangHoa.OptionsBehavior.Editable = false;
            this.viewDSHangHoa.OptionsBehavior.ReadOnly = true;
            this.viewDSHangHoa.OptionsEditForm.PopupEditFormWidth = 933;
            this.viewDSHangHoa.OptionsView.EnableAppearanceEvenRow = true;
            this.viewDSHangHoa.OptionsView.EnableAppearanceOddRow = true;
            this.viewDSHangHoa.OptionsView.ShowAutoFilterRow = true;
            this.viewDSHangHoa.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "RowState";
            this.gridColumn4.FieldName = "RowState";
            this.gridColumn4.MinWidth = 23;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            this.gridColumn4.Width = 87;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Mã hàng hóa";
            this.gridColumn2.FieldName = "MaHangHoa";
            this.gridColumn2.MinWidth = 23;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsColumn.AllowEdit = false;
            this.gridColumn2.OptionsColumn.ReadOnly = true;
            this.gridColumn2.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 1;
            this.gridColumn2.Width = 117;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Tên hàng hóa";
            this.gridColumn3.FieldName = "TenHangHoa";
            this.gridColumn3.MinWidth = 23;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsColumn.AllowEdit = false;
            this.gridColumn3.OptionsColumn.ReadOnly = true;
            this.gridColumn3.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            this.gridColumn3.Width = 233;
            // 
            // gridColumn25
            // 
            this.gridColumn25.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 11F);
            this.gridColumn25.AppearanceCell.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridColumn25.AppearanceCell.Options.UseFont = true;
            this.gridColumn25.AppearanceCell.Options.UseForeColor = true;
            this.gridColumn25.Caption = "Slg";
            this.gridColumn25.FieldName = "SoLuong";
            this.gridColumn25.MinWidth = 23;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.OptionsColumn.AllowEdit = false;
            this.gridColumn25.OptionsColumn.ReadOnly = true;
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 3;
            this.gridColumn25.Width = 87;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "ĐVT cơ sở";
            this.gridColumn7.FieldName = "TenDonViTinh";
            this.gridColumn7.MinWidth = 23;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.OptionsColumn.AllowEdit = false;
            this.gridColumn7.OptionsColumn.ReadOnly = true;
            this.gridColumn7.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 4;
            this.gridColumn7.Width = 93;
            // 
            // gridColumn22
            // 
            this.gridColumn22.Caption = "ĐVT nhỏ nhất";
            this.gridColumn22.FieldName = "TenDonViTinhNhoNhat";
            this.gridColumn22.MinWidth = 23;
            this.gridColumn22.Name = "gridColumn22";
            this.gridColumn22.OptionsColumn.ReadOnly = true;
            this.gridColumn22.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn22.Visible = true;
            this.gridColumn22.VisibleIndex = 5;
            this.gridColumn22.Width = 93;
            // 
            // gridColumn23
            // 
            this.gridColumn23.Caption = "Nhà sản xuất";
            this.gridColumn23.FieldName = "TenNhaSanXuat";
            this.gridColumn23.MinWidth = 23;
            this.gridColumn23.Name = "gridColumn23";
            this.gridColumn23.OptionsColumn.ReadOnly = true;
            this.gridColumn23.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn23.Visible = true;
            this.gridColumn23.VisibleIndex = 6;
            this.gridColumn23.Width = 140;
            // 
            // gridColumn24
            // 
            this.gridColumn24.Caption = "Phân loại";
            this.gridColumn24.FieldName = "TenPhanLoai";
            this.gridColumn24.MinWidth = 23;
            this.gridColumn24.Name = "gridColumn24";
            this.gridColumn24.OptionsColumn.ReadOnly = true;
            this.gridColumn24.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn24.Visible = true;
            this.gridColumn24.VisibleIndex = 7;
            this.gridColumn24.Width = 117;
            // 
            // itemComDMHangHoa
            // 
            this.itemComDMHangHoa.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.itemComDMHangHoa.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TenHangHoa", "Tên vật tư", 23, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TenDonViTinh", "ĐVT", 23, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MaHangHoa", "Name9", 23, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.itemComDMHangHoa.DisplayMember = "TenHangHoa";
            this.itemComDMHangHoa.Name = "itemComDMHangHoa";
            this.itemComDMHangHoa.NullText = "Chọn mặt hàng cần mua";
            this.itemComDMHangHoa.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.itemComDMHangHoa.ValueMember = "MaHangHoa";
            // 
            // frmPopupChiTietPhieuPR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1119, 591);
            this.Controls.Add(this.groupControl3);
            this.Controls.Add(this.groupControl1);
            this.Name = "frmPopupChiTietPhieuPR";
            this.Text = "Chi tiết phiếu đề xuất";
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comNCC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtptgMuonNhan.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtptgMuonNhan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGhiChu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMahieu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
            this.groupControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDSHangHoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDSHangHoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemComDMHangHoa)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.GridLookUpEdit comNCC;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtTrangThai;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.DateEdit dtptgMuonNhan;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit txtGhiChu;
        private DevExpress.XtraEditors.LabelControl lblMaHoachatVattu;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.TextEdit txtMahieu;
        private DevExpress.XtraEditors.TextEdit txtMoTa;
        private DevExpress.XtraEditors.GroupControl groupControl3;
        private DevExpress.XtraGrid.GridControl gridDSHangHoa;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDSHangHoa;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn22;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn23;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn24;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit itemComDMHangHoa;
    }
}
