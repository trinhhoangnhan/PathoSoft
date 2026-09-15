using AForge.Video.DirectShow;
using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;

namespace PathoSoft
{
    /// <summary>
    /// File host logic PTZ cho uct_ChupHinhAForgePTZ.
    /// Giao diện PTZ được tách sang UserControl con: uct_ChupHinhAForgePTZ_PTZ.
    /// </summary>
    public partial class uct_ChupHinhAForgePTZ
    {
        private uct_ChupHinhAForgePTZ_PTZ _ptzPanel;

        private class PtzPropertyState
        {
            public PtzPropertyState(CameraControlProperty property)
            {
                Property = property;
            }

            public CameraControlProperty Property { get; private set; }
            public bool Supported { get; set; }
            public int Min { get; set; }
            public int Max { get; set; }
            public int Step { get; set; }
            public int Default { get; set; }
            public int Value { get; set; }
            public CameraControlFlags RangeFlags { get; set; }
            public CameraControlFlags CurrentFlags { get; set; }

            public bool IsAuto
            {
                get { return (CurrentFlags & CameraControlFlags.Auto) == CameraControlFlags.Auto; }
            }

            public bool SupportsAuto
            {
                get { return Supported && ((RangeFlags & CameraControlFlags.Auto) == CameraControlFlags.Auto); }
            }
        }

        /// <summary>
        /// Hàm này được gọi bởi AttachPtzPanel() hoặc UseInternalPtzPanel() trong file chính.
        /// Thay vì tạo nút bằng code, hàm này nhúng UserControl PTZ có Designer riêng.
        /// </summary>
        private void BuildPtzControls(Control host)
        {
            if (host == null) return;

            host.SuspendLayout();
            try
            {
                host.Controls.Clear();

                _ptzPanel = new uct_ChupHinhAForgePTZ_PTZ();
                _ptzPanel.Dock = DockStyle.Fill;

                WirePtzPanelEvents(_ptzPanel);

                host.Controls.Add(_ptzPanel);
            }
            finally
            {
                host.ResumeLayout(false);
            }
        }

        private void WirePtzPanelEvents(uct_ChupHinhAForgePTZ_PTZ panel)
        {
            if (panel == null) return;

            panel.PtzUpClick += BtnPtzUp_Click;
            panel.PtzDownClick += BtnPtzDown_Click;
            panel.PtzLeftClick += BtnPtzLeft_Click;
            panel.PtzRightClick += BtnPtzRight_Click;
            panel.PtzHomeClick += BtnPtzHome_Click;
            panel.ZoomOutClick += BtnZoomOut_Click;
            panel.ZoomInClick += BtnZoomIn_Click;
            panel.FocusOutClick += BtnFocusOut_Click;
            panel.FocusInClick += BtnFocusIn_Click;
            panel.PtzRefreshClick += BtnPtzRefresh_Click;
            panel.ZoomValueChanged += TrZoom_ValueChanged;
            panel.FocusValueChanged += TrFocus_ValueChanged;
            panel.BrightnessValueChanged += TrBrightness_ValueChanged;
            panel.AutoFocusChanged += TrAutoFocus_CheckedChanged;
            panel.FlipVerticalChanged += TrFlipVertical_CheckedChanged;
        }

        private void InitPtzRanges()
        {
            _isInitializingPtz = true;
            try
            {
                ReadCameraPropertyRange(_panState);
                ReadCameraPropertyRange(_tiltState);
                ReadCameraPropertyRange(_zoomState);
                ReadCameraPropertyRange(_focusState);

                SetPtzEnabled(true);
                SyncPtzUiValues();
                SetPtzStatusText();
            }
            finally
            {
                _isInitializingPtz = false;
            }
        }

        private void ReadCameraPropertyRange(PtzPropertyState state)
        {
            state.Supported = false;
            state.Step = 1;

            if (_videoSource == null)
                return;

            try
            {
                int minValue;
                int maxValue;
                int stepSize;
                int defaultValue;
                CameraControlFlags flags;

                bool ok = _videoSource.GetCameraPropertyRange(
                    state.Property,
                    out minValue,
                    out maxValue,
                    out stepSize,
                    out defaultValue,
                    out flags);

                if (!ok)
                    return;

                int currentValue;
                CameraControlFlags currentFlags;
                bool getOk = _videoSource.GetCameraProperty(state.Property, out currentValue, out currentFlags);

                state.Supported = true;
                state.Min = minValue;
                state.Max = maxValue;
                state.Step = stepSize <= 0 ? 1 : stepSize;
                state.Default = defaultValue;
                state.Value = getOk ? currentValue : defaultValue;
                state.RangeFlags = flags;
                state.CurrentFlags = getOk ? currentFlags : CameraControlFlags.Manual;
            }
            catch
            {
                state.Supported = false;
            }
        }

