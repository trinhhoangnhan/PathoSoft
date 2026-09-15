namespace PathoSoft
{
    partial class uct_ChupHinhAForgePTZ_PTZ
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
            this.btnPtzUp = new DevExpress.XtraEditors.SimpleButton();
            this.btnPtzLeft = new DevExpress.XtraEditors.SimpleButton();
            this.btnPtzHome = new DevExpress.XtraEditors.SimpleButton();
            this.btnPtzRight = new DevExpress.XtraEditors.SimpleButton();
            this.btnPtzDown = new DevExpress.XtraEditors.SimpleButton();
            this.lblZoom = new DevExpress.XtraEditors.LabelControl();
            this.btnZoomOut = new DevExpress.XtraEditors.SimpleButton();
            this.trZoom = new DevExpress.XtraEditors.TrackBarControl();
            this.btnZoomIn = new DevExpress.XtraEditors.SimpleButton();
            this.lblFocus = new DevExpress.XtraEditors.LabelControl();
            this.btnFocusOut = new DevExpress.XtraEditors.SimpleButton();
            this.trFocus = new DevExpress.XtraEditors.TrackBarControl();
            this.btnFocusIn = new DevExpress.XtraEditors.SimpleButton();
            this.chkAutoFocus = new DevExpress.XtraEditors.CheckEdit();
            this.lblBrightness = new DevExpress.XtraEditors.LabelControl();
            this.btnBrightnessOut = new DevExpress.XtraEditors.SimpleButton();
            this.trBrightness = new DevExpress.XtraEditors.TrackBarControl();
            this.btnBrightnessIn = new DevExpress.XtraEditors.SimpleButton();
            this.btnPtzRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.lblPtzStatus = new DevExpress.XtraEditors.LabelControl();
            this.chkFlipVertical = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.trZoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trZoom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trFocus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trFocus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoFocus.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trBrightness.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFlipVertical.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPtzUp
            // 
            this.btnPtzUp.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzUp.Appearance.Options.UseFont = true;
            this.btnPtzUp.Location = new System.Drawing.Point(37, 3);
            this.btnPtzUp.Name = "btnPtzUp";
            this.btnPtzUp.Size = new System.Drawing.Size(32, 24);
            this.btnPtzUp.TabIndex = 0;
            this.btnPtzUp.Text = "▲";
            this.btnPtzUp.Click += new System.EventHandler(this.btnPtzUp_Click);
            // 
            // btnPtzLeft
            // 
            this.btnPtzLeft.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzLeft.Appearance.Options.UseFont = true;
            this.btnPtzLeft.Location = new System.Drawing.Point(3, 29);
            this.btnPtzLeft.Name = "btnPtzLeft";
            this.btnPtzLeft.Size = new System.Drawing.Size(32, 24);
            this.btnPtzLeft.TabIndex = 1;
            this.btnPtzLeft.Text = "◄";
            this.btnPtzLeft.Click += new System.EventHandler(this.btnPtzLeft_Click);
            // 
            // btnPtzHome
            // 
            this.btnPtzHome.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzHome.Appearance.Options.UseFont = true;
            this.btnPtzHome.Location = new System.Drawing.Point(37, 29);
            this.btnPtzHome.Name = "btnPtzHome";
            this.btnPtzHome.Size = new System.Drawing.Size(32, 24);
            this.btnPtzHome.TabIndex = 2;
            this.btnPtzHome.Text = "●";
            this.btnPtzHome.ToolTip = "Đưa Pan/Tilt/Zoom/Focus về mặc định";
            this.btnPtzHome.Click += new System.EventHandler(this.btnPtzHome_Click);
            // 
            // btnPtzRight
            // 
            this.btnPtzRight.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzRight.Appearance.Options.UseFont = true;
            this.btnPtzRight.Location = new System.Drawing.Point(71, 29);
            this.btnPtzRight.Name = "btnPtzRight";
            this.btnPtzRight.Size = new System.Drawing.Size(32, 24);
            this.btnPtzRight.TabIndex = 3;
            this.btnPtzRight.Text = "►";
            this.btnPtzRight.Click += new System.EventHandler(this.btnPtzRight_Click);
            // 
            // btnPtzDown
            // 
            this.btnPtzDown.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzDown.Appearance.Options.UseFont = true;
            this.btnPtzDown.Location = new System.Drawing.Point(37, 55);
            this.btnPtzDown.Name = "btnPtzDown";
            this.btnPtzDown.Size = new System.Drawing.Size(32, 24);
            this.btnPtzDown.TabIndex = 4;
            this.btnPtzDown.Text = "▼";
            this.btnPtzDown.Click += new System.EventHandler(this.btnPtzDown_Click);
            // 
            // lblZoom
            // 
            this.lblZoom.Appearance.Font = new System.Drawing.Font("Tahoma", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblZoom.Appearance.Options.UseFont = true;
            this.lblZoom.Location = new System.Drawing.Point(109, 8);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(34, 14);
            this.lblZoom.TabIndex = 5;
            this.lblZoom.Text = "Zoom";
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnZoomOut.Appearance.Options.UseFont = true;
            this.btnZoomOut.Location = new System.Drawing.Point(147, 4);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(24, 22);
            this.btnZoomOut.TabIndex = 6;
            this.btnZoomOut.Text = "-";
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);
            // 
            // trZoom
            // 
            this.trZoom.Location = new System.Drawing.Point(173, 2);
            this.trZoom.Name = "trZoom";
            this.trZoom.Properties.Maximum = 100;
            this.trZoom.Properties.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trZoom.Size = new System.Drawing.Size(138, 56);
            this.trZoom.TabIndex = 7;
            this.trZoom.EditValueChanged += new System.EventHandler(this.trZoom_EditValueChanged);
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnZoomIn.Appearance.Options.UseFont = true;
            this.btnZoomIn.Location = new System.Drawing.Point(310, 4);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(24, 22);
            this.btnZoomIn.TabIndex = 8;
            this.btnZoomIn.Text = "+";
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);
            // 
            // lblFocus
            // 
            this.lblFocus.Appearance.Font = new System.Drawing.Font("Tahoma", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblFocus.Appearance.Options.UseFont = true;
            this.lblFocus.Location = new System.Drawing.Point(109, 34);
            this.lblFocus.Name = "lblFocus";
            this.lblFocus.Size = new System.Drawing.Size(34, 14);
            this.lblFocus.TabIndex = 9;
            this.lblFocus.Text = "Focus";
            // 
            // btnFocusOut
            // 
            this.btnFocusOut.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnFocusOut.Appearance.Options.UseFont = true;
            this.btnFocusOut.Location = new System.Drawing.Point(147, 30);
            this.btnFocusOut.Name = "btnFocusOut";
            this.btnFocusOut.Size = new System.Drawing.Size(24, 22);
            this.btnFocusOut.TabIndex = 10;
            this.btnFocusOut.Text = "-";
            this.btnFocusOut.Click += new System.EventHandler(this.btnFocusOut_Click);
            // 
            // trFocus
            // 
            this.trFocus.Location = new System.Drawing.Point(173, 28);
            this.trFocus.Name = "trFocus";
            this.trFocus.Properties.Maximum = 100;
            this.trFocus.Properties.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trFocus.Size = new System.Drawing.Size(138, 56);
            this.trFocus.TabIndex = 11;
            this.trFocus.EditValueChanged += new System.EventHandler(this.trFocus_EditValueChanged);
            // 
            // btnFocusIn
            // 
            this.btnFocusIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnFocusIn.Appearance.Options.UseFont = true;
            this.btnFocusIn.Location = new System.Drawing.Point(310, 31);
            this.btnFocusIn.Name = "btnFocusIn";
            this.btnFocusIn.Size = new System.Drawing.Size(24, 22);
            this.btnFocusIn.TabIndex = 12;
            this.btnFocusIn.Text = "+";
            this.btnFocusIn.Click += new System.EventHandler(this.btnFocusIn_Click);
            // 
            // chkAutoFocus
            // 
            this.chkAutoFocus.Location = new System.Drawing.Point(340, 29);
            this.chkAutoFocus.Name = "chkAutoFocus";
            this.chkAutoFocus.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7F, System.Drawing.FontStyle.Bold);
            this.chkAutoFocus.Properties.Appearance.Options.UseFont = true;
            this.chkAutoFocus.Properties.Caption = "AF";
            this.chkAutoFocus.Size = new System.Drawing.Size(109, 24);
            this.chkAutoFocus.TabIndex = 13;
            this.chkAutoFocus.ToolTip = "Bật/tắt Auto Focus nếu camera/driver hỗ trợ";
            this.chkAutoFocus.CheckedChanged += new System.EventHandler(this.chkAutoFocus_CheckedChanged);
            // 
            // lblBrightness
            // 
            this.lblBrightness.Appearance.Font = new System.Drawing.Font("Tahoma", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblBrightness.Appearance.Options.UseFont = true;
            this.lblBrightness.Location = new System.Drawing.Point(109, 60);
            this.lblBrightness.Name = "lblBrightness";
            this.lblBrightness.Size = new System.Drawing.Size(31, 14);
            this.lblBrightness.TabIndex = 13;
            this.lblBrightness.Text = "Sáng";
            // 
            // btnBrightnessOut
            // 
            this.btnBrightnessOut.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnBrightnessOut.Appearance.Options.UseFont = true;
            this.btnBrightnessOut.Location = new System.Drawing.Point(147, 56);
            this.btnBrightnessOut.Name = "btnBrightnessOut";
            this.btnBrightnessOut.Size = new System.Drawing.Size(24, 22);
            this.btnBrightnessOut.TabIndex = 14;
            this.btnBrightnessOut.Text = "-";
            this.btnBrightnessOut.Click += new System.EventHandler(this.btnBrightnessOut_Click);
            // 
            // trBrightness
            // 
            this.trBrightness.Location = new System.Drawing.Point(173, 54);
            this.trBrightness.Name = "trBrightness";
            this.trBrightness.Properties.Maximum = 100;
            this.trBrightness.Properties.Minimum = -100;
            this.trBrightness.Properties.TickFrequency = 10;
            this.trBrightness.Properties.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trBrightness.Size = new System.Drawing.Size(138, 56);
            this.trBrightness.TabIndex = 15;
            this.trBrightness.Value = 0;
            this.trBrightness.EditValueChanged += new System.EventHandler(this.trBrightness_EditValueChanged);
            // 
            // btnBrightnessIn
            // 
            this.btnBrightnessIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnBrightnessIn.Appearance.Options.UseFont = true;
            this.btnBrightnessIn.Location = new System.Drawing.Point(310, 56);
            this.btnBrightnessIn.Name = "btnBrightnessIn";
            this.btnBrightnessIn.Size = new System.Drawing.Size(24, 22);
            this.btnBrightnessIn.TabIndex = 16;
            this.btnBrightnessIn.Text = "+";
            this.btnBrightnessIn.Click += new System.EventHandler(this.btnBrightnessIn_Click);
            // 
            // btnPtzRefresh
            // 
            this.btnPtzRefresh.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnPtzRefresh.Appearance.Options.UseFont = true;
            this.btnPtzRefresh.Location = new System.Drawing.Point(340, 54);
            this.btnPtzRefresh.Name = "btnPtzRefresh";
            this.btnPtzRefresh.Size = new System.Drawing.Size(32, 24);
            this.btnPtzRefresh.TabIndex = 17;
            this.btnPtzRefresh.Text = "↻";
            this.btnPtzRefresh.ToolTip = "Đọc lại trạng thái Pan/Tilt/Zoom/Focus";
            this.btnPtzRefresh.Click += new System.EventHandler(this.btnPtzRefresh_Click);
            // 
            // lblPtzStatus
            // 
            this.lblPtzStatus.Appearance.Font = new System.Drawing.Font("Tahoma", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPtzStatus.Appearance.ForeColor = System.Drawing.Color.DarkRed;
            this.lblPtzStatus.Appearance.Options.UseFont = true;
            this.lblPtzStatus.Appearance.Options.UseForeColor = true;
            this.lblPtzStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblPtzStatus.Location = new System.Drawing.Point(4, 86);
            this.lblPtzStatus.Name = "lblPtzStatus";
            this.lblPtzStatus.Size = new System.Drawing.Size(403, 20);
            this.lblPtzStatus.TabIndex = 18;
            this.lblPtzStatus.Text = "PTZ: chưa kết nối";
            // 
            // chkFlipVertical
            // 
            this.chkFlipVertical.Location = new System.Drawing.Point(340, 2);
            this.chkFlipVertical.Name = "chkFlipVertical";
            this.chkFlipVertical.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7F, System.Drawing.FontStyle.Bold);
            this.chkFlipVertical.Properties.Appearance.Options.UseFont = true;
            this.chkFlipVertical.Properties.Caption = "Lật";
            this.chkFlipVertical.Size = new System.Drawing.Size(66, 24);
            this.chkFlipVertical.TabIndex = 19;
            this.chkFlipVertical.ToolTip = "Lật dọc ảnh preview và ảnh chụp";
            this.chkFlipVertical.CheckedChanged += new System.EventHandler(this.chkFlipVertical_CheckedChanged);
            // 
            // uct_ChupHinhAForgePTZ_PTZ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chkFlipVertical);
            this.Controls.Add(this.lblPtzStatus);
            this.Controls.Add(this.btnPtzRefresh);
            this.Controls.Add(this.btnBrightnessIn);
            this.Controls.Add(this.trBrightness);
            this.Controls.Add(this.btnBrightnessOut);
            this.Controls.Add(this.lblBrightness);
            this.Controls.Add(this.chkAutoFocus);
            this.Controls.Add(this.btnFocusIn);
            this.Controls.Add(this.trFocus);
            this.Controls.Add(this.btnFocusOut);
            this.Controls.Add(this.lblFocus);
            this.Controls.Add(this.btnZoomIn);
            this.Controls.Add(this.trZoom);
            this.Controls.Add(this.btnZoomOut);
            this.Controls.Add(this.lblZoom);
            this.Controls.Add(this.btnPtzDown);
            this.Controls.Add(this.btnPtzRight);
            this.Controls.Add(this.btnPtzHome);
            this.Controls.Add(this.btnPtzLeft);
            this.Controls.Add(this.btnPtzUp);
            this.Name = "uct_ChupHinhAForgePTZ_PTZ";
            this.Size = new System.Drawing.Size(410, 111);
            ((System.ComponentModel.ISupportInitialize)(this.trZoom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trZoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trFocus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trFocus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAutoFocus.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trBrightness.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFlipVertical.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnPtzUp;
        private DevExpress.XtraEditors.SimpleButton btnPtzLeft;
        private DevExpress.XtraEditors.SimpleButton btnPtzHome;
        private DevExpress.XtraEditors.SimpleButton btnPtzRight;
        private DevExpress.XtraEditors.SimpleButton btnPtzDown;
        private DevExpress.XtraEditors.LabelControl lblZoom;
        private DevExpress.XtraEditors.SimpleButton btnZoomOut;
        private DevExpress.XtraEditors.TrackBarControl trZoom;
        private DevExpress.XtraEditors.SimpleButton btnZoomIn;
        private DevExpress.XtraEditors.LabelControl lblFocus;
        private DevExpress.XtraEditors.SimpleButton btnFocusOut;
        private DevExpress.XtraEditors.TrackBarControl trFocus;
        private DevExpress.XtraEditors.SimpleButton btnFocusIn;
        private DevExpress.XtraEditors.CheckEdit chkAutoFocus;
        private DevExpress.XtraEditors.LabelControl lblBrightness;
        private DevExpress.XtraEditors.SimpleButton btnBrightnessOut;
        private DevExpress.XtraEditors.TrackBarControl trBrightness;
        private DevExpress.XtraEditors.SimpleButton btnBrightnessIn;
        private DevExpress.XtraEditors.SimpleButton btnPtzRefresh;
        private DevExpress.XtraEditors.LabelControl lblPtzStatus;
        private DevExpress.XtraEditors.CheckEdit chkFlipVertical;
    }
}
