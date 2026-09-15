using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PathoSoft
{
    /// <summary>
    /// UserControl giao diện riêng cho cụm điều khiển PTZ.
    /// File này có Designer riêng: uct_ChupHinhAForgePTZ.PTZ.Designer.cs
    /// </summary>
    public partial class uct_ChupHinhAForgePTZ_PTZ : XtraUserControl
    {
        private bool _isBindingValue;

        public event EventHandler PtzUpClick;
        public event EventHandler PtzDownClick;
        public event EventHandler PtzLeftClick;
        public event EventHandler PtzRightClick;
        public event EventHandler PtzHomeClick;
        public event EventHandler ZoomOutClick;
        public event EventHandler ZoomInClick;
        public event EventHandler FocusOutClick;
        public event EventHandler FocusInClick;
        public event EventHandler PtzRefreshClick;
        public event EventHandler<int> ZoomValueChanged;
        public event EventHandler<int> FocusValueChanged;
        public event EventHandler<int> BrightnessValueChanged;
        public event EventHandler<bool> AutoFocusChanged;
        public event EventHandler<bool> FlipVerticalChanged;

        public uct_ChupHinhAForgePTZ_PTZ()
        {
            InitializeComponent();
            SetPtzEnabled(false, false, false, false, false, false);
            SetBrightnessRange(-100, 100, 0);
            SetStatus("PTZ: chưa kết nối", false);
        }

        public void SetPtzEnabled(bool panSupported, bool tiltSupported, bool zoomSupported, bool focusSupported, bool autoFocusSupported, bool autoFocusEnabled)
        {
            btnPtzUp.Enabled = tiltSupported;
            btnPtzDown.Enabled = tiltSupported;
            btnPtzLeft.Enabled = panSupported;
            btnPtzRight.Enabled = panSupported;
            btnPtzHome.Enabled = panSupported || tiltSupported || zoomSupported || focusSupported;

            btnZoomOut.Enabled = zoomSupported;
            btnZoomIn.Enabled = zoomSupported;
            trZoom.Enabled = zoomSupported;

            bool manualFocusEnabled = focusSupported && !autoFocusEnabled;
            btnFocusOut.Enabled = manualFocusEnabled;
            btnFocusIn.Enabled = manualFocusEnabled;
            trFocus.Enabled = manualFocusEnabled;
            chkAutoFocus.Enabled = autoFocusSupported;
            SetAutoFocusValue(autoFocusEnabled);

            btnPtzRefresh.Enabled = panSupported || tiltSupported || zoomSupported || focusSupported;

            // Độ sáng là xử lý trên ảnh nên luôn cho phép chỉnh, kể cả khi camera không expose hardware brightness.
            btnBrightnessOut.Enabled = true;
            btnBrightnessIn.Enabled = true;
            trBrightness.Enabled = true;

            // Lật ảnh là xử lý trên Bitmap nên luôn cho phép bật/tắt.
            chkFlipVertical.Enabled = true;
        }

        public void SetRefreshEnabled(bool enabled)
        {
            btnPtzRefresh.Enabled = enabled;
        }

        public void SetZoomRange(int min, int max, int value)
        {
            SetTrackBarRange(trZoom, min, max, value);
        }

        public void SetFocusRange(int min, int max, int value)
        {
            SetTrackBarRange(trFocus, min, max, value);
        }

        public void SetBrightnessRange(int min, int max, int value)
        {
            SetTrackBarRange(trBrightness, min, max, value);
        }

        public void SetBrightnessValue(int value)
        {
            SetTrackBarValue(trBrightness, value);
        }

        public int BrightnessValue
        {
            get { return trBrightness == null ? 0 : trBrightness.Value; }
        }

        public void SetZoomValue(int value)
        {
            SetTrackBarValue(trZoom, value);
        }

        public void SetFocusValue(int value)
        {
            SetTrackBarValue(trFocus, value);
        }

        public void SetAutoFocusValue(bool enabled)
        {
            if (chkAutoFocus == null) return;

            _isBindingValue = true;
            try
            {
                chkAutoFocus.Checked = enabled;
            }
            finally
            {
                _isBindingValue = false;
            }
        }

        public void SetFlipVerticalValue(bool enabled)
        {
            if (chkFlipVertical == null) return;

            _isBindingValue = true;
            try
            {
                chkFlipVertical.Checked = enabled;
            }
            finally
            {
                _isBindingValue = false;
            }
        }

        public void SetStatus(string text, bool connected)
        {
            lblPtzStatus.Text = text;
            lblPtzStatus.Appearance.ForeColor = connected ? Color.Green : Color.DarkRed;
            lblPtzStatus.Appearance.Options.UseForeColor = true;
        }

        private void SetTrackBarRange(TrackBarControl trackBar, int min, int max, int value)
        {
            if (trackBar == null) return;
            if (max < min) max = min;

            _isBindingValue = true;
            try
            {
                trackBar.Properties.Minimum = min;
                trackBar.Properties.Maximum = max;
                trackBar.Value = Clamp(value, min, max);
            }
            finally
            {
                _isBindingValue = false;
            }
        }

        private void SetTrackBarValue(TrackBarControl trackBar, int value)
        {
            if (trackBar == null) return;

            _isBindingValue = true;
            try
            {
                trackBar.Value = Clamp(value, trackBar.Properties.Minimum, trackBar.Properties.Maximum);
            }
            finally
            {
                _isBindingValue = false;
            }
        }

        private int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void btnPtzUp_Click(object sender, EventArgs e)
        {
            PtzUpClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnPtzDown_Click(object sender, EventArgs e)
        {
            PtzDownClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnPtzLeft_Click(object sender, EventArgs e)
        {
            PtzLeftClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnPtzRight_Click(object sender, EventArgs e)
        {
            PtzRightClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnPtzHome_Click(object sender, EventArgs e)
        {
            PtzHomeClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            ZoomOutClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            ZoomInClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnFocusOut_Click(object sender, EventArgs e)
        {
            FocusOutClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnFocusIn_Click(object sender, EventArgs e)
        {
            FocusInClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnPtzRefresh_Click(object sender, EventArgs e)
        {
            PtzRefreshClick?.Invoke(this, EventArgs.Empty);
        }

        private void trZoom_EditValueChanged(object sender, EventArgs e)
        {
            if (_isBindingValue) return;
            ZoomValueChanged?.Invoke(this, trZoom.Value);
        }

        private void trFocus_EditValueChanged(object sender, EventArgs e)
        {
            if (_isBindingValue) return;
            FocusValueChanged?.Invoke(this, trFocus.Value);
        }

        private void chkAutoFocus_CheckedChanged(object sender, EventArgs e)
        {
            if (_isBindingValue) return;
            AutoFocusChanged?.Invoke(this, chkAutoFocus.Checked);
        }

        private void chkFlipVertical_CheckedChanged(object sender, EventArgs e)
        {
            if (_isBindingValue) return;
            FlipVerticalChanged?.Invoke(this, chkFlipVertical.Checked);
        }

        private void btnBrightnessOut_Click(object sender, EventArgs e)
        {
            int value = Clamp(trBrightness.Value - 10, trBrightness.Properties.Minimum, trBrightness.Properties.Maximum);
            SetTrackBarValue(trBrightness, value);
            BrightnessValueChanged?.Invoke(this, value);
        }

        private void btnBrightnessIn_Click(object sender, EventArgs e)
        {
            int value = Clamp(trBrightness.Value + 10, trBrightness.Properties.Minimum, trBrightness.Properties.Maximum);
            SetTrackBarValue(trBrightness, value);
            BrightnessValueChanged?.Invoke(this, value);
        }

        private void trBrightness_EditValueChanged(object sender, EventArgs e)
        {
            if (_isBindingValue) return;
            BrightnessValueChanged?.Invoke(this, trBrightness.Value);
        }
    }
}
