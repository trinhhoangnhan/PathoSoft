using System;
using System.Data;
using DAO;
using DTO;
namespace BUS {
 public static class TechnicalCatalogBUS {
  private static void ValidateType(string type) {
   if(type!="TB" && type!="QT") throw new ArgumentException("Loại danh mục không hợp lệ.");
  }
  public static DataTable List(string type,bool all=false) {ValidateType(type);return TechnicalCatalogDAO.List(type,all);}
  public static int Save(TechnicalCatalogDTO x) {
   if(x==null) throw new ArgumentNullException("x");ValidateType(x.Loai);
   x.Ma=(x.Ma??"").Trim();x.Ten=(x.Ten??"").Trim();
   if(x.Ma.Length==0 || x.Ma.Length>100 || x.Ten.Length==0 || x.Ten.Length>500)
    throw new ArgumentException("Nhập mã (tối đa 100) và tên (tối đa 500 ký tự).");
   if((x.MaQuyetDinh??"").Length>100 || (x.ViTri??"").Length>500 ||
      (x.Model??"").Length>200 || (x.SoSerial??"").Length>200 || (x.GhiChu??"").Length>1000)
    throw new ArgumentException("Thông tin danh mục vượt quá độ dài cho phép.");
   return TechnicalCatalogDAO.Save(x);
  }
 }
}