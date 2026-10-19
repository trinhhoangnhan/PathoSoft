// File: PathoSoft/08.0.CauHinh/frm_ThemDVu.designer.cs
// Version: v2026.10.17.41
// Updated: 2026-10-17
// Changes: Add a DevExpress searchable default sample-size editor and grid column in the existing service form.

namespace PathoSoft
{
    partial class frm_ThemDVu
    {
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.grdDSDV = new DevExpress.XtraGrid.GridControl();
            this.gvDSDV = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colNoiThucHienMacDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDDCoDinhMacDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHoaChatNhuomMacDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKichThuocMauMacDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnUpd = new DevExpress.XtraEditors.SimpleButton();
            this.txtMaDV = new DevExpress.XtraEditors.TextEdit();
            this.labTVi = new DevExpress.XtraEditors.LabelControl();
            this.btnXoa = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.comKichThuocMauMacDinh = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gvKichThuocMauMacDinh = new PathoSoft.Controls.ExtraGridView();
            this.colKichThuocMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKichThuocTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblKichThuocMauMacDinh = new DevExpress.XtraEditors.LabelControl();
            this.comNoiThucHienMacDinh = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gvNoiThucHienMacDinh = new PathoSoft.Controls.ExtraGridView();
            this.colNoiMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNoiTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.comHoaChatNhuomMacDinh = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.lblNoiThucHienMacDinh = new DevExpress.XtraEditors.LabelControl();
            this.lblHoaChatNhuomMacDinh = new DevExpress.XtraEditors.LabelControl();
            this.txtTenDvuShort = new DevExpress.XtraEditors.TextEdit();
            this.comLoaiDvu = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView1 = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.comDDCoDinh = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView3 = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn16 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn17 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl21 = new DevExpress.XtraEditors.LabelControl();
            this.lblFlatDaCo = new DevExpress.XtraEditors.LabelControl();
            this.txtTenDVu = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnDongBoHIS = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdDSDV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDSDV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDV.Properties)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comKichThuocMauMacDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKichThuocMauMacDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comNoiThucHienMacDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvNoiThucHienMacDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comHoaChatNhuomMacDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDvuShort.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiDvu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDDCoDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDVu.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            // 
            // grdDSDV
            // 
            this.grdDSDV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDSDV.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.grdDSDV.Location = new System.Drawing.Point(2, 2);
            this.grdDSDV.MainView = this.gvDSDV;
            this.grdDSDV.Margin = new System.Windows.Forms.Padding(4);
            this.grdDSDV.Name = "grdDSDV";
            this.grdDSDV.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemMemoEdit1});
            this.grdDSDV.Size = new System.Drawing.Size(1167, 449);
            this.grdDSDV.TabIndex = 0;
            this.grdDSDV.TabStop = false;
            this.grdDSDV.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDSDV});
            this.grdDSDV.Click += new System.EventHandler(this.grdVietTat_Click);
            // 
            // gvDSDV
            // 
            this.gvDSDV.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.colNoiThucHienMacDinh,
            this.colDDCoDinhMacDinh,
            this.colHoaChatNhuomMacDinh,
            this.colKichThuocMauMacDinh});
            this.gvDSDV.DetailHeight = 431;
            this.gvDSDV.GridControl = this.grdDSDV;
            this.gvDSDV.IndicatorWidth = 47;
            this.gvDSDV.Name = "gvDSDV";
            this.gvDSDV.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvDSDV.OptionsBehavior.Editable = false;
            this.gvDSDV.OptionsCustomization.AllowRowSizing = true;
            this.gvDSDV.OptionsEditForm.PopupEditFormWidth = 933;
            this.gvDSDV.OptionsView.ShowAutoFilterRow = true;
            this.gvDSDV.OptionsView.ShowGroupPanel = false;
            this.gvDSDV.RowHeight = 31;
            this.gvDSDV.CustomDrawRowIndicator += new DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventHandler(this.gvVietTat_CustomDrawRowIndicator);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "gridColumn1";
            this.gridColumn1.FieldName = "recid";
            this.gridColumn1.MinWidth = 23;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Width = 87;
            // 
            // gridColumn2
            // 
            this.gridColumn2.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gridColumn2.AppearanceCell.Options.UseFont = true;
            this.gridColumn2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridColumn2.AppearanceHeader.Options.UseFont = true;
            this.gridColumn2.Caption = "Mã ĐV";
            this.gridColumn2.FieldName = "DVuCode";
            this.gridColumn2.MinWidth = 23;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 64;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gridColumn3.AppearanceCell.Options.UseFont = true;
            this.gridColumn3.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.gridColumn3.AppearanceHeader.Options.UseFont = true;
            this.gridColumn3.Caption = "Tên dịch vụ";
            this.gridColumn3.ColumnEdit = this.repositoryItemMemoEdit1;
            this.gridColumn3.FieldName = "TenDVu";
            this.gridColumn3.MinWidth = 23;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            this.gridColumn3.Width = 469;
            // 
            // repositoryItemMemoEdit1
            // 
            this.repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // colNoiThucHienMacDinh
            // 
            this.colNoiThucHienMacDinh.Caption = "Nơi thực hiện mặc định";
            this.colNoiThucHienMacDinh.FieldName = "TenNoiThucHienMacDinh";
            this.colNoiThucHienMacDinh.Name = "colNoiThucHienMacDinh";
            this.colNoiThucHienMacDinh.Visible = true;
            this.colNoiThucHienMacDinh.VisibleIndex = 2;
            this.colNoiThucHienMacDinh.Width = 180;
            // 
            // colDDCoDinhMacDinh
            // 
            this.colDDCoDinhMacDinh.Caption = "Dung dịch cố định mặc định";
            this.colDDCoDinhMacDinh.FieldName = "TenDDCoDinhMacDinh";
            this.colDDCoDinhMacDinh.Name = "colDDCoDinhMacDinh";
            this.colDDCoDinhMacDinh.Visible = true;
            this.colDDCoDinhMacDinh.VisibleIndex = 3;
            this.colDDCoDinhMacDinh.Width = 180;
            // 
            // colHoaChatNhuomMacDinh
            // 
            this.colHoaChatNhuomMacDinh.Caption = "Mã hóa chất mặc định";
            this.colHoaChatNhuomMacDinh.FieldName = "IDMarkerMacDinh";
            this.colHoaChatNhuomMacDinh.Name = "colHoaChatNhuomMacDinh";
            this.colHoaChatNhuomMacDinh.Visible = true;
            this.colHoaChatNhuomMacDinh.VisibleIndex = 4;
            this.colHoaChatNhuomMacDinh.Width = 140;
            // 
            // colKichThuocMauMacDinh
            // 
            this.colKichThuocMauMacDinh.Caption = "Kích thước mẫu mặc định";
            this.colKichThuocMauMacDinh.FieldName = "TenKichThuocMauMacDinh";
            this.colKichThuocMauMacDinh.Name = "colKichThuocMauMacDinh";
            this.colKichThuocMauMacDinh.Visible = true;
            this.colKichThuocMauMacDinh.VisibleIndex = 5;
            this.colKichThuocMauMacDinh.Width = 180;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.AutoHeight = false;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // btnThem
            // 
            this.btnThem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThem.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnThem.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnThem.Appearance.ForeColor = System.Drawing.Color.Green;
            this.btnThem.Appearance.Options.UseBackColor = true;
            this.btnThem.Appearance.Options.UseFont = true;
            this.btnThem.Appearance.Options.UseForeColor = true;
            this.btnThem.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThem.Location = new System.Drawing.Point(415, 226);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(88, 47);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Lưu";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnUpd
            // 
            this.btnUpd.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnUpd.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnUpd.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnUpd.Appearance.Options.UseBackColor = true;
            this.btnUpd.Appearance.Options.UseForeColor = true;
            this.btnUpd.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnUpd.Location = new System.Drawing.Point(520, 226);
            this.btnUpd.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpd.Name = "btnUpd";
            this.btnUpd.Size = new System.Drawing.Size(88, 47);
            this.btnUpd.TabIndex = 3;
            this.btnUpd.TabStop = false;
            this.btnUpd.Text = "Cập Nhật";
            this.btnUpd.Click += new System.EventHandler(this.simSA_Click);
            // 
            // txtMaDV
            // 
            this.txtMaDV.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtMaDV.Location = new System.Drawing.Point(118, 12);
            this.txtMaDV.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaDV.Name = "txtMaDV";
            this.txtMaDV.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtMaDV.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtMaDV.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMaDV.Properties.Appearance.Options.UseBackColor = true;
            this.txtMaDV.Properties.Appearance.Options.UseFont = true;
            this.txtMaDV.Properties.Appearance.Options.UseForeColor = true;
            this.txtMaDV.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtMaDV.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtMaDV.Properties.AutoHeight = false;
            this.txtMaDV.Size = new System.Drawing.Size(192, 38);
            this.txtMaDV.TabIndex = 0;
            // 
            // labTVi
            // 
            this.labTVi.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labTVi.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labTVi.Appearance.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTVi.Appearance.Options.UseBackColor = true;
            this.labTVi.Appearance.Options.UseFont = true;
            this.labTVi.Location = new System.Drawing.Point(9, 20);
            this.labTVi.Margin = new System.Windows.Forms.Padding(4);
            this.labTVi.Name = "labTVi";
            this.labTVi.Size = new System.Drawing.Size(101, 22);
            this.labTVi.TabIndex = 6;
            this.labTVi.Text = "Mã Dịch Vụ:";
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnXoa.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnXoa.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnXoa.Appearance.Options.UseBackColor = true;
            this.btnXoa.Appearance.Options.UseForeColor = true;
            this.btnXoa.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnXoa.Location = new System.Drawing.Point(695, 226);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(88, 47);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.TabStop = false;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.simXA_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThoat.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnThoat.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnThoat.Appearance.Options.UseBackColor = true;
            this.btnThoat.Appearance.Options.UseForeColor = true;
            this.btnThoat.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThoat.Location = new System.Drawing.Point(1069, 226);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(88, 47);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.TabStop = false;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.panelControl2);
            this.panel1.Controls.Add(this.panelControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1171, 735);
            this.panel1.TabIndex = 9;
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.grdDSDV);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(0, 282);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1171, 453);
            this.panelControl2.TabIndex = 1;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.comKichThuocMauMacDinh);
            this.panelControl1.Controls.Add(this.lblKichThuocMauMacDinh);
            this.panelControl1.Controls.Add(this.comNoiThucHienMacDinh);
            this.panelControl1.Controls.Add(this.comHoaChatNhuomMacDinh);
            this.panelControl1.Controls.Add(this.lblNoiThucHienMacDinh);
            this.panelControl1.Controls.Add(this.lblHoaChatNhuomMacDinh);
            this.panelControl1.Controls.Add(this.txtTenDvuShort);
            this.panelControl1.Controls.Add(this.comLoaiDvu);
            this.panelControl1.Controls.Add(this.labelControl2);
            this.panelControl1.Controls.Add(this.comDDCoDinh);
            this.panelControl1.Controls.Add(this.labelControl21);
            this.panelControl1.Controls.Add(this.lblFlatDaCo);
            this.panelControl1.Controls.Add(this.txtTenDVu);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Controls.Add(this.btnDongBoHIS);
            this.panelControl1.Controls.Add(this.btnRefet);
            this.panelControl1.Controls.Add(this.btnThoat);
            this.panelControl1.Controls.Add(this.txtMaDV);
            this.panelControl1.Controls.Add(this.btnXoa);
            this.panelControl1.Controls.Add(this.btnUpd);
            this.panelControl1.Controls.Add(this.labTVi);
            this.panelControl1.Controls.Add(this.btnThem);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1171, 282);
            this.panelControl1.TabIndex = 0;
            // 
            // comKichThuocMauMacDinh
            // 
            this.comKichThuocMauMacDinh.Location = new System.Drawing.Point(210, 176);
            this.comKichThuocMauMacDinh.Name = "comKichThuocMauMacDinh";
            this.comKichThuocMauMacDinh.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.comKichThuocMauMacDinh.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.comKichThuocMauMacDinh.Properties.Appearance.Options.UseFont = true;
            this.comKichThuocMauMacDinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comKichThuocMauMacDinh.Properties.DisplayMember = "TenKichThuocMau";
            this.comKichThuocMauMacDinh.Properties.NullText = "";
            this.comKichThuocMauMacDinh.Properties.PopupView = this.gvKichThuocMauMacDinh;
            this.comKichThuocMauMacDinh.Properties.ValueMember = "IDKichThuocMau";
            this.comKichThuocMauMacDinh.Size = new System.Drawing.Size(340, 28);
            this.comKichThuocMauMacDinh.TabIndex = 106;
            // 
            // gvKichThuocMauMacDinh
            // 
            this.gvKichThuocMauMacDinh.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colKichThuocMa,
            this.colKichThuocTen});
            this.gvKichThuocMauMacDinh.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gvKichThuocMauMacDinh.Name = "gvKichThuocMauMacDinh";
            this.gvKichThuocMauMacDinh.OptionsBehavior.Editable = false;
            this.gvKichThuocMauMacDinh.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.gvKichThuocMauMacDinh.OptionsFind.FindFilterColumns = "MaKichThuocMau;TenKichThuocMau";
            this.gvKichThuocMauMacDinh.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvKichThuocMauMacDinh.OptionsView.ShowGroupPanel = false;
            // 
            // colKichThuocMa
            // 
            this.colKichThuocMa.Caption = "Mã kích thước";
            this.colKichThuocMa.FieldName = "MaKichThuocMau";
            this.colKichThuocMa.Name = "colKichThuocMa";
            this.colKichThuocMa.Visible = true;
            this.colKichThuocMa.VisibleIndex = 0;
            this.colKichThuocMa.Width = 100;
            // 
            // colKichThuocTen
            // 
            this.colKichThuocTen.Caption = "Kích thước mẫu";
            this.colKichThuocTen.FieldName = "TenKichThuocMau";
            this.colKichThuocTen.Name = "colKichThuocTen";
            this.colKichThuocTen.Visible = true;
            this.colKichThuocTen.VisibleIndex = 1;
            this.colKichThuocTen.Width = 260;
            // 
            // lblKichThuocMauMacDinh
            // 
            this.lblKichThuocMauMacDinh.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblKichThuocMauMacDinh.Appearance.Options.UseFont = true;
            this.lblKichThuocMauMacDinh.Location = new System.Drawing.Point(7, 180);
            this.lblKichThuocMauMacDinh.Name = "lblKichThuocMauMacDinh";
            this.lblKichThuocMauMacDinh.Size = new System.Drawing.Size(223, 23);
            this.lblKichThuocMauMacDinh.TabIndex = 107;
            this.lblKichThuocMauMacDinh.Text = "Kích thước mẫu mặc định:";
            // 
            // comNoiThucHienMacDinh
            // 
            this.comNoiThucHienMacDinh.Location = new System.Drawing.Point(210, 136);
            this.comNoiThucHienMacDinh.Name = "comNoiThucHienMacDinh";
            this.comNoiThucHienMacDinh.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.comNoiThucHienMacDinh.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.comNoiThucHienMacDinh.Properties.Appearance.Options.UseFont = true;
            this.comNoiThucHienMacDinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comNoiThucHienMacDinh.Properties.DisplayMember = "TenNoiThucHien";
            this.comNoiThucHienMacDinh.Properties.NullText = "";
            this.comNoiThucHienMacDinh.Properties.PopupView = this.gvNoiThucHienMacDinh;
            this.comNoiThucHienMacDinh.Properties.ValueMember = "IDNoiThucHien";
            this.comNoiThucHienMacDinh.Size = new System.Drawing.Size(340, 28);
            this.comNoiThucHienMacDinh.TabIndex = 104;
            // 
            // gvNoiThucHienMacDinh
            // 
            this.gvNoiThucHienMacDinh.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoiMa,
            this.colNoiTen});
            this.gvNoiThucHienMacDinh.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gvNoiThucHienMacDinh.Name = "gvNoiThucHienMacDinh";
            this.gvNoiThucHienMacDinh.OptionsBehavior.Editable = false;
            this.gvNoiThucHienMacDinh.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.gvNoiThucHienMacDinh.OptionsFind.FindFilterColumns = "MaNoiThucHien;TenNoiThucHien";
            this.gvNoiThucHienMacDinh.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvNoiThucHienMacDinh.OptionsView.ShowGroupPanel = false;
            // 
            // colNoiMa
            // 
            this.colNoiMa.Caption = "Mã nơi thực hiện";
            this.colNoiMa.FieldName = "MaNoiThucHien";
            this.colNoiMa.Name = "colNoiMa";
            this.colNoiMa.Visible = true;
            this.colNoiMa.VisibleIndex = 0;
            this.colNoiMa.Width = 100;
            // 
            // colNoiTen
            // 
            this.colNoiTen.Caption = "Nơi thực hiện";
            this.colNoiTen.FieldName = "TenNoiThucHien";
            this.colNoiTen.Name = "colNoiTen";
            this.colNoiTen.Visible = true;
            this.colNoiTen.VisibleIndex = 1;
            this.colNoiTen.Width = 260;
            // 
            // comHoaChatNhuomMacDinh
            // 
            this.comHoaChatNhuomMacDinh.Location = new System.Drawing.Point(805, 136);
            this.comHoaChatNhuomMacDinh.Name = "comHoaChatNhuomMacDinh";
            this.comHoaChatNhuomMacDinh.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.comHoaChatNhuomMacDinh.Properties.Appearance.Options.UseFont = true;
            this.comHoaChatNhuomMacDinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comHoaChatNhuomMacDinh.Size = new System.Drawing.Size(355, 28);
            this.comHoaChatNhuomMacDinh.TabIndex = 105;
            // 
            // lblNoiThucHienMacDinh
            // 
            this.lblNoiThucHienMacDinh.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblNoiThucHienMacDinh.Appearance.Options.UseFont = true;
            this.lblNoiThucHienMacDinh.Location = new System.Drawing.Point(7, 140);
            this.lblNoiThucHienMacDinh.Name = "lblNoiThucHienMacDinh";
            this.lblNoiThucHienMacDinh.Size = new System.Drawing.Size(204, 23);
            this.lblNoiThucHienMacDinh.TabIndex = 108;
            this.lblNoiThucHienMacDinh.Text = "Nơi thực hiện mặc định:";
            // 
            // lblHoaChatNhuomMacDinh
            // 
            this.lblHoaChatNhuomMacDinh.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblHoaChatNhuomMacDinh.Appearance.Options.UseFont = true;
            this.lblHoaChatNhuomMacDinh.Location = new System.Drawing.Point(570, 140);
            this.lblHoaChatNhuomMacDinh.Name = "lblHoaChatNhuomMacDinh";
            this.lblHoaChatNhuomMacDinh.Size = new System.Drawing.Size(231, 23);
            this.lblHoaChatNhuomMacDinh.TabIndex = 109;
            this.lblHoaChatNhuomMacDinh.Text = "Hóa chất nhuộm mặc định:";
            // 
            // txtTenDvuShort
            // 
            this.txtTenDvuShort.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtTenDvuShort.Location = new System.Drawing.Point(424, 52);
            this.txtTenDvuShort.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenDvuShort.Name = "txtTenDvuShort";
            this.txtTenDvuShort.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtTenDvuShort.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtTenDvuShort.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtTenDvuShort.Properties.Appearance.Options.UseBackColor = true;
            this.txtTenDvuShort.Properties.Appearance.Options.UseFont = true;
            this.txtTenDvuShort.Properties.Appearance.Options.UseForeColor = true;
            this.txtTenDvuShort.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtTenDvuShort.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtTenDvuShort.Properties.AutoHeight = false;
            this.txtTenDvuShort.Size = new System.Drawing.Size(736, 38);
            this.txtTenDvuShort.TabIndex = 103;
            // 
            // comLoaiDvu
            // 
            this.comLoaiDvu.EditValue = "";
            this.comLoaiDvu.Location = new System.Drawing.Point(965, 96);
            this.comLoaiDvu.Margin = new System.Windows.Forms.Padding(4);
            this.comLoaiDvu.Name = "comLoaiDvu";
            this.comLoaiDvu.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.comLoaiDvu.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.comLoaiDvu.Properties.Appearance.Options.UseFont = true;
            this.comLoaiDvu.Properties.Appearance.Options.UseForeColor = true;
            this.comLoaiDvu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comLoaiDvu.Properties.DisplayMember = "TenLoai";
            this.comLoaiDvu.Properties.NullText = " ...";
            this.comLoaiDvu.Properties.PopupView = this.gridView1;
            this.comLoaiDvu.Properties.ValidateOnEnterKey = true;
            this.comLoaiDvu.Properties.ValueMember = "IDLoai";
            this.comLoaiDvu.Size = new System.Drawing.Size(194, 28);
            this.comLoaiDvu.TabIndex = 101;
            this.comLoaiDvu.Tag = "";
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6});
            this.gridView1.DetailHeight = 431;
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "ID";
            this.gridColumn4.FieldName = "IDLoai";
            this.gridColumn4.MinWidth = 23;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Width = 70;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Tên  loại";
            this.gridColumn5.FieldName = "TenLoai";
            this.gridColumn5.MinWidth = 23;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            this.gridColumn5.Width = 378;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Ký Hiệu";
            this.gridColumn6.FieldName = "MaSo";
            this.gridColumn6.MinWidth = 23;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 1;
            this.gridColumn6.Width = 87;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(836, 99);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(122, 23);
            this.labelControl2.TabIndex = 102;
            this.labelControl2.Text = "Loại dịch vụ:";
            // 
            // comDDCoDinh
            // 
            this.comDDCoDinh.EditValue = "...";
            this.comDDCoDinh.Location = new System.Drawing.Point(210, 95);
            this.comDDCoDinh.Margin = new System.Windows.Forms.Padding(4);
            this.comDDCoDinh.Name = "comDDCoDinh";
            this.comDDCoDinh.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comDDCoDinh.Properties.Appearance.Options.UseFont = true;
            this.comDDCoDinh.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.comDDCoDinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comDDCoDinh.Properties.DisplayMember = "TenDungDichCD";
            this.comDDCoDinh.Properties.NullText = " ...";
            this.comDDCoDinh.Properties.PopupView = this.gridView3;
            this.comDDCoDinh.Properties.ValidateOnEnterKey = true;
            this.comDDCoDinh.Properties.ValueMember = "IDDungDichCD";
            this.comDDCoDinh.Size = new System.Drawing.Size(573, 30);
            this.comDDCoDinh.TabIndex = 72;
            this.comDDCoDinh.Tag = "";
            // 
            // gridView3
            // 
            this.gridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn16,
            this.gridColumn17});
            this.gridView3.DetailHeight = 431;
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn16
            // 
            this.gridColumn16.Caption = "Mã DD";
            this.gridColumn16.FieldName = "IDDungDichCD";
            this.gridColumn16.MinWidth = 23;
            this.gridColumn16.Name = "gridColumn16";
            this.gridColumn16.Visible = true;
            this.gridColumn16.VisibleIndex = 0;
            this.gridColumn16.Width = 58;
            // 
            // gridColumn17
            // 
            this.gridColumn17.Caption = "Tên dung dịch";
            this.gridColumn17.FieldName = "TenDungDichCD";
            this.gridColumn17.MinWidth = 23;
            this.gridColumn17.Name = "gridColumn17";
            this.gridColumn17.Visible = true;
            this.gridColumn17.VisibleIndex = 1;
            this.gridColumn17.Width = 390;
            // 
            // labelControl21
            // 
            this.labelControl21.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl21.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl21.Appearance.Options.UseFont = true;
            this.labelControl21.Location = new System.Drawing.Point(7, 99);
            this.labelControl21.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl21.Name = "labelControl21";
            this.labelControl21.Size = new System.Drawing.Size(185, 23);
            this.labelControl21.TabIndex = 73;
            this.labelControl21.Text = "DD cố định mặc định:";
            // 
            // lblFlatDaCo
            // 
            this.lblFlatDaCo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFlatDaCo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lblFlatDaCo.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlatDaCo.Appearance.Options.UseBackColor = true;
            this.lblFlatDaCo.Appearance.Options.UseFont = true;
            this.lblFlatDaCo.Location = new System.Drawing.Point(1130, 4);
            this.lblFlatDaCo.Margin = new System.Windows.Forms.Padding(4);
            this.lblFlatDaCo.Name = "lblFlatDaCo";
            this.lblFlatDaCo.Size = new System.Drawing.Size(9, 18);
            this.lblFlatDaCo.TabIndex = 14;
            this.lblFlatDaCo.Text = "0";
            this.lblFlatDaCo.Visible = false;
            this.lblFlatDaCo.TextChanged += new System.EventHandler(this.lblFlatDaCo_TextChanged);
            // 
            // txtTenDVu
            // 
            this.txtTenDVu.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtTenDVu.Location = new System.Drawing.Point(424, 12);
            this.txtTenDVu.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenDVu.Name = "txtTenDVu";
            this.txtTenDVu.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtTenDVu.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtTenDVu.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtTenDVu.Properties.Appearance.Options.UseBackColor = true;
            this.txtTenDVu.Properties.Appearance.Options.UseFont = true;
            this.txtTenDVu.Properties.Appearance.Options.UseForeColor = true;
            this.txtTenDVu.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtTenDVu.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtTenDVu.Properties.AutoHeight = false;
            this.txtTenDVu.Size = new System.Drawing.Size(736, 38);
            this.txtTenDVu.TabIndex = 1;
            this.txtTenDVu.EditValueChanged += new System.EventHandler(this.txtTenDVu_EditValueChanged);
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(349, 21);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(66, 21);
            this.labelControl1.TabIndex = 13;
            this.labelControl1.Text = "Tên DV:";
            // 
            // btnDongBoHIS
            // 
            this.btnDongBoHIS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDongBoHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnDongBoHIS.Location = new System.Drawing.Point(795, 226);
            this.btnDongBoHIS.Name = "btnDongBoHIS";
            this.btnDongBoHIS.Size = new System.Drawing.Size(140, 47);
            this.btnDongBoHIS.TabIndex = 21;
            this.btnDongBoHIS.Text = "Đồng bộ HIS";
            this.btnDongBoHIS.Click += new System.EventHandler(this.btnDongBoHIS_Click);
            // 
            // btnRefet
            // 
            this.btnRefet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefet.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnRefet.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefet.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnRefet.Appearance.Options.UseBackColor = true;
            this.btnRefet.Appearance.Options.UseFont = true;
            this.btnRefet.Appearance.Options.UseForeColor = true;
            this.btnRefet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnRefet.Location = new System.Drawing.Point(952, 226);
            this.btnRefet.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefet.Name = "btnRefet";
            this.btnRefet.Size = new System.Drawing.Size(98, 47);
            this.btnRefet.TabIndex = 5;
            this.btnRefet.TabStop = false;
            this.btnRefet.Text = "Tạo mới";
            this.btnRefet.Click += new System.EventHandler(this.btnRefet_Click);
            // 
            // frm_ThemDVu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1171, 735);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_ThemDVu";
            this.Text = "Thêm dịch vụ GPB";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_ThemBsCD_FormClosing);
            this.Load += new System.EventHandler(this.frm_VietTat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDSDV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDSDV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDV.Properties)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comKichThuocMauMacDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKichThuocMauMacDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comNoiThucHienMacDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvNoiThucHienMacDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comHoaChatNhuomMacDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDvuShort.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiDvu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDDCoDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDVu.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SearchLookUpEdit comKichThuocMauMacDinh;
        private PathoSoft.Controls.ExtraGridView gvKichThuocMauMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colKichThuocMa;
        private DevExpress.XtraGrid.Columns.GridColumn colKichThuocTen;
        private DevExpress.XtraEditors.LabelControl lblKichThuocMauMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colKichThuocMauMacDinh;
        private DevExpress.XtraEditors.SearchLookUpEdit comNoiThucHienMacDinh;
        private PathoSoft.Controls.ExtraGridView gvNoiThucHienMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colNoiMa;
        private DevExpress.XtraGrid.Columns.GridColumn colNoiTen;
        private DevExpress.XtraEditors.CheckedComboBoxEdit comHoaChatNhuomMacDinh;
        private DevExpress.XtraEditors.LabelControl lblNoiThucHienMacDinh;
        private DevExpress.XtraEditors.LabelControl lblHoaChatNhuomMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colNoiThucHienMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colDDCoDinhMacDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colHoaChatNhuomMacDinh;
        private DevExpress.XtraGrid.GridControl grdDSDV;
        private PathoSoft.Controls.ExtraGridView gvDSDV;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnUpd;
        private DevExpress.XtraEditors.TextEdit txtMaDV;
        private DevExpress.XtraEditors.LabelControl labTVi;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private DevExpress.XtraEditors.SimpleButton btnXoa;
        private DevExpress.XtraEditors.SimpleButton btnThoat;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton btnRefet;
        private DevExpress.XtraEditors.SimpleButton btnDongBoHIS;
        private DevExpress.XtraEditors.TextEdit txtTenDVu;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lblFlatDaCo;
        private DevExpress.XtraEditors.SearchLookUpEdit comDDCoDinh;
        private PathoSoft.Controls.ExtraGridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn16;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn17;
        private DevExpress.XtraEditors.LabelControl labelControl21;
        private DevExpress.XtraEditors.SearchLookUpEdit comLoaiDvu;
        private PathoSoft.Controls.ExtraGridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraEditors.TextEdit txtTenDvuShort;
    }
}
