using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class UserPermissionDao
    {
        public static string _strConnectPK;
        private SqlConnection conpk;

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void getConnectDB()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        public DataTable GetAllUsers()
        {
            getConnectDB();
            using (SqlCommand cmd = new SqlCommand(@"SELECT UserID, LoginName, UserName, FullName
                                                FROM dbo.GPB_PQ_User
                                                WHERE IsActive = 1
                                                ORDER BY UserName", conpk))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public List<UserPermissionTreeDto> GetPermissionTree()
        {
            List<UserPermissionTreeDto> tree = new List<UserPermissionTreeDto>();
            getConnectDB();

            string sql = @"
SELECT
    c.CategoryID,
    c.CategoryCode,
    c.CategoryName,
    c.DisplayOrder AS CategoryOrder,
    p.PageID,
    p.PageCode,
    p.PageName,
    p.DisplayOrder AS PageOrder,
    g.GroupID,
    g.GroupCode,
    g.GroupName,
    g.DisplayOrder AS GroupOrder,
    f.FunctionID,
    f.FunctionCode,
    f.FunctionName,
    f.DisplayOrder AS FunctionOrder,
    fa.FunctionActionID,
    fa.DisplayOrder AS FunctionActionOrder,
    a.ActionCode,
    a.ActionName
FROM dbo.GPB_PQ_Category c
INNER JOIN dbo.GPB_PQ_Page p ON p.CategoryID = c.CategoryID AND p.IsActive = 1
INNER JOIN dbo.GPB_PQ_Group g ON g.PageID = p.PageID AND g.IsActive = 1
INNER JOIN dbo.GPB_PQ_Function f ON f.GroupID = g.GroupID AND f.IsActive = 1
LEFT JOIN dbo.GPB_PQ_FunctionAction fa ON fa.FunctionID = f.FunctionID AND fa.IsActive = 1
LEFT JOIN dbo.GPB_PQ_Action a ON a.ActionID = fa.ActionID AND a.IsActive = 1
WHERE c.IsActive = 1
ORDER BY c.DisplayOrder, p.DisplayOrder, g.DisplayOrder, f.DisplayOrder, fa.DisplayOrder, fa.FunctionActionID";

            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                Dictionary<string, int> nodeMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int seq = 0;

                foreach (DataRow row in dt.Rows)
                {
                    int categoryId = Convert.ToInt32(row["CategoryID"]);
                    int pageId = Convert.ToInt32(row["PageID"]);
                    int groupId = Convert.ToInt32(row["GroupID"]);
                    int functionId = Convert.ToInt32(row["FunctionID"]);

                    string catKey = "C:" + categoryId;
                    int catNodeId = EnsureNode(tree, nodeMap, ref seq, catKey, null,
                        row["CategoryCode"].ToString(), row["CategoryName"].ToString(), "Category", categoryId, null, null, ToInt(row, "CategoryOrder"));

                    string pageKey = "P:" + pageId;
                    int pageNodeId = EnsureNode(tree, nodeMap, ref seq, pageKey, catNodeId,
                        row["PageCode"].ToString(), row["PageName"].ToString(), "Page", pageId, null, null, ToInt(row, "PageOrder"));

                    string groupKey = "G:" + groupId;
                    int groupNodeId = EnsureNode(tree, nodeMap, ref seq, groupKey, pageNodeId,
                        row["GroupCode"].ToString(), row["GroupName"].ToString(), "Group", groupId, null, null, ToInt(row, "GroupOrder"));

                    string functionKey = "F:" + functionId;
                    int functionNodeId = EnsureNode(tree, nodeMap, ref seq, functionKey, groupNodeId,
                        row["FunctionCode"].ToString(), row["FunctionName"].ToString(), "MenuItem", functionId, functionId, null, ToInt(row, "FunctionOrder"));

                    if (row["FunctionActionID"] != DBNull.Value)
                    {
                        long functionActionId = Convert.ToInt64(row["FunctionActionID"]);
                        string actionKey = "A:" + functionActionId;
                        EnsureNode(tree, nodeMap, ref seq, actionKey, functionNodeId,
                            row["ActionCode"].ToString(), row["ActionName"].ToString(), "Action", null, functionId, functionActionId, ToInt(row, "FunctionActionOrder"));
                    }
                }
            }

            return tree;
        }

        public List<UserFunctionPermissionDto> GetUserFunctionPermissions(int userId)
        {
            List<UserFunctionPermissionDto> list = new List<UserFunctionPermissionDto>();
            getConnectDB();

            using (SqlCommand cmd = new SqlCommand(@"SELECT UserFunctionPermissionID, UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy
FROM dbo.GPB_PQ_UserFunctionPermission
WHERE UserID = @UserID", conpk))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new UserFunctionPermissionDto
                        {
                            UserFunctionPermissionID = ToLong(row, "UserFunctionPermissionID"),
                            UserID = ToInt(row, "UserID"),
                            FunctionID = ToInt(row, "FunctionID"),
                            IsAllowView = ToBool(row, "IsAllowView"),
                            CreatedDate = ToDate(row, "CreatedDate"),
                            CreatedBy = ToString(row, "CreatedBy"),
                            UpdatedDate = ToDate(row, "UpdatedDate"),
                            UpdatedBy = ToString(row, "UpdatedBy")
                        });
                    }
                }
            }

            return list;
        }

        public List<UserActionPermissionDto> GetUserActionPermissions(int userId)
        {
            List<UserActionPermissionDto> list = new List<UserActionPermissionDto>();
            getConnectDB();

            using (SqlCommand cmd = new SqlCommand(@"SELECT uap.UserActionPermissionID, uap.UserID, fa.FunctionID, uap.FunctionActionID, uap.IsAllowed,
       uap.CreatedDate, uap.CreatedBy, uap.UpdatedDate, uap.UpdatedBy
FROM dbo.GPB_PQ_UserActionPermission uap
INNER JOIN dbo.GPB_PQ_FunctionAction fa ON fa.FunctionActionID = uap.FunctionActionID
WHERE uap.UserID = @UserID", conpk))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new UserActionPermissionDto
                        {
                            UserActionPermissionID = ToLong(row, "UserActionPermissionID"),
                            UserID = ToInt(row, "UserID"),
                            FunctionID = ToInt(row, "FunctionID"),
                            FunctionActionID = ToLong(row, "FunctionActionID"),
                            IsAllowed = ToBool(row, "IsAllowed"),
                            CreatedDate = ToDate(row, "CreatedDate"),
                            CreatedBy = ToString(row, "CreatedBy"),
                            UpdatedDate = ToDate(row, "UpdatedDate"),
                            UpdatedBy = ToString(row, "UpdatedBy")
                        });
                    }
                }
            }

            return list;
        }

        public void SaveAllPermissions(int userId, List<UserFunctionPermissionDto> functionList, List<UserActionPermissionDto> actionList)
        {
            getConnectDB();
            SqlTransaction transaction = null;

            try
            {
                transaction = conpk.BeginTransaction();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserFunctionPermission WHERE UserID = @UserID", conpk, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserActionPermission WHERE UserID = @UserID", conpk, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }

                if (functionList != null)
                {
                    foreach (UserFunctionPermissionDto dto in functionList)
                    {
                        if (dto == null || !dto.IsAllowView)
                        {
                            continue;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.GPB_PQ_UserFunctionPermission
(UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)
VALUES (@UserID, @FunctionID, @IsAllowView, GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy)", conpk, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.Parameters.AddWithValue("@FunctionID", dto.FunctionID);
                            cmd.Parameters.AddWithValue("@IsAllowView", true);
                            cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                            cmd.Parameters.AddWithValue("@UpdatedBy", dto.UpdatedBy ?? (Environment.UserName ?? string.Empty));
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                if (actionList != null)
                {
                    foreach (UserActionPermissionDto dto in actionList)
                    {
                        if (dto == null || !dto.IsAllowed)
                        {
                            continue;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO dbo.GPB_PQ_UserActionPermission
(UserID, FunctionActionID, IsAllowed, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)
VALUES (@UserID, @FunctionActionID, @IsAllowed, GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy)", conpk, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.Parameters.AddWithValue("@FunctionActionID", dto.FunctionActionID);
                            cmd.Parameters.AddWithValue("@IsAllowed", true);
                            cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                            cmd.Parameters.AddWithValue("@UpdatedBy", dto.UpdatedBy ?? (Environment.UserName ?? string.Empty));
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                transaction.Commit();
            }
            catch
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }

                throw;
            }
        }

        private static int EnsureNode(List<UserPermissionTreeDto> tree,
            Dictionary<string, int> nodeMap,
            ref int seq,
            string key,
            int? parentNodeId,
            string nodeCode,
            string nodeName,
            string nodeType,
            int? refId,
            int? functionId,
            long? actionId,
            int sortOrder)
        {
            if (nodeMap.TryGetValue(key, out int existingId))
            {
                return existingId;
            }

            int nodeId = ++seq;
            nodeMap[key] = nodeId;
            tree.Add(new UserPermissionTreeDto
            {
                NodeID = nodeId,
                ParentNodeID = parentNodeId,
                NodeCode = nodeCode,
                NodeName = nodeName,
                NodeType = nodeType,
                RefID = refId,
                FunctionID = functionId,
                ActionID = actionId,
                SortOrder = sortOrder,
                IsChecked = false,
                IsExpanded = false,
                HasChildren = false
            });

            if (parentNodeId.HasValue)
            {
                UserPermissionTreeDto parent = tree.Find(x => x.NodeID == parentNodeId.Value);
                if (parent != null)
                {
                    parent.HasChildren = true;
                }
            }

            return nodeId;
        }

        private static int ToInt(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt32(row[column])
                : 0;
        }

        private static long ToLong(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt64(row[column])
                : 0L;
        }

        private static bool ToBool(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value && Convert.ToBoolean(row[column]);
        }

        private static DateTime? ToDate(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToDateTime(row[column]);
        }

        private static string ToString(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? row[column].ToString()
                : string.Empty;
        }
    }
}
