using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class HISIntegrationBUS
    {
        public static DataTable GetDanhSachChiDinh(
            DateTime tuNgay, DateTime denNgay, SqlConnection localConnection)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.");

            DataTable raw = HISIntegrationDAO.GetDanhSachChiDinh(
                tuNgay.Date, denNgay.Date.AddDays(1).AddTicks(-1));

            if (FindColumn(raw, "IDChiTietChiDinh") == null)
            {
                throw new InvalidOperationException(
                    "HIS_GPB_GetDanhSachChiDinh không trả cột bắt buộc IDChiTietChiDinh.");
            }

            Dictionary<string, DataRow> dichVuLocal = LoadDichVuLocal(localConnection);
            DataTable result = CreateDanhSachChiDinhTable();

            foreach (DataRow source in raw.Rows)
            {
                long idChiTiet = ToLong(GetValue(source, "IDChiTietChiDinh"));
                if (idChiTiet <= 0)
                    continue;

                string maDichVu = ToText(GetValue(source,
                    "MaDichVu", "DVuCode", "MaDV", "IDDichVu"));

                DataRow dichVu = null;
                if (!string.IsNullOrWhiteSpace(maDichVu))
                    dichVuLocal.TryGetValue(maDichVu, out dichVu);

                DateTime? ngaySinh = ToNullableDate(GetValue(source, "NgaySinh", "BirthDate"));
                string namSinh = ToText(GetValue(source, "NamSinh", "BirthYear"));
                if (string.IsNullOrWhiteSpace(namSinh) && ngaySinh.HasValue)
                    namSinh = ngaySinh.Value.Year.ToString();

                string tuoi = ToText(GetValue(source, "Tuoi", "Age"));
                if (string.IsNullOrWhiteSpace(tuoi))
                {
                    int birthYear;
                    if (int.TryParse(namSinh, out birthYear) && birthYear > 0)
                        tuoi = Math.Max(0, DateTime.Today.Year - birthYear).ToString();
                }

                DateTime? ngayLayMau = ToNullableDate(GetValue(source,
                    "NgayLayMau", "ThoiGianLayMau", "NgayGioLayMau"));
                DateTime? ngayNhan = ToNullableDate(GetValue(source,
                    "NgayNhanMau", "ThoiGianNhanMau", "NgayGuiMau",
                    "NgayChiDinh", "ThoiGianChiDinh"));

                string maKhoa = ToText(GetValue(source,
                    "MaKhoaPhong", "MaKhoaChiDinh", "MaDonViChiDinh",
                    "MaKhoa", "IDDViGuiMau"));

                DataRow target = result.NewRow();
                target["IDChiTietChiDinh"] = idChiTiet;
                target["IDYeuCau"] = 0;
                target["sohs"] = ToText(GetValue(source,
                    "SoHS", "SoHoSo", "MaHoSo", "SoPhieu", "MaPhieu"));
                target["sobn"] = ToText(GetValue(source,
                    "SoBN", "MaBenhNhan", "MaNguoiBenh", "SoBenhNhan"));
                target["SoNhapVien"] = ToText(GetValue(source,
                    "SoNhapVien", "MaVaoVien", "MaTiepNhan"));
                target["dvucode"] = maDichVu;
                target["TenDVu"] = FirstNonEmpty(
                    ToText(GetValue(source, "TenDichVu", "TenDVu")),
                    GetLocalText(dichVu, "TenDVu"));
                target["hoten"] = ToText(GetValue(source,
                    "HoTen", "HoTenBenhNhan", "TenBenhNhan", "TenNguoiBenh"));
                target["namsinh"] = namSinh;
                target["tuoi"] = tuoi;
                target["SlgLo"] = PositiveOrDefault(
                    ToInt(GetValue(source, "SoLuongLo", "SlgLo")), 1);
                target["IDMoTang"] = ToInt(GetValue(source, "IDMoTang", "MaMoTang"));
                target["gioi"] = ToGender(GetValue(source, "GioiTinh", "Gioi", "Sex"));
                target["SoluongBP"] = PositiveOrDefault(
                    ToInt(GetValue(source, "SoLuongBenhPham", "SoluongBP", "SoLuongMau", "SoLuong")), 1);
                target["diachi"] = ToText(GetValue(source, "DiaChi", "Address"));
                target["chatbp"] = ToText(GetValue(source,
                    "BenhPham", "TenBenhPham", "ChatBenhPham", "ChatBP", "MoTaBenhPham"));
                target["para"] = ToText(GetValue(source, "Para"));
                target["IDDoiTac"] = PositiveOrDefault(
                    ToInt(GetValue(source, "IDDoiTac", "MaDoiTac")), 100);
                SetNullableDate(target, "ngaylaymau", ngayLayMau);
                SetNullableDate(target, "ngaynhan", ngayNhan);
                target["DienThoai"] = ToText(GetValue(source,
                    "DienThoai", "SoDienThoai", "Phone"));
                target["IDDViGuiMau"] = maKhoa;
                target["ptvid"] = ToText(GetValue(source,
                    "MaBacSiChiDinh", "MaBacSi", "IDBacSiChiDinh", "MaNhanVien"));
                target["TenBacSiChiDinh"] = ToText(GetValue(source,
                    "TenBacSiChiDinh", "HoTenBacSi", "TenBacSi", "BacSiChiDinh"));
                target["IDdungdichcd"] = ToInt(GetLocalValue(dichVu, "IDDDCoDinh"));
                target["SoTieuBan"] = string.Empty;
                target["madonvi"] = maKhoa;
                target["TenDonVi"] = ToText(GetValue(source,
                    "TenKhoaPhong", "TenKhoaChiDinh", "TenDonViChiDinh", "TenKhoa"));
                target["chandoan"] = ToText(GetValue(source,
                    "ChanDoan", "ChanDoanLamSang", "ChuanDoan"));
                target["ppmoid"] = PositiveOrDefault(ToInt(GetValue(source, "PPMo", "IDPPMo")), 1);
                target["SlgMau"] = PositiveOrDefault(
                    ToInt(GetValue(source, "SoLuongMau", "SoLuong", "SoluongBP")), 1);
                target["DonGia"] = ToInt(GetLocalValue(dichVu, "GiaDVu"));
                target["IDNhanVienSale"] = 0;
                target["TyleCK"] = 0;
                target["DienGiaiPPMo"] = string.Empty;
                target["IDMarker"] = string.Empty;
                target["IDLoaiDVu"] = ToInt(GetLocalValue(dichVu, "IDLoaiDVu"));
                result.Rows.Add(target);
            }

            return result;
        }

        public static void XacNhanDichVu(long idChiTietChiDinh, string nguoiXacNhan)
        {
            if (idChiTietChiDinh <= 0)
                throw new ArgumentException("IDChiTietChiDinh không hợp lệ.");
            HISIntegrationDAO.XacNhanDichVu(
                idChiTietChiDinh, DateTime.Now, nguoiXacNhan ?? string.Empty);
        }

        public static string GetSoTieuBanDaTiepNhan(
            long idChiTietChiDinh, SqlConnection localConnection)
        {
            return HISIntegrationDAO.GetSoTieuBanDaTiepNhan(idChiTietChiDinh, localConnection);
        }

        public static bool HoanThanhKetQuaTheoSoTieuBan(
            string soTieuBan, SqlConnection localConnection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                return false;

            long? id = HISIntegrationDAO.GetIDChiTietChiDinh(soTieuBan, localConnection);
            if (!id.HasValue || id.Value <= 0)
                return false; // Hồ sơ tạo nội bộ, không có chỉ định HIS để cập nhật.

            HISIntegrationDAO.HoanThanhKetQua(id.Value, DateTime.Now);
            return true;
        }

        public static HISSyncResultDTO DongBoBacSi(SqlConnection localConnection)
        {
            DataTable table = HISIntegrationDAO.GetDanhMuc("HIS_GPB_GetDMBacSi");
            RequireColumn(table, "MaBacSi", "HIS_GPB_GetDMBacSi");
            List<HISBacSiDTO> items = new List<HISBacSiDTO>();

            foreach (DataRow row in table.Rows)
            {
                items.Add(new HISBacSiDTO
                {
                    MaBacSi = ToText(GetValue(row, "MaBacSi")),
                    HoTen = ToText(GetValue(row, "HoTen", "TenBacSi")),
                    MaKhoa = ToText(GetValue(row, "MaKhoa")),
                    TenKhoa = ToText(GetValue(row, "TenKhoa")),
                    MaNhanVien = ToText(GetValue(row, "MaNhanVien")),
                    TrangThai = ToNullableInt(GetValue(row, "TrangThai"))
                });
            }

            return HISIntegrationDAO.DongBoBacSi(items, localConnection);
        }

        public static HISSyncResultDTO DongBoKhoaPhong(SqlConnection localConnection)
        {
            DataTable table = HISIntegrationDAO.GetDanhMuc("HIS_GPB_GetDMKhoaPhong");
            RequireColumn(table, "MaKhoaPhong", "HIS_GPB_GetDMKhoaPhong");
            List<HISKhoaPhongDTO> items = new List<HISKhoaPhongDTO>();

            foreach (DataRow row in table.Rows)
            {
                items.Add(new HISKhoaPhongDTO
                {
                    MaKhoaPhong = ToText(GetValue(row, "MaKhoaPhong")),
                    TenKhoaPhong = ToText(GetValue(row, "TenKhoaPhong")),
                    MaKhoaCha = ToText(GetValue(row, "MaKhoaCha")),
                    Loai = ToText(GetValue(row, "Loai")),
                    TrangThai = ToNullableInt(GetValue(row, "TrangThai")),
                    NgayCapNhat = ToNullableDate(GetValue(row, "NgayCapNhat"))
                });
            }

            return HISIntegrationDAO.DongBoKhoaPhong(items, localConnection);
        }

        public static HISSyncResultDTO DongBoDichVu(SqlConnection localConnection)
        {
            DataTable table = HISIntegrationDAO.GetDanhMuc("HIS_GPB_GetDMDichVu");
            RequireColumn(table, "MaDichVu", "HIS_GPB_GetDMDichVu");
            List<HISDichVuDTO> items = new List<HISDichVuDTO>();

            foreach (DataRow row in table.Rows)
            {
                items.Add(new HISDichVuDTO
                {
                    MaDichVu = ToText(GetValue(row, "MaDichVu")),
                    TenDichVu = ToText(GetValue(row, "TenDichVu")),
                    MaNhomDichVu = ToText(GetValue(row, "MaNhomDichVu")),
                    TenNhomDichVu = ToText(GetValue(row, "TenNhomDichVu")),
                    DonViTinh = ToText(GetValue(row, "DonViTinh")),
                    TrangThai = ToNullableInt(GetValue(row, "TrangThai")),
                    NgayCapNhat = ToNullableDate(GetValue(row, "NgayCapNhat"))
                });
            }

            return HISIntegrationDAO.DongBoDichVu(items, localConnection);
        }

        private static DataTable CreateDanhSachChiDinhTable()
        {
            DataTable table = new DataTable("HIS_GPB_DanhSachChiDinh");
            AddColumn<long>(table, "IDChiTietChiDinh");
            AddColumn<int>(table, "IDYeuCau");
            AddColumn<string>(table, "sohs");
            AddColumn<string>(table, "sobn");
            AddColumn<string>(table, "SoNhapVien");
            AddColumn<string>(table, "dvucode");
            AddColumn<string>(table, "TenDVu");
            AddColumn<string>(table, "hoten");
            AddColumn<string>(table, "namsinh");
            AddColumn<string>(table, "tuoi");
            AddColumn<int>(table, "SlgLo");
            AddColumn<int>(table, "IDMoTang");
            AddColumn<bool>(table, "gioi");
            AddColumn<int>(table, "SoluongBP");
            AddColumn<string>(table, "diachi");
            AddColumn<string>(table, "chatbp");
            AddColumn<string>(table, "para");
            AddColumn<int>(table, "IDDoiTac");
            AddColumn<DateTime>(table, "ngaylaymau");
            AddColumn<DateTime>(table, "ngaynhan");
            AddColumn<string>(table, "DienThoai");
            AddColumn<string>(table, "IDDViGuiMau");
            AddColumn<string>(table, "ptvid");
            AddColumn<string>(table, "TenBacSiChiDinh");
            AddColumn<int>(table, "IDdungdichcd");
            AddColumn<string>(table, "SoTieuBan");
            AddColumn<string>(table, "madonvi");
            AddColumn<string>(table, "TenDonVi");
            AddColumn<string>(table, "chandoan");
            AddColumn<int>(table, "ppmoid");
            AddColumn<int>(table, "SlgMau");
            AddColumn<int>(table, "DonGia");
            AddColumn<int>(table, "IDNhanVienSale");
            AddColumn<int>(table, "TyleCK");
            AddColumn<string>(table, "DienGiaiPPMo");
            AddColumn<string>(table, "IDMarker");
            AddColumn<int>(table, "IDLoaiDVu");
            return table;
        }

        private static Dictionary<string, DataRow> LoadDichVuLocal(SqlConnection connection)
        {
            Dictionary<string, DataRow> result =
                new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            DataTable table = HISIntegrationDAO.GetDichVuLocal(connection);
            foreach (DataRow row in table.Rows)
            {
                string code = ToText(row["DVuCode"]);
                if (!string.IsNullOrWhiteSpace(code))
                    result[code] = row;
            }
            return result;
        }

        private static void AddColumn<T>(DataTable table, string name)
        {
            DataColumn column = table.Columns.Add(name, typeof(T));
            column.AllowDBNull = true;
        }

        private static DataColumn FindColumn(DataTable table, params string[] names)
        {
            if (table == null) return null;
            foreach (DataColumn column in table.Columns)
                foreach (string name in names)
                    if (string.Equals(column.ColumnName, name, StringComparison.OrdinalIgnoreCase))
                        return column;
            return null;
        }

        private static void RequireColumn(DataTable table, string columnName, string action)
        {
            if (FindColumn(table, columnName) == null)
                throw new InvalidOperationException(
                    action + " không trả cột bắt buộc " + columnName + ".");
        }

        private static object GetValue(DataRow row, params string[] names)
        {
            if (row == null) return DBNull.Value;
            DataColumn column = FindColumn(row.Table, names);
            return column == null ? DBNull.Value : row[column];
        }

        private static object GetLocalValue(DataRow row, string name)
        {
            return row == null || !row.Table.Columns.Contains(name) ? DBNull.Value : row[name];
        }

        private static string GetLocalText(DataRow row, string name)
        {
            return ToText(GetLocalValue(row, name));
        }

        private static string FirstNonEmpty(string first, string second)
        {
            return !string.IsNullOrWhiteSpace(first) ? first : second;
        }

        private static string ToText(object value)
        {
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value).Trim();
        }

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            int result;
            return int.TryParse(Convert.ToString(value), out result) ? result : 0;
        }

        private static int? ToNullableInt(object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)))
                return null;
            if (value is bool)
                return (bool)value ? 1 : 0;
            int result;
            if (int.TryParse(Convert.ToString(value), out result))
                return result;
            bool boolResult;
            return bool.TryParse(Convert.ToString(value), out boolResult)
                ? (int?)(boolResult ? 1 : 0)
                : null;
        }

        private static long ToLong(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            long result;
            return long.TryParse(Convert.ToString(value), out result) ? result : 0;
        }

        private static DateTime? ToNullableDate(object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)))
                return null;
            DateTime result;
            return DateTime.TryParse(Convert.ToString(value), out result) ? (DateTime?)result : null;
        }

        private static bool ToGender(object value)
        {
            string text = ToText(value).ToLowerInvariant();
            return text == "1" || text == "true" || text == "nam" || text == "male" || text == "m";
        }

        private static int PositiveOrDefault(int value, int defaultValue)
        {
            return value > 0 ? value : defaultValue;
        }

        private static void SetNullableDate(DataRow row, string columnName, DateTime? value)
        {
            row[columnName] = value.HasValue ? (object)value.Value : DBNull.Value;
        }
    }
}
