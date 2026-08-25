// Lớp DTO cho chi tiết phiếu đặt hàng
// artifact_id: new-artifact-dto-dondathangct
// artifact_version_id: 1.0
namespace DTO
{
    public class HC_DonDatHangCT_DTO
    {
        // Mã đơn đặt hàng
        public string MaDonDatHang { get; set; }
        // Mã hàng hóa
        public string MaHangHoa { get; set; }
        // Mã phiếu đề xuất
        public string MaPhieuDeXuat { get; set; }
        // Số lượng
        public decimal SoLuong { get; set; }
        // Đơn giá
        public decimal DonGia { get; set; }
        // Thành tiền
        public decimal ThanhTien { get; set; }
        // Tiền thanh toán
        public decimal TienThanhToan { get; set; }
    }
}