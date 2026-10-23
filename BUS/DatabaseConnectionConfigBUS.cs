// File: BUS/DatabaseConnectionConfigBUS.cs
// Version: v2026.10.22.4
// Updated: 2026-10-22
// Changes: Validate HIS/GPB profiles and dispatch configuration/SQL work outside the UI thread.
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>Nghiệp vụ cấu hình kết nối HIS/GPB; không đọc control hoặc mượn kết nối của form.</summary>
    public static class DatabaseConnectionConfigBUS
    {
        /// <summary>Đọc cấu hình trên worker; đường dẫn được chụp trước khi rời UI thread.</summary>
        public static Task<DatabaseConfigSnapshotDTO> LoadAsync(string runtimePath, string appConfigPath)
        { return Task.Run(() => DatabaseConnectionConfigDAO.Load(runtimePath, appConfigPath)); }

        /// <summary>Chuyển cấu hình lưu thành bản nhập; chuỗi Uit cũ vẫn do DAO/bộ đọc cũ xử lý.</summary>
        public static DatabaseConnectionProfileDTO ToProfile(string key, string connectionString)
        {
            ValidateKey(key);
            var profile = new DatabaseConnectionProfileDTO
            {
                Key = key, Server = string.Empty, Database = string.Empty,
                UserName = string.Empty, Password = string.Empty,
                TimeoutSeconds = 15, TrustServerCertificate = true
            };
            if (string.IsNullOrWhiteSpace(connectionString)) return profile;
            SqlConnectionStringBuilder builder;
            try { builder = new SqlConnectionStringBuilder(connectionString); }
            catch (ArgumentException) { return profile; }
            profile.Server = builder.DataSource; profile.Database = builder.InitialCatalog;
            profile.WindowsAuthentication = builder.IntegratedSecurity;
            profile.UserName = builder.IntegratedSecurity ? string.Empty : builder.UserID;
            profile.Password = builder.IntegratedSecurity ? string.Empty : builder.Password;
            profile.TimeoutSeconds = builder.ConnectTimeout; profile.Encrypt = builder.Encrypt;
            profile.TrustServerCertificate = builder.TrustServerCertificate;
            profile.OriginalConnectionString = connectionString;
            return profile;
        }

        /// <summary>Giữ các tùy chọn SQL cũ, kiểm tra dữ liệu bắt buộc và loại bỏ credentials khi dùng Windows.</summary>
        public static string BuildConnectionString(DatabaseConnectionProfileDTO profile)
        {
            if (profile == null) throw new ArgumentNullException("profile");
            ValidateKey(profile.Key);
            if (string.IsNullOrWhiteSpace(profile.Server) || string.IsNullOrWhiteSpace(profile.Database))
                throw new ArgumentException("Vui lòng nhập máy chủ và tên database cho kết nối đang chọn.");
            if (profile.TimeoutSeconds < 1 || profile.TimeoutSeconds > 300)
                throw new ArgumentException("Thời gian chờ kết nối phải từ 1 đến 300 giây.");
            if (!profile.WindowsAuthentication && string.IsNullOrWhiteSpace(profile.UserName))
                throw new ArgumentException("Vui lòng nhập tài khoản SQL hoặc chọn Windows Authentication.");
            var builder = string.IsNullOrWhiteSpace(profile.OriginalConnectionString)
                ? new SqlConnectionStringBuilder() : new SqlConnectionStringBuilder(profile.OriginalConnectionString);
            builder.DataSource = profile.Server.Trim(); builder.InitialCatalog = profile.Database.Trim();
            builder.IntegratedSecurity = profile.WindowsAuthentication;
            builder.ConnectTimeout = profile.TimeoutSeconds;
            builder.Encrypt = profile.Encrypt; builder.TrustServerCertificate = profile.TrustServerCertificate;
            builder.ApplicationName = "PathoSoft";
            if (builder.IntegratedSecurity) { builder.Remove("User ID"); builder.Remove("Password"); }
            else { builder.UserID = profile.UserName.Trim(); builder.Password = profile.Password ?? string.Empty; }
            return builder.ConnectionString;
        }

        /// <summary>Kiểm tra SQL trên worker với bản chụp riêng, không thay đổi file cấu hình.</summary>
        public static Task<string> TestAsync(DatabaseConnectionProfileDTO profile)
        {
            if (profile == null) throw new ArgumentNullException("profile");
            var captured = profile.Copy();
            return Task.Run(() => DatabaseConnectionConfigDAO.Test(BuildConnectionString(captured)));
        }

        /// <summary>Lưu độc lập khóa đang chọn vào hai file, có thể bỏ kiểm tra SQL để cấu hình khi offline.</summary>
        public static Task<DatabaseConfigSnapshotDTO> SaveAsync(DatabaseConfigSaveRequestDTO request)
        {
            if (request == null || request.Snapshot == null || request.Profile == null)
                throw new ArgumentException("Chưa tải đủ thông tin cấu hình để lưu.");
            var snapshot = request.Snapshot.Copy();
            var profile = request.Profile.Copy();
            bool test = request.TestBeforeSave;
            return Task.Run(() =>
            {
                string connectionString = BuildConnectionString(profile);
                if (test) DatabaseConnectionConfigDAO.Test(connectionString);
                return DatabaseConnectionConfigDAO.Save(snapshot, profile.Key, connectionString);
            });
        }

        /// <summary>Chỉ cho phép hai kết nối mà ứng dụng đang dùng.</summary>
        private static void ValidateKey(string key)
        {
            if (key != DatabaseConnectionProfileDTO.HisKey && key != DatabaseConnectionProfileDTO.GpbKey)
                throw new ArgumentException("Loại kết nối không hợp lệ.");
        }
    }
}
