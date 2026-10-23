// File: DAO/NhanMauBoSungDAO.cs
// Version: v2026.10.18.8
// Updated: 2026-10-18
// Changes: Read per-result-type cancellation counts through the existing GPB metadata stored procedure.

using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class NhanMauBoSungDAO
    {
        public static NhanMauBoSungDTO Get(string soTieuBan, int lanGPB)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_NhanMau_BoSung_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan;
                command.Parameters.Add("@LanGPB", SqlDbType.Int).Value = lanGPB;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return new NhanMauBoSungDTO();
                    return new NhanMauBoSungDTO
                    {
                        GhiChuNoiBo = Convert.ToString(reader["GhiChuNoiBo"]),
                        NguoiLayMau = Convert.ToString(reader["NguoiLayMau"]),
                        SoLanHuyKySoGPB = Convert.ToInt64(reader["SoLanHuyKySoGPB"]),
                        SoLanHuyKySoFNA = Convert.ToInt64(reader["SoLanHuyKySoFNA"]),
                        SoLanHuyKySoPAP = Convert.ToInt64(reader["SoLanHuyKySoPAP"]),
                        IDBacSiDocGPB = Convert.ToString(reader["IDBacSiDocGPB"]),
                        IDBacSiDuyetGPB = Convert.ToString(reader["IDBacSiDuyetGPB"]),
                        TenBacSiDocGPB = Convert.ToString(reader["TenBacSiDocGPB"]),
                        TenBacSiDuyetGPB = Convert.ToString(reader["TenBacSiDuyetGPB"]),
                        TenHienThiBacSiDocGPB = Convert.ToString(reader["TenHienThiBacSiDocGPB"])
                    };
                }
            }
        }

        public static DataTable GetDanhSach(DateTime from, DateTime toExclusive)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_NhanMau_Flags_V2", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@From", SqlDbType.DateTime).Value = from;
                command.Parameters.Add("@To", SqlDbType.DateTime).Value = toExclusive;
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Null preserves the note for older callers; empty string deliberately clears it.
        // The caller owns the connection and transaction; never open or close them here.
        public static void SaveGhiChuNoiBo(string soTieuBan, string note,
            SqlConnection connection, SqlTransaction transaction)
        {
            if (note == null) return;
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Chưa có số tiêu bản để lưu ghi chú nội bộ.");
            if (note.Length > 2000)
                throw new ArgumentException("Ghi chú nội bộ tối đa 2.000 ký tự.");
            if (transaction == null)
                throw new InvalidOperationException("Ghi chú nội bộ phải lưu cùng transaction hồ sơ/kết quả.");
            using (var command = new SqlCommand("dbo.usp_GPB_NhanMau_GhiChuNoiBo_Save", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan;
                command.Parameters.Add("@GhiChuNoiBo", SqlDbType.NVarChar, -1).Value = note;
                command.ExecuteNonQuery();
            }
        }
    }
}
