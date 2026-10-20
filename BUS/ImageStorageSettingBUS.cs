// File: BUS/ImageStorageSettingBUS.cs
// Version: v2026.10.19.10
// Updated: 2026-10-19
// Changes: Expose an owned-connection settings read for background image authentication.

using System;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class ImageStorageSettingBUS
    {
        public static ImageStorageSettingDTO Get()
        {
            return ImageStorageSettingDAO.Get();
        }

        public static ImageStorageSettingDTO Get(SqlConnection connection)
        {
            return ImageStorageSettingDAO.Get(connection);
        }

        public static void Save(ImageStorageSettingDTO item, SqlConnection connection)
        {
            Validate(item);
            item.RootPath = NormalizeRootPath(item.RootPath);
            item.WindowsUserName = (item.WindowsUserName ?? string.Empty).Trim();
            item.WindowsPassword = item.WindowsPassword ?? string.Empty;
            item.Description = "Thư mục lưu trữ hình GPB";
            ImageStorageSettingDAO.Save(item, connection);
        }

        public static void Validate(ImageStorageSettingDTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (!IsSupportedRootPath(item.RootPath))
                throw new ArgumentException(
                    "Thư mục lưu hình phải là đường dẫn tuyệt đối hợp lệ " +
                    "(ví dụ \\\\maychu\\share hoặc D:\\GPB\\HinhAnh).");

            bool hasUserName = !string.IsNullOrWhiteSpace(item.WindowsUserName);
            bool hasPassword = !string.IsNullOrWhiteSpace(item.WindowsPassword);
            if (hasUserName != hasPassword)
                throw new ArgumentException(
                    "Tài khoản và mật khẩu Windows phải được nhập đầy đủ, " +
                    "hoặc để trống cả hai để dùng quyền của người đang đăng nhập.");
        }

        public static bool IsUncPath(string path)
        {
            string value = (path ?? string.Empty).Trim();
            if (!value.StartsWith(@"\\")) return false;

            string[] parts = value.TrimStart('\\').Split(
                new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2;
        }

        public static bool IsSupportedRootPath(string path)
        {
            string value = (path ?? string.Empty).Trim();
            if (IsUncPath(value)) return true;

            return value.Length >= 3 &&
                   char.IsLetter(value[0]) &&
                   value[1] == ':' &&
                   (value[2] == '\\' || value[2] == '/');
        }

        private static string NormalizeRootPath(string path)
        {
            string value = (path ?? string.Empty).Trim();
            return value.Length > 3 ? value.TrimEnd('\\', '/') : value;
        }
    }
}
