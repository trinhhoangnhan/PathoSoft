// File: PathoSoft/Infrastructure/ImageStorageService.cs
// Version: v2026.10.19.10
// Updated: 2026-10-19
// Changes: Warm the shared SMB authentication cache in the background at main load; preserve v2026.10.19.8 image reads and authentication behavior.

using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using DTO;

namespace PathoSoft.Infrastructure
{
    public static class ImageStorageService
    {
        // One startup worker across main instances; children share AuthenticationCache below.
        private static readonly System.Threading.SemaphoreSlim AuthenticationWarmupGate =
            new System.Threading.SemaphoreSlim(1, 1);

        public static async System.Threading.Tasks.Task WarmUpAuthenticationAsync(
            System.Threading.CancellationToken cancellation)
        {
            bool entered = false;
            ImageStorageSettingDTO setting = null;
            var total = System.Diagnostics.Stopwatch.StartNew();
            long settingsElapsedMs = 0, authenticationElapsedMs = 0;
            string stage = "queue", outcome = "failed", errorType = string.Empty;
            int errorCode = 0;
            try
            {
                await AuthenticationWarmupGate.WaitAsync(cancellation).ConfigureAwait(false);
                entered = true;
                await System.Threading.Tasks.Task.Run(() =>
                {
                    cancellation.ThrowIfCancellationRequested();
                    stage = "settings";
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    try { setting = BUS.ImageStorageSettingBUS.Get(); }
                    finally { settingsElapsedMs = watch.ElapsedMilliseconds; }

                    cancellation.ThrowIfCancellationRequested();
                    BUS.ImageStorageSettingBUS.Validate(setting);
                    stage = "authentication";
                    watch.Restart();
                    try { EnsureAuthenticatedSession(setting); }
                    finally { authenticationElapsedMs = watch.ElapsedMilliseconds; }
                    cancellation.ThrowIfCancellationRequested();

                    // Local paths/current Windows identity need no explicit WNet authentication.
                    outcome = BUS.ImageStorageSettingBUS.IsUncPath(setting.RootPath) &&
                        !string.IsNullOrWhiteSpace(setting.WindowsUserName) ? "ready" : "skipped";
                    stage = "complete";
                }, cancellation).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                outcome = "cancelled";
                throw;
            }
            catch (Exception ex)
            {
                errorType = ex.GetType().Name;
                var windowsError = ex as Win32Exception;
                if (windowsError != null) errorCode = windowsError.NativeErrorCode;
                throw;
            }
            finally
            {
                // Do not retain a credential DTO on main or in a static settings cache.
                if (setting != null)
                {
                    setting.WindowsUserName = string.Empty;
                    setting.WindowsPassword = string.Empty;
                }
                if (entered) AuthenticationWarmupGate.Release();
                total.Stop();
                string message = "[IMAGE-AUTH-WARMUP] outcome=" + outcome + "; stage=" + stage +
                    "; settingsMs=" + settingsElapsedMs + "; authenticationMs=" + authenticationElapsedMs +
                    "; totalMs=" + total.ElapsedMilliseconds + "; errorType=" + errorType +
                    "; nativeError=" + errorCode;
                if (outcome == "failed") Logger.Warn(message);
                else Logger.Info(message);
            }
        }

        public static void TestConnection(ImageStorageSettingDTO setting)
        {
            BUS.ImageStorageSettingBUS.Validate(setting);
            EnsureAuthenticatedSessionCached(setting, true);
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
            using (ImageStorageService.EnterImageWriteScope())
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
        }

        // The cache retains a credential fingerprint and completion/error, never the password.
        // In-flight calls for one share/account/configuration are joined, not duplicated.
        private sealed class AuthenticationEntry
        {
            internal readonly System.Threading.Tasks.TaskCompletionSource<Exception> Completion =
                new System.Threading.Tasks.TaskCompletionSource<Exception>(
                    System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);
            internal DateTime ExpiresAt;
        }

        private static readonly object AuthenticationGate = new object();
        private static readonly System.Collections.Generic.Dictionary<string, AuthenticationEntry> AuthenticationCache =
            new System.Collections.Generic.Dictionary<string, AuthenticationEntry>(StringComparer.Ordinal);

        // Create-only recovery and explicit microscopic saves/deletes must not interleave.
        // This is a process-local file gate, never a SQL transaction/database lock.
        private static readonly object ImageWriteGate = new object();
        private sealed class ImageWriteScope : IDisposable
        {
            private bool disposed;
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                System.Threading.Monitor.Exit(ImageWriteGate);
            }
        }

        public static IDisposable EnterImageWriteScope()
        {
            return EnterImageWriteScope(System.Threading.CancellationToken.None);
        }

