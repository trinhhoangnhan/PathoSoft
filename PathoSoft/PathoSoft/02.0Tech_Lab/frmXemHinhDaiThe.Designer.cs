namespace PathoSoft
{
    partial class frmXemHinhDaiThe
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PictureEdit pictureDaiThe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pictureDaiThe = new DevExpress.XtraEditors.PictureEdit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureDaiThe.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureDaiThe
            // 
            this.pictureDaiThe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureDaiThe.Location = new System.Drawing.Point(0, 0);
            this.pictureDaiThe.Name = "pictureDaiThe";
            this.pictureDaiThe.Properties.ShowMenu = true;
            this.pictureDaiThe.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.pictureDaiThe.Size = new System.Drawing.Size(1000, 700);
            this.pictureDaiThe.TabIndex = 0;
            // 
            // frmXemHinhDaiThe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pictureDaiThe);
            this.KeyPreview = true;
            this.Name = "frmXemHinhDaiThe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xem hình đại thể";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmXemHinhDaiThe_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureDaiThe.Properties)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
