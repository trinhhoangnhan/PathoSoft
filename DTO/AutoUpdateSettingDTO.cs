// Version: v2026.10.20.2
namespace DTO
{
    public sealed class AutoUpdateSettingDTO : PathoSoft.UpdateCore.UpdateSettings
    {
        public AutoUpdateSettingDTO() { }
        public AutoUpdateSettingDTO(PathoSoft.UpdateCore.UpdateSettings s)
        {
            Enabled = s.Enabled; SourcePath = s.SourcePath; Channel = s.Channel; IntervalMinutes = s.IntervalMinutes;
            CheckOnStartup = s.CheckOnStartup; PreDownload = s.PreDownload; ApplyOnNextLaunch = s.ApplyOnNextLaunch;
            UserName = s.UserName; ProtectedPassword = s.ProtectedPassword;
        }
    }
}
