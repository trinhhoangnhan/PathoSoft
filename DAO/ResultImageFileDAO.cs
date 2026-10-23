// File: DAO/ResultImageFileDAO.cs
// Version: v2026.10.21.3
// Updated: 2026-10-21
// Changes: Delete only the selected managed image/cache; propagate storage failures to the caller.

using System;
using System.IO;
using DTO;

namespace DAO
{
    /// <summary>Truy cập file ảnh kết quả; bên gọi phải giữ khóa ghi ảnh dùng chung.</summary>
    public static class ResultImageFileDAO
    {
        /// <summary>
        /// Xóa cache trước, file lưu trữ sau. Chỉ file thực sự không tồn tại được coi
        /// là đã xóa; lỗi quyền, kết nối hoặc khóa file phải được trả về giao diện.
        /// </summary>
        public static void Delete(ResultImageDeletePathsDTO paths)
        {
            if (paths == null) throw new ArgumentNullException("paths");
            string storageRoot = Path.GetFullPath(paths.StorageRoot);
            string cacheRoot = Path.GetFullPath(paths.CacheRoot);
            string storageFile = RequireChildFile(storageRoot, paths.StorageFile);
            string cacheFile = RequireChildFile(cacheRoot, paths.CacheFile);
            if (!string.Equals(Path.GetFileName(storageFile), Path.GetFileName(cacheFile), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("File lưu trữ và cache không cùng ảnh.");

            // File.Exists che giấu lỗi quyền/UNC. Kiểm tra thư mục gốc trực tiếp trước khi đụng cache.
            RequireAccessibleDirectory(storageRoot);
            RequireAccessibleDirectory(cacheRoot);
            DeleteIfPresent(cacheFile, cacheRoot);
            DeleteIfPresent(storageFile, storageRoot);
        }

        /// <summary>Chặn xóa ngoài vùng lưu trữ, wildcard và loại file không phải ảnh vi thể.</summary>
        private static string RequireChildFile(string root, string file)
        {
            string fullPath = Path.GetFullPath(file);
            string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string name = Path.GetFileName(fullPath);
            if (!fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                name.IndexOfAny("<>:\"/\\|?*".ToCharArray()) >= 0 ||
                (!name.StartsWith("x100_", StringComparison.OrdinalIgnoreCase) &&
                 !name.StartsWith("x400_", StringComparison.OrdinalIgnoreCase)) ||
                !name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || name.Length <= 9)
                throw new ArgumentException("Đường dẫn xóa hình không hợp lệ.");
            return fullPath;
        }

        /// <summary>Xác minh gốc lưu trữ còn truy cập được, không tạo mới thư mục khi xóa.</summary>
        private static void RequireAccessibleDirectory(string root)
        {
            if ((File.GetAttributes(root) & FileAttributes.Directory) == 0)
                throw new IOException("Đường dẫn lưu hình không phải thư mục.");
        }

        /// <summary>Cho phép thiếu file/thư mục tháng nhưng không bỏ qua việc mất gốc lưu trữ.</summary>
        private static void DeleteIfPresent(string file, string root)
        {
            try { File.Delete(file); }
            catch (FileNotFoundException) { RequireAccessibleDirectory(root); }
            catch (DirectoryNotFoundException) { RequireAccessibleDirectory(root); }
        }
    }
}
