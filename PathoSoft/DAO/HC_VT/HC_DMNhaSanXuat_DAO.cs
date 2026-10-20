// DAO - NhaSanXuat_DAO.cs
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class NhaSanXuat_DAO
    {
        public DataTable HC_GetDanhMucNSX_DAO(SqlConnection conpk)
        {
            SqlCommand cmd = new SqlCommand("USP_GPB_HCDM_NHASANXUAT_GET_ALL_BY_TRANGTHAI", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TrangThai", 0);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool HC_ThemNSX_DAO(SqlConnection conpk, HC_DMNhaSanXuat_DTO dto)
        {
            SqlCommand cmd = new SqlCommand("USP_GPB_HCDM_NHASANXUAT_INSERT", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TenNhaSanXuat", dto.TenNhaSanXuat);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(dto.DiaChi) ? (object)DBNull.Value : dto.DiaChi);
            cmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrWhiteSpace(dto.SoDienThoai) ? (object)DBNull.Value : dto.SoDienThoai);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(dto.Email) ? (object)DBNull.Value : dto.Email);
            cmd.Parameters.AddWithValue("@MaSoThue", string.IsNullOrWhiteSpace(dto.MaSoThue) ? (object)DBNull.Value : dto.MaSoThue);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    dto.MaNhaSanXuat = reader["MaNhaSanXuat"] == DBNull.Value
                        ? string.Empty
                        : reader["MaNhaSanXuat"].ToString();
                    return true;
                }
            }

            return false;
        }

        public bool HC_SuaNSX_DAO(SqlConnection conpk, HC_DMNhaSanXuat_DTO dto)
        {
            SqlCommand cmd = new SqlCommand("USP_GPB_HCDM_NHASANXUAT_UPDATE", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNhaSanXuat", dto.MaNhaSanXuat);
            cmd.Parameters.AddWithValue("@TenNhaSanXuat", dto.TenNhaSanXuat);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(dto.DiaChi) ? (object)DBNull.Value : dto.DiaChi);
            cmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrWhiteSpace(dto.SoDienThoai) ? (object)DBNull.Value : dto.SoDienThoai);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(dto.Email) ? (object)DBNull.Value : dto.Email);
            cmd.Parameters.AddWithValue("@MaSoThue", string.IsNullOrWhiteSpace(dto.MaSoThue) ? (object)DBNull.Value : dto.MaSoThue);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                return reader.Read();
            }
        }

        public bool HC_XoaNSX_DAO(SqlConnection conpk, string maNSX)
        {
            SqlCommand cmd = new SqlCommand("USP_GPB_HCDM_NHASANXUAT_DELETE", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNhaSanXuat", maNSX);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}