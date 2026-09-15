using System;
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
        private readonly FormActionScanner _actionScanner;
        private BindingList<SoftwareFunctionDto> _bindingData;

        private TreeView _treeFunctions;
        private bool _isUpdatingTreeCheck;

        private class ActionNodeTag
        {
            public FunctionActionDto Action { get; set; }
            public SoftwareFunctionDto ParentFunction { get; set; }
        }

        public FrmSoftwareFunction()
        {
            InitializeComponent();
            _bus = new SoftwareFunctionBus();
            _actionBus = new FunctionActionBus();
            _scanner = new FormMainScanner();
            _actionScanner = new FormActionScanner();
            _bindingData = new BindingList<SoftwareFunctionDto>();
        }

        private void FrmSoftwareFunction_Load(object sender, EventArgs e)
        {
            EnsureFunctionTree();
            ReloadAndRecheckTreeView();
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ReloadAndRecheckTreeView();
        }

        private void ReloadAndRecheckTreeView()
        {
            LoadScannedFunctions();
            RecheckTreeByFunctionActionTable();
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

        private void EnsureFunctionTree()
        {
            if (_treeFunctions != null)
            {
                return;
            }

            _treeFunctions = new TreeView
            {
                Name = "treeFunctions",
                CheckBoxes = true,
                HideSelection = false,
                FullRowSelect = true,
                Font = grdFunctions.Font,
                Anchor = grdFunctions.Anchor,
                Location = grdFunctions.Location,
                Size = grdFunctions.Size
            };
            _treeFunctions.AfterCheck += treeFunctions_AfterCheck;

            Controls.Add(_treeFunctions);
            _treeFunctions.BringToFront();
            grdFunctions.Visible = false;
        }

        private void LoadScannedFunctions()
        {
            try
            {
                Form mainForm = ResolveMainForm();
                List<SoftwareFunctionDto> scanned = _scanner.ScanFromMainForm(mainForm);
                List<SoftwareFunctionDto> merged = _bus.MergeScannedFunctionsWithDb(scanned);
                _bindingData = new BindingList<SoftwareFunctionDto>(merged);

                BuildFunctionTree();
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách chức năng", ex);
            }
        }

        private void BuildFunctionTree()
        {
            EnsureFunctionTree();

            _isUpdatingTreeCheck = true;
            _treeFunctions.BeginUpdate();
            _treeFunctions.Nodes.Clear();

            Dictionary<string, List<SoftwareFunctionDto>> childrenMap = _bindingData
                .Where(x => x != null)
                .GroupBy(x => x.ParentNodeKey ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => x.Key,
                    x => x.OrderBy(y => y.SortOrder).ThenBy(y => y.FunctionName).ToList(),
                    StringComparer.OrdinalIgnoreCase);

            List<SoftwareFunctionDto> roots;
            if (!childrenMap.TryGetValue(string.Empty, out roots))
            {
                roots = new List<SoftwareFunctionDto>();
            }

            foreach (SoftwareFunctionDto root in roots)
            {
                _treeFunctions.Nodes.Add(BuildFunctionNodeRecursive(root, childrenMap));
            }

            _treeFunctions.ExpandAll();
            _treeFunctions.EndUpdate();
            _isUpdatingTreeCheck = false;
        }

        private TreeNode BuildFunctionNodeRecursive(SoftwareFunctionDto dto, Dictionary<string, List<SoftwareFunctionDto>> childrenMap)
        {
            string text = string.Format("[{0}] {1}", dto.FunctionType, dto.FunctionName ?? dto.ControlName ?? string.Empty);
            TreeNode node = new TreeNode(text)
            {
                Name = dto.NodeKey ?? Guid.NewGuid().ToString("N"),
                Tag = dto,
                Checked = dto.IsChecked
            };

            if (string.Equals(dto.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase))
            {
                foreach (FunctionActionDto action in ResolveActionsForFunction(dto))
                {
                    TreeNode actionNode = new TreeNode(string.Format("[Action] {0}", action.ActionName ?? action.ActionCode))
                    {
                        Tag = new ActionNodeTag { Action = action, ParentFunction = dto },
                        Checked = action.IsChecked
                    };

                    node.Nodes.Add(actionNode);
                }
            }

            List<SoftwareFunctionDto> children;
            if (!string.IsNullOrWhiteSpace(dto.NodeKey) && childrenMap.TryGetValue(dto.NodeKey, out children))
            {
                foreach (SoftwareFunctionDto child in children)
                {
                    node.Nodes.Add(BuildFunctionNodeRecursive(child, childrenMap));
                }
            }

            return node;
        }

        private List<FunctionActionDto> ResolveActionsForFunction(SoftwareFunctionDto function)
        {
            List<FunctionActionDto> actions = new List<FunctionActionDto>();
            try
            {
                if (function.FunctionID > 0)
                {
                    actions = _actionBus.GetActionsByFunctionId(function.FunctionID) ?? new List<FunctionActionDto>();
                }
            }
            catch
            {
                actions = new List<FunctionActionDto>();
            }

            if (!string.IsNullOrWhiteSpace(function.FormName))
            {
                try
                {
                    Form formInstance = CreateFormInstance(function.FormName);
                    if (formInstance != null)
                    {
                        using (formInstance)
                        {
                            List<FunctionActionDto> scanned = _actionScanner.ScanActions(formInstance);
                            if (function.FunctionID > 0)
                            {
                                actions = _actionBus.MergeScannedActionsWithDb(function.FunctionID, scanned);
                            }
                            else
                            {
                                actions = scanned;
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            return actions
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ActionName)
                .ToList();
        }

        private void RecheckTreeByFunctionActionTable()
        {
            if (_treeFunctions == null)
            {
                return;
            }

            List<SoftwareFunctionDto> dbFunctions = _bus.GetAllFunctions() ?? new List<SoftwareFunctionDto>();
            HashSet<string> dbNodeKeys = new HashSet<string>(
                dbFunctions
                    .Where(x => x != null && !string.IsNullOrWhiteSpace(x.NodeKey))
                    .Select(x => x.NodeKey),
                StringComparer.OrdinalIgnoreCase);

            _isUpdatingTreeCheck = true;
            _treeFunctions.BeginUpdate();

            foreach (TreeNode node in _treeFunctions.Nodes)
            {
                RecheckNodeRecursive(node, dbNodeKeys);
            }

            foreach (TreeNode node in _treeFunctions.Nodes)
            {
                ApplyParentCheckState(node);
            }

            _treeFunctions.EndUpdate();
            _isUpdatingTreeCheck = false;
        }

        private void RecheckNodeRecursive(TreeNode node, HashSet<string> dbNodeKeys)
        {
            SoftwareFunctionDto function = node.Tag as SoftwareFunctionDto;
            if (function != null)
            {
                bool functionExistsInDb = !string.IsNullOrWhiteSpace(function.NodeKey)
                    && dbNodeKeys.Contains(function.NodeKey);

                function.IsChecked = functionExistsInDb;
                node.Checked = functionExistsInDb;

                if (string.Equals(function.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase))
                {
                    RecheckMenuItemActionNodes(node, function);
                }
            }

            foreach (TreeNode child in node.Nodes)
            {
                RecheckNodeRecursive(child, dbNodeKeys);
            }
        }

        private bool ApplyParentCheckState(TreeNode node)
        {
            bool hasCheckedChild = false;
            foreach (TreeNode child in node.Nodes)
            {
                if (ApplyParentCheckState(child))
                {
                    hasCheckedChild = true;
                }
            }

            SoftwareFunctionDto function = node.Tag as SoftwareFunctionDto;
            if (function != null)
            {
                bool finalChecked = function.IsChecked || hasCheckedChild;
                function.IsChecked = finalChecked;
                node.Checked = finalChecked;
                return finalChecked;
            }

            ActionNodeTag actionTag = node.Tag as ActionNodeTag;
            if (actionTag != null && actionTag.Action != null)
            {
                node.Checked = actionTag.Action.IsChecked;
                return actionTag.Action.IsChecked;
            }

            node.Checked = hasCheckedChild;
            return hasCheckedChild;
        }

        private void RecheckMenuItemActionNodes(TreeNode menuItemNode, SoftwareFunctionDto function)
        {
            if (function.FunctionID <= 0)
            {
                return;
            }

            List<FunctionActionDto> dbActions;
            try
            {
                dbActions = _actionBus.GetActionsByFunctionId(function.FunctionID) ?? new List<FunctionActionDto>();
            }
            catch
            {
                dbActions = new List<FunctionActionDto>();
            }

            Dictionary<string, FunctionActionDto> dbActionCodeMap = dbActions
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.ActionCode))
                .GroupBy(x => x.ActionCode, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            List<TreeNode> actionNodes = menuItemNode.Nodes
                .Cast<TreeNode>()
                .Where(x => x.Tag is ActionNodeTag)
                .ToList();

            foreach (TreeNode actionNode in actionNodes)
            {
                ActionNodeTag tag = actionNode.Tag as ActionNodeTag;
                if (tag == null || tag.Action == null)
                {
                    continue;
                }

                bool existsInDb = !string.IsNullOrWhiteSpace(tag.Action.ActionCode)
                    && dbActionCodeMap.ContainsKey(tag.Action.ActionCode);

                tag.Action.IsChecked = existsInDb;
                actionNode.Checked = existsInDb;
            }

            foreach (FunctionActionDto dbAction in dbActions)
            {
                bool hasNode = actionNodes.Any(x =>
                {
                    ActionNodeTag tag = x.Tag as ActionNodeTag;
                    return tag != null
                        && tag.Action != null
                        && string.Equals(tag.Action.ActionCode, dbAction.ActionCode, StringComparison.OrdinalIgnoreCase);
                });

                if (hasNode)
                {
                    continue;
                }

                dbAction.IsChecked = true;
                TreeNode dbActionNode = new TreeNode(string.Format("[Action] {0}", dbAction.ActionName ?? dbAction.ActionCode))
                {
                    Tag = new ActionNodeTag { Action = dbAction, ParentFunction = function },
                    Checked = true
                };
                menuItemNode.Nodes.Add(dbActionNode);
            }

            bool hasCheckedAction = menuItemNode.Nodes
                .Cast<TreeNode>()
                .Any(x => x.Tag is ActionNodeTag && x.Checked);

            if (hasCheckedAction)
            {
                menuItemNode.Checked = true;
                function.IsChecked = true;
                CheckAllParents(menuItemNode.Parent);
            }
        }

        private Form CreateFormInstance(string formName)
        {
            if (string.IsNullOrWhiteSpace(formName))
            {
                return null;
            }

            Type formType = Type.GetType(formName, false);
            if (formType == null)
            {
                foreach (System.Reflection.Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    formType = asm.GetType(formName, false);
                    if (formType != null)
                    {
                        break;
                    }

                    formType = asm.GetTypes().FirstOrDefault(t =>
                        typeof(Form).IsAssignableFrom(t)
                        && string.Equals(t.Name, formName, StringComparison.OrdinalIgnoreCase));
                    if (formType != null)
                    {
                        break;
                    }
                }
            }

            return formType != null ? Activator.CreateInstance(formType) as Form : null;
        }

        private void SaveData()
        {
            try
            {
                List<SoftwareFunctionDto> data = _bindingData.ToList();
                if (!data.Any(x => x.IsChecked))
                {
                    ShowInfo("Chưa chọn chức năng để lưu.");
                    return;
                }

                int saved = _bus.SaveSelectedFunctions(data);

                Dictionary<int, List<FunctionActionDto>> actionMap = CollectCheckedActionsByFunction();
                int savedActions = 0;
                foreach (KeyValuePair<int, List<FunctionActionDto>> pair in actionMap)
                {
                    if (pair.Key <= 0 || pair.Value == null || pair.Value.Count == 0)
                    {
                        continue;
                    }

                    savedActions += _actionBus.SaveSelectedActions(pair.Key, pair.Value);
                }

                List<long> uncheckedActionIds = CollectUncheckedFunctionActionIds();
                int deletedActions = _actionBus.DeleteFunctionActionsByIds(uncheckedActionIds);

                List<int> uncheckedFunctionIds = data
                    .Where(x => x != null
                        && string.Equals(x.FunctionType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                        && x.FunctionID > 0
                        && !x.IsChecked)
                    .Select(x => x.FunctionID)
                    .Distinct()
                    .ToList();
                int deletedFunctions = _bus.DeleteFunctionsByIds(uncheckedFunctionIds);

                ShowInfo(string.Format("Lưu thành công: {0} dòng.", saved));
                if (savedActions > 0)
                {
                    ShowInfo(string.Format("Lưu action thành công: {0} dòng.", savedActions));
                }
                if (deletedActions > 0 || deletedFunctions > 0)
                {
                    ShowInfo(string.Format("Đã xóa: {0} action, {1} chức năng.", deletedActions, deletedFunctions));
                }
                ReloadAndRecheckTreeView();
            }
            catch (Exception ex)
            {
                ShowError("Lưu chức năng", ex);
            }
        }

        private List<long> CollectUncheckedFunctionActionIds()
        {
            List<long> ids = new List<long>();
            if (_treeFunctions == null)
            {
                return ids;
            }

            foreach (TreeNode node in _treeFunctions.Nodes)
            {
                CollectUncheckedFunctionActionIds(node, ids);
            }

            return ids.Distinct().ToList();
        }

        private void CollectUncheckedFunctionActionIds(TreeNode node, List<long> ids)
        {
            ActionNodeTag tag = node.Tag as ActionNodeTag;
            if (tag != null && tag.Action != null && !tag.Action.IsChecked && tag.Action.FunctionActionID > 0)
            {
                ids.Add(tag.Action.FunctionActionID);
            }

            foreach (TreeNode child in node.Nodes)
            {
                CollectUncheckedFunctionActionIds(child, ids);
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
                ShowInfo(string.Format("Đã xóa toàn bộ dữ liệu. Action: {0}, Chức năng: {1}", deletedActions, deletedFunctions));
                ReloadAndRecheckTreeView();
            }
            catch (Exception ex)
            {
                ShowError("Xóa toàn bộ dữ liệu", ex);
            }
        }

        private Dictionary<int, List<FunctionActionDto>> CollectCheckedActionsByFunction()
        {
            Dictionary<int, List<FunctionActionDto>> result = new Dictionary<int, List<FunctionActionDto>>();
            if (_treeFunctions == null)
            {
                return result;
            }

            foreach (TreeNode node in _treeFunctions.Nodes)
            {
                CollectCheckedActionsByFunction(node, result);
            }

            return result;
        }

        private void CollectCheckedActionsByFunction(TreeNode node, Dictionary<int, List<FunctionActionDto>> map)
        {
            ActionNodeTag actionTag = node.Tag as ActionNodeTag;
            if (actionTag != null && actionTag.Action != null && actionTag.ParentFunction != null)
            {
                int functionId = actionTag.ParentFunction.FunctionID;
                if (functionId > 0 && actionTag.Action.IsChecked)
                {
                    if (!map.TryGetValue(functionId, out List<FunctionActionDto> list))
                    {
                        list = new List<FunctionActionDto>();
                        map[functionId] = list;
                    }

                    if (!list.Any(x => string.Equals(x.ActionCode, actionTag.Action.ActionCode, StringComparison.OrdinalIgnoreCase)))
                    {
                        list.Add(actionTag.Action);
                    }
                }
            }

            foreach (TreeNode child in node.Nodes)
            {
                CollectCheckedActionsByFunction(child, map);
            }
        }

        private void SetAllChecked(bool isChecked)
        {
            if (_treeFunctions == null)
            {
                foreach (SoftwareFunctionDto item in _bindingData)
                {
                    item.IsChecked = isChecked;
                }

                grdFunctions.Refresh();
                return;
            }

            _isUpdatingTreeCheck = true;
            foreach (TreeNode node in _treeFunctions.Nodes)
            {
                SetNodeCheckedRecursive(node, isChecked);
            }

            _isUpdatingTreeCheck = false;
        }

        private void treeFunctions_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (_isUpdatingTreeCheck)
            {
                return;
            }

            _isUpdatingTreeCheck = true;

            SetNodeCheckedRecursive(e.Node, e.Node.Checked);
            if (e.Node.Checked)
            {
                CheckAllParents(e.Node.Parent);
            }

            _isUpdatingTreeCheck = false;
        }

        private void SetNodeCheckedRecursive(TreeNode node, bool isChecked)
        {
            node.Checked = isChecked;

            SoftwareFunctionDto dto = node.Tag as SoftwareFunctionDto;
            if (dto != null)
            {
                dto.IsChecked = isChecked;
            }

            ActionNodeTag actionTag = node.Tag as ActionNodeTag;
            if (actionTag != null && actionTag.Action != null)
            {
                actionTag.Action.IsChecked = isChecked;
            }

            foreach (TreeNode child in node.Nodes)
            {
                SetNodeCheckedRecursive(child, isChecked);
            }
        }

        private void CheckAllParents(TreeNode parent)
        {
            while (parent != null)
            {
                parent.Checked = true;

                SoftwareFunctionDto parentDto = parent.Tag as SoftwareFunctionDto;
                if (parentDto != null)
                {
                    parentDto.IsChecked = true;
                }

                parent = parent.Parent;
            }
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
