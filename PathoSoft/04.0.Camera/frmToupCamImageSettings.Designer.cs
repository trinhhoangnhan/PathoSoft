namespace PathoSoft
{
    partial class frmToupCamImageSettings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpImage;
        private System.Windows.Forms.GroupBox grpWhiteBalance;
        private System.Windows.Forms.TrackBar tbSaturation;
        private System.Windows.Forms.TrackBar tbBrightness;
        private System.Windows.Forms.TrackBar tbContrast;
        private System.Windows.Forms.TrackBar tbGamma;
        private System.Windows.Forms.TrackBar tbTemperature;
        private System.Windows.Forms.TrackBar tbTint;
        private System.Windows.Forms.TrackBar tbGainR;
        private System.Windows.Forms.TrackBar tbGainG;
        private System.Windows.Forms.TrackBar tbGainB;
        private System.Windows.Forms.Label lblSaturationValue;
        private System.Windows.Forms.Label lblBrightnessValue;
        private System.Windows.Forms.Label lblContrastValue;
        private System.Windows.Forms.Label lblGammaValue;
        private System.Windows.Forms.Label lblTemperatureValue;
        private System.Windows.Forms.Label lblTintValue;
        private System.Windows.Forms.Label lblGainRValue;
        private System.Windows.Forms.Label lblGainGValue;
        private System.Windows.Forms.Label lblGainBValue;
        private System.Windows.Forms.RadioButton rbTempTint;
        private System.Windows.Forms.RadioButton rbGain;
        private System.Windows.Forms.CheckBox chkAwbContinuous;
        private System.Windows.Forms.Button btnAwbOnce;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer applyTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpImage = new System.Windows.Forms.GroupBox();
            this.grpWhiteBalance = new System.Windows.Forms.GroupBox();
            this.tbSaturation = new System.Windows.Forms.TrackBar();
            this.tbBrightness = new System.Windows.Forms.TrackBar();
            this.tbContrast = new System.Windows.Forms.TrackBar();
            this.tbGamma = new System.Windows.Forms.TrackBar();
            this.tbTemperature = new System.Windows.Forms.TrackBar();
            this.tbTint = new System.Windows.Forms.TrackBar();
            this.tbGainR = new System.Windows.Forms.TrackBar();
            this.tbGainG = new System.Windows.Forms.TrackBar();
            this.tbGainB = new System.Windows.Forms.TrackBar();
            this.lblSaturationValue = new System.Windows.Forms.Label();
            this.lblBrightnessValue = new System.Windows.Forms.Label();
            this.lblContrastValue = new System.Windows.Forms.Label();
            this.lblGammaValue = new System.Windows.Forms.Label();
            this.lblTemperatureValue = new System.Windows.Forms.Label();
            this.lblTintValue = new System.Windows.Forms.Label();
            this.lblGainRValue = new System.Windows.Forms.Label();
            this.lblGainGValue = new System.Windows.Forms.Label();
            this.lblGainBValue = new System.Windows.Forms.Label();
            this.rbTempTint = new System.Windows.Forms.RadioButton();
            this.rbGain = new System.Windows.Forms.RadioButton();
            this.chkAwbContinuous = new System.Windows.Forms.CheckBox();
            this.btnAwbOnce = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.applyTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGamma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTemperature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainB)).BeginInit();
            this.SuspendLayout();
            ConfigureTrackBar(this.tbSaturation, Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX, 16, 115, 32);
            ConfigureTrackBar(this.tbBrightness, Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX, 32, 115, 77);
            ConfigureTrackBar(this.tbContrast, Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX, 32, 115, 122);
            ConfigureTrackBar(this.tbGamma, Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX, 10, 115, 167);
            this.grpImage.SetBounds(10, 10, 540, 220);
            this.grpImage.Text = "Thông số hình ảnh";
            AddSettingRow(this.grpImage, "Saturation", this.tbSaturation, this.lblSaturationValue, 30);
            AddSettingRow(this.grpImage, "Brightness", this.tbBrightness, this.lblBrightnessValue, 75);
            AddSettingRow(this.grpImage, "Contrast", this.tbContrast, this.lblContrastValue, 120);
            AddSettingRow(this.grpImage, "Gamma", this.tbGamma, this.lblGammaValue, 165);
            ConfigureTrackBar(this.tbTemperature, Toupcam.TEMP_MIN, Toupcam.TEMP_MAX, 1000, 115, 67);
            ConfigureTrackBar(this.tbTint, Toupcam.TINT_MIN, Toupcam.TINT_MAX, 100, 115, 107);
            ConfigureTrackBar(this.tbGainR, Toupcam.WBGAIN_MIN, Toupcam.WBGAIN_MAX, 16, 115, 147);
            ConfigureTrackBar(this.tbGainG, Toupcam.WBGAIN_MIN, Toupcam.WBGAIN_MAX, 16, 115, 182);
            ConfigureTrackBar(this.tbGainB, Toupcam.WBGAIN_MIN, Toupcam.WBGAIN_MAX, 16, 115, 217);
            this.grpWhiteBalance.SetBounds(10, 238, 540, 245);
            this.grpWhiteBalance.Text = "White balance";
            this.rbTempTint.SetBounds(15, 28, 100, 24); this.rbTempTint.Text = "Temp/Tint";
            this.rbGain.SetBounds(130, 28, 100, 24); this.rbGain.Text = "RGB Gain";
            this.chkAwbContinuous.SetBounds(260, 29, 220, 24); this.chkAwbContinuous.Text = "Auto white balance liên tục";
            this.grpWhiteBalance.Controls.AddRange(new System.Windows.Forms.Control[] { this.rbTempTint, this.rbGain, this.chkAwbContinuous });
            AddSettingRow(this.grpWhiteBalance, "Temp", this.tbTemperature, this.lblTemperatureValue, 65);
            AddSettingRow(this.grpWhiteBalance, "Tint", this.tbTint, this.lblTintValue, 105);
            AddSettingRow(this.grpWhiteBalance, "R Gain", this.tbGainR, this.lblGainRValue, 145);
            AddSettingRow(this.grpWhiteBalance, "G Gain", this.tbGainG, this.lblGainGValue, 180);
            AddSettingRow(this.grpWhiteBalance, "B Gain", this.tbGainB, this.lblGainBValue, 215);
            this.btnAwbOnce.SetBounds(10, 500, 115, 30); this.btnAwbOnce.Text = "Auto WB 1 lần";
            this.btnReload.SetBounds(135, 500, 115, 30); this.btnReload.Text = "Nạp từ camera";
            this.btnOk.SetBounds(375, 500, 80, 30); this.btnOk.Text = "OK"; this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCancel.SetBounds(465, 500, 80, 30); this.btnCancel.Text = "Hủy"; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.lblStatus.SetBounds(10, 535, 535, 22); this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.applyTimer.Interval = 120;
            this.applyTimer.Tick += new System.EventHandler(this.applyTimer_Tick);
            this.tbSaturation.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbBrightness.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbContrast.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbGamma.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbTemperature.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbTint.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbGainR.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbGainG.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.tbGainB.ValueChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.rbTempTint.CheckedChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.rbGain.CheckedChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.chkAwbContinuous.CheckedChanged += new System.EventHandler(this.imageSetting_ValueChanged);
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            this.btnAwbOnce.Click += new System.EventHandler(this.btnAwbOnce_Click);
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 565);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.grpImage, this.grpWhiteBalance, this.btnAwbOnce, this.btnReload, this.btnOk, this.btnCancel, this.lblStatus });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmToupCamImageSettings";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cài đặt hình ảnh";
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGamma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTemperature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGainB)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigureTrackBar(System.Windows.Forms.TrackBar bar, int min, int max, int tick, int x, int y)
        {
            bar.Minimum = min; bar.Maximum = max; bar.TickFrequency = tick;
            bar.SmallChange = 1; bar.LargeChange = System.Math.Max(1, (max - min) / 20);
            bar.SetBounds(x, y, 330, 40);
        }

        private void AddSettingRow(System.Windows.Forms.Control parent, string text, System.Windows.Forms.TrackBar bar, System.Windows.Forms.Label value, int y)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = text; label.SetBounds(15, y, 95, 22);
            value.SetBounds(455, y, 65, 22); value.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            parent.Controls.AddRange(new System.Windows.Forms.Control[] { label, bar, value });
        }
    }
}
