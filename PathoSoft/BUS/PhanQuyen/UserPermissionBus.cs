using System;
using System.Collections.Generic;
using System.Linq;
using DAO;
using DTO;

namespace BUS
{
    public class UserPermissionBus
    {
        private readonly UserPermissionDao _dao;

        public UserPermissionBus()
        {
            _dao = new UserPermissionDao();
        }

        public System.Data.DataTable GetAllUsers()
        {
            return _dao.GetAllUsers();
        }

        public List<UserPermissionTreeDto> GetPermissionTreeByUser(int userId)
        {
            List<UserPermissionTreeDto> tree = _dao.GetPermissionTree();
            List<UserFunctionPermissionDto> functionPermissions = _dao.GetUserFunctionPermissions(userId);
            List<UserActionPermissionDto> actionPermissions = _dao.GetUserActionPermissions(userId);

            ApplyCheckedState(tree, functionPermissions, actionPermissions);
            return tree;
        }

        public void ApplyCheckedState(List<UserPermissionTreeDto> tree,
            List<UserFunctionPermissionDto> functionPermissions,
            List<UserActionPermissionDto> actionPermissions)
        {
            if (tree == null)
            {
                return;
            }

            HashSet<int> functionIds = new HashSet<int>(functionPermissions
                .Where(x => x != null && x.IsAllowView)
                .Select(x => x.FunctionID));

            HashSet<long> actionIds = new HashSet<long>(actionPermissions
                .Where(x => x != null && x.IsAllowed)
                .Select(x => x.FunctionActionID));

            foreach (UserPermissionTreeDto node in tree)
            {
                if (node == null)
                {
                    continue;
                }

                if (node.ActionID.HasValue)
                {
                    node.IsChecked = actionIds.Contains(node.ActionID.Value);
                }
                else if (node.FunctionID.HasValue)
                {
                    node.IsChecked = functionIds.Contains(node.FunctionID.Value);
                }
            }
        }

        public List<UserFunctionPermissionDto> CollectFunctionPermissions(int userId, List<UserPermissionTreeDto> treeNodes)
        {
            List<UserFunctionPermissionDto> result = new List<UserFunctionPermissionDto>();
            if (treeNodes == null)
            {
                return result;
            }

            foreach (UserPermissionTreeDto node in treeNodes)
            {
                if (node == null || !node.IsChecked)
                {
                    continue;
                }

                if (!node.FunctionID.HasValue || node.ActionID.HasValue)
                {
                    continue;
                }

                result.Add(new UserFunctionPermissionDto
                {
                    UserID = userId,
                    FunctionID = node.FunctionID.Value,
                    IsAllowView = true,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = Environment.UserName ?? string.Empty,
                    UpdatedBy = Environment.UserName ?? string.Empty
                });
            }

            return result;
        }

        public List<UserActionPermissionDto> CollectActionPermissions(int userId, List<UserPermissionTreeDto> treeNodes)
        {
            List<UserActionPermissionDto> result = new List<UserActionPermissionDto>();
            if (treeNodes == null)
            {
                return result;
            }

            foreach (UserPermissionTreeDto node in treeNodes)
            {
                if (node == null || !node.IsChecked)
                {
                    continue;
                }

                if (!node.FunctionID.HasValue || !node.ActionID.HasValue)
                {
                    continue;
                }

                result.Add(new UserActionPermissionDto
                {
                    UserID = userId,
                    FunctionID = node.FunctionID.Value,
                    FunctionActionID = node.ActionID.Value,
                    IsAllowed = true,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = Environment.UserName ?? string.Empty,
                    UpdatedBy = Environment.UserName ?? string.Empty
                });
            }

            return result;
        }

        public List<UserActionPermissionDto> GetUserActionPermissions(int userId)
        {
            return _dao.GetUserActionPermissions(userId);
        }

        public void SavePermissions(int userId, List<UserPermissionTreeDto> treeNodes)
        {
            List<UserFunctionPermissionDto> functionPermissions = CollectFunctionPermissions(userId, treeNodes);
            List<UserActionPermissionDto> actionPermissions = CollectActionPermissions(userId, treeNodes);

            _dao.SaveAllPermissions(userId, functionPermissions, actionPermissions);
        }
    }
}
