
namespace PathoSoft
{
    partial class frm_HC_DanhMucDonViTinh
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
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMaDonViTinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenDonViTinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCapDonViTinhText = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThaiText = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMoTa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtMaDonViTinh = new DevExpress.XtraEditors.TextEdit();
            this.txtTenDonViTinh = new DevExpress.XtraEditors.TextEdit();
            this.gridLookUpEditCapDonViTinh = new DevExpress.XtraEditors.GridLookUpEdit();
            this.gridLookUpEditCapDonViTinhView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCapDonViTinhLookup = new DevExpress.XtraGrid.Columns.GridColumn();
            this.chkTrangThai = new DevExpress.XtraEditors.CheckEdit();
            this.txtMoTa = new DevExpress.XtraEditors.TextEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnSua = new DevExpress.XtraEditors.SimpleButton();
            this.btnXoa = new DevExpress.XtraEditors.SimpleButton();
            this.btnBoQua = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDonViTinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonViTinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinhView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl
            // 
            this.gridControl.Location = new System.Drawing.Point(12, 12);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.Size = new System.Drawing.Size(760, 300);
            this.gridControl.TabIndex = 0;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            // 
            // gridView
            // 
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMaDonViTinh,
            this.colTenDonViTinh,
            this.colCapDonViTinhText,
            this.colTrangThaiText,
            this.colMoTa});
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.OptionsBehavior.Editable = false;
            this.gridView.OptionsView.ShowGroupPanel = false;
            this.gridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView_FocusedRowChanged);
            // 
            // colMaDonViTinh
            // 
            this.colMaDonViTinh.Caption = "Mã đơn vị tính";
            this.colMaDonViTinh.FieldName = "MaDonViTinh";
            this.colMaDonViTinh.Name = "colMaDonViTinh";
            this.colMaDonViTinh.Visible = true;
            this.colMaDonViTinh.VisibleIndex = 0;
            // 
            // colTenDonViTinh
            // 
            this.colTenDonViTinh.Caption = "Tên đơn vị tính";
            this.colTenDonViTinh.FieldName = "TenDonViTinh";
            this.colTenDonViTinh.Name = "colTenDonViTinh";
            this.colTenDonViTinh.Visible = true;
            this.colTenDonViTinh.VisibleIndex = 1;
            // 
            // colCapDonViTinhText
            // 
            this.colCapDonViTinhText.Caption = "Cấp đơn vị tính";
            this.colCapDonViTinhText.FieldName = "CapDonViTinhText";
            this.colCapDonViTinhText.Name = "colCapDonViTinhText";
            this.colCapDonViTinhText.Visible = true;
            this.colCapDonViTinhText.VisibleIndex = 2;
            // 
            // colTrangThaiText
            // 
            this.colTrangThaiText.Caption = "Trạng thái";
            this.colTrangThaiText.FieldName = "TrangThaiText";
            this.colTrangThaiText.Name = "colTrangThaiText";
            this.colTrangThaiText.Visible = true;
            this.colTrangThaiText.VisibleIndex = 3;
            // 
            // colMoTa
            // 
            this.colMoTa.Caption = "Mô tả";
            this.colMoTa.FieldName = "MoTa";
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.Visible = true;
            this.colMoTa.VisibleIndex = 4;
            // 
            // txtMaDonViTinh
            // 
            this.txtMaDonViTinh.Location = new System.Drawing.Point(120, 320);
            this.txtMaDonViTinh.Name = "txtMaDonViTinh";
            this.txtMaDonViTinh.Size = new System.Drawing.Size(200, 22);
            this.txtMaDonViTinh.TabIndex = 1;
            // 
            // txtTenDonViTinh
            // 
            this.txtTenDonViTinh.Location = new System.Drawing.Point(120, 350);
            this.txtTenDonViTinh.Name = "txtTenDonViTinh";
            this.txtTenDonViTinh.Size = new System.Drawing.Size(200, 22);
            this.txtTenDonViTinh.TabIndex = 2;
            // 
            // gridLookUpEditCapDonViTinh
            // 
            this.gridLookUpEditCapDonViTinh.Location = new System.Drawing.Point(120, 380);
            this.gridLookUpEditCapDonViTinh.Name = "gridLookUpEditCapDonViTinh";
            this.gridLookUpEditCapDonViTinh.Properties.ImmediatePopup = true;
            this.gridLookUpEditCapDonViTinh.Properties.PopupView = this.gridLookUpEditCapDonViTinhView;
            this.gridLookUpEditCapDonViTinh.Size = new System.Drawing.Size(200, 22);
            this.gridLookUpEditCapDonViTinh.TabIndex = 3;
            // 
            // gridLookUpEditCapDonViTinhView
            // 
            this.gridLookUpEditCapDonViTinhView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCapDonViTinhLookup});
            this.gridLookUpEditCapDonViTinhView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridLookUpEditCapDonViTinhView.Name = "gridLookUpEditCapDonViTinhView";
            this.gridLookUpEditCapDonViTinhView.OptionsBehavior.Editable = false;
            this.gridLookUpEditCapDonViTinhView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridLookUpEditCapDonViTinhView.OptionsView.ShowGroupPanel = false;
            // 
            // colCapDonViTinhLookup
            // 
            this.colCapDonViTinhLookup.Caption = "Cấp đơn vị tính";
            this.colCapDonViTinhLookup.FieldName = "Name";
            this.colCapDonViTinhLookup.Name = "colCapDonViTinhLookup";
            this.colCapDonViTinhLookup.Visible = true;
            this.colCapDonViTinhLookup.VisibleIndex = 0;
            // 
            // chkTrangThai
            // 
            this.chkTrangThai.Location = new System.Drawing.Point(120, 410);
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.Properties.Caption = "Đang sử dụng";
            this.chkTrangThai.Size = new System.Drawing.Size(200, 24);
            this.chkTrangThai.TabIndex = 4;
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(120, 440);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(200, 22);
            this.txtMoTa.TabIndex = 5;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(350, 320);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(350, 353);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(350, 380);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnBoQua
            // 
            this.btnBoQua.Location = new System.Drawing.Point(350, 410);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(75, 23);
            this.btnBoQua.TabIndex = 9;
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(350, 440);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 23);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 320);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(85, 16);
            this.labelControl1.TabIndex = 11;
            this.labelControl1.Text = "Mã đơn vị tính:";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(12, 350);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(90, 16);
            this.labelControl2.TabIndex = 12;
            this.labelControl2.Text = "Tên đơn vị tính:";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(12, 380);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(90, 16);
            this.labelControl3.TabIndex = 13;
            this.labelControl3.Text = "Cấp đơn vị tính:";
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(12, 410);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(64, 16);
            this.labelControl4.TabIndex = 14;
            this.labelControl4.Text = "Trạng thái:";
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(12, 440);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(37, 16);
            this.labelControl5.TabIndex = 15;
            this.labelControl5.Text = "Mô tả:";
            // 
            // frmHC_DanhMucDonViTinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 481);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.txtMaDonViTinh);
            this.Controls.Add(this.txtTenDonViTinh);
            this.Controls.Add(this.gridLookUpEditCapDonViTinh);
            this.Controls.Add(this.chkTrangThai);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl5);
            this.Name = "frmHC_DanhMucDonViTinh";
            this.Text = "Quản lý danh mục đơn vị tính";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmHC_DanhMucDonViTinh_FormClosing);
            this.Load += new System.EventHandler(this.frmHC_DanhMucDonViTinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDonViTinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonViTinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinhView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colMaDonViTinh;
        private DevExpress.XtraGrid.Columns.GridColumn colTenDonViTinh;
        private DevExpress.XtraGrid.Columns.GridColumn colCapDonViTinhText;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThaiText;
        private DevExpress.XtraGrid.Columns.GridColumn colMoTa;
        private DevExpress.XtraEditors.TextEdit txtMaDonViTinh;
        private DevExpress.XtraEditors.TextEdit txtTenDonViTinh;
        private DevExpress.XtraEditors.GridLookUpEdit gridLookUpEditCapDonViTinh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEditCapDonViTinhView;
        private DevExpress.XtraGrid.Columns.GridColumn colCapDonViTinhLookup;
        private DevExpress.XtraEditors.CheckEdit chkTrangThai;
        private DevExpress.XtraEditors.TextEdit txtMoTa;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnSua;
        private DevExpress.XtraEditors.SimpleButton btnXoa;
        private DevExpress.XtraEditors.SimpleButton btnBoQua;
        private DevExpress.XtraEditors.SimpleButton btnThoat;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
    }
}

