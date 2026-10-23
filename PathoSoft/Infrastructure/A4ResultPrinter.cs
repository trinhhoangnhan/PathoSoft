using System;
using System.Configuration;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;
namespace PathoSoft.Infrastructure {
 public static class A4ResultPrinter {
  public static string GetPrinterName() {
   var config=ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
   string name=Uit.it_XML.GetSetting("PrintDoc",config);
   if(string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Chưa cấu hình máy in A4. Mở Cài đặt máy in để chọn máy in.");
   using(var doc=new PrintDocument()) {doc.PrinterSettings.PrinterName=name;
    if(!doc.PrinterSettings.IsValid) throw new InvalidOperationException("Máy in A4 đã cấu hình không còn khả dụng: "+name);
   }
   return name;
  }
  public static void Print(XtraReport report) {
   string name=GetPrinterName();
   report.PaperKind=DevExpress.Drawing.Printing.DXPaperKind.A4;
   report.DefaultPrinterSettingsUsing.UsePaperKind=false;
   report.ShowPrintMarginsWarning=false;
   using(var tool=new ReportPrintTool(report)) tool.Print(name);
  }
 }
}