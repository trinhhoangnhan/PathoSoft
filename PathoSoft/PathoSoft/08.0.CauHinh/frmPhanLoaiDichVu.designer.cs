// File: PathoSoft/08.0.CauHinh/frmPhanLoaiDichVu.designer.cs
// Version: v2026.10.16.28
// Updated: 2026-10-16
// Changes: Add a DevExpress series-code editor and a series column to the existing numbering matrix layout.

namespace PathoSoft
{
    partial class frmPhanLoaiDichVu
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoaiDichVu = new System.Windows.Forms.ComboBox();
            this.lblManHinh = new System.Windows.Forms.Label();
            this.lblManHinhGiaTri = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnChonTatCa = new System.Windows.Forms.Button();
            this.btnBoChon = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblNoiThucHienDichVu = new System.Windows.Forms.Label();
            this.cboNoiThucHienDichVu = new System.Windows.Forms.ComboBox();
            this.btnLuuNoiThucHienDichVu = new System.Windows.Forms.Button();
            this.lblThongKe = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.gcDichVu = new DevExpress.XtraGrid.GridControl();
            this.grdDichVu = new PathoSoft.Controls.ExtraGridView();
            this.colChon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colMaDichVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenDichVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenLoaiHienTai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colManHinhHienTai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoCauHinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNoiThucHienDichVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcCauHinh = new DevExpress.XtraGrid.GridControl();
            this.grdCauHinh = new PathoSoft.Controls.ExtraGridView();
            this.colNoiThucHien = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKichThuocMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFormatSTB = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLengSTB = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCauHinhTrangThai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGhiChu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlCauHinhTop = new System.Windows.Forms.Panel();
            this.lblMaDaySo = new DevExpress.XtraEditors.LabelControl();
            this.txtMaDaySo = new DevExpress.XtraEditors.TextEdit();
            this.colMaDaySo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblTieuDeCauHinh = new System.Windows.Forms.Label();
            this.lblSoCauHinh = new System.Windows.Forms.Label();
            this.lblNoiThucHien = new System.Windows.Forms.Label();
            this.cboNoiThucHien = new System.Windows.Forms.ComboBox();
            this.lblKichThuocMau = new System.Windows.Forms.Label();
            this.cboKichThuocMau = new System.Windows.Forms.ComboBox();
            this.lblCauHinhFormat = new System.Windows.Forms.Label();
            this.txtCauHinhFormat = new System.Windows.Forms.TextBox();
            this.lblDoDai = new System.Windows.Forms.Label();
            this.lblDoDaiGiaTri = new System.Windows.Forms.Label();
            this.lblCauHinhTrangThai = new System.Windows.Forms.Label();
            this.cboCauHinhTrangThai = new System.Windows.Forms.ComboBox();
            this.chkBaoGomNgung = new System.Windows.Forms.CheckBox();
            this.lblCauHinhGhiChu = new System.Windows.Forms.Label();
            this.txtCauHinhGhiChu = new System.Windows.Forms.TextBox();
            this.btnCauHinhMoi = new System.Windows.Forms.Button();
            this.btnCauHinhLuu = new System.Windows.Forms.Button();
            this.btnCauHinhXoa = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcCauHinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdCauHinh)).BeginInit();
            this.pnlCauHinhTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDaySo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblNoiThucHienDichVu);
            this.pnlTop.Controls.Add(this.cboNoiThucHienDichVu);
            this.pnlTop.Controls.Add(this.btnLuuNoiThucHienDichVu);
            this.pnlTop.Controls.Add(this.lblLoai);
            this.pnlTop.Controls.Add(this.cboLoaiDichVu);
            this.pnlTop.Controls.Add(this.lblManHinh);
            this.pnlTop.Controls.Add(this.lblManHinhGiaTri);
            this.pnlTop.Controls.Add(this.btnLuu);
            this.pnlTop.Controls.Add(this.btnChonTatCa);
            this.pnlTop.Controls.Add(this.btnBoChon);
            this.pnlTop.Controls.Add(this.btnLamMoi);
            this.pnlTop.Controls.Add(this.btnThoat);
            this.pnlTop.Controls.Add(this.lblThongKe);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 88;
            this.pnlTop.Name = "pnlTop";
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Location = new System.Drawing.Point(12, 18);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Text = "Loại dịch vụ:";
            // 
            // cboLoaiDichVu
            // 
            this.cboLoaiDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDichVu.Location = new System.Drawing.Point(100, 14);
            this.cboLoaiDichVu.Name = "cboLoaiDichVu";
            this.cboLoaiDichVu.Size = new System.Drawing.Size(350, 24);
            this.cboLoaiDichVu.SelectedValueChanged += new System.EventHandler(this.cboLoaiDichVu_SelectedValueChanged);
            // 
            // lblManHinh
            // 
            this.lblManHinh.AutoSize = true;
            this.lblManHinh.Location = new System.Drawing.Point(470, 18);
            this.lblManHinh.Name = "lblManHinh";
            this.lblManHinh.Text = "Màn hình kết quả:";
            // 
            // lblManHinhGiaTri
            // 
            this.lblManHinhGiaTri.AutoSize = true;
            this.lblManHinhGiaTri.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblManHinhGiaTri.ForeColor = System.Drawing.Color.FromArgb(0, 90, 160);
            this.lblManHinhGiaTri.Location = new System.Drawing.Point(588, 18);
            this.lblManHinhGiaTri.Name = "lblManHinhGiaTri";
            this.lblManHinhGiaTri.Text = "-";
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(12, 48);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(105, 30);
            this.btnLuu.Text = "Lưu phân loại";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnChonTatCa
            // 
            this.btnChonTatCa.Location = new System.Drawing.Point(123, 48);
            this.btnChonTatCa.Name = "btnChonTatCa";
            this.btnChonTatCa.Size = new System.Drawing.Size(92, 30);
            this.btnChonTatCa.Text = "Chọn tất cả";
            this.btnChonTatCa.Click += new System.EventHandler(this.btnChonTatCa_Click);
            // 
            // btnBoChon
            // 
            this.btnBoChon.Location = new System.Drawing.Point(221, 48);
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new System.Drawing.Size(85, 30);
            this.btnBoChon.Text = "Bỏ chọn";
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(312, 48);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(80, 30);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(398, 48);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 30);
            this.btnThoat.Text = "Đóng";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // Nơi thực hiện riêng cho dịch vụ đang chọn
            //
            this.lblNoiThucHienDichVu.Location = new System.Drawing.Point(720, 54);
            this.lblNoiThucHienDichVu.Name = "lblNoiThucHienDichVu";
            this.lblNoiThucHienDichVu.Text = "Thực hiện tại:";
            this.cboNoiThucHienDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNoiThucHienDichVu.Location = new System.Drawing.Point(810, 50);
            this.cboNoiThucHienDichVu.Name = "cboNoiThucHienDichVu";
            this.cboNoiThucHienDichVu.Size = new System.Drawing.Size(245, 24);
            this.btnLuuNoiThucHienDichVu.Location = new System.Drawing.Point(1060, 48);
            this.btnLuuNoiThucHienDichVu.Name = "btnLuuNoiThucHienDichVu";
            this.btnLuuNoiThucHienDichVu.Size = new System.Drawing.Size(175, 30);
            this.btnLuuNoiThucHienDichVu.Text = "Lưu nơi thực hiện DV";
            this.btnLuuNoiThucHienDichVu.Click += new System.EventHandler(this.btnLuuNoiThucHienDichVu_Click);
            //
            // lblThongKe
            // 
            this.lblThongKe.AutoSize = true;
            this.lblThongKe.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.Location = new System.Drawing.Point(500, 56);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Text = "0 dịch vụ";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 88);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.gcDichVu);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.gcCauHinh);
            this.splitMain.Panel2.Controls.Add(this.pnlCauHinhTop);
            this.splitMain.Size = new System.Drawing.Size(1250, 592);
            this.splitMain.SplitterDistance = 780;
            this.splitMain.TabIndex = 1;
            // 
            // gcDichVu
            // 
            this.gcDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDichVu.MainView = this.grdDichVu;
            this.gcDichVu.Name = "gcDichVu";
            this.gcDichVu.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.gcDichVu.TabIndex = 0;
            this.gcDichVu.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdDichVu});
            // 
            // grdDichVu
            // 
            this.grdDichVu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colChon,
            this.colMaDichVu,
            this.colTenDichVu,
            this.colTenLoaiHienTai,
            this.colManHinhHienTai,
            this.colSoCauHinh,
            this.colNoiThucHienDichVu});
            this.grdDichVu.GridControl = this.gcDichVu;
            this.grdDichVu.Name = "grdDichVu";
            this.grdDichVu.OptionsBehavior.Editable = true;
            this.grdDichVu.OptionsFind.AlwaysVisible = true;
            this.grdDichVu.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.grdDichVu.OptionsView.ColumnAutoWidth = false;
            this.grdDichVu.OptionsView.ShowAutoFilterRow = true;
            this.grdDichVu.OptionsView.ShowGroupPanel = false;
            this.grdDichVu.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.grdDichVu_FocusedRowChanged);
            this.grdDichVu.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.grdDichVu_CellValueChanged);
            // 
            // colNoiThucHienDichVu
            //
            this.colNoiThucHienDichVu.Caption = "Nơi thực hiện dịch vụ";
            this.colNoiThucHienDichVu.FieldName = "TenNoiThucHienDichVu";
            this.colNoiThucHienDichVu.Name = "colNoiThucHienDichVu";
            this.colNoiThucHienDichVu.OptionsColumn.AllowEdit = false;
            this.colNoiThucHienDichVu.Visible = true;
            this.colNoiThucHienDichVu.VisibleIndex = 6;
            this.colNoiThucHienDichVu.Width = 185;
            //
            // colChon
            // 
            this.colChon.Caption = "Chọn";
            this.colChon.ColumnEdit = this.repositoryItemCheckEdit1;
            this.colChon.FieldName = "IsSelected";
            this.colChon.Name = "colChon";
            this.colChon.OptionsColumn.AllowEdit = true;
            this.colChon.OptionsColumn.FixedWidth = true;
            this.colChon.Visible = true;
            this.colChon.VisibleIndex = 0;
            this.colChon.Width = 55;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            this.repositoryItemCheckEdit1.EditValueChanged += new System.EventHandler(this.repositoryItemCheckEdit1_EditValueChanged);
            // 
            // colMaDichVu
            // 
            this.colMaDichVu.Caption = "Mã dịch vụ";
            this.colMaDichVu.FieldName = "DVuCode";
            this.colMaDichVu.Name = "colMaDichVu";
            this.colMaDichVu.OptionsColumn.AllowEdit = false;
            this.colMaDichVu.OptionsColumn.ReadOnly = true;
            this.colMaDichVu.Visible = true;
            this.colMaDichVu.VisibleIndex = 1;
            this.colMaDichVu.Width = 115;
            // 
            // colTenDichVu
            // 
            this.colTenDichVu.Caption = "Tên dịch vụ";
            this.colTenDichVu.FieldName = "TenDVu";
            this.colTenDichVu.Name = "colTenDichVu";
            this.colTenDichVu.OptionsColumn.AllowEdit = false;
            this.colTenDichVu.OptionsColumn.ReadOnly = true;
            this.colTenDichVu.Visible = true;
            this.colTenDichVu.VisibleIndex = 2;
            this.colTenDichVu.Width = 280;
            // 
            // colTenLoaiHienTai
            // 
            this.colTenLoaiHienTai.Caption = "Phân loại hiện tại";
            this.colTenLoaiHienTai.FieldName = "TenLoaiHienTai";
            this.colTenLoaiHienTai.Name = "colTenLoaiHienTai";
            this.colTenLoaiHienTai.OptionsColumn.AllowEdit = false;
            this.colTenLoaiHienTai.OptionsColumn.ReadOnly = true;
            this.colTenLoaiHienTai.Visible = true;
            this.colTenLoaiHienTai.VisibleIndex = 3;
            this.colTenLoaiHienTai.Width = 210;
            // 
            // colManHinhHienTai
            // 
            this.colManHinhHienTai.Caption = "Màn hình kết quả";
            this.colManHinhHienTai.FieldName = "ManHinhNhapKQHienTai";
            this.colManHinhHienTai.Name = "colManHinhHienTai";
            this.colManHinhHienTai.OptionsColumn.AllowEdit = false;
            this.colManHinhHienTai.OptionsColumn.ReadOnly = true;
            this.colManHinhHienTai.Visible = true;
            this.colManHinhHienTai.VisibleIndex = 4;
            this.colManHinhHienTai.Width = 155;
            // 
            // colSoCauHinh
            // 
            this.colSoCauHinh.Caption = "Số cấu hình STB";
            this.colSoCauHinh.FieldName = "SoCauHinhSTB";
            this.colSoCauHinh.Name = "colSoCauHinh";
            this.colSoCauHinh.OptionsColumn.AllowEdit = false;
            this.colSoCauHinh.OptionsColumn.ReadOnly = true;
            this.colSoCauHinh.Visible = true;
            this.colSoCauHinh.VisibleIndex = 5;
            this.colSoCauHinh.Width = 105;
            // 
            // pnlCauHinhTop
            // 
            this.pnlCauHinhTop.Controls.Add(this.lblMaDaySo);
            this.pnlCauHinhTop.Controls.Add(this.txtMaDaySo);
            this.lblMaDaySo.Location = new System.Drawing.Point(8, 169);
            this.lblMaDaySo.Name = "lblMaDaySo";
            this.lblMaDaySo.Text = "Mã dãy số";
            this.txtMaDaySo.Location = new System.Drawing.Point(125, 165);
            this.txtMaDaySo.Name = "txtMaDaySo";
            this.txtMaDaySo.Size = new System.Drawing.Size(320, 23);
            this.txtMaDaySo.Properties.MaxLength = 50;
            this.txtMaDaySo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaDaySo.Properties.NullValuePrompt = "Để trống: tự chọn dãy theo format";
            this.pnlCauHinhTop.Controls.Add(this.lblTieuDeCauHinh);
            this.pnlCauHinhTop.Controls.Add(this.lblSoCauHinh);
            this.pnlCauHinhTop.Controls.Add(this.lblNoiThucHien);
            this.pnlCauHinhTop.Controls.Add(this.cboNoiThucHien);
            this.pnlCauHinhTop.Controls.Add(this.lblKichThuocMau);
            this.pnlCauHinhTop.Controls.Add(this.cboKichThuocMau);
            this.pnlCauHinhTop.Controls.Add(this.lblCauHinhFormat);
            this.pnlCauHinhTop.Controls.Add(this.txtCauHinhFormat);
            this.pnlCauHinhTop.Controls.Add(this.lblDoDai);
            this.pnlCauHinhTop.Controls.Add(this.lblDoDaiGiaTri);
            this.pnlCauHinhTop.Controls.Add(this.lblCauHinhTrangThai);
            this.pnlCauHinhTop.Controls.Add(this.cboCauHinhTrangThai);
            this.pnlCauHinhTop.Controls.Add(this.chkBaoGomNgung);
            this.pnlCauHinhTop.Controls.Add(this.lblCauHinhGhiChu);
            this.pnlCauHinhTop.Controls.Add(this.txtCauHinhGhiChu);
            this.pnlCauHinhTop.Controls.Add(this.btnCauHinhMoi);
            this.pnlCauHinhTop.Controls.Add(this.btnCauHinhLuu);
            this.pnlCauHinhTop.Controls.Add(this.btnCauHinhXoa);
            this.pnlCauHinhTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCauHinhTop.Height = 267;
            this.pnlCauHinhTop.Name = "pnlCauHinhTop";
            // 
            // lblTieuDeCauHinh
            // 
            this.lblTieuDeCauHinh.AutoSize = true;
            this.lblTieuDeCauHinh.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeCauHinh.Location = new System.Drawing.Point(8, 7);
            this.lblTieuDeCauHinh.Name = "lblTieuDeCauHinh";
            this.lblTieuDeCauHinh.Text = "Ma trận format số tiêu bản";
            // 
            // lblSoCauHinh
            // 
            this.lblSoCauHinh.AutoSize = true;
            this.lblSoCauHinh.Location = new System.Drawing.Point(8, 24);
            this.lblSoCauHinh.Name = "lblSoCauHinh";
            this.lblSoCauHinh.Text = "0 cấu hình";
            // 
            // lblNoiThucHien
            // 
            this.lblNoiThucHien.AutoSize = true;
            this.lblNoiThucHien.Location = new System.Drawing.Point(8, 53);
            this.lblNoiThucHien.Name = "lblNoiThucHien";
            this.lblNoiThucHien.Text = "Nơi thực hiện";
            // 
            // cboNoiThucHien
            // 
            this.cboNoiThucHien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNoiThucHien.Location = new System.Drawing.Point(125, 49);
            this.cboNoiThucHien.Name = "cboNoiThucHien";
            this.cboNoiThucHien.Size = new System.Drawing.Size(320, 24);
            // 
            // lblKichThuocMau
            // 
            this.lblKichThuocMau.AutoSize = true;
            this.lblKichThuocMau.Location = new System.Drawing.Point(8, 82);
            this.lblKichThuocMau.Name = "lblKichThuocMau";
            this.lblKichThuocMau.Text = "Kích thước mẫu";
            // 
            // cboKichThuocMau
            // 
            this.cboKichThuocMau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKichThuocMau.Location = new System.Drawing.Point(125, 78);
            this.cboKichThuocMau.Name = "cboKichThuocMau";
            this.cboKichThuocMau.Size = new System.Drawing.Size(320, 24);
            // 
            // lblCauHinhFormat
            // 
            this.lblCauHinhFormat.AutoSize = true;
            this.lblCauHinhFormat.Location = new System.Drawing.Point(8, 111);
            this.lblCauHinhFormat.Name = "lblCauHinhFormat";
            this.lblCauHinhFormat.Text = "Format số tiêu bản";
            // 
            // txtCauHinhFormat
            // 
            this.txtCauHinhFormat.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCauHinhFormat.Location = new System.Drawing.Point(125, 107);
            this.txtCauHinhFormat.Name = "txtCauHinhFormat";
            this.txtCauHinhFormat.Size = new System.Drawing.Size(170, 23);
            this.txtCauHinhFormat.TextChanged += new System.EventHandler(this.txtCauHinhFormat_TextChanged);
            // 
            // lblDoDai
            // 
            this.lblDoDai.AutoSize = true;
            this.lblDoDai.Location = new System.Drawing.Point(315, 111);
            this.lblDoDai.Name = "lblDoDai";
            this.lblDoDai.Text = "Độ dài:";
            // 
            // lblDoDaiGiaTri
            // 
            this.lblDoDaiGiaTri.AutoSize = true;
            this.lblDoDaiGiaTri.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoDaiGiaTri.Location = new System.Drawing.Point(370, 111);
            this.lblDoDaiGiaTri.Name = "lblDoDaiGiaTri";
            this.lblDoDaiGiaTri.Text = "0";
            // 
            // lblCauHinhTrangThai
            // 
            this.lblCauHinhTrangThai.AutoSize = true;
            this.lblCauHinhTrangThai.Location = new System.Drawing.Point(8, 140);
            this.lblCauHinhTrangThai.Name = "lblCauHinhTrangThai";
            this.lblCauHinhTrangThai.Text = "Trạng thái";
            // 
            // cboCauHinhTrangThai
            // 
            this.cboCauHinhTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCauHinhTrangThai.Items.AddRange(new object[] {
            "Đang sử dụng",
            "Ngưng"});
            this.cboCauHinhTrangThai.Location = new System.Drawing.Point(125, 136);
            this.cboCauHinhTrangThai.Name = "cboCauHinhTrangThai";
            this.cboCauHinhTrangThai.Size = new System.Drawing.Size(170, 24);
            // 
            // chkBaoGomNgung
            // 
            this.chkBaoGomNgung.AutoSize = true;
            this.chkBaoGomNgung.Location = new System.Drawing.Point(315, 139);
            this.chkBaoGomNgung.Name = "chkBaoGomNgung";
            this.chkBaoGomNgung.Text = "Hiện cấu hình ngưng";
            this.chkBaoGomNgung.CheckedChanged += new System.EventHandler(this.chkBaoGomNgung_CheckedChanged);
            // 
            // lblCauHinhGhiChu
            // 
            this.lblCauHinhGhiChu.AutoSize = true;
            this.lblCauHinhGhiChu.Location = new System.Drawing.Point(8, 198);
            this.lblCauHinhGhiChu.Name = "lblCauHinhGhiChu";
            this.lblCauHinhGhiChu.Text = "Ghi chú";
            // 
            // txtCauHinhGhiChu
            // 
            this.txtCauHinhGhiChu.Location = new System.Drawing.Point(125, 194);
            this.txtCauHinhGhiChu.Name = "txtCauHinhGhiChu";
            this.txtCauHinhGhiChu.Size = new System.Drawing.Size(320, 23);
            // 
            // btnCauHinhMoi
            // 
            this.btnCauHinhMoi.Location = new System.Drawing.Point(125, 226);
            this.btnCauHinhMoi.Name = "btnCauHinhMoi";
            this.btnCauHinhMoi.Size = new System.Drawing.Size(90, 30);
            this.btnCauHinhMoi.Text = "Thêm mới";
            this.btnCauHinhMoi.Click += new System.EventHandler(this.btnCauHinhMoi_Click);
            // 
            // btnCauHinhLuu
            // 
            this.btnCauHinhLuu.Location = new System.Drawing.Point(221, 226);
            this.btnCauHinhLuu.Name = "btnCauHinhLuu";
            this.btnCauHinhLuu.Size = new System.Drawing.Size(90, 30);
            this.btnCauHinhLuu.Text = "Lưu cấu hình";
            this.btnCauHinhLuu.Click += new System.EventHandler(this.btnCauHinhLuu_Click);
            // 
            // btnCauHinhXoa
            // 
            this.btnCauHinhXoa.Location = new System.Drawing.Point(317, 226);
            this.btnCauHinhXoa.Name = "btnCauHinhXoa";
            this.btnCauHinhXoa.Size = new System.Drawing.Size(128, 30);
            this.btnCauHinhXoa.Text = "Ngưng sử dụng";
            this.btnCauHinhXoa.Click += new System.EventHandler(this.btnCauHinhXoa_Click);
            // 
            // gcCauHinh
            // 
            this.gcCauHinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcCauHinh.MainView = this.grdCauHinh;
            this.gcCauHinh.Name = "gcCauHinh";
            this.gcCauHinh.TabIndex = 1;
            this.gcCauHinh.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdCauHinh});
            // 
            // grdCauHinh
            // 
            this.grdCauHinh.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoiThucHien,
            this.colKichThuocMau,
            this.colFormatSTB,
            this.colLengSTB,
            this.colCauHinhTrangThai,
            this.colGhiChu,
            this.colMaDaySo});
            this.colMaDaySo.Name = "colMaDaySo";
            this.colMaDaySo.Caption = "Mã dãy số";
            this.colMaDaySo.FieldName = "MaDaySo";
            this.colMaDaySo.Visible = true;
            this.colMaDaySo.VisibleIndex = 6;
            this.colMaDaySo.Width = 140;
            this.grdCauHinh.GridControl = this.gcCauHinh;
            this.grdCauHinh.Name = "grdCauHinh";
            this.grdCauHinh.OptionsBehavior.Editable = false;
            this.grdCauHinh.OptionsFind.AlwaysVisible = true;
            this.grdCauHinh.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.grdCauHinh.OptionsView.ColumnAutoWidth = false;
            this.grdCauHinh.OptionsView.ShowAutoFilterRow = true;
            this.grdCauHinh.OptionsView.ShowGroupPanel = false;
            this.grdCauHinh.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.grdCauHinh_RowClick);
            // 
            // colNoiThucHien
            // 
            this.colNoiThucHien.Caption = "Nơi thực hiện";
            this.colNoiThucHien.FieldName = "TenNoiThucHien";
            this.colNoiThucHien.Name = "colNoiThucHien";
            this.colNoiThucHien.Visible = true;
            this.colNoiThucHien.VisibleIndex = 0;
            this.colNoiThucHien.Width = 145;
            // 
            // colKichThuocMau
            // 
            this.colKichThuocMau.Caption = "Kích thước mẫu";
            this.colKichThuocMau.FieldName = "TenKichThuocMau";
            this.colKichThuocMau.Name = "colKichThuocMau";
            this.colKichThuocMau.Visible = true;
            this.colKichThuocMau.VisibleIndex = 1;
            this.colKichThuocMau.Width = 130;
            // 
            // colFormatSTB
            // 
            this.colFormatSTB.Caption = "Format số tiêu bản";
            this.colFormatSTB.FieldName = "FormatSTB";
            this.colFormatSTB.Name = "colFormatSTB";
            this.colFormatSTB.Visible = true;
            this.colFormatSTB.VisibleIndex = 2;
            this.colFormatSTB.Width = 125;
            // 
            // colLengSTB
            // 
            this.colLengSTB.Caption = "Độ dài";
            this.colLengSTB.FieldName = "LengSTB";
            this.colLengSTB.Name = "colLengSTB";
            this.colLengSTB.Visible = true;
            this.colLengSTB.VisibleIndex = 3;
            this.colLengSTB.Width = 60;
            // 
            // colCauHinhTrangThai
            // 
            this.colCauHinhTrangThai.Caption = "Trạng thái";
            this.colCauHinhTrangThai.FieldName = "TenTrangThai";
            this.colCauHinhTrangThai.Name = "colCauHinhTrangThai";
            this.colCauHinhTrangThai.Visible = true;
            this.colCauHinhTrangThai.VisibleIndex = 4;
            this.colCauHinhTrangThai.Width = 70;
            // 
            // colGhiChu
            // 
            this.colGhiChu.Caption = "Ghi chú";
            this.colGhiChu.FieldName = "GhiChu";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.Visible = true;
            this.colGhiChu.VisibleIndex = 5;
            this.colGhiChu.Width = 260;
            // 
            // frmPhanLoaiDichVu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 680);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmPhanLoaiDichVu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phân loại dịch vụ và ma trận số tiêu bản";
            this.Load += new System.EventHandler(this.frmPhanLoaiDichVu_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcCauHinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdCauHinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDaySo.Properties)).EndInit();
            this.pnlCauHinhTop.ResumeLayout(false);
            this.pnlCauHinhTop.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoaiDichVu;
        private System.Windows.Forms.Label lblManHinh;
        private System.Windows.Forms.Label lblManHinhGiaTri;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnChonTatCa;
        private System.Windows.Forms.Button btnBoChon;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label lblNoiThucHienDichVu;
        private System.Windows.Forms.ComboBox cboNoiThucHienDichVu;
        private System.Windows.Forms.Button btnLuuNoiThucHienDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colNoiThucHienDichVu;
        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.SplitContainer splitMain;
        private DevExpress.XtraGrid.GridControl gcDichVu;
        private PathoSoft.Controls.ExtraGridView grdDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colChon;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colMaDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colTenDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colTenLoaiHienTai;
        private DevExpress.XtraGrid.Columns.GridColumn colManHinhHienTai;
        private DevExpress.XtraGrid.Columns.GridColumn colSoCauHinh;
        private System.Windows.Forms.Panel pnlCauHinhTop;
        private DevExpress.XtraEditors.LabelControl lblMaDaySo;
        private DevExpress.XtraEditors.TextEdit txtMaDaySo;
        private DevExpress.XtraGrid.Columns.GridColumn colMaDaySo;
        private System.Windows.Forms.Label lblTieuDeCauHinh;
        private System.Windows.Forms.Label lblSoCauHinh;
        private System.Windows.Forms.Label lblNoiThucHien;
        private System.Windows.Forms.ComboBox cboNoiThucHien;
        private System.Windows.Forms.Label lblKichThuocMau;
        private System.Windows.Forms.ComboBox cboKichThuocMau;
        private System.Windows.Forms.Label lblCauHinhFormat;
        private System.Windows.Forms.TextBox txtCauHinhFormat;
        private System.Windows.Forms.Label lblDoDai;
        private System.Windows.Forms.Label lblDoDaiGiaTri;
        private System.Windows.Forms.Label lblCauHinhTrangThai;
        private System.Windows.Forms.ComboBox cboCauHinhTrangThai;
        private System.Windows.Forms.CheckBox chkBaoGomNgung;
        private System.Windows.Forms.Label lblCauHinhGhiChu;
        private System.Windows.Forms.TextBox txtCauHinhGhiChu;
        private System.Windows.Forms.Button btnCauHinhMoi;
        private System.Windows.Forms.Button btnCauHinhLuu;
        private System.Windows.Forms.Button btnCauHinhXoa;
        private DevExpress.XtraGrid.GridControl gcCauHinh;
        private PathoSoft.Controls.ExtraGridView grdCauHinh;
        private DevExpress.XtraGrid.Columns.GridColumn colNoiThucHien;
        private DevExpress.XtraGrid.Columns.GridColumn colKichThuocMau;
        private DevExpress.XtraGrid.Columns.GridColumn colFormatSTB;
        private DevExpress.XtraGrid.Columns.GridColumn colLengSTB;
        private DevExpress.XtraGrid.Columns.GridColumn colCauHinhTrangThai;
        private DevExpress.XtraGrid.Columns.GridColumn colGhiChu;
    }
}
