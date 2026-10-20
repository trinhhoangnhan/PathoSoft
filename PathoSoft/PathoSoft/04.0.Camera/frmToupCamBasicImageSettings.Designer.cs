namespace PathoSoft
{
    partial class frmToupCamBasicImageSettings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSaturation;
        private System.Windows.Forms.Label lblBrightness;
        private System.Windows.Forms.Label lblContrast;
        private System.Windows.Forms.Label lblGamma;
        private System.Windows.Forms.TrackBar tbSaturation;
        private System.Windows.Forms.TrackBar tbBrightness;
        private System.Windows.Forms.TrackBar tbContrast;
        private System.Windows.Forms.TrackBar tbGamma;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSaturation = new System.Windows.Forms.Label();
            this.lblBrightness = new System.Windows.Forms.Label();
            this.lblContrast = new System.Windows.Forms.Label();
            this.lblGamma = new System.Windows.Forms.Label();
            this.tbSaturation = new System.Windows.Forms.TrackBar();
            this.tbBrightness = new System.Windows.Forms.TrackBar();
            this.tbContrast = new System.Windows.Forms.TrackBar();
            this.tbGamma = new System.Windows.Forms.TrackBar();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGamma)).BeginInit();
            this.SuspendLayout();
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            ConfigureLabel(this.lblSaturation, "Saturation", 15);
            ConfigureLabel(this.lblBrightness, "Brightness", 70);
            ConfigureLabel(this.lblContrast, "Contrast", 125);
            ConfigureLabel(this.lblGamma, "Gamma", 180);
            ConfigureTrackBar(this.tbSaturation, Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX, 16, 10);
            ConfigureTrackBar(this.tbBrightness, Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX, 16, 65);
            ConfigureTrackBar(this.tbContrast, Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX, 16, 120);
            ConfigureTrackBar(this.tbGamma, Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX, 10, 175);
            this.btnOk.SetBounds(220, 235, 80, 28);
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Text = "OK";
            this.btnCancel.SetBounds(310, 235, 80, 28);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Text = "Hủy";
            this.tbSaturation.Scroll += new System.EventHandler(this.imageSetting_Scroll);
            this.tbBrightness.Scroll += new System.EventHandler(this.imageSetting_Scroll);
            this.tbContrast.Scroll += new System.EventHandler(this.imageSetting_Scroll);
            this.tbGamma.Scroll += new System.EventHandler(this.imageSetting_Scroll);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 300);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblSaturation, this.tbSaturation, this.lblBrightness, this.tbBrightness, this.lblContrast, this.tbContrast, this.lblGamma, this.tbGamma, this.btnOk, this.btnCancel });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmToupCamBasicImageSettings";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cài đặt hình ảnh";
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGamma)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigureLabel(System.Windows.Forms.Label label, string text, int y)
        {
            label.Text = text;
            label.SetBounds(10, y, 100, 22);
            label.UseCompatibleTextRendering = true;
        }

        private void ConfigureTrackBar(System.Windows.Forms.TrackBar bar, int min, int max, int tick, int y)
        {
            bar.Minimum = min;
            bar.Maximum = max;
            bar.TickFrequency = tick;
            bar.SetBounds(120, y, 260, 40);
        }
    }
}
