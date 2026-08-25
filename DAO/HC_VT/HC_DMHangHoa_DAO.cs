using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    /// <summary>
    /// Lớp DAO xử lý truy vấn dữ liệu danh mục hàng hóa từ bảng GPB_HCDM_HANGHOA
    /// Mục đích: Thực hiện các thao tác truy vấn dữ liệu với cơ sở dữ liệu
    /// </summary>
    public class HC_DanhMucHangHoa_DAO
    {
        /// <summary>
        /// Lấy danh sách hàng hóa theo trạng thái
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="trangThai">Trạng thái (-1: Lấy tất cả, 0: Đang sử dụng, 1: Ngừng sử dụng)</param>
        /// <returns>DataTable chứa danh sách hàng hóa</returns>
        public DataTable HC_GetDanhMucHangHoa_DAO(SqlConnection conpk, int trangThai)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (trangThai >= 0)
                        cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    else
                        cmd.Parameters.AddWithValue("@TrangThai", DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách hàng hóa: " + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Thêm mới hàng hóa vào danh mục
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="hangHoa">Đối tượng DTO chứa thông tin hàng hóa</param>
        public void HC_InsDanhMucHangHoa_DAO(SqlConnection conpk, HC_DanhMucHangHoa_DTO hangHoa)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_ThemHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHangHoa", hangHoa.MaHangHoa);
                    cmd.Parameters.AddWithValue("@TenHangHoa", hangHoa.TenHangHoa);
                    cmd.Parameters.AddWithValue("@TenKhac", string.IsNullOrEmpty(hangHoa.TenKhac) ? (object)DBNull.Value : hangHoa.TenKhac);
                    cmd.Parameters.AddWithValue("@MaDonViTinh", hangHoa.MaDonViTinh);
                    cmd.Parameters.AddWithValue("@MaDonViTinhNhoNhat", string.IsNullOrEmpty(hangHoa.MaDonViTinhNhoNhat) ? (object)DBNull.Value : hangHoa.MaDonViTinhNhoNhat);
                    cmd.Parameters.AddWithValue("@PhanLoaiHangHoa", hangHoa.PhanLoaiHangHoa);
                    cmd.Parameters.AddWithValue("@MaNhaSanXuat", hangHoa.MaNhaSanXuat);
                    cmd.Parameters.AddWithValue("@MaNhaCungCap", hangHoa.MaNhaCungCap);
                    cmd.Parameters.AddWithValue("@ViTriLuuKho", string.IsNullOrEmpty(hangHoa.ViTriLuuKho) ? (object)DBNull.Value : hangHoa.ViTriLuuKho);
                    cmd.Parameters.AddWithValue("@TrangThai", hangHoa.TrangThai);
                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(hangHoa.MoTa) ? (object)DBNull.Value : hangHoa.MoTa);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật thông tin hàng hóa
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="hangHoa">Đối tượng DTO chứa thông tin hàng hóa cần cập nhật</param>
        public void HC_UpdDanhMucHangHoa_DAO(SqlConnection conpk, HC_DanhMucHangHoa_DTO hangHoa)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_SuaHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHangHoa", hangHoa.MaHangHoa);
                    cmd.Parameters.AddWithValue("@TenHangHoa", hangHoa.TenHangHoa);
                    cmd.Parameters.AddWithValue("@TenKhac", string.IsNullOrEmpty(hangHoa.TenKhac) ? (object)DBNull.Value : hangHoa.TenKhac);
                    cmd.Parameters.AddWithValue("@MaDonViTinh", hangHoa.MaDonViTinh);
                    cmd.Parameters.AddWithValue("@MaDonViTinhNhoNhat", string.IsNullOrEmpty(hangHoa.MaDonViTinhNhoNhat) ? (object)DBNull.Value : hangHoa.MaDonViTinhNhoNhat);
                    cmd.Parameters.AddWithValue("@PhanLoaiHangHoa", hangHoa.PhanLoaiHangHoa);
                    cmd.Parameters.AddWithValue("@MaNhaSanXuat", hangHoa.MaNhaSanXuat);
                    cmd.Parameters.AddWithValue("@MaNhaCungCap", hangHoa.MaNhaCungCap);
                    cmd.Parameters.AddWithValue("@ViTriLuuKho", string.IsNullOrEmpty(hangHoa.ViTriLuuKho) ? (object)DBNull.Value : hangHoa.ViTriLuuKho);
                    cmd.Parameters.AddWithValue("@TrangThai", hangHoa.TrangThai);
                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(hangHoa.MoTa) ? (object)DBNull.Value : hangHoa.MoTa);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa hàng hóa (chuyển trạng thái sang ngừng sử dụng)
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="maHangHoa">Mã hàng hóa cần xóa</param>
        public void HC_DelDanhMucHangHoa_DAO(SqlConnection conpk, string maHangHoa)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_XoaHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHangHoa", maHangHoa);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Sinh mã hàng hóa tự động
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="maPhanLoai">Mã phân loại hàng hóa</param>
        /// <returns>Mã hàng hóa mới</returns>
        public string HC_SinhMaHangHoa_DAO(SqlConnection conpk, int maPhanLoai)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_SinhMaHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhanLoai", maPhanLoai);
                    SqlParameter outputParam = new SqlParameter("@MaHangHoa", SqlDbType.NVarChar, 50)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);
                    cmd.ExecuteNonQuery();
                    return outputParam.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sinh mã hàng hóa: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiểm tra mã hàng hóa đã tồn tại
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="maHangHoa">Mã hàng hóa cần kiểm tra</param>
        /// <returns>True nếu mã đã tồn tại, False nếu chưa</returns>
        public bool HC_KiemTraTrungMaHangHoa_DAO(SqlConnection conpk, string maHangHoa)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_KiemTraTrungMaHangHoa", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHangHoa", maHangHoa);
                    SqlParameter outputParam = new SqlParameter("@Result", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);
                    cmd.ExecuteNonQuery();
                    return Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra mã hàng hóa: " + ex.Message);
            }
        }
    }
}