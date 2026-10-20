using System;

// DTO: HC_PhieuDatHang_DTO
// Mô tả: Lớp truyền dữ liệu cho phiếu đặt hàng (master).
public class HC_PhieuDatHang_DTO
{
    public string MaDonDatHang { get; set; }
    public string MaNhaCungCap { get; set; }
    public DateTime NgayDatHang { get; set; }
    public DateTime NgayGiaoHangDuKien { get; set; }
    public string NguoiTao { get; set; }
    public int TrangThai { get; set; }

    public string MoTa { get; set; }
    public string GhiChu { get; set; }
}