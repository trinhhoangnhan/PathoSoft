using System;

public class HC_PhieuDeXuatCT_DTO
{
    public string MaPhieuDeXuat { get; set; }
    public string MaHangHoa { get; set; }
    public decimal SlgTon { get; set; }
    public decimal SoLuong { get; set; }
    public int DonGia { get; set; }
    public double ThanhTien { get; set; }
    public int NCC { get; set; }
    public DateTime CDate { get; set; }
    public string CHost { get; set; }
    public string GhiChuHH { get; set; } // Thêm tr??ng ghi chú hàng hóa

    public HC_PhieuDeXuatCT_DTO()
    {
        MaPhieuDeXuat = "";
        MaHangHoa = "";
        SlgTon = 0;
        SoLuong = 0;
        DonGia = 0;
        ThanhTien = 0;
        NCC = 0;
        CDate = DateTime.Now;
        CHost = string.Empty;
        GhiChuHH = string.Empty; // Kh?i t?o ghi chú hàng hóa
    }
}