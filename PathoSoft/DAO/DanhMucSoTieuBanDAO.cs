// File: DAO/DanhMucSoTieuBanDAO.cs
// Version: v2026.10.16.32
// Updated: 2026-10-16
// Changes: Synchronize annual numbering preview/counter DAO dependencies with the reissued BUS API.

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
                command.Parameters.Add("@MaDaySo", SqlDbType.VarChar, 50).Value = DbText(item.MaDaySo);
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

        public static int GetNamHeThong(SqlConnection connection)
        {
            EnsureOpen(connection);
            using (SqlCommand command = new SqlCommand("SELECT YEAR(GETDATE());", connection))
                return Convert.ToInt32(command.ExecuteScalar());
        }

        public static DataTable GetDaySo(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_STB_DaySo_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                return Fill(command);
            }
        }

        public static DataTable GetSoTieuBanDuKien(string dichVu, int noiThucHien,
            int kichThuocMau, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_STB_DuKien", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 100).Value = dichVu ?? string.Empty;
                command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = DbInt(noiThucHien);
                command.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value = DbInt(kichThuocMau);
                return Fill(command);
            }
        }

        public static DataTable GetSoMax(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_STB_SoMax_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                return Fill(command);
            }
        }

        public static void SaveSoMax(SoMaxDTO item, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_STB_SoMax_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@MaDaySo", SqlDbType.VarChar, 50).Value = item.MaDaySo;
                command.Parameters.Add("@Nam", SqlDbType.SmallInt).Value = item.Nam;
                command.Parameters.Add("@SoMax", SqlDbType.BigInt).Value = item.SoMax;
                command.Parameters.Add("@TenDaySo", SqlDbType.NVarChar, 200).Value = DbText(item.TenLoaiSo);
                command.Parameters.Add("@NguoiCapNhat", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                EnsureOpen(connection);
                command.ExecuteNonQuery();
            }
        }

        public static void DeleteSoMax(string maDaySo, short nam, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_STB_SoMax_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@MaDaySo", SqlDbType.VarChar, 50).Value = maDaySo;
                command.Parameters.Add("@Nam", SqlDbType.SmallInt).Value = nam;
                command.Parameters.Add("@NguoiThucHien", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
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
