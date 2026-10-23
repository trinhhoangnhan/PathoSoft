// Version: v2026.10.20.2 — all controls accessed on the UI thread.
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using PathoSoft.UpdateCore;

namespace PathoSoft.Infrastructure.Update
{
    public sealed class UpdateCoordinator : IDisposable
    {
        public static UpdateCoordinator Current { get; private set; }
        public static string Root => Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
        public static string Exe => Application.ExecutablePath;
        public Release Available { get; private set; }
        public string Status { get; private set; } = "Chưa kiểm tra cập nhật.";
        public event EventHandler Changed;
        private readonly Form owner;
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
        private bool working, disposed, installRequested;
        public UpdateCoordinator(Form main)
        {
            owner = main; Current = this; timer.Tick += OnTick; ReloadSettings();
        }
        public void ReloadSettings()
        {
            var s = AutoUpdateBUS.Load(Exe); timer.Stop(); timer.Interval = s.IntervalMinutes * 60000;
            if (s.Enabled) timer.Start();
        }
        public async void Start()
        {
            try
            {
                try { Available = await AutoUpdateBUS.GetStagedAsync(Root, cancellation.Token); if (Available != null) SetStatus("Đã có gói local: " + Available.ReleaseId); }
                catch (Exception ex) { Files.Log(Root, "staged-read", ex); }
                var s = AutoUpdateBUS.Load(Exe); if (s.Enabled && s.CheckOnStartup) await CheckAsync(s.PreDownload);
            }
            catch (Exception ex) { Failure(ex); }
        }
        private async void OnTick(object sender, EventArgs e)
        { try { if (!working && !installRequested) await CheckAsync(AutoUpdateBUS.Load(Exe).PreDownload); } catch (Exception ex) { Failure(ex); } }
        private void SetStatus(string value)
        { if (disposed) return; Status = value; Changed?.Invoke(this, EventArgs.Empty); }
        private void Failure(Exception ex)
        { Files.Log(Root, "check-or-stage", ex); SetStatus(ex.Message); }
        public async Task CheckAsync(bool download)
        {
            if (working) throw new InvalidOperationException("Đang kiểm tra hoặc tải gói.");
            working = true;
            try
            {
                SetStatus("Đang kiểm tra nguồn cập nhật…");
                var setting = AutoUpdateBUS.Load(Exe); Available = await AutoUpdateBUS.CheckAsync(Root, setting, cancellation.Token);
                SetStatus(Available == null ? "Đang sử dụng bản mới nhất trên kênh này." : "Có bản mới: " + Available.ReleaseId);
                if (download && Available != null)
                { SetStatus("Đang tải gói " + Available.ReleaseId + "…"); await AutoUpdateBUS.StageAsync(Root, setting, Available.ReleaseId, cancellation.Token); SetStatus("Đã tải và xác minh " + Available.ReleaseId + "."); }
            }
            catch (Exception ex) { Failure(ex); throw; }
            finally { working = false; }
        }
        public async Task DownloadAsync()
        {
            if (Available == null || working) throw new InvalidOperationException("Cần kiểm tra bản cập nhật trước hoặc đợi tác vụ đang chạy.");
            working = true;
            try { SetStatus("Đang tải gói…"); await AutoUpdateBUS.StageAsync(Root, AutoUpdateBUS.Load(Exe), Available.ReleaseId, cancellation.Token); SetStatus("Đã tải và xác minh " + Available.ReleaseId + "."); }
            catch (Exception ex) { Failure(ex); throw; }
            finally { working = false; }
        }
        public async Task RequestInstallAsync()
        {
            if (installRequested) throw new InvalidOperationException("Đã có yêu cầu cài đặt đang xử lý.");
            installRequested = true;
            try { await InstallCoreAsync(); }
            finally { installRequested = false; }
        }
        private async Task InstallCoreAsync()
        {
            if (working || UpdateActivityRegistry.IsBusy) throw new InvalidOperationException("Đang có thao tác nghiệp vụ hoặc ghi ảnh. Vui lòng đợi hoàn tất.");
            var staged = await AutoUpdateBUS.GetStagedAsync(Root, cancellation.Token);
            if (staged != null) Available = staged;
            if (Available == null) await CheckAsync(false);
            if (Available == null) return;
            string id = Available.ReleaseId;
            // Downloads/verification complete before closing any business form.
            if (staged == null || staged.ReleaseId != id) await DownloadAsync();
            if (UpdateActivityRegistry.IsBusy) throw new InvalidOperationException("Đang có thao tác nghiệp vụ. Gói đã tải sẽ được giữ để cài sau.");
            if (XtraMessageBox.Show(owner, "Đóng ứng dụng để cài " + id + " và mở lại? Các màn hình đang mở vẫn xử lý xác nhận thoát như hiện tại.", "Cập nhật phần mềm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string updater = Files.Under(Root, "bootstrap/PathoSoft.Updater.exe");
            if (!File.Exists(updater)) throw new FileNotFoundException("Chưa cài bootstrap. IT cần chạy Install-AutoUpdate.ps1.");
            string token = Guid.NewGuid().ToString("N");
            using (var process = Process.GetCurrentProcess())
                Files.Save(Files.Work(Root, "requests/" + token + ".json"), new ApplyRequest { ReleaseId = id, ParentPid = process.Id, ParentStartTicks = process.StartTime.ToUniversalTime().Ticks, Token = token });
            var start = new ProcessStartInfo(updater, "apply " + token) { WorkingDirectory = Path.GetDirectoryName(updater), UseShellExecute = false };
            using (var helper = Process.Start(start))
            {
                DateTime deadline = DateTime.UtcNow.AddSeconds(10);
                while (!File.Exists(Files.Work(Root, "requests/" + token + ".ready")))
                {
                    if (helper.HasExited || DateTime.UtcNow > deadline)
                    { Files.AtomicWrite(Files.Work(Root, "requests/" + token + ".cancel"), new byte[] { 1 }); throw new InvalidOperationException("Updater chưa sẵn sàng. Ứng dụng tiếp tục hoạt động."); }
                    await Task.Delay(100);
                }
                // Normal Main -> startup Login close bridge from .19.9; never sign out or kill.
                UpdateActivityRegistry.IsClosingForUpdate = true;
                try { owner.Close(); }
                finally { UpdateActivityRegistry.IsClosingForUpdate = false; }
                if (!owner.IsDisposed)
                { Files.AtomicWrite(Files.Work(Root, "requests/" + token + ".cancel"), new byte[] { 1 }); SetStatus("Đã hoãn cài; giữ gói đã tải."); }
            }
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true; timer.Stop(); timer.Dispose(); cancellation.Cancel();
            if (ReferenceEquals(Current, this)) Current = null;
            // Do not dispose a CTS while an SMB operation still holds its token.
        }
    }
}
