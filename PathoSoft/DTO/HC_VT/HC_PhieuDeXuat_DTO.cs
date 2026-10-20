using System;

namespace DTO
{
    // Lớp DTO cho phiếu đề xuất mua hàng
    public class HC_PhieuDeXuat_DTO
    {
        public string MaPhieuDeXuat { get; set; } // Mã phiếu đề xuất
        public string NguoiDeXuat { get; set; } // Người đề xuất
        public DateTime ThoiGianDeXuat { get; set; } // Thời gian đề xuất
        public DateTime? ThoiGianNhanHang { get; set; } // Thời gian nhận hàng mong muốn
        public string NguoiChuyen { get; set; } // Người chuyển
        public DateTime? ThoiGianChuyen { get; set; } // Thời gian chuyển

        public string NguoiDuyet { get; set; } // Người duyệt
        public DateTime? ThoiGianDuyet { get; set; } // Thời gian duyệt
        public int TrangThai { get; set; } // Trạng thái: 0-Khởi tạo, 1-Chuyển duyệt, 2-Đã duyệt, 3-Đã đặt hàng, 4-Đã mua hàng
        public string MoTa { get; set; } // Mô tả
        public string GhiChu { get; set; } // Ghi chú

        public string MaNCC { get; set; } // nhà cung cấp
        // Constructor mặc định
        public HC_PhieuDeXuat_DTO() { }

        // Constructor đầy đủ tham số
        public HC_PhieuDeXuat_DTO(string maPhieuDeXuat, string nguoiDeXuat, DateTime thoiGianDeXuat,
            DateTime? thoiGianNhanHang, string nguoiDuyet, DateTime? thoiGianDuyet, string nguoiChuyen, DateTime? thoiGianChuyen,
            int trangThai, string moTa, string ghiChu, string sNCC)
        {
            MaPhieuDeXuat   = maPhieuDeXuat;
            NguoiDeXuat     = nguoiDeXuat;
            ThoiGianDeXuat      = thoiGianDeXuat;
            ThoiGianNhanHang    = thoiGianNhanHang;
            NguoiDuyet      = nguoiDuyet;
            ThoiGianDuyet   = thoiGianDuyet;
            NguoiChuyen     = nguoiChuyen;
            ThoiGianChuyen  = thoiGianChuyen;
            TrangThai       = trangThai;
            MoTa            = moTa;
            GhiChu          = ghiChu;
            MaNCC             = sNCC;
        }
    }

    // Lớp DTO cho chi tiết phiếu đề xuất
    public class HC_PhieuDeXuatCT_DTO
    {
        public string MaPhieuDeXuat { get; set; } // Mã phiếu đề xuất
        public string MaHangHoa { get; set; } // Mã hàng hóa
        public decimal SoLuong { get; set; } // Số lượng đề xuất

        // Constructor mặc định
        public HC_PhieuDeXuatCT_DTO() { }

        // Constructor đầy đủ tham số
        public HC_PhieuDeXuatCT_DTO(string maPhieuDeXuat, string maHangHoa, decimal soLuong)
        {
            MaPhieuDeXuat = maPhieuDeXuat;
            MaHangHoa = maHangHoa;
            SoLuong = soLuong;
        }
    }
}