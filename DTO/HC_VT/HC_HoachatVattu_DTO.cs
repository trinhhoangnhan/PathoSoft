using System;

namespace DTO
{
    /// <summary>
    /// Lớp DTO cho danh mục hàng hóa, chứa thông tin hàng hóa từ bảng GPB_HCDM_HANGHOA
    /// Mục đích: Chuyển dữ liệu giữa các tầng mà không phụ thuộc vào cơ sở dữ liệu
    /// </summary>
    public class HC_DanhMucHangHoa_DTO
    {
        public string MaHangHoa { get; set; } // Mã hàng hóa
        public string TenHangHoa { get; set; } // Tên hàng hóa
        public string TenKhac { get; set; } // Tên khác
        public string MaDonViTinh { get; set; } // Mã đơn vị tính cấp 1
        public string MaDonViTinhNhoNhat { get; set; } // Mã đơn vị tính nhỏ nhất
        public int PhanLoaiHangHoa { get; set; } // Phân loại hàng hóa
        public string MaNhaSanXuat { get; set; } // Mã nhà sản xuất
        public string MaNhaCungCap { get; set; } // Mã nhà cung cấp
        public string ViTriLuuKho { get; set; } // Vị trí lưu kho
        public int TrangThai { get; set; } // Trạng thái (0: Đang sử dụng, 1: Ngừng sử dụng)
        public string MoTa { get; set; } // Mô tả hàng hóa

        /// <summary>
        /// Constructor mặc định
        /// </summary>
        public HC_DanhMucHangHoa_DTO()
        {
            MaHangHoa = string.Empty;
            TenHangHoa = string.Empty;
            TenKhac = string.Empty;
            MaDonViTinh = string.Empty;
            MaDonViTinhNhoNhat = string.Empty;
            PhanLoaiHangHoa = 0;
            MaNhaSanXuat = string.Empty;
            MaNhaCungCap = string.Empty;
            ViTriLuuKho = string.Empty;
            TrangThai = 0;
            MoTa = string.Empty;
        }
    }
}