using System;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmToupCamBasicImageSettings : Form
    {
        public event EventHandler ValuesChanged;

        public int Saturation { get { return tbSaturation.Value; } }
        public int Brightness { get { return tbBrightness.Value; } }
        public int Contrast { get { return tbContrast.Value; } }
        public int Gamma { get { return tbGamma.Value; } }

        public frmToupCamBasicImageSettings(int saturation, int brightness, int contrast, int gamma)
        {
            InitializeComponent();
            tbSaturation.Value = Clamp(saturation, tbSaturation.Minimum, tbSaturation.Maximum);
            tbBrightness.Value = Clamp(brightness, tbBrightness.Minimum, tbBrightness.Maximum);
            tbContrast.Value = Clamp(contrast, tbContrast.Minimum, tbContrast.Maximum);
            tbGamma.Value = Clamp(gamma, tbGamma.Minimum, tbGamma.Maximum);
        }

        private static int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        private void imageSetting_Scroll(object sender, EventArgs e)
        {
            EventHandler handler = ValuesChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
