// Version: v2026.10.20.9 — additional ribbon controls, existing designer retained.
using System.Linq;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
namespace PathoSoft
{
    partial class frmFromMain
    {
        private BarButtonItem barCauHinhAutoUpdate;
        private BarButtonItem barCapNhatPhanMem;
        private void InitializeAutoUpdateControls()
        {
            barCauHinhAutoUpdate = new BarButtonItem { Name = "barCauHinhAutoUpdate", Caption = "Cấu hình AutoUpdate", Id = ribbonControl1.MaxItemId++ };
            barCapNhatPhanMem = new BarButtonItem { Name = "barCapNhatPhanMem", Caption = "Cập nhật phần mềm", Id = ribbonControl1.MaxItemId++ };
            ribbonControl1.Items.AddRange(new BarItem[] { barCauHinhAutoUpdate, barCapNhatPhanMem });
            var pages = ribbonControl1.Pages.Cast<RibbonPage>().Concat(ribbonControl1.PageCategories.Cast<RibbonPageCategory>().SelectMany(c => c.Pages.Cast<RibbonPage>()));
            RibbonPage page = pages.FirstOrDefault(p => p.Name == "pageHeThong");
            if (page == null) { page = new RibbonPage("Hệ thống") { Name = "pageHeThong" }; ribbonControl1.Pages.Add(page); }
            var group = new RibbonPageGroup("Cập nhật phần mềm") { Name = "groupAutoUpdate" };
            group.ItemLinks.Add(barCauHinhAutoUpdate); group.ItemLinks.Add(barCapNhatPhanMem); page.Groups.Add(group);
            barCauHinhAutoUpdate.ItemClick += barCauHinhAutoUpdate_ItemClick;
            barCapNhatPhanMem.ItemClick += barCapNhatPhanMem_ItemClick;
            Shown += AutoUpdateMain_Shown; Disposed += AutoUpdateMain_Disposed;
        }
    }
}
