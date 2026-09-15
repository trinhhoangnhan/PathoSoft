using System;

namespace DTO
{
    public class HISBacSiDTO
    {
        public string MaBacSi { get; set; }
        public string HoTen { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string MaNhanVien { get; set; }
        public int? TrangThai { get; set; }
    }

    public class HISKhoaPhongDTO
    {
        public string MaKhoaPhong { get; set; }
        public string TenKhoaPhong { get; set; }
        public string MaKhoaCha { get; set; }
        public string Loai { get; set; }
        public int? TrangThai { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }

    public class HISDichVuDTO
    {
        public string MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public string MaNhomDichVu { get; set; }
        public string TenNhomDichVu { get; set; }
        public string DonViTinh { get; set; }
        public int? TrangThai { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }

    public class HISSyncResultDTO
    {
        public int TongSo { get; set; }
        public int ThemMoi { get; set; }
        public int CapNhat { get; set; }
        public int BoQua { get; set; }

        public override string ToString()
        {
            return string.Format(
                "Đồng bộ hoàn tất. Tổng: {0}; thêm mới: {1}; cập nhật: {2}; bỏ qua: {3}.",
                TongSo, ThemMoi, CapNhat, BoQua);
        }
    }
}
