using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class CopyUserPermissionDao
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

        public int CopyPermissions(CopyUserPermissionDto dto)
        {
            if (dto == null)
            {
                return 0;
            }

            getConnectDB();
            SqlTransaction transaction = null;
            int affected = 0;

            try
            {
                transaction = conpk.BeginTransaction();

                if (dto.ReplaceExistingPermission)
                {
                    if (dto.CopyFunctionPermission)
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserFunctionPermission WHERE UserID = @UserID", conpk, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", dto.TargetUserID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (dto.CopyActionPermission)
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.GPB_PQ_UserActionPermission WHERE UserID = @UserID", conpk, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", dto.TargetUserID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                if (dto.CopyFunctionPermission)
                {
                    affected += CopyFunctionPermissions(dto, transaction);
                }

                if (dto.CopyActionPermission)
                {
                    affected += CopyActionPermissions(dto, transaction);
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

        private int CopyFunctionPermissions(CopyUserPermissionDto dto, SqlTransaction transaction)
        {
            string mergeSql = @"
MERGE dbo.GPB_PQ_UserFunctionPermission AS target
USING (
    SELECT @TargetUserID AS UserID, src.FunctionID, src.IsAllowView
    FROM dbo.GPB_PQ_UserFunctionPermission src
    WHERE src.UserID = @SourceUserID
) AS source
ON target.UserID = source.UserID AND target.FunctionID = source.FunctionID
WHEN MATCHED THEN
    UPDATE SET
        target.IsAllowView = source.IsAllowView,
        target.UpdatedDate = GETDATE(),
        target.UpdatedBy = @UpdatedBy
WHEN NOT MATCHED THEN
    INSERT (UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)
    VALUES (source.UserID, source.FunctionID, source.IsAllowView, GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy);";

            using (SqlCommand cmd = new SqlCommand(mergeSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@SourceUserID", dto.SourceUserID);
                cmd.Parameters.AddWithValue("@TargetUserID", dto.TargetUserID);
                cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                cmd.Parameters.AddWithValue("@UpdatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                return cmd.ExecuteNonQuery();
            }
        }

        private int CopyActionPermissions(CopyUserPermissionDto dto, SqlTransaction transaction)
        {
            string mergeSql = @"
MERGE dbo.GPB_PQ_UserActionPermission AS target
USING (
    SELECT @TargetUserID AS UserID, src.FunctionActionID, src.IsAllowed
    FROM dbo.GPB_PQ_UserActionPermission src
    WHERE src.UserID = @SourceUserID
) AS source
ON target.UserID = source.UserID AND target.FunctionActionID = source.FunctionActionID
WHEN MATCHED THEN
    UPDATE SET
        target.IsAllowed = source.IsAllowed,
        target.UpdatedDate = GETDATE(),
        target.UpdatedBy = @UpdatedBy
WHEN NOT MATCHED THEN
    INSERT (UserID, FunctionActionID, IsAllowed, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy)
    VALUES (source.UserID, source.FunctionActionID, source.IsAllowed, GETDATE(), @CreatedBy, GETDATE(), @UpdatedBy);";

            using (SqlCommand cmd = new SqlCommand(mergeSql, conpk, transaction))
            {
                cmd.Parameters.AddWithValue("@SourceUserID", dto.SourceUserID);
                cmd.Parameters.AddWithValue("@TargetUserID", dto.TargetUserID);
                cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                cmd.Parameters.AddWithValue("@UpdatedBy", dto.CreatedBy ?? (Environment.UserName ?? string.Empty));
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
