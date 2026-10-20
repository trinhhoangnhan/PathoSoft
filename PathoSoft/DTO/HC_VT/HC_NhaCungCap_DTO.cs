using System;

namespace DTO
{
    /// <summary>
    /// Lớp DTO cho danh mục nhà cung cấp, chứa thông tin từ bảng GPB_HCDM_NHACUNGCAP
    /// Mục đích: Chuyển dữ liệu nhà cung cấp giữa các tầng
    /// </summary>
    public class HC_NhaCungCap_DTO
    {
        public string MaNhaCungCap { get; set; } // Mã nhà cung cấp
        public string TenNhaCungCap { get; set; } // Tên nhà cung cấp
        public string DiaChi { get; set; } // Địa chỉ
        public string SoDienThoai { get; set; } // Số điện thoại
        public string Email { get; set; } // Email
        public string MaSoThue { get; set; } // Mã số thuế
        public int TrangThai { get; set; } // Trạng thái (0: Hoạt động, 1: Ngừng sử dụng)

        /// <summary>
        /// Constructor mặc định
        /// </summary>
        public HC_NhaCungCap_DTO()
        {
            MaNhaCungCap = string.Empty;
            TenNhaCungCap = string.Empty;
            DiaChi = string.Empty;
            SoDienThoai = string.Empty;
            Email = string.Empty;
            MaSoThue = string.Empty;
            TrangThai = 0; // Mặc định là hoạt động
        }
    }
}