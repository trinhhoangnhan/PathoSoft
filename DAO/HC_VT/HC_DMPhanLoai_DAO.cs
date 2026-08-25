using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    /// <summary>
    /// DAO cho danh mục phân loại hàng hóa
    /// </summary>
    public class DanhMucPhanLoai_DAO
    {
        public DataTable HC_GetDanhMucPhanLoai_DAO(SqlConnection conpk)
        {
            string sql = "SELECT MaPhanLoai, TenPhanLoai, MaPrefix, TrangThai FROM GPB_HCDM_PHANLOAI";
            SqlDataAdapter da = new SqlDataAdapter(sql, conpk);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool HC_ThemPhanLoai_DAO(SqlConnection conpk, DanhMucPhanLoai_DTO dto)
        {
            string sql = "INSERT INTO GPB_HCDM_PHANLOAI (MaPhanLoai, TenPhanLoai, MaPrefix, TrangThai) " +
                         "VALUES (@MaPhanLoai, @TenPhanLoai, @MaPrefix, @TrangThai)";
            SqlCommand cmd = new SqlCommand(sql, conpk);
            cmd.Parameters.AddWithValue("@MaPhanLoai", dto.MaPhanLoai);
            cmd.Parameters.AddWithValue("@TenPhanLoai", dto.TenPhanLoai);
            cmd.Parameters.AddWithValue("@MaPrefix", dto.MaPrefix);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HC_SuaPhanLoai_DAO(SqlConnection conpk, DanhMucPhanLoai_DTO dto)
        {
            string sql = "UPDATE GPB_HCDM_PHANLOAI SET TenPhanLoai = @TenPhanLoai, MaPrefix = @MaPrefix, TrangThai = @TrangThai " +
                         "WHERE MaPhanLoai = @MaPhanLoai";
            SqlCommand cmd = new SqlCommand(sql, conpk);
            cmd.Parameters.AddWithValue("@MaPhanLoai", dto.MaPhanLoai);
            cmd.Parameters.AddWithValue("@TenPhanLoai", dto.TenPhanLoai);
            cmd.Parameters.AddWithValue("@MaPrefix", dto.MaPrefix);
            cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HC_XoaPhanLoai_DAO(SqlConnection conpk, int maPhanLoai)
        {
            string sql = "DELETE FROM GPB_HCDM_PHANLOAI WHERE MaPhanLoai = @MaPhanLoai";
            SqlCommand cmd = new SqlCommand(sql, conpk);
            cmd.Parameters.AddWithValue("@MaPhanLoai", maPhanLoai);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HC_CapNhatTrangThaiPhanLoai_DAO(SqlConnection conpk, int maPhanLoai, int trangThai)
        {
            string sql = "UPDATE GPB_HCDM_PHANLOAI SET TrangThai = @TrangThai WHERE MaPhanLoai = @MaPhanLoai";
            SqlCommand cmd = new SqlCommand(sql, conpk);
            cmd.Parameters.AddWithValue("@MaPhanLoai", maPhanLoai);
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
