using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BUS
{
    public class GPBDSYeuCauDichVuImportBUS
    {
        private static readonly string[] DateFormats =
        {
            "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd",
            "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy",
            "MM/dd/yyyy", "M/d/yyyy"
        };

        public static List<GPBDSYeuCauDichVuImportRowDTO> Preprocess(DataTable source)
        {
            if (source == null) throw new ArgumentNullException("source");

            string batchCode = ComputeBatchCode(source);
            var result = new List<GPBDSYeuCauDichVuImportRowDTO>();
            int rowNo = 0;

            foreach (DataRow sourceRow in source.Rows)
            {
                rowNo++;
                int sourceRowNumber = ReadInt(sourceRow, "__SourceRowNumber") ?? rowNo + 1;
                var errors = new List<string>();

                short? namSinh = ParseYear(ReadString(sourceRow, "NamSinh"));
                if (!namSinh.HasValue)
                    errors.Add("Năm sinh không hợp lệ");

                bool? gioiTinh = ParseGender(ReadString(sourceRow, "GioiTinh"));
                if (!gioiTinh.HasValue)
                    errors.Add("Giới tính phải là Nam/Nữ hoặc 1/0");

                string ngayLayMau = NormalizeDate(ReadString(sourceRow, "NgayLayMau"), "Ngày lấy mẫu", errors);
                string ngayGuiMau = NormalizeDate(ReadString(sourceRow, "NgayGuiMau"), "Ngày gửi mẫu", errors);
                string ngayNhanMau = NormalizeDate(ReadString(sourceRow, "NgayNhanMau"), "Ngày nhận mẫu", errors);

                string hoTen = ReadString(sourceRow, "HoTen");
                string maBenhNhan = FirstNotEmpty(
                    ReadString(sourceRow, "MaHSKH"),
                    ReadString(sourceRow, "MaBenhNhan"));
                string chiDinh = FirstNotEmpty(
                    ReadString(sourceRow, "ChiDinh"),
                    ReadString(sourceRow, "IDDichVu"),
                    ReadString(sourceRow, "DVuCode"));

                if (string.IsNullOrWhiteSpace(hoTen)) errors.Add("Thiếu họ tên bệnh nhân");
                if (string.IsNullOrWhiteSpace(maBenhNhan)) errors.Add("Thiếu mã HSKH/mã bệnh nhân");
                if (string.IsNullOrWhiteSpace(chiDinh)) errors.Add("Thiếu chỉ định/mã dịch vụ");

                int soLuongMau = ReadInt(sourceRow, "SoLuongMau") ?? 1;
                if (soLuongMau <= 0)
                {
                    errors.Add("Số lượng mẫu phải lớn hơn 0");
                    soLuongMau = 1;
                }

                string soPhieu = ReadString(sourceRow, "SoPhieu");
                if (string.IsNullOrWhiteSpace(soPhieu))
                    soPhieu = string.Format(CultureInfo.InvariantCulture, "IMP-{0}-{1:00000}", batchCode, sourceRowNumber);

                var item = new GPBDSYeuCauDichVuImportRowDTO
                {
                    RowNo = rowNo,
                    SourceRowNumber = sourceRowNumber,
                    HoTenBenhNhan = hoTen,
                    NamSinh = namSinh,
                    GioiTinh = gioiTinh,
                    GioiTinhHienThi = gioiTinh.HasValue ? (gioiTinh.Value ? "Nam" : "Nữ") : ReadString(sourceRow, "GioiTinh"),
                    Para = ReadString(sourceRow, "Para"),
                    MaBenhNhan = maBenhNhan,
                    SoPhieu = soPhieu,
                    MaVaoVien = ReadString(sourceRow, "MaVaoVien"),
                    DiaChi = ReadString(sourceRow, "DiaChi"),
                    DienThoai = ReadString(sourceRow, "DienThoai"),
                    CCCD = ReadString(sourceRow, "CCCD"),
                    DonViGuiMau = ReadString(sourceRow, "DonViGuiMau"),
                    BacSiChiDinh = ReadString(sourceRow, "BacSiChiDinh"),
                    ChiDinh = chiDinh,
                    ChanDoanLamSang = ReadString(sourceRow, "ChanDoan"),
                    SoLuongMau = soLuongMau,
                    MieuTaBenhPham = FirstNotEmpty(ReadString(sourceRow, "LoaiBenhPham"), ReadString(sourceRow, "MieuTaBenhPham")),
                    NgayLayMau = ngayLayMau,
                    NgayGuiMau = ngayGuiMau,
                    NgayNhanMau = ngayNhanMau,
                    GhiChu = ReadString(sourceRow, "GhiChu"),
                    TrangThai = 0,
                    TrangThaiTienXuLy = errors.Count == 0 ? null : string.Join("; ", errors.ToArray()),
                    TrangThaiImport = errors.Count == 0 ? "Sẵn sàng import" : "Lỗi tiền xử lý: " + string.Join("; ", errors.ToArray())
                };

                result.Add(item);
            }

            return result;
        }

        /// <summary>
        /// Kiểm tra lại datasource của grid Dữ liệu tiền xử lý ngay trước khi import.
        /// Người dùng có thể chỉnh trực tiếp trên grid nên không được tin trạng thái validate cũ.
        /// </summary>
        public static List<GPBDSYeuCauDichVuImportRowDTO> ValidateProcessedRows(
            IList<GPBDSYeuCauDichVuImportRowDTO> rows)
        {
            if (rows == null) throw new ArgumentNullException("rows");

            int rowNo = 0;
            foreach (GPBDSYeuCauDichVuImportRowDTO item in rows)
            {
                rowNo++;
                var errors = new List<string>();

                item.RowNo = rowNo;
                if (item.SourceRowNumber <= 0) item.SourceRowNumber = rowNo + 1;

                item.HoTenBenhNhan = TrimToNull(item.HoTenBenhNhan);
                item.MaBenhNhan = TrimToNull(item.MaBenhNhan);
                item.ChiDinh = TrimToNull(item.ChiDinh);
                item.DonViGuiMau = TrimToNull(item.DonViGuiMau);
                item.BacSiChiDinh = TrimToNull(item.BacSiChiDinh);
                item.ChanDoanLamSang = TrimToNull(item.ChanDoanLamSang);
                item.MieuTaBenhPham = TrimToNull(item.MieuTaBenhPham);
                item.DiaChi = TrimToNull(item.DiaChi);
                item.DienThoai = TrimToNull(item.DienThoai);
                item.CCCD = TrimToNull(item.CCCD);
                item.Para = TrimToNull(item.Para);
                item.GhiChu = TrimToNull(item.GhiChu);

                if (string.IsNullOrWhiteSpace(item.HoTenBenhNhan))
                    errors.Add("Thiếu họ tên bệnh nhân");

                if (!item.NamSinh.HasValue || item.NamSinh.Value < 1900 || item.NamSinh.Value > DateTime.Today.Year)
                    errors.Add("Năm sinh không hợp lệ");

                bool? gioiTinh = ParseGender(item.GioiTinhHienThi);
                if (!gioiTinh.HasValue)
                    errors.Add("Giới tính phải là Nam/Nữ hoặc 1/0");
                item.GioiTinh = gioiTinh;
                if (gioiTinh.HasValue)
                    item.GioiTinhHienThi = gioiTinh.Value ? "Nam" : "Nữ";

                if (string.IsNullOrWhiteSpace(item.MaBenhNhan))
                    errors.Add("Thiếu mã HSKH/mã bệnh nhân");
                if (string.IsNullOrWhiteSpace(item.ChiDinh))
                    errors.Add("Thiếu chỉ định/mã dịch vụ");

                if (item.SoLuongMau <= 0)
                {
                    errors.Add("Số lượng mẫu phải lớn hơn 0");
                    item.SoLuongMau = 1;
                }

                item.NgayLayMau = NormalizeDate(item.NgayLayMau, "Ngày lấy mẫu", errors);
                item.NgayGuiMau = NormalizeDate(item.NgayGuiMau, "Ngày gửi mẫu", errors);
                item.NgayNhanMau = NormalizeDate(item.NgayNhanMau, "Ngày nhận mẫu", errors);

                if (string.IsNullOrWhiteSpace(item.SoPhieu))
                    item.SoPhieu = string.Format(CultureInfo.InvariantCulture,
                        "IMP-EDIT-{0:yyyyMMddHHmmss}-{1:00000}", DateTime.Now, item.SourceRowNumber);

                item.TrangThai = 0;
                item.TrangThaiTienXuLy = errors.Count == 0 ? null : string.Join("; ", errors.ToArray());
                item.TrangThaiImport = errors.Count == 0
                    ? "Sẵn sàng import"
                    : "Lỗi tiền xử lý: " + string.Join("; ", errors.ToArray());
            }

            return rows.ToList();
        }

        public static List<GPBDSYeuCauDichVuImportResultDTO> ImportBatch(
            IList<GPBDSYeuCauDichVuImportRowDTO> rows,
            string connectionString,
            int? idDoiTac)
        {
            if (rows == null) throw new ArgumentNullException("rows");

            var result = new List<GPBDSYeuCauDichVuImportResultDTO>();
            foreach (var invalid in rows.Where(x => !x.IsValid))
            {
                result.Add(new GPBDSYeuCauDichVuImportResultDTO
                {
                    RowNo = invalid.RowNo,
                    SourceRowNumber = invalid.SourceRowNumber,
                    Success = false,
                    SoPhieu = invalid.SoPhieu,
                    ErrorMessage = invalid.TrangThaiTienXuLy
                });
            }

            var validRows = rows.Where(x => x.IsValid).ToList();
            if (validRows.Count > 0)
                result.AddRange(GPBDSYeuCauDichVuImportDAO.ImportBatch(validRows, connectionString, idDoiTac));

            return result.OrderBy(x => x.RowNo).ToList();
        }

        public static string ComputeBatchCode(DataTable source)
        {
            using (var sha = SHA256.Create())
            {
                var builder = new StringBuilder();
                var columns = source.Columns.Cast<DataColumn>()
                    .Where(c => !string.Equals(c.ColumnName, "TrangThaiImport", StringComparison.OrdinalIgnoreCase)
                             && !string.Equals(c.ColumnName, "__SourceRowNumber", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(c => c.Ordinal)
                    .ToList();

                foreach (DataColumn column in columns)
                    builder.Append(column.ColumnName).Append('|');
                builder.AppendLine();

                foreach (DataRow row in source.Rows)
                {
                    foreach (DataColumn column in columns)
                        builder.Append(Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim()).Append('|');
                    builder.AppendLine();
                }

                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(builder.ToString()));
                return BitConverter.ToString(hash).Replace("-", string.Empty).Substring(0, 12);
            }
        }

        private static string NormalizeDate(string input, string fieldName, IList<string> errors)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            DateTime date;
            double oaDate;
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out oaDate)
                && oaDate > 1 && oaDate < 100000)
            {
                try { date = DateTime.FromOADate(oaDate); return date.ToString("yyyy-MM-dd"); }
                catch { }
            }

            if (DateTime.TryParseExact(input.Trim(), DateFormats, CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces, out date)
                || DateTime.TryParse(input.Trim(), CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.AllowWhiteSpaces, out date))
                return date.ToString("yyyy-MM-dd");

            errors.Add(fieldName + " không hợp lệ");
            return null;
        }

        private static short? ParseYear(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            int year;
            if (!int.TryParse(input.Trim(), out year))
            {
                DateTime date;
                if (!DateTime.TryParse(input, out date)) return null;
                year = date.Year;
            }

            if (year < 1900 || year > DateTime.Today.Year) return null;
            return (short)year;
        }

        private static bool? ParseGender(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string value = RemoveDiacritics(input).Trim().ToLowerInvariant();
            if (value == "nam" || value == "male" || value == "m" || value == "1" || value == "true") return true;
            if (value == "nu" || value == "female" || value == "f" || value == "0" || value == "false") return false;
            return null;
        }

        private static string ReadString(DataRow row, string columnName)
        {
            if (row == null || row.Table == null || !row.Table.Columns.Contains(columnName)) return null;
            object value = row[columnName];
            if (value == null || value == DBNull.Value) return null;
            string text = Convert.ToString(value, CultureInfo.InvariantCulture).Trim();
            return text.Length == 0 ? null : text;
        }

        private static int? ReadInt(DataRow row, string columnName)
        {
            string text = ReadString(row, columnName);
            int value;
            return int.TryParse(text, out value) ? (int?)value : null;
        }

        private static string TrimToNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.Trim();
        }

        private static string FirstNotEmpty(params string[] values)
        {
            if (values == null) return null;
            foreach (string value in values)
                if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            return null;
        }

        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string normalized = text.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                    builder.Append(c == 'đ' ? 'd' : c == 'Đ' ? 'D' : c);
            }
            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
