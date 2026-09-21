namespace PathoSoft
{
    partial class frmDanhMucTiepNhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlThongTin = new DevExpress.XtraEditors.PanelControl();
            this.lblTieuDe = new DevExpress.XtraEditors.LabelControl();
            this.lblMa = new DevExpress.XtraEditors.LabelControl();
            this.lblTen = new DevExpress.XtraEditors.LabelControl();
            this.lblTrangThai = new DevExpress.XtraEditors.LabelControl();
            this.txtMa = new DevExpress.XtraEditors.TextEdit();
            this.txtTen = new DevExpress.XtraEditors.TextEdit();
            this.cboTrangThai = new DevExpress.XtraEditors.ComboBoxEdit();
            this.chkMacDinh = new DevExpress.XtraEditors.CheckEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnXoa = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            this.grdDanhMuc = new DevExpress.XtraGrid.GridControl();
            this.gvDanhMuc = new PathoSoft.Controls.ExtraGridView();
            this.colID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMacDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMa.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkMacDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDanhMuc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDanhMuc)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.Controls.Add(this.lblTieuDe);
            this.pnlThongTin.Controls.Add(this.lblMa);
            this.pnlThongTin.Controls.Add(this.lblTen);
            this.pnlThongTin.Controls.Add(this.lblTrangThai);
            this.pnlThongTin.Controls.Add(this.txtMa);
            this.pnlThongTin.Controls.Add(this.txtTen);
            this.pnlThongTin.Controls.Add(this.cboTrangThai);
            this.pnlThongTin.Controls.Add(this.chkMacDinh);
            this.pnlThongTin.Controls.Add(this.btnThem);
            this.pnlThongTin.Controls.Add(this.btnLuu);
            this.pnlThongTin.Controls.Add(this.btnXoa);
            this.pnlThongTin.Controls.Add(this.btnDong);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThongTin.Location = new System.Drawing.Point(0, 0);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(900, 145);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Appearance.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Appearance.Options.UseFont = true;
            this.lblTieuDe.Location = new System.Drawing.Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(224, 27);
            this.lblTieuDe.Text = "Danh mục tiếp nhận";
            // 
            // lblMa
            // 
            this.lblMa.Location = new System.Drawing.Point(18, 58);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(27, 16);
            this.lblMa.Text = "Mã:";
            // 
            // lblTen
            // 
            this.lblTen.Location = new System.Drawing.Point(18, 94);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(28, 16);
            this.lblTen.Text = "Tên:";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(500, 58);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(62, 16);
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // txtMa
            // 
            this.txtMa.Location = new System.Drawing.Point(135, 54);
            this.txtMa.Name = "txtMa";
            this.txtMa.Properties.MaxLength = 30;
            this.txtMa.Size = new System.Drawing.Size(330, 22);
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(135, 90);
            this.txtTen.Name = "txtTen";
            this.txtTen.Properties.MaxLength = 250;
            this.txtTen.Size = new System.Drawing.Size(620, 22);
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Location = new System.Drawing.Point(575, 54);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboTrangThai.Properties.Items.AddRange(new object[] {
            "Đang sử dụng",
            "Ngưng"});
            this.cboTrangThai.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboTrangThai.Size = new System.Drawing.Size(180, 22);
            // 
            // chkMacDinh
            // 
            this.chkMacDinh.Location = new System.Drawing.Point(575, 118);
            this.chkMacDinh.Name = "chkMacDinh";
            this.chkMacDinh.Properties.Caption = "Giá trị mặc định";
            this.chkMacDinh.Size = new System.Drawing.Size(180, 22);
            this.chkMacDinh.TabIndex = 3;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(785, 10);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(95, 27);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(785, 43);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(95, 27);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(785, 76);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(95, 27);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(785, 109);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(95, 27);
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // grdDanhMuc
            // 
            this.grdDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDanhMuc.Location = new System.Drawing.Point(0, 145);
            this.grdDanhMuc.MainView = this.gvDanhMuc;
            this.grdDanhMuc.Name = "grdDanhMuc";
            this.grdDanhMuc.Size = new System.Drawing.Size(900, 455);
            this.grdDanhMuc.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhMuc});
            // 
            // gvDanhMuc
            // 
            this.gvDanhMuc.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colID,
            this.colMa,
            this.colTen,
            this.colTrangThai,
            this.colMacDinh});
            this.gvDanhMuc.GridControl = this.grdDanhMuc;
            this.gvDanhMuc.Name = "gvDanhMuc";
            this.gvDanhMuc.OptionsBehavior.Editable = false;
            this.gvDanhMuc.OptionsFind.AlwaysVisible = true;
            this.gvDanhMuc.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.gvDanhMuc.OptionsView.ShowAutoFilterRow = true;
            this.gvDanhMuc.OptionsView.ShowGroupPanel = false;
            this.gvDanhMuc.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvDanhMuc_RowClick);
            // 
            // columns
            // 
            this.colID.Caption = "ID";
            this.colID.FieldName = "ID";
            this.colID.Name = "colID";
            this.colID.Visible = true;
            this.colID.VisibleIndex = 0;
            this.colID.Width = 70;
            this.colMa.Caption = "Mã";
            this.colMa.FieldName = "Ma";
            this.colMa.Name = "colMa";
            this.colMa.Visible = true;
            this.colMa.VisibleIndex = 1;
            this.colMa.Width = 160;
            this.colTen.Caption = "Tên danh mục";
            this.colTen.FieldName = "Ten";
            this.colTen.Name = "colTen";
            this.colTen.Visible = true;
            this.colTen.VisibleIndex = 2;
            this.colTen.Width = 480;
            this.colTrangThai.Caption = "Trạng thái";
            this.colTrangThai.FieldName = "TenTrangThai";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Visible = true;
            this.colTrangThai.VisibleIndex = 3;
            this.colTrangThai.Width = 140;
            this.colMacDinh.Caption = "Mặc định";
            this.colMacDinh.FieldName = "MacDinh";
            this.colMacDinh.Name = "colMacDinh";
            this.colMacDinh.Visible = true;
            this.colMacDinh.VisibleIndex = 4;
            this.colMacDinh.Width = 90;
            // 
            // frmDanhMucTiepNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.grdDanhMuc);
            this.Controls.Add(this.pnlThongTin);
            this.Name = "frmDanhMucTiepNhan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh mục tiếp nhận";
            this.Load += new System.EventHandler(this.frmDanhMucTiepNhan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMa.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkMacDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDanhMuc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDanhMuc)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl pnlThongTin;
        private DevExpress.XtraEditors.LabelControl lblTieuDe;
        private DevExpress.XtraEditors.LabelControl lblMa;
        private DevExpress.XtraEditors.LabelControl lblTen;
        private DevExpress.XtraEditors.LabelControl lblTrangThai;
        private DevExpress.XtraEditors.TextEdit txtMa;
        private DevExpress.XtraEditors.TextEdit txtTen;
        private DevExpress.XtraEditors.ComboBoxEdit cboTrangThai;
        private DevExpress.XtraEditors.CheckEdit chkMacDinh;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnXoa;
        private DevExpress.XtraEditors.SimpleButton btnDong;
        private DevExpress.XtraGrid.GridControl grdDanhMuc;
        private PathoSoft.Controls.ExtraGridView gvDanhMuc;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colMa;
        private DevExpress.XtraGrid.Columns.GridColumn colTen;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThai;
        private DevExpress.XtraGrid.Columns.GridColumn colMacDinh;
    }
}
