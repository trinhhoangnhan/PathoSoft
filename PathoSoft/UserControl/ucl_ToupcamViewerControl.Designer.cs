namespace PathoSoft
{
    partial class ucl_ToupcamViewerControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboCamera;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel topPanel;
        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.Label lblCameraCaption;
        private System.Windows.Forms.ContextMenuStrip cmPreview;
        private System.Windows.Forms.ToolStripMenuItem miImageSettings;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cboCamera = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cmPreview = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miImageSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.lblStatus = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCameraCaption = new System.Windows.Forms.Label();
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.cmPreview.SuspendLayout();
            this.topPanel.SuspendLayout();
            this.layoutMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // cboCamera
            // 
            this.cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCamera.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCamera.FormattingEnabled = true;
            this.cboCamera.Location = new System.Drawing.Point(79, 9);
            this.cboCamera.Margin = new System.Windows.Forms.Padding(4);
            this.cboCamera.Name = "cboCamera";
            this.cboCamera.Size = new System.Drawing.Size(374, 28);
            this.cboCamera.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(461, 9);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 29);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(569, 9);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(112, 29);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cmPreview
            // 
            this.cmPreview.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmPreview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miImageSettings});
            this.cmPreview.Name = "cmPreview";
            this.cmPreview.Size = new System.Drawing.Size(195, 28);
            // 
            // miImageSettings
            // 
            this.miImageSettings.Name = "miImageSettings";
            this.miImageSettings.Size = new System.Drawing.Size(194, 24);
            this.miImageSettings.Text = "Cài đặt hình ảnh...";
            this.miImageSettings.Click += new System.EventHandler(this.miImageSettings_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 60);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(20, 10, 0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(29, 16);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Idle";
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.lblCameraCaption);
            this.topPanel.Controls.Add(this.cboCamera);
            this.topPanel.Controls.Add(this.btnRefresh);
            this.topPanel.Controls.Add(this.btnConnect);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topPanel.Location = new System.Drawing.Point(4, 4);
            this.topPanel.Margin = new System.Windows.Forms.Padding(4);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(5);
            this.topPanel.Size = new System.Drawing.Size(732, 42);
            this.topPanel.TabIndex = 0;
            this.topPanel.WrapContents = false;
            // 
            // lblCameraCaption
            // 
            this.lblCameraCaption.AutoSize = true;
            this.lblCameraCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCameraCaption.Location = new System.Drawing.Point(5, 15);
            this.lblCameraCaption.Margin = new System.Windows.Forms.Padding(0, 10, 5, 0);
            this.lblCameraCaption.Name = "lblCameraCaption";
            this.lblCameraCaption.Size = new System.Drawing.Size(65, 16);
            this.lblCameraCaption.TabIndex = 0;
            this.lblCameraCaption.Text = "Camera:";
            // 
            // layoutMain
            // 
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.topPanel, 0, 0);
            this.layoutMain.Controls.Add(this.pbPreview, 0, 2);
            this.layoutMain.Controls.Add(this.lblStatus, 0, 1);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Margin = new System.Windows.Forms.Padding(4);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 3;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 537F));
            this.layoutMain.Size = new System.Drawing.Size(740, 614);
            this.layoutMain.TabIndex = 0;
            // 
            // pbPreview
            // 
            this.pbPreview.BackColor = System.Drawing.Color.Black;
            this.pbPreview.ContextMenuStrip = this.cmPreview;
            this.pbPreview.Location = new System.Drawing.Point(4, 81);
            this.pbPreview.Margin = new System.Windows.Forms.Padding(4);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(732, 529);
            this.pbPreview.TabIndex = 2;
            this.pbPreview.TabStop = false;
            // 
            // ucl_ToupcamViewerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.layoutMain);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucl_ToupcamViewerControl";
            this.Size = new System.Drawing.Size(740, 614);
            this.cmPreview.ResumeLayout(false);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.layoutMain.ResumeLayout(false);
            this.layoutMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox pbPreview;
    }
}
