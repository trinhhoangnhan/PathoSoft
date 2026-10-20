namespace PathoSoft
{
    partial class frmLoaiDichVu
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
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.lblIDLoai = new System.Windows.Forms.Label();
            this.lblTenLoai = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblMaSo = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblLengSTB = new System.Windows.Forms.Label();
            this.lblFormatSTB = new System.Windows.Forms.Label();
            this.lblTableKetQua = new System.Windows.Forms.Label();
            this.lblManHinhNhapKQ = new System.Windows.Forms.Label();
            this.txtIDLoai = new System.Windows.Forms.NumericUpDown();
            this.txtTenLoai = new System.Windows.Forms.TextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.txtMaSo = new System.Windows.Forms.TextBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.numLengSTB = new System.Windows.Forms.NumericUpDown();
            this.txtFormatSTB = new System.Windows.Forms.TextBox();
            this.txtTableKetQua = new System.Windows.Forms.TextBox();
            this.cboManHinhNhapKQ = new System.Windows.Forms.ComboBox();
            this.btnMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnNgung = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.gcLoai = new DevExpress.XtraGrid.GridControl();
            this.grdLoai = new PathoSoft.Controls.ExtraGridView();
            this.colIDLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTenLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGhiChu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMaSo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTrangThai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLengSTB = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFormatSTB = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTableKetQua = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colManHinhNhapKQ = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtIDLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLengSTB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcLoai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdLoai)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEdit
            // 
            this.pnlEdit.Controls.Add(this.lblIDLoai);
            this.pnlEdit.Controls.Add(this.lblTenLoai);
            this.pnlEdit.Controls.Add(this.lblGhiChu);
            this.pnlEdit.Controls.Add(this.lblMaSo);
            this.pnlEdit.Controls.Add(this.lblTrangThai);
            this.pnlEdit.Controls.Add(this.lblLengSTB);
            this.pnlEdit.Controls.Add(this.lblFormatSTB);
            this.pnlEdit.Controls.Add(this.lblTableKetQua);
            this.pnlEdit.Controls.Add(this.lblManHinhNhapKQ);
            this.pnlEdit.Controls.Add(this.txtIDLoai);
            this.pnlEdit.Controls.Add(this.txtTenLoai);
            this.pnlEdit.Controls.Add(this.txtGhiChu);
            this.pnlEdit.Controls.Add(this.txtMaSo);
            this.pnlEdit.Controls.Add(this.cboTrangThai);
            this.pnlEdit.Controls.Add(this.numLengSTB);
            this.pnlEdit.Controls.Add(this.txtFormatSTB);
            this.pnlEdit.Controls.Add(this.txtTableKetQua);
            this.pnlEdit.Controls.Add(this.cboManHinhNhapKQ);
            this.pnlEdit.Controls.Add(this.btnMoi);
            this.pnlEdit.Controls.Add(this.btnLuu);
            this.pnlEdit.Controls.Add(this.btnNgung);
            this.pnlEdit.Controls.Add(this.btnDong);
            this.pnlEdit.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEdit.Location = new System.Drawing.Point(0, 0);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(1000, 153);
            this.pnlEdit.TabIndex = 2;
            // 
            // lblIDLoai
            // 
            this.lblIDLoai.AutoSize = true;
            this.lblIDLoai.Location = new System.Drawing.Point(12, 15);
            this.lblIDLoai.Name = "lblIDLoai";
            this.lblIDLoai.Size = new System.Drawing.Size(43, 16);
            this.lblIDLoai.TabIndex = 0;
            this.lblIDLoai.Text = "ID loại";
            // 
            // lblTenLoai
            // 
            this.lblTenLoai.AutoSize = true;
            this.lblTenLoai.Location = new System.Drawing.Point(12, 43);
            this.lblTenLoai.Name = "lblTenLoai";
            this.lblTenLoai.Size = new System.Drawing.Size(53, 16);
            this.lblTenLoai.TabIndex = 1;
            this.lblTenLoai.Text = "Tên loại";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(12, 71);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(49, 16);
            this.lblGhiChu.TabIndex = 2;
            this.lblGhiChu.Text = "Ghi chú";
            // 
            // lblMaSo
            // 
            this.lblMaSo.AutoSize = true;
            this.lblMaSo.Location = new System.Drawing.Point(12, 99);
            this.lblMaSo.Name = "lblMaSo";
            this.lblMaSo.Size = new System.Drawing.Size(41, 16);
            this.lblMaSo.TabIndex = 3;
            this.lblMaSo.Text = "Mã số";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(420, 15);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(66, 16);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblLengSTB
            // 
            this.lblLengSTB.AutoSize = true;
            this.lblLengSTB.Location = new System.Drawing.Point(420, 43);
            this.lblLengSTB.Name = "lblLengSTB";
            this.lblLengSTB.Size = new System.Drawing.Size(71, 16);
            this.lblLengSTB.TabIndex = 5;
            this.lblLengSTB.Text = "Độ dài STB";
            // 
            // lblFormatSTB
            // 
            this.lblFormatSTB.AutoSize = true;
            this.lblFormatSTB.Location = new System.Drawing.Point(420, 71);
            this.lblFormatSTB.Name = "lblFormatSTB";
            this.lblFormatSTB.Size = new System.Drawing.Size(75, 16);
            this.lblFormatSTB.TabIndex = 6;
            this.lblFormatSTB.Text = "Format STB";
            // 
            // lblTableKetQua
            // 
            this.lblTableKetQua.AutoSize = true;
            this.lblTableKetQua.Location = new System.Drawing.Point(420, 99);
            this.lblTableKetQua.Name = "lblTableKetQua";
            this.lblTableKetQua.Size = new System.Drawing.Size(81, 16);
            this.lblTableKetQua.TabIndex = 7;
            this.lblTableKetQua.Text = "Bảng kết quả";
            // 
            // lblManHinhNhapKQ
            // 
            this.lblManHinhNhapKQ.AutoSize = true;
            this.lblManHinhNhapKQ.Location = new System.Drawing.Point(420, 127);
            this.lblManHinhNhapKQ.Name = "lblManHinhNhapKQ";
            this.lblManHinhNhapKQ.Size = new System.Drawing.Size(79, 16);
            this.lblManHinhNhapKQ.TabIndex = 8;
            this.lblManHinhNhapKQ.Text = "Màn hình KQ";
            // 
            // txtIDLoai
            // 
            this.txtIDLoai.Location = new System.Drawing.Point(100, 11);
            this.txtIDLoai.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.txtIDLoai.Name = "txtIDLoai";
            this.txtIDLoai.Size = new System.Drawing.Size(120, 23);
            this.txtIDLoai.TabIndex = 9;
            // 
            // txtTenLoai
            // 
            this.txtTenLoai.Location = new System.Drawing.Point(100, 39);
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Size = new System.Drawing.Size(285, 23);
            this.txtTenLoai.TabIndex = 10;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(100, 67);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(285, 23);
            this.txtGhiChu.TabIndex = 11;
            // 
            // txtMaSo
            // 
            this.txtMaSo.Location = new System.Drawing.Point(100, 95);
            this.txtMaSo.Name = "txtMaSo";
            this.txtMaSo.Size = new System.Drawing.Size(120, 23);
            this.txtMaSo.TabIndex = 12;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] {
            "Đang sử dụng",
            "Ngưng"});
            this.cboTrangThai.Location = new System.Drawing.Point(510, 11);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(180, 24);
            this.cboTrangThai.TabIndex = 13;
            // 
            // numLengSTB
            // 
            this.numLengSTB.Location = new System.Drawing.Point(510, 39);
            this.numLengSTB.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numLengSTB.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLengSTB.Name = "numLengSTB";
            this.numLengSTB.Size = new System.Drawing.Size(120, 23);
            this.numLengSTB.TabIndex = 14;
            this.numLengSTB.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtFormatSTB
            // 
            this.txtFormatSTB.Location = new System.Drawing.Point(510, 67);
            this.txtFormatSTB.Name = "txtFormatSTB";
            this.txtFormatSTB.Size = new System.Drawing.Size(180, 23);
            this.txtFormatSTB.TabIndex = 15;
            // 
            // txtTableKetQua
            // 
            this.txtTableKetQua.Location = new System.Drawing.Point(510, 95);
            this.txtTableKetQua.Name = "txtTableKetQua";
            this.txtTableKetQua.Size = new System.Drawing.Size(260, 23);
            this.txtTableKetQua.TabIndex = 16;
            // 
            // cboManHinhNhapKQ
            // 
            this.cboManHinhNhapKQ.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManHinhNhapKQ.Location = new System.Drawing.Point(510, 123);
            this.cboManHinhNhapKQ.Name = "cboManHinhNhapKQ";
            this.cboManHinhNhapKQ.Size = new System.Drawing.Size(260, 24);
            this.cboManHinhNhapKQ.TabIndex = 17;
            // 
            // btnMoi
            // 
            this.btnMoi.Location = new System.Drawing.Point(790, 11);
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.Size = new System.Drawing.Size(85, 28);
            this.btnMoi.TabIndex = 18;
            this.btnMoi.Text = "Thêm mới";
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(790, 43);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(85, 28);
            this.btnLuu.TabIndex = 19;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnNgung
            // 
            this.btnNgung.Location = new System.Drawing.Point(790, 75);
            this.btnNgung.Name = "btnNgung";
            this.btnNgung.Size = new System.Drawing.Size(85, 28);
            this.btnNgung.TabIndex = 20;
            this.btnNgung.Text = "Ngưng";
            this.btnNgung.Click += new System.EventHandler(this.btnNgung_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(790, 107);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(85, 28);
            this.btnDong.TabIndex = 21;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // gcLoai
            // 
            this.gcLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcLoai.Location = new System.Drawing.Point(0, 153);
            this.gcLoai.MainView = this.grdLoai;
            this.gcLoai.Name = "gcLoai";
            this.gcLoai.Size = new System.Drawing.Size(1000, 467);
            this.gcLoai.TabIndex = 1;
            this.gcLoai.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.grdLoai});
            // 
            // grdLoai
            // 
            this.grdLoai.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colIDLoai,
            this.colTenLoai,
            this.colGhiChu,
            this.colMaSo,
            this.colTrangThai,
            this.colLengSTB,
            this.colFormatSTB,
            this.colTableKetQua,
            this.colManHinhNhapKQ});
            this.grdLoai.GridControl = this.gcLoai;
            this.grdLoai.Name = "grdLoai";
            this.grdLoai.OptionsBehavior.Editable = false;
            this.grdLoai.OptionsFind.AlwaysVisible = true;
            this.grdLoai.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            this.grdLoai.OptionsView.ShowAutoFilterRow = true;
            this.grdLoai.OptionsView.ShowGroupPanel = false;
            this.grdLoai.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.grdLoai_RowClick);
            // 
            // colIDLoai
            // 
            this.colIDLoai.Caption = "ID";
            this.colIDLoai.FieldName = "IDLoai";
            this.colIDLoai.Name = "colIDLoai";
            this.colIDLoai.Visible = true;
            this.colIDLoai.VisibleIndex = 0;
            this.colIDLoai.Width = 55;
            // 
            // colTenLoai
            // 
            this.colTenLoai.Caption = "Tên loại";
            this.colTenLoai.FieldName = "TenLoai";
            this.colTenLoai.Name = "colTenLoai";
            this.colTenLoai.Visible = true;
            this.colTenLoai.VisibleIndex = 1;
            this.colTenLoai.Width = 150;
            // 
            // colGhiChu
            // 
            this.colGhiChu.Caption = "Ghi chú";
            this.colGhiChu.FieldName = "GhiChu";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.Visible = true;
            this.colGhiChu.VisibleIndex = 2;
            this.colGhiChu.Width = 175;
            // 
            // colMaSo
            // 
            this.colMaSo.Caption = "Mã số";
            this.colMaSo.FieldName = "MaSo";
            this.colMaSo.Name = "colMaSo";
            this.colMaSo.Visible = true;
            this.colMaSo.VisibleIndex = 3;
            // 
            // colTrangThai
            // 
            this.colTrangThai.Caption = "Trạng thái";
            this.colTrangThai.FieldName = "TrangThai";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Visible = true;
            this.colTrangThai.VisibleIndex = 4;
            this.colTrangThai.Width = 70;
            // 
            // colLengSTB
            // 
            this.colLengSTB.Caption = "Độ dài";
            this.colLengSTB.FieldName = "LengSTB";
            this.colLengSTB.Name = "colLengSTB";
            this.colLengSTB.Visible = true;
            this.colLengSTB.VisibleIndex = 5;
            this.colLengSTB.Width = 65;
            // 
            // colFormatSTB
            // 
            this.colFormatSTB.Caption = "Format STB";
            this.colFormatSTB.FieldName = "FormatSTB";
            this.colFormatSTB.Name = "colFormatSTB";
            this.colFormatSTB.Visible = true;
            this.colFormatSTB.VisibleIndex = 6;
            this.colFormatSTB.Width = 100;
            // 
            // colTableKetQua
            // 
            this.colTableKetQua.Caption = "Bảng kết quả";
            this.colTableKetQua.FieldName = "TableKetQua";
            this.colTableKetQua.Name = "colTableKetQua";
            this.colTableKetQua.Visible = true;
            this.colTableKetQua.VisibleIndex = 7;
            this.colTableKetQua.Width = 150;
            // 
            // colManHinhNhapKQ
            // 
            this.colManHinhNhapKQ.Caption = "Màn hình nhập kết quả";
            this.colManHinhNhapKQ.FieldName = "ManHinhNhapKQ";
            this.colManHinhNhapKQ.Name = "colManHinhNhapKQ";
            this.colManHinhNhapKQ.Visible = true;
            this.colManHinhNhapKQ.VisibleIndex = 8;
            this.colManHinhNhapKQ.Width = 150;
            // 
            // frmLoaiDichVu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.gcLoai);
            this.Controls.Add(this.pnlEdit);
            this.Name = "frmLoaiDichVu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh mục loại dịch vụ và định dạng số tiêu bản";
            this.Load += new System.EventHandler(this.frmLoaiDichVu_Load);
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtIDLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLengSTB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcLoai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdLoai)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblIDLoai;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblMaSo;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblLengSTB;
        private System.Windows.Forms.Label lblFormatSTB;
        private System.Windows.Forms.Label lblTableKetQua;
        private System.Windows.Forms.Label lblManHinhNhapKQ;
        private System.Windows.Forms.NumericUpDown txtIDLoai;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.TextBox txtMaSo;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.NumericUpDown numLengSTB;
        private System.Windows.Forms.TextBox txtFormatSTB;
        private System.Windows.Forms.TextBox txtTableKetQua;
        private System.Windows.Forms.ComboBox cboManHinhNhapKQ;
        private System.Windows.Forms.Button btnMoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnNgung;
        private System.Windows.Forms.Button btnDong;
        private DevExpress.XtraGrid.GridControl gcLoai;
        private PathoSoft.Controls.ExtraGridView grdLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colIDLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colTenLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colGhiChu;
        private DevExpress.XtraGrid.Columns.GridColumn colMaSo;
        private DevExpress.XtraGrid.Columns.GridColumn colTrangThai;
        private DevExpress.XtraGrid.Columns.GridColumn colLengSTB;
        private DevExpress.XtraGrid.Columns.GridColumn colFormatSTB;
        private DevExpress.XtraGrid.Columns.GridColumn colTableKetQua;
        private DevExpress.XtraGrid.Columns.GridColumn colManHinhNhapKQ;
    }
}
