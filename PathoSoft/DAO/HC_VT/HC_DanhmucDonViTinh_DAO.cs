//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Data.SqlClient;
//using DTO;
//using System.Data;

//namespace DAO
//{
//    public class HC_DanhmucDonViTinh_DAO
//    {
//        // Lấy danh sách đơn vị tính
//        public DataTable GetDanhMucDonViTinh(SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "SELECT dvt.MA_DON_VI_TINH, dvt.TEN_DON_VI_TINH, dvt.MO_TA, dvt.CAP, dvt.MA_DON_VI_CHA, " +
//                             "dvt_cha.TEN_DON_VI_TINH AS TEN_DON_VI_CHA " +
//                             "FROM GPB_HCDM_DONVITINH dvt " +
//                             "LEFT JOIN GPB_HCDM_DONVITINH dvt_cha ON dvt.MA_DON_VI_CHA = dvt_cha.MA_DON_VI_TINH";
//                SqlDataAdapter da = new SqlDataAdapter(sql, conpk);
//                DataTable dt = new DataTable();
//                da.Fill(dt);
//                return dt;
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi lấy danh sách đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi lấy danh sách đơn vị tính: " + ex.Message);
//            }
//        }

//        public DataTable GetDanhMucDonViTinhTheoCap(int cap, SqlConnection conpk)
//        {
//            try
//            {                

//                string sql = "SELECT MA_DON_VI_TINH, TEN_DON_VI_TINH FROM GPB_HCDM_DONVITINH WHERE CAP = @Cap";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@Cap", cap);
//                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
//                    {
//                        DataTable dt = new DataTable();
//                        da.Fill(dt);
//                        return dt;
//                    }
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL lấy đơn vị tính theo cấp: " + ex.Message);
//            }
//        }

//        // Sinh mã đơn vị tính tự động (DVT001, DVT002, ...)
//        public string SinhMaDonViTinh(SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "SELECT MAX(MA_DON_VI_TINH) FROM GPB_HCDM_DONVITINH WHERE MA_DON_VI_TINH LIKE 'DVT[0-9][0-9][0-9]'";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    object result = cmd.ExecuteScalar();
//                    if (result == null || result == DBNull.Value)
//                    {
//                        return "DVT001";
//                    }
//                    string maxMaDVT = result.ToString();
//                    int number = int.Parse(maxMaDVT.Substring(3)) + 1; // Lấy số thứ tự và tăng lên 1
//                    return "DVT" + number.ToString("D3"); // Định dạng 3 chữ số
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi sinh mã đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi sinh mã đơn vị tính: " + ex.Message);
//            }
//        }

//        // Thêm đơn vị tính
//        public bool ThemDonViTinh(HC_DanhMucDonViTinh_DTO dvt, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "INSERT INTO GPB_HCDM_DONVITINH (MA_DON_VI_TINH, TEN_DON_VI_TINH, MO_TA, CAP, MA_DON_VI_CHA) " +
//                             "VALUES (@MaDVT, @TenDVT, @MoTa, @Cap, @MaDVTCha)";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaDVT", dvt.MaDonViTinh);
//                    cmd.Parameters.AddWithValue("@TenDVT", dvt.TenDonViTinh);
//                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(dvt.MoTa) ? (object)DBNull.Value : dvt.MoTa);
//                    cmd.Parameters.AddWithValue("@Cap", dvt.Cap);
//                    cmd.Parameters.AddWithValue("@MaDVTCha", string.IsNullOrEmpty(dvt.MaDonViCha) ? (object)DBNull.Value : dvt.MaDonViCha);
//                    return cmd.ExecuteNonQuery() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi thêm đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi thêm đơn vị tính: " + ex.Message);
//            }
//        }

