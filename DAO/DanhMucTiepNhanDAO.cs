using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public static class DanhMucTiepNhanDAO
    {
        public static DataTable GetDanhSach(LoaiDanhMucTiepNhan loai, bool baoGomNgung,
            SqlConnection connection)
        {
            string procedureName = loai == LoaiDanhMucTiepNhan.NoiThucHien
                ? "usp_GPB_DM_NOITHUCHIEN_Get"
                : "usp_GPB_DM_KICHTHUOCMAU_Get";

            using (SqlCommand command = new SqlCommand(procedureName, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BaoGomNgung", SqlDbType.Bit).Value = baoGomNgung;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Save(LoaiDanhMucTiepNhan loai, DanhMucTiepNhanDTO dto,
            SqlConnection connection)
        {
            string procedureName = loai == LoaiDanhMucTiepNhan.NoiThucHien
                ? "usp_GPB_DM_NOITHUCHIEN_Save"
                : "usp_GPB_DM_KICHTHUOCMAU_Save";

            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ID", SqlDbType.Int).Value = dto.ID;
                command.Parameters.Add("@Ma", SqlDbType.VarChar, 30).Value = dto.Ma;
                command.Parameters.Add("@Ten", SqlDbType.NVarChar, 250).Value = dto.Ten;
                command.Parameters.Add("@TrangThai", SqlDbType.SmallInt).Value = dto.TrangThai;
                command.Parameters.Add("@MacDinh", SqlDbType.Bit).Value = dto.MacDinh;

                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        public static bool Delete(LoaiDanhMucTiepNhan loai, int id, SqlConnection connection)
        {
            string procedureName = loai == LoaiDanhMucTiepNhan.NoiThucHien
                ? "usp_GPB_DM_NOITHUCHIEN_Delete"
                : "usp_GPB_DM_KICHTHUOCMAU_Delete";

            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                object result = command.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
            }
        }

        public static DataTable GetNhanVienNhanMau(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "usp_GPB_NHANVIEN_GPB_GetDangSuDung", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
