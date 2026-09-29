using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using DTO;

namespace PathoSoft.Infrastructure
{
    public static class ImageStorageService
    {
        public static void TestConnection(ImageStorageSettingDTO setting)
        {
            BUS.ImageStorageSettingBUS.Validate(setting);
            EnsureAuthenticatedSession(setting);
            if (!Directory.Exists(setting.RootPath))
                Directory.CreateDirectory(setting.RootPath);
            Directory.GetDirectories(setting.RootPath);
        }

        public static string EnsureStorageFolder(ImageStorageSettingDTO setting, DateTime imageDate)
        {
            BUS.ImageStorageSettingBUS.Validate(setting);
            EnsureAuthenticatedSession(setting);

            string folder = GetStorageFolderPath(setting, imageDate);
            Directory.CreateDirectory(folder);
            return folder;
        }

        public static string GetStorageFolderPath(ImageStorageSettingDTO setting, DateTime imageDate)
        {
            BUS.ImageStorageSettingBUS.Validate(setting);
            if (imageDate == default(DateTime)) imageDate = DateTime.Today;

            string rootPath = setting.RootPath.Trim();
            if (rootPath.Length > 3)
                rootPath = rootPath.TrimEnd('\\', '/');
            return Path.Combine(rootPath,
                imageDate.ToString("yyyy"), imageDate.ToString("yyMM"));
        }

        public static string EnsureStorageFilePath(ImageStorageSettingDTO setting,
            DateTime imageDate, string fileName)
        {
            string folder = EnsureStorageFolder(setting, imageDate);
            return Path.Combine(folder, SafeFileName(fileName));
        }

        public static bool TryEnsureStorageFolder(ImageStorageSettingDTO setting,
            DateTime imageDate, out string folder)
        {
            try
            {
                folder = EnsureStorageFolder(setting, imageDate);
                return true;
            }
            catch (ArgumentException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (IOException)
            {
            }
            catch (Win32Exception)
            {
            }

            folder = string.Empty;
            return false;
        }

        public static string CopyFile(string sourcePath, ImageStorageSettingDTO setting,
            DateTime imageDate, string fileName)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                throw new FileNotFoundException("Không tìm thấy file hình nguồn.", sourcePath);

            string destination = EnsureStorageFilePath(setting, imageDate, fileName);
            File.Copy(sourcePath, destination, true);

            FileInfo source = new FileInfo(sourcePath);
            FileInfo copied = new FileInfo(destination);
            if (!copied.Exists || copied.Length != source.Length)
                throw new IOException("File hình sao chép vào thư mục lưu trữ không đầy đủ.");
            return destination;
        }

        public static void EnsureAuthenticatedSession(ImageStorageSettingDTO setting)
        {
            if (setting == null) throw new ArgumentNullException("setting");
            if (!BUS.ImageStorageSettingBUS.IsUncPath(setting.RootPath)) return;

            string shareRoot = GetShareRoot(setting.RootPath);
            if (string.IsNullOrWhiteSpace(setting.WindowsUserName)) return;

            NETRESOURCE resource = new NETRESOURCE
            {
                dwType = 1,
                lpRemoteName = shareRoot
            };
            int result = WNetAddConnection2(ref resource,
                setting.WindowsPassword, setting.WindowsUserName, 0);
            // 1219: tiến trình đã có kết nối tới máy chủ/share này.
            if (result != 0 && result != 1219)
                throw new Win32Exception(result, "Không kết nối được thư mục lưu trữ hình.");
        }

        private static string GetShareRoot(string path)
        {
            string value = (path ?? string.Empty).Trim();
            if (!value.StartsWith(@"\\"))
                throw new ArgumentException("Thư mục lưu hình phải là đường dẫn mạng UNC hợp lệ.");

            string[] parts = value.TrimStart('\\').Split(new[] { '\\' },
                StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                throw new ArgumentException("Đường dẫn mạng phải chứa tên máy chủ và tên share.");
            return @"\\" + parts[0] + @"\" + parts[1];
        }

        private static string SafeFileName(string fileName)
        {
            string value = Path.GetFileName(fileName ?? string.Empty);
            foreach (char invalid in Path.GetInvalidFileNameChars())
                value = value.Replace(invalid, '_');
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tên file hình không hợp lệ.");
            return value;
        }

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern int WNetAddConnection2(
            ref NETRESOURCE netResource, string password, string userName, int flags);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            public string lpLocalName;
            public string lpRemoteName;
            public string lpComment;
            public string lpProvider;
        }
    }
}
