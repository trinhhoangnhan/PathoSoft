// File: DTO/ResultImageDeleteDTO.cs
// Version: v2026.10.21.3
// Updated: 2026-10-21
// Changes: Snapshot data for deleting one managed microscopic result image.

using System;

namespace DTO
{
    /// <summary>Dữ liệu xóa một ảnh vi thể, được chụp trên UI trước khi chạy nền.</summary>
    public sealed class ResultImageDeleteRequestDTO
    {
        /// <summary>Tùy chọn; để null để BUS đọc bằng kết nối riêng trên worker.</summary>
        public ImageStorageSettingDTO StorageSetting { get; set; }
        public string Specimen { get; set; }
        public DateTime ImageDate { get; set; }
        public int Slot { get; set; }
        public string StartupPath { get; set; }
    }

    /// <summary>Hai file do ứng dụng quản lý; không chứa đường dẫn ảnh gốc được nhập.</summary>
    public sealed class ResultImageDeletePathsDTO
    {
        public string StorageRoot { get; set; }
        public string StorageFile { get; set; }
        public string CacheRoot { get; set; }
        public string CacheFile { get; set; }
    }
}
