namespace PathoSoft
{
    partial class frmSoMax
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblNam = new System.Windows.Forms.Label();
            this.lblThang = new System.Windows.Forms.Label();
            this.lblSoMax = new System.Windows.Forms.Label();
            this.lblTenLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.numThang = new System.Windows.Forms.NumericUpDown();
            this.numSoMax = new System.Windows.Forms.NumericUpDown();
            this.txtTenLoai = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grdSoMax = new DevExpress.XtraGrid.GridControl();
            this.gvSoMax = new PathoSoft.Controls.ExtraGridView();
            this.colLoaiSo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenLoaiSo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNam = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colThang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSoMax = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFormat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLeng = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdSoMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSoMax)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.lblLoai, this.lblNam, this.lblThang, this.lblSoMax, this.lblTenLoai,
            this.cboLoai, this.numNam, this.numThang, this.numSoMax, this.txtTenLoai,
            this.btnLuu, this.btnXoa, this.btnLamMoi, this.btnDong});
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 115;
            this.pnlTop.Name = "pnlTop";
            // 
            // labels
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Location = new System.Drawing.Point(12, 22);
            this.lblLoai.Text = "Loại số";
            this.lblNam.AutoSize = true;
            this.lblNam.Location = new System.Drawing.Point(350, 22);
            this.lblNam.Text = "Năm";
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new System.Drawing.Point(470, 22);
            this.lblThang.Text = "Tháng";
            this.lblSoMax.AutoSize = true;
            this.lblSoMax.Location = new System.Drawing.Point(590, 22);
            this.lblSoMax.Text = "Số max";
            this.lblTenLoai.AutoSize = true;
            this.lblTenLoai.Location = new System.Drawing.Point(12, 59);
            this.lblTenLoai.Text = "Tên loại số";
            // 
            // cboLoai
            // 
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Location = new System.Drawing.Point(80, 15);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(250, 23);
            this.cboLoai.SelectedValueChanged += new System.EventHandler(this.cboLoai_SelectedValueChanged);
            // 
            // numeric editors
            // 
            this.numNam.Location = new System.Drawing.Point(390, 15);
            this.numNam.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numThang.Location = new System.Drawing.Point(520, 15);
            this.numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.numThang.Name = "numThang";
            this.numSoMax.Location = new System.Drawing.Point(650, 15);
            this.numSoMax.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.numSoMax.Name = "numSoMax";
            // 
            // txtTenLoai
            // 
            this.txtTenLoai.Location = new System.Drawing.Point(80, 52);
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Size = new System.Drawing.Size(250, 23);
            // 
            // buttons
            // 
            this.btnLuu.Location = new System.Drawing.Point(350, 50);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(80, 30);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnXoa.Location = new System.Drawing.Point(436, 50);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(80, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(522, 50);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(80, 30);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnDong.Location = new System.Drawing.Point(608, 50);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(80, 30);
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // grdSoMax
            // 
            this.grdSoMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSoMax.Location = new System.Drawing.Point(0, 115);
            this.grdSoMax.MainView = this.gvSoMax;
            this.grdSoMax.Name = "grdSoMax";
            this.grdSoMax.Size = new System.Drawing.Size(900, 405);
            this.grdSoMax.TabIndex = 1;
            this.grdSoMax.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSoMax});
            // 
            // gvSoMax
            // 
            this.gvSoMax.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colLoaiSo, this.colTenLoaiSo, this.colNam, this.colThang,
            this.colSoMax, this.colFormat, this.colLeng});
            this.gvSoMax.GridControl = this.grdSoMax;
            this.gvSoMax.Name = "gvSoMax";
            this.gvSoMax.OptionsBehavior.AutoPopulateColumns = false;
            this.gvSoMax.OptionsBehavior.Editable = false;
            this.gvSoMax.OptionsFind.AlwaysVisible = true;
            this.gvSoMax.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.gvSoMax.OptionsFind.FindFilterColumns = "*";
            this.gvSoMax.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gvSoMax.OptionsView.ShowGroupPanel = false;
            this.gvSoMax.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvSoMax_FocusedRowChanged);
            // 
            // columns
            // 
            this.colLoaiSo.Caption = "Loại số";
            this.colLoaiSo.FieldName = "LoaiSo";
            this.colLoaiSo.Name = "colLoaiSo";
            this.colLoaiSo.Visible = true;
            this.colLoaiSo.VisibleIndex = 0;
            this.colTenLoaiSo.Caption = "Tên loại";
            this.colTenLoaiSo.FieldName = "TenLoaiSo";
            this.colTenLoaiSo.Name = "colTenLoaiSo";
            this.colTenLoaiSo.Visible = true;
            this.colTenLoaiSo.VisibleIndex = 1;
            this.colNam.Caption = "Năm";
            this.colNam.FieldName = "Nam";
            this.colNam.Name = "colNam";
            this.colNam.Visible = true;
            this.colNam.VisibleIndex = 2;
            this.colThang.Caption = "Tháng";
            this.colThang.FieldName = "Thang";
            this.colThang.Name = "colThang";
            this.colThang.Visible = true;
            this.colThang.VisibleIndex = 3;
            this.colSoMax.Caption = "Số max";
            this.colSoMax.FieldName = "SoMax";
            this.colSoMax.Name = "colSoMax";
            this.colSoMax.Visible = true;
            this.colSoMax.VisibleIndex = 4;
            this.colFormat.Caption = "Format";
            this.colFormat.FieldName = "FormatSTB";
            this.colFormat.Name = "colFormat";
            this.colFormat.Visible = true;
            this.colFormat.VisibleIndex = 5;
            this.colLeng.Caption = "Độ dài";
            this.colLeng.FieldName = "LengSTB";
            this.colLeng.Name = "colLeng";
            this.colLeng.Visible = true;
            this.colLeng.VisibleIndex = 6;
            // 
            // frmSoMax
            // 
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.grdSoMax);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmSoMax";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý số tiêu bản tối đa";
            this.Load += new System.EventHandler(this.frmSoMax_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdSoMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSoMax)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.Label lblSoMax;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.NumericUpDown numNam;
        private System.Windows.Forms.NumericUpDown numThang;
        private System.Windows.Forms.NumericUpDown numSoMax;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private DevExpress.XtraGrid.GridControl grdSoMax;
        private PathoSoft.Controls.ExtraGridView gvSoMax;
        private DevExpress.XtraGrid.Columns.GridColumn colLoaiSo;
        private DevExpress.XtraGrid.Columns.GridColumn colTenLoaiSo;
        private DevExpress.XtraGrid.Columns.GridColumn colNam;
        private DevExpress.XtraGrid.Columns.GridColumn colThang;
        private DevExpress.XtraGrid.Columns.GridColumn colSoMax;
        private DevExpress.XtraGrid.Columns.GridColumn colFormat;
        private DevExpress.XtraGrid.Columns.GridColumn colLeng;
    }
}
