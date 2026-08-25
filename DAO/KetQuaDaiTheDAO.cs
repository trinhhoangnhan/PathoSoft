using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class KetQuaDaiTheDAO
    {
        public static DataTable GetForKetQuaGPB(string soTieuBan, SqlConnection con)
        {
            if (con == null) throw new ArgumentNullException(nameof(con));
            if (con.State != ConnectionState.Open) con.Open();
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_GetForKetQuaGPB", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoDaiThe", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(soTieuBan) ? (object)DBNull.Value : soTieuBan.Trim().ToUpper();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetImagesForKetQuaGPB(string soTieuBan, SqlConnection con)
        {
            if (con == null) throw new ArgumentNullException(nameof(con));
            if (con.State != ConnectionState.Open) con.Open();
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_GetImagesForKetQuaGPB", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoDaiThe", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(soTieuBan) ? (object)DBNull.Value : soTieuBan.Trim().ToUpper();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool LockAfterKetQuaGPB(string soDaiThe, string soTieuBanChinhThuc, string nguoiSua, SqlConnection con)
        {
            if (con == null) throw new ArgumentNullException(nameof(con));
            if (con.State != ConnectionState.Open) con.Open();
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_LockAfterKetQuaGPB", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoDaiThe", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(soDaiThe) ? (object)DBNull.Value : soDaiThe.Trim().ToUpper();
                cmd.Parameters.Add("@SoTieuBanChinhThuc", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(soTieuBanChinhThuc) ? (object)DBNull.Value : soTieuBanChinhThuc.Trim().ToUpper();
                cmd.Parameters.Add("@NguoiSua", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(nguoiSua) ? (object)DBNull.Value : nguoiSua;
                cmd.ExecuteNonQuery();
                return true;
            }
        }
    }
}