//namespace PathoSoft
//{
//    partial class frmHC_DanhMucDonViTinh
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            this.gridControl = new DevExpress.XtraGrid.GridControl();
//            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
//            this.txtMaDonViTinh = new DevExpress.XtraEditors.TextEdit();
//            this.txtTenDonViTinh = new DevExpress.XtraEditors.TextEdit();
//            this.chkTrangThai = new DevExpress.XtraEditors.CheckEdit();
//            this.txtMoTa = new DevExpress.XtraEditors.TextEdit();
//            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
//            this.btnSua = new DevExpress.XtraEditors.SimpleButton();
//            this.btnXoa = new DevExpress.XtraEditors.SimpleButton();
//            this.btnBoQua = new DevExpress.XtraEditors.SimpleButton();
//            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
//            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
//            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
//            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
//            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
//            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
//            this.gridLookUpEditCapDonViTinh = new DevExpress.XtraEditors.GridLookUpEdit();
//            this.gridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
//            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
//            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtMaDonViTinh.Properties)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonViTinh.Properties)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.chkTrangThai.Properties)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinh.Properties)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // gridControl
//            // 
//            this.gridControl.Location = new System.Drawing.Point(12, 12);
//            this.gridControl.MainView = this.gridView;
//            this.gridControl.Name = "gridControl";
//            this.gridControl.Size = new System.Drawing.Size(760, 300);
//            this.gridControl.TabIndex = 0;
//            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
//            this.gridView});
//            this.gridControl.Click += new System.EventHandler(this.gridControl_Click);
//            // 
//            // gridView
//            // 
//            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
//            this.gridColumn1});
//            this.gridView.GridControl = this.gridControl;
//            this.gridView.Name = "gridView";
//            this.gridView.OptionsBehavior.Editable = false;
//            this.gridView.OptionsView.ShowGroupPanel = false;
//            this.gridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView_FocusedRowChanged);
//            // 
//            // txtMaDonViTinh
//            // 
//            this.txtMaDonViTinh.Location = new System.Drawing.Point(120, 320);
//            this.txtMaDonViTinh.Name = "txtMaDonViTinh";
//            this.txtMaDonViTinh.Size = new System.Drawing.Size(200, 20);
//            this.txtMaDonViTinh.TabIndex = 1;
//            // 
//            // txtTenDonViTinh
//            // 
//            this.txtTenDonViTinh.Location = new System.Drawing.Point(120, 350);
//            this.txtTenDonViTinh.Name = "txtTenDonViTinh";
//            this.txtTenDonViTinh.Size = new System.Drawing.Size(200, 20);
//            this.txtTenDonViTinh.TabIndex = 2;
//            // 
//            // chkTrangThai
//            // 
//            this.chkTrangThai.Location = new System.Drawing.Point(120, 410);
//            this.chkTrangThai.Name = "chkTrangThai";
//            this.chkTrangThai.Properties.Caption = "Đang sử dụng";
//            this.chkTrangThai.Size = new System.Drawing.Size(200, 19);
//            this.chkTrangThai.TabIndex = 4;
//            // 
//            // txtMoTa
//            // 
//            this.txtMoTa.Location = new System.Drawing.Point(120, 440);
//            this.txtMoTa.Name = "txtMoTa";
//            this.txtMoTa.Size = new System.Drawing.Size(200, 20);
//            this.txtMoTa.TabIndex = 5;
//            // 
//            // btnThem
//            // 
//            this.btnThem.Location = new System.Drawing.Point(350, 320);
//            this.btnThem.Name = "btnThem";
//            this.btnThem.Size = new System.Drawing.Size(75, 23);
//            this.btnThem.TabIndex = 6;
//            this.btnThem.Text = "Thêm";
//            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
//            // 
//            // btnSua
//            // 
//            this.btnSua.Location = new System.Drawing.Point(350, 350);
//            this.btnSua.Name = "btnSua";
//            this.btnSua.Size = new System.Drawing.Size(75, 23);
//            this.btnSua.TabIndex = 7;
//            this.btnSua.Text = "Sửa";
//            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
//            // 
//            // btnXoa
//            // 
//            this.btnXoa.Location = new System.Drawing.Point(350, 380);
//            this.btnXoa.Name = "btnXoa";
//            this.btnXoa.Size = new System.Drawing.Size(75, 23);
//            this.btnXoa.TabIndex = 8;
//            this.btnXoa.Text = "Xóa";
//            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
//            // 
//            // btnBoQua
//            // 
//            this.btnBoQua.Location = new System.Drawing.Point(350, 410);
//            this.btnBoQua.Name = "btnBoQua";
//            this.btnBoQua.Size = new System.Drawing.Size(75, 23);
//            this.btnBoQua.TabIndex = 9;
//            this.btnBoQua.Text = "Bỏ qua";
//            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
//            // 
//            // btnThoat
//            // 
//            this.btnThoat.Location = new System.Drawing.Point(350, 440);
//            this.btnThoat.Name = "btnThoat";
//            this.btnThoat.Size = new System.Drawing.Size(75, 23);
//            this.btnThoat.TabIndex = 10;
//            this.btnThoat.Text = "Thoát";
//            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
//            // 
//            // labelControl1
//            // 
//            this.labelControl1.Location = new System.Drawing.Point(12, 320);
//            this.labelControl1.Name = "labelControl1";
//            this.labelControl1.Size = new System.Drawing.Size(71, 13);
//            this.labelControl1.TabIndex = 11;
//            this.labelControl1.Text = "Mã đơn vị tính:";
//            // 
//            // labelControl2
//            // 
//            this.labelControl2.Location = new System.Drawing.Point(12, 350);
//            this.labelControl2.Name = "labelControl2";
//            this.labelControl2.Size = new System.Drawing.Size(75, 13);
//            this.labelControl2.TabIndex = 12;
//            this.labelControl2.Text = "Tên đơn vị tính:";
//            // 
//            // labelControl3
//            // 
//            this.labelControl3.Location = new System.Drawing.Point(12, 380);
//            this.labelControl3.Name = "labelControl3";
//            this.labelControl3.Size = new System.Drawing.Size(76, 13);
//            this.labelControl3.TabIndex = 13;
//            this.labelControl3.Text = "Cấp đơn vị tính:";
//            // 
//            // labelControl4
//            // 
//            this.labelControl4.Location = new System.Drawing.Point(12, 410);
//            this.labelControl4.Name = "labelControl4";
//            this.labelControl4.Size = new System.Drawing.Size(53, 13);
//            this.labelControl4.TabIndex = 14;
//            this.labelControl4.Text = "Trạng thái:";
//            // 
//            // labelControl5
//            // 
//            this.labelControl5.Location = new System.Drawing.Point(12, 440);
//            this.labelControl5.Name = "labelControl5";
//            this.labelControl5.Size = new System.Drawing.Size(31, 13);
//            this.labelControl5.TabIndex = 15;
//            this.labelControl5.Text = "Mô tả:";
//            // 
//            // gridLookUpEditCapDonViTinh
//            // 
//            this.gridLookUpEditCapDonViTinh.Location = new System.Drawing.Point(122, 377);
//            this.gridLookUpEditCapDonViTinh.Name = "gridLookUpEditCapDonViTinh";
//            this.gridLookUpEditCapDonViTinh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
//            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
//            this.gridLookUpEditCapDonViTinh.Properties.View = this.gridLookUpEdit1View;
//            this.gridLookUpEditCapDonViTinh.Size = new System.Drawing.Size(198, 20);
//            this.gridLookUpEditCapDonViTinh.TabIndex = 16;
//            // 
//            // gridLookUpEdit1View
//            // 
//            this.gridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
//            this.gridLookUpEdit1View.Name = "gridLookUpEdit1View";
//            this.gridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
//            this.gridLookUpEdit1View.OptionsView.ShowGroupPanel = false;
//            // 
//            // gridColumn1
//            // 
//            this.gridColumn1.Caption = "gridColumn1";
//            this.gridColumn1.Name = "gridColumn1";
//            this.gridColumn1.Visible = true;
//            this.gridColumn1.VisibleIndex = 0;
//            // 
//            // frmHC_DanhMucDonViTinh
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(784, 481);
//            this.Controls.Add(this.gridLookUpEditCapDonViTinh);
//            this.Controls.Add(this.gridControl);
//            this.Controls.Add(this.txtMaDonViTinh);
//            this.Controls.Add(this.txtTenDonViTinh);
//            this.Controls.Add(this.chkTrangThai);
//            this.Controls.Add(this.txtMoTa);
//            this.Controls.Add(this.btnThem);
//            this.Controls.Add(this.btnSua);
//            this.Controls.Add(this.btnXoa);
//            this.Controls.Add(this.btnBoQua);
//            this.Controls.Add(this.btnThoat);
//            this.Controls.Add(this.labelControl1);
//            this.Controls.Add(this.labelControl2);
//            this.Controls.Add(this.labelControl3);
//            this.Controls.Add(this.labelControl4);
//            this.Controls.Add(this.labelControl5);
//            this.Name = "frmHC_DanhMucDonViTinh";
//            this.Text = "Quản lý danh mục đơn vị tính";
//            this.Load += new System.EventHandler(this.frmHC_DanhMucDonViTinh_Load);
//            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmHC_DanhMucDonViTinh_FormClosing);
//            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtMaDonViTinh.Properties)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonViTinh.Properties)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.chkTrangThai.Properties)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.txtMoTa.Properties)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEditCapDonViTinh.Properties)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).EndInit();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        private DevExpress.XtraGrid.GridControl gridControl;
//        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
//        private DevExpress.XtraEditors.TextEdit txtMaDonViTinh;
//        private DevExpress.XtraEditors.TextEdit txtTenDonViTinh;
//        private DevExpress.XtraEditors.CheckEdit chkTrangThai;
//        private DevExpress.XtraEditors.TextEdit txtMoTa;
//        private DevExpress.XtraEditors.SimpleButton btnThem;
//        private DevExpress.XtraEditors.SimpleButton btnSua;
//        private DevExpress.XtraEditors.SimpleButton btnXoa;
//        private DevExpress.XtraEditors.SimpleButton btnBoQua;
//        private DevExpress.XtraEditors.SimpleButton btnThoat;
//        private DevExpress.XtraEditors.LabelControl labelControl1;
//        private DevExpress.XtraEditors.LabelControl labelControl2;
//        private DevExpress.XtraEditors.LabelControl labelControl3;
//        private DevExpress.XtraEditors.LabelControl labelControl4;
//        private DevExpress.XtraEditors.LabelControl labelControl5;
//        private DevExpress.XtraEditors.GridLookUpEdit gridLookUpEditCapDonViTinh;
//        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit1View;
//        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
//    }
//}
