// File: BUS/NhanMauBoSungBUS.cs
// Version: v2026.10.18.4
// Updated: 2026-10-18
// Changes: Expose receiving notes, publication metadata and result-list information to the UI.

using System;
using System.Data;
using DAO;
using DTO;

namespace BUS
{
    public static class NhanMauBoSungBUS
    {
        public static NhanMauBoSungDTO Get(string soTieuBan, int lanGPB = 2)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return new NhanMauBoSungDTO();
            return NhanMauBoSungDAO.Get(soTieuBan.Trim(), lanGPB);
        }

        public static DataTable GetDanhSach(DateTime from, DateTime toExclusive)
        {
            if (toExclusive <= from) throw new ArgumentException("Khoảng ngày không hợp lệ.");
            return NhanMauBoSungDAO.GetDanhSach(from, toExclusive);
        }
    }
}
