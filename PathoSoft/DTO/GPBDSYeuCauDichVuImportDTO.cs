using System;

namespace DTO
{
    public class GPBDSYeuCauDichVuImportRowDTO
    {
        public int RowNo { get; set; }
        public int SourceRowNumber { get; set; }

        public string HoTenBenhNhan { get; set; }
        public short? NamSinh { get; set; }
        public bool? GioiTinh { get; set; }
        public string GioiTinhHienThi { get; set; }
        public string Para { get; set; }
        public string MaBenhNhan { get; set; }

        public string SoPhieu { get; set; }
        public string MaVaoVien { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public string CCCD { get; set; }

        // Sau tiền xử lý, 3 trường dưới lưu GIÁ TRỊ MÃ được chọn từ SearchLookUpEdit:
        // DonViGuiMau = MaDonVi, BacSiChiDinh = ptvid/MaBSi, ChiDinh = DVuCode.
        public string DonViGuiMau { get; set; }
        public string BacSiChiDinh { get; set; }
        public string ChiDinh { get; set; }
        public string ChanDoanLamSang { get; set; }

        public int SoLuongMau { get; set; }
        public string MieuTaBenhPham { get; set; }
        public string NgayLayMau { get; set; }
        public string NgayGuiMau { get; set; }
        public string NgayNhanMau { get; set; }
        public string GhiChu { get; set; }

        public int TrangThai { get; set; }
        public string TrangThaiTienXuLy { get; set; }
        public string TrangThaiImport { get; set; }

        public bool IsValid
        {
            get { return string.IsNullOrWhiteSpace(TrangThaiTienXuLy); }
        }
    }

    public class GPBDSYeuCauDichVuImportResultDTO
    {
        public int RowNo { get; set; }
        public int SourceRowNumber { get; set; }
        public bool Success { get; set; }
        public int? ID { get; set; }
        public string SoPhieu { get; set; }
        public string IDDichVu { get; set; }
        public string TenDichVu { get; set; }
        public decimal? DonGiaDichVu { get; set; }
        public string ErrorMessage { get; set; }

        public string StatusText
        {
            get { return Success ? "Thành công" : "Lỗi: " + (ErrorMessage ?? "Không xác định"); }
        }
    }
}
