using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace PathoSoft.Infrastructure
{
    public static class SignedPdfStorage
    {
        public static void TestConnection(string rootPath, string userName, string password)
        {
            ValidateRoot(rootPath);
            RunWithShareCredentials(userName, password, () =>
            {
                if (!Directory.Exists(rootPath))
                    throw new DirectoryNotFoundException("Không tìm thấy hoặc không truy cập được thư mục lưu PDF ký số.");
                // NEW_CREDENTIALS xác thực tại lần truy cập SMB. Thử cả quyền ghi
                // trên đúng cấu trúc thư mục mà luồng phát hành sẽ dùng.
                DateTime now = DateTime.Now;
                string folder = Path.Combine(rootPath, now.Year.ToString("0000"),
                    now.Month.ToString("00"), now.Day.ToString("00"));
                Directory.CreateDirectory(folder);
                string probe = Path.Combine(folder,
                    ".pathosoft-write-test-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    using (FileStream stream = new FileStream(probe, FileMode.CreateNew,
                        FileAccess.Write, FileShare.None))
                        stream.WriteByte(0);
                }
                finally
                {
                    if (File.Exists(probe)) File.Delete(probe);
                }
            });
        }

        public static string ArchiveSignedPdf(string sourcePath,
            string rootPath, string userName, string password,
            string fileNamePattern, long idChiDinhChiTiet,
            string codeBenhPham, DateTime signedAt)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Không tìm thấy PDF đã ký.", sourcePath);
            ValidateRoot(rootPath);

            string fileName = BuildFileName(fileNamePattern, idChiDinhChiTiet, codeBenhPham);
            string destination = null;
            RunWithShareCredentials(userName, password, () =>
            {
                string folder = Path.Combine(rootPath, signedAt.Year.ToString("0000"),
                    signedAt.Month.ToString("00"), signedAt.Day.ToString("00"));
                Directory.CreateDirectory(folder);
                destination = Path.Combine(folder, fileName);
                File.Copy(sourcePath, destination, true);
                FileInfo source = new FileInfo(sourcePath);
                FileInfo copied = new FileInfo(destination);
                if (!copied.Exists || copied.Length != source.Length)
                    throw new IOException("PDF ký số sao chép không đầy đủ.");
            });
            return destination;
        }

        public static byte[] ReadSignedPdf(string signedPdfPath,
            string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(signedPdfPath) ||
                !Path.IsPathRooted(signedPdfPath))
                throw new ArgumentException("Đường dẫn PDF đã ký không hợp lệ.");

            byte[] bytes = null;
            Action read = () =>
            {
                if (!File.Exists(signedPdfPath))
                    throw new FileNotFoundException("Không tìm thấy PDF đã ký; không thể dùng report chưa ký để thay thế.",
                        signedPdfPath);
                bytes = File.ReadAllBytes(signedPdfPath);
            };
            if (signedPdfPath.StartsWith(@"\\", StringComparison.Ordinal))
                RunWithShareCredentials(userName, password, read);
            else
                read();

            if (bytes == null || bytes.Length == 0)
                throw new InvalidDataException("PDF đã ký không có dữ liệu.");
            return bytes;
        }

        private static void RunWithShareCredentials(string userName, string password, Action action)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Chưa cấu hình đầy đủ tài khoản và mật khẩu thư mục PDF ký số.");

            string configuredUser = userName.Trim();
            string domain;
            string account;
            int separator = configuredUser.IndexOf('\\');
            if (separator >= 0)
            {
                domain = configuredUser.Substring(0, separator);
                account = configuredUser.Substring(separator + 1);
                if (string.IsNullOrWhiteSpace(domain) || string.IsNullOrWhiteSpace(account) ||
                    account.IndexOf('\\') >= 0)
                    throw new ArgumentException("Tài khoản thư mục PDF phải có dạng DOMAIN\\user.");
            }
            else if (configuredUser.IndexOf('@') >= 0)
            {
                // Với UPN (user@domain), Windows yêu cầu tham số domain là null.
                domain = null;
                account = configuredUser;
            }
            else
            {
                throw new ArgumentException(
                    "Tài khoản thư mục PDF phải có dạng DOMAIN\\user hoặc user@domain.");
            }
            ShareWriter.RunAsUser(domain, account, password, action);
        }

        private static string BuildFileName(string pattern, long id, string codeBenhPham)
        {
            string effectivePattern = string.IsNullOrWhiteSpace(pattern)
                ? "{IDChiDinhChiTiet}_{CodeBenhPham}_signed_0.pdf" : pattern;
            string result = effectivePattern
                .Replace("{IDChiDinhChiTiet}", id.ToString())
                .Replace("{CodeBenhPham}", SafeFileName(codeBenhPham));
            result = SafeFileName(result);
            if (!result.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) result += ".pdf";
            return result;
        }

        private static string SafeFileName(string value)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string result = new string((value ?? string.Empty)
                .Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
            return string.IsNullOrWhiteSpace(result) ? "khong_ma_benh_pham" : result;
        }

        private static void ValidateRoot(string rootPath)
        {
            if (string.IsNullOrWhiteSpace(rootPath) || !rootPath.StartsWith(@"\\") ||
                rootPath.Length < 5 || rootPath.Substring(2).IndexOf('\\') <= 0 ||
                string.IsNullOrWhiteSpace(rootPath.Substring(rootPath.IndexOf('\\', 2) + 1)))
                throw new ArgumentException("Thư mục PDF ký số phải là đường dẫn mạng UNC hợp lệ.");
        }
    }

    internal static class ShareWriter
    {
        private const int LOGON32_LOGON_NEW_CREDENTIALS = 9;
        private const int LOGON32_PROVIDER_WINNT50 = 3;

        public static void RunAsUser(string domain, string username, string password, Action action)
        {
            if (action == null) throw new ArgumentNullException("action");
            IntPtr token = IntPtr.Zero;
            try
            {
                if (!LogonUser(username, domain, password,
                    LOGON32_LOGON_NEW_CREDENTIALS, LOGON32_PROVIDER_WINNT50, out token))
                {
                    int error = Marshal.GetLastWin32Error();
                    throw new Win32Exception(error, "Không thể tạo ngữ cảnh tài khoản lưu PDF ký số.");
                }
                using (WindowsIdentity identity = new WindowsIdentity(token))
                using (WindowsImpersonationContext context = identity.Impersonate())
                    action();
            }
            finally
            {
                if (token != IntPtr.Zero) CloseHandle(token);
            }
        }

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool LogonUser(string user, string domain, string pass,
            int logonType, int provider, out IntPtr token);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr handle);
    }
}
