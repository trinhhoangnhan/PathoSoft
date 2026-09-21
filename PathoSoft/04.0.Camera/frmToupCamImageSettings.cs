using System;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmToupCamImageSettings : Form
    {
        private bool suppressApply;

        public event EventHandler ValuesChanged;
        public event EventHandler ReloadRequested;
        public event EventHandler AutoWhiteBalanceRequested;

        public int Saturation { get { return tbSaturation.Value; } }
        public int Brightness { get { return tbBrightness.Value; } }
        public int Contrast { get { return tbContrast.Value; } }
        public int Gamma { get { return tbGamma.Value; } }
        public int Temperature { get { return tbTemperature.Value; } }
        public int Tint { get { return tbTint.Value; } }
        public bool UseWbGain { get { return rbGain.Checked; } }
        public int GainR { get { return tbGainR.Value; } }
        public int GainG { get { return tbGainG.Value; } }
        public int GainB { get { return tbGainB.Value; } }
        public int AwbContinuousMs { get { return chkAwbContinuous.Checked ? 1000 : 0; } }

        public frmToupCamImageSettings(
            int saturation, int brightness, int contrast, int gamma,
            int temperature, int tint, bool useWbGain,
            int gainR, int gainG, int gainB, int awbContinuousMs)
        {
            InitializeComponent();
            SetValues(saturation, brightness, contrast, gamma, temperature, tint,
                useWbGain, gainR, gainG, gainB, awbContinuousMs);
        }

        public void SetValues(
            int saturation, int brightness, int contrast, int gamma,
            int temperature, int tint, bool useWbGain,
            int gainR, int gainG, int gainB, int awbContinuousMs)
        {
            suppressApply = true;
            try
            {
                SetTrackBarValue(tbSaturation, saturation);
                SetTrackBarValue(tbBrightness, brightness);
                SetTrackBarValue(tbContrast, contrast);
                SetTrackBarValue(tbGamma, gamma);
                SetTrackBarValue(tbTemperature, temperature);
                SetTrackBarValue(tbTint, tint);
                SetTrackBarValue(tbGainR, gainR);
                SetTrackBarValue(tbGainG, gainG);
                SetTrackBarValue(tbGainB, gainB);
                rbTempTint.Checked = !useWbGain;
                rbGain.Checked = useWbGain;
                chkAwbContinuous.Checked = awbContinuousMs > 0;
            }
            finally
            {
                suppressApply = false;
            }
            UpdateValueLabels();
            UpdateWbControlsEnabled();
        }

        public void SetStatus(string status)
        {
            lblStatus.Text = status;
        }

        public void StopApplyTimer()
        {
            applyTimer.Stop();
        }

        private static void SetTrackBarValue(TrackBar trackBar, int value)
        {
            trackBar.Value = Math.Max(trackBar.Minimum, Math.Min(trackBar.Maximum, value));
        }

        private void imageSetting_ValueChanged(object sender, EventArgs e)
        {
            if (suppressApply) return;
            UpdateValueLabels();
            UpdateWbControlsEnabled();
            lblStatus.Text = "Đang áp dụng vào camera...";
            applyTimer.Stop();
            applyTimer.Start();
        }

        private void applyTimer_Tick(object sender, EventArgs e)
        {
            applyTimer.Stop();
            EventHandler handler = ValuesChanged;
            if (handler != null) handler(this, EventArgs.Empty);
            lblStatus.Text = "Đã áp dụng cài đặt vào camera.";
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            EventHandler handler = ReloadRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void btnAwbOnce_Click(object sender, EventArgs e)
        {
            EventHandler handler = AutoWhiteBalanceRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void UpdateValueLabels()
        {
            lblSaturationValue.Text = tbSaturation.Value.ToString();
            lblBrightnessValue.Text = tbBrightness.Value.ToString();
            lblContrastValue.Text = tbContrast.Value.ToString();
            lblGammaValue.Text = tbGamma.Value.ToString();
            lblTemperatureValue.Text = tbTemperature.Value.ToString();
            lblTintValue.Text = tbTint.Value.ToString();
            lblGainRValue.Text = tbGainR.Value.ToString();
            lblGainGValue.Text = tbGainG.Value.ToString();
            lblGainBValue.Text = tbGainB.Value.ToString();
        }

        private void UpdateWbControlsEnabled()
        {
            bool manual = !chkAwbContinuous.Checked;
            rbTempTint.Enabled = manual;
            rbGain.Enabled = manual;
            tbTemperature.Enabled = manual && rbTempTint.Checked;
            tbTint.Enabled = manual && rbTempTint.Checked;
            tbGainR.Enabled = manual && rbGain.Checked;
            tbGainG.Enabled = manual && rbGain.Checked;
            tbGainB.Enabled = manual && rbGain.Checked;
        }
    }
}
