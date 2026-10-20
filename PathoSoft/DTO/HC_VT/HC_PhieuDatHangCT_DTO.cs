using System;

// DTO: HC_ChiTietPhieuDatHang_DTO
// Mô tả: Lớp truyền dữ liệu cho chi tiết phiếu đặt hàng.
public class HC_PhieuDatHangCT_DTO
{
    public string MaDonDatHang { get; set; }
    public string MaPhieuDeXuat { get; set; }
    public string MaHangHoa { get; set; }
    public decimal SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}