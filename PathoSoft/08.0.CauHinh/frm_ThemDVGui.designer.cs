namespace PathoSoft
{
    partial class frm_ThemDVGui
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
            this.saveFileDialog1.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            this.grdDSDV = new DevExpress.XtraGrid.GridControl();
            this.gvDSDV = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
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
            this.comLoaiDonVi = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView1 = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.comDSDoiTac = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gridView7 = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn25 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn26 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl26 = new DevExpress.XtraEditors.LabelControl();
            this.lblFlatDaCo = new DevExpress.XtraEditors.LabelControl();
            this.txtTenDonVi = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnRefet = new DevExpress.XtraEditors.SimpleButton();
            this.btnDongBoHIS = new DevExpress.XtraEditors.SimpleButton();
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
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiDonVi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDSDoiTac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonVi.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // grdDSDV
            // 
            this.grdDSDV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDSDV.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grdDSDV.Location = new System.Drawing.Point(2, 2);
            this.grdDSDV.MainView = this.gvDSDV;
            this.grdDSDV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grdDSDV.Name = "grdDSDV";
            this.grdDSDV.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemMemoEdit1});
            this.grdDSDV.Size = new System.Drawing.Size(1167, 587);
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
            this.gridColumn6});
            this.gvDSDV.DetailHeight = 431;
            this.gvDSDV.GridControl = this.grdDSDV;
            this.gvDSDV.IndicatorWidth = 47;
            this.gvDSDV.Name = "gvDSDV";
            this.gvDSDV.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvDSDV.OptionsBehavior.Editable = false;
            this.gvDSDV.OptionsCustomization.AllowRowSizing = true;
            this.gvDSDV.OptionsEditForm.PopupEditFormWidth = 933;
            this.gvDSDV.OptionsView.RowAutoHeight = true;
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
            this.gridColumn2.FieldName = "MaDonVi";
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
            this.gridColumn3.Caption = "Tên đơn vị gửi mẫu";
            this.gridColumn3.ColumnEdit = this.repositoryItemMemoEdit1;
            this.gridColumn3.FieldName = "TenDonVi";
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
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Loại Đơn vị";
            this.gridColumn6.FieldName = "TenLoaiDV";
            this.gridColumn6.MinWidth = 23;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 2;
            this.gridColumn6.Width = 87;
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
            this.btnThem.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnThem.Appearance.Options.UseBackColor = true;
            this.btnThem.Appearance.Options.UseForeColor = true;
            this.btnThem.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThem.Location = new System.Drawing.Point(528, 92);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.btnUpd.Location = new System.Drawing.Point(634, 92);
            this.btnUpd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.txtMaDV.Location = new System.Drawing.Point(117, 49);
            this.txtMaDV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.labTVi.Location = new System.Drawing.Point(26, 58);
            this.labTVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labTVi.Name = "labTVi";
            this.labTVi.Size = new System.Drawing.Size(86, 22);
            this.labTVi.TabIndex = 6;
            this.labTVi.Text = "Mã đơn vị:";
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnXoa.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnXoa.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnXoa.Appearance.Options.UseBackColor = true;
            this.btnXoa.Appearance.Options.UseForeColor = true;
            this.btnXoa.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnXoa.Location = new System.Drawing.Point(738, 92);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.btnThoat.Location = new System.Drawing.Point(1068, 92);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1171, 735);
            this.panel1.TabIndex = 9;
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.grdDSDV);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(0, 144);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1171, 591);
            this.panelControl2.TabIndex = 1;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.comLoaiDonVi);
            this.panelControl1.Controls.Add(this.labelControl2);
            this.panelControl1.Controls.Add(this.comDSDoiTac);
            this.panelControl1.Controls.Add(this.labelControl26);
            this.panelControl1.Controls.Add(this.lblFlatDaCo);
            this.panelControl1.Controls.Add(this.txtTenDonVi);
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
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1171, 144);
            this.panelControl1.TabIndex = 0;
            // 
            // comLoaiDonVi
            // 
            this.comLoaiDonVi.EditValue = "";
            this.comLoaiDonVi.Location = new System.Drawing.Point(961, 14);
            this.comLoaiDonVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comLoaiDonVi.Name = "comLoaiDonVi";
            this.comLoaiDonVi.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.comLoaiDonVi.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.comLoaiDonVi.Properties.Appearance.Options.UseFont = true;
            this.comLoaiDonVi.Properties.Appearance.Options.UseForeColor = true;
            this.comLoaiDonVi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comLoaiDonVi.Properties.DisplayMember = "DisplayText";
            this.comLoaiDonVi.Properties.NullText = " ...";
            this.comLoaiDonVi.Properties.PopupView = this.gridView1;
            this.comLoaiDonVi.Properties.ValidateOnEnterKey = true;
            this.comLoaiDonVi.Properties.ValueMember = "Value";
            this.comLoaiDonVi.Size = new System.Drawing.Size(194, 28);
            this.comLoaiDonVi.TabIndex = 99;
            this.comLoaiDonVi.Tag = "";
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn5});
            this.gridView1.DetailHeight = 431;
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Mã Loại";
            this.gridColumn4.FieldName = "Value";
            this.gridColumn4.MinWidth = 23;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Width = 70;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Tên phân loại";
            this.gridColumn5.FieldName = "DisplayText";
            this.gridColumn5.MinWidth = 23;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            this.gridColumn5.Width = 378;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(844, 17);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(115, 23);
            this.labelControl2.TabIndex = 100;
            this.labelControl2.Text = "Loại Đơn vị:";
            // 
            // comDSDoiTac
            // 
            this.comDSDoiTac.EditValue = "";
            this.comDSDoiTac.Location = new System.Drawing.Point(117, 14);
            this.comDSDoiTac.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comDSDoiTac.Name = "comDSDoiTac";
            this.comDSDoiTac.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.comDSDoiTac.Properties.Appearance.ForeColor = System.Drawing.Color.Red;
            this.comDSDoiTac.Properties.Appearance.Options.UseFont = true;
            this.comDSDoiTac.Properties.Appearance.Options.UseForeColor = true;
            this.comDSDoiTac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comDSDoiTac.Properties.DisplayMember = "TenDoiTac";
            this.comDSDoiTac.Properties.NullText = " ...";
            this.comDSDoiTac.Properties.PopupView = this.gridView7;
            this.comDSDoiTac.Properties.ValidateOnEnterKey = true;
            this.comDSDoiTac.Properties.ValueMember = "IDDoiTac";
            this.comDSDoiTac.Size = new System.Drawing.Size(709, 28);
            this.comDSDoiTac.TabIndex = 97;
            this.comDSDoiTac.Tag = "";
            // 
            // gridView7
            // 
            this.gridView7.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn25,
            this.gridColumn26});
            this.gridView7.DetailHeight = 431;
            this.gridView7.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView7.Name = "gridView7";
            this.gridView7.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView7.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView7.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn25
            // 
            this.gridColumn25.Caption = "Mã NV";
            this.gridColumn25.FieldName = "IDDoiTac";
            this.gridColumn25.MinWidth = 23;
            this.gridColumn25.Name = "gridColumn25";
            this.gridColumn25.Visible = true;
            this.gridColumn25.VisibleIndex = 0;
            this.gridColumn25.Width = 70;
            // 
            // gridColumn26
            // 
            this.gridColumn26.Caption = "Tên Bác Sỉ";
            this.gridColumn26.FieldName = "TenDoiTac";
            this.gridColumn26.MinWidth = 23;
            this.gridColumn26.Name = "gridColumn26";
            this.gridColumn26.Visible = true;
            this.gridColumn26.VisibleIndex = 1;
            this.gridColumn26.Width = 378;
            // 
            // labelControl26
            // 
            this.labelControl26.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.labelControl26.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl26.Appearance.Options.UseFont = true;
            this.labelControl26.Appearance.Options.UseForeColor = true;
            this.labelControl26.Location = new System.Drawing.Point(36, 17);
            this.labelControl26.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl26.Name = "labelControl26";
            this.labelControl26.Size = new System.Drawing.Size(75, 23);
            this.labelControl26.TabIndex = 98;
            this.labelControl26.Text = "Đối tác:";
            // 
            // lblFlatDaCo
            // 
            this.lblFlatDaCo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFlatDaCo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lblFlatDaCo.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlatDaCo.Appearance.Options.UseBackColor = true;
            this.lblFlatDaCo.Appearance.Options.UseFont = true;
            this.lblFlatDaCo.Location = new System.Drawing.Point(24, 114);
            this.lblFlatDaCo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblFlatDaCo.Name = "lblFlatDaCo";
            this.lblFlatDaCo.Size = new System.Drawing.Size(9, 18);
            this.lblFlatDaCo.TabIndex = 14;
            this.lblFlatDaCo.Text = "0";
            this.lblFlatDaCo.Visible = false;
            this.lblFlatDaCo.TextChanged += new System.EventHandler(this.lblFlatDaCo_TextChanged);
            // 
            // txtTenDonVi
            // 
            this.txtTenDonVi.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtTenDonVi.Location = new System.Drawing.Point(436, 49);
            this.txtTenDonVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTenDonVi.Name = "txtTenDonVi";
            this.txtTenDonVi.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtTenDonVi.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtTenDonVi.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtTenDonVi.Properties.Appearance.Options.UseBackColor = true;
            this.txtTenDonVi.Properties.Appearance.Options.UseFont = true;
            this.txtTenDonVi.Properties.Appearance.Options.UseForeColor = true;
            this.txtTenDonVi.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtTenDonVi.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtTenDonVi.Properties.AutoHeight = false;
            this.txtTenDonVi.Size = new System.Drawing.Size(719, 38);
            this.txtTenDonVi.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(338, 58);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(94, 22);
            this.labelControl1.TabIndex = 13;
            this.labelControl1.Text = "Tên đơn vị:";
            // 
            // btnRefet
            // 
            this.btnRefet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefet.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnRefet.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnRefet.Appearance.Options.UseBackColor = true;
            this.btnRefet.Appearance.Options.UseForeColor = true;
            this.btnRefet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnRefet.Location = new System.Drawing.Point(961, 92);
            this.btnRefet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefet.Name = "btnRefet";
            this.btnRefet.Size = new System.Drawing.Size(88, 47);
            this.btnRefet.TabIndex = 5;
            this.btnRefet.TabStop = false;
            this.btnRefet.Text = "Làm mới";
            this.btnRefet.Click += new System.EventHandler(this.btnRefet_Click);
            // 
            // btnDongBoHIS
            // 
            this.btnDongBoHIS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDongBoHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnDongBoHIS.Location = new System.Drawing.Point(805, 92);
            this.btnDongBoHIS.Name = "btnDongBoHIS";
            this.btnDongBoHIS.Size = new System.Drawing.Size(140, 47);
            this.btnDongBoHIS.TabIndex = 21;
            this.btnDongBoHIS.Text = "Đồng bộ HIS";
            this.btnDongBoHIS.Click += new System.EventHandler(this.btnDongBoHIS_Click);
            // 
            // frm_ThemDVGui
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1171, 735);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frm_ThemDVGui";
            this.Text = "Thêm đơn vị gửi mẫu/chỉ định";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_ThemBsCD_FormClosing);
            this.Load += new System.EventHandler(this.frm_ThemDonVi_Load);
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
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiDonVi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDSDoiTac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonVi.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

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
        private DevExpress.XtraEditors.TextEdit txtTenDonVi;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lblFlatDaCo;
        private DevExpress.XtraEditors.SearchLookUpEdit comDSDoiTac;
        private PathoSoft.Controls.ExtraGridView gridView7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn25;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn26;
        private DevExpress.XtraEditors.LabelControl labelControl26;
        private DevExpress.XtraEditors.SearchLookUpEdit comLoaiDonVi;
        private PathoSoft.Controls.ExtraGridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
    }
}
