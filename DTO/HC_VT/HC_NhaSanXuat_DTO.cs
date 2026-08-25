using System;

namespace DTO
{
    /// <summary>
    /// Lớp DTO cho danh mục nhà sản xuất, chứa thông tin từ bảng GPB_HCDM_NHASANXUAT
    /// Mục đích: Chuyển dữ liệu nhà sản xuất giữa các tầng
    /// </summary>
    public class HC_DMNhaSanXuat_DTO
    {
        public string MaNhaSanXuat { get; set; } // Mã nhà sản xuất
        public string TenNhaSanXuat { get; set; } // Tên nhà sản xuất
    public string DiaChi { get; set; } // Địa chỉ
    public string SoDienThoai { get; set; } // Số điện thoại
    public string Email { get; set; } // Email
    public string MaSoThue { get; set; } // Mã số thuế
        public int TrangThai { get; set; } // Trạng thái (0: Đang sử dụng, 1: Ngừng sử dụng)

        /// <summary>
        /// Constructor mặc định
        /// </summary>
        public HC_DMNhaSanXuat_DTO()
        {
            MaNhaSanXuat = string.Empty;
            TenNhaSanXuat = string.Empty;
        DiaChi = string.Empty;
        SoDienThoai = string.Empty;
        Email = string.Empty;
        MaSoThue = string.Empty;
            TrangThai = 0;
        }
    }
}