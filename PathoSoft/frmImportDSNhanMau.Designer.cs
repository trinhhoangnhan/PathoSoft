namespace PathoSoft
{
    partial class frmImportDSNhanMau
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.lblThongKe = new DevExpress.XtraEditors.LabelControl();
            this.lblDuongDan = new DevExpress.XtraEditors.LabelControl();
            this.lblFile = new DevExpress.XtraEditors.LabelControl();
            this.lblDoiTac = new DevExpress.XtraEditors.LabelControl();
            this.comDSDoiTac = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.viewDoiTac = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colIDDoiTac = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenDoiTac = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnLoadFile = new DevExpress.XtraEditors.SimpleButton();
            this.btnTienXuLy = new DevExpress.XtraEditors.SimpleButton();
            this.btnImport = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiTemplate = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiTemplateMau = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.tabControl = new DevExpress.XtraTab.XtraTabControl();
            this.tabFile = new DevExpress.XtraTab.XtraTabPage();
            this.gridFile = new DevExpress.XtraGrid.GridControl();
            this.viewFile = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colFileRow = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileDiaChi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileNamSinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileGioiTinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileDienThoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileMaHSKH = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileDonViGuiMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileBacSiChiDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileChanDoan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileChiDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileLoaiBenhPham = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFilePara = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileCCCD = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileNgayLayMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileNgayGuiMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileNgayNhanMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFileStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabProcessed = new DevExpress.XtraTab.XtraTabPage();
            this.gridProcessed = new DevExpress.XtraGrid.GridControl();
            this.viewProcessed = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProcessedRowNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedSourceRow = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedDiaChi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedNamSinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedGioiTinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedDienThoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedMaBenhNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedSoPhieu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedDonViGuiMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedBacSi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedChiDinh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedChanDoan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedBenhPham = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedPara = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedCCCD = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedNgayLayMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedNgayGuiMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedNgayNhanMau = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedValidation = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProcessedStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoDichVu = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.viewRepoDichVu = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colRepoDVuCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRepoTenDVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRepoDonGia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoDonViGuiMau = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.viewRepoDonViGuiMau = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colRepoMaDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRepoTenDonVi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoBacSiChiDinh = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.viewRepoBacSiChiDinh = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colRepoMaBacSi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRepoTenBacSi = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comDSDoiTac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDoiTac)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabFile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFile)).BeginInit();
            this.tabProcessed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProcessed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcessed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoDonViGuiMau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoDonViGuiMau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoBacSiChiDinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoBacSiChiDinh)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblThongKe);
            this.panelTop.Controls.Add(this.lblDuongDan);
            this.panelTop.Controls.Add(this.lblFile);
            this.panelTop.Controls.Add(this.lblDoiTac);
            this.panelTop.Controls.Add(this.comDSDoiTac);
            this.panelTop.Controls.Add(this.btnLoadFile);
            this.panelTop.Controls.Add(this.btnTienXuLy);
            this.panelTop.Controls.Add(this.btnImport);
            this.panelTop.Controls.Add(this.btnTaiTemplate);
            this.panelTop.Controls.Add(this.btnTaiTemplateMau);
            this.panelTop.Controls.Add(this.btnThoat);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1420, 105);
            this.panelTop.TabIndex = 0;
            // 
            // lblThongKe
            // 
            this.lblThongKe.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.Appearance.Options.UseFont = true;
            this.lblThongKe.Location = new System.Drawing.Point(12, 78);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(111, 18);
            this.lblThongKe.TabIndex = 8;
            this.lblThongKe.Text = "Số dòng đã đọc: 0";
            // 
            // lblDuongDan
            // 
            this.lblDuongDan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDuongDan.Location = new System.Drawing.Point(50, 54);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new System.Drawing.Size(1348, 18);
            this.lblDuongDan.TabIndex = 7;
            this.lblDuongDan.Text = "Chưa chọn file";
            // 
            // lblFile
            // 
            this.lblFile.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblFile.Appearance.Options.UseFont = true;
            this.lblFile.Location = new System.Drawing.Point(12, 54);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(29, 18);
            this.lblFile.TabIndex = 6;
            this.lblFile.Text = "File:";
            // 
            // lblDoiTac
            // 
            this.lblDoiTac.Location = new System.Drawing.Point(12, 19);
            this.lblDoiTac.Name = "lblDoiTac";
            this.lblDoiTac.Size = new System.Drawing.Size(50, 16);
            this.lblDoiTac.TabIndex = 0;
            this.lblDoiTac.Text = "Đối tác:";
            // 
            // comDSDoiTac
            // 
            this.comDSDoiTac.Location = new System.Drawing.Point(68, 15);
            this.comDSDoiTac.Name = "comDSDoiTac";
            this.comDSDoiTac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comDSDoiTac.Properties.NullText = "Chọn đối tác";
            this.comDSDoiTac.Properties.PopupView = this.viewDoiTac;
            this.comDSDoiTac.Size = new System.Drawing.Size(280, 22);
            this.comDSDoiTac.TabIndex = 1;
            this.comDSDoiTac.EditValueChanged += new System.EventHandler(this.comDSDoiTac_EditValueChanged);
            // 
            // viewDoiTac
            // 
            this.viewDoiTac.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIDDoiTac,
            this.colTenDoiTac});
            this.viewDoiTac.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewDoiTac.Name = "viewDoiTac";
            this.viewDoiTac.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewDoiTac.OptionsView.ShowGroupPanel = false;
            // 
            // colIDDoiTac
            // 
            this.colIDDoiTac.Caption = "ID";
            this.colIDDoiTac.FieldName = "IDDoiTac";
            this.colIDDoiTac.Name = "colIDDoiTac";
            this.colIDDoiTac.Visible = true;
            this.colIDDoiTac.VisibleIndex = 0;
            this.colIDDoiTac.Width = 60;
            // 
            // colTenDoiTac
            // 
            this.colTenDoiTac.Caption = "Tên đối tác";
            this.colTenDoiTac.FieldName = "TenDoiTac";
            this.colTenDoiTac.Name = "colTenDoiTac";
            this.colTenDoiTac.Visible = true;
            this.colTenDoiTac.VisibleIndex = 1;
            this.colTenDoiTac.Width = 220;
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadFile.Appearance.Options.UseFont = true;
            this.btnLoadFile.Location = new System.Drawing.Point(377, 8);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(130, 36);
            this.btnLoadFile.TabIndex = 2;
            this.btnLoadFile.Text = "1. Chọn file";
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // btnTienXuLy
            // 
            this.btnTienXuLy.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnTienXuLy.Appearance.Options.UseFont = true;
            this.btnTienXuLy.Location = new System.Drawing.Point(513, 8);
            this.btnTienXuLy.Name = "btnTienXuLy";
            this.btnTienXuLy.Size = new System.Drawing.Size(145, 36);
            this.btnTienXuLy.TabIndex = 3;
            this.btnTienXuLy.Text = "2. Tiền xử lý";
            this.btnTienXuLy.Click += new System.EventHandler(this.btnTienXuLy_Click);
            // 
            // btnImport
            // 
            this.btnImport.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnImport.Appearance.Options.UseFont = true;
            this.btnImport.Location = new System.Drawing.Point(664, 8);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(145, 36);
            this.btnImport.TabIndex = 4;
            this.btnImport.Text = "3. Import DB";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnTaiTemplate
            // 
            this.btnTaiTemplate.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnTaiTemplate.Appearance.Options.UseFont = true;
            this.btnTaiTemplate.Location = new System.Drawing.Point(830, 8);
            this.btnTaiTemplate.Name = "btnTaiTemplate";
            this.btnTaiTemplate.Size = new System.Drawing.Size(165, 36);
            this.btnTaiTemplate.TabIndex = 9;
            this.btnTaiTemplate.Text = "Tải template";
            this.btnTaiTemplate.ToolTip = "Tải file Excel trống kèm sheet hướng dẫn cho từng trường";
            this.btnTaiTemplate.Click += new System.EventHandler(this.btnTaiTemplate_Click);
            // 
            // btnTaiTemplateMau
            // 
            this.btnTaiTemplateMau.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnTaiTemplateMau.Appearance.Options.UseFont = true;
            this.btnTaiTemplateMau.Location = new System.Drawing.Point(1001, 8);
            this.btnTaiTemplateMau.Name = "btnTaiTemplateMau";
            this.btnTaiTemplateMau.Size = new System.Drawing.Size(190, 36);
            this.btnTaiTemplateMau.TabIndex = 10;
            this.btnTaiTemplateMau.Text = "Template có dữ liệu mẫu";
            this.btnTaiTemplateMau.ToolTip = "Tải file Excel có hướng dẫn và 5 dòng dữ liệu mẫu với mã dịch vụ TEST";
            this.btnTaiTemplateMau.Click += new System.EventHandler(this.btnTaiTemplateMau_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThoat.Location = new System.Drawing.Point(1303, 8);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(105, 36);
            this.btnThoat.TabIndex = 11;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 105);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedTabPage = this.tabFile;
            this.tabControl.Size = new System.Drawing.Size(1420, 695);
            this.tabControl.TabIndex = 1;
            this.tabControl.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabFile,
            this.tabProcessed});
            // 
            // tabFile
            // 
            this.tabFile.Controls.Add(this.gridFile);
            this.tabFile.Name = "tabFile";
            this.tabFile.Size = new System.Drawing.Size(1418, 665);
            this.tabFile.Text = "Nội dung file";
            // 
            // gridFile
            // 
            this.gridFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFile.Location = new System.Drawing.Point(0, 0);
            this.gridFile.MainView = this.viewFile;
            this.gridFile.Name = "gridFile";
            this.gridFile.Size = new System.Drawing.Size(1418, 665);
            this.gridFile.TabIndex = 0;
            this.gridFile.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewFile});
            // 
            // viewFile
            // 
            this.viewFile.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colFileRow,
            this.colFileHoTen,
            this.colFileDiaChi,
            this.colFileNamSinh,
            this.colFileGioiTinh,
            this.colFileDienThoai,
            this.colFileMaHSKH,
            this.colFileDonViGuiMau,
            this.colFileBacSiChiDinh,
            this.colFileChanDoan,
            this.colFileChiDinh,
            this.colFileLoaiBenhPham,
            this.colFilePara,
            this.colFileCCCD,
            this.colFileNgayLayMau,
            this.colFileNgayGuiMau,
            this.colFileNgayNhanMau,
            this.colFileStatus});
            this.viewFile.GridControl = this.gridFile;
            this.viewFile.Name = "viewFile";
            this.viewFile.OptionsBehavior.AutoPopulateColumns = false;
            this.viewFile.OptionsBehavior.Editable = true;
            this.viewFile.OptionsView.ColumnAutoWidth = false;
            this.viewFile.OptionsView.ShowAutoFilterRow = true;
            this.viewFile.OptionsView.ShowGroupPanel = false;
            // 
            // raw file columns
            // 
            this.colFileRow.Caption = "Dòng file";
            this.colFileRow.FieldName = "__SourceRowNumber";
            this.colFileRow.Name = "colFileRow";
            this.colFileRow.OptionsColumn.AllowEdit = false;
            this.colFileRow.OptionsColumn.ReadOnly = true;
            this.colFileRow.Visible = true;
            this.colFileRow.VisibleIndex = 0;
            this.colFileRow.Width = 70;
            this.colFileHoTen.Caption = "Họ tên";
            this.colFileHoTen.FieldName = "HoTen";
            this.colFileHoTen.Name = "colFileHoTen";
            this.colFileHoTen.Visible = true;
            this.colFileHoTen.VisibleIndex = 1;
            this.colFileHoTen.Width = 170;
            this.colFileDiaChi.Caption = "Địa chỉ";
            this.colFileDiaChi.FieldName = "DiaChi";
            this.colFileDiaChi.Name = "colFileDiaChi";
            this.colFileDiaChi.Visible = true;
            this.colFileDiaChi.VisibleIndex = 2;
            this.colFileDiaChi.Width = 220;
            this.colFileNamSinh.Caption = "Năm sinh";
            this.colFileNamSinh.FieldName = "NamSinh";
            this.colFileNamSinh.Name = "colFileNamSinh";
            this.colFileNamSinh.Visible = true;
            this.colFileNamSinh.VisibleIndex = 3;
            this.colFileNamSinh.Width = 80;
            this.colFileGioiTinh.Caption = "Giới tính";
            this.colFileGioiTinh.FieldName = "GioiTinh";
            this.colFileGioiTinh.Name = "colFileGioiTinh";
            this.colFileGioiTinh.Visible = true;
            this.colFileGioiTinh.VisibleIndex = 4;
            this.colFileGioiTinh.Width = 75;
            this.colFileDienThoai.Caption = "Điện thoại";
            this.colFileDienThoai.FieldName = "DienThoai";
            this.colFileDienThoai.Name = "colFileDienThoai";
            this.colFileDienThoai.Visible = true;
            this.colFileDienThoai.VisibleIndex = 5;
            this.colFileDienThoai.Width = 105;
            this.colFileMaHSKH.Caption = "Mã HSKH";
            this.colFileMaHSKH.FieldName = "MaHSKH";
            this.colFileMaHSKH.Name = "colFileMaHSKH";
            this.colFileMaHSKH.Visible = true;
            this.colFileMaHSKH.VisibleIndex = 6;
            this.colFileMaHSKH.Width = 100;
            this.colFileDonViGuiMau.Caption = "Đơn vị gửi mẫu";
            this.colFileDonViGuiMau.FieldName = "DonViGuiMau";
            this.colFileDonViGuiMau.Name = "colFileDonViGuiMau";
            this.colFileDonViGuiMau.Visible = true;
            this.colFileDonViGuiMau.VisibleIndex = 7;
            this.colFileDonViGuiMau.Width = 170;
            this.colFileBacSiChiDinh.Caption = "BS chỉ định";
            this.colFileBacSiChiDinh.FieldName = "BacSiChiDinh";
            this.colFileBacSiChiDinh.Name = "colFileBacSiChiDinh";
            this.colFileBacSiChiDinh.Visible = true;
            this.colFileBacSiChiDinh.VisibleIndex = 8;
            this.colFileBacSiChiDinh.Width = 140;
            this.colFileChanDoan.Caption = "Chẩn đoán";
            this.colFileChanDoan.FieldName = "ChanDoan";
            this.colFileChanDoan.Name = "colFileChanDoan";
            this.colFileChanDoan.Visible = true;
            this.colFileChanDoan.VisibleIndex = 9;
            this.colFileChanDoan.Width = 180;
            this.colFileChiDinh.Caption = "Dịch vụ chỉ định";
            this.colFileChiDinh.FieldName = "ChiDinh";
            this.colFileChiDinh.Name = "colFileChiDinh";
            this.colFileChiDinh.Visible = true;
            this.colFileChiDinh.VisibleIndex = 10;
            this.colFileChiDinh.Width = 200;
            this.colFileLoaiBenhPham.Caption = "Loại bệnh phẩm";
            this.colFileLoaiBenhPham.FieldName = "LoaiBenhPham";
            this.colFileLoaiBenhPham.Name = "colFileLoaiBenhPham";
            this.colFileLoaiBenhPham.Visible = true;
            this.colFileLoaiBenhPham.VisibleIndex = 11;
            this.colFileLoaiBenhPham.Width = 150;
            this.colFilePara.Caption = "PARA";
            this.colFilePara.FieldName = "Para";
            this.colFilePara.Name = "colFilePara";
            this.colFilePara.Visible = true;
            this.colFilePara.VisibleIndex = 12;
            this.colFilePara.Width = 75;
            this.colFileCCCD.Caption = "CCCD";
            this.colFileCCCD.FieldName = "CCCD";
            this.colFileCCCD.Name = "colFileCCCD";
            this.colFileCCCD.Visible = true;
            this.colFileCCCD.VisibleIndex = 13;
            this.colFileCCCD.Width = 110;
            this.colFileNgayLayMau.Caption = "Ngày lấy mẫu";
            this.colFileNgayLayMau.FieldName = "NgayLayMau";
            this.colFileNgayLayMau.Name = "colFileNgayLayMau";
            this.colFileNgayLayMau.Visible = true;
            this.colFileNgayLayMau.VisibleIndex = 14;
            this.colFileNgayLayMau.Width = 105;
            this.colFileNgayGuiMau.Caption = "Ngày gửi mẫu";
            this.colFileNgayGuiMau.FieldName = "NgayGuiMau";
            this.colFileNgayGuiMau.Name = "colFileNgayGuiMau";
            this.colFileNgayGuiMau.Visible = true;
            this.colFileNgayGuiMau.VisibleIndex = 15;
            this.colFileNgayGuiMau.Width = 105;
            this.colFileNgayNhanMau.Caption = "Ngày nhận mẫu";
            this.colFileNgayNhanMau.FieldName = "NgayNhanMau";
            this.colFileNgayNhanMau.Name = "colFileNgayNhanMau";
            this.colFileNgayNhanMau.Visible = true;
            this.colFileNgayNhanMau.VisibleIndex = 16;
            this.colFileNgayNhanMau.Width = 105;
            this.colFileStatus.Caption = "Trạng thái import";
            this.colFileStatus.FieldName = "TrangThaiImport";
            this.colFileStatus.Name = "colFileStatus";
            this.colFileStatus.OptionsColumn.AllowEdit = false;
            this.colFileStatus.OptionsColumn.ReadOnly = true;
            this.colFileStatus.Visible = true;
            this.colFileStatus.VisibleIndex = 17;
            this.colFileStatus.Width = 300;
            // 
            // tabProcessed
            // 
            this.tabProcessed.Controls.Add(this.gridProcessed);
            this.tabProcessed.Name = "tabProcessed";
            this.tabProcessed.Size = new System.Drawing.Size(1418, 665);
            this.tabProcessed.Text = "Dữ liệu tiền xử lý";
            // 
            // gridProcessed
            // 
            this.gridProcessed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProcessed.Location = new System.Drawing.Point(0, 0);
            this.gridProcessed.MainView = this.viewProcessed;
            this.gridProcessed.Name = "gridProcessed";
            this.gridProcessed.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repoDichVu,
            this.repoDonViGuiMau,
            this.repoBacSiChiDinh});
            this.gridProcessed.Size = new System.Drawing.Size(1418, 665);
            this.gridProcessed.TabIndex = 0;
            this.gridProcessed.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewProcessed});
            // 
            // viewProcessed
            // 
            this.viewProcessed.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProcessedRowNo,
            this.colProcessedSourceRow,
            this.colProcessedHoTen,
            this.colProcessedDiaChi,
            this.colProcessedNamSinh,
            this.colProcessedGioiTinh,
            this.colProcessedDienThoai,
            this.colProcessedMaBenhNhan,
            this.colProcessedSoPhieu,
            this.colProcessedDonViGuiMau,
            this.colProcessedBacSi,
            this.colProcessedChiDinh,
            this.colProcessedChanDoan,
            this.colProcessedBenhPham,
            this.colProcessedPara,
            this.colProcessedCCCD,
            this.colProcessedNgayLayMau,
            this.colProcessedNgayGuiMau,
            this.colProcessedNgayNhanMau,
            this.colProcessedValidation,
            this.colProcessedStatus});
            this.viewProcessed.GridControl = this.gridProcessed;
            this.viewProcessed.Name = "viewProcessed";
            this.viewProcessed.OptionsBehavior.AutoPopulateColumns = false;
            this.viewProcessed.OptionsBehavior.Editable = true;
            this.viewProcessed.OptionsView.ColumnAutoWidth = false;
            this.viewProcessed.OptionsView.ShowAutoFilterRow = true;
            this.viewProcessed.OptionsView.ShowGroupPanel = false;
            // 
            // processed columns
            // 
            this.colProcessedRowNo.Caption = "STT";
            this.colProcessedRowNo.FieldName = "RowNo";
            this.colProcessedRowNo.Name = "colProcessedRowNo";
            this.colProcessedRowNo.OptionsColumn.AllowEdit = false;
            this.colProcessedRowNo.OptionsColumn.ReadOnly = true;
            this.colProcessedRowNo.Visible = true;
            this.colProcessedRowNo.VisibleIndex = 0;
            this.colProcessedRowNo.Width = 55;
            this.colProcessedSourceRow.Caption = "Dòng file";
            this.colProcessedSourceRow.FieldName = "SourceRowNumber";
            this.colProcessedSourceRow.Name = "colProcessedSourceRow";
            this.colProcessedSourceRow.OptionsColumn.AllowEdit = false;
            this.colProcessedSourceRow.OptionsColumn.ReadOnly = true;
            this.colProcessedSourceRow.Visible = true;
            this.colProcessedSourceRow.VisibleIndex = 1;
            this.colProcessedSourceRow.Width = 70;
            this.colProcessedHoTen.Caption = "Họ tên bệnh nhân";
            this.colProcessedHoTen.FieldName = "HoTenBenhNhan";
            this.colProcessedHoTen.Name = "colProcessedHoTen";
            this.colProcessedHoTen.Visible = true;
            this.colProcessedHoTen.VisibleIndex = 2;
            this.colProcessedHoTen.Width = 170;
            this.colProcessedDiaChi.Caption = "Địa chỉ";
            this.colProcessedDiaChi.FieldName = "DiaChi";
            this.colProcessedDiaChi.Name = "colProcessedDiaChi";
            this.colProcessedDiaChi.Visible = true;
            this.colProcessedDiaChi.VisibleIndex = 3;
            this.colProcessedDiaChi.Width = 200;
            this.colProcessedNamSinh.Caption = "Năm sinh";
            this.colProcessedNamSinh.FieldName = "NamSinh";
            this.colProcessedNamSinh.Name = "colProcessedNamSinh";
            this.colProcessedNamSinh.Visible = true;
            this.colProcessedNamSinh.VisibleIndex = 4;
            this.colProcessedNamSinh.Width = 75;
            this.colProcessedGioiTinh.Caption = "Giới tính";
            this.colProcessedGioiTinh.FieldName = "GioiTinhHienThi";
            this.colProcessedGioiTinh.Name = "colProcessedGioiTinh";
            this.colProcessedGioiTinh.Visible = true;
            this.colProcessedGioiTinh.VisibleIndex = 5;
            this.colProcessedGioiTinh.Width = 75;
            this.colProcessedDienThoai.Caption = "Điện thoại";
            this.colProcessedDienThoai.FieldName = "DienThoai";
            this.colProcessedDienThoai.Name = "colProcessedDienThoai";
            this.colProcessedDienThoai.Visible = true;
            this.colProcessedDienThoai.VisibleIndex = 6;
            this.colProcessedDienThoai.Width = 105;
            this.colProcessedMaBenhNhan.Caption = "Mã bệnh nhân";
            this.colProcessedMaBenhNhan.FieldName = "MaBenhNhan";
            this.colProcessedMaBenhNhan.Name = "colProcessedMaBenhNhan";
            this.colProcessedMaBenhNhan.Visible = true;
            this.colProcessedMaBenhNhan.VisibleIndex = 7;
            this.colProcessedMaBenhNhan.Width = 110;
            this.colProcessedSoPhieu.Caption = "Số phiếu";
            this.colProcessedSoPhieu.FieldName = "SoPhieu";
            this.colProcessedSoPhieu.Name = "colProcessedSoPhieu";
            this.colProcessedSoPhieu.Visible = true;
            this.colProcessedSoPhieu.VisibleIndex = 8;
            this.colProcessedSoPhieu.Width = 175;
            this.colProcessedDonViGuiMau.Caption = "Đơn vị gửi mẫu";
            this.colProcessedDonViGuiMau.ColumnEdit = this.repoDonViGuiMau;
            this.colProcessedDonViGuiMau.FieldName = "DonViGuiMau";
            this.colProcessedDonViGuiMau.Name = "colProcessedDonViGuiMau";
            this.colProcessedDonViGuiMau.Visible = true;
            this.colProcessedDonViGuiMau.VisibleIndex = 9;
            this.colProcessedDonViGuiMau.Width = 160;
            this.colProcessedBacSi.Caption = "Bác sĩ chỉ định";
            this.colProcessedBacSi.ColumnEdit = this.repoBacSiChiDinh;
            this.colProcessedBacSi.FieldName = "BacSiChiDinh";
            this.colProcessedBacSi.Name = "colProcessedBacSi";
            this.colProcessedBacSi.Visible = true;
            this.colProcessedBacSi.VisibleIndex = 10;
            this.colProcessedBacSi.Width = 140;
            this.colProcessedChanDoan.Caption = "Chẩn đoán";
            this.colProcessedChanDoan.FieldName = "ChanDoanLamSang";
            this.colProcessedChanDoan.Name = "colProcessedChanDoan";
            this.colProcessedChanDoan.Visible = true;
            this.colProcessedChanDoan.VisibleIndex = 11;
            this.colProcessedChanDoan.Width = 180;
            this.colProcessedChiDinh.Caption = "Dịch vụ chỉ định";
            this.colProcessedChiDinh.ColumnEdit = this.repoDichVu;
            this.colProcessedChiDinh.FieldName = "ChiDinh";
            this.colProcessedChiDinh.Name = "colProcessedChiDinh";
            this.colProcessedChiDinh.Visible = true;
            this.colProcessedChiDinh.VisibleIndex = 12;
            this.colProcessedChiDinh.Width = 200;
            this.colProcessedBenhPham.Caption = "Bệnh phẩm";
            this.colProcessedBenhPham.FieldName = "MieuTaBenhPham";
            this.colProcessedBenhPham.Name = "colProcessedBenhPham";
            this.colProcessedBenhPham.Visible = true;
            this.colProcessedBenhPham.VisibleIndex = 13;
            this.colProcessedBenhPham.Width = 150;
            this.colProcessedPara.Caption = "PARA";
            this.colProcessedPara.FieldName = "Para";
            this.colProcessedPara.Name = "colProcessedPara";
            this.colProcessedPara.Visible = true;
            this.colProcessedPara.VisibleIndex = 14;
            this.colProcessedPara.Width = 75;
            this.colProcessedCCCD.Caption = "CCCD";
            this.colProcessedCCCD.FieldName = "CCCD";
            this.colProcessedCCCD.Name = "colProcessedCCCD";
            this.colProcessedCCCD.Visible = true;
            this.colProcessedCCCD.VisibleIndex = 15;
            this.colProcessedCCCD.Width = 110;
            this.colProcessedNgayLayMau.Caption = "Ngày lấy mẫu";
            this.colProcessedNgayLayMau.FieldName = "NgayLayMau";
            this.colProcessedNgayLayMau.Name = "colProcessedNgayLayMau";
            this.colProcessedNgayLayMau.Visible = true;
            this.colProcessedNgayLayMau.VisibleIndex = 16;
            this.colProcessedNgayLayMau.Width = 100;
            this.colProcessedNgayGuiMau.Caption = "Ngày gửi mẫu";
            this.colProcessedNgayGuiMau.FieldName = "NgayGuiMau";
            this.colProcessedNgayGuiMau.Name = "colProcessedNgayGuiMau";
            this.colProcessedNgayGuiMau.Visible = true;
            this.colProcessedNgayGuiMau.VisibleIndex = 17;
            this.colProcessedNgayGuiMau.Width = 100;
            this.colProcessedNgayNhanMau.Caption = "Ngày nhận mẫu";
            this.colProcessedNgayNhanMau.FieldName = "NgayNhanMau";
            this.colProcessedNgayNhanMau.Name = "colProcessedNgayNhanMau";
            this.colProcessedNgayNhanMau.Visible = true;
            this.colProcessedNgayNhanMau.VisibleIndex = 18;
            this.colProcessedNgayNhanMau.Width = 100;
            this.colProcessedValidation.Caption = "Lỗi tiền xử lý";
            this.colProcessedValidation.FieldName = "TrangThaiTienXuLy";
            this.colProcessedValidation.Name = "colProcessedValidation";
            this.colProcessedValidation.OptionsColumn.AllowEdit = false;
            this.colProcessedValidation.OptionsColumn.ReadOnly = true;
            this.colProcessedValidation.Visible = true;
            this.colProcessedValidation.VisibleIndex = 19;
            this.colProcessedValidation.Width = 280;
            this.colProcessedStatus.Caption = "Trạng thái import";
            this.colProcessedStatus.FieldName = "TrangThaiImport";
            this.colProcessedStatus.Name = "colProcessedStatus";
            this.colProcessedStatus.OptionsColumn.AllowEdit = false;
            this.colProcessedStatus.OptionsColumn.ReadOnly = true;
            this.colProcessedStatus.Visible = true;
            this.colProcessedStatus.VisibleIndex = 20;
            this.colProcessedStatus.Width = 300;
            // 
            // repoDichVu
            // 
            this.repoDichVu.AutoHeight = false;
            this.repoDichVu.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repoDichVu.DisplayMember = "TenDVu";
            this.repoDichVu.Name = "repoDichVu";
            this.repoDichVu.NullText = "";
            this.repoDichVu.PopupView = this.viewRepoDichVu;
            this.repoDichVu.ValidateOnEnterKey = true;
            this.repoDichVu.ValueMember = "DVuCode";
            // 
            // viewRepoDichVu
            // 
            this.viewRepoDichVu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colRepoDVuCode,
            this.colRepoTenDVu,
            this.colRepoDonGia});
            this.viewRepoDichVu.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewRepoDichVu.Name = "viewRepoDichVu";
            this.viewRepoDichVu.OptionsFind.AlwaysVisible = true;
            this.viewRepoDichVu.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewRepoDichVu.OptionsView.ShowAutoFilterRow = true;
            this.viewRepoDichVu.OptionsView.ShowGroupPanel = false;
            // 
            // colRepoDVuCode
            // 
            this.colRepoDVuCode.Caption = "Mã DV";
            this.colRepoDVuCode.FieldName = "DVuCode";
            this.colRepoDVuCode.Name = "colRepoDVuCode";
            this.colRepoDVuCode.Visible = true;
            this.colRepoDVuCode.VisibleIndex = 0;
            this.colRepoDVuCode.Width = 90;
            // 
            // colRepoTenDVu
            // 
            this.colRepoTenDVu.Caption = "Tên dịch vụ";
            this.colRepoTenDVu.FieldName = "TenDVu";
            this.colRepoTenDVu.Name = "colRepoTenDVu";
            this.colRepoTenDVu.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colRepoTenDVu.Visible = true;
            this.colRepoTenDVu.VisibleIndex = 1;
            this.colRepoTenDVu.Width = 320;
            // 
            // colRepoDonGia
            // 
            this.colRepoDonGia.Caption = "Đơn giá";
            this.colRepoDonGia.FieldName = "DonGia";
            this.colRepoDonGia.Name = "colRepoDonGia";
            this.colRepoDonGia.Visible = true;
            this.colRepoDonGia.VisibleIndex = 2;
            this.colRepoDonGia.Width = 100;
            // 
            // repoDonViGuiMau
            // 
            this.repoDonViGuiMau.AutoHeight = false;
            this.repoDonViGuiMau.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repoDonViGuiMau.DisplayMember = "TenDonVi";
            this.repoDonViGuiMau.Name = "repoDonViGuiMau";
            this.repoDonViGuiMau.NullText = "";
            this.repoDonViGuiMau.PopupView = this.viewRepoDonViGuiMau;
            this.repoDonViGuiMau.ValidateOnEnterKey = true;
            this.repoDonViGuiMau.ValueMember = "MaDonVi";
            // 
            // viewRepoDonViGuiMau
            // 
            this.viewRepoDonViGuiMau.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colRepoMaDonVi,
            this.colRepoTenDonVi});
            this.viewRepoDonViGuiMau.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewRepoDonViGuiMau.Name = "viewRepoDonViGuiMau";
            this.viewRepoDonViGuiMau.OptionsFind.AlwaysVisible = true;
            this.viewRepoDonViGuiMau.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewRepoDonViGuiMau.OptionsView.ShowAutoFilterRow = true;
            this.viewRepoDonViGuiMau.OptionsView.ShowGroupPanel = false;
            // 
            // colRepoMaDonVi
            // 
            this.colRepoMaDonVi.Caption = "Mã đơn vị";
            this.colRepoMaDonVi.FieldName = "MaDonVi";
            this.colRepoMaDonVi.Name = "colRepoMaDonVi";
            this.colRepoMaDonVi.Visible = true;
            this.colRepoMaDonVi.VisibleIndex = 0;
            this.colRepoMaDonVi.Width = 90;
            // 
            // colRepoTenDonVi
            // 
            this.colRepoTenDonVi.Caption = "Tên đơn vị";
            this.colRepoTenDonVi.FieldName = "TenDonVi";
            this.colRepoTenDonVi.Name = "colRepoTenDonVi";
            this.colRepoTenDonVi.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colRepoTenDonVi.Visible = true;
            this.colRepoTenDonVi.VisibleIndex = 1;
            this.colRepoTenDonVi.Width = 320;
            // 
            // repoBacSiChiDinh
            // 
            this.repoBacSiChiDinh.AutoHeight = false;
            this.repoBacSiChiDinh.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repoBacSiChiDinh.DisplayMember = "HoTen";
            this.repoBacSiChiDinh.Name = "repoBacSiChiDinh";
            this.repoBacSiChiDinh.NullText = "";
            this.repoBacSiChiDinh.PopupView = this.viewRepoBacSiChiDinh;
            this.repoBacSiChiDinh.ValidateOnEnterKey = true;
            this.repoBacSiChiDinh.ValueMember = "ptvid";
            // 
            // viewRepoBacSiChiDinh
            // 
            this.viewRepoBacSiChiDinh.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colRepoMaBacSi,
            this.colRepoTenBacSi});
            this.viewRepoBacSiChiDinh.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.viewRepoBacSiChiDinh.Name = "viewRepoBacSiChiDinh";
            this.viewRepoBacSiChiDinh.OptionsFind.AlwaysVisible = true;
            this.viewRepoBacSiChiDinh.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewRepoBacSiChiDinh.OptionsView.ShowAutoFilterRow = true;
            this.viewRepoBacSiChiDinh.OptionsView.ShowGroupPanel = false;
            // 
            // colRepoMaBacSi
            // 
            this.colRepoMaBacSi.Caption = "Mã BS";
            this.colRepoMaBacSi.FieldName = "ptvid";
            this.colRepoMaBacSi.Name = "colRepoMaBacSi";
            this.colRepoMaBacSi.Visible = true;
            this.colRepoMaBacSi.VisibleIndex = 0;
            this.colRepoMaBacSi.Width = 90;
            // 
            // colRepoTenBacSi
            // 
            this.colRepoTenBacSi.Caption = "Tên bác sĩ";
            this.colRepoTenBacSi.FieldName = "HoTen";
            this.colRepoTenBacSi.Name = "colRepoTenBacSi";
            this.colRepoTenBacSi.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colRepoTenBacSi.Visible = true;
            this.colRepoTenBacSi.VisibleIndex = 1;
            this.colRepoTenBacSi.Width = 320;
            // 
            // 
            // frmImportDSNhanMau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1420, 800);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelTop);
            this.Name = "frmImportDSNhanMau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Import danh sách yêu cầu dịch vụ GPB";
            this.Load += new System.EventHandler(this.frmImportDSNhanMau_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comDSDoiTac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDoiTac)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabFile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridFile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewFile)).EndInit();
            this.tabProcessed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridProcessed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcessed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoDonViGuiMau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoDonViGuiMau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoBacSiChiDinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRepoBacSiChiDinh)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.LabelControl lblThongKe;
        private DevExpress.XtraEditors.LabelControl lblDuongDan;
        private DevExpress.XtraEditors.LabelControl lblFile;
        private DevExpress.XtraEditors.LabelControl lblDoiTac;
        private DevExpress.XtraEditors.SearchLookUpEdit comDSDoiTac;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDoiTac;
        private DevExpress.XtraGrid.Columns.GridColumn colIDDoiTac;
        private DevExpress.XtraGrid.Columns.GridColumn colTenDoiTac;
        private DevExpress.XtraEditors.SimpleButton btnLoadFile;
        private DevExpress.XtraEditors.SimpleButton btnTienXuLy;
        private DevExpress.XtraEditors.SimpleButton btnImport;
        private DevExpress.XtraEditors.SimpleButton btnTaiTemplate;
        private DevExpress.XtraEditors.SimpleButton btnTaiTemplateMau;
        private DevExpress.XtraEditors.SimpleButton btnThoat;
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabFile;
        private DevExpress.XtraTab.XtraTabPage tabProcessed;
        private DevExpress.XtraGrid.GridControl gridFile;
        private DevExpress.XtraGrid.Views.Grid.GridView viewFile;
        private DevExpress.XtraGrid.Columns.GridColumn colFileRow;
        private DevExpress.XtraGrid.Columns.GridColumn colFileHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colFileDiaChi;
        private DevExpress.XtraGrid.Columns.GridColumn colFileNamSinh;
        private DevExpress.XtraGrid.Columns.GridColumn colFileGioiTinh;
        private DevExpress.XtraGrid.Columns.GridColumn colFileDienThoai;
        private DevExpress.XtraGrid.Columns.GridColumn colFileMaHSKH;
        private DevExpress.XtraGrid.Columns.GridColumn colFileDonViGuiMau;
        private DevExpress.XtraGrid.Columns.GridColumn colFileBacSiChiDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colFileChanDoan;
        private DevExpress.XtraGrid.Columns.GridColumn colFileChiDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colFileLoaiBenhPham;
        private DevExpress.XtraGrid.Columns.GridColumn colFilePara;
        private DevExpress.XtraGrid.Columns.GridColumn colFileCCCD;
        private DevExpress.XtraGrid.Columns.GridColumn colFileNgayLayMau;
        private DevExpress.XtraGrid.Columns.GridColumn colFileNgayGuiMau;
        private DevExpress.XtraGrid.Columns.GridColumn colFileNgayNhanMau;
        private DevExpress.XtraGrid.Columns.GridColumn colFileStatus;
        private DevExpress.XtraGrid.GridControl gridProcessed;
        private DevExpress.XtraGrid.Views.Grid.GridView viewProcessed;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedRowNo;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedSourceRow;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedDiaChi;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedNamSinh;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedGioiTinh;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedDienThoai;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedMaBenhNhan;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedSoPhieu;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedDonViGuiMau;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedBacSi;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedChiDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedChanDoan;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedBenhPham;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedPara;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedCCCD;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedNgayLayMau;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedNgayGuiMau;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedNgayNhanMau;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedValidation;
        private DevExpress.XtraGrid.Columns.GridColumn colProcessedStatus;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repoDichVu;
        private DevExpress.XtraGrid.Views.Grid.GridView viewRepoDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoDVuCode;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoTenDVu;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoDonGia;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repoDonViGuiMau;
        private DevExpress.XtraGrid.Views.Grid.GridView viewRepoDonViGuiMau;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoMaDonVi;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoTenDonVi;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repoBacSiChiDinh;
        private DevExpress.XtraGrid.Views.Grid.GridView viewRepoBacSiChiDinh;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoMaBacSi;
        private DevExpress.XtraGrid.Columns.GridColumn colRepoTenBacSi;
    }
}
