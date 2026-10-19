// File: PathoSoft/08.0.CauHinh/frmLoaiDichVuV2.designer.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Designer-managed responsive type editor, friendly result captions and explicit event handlers.

namespace PathoSoft
{
    partial class frmLoaiDichVuV2
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtMaLoai = new DevExpress.XtraEditors.TextEdit();
            this.layoutThongTin = new DevExpress.XtraLayout.LayoutControl();
            this.layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            this.item_txtMaLoai = new DevExpress.XtraLayout.LayoutControlItem();
            this.item_txtTenLoai = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtTenLoai = new DevExpress.XtraEditors.TextEdit();
            this.item_txtKyHieu = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtKyHieu = new DevExpress.XtraEditors.TextEdit();
            this.item_numChuSo = new DevExpress.XtraLayout.LayoutControlItem();
            this.numChuSo = new DevExpress.XtraEditors.SpinEdit();
            this.item_comManHinh = new DevExpress.XtraLayout.LayoutControlItem();
            this.comManHinh = new DevExpress.XtraEditors.ImageComboBoxEdit();
            this.item_chkNgung = new DevExpress.XtraLayout.LayoutControlItem();
            this.chkNgung = new DevExpress.XtraEditors.CheckEdit();
            this.item_lblHuongDan = new DevExpress.XtraLayout.LayoutControlItem();
            this.lblHuongDan = new DevExpress.XtraEditors.LabelControl();
            this.pnlThongTin = new DevExpress.XtraEditors.PanelControl();
            this.pnlDanhSach = new DevExpress.XtraEditors.PanelControl();
            this.grdLoai = new DevExpress.XtraGrid.GridControl();
            this.gvLoai = new PathoSoft.Controls.ExtraGridView();
            this.col_0 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlThaoTac = new DevExpress.XtraEditors.PanelControl();
            this.btnThemMoi = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutThongTin)).BeginInit();
            this.layoutThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutRoot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtMaLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtKyHieu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numChuSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChuSo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comManHinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comManHinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkNgung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNgung.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_lblHuongDan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDanhSach)).BeginInit();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThaoTac)).BeginInit();
            this.pnlThaoTac.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtMaLoai
            // 
            this.txtMaLoai.Location = new System.Drawing.Point(118, 10);
            this.txtMaLoai.Name = "txtMaLoai";
            this.txtMaLoai.Properties.MaxLength = 30;
            this.txtMaLoai.Size = new System.Drawing.Size(996, 22);
            this.txtMaLoai.StyleController = this.layoutThongTin;
            this.txtMaLoai.TabIndex = 0;
            // 
            // layoutThongTin
            // 
            this.layoutThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.layoutThongTin.Controls.Add(this.txtMaLoai);
            this.layoutThongTin.Controls.Add(this.txtTenLoai);
            this.layoutThongTin.Controls.Add(this.txtKyHieu);
            this.layoutThongTin.Controls.Add(this.numChuSo);
            this.layoutThongTin.Controls.Add(this.comManHinh);
            this.layoutThongTin.Controls.Add(this.chkNgung);
            this.layoutThongTin.Controls.Add(this.lblHuongDan);
            this.layoutThongTin.Location = new System.Drawing.Point(4, 4);
            this.layoutThongTin.Name = "layoutThongTin";
            this.layoutThongTin.Root = this.layoutRoot;
            this.layoutThongTin.Size = new System.Drawing.Size(2232, 168);
            this.layoutThongTin.TabIndex = 0;
            // 
            // layoutRoot
            // 
            this.layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutRoot.GroupBordersVisible = false;
            this.layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.item_txtMaLoai,
            this.item_txtTenLoai,
            this.item_txtKyHieu,
            this.item_numChuSo,
            this.item_comManHinh,
            this.item_chkNgung,
            this.item_lblHuongDan});
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.Padding = new DevExpress.XtraLayout.Utils.Padding(8, 8, 8, 8);
            this.layoutRoot.Size = new System.Drawing.Size(2232, 168);
            // 
            // item_txtMaLoai
            // 
            this.item_txtMaLoai.Control = this.txtMaLoai;
            this.item_txtMaLoai.Location = new System.Drawing.Point(0, 0);
            this.item_txtMaLoai.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtMaLoai.MinSize = new System.Drawing.Size(280, 28);
            this.item_txtMaLoai.Name = "item_txtMaLoai";
            this.item_txtMaLoai.Size = new System.Drawing.Size(1108, 28);
            this.item_txtMaLoai.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtMaLoai.Text = "Mã loại";
            this.item_txtMaLoai.TextSize = new System.Drawing.Size(96, 16);
            // 
            // item_txtTenLoai
            // 
            this.item_txtTenLoai.Control = this.txtTenLoai;
            this.item_txtTenLoai.Location = new System.Drawing.Point(1108, 0);
            this.item_txtTenLoai.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtTenLoai.MinSize = new System.Drawing.Size(280, 28);
            this.item_txtTenLoai.Name = "item_txtTenLoai";
            this.item_txtTenLoai.Size = new System.Drawing.Size(1108, 28);
            this.item_txtTenLoai.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtTenLoai.Text = "Tên loại";
            this.item_txtTenLoai.TextSize = new System.Drawing.Size(96, 16);
            // 
            // txtTenLoai
            // 
            this.txtTenLoai.Location = new System.Drawing.Point(1226, 10);
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Properties.MaxLength = 200;
            this.txtTenLoai.Size = new System.Drawing.Size(996, 22);
            this.txtTenLoai.StyleController = this.layoutThongTin;
            this.txtTenLoai.TabIndex = 1;
            // 
            // item_txtKyHieu
            // 
            this.item_txtKyHieu.Control = this.txtKyHieu;
            this.item_txtKyHieu.Location = new System.Drawing.Point(0, 28);
            this.item_txtKyHieu.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtKyHieu.MinSize = new System.Drawing.Size(280, 28);
            this.item_txtKyHieu.Name = "item_txtKyHieu";
            this.item_txtKyHieu.Size = new System.Drawing.Size(1108, 28);
            this.item_txtKyHieu.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtKyHieu.Text = "Ký hiệu sau năm";
            this.item_txtKyHieu.TextSize = new System.Drawing.Size(96, 16);
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.Location = new System.Drawing.Point(118, 38);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Properties.MaxLength = 10;
            this.txtKyHieu.Size = new System.Drawing.Size(996, 22);
            this.txtKyHieu.StyleController = this.layoutThongTin;
            this.txtKyHieu.TabIndex = 2;
            // 
            // item_numChuSo
            // 
            this.item_numChuSo.Control = this.numChuSo;
            this.item_numChuSo.Location = new System.Drawing.Point(1108, 28);
            this.item_numChuSo.MaxSize = new System.Drawing.Size(0, 28);
            this.item_numChuSo.MinSize = new System.Drawing.Size(280, 28);
            this.item_numChuSo.Name = "item_numChuSo";
            this.item_numChuSo.Size = new System.Drawing.Size(1108, 28);
            this.item_numChuSo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_numChuSo.Text = "Số chữ số thứ tự";
            this.item_numChuSo.TextSize = new System.Drawing.Size(96, 16);
            // 
            // numChuSo
            // 
            this.numChuSo.EditValue = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numChuSo.Location = new System.Drawing.Point(1226, 38);
            this.numChuSo.Name = "numChuSo";
            this.numChuSo.Properties.IsFloatValue = false;
            this.numChuSo.Properties.MaskSettings.Set("mask", "n0");
            this.numChuSo.Properties.MaxValue = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numChuSo.Properties.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numChuSo.Size = new System.Drawing.Size(996, 22);
            this.numChuSo.StyleController = this.layoutThongTin;
            this.numChuSo.TabIndex = 3;
            // 
            // item_comManHinh
            // 
            this.item_comManHinh.Control = this.comManHinh;
            this.item_comManHinh.Location = new System.Drawing.Point(0, 56);
            this.item_comManHinh.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comManHinh.MinSize = new System.Drawing.Size(280, 28);
            this.item_comManHinh.Name = "item_comManHinh";
            this.item_comManHinh.Size = new System.Drawing.Size(1108, 28);
            this.item_comManHinh.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comManHinh.Text = "Mẫu kết quả";
            this.item_comManHinh.TextSize = new System.Drawing.Size(96, 16);
            // 
            // comManHinh
            // 
            this.comManHinh.Location = new System.Drawing.Point(118, 66);
            this.comManHinh.Name = "comManHinh";
            this.comManHinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comManHinh.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.ImageComboBoxItem[] {
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("GPB", "frmKetQuaGPB", -1),
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("FNA", "frmKetQuaFNA", -1),
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("PAP", "frmKQTeBaoPAP", -1)});
            this.comManHinh.Size = new System.Drawing.Size(996, 22);
            this.comManHinh.StyleController = this.layoutThongTin;
            this.comManHinh.TabIndex = 4;
            // 
            // item_chkNgung
            // 
            this.item_chkNgung.Control = this.chkNgung;
            this.item_chkNgung.Location = new System.Drawing.Point(1108, 56);
            this.item_chkNgung.MaxSize = new System.Drawing.Size(0, 28);
            this.item_chkNgung.MinSize = new System.Drawing.Size(280, 28);
            this.item_chkNgung.Name = "item_chkNgung";
            this.item_chkNgung.Size = new System.Drawing.Size(1108, 28);
            this.item_chkNgung.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_chkNgung.TextSize = new System.Drawing.Size(0, 0);
            this.item_chkNgung.TextVisible = false;
            // 
            // chkNgung
            // 
            this.chkNgung.Location = new System.Drawing.Point(1118, 66);
            this.chkNgung.Name = "chkNgung";
            this.chkNgung.Properties.Caption = "Ngưng sử dụng";
            this.chkNgung.Size = new System.Drawing.Size(1104, 24);
            this.chkNgung.StyleController = this.layoutThongTin;
            this.chkNgung.TabIndex = 5;
            // 
            // item_lblHuongDan
            // 
            this.item_lblHuongDan.Control = this.lblHuongDan;
            this.item_lblHuongDan.Location = new System.Drawing.Point(0, 84);
            this.item_lblHuongDan.MaxSize = new System.Drawing.Size(0, 44);
            this.item_lblHuongDan.MinSize = new System.Drawing.Size(420, 44);
            this.item_lblHuongDan.Name = "item_lblHuongDan";
            this.item_lblHuongDan.Size = new System.Drawing.Size(2216, 68);
            this.item_lblHuongDan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_lblHuongDan.TextSize = new System.Drawing.Size(0, 0);
            this.item_lblHuongDan.TextVisible = false;
            // 
            // lblHuongDan
            // 
            this.lblHuongDan.Appearance.Options.UseTextOptions = true;
            this.lblHuongDan.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHuongDan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHuongDan.Location = new System.Drawing.Point(10, 94);
            this.lblHuongDan.Name = "lblHuongDan";
            this.lblHuongDan.Size = new System.Drawing.Size(2212, 40);
            this.lblHuongDan.StyleController = this.layoutThongTin;
            this.lblHuongDan.TabIndex = 6;
            this.lblHuongDan.Text = "Mẫu số: YY + ký hiệu + số thứ tự. Ký hiệu trống dùng cho tế bào học. Loại đã cấp " +
    "số không được đổi định dạng.";
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlThongTin.Controls.Add(this.layoutThongTin);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThongTin.Location = new System.Drawing.Point(0, 0);
            this.pnlThongTin.MaximumSize = new System.Drawing.Size(0, 176);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(1120, 176);
            this.pnlThongTin.TabIndex = 1;
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlDanhSach.Controls.Add(this.grdLoai);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 176);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1120, 516);
            this.pnlDanhSach.TabIndex = 0;
            // 
            // grdLoai
            // 
            this.grdLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdLoai.Location = new System.Drawing.Point(4, 4);
            this.grdLoai.MainView = this.gvLoai;
            this.grdLoai.Name = "grdLoai";
            this.grdLoai.Size = new System.Drawing.Size(1112, 508);
            this.grdLoai.TabIndex = 0;
            this.grdLoai.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvLoai});
            // 
            // gvLoai
            // 
            this.gvLoai.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_0,
            this.col_1,
            this.col_2,
            this.col_3,
            this.col_4,
            this.col_5,
            this.col_6});
            this.gvLoai.GridControl = this.grdLoai;
            this.gvLoai.Name = "gvLoai";
            this.gvLoai.OptionsBehavior.Editable = false;
            this.gvLoai.OptionsView.ColumnAutoWidth = false;
            this.gvLoai.OptionsView.ShowAutoFilterRow = true;
            this.gvLoai.OptionsView.ShowGroupPanel = false;
            this.gvLoai.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvLoai_RowClick);
            this.gvLoai.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvLoai_FocusedRowChanged);
            this.gvLoai.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gvLoai_CustomColumnDisplayText);
            // 
            // col_0
            // 
            this.col_0.Caption = "Mã loại";
            this.col_0.FieldName = "MaLoai";
            this.col_0.Name = "col_0";
            this.col_0.Visible = true;
            this.col_0.VisibleIndex = 0;
            this.col_0.Width = 140;
            // 
            // col_1
            // 
            this.col_1.Caption = "Tên loại";
            this.col_1.FieldName = "TenLoai";
            this.col_1.Name = "col_1";
            this.col_1.Visible = true;
            this.col_1.VisibleIndex = 1;
            this.col_1.Width = 300;
            // 
            // col_2
            // 
            this.col_2.Caption = "Ký hiệu";
            this.col_2.FieldName = "KyHieu";
            this.col_2.Name = "col_2";
            this.col_2.Visible = true;
            this.col_2.VisibleIndex = 2;
            this.col_2.Width = 100;
            // 
            // col_3
            // 
            this.col_3.Caption = "Chữ số thứ tự";
            this.col_3.FieldName = "LengSTB";
            this.col_3.Name = "col_3";
            this.col_3.Visible = true;
            this.col_3.VisibleIndex = 3;
            this.col_3.Width = 110;
            // 
            // col_4
            // 
            this.col_4.Caption = "Mẫu số";
            this.col_4.FieldName = "FormatSTB";
            this.col_4.Name = "col_4";
            this.col_4.Visible = true;
            this.col_4.VisibleIndex = 4;
            this.col_4.Width = 160;
            // 
            // col_5
            // 
            this.col_5.Caption = "Mẫu kết quả";
            this.col_5.FieldName = "ManHinhNhapKQ";
            this.col_5.Name = "col_5";
            this.col_5.Visible = true;
            this.col_5.VisibleIndex = 5;
            this.col_5.Width = 130;
            // 
            // col_6
            // 
            this.col_6.Caption = "Ngưng";
            this.col_6.FieldName = "TrangThai";
            this.col_6.Name = "col_6";
            this.col_6.Visible = true;
            this.col_6.VisibleIndex = 6;
            this.col_6.Width = 80;
            // 
            // pnlThaoTac
            // 
            this.pnlThaoTac.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlThaoTac.Controls.Add(this.btnThemMoi);
            this.pnlThaoTac.Controls.Add(this.btnLuu);
            this.pnlThaoTac.Controls.Add(this.btnTaiLai);
            this.pnlThaoTac.Controls.Add(this.btnDong);
            this.pnlThaoTac.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlThaoTac.Location = new System.Drawing.Point(0, 692);
            this.pnlThaoTac.Name = "pnlThaoTac";
            this.pnlThaoTac.Size = new System.Drawing.Size(1120, 48);
            this.pnlThaoTac.TabIndex = 2;
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Location = new System.Drawing.Point(12, 8);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(112, 32);
            this.btnThemMoi.TabIndex = 0;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(136, 8);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(112, 32);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.Location = new System.Drawing.Point(260, 8);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new System.Drawing.Size(112, 32);
            this.btnTaiLai.TabIndex = 2;
            this.btnTaiLai.Text = "Tải lại";
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(384, 8);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(112, 32);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmLoaiDichVuV2
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 740);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.pnlThaoTac);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.MinimumSize = new System.Drawing.Size(720, 480);
            this.Name = "frmLoaiDichVuV2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Loại dịch vụ và quy tắc số tiêu bản ";
            this.Load += new System.EventHandler(this.frmLoaiDichVuV2_Load);
            this.SizeChanged += new System.EventHandler(this.frmLoaiDichVuV2_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.txtMaLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutThongTin)).EndInit();
            this.layoutThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutRoot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtMaLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtKyHieu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numChuSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChuSo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comManHinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comManHinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkNgung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNgung.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_lblHuongDan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlDanhSach)).EndInit();
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThaoTac)).EndInit();
            this.pnlThaoTac.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.TextEdit txtMaLoai;
        private DevExpress.XtraEditors.TextEdit txtTenLoai;
        private DevExpress.XtraEditors.TextEdit txtKyHieu;
        private DevExpress.XtraEditors.SpinEdit numChuSo;
        private DevExpress.XtraEditors.ImageComboBoxEdit comManHinh;
        private DevExpress.XtraEditors.CheckEdit chkNgung;
        private DevExpress.XtraEditors.LabelControl lblHuongDan;
        private DevExpress.XtraEditors.PanelControl pnlThongTin;
        private DevExpress.XtraEditors.PanelControl pnlDanhSach;
        private DevExpress.XtraEditors.PanelControl pnlThaoTac;
        private DevExpress.XtraLayout.LayoutControl layoutThongTin;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraGrid.GridControl grdLoai;
        private PathoSoft.Controls.ExtraGridView gvLoai;
        private DevExpress.XtraEditors.SimpleButton btnThemMoi;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnTaiLai;
        private DevExpress.XtraEditors.SimpleButton btnDong;
        private DevExpress.XtraLayout.LayoutControlItem item_txtMaLoai;
        private DevExpress.XtraLayout.LayoutControlItem item_txtTenLoai;
        private DevExpress.XtraLayout.LayoutControlItem item_txtKyHieu;
        private DevExpress.XtraLayout.LayoutControlItem item_numChuSo;
        private DevExpress.XtraLayout.LayoutControlItem item_comManHinh;
        private DevExpress.XtraLayout.LayoutControlItem item_chkNgung;
        private DevExpress.XtraLayout.LayoutControlItem item_lblHuongDan;
        private DevExpress.XtraGrid.Columns.GridColumn col_0;
        private DevExpress.XtraGrid.Columns.GridColumn col_1;
        private DevExpress.XtraGrid.Columns.GridColumn col_2;
        private DevExpress.XtraGrid.Columns.GridColumn col_3;
        private DevExpress.XtraGrid.Columns.GridColumn col_4;
        private DevExpress.XtraGrid.Columns.GridColumn col_5;
        private DevExpress.XtraGrid.Columns.GridColumn col_6;
    }
}
