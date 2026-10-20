// BUS - DanhMucNhaCungCap_BUS.cs
using System;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp nghiệp vụ xử lý danh mục Nhà cung cấp
    /// </summary>
    public class HC_DMNhaCungCap_BUS
    {
        private readonly HC_DMhaCungCap_DAO dao = new HC_DMhaCungCap_DAO();

        public DataTable HC_GetDanhMucNCC_BUS(SqlConnection conpk)
        {
            try
            {
                return dao.HC_GetDanhMucNCC_DAO(conpk);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách nhà cung cấp: " + ex.Message);
            }
        }

        public bool HC_ThemNCC_BUS( HC_NhaCungCap_DTO dto, SqlConnection conpk)
        {
            try
            {
                return dao.HC_ThemNCC_DAO(conpk, dto);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhà cung cấp: " + ex.Message);
            }
        }

        public bool HC_SuaNCC_BUS(SqlConnection conpk, HC_NhaCungCap_DTO dto)
        {
            try
            {
                return dao.HC_SuaNCC_DAO(conpk, dto);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhà cung cấp: " + ex.Message);
            }
        }

        public bool HC_XoaNCC_BUS( string maNCC, SqlConnection conpk)
        {
            try
            {
                return dao.HC_XoaNCC_DAO(conpk, maNCC);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhà cung cấp: " + ex.Message);
            }
        }
    }
}
