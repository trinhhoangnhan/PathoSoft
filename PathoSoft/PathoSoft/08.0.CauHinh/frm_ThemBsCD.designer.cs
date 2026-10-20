namespace PathoSoft
{
    partial class frm_ThemBsCD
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
            this.grdDSBS = new DevExpress.XtraGrid.GridControl();
            this.gvDSBS = new PathoSoft.Controls.ExtraGridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnUpd = new DevExpress.XtraEditors.SimpleButton();
            this.txtMaBS = new DevExpress.XtraEditors.TextEdit();
            this.labTVi = new DevExpress.XtraEditors.LabelControl();
            this.btnXoa = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.lblFlatDaCo = new DevExpress.XtraEditors.LabelControl();
            this.txtHoTenBS = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnRefet = new DevExpress.XtraEditors.SimpleButton();
            this.btnDongBoHIS = new DevExpress.XtraEditors.SimpleButton();
            this.btnThemNhanVienHIS = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grdDSBS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDSBS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaBS.Properties)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTenBS.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // grdDSBS
            // 
            this.grdDSBS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDSBS.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grdDSBS.Location = new System.Drawing.Point(2, 2);
            this.grdDSBS.MainView = this.gvDSBS;
            this.grdDSBS.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grdDSBS.Name = "grdDSBS";
            this.grdDSBS.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemMemoEdit1});
            this.grdDSBS.Size = new System.Drawing.Size(1167, 569);
            this.grdDSBS.TabIndex = 0;
            this.grdDSBS.TabStop = false;
            this.grdDSBS.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDSBS});
            this.grdDSBS.Click += new System.EventHandler(this.grdVietTat_Click);
            // 
            // gvDSBS
            // 
            this.gvDSBS.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3});
            this.gvDSBS.DetailHeight = 431;
            this.gvDSBS.GridControl = this.grdDSBS;
            this.gvDSBS.IndicatorWidth = 47;
            this.gvDSBS.Name = "gvDSBS";
            this.gvDSBS.OptionsBehavior.AutoExpandAllGroups = true;
            this.gvDSBS.OptionsBehavior.Editable = false;
            this.gvDSBS.OptionsCustomization.AllowRowSizing = true;
            this.gvDSBS.OptionsEditForm.PopupEditFormWidth = 933;
            this.gvDSBS.OptionsView.RowAutoHeight = true;
            this.gvDSBS.OptionsView.ShowAutoFilterRow = true;
            this.gvDSBS.OptionsView.ShowGroupPanel = false;
            this.gvDSBS.RowHeight = 31;
            this.gvDSBS.CustomDrawRowIndicator += new DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventHandler(this.gvVietTat_CustomDrawRowIndicator);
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
            this.gridColumn2.Caption = "Mã BS";
            this.gridColumn2.FieldName = "MaBSi";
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
            this.gridColumn3.Caption = "Họ tên BS";
            this.gridColumn3.ColumnEdit = this.repositoryItemMemoEdit1;
            this.gridColumn3.FieldName = "HoTen";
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
            this.btnThem.Location = new System.Drawing.Point(105, 97);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(88, 37);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm";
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
            this.btnUpd.Location = new System.Drawing.Point(210, 97);
            this.btnUpd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpd.Name = "btnUpd";
            this.btnUpd.Size = new System.Drawing.Size(88, 37);
            this.btnUpd.TabIndex = 3;
            this.btnUpd.TabStop = false;
            this.btnUpd.Text = "Cập Nhật";
            this.btnUpd.Click += new System.EventHandler(this.simSA_Click);
            // 
            // txtMaBS
            // 
            this.txtMaBS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtMaBS.Location = new System.Drawing.Point(117, 31);
            this.txtMaBS.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaBS.Name = "txtMaBS";
            this.txtMaBS.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtMaBS.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtMaBS.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtMaBS.Properties.Appearance.Options.UseBackColor = true;
            this.txtMaBS.Properties.Appearance.Options.UseFont = true;
            this.txtMaBS.Properties.Appearance.Options.UseForeColor = true;
            this.txtMaBS.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtMaBS.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtMaBS.Properties.AutoHeight = false;
            this.txtMaBS.Size = new System.Drawing.Size(192, 38);
            this.txtMaBS.TabIndex = 0;
            // 
            // labTVi
            // 
            this.labTVi.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labTVi.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labTVi.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTVi.Appearance.Options.UseBackColor = true;
            this.labTVi.Appearance.Options.UseFont = true;
            this.labTVi.Location = new System.Drawing.Point(58, 41);
            this.labTVi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labTVi.Name = "labTVi";
            this.labTVi.Size = new System.Drawing.Size(52, 18);
            this.labTVi.TabIndex = 6;
            this.labTVi.Text = "Mã BS:";
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnXoa.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnXoa.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnXoa.Appearance.Options.UseBackColor = true;
            this.btnXoa.Appearance.Options.UseForeColor = true;
            this.btnXoa.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnXoa.Location = new System.Drawing.Point(315, 97);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(88, 37);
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
            this.btnThoat.Location = new System.Drawing.Point(527, 97);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(88, 37);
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
            this.panelControl2.Controls.Add(this.grdDSBS);
            this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl2.Location = new System.Drawing.Point(0, 162);
            this.panelControl2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(1171, 573);
            this.panelControl2.TabIndex = 1;
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.lblFlatDaCo);
            this.panelControl1.Controls.Add(this.txtHoTenBS);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Controls.Add(this.btnDongBoHIS);
            this.panelControl1.Controls.Add(this.btnThemNhanVienHIS);
            this.panelControl1.Controls.Add(this.btnRefet);
            this.panelControl1.Controls.Add(this.btnThoat);
            this.panelControl1.Controls.Add(this.txtMaBS);
            this.panelControl1.Controls.Add(this.btnXoa);
            this.panelControl1.Controls.Add(this.btnUpd);
            this.panelControl1.Controls.Add(this.labTVi);
            this.panelControl1.Controls.Add(this.btnThem);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1171, 162);
            this.panelControl1.TabIndex = 0;
            // 
            // lblFlatDaCo
            // 
            this.lblFlatDaCo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFlatDaCo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.lblFlatDaCo.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlatDaCo.Appearance.Options.UseBackColor = true;
            this.lblFlatDaCo.Appearance.Options.UseFont = true;
            this.lblFlatDaCo.Location = new System.Drawing.Point(705, 97);
            this.lblFlatDaCo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblFlatDaCo.Name = "lblFlatDaCo";
            this.lblFlatDaCo.Size = new System.Drawing.Size(9, 18);
            this.lblFlatDaCo.TabIndex = 14;
            this.lblFlatDaCo.Text = "0";
            this.lblFlatDaCo.TextChanged += new System.EventHandler(this.lblFlatDaCo_TextChanged);
            // 
            // txtHoTenBS
            // 
            this.txtHoTenBS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtHoTenBS.Location = new System.Drawing.Point(505, 31);
            this.txtHoTenBS.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHoTenBS.Name = "txtHoTenBS";
            this.txtHoTenBS.Properties.Appearance.BackColor = System.Drawing.SystemColors.Info;
            this.txtHoTenBS.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtHoTenBS.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtHoTenBS.Properties.Appearance.Options.UseBackColor = true;
            this.txtHoTenBS.Properties.Appearance.Options.UseFont = true;
            this.txtHoTenBS.Properties.Appearance.Options.UseForeColor = true;
            this.txtHoTenBS.Properties.AppearanceFocused.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtHoTenBS.Properties.AppearanceFocused.Options.UseBackColor = true;
            this.txtHoTenBS.Properties.AutoHeight = false;
            this.txtHoTenBS.Size = new System.Drawing.Size(432, 38);
            this.txtHoTenBS.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(420, 39);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(84, 19);
            this.labelControl1.TabIndex = 13;
            this.labelControl1.Text = "Họ Tên BS:";
            // 
            // btnRefet
            // 
            this.btnRefet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefet.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.btnRefet.Appearance.ForeColor = System.Drawing.Color.Maroon;
            this.btnRefet.Appearance.Options.UseBackColor = true;
            this.btnRefet.Appearance.Options.UseForeColor = true;
            this.btnRefet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnRefet.Location = new System.Drawing.Point(421, 97);
            this.btnRefet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefet.Name = "btnRefet";
            this.btnRefet.Size = new System.Drawing.Size(88, 37);
            this.btnRefet.TabIndex = 5;
            this.btnRefet.TabStop = false;
            this.btnRefet.Text = "Làm mới";
            this.btnRefet.Click += new System.EventHandler(this.btnRefet_Click);
            // 
            // btnDongBoHIS
            // 
            this.btnDongBoHIS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDongBoHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnDongBoHIS.Location = new System.Drawing.Point(800, 97);
            this.btnDongBoHIS.Name = "btnDongBoHIS";
            this.btnDongBoHIS.Size = new System.Drawing.Size(140, 37);
            this.btnDongBoHIS.TabIndex = 21;
            this.btnDongBoHIS.Text = "Đồng bộ HIS";
            this.btnDongBoHIS.Click += new System.EventHandler(this.btnDongBoHIS_Click);
            // 
            // btnThemNhanVienHIS
            // 
            this.btnThemNhanVienHIS.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThemNhanVienHIS.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnThemNhanVienHIS.Location = new System.Drawing.Point(947, 97);
            this.btnThemNhanVienHIS.Name = "btnThemNhanVienHIS";
            this.btnThemNhanVienHIS.Size = new System.Drawing.Size(184, 37);
            this.btnThemNhanVienHIS.TabIndex = 22;
            this.btnThemNhanVienHIS.Text = "Thêm NV nhận mẫu";
            this.btnThemNhanVienHIS.Click += new System.EventHandler(this.btnThemNhanVienHIS_Click);
            // 
            // frm_ThemBsCD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1171, 735);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frm_ThemBsCD";
            this.Text = "Thêm bác sĩ chỉ định";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_ThemBsCD_FormClosing);
            this.Load += new System.EventHandler(this.frm_VietTat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDSBS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDSBS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaBS.Properties)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTenBS.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl grdDSBS;
        private PathoSoft.Controls.ExtraGridView gvDSBS;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnUpd;
        private DevExpress.XtraEditors.TextEdit txtMaBS;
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
        private DevExpress.XtraEditors.SimpleButton btnThemNhanVienHIS;
        private DevExpress.XtraEditors.TextEdit txtHoTenBS;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lblFlatDaCo;
    }
}
