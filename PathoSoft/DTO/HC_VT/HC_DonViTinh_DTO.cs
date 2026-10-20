using System;

namespace DTO
{
    /// <summary>
    /// Lớp DTO cho danh mục đơn vị tính, chứa thông tin từ bảng GPB_HCDM_DONVITINH
    /// Mục đích: Chuyển dữ liệu đơn vị tính giữa các tầng
    /// </summary>
    public class HC_DanhMucDonViTinh_DTO
    {
        public string MaDonViTinh { get; set; } // Mã đơn vị tính
        public string TenDonViTinh { get; set; } // Tên đơn vị tính
        public int CapDonViTinh { get; set; } // Cấp đơn vị tính (1: Cấp 1, 2: Nhỏ nhất)
        public int TrangThai { get; set; } // Trạng thái (0: Đang sử dụng, 1: Ngừng sử dụng)
        public string MoTa { get; set; } // Mô tả

        /// <summary>
        /// Constructor mặc định
        /// </summary>
        public HC_DanhMucDonViTinh_DTO()
        {
            MaDonViTinh = string.Empty;
            TenDonViTinh = string.Empty;
            CapDonViTinh = 0;
            TrangThai = 0;
            MoTa = string.Empty;
        }
    }
}