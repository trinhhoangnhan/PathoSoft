using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public static class TimKiemKQTiepNhanDAO
    {
        public static DataTable TimKiem(TimKiemKQTiepNhanDTO dieuKien, SqlConnection connection)
        {
            if (dieuKien == null)
                throw new ArgumentNullException("dieuKien");
            if (connection == null)
                throw new ArgumentNullException("connection");

            DataTable table = new DataTable("KetQuaTimKiem");

            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_TimKiemKetQuaTiepNhan", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;

                command.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 250).Value = DbValue(dieuKien.TuKhoa);
                command.Parameters.Add("@KetQua", SqlDbType.NVarChar, 1000).Value = DbValue(dieuKien.KetQua);
                command.Parameters.Add("@TenBenhNhan", SqlDbType.NVarChar, 250).Value = DbValue(dieuKien.TenBenhNhan);
                command.Parameters.Add("@ChanDoan", SqlDbType.NVarChar, 1000).Value = DbValue(dieuKien.ChanDoan);
                command.Parameters.Add("@IDDViGuiMau", SqlDbType.VarChar, 20).Value = DbValue(dieuKien.IDDViGuiMau);
                command.Parameters.Add("@IDDoiTac", SqlDbType.Int).Value = dieuKien.IDDoiTac.HasValue
                    ? (object)dieuKien.IDDoiTac.Value
                    : DBNull.Value;
                command.Parameters.Add("@TuNgay", SqlDbType.Date).Value = dieuKien.TuNgay.HasValue
                    ? (object)dieuKien.TuNgay.Value.Date
                    : DBNull.Value;
                command.Parameters.Add("@DenNgay", SqlDbType.Date).Value = dieuKien.DenNgay.HasValue
                    ? (object)dieuKien.DenNgay.Value.Date
                    : DBNull.Value;

                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        private static object DbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
    }
}
