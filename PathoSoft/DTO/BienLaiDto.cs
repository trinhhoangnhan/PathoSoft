using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    /// <summary>
    /// DTO ánh xạ một bản ghi trong GPB_BIENLAI_XETNGHIEM.
    /// Thêm/bớt trường theo structure thực tế nếu cần.
    /// </summary>
    public class BienLaiDto
    {
        public int? ID { get; set; }                  // nếu bảng có ID (nếu không thì bỏ)
        public string SoBienLai { get; set; }
        public string MaKhachHang { get; set; }       // MaKhachHang
        public string HoTen { get; set; }
        public int? NamSinh { get; set; }
        public byte? GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string TenXetNghiem { get; set; }
        public string GhiChu { get; set; }
        public string KhoaPhong { get; set; }
        public string BacSiChiDinh { get; set; }
        public DateTime? NgayGuiMau { get; set; }
        public DateTime? NgayNhanMau { get; set; }
        public string DoiTac { get; set; }
        public byte? TrangThai { get; set; }          // 0: mới thêm, 1: đã nhận
        // Thêm các trường khác nếu muốn...
    }
}
