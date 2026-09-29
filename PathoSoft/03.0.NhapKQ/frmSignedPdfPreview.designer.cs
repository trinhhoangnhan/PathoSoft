namespace PathoSoft
{
    partial class frmSignedPdfPreview
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraPdfViewer.PdfViewer pdfViewer;
        private DevExpress.XtraEditors.PanelControl panelActions;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private DevExpress.XtraEditors.SimpleButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
            if (disposing && pdfStream != null) pdfStream.Dispose();
        }

        private void InitializeComponent()
        {
            this.pdfViewer = new DevExpress.XtraPdfViewer.PdfViewer();
            this.panelActions = new DevExpress.XtraEditors.PanelControl();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).BeginInit();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // pdfViewer
            this.pdfViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pdfViewer.Location = new System.Drawing.Point(0, 0);
            this.pdfViewer.Name = "pdfViewer";
            this.pdfViewer.Size = new System.Drawing.Size(1000, 648);
            this.pdfViewer.TabIndex = 0;
            // panelActions
            this.panelActions.Controls.Add(this.btnPrint);
            this.panelActions.Controls.Add(this.btnClose);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 648);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(1000, 52);
            this.panelActions.TabIndex = 1;
            // btnPrint
            this.btnPrint.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnPrint.Location = new System.Drawing.Point(770, 10);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 30);
            this.btnPrint.TabIndex = 0;
            this.btnPrint.Text = "In PDF đã ký";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // btnClose
            this.btnClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.btnClose.Location = new System.Drawing.Point(880, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // frmSignedPdfPreview
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pdfViewer);
            this.Controls.Add(this.panelActions);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "frmSignedPdfPreview";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PDF kết quả đã ký số";
            this.Shown += new System.EventHandler(this.frmSignedPdfPreview_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).EndInit();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
