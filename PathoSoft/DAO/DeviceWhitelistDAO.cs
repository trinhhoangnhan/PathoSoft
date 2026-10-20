using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class DeviceWhitelistDAO
    {
        private readonly string _connectionString;

        public DeviceWhitelistDAO(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string ConnectPhkham không hợp lệ.", "connectionString");

            _connectionString = connectionString;
        }

        public DeviceCheckResultDTO CheckDevice(DeviceWhitelistDTO device)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_SYS_DeviceWhitelist_Check", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddDeviceParameters(cmd, device);
                AddNVarChar(cmd, "@AppVersion", 50, device.AppVersion);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return DeviceCheckResultDTO.Denied("NO_RESULT", "Không nhận được kết quả kiểm tra whitelist thiết bị.");
                    }

                    return new DeviceCheckResultDTO
                    {
                        IsAllowed = ToBool(reader["IsAllowed"]),
                        StatusCode = Convert.ToString(reader["StatusCode"]),
                        Message = Convert.ToString(reader["Message"]),
                        DeviceWhiteId = reader["DeviceWhiteId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["DeviceWhiteId"])
                    };
                }
            }
        }

        public DataTable GetList(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_SYS_DeviceWhitelist_List", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddNVarChar(cmd, "@Keyword", 200, keyword);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DeviceWhitelistDTO SetActive(int deviceWhiteId, bool isActive, string updatedBy)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_SYS_DeviceWhitelist_SetActive", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DeviceWhiteId", SqlDbType.Int).Value = deviceWhiteId;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                AddNVarChar(cmd, "@UpdatedBy", 100, updatedBy);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Map(reader);
                }
            }

            return null;
        }

        private static void AddDeviceParameters(SqlCommand cmd, DeviceWhitelistDTO device)
        {
            AddVarChar(cmd, "@DeviceKey", 64, device.DeviceKey);
            AddNVarChar(cmd, "@MachineName", 128, device.MachineName);
            AddNVarChar(cmd, "@DomainName", 128, device.DomainName);
            AddNVarChar(cmd, "@WindowsUser", 128, device.WindowsUser);
            AddNVarChar(cmd, "@MacAddresses", 1000, device.MacAddresses);
            AddNVarChar(cmd, "@OSVersion", 200, device.OSVersion);
            AddNVarChar(cmd, "@BiosSerial", 200, device.BiosSerial);
            AddNVarChar(cmd, "@BaseBoardSerial", 200, device.BaseBoardSerial);
            AddNVarChar(cmd, "@CpuId", 200, device.CpuId);
            AddNVarChar(cmd, "@SystemUuid", 200, device.SystemUuid);

        }

        private static void AddNVarChar(SqlCommand cmd, string parameterName, int size, string value)
        {
            SqlParameter p = cmd.Parameters.Add(parameterName, SqlDbType.NVarChar, size);
            p.Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static void AddVarChar(SqlCommand cmd, string parameterName, int size, string value)
        {
            SqlParameter p = cmd.Parameters.Add(parameterName, SqlDbType.VarChar, size);
            p.Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static DeviceWhitelistDTO Map(IDataRecord row)
        {
            return new DeviceWhitelistDTO
            {
                DeviceWhiteId = ToInt(row["DeviceWhiteId"]),
                DeviceKey = Convert.ToString(row["DeviceKey"]),
                MachineName = Convert.ToString(row["MachineName"]),
                DomainName = Convert.ToString(row["DomainName"]),
                WindowsUser = Convert.ToString(row["WindowsUser"]),
                MacAddresses = Convert.ToString(row["MacAddresses"]),
                OSVersion = Convert.ToString(row["OSVersion"]),
                BiosSerial = Convert.ToString(row["BiosSerial"]),
                BaseBoardSerial = Convert.ToString(row["BaseBoardSerial"]),
                CpuId = Convert.ToString(row["CpuId"]),
                SystemUuid = Convert.ToString(row["SystemUuid"]),
                DeviceNote = Convert.ToString(row["DeviceNote"]),
                IsActive = ToBool(row["IsActive"]),
                CreatedDate = ToNullableDate(row["CreatedDate"]),
                CreatedBy = Convert.ToString(row["CreatedBy"]),
                UpdatedDate = ToNullableDate(row["UpdatedDate"]),
                UpdatedBy = Convert.ToString(row["UpdatedBy"]),
                LastCheckDate = ToNullableDate(row["LastCheckDate"]),
                LastCheckUser = Convert.ToString(row["LastCheckUser"]),
                LastCheckMachine = Convert.ToString(row["LastCheckMachine"])
            };
        }

        private static int ToInt(object value)
        {
            return value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        private static bool ToBool(object value)
        {
            return value != DBNull.Value && Convert.ToBoolean(value);
        }

        private static DateTime? ToNullableDate(object value)
        {
            return value == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(value);
        }
    }
}
