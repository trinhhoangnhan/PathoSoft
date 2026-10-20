namespace PathoSoft
{
    partial class frmDeviceWhitelist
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnSearch = new DevExpress.XtraEditors.SimpleButton();
            this.txtKeyword = new DevExpress.XtraEditors.TextEdit();
            this.lblKeyword = new DevExpress.XtraEditors.LabelControl();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.tabList = new DevExpress.XtraTab.XtraTabPage();
            this.gcDevice = new DevExpress.XtraGrid.GridControl();
            this.gvDevice = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDeviceWhiteId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDeviceKey = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMachineName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDomainName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colWindowsUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLastCheckDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDeviceNote = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabDetail = new DevExpress.XtraTab.XtraTabPage();
            this.groupDetail = new DevExpress.XtraEditors.GroupControl();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.memoDeviceNote = new DevExpress.XtraEditors.MemoEdit();
            this.memoMacAddresses = new DevExpress.XtraEditors.MemoEdit();
            this.txtSystemUuid = new DevExpress.XtraEditors.TextEdit();
            this.txtCpuId = new DevExpress.XtraEditors.TextEdit();
            this.txtBaseBoardSerial = new DevExpress.XtraEditors.TextEdit();
            this.txtBiosSerial = new DevExpress.XtraEditors.TextEdit();
            this.txtOSVersion = new DevExpress.XtraEditors.TextEdit();
            this.txtWindowsUser = new DevExpress.XtraEditors.TextEdit();
            this.txtDomainName = new DevExpress.XtraEditors.TextEdit();
            this.txtMachineName = new DevExpress.XtraEditors.TextEdit();
            this.txtDeviceKey = new DevExpress.XtraEditors.TextEdit();
            this.txtDeviceWhiteId = new DevExpress.XtraEditors.TextEdit();
            this.lblDeviceNote = new DevExpress.XtraEditors.LabelControl();
            this.lblSystemUuid = new DevExpress.XtraEditors.LabelControl();
            this.lblCpuId = new DevExpress.XtraEditors.LabelControl();
            this.lblBaseBoardSerial = new DevExpress.XtraEditors.LabelControl();
            this.lblBiosSerial = new DevExpress.XtraEditors.LabelControl();
            this.lblOSVersion = new DevExpress.XtraEditors.LabelControl();
            this.lblMacAddresses = new DevExpress.XtraEditors.LabelControl();
            this.lblWindowsUser = new DevExpress.XtraEditors.LabelControl();
            this.lblDomainName = new DevExpress.XtraEditors.LabelControl();
            this.lblMachineName = new DevExpress.XtraEditors.LabelControl();
            this.lblDeviceKey = new DevExpress.XtraEditors.LabelControl();
            this.panelBottom = new DevExpress.XtraEditors.PanelControl();
            this.btnUnlock = new DevExpress.XtraEditors.SimpleButton();
            this.btnLock = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKeyword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.tabList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcDevice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDevice)).BeginInit();
            this.tabDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupDetail)).BeginInit();
            this.groupDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoDeviceNote.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoMacAddresses.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSystemUuid.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCpuId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaseBoardSerial.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBiosSerial.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOSVersion.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDomainName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMachineName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeviceKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeviceWhiteId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.txtKeyword);
            this.panelTop.Controls.Add(this.lblKeyword);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1184, 54);
            this.panelTop.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(586, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 28);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Tải lại";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(480, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(124, 15);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(350, 22);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);
            // 
            // lblKeyword
            // 
            this.lblKeyword.Location = new System.Drawing.Point(18, 18);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(92, 16);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "Từ khóa tìm kiếm";
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 54);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.tabList;
            this.xtraTabControl1.Size = new System.Drawing.Size(1184, 607);
            this.xtraTabControl1.TabIndex = 1;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabList,
            this.tabDetail});
            // 
            // tabList
            // 
            this.tabList.Controls.Add(this.gcDevice);
            this.tabList.Name = "tabList";
            this.tabList.Size = new System.Drawing.Size(1182, 574);
            this.tabList.Text = "Danh sách whitelist";
            // 
            // gcDevice
            // 
            this.gcDevice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDevice.Location = new System.Drawing.Point(0, 0);
            this.gcDevice.MainView = this.gvDevice;
            this.gcDevice.Name = "gcDevice";
            this.gcDevice.Size = new System.Drawing.Size(1182, 574);
            this.gcDevice.TabIndex = 0;
            this.gcDevice.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDevice});
            // 
            // gvDevice
            // 
            this.gvDevice.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDeviceWhiteId,
            this.colDeviceKey,
            this.colMachineName,
            this.colDomainName,
            this.colWindowsUser,
            this.colIsActive,
            this.colLastCheckDate,
            this.colDeviceNote});
            this.gvDevice.GridControl = this.gcDevice;
            this.gvDevice.Name = "gvDevice";
            this.gvDevice.OptionsBehavior.Editable = false;
            this.gvDevice.OptionsView.ShowAutoFilterRow = true;
            this.gvDevice.OptionsView.ShowGroupPanel = false;
            this.gvDevice.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvDevice_FocusedRowChanged);
            this.gvDevice.DoubleClick += new System.EventHandler(this.gvDevice_DoubleClick);
            // 
            // colDeviceWhiteId
            // 
            this.colDeviceWhiteId.Caption = "ID";
            this.colDeviceWhiteId.FieldName = "DeviceWhiteId";
            this.colDeviceWhiteId.Name = "colDeviceWhiteId";
            this.colDeviceWhiteId.Visible = true;
            this.colDeviceWhiteId.VisibleIndex = 0;
            this.colDeviceWhiteId.Width = 55;
            // 
            // colDeviceKey
            // 
            this.colDeviceKey.Caption = "DeviceKey";
            this.colDeviceKey.FieldName = "DeviceKey";
            this.colDeviceKey.Name = "colDeviceKey";
            this.colDeviceKey.Visible = true;
            this.colDeviceKey.VisibleIndex = 1;
            this.colDeviceKey.Width = 230;
            // 
            // colMachineName
            // 
            this.colMachineName.Caption = "Tên máy";
            this.colMachineName.FieldName = "MachineName";
            this.colMachineName.Name = "colMachineName";
            this.colMachineName.Visible = true;
            this.colMachineName.VisibleIndex = 2;
            this.colMachineName.Width = 120;
            // 
            // colDomainName
            // 
            this.colDomainName.Caption = "Domain";
            this.colDomainName.FieldName = "DomainName";
            this.colDomainName.Name = "colDomainName";
            this.colDomainName.Visible = true;
            this.colDomainName.VisibleIndex = 3;
            this.colDomainName.Width = 100;
            // 
            // colWindowsUser
            // 
            this.colWindowsUser.Caption = "Windows User";
            this.colWindowsUser.FieldName = "WindowsUser";
            this.colWindowsUser.Name = "colWindowsUser";
            this.colWindowsUser.Visible = true;
            this.colWindowsUser.VisibleIndex = 4;
            this.colWindowsUser.Width = 130;
            // 
            // colIsActive
            // 
            this.colIsActive.Caption = "Đang cho phép";
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Visible = true;
            this.colIsActive.VisibleIndex = 5;
            this.colIsActive.Width = 95;
            // 
            // colLastCheckDate
            // 
            this.colLastCheckDate.Caption = "Lần check cuối";
            this.colLastCheckDate.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            this.colLastCheckDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colLastCheckDate.FieldName = "LastCheckDate";
            this.colLastCheckDate.Name = "colLastCheckDate";
            this.colLastCheckDate.Visible = true;
            this.colLastCheckDate.VisibleIndex = 6;
            this.colLastCheckDate.Width = 130;
            // 
            // colDeviceNote
            // 
            this.colDeviceNote.Caption = "Ghi chú";
            this.colDeviceNote.FieldName = "DeviceNote";
            this.colDeviceNote.Name = "colDeviceNote";
            this.colDeviceNote.Visible = true;
            this.colDeviceNote.VisibleIndex = 7;
            this.colDeviceNote.Width = 190;
            // 
            // tabDetail
            // 
            this.tabDetail.Controls.Add(this.groupDetail);
            this.tabDetail.Name = "tabDetail";
            this.tabDetail.Size = new System.Drawing.Size(1182, 574);
            this.tabDetail.Text = "Thông tin thiết bị";
            // 
            // groupDetail
            // 
            this.groupDetail.Controls.Add(this.chkIsActive);
            this.groupDetail.Controls.Add(this.memoDeviceNote);
            this.groupDetail.Controls.Add(this.memoMacAddresses);
            this.groupDetail.Controls.Add(this.txtSystemUuid);
            this.groupDetail.Controls.Add(this.txtCpuId);
            this.groupDetail.Controls.Add(this.txtBaseBoardSerial);
            this.groupDetail.Controls.Add(this.txtBiosSerial);
            this.groupDetail.Controls.Add(this.txtOSVersion);
            this.groupDetail.Controls.Add(this.txtWindowsUser);
            this.groupDetail.Controls.Add(this.txtDomainName);
            this.groupDetail.Controls.Add(this.txtMachineName);
            this.groupDetail.Controls.Add(this.txtDeviceKey);
            this.groupDetail.Controls.Add(this.txtDeviceWhiteId);
            this.groupDetail.Controls.Add(this.lblDeviceNote);
            this.groupDetail.Controls.Add(this.lblSystemUuid);
            this.groupDetail.Controls.Add(this.lblCpuId);
            this.groupDetail.Controls.Add(this.lblBaseBoardSerial);
            this.groupDetail.Controls.Add(this.lblBiosSerial);
            this.groupDetail.Controls.Add(this.lblOSVersion);
            this.groupDetail.Controls.Add(this.lblMacAddresses);
            this.groupDetail.Controls.Add(this.lblWindowsUser);
            this.groupDetail.Controls.Add(this.lblDomainName);
            this.groupDetail.Controls.Add(this.lblMachineName);
            this.groupDetail.Controls.Add(this.lblDeviceKey);
            this.groupDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupDetail.Location = new System.Drawing.Point(0, 0);
            this.groupDetail.Name = "groupDetail";
            this.groupDetail.Size = new System.Drawing.Size(1182, 574);
            this.groupDetail.TabIndex = 0;
            this.groupDetail.Text = "Thông tin thiết bị (chỉ xem)";
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(144, 451);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Properties.Caption = "Cho phép sử dụng phần mềm";
            this.chkIsActive.Properties.ReadOnly = true;
            this.chkIsActive.Size = new System.Drawing.Size(260, 24);
            this.chkIsActive.TabIndex = 23;
            // 
            // memoDeviceNote
            // 
            this.memoDeviceNote.Location = new System.Drawing.Point(144, 375);
            this.memoDeviceNote.Name = "memoDeviceNote";
            this.memoDeviceNote.Properties.ReadOnly = true;
            this.memoDeviceNote.Size = new System.Drawing.Size(880, 70);
            this.memoDeviceNote.TabIndex = 22;
            // 
            // memoMacAddresses
            // 
            this.memoMacAddresses.Location = new System.Drawing.Point(144, 180);
            this.memoMacAddresses.Name = "memoMacAddresses";
            this.memoMacAddresses.Properties.ReadOnly = true;
            this.memoMacAddresses.Size = new System.Drawing.Size(880, 64);
            this.memoMacAddresses.TabIndex = 21;
            // 
            // txtSystemUuid
            // 
            this.txtSystemUuid.Location = new System.Drawing.Point(144, 337);
            this.txtSystemUuid.Name = "txtSystemUuid";
            this.txtSystemUuid.Properties.ReadOnly = true;
            this.txtSystemUuid.Size = new System.Drawing.Size(880, 22);
            this.txtSystemUuid.TabIndex = 20;
            // 
            // txtCpuId
            // 
            this.txtCpuId.Location = new System.Drawing.Point(144, 309);
            this.txtCpuId.Name = "txtCpuId";
            this.txtCpuId.Properties.ReadOnly = true;
            this.txtCpuId.Size = new System.Drawing.Size(880, 22);
            this.txtCpuId.TabIndex = 19;
            // 
            // txtBaseBoardSerial
            // 
            this.txtBaseBoardSerial.Location = new System.Drawing.Point(144, 281);
            this.txtBaseBoardSerial.Name = "txtBaseBoardSerial";
            this.txtBaseBoardSerial.Properties.ReadOnly = true;
            this.txtBaseBoardSerial.Size = new System.Drawing.Size(880, 22);
            this.txtBaseBoardSerial.TabIndex = 18;
            // 
            // txtBiosSerial
            // 
            this.txtBiosSerial.Location = new System.Drawing.Point(144, 253);
            this.txtBiosSerial.Name = "txtBiosSerial";
            this.txtBiosSerial.Properties.ReadOnly = true;
            this.txtBiosSerial.Size = new System.Drawing.Size(880, 22);
            this.txtBiosSerial.TabIndex = 17;
            // 
            // txtOSVersion
            // 
            this.txtOSVersion.Location = new System.Drawing.Point(144, 152);
            this.txtOSVersion.Name = "txtOSVersion";
            this.txtOSVersion.Properties.ReadOnly = true;
            this.txtOSVersion.Size = new System.Drawing.Size(880, 22);
            this.txtOSVersion.TabIndex = 16;
            // 
            // txtWindowsUser
            // 
            this.txtWindowsUser.Location = new System.Drawing.Point(144, 124);
            this.txtWindowsUser.Name = "txtWindowsUser";
            this.txtWindowsUser.Properties.ReadOnly = true;
            this.txtWindowsUser.Size = new System.Drawing.Size(880, 22);
            this.txtWindowsUser.TabIndex = 15;
            // 
            // txtDomainName
            // 
            this.txtDomainName.Location = new System.Drawing.Point(144, 96);
            this.txtDomainName.Name = "txtDomainName";
            this.txtDomainName.Properties.ReadOnly = true;
            this.txtDomainName.Size = new System.Drawing.Size(880, 22);
            this.txtDomainName.TabIndex = 14;
            // 
            // txtMachineName
            // 
            this.txtMachineName.Location = new System.Drawing.Point(144, 68);
            this.txtMachineName.Name = "txtMachineName";
            this.txtMachineName.Properties.ReadOnly = true;
            this.txtMachineName.Size = new System.Drawing.Size(880, 22);
            this.txtMachineName.TabIndex = 13;
            // 
            // txtDeviceKey
            // 
            this.txtDeviceKey.Location = new System.Drawing.Point(144, 40);
            this.txtDeviceKey.Name = "txtDeviceKey";
            this.txtDeviceKey.Properties.ReadOnly = true;
            this.txtDeviceKey.Size = new System.Drawing.Size(880, 22);
            this.txtDeviceKey.TabIndex = 12;
            // 
            // txtDeviceWhiteId
            // 
            this.txtDeviceWhiteId.Location = new System.Drawing.Point(1048, 40);
            this.txtDeviceWhiteId.Name = "txtDeviceWhiteId";
            this.txtDeviceWhiteId.Properties.ReadOnly = true;
            this.txtDeviceWhiteId.Size = new System.Drawing.Size(70, 22);
            this.txtDeviceWhiteId.TabIndex = 24;
            this.txtDeviceWhiteId.Visible = false;
            // 
            // lblDeviceNote
            // 
            this.lblDeviceNote.Location = new System.Drawing.Point(34, 379);
            this.lblDeviceNote.Name = "lblDeviceNote";
            this.lblDeviceNote.Size = new System.Drawing.Size(42, 16);
            this.lblDeviceNote.TabIndex = 11;
            this.lblDeviceNote.Text = "Ghi chú";
            // 
            // lblSystemUuid
            // 
            this.lblSystemUuid.Location = new System.Drawing.Point(34, 340);
            this.lblSystemUuid.Name = "lblSystemUuid";
            this.lblSystemUuid.Size = new System.Drawing.Size(75, 16);
            this.lblSystemUuid.TabIndex = 10;
            this.lblSystemUuid.Text = "System UUID";
            // 
            // lblCpuId
            // 
            this.lblCpuId.Location = new System.Drawing.Point(34, 312);
            this.lblCpuId.Name = "lblCpuId";
            this.lblCpuId.Size = new System.Drawing.Size(37, 16);
            this.lblCpuId.TabIndex = 9;
            this.lblCpuId.Text = "CPU ID";
            // 
            // lblBaseBoardSerial
            // 
            this.lblBaseBoardSerial.Location = new System.Drawing.Point(34, 284);
            this.lblBaseBoardSerial.Name = "lblBaseBoardSerial";
            this.lblBaseBoardSerial.Size = new System.Drawing.Size(91, 16);
            this.lblBaseBoardSerial.TabIndex = 8;
            this.lblBaseBoardSerial.Text = "Mainboard serial";
            // 
            // lblBiosSerial
            // 
            this.lblBiosSerial.Location = new System.Drawing.Point(34, 256);
            this.lblBiosSerial.Name = "lblBiosSerial";
            this.lblBiosSerial.Size = new System.Drawing.Size(60, 16);
            this.lblBiosSerial.TabIndex = 7;
            this.lblBiosSerial.Text = "BIOS serial";
            // 
            // lblOSVersion
            // 
            this.lblOSVersion.Location = new System.Drawing.Point(34, 155);
            this.lblOSVersion.Name = "lblOSVersion";
            this.lblOSVersion.Size = new System.Drawing.Size(61, 16);
            this.lblOSVersion.TabIndex = 6;
            this.lblOSVersion.Text = "OS Version";
            // 
            // lblMacAddresses
            // 
            this.lblMacAddresses.Location = new System.Drawing.Point(34, 184);
            this.lblMacAddresses.Name = "lblMacAddresses";
            this.lblMacAddresses.Size = new System.Drawing.Size(27, 16);
            this.lblMacAddresses.TabIndex = 5;
            this.lblMacAddresses.Text = "MAC";
            // 
            // lblWindowsUser
            // 
            this.lblWindowsUser.Location = new System.Drawing.Point(34, 127);
            this.lblWindowsUser.Name = "lblWindowsUser";
            this.lblWindowsUser.Size = new System.Drawing.Size(76, 16);
            this.lblWindowsUser.TabIndex = 4;
            this.lblWindowsUser.Text = "Windows user";
            // 
            // lblDomainName
            // 
            this.lblDomainName.Location = new System.Drawing.Point(34, 99);
            this.lblDomainName.Name = "lblDomainName";
            this.lblDomainName.Size = new System.Drawing.Size(43, 16);
            this.lblDomainName.TabIndex = 3;
            this.lblDomainName.Text = "Domain";
            // 
            // lblMachineName
            // 
            this.lblMachineName.Location = new System.Drawing.Point(34, 71);
            this.lblMachineName.Name = "lblMachineName";
            this.lblMachineName.Size = new System.Drawing.Size(49, 16);
            this.lblMachineName.TabIndex = 2;
            this.lblMachineName.Text = "Tên máy";
            // 
            // lblDeviceKey
            // 
            this.lblDeviceKey.Location = new System.Drawing.Point(34, 43);
            this.lblDeviceKey.Name = "lblDeviceKey";
            this.lblDeviceKey.Size = new System.Drawing.Size(57, 16);
            this.lblDeviceKey.TabIndex = 1;
            this.lblDeviceKey.Text = "DeviceKey";
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnUnlock);
            this.panelBottom.Controls.Add(this.btnLock);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 661);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1184, 60);
            this.panelBottom.TabIndex = 2;
            // 
            // btnUnlock
            // 
            this.btnUnlock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUnlock.Location = new System.Drawing.Point(1060, 16);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(100, 30);
            this.btnUnlock.TabIndex = 4;
            this.btnUnlock.Text = "Mở khóa";
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnLock
            // 
            this.btnLock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLock.Location = new System.Drawing.Point(954, 16);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new System.Drawing.Size(100, 30);
            this.btnLock.TabIndex = 3;
            this.btnLock.Text = "Khóa";
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            // 
            // frmDeviceWhitelist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 721);
            this.Controls.Add(this.xtraTabControl1);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "frmDeviceWhitelist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách thiết bị được cấp quyền";
            this.Load += new System.EventHandler(this.frmDeviceWhitelist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKeyword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.tabList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcDevice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDevice)).EndInit();
            this.tabDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupDetail)).EndInit();
            this.groupDetail.ResumeLayout(false);
            this.groupDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoDeviceNote.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoMacAddresses.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSystemUuid.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCpuId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaseBoardSerial.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBiosSerial.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOSVersion.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWindowsUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDomainName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMachineName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeviceKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeviceWhiteId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnSearch;
        private DevExpress.XtraEditors.TextEdit txtKeyword;
        private DevExpress.XtraEditors.LabelControl lblKeyword;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage tabList;
        private DevExpress.XtraGrid.GridControl gcDevice;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDevice;
        private DevExpress.XtraGrid.Columns.GridColumn colDeviceWhiteId;
        private DevExpress.XtraGrid.Columns.GridColumn colDeviceKey;
        private DevExpress.XtraGrid.Columns.GridColumn colMachineName;
        private DevExpress.XtraGrid.Columns.GridColumn colDomainName;
        private DevExpress.XtraGrid.Columns.GridColumn colWindowsUser;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;
        private DevExpress.XtraGrid.Columns.GridColumn colLastCheckDate;
        private DevExpress.XtraGrid.Columns.GridColumn colDeviceNote;
        private DevExpress.XtraTab.XtraTabPage tabDetail;
        private DevExpress.XtraEditors.GroupControl groupDetail;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private DevExpress.XtraEditors.MemoEdit memoDeviceNote;
        private DevExpress.XtraEditors.MemoEdit memoMacAddresses;
        private DevExpress.XtraEditors.TextEdit txtSystemUuid;
        private DevExpress.XtraEditors.TextEdit txtCpuId;
        private DevExpress.XtraEditors.TextEdit txtBaseBoardSerial;
        private DevExpress.XtraEditors.TextEdit txtBiosSerial;
        private DevExpress.XtraEditors.TextEdit txtOSVersion;
        private DevExpress.XtraEditors.TextEdit txtWindowsUser;
        private DevExpress.XtraEditors.TextEdit txtDomainName;
        private DevExpress.XtraEditors.TextEdit txtMachineName;
        private DevExpress.XtraEditors.TextEdit txtDeviceKey;
        private DevExpress.XtraEditors.TextEdit txtDeviceWhiteId;
        private DevExpress.XtraEditors.LabelControl lblDeviceNote;
        private DevExpress.XtraEditors.LabelControl lblSystemUuid;
        private DevExpress.XtraEditors.LabelControl lblCpuId;
        private DevExpress.XtraEditors.LabelControl lblBaseBoardSerial;
        private DevExpress.XtraEditors.LabelControl lblBiosSerial;
        private DevExpress.XtraEditors.LabelControl lblOSVersion;
        private DevExpress.XtraEditors.LabelControl lblMacAddresses;
        private DevExpress.XtraEditors.LabelControl lblWindowsUser;
        private DevExpress.XtraEditors.LabelControl lblDomainName;
        private DevExpress.XtraEditors.LabelControl lblMachineName;
        private DevExpress.XtraEditors.LabelControl lblDeviceKey;
        private DevExpress.XtraEditors.PanelControl panelBottom;
        private DevExpress.XtraEditors.SimpleButton btnUnlock;
        private DevExpress.XtraEditors.SimpleButton btnLock;
    }
}
