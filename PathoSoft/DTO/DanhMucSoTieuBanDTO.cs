// File: DTO/DanhMucSoTieuBanDTO.cs
// Version: v2026.10.16.32
// Updated: 2026-10-16
// Changes: Synchronize MaDaySo configuration/counter DTO contracts required by the annual numbering BUS/DAO.

namespace DTO
{
    public class LoaiDichVuDTO
    {
        public int IDLoai { get; set; }
        public string TenLoai { get; set; }
        public string GhiChu { get; set; }
        public string MaSo { get; set; }
        public short TrangThai { get; set; }
        public short LengSTB { get; set; }
        public string FormatSTB { get; set; }
        public string TableKetQua { get; set; }
        public string ManHinhNhapKQ { get; set; }
    }

    public class CauHinhSoTieuBanDTO
    {
        public string MaDaySo { get; set; }
        public int IDCauHinhSTB { get; set; }
        public int IDLoai { get; set; }
        public int? IDNoiThucHien { get; set; }
        public int? IDKichThuocMau { get; set; }
        public string FormatSTB { get; set; }
        public short LengSTB { get; set; }
        public short TrangThai { get; set; }
        public string GhiChu { get; set; }
    }

    public class SoMaxDTO
    {
        public string MaDaySo { get; set; }
        public short LoaiSo { get; set; }
        public short Nam { get; set; }
        public short Thang { get; set; }
        public long SoMax { get; set; }
        public string TenLoaiSo { get; set; }
    }
}
