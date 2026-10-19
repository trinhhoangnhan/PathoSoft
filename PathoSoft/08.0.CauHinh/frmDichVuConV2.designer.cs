// File: PathoSoft/08.0.CauHinh/frmDichVuConV2.designer.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Designer-managed DevExpress layout, anchored containers, contains search and explicit event wiring.

namespace PathoSoft
{
    partial class frmDichVuConV2
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comDichVuGoc = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.layoutThongTin = new DevExpress.XtraLayout.LayoutControl();
            this.layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            this.item_comDichVuGoc = new DevExpress.XtraLayout.LayoutControlItem();
            this.item_txtMaDichVuCon = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtMaDichVuCon = new DevExpress.XtraEditors.TextEdit();
            this.item_comLoaiV2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.comLoaiV2 = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.view_comLoaiV2 = new PathoSoft.Controls.ExtraGridView();
            this.col_comLoaiV2Ma = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_comLoaiV2Ten = new DevExpress.XtraGrid.Columns.GridColumn();
            this.item_txtTenDichVuCon = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtTenDichVuCon = new DevExpress.XtraEditors.TextEdit();
            this.item_txtTenNgan = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtTenNgan = new DevExpress.XtraEditors.TextEdit();
            this.item_comDDCoDinh = new DevExpress.XtraLayout.LayoutControlItem();
            this.comDDCoDinh = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.view_comDDCoDinh = new PathoSoft.Controls.ExtraGridView();
            this.col_comDDCoDinhMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_comDDCoDinhTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.item_comHoaChatNhuom = new DevExpress.XtraLayout.LayoutControlItem();
            this.comHoaChatNhuom = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.item_comNoiThucHien = new DevExpress.XtraLayout.LayoutControlItem();
            this.comNoiThucHien = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.view_comNoiThucHien = new PathoSoft.Controls.ExtraGridView();
            this.col_comNoiThucHienMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_comNoiThucHienTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.item_comKichThuocSaoChep = new DevExpress.XtraLayout.LayoutControlItem();
            this.comKichThuocSaoChep = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.view_comKichThuocSaoChep = new PathoSoft.Controls.ExtraGridView();
            this.col_comKichThuocSaoChepMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_comKichThuocSaoChepTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.item_txtNoiThucHienMoTa = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtNoiThucHienMoTa = new DevExpress.XtraEditors.TextEdit();
            this.item_numDonGia = new DevExpress.XtraLayout.LayoutControlItem();
            this.numDonGia = new DevExpress.XtraEditors.SpinEdit();
            this.item_numThuTu = new DevExpress.XtraLayout.LayoutControlItem();
            this.numThuTu = new DevExpress.XtraEditors.SpinEdit();
            this.item_chkMacDinh = new DevExpress.XtraLayout.LayoutControlItem();
            this.chkMacDinh = new DevExpress.XtraEditors.CheckEdit();
            this.item_chkNgung = new DevExpress.XtraLayout.LayoutControlItem();
            this.chkNgung = new DevExpress.XtraEditors.CheckEdit();
            this.item_lblHuongDan = new DevExpress.XtraLayout.LayoutControlItem();
            this.lblHuongDan = new DevExpress.XtraEditors.LabelControl();
            this.view_comDichVuGoc = new PathoSoft.Controls.ExtraGridView();
            this.col_comDichVuGocMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_comDichVuGocTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlThongTin = new DevExpress.XtraEditors.PanelControl();
            this.pnlDanhSach = new DevExpress.XtraEditors.PanelControl();
            this.grdDichVuCon = new DevExpress.XtraGrid.GridControl();
            this.gvDichVuCon = new PathoSoft.Controls.ExtraGridView();
            this.col_0 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.col_7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlThaoTac = new DevExpress.XtraEditors.PanelControl();
            this.btnThemMoi = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.comDichVuGoc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutThongTin)).BeginInit();
            this.layoutThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutRoot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comDichVuGoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtMaDichVuCon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDichVuCon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comLoaiV2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiV2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comLoaiV2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenDichVuCon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDichVuCon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenNgan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenNgan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comDDCoDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDDCoDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comDDCoDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comHoaChatNhuom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comHoaChatNhuom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comNoiThucHien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comNoiThucHien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comNoiThucHien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comKichThuocSaoChep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comKichThuocSaoChep.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comKichThuocSaoChep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtNoiThucHienMoTa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoiThucHienMoTa.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numThuTu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThuTu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkMacDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkMacDinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkNgung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNgung.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_lblHuongDan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comDichVuGoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDanhSach)).BeginInit();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDichVuCon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDichVuCon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThaoTac)).BeginInit();
            this.pnlThaoTac.SuspendLayout();
            this.SuspendLayout();
            // 
            // comDichVuGoc
            // 
            this.comDichVuGoc.Location = new System.Drawing.Point(136, 10);
            this.comDichVuGoc.Name = "comDichVuGoc";
            this.comDichVuGoc.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comDichVuGoc.Properties.DisplayMember = "TenDVuFull";
            this.comDichVuGoc.Properties.NullText = "-- Chọn --";
            this.comDichVuGoc.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.comDichVuGoc.Properties.PopupFormSize = new System.Drawing.Size(680, 360);
            this.comDichVuGoc.Properties.PopupView = this.view_comDichVuGoc;
            this.comDichVuGoc.Properties.ValueMember = "DVuCode";
            this.comDichVuGoc.Size = new System.Drawing.Size(2086, 22);
            this.comDichVuGoc.StyleController = this.layoutThongTin;
            this.comDichVuGoc.TabIndex = 0;
            this.comDichVuGoc.EditValueChanged += new System.EventHandler(this.comDichVuGoc_EditValueChanged);
            // 
            // layoutThongTin
            // 
            this.layoutThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.layoutThongTin.Controls.Add(this.comDichVuGoc);
            this.layoutThongTin.Controls.Add(this.txtMaDichVuCon);
            this.layoutThongTin.Controls.Add(this.comLoaiV2);
            this.layoutThongTin.Controls.Add(this.txtTenDichVuCon);
            this.layoutThongTin.Controls.Add(this.txtTenNgan);
            this.layoutThongTin.Controls.Add(this.comDDCoDinh);
            this.layoutThongTin.Controls.Add(this.comHoaChatNhuom);
            this.layoutThongTin.Controls.Add(this.comNoiThucHien);
            this.layoutThongTin.Controls.Add(this.comKichThuocSaoChep);
            this.layoutThongTin.Controls.Add(this.txtNoiThucHienMoTa);
            this.layoutThongTin.Controls.Add(this.numDonGia);
            this.layoutThongTin.Controls.Add(this.numThuTu);
            this.layoutThongTin.Controls.Add(this.chkMacDinh);
            this.layoutThongTin.Controls.Add(this.chkNgung);
            this.layoutThongTin.Controls.Add(this.lblHuongDan);
            this.layoutThongTin.Location = new System.Drawing.Point(4, 4);
            this.layoutThongTin.Name = "layoutThongTin";
            this.layoutThongTin.Root = this.layoutRoot;
            this.layoutThongTin.Size = new System.Drawing.Size(2232, 312);
            this.layoutThongTin.TabIndex = 0;
            // 
            // layoutRoot
            // 
            this.layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutRoot.GroupBordersVisible = false;
            this.layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.item_comDichVuGoc,
            this.item_txtMaDichVuCon,
            this.item_comLoaiV2,
            this.item_txtTenDichVuCon,
            this.item_txtTenNgan,
            this.item_comDDCoDinh,
            this.item_comHoaChatNhuom,
            this.item_comNoiThucHien,
            this.item_comKichThuocSaoChep,
            this.item_txtNoiThucHienMoTa,
            this.item_numDonGia,
            this.item_numThuTu,
            this.item_chkMacDinh,
            this.item_chkNgung,
            this.item_lblHuongDan});
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.Padding = new DevExpress.XtraLayout.Utils.Padding(8, 8, 8, 8);
            this.layoutRoot.Size = new System.Drawing.Size(2232, 312);
            // 
            // item_comDichVuGoc
            // 
            this.item_comDichVuGoc.Control = this.comDichVuGoc;
            this.item_comDichVuGoc.Location = new System.Drawing.Point(0, 0);
            this.item_comDichVuGoc.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comDichVuGoc.MinSize = new System.Drawing.Size(420, 28);
            this.item_comDichVuGoc.Name = "item_comDichVuGoc";
            this.item_comDichVuGoc.Size = new System.Drawing.Size(2216, 28);
            this.item_comDichVuGoc.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comDichVuGoc.Text = "Dịch vụ HIS gốc";
            this.item_comDichVuGoc.TextSize = new System.Drawing.Size(114, 16);
            // 
            // item_txtMaDichVuCon
            // 
            this.item_txtMaDichVuCon.Control = this.txtMaDichVuCon;
            this.item_txtMaDichVuCon.Location = new System.Drawing.Point(0, 28);
            this.item_txtMaDichVuCon.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtMaDichVuCon.MinSize = new System.Drawing.Size(280, 28);
            this.item_txtMaDichVuCon.Name = "item_txtMaDichVuCon";
            this.item_txtMaDichVuCon.Size = new System.Drawing.Size(1108, 28);
            this.item_txtMaDichVuCon.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtMaDichVuCon.Text = "Mã dịch vụ con";
            this.item_txtMaDichVuCon.TextSize = new System.Drawing.Size(114, 16);
            // 
            // txtMaDichVuCon
            // 
            this.txtMaDichVuCon.Location = new System.Drawing.Point(136, 38);
            this.txtMaDichVuCon.Name = "txtMaDichVuCon";
            this.txtMaDichVuCon.Properties.MaxLength = 50;
            this.txtMaDichVuCon.Size = new System.Drawing.Size(978, 22);
            this.txtMaDichVuCon.StyleController = this.layoutThongTin;
            this.txtMaDichVuCon.TabIndex = 1;
            // 
            // item_comLoaiV2
            // 
            this.item_comLoaiV2.Control = this.comLoaiV2;
            this.item_comLoaiV2.Location = new System.Drawing.Point(1108, 28);
            this.item_comLoaiV2.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comLoaiV2.MinSize = new System.Drawing.Size(280, 28);
            this.item_comLoaiV2.Name = "item_comLoaiV2";
            this.item_comLoaiV2.Size = new System.Drawing.Size(1108, 28);
            this.item_comLoaiV2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comLoaiV2.Text = "Loại cấp số V2";
            this.item_comLoaiV2.TextSize = new System.Drawing.Size(114, 16);
            // 
            // comLoaiV2
            // 
            this.comLoaiV2.Location = new System.Drawing.Point(1244, 38);
            this.comLoaiV2.Name = "comLoaiV2";
            this.comLoaiV2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comLoaiV2.Properties.DisplayMember = "TenLoai";
            this.comLoaiV2.Properties.NullText = "-- Chọn --";
            this.comLoaiV2.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.comLoaiV2.Properties.PopupFormSize = new System.Drawing.Size(680, 360);
            this.comLoaiV2.Properties.PopupView = this.view_comLoaiV2;
            this.comLoaiV2.Properties.ValueMember = "IDLoaiV2";
            this.comLoaiV2.Size = new System.Drawing.Size(978, 22);
            this.comLoaiV2.StyleController = this.layoutThongTin;
            this.comLoaiV2.TabIndex = 2;
            // 
            // view_comLoaiV2
            // 
            this.view_comLoaiV2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_comLoaiV2Ma,
            this.col_comLoaiV2Ten});
            this.view_comLoaiV2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.view_comLoaiV2.Name = "view_comLoaiV2";
            this.view_comLoaiV2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view_comLoaiV2.OptionsView.ShowGroupPanel = false;
            // 
            // col_comLoaiV2Ma
            // 
            this.col_comLoaiV2Ma.Caption = "Mã";
            this.col_comLoaiV2Ma.FieldName = "IDLoaiV2";
            this.col_comLoaiV2Ma.Name = "col_comLoaiV2Ma";
            this.col_comLoaiV2Ma.Visible = true;
            this.col_comLoaiV2Ma.VisibleIndex = 0;
            this.col_comLoaiV2Ma.Width = 160;
            // 
            // col_comLoaiV2Ten
            // 
            this.col_comLoaiV2Ten.Caption = "Tên";
            this.col_comLoaiV2Ten.FieldName = "TenLoai";
            this.col_comLoaiV2Ten.Name = "col_comLoaiV2Ten";
            this.col_comLoaiV2Ten.Visible = true;
            this.col_comLoaiV2Ten.VisibleIndex = 1;
            this.col_comLoaiV2Ten.Width = 460;
            // 
            // item_txtTenDichVuCon
            // 
            this.item_txtTenDichVuCon.Control = this.txtTenDichVuCon;
            this.item_txtTenDichVuCon.Location = new System.Drawing.Point(0, 56);
            this.item_txtTenDichVuCon.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtTenDichVuCon.MinSize = new System.Drawing.Size(420, 28);
            this.item_txtTenDichVuCon.Name = "item_txtTenDichVuCon";
            this.item_txtTenDichVuCon.Size = new System.Drawing.Size(2216, 28);
            this.item_txtTenDichVuCon.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtTenDichVuCon.Text = "Tên dịch vụ con";
            this.item_txtTenDichVuCon.TextSize = new System.Drawing.Size(114, 16);
            // 
            // txtTenDichVuCon
            // 
            this.txtTenDichVuCon.Location = new System.Drawing.Point(136, 66);
            this.txtTenDichVuCon.Name = "txtTenDichVuCon";
            this.txtTenDichVuCon.Properties.MaxLength = 1000;
            this.txtTenDichVuCon.Size = new System.Drawing.Size(2086, 22);
            this.txtTenDichVuCon.StyleController = this.layoutThongTin;
            this.txtTenDichVuCon.TabIndex = 3;
            // 
            // item_txtTenNgan
            // 
            this.item_txtTenNgan.Control = this.txtTenNgan;
            this.item_txtTenNgan.Location = new System.Drawing.Point(0, 84);
            this.item_txtTenNgan.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtTenNgan.MinSize = new System.Drawing.Size(420, 28);
            this.item_txtTenNgan.Name = "item_txtTenNgan";
            this.item_txtTenNgan.Size = new System.Drawing.Size(2216, 28);
            this.item_txtTenNgan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtTenNgan.Text = "Tên ngắn";
            this.item_txtTenNgan.TextSize = new System.Drawing.Size(114, 16);
            // 
            // txtTenNgan
            // 
            this.txtTenNgan.Location = new System.Drawing.Point(136, 94);
            this.txtTenNgan.Name = "txtTenNgan";
            this.txtTenNgan.Properties.MaxLength = 1000;
            this.txtTenNgan.Size = new System.Drawing.Size(2086, 22);
            this.txtTenNgan.StyleController = this.layoutThongTin;
            this.txtTenNgan.TabIndex = 4;
            // 
            // item_comDDCoDinh
            // 
            this.item_comDDCoDinh.Control = this.comDDCoDinh;
            this.item_comDDCoDinh.Location = new System.Drawing.Point(0, 112);
            this.item_comDDCoDinh.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comDDCoDinh.MinSize = new System.Drawing.Size(280, 28);
            this.item_comDDCoDinh.Name = "item_comDDCoDinh";
            this.item_comDDCoDinh.Size = new System.Drawing.Size(1108, 28);
            this.item_comDDCoDinh.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comDDCoDinh.Text = "Dung dịch cố định";
            this.item_comDDCoDinh.TextSize = new System.Drawing.Size(114, 16);
            // 
            // comDDCoDinh
            // 
            this.comDDCoDinh.Location = new System.Drawing.Point(136, 122);
            this.comDDCoDinh.Name = "comDDCoDinh";
            this.comDDCoDinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comDDCoDinh.Properties.DisplayMember = "TenDungDichCD";
            this.comDDCoDinh.Properties.NullText = "-- Chọn --";
            this.comDDCoDinh.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.comDDCoDinh.Properties.PopupFormSize = new System.Drawing.Size(680, 360);
            this.comDDCoDinh.Properties.PopupView = this.view_comDDCoDinh;
            this.comDDCoDinh.Properties.ValueMember = "IDDungDichCD";
            this.comDDCoDinh.Size = new System.Drawing.Size(978, 22);
            this.comDDCoDinh.StyleController = this.layoutThongTin;
            this.comDDCoDinh.TabIndex = 5;
            // 
            // view_comDDCoDinh
            // 
            this.view_comDDCoDinh.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_comDDCoDinhMa,
            this.col_comDDCoDinhTen});
            this.view_comDDCoDinh.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.view_comDDCoDinh.Name = "view_comDDCoDinh";
            this.view_comDDCoDinh.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view_comDDCoDinh.OptionsView.ShowGroupPanel = false;
            // 
            // col_comDDCoDinhMa
            // 
            this.col_comDDCoDinhMa.Caption = "Mã";
            this.col_comDDCoDinhMa.FieldName = "IDDungDichCD";
            this.col_comDDCoDinhMa.Name = "col_comDDCoDinhMa";
            this.col_comDDCoDinhMa.Visible = true;
            this.col_comDDCoDinhMa.VisibleIndex = 0;
            this.col_comDDCoDinhMa.Width = 160;
            // 
            // col_comDDCoDinhTen
            // 
            this.col_comDDCoDinhTen.Caption = "Tên";
            this.col_comDDCoDinhTen.FieldName = "TenDungDichCD";
            this.col_comDDCoDinhTen.Name = "col_comDDCoDinhTen";
            this.col_comDDCoDinhTen.Visible = true;
            this.col_comDDCoDinhTen.VisibleIndex = 1;
            this.col_comDDCoDinhTen.Width = 460;
            // 
            // item_comHoaChatNhuom
            // 
            this.item_comHoaChatNhuom.Control = this.comHoaChatNhuom;
            this.item_comHoaChatNhuom.Location = new System.Drawing.Point(1108, 112);
            this.item_comHoaChatNhuom.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comHoaChatNhuom.MinSize = new System.Drawing.Size(280, 28);
            this.item_comHoaChatNhuom.Name = "item_comHoaChatNhuom";
            this.item_comHoaChatNhuom.Size = new System.Drawing.Size(1108, 28);
            this.item_comHoaChatNhuom.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comHoaChatNhuom.Text = "Hóa chất nhuộm";
            this.item_comHoaChatNhuom.TextSize = new System.Drawing.Size(114, 16);
            // 
            // comHoaChatNhuom
            // 
            this.comHoaChatNhuom.Location = new System.Drawing.Point(1244, 122);
            this.comHoaChatNhuom.Name = "comHoaChatNhuom";
            this.comHoaChatNhuom.Size = new System.Drawing.Size(978, 22);
            this.comHoaChatNhuom.StyleController = this.layoutThongTin;
            this.comHoaChatNhuom.TabIndex = 6;
            // 
            // item_comNoiThucHien
            // 
            this.item_comNoiThucHien.Control = this.comNoiThucHien;
            this.item_comNoiThucHien.Location = new System.Drawing.Point(0, 140);
            this.item_comNoiThucHien.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comNoiThucHien.MinSize = new System.Drawing.Size(280, 28);
            this.item_comNoiThucHien.Name = "item_comNoiThucHien";
            this.item_comNoiThucHien.Size = new System.Drawing.Size(1108, 28);
            this.item_comNoiThucHien.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comNoiThucHien.Text = "Nơi thực hiện";
            this.item_comNoiThucHien.TextSize = new System.Drawing.Size(114, 16);
            // 
            // comNoiThucHien
            // 
            this.comNoiThucHien.Location = new System.Drawing.Point(136, 150);
            this.comNoiThucHien.Name = "comNoiThucHien";
            this.comNoiThucHien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comNoiThucHien.Properties.DisplayMember = "TenNoiThucHien";
            this.comNoiThucHien.Properties.NullText = "-- Chọn --";
            this.comNoiThucHien.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.comNoiThucHien.Properties.PopupFormSize = new System.Drawing.Size(680, 360);
            this.comNoiThucHien.Properties.PopupView = this.view_comNoiThucHien;
            this.comNoiThucHien.Properties.ValueMember = "IDNoiThucHien";
            this.comNoiThucHien.Size = new System.Drawing.Size(978, 22);
            this.comNoiThucHien.StyleController = this.layoutThongTin;
            this.comNoiThucHien.TabIndex = 7;
            // 
            // view_comNoiThucHien
            // 
            this.view_comNoiThucHien.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_comNoiThucHienMa,
            this.col_comNoiThucHienTen});
            this.view_comNoiThucHien.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.view_comNoiThucHien.Name = "view_comNoiThucHien";
            this.view_comNoiThucHien.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view_comNoiThucHien.OptionsView.ShowGroupPanel = false;
            // 
            // col_comNoiThucHienMa
            // 
            this.col_comNoiThucHienMa.Caption = "Mã";
            this.col_comNoiThucHienMa.FieldName = "IDNoiThucHien";
            this.col_comNoiThucHienMa.Name = "col_comNoiThucHienMa";
            this.col_comNoiThucHienMa.Visible = true;
            this.col_comNoiThucHienMa.VisibleIndex = 0;
            this.col_comNoiThucHienMa.Width = 160;
            // 
            // col_comNoiThucHienTen
            // 
            this.col_comNoiThucHienTen.Caption = "Tên";
            this.col_comNoiThucHienTen.FieldName = "TenNoiThucHien";
            this.col_comNoiThucHienTen.Name = "col_comNoiThucHienTen";
            this.col_comNoiThucHienTen.Visible = true;
            this.col_comNoiThucHienTen.VisibleIndex = 1;
            this.col_comNoiThucHienTen.Width = 460;
            // 
            // item_comKichThuocSaoChep
            // 
            this.item_comKichThuocSaoChep.Control = this.comKichThuocSaoChep;
            this.item_comKichThuocSaoChep.Location = new System.Drawing.Point(1108, 140);
            this.item_comKichThuocSaoChep.MaxSize = new System.Drawing.Size(0, 28);
            this.item_comKichThuocSaoChep.MinSize = new System.Drawing.Size(280, 28);
            this.item_comKichThuocSaoChep.Name = "item_comKichThuocSaoChep";
            this.item_comKichThuocSaoChep.Size = new System.Drawing.Size(1108, 28);
            this.item_comKichThuocSaoChep.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_comKichThuocSaoChep.Text = "Kích thước sao chép";
            this.item_comKichThuocSaoChep.TextSize = new System.Drawing.Size(114, 16);
            // 
            // comKichThuocSaoChep
            // 
            this.comKichThuocSaoChep.Location = new System.Drawing.Point(1244, 150);
            this.comKichThuocSaoChep.Name = "comKichThuocSaoChep";
            this.comKichThuocSaoChep.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comKichThuocSaoChep.Properties.DisplayMember = "TenKichThuocMau";
            this.comKichThuocSaoChep.Properties.NullText = "-- Chọn --";
            this.comKichThuocSaoChep.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.comKichThuocSaoChep.Properties.PopupFormSize = new System.Drawing.Size(680, 360);
            this.comKichThuocSaoChep.Properties.PopupView = this.view_comKichThuocSaoChep;
            this.comKichThuocSaoChep.Properties.ValueMember = "IDKichThuocMau";
            this.comKichThuocSaoChep.Size = new System.Drawing.Size(978, 22);
            this.comKichThuocSaoChep.StyleController = this.layoutThongTin;
            this.comKichThuocSaoChep.TabIndex = 8;
            // 
            // view_comKichThuocSaoChep
            // 
            this.view_comKichThuocSaoChep.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_comKichThuocSaoChepMa,
            this.col_comKichThuocSaoChepTen});
            this.view_comKichThuocSaoChep.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.view_comKichThuocSaoChep.Name = "view_comKichThuocSaoChep";
            this.view_comKichThuocSaoChep.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view_comKichThuocSaoChep.OptionsView.ShowGroupPanel = false;
            // 
            // col_comKichThuocSaoChepMa
            // 
            this.col_comKichThuocSaoChepMa.Caption = "Mã";
            this.col_comKichThuocSaoChepMa.FieldName = "IDKichThuocMau";
            this.col_comKichThuocSaoChepMa.Name = "col_comKichThuocSaoChepMa";
            this.col_comKichThuocSaoChepMa.Visible = true;
            this.col_comKichThuocSaoChepMa.VisibleIndex = 0;
            this.col_comKichThuocSaoChepMa.Width = 160;
            // 
            // col_comKichThuocSaoChepTen
            // 
            this.col_comKichThuocSaoChepTen.Caption = "Tên";
            this.col_comKichThuocSaoChepTen.FieldName = "TenKichThuocMau";
            this.col_comKichThuocSaoChepTen.Name = "col_comKichThuocSaoChepTen";
            this.col_comKichThuocSaoChepTen.Visible = true;
            this.col_comKichThuocSaoChepTen.VisibleIndex = 1;
            this.col_comKichThuocSaoChepTen.Width = 460;
            // 
            // item_txtNoiThucHienMoTa
            // 
            this.item_txtNoiThucHienMoTa.Control = this.txtNoiThucHienMoTa;
            this.item_txtNoiThucHienMoTa.Location = new System.Drawing.Point(0, 168);
            this.item_txtNoiThucHienMoTa.MaxSize = new System.Drawing.Size(0, 28);
            this.item_txtNoiThucHienMoTa.MinSize = new System.Drawing.Size(280, 28);
            this.item_txtNoiThucHienMoTa.Name = "item_txtNoiThucHienMoTa";
            this.item_txtNoiThucHienMoTa.Size = new System.Drawing.Size(1108, 28);
            this.item_txtNoiThucHienMoTa.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_txtNoiThucHienMoTa.Text = "Mô tả nơi thực hiện";
            this.item_txtNoiThucHienMoTa.TextSize = new System.Drawing.Size(114, 16);
            // 
            // txtNoiThucHienMoTa
            // 
            this.txtNoiThucHienMoTa.Location = new System.Drawing.Point(136, 178);
            this.txtNoiThucHienMoTa.Name = "txtNoiThucHienMoTa";
            this.txtNoiThucHienMoTa.Properties.MaxLength = 250;
            this.txtNoiThucHienMoTa.Size = new System.Drawing.Size(978, 22);
            this.txtNoiThucHienMoTa.StyleController = this.layoutThongTin;
            this.txtNoiThucHienMoTa.TabIndex = 9;
            // 
            // item_numDonGia
            // 
            this.item_numDonGia.Control = this.numDonGia;
            this.item_numDonGia.Location = new System.Drawing.Point(1108, 168);
            this.item_numDonGia.MaxSize = new System.Drawing.Size(0, 28);
            this.item_numDonGia.MinSize = new System.Drawing.Size(280, 28);
            this.item_numDonGia.Name = "item_numDonGia";
            this.item_numDonGia.Size = new System.Drawing.Size(1108, 28);
            this.item_numDonGia.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_numDonGia.Text = "Giá tham khảo";
            this.item_numDonGia.TextSize = new System.Drawing.Size(114, 16);
            // 
            // numDonGia
            // 
            this.numDonGia.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numDonGia.Location = new System.Drawing.Point(1244, 178);
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Properties.IsFloatValue = false;
            this.numDonGia.Properties.MaskSettings.Set("mask", "n0");
            this.numDonGia.Properties.MaxValue = new decimal(new int[] {
            2000000000,
            0,
            0,
            0});
            this.numDonGia.Size = new System.Drawing.Size(978, 22);
            this.numDonGia.StyleController = this.layoutThongTin;
            this.numDonGia.TabIndex = 10;
            // 
            // item_numThuTu
            // 
            this.item_numThuTu.Control = this.numThuTu;
            this.item_numThuTu.Location = new System.Drawing.Point(0, 196);
            this.item_numThuTu.MaxSize = new System.Drawing.Size(0, 28);
            this.item_numThuTu.MinSize = new System.Drawing.Size(280, 28);
            this.item_numThuTu.Name = "item_numThuTu";
            this.item_numThuTu.Size = new System.Drawing.Size(1108, 28);
            this.item_numThuTu.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_numThuTu.Text = "Thứ tự hiển thị";
            this.item_numThuTu.TextSize = new System.Drawing.Size(114, 16);
            // 
            // numThuTu
            // 
            this.numThuTu.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numThuTu.Location = new System.Drawing.Point(136, 206);
            this.numThuTu.Name = "numThuTu";
            this.numThuTu.Properties.IsFloatValue = false;
            this.numThuTu.Properties.MaskSettings.Set("mask", "n0");
            this.numThuTu.Properties.MaxValue = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numThuTu.Size = new System.Drawing.Size(978, 22);
            this.numThuTu.StyleController = this.layoutThongTin;
            this.numThuTu.TabIndex = 11;
            // 
            // item_chkMacDinh
            // 
            this.item_chkMacDinh.Control = this.chkMacDinh;
            this.item_chkMacDinh.Location = new System.Drawing.Point(1108, 196);
            this.item_chkMacDinh.MaxSize = new System.Drawing.Size(0, 28);
            this.item_chkMacDinh.MinSize = new System.Drawing.Size(280, 28);
            this.item_chkMacDinh.Name = "item_chkMacDinh";
            this.item_chkMacDinh.Size = new System.Drawing.Size(1108, 28);
            this.item_chkMacDinh.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_chkMacDinh.TextSize = new System.Drawing.Size(0, 0);
            this.item_chkMacDinh.TextVisible = false;
            // 
            // chkMacDinh
            // 
            this.chkMacDinh.Location = new System.Drawing.Point(1118, 206);
            this.chkMacDinh.Name = "chkMacDinh";
            this.chkMacDinh.Properties.Caption = "Chọn mặc định khi nhận mẫu";
            this.chkMacDinh.Size = new System.Drawing.Size(1104, 24);
            this.chkMacDinh.StyleController = this.layoutThongTin;
            this.chkMacDinh.TabIndex = 12;
            // 
            // item_chkNgung
            // 
            this.item_chkNgung.Control = this.chkNgung;
            this.item_chkNgung.Location = new System.Drawing.Point(0, 224);
            this.item_chkNgung.MaxSize = new System.Drawing.Size(0, 28);
            this.item_chkNgung.MinSize = new System.Drawing.Size(420, 28);
            this.item_chkNgung.Name = "item_chkNgung";
            this.item_chkNgung.Size = new System.Drawing.Size(2216, 28);
            this.item_chkNgung.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_chkNgung.TextSize = new System.Drawing.Size(0, 0);
            this.item_chkNgung.TextVisible = false;
            // 
            // chkNgung
            // 
            this.chkNgung.Location = new System.Drawing.Point(10, 234);
            this.chkNgung.Name = "chkNgung";
            this.chkNgung.Properties.Caption = "Ngưng sử dụng";
            this.chkNgung.Size = new System.Drawing.Size(2212, 24);
            this.chkNgung.StyleController = this.layoutThongTin;
            this.chkNgung.TabIndex = 13;
            // 
            // item_lblHuongDan
            // 
            this.item_lblHuongDan.Control = this.lblHuongDan;
            this.item_lblHuongDan.Location = new System.Drawing.Point(0, 252);
            this.item_lblHuongDan.MaxSize = new System.Drawing.Size(0, 40);
            this.item_lblHuongDan.MinSize = new System.Drawing.Size(420, 40);
            this.item_lblHuongDan.Name = "item_lblHuongDan";
            this.item_lblHuongDan.Size = new System.Drawing.Size(2216, 44);
            this.item_lblHuongDan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.item_lblHuongDan.TextSize = new System.Drawing.Size(0, 0);
            this.item_lblHuongDan.TextVisible = false;
            // 
            // lblHuongDan
            // 
            this.lblHuongDan.Appearance.Options.UseTextOptions = true;
            this.lblHuongDan.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHuongDan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHuongDan.Location = new System.Drawing.Point(10, 262);
            this.lblHuongDan.Name = "lblHuongDan";
            this.lblHuongDan.Size = new System.Drawing.Size(2212, 36);
            this.lblHuongDan.StyleController = this.layoutThongTin;
            this.lblHuongDan.TabIndex = 14;
            this.lblHuongDan.Text = "Không bắt buộc cấu hình giá. Nơi thực hiện và kích thước sao chép không tham gia " +
    "cấp số V2.";
            // 
            // view_comDichVuGoc
            // 
            this.view_comDichVuGoc.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_comDichVuGocMa,
            this.col_comDichVuGocTen});
            this.view_comDichVuGoc.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.view_comDichVuGoc.Name = "view_comDichVuGoc";
            this.view_comDichVuGoc.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.view_comDichVuGoc.OptionsView.ShowGroupPanel = false;
            // 
            // col_comDichVuGocMa
            // 
            this.col_comDichVuGocMa.Caption = "Mã";
            this.col_comDichVuGocMa.FieldName = "DVuCode";
            this.col_comDichVuGocMa.Name = "col_comDichVuGocMa";
            this.col_comDichVuGocMa.Visible = true;
            this.col_comDichVuGocMa.VisibleIndex = 0;
            this.col_comDichVuGocMa.Width = 160;
            // 
            // col_comDichVuGocTen
            // 
            this.col_comDichVuGocTen.Caption = "Tên";
            this.col_comDichVuGocTen.FieldName = "TenDVuFull";
            this.col_comDichVuGocTen.Name = "col_comDichVuGocTen";
            this.col_comDichVuGocTen.Visible = true;
            this.col_comDichVuGocTen.VisibleIndex = 1;
            this.col_comDichVuGocTen.Width = 460;
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlThongTin.Controls.Add(this.layoutThongTin);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThongTin.Location = new System.Drawing.Point(0, 0);
            this.pnlThongTin.MaximumSize = new System.Drawing.Size(0, 320);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(1120, 320);
            this.pnlThongTin.TabIndex = 1;
            // 
            // pnlDanhSach
            // 
            this.pnlDanhSach.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlDanhSach.Controls.Add(this.grdDichVuCon);
            this.pnlDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSach.Location = new System.Drawing.Point(0, 320);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new System.Drawing.Size(1120, 372);
            this.pnlDanhSach.TabIndex = 0;
            // 
            // grdDichVuCon
            // 
            this.grdDichVuCon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdDichVuCon.Location = new System.Drawing.Point(4, 4);
            this.grdDichVuCon.MainView = this.gvDichVuCon;
            this.grdDichVuCon.Name = "grdDichVuCon";
            this.grdDichVuCon.Size = new System.Drawing.Size(1112, 364);
            this.grdDichVuCon.TabIndex = 0;
            this.grdDichVuCon.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDichVuCon});
            // 
            // gvDichVuCon
            // 
            this.gvDichVuCon.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.col_0,
            this.col_1,
            this.col_2,
            this.col_3,
            this.col_4,
            this.col_5,
            this.col_6,
            this.col_7});
            this.gvDichVuCon.GridControl = this.grdDichVuCon;
            this.gvDichVuCon.Name = "gvDichVuCon";
            this.gvDichVuCon.OptionsBehavior.Editable = false;
            this.gvDichVuCon.OptionsView.ColumnAutoWidth = false;
            this.gvDichVuCon.OptionsView.ShowAutoFilterRow = true;
            this.gvDichVuCon.OptionsView.ShowGroupPanel = false;
            this.gvDichVuCon.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gvDichVuCon_RowClick);
            this.gvDichVuCon.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvDichVuCon_FocusedRowChanged);
            // 
            // col_0
            // 
            this.col_0.Caption = "Mã HIS";
            this.col_0.FieldName = "DVuCode";
            this.col_0.Name = "col_0";
            this.col_0.Visible = true;
            this.col_0.VisibleIndex = 0;
            this.col_0.Width = 100;
            // 
            // col_1
            // 
            this.col_1.Caption = "Dịch vụ HIS gốc";
            this.col_1.FieldName = "TenDVuGoc";
            this.col_1.Name = "col_1";
            this.col_1.Visible = true;
            this.col_1.VisibleIndex = 1;
            this.col_1.Width = 260;
            // 
            // col_2
            // 
            this.col_2.Caption = "Mã dịch vụ con";
            this.col_2.FieldName = "MaDichVuCon";
            this.col_2.Name = "col_2";
            this.col_2.Visible = true;
            this.col_2.VisibleIndex = 2;
            this.col_2.Width = 140;
            // 
            // col_3
            // 
            this.col_3.Caption = "Dịch vụ tại khoa";
            this.col_3.FieldName = "TenDVu";
            this.col_3.Name = "col_3";
            this.col_3.Visible = true;
            this.col_3.VisibleIndex = 3;
            this.col_3.Width = 300;
            // 
            // col_4
            // 
            this.col_4.Caption = "Loại V2";
            this.col_4.FieldName = "TenLoai";
            this.col_4.Name = "col_4";
            this.col_4.Visible = true;
            this.col_4.VisibleIndex = 4;
            this.col_4.Width = 190;
            // 
            // col_5
            // 
            this.col_5.Caption = "Mẫu số";
            this.col_5.FieldName = "FormatSTB";
            this.col_5.Name = "col_5";
            this.col_5.Visible = true;
            this.col_5.VisibleIndex = 5;
            this.col_5.Width = 120;
            // 
            // col_6
            // 
            this.col_6.Caption = "Mặc định";
            this.col_6.FieldName = "MacDinh";
            this.col_6.Name = "col_6";
            this.col_6.Visible = true;
            this.col_6.VisibleIndex = 6;
            this.col_6.Width = 85;
            // 
            // col_7
            // 
            this.col_7.Caption = "Ngưng";
            this.col_7.FieldName = "Xoa";
            this.col_7.Name = "col_7";
            this.col_7.Visible = true;
            this.col_7.VisibleIndex = 7;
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
            this.btnThemMoi.Click += new System.EventHandler(this.NewItem);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(136, 8);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(112, 32);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.SaveItem);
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
            // frmDichVuConV2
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
            this.Name = "frmDichVuConV2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Dịch vụ tại khoa GPB";
            this.Load += new System.EventHandler(this.frmDichVuConV2_Load);
            this.SizeChanged += new System.EventHandler(this.frmDichVuConV2_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.comDichVuGoc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutThongTin)).EndInit();
            this.layoutThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutRoot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comDichVuGoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtMaDichVuCon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDichVuCon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comLoaiV2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comLoaiV2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comLoaiV2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenDichVuCon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDichVuCon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtTenNgan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenNgan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comDDCoDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comDDCoDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comDDCoDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comHoaChatNhuom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comHoaChatNhuom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comNoiThucHien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comNoiThucHien.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comNoiThucHien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_comKichThuocSaoChep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comKichThuocSaoChep.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comKichThuocSaoChep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_txtNoiThucHienMoTa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoiThucHienMoTa.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_numThuTu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThuTu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkMacDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkMacDinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_chkNgung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkNgung.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.item_lblHuongDan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_comDichVuGoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThongTin)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlDanhSach)).EndInit();
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdDichVuCon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDichVuCon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThaoTac)).EndInit();
            this.pnlThaoTac.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.SearchLookUpEdit comDichVuGoc;
        private DevExpress.XtraEditors.SearchLookUpEdit comLoaiV2;
        private DevExpress.XtraEditors.SearchLookUpEdit comDDCoDinh;
        private DevExpress.XtraEditors.SearchLookUpEdit comNoiThucHien;
        private DevExpress.XtraEditors.SearchLookUpEdit comKichThuocSaoChep;
        private DevExpress.XtraEditors.CheckedComboBoxEdit comHoaChatNhuom;
        private DevExpress.XtraEditors.TextEdit txtMaDichVuCon;
        private DevExpress.XtraEditors.TextEdit txtTenDichVuCon;
        private DevExpress.XtraEditors.TextEdit txtTenNgan;
        private DevExpress.XtraEditors.TextEdit txtNoiThucHienMoTa;
        private DevExpress.XtraEditors.SpinEdit numDonGia;
        private DevExpress.XtraEditors.SpinEdit numThuTu;
        private DevExpress.XtraEditors.CheckEdit chkMacDinh;
        private DevExpress.XtraEditors.CheckEdit chkNgung;
        private DevExpress.XtraEditors.LabelControl lblHuongDan;
        private DevExpress.XtraEditors.PanelControl pnlThongTin;
        private DevExpress.XtraEditors.PanelControl pnlDanhSach;
        private DevExpress.XtraEditors.PanelControl pnlThaoTac;
        private DevExpress.XtraLayout.LayoutControl layoutThongTin;
        private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
        private DevExpress.XtraGrid.GridControl grdDichVuCon;
        private PathoSoft.Controls.ExtraGridView gvDichVuCon;
        private PathoSoft.Controls.ExtraGridView view_comDichVuGoc;
        private PathoSoft.Controls.ExtraGridView view_comLoaiV2;
        private PathoSoft.Controls.ExtraGridView view_comDDCoDinh;
        private PathoSoft.Controls.ExtraGridView view_comNoiThucHien;
        private PathoSoft.Controls.ExtraGridView view_comKichThuocSaoChep;
        private DevExpress.XtraEditors.SimpleButton btnThemMoi;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnTaiLai;
        private DevExpress.XtraEditors.SimpleButton btnDong;
        private DevExpress.XtraLayout.LayoutControlItem item_comDichVuGoc;
        private DevExpress.XtraLayout.LayoutControlItem item_txtMaDichVuCon;
        private DevExpress.XtraLayout.LayoutControlItem item_comLoaiV2;
        private DevExpress.XtraLayout.LayoutControlItem item_txtTenDichVuCon;
        private DevExpress.XtraLayout.LayoutControlItem item_txtTenNgan;
        private DevExpress.XtraLayout.LayoutControlItem item_comDDCoDinh;
        private DevExpress.XtraLayout.LayoutControlItem item_comHoaChatNhuom;
        private DevExpress.XtraLayout.LayoutControlItem item_comNoiThucHien;
        private DevExpress.XtraLayout.LayoutControlItem item_comKichThuocSaoChep;
        private DevExpress.XtraLayout.LayoutControlItem item_txtNoiThucHienMoTa;
        private DevExpress.XtraLayout.LayoutControlItem item_numDonGia;
        private DevExpress.XtraLayout.LayoutControlItem item_numThuTu;
        private DevExpress.XtraLayout.LayoutControlItem item_chkMacDinh;
        private DevExpress.XtraLayout.LayoutControlItem item_chkNgung;
        private DevExpress.XtraLayout.LayoutControlItem item_lblHuongDan;
        private DevExpress.XtraGrid.Columns.GridColumn col_0;
        private DevExpress.XtraGrid.Columns.GridColumn col_1;
        private DevExpress.XtraGrid.Columns.GridColumn col_2;
        private DevExpress.XtraGrid.Columns.GridColumn col_3;
        private DevExpress.XtraGrid.Columns.GridColumn col_4;
        private DevExpress.XtraGrid.Columns.GridColumn col_5;
        private DevExpress.XtraGrid.Columns.GridColumn col_6;
        private DevExpress.XtraGrid.Columns.GridColumn col_7;
        private DevExpress.XtraGrid.Columns.GridColumn col_comDichVuGocMa;
        private DevExpress.XtraGrid.Columns.GridColumn col_comDichVuGocTen;
        private DevExpress.XtraGrid.Columns.GridColumn col_comLoaiV2Ma;
        private DevExpress.XtraGrid.Columns.GridColumn col_comLoaiV2Ten;
        private DevExpress.XtraGrid.Columns.GridColumn col_comDDCoDinhMa;
        private DevExpress.XtraGrid.Columns.GridColumn col_comDDCoDinhTen;
        private DevExpress.XtraGrid.Columns.GridColumn col_comNoiThucHienMa;
        private DevExpress.XtraGrid.Columns.GridColumn col_comNoiThucHienTen;
        private DevExpress.XtraGrid.Columns.GridColumn col_comKichThuocSaoChepMa;
        private DevExpress.XtraGrid.Columns.GridColumn col_comKichThuocSaoChepTen;
    }
}
