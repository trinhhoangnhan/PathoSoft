// File: DTO/DichVuConV2DTO.cs
// Version: v2026.10.18.1
// Updated: 2026-10-18
// Changes: GPB child-service and V2 numbering-type contracts.
namespace DTO
{
    public sealed class DichVuConV2DTO
    {
        public int IDDichVuConV2 { get; set; }
        public string MaDichVuCon { get; set; }
        public string DVuCode { get; set; }
        public string TenDVu { get; set; }
        public string TenDV_Short { get; set; }
        public int IDLoaiV2 { get; set; }
        public int IDDDCoDinh { get; set; }
        public string IDMarkerMacDinh { get; set; }
        public int IDNoiThucHien { get; set; }
        public int IDKichThuocMauMacDinh { get; set; }
        public string NoiThucHienMoTa { get; set; }
        public decimal DonGia { get; set; }
        public bool MacDinh { get; set; }
        public int ThuTu { get; set; }
        public bool Xoa { get; set; }
    }

    public sealed class LoaiDichVuV2DTO
    {
        public int IDLoaiV2 { get; set; }
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string KyHieu { get; set; }
        public short LengSTB { get; set; }
        public string ManHinhNhapKQ { get; set; }
        public short TrangThai { get; set; }
    }
}
