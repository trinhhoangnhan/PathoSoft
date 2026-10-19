// File: BUS/DanhMucSoTieuBanBUS.cs
// Version: v2026.10.16.32
// Updated: 2026-10-16
// Changes: Synchronize annual numbering BUS API, including public GetSoTieuBanDuKien, with its DAO and DTO dependencies.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class DanhMucSoTieuBanBUS
    {
        public const string ManHinhFNA = "frmKetQuaFNA";
        public const string ManHinhGPB = "frmKetQuaGPB";
        public const string ManHinhPAP = "frmKQTeBaoPAP";

        public static DataTable GetLoaiDichVu(SqlConnection connection, bool includeStopped)
        {
            return DanhMucSoTieuBanDAO.GetLoaiDichVu(connection, includeStopped);
        }

        public static void SaveLoaiDichVu(
            LoaiDichVuDTO item, bool isNew, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (item.IDLoai <= 0) throw new ArgumentException("ID loại phải lớn hơn 0.");
            if (string.IsNullOrWhiteSpace(item.TenLoai))
                throw new ArgumentException("Tên loại không được để trống.");
            if (item.LengSTB <= 0 || item.LengSTB > 12)
                throw new ArgumentException("Chiều dài số tiêu bản phải từ 1 đến 12.");
            if (string.IsNullOrWhiteSpace(item.FormatSTB) ||
                item.FormatSTB.IndexOf("YY", StringComparison.OrdinalIgnoreCase) < 0)
                throw new ArgumentException("FormatSTB phải có ký hiệu YY cho năm.");
            if (item.FormatSTB.IndexOf('0') < 0)
                throw new ArgumentException("FormatSTB phải có vùng số chạy ký hiệu bằng số 0.");
            if (!LaManHinhNhapKetQuaHopLe(item.ManHinhNhapKQ))
                throw new ArgumentException("Màn hình nhập kết quả không hợp lệ.");

            DanhMucSoTieuBanDAO.SaveLoaiDichVu(item, isNew, connection);
        }

        public static DataTable GetCauHinhSoTieuBan(
            int idLoai, bool includeStopped, SqlConnection connection)
        {
            if (idLoai <= 0) throw new ArgumentException("ID loại không hợp lệ.");
            return DanhMucSoTieuBanDAO.GetCauHinhSoTieuBan(
                idLoai, includeStopped, connection);
        }

        public static int SaveCauHinhSoTieuBan(
            CauHinhSoTieuBanDTO item, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (item.IDLoai <= 0) throw new ArgumentException("ID loại không hợp lệ.");
            if (string.IsNullOrWhiteSpace(item.FormatSTB))
                throw new ArgumentException("Format số tiêu bản không được để trống.");

            item.MaDaySo = (item.MaDaySo ?? string.Empty).Trim().ToUpperInvariant();
            if (item.MaDaySo.Length > 50 || (item.MaDaySo.Length > 0 &&
                !System.Text.RegularExpressions.Regex.IsMatch(item.MaDaySo, "^[A-Z0-9_]+$")))
                throw new ArgumentException("Mã dãy số tối đa 50 ký tự, gồm chữ, số và dấu gạch dưới.");
            item.FormatSTB = item.FormatSTB.Trim().ToUpperInvariant();
            item.LengSTB = Convert.ToInt16(LayDoDaiSoChay(item.FormatSTB));
            if (item.LengSTB <= 0)
                throw new ArgumentException(
                    "Format số tiêu bản phải có vùng số chạy ký hiệu bằng số 0.");
            if (item.TrangThai != 0 && item.TrangThai != 1)
                throw new ArgumentException("Trạng thái cấu hình không hợp lệ.");

            return DanhMucSoTieuBanDAO.SaveCauHinhSoTieuBan(item, connection);
        }

        public static void DeleteCauHinhSoTieuBan(
            int idCauHinhSTB, SqlConnection connection)
        {
            if (idCauHinhSTB <= 0)
                throw new ArgumentException("ID cấu hình không hợp lệ.");
            DanhMucSoTieuBanDAO.DeleteCauHinhSoTieuBan(idCauHinhSTB, connection);
        }

        public static string GetManHinhNhapKetQua(int idLoai, SqlConnection connection)
        {
            if (idLoai <= 0)
                return ManHinhGPB;

            string manHinh = DanhMucSoTieuBanDAO.GetManHinhNhapKetQua(
                idLoai, connection);
            return LaManHinhNhapKetQuaHopLe(manHinh) ? manHinh : ManHinhGPB;
        }

        public static bool LaManHinhNhapKetQuaHopLe(string manHinh)
        {
            return string.Equals(manHinh, ManHinhFNA, StringComparison.OrdinalIgnoreCase)
                || string.Equals(manHinh, ManHinhGPB, StringComparison.OrdinalIgnoreCase)
                || string.Equals(manHinh, ManHinhPAP, StringComparison.OrdinalIgnoreCase);
        }

        public static void StopLoaiDichVu(int idLoai, SqlConnection connection)
        {
            if (idLoai <= 0) throw new ArgumentException("ID loại không hợp lệ.");
            DanhMucSoTieuBanDAO.StopLoaiDichVu(idLoai, connection);
        }

        public static DataTable GetDichVuPhanLoai(int idLoai, SqlConnection connection)
        {
            if (idLoai <= 0) throw new ArgumentException("Hãy chọn loại dịch vụ.");
            return DanhMucSoTieuBanDAO.GetDichVuPhanLoai(idLoai, connection);
        }

        public static void SavePhanLoaiDichVu(
            int idLoai, IEnumerable<string> maDichVu, SqlConnection connection)
        {
            if (idLoai <= 0) throw new ArgumentException("Hãy chọn loại dịch vụ.");
            if (maDichVu == null) throw new ArgumentNullException("maDichVu");
            DanhMucSoTieuBanDAO.SavePhanLoaiDichVu(idLoai, maDichVu, connection);
        }

        public static void SaveServiceExecutionLocation(string code, int? locationId,
            SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Chưa chọn dịch vụ.");
            DanhMucSoTieuBanDAO.SaveServiceExecutionLocation(code.Trim(), locationId, connection);
        }

        public static DataTable GetSoMax(SqlConnection connection)
        {
            return DanhMucSoTieuBanDAO.GetSoMax(connection);
        }

        public static void SaveSoMax(SoMaxDTO item, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.MaDaySo)) throw new ArgumentException("Hãy chọn mã dãy số.");
            item.MaDaySo = item.MaDaySo.Trim().ToUpperInvariant();
            if (item.Nam < 1000 || item.Nam > 9999) throw new ArgumentException("Năm phải đủ 4 chữ số.");
            if (item.SoMax < 0) throw new ArgumentException("Số max không được âm.");
            DanhMucSoTieuBanDAO.SaveSoMax(item, connection);
        }

        public static void DeleteSoMax(string maDaySo, short nam, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(maDaySo) || nam < 1000 || nam > 9999)
                throw new ArgumentException("Hãy chọn dãy số và năm hợp lệ.");
            DanhMucSoTieuBanDAO.DeleteSoMax(maDaySo, nam, connection);
        }

        public static int GetNamHeThong(SqlConnection connection)
        {
            return DanhMucSoTieuBanDAO.GetNamHeThong(connection);
        }

        public static DataTable GetDaySo(SqlConnection connection)
        {
            return DanhMucSoTieuBanDAO.GetDaySo(connection);
        }

        public static DataTable GetSoTieuBanDuKien(string dichVu, int noiThucHien,
            int kichThuocMau, SqlConnection connection)
        {
            return DanhMucSoTieuBanDAO.GetSoTieuBanDuKien(dichVu, noiThucHien, kichThuocMau, connection);
        }

        public static string TaoSoTieuBan(
            string formatSTB, int lengSTB, long soThuTu, DateTime ngay)
        {
            if (lengSTB <= 0 || lengSTB > 12)
                throw new ArgumentException("LengSTB không hợp lệ.");
            if (soThuTu <= 0)
                throw new ArgumentException("Số thứ tự phải lớn hơn 0.");
            if (soThuTu.ToString().Length > lengSTB)
                throw new InvalidOperationException(
                    "Số tiêu bản đã vượt quá chiều dài LengSTB được cấu hình.");
            if (string.IsNullOrWhiteSpace(formatSTB))
                throw new ArgumentException("FormatSTB chưa được cấu hình.");

            string format = formatSTB.Trim().ToUpperInvariant();
            int start = format.IndexOf('0');
            if (start < 0) throw new ArgumentException("FormatSTB không có vùng số chạy.");
            int end = start;
            while (end + 1 < format.Length && format[end + 1] == '0') end++;
            if (end - start + 1 != lengSTB || format.IndexOf('0', end + 1) >= 0)
                throw new ArgumentException("FormatSTB phải có đúng một vùng số chạy theo LengSTB.");
            string prefix = format.Substring(0, start);
            string suffix = format.Substring(end + 1);
            prefix = prefix.Replace("YYYY", ngay.ToString("yyyy")).Replace("YY", ngay.ToString("yy")).Replace("MM", ngay.ToString("MM"));
            suffix = suffix.Replace("YYYY", ngay.ToString("yyyy")).Replace("YY", ngay.ToString("yy")).Replace("MM", ngay.ToString("MM"));
            return prefix + soThuTu.ToString(new string('0', lengSTB)) + suffix;
        }

        public static int LayDoDaiSoChay(string formatSTB)
        {
            if (string.IsNullOrWhiteSpace(formatSTB))
                return 0;

            string format = formatSTB.Trim();
            int end = format.LastIndexOf('0');
            if (end < 0)
                return 0;

            int start = end;
            while (start > 0 && format[start - 1] == '0')
                start--;

            return end - start + 1;
        }
    }
}
