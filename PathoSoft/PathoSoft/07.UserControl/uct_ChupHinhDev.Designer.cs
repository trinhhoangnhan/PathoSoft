namespace PathoSoft
{
    partial class uct_ChupHinhDev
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
            this.components = new System.ComponentModel.Container();
            this.cameraControl = new DevExpress.XtraEditors.Camera.CameraControl();
            this.cmPreview = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miImageSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.cboCamera = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCameraCaption = new System.Windows.Forms.Label();
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.cmPreview.SuspendLayout();
            this.topPanel.SuspendLayout();
            this.layoutMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // cameraControl
            // 
            this.cameraControl.ContextMenuStrip = this.cmPreview;
            this.cameraControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraControl.Location = new System.Drawing.Point(4, 54);
            this.cameraControl.Margin = new System.Windows.Forms.Padding(4);
            this.cameraControl.Name = "cameraControl";
            this.cameraControl.Size = new System.Drawing.Size(913, 646);
            this.cameraControl.TabIndex = 12;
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
            this.cboCamera.SelectedIndexChanged += new System.EventHandler(this.cboCamera_SelectedIndexChanged);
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
            this.btnRefresh.UseVisualStyleBackColor = true;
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
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(705, 15);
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
            this.topPanel.Controls.Add(this.lblStatus);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topPanel.Location = new System.Drawing.Point(4, 4);
            this.topPanel.Margin = new System.Windows.Forms.Padding(4);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(5);
            this.topPanel.Size = new System.Drawing.Size(913, 42);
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
            this.layoutMain.Controls.Add(this.cameraControl, 0, 1);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Margin = new System.Windows.Forms.Padding(4);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 2;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Size = new System.Drawing.Size(921, 704);
            this.layoutMain.TabIndex = 14;
            // 
            // uct_ChupHinhDev
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutMain);
            this.Name = "uct_ChupHinhDev";
            this.Size = new System.Drawing.Size(921, 704);
            this.Load += new System.EventHandler(this.uct_ChupHinhDev_Load);
            this.Disposed += new System.EventHandler(this.uct_ChupHinhDev_Disposed);
            this.cmPreview.ResumeLayout(false);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.layoutMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }



        #region Events - viết theo yêu cầu trong file Designer

        private void uct_ChupHinhDev_Load(object sender, System.EventArgs e)
        {
            // Mặc định KHÔNG autostart.
            // Load chỉ nạp danh sách camera để người dùng chọn, tuyệt đối không gọi ConnectCamera().
            RefreshCameraList();
        }

        private void btnRefresh_Click(object sender, System.EventArgs e)
        {
            // Làm mới danh sách thiết bị nhưng tuyệt đối không tự động Start camera.
            if (isConnected)
            {
                DisconnectCamera();
            }

            RefreshCameraList();
        }

        private void btnConnect_Click(object sender, System.EventArgs e)
        {
            if (isConnected)
            {
                DisconnectCamera();
            }
            else
            {
                ConnectCamera();
            }
        }

        private void cboCamera_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (isStarting)
                return;

            // Chỉ thay đổi camera được chọn. Không lưu setting, không reconnect, không Start.
        }

        private void miImageSettings_Click(object sender, System.EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show(
                "Camera chỉ được khởi động khi bấm Kết nối hoặc gọi ConnectCamera(). Màn hình này không dùng AutoStart và không lưu setting camera.",
                "Cài đặt hình ảnh",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }

        private void uct_ChupHinhDev_Disposed(object sender, System.EventArgs e)
        {
            DisconnectCamera();
        }

        #endregion
        #endregion

 
        private DevExpress.XtraEditors.Camera.CameraControl cameraControl;
        private System.Windows.Forms.ContextMenuStrip cmPreview;
        private System.Windows.Forms.ToolStripMenuItem miImageSettings;
        private System.Windows.Forms.ComboBox cboCamera;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel topPanel;
        private System.Windows.Forms.Label lblCameraCaption;
        private System.Windows.Forms.TableLayoutPanel layoutMain;
    }
}
