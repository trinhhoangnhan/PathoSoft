using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTO
{
    public class HC_DanhMucDonViTinh_DTO
    {
        public string MaDonViTinh { get; set; } 
        public string TenDonViTinh { get; set; } 
        public string MoTa { get; set; } 
        public int Cap { get; set; } 
        public string MaDonViCha { get; set; }

        // Constructor mặc định
        public HC_DanhMucDonViTinh_DTO()
        {
            MaDonViTinh = string.Empty;
            TenDonViTinh = string.Empty;
            MoTa = string.Empty;
            Cap = 1; // Mặc định cấp 1
            MaDonViCha = string.Empty;
        }
    }
}
