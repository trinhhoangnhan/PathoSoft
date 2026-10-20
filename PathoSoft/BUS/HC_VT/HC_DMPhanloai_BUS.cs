using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>
    /// BUS xử lý logic danh mục phân loại hàng hóa
    /// </summary>
    public class HC_DMPhanLoai_BUS
    {
        private DanhMucPhanLoai_DAO dao = new DanhMucPhanLoai_DAO();

        public DataTable HC_GetDanhMucPhanLoai_BUS(SqlConnection conpk)
        {
            return dao.HC_GetDanhMucPhanLoai_DAO(conpk);
        }

        public bool HC_ThemPhanLoai_BUS(SqlConnection conpk, DanhMucPhanLoai_DTO dto)
        {
            return dao.HC_ThemPhanLoai_DAO(conpk, dto);
        }

        public bool HC_SuaPhanLoai_BUS(SqlConnection conpk, DanhMucPhanLoai_DTO dto)
        {
            return dao.HC_SuaPhanLoai_DAO(conpk, dto);
        }

        public bool HC_XoaPhanLoai_BUS(SqlConnection conpk, int maPhanLoai)
        {
            return dao.HC_XoaPhanLoai_DAO(conpk, maPhanLoai);
        }

        public bool HC_CapNhatTrangThaiPhanLoai_BUS(SqlConnection conpk, int maPhanLoai, int trangThai)
        {
            return dao.HC_CapNhatTrangThaiPhanLoai_DAO(conpk, maPhanLoai, trangThai);
        }
    }
}