        internal static IDisposable EnterImageWriteScope(System.Threading.CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            System.Threading.Monitor.Enter(ImageWriteGate);
            try
            {
                cancellation.ThrowIfCancellationRequested();
                return new ImageWriteScope();
            }
            catch { System.Threading.Monitor.Exit(ImageWriteGate); throw; }
        }

        public static void EnsureAuthenticatedSession(ImageStorageSettingDTO setting)
        {
            EnsureAuthenticatedSessionCached(setting, false);
        }

        private static void EnsureAuthenticatedSessionCached(ImageStorageSettingDTO setting, bool forceRefresh)
        {
            if (setting == null) throw new ArgumentNullException("setting");
            if (!BUS.ImageStorageSettingBUS.IsUncPath(setting.RootPath) ||
                string.IsNullOrWhiteSpace(setting.WindowsUserName)) return;

            string key = GetAuthenticationKey(setting);
            AuthenticationEntry entry;
            bool owner = false;
            lock (AuthenticationGate)
            {
                DateTime now = DateTime.UtcNow;
                if (AuthenticationCache.TryGetValue(key, out entry) && entry.Completion.Task.IsCompleted &&
                    (forceRefresh || entry.ExpiresAt <= now))
                {
                    AuthenticationCache.Remove(key);
                    entry = null;
                }
                if (entry == null)
                {
                    // Bound completed entries. Never evict an in-flight native call.
                    if (AuthenticationCache.Count >= 32)
                    {
                        var completedKeys = new System.Collections.Generic.List<string>();
                        foreach (var item in AuthenticationCache)
                            if (item.Value.Completion.Task.IsCompleted) completedKeys.Add(item.Key);
                        foreach (string oldKey in completedKeys) AuthenticationCache.Remove(oldKey);
                    }
                    entry = new AuthenticationEntry();
                    AuthenticationCache.Add(key, entry);
                    owner = true;
                }
            }
            if (owner)
            {
                Exception error = null;
                try { EnsureAuthenticatedSessionCore(setting); }
                catch (Exception ex) { error = ex; }
                lock (AuthenticationGate)
                {
                    entry.ExpiresAt = DateTime.UtcNow.AddSeconds(error == null ? 120 : 3);
                    entry.Completion.SetResult(error);
                }
            }
            // This synchronous API is retained for existing writes. Result reads call it only in a worker.
            Exception failure = entry.Completion.Task.GetAwaiter().GetResult();
            if (failure != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }

        internal static void InvalidateAuthentication(ImageStorageSettingDTO setting)
        {
            if (setting == null || !BUS.ImageStorageSettingBUS.IsUncPath(setting.RootPath) ||
                string.IsNullOrWhiteSpace(setting.WindowsUserName)) return;
            string key = GetAuthenticationKey(setting);
            lock (AuthenticationGate)
            {
                AuthenticationEntry entry;
                if (AuthenticationCache.TryGetValue(key, out entry) && entry.Completion.Task.IsCompleted)
                    AuthenticationCache.Remove(key);
            }
        }

        private static string GetAuthenticationKey(ImageStorageSettingDTO setting)
        {
            // Case folding is only for share/account, never for the case-sensitive password.
            string material = GetShareRoot(setting.RootPath).ToUpperInvariant() + "\0" +
                setting.WindowsUserName.Trim().ToUpperInvariant() + "\0" + (setting.WindowsPassword ?? string.Empty);
            using (var hash = System.Security.Cryptography.SHA256.Create())
                return Convert.ToBase64String(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(material)));
        }

        private static void EnsureAuthenticatedSessionCore(ImageStorageSettingDTO setting)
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
    // All fields are captured on the UI thread before queueing. No connection or control crosses threads.
    internal sealed class ResultImageReadRequest
    {
        internal ImageStorageSettingDTO Setting;
        internal string Specimen, StartupPath;
        internal DateTime ImageDate;
        internal bool Gross, HasGrossRecord;
        internal string GrossFile1, GrossFile2, OfficialSpecimen, TemporarySpecimen;
        internal string LegacyGrossFile1, LegacyGrossFile2;
    }

    internal sealed class ResultImageReadResult : IDisposable
    {
        internal System.Drawing.Bitmap First, Second;
        internal string Folder, AuthenticationErrorType, ReadErrorType;
        internal int AuthenticationErrorCode;
        internal long AuthenticationElapsedMs;
        public void Dispose()
        {
            if (First != null) { First.Dispose(); First = null; }
            if (Second != null) { Second.Dispose(); Second = null; }
        }
    }

