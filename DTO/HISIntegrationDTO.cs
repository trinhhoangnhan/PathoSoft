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
        public string TrangThai { get; set; }
        public string ChucDanh { get; set; }
        public string ChucVu { get; set; }
        public string ChungChiHanhNghe { get; set; }
        public int TinhTrang { get; set; }
    }

    public class HISKhoaPhongDTO
    {
        public string MaKhoaPhong { get; set; }
        public string TenKhoaPhong { get; set; }
        public string MaKhoaCha { get; set; }
        public string Loai { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int TinhTrang { get; set; }
    }

    public class HISDichVuDTO
    {
        public string MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public string MaNhomDichVu { get; set; }
        public string TenNhomDichVu { get; set; }
        public string DonViTinh { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int TinhTrang { get; set; }
        public int? IDLoaiDVuLocal { get; set; }
        public int? IDDDCoDinhLocal { get; set; }
    }

    public class HISSyncResultDTO
    {
        public int TongSo { get; set; }
        public int ThemMoi { get; set; }
        public int CapNhat { get; set; }
        public int BoQua { get; set; }
        public int DaXoa { get; set; }

        public override string ToString()
        {
            return string.Format(
                "Đồng bộ hoàn tất. Đã xóa dữ liệu HIS cũ: {0}; tổng nhận: {1}; chèn mới: {2}; cập nhật trùng mã nội bộ: {3}; bỏ qua: {4}.",
                DaXoa, TongSo, ThemMoi, CapNhat, BoQua);
        }
    }
}
