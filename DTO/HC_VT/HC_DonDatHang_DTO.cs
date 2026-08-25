// Lớp DTO cho phiếu đặt hàng
// artifact_id: new-artifact-dto-dondathang
// artifact_version_id: 1.0
using System;

namespace DTO
{
    public class HC_DonDatHang_DTO
    {
        // Mã đơn đặt hàng
        public string MaDonDatHang { get; set; }
        // Mã nhà cung cấp
        public string MaNhaCungCap { get; set; }
        // Ngày đặt hàng
        public DateTime NgayDatHang { get; set; }
        // Ngày giao hàng dự kiến
        public DateTime? NgayGiaoHangDuKien { get; set; }
        // Người tạo
        public string NguoiTao { get; set; }
        // Người duyệt
        public string NguoiDuyet { get; set; }
        // Ngày duyệt
        public DateTime? NgayDuyet { get; set; }
        // Trạng thái (0: Khởi tạo, 1: Đã duyệt, 2: Từ chối, 3: Đã đặt hàng, 4: Đã mua hàng)
        public int TrangThai { get; set; }
        // Trạng thái thanh toán
        public int TrangThaiThanhToan { get; set; }
        // Mô tả
        public string MoTa { get; set; }
        // Ghi chú
        public string GhiChu { get; set; }
    }
}