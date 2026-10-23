// Version: v2026.10.20.9. Thin Login bridge; SQL/download/install are in GPB_AutoUpd.dll.
using System;
using System.Windows.Forms;
using GPB_AutoUpd;
namespace PathoSoft
{
    public partial class frm_Login
    {
        private AutoUpdateClient autoUpdateClient;
        private void InitializeAutoUpdateLogin()
        {
            Load+=(s,e)=>
            {
                if(autoUpdateClient!=null)return;
                autoUpdateClient=new AutoUpdateClient(this,()=>DTO.PathoSoftDatabase.GetConnectionString(),TryCloseForAutoUpdate);
                autoUpdateClient.StatusChanged+=UpdateLoginStatus;
                autoUpdateClient.Start();
            };
            lblupdstatus.LinkClicked+=async(s,e)=>
            {if(autoUpdateClient!=null&&autoUpdateClient.Status.CanInstall)await autoUpdateClient.RequestInstallAsync(this);};
            FormClosed+=(s,e)=>
            {if(autoUpdateClient!=null){autoUpdateClient.StatusChanged-=UpdateLoginStatus;autoUpdateClient.Dispose();}};
        }
        private void UpdateLoginStatus(object sender,UpdateStatusEventArgs e)
        {
            if(IsDisposed)return;
            lblupdstatus.Text=e.Message;lblupdstatus.Enabled=e.CanInstall;
            lblupdstatus.Visible=e.State!=UpdateStatus.Disabled;
        }
        private bool TryCloseForAutoUpdate()
        {
            if(Infrastructure.Update.UpdateActivityRegistry.IsBusy)
            {MessageBox.Show(this,"Đang ký số, xử lý nghiệp vụ hoặc ghi ảnh. Gói đã tải sẽ được giữ để cài sau.","AutoUpdate");return false;}
            Infrastructure.Update.UpdateActivityRegistry.IsClosingForUpdate=true;
            try{Close();return IsDisposed;}
            finally{Infrastructure.Update.UpdateActivityRegistry.IsClosingForUpdate=false;}
        }
    }
}
