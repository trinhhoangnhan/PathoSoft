// Lớp DAO cho phiếu đặt hàng, xử lý truy vấn database
// artifact_id: new-artifact-dao-dondathang
// artifact_version_id: 1.0
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class HC_DonDatHang_DAO
    {
        // Lấy danh sách phiếu đặt hàng
        public DataTable GetDanhSachDonDatHang(SqlConnection con)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_GetDanhSachDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch
            {
                dt = null;
            }
            return dt;
        }

        // Tìm kiếm phiếu đặt hàng theo khoảng thời gian
        public DataTable TimKiemDonDatHang(SqlConnection con, DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_TimKiemDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch
            {
                dt = null;
            }
            return dt;
        }

        // Lấy chi tiết phiếu đặt hàng
        public DataTable GetChiTietDonDatHang(SqlConnection con, string maDonDatHang)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_GetChiTietDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch
            {
                dt = null;
            }
            return dt;
        }

        // Thêm phiếu đặt hàng
        public void InsDonDatHang(SqlConnection con, HC_DonDatHang_DTO donDatHang)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_ThemDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", donDatHang.MaDonDatHang);
                    cmd.Parameters.AddWithValue("@MaNhaCungCap", donDatHang.MaNhaCungCap);
                    cmd.Parameters.AddWithValue("@NgayDatHang", donDatHang.NgayDatHang);
                    cmd.Parameters.AddWithValue("@NgayGiaoHangDuKien", donDatHang.NgayGiaoHangDuKien ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NguoiTao", donDatHang.NguoiTao);
                    cmd.Parameters.AddWithValue("@NguoiDuyet", donDatHang.NguoiDuyet ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayDuyet", donDatHang.NgayDuyet ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TrangThai", donDatHang.TrangThai);
                    cmd.Parameters.AddWithValue("@TrangThaiThanhToan", donDatHang.TrangThaiThanhToan);
                    cmd.Parameters.AddWithValue("@MoTa", donDatHang.MoTa ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@GhiChu", donDatHang.GhiChu ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Thêm chi tiết phiếu đặt hàng
        public void InsDonDatHangCT(SqlConnection con, HC_DonDatHangCT_DTO chiTiet)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_ThemDonDatHangCT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", chiTiet.MaDonDatHang);
                    cmd.Parameters.AddWithValue("@MaHangHoa", chiTiet.MaHangHoa);
                    cmd.Parameters.AddWithValue("@MaPhieuDeXuat", chiTiet.MaPhieuDeXuat);
                    cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                    cmd.Parameters.AddWithValue("@DonGia", chiTiet.DonGia);
                    cmd.Parameters.AddWithValue("@ThanhTien", chiTiet.ThanhTien);
                    cmd.Parameters.AddWithValue("@TienThanhToan", chiTiet.TienThanhToan);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Xóa chi tiết phiếu đặt hàng
        public void DelDonDatHangCT(SqlConnection con, string maDonDatHang, string maHangHoa)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_XoaDonDatHangCT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    cmd.Parameters.AddWithValue("@MaHangHoa", maHangHoa);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Xóa phiếu đặt hàng
        public void XoaDonDatHang(SqlConnection con, string maDonDatHang)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_XoaDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Duyệt phiếu đặt hàng
        public void DuyetDonDatHang(SqlConnection con, string maDonDatHang, string nguoiDuyet)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_DuyetDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    cmd.Parameters.AddWithValue("@NguoiDuyet", nguoiDuyet);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Từ chối phiếu đặt hàng
        public void TuChoiDonDatHang(SqlConnection con, string maDonDatHang)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_TuChoiDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Hủy duyệt phiếu đặt hàng
        public void HuyDuyetDonDatHang(SqlConnection con, string maDonDatHang)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_HuyDuyetDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                throw;
            }
        }

        // Sinh mã phiếu đặt hàng
        public string SinhMaDonDatHang(SqlConnection con)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_HC_SinhMaDonDatHang", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    return (string)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}