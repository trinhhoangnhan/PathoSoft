using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using DTO;

namespace DAO
{
    public static class DanhMucSoTieuBanDAO
    {
        public static DataTable GetLoaiDichVu(SqlConnection connection, bool includeStopped)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_LOAI_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IncludeStopped", SqlDbType.Bit).Value = includeStopped;
                return Fill(command);
            }
        }

        public static void SaveLoaiDichVu(
            LoaiDichVuDTO item, bool isNew, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_LOAI_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddLoaiParameters(command, item);
                command.Parameters.Add("@IsNew", SqlDbType.Bit).Value = isNew;
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static void StopLoaiDichVu(int idLoai, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_LOAI_Stop", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = idLoai;
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static DataTable GetCauHinhSoTieuBan(
            int idLoai, bool includeStopped, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_CAUHINH_STB_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = idLoai;
                command.Parameters.Add("@IncludeStopped", SqlDbType.Bit).Value = includeStopped;
                return Fill(command);
            }
        }

        public static int SaveCauHinhSoTieuBan(
            CauHinhSoTieuBanDTO item, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_CAUHINH_STB_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDCauHinhSTB", SqlDbType.Int).Value = item.IDCauHinhSTB;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = item.IDLoai;
                command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = DbInt(item.IDNoiThucHien);
                command.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value = DbInt(item.IDKichThuocMau);
                command.Parameters.Add("@FormatSTB", SqlDbType.VarChar, 100).Value = item.FormatSTB.Trim();
                command.Parameters.Add("@LengSTB", SqlDbType.SmallInt).Value = item.LengSTB;
                command.Parameters.Add("@TrangThai", SqlDbType.SmallInt).Value = item.TrangThai;
                command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = DbText(item.GhiChu);
                EnsureOpen(connection);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static void DeleteCauHinhSoTieuBan(
            int idCauHinhSTB, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_CAUHINH_STB_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDCauHinhSTB", SqlDbType.Int).Value = idCauHinhSTB;
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static string GetManHinhNhapKetQua(int idLoai, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_GetManHinhNhapKQ", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = idLoai;
                EnsureOpen(connection);
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value
                    ? string.Empty
                    : Convert.ToString(value);
            }
        }

        public static DataTable GetDichVuPhanLoai(int idLoai, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_DICHVU_PHANLOAI_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = idLoai;
                return Fill(command);
            }
        }

        public static void SavePhanLoaiDichVu(
            int idLoai, IEnumerable<string> maDichVu, SqlConnection connection)
        {
            string[] codes = maDichVu
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            XElement root = new XElement("DichVus",
                codes.Select(code => new XElement("DichVu",
                    new XAttribute("Ma", code))));

            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_DICHVU_PHANLOAI_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = idLoai;
                command.Parameters.Add("@DanhSachMaDichVu", SqlDbType.Xml).Value =
                    root.ToString(SaveOptions.DisableFormatting);
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static void SaveServiceExecutionLocation(string code, int? locationId,
            SqlConnection connection)
        {
            using (var command = new SqlCommand("dbo.usp_GPB_DICHVU_NoiThucHien_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = code;
                command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = DbInt(locationId);
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static DataTable GetSoMax(SqlConnection connection)
        {
            const string sql = @"
SELECT sm.LoaiSo, sm.Nam, sm.Thang, sm.SoMax,
       COALESCE(l.TenLoai, sm.TenLoaiSo) AS TenLoaiSo,
       l.FormatSTB, l.LengSTB
FROM dbo.GPB_SOMAX sm
LEFT JOIN dbo.GPB_LOAI l ON l.IDLoai = sm.LoaiSo
ORDER BY sm.LoaiSo;";
            using (SqlCommand command = new SqlCommand(sql, connection))
                return Fill(command);
        }

        public static void SaveSoMax(SoMaxDTO item, SqlConnection connection)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WHERE LoaiSo = @LoaiSo)
    UPDATE dbo.GPB_SOMAX
    SET Nam = @Nam, Thang = @Thang, SoMax = @SoMax, TenLoaiSo = @TenLoaiSo
    WHERE LoaiSo = @LoaiSo;
ELSE
    INSERT dbo.GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
    VALUES (@LoaiSo, @Nam, @Thang, @SoMax, @TenLoaiSo);";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@LoaiSo", SqlDbType.SmallInt).Value = item.LoaiSo;
                command.Parameters.Add("@Nam", SqlDbType.SmallInt).Value = item.Nam;
                command.Parameters.Add("@Thang", SqlDbType.SmallInt).Value = item.Thang;
                command.Parameters.Add("@SoMax", SqlDbType.BigInt).Value = item.SoMax;
                command.Parameters.Add("@TenLoaiSo", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(item.TenLoaiSo) ? (object)DBNull.Value : item.TenLoaiSo.Trim();
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static void DeleteSoMax(short loaiSo, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "DELETE dbo.GPB_SOMAX WHERE LoaiSo = @LoaiSo;", connection))
            {
                command.Parameters.Add("@LoaiSo", SqlDbType.SmallInt).Value = loaiSo;
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        private static void AddLoaiParameters(SqlCommand command, LoaiDichVuDTO item)
        {
            command.Parameters.Add("@IDLoai", SqlDbType.Int).Value = item.IDLoai;
            command.Parameters.Add("@TenLoai", SqlDbType.NVarChar, 100).Value = item.TenLoai.Trim();
            command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = DbText(item.GhiChu);
            command.Parameters.Add("@MaSo", SqlDbType.VarChar, 50).Value = DbText(item.MaSo);
            command.Parameters.Add("@TrangThai", SqlDbType.SmallInt).Value = item.TrangThai;
            command.Parameters.Add("@LengSTB", SqlDbType.SmallInt).Value = item.LengSTB;
            command.Parameters.Add("@FormatSTB", SqlDbType.VarChar, 100).Value = item.FormatSTB.Trim();
            command.Parameters.Add("@TableKetQua", SqlDbType.VarChar, 128).Value = DbText(item.TableKetQua);
            command.Parameters.Add("@ManHinhNhapKQ", SqlDbType.VarChar, 50).Value = item.ManHinhNhapKQ.Trim();
        }

        private static object DbInt(int? value)
        {
            return value.HasValue && value.Value > 0 ? (object)value.Value : DBNull.Value;
        }

        private static object DbText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static DataTable Fill(SqlCommand command)
        {
            EnsureOpen(command.Connection);
            DataTable table = new DataTable();
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                adapter.Fill(table);
            return table;
        }

        private static void EnsureOpen(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }
    }
}
