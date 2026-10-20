using System;
using System.Data;
using System.Data.SqlClient;
using DTO;
using DAO;

namespace BUS
{
    /// <summary>
    /// Lớp BUS xử lý logic nghiệp vụ cho danh mục hàng hóa
    /// Mục đích: Xử lý logic nghiệp vụ và gọi tầng DAO
    /// </summary>
    public class HC_DanhMucHangHoa_BUS
    {
        private HC_DanhMucHangHoa_DAO hangHoaDAO = new HC_DanhMucHangHoa_DAO();

        /// <summary>
        /// Lấy danh sách hàng hóa theo trạng thái
        /// </summary>
        public DataTable HC_GetDanhMucHangHoa_BUS(SqlConnection conpk, int trangThai)
        {
            try
            {
                return hangHoaDAO.HC_GetDanhMucHangHoa_DAO(conpk, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm mới hàng hóa
        /// </summary>
        public void HC_InsDanhMucHangHoa_BUS(SqlConnection conpk, HC_DanhMucHangHoa_DTO hangHoa)
        {
            try
            {
                // Kiểm tra mã hàng hóa có trùng không
                if (hangHoaDAO.HC_KiemTraTrungMaHangHoa_DAO(conpk, hangHoa.MaHangHoa))
                {
                    throw new Exception("Mã hàng hóa '" + hangHoa.MaHangHoa + "' đã tồn tại trong hệ thống.");
                }

                // Gọi DAO để thêm hàng hóa
                hangHoaDAO.HC_InsDanhMucHangHoa_DAO(conpk, hangHoa);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật hàng hóa
        /// </summary>
        public void HC_UpdDanhMucHangHoa_BUS(SqlConnection conpk, HC_DanhMucHangHoa_DTO hangHoa)
        {
            try
            {
                hangHoaDAO.HC_UpdDanhMucHangHoa_DAO(conpk, hangHoa);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa hàng hóa (chuyển trạng thái ngừng sử dụng)
        /// </summary>
        public void HC_DelDanhMucHangHoa_BUS(SqlConnection conpk, string maHangHoa)
        {
            try
            {
                hangHoaDAO.HC_DelDanhMucHangHoa_DAO(conpk, maHangHoa);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Sinh mã hàng hóa tự động
        /// </summary>
        public string HC_SinhMaHangHoa_BUS(SqlConnection conpk, int maPhanLoai)
        {
            try
            {
                return hangHoaDAO.HC_SinhMaHangHoa_DAO(conpk, maPhanLoai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sinh mã hàng hóa: " + ex.Message);
            }
        }
    }
}