    internal static class ResultImageReadService
    {
        // Native SMB calls and FileStream reads cannot be interrupted safely. Bound worker count.
        private static readonly System.Threading.SemaphoreSlim ReadSlots = new System.Threading.SemaphoreSlim(3);

        internal static async System.Threading.Tasks.Task<ResultImageReadResult> ReadAsync(
            ResultImageReadRequest request, System.Threading.CancellationToken cancellation)
        {
            await ReadSlots.WaitAsync(cancellation).ConfigureAwait(false);
            try
            {
                return await System.Threading.Tasks.Task.Run(() => Read(request, cancellation), cancellation)
                    .ConfigureAwait(false);
            }
            finally { ReadSlots.Release(); }
        }

        private static ResultImageReadResult Read(ResultImageReadRequest request,
            System.Threading.CancellationToken cancellation)
        {
            var result = new ResultImageReadResult();
            try
            {
                cancellation.ThrowIfCancellationRequested();
                result.Folder = ImageStorageService.GetStorageFolderPath(request.Setting, request.ImageDate);
                bool remoteReady = true;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                try { ImageStorageService.EnsureAuthenticatedSession(request.Setting); }
                catch (Exception ex) when (ex is ArgumentException || ex is UnauthorizedAccessException ||
                    ex is IOException || ex is Win32Exception)
                {
                    remoteReady = false;
                    result.AuthenticationErrorType = ex.GetType().Name;
                    var windowsError = ex as Win32Exception;
                    result.AuthenticationErrorCode = windowsError == null ? ex.HResult : windowsError.NativeErrorCode;
                }
                finally { watch.Stop(); result.AuthenticationElapsedMs = watch.ElapsedMilliseconds; }
                cancellation.ThrowIfCancellationRequested();
                if (!request.Gross)
                {
                    result.First = ReadMicroscopic(request, result, "x100_", remoteReady, cancellation);
                    cancellation.ThrowIfCancellationRequested();
                    result.Second = ReadMicroscopic(request, result, "x400_", remoteReady, cancellation);
                }
                else if (request.HasGrossRecord)
                {
                    // A saved gross record uses only its two chosen print slots; never enumerate its directory.
                    result.First = ReadSelectedGross(request, result, request.GrossFile1, remoteReady, cancellation);
                    cancellation.ThrowIfCancellationRequested();
                    result.Second = ReadSelectedGross(request, result, request.GrossFile2, remoteReady, cancellation);
                }
                else ReadLegacyGross(request, result, remoteReady, cancellation);
                cancellation.ThrowIfCancellationRequested();
                return result;
            }
            catch { result.Dispose(); throw; }
        }

        private static System.Drawing.Bitmap ReadMicroscopic(ResultImageReadRequest request,
            ResultImageReadResult result, string prefix, bool remoteReady,
            System.Threading.CancellationToken cancellation)
        {
            string fileName = prefix + request.Specimen + ".jpg";
            string local = Path.Combine(request.StartupPath, "PictureTemp", fileName);
            if (!remoteReady) return ReadBitmap(local, request, result, cancellation);
            string saved = Path.Combine(result.Folder, fileName);
            try
            {
                if (File.Exists(local))
                {
                    using (ImageStorageService.EnterImageWriteScope(cancellation))
                    {
                        // Recheck inside the same gate as explicit UI save/delete.
                        if (File.Exists(local) && !File.Exists(saved))
                        {
                            cancellation.ThrowIfCancellationRequested();
                            Directory.CreateDirectory(result.Folder);
                            cancellation.ThrowIfCancellationRequested();
                            // Do not overwrite a file created by a concurrent edit/save.
                            File.Copy(local, saved, false);
                        }
                    }
                }
                return ReadBitmap(saved, request, result, cancellation);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is Win32Exception)
            {
                result.ReadErrorType = ex.GetType().Name;
                ImageStorageService.InvalidateAuthentication(request.Setting);
                // A concurrent writer may have won the create-only recovery copy.
                if (File.Exists(saved)) return ReadBitmap(saved, request, result, cancellation);
                return ReadBitmap(local, request, result, cancellation);
            }
        }

