using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using System.Text;
using static Toupcam;

namespace PathoSoft
{
    public partial class frmSettingCamera : Form
    {
        private Toupcam cam_ = null;
        private Bitmap bmp_ = null;
        private uint count_ = 0;
        private int[] piximapval_ = new int[30];

        // ==================== SETTINGS SAVE/LOAD SYSTEM ====================

        private const string SETTINGS_FILENAME = "setting_camera.ini";
        private string settingsFilePath_;

        // Settings structure for camera configuration
        private struct CameraSettings
        {
            // Exposure settings
            public bool AutoExposureEnabled;
            public uint ExposureTime;
            public ushort AutoExposureTarget;
            public ushort Gain;

            // White Balance settings
            public int Temperature;
            public int Tint;

            // Color adjustment settings
            public int Hue;
            public int Saturation;
            public int Brightness;
            public int Contrast;
            public int Gamma;

            // Black Balance settings
            public ushort BlackBalanceR;
            public ushort BlackBalanceG;
            public ushort BlackBalanceB;

            // TEC settings
            public bool TECEnabled;
            public int TECTarget;

            // Resolution and format settings
            public uint ResolutionIndex;        // preview/video resolution index
            public int PixelFormatIndex;        // pixel format combo index
            public uint StillResolutionIndex;   // still/snapshot resolution index
        }

        // ==================== EXPOSURE SYSTEM V2.0 - SIMPLIFIED & OPTIMIZED ====================

        // System state management
        private bool isExposureInitializing_ = false;  // Prevent event loops during initialization
        private DateTime lastExposureUpdate_ = DateTime.MinValue;  // Throttle updates

        // Black Balance state management
        private bool isBlackBalanceInitializing_ = false;
        private ushort[] currentBlackBalance_ = new ushort[3]; // R, G, B values

        // Device start-up flag
        private bool isDeviceStarting_ = false;

        // Auto-save timer
        private System.Windows.Forms.Timer autoSaveTimer_;

        // Auto-save status tracking
        private DateTime lastAutoSaveTime_ = DateTime.MinValue;
        private int autoSaveCount_ = 0;

        // Delegate for camera events to prevent garbage collection
        private Toupcam.DelegateEventCallback eventCallback_;

        // Exposure system configuration
        private struct ExposureConfig
        {
            public uint MinExposureTime;
            public uint MaxExposureTime;
            public uint DefaultExposureTime;
            public ushort MinGain;
            public ushort MaxGain;
            public ushort DefaultGain;
            public ushort DefaultTarget;
        }

        private ExposureConfig exposureConfig_;

        public frmSettingCamera()
        {
            InitializeComponent();

            // Initialize the event callback delegate once and reuse it
            eventCallback_ = new Toupcam.DelegateEventCallback(DelegateOnEventCallback);

            // Initialize settings file path
            InitializeSettingsPath();

            // Initialize exposure controls properties
            InitializeDesignerExposureControls();

            // Add tooltips for better user experience
            InitializeTooltips();

            pictureBox1.Width = ClientRectangle.Right - pictureBox1.Left - button1.Top;
            pictureBox1.Height = ClientRectangle.Height - 2 * button1.Top;

            // Wire up all event handlers once
            trackBar5.ValueChanged += OnHueChanged;
            trackBar6.ValueChanged += OnSaturationChanged;
            trackBar7.ValueChanged += OnBrightnessChanged;
            trackBar8.ValueChanged += OnContrastChanged;
            trackBar9.ValueChanged += OnGammaChanged;
            button5.Click += OnResetColorSettings;
            button7.Click += OnResetExposureSettings;
            button9.Click += OnResetAdvancedOptions;
            button8.Click += OnResetWhiteBalance;
            trackBarBlackBalanceR.ValueChanged += OnBlackBalanceChanged;
            trackBarBlackBalanceG.ValueChanged += OnBlackBalanceChanged;
            trackBarBlackBalanceB.ValueChanged += OnBlackBalanceChanged;
            buttonResetBlackBalance.Click += OnResetBlackBalance;
            trackBar2.ValueChanged += OnTempTintChanged;
            trackBar3.ValueChanged += OnTempTintChanged;
            button3.Click += OnWhiteBalanceOnce;

            // new: handle still resolution selection auto-save
            if (comboBoxStill != null)
                comboBoxStill.SelectedIndexChanged += OnSelectStillResolution;
        }

        // ==================== TOOLTIP INITIALIZATION ====================

        private void InitializeTooltips()
        {
            try
            {
                ToolTip toolTip = new ToolTip();
                toolTip.AutoPopDelay = 5000;
                toolTip.InitialDelay = 500;
                toolTip.ReshowDelay = 200;
                toolTip.ShowAlways = true;

                // Set tooltips for Save/Load buttons
                toolTip.SetToolTip(buttonSaveSettings, 
                    "💾 Lưu tất cả settings hiện tại vào file\n" +
                    "• Bao gồm: Exposure, White Balance, Color, Black Balance, TEC, Độ phân giải hiển thị & lưu ảnh\n" +
                    "• File sẽ được lưu tại thư mục ứng dụng\n" +
                    "• Settings được lưu sẽ tự động load khi khởi động lại");

                toolTip.SetToolTip(buttonLoadSettings,
                    "📂 Load settings từ file đã lưu\n" +
                    "• Áp dụng tất cả settings từ file\n" +
                    "• Thay thế settings hiện tại\n" +
                    "• Cập nhật giao diện tương ứng");

                System.Diagnostics.Debug.WriteLine("✅ Tooltips initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error initializing tooltips: {ex.Message}");
            }
        }

        // ==================== SETTINGS SAVE/LOAD IMPLEMENTATION ====================

        private void InitializeSettingsPath()
        {
            // Get application directory path
            string appPath = Application.StartupPath;
            settingsFilePath_ = Path.Combine(appPath, SETTINGS_FILENAME);

            System.Diagnostics.Debug.WriteLine($"Settings file path: {settingsFilePath_}");
        }

        private CameraSettings GetDefaultSettings()
        {
            return new CameraSettings
            {
                // Exposure defaults
                AutoExposureEnabled = true,
                ExposureTime = 10000, // 10ms default
                AutoExposureTarget = 120,
                Gain = 100,

                // White Balance defaults
                Temperature = Toupcam.TEMP_DEF,
                Tint = Toupcam.TINT_DEF,

                // Color adjustment defaults
                Hue = Toupcam.HUE_DEF,
                Saturation = Toupcam.SATURATION_DEF,
                Brightness = Toupcam.BRIGHTNESS_DEF,
                Contrast = Toupcam.CONTRAST_DEF,
                Gamma = Toupcam.GAMMA_DEF,

                // Black Balance defaults
                BlackBalanceR = 0,
                BlackBalanceG = 0,
                BlackBalanceB = 0,

                // TEC defaults
                TECEnabled = false,
                TECTarget = 0,

                // Resolution defaults
                ResolutionIndex = 0,
                PixelFormatIndex = 0,
                StillResolutionIndex = 0
            };
        }

        private bool SaveCameraSettings()
        {
            if (cam_ == null)
                return false;

            try
            {
                var settings = CollectCurrentSettings();
                return WriteSettingsToFile(settings);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error saving settings: {ex.Message}");
                return false;
            }
        }

