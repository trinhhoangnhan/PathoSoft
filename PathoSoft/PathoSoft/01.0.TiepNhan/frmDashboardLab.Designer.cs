namespace PathoSoft
{
    partial class frmDashboardLab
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
            this.components = new System.ComponentModel.Container();
            this._refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilter = new DevExpress.XtraEditors.PanelControl();
            this.lblTuNgay = new DevExpress.XtraEditors.LabelControl();
            this.datTuNgay = new DevExpress.XtraEditors.DateEdit();
            this.lblDenNgay = new DevExpress.XtraEditors.LabelControl();
            this.datDenNgay = new DevExpress.XtraEditors.DateEdit();
            this.lblDoiTac = new DevExpress.XtraEditors.LabelControl();
            this.cboDoiTac = new DevExpress.XtraEditors.LookUpEdit();
            this._refreshTimer.Interval = 60000;
            this._refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.btnHomNay = new DevExpress.XtraEditors.SimpleButton();
            this.btn7Ngay = new DevExpress.XtraEditors.SimpleButton();
            this.chkAutoRefresh = new DevExpress.XtraEditors.CheckEdit();
            this.btnXuatExcel = new DevExpress.XtraEditors.SimpleButton();
            this.lblCapNhat = new DevExpress.XtraEditors.LabelControl();
            this.tblKpi = new System.Windows.Forms.TableLayoutPanel();
            this.grpKpiChuaXacNhan = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleChuaXacNhan = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiChuaXacNhan = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiNhanMau = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleNhanMau = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiNhanMau = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiDaNhapKQ = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleDaNhapKQ = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiDaNhapKQ = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiDaKetLuan = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleDaKetLuan = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiDaKetLuan = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiDaPhatHanh = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleDaPhatHanh = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiDaPhatHanh = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiChuaKetLuan = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleChuaKetLuan = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiChuaKetLuan = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiQuaHan = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleQuaHan = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiQuaHan = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiTyLe = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleTyLe = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiTyLeKetLuan = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiTAT = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleTAT = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiTAT = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiDaiThe = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleDaiThe = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiDaiThe = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiBlock = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleBlock = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiBlock = new DevExpress.XtraEditors.LabelControl();
            this.grpKpiSLA = new DevExpress.XtraEditors.GroupControl();
            this.lblTitleSLA = new DevExpress.XtraEditors.LabelControl();
            this.lblKpiSLA = new DevExpress.XtraEditors.LabelControl();
            this.tblChart = new System.Windows.Forms.TableLayoutPanel();
            this.chartXuHuong = new DevExpress.XtraCharts.ChartControl();
            this.chartTrangThai = new DevExpress.XtraCharts.ChartControl();
            this.tabChiTiet = new DevExpress.XtraTab.XtraTabControl();
            this.tabTonDong = new DevExpress.XtraTab.XtraTabPage();
            this.gridBacklog = new DevExpress.XtraGrid.GridControl();
            this.gvBacklog = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colBacklogSoTieuBan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogDichVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogDoiTac = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogNgayNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogSoNgayCho = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogSLA = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogSoNgayTre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogTrangThai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogDaiThe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBacklogBlock = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabDichVu = new DevExpress.XtraTab.XtraTabPage();
            this.gridDichVu = new DevExpress.XtraGrid.GridControl();
            this.gvDichVu = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDvCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvKQ = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvKL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvTon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvQuaHan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDvTyLe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabDoiTac = new DevExpress.XtraTab.XtraTabPage();
            this.gridDoiTac = new DevExpress.XtraGrid.GridControl();
            this.gvDoiTac = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDtTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtKQ = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtKL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtTon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtQuaHan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDtTAT = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabCanhBao = new DevExpress.XtraTab.XtraTabPage();
            this.gridCanhBao = new DevExpress.XtraGrid.GridControl();
            this.gvCanhBao = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCbSoTieuBan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCbHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCbDichVu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCbDoiTac = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCbNgayNhan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCbCanhBao = new DevExpress.XtraGrid.Columns.GridColumn();
            this.layoutMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFilter)).BeginInit();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datTuNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datTuNgay.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDenNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDenNgay.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDoiTac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoRefresh.Properties)).BeginInit();
            this.tblKpi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiChuaXacNhan)).BeginInit();
            this.grpKpiChuaXacNhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiNhanMau)).BeginInit();
            this.grpKpiNhanMau.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaNhapKQ)).BeginInit();
            this.grpKpiDaNhapKQ.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaKetLuan)).BeginInit();
            this.grpKpiDaKetLuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaPhatHanh)).BeginInit();
            this.grpKpiDaPhatHanh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiChuaKetLuan)).BeginInit();
            this.grpKpiChuaKetLuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiQuaHan)).BeginInit();
            this.grpKpiQuaHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiTyLe)).BeginInit();
            this.grpKpiTyLe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiTAT)).BeginInit();
            this.grpKpiTAT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaiThe)).BeginInit();
            this.grpKpiDaiThe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiBlock)).BeginInit();
            this.grpKpiBlock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiSLA)).BeginInit();
            this.grpKpiSLA.SuspendLayout();
            this.tblChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartXuHuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTrangThai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabChiTiet)).BeginInit();
            this.tabChiTiet.SuspendLayout();
            this.tabTonDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBacklog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBacklog)).BeginInit();
            this.tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDichVu)).BeginInit();
            this.tabDoiTac.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDoiTac)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoiTac)).BeginInit();
            this.tabCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCanhBao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvCanhBao)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.pnlFilter, 0, 0);
            this.layoutMain.Controls.Add(this.tblKpi, 0, 1);
            this.layoutMain.Controls.Add(this.tblChart, 0, 2);
            this.layoutMain.Controls.Add(this.tabChiTiet, 0, 3);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 4;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(1500, 960);
            this.layoutMain.TabIndex = 0;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Controls.Add(this.datTuNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.datDenNgay);
            this.pnlFilter.Controls.Add(this.lblDoiTac);
            this.pnlFilter.Controls.Add(this.cboDoiTac);
            this.pnlFilter.Controls.Add(this.btnTaiDuLieu);
            this.pnlFilter.Controls.Add(this.btnHomNay);
            this.pnlFilter.Controls.Add(this.btn7Ngay);
            this.pnlFilter.Controls.Add(this.chkAutoRefresh);
            this.pnlFilter.Controls.Add(this.btnXuatExcel);
            this.pnlFilter.Controls.Add(this.lblCapNhat);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1494, 56);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.Location = new System.Drawing.Point(14, 20);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(52, 16);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // datTuNgay
            // 
            this.datTuNgay.EditValue = new System.DateTime(2026, 8, 10, 0, 0, 0, 0);
            this.datTuNgay.Location = new System.Drawing.Point(70, 16);
            this.datTuNgay.Name = "datTuNgay";
            this.datTuNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datTuNgay.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datTuNgay.Size = new System.Drawing.Size(120, 22);
            this.datTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.Location = new System.Drawing.Point(205, 20);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(59, 16);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // datDenNgay
            // 
            this.datDenNgay.EditValue = new System.DateTime(2026, 8, 10, 0, 0, 0, 0);
            this.datDenNgay.Location = new System.Drawing.Point(270, 16);
            this.datDenNgay.Name = "datDenNgay";
            this.datDenNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDenNgay.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDenNgay.Size = new System.Drawing.Size(120, 22);
            this.datDenNgay.TabIndex = 3;
            // 
            // lblDoiTac
            // 
            this.lblDoiTac.Location = new System.Drawing.Point(405, 20);
            this.lblDoiTac.Name = "lblDoiTac";
            this.lblDoiTac.Size = new System.Drawing.Size(45, 16);
            this.lblDoiTac.TabIndex = 4;
            this.lblDoiTac.Text = "Đối tác:";
            // 
            // cboDoiTac
            // 
            this.cboDoiTac.Location = new System.Drawing.Point(455, 16);
            this.cboDoiTac.Name = "cboDoiTac";
            this.cboDoiTac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboDoiTac.Size = new System.Drawing.Size(250, 22);
            this.cboDoiTac.TabIndex = 5;
            this.cboDoiTac.EditValueChanged += new System.EventHandler(this.cboDoiTac_EditValueChanged);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Location = new System.Drawing.Point(720, 13);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(95, 32);
            this.btnTaiDuLieu.TabIndex = 6;
            this.btnTaiDuLieu.Text = "Làm mới";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // btnHomNay
            // 
            this.btnHomNay.Location = new System.Drawing.Point(822, 13);
            this.btnHomNay.Name = "btnHomNay";
            this.btnHomNay.Size = new System.Drawing.Size(75, 32);
            this.btnHomNay.TabIndex = 7;
            this.btnHomNay.Text = "Hôm nay";
            this.btnHomNay.Click += new System.EventHandler(this.btnHomNay_Click);
            // 
            // btn7Ngay
            // 
            this.btn7Ngay.Location = new System.Drawing.Point(904, 13);
            this.btn7Ngay.Name = "btn7Ngay";
            this.btn7Ngay.Size = new System.Drawing.Size(70, 32);
            this.btn7Ngay.TabIndex = 8;
            this.btn7Ngay.Text = "7 ngày";
            this.btn7Ngay.Click += new System.EventHandler(this.btn7Ngay_Click);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.Location = new System.Drawing.Point(984, 17);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Properties.Caption = "Tự làm mới 60 giây";
            this.chkAutoRefresh.Size = new System.Drawing.Size(145, 24);
            this.chkAutoRefresh.TabIndex = 9;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(1135, 13);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(95, 32);
            this.btnXuatExcel.TabIndex = 10;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // lblCapNhat
            // 
            this.lblCapNhat.Location = new System.Drawing.Point(1245, 20);
            this.lblCapNhat.Name = "lblCapNhat";
            this.lblCapNhat.Size = new System.Drawing.Size(83, 16);
            this.lblCapNhat.TabIndex = 11;
            this.lblCapNhat.Text = "Chưa cập nhật";
            // 
            // tblKpi
            // 
            this.tblKpi.ColumnCount = 6;
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tblKpi.Controls.Add(this.grpKpiChuaXacNhan, 0, 0);
            this.tblKpi.Controls.Add(this.grpKpiNhanMau, 1, 0);
            this.tblKpi.Controls.Add(this.grpKpiDaNhapKQ, 2, 0);
            this.tblKpi.Controls.Add(this.grpKpiDaKetLuan, 3, 0);
            this.tblKpi.Controls.Add(this.grpKpiDaPhatHanh, 4, 0);
            this.tblKpi.Controls.Add(this.grpKpiChuaKetLuan, 5, 0);
            this.tblKpi.Controls.Add(this.grpKpiQuaHan, 0, 1);
            this.tblKpi.Controls.Add(this.grpKpiTyLe, 1, 1);
            this.tblKpi.Controls.Add(this.grpKpiTAT, 2, 1);
            this.tblKpi.Controls.Add(this.grpKpiDaiThe, 3, 1);
            this.tblKpi.Controls.Add(this.grpKpiBlock, 4, 1);
            this.tblKpi.Controls.Add(this.grpKpiSLA, 5, 1);
            this.tblKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKpi.Location = new System.Drawing.Point(3, 65);
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.Padding = new System.Windows.Forms.Padding(4);
            this.tblKpi.RowCount = 2;
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKpi.Size = new System.Drawing.Size(1494, 169);
            this.tblKpi.TabIndex = 1;
            // 
            // grpKpiChuaXacNhan
            // 
            this.grpKpiChuaXacNhan.Controls.Add(this.lblKpiChuaXacNhan);
            this.grpKpiChuaXacNhan.Controls.Add(this.lblTitleChuaXacNhan);
            this.grpKpiChuaXacNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiChuaXacNhan.Location = new System.Drawing.Point(8, 8);
            this.grpKpiChuaXacNhan.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiChuaXacNhan.Name = "grpKpiChuaXacNhan";
            this.grpKpiChuaXacNhan.ShowCaption = false;
            this.grpKpiChuaXacNhan.Size = new System.Drawing.Size(239, 72);
            this.grpKpiChuaXacNhan.TabIndex = 0;
            // 
            // lblTitleChuaXacNhan
            // 
            this.lblTitleChuaXacNhan.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleChuaXacNhan.Appearance.Options.UseFont = true;
            this.lblTitleChuaXacNhan.Appearance.Options.UseTextOptions = true;
            this.lblTitleChuaXacNhan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleChuaXacNhan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleChuaXacNhan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleChuaXacNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleChuaXacNhan.Location = new System.Drawing.Point(2, 2);
            this.lblTitleChuaXacNhan.Name = "lblTitleChuaXacNhan";
            this.lblTitleChuaXacNhan.Size = new System.Drawing.Size(235, 28);
            this.lblTitleChuaXacNhan.TabIndex = 0;
            this.lblTitleChuaXacNhan.Text = "Chưa xác nhận";
            // 
            // lblKpiChuaXacNhan
            // 
            this.lblKpiChuaXacNhan.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiChuaXacNhan.Appearance.Options.UseFont = true;
            this.lblKpiChuaXacNhan.Appearance.Options.UseTextOptions = true;
            this.lblKpiChuaXacNhan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiChuaXacNhan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiChuaXacNhan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiChuaXacNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiChuaXacNhan.Location = new System.Drawing.Point(2, 30);
            this.lblKpiChuaXacNhan.Name = "lblKpiChuaXacNhan";
            this.lblKpiChuaXacNhan.Size = new System.Drawing.Size(235, 40);
            this.lblKpiChuaXacNhan.TabIndex = 1;
            this.lblKpiChuaXacNhan.Text = "0";
            // 
            // grpKpiNhanMau
            // 
            this.grpKpiNhanMau.Controls.Add(this.lblKpiNhanMau);
            this.grpKpiNhanMau.Controls.Add(this.lblTitleNhanMau);
            this.grpKpiNhanMau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiNhanMau.Location = new System.Drawing.Point(255, 8);
            this.grpKpiNhanMau.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiNhanMau.Name = "grpKpiNhanMau";
            this.grpKpiNhanMau.ShowCaption = false;
            this.grpKpiNhanMau.Size = new System.Drawing.Size(239, 72);
            this.grpKpiNhanMau.TabIndex = 1;
            // 
            // lblTitleNhanMau
            // 
            this.lblTitleNhanMau.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleNhanMau.Appearance.Options.UseFont = true;
            this.lblTitleNhanMau.Appearance.Options.UseTextOptions = true;
            this.lblTitleNhanMau.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleNhanMau.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleNhanMau.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleNhanMau.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleNhanMau.Location = new System.Drawing.Point(2, 2);
            this.lblTitleNhanMau.Name = "lblTitleNhanMau";
            this.lblTitleNhanMau.Size = new System.Drawing.Size(235, 28);
            this.lblTitleNhanMau.TabIndex = 0;
            this.lblTitleNhanMau.Text = "Đã nhận mẫu";
            // 
            // lblKpiNhanMau
            // 
            this.lblKpiNhanMau.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiNhanMau.Appearance.Options.UseFont = true;
            this.lblKpiNhanMau.Appearance.Options.UseTextOptions = true;
            this.lblKpiNhanMau.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiNhanMau.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiNhanMau.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiNhanMau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiNhanMau.Location = new System.Drawing.Point(2, 30);
            this.lblKpiNhanMau.Name = "lblKpiNhanMau";
            this.lblKpiNhanMau.Size = new System.Drawing.Size(235, 40);
            this.lblKpiNhanMau.TabIndex = 1;
            this.lblKpiNhanMau.Text = "0";
            // 
            // grpKpiDaNhapKQ
            // 
            this.grpKpiDaNhapKQ.Controls.Add(this.lblKpiDaNhapKQ);
            this.grpKpiDaNhapKQ.Controls.Add(this.lblTitleDaNhapKQ);
            this.grpKpiDaNhapKQ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiDaNhapKQ.Location = new System.Drawing.Point(502, 8);
            this.grpKpiDaNhapKQ.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiDaNhapKQ.Name = "grpKpiDaNhapKQ";
            this.grpKpiDaNhapKQ.ShowCaption = false;
            this.grpKpiDaNhapKQ.Size = new System.Drawing.Size(239, 72);
            this.grpKpiDaNhapKQ.TabIndex = 2;
            // 
            // lblTitleDaNhapKQ
            // 
            this.lblTitleDaNhapKQ.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleDaNhapKQ.Appearance.Options.UseFont = true;
            this.lblTitleDaNhapKQ.Appearance.Options.UseTextOptions = true;
            this.lblTitleDaNhapKQ.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleDaNhapKQ.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleDaNhapKQ.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleDaNhapKQ.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleDaNhapKQ.Location = new System.Drawing.Point(2, 2);
            this.lblTitleDaNhapKQ.Name = "lblTitleDaNhapKQ";
            this.lblTitleDaNhapKQ.Size = new System.Drawing.Size(235, 28);
            this.lblTitleDaNhapKQ.TabIndex = 0;
            this.lblTitleDaNhapKQ.Text = "Đã nhập kết quả";
            // 
            // lblKpiDaNhapKQ
            // 
            this.lblKpiDaNhapKQ.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiDaNhapKQ.Appearance.Options.UseFont = true;
            this.lblKpiDaNhapKQ.Appearance.Options.UseTextOptions = true;
            this.lblKpiDaNhapKQ.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiDaNhapKQ.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiDaNhapKQ.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiDaNhapKQ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiDaNhapKQ.Location = new System.Drawing.Point(2, 30);
            this.lblKpiDaNhapKQ.Name = "lblKpiDaNhapKQ";
            this.lblKpiDaNhapKQ.Size = new System.Drawing.Size(235, 40);
            this.lblKpiDaNhapKQ.TabIndex = 1;
            this.lblKpiDaNhapKQ.Text = "0";
            // 
            // grpKpiDaKetLuan
            // 
            this.grpKpiDaKetLuan.Controls.Add(this.lblKpiDaKetLuan);
            this.grpKpiDaKetLuan.Controls.Add(this.lblTitleDaKetLuan);
            this.grpKpiDaKetLuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiDaKetLuan.Location = new System.Drawing.Point(749, 8);
            this.grpKpiDaKetLuan.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiDaKetLuan.Name = "grpKpiDaKetLuan";
            this.grpKpiDaKetLuan.ShowCaption = false;
            this.grpKpiDaKetLuan.Size = new System.Drawing.Size(239, 72);
            this.grpKpiDaKetLuan.TabIndex = 3;
            // 
            // lblTitleDaKetLuan
            // 
            this.lblTitleDaKetLuan.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleDaKetLuan.Appearance.Options.UseFont = true;
            this.lblTitleDaKetLuan.Appearance.Options.UseTextOptions = true;
            this.lblTitleDaKetLuan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleDaKetLuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleDaKetLuan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleDaKetLuan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleDaKetLuan.Location = new System.Drawing.Point(2, 2);
            this.lblTitleDaKetLuan.Name = "lblTitleDaKetLuan";
            this.lblTitleDaKetLuan.Size = new System.Drawing.Size(235, 28);
            this.lblTitleDaKetLuan.TabIndex = 0;
            this.lblTitleDaKetLuan.Text = "Đã có kết luận";
            // 
            // lblKpiDaKetLuan
            // 
            this.lblKpiDaKetLuan.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiDaKetLuan.Appearance.Options.UseFont = true;
            this.lblKpiDaKetLuan.Appearance.Options.UseTextOptions = true;
            this.lblKpiDaKetLuan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiDaKetLuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiDaKetLuan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiDaKetLuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiDaKetLuan.Location = new System.Drawing.Point(2, 30);
            this.lblKpiDaKetLuan.Name = "lblKpiDaKetLuan";
            this.lblKpiDaKetLuan.Size = new System.Drawing.Size(235, 40);
            this.lblKpiDaKetLuan.TabIndex = 1;
            this.lblKpiDaKetLuan.Text = "0";
            // 
            // grpKpiDaPhatHanh
            // 
            this.grpKpiDaPhatHanh.Controls.Add(this.lblKpiDaPhatHanh);
            this.grpKpiDaPhatHanh.Controls.Add(this.lblTitleDaPhatHanh);
            this.grpKpiDaPhatHanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiDaPhatHanh.Location = new System.Drawing.Point(996, 8);
            this.grpKpiDaPhatHanh.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiDaPhatHanh.Name = "grpKpiDaPhatHanh";
            this.grpKpiDaPhatHanh.ShowCaption = false;
            this.grpKpiDaPhatHanh.Size = new System.Drawing.Size(239, 72);
            this.grpKpiDaPhatHanh.TabIndex = 4;
            // 
            // lblTitleDaPhatHanh
            // 
            this.lblTitleDaPhatHanh.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleDaPhatHanh.Appearance.Options.UseFont = true;
            this.lblTitleDaPhatHanh.Appearance.Options.UseTextOptions = true;
            this.lblTitleDaPhatHanh.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleDaPhatHanh.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleDaPhatHanh.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleDaPhatHanh.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleDaPhatHanh.Location = new System.Drawing.Point(2, 2);
            this.lblTitleDaPhatHanh.Name = "lblTitleDaPhatHanh";
            this.lblTitleDaPhatHanh.Size = new System.Drawing.Size(235, 28);
            this.lblTitleDaPhatHanh.TabIndex = 0;
            this.lblTitleDaPhatHanh.Text = "Đã phát hành";
            // 
            // lblKpiDaPhatHanh
            // 
            this.lblKpiDaPhatHanh.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiDaPhatHanh.Appearance.Options.UseFont = true;
            this.lblKpiDaPhatHanh.Appearance.Options.UseTextOptions = true;
            this.lblKpiDaPhatHanh.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiDaPhatHanh.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiDaPhatHanh.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiDaPhatHanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiDaPhatHanh.Location = new System.Drawing.Point(2, 30);
            this.lblKpiDaPhatHanh.Name = "lblKpiDaPhatHanh";
            this.lblKpiDaPhatHanh.Size = new System.Drawing.Size(235, 40);
            this.lblKpiDaPhatHanh.TabIndex = 1;
            this.lblKpiDaPhatHanh.Text = "0";
            // 
            // grpKpiChuaKetLuan
            // 
            this.grpKpiChuaKetLuan.Controls.Add(this.lblKpiChuaKetLuan);
            this.grpKpiChuaKetLuan.Controls.Add(this.lblTitleChuaKetLuan);
            this.grpKpiChuaKetLuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiChuaKetLuan.Location = new System.Drawing.Point(1243, 8);
            this.grpKpiChuaKetLuan.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiChuaKetLuan.Name = "grpKpiChuaKetLuan";
            this.grpKpiChuaKetLuan.ShowCaption = false;
            this.grpKpiChuaKetLuan.Size = new System.Drawing.Size(243, 72);
            this.grpKpiChuaKetLuan.TabIndex = 5;
            // 
            // lblTitleChuaKetLuan
            // 
            this.lblTitleChuaKetLuan.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleChuaKetLuan.Appearance.Options.UseFont = true;
            this.lblTitleChuaKetLuan.Appearance.Options.UseTextOptions = true;
            this.lblTitleChuaKetLuan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleChuaKetLuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleChuaKetLuan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleChuaKetLuan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleChuaKetLuan.Location = new System.Drawing.Point(2, 2);
            this.lblTitleChuaKetLuan.Name = "lblTitleChuaKetLuan";
            this.lblTitleChuaKetLuan.Size = new System.Drawing.Size(239, 28);
            this.lblTitleChuaKetLuan.TabIndex = 0;
            this.lblTitleChuaKetLuan.Text = "Chưa kết luận";
            // 
            // lblKpiChuaKetLuan
            // 
            this.lblKpiChuaKetLuan.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiChuaKetLuan.Appearance.Options.UseFont = true;
            this.lblKpiChuaKetLuan.Appearance.Options.UseTextOptions = true;
            this.lblKpiChuaKetLuan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiChuaKetLuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiChuaKetLuan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiChuaKetLuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiChuaKetLuan.Location = new System.Drawing.Point(2, 30);
            this.lblKpiChuaKetLuan.Name = "lblKpiChuaKetLuan";
            this.lblKpiChuaKetLuan.Size = new System.Drawing.Size(239, 40);
            this.lblKpiChuaKetLuan.TabIndex = 1;
            this.lblKpiChuaKetLuan.Text = "0";
            // 
            // grpKpiQuaHan
            // 
            this.grpKpiQuaHan.Controls.Add(this.lblKpiQuaHan);
            this.grpKpiQuaHan.Controls.Add(this.lblTitleQuaHan);
            this.grpKpiQuaHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiQuaHan.Location = new System.Drawing.Point(8, 88);
            this.grpKpiQuaHan.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiQuaHan.Name = "grpKpiQuaHan";
            this.grpKpiQuaHan.ShowCaption = false;
            this.grpKpiQuaHan.Size = new System.Drawing.Size(239, 73);
            this.grpKpiQuaHan.TabIndex = 6;
            // 
            // lblTitleQuaHan
            // 
            this.lblTitleQuaHan.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleQuaHan.Appearance.Options.UseFont = true;
            this.lblTitleQuaHan.Appearance.Options.UseTextOptions = true;
            this.lblTitleQuaHan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleQuaHan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleQuaHan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleQuaHan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleQuaHan.Location = new System.Drawing.Point(2, 2);
            this.lblTitleQuaHan.Name = "lblTitleQuaHan";
            this.lblTitleQuaHan.Size = new System.Drawing.Size(235, 28);
            this.lblTitleQuaHan.TabIndex = 0;
            this.lblTitleQuaHan.Text = "Quá hạn SLA";
            // 
            // lblKpiQuaHan
            // 
            this.lblKpiQuaHan.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiQuaHan.Appearance.Options.UseFont = true;
            this.lblKpiQuaHan.Appearance.Options.UseTextOptions = true;
            this.lblKpiQuaHan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiQuaHan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiQuaHan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiQuaHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiQuaHan.Location = new System.Drawing.Point(2, 30);
            this.lblKpiQuaHan.Name = "lblKpiQuaHan";
            this.lblKpiQuaHan.Size = new System.Drawing.Size(235, 41);
            this.lblKpiQuaHan.TabIndex = 1;
            this.lblKpiQuaHan.Text = "0";
            // 
            // grpKpiTyLe
            // 
            this.grpKpiTyLe.Controls.Add(this.lblKpiTyLeKetLuan);
            this.grpKpiTyLe.Controls.Add(this.lblTitleTyLe);
            this.grpKpiTyLe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiTyLe.Location = new System.Drawing.Point(255, 88);
            this.grpKpiTyLe.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiTyLe.Name = "grpKpiTyLe";
            this.grpKpiTyLe.ShowCaption = false;
            this.grpKpiTyLe.Size = new System.Drawing.Size(239, 73);
            this.grpKpiTyLe.TabIndex = 7;
            // 
            // lblTitleTyLe
            // 
            this.lblTitleTyLe.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleTyLe.Appearance.Options.UseFont = true;
            this.lblTitleTyLe.Appearance.Options.UseTextOptions = true;
            this.lblTitleTyLe.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleTyLe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleTyLe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleTyLe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleTyLe.Location = new System.Drawing.Point(2, 2);
            this.lblTitleTyLe.Name = "lblTitleTyLe";
            this.lblTitleTyLe.Size = new System.Drawing.Size(235, 28);
            this.lblTitleTyLe.TabIndex = 0;
            this.lblTitleTyLe.Text = "Tỷ lệ kết luận";
            // 
            // lblKpiTyLeKetLuan
            // 
            this.lblKpiTyLeKetLuan.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiTyLeKetLuan.Appearance.Options.UseFont = true;
            this.lblKpiTyLeKetLuan.Appearance.Options.UseTextOptions = true;
            this.lblKpiTyLeKetLuan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiTyLeKetLuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiTyLeKetLuan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiTyLeKetLuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiTyLeKetLuan.Location = new System.Drawing.Point(2, 30);
            this.lblKpiTyLeKetLuan.Name = "lblKpiTyLeKetLuan";
            this.lblKpiTyLeKetLuan.Size = new System.Drawing.Size(235, 41);
            this.lblKpiTyLeKetLuan.TabIndex = 1;
            this.lblKpiTyLeKetLuan.Text = "0";
            // 
            // grpKpiTAT
            // 
            this.grpKpiTAT.Controls.Add(this.lblKpiTAT);
            this.grpKpiTAT.Controls.Add(this.lblTitleTAT);
            this.grpKpiTAT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiTAT.Location = new System.Drawing.Point(502, 88);
            this.grpKpiTAT.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiTAT.Name = "grpKpiTAT";
            this.grpKpiTAT.ShowCaption = false;
            this.grpKpiTAT.Size = new System.Drawing.Size(239, 73);
            this.grpKpiTAT.TabIndex = 8;
            // 
            // lblTitleTAT
            // 
            this.lblTitleTAT.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleTAT.Appearance.Options.UseFont = true;
            this.lblTitleTAT.Appearance.Options.UseTextOptions = true;
            this.lblTitleTAT.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleTAT.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleTAT.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleTAT.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleTAT.Location = new System.Drawing.Point(2, 2);
            this.lblTitleTAT.Name = "lblTitleTAT";
            this.lblTitleTAT.Size = new System.Drawing.Size(235, 28);
            this.lblTitleTAT.TabIndex = 0;
            this.lblTitleTAT.Text = "TAT trung bình";
            // 
            // lblKpiTAT
            // 
            this.lblKpiTAT.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiTAT.Appearance.Options.UseFont = true;
            this.lblKpiTAT.Appearance.Options.UseTextOptions = true;
            this.lblKpiTAT.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiTAT.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiTAT.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiTAT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiTAT.Location = new System.Drawing.Point(2, 30);
            this.lblKpiTAT.Name = "lblKpiTAT";
            this.lblKpiTAT.Size = new System.Drawing.Size(235, 41);
            this.lblKpiTAT.TabIndex = 1;
            this.lblKpiTAT.Text = "0";
            // 
            // grpKpiDaiThe
            // 
            this.grpKpiDaiThe.Controls.Add(this.lblKpiDaiThe);
            this.grpKpiDaiThe.Controls.Add(this.lblTitleDaiThe);
            this.grpKpiDaiThe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiDaiThe.Location = new System.Drawing.Point(749, 88);
            this.grpKpiDaiThe.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiDaiThe.Name = "grpKpiDaiThe";
            this.grpKpiDaiThe.ShowCaption = false;
            this.grpKpiDaiThe.Size = new System.Drawing.Size(239, 73);
            this.grpKpiDaiThe.TabIndex = 9;
            // 
            // lblTitleDaiThe
            // 
            this.lblTitleDaiThe.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleDaiThe.Appearance.Options.UseFont = true;
            this.lblTitleDaiThe.Appearance.Options.UseTextOptions = true;
            this.lblTitleDaiThe.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleDaiThe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleDaiThe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleDaiThe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleDaiThe.Location = new System.Drawing.Point(2, 2);
            this.lblTitleDaiThe.Name = "lblTitleDaiThe";
            this.lblTitleDaiThe.Size = new System.Drawing.Size(235, 28);
            this.lblTitleDaiThe.TabIndex = 0;
            this.lblTitleDaiThe.Text = "Có mô tả đại thể";
            // 
            // lblKpiDaiThe
            // 
            this.lblKpiDaiThe.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiDaiThe.Appearance.Options.UseFont = true;
            this.lblKpiDaiThe.Appearance.Options.UseTextOptions = true;
            this.lblKpiDaiThe.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiDaiThe.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiDaiThe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiDaiThe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiDaiThe.Location = new System.Drawing.Point(2, 30);
            this.lblKpiDaiThe.Name = "lblKpiDaiThe";
            this.lblKpiDaiThe.Size = new System.Drawing.Size(235, 41);
            this.lblKpiDaiThe.TabIndex = 1;
            this.lblKpiDaiThe.Text = "0";
            // 
            // grpKpiBlock
            // 
            this.grpKpiBlock.Controls.Add(this.lblKpiBlock);
            this.grpKpiBlock.Controls.Add(this.lblTitleBlock);
            this.grpKpiBlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiBlock.Location = new System.Drawing.Point(996, 88);
            this.grpKpiBlock.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiBlock.Name = "grpKpiBlock";
            this.grpKpiBlock.ShowCaption = false;
            this.grpKpiBlock.Size = new System.Drawing.Size(239, 73);
            this.grpKpiBlock.TabIndex = 10;
            // 
            // lblTitleBlock
            // 
            this.lblTitleBlock.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleBlock.Appearance.Options.UseFont = true;
            this.lblTitleBlock.Appearance.Options.UseTextOptions = true;
            this.lblTitleBlock.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleBlock.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleBlock.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleBlock.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleBlock.Location = new System.Drawing.Point(2, 2);
            this.lblTitleBlock.Name = "lblTitleBlock";
            this.lblTitleBlock.Size = new System.Drawing.Size(235, 28);
            this.lblTitleBlock.TabIndex = 0;
            this.lblTitleBlock.Text = "Tổng block";
            // 
            // lblKpiBlock
            // 
            this.lblKpiBlock.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiBlock.Appearance.Options.UseFont = true;
            this.lblKpiBlock.Appearance.Options.UseTextOptions = true;
            this.lblKpiBlock.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiBlock.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiBlock.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiBlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiBlock.Location = new System.Drawing.Point(2, 30);
            this.lblKpiBlock.Name = "lblKpiBlock";
            this.lblKpiBlock.Size = new System.Drawing.Size(235, 41);
            this.lblKpiBlock.TabIndex = 1;
            this.lblKpiBlock.Text = "0";
            // 
            // grpKpiSLA
            // 
            this.grpKpiSLA.Controls.Add(this.lblKpiSLA);
            this.grpKpiSLA.Controls.Add(this.lblTitleSLA);
            this.grpKpiSLA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKpiSLA.Location = new System.Drawing.Point(1243, 88);
            this.grpKpiSLA.Margin = new System.Windows.Forms.Padding(4);
            this.grpKpiSLA.Name = "grpKpiSLA";
            this.grpKpiSLA.ShowCaption = false;
            this.grpKpiSLA.Size = new System.Drawing.Size(243, 73);
            this.grpKpiSLA.TabIndex = 11;
            // 
            // lblTitleSLA
            // 
            this.lblTitleSLA.Appearance.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleSLA.Appearance.Options.UseFont = true;
            this.lblTitleSLA.Appearance.Options.UseTextOptions = true;
            this.lblTitleSLA.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitleSLA.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitleSLA.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitleSLA.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitleSLA.Location = new System.Drawing.Point(2, 2);
            this.lblTitleSLA.Name = "lblTitleSLA";
            this.lblTitleSLA.Size = new System.Drawing.Size(239, 28);
            this.lblTitleSLA.TabIndex = 0;
            this.lblTitleSLA.Text = "Chưa cấu hình SLA";
            // 
            // lblKpiSLA
            // 
            this.lblKpiSLA.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiSLA.Appearance.Options.UseFont = true;
            this.lblKpiSLA.Appearance.Options.UseTextOptions = true;
            this.lblKpiSLA.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblKpiSLA.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblKpiSLA.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKpiSLA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKpiSLA.Location = new System.Drawing.Point(2, 30);
            this.lblKpiSLA.Name = "lblKpiSLA";
            this.lblKpiSLA.Size = new System.Drawing.Size(239, 41);
            this.lblKpiSLA.TabIndex = 1;
            this.lblKpiSLA.Text = "0";
            // 
            // tblChart
            // 
            this.tblChart.ColumnCount = 2;
            this.tblChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tblChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblChart.Controls.Add(this.chartXuHuong, 0, 0);
            this.tblChart.Controls.Add(this.chartTrangThai, 1, 0);
            this.tblChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblChart.Location = new System.Drawing.Point(3, 240);
            this.tblChart.Name = "tblChart";
            this.tblChart.Padding = new System.Windows.Forms.Padding(4);
            this.tblChart.RowCount = 1;
            this.tblChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblChart.Size = new System.Drawing.Size(1494, 314);
            this.tblChart.TabIndex = 2;
            // 
            // chartXuHuong
            // 
            this.chartXuHuong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartXuHuong.Legend.LegendID = -1;
            this.chartXuHuong.Location = new System.Drawing.Point(7, 7);
            this.chartXuHuong.Name = "chartXuHuong";
            this.chartXuHuong.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartXuHuong.Size = new System.Drawing.Size(959, 300);
            this.chartXuHuong.TabIndex = 0;
            // 
            // chartTrangThai
            // 
            this.chartTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTrangThai.Legend.LegendID = -1;
            this.chartTrangThai.Location = new System.Drawing.Point(972, 7);
            this.chartTrangThai.Name = "chartTrangThai";
            this.chartTrangThai.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.chartTrangThai.Size = new System.Drawing.Size(515, 300);
            this.chartTrangThai.TabIndex = 1;
            // 
            // tabChiTiet
            // 
            this.tabChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabChiTiet.Location = new System.Drawing.Point(3, 560);
            this.tabChiTiet.Name = "tabChiTiet";
            this.tabChiTiet.Size = new System.Drawing.Size(1494, 397);
            this.tabChiTiet.TabIndex = 3;
            this.tabChiTiet.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabTonDong,
            this.tabDichVu,
            this.tabDoiTac,
            this.tabCanhBao});
            // 
            // tabTonDong
            // 
            this.tabTonDong.Controls.Add(this.gridBacklog);
            this.tabTonDong.Name = "tabTonDong";
            this.tabTonDong.Size = new System.Drawing.Size(1492, 367);
            this.tabTonDong.Text = "Tồn đọng cần xử lý";
            // 
            // gridBacklog
            // 
            this.gridBacklog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBacklog.Location = new System.Drawing.Point(0, 0);
            this.gridBacklog.MainView = this.gvBacklog;
            this.gridBacklog.Name = "gridBacklog";
            this.gridBacklog.Size = new System.Drawing.Size(1492, 367);
            this.gridBacklog.TabIndex = 0;
            this.gridBacklog.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvBacklog});
            // 
            // gvBacklog
            // 
            this.gvBacklog.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gvBacklog.Appearance.HeaderPanel.Options.UseFont = true;
            this.gvBacklog.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gvBacklog.Appearance.Row.Options.UseFont = true;
            this.gvBacklog.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colBacklogSoTieuBan,
            this.colBacklogHoTen,
            this.colBacklogDichVu,
            this.colBacklogDoiTac,
            this.colBacklogNgayNhan,
            this.colBacklogSoNgayCho,
            this.colBacklogSLA,
            this.colBacklogSoNgayTre,
            this.colBacklogTrangThai,
            this.colBacklogDaiThe,
            this.colBacklogBlock});
            this.gvBacklog.DetailHeight = 373;
            this.gvBacklog.GridControl = this.gridBacklog;
            this.gvBacklog.Name = "gvBacklog";
            this.gvBacklog.OptionsBehavior.Editable = false;
            this.gvBacklog.OptionsBehavior.ReadOnly = true;
            this.gvBacklog.OptionsView.ColumnAutoWidth = false;
            this.gvBacklog.OptionsView.ShowAutoFilterRow = true;
            this.gvBacklog.OptionsView.ShowGroupPanel = false;
            this.gvBacklog.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gvBacklog_RowStyle);
            // 
            // colBacklogSoTieuBan
            // 
            this.colBacklogSoTieuBan.Caption = "Số tiêu bản";
            this.colBacklogSoTieuBan.FieldName = "SoTieuBan";
            this.colBacklogSoTieuBan.Name = "colBacklogSoTieuBan";
            this.colBacklogSoTieuBan.Visible = true;
            this.colBacklogSoTieuBan.VisibleIndex = 0;
            this.colBacklogSoTieuBan.Width = 100;
            // 
            // colBacklogHoTen
            // 
            this.colBacklogHoTen.Caption = "Họ tên";
            this.colBacklogHoTen.FieldName = "HoTen";
            this.colBacklogHoTen.Name = "colBacklogHoTen";
            this.colBacklogHoTen.Visible = true;
            this.colBacklogHoTen.VisibleIndex = 1;
            this.colBacklogHoTen.Width = 150;
            // 
            // colBacklogDichVu
            // 
            this.colBacklogDichVu.Caption = "Dịch vụ";
            this.colBacklogDichVu.FieldName = "TenDVu";
            this.colBacklogDichVu.Name = "colBacklogDichVu";
            this.colBacklogDichVu.Visible = true;
            this.colBacklogDichVu.VisibleIndex = 2;
            this.colBacklogDichVu.Width = 180;
            // 
            // colBacklogDoiTac
            // 
            this.colBacklogDoiTac.Caption = "Đối tác";
            this.colBacklogDoiTac.FieldName = "TenDoiTac";
            this.colBacklogDoiTac.Name = "colBacklogDoiTac";
            this.colBacklogDoiTac.Visible = true;
            this.colBacklogDoiTac.VisibleIndex = 3;
            this.colBacklogDoiTac.Width = 170;
            // 
            // colBacklogNgayNhan
            // 
            this.colBacklogNgayNhan.Caption = "Ngày nhận";
            this.colBacklogNgayNhan.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.colBacklogNgayNhan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colBacklogNgayNhan.FieldName = "NgayNhan";
            this.colBacklogNgayNhan.Name = "colBacklogNgayNhan";
            this.colBacklogNgayNhan.Visible = true;
            this.colBacklogNgayNhan.VisibleIndex = 4;
            this.colBacklogNgayNhan.Width = 120;
            // 
            // colBacklogSoNgayCho
            // 
            this.colBacklogSoNgayCho.Caption = "Ngày chờ";
            this.colBacklogSoNgayCho.FieldName = "SoNgayDangCho";
            this.colBacklogSoNgayCho.Name = "colBacklogSoNgayCho";
            this.colBacklogSoNgayCho.Visible = true;
            this.colBacklogSoNgayCho.VisibleIndex = 5;
            // 
            // colBacklogSLA
            // 
            this.colBacklogSLA.Caption = "SLA";
            this.colBacklogSLA.FieldName = "SoNgayTraKQ";
            this.colBacklogSLA.Name = "colBacklogSLA";
            this.colBacklogSLA.Visible = true;
            this.colBacklogSLA.VisibleIndex = 6;
            this.colBacklogSLA.Width = 60;
            // 
            // colBacklogSoNgayTre
            // 
            this.colBacklogSoNgayTre.Caption = "Trễ";
            this.colBacklogSoNgayTre.FieldName = "SoNgayTre";
            this.colBacklogSoNgayTre.Name = "colBacklogSoNgayTre";
            this.colBacklogSoNgayTre.Visible = true;
            this.colBacklogSoNgayTre.VisibleIndex = 7;
            this.colBacklogSoNgayTre.Width = 60;
            // 
            // colBacklogTrangThai
            // 
            this.colBacklogTrangThai.Caption = "Trạng thái";
            this.colBacklogTrangThai.FieldName = "TrangThaiXuLy";
            this.colBacklogTrangThai.Name = "colBacklogTrangThai";
            this.colBacklogTrangThai.Visible = true;
            this.colBacklogTrangThai.VisibleIndex = 8;
            this.colBacklogTrangThai.Width = 165;
            // 
            // colBacklogDaiThe
            // 
            this.colBacklogDaiThe.Caption = "Đại thể";
            this.colBacklogDaiThe.FieldName = "HasGrossDescription";
            this.colBacklogDaiThe.Name = "colBacklogDaiThe";
            this.colBacklogDaiThe.Visible = true;
            this.colBacklogDaiThe.VisibleIndex = 9;
            this.colBacklogDaiThe.Width = 65;
            // 
            // colBacklogBlock
            // 
            this.colBacklogBlock.Caption = "Block";
            this.colBacklogBlock.FieldName = "BlockCount";
            this.colBacklogBlock.Name = "colBacklogBlock";
            this.colBacklogBlock.Visible = true;
            this.colBacklogBlock.VisibleIndex = 10;
            this.colBacklogBlock.Width = 60;
            // 
            // tabDichVu
            // 
            this.tabDichVu.Controls.Add(this.gridDichVu);
            this.tabDichVu.Name = "tabDichVu";
            this.tabDichVu.Size = new System.Drawing.Size(1492, 367);
            this.tabDichVu.Text = "Theo dịch vụ";
            // 
            // gridDichVu
            // 
            this.gridDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDichVu.Location = new System.Drawing.Point(0, 0);
            this.gridDichVu.MainView = this.gvDichVu;
            this.gridDichVu.Name = "gridDichVu";
            this.gridDichVu.Size = new System.Drawing.Size(1492, 367);
            this.gridDichVu.TabIndex = 0;
            this.gridDichVu.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDichVu});
            // 
            // gvDichVu
            // 
            this.gvDichVu.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gvDichVu.Appearance.HeaderPanel.Options.UseFont = true;
            this.gvDichVu.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gvDichVu.Appearance.Row.Options.UseFont = true;
            this.gvDichVu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDvCode,
            this.colDvTen,
            this.colDvNhan,
            this.colDvKQ,
            this.colDvKL,
            this.colDvTon,
            this.colDvQuaHan,
            this.colDvTyLe});
            this.gvDichVu.DetailHeight = 373;
            this.gvDichVu.GridControl = this.gridDichVu;
            this.gvDichVu.Name = "gvDichVu";
            this.gvDichVu.OptionsBehavior.Editable = false;
            this.gvDichVu.OptionsBehavior.ReadOnly = true;
            this.gvDichVu.OptionsView.ColumnAutoWidth = false;
            this.gvDichVu.OptionsView.ShowAutoFilterRow = true;
            this.gvDichVu.OptionsView.ShowGroupPanel = false;
            // 
            // colDvCode
            // 
            this.colDvCode.Caption = "Mã DV";
            this.colDvCode.FieldName = "DVuCode";
            this.colDvCode.Name = "colDvCode";
            this.colDvCode.Visible = true;
            this.colDvCode.VisibleIndex = 0;
            this.colDvCode.Width = 90;
            // 
            // colDvTen
            // 
            this.colDvTen.Caption = "Tên dịch vụ";
            this.colDvTen.FieldName = "TenDVu";
            this.colDvTen.Name = "colDvTen";
            this.colDvTen.Visible = true;
            this.colDvTen.VisibleIndex = 1;
            this.colDvTen.Width = 240;
            // 
            // colDvNhan
            // 
            this.colDvNhan.Caption = "Nhận mẫu";
            this.colDvNhan.FieldName = "NhanMau";
            this.colDvNhan.Name = "colDvNhan";
            this.colDvNhan.Visible = true;
            this.colDvNhan.VisibleIndex = 2;
            this.colDvNhan.Width = 80;
            // 
            // colDvKQ
            // 
            this.colDvKQ.Caption = "Đã nhập KQ";
            this.colDvKQ.FieldName = "DaNhapKetQua";
            this.colDvKQ.Name = "colDvKQ";
            this.colDvKQ.Visible = true;
            this.colDvKQ.VisibleIndex = 3;
            this.colDvKQ.Width = 90;
            // 
            // colDvKL
            // 
            this.colDvKL.Caption = "Đã kết luận";
            this.colDvKL.FieldName = "DaKetLuan";
            this.colDvKL.Name = "colDvKL";
            this.colDvKL.Visible = true;
            this.colDvKL.VisibleIndex = 4;
            this.colDvKL.Width = 90;
            // 
            // colDvTon
            // 
            this.colDvTon.Caption = "Tồn";
            this.colDvTon.FieldName = "TonChuaKetLuan";
            this.colDvTon.Name = "colDvTon";
            this.colDvTon.Visible = true;
            this.colDvTon.VisibleIndex = 5;
            this.colDvTon.Width = 70;
            // 
            // colDvQuaHan
            // 
            this.colDvQuaHan.Caption = "Quá hạn";
            this.colDvQuaHan.FieldName = "QuaHan";
            this.colDvQuaHan.Name = "colDvQuaHan";
            this.colDvQuaHan.Visible = true;
            this.colDvQuaHan.VisibleIndex = 6;
            // 
            // colDvTyLe
            // 
            this.colDvTyLe.Caption = "Tỷ lệ KL %";
            this.colDvTyLe.FieldName = "TyLeKetLuan";
            this.colDvTyLe.Name = "colDvTyLe";
            this.colDvTyLe.Visible = true;
            this.colDvTyLe.VisibleIndex = 7;
            this.colDvTyLe.Width = 90;
            // 
            // tabDoiTac
            // 
            this.tabDoiTac.Controls.Add(this.gridDoiTac);
            this.tabDoiTac.Name = "tabDoiTac";
            this.tabDoiTac.Size = new System.Drawing.Size(1492, 367);
            this.tabDoiTac.Text = "Theo đối tác";
            // 
            // gridDoiTac
            // 
            this.gridDoiTac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDoiTac.Location = new System.Drawing.Point(0, 0);
            this.gridDoiTac.MainView = this.gvDoiTac;
            this.gridDoiTac.Name = "gridDoiTac";
            this.gridDoiTac.Size = new System.Drawing.Size(1492, 367);
            this.gridDoiTac.TabIndex = 0;
            this.gridDoiTac.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDoiTac});
            // 
            // gvDoiTac
            // 
            this.gvDoiTac.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gvDoiTac.Appearance.HeaderPanel.Options.UseFont = true;
            this.gvDoiTac.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gvDoiTac.Appearance.Row.Options.UseFont = true;
            this.gvDoiTac.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDtTen,
            this.colDtNhan,
            this.colDtKQ,
            this.colDtKL,
            this.colDtTon,
            this.colDtQuaHan,
            this.colDtTAT});
            this.gvDoiTac.DetailHeight = 373;
            this.gvDoiTac.GridControl = this.gridDoiTac;
            this.gvDoiTac.Name = "gvDoiTac";
            this.gvDoiTac.OptionsBehavior.Editable = false;
            this.gvDoiTac.OptionsBehavior.ReadOnly = true;
            this.gvDoiTac.OptionsView.ColumnAutoWidth = false;
            this.gvDoiTac.OptionsView.ShowAutoFilterRow = true;
            this.gvDoiTac.OptionsView.ShowGroupPanel = false;
            // 
            // colDtTen
            // 
            this.colDtTen.Caption = "Đối tác";
            this.colDtTen.FieldName = "TenDoiTac";
            this.colDtTen.Name = "colDtTen";
            this.colDtTen.Visible = true;
            this.colDtTen.VisibleIndex = 0;
            this.colDtTen.Width = 260;
            // 
            // colDtNhan
            // 
            this.colDtNhan.Caption = "Nhận mẫu";
            this.colDtNhan.FieldName = "NhanMau";
            this.colDtNhan.Name = "colDtNhan";
            this.colDtNhan.Visible = true;
            this.colDtNhan.VisibleIndex = 1;
            this.colDtNhan.Width = 80;
            // 
            // colDtKQ
            // 
            this.colDtKQ.Caption = "Đã nhập KQ";
            this.colDtKQ.FieldName = "DaNhapKetQua";
            this.colDtKQ.Name = "colDtKQ";
            this.colDtKQ.Visible = true;
            this.colDtKQ.VisibleIndex = 2;
            this.colDtKQ.Width = 90;
            // 
            // colDtKL
            // 
            this.colDtKL.Caption = "Đã kết luận";
            this.colDtKL.FieldName = "DaKetLuan";
            this.colDtKL.Name = "colDtKL";
            this.colDtKL.Visible = true;
            this.colDtKL.VisibleIndex = 3;
            this.colDtKL.Width = 90;
            // 
            // colDtTon
            // 
            this.colDtTon.Caption = "Tồn";
            this.colDtTon.FieldName = "TonChuaKetLuan";
            this.colDtTon.Name = "colDtTon";
            this.colDtTon.Visible = true;
            this.colDtTon.VisibleIndex = 4;
            this.colDtTon.Width = 70;
            // 
            // colDtQuaHan
            // 
            this.colDtQuaHan.Caption = "Quá hạn";
            this.colDtQuaHan.FieldName = "QuaHan";
            this.colDtQuaHan.Name = "colDtQuaHan";
            this.colDtQuaHan.Visible = true;
            this.colDtQuaHan.VisibleIndex = 5;
            // 
            // colDtTAT
            // 
            this.colDtTAT.Caption = "TAT TB (ngày)";
            this.colDtTAT.FieldName = "TATTrungBinhNgay";
            this.colDtTAT.Name = "colDtTAT";
            this.colDtTAT.Visible = true;
            this.colDtTAT.VisibleIndex = 6;
            this.colDtTAT.Width = 110;
            // 
            // tabCanhBao
            // 
            this.tabCanhBao.Controls.Add(this.gridCanhBao);
            this.tabCanhBao.Name = "tabCanhBao";
            this.tabCanhBao.Size = new System.Drawing.Size(1492, 367);
            this.tabCanhBao.Text = "Cảnh báo dữ liệu";
            // 
            // gridCanhBao
            // 
            this.gridCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCanhBao.Location = new System.Drawing.Point(0, 0);
            this.gridCanhBao.MainView = this.gvCanhBao;
            this.gridCanhBao.Name = "gridCanhBao";
            this.gridCanhBao.Size = new System.Drawing.Size(1492, 367);
            this.gridCanhBao.TabIndex = 0;
            this.gridCanhBao.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvCanhBao});
            // 
            // gvCanhBao
            // 
            this.gvCanhBao.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gvCanhBao.Appearance.HeaderPanel.Options.UseFont = true;
            this.gvCanhBao.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 9F);
            this.gvCanhBao.Appearance.Row.Options.UseFont = true;
            this.gvCanhBao.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCbSoTieuBan,
            this.colCbHoTen,
            this.colCbDichVu,
            this.colCbDoiTac,
            this.colCbNgayNhan,
            this.colCbCanhBao});
            this.gvCanhBao.DetailHeight = 373;
            this.gvCanhBao.GridControl = this.gridCanhBao;
            this.gvCanhBao.Name = "gvCanhBao";
            this.gvCanhBao.OptionsBehavior.Editable = false;
            this.gvCanhBao.OptionsBehavior.ReadOnly = true;
            this.gvCanhBao.OptionsView.ColumnAutoWidth = false;
            this.gvCanhBao.OptionsView.ShowAutoFilterRow = true;
            this.gvCanhBao.OptionsView.ShowGroupPanel = false;
            // 
            // colCbSoTieuBan
            // 
            this.colCbSoTieuBan.Caption = "Số tiêu bản";
            this.colCbSoTieuBan.FieldName = "SoTieuBan";
            this.colCbSoTieuBan.Name = "colCbSoTieuBan";
            this.colCbSoTieuBan.Visible = true;
            this.colCbSoTieuBan.VisibleIndex = 0;
            this.colCbSoTieuBan.Width = 100;
            // 
            // colCbHoTen
            // 
            this.colCbHoTen.Caption = "Họ tên";
            this.colCbHoTen.FieldName = "HoTen";
            this.colCbHoTen.Name = "colCbHoTen";
            this.colCbHoTen.Visible = true;
            this.colCbHoTen.VisibleIndex = 1;
            this.colCbHoTen.Width = 150;
            // 
            // colCbDichVu
            // 
            this.colCbDichVu.Caption = "Dịch vụ";
            this.colCbDichVu.FieldName = "TenDVu";
            this.colCbDichVu.Name = "colCbDichVu";
            this.colCbDichVu.Visible = true;
            this.colCbDichVu.VisibleIndex = 2;
            this.colCbDichVu.Width = 180;
            // 
            // colCbDoiTac
            // 
            this.colCbDoiTac.Caption = "Đối tác";
            this.colCbDoiTac.FieldName = "TenDoiTac";
            this.colCbDoiTac.Name = "colCbDoiTac";
            this.colCbDoiTac.Visible = true;
            this.colCbDoiTac.VisibleIndex = 3;
            this.colCbDoiTac.Width = 180;
            // 
            // colCbNgayNhan
            // 
            this.colCbNgayNhan.Caption = "Ngày nhận";
            this.colCbNgayNhan.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.colCbNgayNhan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colCbNgayNhan.FieldName = "NgayNhan";
            this.colCbNgayNhan.Name = "colCbNgayNhan";
            this.colCbNgayNhan.Visible = true;
            this.colCbNgayNhan.VisibleIndex = 4;
            this.colCbNgayNhan.Width = 120;
            // 
            // colCbCanhBao
            // 
            this.colCbCanhBao.Caption = "Cảnh báo";
            this.colCbCanhBao.FieldName = "CanhBao";
            this.colCbCanhBao.Name = "colCbCanhBao";
            this.colCbCanhBao.Visible = true;
            this.colCbCanhBao.VisibleIndex = 5;
            this.colCbCanhBao.Width = 360;
            // 
            // frmDashboardLab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 960);
            this.Controls.Add(this.layoutMain);
            this.MinimumSize = new System.Drawing.Size(1200, 750);
            this.Name = "frmDashboardLab";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard vận hành LAB - Giải phẫu bệnh";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmDashboardLab_FormClosed);
            this.Load += new System.EventHandler(this.frmDashboardLab_Load);
            this.layoutMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlFilter)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datTuNgay.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datTuNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDenNgay.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDenNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboDoiTac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoRefresh.Properties)).EndInit();
            this.tblKpi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiChuaXacNhan)).EndInit();
            this.grpKpiChuaXacNhan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiNhanMau)).EndInit();
            this.grpKpiNhanMau.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaNhapKQ)).EndInit();
            this.grpKpiDaNhapKQ.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaKetLuan)).EndInit();
            this.grpKpiDaKetLuan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaPhatHanh)).EndInit();
            this.grpKpiDaPhatHanh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiChuaKetLuan)).EndInit();
            this.grpKpiChuaKetLuan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiQuaHan)).EndInit();
            this.grpKpiQuaHan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiTyLe)).EndInit();
            this.grpKpiTyLe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiTAT)).EndInit();
            this.grpKpiTAT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiDaiThe)).EndInit();
            this.grpKpiDaiThe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiBlock)).EndInit();
            this.grpKpiBlock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpKpiSLA)).EndInit();
            this.grpKpiSLA.ResumeLayout(false);
            this.tblChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartXuHuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTrangThai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabChiTiet)).EndInit();
            this.tabChiTiet.ResumeLayout(false);
            this.tabTonDong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridBacklog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvBacklog)).EndInit();
            this.tabDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDichVu)).EndInit();
            this.tabDoiTac.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDoiTac)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDoiTac)).EndInit();
            this.tabCanhBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCanhBao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvCanhBao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private DevExpress.XtraEditors.PanelControl pnlFilter;
        private DevExpress.XtraEditors.LabelControl lblTuNgay;
        private DevExpress.XtraEditors.DateEdit datTuNgay;
        private DevExpress.XtraEditors.LabelControl lblDenNgay;
        private DevExpress.XtraEditors.DateEdit datDenNgay;
        private DevExpress.XtraEditors.LabelControl lblDoiTac;
        private DevExpress.XtraEditors.LookUpEdit cboDoiTac;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private DevExpress.XtraEditors.SimpleButton btnHomNay;
        private DevExpress.XtraEditors.SimpleButton btn7Ngay;
        private DevExpress.XtraEditors.CheckEdit chkAutoRefresh;
        private DevExpress.XtraEditors.SimpleButton btnXuatExcel;
        private DevExpress.XtraEditors.LabelControl lblCapNhat;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Timer _refreshTimer;
        private DevExpress.XtraEditors.GroupControl grpKpiChuaXacNhan; private DevExpress.XtraEditors.LabelControl lblTitleChuaXacNhan; private DevExpress.XtraEditors.LabelControl lblKpiChuaXacNhan;
        private DevExpress.XtraEditors.GroupControl grpKpiNhanMau; private DevExpress.XtraEditors.LabelControl lblTitleNhanMau; private DevExpress.XtraEditors.LabelControl lblKpiNhanMau;
        private DevExpress.XtraEditors.GroupControl grpKpiDaNhapKQ; private DevExpress.XtraEditors.LabelControl lblTitleDaNhapKQ; private DevExpress.XtraEditors.LabelControl lblKpiDaNhapKQ;
        private DevExpress.XtraEditors.GroupControl grpKpiDaKetLuan; private DevExpress.XtraEditors.LabelControl lblTitleDaKetLuan; private DevExpress.XtraEditors.LabelControl lblKpiDaKetLuan;
        private DevExpress.XtraEditors.GroupControl grpKpiDaPhatHanh; private DevExpress.XtraEditors.LabelControl lblTitleDaPhatHanh; private DevExpress.XtraEditors.LabelControl lblKpiDaPhatHanh;
        private DevExpress.XtraEditors.GroupControl grpKpiChuaKetLuan; private DevExpress.XtraEditors.LabelControl lblTitleChuaKetLuan; private DevExpress.XtraEditors.LabelControl lblKpiChuaKetLuan;
        private DevExpress.XtraEditors.GroupControl grpKpiQuaHan; private DevExpress.XtraEditors.LabelControl lblTitleQuaHan; private DevExpress.XtraEditors.LabelControl lblKpiQuaHan;
        private DevExpress.XtraEditors.GroupControl grpKpiTyLe; private DevExpress.XtraEditors.LabelControl lblTitleTyLe; private DevExpress.XtraEditors.LabelControl lblKpiTyLeKetLuan;
        private DevExpress.XtraEditors.GroupControl grpKpiTAT; private DevExpress.XtraEditors.LabelControl lblTitleTAT; private DevExpress.XtraEditors.LabelControl lblKpiTAT;
        private DevExpress.XtraEditors.GroupControl grpKpiDaiThe; private DevExpress.XtraEditors.LabelControl lblTitleDaiThe; private DevExpress.XtraEditors.LabelControl lblKpiDaiThe;
        private DevExpress.XtraEditors.GroupControl grpKpiBlock; private DevExpress.XtraEditors.LabelControl lblTitleBlock; private DevExpress.XtraEditors.LabelControl lblKpiBlock;
        private DevExpress.XtraEditors.GroupControl grpKpiSLA; private DevExpress.XtraEditors.LabelControl lblTitleSLA; private DevExpress.XtraEditors.LabelControl lblKpiSLA;
        private System.Windows.Forms.TableLayoutPanel tblChart;
        private DevExpress.XtraCharts.ChartControl chartXuHuong;
        private DevExpress.XtraCharts.ChartControl chartTrangThai;
        private DevExpress.XtraTab.XtraTabControl tabChiTiet;
        private DevExpress.XtraTab.XtraTabPage tabTonDong;
        private DevExpress.XtraGrid.GridControl gridBacklog;
        private DevExpress.XtraGrid.Views.Grid.GridView gvBacklog;
        private DevExpress.XtraGrid.Columns.GridColumn colBacklogSoTieuBan, colBacklogHoTen, colBacklogDichVu, colBacklogDoiTac, colBacklogNgayNhan, colBacklogSoNgayCho, colBacklogSLA, colBacklogSoNgayTre, colBacklogTrangThai, colBacklogDaiThe, colBacklogBlock;
        private DevExpress.XtraTab.XtraTabPage tabDichVu;
        private DevExpress.XtraGrid.GridControl gridDichVu;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDichVu;
        private DevExpress.XtraGrid.Columns.GridColumn colDvCode, colDvTen, colDvNhan, colDvKQ, colDvKL, colDvTon, colDvQuaHan, colDvTyLe;
        private DevExpress.XtraTab.XtraTabPage tabDoiTac;
        private DevExpress.XtraGrid.GridControl gridDoiTac;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDoiTac;
        private DevExpress.XtraGrid.Columns.GridColumn colDtTen, colDtNhan, colDtKQ, colDtKL, colDtTon, colDtQuaHan, colDtTAT;
        private DevExpress.XtraTab.XtraTabPage tabCanhBao;
        private DevExpress.XtraGrid.GridControl gridCanhBao;
        private DevExpress.XtraGrid.Views.Grid.GridView gvCanhBao;
        private DevExpress.XtraGrid.Columns.GridColumn colCbSoTieuBan, colCbHoTen, colCbDichVu, colCbDoiTac, colCbNgayNhan, colCbCanhBao;
    }
}
