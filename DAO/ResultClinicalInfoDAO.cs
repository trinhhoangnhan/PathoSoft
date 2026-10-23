// v2026.10.22.7 - SQL có tham số; tham gia transaction của kết quả/nhận mẫu.
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class ResultClinicalInfoDAO
    {
        public static ResultClinicalInfoDTO Get(string specimen, string type, int lan, SqlConnection connection)
        {
            using (var command = new SqlCommand("dbo.usp_GPB_ResultClinicalInfo_Get", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddKey(command, specimen, type, lan);
                if (connection.State != ConnectionState.Open) connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return new ResultClinicalInfoDTO();
                    return new ResultClinicalInfoDTO
                    {
                        MaQuyTrinh = Convert.ToString(reader["MaQuyTrinh"]),
                        IDBacSiPhauTich = Convert.ToString(reader["IDBacSiPhauTich"]),
                        IDKTVPhauTich = Convert.ToString(reader["IDKTVPhauTich"]),
                        TenBacSiPhauTich = Convert.ToString(reader["TenBacSiPhauTich"]),
                        TenKTVPhauTich = Convert.ToString(reader["TenKTVPhauTich"]),
                        TenDichVuHIS = Convert.ToString(reader["TenDichVuHIS"]),
                        ViTriLayMau = Convert.ToString(reader["ViTriLayMau"])
                    };
                }
            }
        }

        public static void GuardUnsigned(string specimen, string type, int lan,
            SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = new SqlCommand("dbo.usp_GPB_ResultClinicalInfo_Guard", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddKey(command, specimen, type, lan);
                command.ExecuteNonQuery();
            }
        }

        public static void Save(string specimen, string type, int lan, ResultClinicalInfoDTO info,
            SqlConnection connection, SqlTransaction transaction)
        {
            if (info == null) return;
            if (transaction == null) throw new InvalidOperationException("Metadata phải lưu cùng transaction kết quả.");
            using (var command = new SqlCommand("dbo.usp_GPB_ResultClinicalInfo_Save", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddKey(command, specimen, type, lan);
                command.Parameters.Add("@MaQuyTrinh", SqlDbType.NVarChar, 100).Value = info.MaQuyTrinh ?? string.Empty;
                command.Parameters.Add("@IDBacSiPhauTich", SqlDbType.VarChar, 100).Value = info.IDBacSiPhauTich ?? string.Empty;
                command.Parameters.Add("@IDKTVPhauTich", SqlDbType.VarChar, 100).Value = info.IDKTVPhauTich ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        public static void SaveNguoiLayMau(string specimen, string value,
            SqlConnection connection, SqlTransaction transaction)
        {
            if (value == null) return;
            if (value.Length > 500) throw new ArgumentException("Người lấy mẫu tối đa 500 ký tự.");
            if (transaction == null) throw new InvalidOperationException("Người lấy mẫu phải lưu cùng transaction nhận mẫu.");
            using (var command = new SqlCommand("dbo.usp_GPB_NhanMau_NguoiLayMau_Save", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = specimen;
                command.Parameters.Add("@NguoiLayMau", SqlDbType.NVarChar, 500).Value = value.Trim();
                command.ExecuteNonQuery();
            }
        }

        private static void AddKey(SqlCommand command, string specimen, string type, int lan)
        {
            command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = specimen ?? string.Empty;
            command.Parameters.Add("@LoaiKetQua", SqlDbType.VarChar, 3).Value = type;
            command.Parameters.Add("@Lan", SqlDbType.Int).Value = lan;
        }
    }
}
