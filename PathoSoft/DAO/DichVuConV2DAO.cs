// File: DAO/DichVuConV2DAO.cs
// Version: v2026.10.18.3
// Updated: 2026-10-18
// Changes: Own V2 form connection lifetimes and load catalog/year data only through stored procedures.
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class DichVuConV2DAO
    {
        private static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString());
            try { connection.Open(); return connection; }
            catch { connection.Dispose(); throw; }
        }

        // The V2 configuration screens use these overloads; connection lifetime stays in DAO.
        public static DataSet GetCatalogData()
        {
            using (var connection = OpenConnection())
            {
                var data = new DataSet();
                try
                {
                    AddTable(data, "DichVuGoc", GetDichVuGoc(100, true, connection));
                    AddTable(data, "LoaiV2", GetLoai(true, connection));
                    AddTable(data, "DungDichCoDinh", GetThongTinSearchDAO.GetMDDungDichCD(connection));
                    AddTable(data, "NoiThucHien", DanhMucTiepNhanDAO.GetDanhSach(LoaiDanhMucTiepNhan.NoiThucHien, true, connection));
                    AddTable(data, "KichThuocMau", DanhMucTiepNhanDAO.GetDanhSach(LoaiDanhMucTiepNhan.KichThuocMau, true, connection));
                    AddTable(data, "HoaChatNhuom", Fill(Command("usp_GPB_DM_MARKER_Get_V2", connection)));
                    AddTable(data, "DichVuCon", GetDichVuCon(null, true, true, connection));
                    return data;
                }
                catch { data.Dispose(); throw; }
            }
        }
        private static void AddTable(DataSet data, string name, DataTable table)
        { table.TableName = name; data.Tables.Add(table); }
        public static DataTable GetLoai(bool stopped)
        { using (var connection = OpenConnection()) return GetLoai(stopped, connection); }
        public static int Save(DichVuConV2DTO item)
        { using (var connection = OpenConnection()) return Save(item, connection); }
        public static int SaveLoai(LoaiDichVuV2DTO item)
        { using (var connection = OpenConnection()) return SaveLoai(item, connection); }
        public static int GetNamHeThong()
        {
            using (var connection = OpenConnection())
            using (var command = Command("usp_GPB_HeThong_GetNam_V2", connection))
                return Convert.ToInt32(command.ExecuteScalar());
        }
        public static DataTable GetSoMax()
        { using (var connection = OpenConnection()) return GetSoMax(connection); }
        public static void SaveSoMax(SoMaxDTO item)
        { using (var connection = OpenConnection()) SaveSoMax(item, connection); }
        public static void DeleteSoMax(string series, short year)
        { using (var connection = OpenConnection()) DeleteSoMax(series, year, connection); }

        private static SqlCommand Command(string name, SqlConnection connection)
        {
            if (connection == null) throw new ArgumentNullException("connection");
            if (connection.State != ConnectionState.Open) connection.Open();
            return new SqlCommand("dbo." + name, connection) { CommandType = CommandType.StoredProcedure };
        }
        private static DataTable Fill(SqlCommand command)
        {
            using (command)
            using (var adapter = new SqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
        private static object Optional(int value) { return value > 0 ? (object)value : DBNull.Value; }
        public static DataTable GetDichVuGoc(int partner, bool stopped, SqlConnection connection)
        {
            var command = Command("usp_GPB_DICHVU_Goc_Get_V2", connection);
            command.Parameters.Add("@IDDoiTac", SqlDbType.Int).Value = partner;
            command.Parameters.Add("@BaoGomNgung", SqlDbType.Bit).Value = stopped;
            return Fill(command);
        }
        public static DataTable GetDichVuCon(string parent, bool stopped, bool configuration, SqlConnection connection)
        {
            var command = Command("usp_GPB_DICHVU_CON_Get_V2", connection);
            command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(parent) ? (object)DBNull.Value : parent.Trim();
            command.Parameters.Add("@BaoGomNgung", SqlDbType.Bit).Value = stopped;
            command.Parameters.Add("@ChoCauHinh", SqlDbType.Bit).Value = configuration;
            return Fill(command);
        }
        public static DataTable GetLoai(bool stopped, SqlConnection connection)
        {
            var command = Command("usp_GPB_LOAI_Get_V2", connection);
            command.Parameters.Add("@BaoGomNgung", SqlDbType.Bit).Value = stopped;
            return Fill(command);
        }
        public static int Save(DichVuConV2DTO item, SqlConnection connection)
        {
            using (var command = Command("usp_GPB_DICHVU_CON_Save_V2", connection))
            {
                command.Parameters.Add("@IDDichVuConV2", SqlDbType.Int).Value = item.IDDichVuConV2;
                command.Parameters.Add("@MaDichVuCon", SqlDbType.VarChar, 50).Value = item.MaDichVuCon.Trim();
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = item.DVuCode.Trim();
                command.Parameters.Add("@TenDVu", SqlDbType.NVarChar, 1000).Value = item.TenDVu.Trim();
                command.Parameters.Add("@TenDV_Short", SqlDbType.NVarChar, 1000).Value = item.TenDV_Short ?? string.Empty;
                command.Parameters.Add("@IDLoaiV2", SqlDbType.Int).Value = item.IDLoaiV2;
                command.Parameters.Add("@IDDDCoDinh", SqlDbType.Int).Value = Optional(item.IDDDCoDinh);
                command.Parameters.Add("@IDMarkerMacDinh", SqlDbType.NVarChar, 500).Value = item.IDMarkerMacDinh ?? string.Empty;
                command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = Optional(item.IDNoiThucHien);
                command.Parameters.Add("@IDKichThuocMauMacDinh", SqlDbType.Int).Value = Optional(item.IDKichThuocMauMacDinh);
                command.Parameters.Add("@NoiThucHienMoTa", SqlDbType.NVarChar, 250).Value = item.NoiThucHienMoTa ?? string.Empty;
                command.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = item.DonGia;
                command.Parameters.Add("@MacDinh", SqlDbType.Bit).Value = item.MacDinh;
                command.Parameters.Add("@ThuTu", SqlDbType.Int).Value = item.ThuTu;
                command.Parameters.Add("@Xoa", SqlDbType.Bit).Value = item.Xoa;
                command.Parameters.Add("@NguoiCapNhat", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
        public static int SaveLoai(LoaiDichVuV2DTO item, SqlConnection connection)
        {
            using (var command = Command("usp_GPB_LOAI_Save_V2", connection))
            {
                command.Parameters.Add("@IDLoaiV2", SqlDbType.Int).Value = item.IDLoaiV2;
                command.Parameters.Add("@MaLoai", SqlDbType.VarChar, 30).Value = item.MaLoai.Trim();
                command.Parameters.Add("@TenLoai", SqlDbType.NVarChar, 200).Value = item.TenLoai.Trim();
                command.Parameters.Add("@KyHieu", SqlDbType.VarChar, 10).Value = (item.KyHieu ?? string.Empty).Trim();
                command.Parameters.Add("@LengSTB", SqlDbType.SmallInt).Value = item.LengSTB;
                command.Parameters.Add("@ManHinhNhapKQ", SqlDbType.VarChar, 50).Value = item.ManHinhNhapKQ;
                command.Parameters.Add("@TrangThai", SqlDbType.SmallInt).Value = item.TrangThai;
                command.Parameters.Add("@NguoiCapNhat", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
        public static DataTable GetDuKien(int child, string parent, SqlConnection connection)
        {
            var command = Command("usp_GPB_STB_DuKien_V2", connection);
            command.Parameters.Add("@IDDichVuConV2", SqlDbType.Int).Value = child;
            command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = parent ?? string.Empty;
            return Fill(command);
        }
        public static DataTable GetNhanMau(string specimen, SqlConnection connection)
        {
            var command = Command("usp_GPB_NhanMau_DichVuCon_Get_V2", connection);
            command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = specimen ?? string.Empty;
            return Fill(command);
        }
        public static DataTable GetSoMax(SqlConnection connection) { return Fill(Command("usp_GPB_STB_SoMax_Get_V2", connection)); }
        public static DataTable GetSummary(SqlConnection connection) { return Fill(Command("usp_GPB_STB_Summary_V2", connection)); }
        public static void SaveSoMax(SoMaxDTO item, SqlConnection connection)
        {
            using (var command = Command("usp_GPB_STB_SoMax_Save_V2", connection))
            {
                command.Parameters.Add("@MaDaySo", SqlDbType.VarChar, 30).Value = item.MaDaySo;
                command.Parameters.Add("@Nam", SqlDbType.SmallInt).Value = item.Nam;
                command.Parameters.Add("@SoMax", SqlDbType.BigInt).Value = item.SoMax;
                command.Parameters.Add("@NguoiCapNhat", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }
        public static void DeleteSoMax(string series, short year, SqlConnection connection)
        {
            using (var command = Command("usp_GPB_STB_SoMax_Delete_V2", connection))
            {
                command.Parameters.Add("@MaDaySo", SqlDbType.VarChar, 30).Value = series;
                command.Parameters.Add("@Nam", SqlDbType.SmallInt).Value = year;
                command.Parameters.Add("@NguoiCapNhat", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }
    }
}
