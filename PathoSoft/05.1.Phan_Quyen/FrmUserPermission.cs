using System;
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

        private TreeView _treePermission;
        private bool _isUpdatingTreeCheck;

        public FrmUserPermission()
        {
            InitializeComponent();
            _bus = new UserPermissionBus();
            _treeData = new BindingList<UserPermissionTreeDto>();
        }

        private void FrmUserPermission_Load(object sender, EventArgs e)
        {
            EnsurePermissionTree();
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

        private void EnsurePermissionTree()
        {
            if (_treePermission != null)
            {
                return;
            }

            _treePermission = new TreeView
            {
                Name = "treePermission",
                CheckBoxes = true,
                HideSelection = false,
                FullRowSelect = true,
                Font = grdPermission.Font,
                Anchor = grdPermission.Anchor,
                Location = grdPermission.Location,
                Size = grdPermission.Size
            };
            _treePermission.AfterCheck += treePermission_AfterCheck;

            Controls.Add(_treePermission);
            _treePermission.BringToFront();
            grdPermission.Visible = false;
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
                _treeData = new BindingList<UserPermissionTreeDto>(data ?? new List<UserPermissionTreeDto>());
                BuildPermissionTree();
            }
            catch (Exception ex)
            {
                ShowError("Tải cây phân quyền", ex);
            }
        }

        private void BuildPermissionTree()
        {
            EnsurePermissionTree();

            _isUpdatingTreeCheck = true;
            _treePermission.BeginUpdate();
            _treePermission.Nodes.Clear();

            Dictionary<int, List<UserPermissionTreeDto>> childrenMap = _treeData
                .Where(x => x != null)
                .GroupBy(x => x.ParentNodeID ?? 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.OrderBy(y => y.SortOrder).ThenBy(y => y.NodeID).ToList());

            List<UserPermissionTreeDto> roots;
            if (!childrenMap.TryGetValue(0, out roots))
            {
                roots = new List<UserPermissionTreeDto>();
            }

            foreach (UserPermissionTreeDto root in roots)
            {
                _treePermission.Nodes.Add(BuildPermissionNodeRecursive(root, childrenMap));
            }

            _treePermission.ExpandAll();
            _treePermission.EndUpdate();
            _isUpdatingTreeCheck = false;
        }

        private TreeNode BuildPermissionNodeRecursive(UserPermissionTreeDto dto,
            Dictionary<int, List<UserPermissionTreeDto>> childrenMap)
        {
            TreeNode node = new TreeNode(string.Format("[{0}] {1}", dto.NodeType, dto.NodeName ?? string.Empty))
            {
                Name = dto.NodeID.ToString(),
                Tag = dto,
                Checked = dto.IsChecked
            };

            List<UserPermissionTreeDto> children;
            if (childrenMap.TryGetValue(dto.NodeID, out children))
            {
                foreach (UserPermissionTreeDto child in children)
                {
                    node.Nodes.Add(BuildPermissionNodeRecursive(child, childrenMap));
                }
            }

            return node;
        }

        private void treePermission_AfterCheck(object sender, TreeViewEventArgs e)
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

            UserPermissionTreeDto dto = node.Tag as UserPermissionTreeDto;
            if (dto != null)
            {
                dto.IsChecked = isChecked;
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

                UserPermissionTreeDto parentDto = parent.Tag as UserPermissionTreeDto;
                if (parentDto != null)
                {
                    parentDto.IsChecked = true;
                }

                parent = parent.Parent;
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

                List<UserPermissionTreeDto> selected = _treeData.Where(x => x != null && x.IsChecked).ToList();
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
