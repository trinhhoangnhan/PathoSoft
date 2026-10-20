using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using DTO;

namespace DAO
{
    public class SoftwareFunctionDao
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

        public List<SoftwareFunctionDto> GetAllFunctions()
        {
            List<SoftwareFunctionDto> result = new List<SoftwareFunctionDto>();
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
    f.FormName,
    f.ControlName,
    f.AssemblyName,
    f.DisplayOrder AS FunctionOrder,
    f.IsActive,
    f.IsVisibleOnMenu
FROM dbo.GPB_PQ_Category c
INNER JOIN dbo.GPB_PQ_Page p ON p.CategoryID = c.CategoryID
INNER JOIN dbo.GPB_PQ_Group g ON g.PageID = p.PageID
INNER JOIN dbo.GPB_PQ_Function f ON f.GroupID = g.GroupID
ORDER BY c.DisplayOrder, p.DisplayOrder, g.DisplayOrder, f.DisplayOrder, f.FunctionID";

            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                HashSet<string> categoryKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                HashSet<string> pageKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                HashSet<string> groupKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow row in dt.Rows)
                {
                    int categoryId = Convert.ToInt32(row["CategoryID"]);
                    int pageId = Convert.ToInt32(row["PageID"]);
                    int groupId = Convert.ToInt32(row["GroupID"]);
                    int functionId = Convert.ToInt32(row["FunctionID"]);

                    string categoryCode = row["CategoryCode"].ToString();
                    string pageCode = row["PageCode"].ToString();
                    string groupCode = row["GroupCode"].ToString();
                    string functionCode = row["FunctionCode"].ToString();

                    string categoryName = row["CategoryName"].ToString();
                    string pageName = row["PageName"].ToString();
                    string groupName = row["GroupName"].ToString();
                    string functionName = row["FunctionName"].ToString();

                    string categoryKey = BuildNodeKey("Category", categoryCode, string.Empty);
                    if (categoryKeys.Add(categoryKey))
                    {
                        result.Add(new SoftwareFunctionDto
                        {
                            CategoryID = categoryId,
                            FunctionType = "Category",
                            FunctionCode = categoryCode,
                            FunctionName = categoryName,
                            ControlName = categoryCode,
                            NodeKey = categoryKey,
                            ParentNodeKey = string.Empty,
                            SortOrder = ToInt(row, "CategoryOrder"),
                            IsExistsInDB = true,
                            IsChecked = true,
                            IsActive = true,
                            CategoryName = categoryName
                        });
                    }

                    string pageKey = BuildNodeKey("Page", pageCode, categoryKey);
                    if (pageKeys.Add(pageKey))
                    {
                        result.Add(new SoftwareFunctionDto
                        {
                            CategoryID = categoryId,
                            PageID = pageId,
                            FunctionType = "Page",
                            FunctionCode = pageCode,
                            FunctionName = pageName,
                            ControlName = pageCode,
                            NodeKey = pageKey,
                            ParentNodeKey = categoryKey,
                            SortOrder = ToInt(row, "PageOrder"),
                            IsExistsInDB = true,
                            IsChecked = true,
                            IsActive = true,
                            CategoryName = categoryName,
                            PageName = pageName
                        });
                    }

                    string groupKey = BuildNodeKey("Group", groupCode, pageKey);
                    if (groupKeys.Add(groupKey))
                    {
                        result.Add(new SoftwareFunctionDto
                        {
                            CategoryID = categoryId,
                            PageID = pageId,
                            GroupID = groupId,
                            FunctionType = "Group",
                            FunctionCode = groupCode,
                            FunctionName = groupName,
                            ControlName = groupCode,
                            NodeKey = groupKey,
                            ParentNodeKey = pageKey,
                            SortOrder = ToInt(row, "GroupOrder"),
                            IsExistsInDB = true,
                            IsChecked = true,
                            IsActive = true,
                            CategoryName = categoryName,
                            PageName = pageName,
                            GroupName = groupName
                        });
                    }

                    result.Add(new SoftwareFunctionDto
                    {
                        CategoryID = categoryId,
                        PageID = pageId,
                        GroupID = groupId,
                        FunctionID = functionId,
                        FunctionType = "MenuItem",
                        FunctionCode = functionCode,
                        FunctionName = functionName,
                        ControlName = row["ControlName"].ToString(),
                        FormName = row["FormName"] == DBNull.Value ? null : row["FormName"].ToString(),
                        AssemblyName = row["AssemblyName"] == DBNull.Value ? null : row["AssemblyName"].ToString(),
                        NodeKey = BuildNodeKey("MenuItem", functionCode, groupKey),
                        ParentNodeKey = groupKey,
                        SortOrder = ToInt(row, "FunctionOrder"),
                        IsExistsInDB = true,
                        IsChecked = true,
                        IsActive = ToBool(row, "IsActive"),
                        CategoryName = categoryName,
                        PageName = pageName,
                        GroupName = groupName
                    });
                }
            }

            return result;
        }

        public int SaveOrUpdateFunctions(List<SoftwareFunctionDto> list)
        {
            if (list == null || list.Count == 0)
            {
                return 0;
            }

            getConnectDB();
            SqlTransaction transaction = null;
            int affected = 0;

            try
            {
                transaction = conpk.BeginTransaction();

                Dictionary<string, int> categoryMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> pageMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> groupMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (SoftwareFunctionDto item in list.OrderBy(x => GetLevelOrder(x.FunctionType)).ThenBy(x => x.SortOrder))
                {
                    if (item == null || !item.IsChecked)
                    {
                        continue;
                    }

                    string nodeKey = item.NodeKey ?? string.Empty;
                    string controlCode = BuildCode(item.ControlName, item.FunctionCode, item.FunctionName);

                    if (IsType(item.FunctionType, "Category"))
                    {
                        int categoryId = UpsertCategory(item, controlCode, transaction, out bool changed);
                        item.CategoryID = categoryId;
                        categoryMap[nodeKey] = categoryId;
                        if (changed) affected++;
                        continue;
                    }

                    if (IsType(item.FunctionType, "Page"))
                    {
                        int categoryId = ResolveParentId(item.ParentNodeKey, categoryMap);
                        int pageId = UpsertPage(item, categoryId, controlCode, transaction, out bool changed);
                        item.PageID = pageId;
                        pageMap[nodeKey] = pageId;
                        if (changed) affected++;
                        continue;
                    }

                    if (IsType(item.FunctionType, "Group"))
                    {
                        int pageId = ResolveParentId(item.ParentNodeKey, pageMap);
                        int groupId = UpsertGroup(item, pageId, controlCode, transaction, out bool changed);
                        item.GroupID = groupId;
                        groupMap[nodeKey] = groupId;
                        if (changed) affected++;
                        continue;
                    }

                    if (IsType(item.FunctionType, "MenuItem"))
                    {
                        int groupId = ResolveParentId(item.ParentNodeKey, groupMap);
                        int functionId = UpsertFunction(item, groupId, controlCode, transaction, out bool changed);
                        item.FunctionID = functionId;
                        if (changed) affected++;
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

            return affected;
        }

        public int DeleteFunctionsByIds(List<int> functionIds)
        {
            if (functionIds == null || functionIds.Count == 0)
            {
                return 0;
            }

            getConnectDB();
            int affected = 0;

            foreach (int functionId in functionIds.Distinct())
            {
                using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.GPB_PQ_UserActionPermission', 'U') IS NOT NULL
    DELETE uap
    FROM dbo.GPB_PQ_UserActionPermission uap
    INNER JOIN dbo.GPB_PQ_FunctionAction fa ON fa.FunctionActionID = uap.FunctionActionID
    WHERE fa.FunctionID = @FunctionID;

IF OBJECT_ID('dbo.GPB_PQ_RoleActionPermission', 'U') IS NOT NULL
    DELETE rap
    FROM dbo.GPB_PQ_RoleActionPermission rap
    INNER JOIN dbo.GPB_PQ_FunctionAction fa ON fa.FunctionActionID = rap.FunctionActionID
    WHERE fa.FunctionID = @FunctionID;

DELETE FROM dbo.GPB_PQ_FunctionAction WHERE FunctionID = @FunctionID;

IF OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_UserFunctionPermission WHERE FunctionID = @FunctionID;

IF OBJECT_ID('dbo.GPB_PQ_RoleFunctionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_RoleFunctionPermission WHERE FunctionID = @FunctionID;", conpk))
                {
                    cmd.Parameters.AddWithValue("@FunctionID", functionId);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_Function WHERE FunctionID = @FunctionID", conpk))
                {
                    cmd.Parameters.AddWithValue("@FunctionID", functionId);
                    affected += cmd.ExecuteNonQuery();
                }
            }

            CleanupEmptyHierarchy();
            return affected;
        }

        public int DeleteAllFunctions()
        {
            getConnectDB();
            int affected = 0;

            using (SqlTransaction transaction = conpk.BeginTransaction())
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.GPB_PQ_UserActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_UserActionPermission;

IF OBJECT_ID('dbo.GPB_PQ_RoleActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_RoleActionPermission;

IF OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_UserFunctionPermission;

IF OBJECT_ID('dbo.GPB_PQ_RoleFunctionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_RoleFunctionPermission;

DELETE FROM dbo.GPB_PQ_FunctionAction;", conpk, transaction))
                    {
                        affected += cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_Function", conpk, transaction))
                    {
                        affected += cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_Group", conpk, transaction))
                    {
                        affected += cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_Page", conpk, transaction))
                    {
                        affected += cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_Category", conpk, transaction))
                    {
                        affected += cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return affected;
        }

        private void CleanupEmptyHierarchy()
        {
            string deleteGroupSql = @"DELETE g
FROM dbo.GPB_PQ_Group g
WHERE NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function f WHERE f.GroupID = g.GroupID);";

            string deletePageSql = @"DELETE p
FROM dbo.GPB_PQ_Page p
WHERE NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group g WHERE g.PageID = p.PageID);";

            string deleteCategorySql = @"DELETE c
FROM dbo.GPB_PQ_Category c
WHERE NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page p WHERE p.CategoryID = c.CategoryID);";

            using (SqlCommand cmd = new SqlCommand(deleteGroupSql, conpk))
            {
                cmd.ExecuteNonQuery();
            }

            using (SqlCommand cmd = new SqlCommand(deletePageSql, conpk))
            {
                cmd.ExecuteNonQuery();
            }

            using (SqlCommand cmd = new SqlCommand(deleteCategorySql, conpk))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private int UpsertCategory(SoftwareFunctionDto item, string categoryCode, SqlTransaction transaction, out bool changed)
        {
            changed = false;
            string selectSql = "SELECT CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = @CategoryCode";
            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@CategoryCode", categoryCode);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    int id = Convert.ToInt32(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_Category
                                        SET CategoryName = @CategoryName,
                                            DisplayOrder = @DisplayOrder,
                                            IsActive = @IsActive,
                                            UpdatedDate = GETDATE(),
                                            UpdatedBy = @UpdatedBy
                                        WHERE CategoryID = @CategoryID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@CategoryID", id);
                        updateCmd.Parameters.AddWithValue("@CategoryName", SafeName(item.FunctionName, categoryCode));
                        updateCmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                        updateCmd.Parameters.AddWithValue("@IsActive", true);
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        changed = updateCmd.ExecuteNonQuery() > 0;
                    }

                    return id;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_Category
                                (CategoryCode, CategoryName, DisplayOrder, IsActive, CreatedDate, CreatedBy)
                                VALUES (@CategoryCode, @CategoryName, @DisplayOrder, @IsActive, GETDATE(), @CreatedBy);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@CategoryCode", categoryCode);
                cmd.Parameters.AddWithValue("@CategoryName", SafeName(item.FunctionName, categoryCode));
                cmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                changed = true;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int UpsertPage(SoftwareFunctionDto item, int categoryId, string pageCode, SqlTransaction transaction, out bool changed)
        {
            if (categoryId <= 0)
            {
                throw new InvalidOperationException("Không xác ??nh ???c CategoryID cho page: " + item.FunctionName);
            }

            changed = false;
            string selectSql = "SELECT PageID FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID AND PageCode = @PageCode";
            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                cmd.Parameters.AddWithValue("@PageCode", pageCode);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    int id = Convert.ToInt32(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_Page
                                        SET PageName = @PageName,
                                            DisplayOrder = @DisplayOrder,
                                            IsActive = @IsActive,
                                            UpdatedDate = GETDATE(),
                                            UpdatedBy = @UpdatedBy
                                        WHERE PageID = @PageID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@PageID", id);
                        updateCmd.Parameters.AddWithValue("@PageName", SafeName(item.FunctionName, pageCode));
                        updateCmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                        updateCmd.Parameters.AddWithValue("@IsActive", true);
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        changed = updateCmd.ExecuteNonQuery() > 0;
                    }

                    return id;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_Page
                                (CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedDate, CreatedBy)
                                VALUES (@CategoryID, @PageCode, @PageName, @DisplayOrder, @IsActive, GETDATE(), @CreatedBy);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                cmd.Parameters.AddWithValue("@PageCode", pageCode);
                cmd.Parameters.AddWithValue("@PageName", SafeName(item.FunctionName, pageCode));
                cmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                changed = true;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int UpsertGroup(SoftwareFunctionDto item, int pageId, string groupCode, SqlTransaction transaction, out bool changed)
        {
            if (pageId <= 0)
            {
                throw new InvalidOperationException("Không xác ??nh ???c PageID cho group: " + item.FunctionName);
            }

            changed = false;
            string selectSql = "SELECT GroupID FROM dbo.GPB_PQ_Group WHERE PageID = @PageID AND GroupCode = @GroupCode";
            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@PageID", pageId);
                cmd.Parameters.AddWithValue("@GroupCode", groupCode);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    int id = Convert.ToInt32(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_Group
                                        SET GroupName = @GroupName,
                                            DisplayOrder = @DisplayOrder,
                                            IsActive = @IsActive,
                                            UpdatedDate = GETDATE(),
                                            UpdatedBy = @UpdatedBy
                                        WHERE GroupID = @GroupID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@GroupID", id);
                        updateCmd.Parameters.AddWithValue("@GroupName", SafeName(item.FunctionName, groupCode));
                        updateCmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                        updateCmd.Parameters.AddWithValue("@IsActive", true);
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        changed = updateCmd.ExecuteNonQuery() > 0;
                    }

                    return id;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_Group
                                (PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedDate, CreatedBy)
                                VALUES (@PageID, @GroupCode, @GroupName, @DisplayOrder, @IsActive, GETDATE(), @CreatedBy);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@PageID", pageId);
                cmd.Parameters.AddWithValue("@GroupCode", groupCode);
                cmd.Parameters.AddWithValue("@GroupName", SafeName(item.FunctionName, groupCode));
                cmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                changed = true;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int UpsertFunction(SoftwareFunctionDto item, int groupId, string functionCode, SqlTransaction transaction, out bool changed)
        {
            if (groupId <= 0)
            {
                throw new InvalidOperationException("Không xác ??nh ???c GroupID cho function: " + item.FunctionName);
            }

            changed = false;
            string selectSql = "SELECT FunctionID FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID AND FunctionCode = @FunctionCode";
            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@GroupID", groupId);
                cmd.Parameters.AddWithValue("@FunctionCode", functionCode);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    int id = Convert.ToInt32(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_Function
SET FunctionName = @FunctionName,
    FormName = @FormName,
    ControlName = @ControlName,
    AssemblyName = @AssemblyName,
    IsVisibleOnMenu = @IsVisibleOnMenu,
    DisplayOrder = @DisplayOrder,
    IsActive = @IsActive,
    UpdatedDate = GETDATE(),
    UpdatedBy = @UpdatedBy
WHERE FunctionID = @FunctionID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@FunctionID", id);
                        updateCmd.Parameters.AddWithValue("@FunctionName", SafeName(item.FunctionName, functionCode));
                        updateCmd.Parameters.AddWithValue("@FormName", (object)item.FormName ?? DBNull.Value);
                        updateCmd.Parameters.AddWithValue("@ControlName", (object)item.ControlName ?? DBNull.Value);
                        updateCmd.Parameters.AddWithValue("@AssemblyName", (object)item.AssemblyName ?? DBNull.Value);
                        updateCmd.Parameters.AddWithValue("@IsVisibleOnMenu", true);
                        updateCmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                        updateCmd.Parameters.AddWithValue("@IsActive", true);
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        changed = updateCmd.ExecuteNonQuery() > 0;
                    }

                    return id;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_Function
(GroupID, FunctionCode, FunctionName, FormName, ControlName, AssemblyName, IsVisibleOnMenu, DisplayOrder, IsActive, CreatedDate, CreatedBy)
VALUES (@GroupID, @FunctionCode, @FunctionName, @FormName, @ControlName, @AssemblyName, @IsVisibleOnMenu, @DisplayOrder, @IsActive, GETDATE(), @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@GroupID", groupId);
                cmd.Parameters.AddWithValue("@FunctionCode", functionCode);
                cmd.Parameters.AddWithValue("@FunctionName", SafeName(item.FunctionName, functionCode));
                cmd.Parameters.AddWithValue("@FormName", (object)item.FormName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ControlName", (object)item.ControlName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AssemblyName", (object)item.AssemblyName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsVisibleOnMenu", true);
                cmd.Parameters.AddWithValue("@DisplayOrder", item.SortOrder);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                changed = true;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static bool IsType(string actualType, string expected)
        {
            return string.Equals(actualType ?? string.Empty, expected, StringComparison.OrdinalIgnoreCase);
        }

        private static int GetLevelOrder(string type)
        {
            if (IsType(type, "Category")) return 1;
            if (IsType(type, "Page")) return 2;
            if (IsType(type, "Group")) return 3;
            if (IsType(type, "MenuItem")) return 4;
            return 99;
        }

        private static int ResolveParentId(string parentKey, Dictionary<string, int> map)
        {
            if (string.IsNullOrWhiteSpace(parentKey))
            {
                return 0;
            }

            if (map.TryGetValue(parentKey, out int id))
            {
                return id;
            }

            return 0;
        }

        private static string BuildCode(string controlName, string functionCode, string fallbackName)
        {
            string value = !string.IsNullOrWhiteSpace(controlName)
                ? controlName
                : !string.IsNullOrWhiteSpace(functionCode) ? functionCode : fallbackName;

            return Normalize(value);
        }

        private static string SafeName(string value, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            return fallback;
        }

        private static string BuildNodeKey(string functionType, string code, string parentKey)
        {
            return string.Format("{0}:{1}:{2}", functionType, Normalize(parentKey), Normalize(code));
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim().Replace(" ", string.Empty).Replace("|", string.Empty);
        }

        private static int ToInt(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? Convert.ToInt32(row[columnName])
                : 0;
        }

        private static bool ToBool(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value && Convert.ToBoolean(row[columnName]);
        }
    }
}
