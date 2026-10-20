// File: DTO/NhatKyKySoDTO.cs
// Version: v2026.10.18.5
// Updated: 2026-10-18
// Changes: Define date-range/page requests, log pages and a typed read-only signing detail record.

using System;
using System.Data;

namespace DTO
{
    public sealed class NhatKyKySoSearchDTO
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int DateBasis { get; set; }
        public string LoaiKetQua { get; set; }
        public string SearchText { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 200;
        public NhatKyKySoSearchDTO Copy(int page)
        {
            return new NhatKyKySoSearchDTO
            {
                TuNgay = TuNgay, DenNgay = DenNgay, DateBasis = DateBasis,
                LoaiKetQua = LoaiKetQua, SearchText = SearchText, PageNumber = page, PageSize = PageSize
            };
        }
    }

    public sealed class NhatKyKySoPageDTO
    {
        public DataTable Rows { get; set; }
        public long TotalRows { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long TotalPages { get { return TotalRows == 0 ? 0 : (TotalRows - 1) / PageSize + 1; } }
    }

    public sealed class NhatKyKySoChiTietDTO
    {
        public long LogID { get; set; }
        public string SoTieuBan { get; set; }
        public string LoaiKetQua { get; set; }
        public string HoTen { get; set; }
        public string SoHS { get; set; }
        public string SoBN { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string TenNguoiThucHien { get; set; }
        public bool IsSignedSuccess { get; set; }
        public bool HisCompleted { get; set; }
        public long? IDChiTietChiDinh { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string HisMessage { get; set; }
        public string UnsignedPdfPath { get; set; }
        public string SignedPdfPath { get; set; }
        public string ArchivedPdfPath { get; set; }
        public string SignedUUID { get; set; }
        public string SignedFileUUID { get; set; }
        public int? SignatureType { get; set; }
        public string BillCode { get; set; }
        public DateTime? BillDate { get; set; }
        public string Certificate { get; set; }
        public int CancelStage { get; set; }
        public DateTime? CancelledDate { get; set; }
        public string CancelledBy { get; set; }
        public bool? HsmCancelSucceeded { get; set; }
        public string HsmCancelMessage { get; set; }
        public string LyDoTiepQuan { get; set; }
        public string NguoiTiepQuan { get; set; }
        public DateTime? NgayTiepQuan { get; set; }
    }
}
