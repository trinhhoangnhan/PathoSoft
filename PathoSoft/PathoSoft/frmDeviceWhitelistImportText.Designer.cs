namespace PathoSoft
{
    partial class frmDeviceWhitelistImportText
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.lblHuongDan = new DevExpress.XtraEditors.LabelControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.groupRawText = new DevExpress.XtraEditors.GroupControl();
            this.memoRawText = new DevExpress.XtraEditors.MemoEdit();
            this.groupPreview = new DevExpress.XtraEditors.GroupControl();
            this.memoPreview = new DevExpress.XtraEditors.MemoEdit();
            this.panelBottom = new DevExpress.XtraEditors.PanelControl();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnParse = new DevExpress.XtraEditors.SimpleButton();
            this.btnPasteClipboard = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).BeginInit();
            this.splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).BeginInit();
            this.splitContainerControl1.Panel2.SuspendLayout();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupRawText)).BeginInit();
            this.groupRawText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoRawText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupPreview)).BeginInit();
            this.groupPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoPreview.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblHuongDan);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1080, 58);
            this.panelTop.TabIndex = 0;
            // 
            // lblHuongDan
            // 
            this.lblHuongDan.Appearance.Options.UseTextOptions = true;
            this.lblHuongDan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblHuongDan.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHuongDan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHuongDan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHuongDan.Location = new System.Drawing.Point(2, 2);
            this.lblHuongDan.Name = "lblHuongDan";
            this.lblHuongDan.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.lblHuongDan.Size = new System.Drawing.Size(1076, 54);
            this.lblHuongDan.TabIndex = 0;
            this.lblHuongDan.Text = "Dán nguyên nội dung copy từ màn hình thiết bị chưa được cấp quyền. Sau đó bấm Phân tích dữ liệu để kiểm tra, rồi bấm Lưu whitelist để cấp quyền cho máy.";
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 58);
            this.splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            this.splitContainerControl1.Panel1.Controls.Add(this.groupRawText);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            this.splitContainerControl1.Panel2.Controls.Add(this.groupPreview);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1080, 540);
            this.splitContainerControl1.SplitterPosition = 540;
            this.splitContainerControl1.TabIndex = 1;
            // 
            // groupRawText
            // 
            this.groupRawText.Controls.Add(this.memoRawText);
            this.groupRawText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRawText.Location = new System.Drawing.Point(0, 0);
            this.groupRawText.Name = "groupRawText";
            this.groupRawText.Size = new System.Drawing.Size(540, 540);
            this.groupRawText.TabIndex = 0;
            this.groupRawText.Text = "Nội dung copy từ máy bị chặn";
            // 
            // memoRawText
            // 
            this.memoRawText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoRawText.Location = new System.Drawing.Point(2, 28);
            this.memoRawText.Name = "memoRawText";
            this.memoRawText.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.memoRawText.Properties.WordWrap = false;
            this.memoRawText.Size = new System.Drawing.Size(536, 510);
            this.memoRawText.TabIndex = 0;
            // 
            // groupPreview
            // 
            this.groupPreview.Controls.Add(this.memoPreview);
            this.groupPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPreview.Location = new System.Drawing.Point(0, 0);
            this.groupPreview.Name = "groupPreview";
            this.groupPreview.Size = new System.Drawing.Size(530, 540);
            this.groupPreview.TabIndex = 0;
            this.groupPreview.Text = "Preview dữ liệu sẽ lưu";
            // 
            // memoPreview
            // 
            this.memoPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoPreview.Location = new System.Drawing.Point(2, 28);
            this.memoPreview.Name = "memoPreview";
            this.memoPreview.Properties.ReadOnly = true;
            this.memoPreview.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.memoPreview.Properties.WordWrap = false;
            this.memoPreview.Size = new System.Drawing.Size(526, 510);
            this.memoPreview.TabIndex = 0;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Controls.Add(this.btnParse);
            this.panelBottom.Controls.Add(this.btnPasteClipboard);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 598);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1080, 64);
            this.panelBottom.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(956, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 32);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(330, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 32);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Lưu whitelist";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnParse
            // 
            this.btnParse.Location = new System.Drawing.Point(168, 16);
            this.btnParse.Name = "btnParse";
            this.btnParse.Size = new System.Drawing.Size(150, 32);
            this.btnParse.TabIndex = 1;
            this.btnParse.Text = "Phân tích dữ liệu";
            this.btnParse.Click += new System.EventHandler(this.btnParse_Click);
            // 
            // btnPasteClipboard
            // 
            this.btnPasteClipboard.Location = new System.Drawing.Point(12, 16);
            this.btnPasteClipboard.Name = "btnPasteClipboard";
            this.btnPasteClipboard.Size = new System.Drawing.Size(144, 32);
            this.btnPasteClipboard.TabIndex = 0;
            this.btnPasteClipboard.Text = "Dán Clipboard";
            this.btnPasteClipboard.Click += new System.EventHandler(this.btnPasteClipboard_Click);
            // 
            // frmDeviceWhitelistImportText
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 662);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.MinimizeBox = false;
            this.Name = "frmDeviceWhitelistImportText";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add whitelist từ nội dung copy";
            this.Load += new System.EventHandler(this.frmDeviceWhitelistImportText_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel1)).EndInit();
            this.splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1.Panel2)).EndInit();
            this.splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupRawText)).EndInit();
            this.groupRawText.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoRawText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupPreview)).EndInit();
            this.groupPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoPreview.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelBottom)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.LabelControl lblHuongDan;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.GroupControl groupRawText;
        private DevExpress.XtraEditors.MemoEdit memoRawText;
        private DevExpress.XtraEditors.GroupControl groupPreview;
        private DevExpress.XtraEditors.MemoEdit memoPreview;
        private DevExpress.XtraEditors.PanelControl panelBottom;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnParse;
        private DevExpress.XtraEditors.SimpleButton btnPasteClipboard;
    }
}
