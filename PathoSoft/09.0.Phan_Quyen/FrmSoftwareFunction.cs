using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class FrmSoftwareFunction : XtraForm
    {
        private readonly SoftwareFunctionBus _bus;
        private readonly FunctionActionBus _actionBus;
        private readonly FormMainScanner _scanner;
        private BindingList<SoftwareFunctionDto> _bindingData;
        private BindingList<SoftwareFunctionDto> _displayData;
        private bool _isUpdatingGridCheck;

        public FrmSoftwareFunction()
        {
            InitializeComponent();
            _bus = new SoftwareFunctionBus();
            _actionBus = new FunctionActionBus();
            _scanner = new FormMainScanner();
            _bindingData = new BindingList<SoftwareFunctionDto>();
            _displayData = new BindingList<SoftwareFunctionDto>();
        }

        private void FrmSoftwareFunction_Load(object sender, EventArgs e)
        {
            ReloadFunctions();
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ReloadFunctions();
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(true);
        }

        private void btnUnselectAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(false);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DeleteAllData();
        }

        private void ReloadFunctions()
        {
            try
            {
                Form mainForm = ResolveMainForm();
                List<SoftwareFunctionDto> scanned = _scanner.ScanFromMainForm(mainForm);
                List<SoftwareFunctionDto> merged = _bus.MergeScannedFunctionsWithDb(scanned);
                PopulateHierarchyNames(merged);

                _bindingData = new BindingList<SoftwareFunctionDto>(merged);
                _displayData = new BindingList<SoftwareFunctionDto>(merged
                    .Where(x => x != null
                        && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => x.CategoryName)
                    .ThenBy(x => x.PageName)
                    .ThenBy(x => x.GroupName)
                    .ThenBy(x => x.SortOrder)
                    .ThenBy(x => x.FunctionName)
                    .ToList());

                grdFunctions.DataSource = _displayData;
                viewFunctions.BestFitColumns();
                viewFunctions.ExpandAllGroups();
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách chức năng", ex);
            }
        }

        private void PopulateHierarchyNames(List<SoftwareFunctionDto> functions)
        {
            Dictionary<string, SoftwareFunctionDto> nodeMap = functions
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.NodeKey))
                .GroupBy(x => x.NodeKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            foreach (SoftwareFunctionDto menuItem in functions.Where(x => x != null
                && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)))
            {
                SoftwareFunctionDto group = FindNode(nodeMap, menuItem.ParentNodeKey);
                SoftwareFunctionDto page = FindNode(nodeMap, group == null ? null : group.ParentNodeKey);
                SoftwareFunctionDto category = FindNode(nodeMap, page == null ? null : page.ParentNodeKey);

                menuItem.GroupName = ResolveHierarchyName(group, "(Không nhóm)");
                menuItem.PageName = ResolveHierarchyName(page, "(Không trang)");
                menuItem.CategoryName = ResolveHierarchyName(category, "(Không phân hệ)");
            }
        }

        private SoftwareFunctionDto FindNode(
            Dictionary<string, SoftwareFunctionDto> nodeMap,
            string nodeKey)
        {
            if (string.IsNullOrWhiteSpace(nodeKey))
            {
                return null;
            }

            SoftwareFunctionDto node;
            return nodeMap.TryGetValue(nodeKey, out node) ? node : null;
        }

        private string ResolveHierarchyName(SoftwareFunctionDto node, string fallback)
        {
            if (node == null)
            {
                return fallback;
            }

            return !string.IsNullOrWhiteSpace(node.FunctionName)
                ? node.FunctionName
                : !string.IsNullOrWhiteSpace(node.ControlName)
                    ? node.ControlName
                    : fallback;
        }

        private void viewFunctions_CellValueChanging(object sender,
            DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (_isUpdatingGridCheck || e.Column != colIsChecked)
            {
                return;
            }

            SoftwareFunctionDto selected = viewFunctions.GetRow(e.RowHandle) as SoftwareFunctionDto;
            if (selected == null)
            {
                return;
            }

            bool isChecked = Convert.ToBoolean(e.Value);
            _isUpdatingGridCheck = true;
            try
            {
                selected.IsChecked = isChecked;
                SetDescendantsChecked(selected.NodeKey, isChecked);
                if (isChecked)
                {
                    CheckAllParents(selected.ParentNodeKey);
                }
                else
                {
                    RefreshParentCheckState(selected.ParentNodeKey);
                }

                viewFunctions.RefreshData();
            }
            finally
            {
                _isUpdatingGridCheck = false;
            }
        }

        private void SetDescendantsChecked(string parentNodeKey, bool isChecked)
        {
            if (string.IsNullOrWhiteSpace(parentNodeKey))
            {
                return;
            }

            List<SoftwareFunctionDto> children = _bindingData
                .Where(x => x != null && string.Equals(
                    x.ParentNodeKey, parentNodeKey, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (SoftwareFunctionDto child in children)
            {
                child.IsChecked = isChecked;
                SetDescendantsChecked(child.NodeKey, isChecked);
            }
        }

        private void CheckAllParents(string parentNodeKey)
        {
            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string currentKey = parentNodeKey;

            while (!string.IsNullOrWhiteSpace(currentKey) && visited.Add(currentKey))
            {
                SoftwareFunctionDto parent = _bindingData.FirstOrDefault(x =>
                    x != null && string.Equals(x.NodeKey, currentKey, StringComparison.OrdinalIgnoreCase));
                if (parent == null)
                {
                    break;
                }

                parent.IsChecked = true;
                currentKey = parent.ParentNodeKey;
            }
        }

        private void RefreshParentCheckState(string parentNodeKey)
        {
            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string currentKey = parentNodeKey;

            while (!string.IsNullOrWhiteSpace(currentKey) && visited.Add(currentKey))
            {
                SoftwareFunctionDto parent = _bindingData.FirstOrDefault(x =>
                    x != null && string.Equals(x.NodeKey, currentKey, StringComparison.OrdinalIgnoreCase));
                if (parent == null)
                {
                    break;
                }

                parent.IsChecked = HasCheckedMenuItem(parent.NodeKey);
                currentKey = parent.ParentNodeKey;
            }
        }

        private bool HasCheckedMenuItem(string parentNodeKey)
        {
            List<SoftwareFunctionDto> children = _bindingData
                .Where(x => x != null && string.Equals(
                    x.ParentNodeKey, parentNodeKey, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (SoftwareFunctionDto child in children)
            {
                if (string.Equals(child.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase))
                {
                    if (child.IsChecked)
                    {
                        return true;
                    }

                    continue;
                }

                if (HasCheckedMenuItem(child.NodeKey))
                {
                    return true;
                }
            }

            return false;
        }

        private void SaveData()
        {
            try
            {
                viewFunctions.CloseEditor();
                viewFunctions.UpdateCurrentRow();

                List<SoftwareFunctionDto> data = _bindingData.ToList();
                if (!_displayData.Any(x => x != null && x.IsChecked))
                {
                    ShowInfo("Chưa chọn chức năng để lưu.");
                    return;
                }

                int saved = _bus.SaveSelectedFunctions(data);
                List<int> uncheckedFunctionIds = data
                    .Where(x => x != null
                        && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                        && x.FunctionID > 0
                        && !x.IsChecked)
                    .Select(x => x.FunctionID)
                    .Distinct()
                    .ToList();
                int deletedFunctions = _bus.DeleteFunctionsByIds(uncheckedFunctionIds);

                ShowInfo(string.Format(
                    "Lưu thành công: {0} dòng. Đã xóa: {1} chức năng.",
                    saved,
                    deletedFunctions));
                ReloadFunctions();
            }
            catch (Exception ex)
            {
                ShowError("Lưu chức năng", ex);
            }
        }

        private void DeleteAllData()
        {
            if (XtraMessageBox.Show(this,
                "Bạn có chắc chắn muốn xóa toàn bộ chức năng và action đã lưu?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int deletedActions = _actionBus.DeleteAllFunctionActions();
                int deletedFunctions = _bus.DeleteAllFunctions();
                ShowInfo(string.Format(
                    "Đã xóa toàn bộ dữ liệu. Action: {0}, Chức năng: {1}",
                    deletedActions,
                    deletedFunctions));
                ReloadFunctions();
            }
            catch (Exception ex)
            {
                ShowError("Xóa toàn bộ dữ liệu", ex);
            }
        }

        private void SetAllChecked(bool isChecked)
        {
            viewFunctions.CloseEditor();
            viewFunctions.UpdateCurrentRow();

            foreach (SoftwareFunctionDto item in _bindingData)
            {
                if (item != null)
                {
                    item.IsChecked = isChecked;
                }
            }

            grdFunctions.RefreshDataSource();
            viewFunctions.RefreshData();
        }

        private Form ResolveMainForm()
        {
            if (Owner != null)
            {
                return Owner;
            }

            if (MdiParent != null)
            {
                return MdiParent;
            }

            return Application.OpenForms.Cast<Form>().FirstOrDefault(x => x is frmFromMain)
                ?? Application.OpenForms.Cast<Form>().FirstOrDefault();
        }

        private void ShowInfo(string message)
        {
            XtraMessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string actionName, Exception ex)
        {
            XtraMessageBox.Show(this,
                string.Format("{0} lỗi: {1}", actionName, ex.Message),
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
