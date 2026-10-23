using System;
namespace DTO {
 public sealed class TechnicalCatalogDTO {
  public int ID { get; set; }
  public string Loai { get; set; }
  public string Ma { get; set; }
  public string MaQuyetDinh { get; set; }
  public string Ten { get; set; }
  public string ViTri { get; set; }
  public string Model { get; set; }
  public string SoSerial { get; set; }
  public string GhiChu { get; set; }
  public bool NgungSuDung { get; set; }
 }
}