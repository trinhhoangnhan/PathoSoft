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
                AddString(command, "@SignedUUID", 200, item.SignedUUID);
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
    }
}
