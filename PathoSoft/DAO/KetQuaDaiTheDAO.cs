// File: DAO/KetQuaDaiTheDAO.cs
// Version: v2026.10.18.2
// Updated: 2026-10-18
// Changes: Read the same saved gross case and selected image slots as gross entry, including locked cases.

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
            // Read the same saved header/detail/images as the gross-entry screen, including locked cases.
            using (DataSet data = MieuTaDaiTheDAO.GetBySoTieuBan(
                (soTieuBan ?? string.Empty).Trim().ToUpperInvariant(), con))
            {
                return data.Tables.Count == 0 ? new DataTable() : data.Tables[0].Copy();
            }
        }

        public static DataTable GetImagesForKetQuaGPB(string soTieuBan, SqlConnection con)
        {
            // Fixed image slots and text must refer to the same MoTaDaiTheID.
            return GetForKetQuaGPB(soTieuBan, con);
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