//        // Sửa đơn vị tính
//        public bool SuaDonViTinh(HC_DanhMucDonViTinh_DTO dvt, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "UPDATE GPB_HCDM_DONVITINH SET TEN_DON_VI_TINH = @TenDVT, MO_TA = @MoTa, CAP = @Cap, MA_DON_VI_CHA = @MaDVTCha " +
//                             "WHERE MA_DON_VI_TINH = @MaDVT";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaDVT", dvt.MaDonViTinh);
//                    cmd.Parameters.AddWithValue("@TenDVT", dvt.TenDonViTinh);
//                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(dvt.MoTa) ? (object)DBNull.Value : dvt.MoTa);
//                    cmd.Parameters.AddWithValue("@Cap", dvt.Cap);
//                    cmd.Parameters.AddWithValue("@MaDVTCha", string.IsNullOrEmpty(dvt.MaDonViCha) ? (object)DBNull.Value : dvt.MaDonViCha);
//                    return cmd.ExecuteNonQuery() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi sửa đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi sửa đơn vị tính: " + ex.Message);
//            }
//        }

//        // Xóa đơn vị tính
//        public bool XoaDonViTinh(string maDVT, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "DELETE FROM GPB_HCDM_DONVITINH WHERE MA_DON_VI_TINH = @MaDVT";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaDVT", maDVT);
//                    return cmd.ExecuteNonQuery() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi xóa đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi xóa đơn vị tính: " + ex.Message);
//            }
//        }

//        // Kiểm tra vòng lặp đơn vị tính cha
//        public bool KiemTraVongLap(string maDVT, string maDVTCha, SqlConnection conpk)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(maDVTCha)) return false;
//                string sql = "WITH cte AS (" +
//                             "SELECT MA_DON_VI_TINH, MA_DON_VI_CHA FROM GPB_HCDM_DONVITINH WHERE MA_DON_VI_TINH = @MaDVTCha " +
//                             "UNION ALL " +
//                             "SELECT dvt.MA_DON_VI_TINH, dvt.MA_DON_VI_CHA FROM GPB_HCDM_DONVITINH dvt " +
//                             "INNER JOIN cte ON dvt.MA_DON_VI_TINH = cte.MA_DON_VI_CHA) " +
//                             "SELECT 1 FROM cte WHERE MA_DON_VI_TINH = @MaDVT";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaDVT", maDVT);
//                    cmd.Parameters.AddWithValue("@MaDVTCha", maDVTCha);
//                    object result = cmd.ExecuteScalar();
//                    return result != null;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi kiểm tra vòng lặp: " + ex.Message);
//            }
//        }

//        // Lấy danh sách đơn vị tính cha cho LookUpEdit
//        public DataTable GetDonViTinhCha(SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "SELECT MA_DON_VI_TINH, TEN_DON_VI_TINH FROM GPB_HCDM_DONVITINH WHERE CAP = 1";
//                SqlDataAdapter da = new SqlDataAdapter(sql, conpk);
//                DataTable dt = new DataTable();
//                da.Fill(dt);
//                return dt;
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi lấy danh sách đơn vị tính cha: " + ex.Message);
//            }
//        }

//        public DataTable GetTyLeQuyDoi( SqlConnection conpk)
//        {
//            try
//            {
//                string sql = @"SELECT t.MA_TY_LE, t.MA_DON_VI_CHA, dvt1.TEN_DON_VI_TINH AS TEN_DON_VI_CHA,
//                          t.MA_DON_VI_CON, dvt2.TEN_DON_VI_TINH AS TEN_DON_VI_CON, 
//                          t.TY_LE_QUY_DOI, t.MO_TA
//                          FROM GPB_HCDM_TYLEQUYDOI t
//                          INNER JOIN GPB_HCDM_DONVITINH dvt1 ON t.MA_DON_VI_CHA = dvt1.MA_DON_VI_TINH
//                          INNER JOIN GPB_HCDM_DONVITINH dvt2 ON t.MA_DON_VI_CON = dvt2.MA_DON_VI_TINH";
//                using (SqlDataAdapter da = new SqlDataAdapter(sql, conpk))
//                {
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);
//                    return dt;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi lấy danh sách tỷ lệ quy đổi: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi lấy danh sách tỷ lệ quy đổi: " + ex.Message);
//            }
//        }

