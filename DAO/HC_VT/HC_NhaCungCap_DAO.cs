// DAO - NhaCungCap_DAO.cs
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    /// <summary>
    /// DAO cho danh mục Nhà cung cấp
    /// </summary>
    public class HC_DMhaCungCap_DAO
    {
        public DataTable HC_GetDanhMucNCC_DAO(SqlConnection conpk)
        {
            SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachNhaCungCap", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool HC_ThemNCC_DAO(SqlConnection conpk, HC_NhaCungCap_DTO dto)
        {
            SqlCommand cmd = new SqlCommand("USP_HC_ThemNhaCungCap", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNhaCungCap", dto.MaNhaCungCap);
            cmd.Parameters.AddWithValue("@TenNhaCungCap", dto.TenNhaCungCap);
            cmd.Parameters.AddWithValue("@DiaChi", dto.DiaChi ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SoDienThoai", dto.SoDienThoai ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", dto.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MaSoThue", dto.MaSoThue ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HC_SuaNCC_DAO(SqlConnection conpk, HC_NhaCungCap_DTO dto)
        {
            SqlCommand cmd = new SqlCommand("USP_HC_SuaNhaCungCap", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNhaCungCap", dto.MaNhaCungCap);
            cmd.Parameters.AddWithValue("@TenNhaCungCap", dto.TenNhaCungCap);
            cmd.Parameters.AddWithValue("@DiaChi", dto.DiaChi ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SoDienThoai", dto.SoDienThoai ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", dto.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@MaSoThue", dto.MaSoThue ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HC_XoaNCC_DAO(SqlConnection conpk, string maNCC)
        {
            SqlCommand cmd = new SqlCommand("USP_HC_XoaNhaCungCap", conpk);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaNhaCungCap", maNCC);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
