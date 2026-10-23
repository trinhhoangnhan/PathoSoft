// Version: v2026.10.20.2
using System.Threading;
using PathoSoft.UpdateCore;
namespace DAO
{
    public static class UpdateFeedDAO
    {
        public static Release ReadRelease(string root, UpdateSettings setting, CancellationToken token) { return PackageService.Check(root, setting, token); }
        public static Release CopyPackage(string root, UpdateSettings setting, string id, CancellationToken token) { return PackageService.Stage(root, setting, id, token); }
    }
}
