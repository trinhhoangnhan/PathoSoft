// File: DAO/DatabaseConnectionConfigDAO.cs
// Version: v2026.10.22.4
// Updated: 2026-10-22
// Changes: Read/test database settings and commit selected connection to runtime/source config with recovery.
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml;
using DTO;

namespace DAO
{
    /// <summary>Truy cập SQL/file của cấu hình kết nối; không phụ thuộc WinForms.</summary>
    public static class DatabaseConnectionConfigDAO
    {
        /// <summary>Đọc hai file, tự chọn App.config ở project debug hoặc cạnh bộ chạy.</summary>
        public static DatabaseConfigSnapshotDTO Load(string runtimePath, string appConfigPath)
        {
            runtimePath = Path.GetFullPath(runtimePath);
            if (string.IsNullOrWhiteSpace(appConfigPath)) appConfigPath = FindAppConfig(runtimePath);
            appConfigPath = Path.GetFullPath(appConfigPath);
            ValidatePaths(runtimePath, appConfigPath);
            byte[] runtime = ReadOptional(runtimePath), source = ReadOptional(appConfigPath);
            XmlDocument document = Parse(runtime);
            if (source != null) RequireEditableSection(Parse(source));
            RequireEditableSection(document);
            string his = ReadConnection(document, DatabaseConnectionProfileDTO.HisKey);
            string gpb = ReadConnection(document, DatabaseConnectionProfileDTO.GpbKey);
            // Chỉ dùng bộ giải mã Uit cũ khi đang đọc đúng cấu hình tiến trình hiện tại.
            if (SamePath(runtimePath, AppDomain.CurrentDomain.SetupInformation.ConfigurationFile))
            {
                if (!IsSqlConnection(his)) his = ReadLegacy(true, his);
                if (!IsSqlConnection(gpb)) gpb = ReadLegacy(false, gpb);
            }
            return new DatabaseConfigSnapshotDTO
            {
                RuntimePath = runtimePath, AppConfigPath = appConfigPath,
                RuntimeHash = Hash(runtime), AppConfigHash = Hash(source),
                HisConnectionString = his, GpbConnectionString = gpb
            };
        }

        /// <summary>Mỗi lần kiểm tra sở hữu một kết nối SQL, chỉ chạy truy vấn đọc tên DB.</summary>
        public static string Test(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT DB_NAME()", connection))
            {
                command.CommandTimeout = builder.ConnectTimeout;
                connection.Open();
                return Convert.ToString(command.ExecuteScalar());
            }
        }

        /// <summary>
        /// Chuẩn bị cả hai file trước khi ghi; lưu App.config rồi file chạy. Khi một bước
        /// lỗi, phục hồi file đã ghi từ bản gốc. File backup được giữ để đối chiếu/phục hồi.
        /// </summary>
        public static DatabaseConfigSnapshotDTO Save(DatabaseConfigSnapshotDTO expected,
            string key, string connectionString)
        {
            if (expected == null) throw new ArgumentNullException("expected");
            ValidateKey(key);
            ValidatePaths(expected.RuntimePath, expected.AppConfigPath);
            string lockName = "PathoSoft.DbConfig." + Hash(Encoding.UTF8.GetBytes(
                Path.GetFullPath(expected.RuntimePath).ToUpperInvariant()));
            using (var mutex = new Mutex(false, lockName))
            {
                bool owned = false;
                try
                {
                    try { owned = mutex.WaitOne(TimeSpan.FromSeconds(10)); }
                    catch (AbandonedMutexException) { owned = true; }
                    if (!owned) throw new IOException("Một phiên PathoSoft khác đang lưu cấu hình. Vui lòng thử lại.");
                    return SaveLocked(expected, key, connectionString);
                }
                finally { if (owned) mutex.ReleaseMutex(); }
            }
        }

        /// <summary>Điều phối commit và rollback khi đã sở hữu khóa cho cấu hình đang chạy.</summary>
        private static DatabaseConfigSnapshotDTO SaveLocked(DatabaseConfigSnapshotDTO expected,
            string key, string connectionString)
        {
            byte[] runtime = RequireExpected(expected.RuntimePath, expected.RuntimeHash);
            byte[] source = RequireExpected(expected.AppConfigPath, expected.AppConfigHash);
            var runtimeChange = new FileChange(expected.RuntimePath, runtime, Patch(runtime, key, connectionString));
            var sourceChange = new FileChange(expected.AppConfigPath, source, Patch(source ?? runtime, key, connectionString));
            try
            {
                // Cả hai tài liệu đã parse/kiểm tra và stage xong trước lần thay file đầu tiên.
                Stage(sourceChange); Stage(runtimeChange);
                Commit(sourceChange); Commit(runtimeChange);
                Verify(runtimeChange); Verify(sourceChange);
            }
            catch (Exception saveError)
            {
                Exception restoreError = null;
                try { Restore(runtimeChange); } catch (Exception ex) { restoreError = ex; }
                try { Restore(sourceChange); } catch (Exception ex) { restoreError = ex; }
                if (restoreError != null)
                    throw new IOException("Lưu cấu hình chưa hoàn tất và chưa thể phục hồi tự động. " +
                        "Kiểm tra các bản sao lưu: " + runtimeChange.Backup + "; " + sourceChange.Backup,
                        new AggregateException(saveError, restoreError));
                throw new IOException("Không thể lưu đồng bộ hai file; các file đã ghi được phục hồi. " + saveError.Message, saveError);
            }
            finally { DeleteTemporary(sourceChange); DeleteTemporary(runtimeChange); }
            if (SamePath(expected.RuntimePath, AppDomain.CurrentDomain.SetupInformation.ConfigurationFile))
                ConfigurationManager.RefreshSection("connectionStrings");
            var saved = Load(expected.RuntimePath, expected.AppConfigPath);
            saved.RuntimeBackupPath = runtimeChange.Backup;
            saved.AppConfigBackupPath = sourceChange.Backup;
            return saved;
        }

