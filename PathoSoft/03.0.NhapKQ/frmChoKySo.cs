// File: PathoSoft/03.0.NhapKQ/frmChoKySo.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Share a DevExpress wait form across GPB/FNA/PAP; always close before displaying the signing outcome.

using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;

namespace PathoSoft
{
    public partial class frmChoKySo : WaitForm
    {
        public frmChoKySo()
        {
            InitializeComponent();
        }

        public override void SetCaption(string caption)
        {
            base.SetCaption(caption);
            progressPanel.Caption = caption;
        }

        public override void SetDescription(string description)
        {
            base.SetDescription(description);
            progressPanel.Description = description;
        }

        // Called on the result form's UI thread. SplashScreenManager owns a separate animation thread.
        // Keep report generation on its existing UI thread; do not share form controls/SqlConnection in Task.Run.
        public static async Task<T> RunAsync<T>(Form owner, Func<Task<T>> operation)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            if (operation == null) throw new ArgumentNullException(nameof(operation));
            bool wasEnabled = owner.Enabled;
            using (var manager = new SplashScreenManager(owner, typeof(frmChoKySo), false, false, 0))
            {
                try
                {
                    manager.ShowWaitForm();
                    owner.Enabled = false;
                    return await operation();
                }
                finally
                {
                    try
                    {
                        if (manager.IsSplashFormVisible) manager.CloseWaitForm();
                    }
                    finally
                    {
                        if (!owner.IsDisposed && !owner.Disposing) owner.Enabled = wasEnabled;
                    }
                }
            }
        }
    }
}
