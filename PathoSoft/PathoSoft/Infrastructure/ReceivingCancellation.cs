// File: PathoSoft/Infrastructure/ReceivingCancellation.cs
// Version: v2026.10.14.5
// Updated: 2026-10-14
// Changes: Cancel local receiving/gross/image records first, delete scoped physical images, and attempt HIS unconfirmation once without blocking local completion.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    internal sealed class ReceivingCancellationResult
    {
        public string Message { get; set; }
        public bool HasImageWarning { get; set; }
        public bool HisUpdated { get; set; }
    }

    internal static class ReceivingCancellation
    {
        public static Task<ReceivingCancellationResult> CancelAsync(string specimen, long expectedHisId, string actorId)
        {
            specimen = (specimen ?? string.Empty).Trim();
            return Task.Run(() => CancelCore(specimen, expectedHisId, actorId));
        }

        private static ReceivingCancellationResult CancelCore(string specimen, long expectedHisId, string actorId)
        {
            DataSet deleted;
            ImageStorageSettingDTO setting = null;
            var imageErrors = new List<string>();
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                try { setting = ImageStorageSettingBUS.Get(local); }
                catch (Exception ex)
                {
                    Logger.Error("Bỏ xác nhận: chưa đọc được cấu hình thư mục ảnh. SoTieuBan=" + specimen, ex);
                    imageErrors.Add("Chưa đọc được cấu hình thư mục ảnh.");
                }
                // SQL checks current result rows again, deletes children before parents,
                // commits, then returns paths captured before deletion.
                deleted = TTXacNhanBUS.HuyXacNhanWithFiles(specimen, expectedHisId, local);
            }
            DataTable header = deleted.Tables.Cast<DataTable>().FirstOrDefault(t => t.Columns.Contains("KetQua"));
            if (header == null || header.Rows.Count != 1 || Convert.ToInt32(header.Rows[0]["KetQua"]) != 1)
                throw new InvalidOperationException("Chưa xác nhận được kết quả bỏ tiếp nhận; kiểm tra dữ liệu GPB và log trước khi thử lại.");
            DataRow record = header.Rows[0];
            long hisId = record["IDChiTietChiDinh"] == DBNull.Value ? 0 : Convert.ToInt64(record["IDChiTietChiDinh"]);
            Logger.Info("Bỏ xác nhận GPB thành công | SoTieuBan=" + specimen + " | IDChiTietChiDinh=" + hisId +
                " | images=" + Text(record, "SoHinhDaXoa") + " | blocks=" + Text(record, "SoBlockDaXoa") +
                " | gross=" + Text(record, "SoDaiTheDaXoa") + " | user=" + actorId);

            try { DeleteImages(specimen, deleted, setting, imageErrors); }
            catch (Exception ex)
            {
                Logger.Error("Đã bỏ xác nhận GPB nhưng dọn file ảnh chưa hoàn tất. SoTieuBan=" + specimen, ex);
                imageErrors.Add("Dọn file ảnh chưa hoàn tất.");
            }

            // Filesystem failures still do not prevent the independent HIS attempt.
            string hisMessage = "Hồ sơ nội bộ không có chỉ định HIS.";
            bool hisUpdated = false;
            if (hisId > 0)
            {
                try
                {
                    var builder = new SqlConnectionStringBuilder(PathoSoftDatabase.GetHisConnectionString());
                    builder.ConnectTimeout = 5;
                    using (SqlConnection his = new SqlConnection(builder.ConnectionString))
                    {
                        his.Open();
                        HISIntegrationBUS.HuyXacNhanDichVu(hisId, actorId, his);
                    }
                    hisMessage = "Đã cập nhật bỏ xác nhận trên HIS.";
                    hisUpdated = true;
                }
                catch (Exception ex)
                {
                    hisMessage = "Không cập nhật được HIS; đã bỏ qua trong lần này. Dữ liệu GPB đã được xóa.";
                    Logger.Error("Bỏ xác nhận HIS được bỏ qua | SoTieuBan=" + specimen + " | IDChiTietChiDinh=" + hisId, ex);
                }
            }
            return new ReceivingCancellationResult
            {
                HasImageWarning = imageErrors.Count > 0,
                HisUpdated = hisUpdated,
                Message = "Đã bỏ xác nhận số tiêu bản " + specimen + ".\r\nĐã xóa dữ liệu nhận mẫu, đại thể, block và hình ảnh trong GPB.\r\n" +
                    (imageErrors.Count == 0 ? "Đã dọn file ảnh liên quan.\r\n" :
                        "Có file ảnh chưa xác nhận xóa được; xem đường dẫn và lỗi trong Logs/app_yyyyMMdd.log.\r\n") + hisMessage
            };
        }

        private static string Text(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToString(row[column]).Trim() : string.Empty;
        }

        private static void DeleteImages(string specimen, DataSet data, ImageStorageSettingDTO setting, List<string> errors)
        {
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dates = new HashSet<DateTime>();
            AddCode(codes, specimen);
            foreach (DataTable table in data.Tables)
                foreach (DataRow row in table.Rows)
                {
                    foreach (string column in new[] { "SoTieuBanHinh", "SoTieuBanTamHinh", "SoTieuBanDaiThe", "SoTieuBanTamDaiThe" })
                        AddCode(codes, Text(row, column));
                    foreach (string column in new[] { "NgayNhan", "NgayLuuHinh", "NgayNhanMau", "NgayMoTa", "NgayTao" })
                        if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                            dates.Add(Convert.ToDateTime(row[column]).Date);
                }
            if (dates.Count == 0) dates.Add(DateTime.Today);
            var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                Path.GetFullPath(Path.Combine(Application.StartupPath, "PictureTemp"))
            };
            if (setting != null && !string.IsNullOrWhiteSpace(setting.RootPath))
            {
                try
                {
                    ImageStorageSettingBUS.Validate(setting);
                    ImageStorageService.EnsureAuthenticatedSession(setting);
                    string storageRoot = Path.GetFullPath(setting.RootPath);
                    if ((File.GetAttributes(storageRoot) & FileAttributes.Directory) == 0)
                        throw new IOException("Đường dẫn lưu ảnh không phải thư mục.");
                    using (var entries = Directory.EnumerateFileSystemEntries(storageRoot).GetEnumerator())
                        entries.MoveNext();
                    roots.Add(storageRoot);
                }
                catch (Exception ex) { Warn(errors, setting.RootPath, ex); }
            }
            else if (data.Tables.Cast<DataTable>().Any(t => t.Columns.Contains("HinhAnhID") && t.Rows.Count > 0))
                Warn(errors, "GPB_URLChupHinh", new IOException("Chưa cấu hình thư mục ảnh để dọn ảnh đã ghi nhận trong DB."));

            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string root in roots)
            {
                var bases = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { root };
                foreach (DateTime date in dates) bases.Add(Path.Combine(root, date.ToString("yyyy"), date.ToString("yyMM")));
                foreach (string folder in bases)
                {
                    foreach (string code in codes)
                    {
                        string grossFolder = Path.Combine(folder, "DT" + code);
                        try
                        {
                            CheckDirectories(root, grossFolder);
                            foreach (string file in Directory.GetFiles(grossFolder, "*", SearchOption.TopDirectoryOnly))
                                if (IsImage(file)) DeleteFile(root, file, codes, visited, errors);
                            if (Directory.GetFileSystemEntries(grossFolder).Length == 0) Directory.Delete(grossFolder, false);
                        }
                        catch (FileNotFoundException) { }
                        catch (DirectoryNotFoundException) { }
                        catch (Exception ex) { Warn(errors, grossFolder, ex); }
                        foreach (string prefix in new[] { "x100_", "x400_" })
                            foreach (string extension in new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff" })
                                DeleteFile(root, Path.Combine(folder, prefix + code + extension), codes, visited, errors);
                    }
                }
                foreach (DataTable table in data.Tables)
                    if (table.Columns.Contains("DuongDanFile"))
                        foreach (DataRow row in table.Rows)
                        {
                            try
                            {
                                string stored = Text(row, "DuongDanFile");
                                string fileName = Text(row, "TenFile");
                                if (Path.IsPathRooted(stored))
                                {
                                    if (Within(root, stored)) DeleteFile(root, stored, codes, visited, errors);
                                    else if (!roots.Any(r => Within(r, stored)))
                                        Warn(errors, stored, new IOException("Đường dẫn ảnh nằm ngoài thư mục ảnh cấu hình; chưa xóa file này."));
                                }
                                else
                                {
                                    foreach (string folder in bases)
                                    {
                                        if (stored.Length > 0) DeleteFile(root, Path.Combine(folder, stored), codes, visited, errors);
                                        if (fileName.Length > 0)
                                            foreach (string code in codes)
                                                DeleteFile(root, Path.Combine(folder, "DT" + code, Path.GetFileName(fileName)), codes, visited, errors);
                                    }
                                }
                            }
                            catch (Exception ex) { Warn(errors, Text(row, "DuongDanFile"), ex); }
                        }
            }
        }

        private static void AddCode(HashSet<string> codes, string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return;
            if (code == "." || code == ".." || code.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                code.IndexOf('\\') >= 0 || code.IndexOf('/') >= 0)
                throw new IOException("Mã số tiêu bản không hợp lệ để xác định ảnh liên quan.");
            codes.Add(code);
        }

        private static bool Within(string root, string path)
        {
            string prefix = Path.GetFullPath(root).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return Path.GetFullPath(path).StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsImage(string file)
        {
            return new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff", ".gif" }
                .Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);
        }

        private static void CheckDirectories(string root, string target)
        {
            if (string.Equals(Path.GetFullPath(root).TrimEnd('\\', '/'),
                Path.GetFullPath(target).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)) return;
            if (!Within(root, target)) throw new IOException("Đường dẫn vượt ngoài thư mục ảnh cấu hình.");
            string current = target;
            while (!string.Equals(Path.GetFullPath(current).TrimEnd('\\', '/'), Path.GetFullPath(root).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
            {
                if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Thư mục ảnh là liên kết đến vị trí khác; chưa xóa tự động.");
                current = Path.GetDirectoryName(current);
            }
        }

        private static void DeleteFile(string root, string file, HashSet<string> codes, HashSet<string> visited, List<string> errors)
        {
            try
            {
                file = Path.GetFullPath(file);
                if (!visited.Add(file)) return;
                string name = Path.GetFileName(file);
                string[] parts = file.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
                bool owned = codes.Any(code => parts.Any(p => string.Equals(p, "DT" + code, StringComparison.OrdinalIgnoreCase)) ||
                    Regex.IsMatch(name, @"^(?:x100_|x400_)" + Regex.Escape(code) + @"\.[^.]+$", RegexOptions.IgnoreCase) ||
                    Regex.IsMatch(name, @"^DT" + Regex.Escape(code) + @"\d{2}\.[^.]+$", RegexOptions.IgnoreCase));
                if (!Within(root, file))
                    throw new IOException("Đường dẫn ảnh vượt ngoài thư mục cấu hình; chưa xóa file này.");
                FileAttributes attributes = File.GetAttributes(file);
                if (!owned || !IsImage(file))
                    throw new IOException("Chưa xác định được file ảnh thuộc đúng số tiêu bản; chưa xóa file này.");
                CheckDirectories(root, Path.GetDirectoryName(file));
                if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                    throw new IOException("Đường dẫn không phải file ảnh thông thường.");
                File.Delete(file);
                if (File.Exists(file)) throw new IOException("File ảnh vẫn tồn tại sau thao tác xóa.");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
            catch (Exception ex) { Warn(errors, file, ex); }
        }

        private static void Warn(List<string> errors, string path, Exception ex)
        {
            errors.Add(path);
            Logger.Error("Bỏ xác nhận: chưa dọn được ảnh | path=" + path, ex);
        }
    }
}
