// File: DTO/DatabaseConnectionConfigDTO.cs
// Version: v2026.10.22.6
// Updated: 2026-10-22
// Changes: Reissue the public HIS/GPB configuration contracts with their project registration for integration repair.
using System;

namespace DTO
{
    /// <summary>Thông tin nhập của một kết nối, không giữ SqlConnection hoặc control.</summary>
    public sealed class DatabaseConnectionProfileDTO
    {
        public const string HisKey = "ConnectHIS";
        public const string GpbKey = "ConnectPhkham";
        public string Key { get; set; }
        public string Server { get; set; }
        public string Database { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool WindowsAuthentication { get; set; }
        public bool Encrypt { get; set; }
        public bool TrustServerCertificate { get; set; }
        public int TimeoutSeconds { get; set; }
        public string OriginalConnectionString { get; set; }

        /// <summary>Tạo bản chụp riêng trước khi giao dữ liệu cho tác vụ nền.</summary>
        public DatabaseConnectionProfileDTO Copy()
        { return (DatabaseConnectionProfileDTO)MemberwiseClone(); }
    }

    /// <summary>Nội dung kết nối đang lưu và mã SHA-256 để phát hiện sửa file từ bên ngoài.</summary>
    public sealed class DatabaseConfigSnapshotDTO
    {
        public string RuntimePath { get; set; }
        public string AppConfigPath { get; set; }
        public string RuntimeHash { get; set; }
        public string AppConfigHash { get; set; }
        public string HisConnectionString { get; set; }
        public string GpbConnectionString { get; set; }
        public string RuntimeBackupPath { get; set; }
        public string AppConfigBackupPath { get; set; }

        /// <summary>Chụp các chuỗi bất biến để UI không thay đổi yêu cầu đang lưu.</summary>
        public DatabaseConfigSnapshotDTO Copy()
        { return (DatabaseConfigSnapshotDTO)MemberwiseClone(); }
    }

    /// <summary>Yêu cầu cập nhật khóa đang chọn vào hai file, tùy chọn kiểm tra SQL trước khi ghi.</summary>
    public sealed class DatabaseConfigSaveRequestDTO
    {
        public DatabaseConfigSnapshotDTO Snapshot { get; set; }
        public DatabaseConnectionProfileDTO Profile { get; set; }
        public bool TestBeforeSave { get; set; }
    }
}
