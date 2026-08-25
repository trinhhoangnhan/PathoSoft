using System;

namespace DTO
{
    public class HC_TonKho_DTO
    {
        // ===== COMPOSITE KEY =====
        public string MaKho { get; set; }
        public string MaHangHoa { get; set; }
        public string MaPhieuNhapKho { get; set; }
        public string LoHang { get; set; }
        
        // ===== THÔNG TIN LÔ =====
        public string NgayHetHan { get; set; }      // yyyyMMdd
        public string NgayNhap { get; set; }        // yyyyMMdd
        public decimal SoLuongNhap { get; set; }
        public decimal SoLuongTon { get; set; }
        public int TrangThai { get; set; }
        
        // ===== DISPLAY =====
        public string TenHangHoa { get; set; }
        public string TenKho { get; set; }

        public HC_TonKho_DTO()
        {
            LoHang = string.Empty;
            TrangThai = 1;
            NgayNhap = DateTime.Today.ToString("yyyyMMdd");
        }

        /// <summary>
        /// Số ngày còn lại trước khi hết hạn
        /// </summary>
        public int SoNgayConLai
        {
            get
            {
                if (string.IsNullOrEmpty(NgayHetHan)) return int.MaxValue;
                if (DateTime.TryParseExact(NgayHetHan, "yyyyMMdd", null, 
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                {
                    return (dt - DateTime.Today).Days;
                }
                return int.MaxValue;
            }
        }

        /// <summary>
        /// Ngày hết hạn dạng DateTime
        /// </summary>
        public DateTime? NgayHetHanDate
        {
            get
            {
                if (string.IsNullOrEmpty(NgayHetHan)) return null;
                if (DateTime.TryParseExact(NgayHetHan, "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                {
                    return dt;
                }
                return null;
            }
        }
    }
}