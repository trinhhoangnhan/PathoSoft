// File: DTO/PathoSoftDatabase.cs
// Version: v2026.10.17.40
// Updated: 2026-10-17
// Changes: Read configurable GPB and HIS endpoints independently; retain encrypted Uit fallback and legacy GPB default.

using System;
using System.Configuration;
using System.Data.SqlClient;

namespace DTO
{
    /// <summary>
    /// Đọc hai kết nối độc lập trong connectionStrings; tương thích cấu hình Uit cũ.
    /// </summary>
    public static class PathoSoftDatabase
    {
        // Giữ tên mặc định cho cấu hình GPB mã hóa cũ chưa được lưu lại từ màn hình.
        public const string DatabaseName = "GPB_PathoSoft";

        public static string GetConnectionString()
        {
            return ReadConnectionString("ConnectPhkham", true);
        }

        public static string GetHisConnectionString()
        {
            return ReadConnectionString("ConnectHIS", false);
        }

        private static string ReadConnectionString(string name, bool legacyGpb)
        {
            // Màn hình lưu chuỗi SQL chuẩn. RefreshSection cho phép đọc cấu hình mới.
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[name];
            string normalized;
            if (settings != null && TryNormalizeSqlConnectionString(
                settings.ConnectionString, out normalized))
            {
                // Tôn trọng cả server và database đã chọn trên màn hình cấu hình.
                return normalized;
            }

            string legacyConnectionString = null;
            try
            {
                legacyConnectionString = Uit.it_Conn.getConnectString(name);
            }
            catch
            {
                // Thống nhất thông báo nếu cấu hình cũ cũng không đọc được.
            }

            if (TryNormalizeSqlConnectionString(legacyConnectionString, out normalized))
            {
                if (legacyGpb)
                {
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(normalized);
                    builder.InitialCatalog = DatabaseName;
                    return builder.ConnectionString;
                }
                return normalized;
            }

            throw new InvalidOperationException(
                "Không đọc được kết nối " + (legacyGpb ? "GPB (ConnectPhkham)" : "HIS (ConnectHIS)") +
                " trong PathoSoft.exe.config. Vui lòng mở Cấu hình kết nối HIS / GPB để khai báo lại.");
        }

        private static bool TryNormalizeSqlConnectionString(
            string connectionString, out string normalizedConnectionString)
        {
            normalizedConnectionString = null;
            if (string.IsNullOrWhiteSpace(connectionString))
                return false;

            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
                if (string.IsNullOrWhiteSpace(builder.DataSource)
                    || string.IsNullOrWhiteSpace(builder.InitialCatalog))
                    return false;

                normalizedConnectionString = builder.ConnectionString;
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
