// File: BUS/ResultImageBUS.cs
// Version: v2026.10.21.3
// Updated: 2026-10-21
// Changes: Validate and dispatch deletion using the existing authenticated storage session/write gate.

using System;
using System.IO;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>Điều phối xóa ảnh vi thể theo đúng mã tiêu bản và ngày nhận mẫu.</summary>
    public static class ResultImageBUS
    {
        /// <summary>
        /// Chụp dữ liệu trước khi chạy nền. Các delegate tái sử dụng phiên UNC và khóa
        /// ghi ảnh hiện có, giúp BUS không phụ thuộc assembly giao diện.
        /// </summary>
        public static Task DeleteAsync(ResultImageDeleteRequestDTO request,
            Action<ImageStorageSettingDTO> authenticateStorage, Func<IDisposable> acquireWriteScope)
        {
            if (request == null) throw new ArgumentNullException("request");
            if (authenticateStorage == null) throw new ArgumentNullException("authenticateStorage");
            if (acquireWriteScope == null) throw new ArgumentNullException("acquireWriteScope");
            string specimen = (request.Specimen ?? string.Empty).Trim();
            if (specimen.Length == 0 || specimen == "." || specimen == ".." ||
                specimen.IndexOfAny("<>:\"/\\|?*".ToCharArray()) >= 0 ||
                Array.Exists(specimen.ToCharArray(), char.IsControl))
                throw new ArgumentException("Số tiêu bản không hợp lệ để xóa hình.");
            if (request.Slot != 1 && request.Slot != 2)
                throw new ArgumentException("Chỉ được xóa hình vi thể số 1 hoặc số 2.");
            if (string.IsNullOrWhiteSpace(request.StartupPath) || !Path.IsPathRooted(request.StartupPath))
                throw new ArgumentException("Thư mục ứng dụng không hợp lệ.");

            // Không giữ DTO cấu hình của form trên worker hoặc xóa mật khẩu trong DTO dùng chung.
            var setting = request.StorageSetting == null ? null : new ImageStorageSettingDTO
            {
                RootPath = request.StorageSetting.RootPath,
                WindowsUserName = request.StorageSetting.WindowsUserName,
                WindowsPassword = request.StorageSetting.WindowsPassword
            };
            DateTime date = request.ImageDate == default(DateTime) ? DateTime.Today : request.ImageDate;
            string fileName = (request.Slot == 1 ? "x100_" : "x400_") + specimen + ".jpg";
            string cacheRoot = Path.GetFullPath(request.StartupPath);
            return Task.Run(() =>
            {
                try
                {
                    // Get() mở/đóng kết nối SQL riêng trên worker; không mượn conpk của form.
                    if (setting == null) setting = ImageStorageSettingBUS.Get();
                    ImageStorageSettingBUS.Validate(setting);
                    string storageRoot = Path.GetFullPath(setting.RootPath.Trim());
                    var paths = new ResultImageDeletePathsDTO
                    {
                        StorageRoot = storageRoot,
                        StorageFile = Path.Combine(storageRoot, date.ToString("yyyy"), date.ToString("yyMM"), fileName),
                        CacheRoot = cacheRoot,
                        CacheFile = Path.Combine(cacheRoot, "PictureTemp", fileName)
                    };
                    authenticateStorage(setting);
                    // Cùng khóa với tải/phục hồi cache: không cho ảnh bị phục hồi sau khi xóa.
                    using (IDisposable scope = acquireWriteScope())
                    {
                        if (scope == null) throw new InvalidOperationException("Không lấy được khóa ghi hình.");
                        ResultImageFileDAO.Delete(paths);
                    }
                }
                finally
                {
                    if (setting != null)
                    {
                        setting.WindowsUserName = string.Empty;
                        setting.WindowsPassword = string.Empty;
                    }
                }
            });
        }
    }
}
