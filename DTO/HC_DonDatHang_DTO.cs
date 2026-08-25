using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    // DTO: HC_DonDatHang_DTO
    // Mô tả: Lớp DTO chứa thông tin đơn đặt hàng từ bảng GPB_HC_DONDATHANG.
    public class HC_DonDatHang_DTO
    {
        public string MaDonDatHang { get; set; }
        public string MaNhaCungCap { get; set; }
        public string TenNhaCungCap { get; set; }
        public DateTime NgayDatHang { get; set; }
        public DateTime? NgayGiaoHangDuKien { get; set; }
        public string NguoiTao { get; set; }
        public string NguoiDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public int TrangThai { get; set; }
        public int TrangThaiThanhToan { get; set; }
    }
}
