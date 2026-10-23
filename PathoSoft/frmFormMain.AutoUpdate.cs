// Version: v2026.10.20.9. Host bridge only; no updater engine or SQL calls.
using System;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using GPB_AutoUpd;
namespace PathoSoft
{
    public partial class frmFromMain
    {
        private AutoUpdateClient updateClient;
        private void AutoUpdateMain_Shown(object sender,EventArgs e)
        {
            updateClient=AutoUpdateClient.Current;
            if(updateClient!=null){updateClient.StatusChanged+=AutoUpdateStatusChanged;AutoUpdateStatusChanged(this,updateClient.Status);}
        }
        private void AutoUpdateMain_Disposed(object sender,EventArgs e)
        {if(updateClient!=null)updateClient.StatusChanged-=AutoUpdateStatusChanged;}
        private void AutoUpdateStatusChanged(object sender,UpdateStatusEventArgs e)
        {
            if(IsDisposed)return;
            barCapNhatPhanMem.Caption=e.CanInstall?"Có bản cập nhật mới":"Cập nhật phần mềm";
            barCapNhatPhanMem.Hint=e.Message;
        }
        private static string GetApplicationRelease()
        {return GPB_AutoUpd.UpdateInfo.CurrentRelease(AppDomain.CurrentDomain.BaseDirectory,System.Windows.Forms.Application.ExecutablePath);}
        private async void barCauHinhAutoUpdate_ItemClick(object sender,ItemClickEventArgs e)
        {
            try
            {
                var client=AutoUpdateClient.Current;
                if(client==null)throw new InvalidOperationException("Chưa khởi tạo AutoUpdate tại Login.");
                await client.ShowSettingsAsync(this,DTO.UserDTO.LoginName??AppRuntimeContext.CurrentLoginName);
            }
            catch(Exception ex){XtraMessageBox.Show(this,ex.Message,"AutoUpdate");}
        }
        private void barCapNhatPhanMem_ItemClick(object sender,ItemClickEventArgs e)
        {AutoUpdateClient.Current?.ShowStatus(this);}
    }
}
