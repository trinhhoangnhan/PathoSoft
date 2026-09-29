using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;

namespace PathoSoft
{
    public partial class FrmUserPermission : XtraForm
    {
        private readonly UserPermissionBus _bus;
        private BindingList<UserPermissionTreeDto> _treeData;
        private BindingList<PermissionGridRow> _displayData;
        private bool _isUpdatingGridCheck;

        private class PermissionGridRow
        {
            public UserPermissionTreeDto SourceNode { get; set; }
            public string CategoryName { get; set; }
            public string PageName { get; set; }
            public string GroupName { get; set; }
            public string FunctionName { get; set; }
            public string PermissionName { get; set; }
            public string NodeType { get; set; }
            public string NodeCode { get; set; }
            public int SortOrder { get; set; }

            public bool IsChecked
            {
                get { return SourceNode != null && SourceNode.IsChecked; }
                set
                {
                    if (SourceNode != null)
                    {
                        SourceNode.IsChecked = value;
                    }
                }
            }
        }

        public FrmUserPermission()
        {
            InitializeComponent();
            _bus = new UserPermissionBus();
            _treeData = new BindingList<UserPermissionTreeDto>();
            _displayData = new BindingList<PermissionGridRow>();
        }

        private void FrmUserPermission_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cboUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            int userId;
            if (TryGetSelectedUserId(out userId))
            {
                LoadPermissionTree(userId);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SavePermissions();
        }

        private void LoadUsers()
        {
            try
            {
                DataTable users = _bus.GetAllUsers();
                cboUser.DataSource = users;
                cboUser.DisplayMember = "UserName";
                cboUser.ValueMember = "UserID";
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách user", ex);
            }
        }

        private void LoadPermissionTree(int userId)
        {
            try
            {
                List<UserPermissionTreeDto> data = _bus.GetPermissionTreeByUser(userId);
                _treeData = new BindingList<UserPermissionTreeDto>(
                    data ?? new List<UserPermissionTreeDto>());
                _displayData = BuildDisplayData();
                grdPermission.DataSource = _displayData;
                viewPermission.BestFitColumns();
                viewPermission.ExpandAllGroups();
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách phân quyền", ex);
            }
        }

