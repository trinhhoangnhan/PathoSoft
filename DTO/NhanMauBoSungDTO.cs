// File: DTO/NhanMauBoSungDTO.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Expose completed cancellation counts and publication numbers separately for GPB, FNA and PAP.

using System;

namespace DTO
{
    public sealed class NhanMauBoSungDTO
    {
        public string GhiChuNoiBo { get; set; } = string.Empty;
        public string NguoiLayMau { get; set; } = string.Empty;
        public long SoLanHuyKySoFNA { get; set; }
        public long SoLanHuyKySoPAP { get; set; }
        public long LanBanHanhFNA { get { return checked(SoLanHuyKySoFNA + 1); } }
        public long LanBanHanhPAP { get { return checked(SoLanHuyKySoPAP + 1); } }
        public long SoLanHuyKySoGPB { get; set; }
        public long LanBanHanhGPB { get { return checked(SoLanHuyKySoGPB + 1); } }
        public string IDBacSiDocGPB { get; set; }
        public string IDBacSiDuyetGPB { get; set; }
        public string TenBacSiDocGPB { get; set; }
        public string TenBacSiDuyetGPB { get; set; }
        public string TenHienThiBacSiDocGPB { get; set; }
    }
}
