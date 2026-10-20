using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmXemHinhDaiThe : DevExpress.XtraEditors.XtraForm
    {
        public frmXemHinhDaiThe(string filePath, string title)
        {
            InitializeComponent();
            Text = title;

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image image = Image.FromStream(stream))
            {
                pictureDaiThe.Image = new Bitmap(image);
            }
        }

        private void frmXemHinhDaiThe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Escape) return;
            e.Handled = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (pictureDaiThe.Image != null)
            {
                pictureDaiThe.Image.Dispose();
                pictureDaiThe.Image = null;
            }
            base.OnFormClosed(e);
        }
    }
}