        private static System.Drawing.Bitmap ReadSelectedGross(ResultImageReadRequest request,
            ResultImageReadResult result, string nameOrPath, bool remoteReady,
            System.Threading.CancellationToken cancellation)
        {
            if (string.IsNullOrWhiteSpace(nameOrPath)) return null;
            var paths = new System.Collections.Generic.List<string>();
            string fileName = Path.GetFileName(nameOrPath);
            if (string.IsNullOrWhiteSpace(fileName)) return null;
            if (Path.IsPathRooted(nameOrPath) && (remoteReady || !BUS.ImageStorageSettingBUS.IsUncPath(nameOrPath)))
                paths.Add(nameOrPath);
            var specimens = new System.Collections.Generic.List<string>();
            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string raw in new[] { request.Specimen, request.OfficialSpecimen, request.TemporarySpecimen })
            {
                string specimen = (raw ?? string.Empty).Trim();
                if (specimen.Length > 0 && seen.Add(specimen)) specimens.Add(specimen);
            }
            if (remoteReady)
            {
                foreach (string specimen in specimens) paths.Add(Path.Combine(result.Folder, "DT" + specimen, fileName));
                paths.Add(Path.Combine(result.Folder, fileName));
            }
            foreach (string specimen in specimens)
            {
                if (remoteReady) paths.Add(Path.Combine(request.Setting.RootPath, "DT" + specimen, fileName));
                paths.Add(Path.Combine(request.StartupPath, "PictureTemp", "DT" + specimen, fileName));
            }
            paths.Add(Path.Combine(request.StartupPath, "PictureTemp", fileName));
            // Preserve first-existing-file priority, including a corrupt selected image remaining empty.
            foreach (string path in paths)
            {
                cancellation.ThrowIfCancellationRequested();
                if (File.Exists(path)) return ReadBitmap(path, request, result, cancellation);
            }
            return null;
        }

        private static void ReadLegacyGross(ResultImageReadRequest request, ResultImageReadResult result,
            bool remoteReady, System.Threading.CancellationToken cancellation)
        {
            string temp = Path.Combine(request.StartupPath, "PictureTemp");
            var old1 = new System.Collections.Generic.List<string>();
            var old2 = new System.Collections.Generic.List<string>();
            if (remoteReady)
            {
                old1.Add(Path.Combine(result.Folder, request.LegacyGrossFile1));
                old2.Add(Path.Combine(result.Folder, request.LegacyGrossFile2));
            }
            old1.Add(Path.Combine(temp, request.LegacyGrossFile1));
            old2.Add(Path.Combine(temp, request.LegacyGrossFile2));
            result.First = ReadFirstValid(old1, request, result, cancellation);
            result.Second = ReadFirstValid(old2, request, result, cancellation);
            if (result.First != null && result.Second != null) return;
            var folders = new System.Collections.Generic.List<string>();
            if (remoteReady)
            {
                folders.Add(Path.Combine(result.Folder, "DT" + request.Specimen));
                folders.Add(Path.Combine(request.Setting.RootPath, "DT" + request.Specimen));
            }
            folders.Add(Path.Combine(temp, "DT" + request.Specimen));
            var files = new System.Collections.Generic.List<string>();
            var seenFiles = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string folder in folders)
            {
                cancellation.ThrowIfCancellationRequested();
                try
                {
                    foreach (string file in Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly))
                    {
                        string extension = Path.GetExtension(file);
                        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                            extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                            extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase))
                            if (seenFiles.Add(file)) files.Add(file);
                    }
                }
                catch (DirectoryNotFoundException) { }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                { result.ReadErrorType = ex.GetType().Name; }
            }
            // Stable sort retains the original date-folder/root/local priority for equal filenames.
            var ordered = System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderBy(files,
                file => Path.GetFileName(file), StringComparer.OrdinalIgnoreCase));
            int index = 0;
            if (result.First == null && index < ordered.Count)
            {
                result.First = ReadBitmap(ordered[index], request, result, cancellation);
                if (result.First != null) index++;
            }
            if (result.Second == null)
                while (index < ordered.Count)
                {
                    result.Second = ReadBitmap(ordered[index++], request, result, cancellation);
                    if (result.Second != null) break;
                }
        }

        private static System.Drawing.Bitmap ReadFirstValid(System.Collections.Generic.IEnumerable<string> paths,
            ResultImageReadRequest request, ResultImageReadResult result, System.Threading.CancellationToken cancellation)
        {
            foreach (string path in paths)
            {
                var bitmap = ReadBitmap(path, request, result, cancellation);
                if (bitmap != null) return bitmap;
            }
            return null;
        }

        private static System.Drawing.Bitmap ReadBitmap(string path, ResultImageReadRequest request,
            ResultImageReadResult result, System.Threading.CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(path)) return null;
            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var image = System.Drawing.Image.FromStream(stream, true, true))
                    return new System.Drawing.Bitmap(image);
            }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is ArgumentException || ex is System.Runtime.InteropServices.ExternalException || ex is OutOfMemoryException)
            {
                result.ReadErrorType = ex.GetType().Name;
                if (ex is UnauthorizedAccessException || ex is IOException)
                    ImageStorageService.InvalidateAuthentication(request.Setting);
                return null;
            }
        }
    }

}