        /// <summary>Dữ liệu file thuộc một lần lưu; không dùng biến tĩnh giữ connection string.</summary>
        private sealed class FileChange
        {
            internal readonly string Path, Temp, Backup;
            internal readonly byte[] Original, Updated;
            internal bool Committed;
            /// <summary>Giữ bản gốc/bản mới và tên file tạm, backup riêng cho mỗi lần lưu.</summary>
            internal FileChange(string path, byte[] original, byte[] updated)
            {
                Path = path; Original = original; Updated = updated;
                string suffix = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N");
                Temp = path + "." + suffix + ".tmp";
                Backup = original == null ? null : path + "." + suffix + ".bak";
            }
        }

        /// <summary>Ghi file tạm cùng thư mục để bước thay thế không qua khác ổ đĩa.</summary>
        private static void Stage(FileChange change)
        {
            using (var stream = new FileStream(change.Temp, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, FileOptions.WriteThrough))
            { stream.Write(change.Updated, 0, change.Updated.Length); stream.Flush(true); }
        }

        /// <summary>Kiểm tra lại phiên bản ngay trước replace; không ghi đè sửa đổi ngoài màn hình.</summary>
        private static void Commit(FileChange change)
        {
            RequireExpected(change.Path, Hash(change.Original));
            if (change.Original == null) File.Move(change.Temp, change.Path);
            else File.Replace(change.Temp, change.Path, change.Backup);
            change.Committed = true;
        }

        /// <summary>Đọc lại file vừa lưu; phát hiện ghi thiếu hoặc thay đổi trong lúc commit.</summary>
        private static void Verify(FileChange change)
        { RequireExpected(change.Path, Hash(change.Updated)); }

