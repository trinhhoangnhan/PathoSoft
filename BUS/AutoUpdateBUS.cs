// Version: v2026.10.20.2 — one bounded I/O worker; timeout never starts a second stuck SMB call.
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DAO;
using PathoSoft.UpdateCore;

namespace BUS
{
    public static class AutoUpdateBUS
    {
        private static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);
        private static readonly SemaphoreSlim LocalGate = new SemaphoreSlim(1, 1);
        public static DTO.AutoUpdateSettingDTO Load(string exe) { return AutoUpdateSettingsDAO.Load(exe); }
        public static void Save(string exe, UpdateSettings setting) { AutoUpdateSettingsDAO.Save(exe, setting); }
        public static Task<bool> AuthorizeAsync(string login, string menu, string action)
        { return Task.Run(() => AutoUpdateSettingsDAO.Authorize(login, menu, action)); }
        public static Task<Release> CheckAsync(string root, UpdateSettings s, CancellationToken token)
        { return Run(root, () => UpdateFeedDAO.ReadRelease(root, s, token), token); }
        public static Task<Release> StageAsync(string root, UpdateSettings s, string id, CancellationToken token)
        { return Run(root, () => UpdateFeedDAO.CopyPackage(root, s, id, token), token); }
        public static async Task<Release> GetStagedAsync(string root, CancellationToken token)
        {
            // A stuck SMB check must not block installing an already verified local package.
            if (!await LocalGate.WaitAsync(0, token)) throw new InvalidOperationException("Đang kiểm tra gói local.");
            try { return await Task.Run(() => { token.ThrowIfCancellationRequested(); return PackageService.GetStaged(root); }); }
            finally { LocalGate.Release(); }
        }
        private static async Task<Release> Run(string root, Func<Release> operation, CancellationToken token)
        {
            if (!await Gate.WaitAsync(0, token)) throw new InvalidOperationException("Tác vụ nguồn cập nhật trước vẫn đang xử lý. Vui lòng đợi.");
            Task<Release> worker = Task.Run(() =>
            {
                try
                {
                    Directory.CreateDirectory(Files.Work(root, "locks"));
                    using (new FileStream(Files.Work(root, "io.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)) return operation();
                }
                finally { Gate.Release(); }
            });
            if (await Task.WhenAny(worker, Task.Delay(TimeSpan.FromSeconds(30), token)) != worker)
            {
                // Observe eventual error, retain gate until native/file I/O actually finishes.
                _ = worker.ContinueWith(t => Files.Log(root, "background-io", t.Exception.GetBaseException()), TaskContinuationOptions.OnlyOnFaulted);
                token.ThrowIfCancellationRequested(); throw new TimeoutException("Nguồn cập nhật phản hồi chậm. Chương trình vẫn hoạt động; tác vụ nền sẽ tự kết thúc.");
            }
            return await worker;
        }
    }
}
