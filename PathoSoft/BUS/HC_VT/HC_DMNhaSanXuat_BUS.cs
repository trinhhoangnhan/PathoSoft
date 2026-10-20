// BUS - DanhMucNhaSanXuat_BUS.cs
using System;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public class HC_DMNhaSanXuat_BUS
    {
        private readonly NhaSanXuat_DAO dao = new NhaSanXuat_DAO();

        public DataTable HC_GetDanhMucNSX_BUS(SqlConnection conpk)
        {
            try
            {
                return dao.HC_GetDanhMucNSX_DAO(conpk);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách nhà sản xuất: " + ex.Message);
            }
        }

        public bool HC_ThemNSX_BUS(HC_DMNhaSanXuat_DTO dto, SqlConnection conpk)
        {
            try
            {
                return dao.HC_ThemNSX_DAO(conpk, dto);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhà sản xuất: " + ex.Message);
            }
        }

        public bool HC_SuaNSX_BUS(SqlConnection conpk, HC_DMNhaSanXuat_DTO dto)
        {
            try
            {
                return dao.HC_SuaNSX_DAO(conpk, dto);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhà sản xuất: " + ex.Message);
            }
        }

        public bool HC_XoaNSX_BUS(string maNSX, SqlConnection conpk)
        {
            try
            {
                return dao.HC_XoaNSX_DAO(conpk, maNSX);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhà sản xuất: " + ex.Message);
            }
        }
    }
}