// File: BUS/DichVuConV2BUS.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Add UI-facing overloads with shared validation; preserve connection-based APIs used by receiving.
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using DAO;
using DTO;

namespace BUS
{
    public static class DichVuConV2BUS
    {
        public static DataSet GetCatalogData() { return DichVuConV2DAO.GetCatalogData(); }
        public static DataTable GetLoai(bool stopped) { return DichVuConV2DAO.GetLoai(stopped); }
        public static int GetNamHeThong() { return DichVuConV2DAO.GetNamHeThong(); }
        public static DataTable GetSoMax() { return DichVuConV2DAO.GetSoMax(); }
        public static int Save(DichVuConV2DTO item)
        { ValidateChild(item); return DichVuConV2DAO.Save(item); }
        public static int SaveLoai(LoaiDichVuV2DTO item)
        { ValidateKind(item); return DichVuConV2DAO.SaveLoai(item); }
        public static void SaveSoMax(SoMaxDTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.MaDaySo) || item.Nam < 1000 || item.Nam > 9999 || item.SoMax < 0)
                throw new ArgumentException("Phải chọn loại dịch vụ, năm hợp lệ và số max không âm.");
            DichVuConV2DAO.SaveSoMax(item);
        }
        public static void DeleteSoMax(string series, short year)
        { DichVuConV2DAO.DeleteSoMax(series, year); }

        public static DataTable GetDichVuGoc(int partner, bool stopped, SqlConnection connection)
        { return DichVuConV2DAO.GetDichVuGoc(partner, stopped, connection); }
        public static DataTable GetDichVuCon(string parent, bool stopped, bool configuration, SqlConnection connection)
        { return DichVuConV2DAO.GetDichVuCon(parent, stopped, configuration, connection); }
        public static DataTable GetLoai(bool stopped, SqlConnection connection)
        { return DichVuConV2DAO.GetLoai(stopped, connection); }
        public static int Save(DichVuConV2DTO item, SqlConnection connection)
        { ValidateChild(item); return DichVuConV2DAO.Save(item, connection); }
        private static void ValidateChild(DichVuConV2DTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.DVuCode) || item.DVuCode.Length > 20)
                throw new ArgumentException("Phải chọn dịch vụ HIS gốc hợp lệ.");
            if (string.IsNullOrWhiteSpace(item.MaDichVuCon) || item.MaDichVuCon.Length > 50)
                throw new ArgumentException("Mã dịch vụ con phải từ 1 đến 50 ký tự.");
            if (string.IsNullOrWhiteSpace(item.TenDVu) || item.TenDVu.Length > 1000)
                throw new ArgumentException("Tên dịch vụ con phải từ 1 đến 1000 ký tự.");
            if (item.IDLoaiV2 <= 0) throw new ArgumentException("Phải chọn loại cấp số V2.");
            if ((item.IDMarkerMacDinh ?? string.Empty).Length > 500)
                throw new ArgumentException("Danh sách hóa chất nhuộm tối đa 500 ký tự.");
        }
        public static int SaveLoai(LoaiDichVuV2DTO item, SqlConnection connection)
        { ValidateKind(item); return DichVuConV2DAO.SaveLoai(item, connection); }
        private static void ValidateKind(LoaiDichVuV2DTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.MaLoai) || item.MaLoai.Length > 30 ||
                string.IsNullOrWhiteSpace(item.TenLoai) || item.TenLoai.Length > 200)
                throw new ArgumentException("Phải nhập mã (tối đa 30) và tên loại (tối đa 200 ký tự).");
            if (!Regex.IsMatch(item.KyHieu ?? string.Empty, "^[A-Za-z]{0,10}$") || item.LengSTB < 1 || item.LengSTB > 8)
                throw new ArgumentException("Ký hiệu gồm chữ A-Z; độ dài số thứ tự từ 1 đến 8.");
            if (item.ManHinhNhapKQ != DanhMucSoTieuBanBUS.ManHinhGPB &&
                item.ManHinhNhapKQ != DanhMucSoTieuBanBUS.ManHinhFNA && item.ManHinhNhapKQ != DanhMucSoTieuBanBUS.ManHinhPAP)
                throw new ArgumentException("Phải chọn màn hình GPB, FNA hoặc PAP.");
            if ((item.KyHieu ?? string.Empty).Length + item.LengSTB + 2 > 10)
                throw new ArgumentException("Số tiêu bản gồm năm, ký hiệu và số thứ tự phải tối đa 10 ký tự.");
        }
        public static DataTable GetDuKien(int child, string parent, SqlConnection connection)
        { return DichVuConV2DAO.GetDuKien(child, parent, connection); }
        public static DataTable GetNhanMau(string specimen, SqlConnection connection)
        { return DichVuConV2DAO.GetNhanMau(specimen, connection); }
        public static string GetManHinhNhapKQ(string specimen, SqlConnection connection)
        {
            DataTable data = GetNhanMau(specimen, connection);
            return data.Rows.Count == 0 ? string.Empty : Convert.ToString(data.Rows[0]["ManHinhNhapKQV2"]);
        }
        public static DataTable GetSoMax(SqlConnection connection) { return DichVuConV2DAO.GetSoMax(connection); }
        public static DataTable GetSummary(SqlConnection connection) { return DichVuConV2DAO.GetSummary(connection); }
        public static void SaveSoMax(SoMaxDTO item, SqlConnection connection)
        { DichVuConV2DAO.SaveSoMax(item, connection); }
        public static void DeleteSoMax(string series, short year, SqlConnection connection)
        { DichVuConV2DAO.DeleteSoMax(series, year, connection); }
    }
}
