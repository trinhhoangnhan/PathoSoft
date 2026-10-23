// Version: v2026.10.20.2
using System;
using System.Threading;
using System.Windows.Forms;
using BUS;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Infrastructure.Update;
using PathoSoft.UpdateCore;

namespace PathoSoft
{
    public partial class frmCauHinhAutoUpdate : XtraForm
    {
        private UpdateSettings loaded;
        public frmCauHinhAutoUpdate() { InitializeComponent(); }
        private async void Form_Load(object sender, EventArgs e)
        {
            try
            {
                if (!await Allowed("")) { Close(); return; }
                loaded = AutoUpdateBUS.Load(UpdateCoordinator.Exe); chkEnabled.Checked = loaded.Enabled; txtSource.Text = loaded.SourcePath;
                txtChannel.Text = loaded.Channel; spinInterval.Value = loaded.IntervalMinutes; chkStartup.Checked = loaded.CheckOnStartup;
                chkDownload.Checked = loaded.PreDownload; chkNext.Checked = loaded.ApplyOnNextLaunch; txtUser.Text = loaded.UserName;
                chkWindows.Checked = string.IsNullOrWhiteSpace(loaded.UserName);
                btnSave.Enabled = await Allowed("btnSave"); btnTest.Enabled = await Allowed("btnTest");
            }
            catch (Exception ex) { ShowError(ex); Close(); }
        }
        private System.Threading.Tasks.Task<bool> Allowed(string action)
        { return AutoUpdateBUS.AuthorizeAsync(UserDTO.LoginName ?? AppRuntimeContext.CurrentLoginName, "barCauHinhAutoUpdate", action); }
        private AutoUpdateSettingDTO Snapshot()
        {
            return new AutoUpdateSettingDTO { Enabled = chkEnabled.Checked, SourcePath = txtSource.Text.Trim(), Channel = txtChannel.Text.Trim(), IntervalMinutes = (int)spinInterval.Value,
                CheckOnStartup = chkStartup.Checked, PreDownload = chkDownload.Checked, ApplyOnNextLaunch = chkNext.Checked,
                UserName = chkWindows.Checked ? "" : txtUser.Text.Trim(), ProtectedPassword = chkWindows.Checked ? "" : (txtPassword.Text.Length == 0 ? loaded?.ProtectedPassword ?? "" : UpdateConfiguration.Protect(txtPassword.Text)) };
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try { if (!await Allowed("btnSave")) throw new UnauthorizedAccessException("Không có quyền lưu cấu hình."); var s = Snapshot(); AutoUpdateBUS.Save(UpdateCoordinator.Exe, s); loaded = s; txtPassword.Text = ""; UpdateCoordinator.Current?.ReloadSettings(); XtraMessageBox.Show("Đã lưu cấu hình AutoUpdate."); }
            catch (Exception ex) { ShowError(ex); }
        }
        private async void btnTest_Click(object sender, EventArgs e)
        {
            btnTest.Enabled = false;
            try { if (!await Allowed("btnTest")) throw new UnauthorizedAccessException("Không có quyền kiểm tra nguồn."); var r = await AutoUpdateBUS.CheckAsync(UpdateCoordinator.Root, Snapshot(), CancellationToken.None); if (!IsDisposed) XtraMessageBox.Show(r == null ? "Đọc nguồn thành công. Không có bản mới." : "Nguồn hợp lệ: " + r.ReleaseId); }
            catch (Exception ex) { ShowError(ex); }
            finally { if (!IsDisposed) btnTest.Enabled = true; }
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        { using (var dialog = new FolderBrowserDialog { Description = "Chọn thư mục nguồn phát hành", SelectedPath = txtSource.Text }) if (dialog.ShowDialog(this) == DialogResult.OK) txtSource.Text = dialog.SelectedPath; }
        private void chkWindows_CheckedChanged(object sender, EventArgs e)
        { txtUser.Enabled = txtPassword.Enabled = !chkWindows.Checked; }
        private void ShowError(Exception ex) { Files.Log(UpdateCoordinator.Root, "settings", ex); if (!IsDisposed) XtraMessageBox.Show(this, ex.Message, "AutoUpdate", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