        private void SyncPtzUiValues()
        {
            if (_ptzPanel == null) return;

            _isInitializingPtz = true;
            try
            {
                if (_zoomState.Supported)
                    _ptzPanel.SetZoomRange(_zoomState.Min, _zoomState.Max, _zoomState.Value);

                if (_focusState.Supported)
                {
                    _ptzPanel.SetFocusRange(_focusState.Min, _focusState.Max, _focusState.Value);
                    _ptzPanel.SetAutoFocusValue(_focusState.IsAuto);
                }

                _ptzPanel.SetBrightnessRange(-100, 100, ImageBrightness);
                _ptzPanel.SetFlipVerticalValue(FlipVerticalImage);
            }
            finally
            {
                _isInitializingPtz = false;
            }
        }

        private void SetPtzEnabled(bool connected)
        {
            if (_ptzPanel == null)
                return;

            bool panSupported = connected && _panState.Supported;
            bool tiltSupported = connected && _tiltState.Supported;
            bool zoomSupported = connected && _zoomState.Supported;
            bool focusSupported = connected && _focusState.Supported;
            // Với Logitech PTZ Pro 2, autofocus có thể được expose qua Focus + CameraControlFlags.Auto.
            // Một số driver không trả đúng flag hỗ trợ Auto, vì vậy vẫn cho phép bấm AF khi Focus property tồn tại.
            bool autoFocusSupported = focusSupported;

            _ptzPanel.SetPtzEnabled(panSupported, tiltSupported, zoomSupported, focusSupported, autoFocusSupported, _focusState.IsAuto);
            _ptzPanel.SetRefreshEnabled(connected);
            SetPtzStatusText();
        }

        private void SetPtzStatusText()
        {
            if (_ptzPanel == null) return;

            if (!isConnected)
            {
                _ptzPanel.SetStatus("PTZ: chưa kết nối", false);
                return;
            }

            string text = string.Format(
                "PTZ: P {0} | T {1} | Z {2} | F {3} | Sáng {4} | Lật {5}",
                _panState.Supported ? _panState.Value.ToString() : "N/A",
                _tiltState.Supported ? _tiltState.Value.ToString() : "N/A",
                _zoomState.Supported ? _zoomState.Value.ToString() : "N/A",
                _focusState.Supported ? (_focusState.IsAuto ? "AF" : _focusState.Value.ToString()) : "N/A",
                ImageBrightness,
                FlipVerticalImage ? "ON" : "OFF");

            _ptzPanel.SetStatus(text, true);
        }

        private int GetMoveDelta(PtzPropertyState state)
        {
            if (state == null || !state.Supported)
                return 1;

            int range = Math.Abs(state.Max - state.Min);
            int byRange = range / 12; // khoảng 8% hành trình mỗi lần bấm, dễ thấy hơn Step quá nhỏ
            int step = Math.Abs(state.Step);

            int delta = Math.Max(step, byRange);
            return delta <= 0 ? 1 : delta;
        }

        private void ChangeCameraProperty(PtzPropertyState state, int delta)
        {
            if (state == null || !state.Supported || _videoSource == null)
            {
                SetPtzStatusText();
                return;
            }

            int newValue = Clamp(state.Value + delta, state.Min, state.Max);
            SetCameraPropertyValue(state, newValue);
        }

