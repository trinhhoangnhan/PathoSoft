// Version: v2026.10.20.2
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Infrastructure.Update;
using PathoSoft.UpdateCore;

namespace PathoSoft
{
    public partial class frmCapNhatPhanMem : XtraForm
    {
        private UpdateCoordinator coordinator;
        private bool operationInProgress;
        public frmCapNhatPhanMem() { InitializeComponent(); }
        private Task<bool> Allowed(string action) { return AutoUpdateBUS.AuthorizeAsync(UserDTO.LoginName ?? AppRuntimeContext.CurrentLoginName, "barCapNhatPhanMem", action); }
        private async void Form_Load(object sender, EventArgs e)
        {
            try
            {
                if (!await Allowed("")) { Close(); return; }
                coordinator = UpdateCoordinator.Current ?? throw new InvalidOperationException("Chưa có điều phối cập nhật tại main.");
                coordinator.Changed += OnChanged; OnChanged(this, EventArgs.Empty);
                btnCheck.Enabled = await Allowed("btnCheck"); btnDownload.Enabled = await Allowed("btnDownload"); btnInstall.Enabled = await Allowed("btnInstall");
                btnLog.Enabled = await Allowed("btnLog");
            }
            catch (Exception ex) { Error(ex); }
        }
        private void OnChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            string current;
            try { current = File.Exists(Files.Work(UpdateCoordinator.Root, "release-state.json")) ? Files.Read<ReleaseState>(Files.Work(UpdateCoordinator.Root, "release-state.json")).ReleaseId : "Chưa khởi tạo baseline"; }
            catch (Exception ex) { current = "Không đọc được trạng thái bản cài"; Files.Log(UpdateCoordinator.Root, "state-read", ex); }
            memoStatus.Text = "Bản đang cài: " + current + Environment.NewLine + coordinator.Status + Environment.NewLine +
                (coordinator.Available == null ? "" : "Bản mới: " + coordinator.Available.ReleaseId + " | " + coordinator.Available.PublishedUtc + " | " + coordinator.Available.PayloadBytes.ToString("N0") + " byte" + Environment.NewLine + coordinator.Available.Notes);
        }
        private async Task Run(string action, Func<Task> operation)
        {
            if (operationInProgress) return; operationInProgress = true;
            try { if (!await Allowed(action)) throw new UnauthorizedAccessException("Không có quyền thao tác cập nhật."); await operation(); }
            catch (Exception ex) { Error(ex); }
            finally { operationInProgress = false; }
        }
        private async void btnCheck_Click(object sender, EventArgs e) { await Run("btnCheck", () => coordinator.CheckAsync(false)); }
        private async void btnDownload_Click(object sender, EventArgs e) { await Run("btnDownload", () => coordinator.DownloadAsync()); }
        private async void btnInstall_Click(object sender, EventArgs e) { await Run("btnInstall", () => coordinator.RequestInstallAsync()); }
        private async void btnLog_Click(object sender, EventArgs e)
        { await Run("btnLog", () => { string p = Files.Work(UpdateCoordinator.Root, "update.log"); if (File.Exists(p)) Process.Start(new ProcessStartInfo("notepad.exe", "\"" + p + "\"") { UseShellExecute = false })?.Dispose(); return Task.CompletedTask; }); }
        private void btnLater_Click(object sender, EventArgs e) { Close(); }
        private void Form_Closed(object sender, FormClosedEventArgs e) { if (coordinator != null) coordinator.Changed -= OnChanged; }
        private void Error(Exception ex) { Files.Log(UpdateCoordinator.Root, "update-screen", ex); if (!IsDisposed) XtraMessageBox.Show(this, ex.Message, "AutoUpdate", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