        /// <summary>Phục hồi đúng file đã commit; không chép đè một thay đổi ngoài luồng.</summary>
        private static void Restore(FileChange change)
        {
            if (!change.Committed) return;
            RequireExpected(change.Path, Hash(change.Updated));
            if (change.Original == null) File.Delete(change.Path);
            else
            {
                using (var stream = new FileStream(change.Temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { stream.Write(change.Original, 0, change.Original.Length); stream.Flush(true); }
                File.Replace(change.Temp, change.Path, null);
            }
            change.Committed = false;
        }

        /// <summary>Dọn file tạm của đúng phiên lưu; không xóa file backup.</summary>
        private static void DeleteTemporary(FileChange change)
        {
            try { File.Delete(change.Temp); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>Chỉ chỉnh khóa đã chọn, giữ nguyên các section/tùy chọn khác trong tài liệu.</summary>
        private static byte[] Patch(byte[] original, string key, string connectionString)
        {
            XmlDocument document = Parse(original);
            XmlElement section = RequireEditableSection(document);
            if (section == null)
            { section = document.CreateElement("connectionStrings"); document.DocumentElement.AppendChild(section); }
            XmlNodeList previous = section.SelectNodes("add[@name='" + key + "'] | remove[@name='" + key + "']");
            for (int i = previous.Count - 1; i >= 0; i--) section.RemoveChild(previous[i]);
            XmlElement entry = document.CreateElement("add");
            entry.SetAttribute("name", key); entry.SetAttribute("connectionString", connectionString);
            entry.SetAttribute("providerName", "System.Data.SqlClient"); section.AppendChild(entry);
            using (var output = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(output, new XmlWriterSettings
                { Encoding = new UTF8Encoding(false), Indent = false, NewLineHandling = NewLineHandling.None, CloseOutput = false }))
                    document.Save(writer);
                return output.ToArray();
            }
        }

        /// <summary>Đọc XML an toàn, giữ whitespace/comment; tạo tài liệu mới nếu file chưa có.</summary>
        private static XmlDocument Parse(byte[] content)
        {
            var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            if (content == null) document.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?><configuration />");
            else using (var input = new MemoryStream(content))
            using (var reader = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                document.Load(reader);
            if (document.DocumentElement == null || document.DocumentElement.Name != "configuration")
                throw new ConfigurationErrorsException("File phải có phần tử gốc configuration.");
            return document;
        }

        /// <summary>Không làm mất cấu hình chuyển sang file ngoài hoặc section đang mã hóa.</summary>
        private static XmlElement RequireEditableSection(XmlDocument document)
        {
            XmlNodeList sections = document.DocumentElement.SelectNodes("connectionStrings");
            if (sections.Count > 1) throw new ConfigurationErrorsException("File có nhiều section connectionStrings.");
            var section = sections.Count == 0 ? null : (XmlElement)sections[0];
            if (section != null && (section.HasAttribute("configSource") || section.HasAttribute("configProtectionProvider")))
                throw new ConfigurationErrorsException("connectionStrings đang dùng file ngoài hoặc mã hóa section. Cần chuyển về cấu hình trực tiếp trước khi sửa bằng màn hình này.");
            return section;
        }

        /// <summary>Đọc riêng một khóa, không trả toàn bộ nội dung file chứa cấu hình khác.</summary>
        private static string ReadConnection(XmlDocument document, string key)
        {
            XmlNode entry = document.SelectSingleNode("/configuration/connectionStrings/add[@name='" + key + "']");
            return entry == null ? string.Empty : ((XmlElement)entry).GetAttribute("connectionString");
        }

        /// <summary>Giữ tương thích bộ đọc cấu hình Uit của phiên bản đang dùng.</summary>
        private static string ReadLegacy(bool his, string fallback)
        {
            try { return his ? PathoSoftDatabase.GetHisConnectionString() : PathoSoftDatabase.GetConnectionString(); }
            catch (InvalidOperationException) { return fallback; }
            catch (ConfigurationErrorsException) { return fallback; }
        }

        /// <summary>Phân biệt chuỗi SQL chuẩn và giá trị mã hóa cũ mà không ghi log giá trị.</summary>
        private static bool IsSqlConnection(string value)
        {
            try { return !string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(new SqlConnectionStringBuilder(value).DataSource); }
            catch (ArgumentException) { return false; }
        }

        /// <summary>Chỉ dò các vị trí xác định, không quét ổ đĩa hoặc source khác.</summary>
        private static string FindAppConfig(string runtimePath)
        {
            string folder = Path.GetDirectoryName(runtimePath);
            string projectFolder = Path.GetFullPath(Path.Combine(folder, "..", ".."));
            string projectConfig = Path.Combine(projectFolder, "app.config");
            if (File.Exists(Path.Combine(projectFolder, "PathoSoft.csproj")) && File.Exists(projectConfig)) return projectConfig;
            return Path.Combine(folder, "app.config");
        }

        /// <summary>Chặn chọn nhầm file khác hoặc dùng cùng một đường dẫn cho hai mục.</summary>
        private static void ValidatePaths(string runtimePath, string appConfigPath)
        {
            if (!Path.IsPathRooted(runtimePath) || !Path.IsPathRooted(appConfigPath) || SamePath(runtimePath, appConfigPath) ||
                !string.Equals(Path.GetFileName(appConfigPath), "app.config", StringComparison.OrdinalIgnoreCase) ||
                !Path.GetFileName(runtimePath).EndsWith(".exe.config", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Cần chọn file .exe.config của ứng dụng và file app.config riêng biệt bằng đường dẫn tuyệt đối.");
        }

        /// <summary>Giới hạn các tên khóa được phép ghi vào connectionStrings.</summary>
        private static void ValidateKey(string key)
        {
            if (key != DatabaseConnectionProfileDTO.HisKey && key != DatabaseConnectionProfileDTO.GpbKey)
                throw new ArgumentException("Chỉ hỗ trợ kết nối HIS và GPB.");
        }

        /// <summary>Đọc vắng file hợp lệ; không coi lỗi quyền hoặc thư mục hỏng là vắng file.</summary>
        private static byte[] ReadOptional(string path)
        {
            try { return File.ReadAllBytes(path); }
            catch (FileNotFoundException) { return null; }
        }

        /// <summary>CAS theo nội dung đọc trước đó; yêu cầu tải lại khi có thay đổi ngoài luồng.</summary>
        private static byte[] RequireExpected(string path, string expectedHash)
        {
            byte[] current = ReadOptional(path);
            if (!string.Equals(Hash(current), expectedHash, StringComparison.Ordinal))
                throw new IOException("File cấu hình đã thay đổi từ lúc tải. Hãy tải lại trước khi lưu: " + path);
            return current;
        }

        /// <summary>Mã phiên nội dung, không đưa connection string vào log hoặc tên khóa.</summary>
        private static string Hash(byte[] content)
        {
            if (content == null) return null;
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(content)).Replace("-", string.Empty);
        }

        /// <summary>So sánh đường dẫn theo cách Windows sử dụng trong ứng dụng.</summary>
        private static bool SamePath(string first, string second)
        { return string.Equals(Path.GetFullPath(first), Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase); }
    }
}
