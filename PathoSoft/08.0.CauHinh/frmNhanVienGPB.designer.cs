namespace PathoSoft
{
    partial class frmNhanVienGPB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grdToanVien = new DevExpress.XtraGrid.GridControl();
            this.gvToanVien = new PathoSoft.Controls.ExtraGridView(this.grdToanVien);
            this.colTVMaBS = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTVMaNV = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTVHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTVKhoa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grdGPB = new DevExpress.XtraGrid.GridControl();
            this.gvGPB = new PathoSoft.Controls.ExtraGridView(this.grdGPB);
            this.colGPBMaBS = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBMaNV = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBPhanLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBCKS = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBGhiDe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGPBUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.groupEditor = new DevExpress.XtraEditors.GroupControl();
            this.lblNhanVien = new DevExpress.XtraEditors.LabelControl();
            this.txtNhanVien = new DevExpress.XtraEditors.TextEdit();
            this.lblPhanLoai = new DevExpress.XtraEditors.LabelControl();
            this.cboPhanLoai = new DevExpress.XtraEditors.LookUpEdit();
            this.chkCoChuKySo = new DevExpress.XtraEditors.CheckEdit();
            this.chkChoPhepGhiDe = new DevExpress.XtraEditors.CheckEdit();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnLuu = new DevExpress.XtraEditors.SimpleButton();
            this.btnBo = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaiLai = new DevExpress.XtraEditors.SimpleButton();
            this.btnDong = new DevExpress.XtraEditors.SimpleButton();
            this.lblToanVien = new DevExpress.XtraEditors.LabelControl();
            this.lblGPB = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.grdToanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvToanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdGPB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGPB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupEditor)).BeginInit();
            this.groupEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNhanVien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPhanLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkCoChuKySo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkChoPhepGhiDe.Properties)).BeginInit();
            this.SuspendLayout();
            // grdToanVien
            this.grdToanVien.Location = new System.Drawing.Point(12, 42);
            this.grdToanVien.MainView = this.gvToanVien;
            this.grdToanVien.Name = "grdToanVien";
            this.grdToanVien.Size = new System.Drawing.Size(535, 480);
            this.grdToanVien.TabIndex = 0;
            this.grdToanVien.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvToanVien });
            // gvToanVien
            this.gvToanVien.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colTVMaBS, this.colTVMaNV, this.colTVHoTen, this.colTVKhoa });
            this.gvToanVien.GridControl = this.grdToanVien;
            this.gvToanVien.Name = "gvToanVien";
            this.gvToanVien.OptionsBehavior.Editable = false;
            this.gvToanVien.OptionsView.ShowGroupPanel = false;
            this.gvToanVien.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvToanVien_FocusedRowChanged);
            this.colTVMaBS.Caption = "Mã bác sĩ"; this.colTVMaBS.FieldName = "IDBS"; this.colTVMaBS.Visible = true; this.colTVMaBS.VisibleIndex = 0; this.colTVMaBS.Width = 90;
            this.colTVMaNV.Caption = "Mã nhân viên"; this.colTVMaNV.FieldName = "MaNhanVien"; this.colTVMaNV.Visible = true; this.colTVMaNV.VisibleIndex = 1; this.colTVMaNV.Width = 95;
            this.colTVHoTen.Caption = "Họ tên"; this.colTVHoTen.FieldName = "HoTen"; this.colTVHoTen.Visible = true; this.colTVHoTen.VisibleIndex = 2; this.colTVHoTen.Width = 170;
            this.colTVKhoa.Caption = "Khoa"; this.colTVKhoa.FieldName = "TenKhoa"; this.colTVKhoa.Visible = true; this.colTVKhoa.VisibleIndex = 3; this.colTVKhoa.Width = 150;
            // grdGPB
            this.grdGPB.Location = new System.Drawing.Point(565, 42);
            this.grdGPB.MainView = this.gvGPB;
            this.grdGPB.Name = "grdGPB";
            this.grdGPB.Size = new System.Drawing.Size(650, 480);
            this.grdGPB.TabIndex = 1;
            this.grdGPB.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvGPB });
            // gvGPB
            this.gvGPB.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colGPBMaBS, this.colGPBMaNV, this.colGPBHoTen, this.colGPBPhanLoai,
                this.colGPBCKS, this.colGPBGhiDe, this.colGPBUser });
            this.gvGPB.GridControl = this.grdGPB;
            this.gvGPB.Name = "gvGPB";
            this.gvGPB.OptionsBehavior.Editable = false;
            this.gvGPB.OptionsView.ShowGroupPanel = false;
            this.gvGPB.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvGPB_FocusedRowChanged);
            this.colGPBMaBS.Caption = "Mã bác sĩ"; this.colGPBMaBS.FieldName = "IDBS"; this.colGPBMaBS.Visible = true; this.colGPBMaBS.VisibleIndex = 0; this.colGPBMaBS.Width = 80;
            this.colGPBMaNV.Caption = "Mã NV"; this.colGPBMaNV.FieldName = "MaNhanVien"; this.colGPBMaNV.Visible = true; this.colGPBMaNV.VisibleIndex = 1; this.colGPBMaNV.Width = 80;
            this.colGPBHoTen.Caption = "Họ tên"; this.colGPBHoTen.FieldName = "HoTen"; this.colGPBHoTen.Visible = true; this.colGPBHoTen.VisibleIndex = 2; this.colGPBHoTen.Width = 165;
            this.colGPBPhanLoai.Caption = "Phân loại"; this.colGPBPhanLoai.FieldName = "TenPhanLoai"; this.colGPBPhanLoai.Visible = true; this.colGPBPhanLoai.VisibleIndex = 3; this.colGPBPhanLoai.Width = 100;
            this.colGPBCKS.Caption = "Dùng CKS"; this.colGPBCKS.FieldName = "CoChuKySo"; this.colGPBCKS.Visible = true; this.colGPBCKS.VisibleIndex = 4; this.colGPBCKS.Width = 65;
            this.colGPBGhiDe.Caption = "Ghi đè"; this.colGPBGhiDe.FieldName = "ChoPhepGhiDe"; this.colGPBGhiDe.Visible = true; this.colGPBGhiDe.VisibleIndex = 5; this.colGPBGhiDe.Width = 65;
            this.colGPBUser.Caption = "Đã tạo user"; this.colGPBUser.FieldName = "DaTaoUser"; this.colGPBUser.Visible = true; this.colGPBUser.VisibleIndex = 6; this.colGPBUser.Width = 85;
            // groupEditor
            this.groupEditor.Controls.Add(this.lblNhanVien);
            this.groupEditor.Controls.Add(this.txtNhanVien);
            this.groupEditor.Controls.Add(this.lblPhanLoai);
            this.groupEditor.Controls.Add(this.cboPhanLoai);
            this.groupEditor.Controls.Add(this.chkCoChuKySo);
            this.groupEditor.Controls.Add(this.chkChoPhepGhiDe);
            this.groupEditor.Controls.Add(this.btnThem);
            this.groupEditor.Controls.Add(this.btnLuu);
            this.groupEditor.Controls.Add(this.btnBo);
            this.groupEditor.Location = new System.Drawing.Point(12, 535);
            this.groupEditor.Name = "groupEditor";
            this.groupEditor.Size = new System.Drawing.Size(1203, 105);
            this.groupEditor.Text = "Thông tin được phép cập nhật";
            this.lblNhanVien.Location = new System.Drawing.Point(18, 38); this.lblNhanVien.Text = "Nhân viên:";
            this.txtNhanVien.Location = new System.Drawing.Point(82, 35); this.txtNhanVien.Size = new System.Drawing.Size(285, 22); this.txtNhanVien.Properties.ReadOnly = true;
            this.lblPhanLoai.Location = new System.Drawing.Point(389, 38); this.lblPhanLoai.Text = "Phân loại:";
            this.cboPhanLoai.Location = new System.Drawing.Point(454, 35); this.cboPhanLoai.Size = new System.Drawing.Size(190, 22);
            this.cboPhanLoai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.cboPhanLoai.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TenPhanLoai", "Phân loại") });
            this.cboPhanLoai.Properties.NullText = "-- Chọn phân loại --";
            this.chkCoChuKySo.Location = new System.Drawing.Point(670, 35); this.chkCoChuKySo.Size = new System.Drawing.Size(145, 22); this.chkCoChuKySo.Properties.Caption = "Có dùng chữ ký số";
            this.chkChoPhepGhiDe.Location = new System.Drawing.Point(670, 67); this.chkChoPhepGhiDe.Size = new System.Drawing.Size(157, 22); this.chkChoPhepGhiDe.Properties.Caption = "Cho phép ghi đè kết quả";
            this.btnThem.Location = new System.Drawing.Point(838, 31); this.btnThem.Size = new System.Drawing.Size(105, 32); this.btnThem.Text = "Thêm vào GPB"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLuu.Location = new System.Drawing.Point(951, 31); this.btnLuu.Size = new System.Drawing.Size(105, 32); this.btnLuu.Text = "Lưu cập nhật"; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnBo.Location = new System.Drawing.Point(1064, 31); this.btnBo.Size = new System.Drawing.Size(105, 32); this.btnBo.Text = "Bỏ khỏi GPB"; this.btnBo.Click += new System.EventHandler(this.btnBo_Click);
            // labels/actions
            this.lblToanVien.Location = new System.Drawing.Point(12, 17); this.lblToanVien.Text = "Danh sách nhân viên toàn viện chưa thuộc GPB";
            this.lblGPB.Location = new System.Drawing.Point(565, 17); this.lblGPB.Text = "Danh sách nhân viên GPB";
            this.btnTaiLai.Location = new System.Drawing.Point(988, 652); this.btnTaiLai.Size = new System.Drawing.Size(105, 34); this.btnTaiLai.Text = "Tải lại"; this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);
            this.btnDong.Location = new System.Drawing.Point(1110, 652); this.btnDong.Size = new System.Drawing.Size(105, 34); this.btnDong.Text = "Đóng"; this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 700);
            this.Controls.Add(this.lblToanVien); this.Controls.Add(this.lblGPB);
            this.Controls.Add(this.grdToanVien); this.Controls.Add(this.grdGPB);
            this.Controls.Add(this.groupEditor); this.Controls.Add(this.btnTaiLai); this.Controls.Add(this.btnDong);
            this.Name = "frmNhanVienGPB";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách bác sĩ / nhân viên GPB";
            this.Load += new System.EventHandler(this.frmNhanVienGPB_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdToanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvToanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdGPB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGPB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupEditor)).EndInit();
            this.groupEditor.ResumeLayout(false); this.groupEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNhanVien.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPhanLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkCoChuKySo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkChoPhepGhiDe.Properties)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private DevExpress.XtraGrid.GridControl grdToanVien;
        private PathoSoft.Controls.ExtraGridView gvToanVien;
        private DevExpress.XtraGrid.Columns.GridColumn colTVMaBS;
        private DevExpress.XtraGrid.Columns.GridColumn colTVMaNV;
        private DevExpress.XtraGrid.Columns.GridColumn colTVHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colTVKhoa;
        private DevExpress.XtraGrid.GridControl grdGPB;
        private PathoSoft.Controls.ExtraGridView gvGPB;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBMaBS;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBMaNV;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBPhanLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBCKS;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBGhiDe;
        private DevExpress.XtraGrid.Columns.GridColumn colGPBUser;
        private DevExpress.XtraEditors.GroupControl groupEditor;
        private DevExpress.XtraEditors.LabelControl lblNhanVien;
        private DevExpress.XtraEditors.TextEdit txtNhanVien;
        private DevExpress.XtraEditors.LabelControl lblPhanLoai;
        private DevExpress.XtraEditors.LookUpEdit cboPhanLoai;
        private DevExpress.XtraEditors.CheckEdit chkCoChuKySo;
        private DevExpress.XtraEditors.CheckEdit chkChoPhepGhiDe;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnLuu;
        private DevExpress.XtraEditors.SimpleButton btnBo;
        private DevExpress.XtraEditors.SimpleButton btnTaiLai;
        private DevExpress.XtraEditors.SimpleButton btnDong;
        private DevExpress.XtraEditors.LabelControl lblToanVien;
        private DevExpress.XtraEditors.LabelControl lblGPB;
    }
}
