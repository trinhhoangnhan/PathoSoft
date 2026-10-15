// File: PathoSoft/Infrastructure/SignedPdfStorage.cs
// Version: v2026.10.10.10
// Updated: 2026-10-10
// Changes: Read the full PNG path constructed by the form using existing SMB credentials; distinguish missing images from connection/access errors.

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;

namespace PathoSoft.Infrastructure
{
    public static class SignedPdfStorage
    {
        private static readonly object storageLogSync = new object();

        public static void TestConnection(string rootPath, string userName, string password)
        {
            CheckArchiveAccess(rootPath, userName, password, DateTime.Now, null);
        }

        // Gọi trước HSM. Thử đúng thư mục ngày và tên file sẽ dùng để phát hành.
        public static void EnsureArchiveAccess(string rootPath, string userName, string password,
            string fileNamePattern, long idChiDinhChiTiet, string codeBenhPham, DateTime archiveDate)
        {
            string fileName = BuildFileName(fileNamePattern, idChiDinhChiTiet, codeBenhPham);
            CheckArchiveAccess(rootPath, userName, password, archiveDate, fileName);
        }

        private static void CheckArchiveAccess(string rootPath, string userName, string password,
            DateTime archiveDate, string fileName)
        {
            ValidateRoot(rootPath);
            RunWithShareCredentials("Kiểm tra quyền lưu PDF", rootPath, userName, password, operation =>
            {
                string folder = PrepareArchiveFolder(rootPath, archiveDate, operation);
                ProbeFolderAccess(folder, operation);
                if (!string.IsNullOrEmpty(fileName))
                    CheckExistingFileAccess(Path.Combine(folder, fileName), operation);
                operation.Detail = "checked=createDirectory,createFile,readFile,overwriteFile,deleteFile,deleteDirectory" +
                    (string.IsNullOrEmpty(fileName) ? string.Empty : "; checkedDestination=True");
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
            RunWithShareCredentials("Chép PDF đã ký", rootPath, userName, password, operation =>
            {
                // Mọi I/O UNC, kể cả kiểm tra bản sao, nằm trong cùng ngữ cảnh chứng thực.
                // Kiểm tra lại ngày thật sau khi ký, kể cả khi HSM chạy qua nửa đêm.
                string folder = PrepareArchiveFolder(rootPath, signedAt, operation);
                destination = Path.Combine(folder, fileName);
                operation.SetStep("Chép/ghi đè PDF đã ký", destination);
                File.Copy(sourcePath, destination, true);
                operation.SetStep("Đọc và kiểm tra bản sao PDF", destination);
                using (FileStream copied = new FileStream(destination, FileMode.Open,
                    FileAccess.Read, FileShare.Read))
                {
                    if (copied.Length != new FileInfo(sourcePath).Length)
                        throw new IOException("PDF ký số sao chép không đầy đủ.");
                    operation.Detail = "copiedBytes=" + copied.Length.ToString(CultureInfo.InvariantCulture);
                }
            }, sourcePath);
            return destination;
        }

        public static void DeleteArchivedSignedPdf(string signedPdfPath, string rootPath,
            string userName, string password)
        {
            ValidateRoot(rootPath);
            if (string.IsNullOrWhiteSpace(signedPdfPath) ||
                !signedPdfPath.StartsWith(@"\\", StringComparison.Ordinal))
                throw new ArgumentException("Không có đường dẫn UNC hợp lệ của PDF đã ký để xóa.");

            string root = Path.GetFullPath(rootPath).TrimEnd(Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar);
            string target = Path.GetFullPath(signedPdfPath);
            if (!target.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(Path.GetExtension(target), ".pdf", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("PDF cần xóa phải nằm trong thư mục PDF ký số đang cấu hình.");

            RunWithShareCredentials("Xóa PDF đã ký", root, userName, password, operation =>
            {
                operation.SetStep("Truy cập thư mục gốc SMB", root);
                if ((File.GetAttributes(root) & FileAttributes.Directory) == 0)
                    throw new IOException("Đường dẫn lưu PDF không phải thư mục.");
                operation.SetStep("Xóa PDF đã ký", target);
                try
                {
                    if ((File.GetAttributes(target) & FileAttributes.Directory) != 0)
                        throw new IOException("Đường dẫn PDF cần xóa là một thư mục.");
                    File.Delete(target);
                    operation.Detail = "deleted=True";
                }
                catch (FileNotFoundException) { operation.Detail = "alreadyAbsent=True"; }
                catch (DirectoryNotFoundException) { operation.Detail = "alreadyAbsent=True"; }

                operation.SetStep("Xác nhận PDF đã xóa", target);
                try
                {
                    File.GetAttributes(target);
                    throw new IOException("PDF đã ký vẫn còn tồn tại sau thao tác xóa.");
                }
                catch (FileNotFoundException) { }
                catch (DirectoryNotFoundException) { }
            });
        }

        public static string BuildDoctorSignaturePath(string rootPath, string doctorCode)
        {
            ValidateRoot(rootPath);
            string code = (doctorCode ?? string.Empty).Trim();
            if (code.Length == 0 || code.Length > 100 || code == "." || code == ".." ||
                code.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                code.IndexOf('\\') >= 0 || code.IndexOf('/') >= 0 || code.EndsWith(".", StringComparison.Ordinal))
                throw new ArgumentException("Mã bác sĩ không hợp lệ để đặt tên file ảnh chữ ký.");
            string deviceName = code.Split('.')[0].ToUpperInvariant();
            if (new[] { "CON", "PRN", "AUX", "NUL" }.Contains(deviceName) ||
                (deviceName.Length == 4 && (deviceName.StartsWith("COM", StringComparison.Ordinal) ||
                    deviceName.StartsWith("LPT", StringComparison.Ordinal)) &&
                    deviceName[3] >= '1' && deviceName[3] <= '9'))
                throw new ArgumentException("Mã bác sĩ trùng tên thiết bị Windows, không thể đặt tên file PNG.");
            string path = Path.Combine(Path.GetFullPath(rootPath), "NhanVien_HinhChuKy", code + ".png");
            if (path.Length > 1000)
                throw new ArgumentException("Đường dẫn ảnh chữ ký bác sĩ vượt quá 1000 ký tự.");
            return path;
        }

        public static string SaveDoctorSignatureImage(string base64Image, string doctorCode,
            string rootPath, string userName, string password)
        {
            string destination = BuildDoctorSignaturePath(rootPath, doctorCode);
            // Xác nhận ảnh và chuyển về PNG trước khi tạo/ghi đè bất kỳ file nào.
            byte[] png = ConvertDoctorSignatureToPng(base64Image);
            RunWithShareCredentials("Lưu ảnh chữ ký bác sĩ", rootPath, userName, password, operation =>
            {
                operation.SetStep("Truy cập thư mục gốc SMB", rootPath);
                if ((File.GetAttributes(rootPath) & FileAttributes.Directory) == 0)
                    throw new IOException("Đường dẫn lưu ảnh chữ ký không phải thư mục.");
                string folder = Path.GetDirectoryName(destination);
                operation.SetStep("Tạo thư mục ảnh chữ ký bác sĩ", folder);
                Directory.CreateDirectory(folder);
                string temporary = Path.Combine(folder, ".signature-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    operation.SetStep("Ghi PNG tạm", temporary);
                    WriteProbe(temporary, FileMode.CreateNew, png);
                    operation.SetStep("Kiểm tra PNG tạm", temporary);
                    if (!File.ReadAllBytes(temporary).SequenceEqual(png))
                        throw new IOException("Ảnh chữ ký PNG ghi không đầy đủ.");
                    operation.SetStep("Lưu/ghi đè ảnh chữ ký bác sĩ", destination);
                    bool exists;
                    try
                    {
                        if ((File.GetAttributes(destination) & FileAttributes.Directory) != 0)
                            throw new IOException("Tên file ảnh chữ ký trùng với một thư mục.");
                        exists = true;
                    }
                    catch (FileNotFoundException) { exists = false; }
                    // Cùng thư mục/cùng ổ: ảnh đích chỉ được đổi sau khi PNG đã ghi đủ.
                    if (exists) File.Replace(temporary, destination, null);
                    else File.Move(temporary, destination);
                    operation.Detail = "savedPngBytes=" + png.Length.ToString(CultureInfo.InvariantCulture);
                }
                finally
                {
                    try { File.Delete(temporary); }
                    catch (Exception cleanupError)
                    {
                        operation.CleanupDetail = "cleanupImageTempError=" + GetErrorCode(cleanupError);
                    }
                }
            });
            return destination;
        }

        public static byte[] ReadDoctorSignatureImage(string rootPath, string doctorCode,
            string userName, string password)
        {
            string path = BuildDoctorSignaturePath(rootPath, doctorCode);
            byte[] bytes = null;
            RunWithShareCredentials("Đọc ảnh chữ ký bác sĩ", path, userName, password, operation =>
            {
                operation.SetStep("Đọc ảnh chữ ký bác sĩ", path);
                bytes = File.ReadAllBytes(path);
                operation.Detail = "readImageBytes=" + bytes.Length.ToString(CultureInfo.InvariantCulture);
            });
            if (bytes == null || bytes.Length == 0)
                throw new InvalidDataException("File ảnh chữ ký bác sĩ không có dữ liệu.");
            return bytes;
        }

        public static byte[] ReadDoctorSignatureImageFile(string imagePath, string rootPath,
            string userName, string password)
        {
            ValidateRoot(rootPath);
            if (string.IsNullOrWhiteSpace(imagePath) || !Path.IsPathRooted(imagePath) ||
                !string.Equals(Path.GetExtension(imagePath), ".png", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Đường dẫn file ảnh chữ ký bác sĩ phải là PNG hợp lệ.");
            string root = Path.GetFullPath(rootPath);
            string target = Path.GetFullPath(imagePath);
            string expected = BuildDoctorSignaturePath(root, Path.GetFileNameWithoutExtension(target));
            if (!string.Equals(target, expected, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Ảnh chữ ký phải nằm trong thư mục NhanVien_HinhChuKy đang cấu hình.");

            byte[] bytes = null;
            RunWithShareCredentials("Đọc file ảnh chữ ký bác sĩ", root, userName, password, operation =>
            {
                // Kiểm tra root trước: lỗi kết nối/quyền không bị hiểu nhầm thành không có ảnh.
                operation.SetStep("Truy cập thư mục gốc SMB", root);
                if ((File.GetAttributes(root) & FileAttributes.Directory) == 0)
                    throw new IOException("Đường dẫn lưu ảnh chữ ký không phải thư mục.");
                operation.SetStep("Đọc file ảnh chữ ký bác sĩ", target);
                try { bytes = File.ReadAllBytes(target); }
                catch (FileNotFoundException) { operation.Detail = "imageAbsent=True"; return; }
                catch (DirectoryNotFoundException) { operation.Detail = "imageFolderAbsent=True"; return; }
                if (bytes.Length == 0)
                    throw new InvalidDataException("File ảnh chữ ký bác sĩ không có dữ liệu.");
                operation.Detail = "readImageBytes=" + bytes.Length.ToString(CultureInfo.InvariantCulture);
            });
            return bytes;
        }

        private static byte[] ConvertDoctorSignatureToPng(string base64Image)
        {
            if (string.IsNullOrWhiteSpace(base64Image))
                throw new InvalidDataException("HIS không trả dữ liệu ảnh chữ ký.");
            string encoded = base64Image.Trim();
            if (encoded.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                int comma = encoded.IndexOf(',');
                if (comma <= 0 || !encoded.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) ||
                    !encoded.Substring(0, comma).EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Chuỗi ảnh chữ ký HIS không phải Data URI ảnh Base64 hợp lệ.");
                encoded = encoded.Substring(comma + 1);
            }
            byte[] bytes;
            try { bytes = Convert.FromBase64String(encoded); }
            catch (FormatException ex)
            {
                throw new InvalidDataException("NhanVien_HinhChuKy phải chứa dữ liệu ảnh Base64, không phải mã băm.", ex);
            }
            try
            {
                using (MemoryStream input = new MemoryStream(bytes, false))
                using (Image image = Image.FromStream(input, true, true))
                using (Bitmap bitmap = new Bitmap(image))
                using (MemoryStream output = new MemoryStream())
                {
                    bitmap.Save(output, ImageFormat.Png);
                    return output.ToArray();
                }
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException("NhanVien_HinhChuKy giải mã được nhưng không chứa ảnh hợp lệ.", ex);
            }
        }

        public static byte[] ReadSignedPdf(string signedPdfPath,
            string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(signedPdfPath) || !Path.IsPathRooted(signedPdfPath))
                throw new ArgumentException("Đường dẫn PDF đã ký không hợp lệ.");

            byte[] bytes = null;
            if (signedPdfPath.StartsWith(@"\\", StringComparison.Ordinal))
            {
                RunWithShareCredentials("Đọc PDF đã ký", signedPdfPath, userName, password, operation =>
                {
                    operation.SetStep("Đọc PDF đã ký", signedPdfPath);
                    // Không dùng File.Exists: API này trả false cả khi bị từ chối quyền.
                    bytes = File.ReadAllBytes(signedPdfPath);
                    operation.Detail = "readBytes=" + bytes.Length.ToString(CultureInfo.InvariantCulture);
                });
            }
            else
                bytes = File.ReadAllBytes(signedPdfPath);

            if (bytes == null || bytes.Length == 0)
                throw new InvalidDataException("PDF đã ký không có dữ liệu.");
            return bytes;
        }

        private static string PrepareArchiveFolder(string rootPath, DateTime date, StorageOperation operation)
        {
            operation.SetStep("Truy cập thư mục gốc SMB", rootPath);
            // GetAttributes giữ nguyên lỗi chứng thực/quyền, khác với Directory.Exists.
            if ((File.GetAttributes(rootPath) & FileAttributes.Directory) == 0)
                throw new IOException("Đường dẫn lưu PDF không phải thư mục.");
            string folder = Path.Combine(rootPath, date.Year.ToString("0000"),
                date.Month.ToString("00"), date.Day.ToString("00"));
            operation.SetStep("Tạo/truy cập thư mục ngày", folder);
            Directory.CreateDirectory(folder);
            return folder;
        }

        private static void ProbeFolderAccess(string folder, StorageOperation operation)
        {
            string probeFolder = Path.Combine(folder, ".pathosoft-access-test-" + Guid.NewGuid().ToString("N"));
            // File thử nằm trực tiếp trong thư mục ngày, để nhận cùng ACL kế thừa
            // với PDF thật (không chỉ thử quyền trên file ở trong một thư mục con).
            string probeFile = probeFolder + ".tmp";
            bool createdFolder = false;
            try
            {
                operation.SetStep("Tạo thư mục thử", probeFolder);
                Directory.CreateDirectory(probeFolder);
                createdFolder = true;
                byte[] first = Guid.NewGuid().ToByteArray();
                byte[] second = Guid.NewGuid().ToByteArray();
                operation.SetStep("Tạo và ghi file thử", probeFile);
                WriteProbe(probeFile, FileMode.CreateNew, first);
                operation.SetStep("Đọc file thử", probeFile);
                if (!File.ReadAllBytes(probeFile).SequenceEqual(first))
                    throw new IOException("Dữ liệu đọc lại từ file thử không khớp.");
                operation.SetStep("Ghi đè file thử", probeFile);
                WriteProbe(probeFile, FileMode.Create, second);
                operation.SetStep("Đọc file thử sau ghi đè", probeFile);
                if (!File.ReadAllBytes(probeFile).SequenceEqual(second))
                    throw new IOException("Dữ liệu file thử sau ghi đè không khớp.");
                operation.SetStep("Xóa file thử", probeFile);
                File.Delete(probeFile);
                operation.SetStep("Xóa thư mục thử", probeFolder);
                Directory.Delete(probeFolder, false);
            }
            catch
            {
                // Dọn rác trong cùng ngữ cảnh tài khoản. Không che mất lỗi đầu tiên.
                if (createdFolder)
                {
                    try { File.Delete(probeFile); }
                    catch (Exception cleanupError)
                    {
                        operation.CleanupDetail = "cleanupFileError=" + GetErrorCode(cleanupError);
                    }
                    try { Directory.Delete(probeFolder, false); }
                    catch (Exception cleanupError)
                    {
                        operation.CleanupDetail += "; cleanupDirectoryError=" + GetErrorCode(cleanupError) +
                            "; cleanupPath=" + probeFolder;
                    }
                }
                throw;
            }
        }

        private static void WriteProbe(string path, FileMode mode, byte[] data)
        {
            using (FileStream stream = new FileStream(path, mode, FileAccess.Write, FileShare.None))
            {
                stream.Write(data, 0, data.Length);
                stream.Flush(true);
            }
        }

        private static void CheckExistingFileAccess(string destination, StorageOperation operation)
        {
            operation.SetStep("Kiểm tra PDF đích đã tồn tại", destination);
            FileAttributes attributes;
            try { attributes = File.GetAttributes(destination); }
            catch (FileNotFoundException) { return; }
            if ((attributes & FileAttributes.Directory) != 0)
                throw new IOException("Tên file PDF đích trùng với một thư mục.");
            if ((attributes & FileAttributes.ReadOnly) != 0)
                throw new UnauthorizedAccessException("PDF đích có thuộc tính ReadOnly; không thể ghi đè.");
            // Mở để kiểm tra quyền trên chính file cũ, không ghi hoặc cắt ngắn nội dung.
            operation.SetStep("Kiểm tra quyền đọc/ghi PDF đích", destination);
            using (FileStream stream = new FileStream(destination, FileMode.Open,
                FileAccess.ReadWrite, FileShare.Read)) { }
        }

        private static void RunWithShareCredentials(string name, string targetPath,
            string userName, string password, Action<StorageOperation> action, string signedLocalPath = null)
        {
            StorageOperation operation = new StorageOperation(name, userName, targetPath);
            LogStorage(operation, "BẮT ĐẦU", null);
            try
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
                        account.IndexOf('\\') >= 0 || domain == ".")
                        throw new ArgumentException("Dùng DOMAIN\\user hoặc TEN_MAY_CHU\\user; không dùng .\\user trên máy trạm.");
                }
                else if (configuredUser.IndexOf('@') > 0 &&
                    configuredUser.IndexOf('@') == configuredUser.LastIndexOf('@') &&
                    configuredUser.IndexOf('@') < configuredUser.Length - 1)
                {
                    domain = null;
                    account = configuredUser;
                }
                else
                    throw new ArgumentException("Tài khoản thư mục PDF phải có dạng DOMAIN\\user, TEN_MAY_CHU\\user hoặc user@domain.");

                operation.SetStep("Tạo ngữ cảnh chứng thực SMB", targetPath);
                // NEW_CREDENTIALS dùng tài khoản này cho kết nối outbound. Thành công
                // tại LogonUser chưa xác nhận mật khẩu hoặc ACL phía máy chủ.
                // Action chỉ đồng bộ: không await/Task.Run bên trong impersonation.
                ShareWriter.RunAsUser(domain, account, password, () => action(operation));
                LogStorage(operation, "THÀNH CÔNG", operation.Detail);
            }
            catch (Exception ex)
            {
                int error = GetErrorCode(ex);
                LogStorage(operation, "THẤT BẠI", "errorType=" + ex.GetType().Name +
                    "; errorCode=" + error.ToString(CultureInfo.InvariantCulture) +
                    "; hresult=" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture) +
                    (string.IsNullOrEmpty(operation.CleanupDetail) ? string.Empty : "; " + operation.CleanupDetail));
                if (!(ex is IOException) && !(ex is UnauthorizedAccessException) &&
                    !(ex is Win32Exception) && !(ex is ArgumentException) && !(ex is SecurityException))
                    throw;
                string message = name + " thất bại.\nTài khoản SMB cấu hình: " + operation.UserName +
                    "\nBước: " + operation.Step + "\nĐường dẫn: " + operation.TargetPath +
                    "\nMã lỗi: " + error.ToString(CultureInfo.InvariantCulture) +
                    "\n" + ex.Message + "\n" + GetErrorHint(error);
                if (!string.IsNullOrEmpty(signedLocalPath))
                    message += "\nPDF đã ký còn ở máy trạm: " + signedLocalPath +
                        ". Kết quả chưa được phát hành; hãy sửa quyền lưu trữ trước khi thử lại.";
                if (!string.IsNullOrEmpty(operation.CleanupDetail))
                    message += "\nKhông dọn hết dữ liệu thử: " + operation.CleanupDetail;
                throw new InvalidOperationException(message, ex);
            }
        }

        private static int GetErrorCode(Exception error)
        {
            Win32Exception windowsError = error as Win32Exception;
            if (windowsError != null) return windowsError.NativeErrorCode;
            // Chỉ tách Win32 khi HRESULT có FACILITY_WIN32, không gán nhầm lỗi CLR.
            return (error.HResult & unchecked((int)0xFFFF0000)) == unchecked((int)0x80070000)
                ? error.HResult & 0xFFFF : error.HResult;
        }

        private static string GetErrorHint(int error)
        {
            switch (error)
            {
                case 5:
                    return "Máy chủ từ chối truy cập. Kiểm tra tài khoản/mật khẩu, quyền Share: Change và NTFS: Modify trên thư mục gốc, thư mục ngày và file đích; kiểm tra kế thừa và các quyền Deny.";
                case 86:
                case 1326:
                case 1330:
                case 1331:
                case 1909:
                    return "Kiểm tra đúng DOMAIN/TEN_MAY_CHU, mật khẩu, trạng thái tài khoản hoặc khóa tài khoản lưu PDF.";
                case 53:
                case 67:
                    return "Kiểm tra tên máy chủ, tên share, kết nối mạng và truy cập SMB đến máy chủ lưu PDF.";
                case 1219:
                    return "Có kết nối SMB đến cùng máy chủ bằng tài khoản khác. Kiểm tra kết nối liên quan; ứng dụng không tự ngắt các kết nối mạng đang dùng.";
                case 32:
                case 33:
                    return "File đích đang bị khóa. Đóng chương trình đang giữ file rồi kiểm tra lại.";
                default:
                    return "Dùng Kiểm tra thư mục trên màn hình Cấu hình ký số; xem log/luu-pdf-yyyyMMdd.log để xác định bước lỗi.";
            }
        }

        private static void LogStorage(StorageOperation operation, string status, string detail)
        {
            // Hàm này được gọi trước/sau RunAsUser, không ghi log trong impersonation.
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log");
                string file = Path.Combine(folder, "luu-pdf-" + DateTime.Now.ToString("yyyyMMdd",
                    CultureInfo.InvariantCulture) + ".log");
                string entry = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz",
                    CultureInfo.InvariantCulture) + " | " + operation.Id + " | " + operation.Name +
                    " | " + status + " | configuredAccount=" + OneLine(operation.UserName) +
                    "; logonType=NEW_CREDENTIALS; step=" + OneLine(operation.Step) +
                    "; path=" + OneLine(operation.TargetPath) +
                    (string.IsNullOrEmpty(detail) ? string.Empty : "; " + OneLine(detail)) + Environment.NewLine;
                lock (storageLogSync)
                {
                    Directory.CreateDirectory(folder);
                    File.AppendAllText(file, entry, new UTF8Encoding(false));
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine("Không ghi được log lưu PDF: " + error.GetType().Name);
            }
        }

        private static string OneLine(string value)
        {
            return (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ");
        }

        private sealed class StorageOperation
        {
            public readonly string Id = Guid.NewGuid().ToString("N");
            public readonly string Name;
            public readonly string UserName;
            public string Step;
            public string TargetPath;
            public string Detail;
            public string CleanupDetail;

            public StorageOperation(string name, string userName, string targetPath)
            {
                Name = name;
                UserName = string.IsNullOrWhiteSpace(userName) ? "(chưa cấu hình)" : userName.Trim();
                SetStep("Kiểm tra cấu hình tài khoản", targetPath);
            }

            public void SetStep(string step, string targetPath)
            {
                Step = step;
                TargetPath = targetPath;
            }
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
                string.IsNullOrWhiteSpace(rootPath.Substring(rootPath.IndexOf('\\', 2) + 1)) ||
                rootPath.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                rootPath.StartsWith(@"\\.\", StringComparison.Ordinal))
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
