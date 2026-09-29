using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class uclInputText : UserControl
    {
        public uclInputText()
        {
            InitializeComponent();
            // Default font: Times New Roman, 11pt
            SetDefaultFont();
            // Hook change events to bubble up to consumers
            this.richTextBox1.TextChanged += (s, e) => OnValueChanged();
            // Forward key events from inner editor to the control so external KeyUp handlers still work
            this.richTextBox1.KeyUp += (s, e) => OnKeyUp(e);
            // Populate font families and common sizes
            LoadFontLists();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ReadOnly
        {
            get => richTextBox1.ReadOnly;
            set
            {
                richTextBox1.ReadOnly = value;
                toolStrip1.Enabled = !value;
            }
        }

        private void SetDefaultFont()
        {
            try
            {
                var defaultFont = new Font("Times New Roman", 11f);
                richTextBox1.Font = defaultFont;
            }
            catch
            {
                // Fallback in rare case font unavailable
                richTextBox1.Font = new Font(FontFamily.GenericSerif, 11f);
            }
        }

        private void LoadFontLists()
        {
            try
            {
                cboFontName.ComboBox.DataSource = FontFamily.Families.Select(f => f.Name).OrderBy(n => n).ToList();
                cboFontSize.Items.AddRange(new object[] { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "32", "36", "48", "72" });
                // set defaults to current RichTextBox font (should be Times New Roman, 11)
                cboFontName.SelectedItem = richTextBox1.Font.FontFamily.Name;
                cboFontSize.SelectedItem = ((int)Math.Round(richTextBox1.Font.Size)).ToString();
            }
            catch { /* ignore designer-time errors */ }
        }

        private void ApplyFont(string fontName = null, float? fontSize = null)
        {
            var curFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            string name = fontName ?? curFont.Name;
            float size = fontSize ?? curFont.Size;
            FontStyle style = curFont.Style;
            richTextBox1.SelectionFont = new Font(name, size, style);
        }

        private void ToggleStyle(FontStyle style)
        {
            var curFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            var newStyle = curFont.Style;

            if ((curFont.Style & style) == style)
            {
                newStyle &= ~style;
            }
            else
            {
                newStyle |= style;
            }

            richTextBox1.SelectionFont = new Font(curFont, newStyle);
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }

        private void cboFontName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFontName.SelectedItem is string name && !string.IsNullOrWhiteSpace(name))
            {
                ApplyFont(fontName: name);
            }
        }

        private void cboFontSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (float.TryParse(Convert.ToString(cboFontSize.SelectedItem), out float size) && size > 0)
            {
                ApplyFont(fontSize: size);
            }
        }

        // Event args carrying both PlainText and RTF
        public class RichTextValueChangedEventArgs : EventArgs
        {
            public string PlainText { get; set; }
            public string Rtf { get; set; }
        }

        [Category("Behavior")]
        [Description("Fired when content changes. Provides both PlainText and RTF values.")]
        public event EventHandler<RichTextValueChangedEventArgs> ValueChanged;

        protected virtual void OnValueChanged()
        {
            var args = new RichTextValueChangedEventArgs
            {
                PlainText = richTextBox1.Text,
                Rtf = richTextBox1.Rtf
            };
            ValueChanged?.Invoke(this, args);
        }

        public enum ValueReturnMode
        {
            PreserveFormatting,
            PlainText
        }

        [Browsable(true)]
        [DefaultValue(ValueReturnMode.PreserveFormatting)]
        [Description("Chế độ trả về khi đọc Value: PreserveFormatting = trả về RTF, PlainText = trả về văn bản thường")]
        public ValueReturnMode ValueGetMode { get; set; } = ValueReturnMode.PreserveFormatting;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value
        {
            get => ValueGetMode == ValueReturnMode.PreserveFormatting
                ? richTextBox1.Rtf
                : richTextBox1.Text;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    richTextBox1.Clear();
                    return;
                }

                if (IsRtf(value))
                {
                    richTextBox1.Rtf = value; // giữ định dạng
                }
                else
                {
                    richTextBox1.Text = value; // plain text
                }
            }
        }

        // Expose caret index for external logic compatibility
        [Browsable(false)]
        public int SelectionStart
        {
            get => richTextBox1.SelectionStart;
            set => richTextBox1.SelectionStart = Math.Max(0, Math.Min(value, richTextBox1.TextLength));
        }

        // Allow parent to scroll caret into view
        public void ScrollToCaret()
        {
            richTextBox1.ScrollToCaret();
        }

        public string GetValue(bool preserveFormatting) => preserveFormatting ? richTextBox1.Rtf : richTextBox1.Text;
        public void SetValue(string value, bool isRtf)
        {
            if (string.IsNullOrEmpty(value))
            {
                richTextBox1.Clear();
                return;
            }
            if (isRtf)
                richTextBox1.Rtf = value;
            else
                richTextBox1.Text = value;
        }

        public string GetPlainText() => richTextBox1.Text;
        public void SetPlainText(string text) => richTextBox1.Text = text ?? string.Empty;
        public string GetRtf() => richTextBox1.Rtf;
        public void SetRtf(string rtf)
        {
            if (string.IsNullOrEmpty(rtf))
            {
                richTextBox1.Clear();
                return;
            }
            if (IsRtf(rtf))
            {
                richTextBox1.Rtf = rtf;
            }
            else
            {
                richTextBox1.Text = rtf;
            }
        }

        [Browsable(false)]
        public string PlainText
        {
            get => richTextBox1.Text;
            set => richTextBox1.Text = value ?? string.Empty;
        }

        private static bool IsRtf(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            var s = input.TrimStart();
            return s.StartsWith("{\\rtf", StringComparison.OrdinalIgnoreCase);
        }

        private void btnTextColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.Color = richTextBox1.SelectionColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SelectionColor = dlg.Color;
                }
            }
        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.Color = richTextBox1.SelectionBackColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SelectionBackColor = dlg.Color;
                }
            }
        }

        private void btnBullets_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionBullet = !richTextBox1.SelectionBullet;
        }
    }
}