        private BindingList<PermissionGridRow> BuildDisplayData()
        {
            Dictionary<int, UserPermissionTreeDto> nodeMap = _treeData
                .Where(x => x != null)
                .GroupBy(x => x.NodeID)
                .ToDictionary(x => x.Key, x => x.First());

            List<PermissionGridRow> rows = new List<PermissionGridRow>();
            foreach (UserPermissionTreeDto node in _treeData.Where(x => x != null
                && (string.Equals(x.NodeType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(x.NodeType, "Action", StringComparison.OrdinalIgnoreCase))))
            {
                UserPermissionTreeDto functionNode = string.Equals(
                    node.NodeType, "Action", StringComparison.OrdinalIgnoreCase)
                    ? FindNode(nodeMap, node.ParentNodeID)
                    : node;

                UserPermissionTreeDto groupNode = FindNode(nodeMap,
                    functionNode == null ? null : functionNode.ParentNodeID);
                UserPermissionTreeDto pageNode = FindNode(nodeMap,
                    groupNode == null ? null : groupNode.ParentNodeID);
                UserPermissionTreeDto categoryNode = FindNode(nodeMap,
                    pageNode == null ? null : pageNode.ParentNodeID);

                rows.Add(new PermissionGridRow
                {
                    SourceNode = node,
                    CategoryName = ResolveNodeName(categoryNode, "(Không phân hệ)"),
                    PageName = ResolveNodeName(pageNode, "(Không trang)"),
                    GroupName = ResolveNodeName(groupNode, "(Không nhóm)"),
                    FunctionName = ResolveNodeName(functionNode, "(Không chức năng)"),
                    PermissionName = string.Equals(node.NodeType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                        ? "Quyền truy cập chức năng"
                        : ResolveNodeName(node, "(Không action)"),
                    NodeType = string.Equals(node.NodeType, "MenuItem", StringComparison.OrdinalIgnoreCase)
                        ? "Chức năng"
                        : "Action",
                    NodeCode = node.NodeCode,
                    SortOrder = node.SortOrder
                });
            }

            return new BindingList<PermissionGridRow>(rows
                .OrderBy(x => x.CategoryName)
                .ThenBy(x => x.PageName)
                .ThenBy(x => x.GroupName)
                .ThenBy(x => x.FunctionName)
                .ThenBy(x => string.Equals(x.NodeType, "Chức năng", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.PermissionName)
                .ToList());
        }

        private UserPermissionTreeDto FindNode(
            Dictionary<int, UserPermissionTreeDto> nodeMap,
            int? nodeId)
        {
            if (!nodeId.HasValue)
            {
                return null;
            }

            UserPermissionTreeDto node;
            return nodeMap.TryGetValue(nodeId.Value, out node) ? node : null;
        }

        private string ResolveNodeName(UserPermissionTreeDto node, string fallback)
        {
            if (node == null)
            {
                return fallback;
            }

            return !string.IsNullOrWhiteSpace(node.NodeName)
                ? node.NodeName
                : !string.IsNullOrWhiteSpace(node.NodeCode)
                    ? node.NodeCode
                    : fallback;
        }

        private void viewPermission_CellValueChanging(object sender,
            DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (_isUpdatingGridCheck || e.Column != colIsChecked)
            {
                return;
            }

            PermissionGridRow selectedRow =
                viewPermission.GetRow(e.RowHandle) as PermissionGridRow;
            UserPermissionTreeDto selected = selectedRow == null
                ? null
                : selectedRow.SourceNode;
            if (selected == null)
            {
                return;
            }

            bool isChecked = Convert.ToBoolean(e.Value);
            _isUpdatingGridCheck = true;
            try
            {
                selected.IsChecked = isChecked;
                SetDescendantsChecked(selected.NodeID, isChecked);
                if (isChecked)
                {
                    CheckAllParents(selected.ParentNodeID);
                }

                grdPermission.RefreshDataSource();
                viewPermission.RefreshData();
            }
            finally
            {
                _isUpdatingGridCheck = false;
            }
        }

        private void SetDescendantsChecked(int parentNodeId, bool isChecked)
        {
            List<UserPermissionTreeDto> children = _treeData
                .Where(x => x != null && x.ParentNodeID.GetValueOrDefault() == parentNodeId)
                .ToList();

            foreach (UserPermissionTreeDto child in children)
            {
                child.IsChecked = isChecked;
                SetDescendantsChecked(child.NodeID, isChecked);
            }
        }

        private void CheckAllParents(int? parentNodeId)
        {
            HashSet<int> visited = new HashSet<int>();
            int? currentId = parentNodeId;

            while (currentId.HasValue && currentId.Value > 0 && visited.Add(currentId.Value))
            {
                UserPermissionTreeDto parent = _treeData.FirstOrDefault(x =>
                    x != null && x.NodeID == currentId.Value);
                if (parent == null)
                {
                    break;
                }

                parent.IsChecked = true;
                currentId = parent.ParentNodeID;
            }
        }

        private void SavePermissions()
        {
            try
            {
                int userId;
                if (!TryGetSelectedUserId(out userId))
                {
                    ShowInfo("Chưa chọn user.");
                    return;
                }

                viewPermission.CloseEditor();
                viewPermission.UpdateCurrentRow();
                List<UserPermissionTreeDto> selected = _treeData
                    .Where(x => x != null && x.IsChecked)
                    .ToList();
                _bus.SavePermissions(userId, selected);
                ShowInfo("Lưu phân quyền thành công.");
                LoadPermissionTree(userId);
            }
            catch (Exception ex)
            {
                ShowError("Lưu phân quyền", ex);
            }
        }

        private bool TryGetSelectedUserId(out int userId)
        {
            userId = 0;
            if (cboUser.SelectedValue == null)
            {
                return false;
            }

            return int.TryParse(cboUser.SelectedValue.ToString(), out userId) && userId > 0;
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
