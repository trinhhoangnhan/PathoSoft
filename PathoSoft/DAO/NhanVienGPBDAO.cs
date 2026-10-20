// File: DAO/NhanVienGPBDAO.cs
// Version: v2026.10.16.26
// Updated: 2026-10-16
// Changes: Include granted/not-granted permission status in the user list without changing the database schema.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class NhanVienGPBDAO
    {
        public static DataTable GetPhanLoai(SqlConnection connection)
        {
            return Fill("usp_GPB_DM_PHANLOAINHANVIEN_Get", connection);
        }

        public static DataTable GetNguonChuaChon(SqlConnection connection)
        {
            return Fill("usp_GPB_NHANVIEN_GPB_GetNguon", connection);
        }

        public static DataTable GetDanhSach(SqlConnection connection)
        {
            return Fill("usp_GPB_NHANVIEN_GPB_GetDanhSach", connection);
        }

        public static DataTable GetDangSuDung(SqlConnection connection)
        {
            return Fill("usp_GPB_NHANVIEN_GPB_GetDangSuDung", connection);
        }

        public static DataTable GetUsers(SqlConnection connection)
        {
            DataTable users = Fill("usp_GPB_PQ_User_Get", connection);
            if (!users.Columns.Contains("TrangThaiPhanQuyen"))
                users.Columns.Add("TrangThaiPhanQuyen", typeof(string));

            // Chỉ tính quyền được cấp; dòng từ chối hoặc tham chiếu đã bị xóa không phải quyền được cấp.
            const string sql = @"SELECT p.UserID
FROM dbo.GPB_PQ_UserFunctionPermission AS p
INNER JOIN dbo.GPB_PQ_Function AS f ON f.FunctionID = p.FunctionID
WHERE p.IsAllowView = 1
UNION
SELECT p.UserID
FROM dbo.GPB_PQ_UserActionPermission AS p
INNER JOIN dbo.GPB_PQ_FunctionAction AS fa ON fa.FunctionActionID = p.FunctionActionID
INNER JOIN dbo.GPB_PQ_Function AS f ON f.FunctionID = fa.FunctionID
INNER JOIN dbo.GPB_PQ_Action AS a ON a.ActionID = fa.ActionID
WHERE p.IsAllowed = 1;";
            HashSet<int> grantedUsers = new HashSet<int>();
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    grantedUsers.Add(Convert.ToInt32(reader["UserID"]));
            }

            foreach (DataRow user in users.Rows)
            {
                user["TrangThaiPhanQuyen"] = grantedUsers.Contains(Convert.ToInt32(user["UserID"]))
                    ? "Đã phân quyền" : "Chưa phân quyền";
            }
            return users;
        }

        public static string GetIDBacSiByLoginName(string loginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            const string sql = @"SELECT TOP (1) b.IDBS
FROM dbo.GPB_PQ_User AS u
JOIN dbo.GPB_DM_BACSI AS b ON b.IDBS = u.IDBS
WHERE u.LoginName = @LoginName AND u.IsActive = 1 AND b.TinhTrang = 0;";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = loginName;
                return Convert.ToString(command.ExecuteScalar()) ?? string.Empty;
            }
        }

        public static void Add(NhanVienGPBDTO item, string updatedBy, SqlConnection connection)
        {
            ExecuteStaff("usp_GPB_NHANVIEN_GPB_Add", item, updatedBy, connection);
        }

        public static void Update(NhanVienGPBDTO item, string updatedBy, SqlConnection connection)
        {
            ExecuteStaff("usp_GPB_NHANVIEN_GPB_Update", item, updatedBy, connection);
        }

        public static void Remove(string idBS, string updatedBy, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_NHANVIEN_GPB_Remove", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDBS", SqlDbType.VarChar, 100).Value = idBS;
                command.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = updatedBy ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        public static void SaveUser(GPBUserDTO item, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_PQ_User_SaveFromNhanVien", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = item.UserID;
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = item.LoginName;
                command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value =
                    string.IsNullOrEmpty(item.PasswordHash) ? (object)DBNull.Value : item.PasswordHash;
                command.Parameters.Add("@IDBS", SqlDbType.VarChar, 100).Value = item.IDBS;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = item.IsActive;
                command.Parameters.Add("@ChoPhepGhiDe", SqlDbType.Bit).Value = item.ChoPhepGhiDe;
                command.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = item.UpdatedBy ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        public static void DeactivateUser(int userId, string updatedBy, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_PQ_User_Deactivate", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = updatedBy ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        public static bool CanUseDigitalSignature(string loginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            const string sql = @"SELECT CASE WHEN EXISTS (
                                SELECT 1 FROM dbo.GPB_PQ_User u
                                JOIN dbo.GPB_DM_BACSI b ON b.IDBS = u.IDBS
                                JOIN dbo.GPB_DM_PHANLOAINHANVIEN p
                                  ON p.IDPhanLoaiNhanVien = b.IDPhanLoaiNhanVien
                                WHERE u.LoginName = @LoginName AND u.IsActive = 1
                                  AND b.TinhTrang = 0 AND ISNULL(b.CoChuKySo, 0) = 1
                                  AND p.TinhTrang = 0
                                  AND p.MaPhanLoai IN ('BACSI','KYTHUATVIEN','BACSI_TRUONGKHOA')) THEN 1 ELSE 0 END;";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = loginName ?? string.Empty;
                return Convert.ToBoolean(command.ExecuteScalar());
            }
        }

        private static void ExecuteStaff(string procedure, NhanVienGPBDTO item,
            string updatedBy, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(procedure, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDBS", SqlDbType.VarChar, 100).Value = item.IDBS;
                command.Parameters.Add("@IDPhanLoaiNhanVien", SqlDbType.Int).Value = item.IDPhanLoaiNhanVien;
                command.Parameters.Add("@CoChuKySo", SqlDbType.Bit).Value = item.CoChuKySo;
                command.Parameters.Add("@ChoPhepGhiDe", SqlDbType.Bit).Value = item.ChoPhepGhiDe;
                command.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = updatedBy ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        private static DataTable Fill(string procedure, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(procedure, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private static void EnsureOpen(SqlConnection connection)
        {
            if (connection == null) throw new ArgumentNullException("connection");
            if (connection.State != ConnectionState.Open) connection.Open();
        }
    }
}
