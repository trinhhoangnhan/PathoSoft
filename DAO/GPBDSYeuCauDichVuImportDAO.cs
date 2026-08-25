using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace DAO
{
    public class GPBDSYeuCauDichVuImportDAO
    {
        public static List<GPBDSYeuCauDichVuImportResultDTO> ImportBatch(
            IList<GPBDSYeuCauDichVuImportRowDTO> rows,
            string connectionString,
            int? idDoiTac)
        {
            if (rows == null) throw new ArgumentNullException("rows");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Chuỗi kết nối không hợp lệ.", "connectionString");

            var results = new List<GPBDSYeuCauDichVuImportResultDTO>();
            if (rows.Count == 0) return results;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.usp_GPB_DSYEUCAUDVU_ImportBatch", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 180;

                var pRows = command.Parameters.Add("@Rows", SqlDbType.Structured);
                pRows.TypeName = "dbo.GPB_DSYEUCAUDVU_ImportType";
                pRows.Value = BuildImportTable(rows);

                command.Parameters.Add("@IDDoiTac", SqlDbType.Int).Value =
                    idDoiTac.HasValue ? (object)idDoiTac.Value : DBNull.Value;

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    int ordinalRowNo = reader.GetOrdinal("RowNo");
                    int ordinalSourceRow = reader.GetOrdinal("SourceRowNumber");
                    int ordinalSuccess = reader.GetOrdinal("Success");
                    int ordinalId = reader.GetOrdinal("ID");
                    int ordinalSoPhieu = reader.GetOrdinal("SoPhieu");
                    int ordinalIDDichVu = reader.GetOrdinal("IDDichVu");
                    int ordinalTenDichVu = reader.GetOrdinal("TenDichVu");
                    int ordinalDonGia = reader.GetOrdinal("DonGiaDichVu");
                    int ordinalError = reader.GetOrdinal("ErrorMessage");

                    while (reader.Read())
                    {
                        results.Add(new GPBDSYeuCauDichVuImportResultDTO
                        {
                            RowNo = reader.GetInt32(ordinalRowNo),
                            SourceRowNumber = reader.GetInt32(ordinalSourceRow),
                            Success = reader.GetBoolean(ordinalSuccess),
                            ID = reader.IsDBNull(ordinalId) ? (int?)null : reader.GetInt32(ordinalId),
                            SoPhieu = reader.IsDBNull(ordinalSoPhieu) ? null : reader.GetString(ordinalSoPhieu),
                            IDDichVu = reader.IsDBNull(ordinalIDDichVu) ? null : reader.GetString(ordinalIDDichVu),
                            TenDichVu = reader.IsDBNull(ordinalTenDichVu) ? null : reader.GetString(ordinalTenDichVu),
                            DonGiaDichVu = reader.IsDBNull(ordinalDonGia) ? (decimal?)null : reader.GetDecimal(ordinalDonGia),
                            ErrorMessage = reader.IsDBNull(ordinalError) ? null : reader.GetString(ordinalError)
                        });
                    }
                }
            }

            return results;
        }

        private static DataTable BuildImportTable(IList<GPBDSYeuCauDichVuImportRowDTO> rows)
        {
            var table = new DataTable();
            table.Columns.Add("RowNo", typeof(int));
            table.Columns.Add("SourceRowNumber", typeof(int));
            table.Columns.Add("HoTenBenhNhan", typeof(string));
            table.Columns.Add("NamSinh", typeof(short));
            table.Columns.Add("GioiTinh", typeof(bool));
            table.Columns.Add("Para", typeof(string));
            table.Columns.Add("MaBenhNhan", typeof(string));
            table.Columns.Add("SoPhieu", typeof(string));
            table.Columns.Add("MaVaoVien", typeof(string));
            table.Columns.Add("DiaChi", typeof(string));
            table.Columns.Add("DienThoai", typeof(string));
            table.Columns.Add("CCCD", typeof(string));
            table.Columns.Add("DonViGuiMau", typeof(string));
            table.Columns.Add("BacSiChiDinh", typeof(string));
            table.Columns.Add("ChiDinh", typeof(string));
            table.Columns.Add("ChanDoanLamSang", typeof(string));
            table.Columns.Add("SoLuongMau", typeof(int));
            table.Columns.Add("MieuTaBenhPham", typeof(string));
            table.Columns.Add("NgayLayMau", typeof(DateTime));
            table.Columns.Add("NgayGuiMau", typeof(DateTime));
            table.Columns.Add("NgayNhanMau", typeof(DateTime));
            table.Columns.Add("GhiChu", typeof(string));
            table.Columns.Add("TrangThai", typeof(int));

            foreach (var item in rows)
            {
                DataRow row = table.NewRow();
                row["RowNo"] = item.RowNo;
                row["SourceRowNumber"] = item.SourceRowNumber;
                row["HoTenBenhNhan"] = DbValue(item.HoTenBenhNhan);
                row["NamSinh"] = item.NamSinh.HasValue ? (object)item.NamSinh.Value : DBNull.Value;
                row["GioiTinh"] = item.GioiTinh.HasValue ? (object)item.GioiTinh.Value : DBNull.Value;
                row["Para"] = DbValue(item.Para);
                row["MaBenhNhan"] = DbValue(item.MaBenhNhan);
                row["SoPhieu"] = DbValue(item.SoPhieu);
                row["MaVaoVien"] = DbValue(item.MaVaoVien);
                row["DiaChi"] = DbValue(item.DiaChi);
                row["DienThoai"] = DbValue(item.DienThoai);
                row["CCCD"] = DbValue(item.CCCD);
                row["DonViGuiMau"] = DbValue(item.DonViGuiMau);
                row["BacSiChiDinh"] = DbValue(item.BacSiChiDinh);
                row["ChiDinh"] = DbValue(item.ChiDinh);
                row["ChanDoanLamSang"] = DbValue(item.ChanDoanLamSang);
                row["SoLuongMau"] = item.SoLuongMau <= 0 ? 1 : item.SoLuongMau;
                row["MieuTaBenhPham"] = DbValue(item.MieuTaBenhPham);
                row["NgayLayMau"] = ParseIsoDate(item.NgayLayMau);
                row["NgayGuiMau"] = ParseIsoDate(item.NgayGuiMau);
                row["NgayNhanMau"] = ParseIsoDate(item.NgayNhanMau);
                row["GhiChu"] = DbValue(item.GhiChu);
                row["TrangThai"] = 0;
                table.Rows.Add(row);
            }

            return table;
        }

        private static object ParseIsoDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
            DateTime date;
            return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date) ? (object)date : DBNull.Value;
        }

        private static object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }
    }
}
