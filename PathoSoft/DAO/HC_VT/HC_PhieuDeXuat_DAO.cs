using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    // Lớp DAO xử lý truy vấn dữ liệu phiếu đề xuất
    public class HC_PhieuDeXuat_DAO
    {
        // Lấy danh sách phiếu đề xuất
        public DataTable HC_GetDanhSachPhieuDeXuat_DAO(SqlConnection conpk, int trangThai)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TrangThai", trangThai == -1 ? (object)DBNull.Value : trangThai);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách phiếu đề xuất: " + ex.Message);
            }
        }

        // Lấy chi tiết phiếu đề xuất
        public DataTable HC_GetChiTietPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_LayChiTietPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chi tiết phiếu đề xuất: " + ex.Message);
            }
        }

        // Thêm phiếu đề xuất
        public void HC_InsPhieuDeXuat_DAO(SqlConnection conpk, HC_PhieuDeXuat_DTO phieu)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", phieu.MaPhieuDeXuat);
                cmd.Parameters.AddWithValue("@NguoiDeXuat", phieu.NguoiDeXuat);
                cmd.Parameters.AddWithValue("@ThoiGianDeXuat", phieu.ThoiGianDeXuat);
                cmd.Parameters.AddWithValue("@ThoiGianNhanHang", phieu.ThoiGianNhanHang != null ? (object)phieu.ThoiGianNhanHang : DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(phieu.MoTa) ? (object)DBNull.Value : phieu.MoTa);
                cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(phieu.GhiChu) ? (object)DBNull.Value : phieu.GhiChu);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm phiếu đề xuất: " + ex.Message);
            }
        }

        // Thêm phiếu đề xuất, sinh mã tự động và trả về mã phiếu
        public string HC_InsPhieuDeXuat_Auto_DAO(SqlConnection conpk, HC_PhieuDeXuat_DTO phieu)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDeXuat_Auto", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NguoiDeXuat", phieu.NguoiDeXuat);
                cmd.Parameters.AddWithValue("@ThoiGianDeXuat", phieu.ThoiGianDeXuat);
                cmd.Parameters.AddWithValue("@ThoiGianNhanHang", phieu.ThoiGianNhanHang != null ? (object)phieu.ThoiGianNhanHang : DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(phieu.MoTa) ? (object)DBNull.Value : phieu.MoTa);
                cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(phieu.GhiChu) ? (object)DBNull.Value : phieu.GhiChu);
                SqlParameter param = new SqlParameter("@MaPhieuDeXuat", SqlDbType.NVarChar, 50);
                param.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(param);
                cmd.ExecuteNonQuery();
                // Có thể lấy từ output hoặc từ SELECT trả về
                string maPhieu = param.Value != null ? param.Value.ToString() : string.Empty;
                if (string.IsNullOrEmpty(maPhieu))
                {
                    // Nếu output không có, lấy từ SELECT
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0 && dt.Columns.Contains("MaPhieuDeXuat"))
                            maPhieu = dt.Rows[0]["MaPhieuDeXuat"].ToString();
                    }
                }
                return maPhieu;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm phiếu đề xuất (auto): " + ex.Message);
            }
        }

        // Thêm chi tiết phiếu đề xuất
        public void HC_InsPhieuDeXuatCT_DAO(SqlConnection conpk, HC_PhieuDeXuatCT_DTO chiTiet)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDeXuatCT", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", chiTiet.MaPhieuDeXuat);
                cmd.Parameters.AddWithValue("@MaHangHoa", chiTiet.MaHangHoa);
                cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm chi tiết phiếu đề xuất: " + ex.Message);
            }
        }

        // Xóa phiếu đề xuất
        public void HC_DelPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_XoaPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa phiếu đề xuất: " + ex.Message);
            }
        }

        // Xóa chi tiết phiếu đề xuất
        public void HC_DelPhieuDeXuatCT_DAO(SqlConnection conpk, string maPhieuDeXuat, string maHangHoa)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_XoaPhieuDeXuatCT", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@MaHangHoa", maHangHoa);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa chi tiết phiếu đề xuất: " + ex.Message);
            }
        }

        // Chuyển duyệt phiếu đề xuất
        public void HC_ChuyenDuyetPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat, string nguoiDuyet)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_ChuyenDuyetPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@NguoiDuyet", nguoiDuyet);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi chuyển duyệt phiếu đề xuất: " + ex.Message);
            }
        }

        // Duyệt phiếu đề xuất
        public void HC_DuyetPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat, string nguoiDuyet)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_DuyetPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@NguoiDuyet", nguoiDuyet);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi duyệt phiếu đề xuất: " + ex.Message);
            }
        }

        // Hủy chuyển duyệt phiếu đề xuất
        public void HC_HuyChuyenDuyetPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_HuyChuyenDuyetPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi hủy chuyển duyệt phiếu đề xuất: " + ex.Message);
            }
        }

        // Hủy duyệt phiếu đề xuất
        public void HC_HuyDuyetPhieuDeXuat_DAO(SqlConnection conpk, string maPhieuDeXuat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_HuyDuyetPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi hủy duyệt phiếu đề xuất: " + ex.Message);
            }
        }

        // Sinh mã phiếu đề xuất
        public string HC_SinhMaPhieuDeXuat_DAO(SqlConnection conpk)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("USP_HC_SinhMaPhieuDeXuat", conpk);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter param = new SqlParameter("@MaPhieuDeXuat", SqlDbType.NVarChar, 50);
                param.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(param);
                cmd.ExecuteNonQuery();
                return cmd.Parameters["@MaPhieuDeXuat"].Value.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sinh mã phiếu đề xuất: " + ex.Message);
            }
        }
    }
}