        private void SetCameraPropertyValue(PtzPropertyState state, int value)
        {
            if (state == null || !state.Supported || _videoSource == null)
                return;

            value = Clamp(value, state.Min, state.Max);

            try
            {
                bool ok = _videoSource.SetCameraProperty(state.Property, value, CameraControlFlags.Manual);
                if (ok)
                {
                    int currentValue;
                    CameraControlFlags currentFlags;
                    if (_videoSource.GetCameraProperty(state.Property, out currentValue, out currentFlags))
                    {
                        state.Value = currentValue;
                        state.CurrentFlags = currentFlags;
                    }
                    else
                    {
                        state.Value = value;
                        state.CurrentFlags = CameraControlFlags.Manual;
                    }
                }
                else
                {
                    XtraMessageBox.Show(this,
                        "Driver camera không nhận lệnh " + state.Property.ToString() + ". Có thể camera không expose PTZ qua DirectShow/IAMCameraControl.",
                        "PTZ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không điều khiển được camera: " + ex.Message, "PTZ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            SyncPtzUiValues();
            SetPtzStatusText();
        }

        private void SetFocusAutoMode(bool enableAutoFocus)
        {
            if (_videoSource == null || !_focusState.Supported)
            {
                XtraMessageBox.Show(this,
                    "Camera/driver hiện tại không expose thuộc tính Focus qua DirectShow nên không bật/tắt được Auto Focus bằng control này.",
                    "Auto Focus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SyncPtzUiValues();
                SetPtzStatusText();
                return;
            }

            try
            {
                CameraControlFlags targetFlags = enableAutoFocus ? CameraControlFlags.Auto : CameraControlFlags.Manual;

                // Khi bật AutoFocus, đa số driver chỉ quan tâm flag Auto; value có thể là default hoặc current.
                int value = enableAutoFocus ? _focusState.Default : _focusState.Value;
                value = Clamp(value, _focusState.Min, _focusState.Max);

                bool ok = _videoSource.SetCameraProperty(CameraControlProperty.Focus, value, targetFlags);
                if (!ok)
                {
                    XtraMessageBox.Show(this,
                        "Driver camera không nhận lệnh " + (enableAutoFocus ? "bật" : "tắt") + " Auto Focus. Có thể Logitech/driver không expose Auto Focus qua DirectShow/IAMCameraControl.",
                        "Auto Focus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int currentValue;
                CameraControlFlags currentFlags;
                if (_videoSource.GetCameraProperty(CameraControlProperty.Focus, out currentValue, out currentFlags))
                {
                    _focusState.Value = currentValue;
                    _focusState.CurrentFlags = currentFlags;
                }
                else
                {
                    _focusState.CurrentFlags = targetFlags;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Không điều khiển được Auto Focus: " + ex.Message, "Auto Focus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SyncPtzUiValues();
                SetPtzEnabled(isConnected);
                SetPtzStatusText();
            }
        }

        private void ResetPtzToDefault()
        {
            if (_panState.Supported) SetCameraPropertyValue(_panState, _panState.Default);
            if (_tiltState.Supported) SetCameraPropertyValue(_tiltState, _tiltState.Default);
            if (_zoomState.Supported) SetCameraPropertyValue(_zoomState, _zoomState.Default);
            if (_focusState.Supported)
            {
                if (_focusState.IsAuto)
                    SetFocusAutoMode(true);
                else
                    SetCameraPropertyValue(_focusState, _focusState.Default);
            }
        }

        private int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void BtnPtzUp_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_tiltState, GetMoveDelta(_tiltState));
        }

        private void BtnPtzDown_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_tiltState, -GetMoveDelta(_tiltState));
        }

        private void BtnPtzLeft_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_panState, -GetMoveDelta(_panState));
        }

        private void BtnPtzRight_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_panState, GetMoveDelta(_panState));
        }

        private void BtnPtzHome_Click(object sender, EventArgs e)
        {
            ResetPtzToDefault();
        }

        private void BtnZoomOut_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_zoomState, -GetMoveDelta(_zoomState));
        }

        private void BtnZoomIn_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_zoomState, GetMoveDelta(_zoomState));
        }

        private void BtnFocusOut_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_focusState, -GetMoveDelta(_focusState));
        }

        private void BtnFocusIn_Click(object sender, EventArgs e)
        {
            ChangeCameraProperty(_focusState, GetMoveDelta(_focusState));
        }

        private void BtnPtzRefresh_Click(object sender, EventArgs e)
        {
            InitPtzRanges();
        }

        private void TrZoom_ValueChanged(object sender, int value)
        {
            if (_isInitializingPtz) return;
            SetCameraPropertyValue(_zoomState, value);
        }

        private void TrFocus_ValueChanged(object sender, int value)
        {
            if (_isInitializingPtz) return;
            SetCameraPropertyValue(_focusState, value);
        }

        private void TrBrightness_ValueChanged(object sender, int value)
        {
            if (_isInitializingPtz) return;
            SetImageBrightnessFromPtzPanel(value);
            SetPtzStatusText();
        }

        private void TrFlipVertical_CheckedChanged(object sender, bool enabled)
        {
            if (_isInitializingPtz) return;
            SetFlipVerticalFromPtzPanel(enabled);
            SetPtzStatusText();
        }

        private void TrAutoFocus_CheckedChanged(object sender, bool enabled)
        {
            if (_isInitializingPtz) return;
            SetFocusAutoMode(enabled);
        }
    }
}
