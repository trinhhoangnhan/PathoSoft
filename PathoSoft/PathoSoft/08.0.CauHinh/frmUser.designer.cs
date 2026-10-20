// File: PathoSoft/08.0.CauHinh/frmUser.designer.cs
// Version: v2026.10.16.26
// Updated: 2026-10-16
// Changes: Display granted/not-granted permission status in the user grid.

namespace PathoSoft
{
    partial class frmUser
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupEdit = new DevExpress.XtraEditors.GroupControl();
            this.cboNhanVien = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.gvNhanVien = new PathoSoft.Controls.ExtraGridView();
            this.colNVId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNVMa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNVHoTen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNVLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNVDaTaoUser = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtUserID = new DevExpress.XtraEditors.TextEdit();
            this.txtMatKhau = new DevExpress.XtraEditors.TextEdit();
            this.txtTenUser = new DevExpress.XtraEditors.TextEdit();
            this.txtPhanLoai = new DevExpress.XtraEditors.TextEdit();
            this.txtCDate = new DevExpress.XtraEditors.TextEdit();
            this.chkTinhTrang = new DevExpress.XtraEditors.CheckEdit();
            this.chkChoPhepGhiDe = new DevExpress.XtraEditors.CheckEdit();
            this.lblNhanVien = new DevExpress.XtraEditors.LabelControl();
            this.lblUser = new DevExpress.XtraEditors.LabelControl();
            this.lblPassword = new DevExpress.XtraEditors.LabelControl();
            this.lblFullName = new DevExpress.XtraEditors.LabelControl();
            this.lblPhanLoai = new DevExpress.XtraEditors.LabelControl();
            this.lblCreated = new DevExpress.XtraEditors.LabelControl();
            this.btnThem = new DevExpress.XtraEditors.SimpleButton();
            this.btnLamMoi = new DevExpress.XtraEditors.SimpleButton();
            this.btnCapNhat = new DevExpress.XtraEditors.SimpleButton();
            this.btnThoat = new DevExpress.XtraEditors.SimpleButton();
            this.grdUser = new DevExpress.XtraGrid.GridControl();
            this.gvUser = new PathoSoft.Controls.ExtraGridView(this.grdUser);
            this.colUserLogin = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserFullName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserEmployee = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserLoai = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserActive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUserPermissionStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.groupEdit)).BeginInit();
            this.groupEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboNhanVien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvNhanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMatKhau.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhanLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTinhTrang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkChoPhepGhiDe.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUser)).BeginInit();
            this.SuspendLayout();
            // groupEdit
            this.groupEdit.Controls.Add(this.cboNhanVien); this.groupEdit.Controls.Add(this.txtUserID);
            this.groupEdit.Controls.Add(this.txtMatKhau); this.groupEdit.Controls.Add(this.txtTenUser);
            this.groupEdit.Controls.Add(this.txtPhanLoai); this.groupEdit.Controls.Add(this.txtCDate);
            this.groupEdit.Controls.Add(this.chkTinhTrang); this.groupEdit.Controls.Add(this.chkChoPhepGhiDe); this.groupEdit.Controls.Add(this.lblNhanVien);
            this.groupEdit.Controls.Add(this.lblUser); this.groupEdit.Controls.Add(this.lblPassword);
            this.groupEdit.Controls.Add(this.lblFullName); this.groupEdit.Controls.Add(this.lblPhanLoai);
            this.groupEdit.Controls.Add(this.lblCreated); this.groupEdit.Controls.Add(this.btnThem);
            this.groupEdit.Controls.Add(this.btnLamMoi); this.groupEdit.Controls.Add(this.btnCapNhat);
            this.groupEdit.Controls.Add(this.btnThoat);
            this.groupEdit.Location = new System.Drawing.Point(12, 12); this.groupEdit.Name = "groupEdit";
            this.groupEdit.Size = new System.Drawing.Size(430, 552); this.groupEdit.Text = "Tài khoản nhân viên GPB";
            // cboNhanVien
            this.cboNhanVien.Location = new System.Drawing.Point(125, 42); this.cboNhanVien.Name = "cboNhanVien"; this.cboNhanVien.Size = new System.Drawing.Size(280, 22);
            this.cboNhanVien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.cboNhanVien.Properties.NullText = "-- Chọn nhân viên GPB --"; this.cboNhanVien.Properties.PopupView = this.gvNhanVien;
            this.cboNhanVien.EditValueChanged += new System.EventHandler(this.cboNhanVien_EditValueChanged);
            this.gvNhanVien.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colNVId, this.colNVMa, this.colNVHoTen, this.colNVLoai, this.colNVDaTaoUser });
            this.gvNhanVien.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus; this.gvNhanVien.Name = "gvNhanVien";
            this.gvNhanVien.OptionsSelection.EnableAppearanceFocusedCell = false; this.gvNhanVien.OptionsView.ShowGroupPanel = false;
            this.colNVId.Caption = "Mã BS"; this.colNVId.FieldName = "IDBS"; this.colNVId.Visible = true; this.colNVId.VisibleIndex = 0;
            this.colNVMa.Caption = "Mã NV"; this.colNVMa.FieldName = "MaNhanVien"; this.colNVMa.Visible = true; this.colNVMa.VisibleIndex = 1;
            this.colNVHoTen.Caption = "Họ tên"; this.colNVHoTen.FieldName = "HoTen"; this.colNVHoTen.Visible = true; this.colNVHoTen.VisibleIndex = 2; this.colNVHoTen.Width = 160;
            this.colNVLoai.Caption = "Phân loại"; this.colNVLoai.FieldName = "TenPhanLoai"; this.colNVLoai.Visible = true; this.colNVLoai.VisibleIndex = 3;
            this.colNVDaTaoUser.Caption = "Đã tạo user"; this.colNVDaTaoUser.FieldName = "DaTaoUser"; this.colNVDaTaoUser.Visible = true; this.colNVDaTaoUser.VisibleIndex = 4;
            // labels/editors
            this.lblNhanVien.Location = new System.Drawing.Point(20, 45); this.lblNhanVien.Name = "lblNhanVien"; this.lblNhanVien.Text = "Nhân viên GPB:";
            this.lblUser.Location = new System.Drawing.Point(20, 84); this.lblUser.Name = "lblUser"; this.lblUser.Text = "Tên đăng nhập:";
            this.txtUserID.Location = new System.Drawing.Point(125, 81); this.txtUserID.Name = "txtUserID"; this.txtUserID.Size = new System.Drawing.Size(280, 22);
            this.lblPassword.Location = new System.Drawing.Point(20, 123); this.lblPassword.Name = "lblPassword"; this.lblPassword.Text = "Mật khẩu:";
            this.txtMatKhau.Location = new System.Drawing.Point(125, 120); this.txtMatKhau.Name = "txtMatKhau"; this.txtMatKhau.Size = new System.Drawing.Size(280, 22); this.txtMatKhau.Properties.UseSystemPasswordChar = true;
            this.lblFullName.Location = new System.Drawing.Point(20, 162); this.lblFullName.Name = "lblFullName"; this.lblFullName.Text = "Họ tên:";
            this.txtTenUser.Location = new System.Drawing.Point(125, 159); this.txtTenUser.Name = "txtTenUser"; this.txtTenUser.Size = new System.Drawing.Size(280, 22); this.txtTenUser.Properties.ReadOnly = true;
            this.lblPhanLoai.Location = new System.Drawing.Point(20, 201); this.lblPhanLoai.Name = "lblPhanLoai"; this.lblPhanLoai.Text = "Phân loại:";
            this.txtPhanLoai.Location = new System.Drawing.Point(125, 198); this.txtPhanLoai.Name = "txtPhanLoai"; this.txtPhanLoai.Size = new System.Drawing.Size(280, 22); this.txtPhanLoai.Properties.ReadOnly = true;
            this.lblCreated.Location = new System.Drawing.Point(20, 240); this.lblCreated.Name = "lblCreated"; this.lblCreated.Text = "Ngày tạo:";
            this.txtCDate.Location = new System.Drawing.Point(125, 237); this.txtCDate.Name = "txtCDate"; this.txtCDate.Size = new System.Drawing.Size(280, 22); this.txtCDate.Properties.ReadOnly = true;
            this.chkTinhTrang.Location = new System.Drawing.Point(123, 276); this.chkTinhTrang.Name = "chkTinhTrang"; this.chkTinhTrang.Size = new System.Drawing.Size(180, 22); this.chkTinhTrang.Properties.Caption = "Đang hoạt động";
            this.chkChoPhepGhiDe.Location = new System.Drawing.Point(123, 299); this.chkChoPhepGhiDe.Name = "chkChoPhepGhiDe"; this.chkChoPhepGhiDe.Size = new System.Drawing.Size(245, 22); this.chkChoPhepGhiDe.Properties.Caption = "Cho phép ghi đè kết quả";
            // buttons
            this.btnThem.Location = new System.Drawing.Point(20, 330); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(105, 36); this.btnThem.Text = "Lưu"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(137, 330); this.btnLamMoi.Name = "btnLamMoi"; this.btnLamMoi.Size = new System.Drawing.Size(105, 36); this.btnLamMoi.Text = "Thêm mới"; this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnCapNhat.Location = new System.Drawing.Point(254, 330); this.btnCapNhat.Name = "btnCapNhat"; this.btnCapNhat.Size = new System.Drawing.Size(151, 36); this.btnCapNhat.Text = "Ngưng tài khoản"; this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            this.btnThoat.Location = new System.Drawing.Point(300, 495); this.btnThoat.Name = "btnThoat"; this.btnThoat.Size = new System.Drawing.Size(105, 36); this.btnThoat.Text = "Đóng"; this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // grdUser
            this.grdUser.Location = new System.Drawing.Point(454, 12); this.grdUser.MainView = this.gvUser; this.grdUser.Name = "grdUser"; this.grdUser.Size = new System.Drawing.Size(735, 552);
            this.grdUser.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.gvUser });
            this.gvUser.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colUserLogin, this.colUserFullName, this.colUserEmployee, this.colUserLoai, this.colUserActive, this.colUserPermissionStatus });
            this.gvUser.GridControl = this.grdUser; this.gvUser.Name = "gvUser"; this.gvUser.OptionsBehavior.Editable = false; this.gvUser.OptionsView.ShowGroupPanel = false;
            this.gvUser.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvUser_FocusedRowChanged);
            this.colUserLogin.Caption = "Tên đăng nhập"; this.colUserLogin.FieldName = "LoginName"; this.colUserLogin.Visible = true; this.colUserLogin.VisibleIndex = 0; this.colUserLogin.Width = 120;
            this.colUserFullName.Caption = "Họ tên"; this.colUserFullName.FieldName = "FullName"; this.colUserFullName.Visible = true; this.colUserFullName.VisibleIndex = 1; this.colUserFullName.Width = 190;
            this.colUserEmployee.Caption = "Mã nhân viên"; this.colUserEmployee.FieldName = "MaNhanVien"; this.colUserEmployee.Visible = true; this.colUserEmployee.VisibleIndex = 2; this.colUserEmployee.Width = 100;
            this.colUserLoai.Caption = "Phân loại"; this.colUserLoai.FieldName = "TenPhanLoai"; this.colUserLoai.Visible = true; this.colUserLoai.VisibleIndex = 3; this.colUserLoai.Width = 110;
            this.colUserActive.Caption = "Hoạt động"; this.colUserActive.FieldName = "IsActive"; this.colUserActive.Visible = true; this.colUserActive.VisibleIndex = 4; this.colUserActive.Width = 70;
            this.colUserPermissionStatus.Caption = "Trạng thái phân quyền";
            this.colUserPermissionStatus.FieldName = "TrangThaiPhanQuyen";
            this.colUserPermissionStatus.Name = "colUserPermissionStatus";
            this.colUserPermissionStatus.OptionsColumn.AllowEdit = false;
            this.colUserPermissionStatus.OptionsColumn.ReadOnly = true;
            this.colUserPermissionStatus.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.colUserPermissionStatus.Visible = true;
            this.colUserPermissionStatus.VisibleIndex = 5;
            this.colUserPermissionStatus.Width = 145;
            // frmUser
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 576); this.Controls.Add(this.groupEdit); this.Controls.Add(this.grdUser);
            this.Name = "frmUser"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Quản lý người dùng PathoSoft";
            this.Load += new System.EventHandler(this.frmUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupEdit)).EndInit(); this.groupEdit.ResumeLayout(false); this.groupEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboNhanVien.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.gvNhanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtMatKhau.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenUser.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.txtPhanLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCDate.Properties)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.chkTinhTrang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkChoPhepGhiDe.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdUser)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.gvUser)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.GroupControl groupEdit;
        private DevExpress.XtraEditors.SearchLookUpEdit cboNhanVien;
        private PathoSoft.Controls.ExtraGridView gvNhanVien;
        private DevExpress.XtraGrid.Columns.GridColumn colNVId;
        private DevExpress.XtraGrid.Columns.GridColumn colNVMa;
        private DevExpress.XtraGrid.Columns.GridColumn colNVHoTen;
        private DevExpress.XtraGrid.Columns.GridColumn colNVLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colNVDaTaoUser;
        private DevExpress.XtraEditors.TextEdit txtUserID;
        private DevExpress.XtraEditors.TextEdit txtMatKhau;
        private DevExpress.XtraEditors.TextEdit txtTenUser;
        private DevExpress.XtraEditors.TextEdit txtPhanLoai;
        private DevExpress.XtraEditors.TextEdit txtCDate;
        private DevExpress.XtraEditors.CheckEdit chkTinhTrang;
        private DevExpress.XtraEditors.CheckEdit chkChoPhepGhiDe;
        private DevExpress.XtraEditors.LabelControl lblNhanVien;
        private DevExpress.XtraEditors.LabelControl lblUser;
        private DevExpress.XtraEditors.LabelControl lblPassword;
        private DevExpress.XtraEditors.LabelControl lblFullName;
        private DevExpress.XtraEditors.LabelControl lblPhanLoai;
        private DevExpress.XtraEditors.LabelControl lblCreated;
        private DevExpress.XtraEditors.SimpleButton btnThem;
        private DevExpress.XtraEditors.SimpleButton btnLamMoi;
        private DevExpress.XtraEditors.SimpleButton btnCapNhat;
        private DevExpress.XtraEditors.SimpleButton btnThoat;
        private DevExpress.XtraGrid.GridControl grdUser;
        private PathoSoft.Controls.ExtraGridView gvUser;
        private DevExpress.XtraGrid.Columns.GridColumn colUserLogin;
        private DevExpress.XtraGrid.Columns.GridColumn colUserFullName;
        private DevExpress.XtraGrid.Columns.GridColumn colUserEmployee;
        private DevExpress.XtraGrid.Columns.GridColumn colUserLoai;
        private DevExpress.XtraGrid.Columns.GridColumn colUserActive;
        private DevExpress.XtraGrid.Columns.GridColumn colUserPermissionStatus;
    }
}
