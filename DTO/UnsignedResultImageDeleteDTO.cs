// File: DTO/UnsignedResultImageDeleteDTO.cs
// Version: v2026.10.22.3
// Updated: 2026-10-22
// Changes: Data contracts for the additive unsigned-result image delete action.
using System;

namespace DTO
{
    /// <summary>Bản chụp yêu cầu xóa một ô ảnh vi thể, không giữ control hoặc SqlConnection.</summary>
    public sealed class UnsignedResultImageDeleteRequestDTO
    {
        public string Specimen { get; set; }
        public string ResultType { get; set; }
        public string LoginName { get; set; }
        public int Slot { get; set; }
        public DateTime ImageDate { get; set; }
        public string StartupPath { get; set; }
        /// <summary>Tùy chọn; để null để worker đọc cấu hình qua kết nối SQL riêng.</summary>
        public ImageStorageSettingDTO StorageSetting { get; set; }

        /// <summary>Chụp riêng dữ liệu và credentials trước khi rời UI thread.</summary>
        public UnsignedResultImageDeleteRequestDTO Copy()
        {
            var copy = (UnsignedResultImageDeleteRequestDTO)MemberwiseClone();
            if (StorageSetting != null)
                copy.StorageSetting = new ImageStorageSettingDTO
                {
                    RootPath = StorageSetting.RootPath, WindowsUserName = StorageSetting.WindowsUserName,
                    WindowsPassword = StorageSetting.WindowsPassword
                };
            return copy;
        }
    }

    /// <summary>Trạng thái kết quả và bác sĩ theo dữ liệu đã lưu trong DB.</summary>
    public sealed class UnsignedResultImageDeleteStateDTO
    {
        public bool HasResult { get; set; }
        public bool IsSigned { get; set; }
        public bool IsPublished { get; set; }
        public string DoctorId { get; set; }
        public string ReviewerId { get; set; }
        public string ActorDoctorId { get; set; }
    }

    /// <summary>Kết quả kiểm tra dùng để bật/tắt duy nhất menu xóa hình mới.</summary>
    public sealed class UnsignedResultImageDeleteDecisionDTO
    {
        public bool Allowed { get; set; }
        public string Reason { get; set; }
    }

    /// <summary>Hai file do PathoSoft quản lý; không chứa file ảnh gốc do người dùng chọn nhập.</summary>
    public sealed class UnsignedResultImageDeletePathsDTO
    {
        public string StorageRoot { get; set; }
        public string StorageFile { get; set; }
        public string CacheRoot { get; set; }
        public string CacheFile { get; set; }
    }
}
