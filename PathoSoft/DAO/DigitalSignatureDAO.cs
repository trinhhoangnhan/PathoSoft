// File: DAO/DigitalSignatureDAO.cs
// Version: v2026.10.14.18
// Updated: 2026-10-14
// Changes: Add permission-checked admin mapping list/get/save with separate actor and selected login; preserve existing signing APIs.

using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class DigitalSignatureDAO
    {
        public static DigitalSignatureConfigurationDTO GetConfiguration(
            string loginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_CKS_Setting_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value =
                    loginName ?? string.Empty;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    DigitalSignatureConfigurationDTO item = new DigitalSignatureConfigurationDTO();
                    item.SsoApiUrl = GetString(reader, "SsoApiUrl");
                    item.SystemSsoUserName = GetString(reader, "SystemSsoUserName");
                    item.SystemSsoPassword = GetString(reader, "SystemSsoPassword");
                    item.CancelReasonCode = GetInt32(reader, "CancelReasonCode", 1);
                    item.HsmApiUrl = GetString(reader, "HsmApiUrl");
                    item.ClientId = GetString(reader, "ClientId");
                    item.ClientSecret = GetString(reader, "ClientSecret");
                    item.Scope = GetString(reader, "Scope");
                    item.AppSignature = GetString(reader, "AppSignature");
                    item.Reason = GetString(reader, "Reason");
                    item.PositionIsFindText = GetBoolean(reader, "PositionIsFindText");
                    item.SignaturePosition = GetString(reader, "SignaturePosition");
                    item.IsInitialSignature = GetBoolean(reader, "IsInitialSignature");
                    item.SignaturePercent = GetInt32(reader, "SignaturePercent", 100);
                    item.SignaturePage = GetInt32(reader, "SignaturePage", 1);
                    item.SignatureCoordinates = GetString(reader, "SignatureCoordinates");
                    item.AllowInvalidSsl = GetBoolean(reader, "AllowInvalidSsl");
                    item.TimeoutSeconds = GetInt32(reader, "TimeoutSeconds", 120);
                    item.IsActive = GetBoolean(reader, "IsActive");
                    item.SignedPdfRootPath = GetString(reader, "SignedPdfRootPath");
                    item.FileShareUserName = GetString(reader, "FileShareUserName");
                    item.FileSharePassword = GetString(reader, "FileSharePassword");
                    item.SignedFileNamePattern = GetString(reader, "SignedFileNamePattern");
                    item.LoginName = GetString(reader, "LoginName");
                    item.SsoUserName = GetString(reader, "SsoUserName");
                    item.SsoPassword = GetString(reader, "SsoPassword");
                    item.MappingType = GetString(reader, "MappingType");
                    item.MappingUserId = GetString(reader, "MappingUserId");
                    item.UserFullName = GetString(reader, "UserFullName");
                    item.CCCD = GetString(reader, "CCCD");
                    item.SignatureType = GetNullableInt32(reader, "SignatureType");
                    item.SignatureUserName = GetString(reader, "SignatureUserName");
                    item.SignaturePassword = GetString(reader, "SignaturePassword");
                    item.UserIsActive = GetBoolean(reader, "UserIsActive");
                    return item;
                }
            }
        }

        public static void SaveConfiguration(
            DigitalSignatureConfigurationDTO item,
            string updatedBy,
            SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_CKS_Setting_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@SsoApiUrl", 500, item.SsoApiUrl);
                AddString(command, "@HsmApiUrl", 500, item.HsmApiUrl);
                AddString(command, "@ClientId", 200, item.ClientId);
                AddString(command, "@ClientSecret", 500, item.ClientSecret);
                AddString(command, "@Scope", 500, item.Scope);
                AddString(command, "@AppSignature", 200, item.AppSignature);
                AddString(command, "@Reason", 500, item.Reason);
                command.Parameters.Add("@PositionIsFindText", SqlDbType.Bit).Value = item.PositionIsFindText;
                AddString(command, "@SignaturePosition", 500, item.SignaturePosition);
                command.Parameters.Add("@IsInitialSignature", SqlDbType.Bit).Value = item.IsInitialSignature;
                command.Parameters.Add("@SignaturePercent", SqlDbType.Int).Value = item.SignaturePercent;
                command.Parameters.Add("@SignaturePage", SqlDbType.Int).Value = item.SignaturePage;
                AddString(command, "@SignatureCoordinates", 100, item.SignatureCoordinates);
                command.Parameters.Add("@AllowInvalidSsl", SqlDbType.Bit).Value = item.AllowInvalidSsl;
                command.Parameters.Add("@TimeoutSeconds", SqlDbType.Int).Value = item.TimeoutSeconds;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = item.IsActive;
                AddString(command, "@SignedPdfRootPath", 1000, item.SignedPdfRootPath);
                AddString(command, "@FileShareUserName", 200, item.FileShareUserName);
                AddString(command, "@FileSharePassword", 500, item.FileSharePassword);
                AddString(command, "@SignedFileNamePattern", 300, item.SignedFileNamePattern);
                AddString(command, "@LoginName", 100, item.LoginName);
                AddString(command, "@SsoUserName", 200, item.SsoUserName);
                AddString(command, "@SsoPassword", 500, item.SsoPassword);
                AddString(command, "@MappingType", 100, item.MappingType);
                AddString(command, "@MappingUserId", 200, item.MappingUserId);
                AddString(command, "@UserFullName", 300, item.UserFullName);
                AddString(command, "@CCCD", 50, item.CCCD);
                command.Parameters.Add("@SignatureType", SqlDbType.Int).Value =
                    item.SignatureType.HasValue ? (object)item.SignatureType.Value : DBNull.Value;
                AddString(command, "@SignatureUserName", 200, item.SignatureUserName);
                AddString(command, "@SignaturePassword", 500, item.SignaturePassword);
                command.Parameters.Add("@UserIsActive", SqlDbType.Bit).Value = item.UserIsActive;
                AddString(command, "@UpdatedBy", 100, updatedBy);
                command.ExecuteNonQuery();
            }
        }

        public static void SaveGlobalConfiguration(DigitalSignatureConfigurationDTO item,
            string updatedBy, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_Setting_SaveGlobal", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@SystemSsoUserName", 200, item.SystemSsoUserName);
                AddString(command, "@SystemSsoPassword", 500, item.SystemSsoPassword);
                command.Parameters.Add("@CancelReasonCode", SqlDbType.Int).Value = item.CancelReasonCode;
                AddString(command, "@SsoApiUrl", 500, item.SsoApiUrl);
                AddString(command, "@HsmApiUrl", 500, item.HsmApiUrl);
                AddString(command, "@ClientId", 200, item.ClientId);
                AddString(command, "@ClientSecret", 500, item.ClientSecret);
                AddString(command, "@Scope", 500, item.Scope);
                AddString(command, "@AppSignature", 200, item.AppSignature);
                AddString(command, "@Reason", 500, item.Reason);
                command.Parameters.Add("@PositionIsFindText", SqlDbType.Bit).Value = item.PositionIsFindText;
                AddString(command, "@SignaturePosition", 500, item.SignaturePosition);
                command.Parameters.Add("@IsInitialSignature", SqlDbType.Bit).Value = item.IsInitialSignature;
                command.Parameters.Add("@SignaturePercent", SqlDbType.Int).Value = item.SignaturePercent;
                command.Parameters.Add("@SignaturePage", SqlDbType.Int).Value = item.SignaturePage;
                AddString(command, "@SignatureCoordinates", 100, item.SignatureCoordinates);
                command.Parameters.Add("@AllowInvalidSsl", SqlDbType.Bit).Value = item.AllowInvalidSsl;
                command.Parameters.Add("@TimeoutSeconds", SqlDbType.Int).Value = item.TimeoutSeconds;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = item.IsActive;
                AddString(command, "@SignedPdfRootPath", 1000, item.SignedPdfRootPath);
                AddString(command, "@FileShareUserName", 200, item.FileShareUserName);
                AddString(command, "@FileSharePassword", 500, item.FileSharePassword);
                AddString(command, "@SignedFileNamePattern", 300, item.SignedFileNamePattern);
                AddString(command, "@UpdatedBy", 100, updatedBy);
                command.ExecuteNonQuery();
            }
        }

        public static void SaveCurrentUserMapping(DigitalSignatureConfigurationDTO item,
            string loginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_UserMapping_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@LoginName", 100, loginName);
                command.Parameters.Add("@SsoUserName", SqlDbType.NVarChar, 200).Value =
                    item.SsoUserName ?? string.Empty;
                command.Parameters.Add("@SsoPassword", SqlDbType.NVarChar, 500).Value =
                    item.SsoPassword ?? string.Empty;
                AddString(command, "@MappingType", 100, item.MappingType);
                AddString(command, "@MappingUserId", 200, item.MappingUserId);
                AddString(command, "@UserFullName", 300, item.UserFullName);
                AddString(command, "@CCCD", 50, item.CCCD);
                command.Parameters.Add("@SignatureType", SqlDbType.Int).Value =
                    item.SignatureType.HasValue ? (object)item.SignatureType.Value : DBNull.Value;
                AddString(command, "@SignatureUserName", 200, item.SignatureUserName);
                AddString(command, "@SignaturePassword", 500, item.SignaturePassword);
                command.Parameters.Add("@UserIsActive", SqlDbType.Bit).Value = item.UserIsActive;
                command.ExecuteNonQuery();
            }
        }

        public static DigitalSignatureConfigurationDTO GetCurrentUserMapping(
            string loginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_UserMapping_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@LoginName", 100, loginName);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return ReadUserMapping(reader);
                }
            }
        }

        private static DigitalSignatureConfigurationDTO ReadUserMapping(SqlDataReader reader)
        {
            return new DigitalSignatureConfigurationDTO
            {
                LoginName = GetString(reader, "LoginName"),
                SsoUserName = GetString(reader, "SsoUserName"),
                SsoPassword = GetString(reader, "SsoPassword"),
                MappingType = GetString(reader, "MappingType"),
                MappingUserId = GetString(reader, "MappingUserId"),
                UserFullName = GetString(reader, "UserFullName"),
                CCCD = GetString(reader, "CCCD"),
                SignatureType = GetNullableInt32(reader, "SignatureType"),
                SignatureUserName = GetString(reader, "SignatureUserName"),
                SignaturePassword = GetString(reader, "SignaturePassword"),
                UserIsActive = GetBoolean(reader, "UserIsActive")
            };
        }

        public static bool CanManageUserMappings(string actorLoginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_CKS_UserMapping_CanManage", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@ActorLoginName", 100, actorLoginName);
                object result = command.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public static DataTable GetMappingUsersForAdmin(string actorLoginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_CKS_UserMapping_AdminUsers", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@ActorLoginName", 100, actorLoginName);
                DataTable users = new DataTable();
                adapter.Fill(users);
                return users;
            }
        }

        public static DigitalSignatureConfigurationDTO GetUserMappingForAdmin(
            string loginName, string actorLoginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_CKS_UserMapping_AdminGet", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@ActorLoginName", 100, actorLoginName);
                AddString(command, "@LoginName", 100, loginName);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadUserMapping(reader) : null;
                }
            }
        }

        public static void SaveUserMappingForAdmin(DigitalSignatureConfigurationDTO item,
            string actorLoginName, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_UserMapping_AdminSave", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@ActorLoginName", 100, actorLoginName);
                AddString(command, "@LoginName", 100, item.LoginName);
                command.Parameters.Add("@SsoUserName", SqlDbType.NVarChar, 200).Value =
                    item.SsoUserName ?? string.Empty;
                command.Parameters.Add("@SsoPassword", SqlDbType.NVarChar, 500).Value =
                    item.SsoPassword ?? string.Empty;
                AddString(command, "@MappingType", 100, item.MappingType);
                AddString(command, "@MappingUserId", 200, item.MappingUserId);
                AddString(command, "@UserFullName", 300, item.UserFullName);
                AddString(command, "@CCCD", 50, item.CCCD);
                command.Parameters.Add("@SignatureType", SqlDbType.Int).Value =
                    item.SignatureType.HasValue ? (object)item.SignatureType.Value : DBNull.Value;
                AddString(command, "@SignatureUserName", 200, item.SignatureUserName);
                AddString(command, "@SignaturePassword", 500, item.SignaturePassword);
                command.Parameters.Add("@UserIsActive", SqlDbType.Bit).Value = item.UserIsActive;
                command.ExecuteNonQuery();
            }
        }

        public static long InsertLog(DigitalSignatureLogDTO item, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_CKS_SignatureLog_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@SoTieuBan", 100, item.SoTieuBan);
                AddString(command, "@LoaiKetQua", 20, item.LoaiKetQua);
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value =
                    item.IDChiTietChiDinh.HasValue ? (object)item.IDChiTietChiDinh.Value : DBNull.Value;
                AddString(command, "@UnsignedPdfPath", 1000, item.UnsignedPdfPath);
                AddString(command, "@SignedPdfPath", 1000, item.SignedPdfPath);
                AddString(command, "@ArchivedPdfPath", 1000, item.ArchivedPdfPath);
                AddString(command, "@SignedUUID", 200, item.SignedUUID);
                AddString(command, "@SignedFileUUID", 200, item.SignedFileUUID);
                command.Parameters.Add("@SignatureType", SqlDbType.Int).Value =
                    item.SignatureType.HasValue ? (object)item.SignatureType.Value : DBNull.Value;
                AddString(command, "@BillCode", 200, item.BillCode);
                command.Parameters.Add("@BillDate", SqlDbType.DateTime).Value =
                    item.BillDate.HasValue ? (object)item.BillDate.Value : DBNull.Value;
                command.Parameters.Add("@Certificate", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(item.Certificate) ? (object)DBNull.Value : item.Certificate;
                AddString(command, "@ResponseCode", 100, item.ResponseCode);
                command.Parameters.Add("@ResponseMessage", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(item.ResponseMessage) ? (object)DBNull.Value : item.ResponseMessage;
                command.Parameters.Add("@IsSignedSuccess", SqlDbType.Bit).Value = item.IsSignedSuccess;
                command.Parameters.Add("@HisCompleted", SqlDbType.Bit).Value = item.HisCompleted;
                AddString(command, "@CreatedBy", 100, item.CreatedBy);
                object value = command.ExecuteScalar();
                return Convert.ToInt64(value);
            }
        }

        public static SignedPdfOutputDTO GetSignedPdfOutput(
            string soTieuBan, string loaiKetQua, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_SignedPdf_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 100).Value = soTieuBan;
                command.Parameters.Add("@LoaiKetQua", SqlDbType.NVarChar, 20).Value = loaiKetQua;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Không lấy được trạng thái ký số của kết quả.");
                    return new SignedPdfOutputDTO
                    {
                        IsSigned = GetBoolean(reader, "IsSigned"),
                        SignedPdfPath = GetString(reader, "SignedPdfPath"),
                        ArchivedPdfPath = GetString(reader, "ArchivedPdfPath")
                    };
                }
            }
        }

        public static ResultDoctorAccessDTO GetResultDoctorAccess(
            string soTieuBan, string loaiKetQua, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("usp_GPB_CKS_ResultDoctorAccess_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 100).Value = soTieuBan;
                command.Parameters.Add("@LoaiKetQua", SqlDbType.NVarChar, 20).Value = loaiKetQua;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Không đọc được quyền thao tác kết quả.");
                    return new ResultDoctorAccessDTO
                    {
                        HasResult = GetBoolean(reader, "HasResult"),
                        IsSigned = GetBoolean(reader, "IsSigned"),
                        DoctorId = GetString(reader, "DoctorId"),
                        ReviewerId = GetString(reader, "ReviewerId")
                    };
                }
            }
        }

        public static void UpdateHisStatus(long logId, bool hisCompleted, string message,
            SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_CKS_SignatureLog_UpdateHis", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@LogID", SqlDbType.BigInt).Value = logId;
                command.Parameters.Add("@HisCompleted", SqlDbType.Bit).Value = hisCompleted;
                command.Parameters.Add("@HisMessage", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(message) ? (object)DBNull.Value : message;
                command.ExecuteNonQuery();
            }
        }

        public static void MarkPublished(string soTieuBan, string loaiKetQua,
            string updatedBy, SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_CKS_PhatHanhKetQua", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddString(command, "@SoTieuBan", 100, soTieuBan);
                AddString(command, "@LoaiKetQua", 20, loaiKetQua);
                AddString(command, "@UpdatedBy", 100, updatedBy);
                command.ExecuteNonQuery();
            }
        }

        public static HISDigitalSignatureContextDTO GetHisContext(
            string soTieuBan, SqlConnection connection)
        {
            return GetHisContext((long?)null, soTieuBan, connection);
        }

        public static HISDigitalSignatureContextDTO GetHisContext(
            long idChiDinh, string soTieuBan, SqlConnection connection)
        {
            if (idChiDinh <= 0)
                throw new ArgumentOutOfRangeException("idChiDinh", "ID chỉ định HIS phải lớn hơn 0.");
            return GetHisContext((long?)idChiDinh, soTieuBan, connection);
        }

        private static HISDigitalSignatureContextDTO GetHisContext(
            long? idChiDinh, string soTieuBan, SqlConnection connection)
        {
            EnsureOpen(connection);
            const string sql = @"SELECT TOP (1) nm.IDChiDinh, nm.IDChiTietChiDinh,
       nm.CodeBenhPham,
       ISNULL((SELECT TOP (1) u.UserID FROM dbo.GPB_PQ_User u
               WHERE u.LoginName = @LoginName), 0) AS NguoiTao
FROM dbo.GPB_NHANMAU nm
WHERE nm.SoTieuBan = @SoTieuBan
  AND (@IDChiDinh IS NULL OR nm.IDChiDinh = @IDChiDinh);";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan ?? string.Empty;
                command.Parameters.Add("@IDChiDinh", SqlDbType.BigInt).Value =
                    idChiDinh.HasValue ? (object)idChiDinh.Value : DBNull.Value;
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = DTO.UserDTO.LoginName ?? string.Empty;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        if (idChiDinh.HasValue)
                            throw new InvalidOperationException(
                                "Không tìm thấy chỉ định HIS khớp ID chỉ định và số tiêu bản.");
                        return new HISDigitalSignatureContextDTO();
                    }
                    return new HISDigitalSignatureContextDTO
                    {
                        IDChiDinh = GetNullableInt64(reader, "IDChiDinh"),
                        IDChiTietChiDinh = GetNullableInt64(reader, "IDChiTietChiDinh"),
                        CodeBenhPham = GetString(reader, "CodeBenhPham"),
                        NguoiTao = GetInt32(reader, "NguoiTao", 0)
                    };
                }
            }
        }

        private static void AddString(SqlCommand command, string name, int size, string value)
        {
            command.Parameters.Add(name, SqlDbType.NVarChar, size).Value =
                string.IsNullOrEmpty(value) ? (object)DBNull.Value : value;
        }

        private static void EnsureOpen(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }

        private static string GetString(IDataRecord reader, string name)
        {
            int ordinal = reader.GetOrdinal(name);
            return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal));
        }

        private static bool GetBoolean(IDataRecord reader, string name)
        {
            int ordinal = reader.GetOrdinal(name);
            return !reader.IsDBNull(ordinal) && Convert.ToBoolean(reader.GetValue(ordinal));
        }

        private static int GetInt32(IDataRecord reader, string name, int defaultValue)
        {
            int ordinal = reader.GetOrdinal(name);
            return reader.IsDBNull(ordinal) ? defaultValue : Convert.ToInt32(reader.GetValue(ordinal));
        }

        private static int? GetNullableInt32(IDataRecord reader, string name)
        {
            int ordinal = reader.GetOrdinal(name);
            return reader.IsDBNull(ordinal) ? (int?)null : Convert.ToInt32(reader.GetValue(ordinal));
        }

        private static long? GetNullableInt64(IDataRecord reader, string name)
        {
            int ordinal = reader.GetOrdinal(name);
            return reader.IsDBNull(ordinal) ? (long?)null : Convert.ToInt64(reader.GetValue(ordinal));
        }
    }
}
