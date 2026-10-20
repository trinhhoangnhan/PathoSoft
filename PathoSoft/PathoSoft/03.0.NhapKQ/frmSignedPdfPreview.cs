using System;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PathoSoft
{
    public partial class frmSignedPdfPreview : XtraForm
    {
        private readonly MemoryStream pdfStream;
        private readonly bool printOnOpen;

        public frmSignedPdfPreview()
        {
            InitializeComponent();
        }

        public frmSignedPdfPreview(byte[] signedPdf, bool printOnOpen)
            : this()
        {
            if (signedPdf == null || signedPdf.Length == 0)
                throw new ArgumentException("Không có nội dung PDF đã ký.");
            this.printOnOpen = printOnOpen;
            pdfStream = new MemoryStream(signedPdf, false);
            try { pdfViewer.LoadDocument(pdfStream); }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void frmSignedPdfPreview_Shown(object sender, EventArgs e)
        {
            if (!printOnOpen) return;
            BeginInvoke(new MethodInvoker(() =>
            {
                try { pdfViewer.Print(); }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message, "Không in được PDF đã ký",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { Close(); }
            }));
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try { pdfViewer.Print(); }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Không in được PDF đã ký",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
