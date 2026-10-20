// File: DTO/HISIntegrationDTO.cs
// Version: v2026.10.10.9
// Updated: 2026-10-10
// Changes: Carry per-doctor signature image errors and success/missing-image counts without changing other catalog sync summaries.

using System;
using System.Collections.Generic;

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
        // Dữ liệu HIS dùng để tạo PNG; không lưu Base64 vào danh mục local.
        public string NhanVienHinhChuKyBase64 { get; set; }
        public string NhanVienHinhChuKyPath { get; set; }
        public int TinhTrang { get; set; }
    }

    public class OrderingDoctorSignatureDTO
    {
        public string MaBacSi { get; set; }
        public string FilePath { get; set; }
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
        public HISSyncResultDTO()
        {
            LoiHinhChuKy = new List<string>();
        }

        public bool DaXuLyHinhChuKy { get; set; }
        public int HinhChuKyDaLuu { get; set; }
        public int HinhChuKyKhongCo { get; set; }
        public List<string> LoiHinhChuKy { get; private set; }
        public int TongSo { get; set; }
        public int ThemMoi { get; set; }
        public int CapNhat { get; set; }
        public int BoQua { get; set; }
        public int DaXoa { get; set; }

        public override string ToString()
        {
            string message = string.Format(
                "Đồng bộ hoàn tất. Đã xóa dữ liệu HIS cũ: {0}; tổng nhận: {1}; chèn mới: {2}; cập nhật trùng mã nội bộ: {3}; bỏ qua: {4}.",
                DaXoa, TongSo, ThemMoi, CapNhat, BoQua);
            if (DaXuLyHinhChuKy)
                message += string.Format(
                    "\r\nẢnh chữ ký: đã lưu {0}; không có dữ liệu ảnh {1}; bỏ qua ảnh lỗi {2}.",
                    HinhChuKyDaLuu, HinhChuKyKhongCo, LoiHinhChuKy.Count);
            return message;
        }
    }
}