        private CameraSettings CollectCurrentSettings()
        {
            var settings = new CameraSettings();

            try
            {
                // Collect Exposure settings
                bool autoExpo;
                if (cam_.get_AutoExpoEnable(out autoExpo))
                    settings.AutoExposureEnabled = autoExpo;

                uint expTime;
                if (cam_.get_ExpoTime(out expTime))
                    settings.ExposureTime = expTime;

                ushort expTarget;
                if (cam_.get_AutoExpoTarget(out expTarget))
                    settings.AutoExposureTarget = expTarget;

                ushort gain;
                if (cam_.get_ExpoAGain(out gain))
                    settings.Gain = gain;

                // Collect White Balance settings
                if (!cam_.MonoMode)
                {
                    int temp, tint;
                    if (cam_.get_TempTint(out temp, out tint))
                    {
                        settings.Temperature = temp;
                        settings.Tint = tint;
                    }
                }

                // Collect Color adjustment settings
                int hue, saturation, brightness, contrast, gamma;
                if (cam_.get_Hue(out hue)) settings.Hue = hue;
                if (cam_.get_Saturation(out saturation)) settings.Saturation = saturation;
                if (cam_.get_Brightness(out brightness)) settings.Brightness = brightness;
                if (cam_.get_Contrast(out contrast)) settings.Contrast = contrast;
                if (cam_.get_Gamma(out gamma)) settings.Gamma = gamma;

                // Collect Black Balance settings
                ushort[] blackBalance = new ushort[3];
                if (cam_.get_BlackBalance(blackBalance))
                {
                    settings.BlackBalanceR = blackBalance[0];
                    settings.BlackBalanceG = blackBalance[1];
                    settings.BlackBalanceB = blackBalance[2];
                }

                // Collect TEC settings
                int tecMode;
                if (cam_.get_Option(eOPTION.OPTION_TEC, out tecMode))
                    settings.TECEnabled = (tecMode == 1);

                int tecTarget;
                if (cam_.get_Option(eOPTION.OPTION_TECTARGET, out tecTarget))
                    settings.TECTarget = tecTarget;

                // Collect Resolution and format settings
                uint eSize;
                if (cam_.get_eSize(out eSize))
                    settings.ResolutionIndex = eSize;

                settings.PixelFormatIndex = comboBox2.SelectedIndex;

                // new: still/snapshot resolution index
                settings.StillResolutionIndex = (uint)(comboBoxStill != null && comboBoxStill.SelectedIndex >= 0 ? comboBoxStill.SelectedIndex : 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error collecting settings: {ex.Message}");
            }

            return settings;
        }

        private bool WriteSettingsToFile(CameraSettings settings)
        {
            try
            {
                using (var writer = new StreamWriter(settingsFilePath_, false, Encoding.UTF8))
                {
                    writer.WriteLine("; Camera Settings File - Toupcam SDK Compatible");
                    writer.WriteLine("; Generated by Camera Control Demo Application");
                    writer.WriteLine($"; Created: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine();

                    // Exposure Settings Section
                    writer.WriteLine("[EXPOSURE]");
                    writer.WriteLine($"AutoExposureEnabled={settings.AutoExposureEnabled}");
                    writer.WriteLine($"ExposureTime={settings.ExposureTime}");
                    writer.WriteLine($"AutoExposureTarget={settings.AutoExposureTarget}");
                    writer.WriteLine($"Gain={settings.Gain}");
                    writer.WriteLine();

                    // White Balance Settings Section
                    writer.WriteLine("[WHITE_BALANCE]");
                    writer.WriteLine($"Temperature={settings.Temperature}");
                    writer.WriteLine($"Tint={settings.Tint}");
                    writer.WriteLine();

                    // Color Adjustment Settings Section
                    writer.WriteLine("[COLOR_ADJUSTMENT]");
                    writer.WriteLine($"Hue={settings.Hue}");
                    writer.WriteLine($"Saturation={settings.Saturation}");
                    writer.WriteLine($"Brightness={settings.Brightness}");
                    writer.WriteLine($"Contrast={settings.Contrast}");
                    writer.WriteLine($"Gamma={settings.Gamma}");
                    writer.WriteLine();

                    // Black Balance Settings Section
                    writer.WriteLine("[BLACK_BALANCE]");
                    writer.WriteLine($"Red={settings.BlackBalanceR}");
                    writer.WriteLine($"Green={settings.BlackBalanceG}");
                    writer.WriteLine($"Blue={settings.BlackBalanceB}");
                    writer.WriteLine();

                    // TEC Settings Section
                    writer.WriteLine("[TEC_CONTROL]");
                    writer.WriteLine($"TECEnabled={settings.TECEnabled}");
                    writer.WriteLine($"TECTarget={settings.TECTarget}");
                    writer.WriteLine();

                    // Resolution and Format Settings Section
                    writer.WriteLine("[RESOLUTION_FORMAT]");
                    writer.WriteLine($"ResolutionIndex={settings.ResolutionIndex}");
                    writer.WriteLine($"StillResolutionIndex={settings.StillResolutionIndex}");
                    writer.WriteLine($"PixelFormatIndex={settings.PixelFormatIndex}");
                }

                System.Diagnostics.Debug.WriteLine($"? Settings saved to: {settingsFilePath_}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error writing settings file: {ex.Message}");
                return false;
            }
        }

        private bool LoadCameraSettings()
        {
            try
            {
                CameraSettings settings;

                if (File.Exists(settingsFilePath_))
                {
                    settings = ReadSettingsFromFile();
                    System.Diagnostics.Debug.WriteLine($"? Settings loaded from: {settingsFilePath_}");
                }
                else
                {
                    settings = GetDefaultSettings();
                    System.Diagnostics.Debug.WriteLine("?? Settings file not found, using defaults");
                }

                return ApplySettingsToCamera(settings);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error loading settings: {ex.Message}");

                var defaultSettings = GetDefaultSettings();
                return ApplySettingsToCamera(defaultSettings);
            }
        }

        private CameraSettings ReadSettingsFromFile()
        {
            var settings = GetDefaultSettings();

            try
            {
                string currentSection = "";
                string[] lines = File.ReadAllLines(settingsFilePath_, Encoding.UTF8);

                foreach (string line in lines)
                {
                    string trimmedLine = line.Trim();

                    if (trimmedLine.StartsWith(";") || string.IsNullOrEmpty(trimmedLine))
                        continue;

                    if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                    {
                        currentSection = trimmedLine.ToUpper();
                        continue;
                    }

                    int equalIndex = trimmedLine.IndexOf('=');
                    if (equalIndex > 0)
                    {
                        string key = trimmedLine.Substring(0, equalIndex).Trim();
                        string value = trimmedLine.Substring(equalIndex + 1).Trim();

                        ParseSettingValue(ref settings, currentSection, key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error parsing settings file: {ex.Message}");
            }

            return settings;
        }

        private void ParseSettingValue(ref CameraSettings settings, string section, string key, string value)
        {
            try
            {
                switch (section)
                {
                    case "[EXPOSURE]":
                        switch (key)
                        {
                            case "AutoExposureEnabled":
                                settings.AutoExposureEnabled = bool.Parse(value);
                                break;
                            case "ExposureTime":
                                settings.ExposureTime = uint.Parse(value);
                                break;
                            case "AutoExposureTarget":
                                settings.AutoExposureTarget = ushort.Parse(value);
                                break;
                            case "Gain":
                                settings.Gain = ushort.Parse(value);
                                break;
                        }
                        break;

                    case "[WHITE_BALANCE]":
                        switch (key)
                        {
                            case "Temperature":
                                settings.Temperature = int.Parse(value);
                                break;
                            case "Tint":
                                settings.Tint = int.Parse(value);
                                break;
                        }
                        break;

                    case "[COLOR_ADJUSTMENT]":
                        switch (key)
                        {
                            case "Hue":
                                settings.Hue = int.Parse(value);
                                break;
                            case "Saturation":
                                settings.Saturation = int.Parse(value);
                                break;
                            case "Brightness":
                                settings.Brightness = int.Parse(value);
                                break;
                            case "Contrast":
                                settings.Contrast = int.Parse(value);
                                break;
                            case "Gamma":
                                settings.Gamma = int.Parse(value);
                                break;
                        }
                        break;

                    case "[BLACK_BALANCE]":
                        switch (key)
                        {
                            case "Red":
                                settings.BlackBalanceR = ushort.Parse(value);
                                break;
                            case "Green":
                                settings.BlackBalanceG = ushort.Parse(value);
                                break;
                            case "Blue":
                                settings.BlackBalanceB = ushort.Parse(value);
                                break;
                        }
                        break;

                    case "[TEC_CONTROL]":
                        switch (key)
                        {
                            case "TECEnabled":
                                settings.TECEnabled = bool.Parse(value);
                                break;
                            case "TECTarget":
                                settings.TECTarget = int.Parse(value);
                                break;
                        }
                        break;

                    case "[RESOLUTION_FORMAT]":
                        switch (key)
                        {
                            case "ResolutionIndex":
                                settings.ResolutionIndex = uint.Parse(value);
                                break;
                            case "PixelFormatIndex":
                                settings.PixelFormatIndex = int.Parse(value);
                                break;
                            case "StillResolutionIndex":
                                settings.StillResolutionIndex = uint.Parse(value);
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error parsing {section}.{key}={value}: {ex.Message}");
            }
        }

        private bool ApplySettingsToCamera(CameraSettings settings)
        {
            if (cam_ == null)
                return false;

            try
            {
                System.Diagnostics.Debug.WriteLine("?? Applying settings to camera...");

                isExposureInitializing_ = true;
                isBlackBalanceInitializing_ = true;

                cam_.put_AutoExpoEnable(settings.AutoExposureEnabled);
                checkBox1.Checked = settings.AutoExposureEnabled;

                if (!settings.AutoExposureEnabled)
                {
                    cam_.put_ExpoTime(settings.ExposureTime);
                    cam_.put_ExpoAGain(settings.Gain);
                }

                cam_.put_AutoExpoTarget(settings.AutoExposureTarget);

                if (!cam_.MonoMode)
                {
                    cam_.put_TempTint(settings.Temperature, settings.Tint);
                }

                cam_.put_Hue(settings.Hue);
                cam_.put_Saturation(settings.Saturation);
                cam_.put_Brightness(settings.Brightness);
                cam_.put_Contrast(settings.Contrast);
                cam_.put_Gamma(settings.Gamma);

                ushort[] blackBalance = { settings.BlackBalanceR, settings.BlackBalanceG, settings.BlackBalanceB };
                cam_.put_BlackBalance(blackBalance);

                cam_.put_Option(eOPTION.OPTION_TEC, settings.TECEnabled ? 1 : 0);
                if (settings.TECEnabled)
                {
                    cam_.put_Option(eOPTION.OPTION_TECTARGET, settings.TECTarget);
                }

                if (settings.ResolutionIndex < cam_.ResolutionNumber)
                {
                    cam_.put_eSize(settings.ResolutionIndex);
                }

                if (settings.PixelFormatIndex >= 0 && settings.PixelFormatIndex < comboBox2.Items.Count)
                {
                    comboBox2.SelectedIndex = settings.PixelFormatIndex;
                    cam_.put_Option(eOPTION.OPTION_PIXEL_FORMAT, piximapval_[settings.PixelFormatIndex]);
                }

                // set UI selection for still resolution
                if (comboBoxStill != null && comboBoxStill.Items.Count > 0)
                {
                    int idx = (int)Math.Min(settings.StillResolutionIndex, (uint)(comboBoxStill.Items.Count - 1));
                    comboBoxStill.SelectedIndex = idx;
                }

                isExposureInitializing_ = false;
                isBlackBalanceInitializing_ = false;

                UpdateUIFromSettings(settings);

                System.Diagnostics.Debug.WriteLine("? Settings applied to camera successfully");
                return true;
            }
            catch (Exception ex)
            {
                isExposureInitializing_ = false;
                isBlackBalanceInitializing_ = false;

                System.Diagnostics.Debug.WriteLine($"? Error applying settings to camera: {ex.Message}");
                return false;
            }
        }

        private void UpdateUIFromSettings(CameraSettings settings)
        {
            try
            {
                // Update Exposure UI
                UpdateExposureControlsMode(settings.AutoExposureEnabled);
                if (trackBarExposureTarget.Value != settings.AutoExposureTarget)
                    trackBarExposureTarget.Value = settings.AutoExposureTarget;

                // Update trackbars and labels for all settings
                RefreshExposureDisplay();
                if (!cam_.MonoMode) OnEventTempTint();
                RefreshBlackBalanceDisplay();
                InitColorAdjustments();

                // Update Resolution combobox (preview)
                uint currentSize;
                if (cam_.get_eSize(out currentSize) && comboBox1.Items.Count > currentSize)
                {
                    comboBox1.SelectedIndex = (int)currentSize;
                }

                // Update Still combobox
                if (comboBoxStill != null && comboBoxStill.Items.Count > 0)
                {
                    int idx = (int)Math.Min(settings.StillResolutionIndex, (uint)(comboBoxStill.Items.Count - 1));
                    if (comboBoxStill.SelectedIndex != idx)
                        comboBoxStill.SelectedIndex = idx;
                }

                System.Diagnostics.Debug.WriteLine("? UI updated from settings");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error updating UI from settings: {ex.Message}");
            }
        }

        // ==================== AUTO-SAVE HELPER ====================

        private void AutoSaveSettings()
        {
            // Auto-save settings when any change is made (with throttling)
            if (cam_ != null && !isExposureInitializing_ && !isBlackBalanceInitializing_)
            {
                try
                {
                    // Use a timer to throttle auto-save (avoid too frequent saves)
                    if (autoSaveTimer_ == null)
                    {
                        autoSaveTimer_ = new System.Windows.Forms.Timer();
                        autoSaveTimer_.Interval = 2000; // 2 seconds delay
                        autoSaveTimer_.Tick += (s, e) =>
                        {
                            if (SaveCameraSettings())
                            {
                                lastAutoSaveTime_ = DateTime.Now;
                                autoSaveCount_++;
                                System.Diagnostics.Debug.WriteLine($"🔄 Auto-save #{autoSaveCount_} completed at {lastAutoSaveTime_:HH:mm:ss}");
                                
                                // Update Save button text temporarily to show auto-save status
                                UpdateSaveButtonStatus("Auto-saved ✅");
                            }
                            autoSaveTimer_.Stop();
                        };
                    }

                    autoSaveTimer_.Stop();
                    autoSaveTimer_.Start();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error in auto-save: {ex.Message}");
                }
            }
        }

        private void UpdateSaveButtonStatus(string statusText)
        {
            if (buttonSaveSettings != null && buttonSaveSettings.IsHandleCreated)
            {
                try
                {
                    buttonSaveSettings.Invoke((Action)(() =>
                    {
                        string originalText = buttonSaveSettings.Text;
                        buttonSaveSettings.Text = statusText;
                        
                        // Reset to original text after 2 seconds
                        System.Windows.Forms.Timer resetTimer = new System.Windows.Forms.Timer();
                        resetTimer.Interval = 2000;
                        resetTimer.Tick += (s, e) =>
                        {
                            if (buttonSaveSettings != null && !buttonSaveSettings.IsDisposed)
                                buttonSaveSettings.Text = "💾 Save Settings";
                            resetTimer.Stop();
                            resetTimer.Dispose();
                        };
                        resetTimer.Start();
                    }));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error updating save button status: {ex.Message}");
                }
            }
        }

        // ==================== SAVE/LOAD EVENT HANDLERS ====================

        private void OnSaveSettings(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi lưu settings.", "Camera chưa kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Temporarily disable button to prevent multiple clicks
                if (sender is Button saveBtn)
                {
                    saveBtn.Enabled = false;
                    saveBtn.Text = "💾 Saving...";
                }

                if (SaveCameraSettings())
                {
                    MessageBox.Show($"✅ Settings đã được lưu thành công!\n\n" +
                        $"📁 File: {SETTINGS_FILENAME}\n" +
                        $"📂 Thư mục: {Application.StartupPath}\n" +
                        $"⏰ Thời gian: {DateTime.Now:HH:mm:ss dd/MM/yyyy}\n\n" +
                        $"💡 Settings sẽ tự động được load khi khởi động lại ứng dụng.",
                        "💾 Save Settings Thành Công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    System.Diagnostics.Debug.WriteLine($"✅ Manual save completed successfully at {DateTime.Now}");
                }
                else
                {
                    MessageBox.Show("❌ Có lỗi xảy ra khi lưu settings. Vui lòng thử lại.\n\n" +
                        "💡 Kiểm tra:\n" +
                        "• Quyền ghi file trong thư mục ứng dụng\n" +
                        "• Dung lượng ổ đĩa còn trống\n" +
                        "• Camera đang kết nối bình thường",
                        "❌ Lỗi Save Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi lưu settings:\n\n{ex.Message}\n\n" +
                    $"📋 Chi tiết lỗi đã được ghi vào Debug log.",
                    "❌ Lỗi Save Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                System.Diagnostics.Debug.WriteLine($"❌ Error in manual save: {ex}");
            }
            finally
            {
                // Re-enable button
                if (sender is Button saveBtn)
                {
                    saveBtn.Enabled = true;
                    saveBtn.Text = "💾 Save Settings";
                }
            }
        }

        private void OnLoadSettings(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi load settings.", "Camera chưa kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string settingsInfo = "";
                if (File.Exists(settingsFilePath_))
                {
                    var fileInfo = new FileInfo(settingsFilePath_);
                    settingsInfo = $"\n\n📁 File: {SETTINGS_FILENAME}\n" +
                                   $"📅 Ngày tạo: {fileInfo.CreationTime:dd/MM/yyyy HH:mm:ss}\n" +
                                   $"🔄 Cập nhật lần cuối: {fileInfo.LastWriteTime:dd/MM/yyyy HH:mm:ss}\n" +
                                   $"📏 Kích thước: {fileInfo.Length} bytes";
                }
                else
                {
                    settingsInfo = "\n\n❗ File settings không tồn tại, sẽ sử dụng settings mặc định.";
                }

                DialogResult result = MessageBox.Show(
                    $"🔄 Load settings từ file?{settingsInfo}\n\n" +
                    "⚠️ Lưu ý:\n" +
                    "• Tất cả settings hiện tại sẽ bị thay thế\n" +
                    "• Camera sẽ được cấu hình lại theo file settings\n" +
                    "• Quá trình có thể mất vài giây\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "🔄 Load Settings",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Temporarily disable button to prevent multiple clicks
                    if (sender is Button loadButton)
                    {
                        loadButton.Enabled = false;
                        loadButton.Text = "📂 Loading...";
                    }

                    if (LoadCameraSettings())
                    {
                        MessageBox.Show("✅ Settings đã được load và áp dụng thành công!\n\n" +
                            "🎯 Camera đã được cấu hình theo file settings.\n" +
                            "📊 Tất cả thông số đã được cập nhật.\n" +
                            "🔄 Giao diện đã được đồng bộ hóa.",
                            "✅ Load Settings Thành Công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        System.Diagnostics.Debug.WriteLine($"✅ Manual load completed successfully at {DateTime.Now}");
                    }
                    else
                    {
                        MessageBox.Show("⚠️ Có lỗi xảy ra khi load settings. Settings mặc định đã được áp dụng.\n\n" +
                            "💡 Nguyên nhân có thể:\n" +
                            "• File settings bị hỏng hoặc không đúng định dạng\n" +
                            "• Camera không hỗ trợ một số settings trong file\n" +
                            "• Kết nối camera bị gián đoạn\n\n" +
                            "🔧 Giải pháp: Hãy thử lưu settings mới để tạo file chuẩn.",
                            "⚠️ Load Settings Có Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // Re-enable button
                    if (sender is Button loadButton2)
                    {
                        loadButton2.Enabled = true;
                        loadButton2.Text = "📂 Load Settings";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi load settings:\n\n{ex.Message}\n\n" +
                    $"📋 Chi tiết lỗi đã được ghi vào Debug log.",
                    "❌ Lỗi Load Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                System.Diagnostics.Debug.WriteLine($"❌ Error in manual load: {ex}");

                // Re-enable button in case of error
                if (sender is Button loadButton3)
                {
                    loadButton3.Enabled = true;
                    loadButton3.Text = "📂 Load Settings";
                }
            }
        }

        private void InitializeDesignerExposureControls()
        {
            trackBarExposureTarget.Enabled = false;
            trackBarGain.Enabled = false;

            labelExposureTarget.Text = "Auto Exposure Target = 120 (47.5%)";
            labelGain.Text = "Gain = 100% (1.0x)";
            labelExposureStatus.Text = "Mode: Auto Exposure\nStatus: Ready";

            labelExposureTarget.ForeColor = Color.DarkGreen;
            labelGain.ForeColor = Color.DarkBlue;
            labelExposureStatus.ForeColor = Color.Gray;

            InitializeBlackBalanceControls();
        }

        private void InitializeExposureSystem()
        {
            if (cam_ == null) return;
            isExposureInitializing_ = true;

            try
            {
                LoadExposureConfiguration();
                SetupTrackbarRanges();
                ConfigureDefaultSettings();
                RefreshExposureDisplay();
            }
            finally
            {
                isExposureInitializing_ = false;
            }
        }

        private void LoadExposureConfiguration()
        {
            uint minTime, maxTime, defTime;
            if (cam_.get_ExpTimeRange(out minTime, out maxTime, out defTime))
            {
                exposureConfig_.MinExposureTime = minTime;
                exposureConfig_.MaxExposureTime = Math.Min(maxTime, 5000000U);
                exposureConfig_.DefaultExposureTime = defTime;
            }

            ushort minGain, maxGain, defGain;
            if (cam_.get_ExpoAGainRange(out minGain, out maxGain, out defGain))
            {
                exposureConfig_.MinGain = minGain;
                exposureConfig_.MaxGain = Math.Min(maxGain, (ushort)1000);
                exposureConfig_.DefaultGain = defGain;
            }

            exposureConfig_.DefaultTarget = 120;
        }

        private void SetupTrackbarRanges()
        {
            trackBar1.SetRange((int)exposureConfig_.MinExposureTime, (int)exposureConfig_.MaxExposureTime);
            trackBarGain.SetRange(exposureConfig_.MinGain, exposureConfig_.MaxGain);
            trackBarExposureTarget.SetRange(16, 235);
        }

        private void ConfigureDefaultSettings()
        {
            cam_.put_AutoExpoTarget(exposureConfig_.DefaultTarget);
            cam_.put_ExpoAGain(exposureConfig_.DefaultGain);

            uint autoMaxTime = Math.Min(exposureConfig_.MaxExposureTime, 1000000U);
            uint autoMinTime = Math.Max(exposureConfig_.MinExposureTime, 100U);
            ushort autoMaxGain = Math.Min(exposureConfig_.MaxGain, (ushort)800);
            ushort autoMinGain = exposureConfig_.MinGain;

            cam_.put_AutoExpoRange(autoMaxTime, autoMinTime, autoMaxGain, autoMinGain);

            trackBarExposureTarget.Value = exposureConfig_.DefaultTarget;
            trackBarGain.Value = exposureConfig_.DefaultGain;
        }

        private void RefreshExposureDisplay()
        {
            if (cam_ == null) return;

            try
            {
                uint currentExposure = 0;
                if (cam_.get_ExpoTime(out currentExposure))
                {
                    string formattedTime = FormatExposureTime(currentExposure);
                    label1.Text = $"Exposure Time = {formattedTime}";

                    if (!checkBox1.Checked)
                    {
                        int clampedValue = Math.Min(trackBar1.Maximum, Math.Max(trackBar1.Minimum, (int)currentExposure));
                        if (trackBar1.Value != clampedValue)
                            trackBar1.Value = clampedValue;
                    }
                }

                ushort currentGain = 0;
                if (cam_.get_ExpoAGain(out currentGain))
                {
                    double gainMultiplier = currentGain / 100.0;
                    labelGain.Text = $"Gain = {currentGain}% ({gainMultiplier:F1}x)";

                    if (!checkBox1.Checked)
                    {
                        int clampedValue = Math.Min(trackBarGain.Maximum, Math.Max(trackBarGain.Minimum, currentGain));
                        if (trackBarGain.Value != clampedValue)
                            trackBarGain.Value = clampedValue;
                    }
                }

                ushort currentTarget = 0;
                if (cam_.get_AutoExpoTarget(out currentTarget))
                {
                    double targetPercent = ((currentTarget - 16.0) / (235.0 - 16.0)) * 100.0;
                    labelExposureTarget.Text = $"Auto Exposure Target = {currentTarget} ({targetPercent:F1}%)";

                    if (trackBarExposureTarget.Value != currentTarget)
                        trackBarExposureTarget.Value = currentTarget;
                }

                UpdateExposureStatus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing exposure display: {ex.Message}");
            }
        }

        private void UpdateExposureControlsMode(bool autoMode)
        {
            if (autoMode)
            {
                trackBar1.Enabled = false;
                trackBarExposureTarget.Enabled = true;
                trackBarGain.Enabled = false;

                labelExposureTarget.ForeColor = Color.DarkGreen;
                labelGain.ForeColor = Color.Gray;
            }
            else
            {
                trackBar1.Enabled = true;
                trackBarExposureTarget.Enabled = false;
                trackBarGain.Enabled = true;

                labelExposureTarget.ForeColor = Color.Gray;
                labelGain.ForeColor = Color.DarkBlue;
            }

            UpdateExposureStatus();
        }

        private void UpdateExposureStatus()
        {
            if (cam_ == null) return;

            try
            {
                bool isAuto = checkBox1.Checked;
                string statusText;
                Color statusColor;

                if (isAuto)
                {
                    int convergence = 0;
                    if (cam_.get_Option(eOPTION.OPTION_AUTOEXPO_CONV, out convergence))
                    {
                        switch (convergence)
                        {
                            case 1:
                                statusText = "Mode: Auto Exposure\nStatus: Converged ✓";
                                statusColor = Color.DarkGreen;
                                break;
                            case 0:
                                statusText = "Mode: Auto Exposure\nStatus: Adjusting ⚙";
                                statusColor = Color.Orange;
                                break;
                            case -1:
                                statusText = "Mode: Auto Exposure\nStatus: Calculating ⏳";
                                statusColor = Color.Blue;
                                break;
                            default:
                                statusText = "Mode: Auto Exposure\nStatus: Unknown";
                                statusColor = Color.Gray;
                                break;
                        }
                    }
                    else
                    {
                        statusText = "Mode: Auto Exposure\nStatus: Active";
                        statusColor = Color.DarkGreen;
                    }
                }
                else
                {
                    statusText = "Mode: Manual Exposure\nStatus: User Control";
                    statusColor = Color.DarkBlue;
                }

                labelExposureStatus.Text = statusText;
                labelExposureStatus.ForeColor = statusColor;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating exposure status: {ex.Message}");
            }
        }

        private string FormatExposureTime(uint microseconds)
        {
            if (microseconds >= 1000000)
            {
                return $"{microseconds / 1000000.0:F2}s";
            }
            else if (microseconds >= 1000)
            {
                return $"{microseconds / 1000.0:F1}ms";
            }
            else
            {
                return $"{microseconds}μs";
            }
        }

        private void InitWhiteBalanceSettings()
        {
            if (cam_ == null) return;

            trackBar2.SetRange(Toupcam.TEMP_MIN, Toupcam.TEMP_MAX);
            trackBar2.Value = Toupcam.TEMP_DEF;

            trackBar3.SetRange(Toupcam.TINT_MIN, Toupcam.TINT_MAX);
            trackBar3.Value = Toupcam.TINT_DEF;

            label2.Text = $"Temperature = {Toupcam.TEMP_DEF}K";
            label3.Text = $"Tint = {Toupcam.TINT_DEF}";

            if (!cam_.MonoMode)
            {
                int currentTemp, currentTint;
                if (cam_.get_TempTint(out currentTemp, out currentTint))
                {
                    trackBar2.Value = currentTemp;
                    trackBar3.Value = currentTint;
                    label2.Text = $"Temperature = {currentTemp}K";
                    label3.Text = $"Tint = {currentTint}";
                }
            }
        }

        private void InitColorAdjustments()
        {
            if (cam_ == null) return;

            try
            {
                System.Diagnostics.Debug.WriteLine("🎨 Initializing color adjustment controls...");
                
                // Set default track bar ranges just in case (should already be set in Form1_Load)
                trackBar5.SetRange(Toupcam.HUE_MIN, Toupcam.HUE_MAX);
                trackBar6.SetRange(Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX);
                trackBar7.SetRange(Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX);
                trackBar8.SetRange(Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX);
                trackBar9.SetRange(Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX);

                // Temporarily disable event handlers during initialization
                bool wasInitializing = isExposureInitializing_;
                isExposureInitializing_ = true;

                try
                {
                    // Get current values from camera and update UI
                    int hue = 0;
                    if (cam_.get_Hue(out hue))
                    {
                        trackBar5.Value = Math.Max(trackBar5.Minimum, Math.Min(trackBar5.Maximum, hue));
                        label6.Text = $"Hue = {hue}";
                        label6.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ Could not get Hue value from camera");
                    }

                    int saturation = 0;
                    if (cam_.get_Saturation(out saturation))
                    {
                        trackBar6.Value = Math.Max(trackBar6.Minimum, Math.Min(trackBar6.Maximum, saturation));
                        label7.Text = $"Saturation = {saturation}";
                        label7.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ Could not get Saturation value from camera");
                    }

                    int brightness = 0;
                    if (cam_.get_Brightness(out brightness))
                    {
                        trackBar7.Value = Math.Max(trackBar7.Minimum, Math.Min(trackBar7.Maximum, brightness));
                        label8.Text = $"Brightness = {brightness}";
                        label8.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ Could not get Brightness value from camera");
                    }

                    int contrast = 0;
                    if (cam_.get_Contrast(out contrast))
                    {
                        trackBar8.Value = Math.Max(trackBar8.Minimum, Math.Min(trackBar8.Maximum, contrast));
                        label9.Text = $"Contrast = {contrast}";
                        label9.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ Could not get Contrast value from camera");
                    }

                    int gamma = 0;
                    if (cam_.get_Gamma(out gamma))
                    {
                        trackBar9.Value = Math.Max(trackBar9.Minimum, Math.Min(trackBar9.Maximum, gamma));
                        label10.Text = $"Gamma = {gamma}";
                        label10.ForeColor = Color.DarkBlue;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ Could not get Gamma value from camera");
                    }
                    
                    System.Diagnostics.Debug.WriteLine("✅ Color adjustments initialized successfully");
                }
                finally
                {
                    // Restore initializing state
                    isExposureInitializing_ = wasInitializing;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error initializing color adjustments: {ex.Message}");
            }
        }

        private void InitTecTargetRange()
        {
            int tecRange = 0;
            if (cam_.get_Option(eOPTION.OPTION_TECTARGET_RANGE, out tecRange))
                trackBar4.SetRange((short)(tecRange & 0xffff), (short)((tecRange >> 16) & 0xffff));
        }

        // ==================== BLACK BALANCE CONTROLS INITIALIZATION ====================

        /// <summary>
        /// Initialize Black Balance controls with proper ranges and default values
        /// </summary>
        private void InitializeBlackBalanceControls()
        {
            // Set initial state - disabled until camera connects
            trackBarBlackBalanceR.Enabled = false;
            trackBarBlackBalanceG.Enabled = false;
            trackBarBlackBalanceB.Enabled = false;
            buttonResetBlackBalance.Enabled = false;

            // Set trackbar ranges (0-1023 for full range)
            trackBarBlackBalanceR.SetRange(0, 1023);
            trackBarBlackBalanceG.SetRange(0, 1023);
            trackBarBlackBalanceB.SetRange(0, 1023);

            // Set default values
            trackBarBlackBalanceR.Value = 0;
            trackBarBlackBalanceG.Value = 0;
            trackBarBlackBalanceB.Value = 0;

            // Initialize labels with color coding
            labelBlackBalanceR.Text = "Red = 0";
            labelBlackBalanceG.Text = "Green = 0";
            labelBlackBalanceB.Text = "Blue = 0";

            // Set label colors for better visual identification
            labelBlackBalanceR.ForeColor = Color.Red;
            labelBlackBalanceG.ForeColor = Color.Green;
            labelBlackBalanceB.ForeColor = Color.Blue;

            // Initialize internal tracking
            currentBlackBalance_[0] = 0;
            currentBlackBalance_[1] = 0;
            currentBlackBalance_[2] = 0;

            System.Diagnostics.Debug.WriteLine("🔧 Black Balance controls initialized");
        }

        /// <summary>
        /// Initialize Black Balance system when camera is connected
        /// </summary>
        private void InitializeBlackBalanceSystem()
        {
            if (cam_ == null) return;
            
            System.Diagnostics.Debug.WriteLine("🔧 Initializing Black Balance system...");
            isBlackBalanceInitializing_ = true;

            try
            {
                // Enable controls
                trackBarBlackBalanceR.Enabled = true;
                trackBarBlackBalanceG.Enabled = true;
                trackBarBlackBalanceB.Enabled = true;
                buttonResetBlackBalance.Enabled = true;

                // Read current Black Balance values from camera
                RefreshBlackBalanceDisplay();

                System.Diagnostics.Debug.WriteLine("✅ Black Balance system initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error initializing Black Balance system: {ex.Message}");
            }
            finally
            {
                isBlackBalanceInitializing_ = false;
            }
        }

        /// <summary>
        /// Refresh Black Balance display from camera current values
        /// </summary>
        private void RefreshBlackBalanceDisplay()
        {
            if (cam_ == null) return;

            try
            {
                ushort[] blackValues = new ushort[3];
                if (cam_.get_BlackBalance(blackValues))
                {
                    // Store current values
                    currentBlackBalance_[0] = blackValues[0];
                    currentBlackBalance_[1] = blackValues[1];
                    currentBlackBalance_[2] = blackValues[2];

                    // Temporarily disable event handling to prevent loops
                    bool wasInitializing = isBlackBalanceInitializing_;
                    isBlackBalanceInitializing_ = true;

                    try
                    {
                        // Update trackbar values (clamp to range)
                        trackBarBlackBalanceR.Value = Math.Min(trackBarBlackBalanceR.Maximum, blackValues[0]);
                        trackBarBlackBalanceG.Value = Math.Min(trackBarBlackBalanceG.Maximum, blackValues[1]);
                        trackBarBlackBalanceB.Value = Math.Min(trackBarBlackBalanceB.Maximum, blackValues[2]);

                        // Update labels with current values
                        labelBlackBalanceR.Text = $"Red = {blackValues[0]}";
                        labelBlackBalanceG.Text = $"Green = {blackValues[1]}";
                        labelBlackBalanceB.Text = $"Blue = {blackValues[2]}";
                    }
                    finally
                    {
                        isBlackBalanceInitializing_ = wasInitializing;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to get Black Balance values from camera");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error refreshing Black Balance display: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle Black Balance value changes from trackbars
        /// </summary>
        private void OnBlackBalanceChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isBlackBalanceInitializing_)
                return;

            try
            {
                // Get new values from trackbars
                ushort[] newValues = new ushort[3];
                newValues[0] = (ushort)trackBarBlackBalanceR.Value;
                newValues[1] = (ushort)trackBarBlackBalanceG.Value;
                newValues[2] = (ushort)trackBarBlackBalanceB.Value;

                // Apply to camera
                if (cam_.put_BlackBalance(newValues))
                {
                    // Update internal tracking
                    currentBlackBalance_[0] = newValues[0];
                    currentBlackBalance_[1] = newValues[1];
                    currentBlackBalance_[2] = newValues[2];

                    // Update label displays
                    labelBlackBalanceR.Text = $"Red = {newValues[0]}";
                    labelBlackBalanceG.Text = $"Green = {newValues[1]}";
                    labelBlackBalanceB.Text = $"Blue = {newValues[2]}";

                    // Auto-save settings
                    AutoSaveSettings();

                    System.Diagnostics.Debug.WriteLine($"✅ Black Balance updated: R={newValues[0]}, G={newValues[1]}, B={newValues[2]}");
                }
                else
                {
                    // If setting failed, refresh display to show actual camera values
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Black Balance values");
                    RefreshBlackBalanceDisplay();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error setting Black Balance: {ex.Message}");
                
                // Try to refresh display to recover
                try
                {
                    RefreshBlackBalanceDisplay();
                }
                catch
                {
                    // Ignore secondary errors
                }
            }
        }

        /// <summary>
        /// Reset Black Balance to default values (0, 0, 0)
        /// </summary>
        private void OnResetBlackBalance(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Camera chưa được kết nối.", "Black Balance Reset", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    "🔄 Reset Black Balance về giá trị mặc định (0, 0, 0)?\n\n" +
                    "⚠️ Thao tác này sẽ:\n" +
                    "• Đặt tất cả giá trị Black Balance về 0\n" +
                    "• Áp dụng ngay lập tức cho camera\n" +
                    "• Lưu vào settings tự động\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "⚫ Reset Black Balance",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Set default values
                    ushort[] defaultValues = new ushort[3] { 0, 0, 0 };
                    
                    if (cam_.put_BlackBalance(defaultValues))
                    {
                        // Update UI controls
                        isBlackBalanceInitializing_ = true;
                        try
                        {
                            trackBarBlackBalanceR.Value = 0;
                            trackBarBlackBalanceG.Value = 0;
                            trackBarBlackBalanceB.Value = 0;
                            
                            labelBlackBalanceR.Text = "Red = 0";
                            labelBlackBalanceG.Text = "Green = 0";
                            labelBlackBalanceB.Text = "Blue = 0";
                        }
                        finally
                        {
                            isBlackBalanceInitializing_ = false;
                        }

                        // Update internal tracking
                        currentBlackBalance_[0] = 0;
                        currentBlackBalance_[1] = 0;
                        currentBlackBalance_[2] = 0;

                        // Auto-save settings
                        AutoSaveSettings();

                        MessageBox.Show("✅ Black Balance đã được reset về giá trị mặc định.", 
                            "Reset Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        System.Diagnostics.Debug.WriteLine("✅ Black Balance reset to default values successfully");
                    }
                    else
                    {
                        MessageBox.Show("❌ Không thể reset Black Balance. Vui lòng thử lại.", 
                            "Reset Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        
                        System.Diagnostics.Debug.WriteLine("❌ Failed to reset Black Balance values");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi khi reset Black Balance:\n\n{ex.Message}", 
                    "Lỗi Reset", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                System.Diagnostics.Debug.WriteLine($"❌ Error resetting Black Balance: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle EVENT_BLACK from camera - called when camera Black Balance changes
        /// </summary>
        private void OnEventBlack()
        {
            if (cam_ == null || isBlackBalanceInitializing_)
                return;

            try
            {
                System.Diagnostics.Debug.WriteLine("📡 Black Balance event received from camera");
                RefreshBlackBalanceDisplay();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnEventBlack: {ex.Message}");
            }
        }

        // ==================== REMAINING EVENT HANDLERS ====================
        
        // Placeholder methods for other controls - to be implemented as needed
        private void OnExpoValueChange(object sender, EventArgs e) { }
        private void OnExposureTargetChanged(object sender, EventArgs e) { }
        private void OnGainChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void OnTempTintChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_ || cam_.MonoMode)
                return;

            try
            {
                int temp = trackBar2.Value;
                int tint = trackBar3.Value;

                // Apply both temperature and tint in one API call for proper white balance
                if (cam_.put_TempTint(temp, tint))
                {
                    label2.Text = $"Temperature = {temp}K";
                    label3.Text = $"Tint = {tint}";
                    
                    // Auto-save the new settings
                    AutoSaveSettings();
                    
                    System.Diagnostics.Debug.WriteLine($"✓ White balance updated - Temp:{temp}K, Tint:{tint}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Temperature/Tint");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnTempTintChanged: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Handle Temperature and Tint change event from camera
        /// </summary>
        private void OnEventTempTint()
        {
            if (cam_ == null || cam_.MonoMode)
                return;

            int nTemp = 0, nTint = 0;
            if (cam_.get_TempTint(out nTemp, out nTint))
            {
                if (nTemp >= Toupcam.TEMP_MIN && nTemp <= Toupcam.TEMP_MAX)
                {
                    trackBar2.Value = nTemp;
                    label2.Text = $"Temperature = {nTemp}K";
                }

                if (nTint >= Toupcam.TINT_MIN && nTint <= Toupcam.TINT_MAX)
                {
                    trackBar3.Value = nTint;
                    label3.Text = $"Tint = {nTint}";
                }
            }
        }
        
        private void OnHueChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            try
            {
                int hue = trackBar5.Value;
                if (cam_.put_Hue(hue))
                {
                    label6.Text = $"Hue = {hue}";
                    AutoSaveSettings();
                    System.Diagnostics.Debug.WriteLine($"✓ Hue set to {hue}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Hue value");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnHueChanged: {ex.Message}");
            }
        }
        private void OnSaturationChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            try
            {
                int saturation = trackBar6.Value;
                if (cam_.put_Saturation(saturation))
                {
                    label7.Text = $"Saturation = {saturation}";
                    AutoSaveSettings();
                    System.Diagnostics.Debug.WriteLine($"✓ Saturation set to {saturation}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Saturation value");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnSaturationChanged: {ex.Message}");
            }
        }
        private void OnBrightnessChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            try
            {
                int brightness = trackBar7.Value;
                if (cam_.put_Brightness(brightness))
                {
                    label8.Text = $"Brightness = {brightness}";
                    AutoSaveSettings();
                    System.Diagnostics.Debug.WriteLine($"✓ Brightness set to {brightness}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Brightness value");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnBrightnessChanged: {ex.Message}");
            }
        }
        private void OnContrastChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            try
            {
                int contrast = trackBar8.Value;
                if (cam_.put_Contrast(contrast))
                {
                    label9.Text = $"Contrast = {contrast}";
                    AutoSaveSettings();
                    System.Diagnostics.Debug.WriteLine($"✓ Contrast set to {contrast}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Contrast value");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnContrastChanged: {ex.Message}");
            }
        }
        private void OnGammaChanged(object sender, EventArgs e)
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            try
            {
                int gamma = trackBar9.Value;
                if (cam_.put_Gamma(gamma))
                {
                    label10.Text = $"Gamma = {gamma}";
                    AutoSaveSettings();
                    System.Diagnostics.Debug.WriteLine($"✓ Gamma set to {gamma}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set Gamma value");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in OnGammaChanged: {ex.Message}");
            }
        }
        private void OnStartTEC(object sender, EventArgs e)
        {
            if (cam_ == null)
                return;

            try
            {
                int tecMode = 0;
                if (cam_.get_Option(eOPTION.OPTION_TEC, out tecMode))
                {
                    // Toggle TEC mode (0 = off, 1 = on)
                    int newMode = tecMode == 0 ? 1 : 0;
                    
                    // Apply the new TEC mode
                    if (cam_.put_Option(eOPTION.OPTION_TEC, newMode))
                    {
                        // Update the button text to reflect new state
                        button4.Text = newMode == 1 ? "TEC OFF" : "TEC ON";
                        
                        // Update trackbar enabled state
                        trackBar4.Enabled = newMode == 1;
                        
                        // If turning on TEC, get and display the current target temperature
                        if (newMode == 1)
                        {
                            int nTec;
                            if (cam_.get_Option(eOPTION.OPTION_TECTARGET, out nTec))
                            {
                                label5.Text = string.Format("TEC target = {0:#0.0}°C", ((double)nTec) / 10.0);
                            }
                        }
                        else
                        {
                            label5.Text = "TEC target = N/A";
                        }
                        
                        System.Diagnostics.Debug.WriteLine($"✅ TEC {(newMode == 1 ? "enabled" : "disabled")} successfully");
                        AutoSaveSettings();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error toggling TEC: {ex.Message}");
            }
        }
        private void OnSelectResolution(object sender, EventArgs e)
        {
            if (cam_ == null || isDeviceStarting_)
                return;

            int selectedIndex = comboBox1.SelectedIndex;
            if (selectedIndex < 0)
                return;

            try
            {
                // Stop the camera stream before changing resolution
                cam_.Stop();

                // Apply the new resolution
                if (cam_.put_eSize((uint)selectedIndex))
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Resolution changed to index {selectedIndex}");

                    // Get the new image size for the bitmap
                    int width = 0, height = 0;
                    if (cam_.get_Resolution((uint)selectedIndex, out width, out height))
                    {
                        // Clean up old bitmap
                        if (bmp_ != null)
                        {
                            bmp_.Dispose();
                            bmp_ = null;
                        }

                        // Create new bitmap with the new resolution
                        bmp_ = new Bitmap(width, height, PixelFormat.Format24bppRgb);

                        System.Diagnostics.Debug.WriteLine($"✅ Created new bitmap with resolution {width}x{height}");
                    }

                    // Auto-save settings
                    AutoSaveSettings();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to change resolution");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error changing resolution: {ex.Message}");
            }
            finally
            {
                try
                {
                    // Restart the camera stream
                    if (cam_ != null)
                    {
                        if (!cam_.StartPullModeWithCallback(eventCallback_))
                        {
                            MessageBox.Show("Failed to restart camera after changing resolution.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error restarting camera stream: {ex.Message}");
                }
            }
        }
        private void OnSelectPixelFormat(object sender, EventArgs e)
        {
            if (cam_ == null || isDeviceStarting_)
                return;
                
            int selectedIndex = comboBox2.SelectedIndex;
            if (selectedIndex < 0 || selectedIndex >= piximapval_.Length)
                return;

            try
            {
                int pixelFormat = piximapval_[selectedIndex];
                string formatName = Toupcam.PixelFormatName((ePIXELFORMAT)pixelFormat);
                
                // Apply the new pixel format
                if (cam_.put_Option(eOPTION.OPTION_PIXEL_FORMAT, pixelFormat))
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Pixel format changed to {formatName} (value: {pixelFormat})");
                    
                    // Stop and restart the camera to apply the new format
                    cam_.Stop();
                    
                    // Clean up old bitmap
                    if (bmp_ != null)
                    {
                        bmp_.Dispose();
                        bmp_ = null;
                    }
                    
                    // Get current size for the new bitmap
                    int width = 0, height = 0;
                    if (cam_.get_Size(out width, out height))
                    {
                        bmp_ = new Bitmap(width, height, PixelFormat.Format24bppRgb);
                    }
                    
                    // Restart the camera stream
                    cam_.StartPullModeWithCallback(eventCallback_);
                    
                    // Auto-save settings
                    AutoSaveSettings();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Failed to change pixel format to {formatName}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error changing pixel format: {ex.Message}");
            }
        }

        private void OnSelectStillResolution(object sender, EventArgs e)
        {
            // Just auto-save selection, used for Snap
            if (cam_ == null || isDeviceStarting_)
                return;

            AutoSaveSettings();
        }

        private void OnWhiteBalanceOnce(object sender, EventArgs e)
        {
            if (cam_ == null || cam_.MonoMode)
            {
                if (cam_ != null && cam_.MonoMode)
                    MessageBox.Show("White balance không khả dụng trên camera đơn sắc (monochrome).", 
                        "Auto White Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Show processing message
                button3.Text = "Đang xử lý...";
                button3.Enabled = false;
                
                // Apply auto white balance
                if (cam_.AwbOnce())
                {
                    System.Diagnostics.Debug.WriteLine("✅ Auto white balance applied successfully");
                    
                    // Get the new temperature and tint values
                    int temp = 0, tint = 0;
                    if (cam_.get_TempTint(out temp, out tint))
                    {
                        // Update trackbars and labels with new values
                        isExposureInitializing_ = true;
                        try
                        {
                            if (temp >= Toupcam.TEMP_MIN && temp <= Toupcam.TEMP_MAX)
                            {
                                trackBar2.Value = temp;
                                label2.Text = $"Temperature = {temp}K";
                            }
                            
                            if (tint >= Toupcam.TINT_MIN && tint <= Toupcam.TINT_MAX)
                            {
                                trackBar3.Value = tint;
                                label3.Text = $"Tint = {tint}";
                            }
                        }
                        finally
                        {
                            isExposureInitializing_ = false;
                        }
                        
                        // Auto-save settings
                        AutoSaveSettings();
                    }
                    
                    MessageBox.Show("White balance tự động đã được áp dụng thành công.", 
                        "Auto White Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Auto white balance failed");
                    MessageBox.Show("Không thể thực hiện white balance tự động. Hãy thử lại sau hoặc điều chỉnh thủ công.", 
                        "Auto White Balance", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error in auto white balance: {ex.Message}");
                MessageBox.Show($"Lỗi khi thực hiện white balance tự động:\n{ex.Message}", 
                    "Lỗi Auto White Balance", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button3.Text = "Auto WB";
                button3.Enabled = true;
            }
        }

        private void OnTecTargetChanged(object sender, EventArgs e)
        {
            if (cam_ == null)
                return;

            try
            {
                int targetValue = trackBar4.Value;
                
                // Set the TEC target temperature
                if (cam_.put_Option(eOPTION.OPTION_TECTARGET, targetValue))
                {
                    // Update the label with the new target temperature
                    label5.Text = string.Format("TEC target = {0:#0.0}°C", ((double)targetValue) / 10.0);
                    
                    System.Diagnostics.Debug.WriteLine($"✅ TEC target set to {((double)targetValue) / 10.0:F1}°C");
                    
                    // Auto-save settings
                    AutoSaveSettings();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Failed to set TEC target temperature");
                    
                    // Refresh the display with the actual value
                    int currentTarget = 0;
                    if (cam_.get_Option(eOPTION.OPTION_TECTARGET, out currentTarget))
                    {
                        trackBar4.Value = currentTarget;
                        label5.Text = string.Format("TEC target = {0:#0.0}°C", ((double)currentTarget) / 10.0);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error setting TEC target: {ex.Message}");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void OnResetAllButtonMouseDown(object sender, MouseEventArgs e)
        {
            if (cam_ == null)
                return;

            // Check if right mouse button was clicked
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    // Create context menu with reset options
                    ContextMenuStrip contextMenu = new ContextMenuStrip();
                    
                    // Add menu items for different reset options
                    ToolStripMenuItem resetColorItem = new ToolStripMenuItem("Reset Color Settings");
                    resetColorItem.Click += OnResetColorSettings;
                    
                    ToolStripMenuItem resetWhiteBalanceItem = new ToolStripMenuItem("Reset White Balance");
                    resetWhiteBalanceItem.Click += OnResetWhiteBalance;
                    resetWhiteBalanceItem.Enabled = !cam_.MonoMode; // Disable for mono cameras
                    
                    ToolStripMenuItem resetExposureItem = new ToolStripMenuItem("Reset Exposure Settings");
                    resetExposureItem.Click += OnResetExposureSettings;
                    
                    ToolStripMenuItem resetAdvancedItem = new ToolStripMenuItem("Reset Advanced Options");
                    resetAdvancedItem.Click += OnResetAdvancedOptions;
                    
                    ToolStripSeparator separator = new ToolStripSeparator();
                    
                    ToolStripMenuItem resetAllItem = new ToolStripMenuItem("Reset ALL Settings");
                    resetAllItem.Font = new Font(resetAllItem.Font, FontStyle.Bold);
                    resetAllItem.Click += (s, args) => 
                    {
                        if (MessageBox.Show(
                            "🔄 Reset TẤT CẢ các thông số về giá trị mặc định?\n\n" +
                            "⚠️ Các thay đổi của bạn sẽ bị mất và camera sẽ khởi động lại.\n\n" +
                            "❓ Bạn có muốn tiếp tục?",
                            "Reset ALL Settings",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            // Call all reset functions in sequence
                            OnResetExposureSettings(s, args);
                            if (!cam_.MonoMode) OnResetWhiteBalance(s, args);
                            OnResetColorSettings(s, args);
                            OnResetAdvancedOptions(s, args);
                            
                            MessageBox.Show("✅ Tất cả thông số đã được reset về mặc định.", 
                                "Reset Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    };
                    
                    // Add all items to context menu
                    contextMenu.Items.Add(resetColorItem);
                    contextMenu.Items.Add(resetWhiteBalanceItem);
                    contextMenu.Items.Add(resetExposureItem);
                    contextMenu.Items.Add(resetAdvancedItem);
                    contextMenu.Items.Add(separator);
                    contextMenu.Items.Add(resetAllItem);
                    
                    // Show the context menu
                    contextMenu.Show(button6, new Point(0, button6.Height));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error showing reset menu: {ex.Message}");
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                // Left click - show dialog to reset all
                try
                {
                    if (MessageBox.Show(
                        "🔄 Reset TẤT CẢ các thông số về giá trị mặc định?\n\n" +
                        "⚠️ Các thay đổi của bạn sẽ bị mất và camera sẽ khởi động lại.\n\n" +
                        "💡 Mẹo: Nhấp chuột phải để xem menu với các tùy chọn reset riêng biệt.\n\n" +
                        "❓ Bạn có muốn reset tất cả?",
                        "Reset ALL Settings",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        // Call all reset functions in sequence
                        OnResetExposureSettings(sender, e);
                        if (!cam_.MonoMode) OnResetWhiteBalance(sender, e);
                        OnResetColorSettings(sender, e);
                        OnResetAdvancedOptions(sender, e);
                        
                        MessageBox.Show("✅ Tất cả thông số đã được reset về mặc định.", 
                            "Reset Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error in reset all operation: {ex.Message}");
                    MessageBox.Show($"Lỗi khi reset tất cả thông số:\n{ex.Message}", 
                        "Lỗi Reset All", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void startDevice(string camId)
        {
            cam_ = Toupcam.Open(camId);
            if (cam_ != null)
            {
                isDeviceStarting_ = true;
                try
                {
                    checkBox1.Enabled = true;
                    comboBox1.Enabled = true;
                    comboBox2.Enabled = true;
                    button2.Enabled = true;

                    // Enable Save/Load Settings buttons when camera is connected
                    buttonSaveSettings.Enabled = true;
                    buttonLoadSettings.Enabled = true;

                    InitializeExposureSystem();
                    InitializeBlackBalanceSystem();

                    if (cam_.MonoMode)
                    {
                        trackBar2.Enabled = false;
                        trackBar3.Enabled = false;
                        button3.Enabled = false;
                        trackBar5.Enabled = false;
                        trackBar6.Enabled = false;
                    }
                    else
                    {
                        trackBar2.Enabled = true;
                        trackBar3.Enabled = true;
                        button3.Enabled = true;

                        InitWhiteBalanceSettings();
                        OnEventTempTint();

                        trackBar5.Enabled = true;
                        trackBar6.Enabled = true;
                    }

                    trackBar7.Enabled = true;
                    trackBar8.Enabled = true;
                    trackBar9.Enabled = true;
                    button5.Enabled = true;
                    button6.Enabled = true;
                    button7.Enabled = true;
                    button8.Enabled = true;
                    button9.Enabled = true;

                    InitColorAdjustments();

                    int tecMode = 0;
                    if (cam_.get_Option(eOPTION.OPTION_TEC, out tecMode))
                    {
                        button4.Enabled = true;
                        if (tecMode == 1)
                        {
                            button4.Text = "TEC OFF";
                            trackBar4.Enabled = true;
                            int nTec;
                            cam_.get_Option(eOPTION.OPTION_TECTARGET, out nTec);
                            label5.Text = string.Format("TEC target = {0:#0.0}", ((double)nTec) / 10.0);
                        }
                        else
                        {
                            button4.Text = "TEC ON";
                            trackBar4.Enabled = false;
                        }
                    }
                    InitTecTargetRange();

                    uint resnum = cam_.ResolutionNumber;
                    uint eSize = 0;
                    if (cam_.get_eSize(out eSize))
                    {
                        // preview/video resolutions
                        comboBox1.Items.Clear();
                        for (uint i = 0; i < resnum; ++i)
                        {
                            int w = 0, h = 0;
                            if (cam_.get_Resolution(i, out w, out h))
                                comboBox1.Items.Add(w.ToString() + "*" + h.ToString());
                        }

                        // still/snapshot resolutions
                        comboBoxStill.Items.Clear();
                        uint stillNum = cam_.StillResolutionNumber;
                        for (uint i = 0; i < stillNum; ++i)
                        {
                            int w = 0, h = 0;
                            if (cam_.get_StillResolution(i, out w, out h))
                                comboBoxStill.Items.Add($"Still {w}*{h}");
                        }
                        if (comboBoxStill.Items.Count == 0)
                        {
                            // fallback to preview list when device has no separated still resolutions
                            for (uint i = 0; i < resnum; ++i)
                            {
                                if (i >= comboBoxStill.Items.Count)
                                {
                                    int w = 0, h = 0;
                                    if (cam_.get_Resolution(i, out w, out h))
                                        comboBoxStill.Items.Add($"{w}*{h}");
                                }
                            }
                        }
                        
                        int pixelFormatnum;
                        cam_.get_PixelFormatSupport(-1, out pixelFormatnum);
                        comboBox2.Items.Clear();
                        for (sbyte i = 0; i < pixelFormatnum; ++i)
                        {
                            int pixelFormatval;
                            cam_.get_PixelFormatSupport(i, out pixelFormatval);
                            piximapval_[i] = pixelFormatval;
                            comboBox2.Items.Add(Toupcam.PixelFormatName((ePIXELFORMAT)pixelFormatval));
                        }
                        
                        // Load settings first, which might set the resolution and pixel format
                        LoadCameraSettings();

                        // If LoadCameraSettings doesn't set the index (e.g., first run), set it here.
                        if (comboBox1.SelectedIndex == -1)
                        {
                            comboBox1.SelectedIndex = (int)eSize;
                        }
                        if (comboBox2.SelectedIndex == -1)
                        {
                             comboBox2.SelectedIndex = 0;
                        }
                        if (comboBoxStill.SelectedIndex == -1 && comboBoxStill.Items.Count > 0)
                        {
                            comboBoxStill.SelectedIndex = 0;
                        }

                        int width = 0, height = 0;
                        if (cam_.get_Size(out width, out height))
                        {
                            bmp_ = new Bitmap(width, height, PixelFormat.Format24bppRgb);
                            if (!cam_.StartPullModeWithCallback(eventCallback_))
                            {
                                MessageBox.Show("Failed to start camera.");
                            }
                            else
                            {
                                bool autoexpo = true;
                                cam_.get_AutoExpoEnable(out autoexpo);
                                checkBox1.Checked = autoexpo;
                                UpdateExposureControlsMode(autoexpo);
                            }
                        }
                    }

                    timer1.Start();
                }
                finally
                {
                    isDeviceStarting_ = false;
                }
            }
        }

        private void OnStart(object sender, EventArgs e)
        {
            if (cam_ != null)
                OnClose();
            else
            {
                Toupcam.DeviceV2[] arr = Toupcam.EnumV2();
                if (arr.Length <= 0)
                    MessageBox.Show("No camera found.");
                else if (1 == arr.Length)
                    startDevice(arr[0].id);
                else
                {
                    ContextMenuStrip ctxmenu = new ContextMenuStrip();
                    ctxmenu.ItemClicked += (nsender, ne) =>
                    {
                        startDevice((string)(ne.ClickedItem.Tag));
                    };
                    for (int i = 0; i < arr.Length; ++i)
                        ctxmenu.Items.Add(arr[i].displayname).Tag = arr[i].id;
                    ctxmenu.Show(button1, 0, 0);
                }

                if (cam_ != null)
                    button1.Text = "Stop";
            }
        }

        private void OnSnap(object sender, EventArgs e)
        {
            if (cam_ != null)
            {
                try
                {
                    if (cam_.StillResolutionNumber <= 0)
                    {
                        // device does not support still resolution list, save current preview frame
                        bmp_?.Save(string.Format("demowinformcs_{0}.jpg", ++count_), ImageFormat.Jpeg);
                    }
                    else
                    {
                        int idx = comboBoxStill.SelectedIndex;
                        if (idx < 0 || idx >= comboBoxStill.Items.Count)
                            idx = 0;
                        cam_.Snap((uint)idx);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            trackBar1.Enabled = false;
            trackBar2.Enabled = false;
            trackBar3.Enabled = false;
            trackBar4.Enabled = false;
            checkBox1.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;

            // Initialize Save/Load buttons
            buttonSaveSettings.Enabled = false;
            buttonLoadSettings.Enabled = false;

            trackBar5.Enabled = false;
            trackBar6.Enabled = false;
            trackBar7.Enabled = false;
            trackBar8.Enabled = false;
            trackBar9.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;

            trackBar5.SetRange(Toupcam.HUE_MIN, Toupcam.HUE_MAX);
            trackBar5.Value = Toupcam.HUE_DEF;

            trackBar6.SetRange(Toupcam.SATURATION_MIN, Toupcam.SATURATION_MAX);
            trackBar6.Value = Toupcam.SATURATION_DEF;

            trackBar7.SetRange(Toupcam.BRIGHTNESS_MIN, Toupcam.BRIGHTNESS_MAX);
            trackBar7.Value = Toupcam.BRIGHTNESS_DEF;

            trackBar8.SetRange(Toupcam.CONTRAST_MIN, Toupcam.CONTRAST_MAX);
            trackBar8.Value = Toupcam.CONTRAST_DEF;

            trackBar9.SetRange(Toupcam.GAMMA_MIN, Toupcam.GAMMA_MAX);
            trackBar9.Value = Toupcam.GAMMA_DEF;

            trackBar2.SetRange(Toupcam.TEMP_MIN, Toupcam.TEMP_MAX);
            trackBar2.Value = Toupcam.TEMP_DEF;

            trackBar3.SetRange(Toupcam.TINT_MIN, Toupcam.TINT_MAX);
            trackBar3.Value = Toupcam.TINT_DEF;

            label1.Text = "Exposure Time = 0μs";
            label2.Text = $"Temperature = {Toupcam.TEMP_DEF}K";
            label3.Text = $"Tint = {Toupcam.TINT_DEF}";
            label5.Text = "TEC Target = N/A";
            label6.Text = $"Hue = {Toupcam.HUE_DEF}";
            label7.Text = $"Saturation = {Toupcam.SATURATION_DEF}";
            label8.Text = $"Brightness = {Toupcam.BRIGHTNESS_DEF}";
            label9.Text = $"Contrast = {Toupcam.CONTRAST_DEF}";
            label10.Text = $"Gamma = {Toupcam.GAMMA_DEF}";

            Toupcam.GigeEnable(null);
        }

        private void Form_SizeChanged(object sender, EventArgs e)
        {
            pictureBox1.Width = ClientRectangle.Right - pictureBox1.Left - button1.Top;
            pictureBox1.Height = ClientRectangle.Height - 2 * button1.Top;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (bmp_ != null)
            {
                g.DrawImage(bmp_, pictureBox1.ClientRectangle);
                g.DrawString(label4.Text, this.Font, SystemBrushes.ControlText, 0, 0);
            }
        }

        private void OnTimer1(object sender, EventArgs e)
        {
            if (cam_ != null)
            {
                try
                {
                    uint nFrame = 0, nTime = 0, nTotalFrame = 0;
                    short nTec = 0;

                    if (cam_.get_FrameRate(out nFrame, out nTime, out nTotalFrame) && (nTime > 0))
                    {
                        double fps = ((double)nFrame) * 1000.0 / (double)nTime;
                        label4.Text = string.Format("Total = {0}; fps = {1:F1}", nTotalFrame, fps);
                    }

                    if (cam_.get_Temperature(out nTec))
                    {
                        label4.Text += string.Format("\nSensor Temp = {0:F1}°C", ((double)nTec) / 10.0);
                    }

                    AddExposureInfoToStatus();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in timer update: {ex.Message}");
                }
            }
        }

        private void AddExposureInfoToStatus()
        {
            if (cam_ == null) return;

            try
            {
                uint currentExp = 0;
                ushort currentGain = 0;

                if (cam_.get_ExpoTime(out currentExp) && cam_.get_ExpoAGain(out currentGain))
                {
                    string exposureInfo = FormatExposureTime(currentExp);
                    string gainInfo = $"{currentGain}% ({currentGain / 100.0:F1}x)";

                    label4.Text += $"\nExp: {exposureInfo} | Gain: {gainInfo}";

                    if (checkBox1.Checked)
                    {
                        ushort target = 0;
                        if (cam_.get_AutoExpoTarget(out target))
                        {
                            label4.Text += $" | Target: {target}";

                            int convergence = 0;
                            if (cam_.get_Option(eOPTION.OPTION_AUTOEXPO_CONV, out convergence))
                            {
                                string symbol = convergence == 1 ? "✓" : convergence == 0 ? "⚙" : "⏳";
                                label4.Text += $" {symbol}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding exposure info to status: {ex.Message}");
            }
        }

        private void OnClosing(object sender, FormClosingEventArgs e)
        {
            if (cam_ != null)
            {
                try
                {
                    if (SaveCameraSettings())
                    {
                        System.Diagnostics.Debug.WriteLine("📁 Settings auto-saved on closing");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error auto-saving settings on close: {ex.Message}");
                }
            }

            cam_?.Close();
            cam_ = null;
        }

        // ==================== FINAL IMPLEMENTATION METHODS ====================

        private void OnClose()
        {
            button1.Text = "Start";
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            trackBar1.Enabled = false;
            trackBar2.Enabled = false;
            trackBar3.Enabled = false;
            trackBar4.Enabled = false;
            trackBar5.Enabled = false;
            trackBar6.Enabled = false;
            trackBar7.Enabled = false;
            trackBar8.Enabled = false;
            trackBar9.Enabled = false;

            trackBarExposureTarget.Enabled = false;
            trackBarGain.Enabled = false;
            trackBarBlackBalanceR.Enabled = false;
            trackBarBlackBalanceG.Enabled = false;
            trackBarBlackBalanceB.Enabled = false;
            buttonResetBlackBalance.Enabled = false;

            checkBox1.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;

            // Disable Save/Load buttons when camera is disconnected
            buttonSaveSettings.Enabled = false;
            buttonLoadSettings.Enabled = false;

            if (cam_ != null)
            {
                cam_.Close();
                cam_ = null;
            }
            
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();
            comboBoxStill.Items.Clear();
        }

        private void OnEventError()
        {
            OnClose();
            MessageBox.Show("Generic error.");
        }

        private void OnEventDisconnected()
        {
            OnClose();
            MessageBox.Show("Camera disconnect.");
        }

        private void OnEventExposure()
        {
            if (cam_ == null || isExposureInitializing_)
                return;

            var now = DateTime.Now;
            if ((now - lastExposureUpdate_).TotalMilliseconds < 100)
                return;
            lastExposureUpdate_ = now;

            try
            {
                RefreshExposureDisplay();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnEventExposure: {ex.Message}");
            }
        }

        private void OnEventImage()
        {
            if (bmp_ != null)
            {
                Toupcam.FrameInfoV4 info = new Toupcam.FrameInfoV4();
                bool bOK = false;
                try
                {
                    BitmapData bmpdata = bmp_.LockBits(new Rectangle(0, 0, bmp_.Width, bmp_.Height), ImageLockMode.WriteOnly, bmp_.PixelFormat);
                    try
                    {
                        bOK = cam_.PullImage(bmpdata.Scan0, 0, 24, bmpdata.Stride, out info);
                    }
                    finally
                    {
                        bmp_.UnlockBits(bmpdata);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                if (bOK)
                    pictureBox1.Invalidate();
            }
        }

        private void OnEventStillImage()
        {
            Toupcam.FrameInfoV4 info = new Toupcam.FrameInfoV4();
            if (cam_.PullImage(IntPtr.Zero, 1, 24, 0, out info))
            {
                Bitmap sbmp = new Bitmap((int)info.v3.width, (int)info.v3.height, PixelFormat.Format24bppRgb);
                bool bOK = false;
                try
                {
                    BitmapData bmpdata = sbmp.LockBits(new Rectangle(0, 0, sbmp.Width, sbmp.Height), ImageLockMode.WriteOnly, sbmp.PixelFormat);
                    try
                    {
                        bOK = cam_.PullImage(bmpdata.Scan0, 1, 24, bmpdata.Stride, out info);
                    }
                    finally
                    {
                        sbmp.UnlockBits(bmpdata);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                if (bOK)
                    sbmp.Save(string.Format("demowinformcs_{0}.jpg", ++count_), ImageFormat.Jpeg);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Cleanup code here
        }

        private void DelegateOnEventCallback(Toupcam.eEVENT evt)
        {
            BeginInvoke((Action)(() =>
            {
                if (cam_ != null)
                {
                    switch (evt)
                    {
                        case Toupcam.eEVENT.EVENT_ERROR:
                            OnEventError();
                            break;
                        case Toupcam.eEVENT.EVENT_DISCONNECTED:
                            OnEventDisconnected();
                            break;
                        case Toupcam.eEVENT.EVENT_EXPOSURE:
                            OnEventExposure();
                            break;
                        case Toupcam.eEVENT.EVENT_IMAGE:
                            OnEventImage();
                            break;
                        case Toupcam.eEVENT.EVENT_STILLIMAGE:
                            OnEventStillImage();
                            break;
                        case Toupcam.eEVENT.EVENT_TEMPTINT:
                            OnEventTempTint();
                            break;
                        case Toupcam.eEVENT.EVENT_BLACK:
                            OnEventBlack();
                            break;
                        default:
                            break;
                    }
                }
            }));
        }

        private void OnResetWhiteBalance(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi reset white balance.",
                    "Camera chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cam_.MonoMode)
            {
                MessageBox.Show("White balance không khả dụng trên camera đơn sắc (monochrome).",
                    "Reset White Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    "🔄 Reset white balance về giá trị mặc định?\n\n" +
                    $"⚠️ Các thông số sau sẽ bị reset:\n" +
                    $"• Temperature = {Toupcam.TEMP_DEF}K\n" +
                    $"• Tint = {Toupcam.TINT_DEF}\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "Reset White Balance",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Temporary disable track bar events
                    isExposureInitializing_ = true;

                    try
                    {
                        // Reset to default values
                        trackBar2.Value = Toupcam.TEMP_DEF;
                        trackBar3.Value = Toupcam.TINT_DEF;

                        // Apply to camera
                        if (cam_.put_TempTint(Toupcam.TEMP_DEF, Toupcam.TINT_DEF))
                        {
                            // Update labels
                            label2.Text = $"Temperature = {Toupcam.TEMP_DEF}K";
                            label3.Text = $"Tint = {Toupcam.TINT_DEF}";

                            MessageBox.Show($"✅ Đã reset white balance về giá trị mặc định:\nTemperature = {Toupcam.TEMP_DEF}K, Tint = {Toupcam.TINT_DEF}",
                                "Reset White Balance", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Auto-save the settings
                            AutoSaveSettings();

                            System.Diagnostics.Debug.WriteLine("✅ White balance reset to defaults");
                        }
                        else
                        {
                            MessageBox.Show("❌ Không thể reset white balance. Vui lòng thử lại.",
                                "Reset White Balance", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            System.Diagnostics.Debug.WriteLine("⚠️ Failed to reset white balance");
                        }
                    }
                    finally
                    {
                        // Re-enable track bar events
                        isExposureInitializing_ = false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error resetting white balance: {ex.Message}");
                MessageBox.Show($"Lỗi khi reset white balance:\n{ex.Message}", 
                    "Lỗi Reset White Balance", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnResetColorSettings(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi reset các thông số màu sắc.",
                    "Camera chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    "🔄 Reset tất cả thông số màu sắc về mặc định?\n\n" +
                    "⚠️ Các thông số sau sẽ bị reset:\n" +
                    $"• Hue = {Toupcam.HUE_DEF}\n" +
                    $"• Saturation = {Toupcam.SATURATION_DEF}\n" +
                    $"• Brightness = {Toupcam.BRIGHTNESS_DEF}\n" +
                    $"• Contrast = {Toupcam.CONTRAST_DEF}\n" +
                    $"• Gamma = {Toupcam.GAMMA_DEF}\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "Reset Color Settings",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Temporary disable track bar events
                    isExposureInitializing_ = true;

                    try
                    {
                        // Reset to default values
                        trackBar5.Value = Toupcam.HUE_DEF;
                        trackBar6.Value = Toupcam.SATURATION_DEF;
                        trackBar7.Value = Toupcam.BRIGHTNESS_DEF;
                        trackBar8.Value = Toupcam.CONTRAST_DEF;
                        trackBar9.Value = Toupcam.GAMMA_DEF;

                        // Apply to camera
                        cam_.put_Hue(Toupcam.HUE_DEF);
                        cam_.put_Saturation(Toupcam.SATURATION_DEF);
                        cam_.put_Brightness(Toupcam.BRIGHTNESS_DEF);
                        cam_.put_Contrast(Toupcam.CONTRAST_DEF);
                        cam_.put_Gamma(Toupcam.GAMMA_DEF);

                        // Update labels
                        label6.Text = $"Hue = {Toupcam.HUE_DEF}";
                        label7.Text = $"Saturation = {Toupcam.SATURATION_DEF}";
                        label8.Text = $"Brightness = {Toupcam.BRIGHTNESS_DEF}";
                        label9.Text = $"Contrast = {Toupcam.CONTRAST_DEF}";
                        label10.Text = $"Gamma = {Toupcam.GAMMA_DEF}";

                        // Update label colors to indicate default values
                        label6.ForeColor = Color.DarkBlue;
                        label7.ForeColor = Color.DarkBlue;
                        label8.ForeColor = Color.DarkBlue;
                        label9.ForeColor = Color.DarkBlue;
                        label10.ForeColor = Color.DarkBlue;

                        MessageBox.Show("✅ Đã reset tất cả thông số màu sắc về mặc định.",
                            "Reset Color Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Auto-save the settings
                        AutoSaveSettings();

                        System.Diagnostics.Debug.WriteLine("✅ Color settings reset to defaults");
                    }
                    finally
                    {
                        // Re-enable track bar events
                        isExposureInitializing_ = false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error resetting color settings: {ex.Message}");
                MessageBox.Show($"Lỗi khi reset màu sắc:\n{ex.Message}",
                    "Lỗi Reset Color", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OnResetExposureSettings(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi reset các thông số phơi sáng.",
                    "Camera chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    "🔄 Reset tất cả thông số phơi sáng (exposure) về mặc định?\n\n" +
                    "⚠️ Các thông số sau sẽ bị reset:\n" +
                    "• Auto Exposure = Enabled\n" +
                    "• Exposure Target = 120\n" +
                    "• Exposure Time = Default\n" +
                    "• Gain = 100%\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "Reset Exposure Settings",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Temporary disable track bar events
                    isExposureInitializing_ = true;

                    try
                    {
                        // Get default exposure time from camera
                        uint minTime, maxTime, defTime;
                        cam_.get_ExpTimeRange(out minTime, out maxTime, out defTime);

                        // Get default gain from camera
                        ushort minGain, maxGain, defGain;
                        cam_.get_ExpoAGainRange(out minGain, out maxGain, out defGain);

                        // Enable auto exposure
                        cam_.put_AutoExpoEnable(true);
                        checkBox1.Checked = true;

                        // Set default target
                        cam_.put_AutoExpoTarget(120);
                        trackBarExposureTarget.Value = 120;

                        // Set default exposure time and gain
                        cam_.put_ExpoTime(defTime);
                        if (trackBar1.Maximum >= defTime)
                            trackBar1.Value = (int)defTime;

                        cam_.put_ExpoAGain(defGain);
                        if (trackBarGain.Maximum >= defGain)
                            trackBarGain.Value = defGain;

                        // Auto-range for auto exposure
                        uint autoMaxTime = Math.Min(maxTime, 1000000U);  // Max 1 second
                        uint autoMinTime = Math.Max(minTime, 100U);      // Min 100μs
                        ushort autoMaxGain = Math.Min(maxGain, (ushort)800); // Max gain 800%
                        ushort autoMinGain = minGain;

                        cam_.put_AutoExpoRange(autoMaxTime, autoMinTime, autoMaxGain, autoMinGain);

                        // Update UI with new values
                        UpdateExposureControlsMode(true);
                        RefreshExposureDisplay();

                        MessageBox.Show("✅ Đã reset tất cả thông số phơi sáng (exposure) về mặc định.",
                            "Reset Exposure Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Auto-save the settings
                        AutoSaveSettings();

                        System.Diagnostics.Debug.WriteLine("✅ Exposure settings reset to defaults");
                    }
                    finally
                    {
                        // Re-enable track bar events
                        isExposureInitializing_ = false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error resetting exposure settings: {ex.Message}");
                MessageBox.Show($"Lỗi khi reset exposure settings:\n{ex.Message}",
                    "Lỗi Reset Exposure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ADVANCED SETTINGS RESET ====================

        private void OnResetAdvancedOptions(object sender, EventArgs e)
        {
            if (cam_ == null)
            {
                MessageBox.Show("Vui lòng kết nối camera trước khi reset tùy chọn nâng cao.",
                    "Camera chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    "🔄 Reset các tùy chọn nâng cao (advanced options)?\n\n" +
                    "⚠️ Các thông số sau sẽ bị reset:\n" +
                    "• TEC settings (nếu có)\n" +
                    "• Resolution settings\n" +
                    "• Pixel format settings\n\n" +
                    "❓ Bạn có muốn tiếp tục?",
                    "Reset Advanced Options",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    bool needsRestart = false;

                    // Reset TEC settings if available
                    int tecSupported = 0;
                    if (cam_.get_Option(eOPTION.OPTION_TEC, out tecSupported))
                    {
                        if (tecSupported == 1) // TEC is on
                        {
                            cam_.put_Option(eOPTION.OPTION_TEC, 0); // Turn it off
                            cam_.put_Option(eOPTION.OPTION_TECTARGET, 0); // Reset target temp
                            button4.Text = "TEC ON";
                            trackBar4.Enabled = false;
                            label5.Text = "TEC target = N/A";
                        }
                    }

                    // Reset to highest resolution
                    if (cam_.ResolutionNumber > 0)
                    {
                        cam_.put_eSize(0); // 0 is usually the highest resolution
                        comboBox1.SelectedIndex = 0;
                        needsRestart = true;
                    }

                    // Reset pixel format to default (usually RGB24 or RAW)
                    if (piximapval_.Length > 0 && comboBox2.Items.Count > 0)
                    {
                        cam_.put_Option(eOPTION.OPTION_PIXEL_FORMAT, piximapval_[0]);
                        comboBox2.SelectedIndex = 0;
                        needsRestart = true;
                    }

                    // Reset still resolution selection
                    if (comboBoxStill.Items.Count > 0)
                    {
                        comboBoxStill.SelectedIndex = 0;
                    }

                    MessageBox.Show("✅ Đã reset các tùy chọn nâng cao về mặc định.",
                        "Reset Advanced Options", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Auto-save the settings
                    AutoSaveSettings();

                    System.Diagnostics.Debug.WriteLine("✅ Advanced options reset to defaults");

                    // If we changed resolution or pixel format, we need to restart the camera stream
                    if (needsRestart)
                    {
                        MessageBox.Show("⚠️ Một số thay đổi cần khởi động lại camera stream.\n" +
                            "Camera sẽ được khởi động lại ngay bây giờ.",
                            "Khởi động lại Camera", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Stop and restart the camera
                        cam_.Stop();

                        // Get current image size
                        int width = 0, height = 0;
                        if (cam_.get_Size(out width, out height))
                        {
                            // Create new bitmap with new size
                            if (bmp_ != null)
                            {
                                bmp_.Dispose();
                                bmp_ = null;
                            }
                            bmp_ = new Bitmap(width, height, PixelFormat.Format24bppRgb);

                            // Restart the camera
                            cam_.StartPullModeWithCallback(eventCallback_);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error resetting advanced options: {ex.Message}");
                MessageBox.Show($"Lỗi khi reset advanced options:\n{ex.Message}",
                    "Lỗi Reset Advanced Options", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}