//        // Sinh mã tỷ lệ tự động
//        public string SinhMaTyLe(SqlConnection conpk)
//        {
//            try
//            {
//                string prefix = "TL";
//                int maxAttempts = 1000;
//                for (int i = 1; i <= maxAttempts; i++)
//                {
//                    string newMaTyLe = prefix + i.ToString("D3");
//                    string sql = "SELECT COUNT(*) FROM GPB_HCDM_TYLEQUYDOI WHERE MA_TY_LE = @MaTyLe";
//                    using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                    {
//                        cmd.Parameters.AddWithValue("@MaTyLe", newMaTyLe);
//                        if ((int)cmd.ExecuteScalar() == 0)
//                            return newMaTyLe;
//                    }
//                }
//                throw new Exception("Không thể sinh mã tỷ lệ mới, đã đạt giới hạn.");
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi sinh mã tỷ lệ: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi sinh mã tỷ lệ: " + ex.Message);
//            }
//        }

//        // Thêm tỷ lệ quy đổi
//        public bool ThemTyLeQuyDoi(HC_TyLeQuyDoi_DTO tyLe, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = @"INSERT INTO GPB_HCDM_TYLEQUYDOI 
//                          (MA_TY_LE, MA_DON_VI_CHA, MA_DON_VI_CON, TY_LE_QUY_DOI, MO_TA)
//                          VALUES (@MaTyLe, @MaCha, @MaCon, @TyLe, @MoTa)";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaTyLe", tyLe.MaTyLe);
//                    cmd.Parameters.AddWithValue("@MaCha", tyLe.MaDonViCha);
//                    cmd.Parameters.AddWithValue("@MaCon", tyLe.MaDonViCon);
//                    cmd.Parameters.AddWithValue("@TyLe", tyLe.TyLeQuyDoi);
//                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(tyLe.MoTa) ? (object)DBNull.Value : tyLe.MoTa);
//                    return cmd.ExecuteNonQuery() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi thêm tỷ lệ quy đổi: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi thêm tỷ lệ quy đổi: " + ex.Message);
//            }
//        }

//        // Sửa tỷ lệ quy đổi
//        public bool SuaTyLeQuyDoi(HC_TyLeQuyDoi_DTO tyLe, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = @"UPDATE GPB_HCDM_TYLEQUYDOI 
//                          SET MA_DON_VI_CHA = @MaCha, MA_DON_VI_CON = @MaCon, 
//                              TY_LE_QUY_DOI = @TyLe, MO_TA = @MoTa
//                          WHERE MA_TY_LE = @MaTyLe";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaTyLe", tyLe.MaTyLe);
//                    cmd.Parameters.AddWithValue("@MaCha", tyLe.MaDonViCha);
//                    cmd.Parameters.AddWithValue("@MaCon", tyLe.MaDonViCon);
//                    cmd.Parameters.AddWithValue("@TyLe", tyLe.TyLeQuyDoi);
//                    cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(tyLe.MoTa) ? (object)DBNull.Value : tyLe.MoTa);
//                    return cmd.ExecuteNonQuery() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi sửa tỷ lệ quy đổi: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi sửa tỷ lệ quy đổi: " + ex.Message);
//            }
//        }

//        private HC_DanhmucDonViTinh_DAO dvtDAO;
//        // Xóa tỷ lệ quy đổi
//        public bool XoaTyLeQuyDoi(string maTyLe, SqlConnection conpk)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(maTyLe))
//                    throw new Exception("Mã tỷ lệ là bắt buộc.");

//                return dvtDAO.XoaTyLeQuyDoi(maTyLe, conpk);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi khi xóa tỷ lệ quy đổi: " + ex.Message);
//            }
//        }

