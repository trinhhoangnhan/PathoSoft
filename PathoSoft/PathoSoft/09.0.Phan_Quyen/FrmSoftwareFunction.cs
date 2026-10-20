// File: PathoSoft/09.0.Phan_Quyen/FrmSoftwareFunction.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Preview and synchronize all menus/forms/actions atomically; map forms and export complete or per-screen SQL registration.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class FrmSoftwareFunction : XtraForm
    {
        private readonly MenuSynchronizationScanner _scanner = new MenuSynchronizationScanner();
        private readonly MenuSynchronizationBus _bus = new MenuSynchronizationBus();
        private MenuSyncSnapshotDto _snapshot;
        private bool _binding;
        private bool _synchronizing;

        public FrmSoftwareFunction()
        {
            InitializeComponent();
        }

        private void FrmSoftwareFunction_Load(object sender, EventArgs e)
        {
            ScanMenus();
        }

        private void btnScan_Click(object sender, EventArgs e) { ScanMenus(); }
        private void btnClose_Click(object sender, EventArgs e) { Close(); }

        private void ScanMenus()
        {
            try
            {
                var main = ResolveMainForm();
                if (main == null) throw new InvalidOperationException("Không tìm thấy màn hình chính để quét Ribbon menu.");
                UseWaitCursor = true;
                var scanned = _scanner.Scan(main);
                _snapshot = scanned;
                _binding = true;
                comForm.Properties.DataSource = _scanner.FormTypes.Select(t => new { FormName = t.Name, FullName = t.FullName }).ToList();
                lookupFunctions.Properties.DataSource = _snapshot.Nodes;
                lookupFunctions.EditValue = null;
                treeFunctions.ExpandAll();
                _binding = false;
                ApplySearch();
                if (!string.IsNullOrWhiteSpace(_scanner.DatabaseWarning)) lblStatus.Text = _scanner.DatabaseWarning;
            }
            catch (Exception ex)
            {
                // Never leave an old snapshot available for synchronization after a failed new scan.
                _snapshot = null;
                gridMenus.DataSource = null;
                gridActions.DataSource = null;
                lookupFunctions.Properties.DataSource = null;
                lblStatus.Text = "Quét thất bại; chưa có dữ liệu để đồng bộ.";
                Error("Quét menu", ex);
            }
            finally { _binding = false; UseWaitCursor = false; UpdateButtons(); }
        }

        private frmFromMain ResolveMainForm()
        {
            return MdiParent as frmFromMain ?? Owner as frmFromMain
                ?? Application.OpenForms.OfType<frmFromMain>().FirstOrDefault();
        }

        private void txtSearch_EditValueChanged(object sender, EventArgs e) { if (!_binding) ApplySearch(); }
        private void lookupFunctions_EditValueChanged(object sender, EventArgs e) { if (!_binding) ApplySearch(); }
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            _binding = true;
            txtSearch.EditValue = null;
            lookupFunctions.EditValue = null;
            _binding = false;
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (_snapshot == null) return;
            string query = txtSearch.Text.Trim();
            string key = Convert.ToString(lookupFunctions.EditValue);
            var menus = _snapshot.Nodes.Where(n => n.FunctionType == "MenuItem");
            if (!string.IsNullOrEmpty(key))
            {
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { key };
                // All ancestors are present in the four-level tree; no substring matching of keys.
                for (int i = 0; i < 3; i++)
                    foreach (var n in _snapshot.Nodes.Where(n => keys.Contains(n.ParentNodeKey ?? "")).ToList()) keys.Add(n.NodeKey);
                menus = menus.Where(n => keys.Contains(n.NodeKey));
            }
            if (query.Length > 0)
                menus = menus.Where(n => new[] { n.FunctionName, n.FunctionCode, n.FormName, n.ControlName,
                    n.CategoryName, n.PageName, n.GroupName, n.HandlerName }.Any(s => (s ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0));
            gridMenus.DataSource = menus.ToList();
            ShowSelectedMenu();
            int total = _snapshot.Nodes.Count(n => n.FunctionType == "MenuItem");
            int forms = _snapshot.Nodes.Where(n => n.FunctionType == "MenuItem" && !string.IsNullOrEmpty(n.FormName))
                .Select(n => n.FormName).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            lblSummary.Text = string.Format("{0} menu • {1} màn hình • {2} action (gồm VIEW). Đồng bộ toàn bộ, kể cả menu đang bị ẩn hoặc đang lọc.", total, forms, _snapshot.Actions.Count);
            lblStatus.Text = "Sẵn sàng. Các quyền của SysAdmin được cấp cùng transaction; không xóa menu/action ngoài lần quét.";
            UpdateButtons();
        }

        private MenuSyncNodeDto SelectedMenu { get { return viewMenus.GetFocusedRow() as MenuSyncNodeDto; } }
        private void viewMenus_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) { ShowSelectedMenu(); }

        private void ShowSelectedMenu()
        {
            var node = SelectedMenu;
            _binding = true;
            var type = node == null ? null : _scanner.ResolveForm(node.FormName);
            comForm.EditValue = type == null ? null : type.FullName;
            gridActions.DataSource = node == null || _snapshot == null ? null :
                _snapshot.Actions.Where(a => a.FunctionNodeKey == node.NodeKey).ToList();
            lblSelected.Text = node == null ? "Chọn một menu để xem action và gán màn hình." : node.DisplayName;
            _binding = false;
            UpdateButtons();
        }

        private void btnAssignForm_Click(object sender, EventArgs e)
        {
            var node = SelectedMenu;
            if (node == null || _snapshot == null) return;
            var type = _scanner.ResolveForm(Convert.ToString(comForm.EditValue));
            if (type == null) { XtraMessageBox.Show(this, "Chọn màn hình cần gán.", "Gán màn hình"); return; }
            try
            {
                _scanner.AssignForm(_snapshot, node, type);
                RefreshAssignedMenu();
            }
            catch (Exception ex) { Error("Quét action của màn hình", ex); }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            var node = SelectedMenu;
            if (node == null || _snapshot == null) return;
            _scanner.AssignForm(_snapshot, node, null);
            RefreshAssignedMenu();
        }

        private void RefreshAssignedMenu()
        {
            gridMenus.RefreshDataSource();
            treeFunctions.RefreshDataSource();
            ShowSelectedMenu();
            int total = _snapshot.Nodes.Count(n => n.FunctionType == "MenuItem");
            lblSummary.Text = string.Format("{0} menu • {1} action. Ánh xạ đã đổi ở bản xem trước; chọn Đồng bộ toàn bộ để lưu DB.", total, _snapshot.Actions.Count);
        }

        private async void btnSyncAll_Click(object sender, EventArgs e)
        {
            if (_snapshot == null || _synchronizing) return;
            try { _bus.Validate(_snapshot); }
            catch (Exception ex) { Error("Kiểm tra dữ liệu", ex); return; }
            _synchronizing = true;
            SetBusy(true);
            lblStatus.Text = "Đang đồng bộ menu, màn hình, action và quyền SysAdmin vào database GPB...";
            try
            {
                // Only the new DAO connection runs on the worker. No form/control/legacy shared connection is used there.
                string actor = UserDTO.LoginName;
                var snapshot = _snapshot;
                var result = await Task.Run(() => _bus.Synchronize(snapshot, actor));
                foreach (var node in snapshot.Nodes) node.IsExistsInDB = true;
                foreach (var node in snapshot.Nodes.Where(n => n.FunctionType == "MenuItem"))
                    node.StatusText = string.IsNullOrEmpty(node.FormName) ? "Đã có trong DB — menu chưa gán form / tác vụ" : "Đã có trong DB — có form";
                gridMenus.RefreshDataSource();
                string message = string.Format("Đồng bộ hoàn tất: {0} menu, {1} action.\nSysAdmin: {2} quyền menu, {3} quyền action.",
                    result.MenuCount, result.ActionCount, result.MenuGrantCount, result.ActionGrantCount);
                try { var main = ResolveMainForm(); if (main != null) main.RefreshMenuPermissions(); }
                catch (Exception ex) { message += "\nChưa làm mới menu trên giao diện: " + ex.Message + "\nĐăng nhập lại để nạp quyền mới."; }
                lblStatus.Text = "Đồng bộ đã hoàn tất trên DB GPB.";
                XtraMessageBox.Show(this, message, "Đồng bộ hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Đồng bộ chưa được xác nhận hoàn tất. Có thể chạy lại an toàn; SP không thêm trùng.";
                Error("Đồng bộ menu", ex);
            }
            finally { _synchronizing = false; SetBusy(false); }
        }

        private void btnExportScreen_Click(object sender, EventArgs e) { ExportSql(false); }
        private void btnExportAll_Click(object sender, EventArgs e) { ExportSql(true); }
        private void ExportSql(bool all)
        {
            if (_snapshot == null || (!all && SelectedMenu == null)) return;
            try
            {
                string key = all ? null : SelectedMenu.NodeKey;
                string script = _bus.BuildRegistrationScript(_snapshot, key);
                using (var dialog = new XtraSaveFileDialog())
                {
                    dialog.Title = "Lưu script trong thư mục database của source triển khai";
                    dialog.Filter = "SQL script (*.sql)|*.sql";
                    dialog.FileName = "GPB_PQ_Register_" + (all ? "AllMenus" : SelectedMenu.ControlName)
                        + "_v2026.10.18.11.sql";
                    dialog.DefaultExt = "sql";
                    dialog.AddExtension = true;
                    if (Directory.Exists(Path.Combine(Application.StartupPath, "database")))
                        dialog.InitialDirectory = Path.Combine(Application.StartupPath, "database");
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllText(dialog.FileName, script, new UTF8Encoding(true));
                    lblStatus.Text = "Đã xuất script đăng ký menu, form, action và cấp quyền SysAdmin: " + dialog.FileName;
                }
            }
            catch (Exception ex) { Error("Xuất script", ex); }
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            pnlToolbar.Enabled = !busy;
            pnlSearch.Enabled = !busy;
            pnlContent.Enabled = !busy;
            pnlMapping.Enabled = !busy;
            pnlActions.Enabled = !busy;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool ready = _snapshot != null && !_synchronizing;
            btnSyncAll.Enabled = ready;
            btnExportAll.Enabled = ready;
            btnExportScreen.Enabled = ready && SelectedMenu != null;
            btnAssignForm.Enabled = ready && SelectedMenu != null;
            btnClearForm.Enabled = ready && SelectedMenu != null;
        }

        private void FrmSoftwareFunction_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_synchronizing)
            {
                e.Cancel = true;
                lblStatus.Text = "Đang chờ DB hoàn tất đồng bộ; vui lòng chờ phản hồi.";
            }
        }

        private void Error(string action, Exception ex)
        {
            XtraMessageBox.Show(this, action + ": " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
