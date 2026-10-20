namespace PathoSoft
{
    partial class uct_ChupHinhAForgePTZ
    {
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTop = new DevExpress.XtraEditors.PanelControl();
            this.lblCameraCaption = new DevExpress.XtraEditors.LabelControl();
            this.cboCamera = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.btnConnect = new DevExpress.XtraEditors.SimpleButton();
            this.lblStatus = new DevExpress.XtraEditors.LabelControl();
            this.picPreview = new DevExpress.XtraEditors.PictureEdit();
            this.pnlPtzInternal = new DevExpress.XtraEditors.PanelControl();
            this._ptzPanel = new PathoSoft.uct_ChupHinhAForgePTZ_PTZ();
            this.layoutMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboCamera.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPtzInternal)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.pnlTop, 0, 0);
            this.layoutMain.Controls.Add(this.picPreview, 0, 1);
            this.layoutMain.Controls.Add(this.pnlPtzInternal, 0, 2);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 3;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.layoutMain.Size = new System.Drawing.Size(921, 704);
            this.layoutMain.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlTop.Controls.Add(this.lblCameraCaption);
            this.pnlTop.Controls.Add(this.cboCamera);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.btnConnect);
            this.pnlTop.Controls.Add(this.lblStatus);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop.Location = new System.Drawing.Point(3, 3);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(915, 42);
            this.pnlTop.TabIndex = 0;
            // 
            // lblCameraCaption
            // 
            this.lblCameraCaption.Appearance.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCameraCaption.Appearance.Options.UseFont = true;
            this.lblCameraCaption.Location = new System.Drawing.Point(8, 12);
            this.lblCameraCaption.Name = "lblCameraCaption";
            this.lblCameraCaption.Size = new System.Drawing.Size(56, 17);
            this.lblCameraCaption.TabIndex = 0;
            this.lblCameraCaption.Text = "Camera:";
            // 
            // cboCamera
            // 
            this.cboCamera.Location = new System.Drawing.Point(72, 8);
            this.cboCamera.Name = "cboCamera";
            this.cboCamera.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboCamera.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboCamera.Size = new System.Drawing.Size(370, 22);
            this.cboCamera.TabIndex = 1;
            this.cboCamera.SelectedIndexChanged += new System.EventHandler(this.cboCamera_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Appearance.Options.UseFont = true;
            this.btnRefresh.Location = new System.Drawing.Point(450, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Appearance.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnConnect.Appearance.Options.UseFont = true;
            this.btnConnect.Location = new System.Drawing.Point(548, 6);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(108, 28);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Appearance.ForeColor = System.Drawing.Color.DarkRed;
            this.lblStatus.Appearance.Options.UseForeColor = true;
            this.lblStatus.Location = new System.Drawing.Point(668, 12);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(20, 16);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Idle";
            // 
            // picPreview
            // 
            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.Location = new System.Drawing.Point(3, 51);
            this.picPreview.Name = "picPreview";
            this.picPreview.Properties.AllowFocused = false;
            this.picPreview.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picPreview.Properties.ShowMenu = false;
            this.picPreview.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.picPreview.Size = new System.Drawing.Size(915, 538);
            this.picPreview.TabIndex = 1;
            // 
            // pnlPtzInternal
            // 
            this.pnlPtzInternal.Controls.Add(this._ptzPanel);
            this.pnlPtzInternal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPtzInternal.Location = new System.Drawing.Point(3, 595);
            this.pnlPtzInternal.Name = "pnlPtzInternal";
            this.pnlPtzInternal.Size = new System.Drawing.Size(915, 106);
            this.pnlPtzInternal.TabIndex = 2;
            // 
            // _ptzPanel
            // 
            this._ptzPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._ptzPanel.Location = new System.Drawing.Point(2, 2);
            this._ptzPanel.Name = "_ptzPanel";
            this._ptzPanel.Size = new System.Drawing.Size(911, 102);
            this._ptzPanel.TabIndex = 0;
            this._ptzPanel.PtzUpClick += new System.EventHandler(this.BtnPtzUp_Click);
            this._ptzPanel.PtzDownClick += new System.EventHandler(this.BtnPtzDown_Click);
            this._ptzPanel.PtzLeftClick += new System.EventHandler(this.BtnPtzLeft_Click);
            this._ptzPanel.PtzRightClick += new System.EventHandler(this.BtnPtzRight_Click);
            this._ptzPanel.PtzHomeClick += new System.EventHandler(this.BtnPtzHome_Click);
            this._ptzPanel.ZoomOutClick += new System.EventHandler(this.BtnZoomOut_Click);
            this._ptzPanel.ZoomInClick += new System.EventHandler(this.BtnZoomIn_Click);
            this._ptzPanel.FocusOutClick += new System.EventHandler(this.BtnFocusOut_Click);
            this._ptzPanel.FocusInClick += new System.EventHandler(this.BtnFocusIn_Click);
            this._ptzPanel.PtzRefreshClick += new System.EventHandler(this.BtnPtzRefresh_Click);
            this._ptzPanel.ZoomValueChanged += new System.EventHandler<int>(this.TrZoom_ValueChanged);
            this._ptzPanel.FocusValueChanged += new System.EventHandler<int>(this.TrFocus_ValueChanged);
            this._ptzPanel.BrightnessValueChanged += new System.EventHandler<int>(this.TrBrightness_ValueChanged);
            this._ptzPanel.AutoFocusChanged += new System.EventHandler<bool>(this.TrAutoFocus_CheckedChanged);
            this._ptzPanel.FlipVerticalChanged += new System.EventHandler<bool>(this.TrFlipVertical_CheckedChanged);
            // 
            // uct_ChupHinhAForgePTZ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutMain);
            this.Name = "uct_ChupHinhAForgePTZ";
            this.Size = new System.Drawing.Size(921, 704);
            this.Load += new System.EventHandler(this.uct_ChupHinhAForgePTZ_Load);
            this.Disposed += new System.EventHandler(this.uct_ChupHinhAForgePTZ_Disposed);
            this.layoutMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboCamera.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlPtzInternal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private DevExpress.XtraEditors.PanelControl pnlTop;
        private DevExpress.XtraEditors.LabelControl lblCameraCaption;
        private DevExpress.XtraEditors.ComboBoxEdit cboCamera;
        private DevExpress.XtraEditors.SimpleButton btnRefresh;
        private DevExpress.XtraEditors.SimpleButton btnConnect;
        private DevExpress.XtraEditors.LabelControl lblStatus;
        private DevExpress.XtraEditors.PictureEdit picPreview;
        private DevExpress.XtraEditors.PanelControl pnlPtzInternal;
        private PathoSoft.uct_ChupHinhAForgePTZ_PTZ _ptzPanel;
    }
}