//        // Kiểm tra tồn tại đơn vị tính
//        public bool KiemTraDonViTinhTonTai(string maDVT, SqlConnection conpk)
//        {
//            try
//            {
//                string sql = "SELECT COUNT(*) FROM GPB_HCDM_DONVITINH WHERE MA_DON_VI_TINH = @MaDVT";
//                using (SqlCommand cmd = new SqlCommand(sql, conpk))
//                {
//                    cmd.Parameters.AddWithValue("@MaDVT", maDVT);
//                    return (int)cmd.ExecuteScalar() > 0;
//                }
//            }
//            catch (SqlException ex)
//            {
//                throw new Exception("Lỗi SQL khi kiểm tra đơn vị tính: " + ex.Message);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Lỗi hệ thống khi kiểm tra đơn vị tính: " + ex.Message);
//            }
//        }
//    }
//}
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    /// <summary>
    /// Lớp DAO xử lý truy vấn dữ liệu cho danh mục đơn vị tính.
    /// </summary>
    public class HC_DanhMucDonViTinh_DAO
    {
        /// <summary>
        /// Lấy danh sách đơn vị tính theo cấp và trạng thái.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="capDonViTinh">Cấp đơn vị tính (1: Cấp 1, 2: Cấp nhỏ nhất, NULL: lấy tất cả)</param>
        /// <param name="trangThai">Trạng thái (0: Đang sử dụng, 1: Ngừng sử dụng, NULL: lấy tất cả)</param>
        /// <returns>DataTable chứa danh sách đơn vị tính</returns>
        public DataTable HC_GetDanhMucDonViTinhByCapAndTrangThai_DAO(SqlConnection conpk, int? capDonViTinh, int? trangThai)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_HC_DanhmucDonvitinh_GetByCapAndTrangThai", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CapDonViTinh", (object)capDonViTinh ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", (object)trangThai ?? DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đơn vị tính theo cấp và trạng thái: " + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Lấy danh sách đơn vị tính từ cơ sở dữ liệu.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="trangThai">Trạng thái lọc (NULL: lấy tất cả)</param>
        /// <returns>DataTable chứa danh sách đơn vị tính</returns>
        public DataTable HC_GetDanhMucDonViTinh_DAO(SqlConnection conpk, int? trangThai)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachDonViTinh", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                if (trangThai.HasValue)
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai.Value);
                else
                    cmd.Parameters.AddWithValue("@TrangThai", DBNull.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đơn vị tính: " + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Thêm mới đơn vị tính vào cơ sở dữ liệu.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="dto">Đối tượng DTO chứa thông tin đơn vị tính</param>
        public void HC_InsDMDonViTinh_DAO(SqlConnection conpk, HC_DanhMucDonViTinh_DTO dto)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_ThemDonViTinh", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonViTinh", dto.MaDonViTinh);
                cmd.Parameters.AddWithValue("@TenDonViTinh", dto.TenDonViTinh);
                cmd.Parameters.AddWithValue("@CapDonViTinh", dto.CapDonViTinh);
                cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
                cmd.Parameters.AddWithValue("@MoTa", (object)dto.MoTa ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm đơn vị tính: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật thông tin đơn vị tính trong cơ sở dữ liệu.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="dto">Đối tượng DTO chứa thông tin đơn vị tính</param>
        public void HC_UpdDMDonViTinh_DAO(SqlConnection conpk, HC_DanhMucDonViTinh_DTO dto)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_SuaDonViTinh", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonViTinh", dto.MaDonViTinh);
                cmd.Parameters.AddWithValue("@TenDonViTinh", dto.TenDonViTinh);
                cmd.Parameters.AddWithValue("@CapDonViTinh", dto.CapDonViTinh);
                cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
                cmd.Parameters.AddWithValue("@MoTa", (object)dto.MoTa ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật đơn vị tính: " + ex.Message);
            }
        }

        /// <summary>
        /// Chuyển trạng thái đơn vị tính sang ngừng sử dụng.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="maDonViTinh">Mã đơn vị tính</param>
        public void HC_DelDMDonViTinh_DAO(SqlConnection conpk, string maDonViTinh)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_XoaDonViTinh", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonViTinh", maDonViTinh);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa đơn vị tính: " + ex.Message);
            }
        }
    }
}