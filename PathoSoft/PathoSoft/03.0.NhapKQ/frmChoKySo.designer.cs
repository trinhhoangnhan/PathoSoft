// File: PathoSoft/03.0.NhapKQ/frmChoKySo.designer.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Define the shared DevExpress signing progress UI independently of result-form layouts.

namespace PathoSoft
{
    partial class frmChoKySo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.progressPanel = new DevExpress.XtraWaitForm.ProgressPanel();
            this.SuspendLayout();
            //
            // progressPanel
            //
            this.progressPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.progressPanel.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 12F);
            this.progressPanel.AppearanceCaption.Options.UseFont = true;
            this.progressPanel.AppearanceDescription.Font = new System.Drawing.Font("Tahoma", 9F);
            this.progressPanel.AppearanceDescription.Options.UseFont = true;
            this.progressPanel.Caption = "Đang ký số…";
            this.progressPanel.Description = "Đang xử lý và chờ phản hồi ký, phát hành kết quả.";
            this.progressPanel.Location = new System.Drawing.Point(18, 14);
            this.progressPanel.Name = "progressPanel";
            this.progressPanel.Size = new System.Drawing.Size(444, 68);
            this.progressPanel.TabIndex = 0;
            //
            // frmChoKySo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 96);
            this.Controls.Add(this.progressPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmChoKySo";
            this.ShowInTaskbar = false;
            this.Text = "Đang ký số";
            this.ResumeLayout(false);
        }

        private DevExpress.XtraWaitForm.ProgressPanel progressPanel;
    }
}
