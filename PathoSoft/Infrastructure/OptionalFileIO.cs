using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
namespace PathoSoft.Infrastructure {
 // SMB calls cannot be cancelled by Task cancellation. Bound workers; discard late results.
 public static class OptionalFileIO {
  private static readonly SemaphoreSlim Gate=new SemaphoreSlim(4,4);
  public static async Task<T> ReadAsync<T>(Func<T> read,int timeoutMs=1500) where T:class {
   if(!await Gate.WaitAsync(0)) return null;
   var work=Task.Run(()=> {try {return read();} catch {return null;} finally {Gate.Release();}});
   if(await Task.WhenAny(work,Task.Delay(timeoutMs))==work) return await work;
   var cleanup=work.ContinueWith(t=>{var d=t.Result as IDisposable;if(d!=null)d.Dispose();},TaskScheduler.Default);
   return null;
  }
  public static Task<Bitmap> ImageAsync(string path) {
   return ReadAsync(()=>Helpers.ImageHelper.SafeLoadBitmap(path));
  }
  public static Task<Bitmap> ResultImageAsync(DTO.ImageStorageSettingDTO setting,string folder,string temp,string name) {
   return ReadAsync(()=> {
    string local=Path.Combine(temp,name);
    if(File.Exists(local)) return Helpers.ImageHelper.SafeLoadBitmap(local);
    if(string.IsNullOrWhiteSpace(folder)) return null;
    ImageStorageService.EnsureAuthenticatedSession(setting);
    return Helpers.ImageHelper.SafeLoadBitmap(Path.Combine(folder,name));
   });
  }
 }
}