using System.Data;
using System.Data.SqlClient;
using DAO;

namespace BUS
{
    public class KetQuaDaiTheBUS
    {
        public static DataTable GetForKetQuaGPB(string soTieuBan, SqlConnection con)
        {
            return KetQuaDaiTheDAO.GetForKetQuaGPB(soTieuBan, con);
        }

        public static DataTable GetImagesForKetQuaGPB(string soTieuBan, SqlConnection con)
        {
            return KetQuaDaiTheDAO.GetImagesForKetQuaGPB(soTieuBan, con);
        }

        public static bool LockAfterKetQuaGPB(string soDaiThe, string soTieuBanChinhThuc, string nguoiSua, SqlConnection con)
        {
            return KetQuaDaiTheDAO.LockAfterKetQuaGPB(soDaiThe, soTieuBanChinhThuc, nguoiSua, con);
        }
    }
}
