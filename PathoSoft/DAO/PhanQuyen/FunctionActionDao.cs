using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using DTO;

namespace DAO
{
    public class FunctionActionDao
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

        public List<FunctionActionDto> GetActionsByFunctionId(int functionId)
        {
            List<FunctionActionDto> list = new List<FunctionActionDto>();
            getConnectDB();

            string sql = @"
SELECT
    fa.FunctionActionID,
    fa.FunctionID,
    fa.ActionID,
    a.ActionCode,
    a.ActionName,
    fa.ControlName,
    fa.EventName,
    fa.DisplayOrder,
    fa.IsActive
FROM dbo.GPB_PQ_FunctionAction fa
INNER JOIN dbo.GPB_PQ_Action a ON a.ActionID = fa.ActionID
WHERE fa.FunctionID = @FunctionID
ORDER BY fa.DisplayOrder, fa.FunctionActionID";

            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            {
                cmd.Parameters.AddWithValue("@FunctionID", functionId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(MapRowToDto(row));
                    }
                }
            }

            return list;
        }

        public int SaveSelectedActions(int functionId, List<FunctionActionDto> list)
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
                foreach (FunctionActionDto dto in list)
                {
                    if (dto == null || !dto.IsChecked)
                    {
                        continue;
                    }

                    int actionId = UpsertActionMaster(dto, transaction);
                    bool changed;
                    long functionActionId = UpsertFunctionAction(functionId, actionId, dto, transaction, out changed);

                    dto.ActionID = actionId;
                    dto.FunctionID = functionId;
                    dto.FunctionActionID = functionActionId;
                    if (changed)
                    {
                        affected++;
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

        public int DeleteFunctionActionsByIds(List<long> functionActionIds)
        {
            if (functionActionIds == null || functionActionIds.Count == 0)
            {
                return 0;
            }

            getConnectDB();
            int affected = 0;
            foreach (long id in functionActionIds.Distinct())
            {
                using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.GPB_PQ_UserActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_UserActionPermission WHERE FunctionActionID = @FunctionActionID;

IF OBJECT_ID('dbo.GPB_PQ_RoleActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_RoleActionPermission WHERE FunctionActionID = @FunctionActionID;", conpk))
                {
                    cmd.Parameters.AddWithValue("@FunctionActionID", id);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_FunctionAction WHERE FunctionActionID = @FunctionActionID", conpk))
                {
                    cmd.Parameters.AddWithValue("@FunctionActionID", id);
                    affected += cmd.ExecuteNonQuery();
                }
            }

            return affected;
        }

        public int DeleteAllFunctionActions()
        {
            getConnectDB();
            using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.GPB_PQ_UserActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_UserActionPermission;

IF OBJECT_ID('dbo.GPB_PQ_RoleActionPermission', 'U') IS NOT NULL
    DELETE FROM dbo.GPB_PQ_RoleActionPermission;

DELETE FROM dbo.GPB_PQ_FunctionAction;", conpk))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        private int UpsertActionMaster(FunctionActionDto dto, SqlTransaction transaction)
        {
            string actionCode = BuildActionCode(dto);

            string selectSql = "SELECT ActionID FROM dbo.GPB_PQ_Action WHERE ActionCode = @ActionCode";
            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@ActionCode", actionCode);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    int actionId = Convert.ToInt32(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_Action
SET ActionName = @ActionName,
    ActionType = @ActionType,
    IsActive = 1,
    UpdatedDate = GETDATE(),
    UpdatedBy = @UpdatedBy
WHERE ActionID = @ActionID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@ActionID", actionId);
                        updateCmd.Parameters.AddWithValue("@ActionName", SafeName(dto.ActionName, actionCode));
                        updateCmd.Parameters.AddWithValue("@ActionType", ResolveActionType(dto.EventName));
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        updateCmd.ExecuteNonQuery();
                    }

                    return actionId;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_Action
(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedDate, CreatedBy)
VALUES (@ActionCode, @ActionName, @ActionType, @DisplayOrder, 1, GETDATE(), @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@ActionCode", actionCode);
                cmd.Parameters.AddWithValue("@ActionName", SafeName(dto.ActionName, actionCode));
                cmd.Parameters.AddWithValue("@ActionType", ResolveActionType(dto.EventName));
                cmd.Parameters.AddWithValue("@DisplayOrder", dto.SortOrder);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private long UpsertFunctionAction(int functionId, int actionId, FunctionActionDto dto, SqlTransaction transaction, out bool changed)
        {
            changed = false;
            string controlName = dto.ControlName ?? string.Empty;
            string selectSql = @"SELECT FunctionActionID FROM dbo.GPB_PQ_FunctionAction
WHERE FunctionID = @FunctionID AND ActionID = @ActionID AND ISNULL(ControlName, '') = @ControlName";

            using (SqlCommand cmd = new SqlCommand(selectSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@FunctionID", functionId);
                cmd.Parameters.AddWithValue("@ActionID", actionId);
                cmd.Parameters.AddWithValue("@ControlName", controlName);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    long id = Convert.ToInt64(obj);
                    string updateSql = @"UPDATE dbo.GPB_PQ_FunctionAction
SET EventName = @EventName,
    DisplayOrder = @DisplayOrder,
    IsActive = 1,
    UpdatedDate = GETDATE(),
    UpdatedBy = @UpdatedBy
WHERE FunctionActionID = @FunctionActionID";
                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conpk, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@FunctionActionID", id);
                        updateCmd.Parameters.AddWithValue("@EventName", (object)dto.EventName ?? DBNull.Value);
                        updateCmd.Parameters.AddWithValue("@DisplayOrder", dto.SortOrder);
                        updateCmd.Parameters.AddWithValue("@UpdatedBy", Environment.UserName ?? string.Empty);
                        changed = updateCmd.ExecuteNonQuery() > 0;
                    }

                    return id;
                }
            }

            string insertSql = @"INSERT INTO dbo.GPB_PQ_FunctionAction
(FunctionID, ActionID, ControlName, EventName, IsSystemMapped, DisplayOrder, IsActive, CreatedDate, CreatedBy)
VALUES (@FunctionID, @ActionID, @ControlName, @EventName, 0, @DisplayOrder, 1, GETDATE(), @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@FunctionID", functionId);
                cmd.Parameters.AddWithValue("@ActionID", actionId);
                cmd.Parameters.AddWithValue("@ControlName", (object)dto.ControlName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EventName", (object)dto.EventName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DisplayOrder", dto.SortOrder);
                cmd.Parameters.AddWithValue("@CreatedBy", Environment.UserName ?? string.Empty);
                changed = true;
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static string BuildActionCode(FunctionActionDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.ActionCode))
            {
                return dto.ActionCode.Trim();
            }

            return string.Format("{0}.{1}", dto.ControlName ?? string.Empty, dto.EventName ?? string.Empty).Trim('.');
        }

        private static string SafeName(string value, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            return fallback;
        }

        private static string ResolveActionType(string eventName)
        {
            if (string.IsNullOrWhiteSpace(eventName))
            {
                return "UI";
            }

            if (eventName.EndsWith("Click", StringComparison.OrdinalIgnoreCase) ||
                eventName.EndsWith("ItemClick", StringComparison.OrdinalIgnoreCase) ||
                eventName.EndsWith("ButtonClick", StringComparison.OrdinalIgnoreCase))
            {
                return "UI";
            }

            return "BUSINESS";
        }

        private FunctionActionDto MapRowToDto(DataRow row)
        {
            return new FunctionActionDto
            {
                FunctionActionID = Convert.ToInt64(row["FunctionActionID"]),
                FunctionID = Convert.ToInt32(row["FunctionID"]),
                ActionID = Convert.ToInt32(row["ActionID"]),
                ActionCode = row["ActionCode"].ToString(),
                ActionName = row["ActionName"].ToString(),
                ControlName = row["ControlName"] == DBNull.Value ? null : row["ControlName"].ToString(),
                EventName = row["EventName"] == DBNull.Value ? null : row["EventName"].ToString(),
                SortOrder = row["DisplayOrder"] == DBNull.Value ? 0 : Convert.ToInt32(row["DisplayOrder"]),
                IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]),
                IsExistsInDB = true,
                IsChecked = true
            };
        }
    }
}
