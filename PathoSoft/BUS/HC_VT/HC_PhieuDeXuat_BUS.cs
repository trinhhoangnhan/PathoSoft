// Artifact ID: HC_PhieuDeXuat_BUS
// Artifact Version ID: 1.0.2

// Lớp: HC_PhieuDeXuat_BUS
// Mô tả: Lớp này chứa các phương thức nghiệp vụ để quản lý phiếu đề xuất mua hàng.
// Bao gồm các thao tác thêm, sửa, xóa phiếu đề xuất và chi tiết phiếu đề xuất.
// Tương tác với cơ sở dữ liệu thông qua stored procedure.
// Phụ thuộc: DTO (HC_PhieuDeXuat_DTO, HC_PhieuDeXuatCT_DTO), SqlConnection.

using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace BUS
{
    public class HC_PhieuDeXuat_BUS
    {
        // Phương thức: HC_GetDanhSachPhieuDeXuat_BUS
        // Mô tả: Lấy danh sách phiếu đề xuất từ cơ sở dữ liệu bằng stored procedure USP_HC_LayDanhSachPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, trangThai - Trạng thái phiếu (mặc định -1 để lấy tất cả).
        // Trả về: DataTable chứa danh sách phiếu.
        public DataTable HC_GetDanhSachPhieuDeXuat_BUS(SqlConnection conn, int trangThai = -1)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("USP_HC_LayDanhSachPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Phương thức: HC_TimKiemPhieuDeXuat_BUS
        // Mô tả: Tìm kiếm phiếu đề xuất theo khoảng thời gian bằng stored procedure USP_HC_TimKiemPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, tuNgay - Ngày bắt đầu, denNgay - Ngày kết thúc.
        // Trả về: DataTable chứa danh sách phiếu tìm được.
        public DataTable HC_TimKiemPhieuDeXuat_BUS(SqlConnection conn, DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("USP_HC_TimKiemPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Phương thức: HC_GetChiTietPhieuDeXuat_BUS
        // Mô tả: Lấy chi tiết phiếu đề xuất bằng stored procedure USP_HC_LayChiTietPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, maPhieuDeXuat - Mã phiếu đề xuất.
        // Trả về: DataTable chứa chi tiết phiếu.
        public DataTable HC_GetChiTietPhieuDeXuat_BUS(SqlConnection conn, string maPhieuDeXuat)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("USP_HC_LayChiTietPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Phương thức: HC_SinhMaPhieuDeXuat_BUS
        // Mô tả: Sinh mã phiếu đề xuất tự động bằng stored procedure USP_HC_SinhMaPhieuDeXuat.
        // Tham số: conn - Kết nối SQL.
        // Trả về: Mã phiếu đề xuất mới sinh.
        public string HC_SinhMaPhieuDeXuat_BUS(SqlConnection conn)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_SinhMaPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaPhieuDeXuat", SqlDbType.NVarChar, 50).Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                return cmd.Parameters["@MaPhieuDeXuat"].Value.ToString();
            }
        }

        // Phương thức: HC_InsPhieuDeXuatCT_BUS
        // Mô tả: Thêm mới chi tiết phiếu đề xuất bằng stored procedure USP_HC_ThemPhieuDeXuatCT.
        // Tham số: conn - Kết nối SQL, trans - Giao dịch SQL (nullable), chiTiet - Đối tượng DTO chi tiết phiếu đề xuất.
        public void HC_InsPhieuDeXuatCT_BUS(SqlConnection conn, SqlTransaction trans, HC_PhieuDeXuatCT_DTO chiTiet)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDeXuatCT", conn))
            {
                if (trans != null)
                {
                    cmd.Transaction = trans; // Gán giao dịch nếu có
                }
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", chiTiet.MaPhieuDeXuat);
                cmd.Parameters.AddWithValue("@MaHangHoa", chiTiet.MaHangHoa);
                cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                cmd.Parameters.AddWithValue("@SlgTon", chiTiet.SlgTon);
                cmd.Parameters.AddWithValue("@DonGia", chiTiet.DonGia);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTiet.ThanhTien);
                cmd.Parameters.AddWithValue("@NCC", chiTiet.NCC);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_UpdPhieuDeXuatCT_BUS
        // Mô tả: Sửa chi tiết phiếu đề xuất bằng stored procedure USP_HC_SuaPhieuDeXuatCT.
        // Tham số: conn - Kết nối SQL, trans - Giao dịch SQL (nullable), chiTiet - Đối tượng DTO chi tiết phiếu đề xuất cần sửa.
        public void HC_UpdPhieuDeXuatCT_BUS(SqlConnection conn, SqlTransaction trans, HC_PhieuDeXuatCT_DTO chiTiet)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_SuaPhieuDeXuatCT", conn))
            {
                if (trans != null)
                {
                    cmd.Transaction = trans; // Gán giao dịch nếu có
                }
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", chiTiet.MaPhieuDeXuat);
                cmd.Parameters.AddWithValue("@MaHangHoa", chiTiet.MaHangHoa);
                cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                cmd.Parameters.AddWithValue("@SlgTon", chiTiet.SlgTon);
         
                cmd.Parameters.AddWithValue("@DonGia", chiTiet.DonGia);
                cmd.Parameters.AddWithValue("@GhiChu", chiTiet.GhiChuHH);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTiet.ThanhTien);
                cmd.Parameters.AddWithValue("@NCC", chiTiet.NCC);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_DelPhieuDeXuatCT_BUS
        // Mô tả: Xóa chi tiết phiếu đề xuất bằng stored procedure USP_HC_XoaPhieuDeXuatCT.
        // Tham số: conn - Kết nối SQL, trans - Giao dịch SQL (nullable), maPhieuDeXuat - Mã phiếu, maHangHoa - Mã hàng hóa cần xóa.
        public void HC_DelPhieuDeXuatCT_BUS(SqlConnection conn, SqlTransaction trans, string maPhieuDeXuat, string maHangHoa)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_XoaPhieuDeXuatCT", conn))
            {
                if (trans != null)
                {
                    cmd.Transaction = trans; // Gán giao dịch nếu có
                }
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@MaHangHoa", maHangHoa);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_ChuyenDuyetPhieuDeXuat_BUS
        // Mô tả: Chuyển duyệt phiếu đề xuất bằng stored procedure USP_HC_ChuyenDuyetPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, maPhieuDeXuat - Mã phiếu, nguoiChuyen - Người chuyển duyệt.
        public void HC_ChuyenDuyetPhieuDeXuat_BUS(SqlConnection conn, string maPhieuDeXuat, string nguoiChuyen)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_ChuyenDuyetPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@NguoiChuyen", nguoiChuyen);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_DuyetPhieuDeXuat_BUS
        // Mô tả: Duyệt phiếu đề xuất bằng stored procedure USP_HC_DuyetPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, maPhieuDeXuat - Mã phiếu, nguoiDuyet - Người duyệt.
        public void HC_DuyetPhieuDeXuat_BUS(SqlConnection conn, string maPhieuDeXuat, string nguoiDuyet)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_DuyetPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.Parameters.AddWithValue("@NguoiDuyet", nguoiDuyet);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_HuyChuyenDuyetPhieuDeXuat_BUS
        // Mô tả: Hủy chuyển duyệt phiếu đề xuất bằng stored procedure USP_HC_HuyChuyenDuyetPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, maPhieuDeXuat - Mã phiếu.
        public void HC_HuyChuyenDuyetPhieuDeXuat_BUS(SqlConnection conn, string maPhieuDeXuat)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_HuyChuyenDuyetPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.ExecuteNonQuery();
            }
        }

        // Phương thức: HC_HuyDuyetPhieuDeXuat_BUS
        // Mô tả: Hủy duyệt phiếu đề xuất bằng stored procedure USP_HC_HuyDuyetPhieuDeXuat.
        // Tham số: conn - Kết nối SQL, maPhieuDeXuat - Mã phiếu.
        public void HC_HuyDuyetPhieuDeXuat_BUS(SqlConnection conn, string maPhieuDeXuat)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_HuyDuyetPhieuDeXuat", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
                cmd.ExecuteNonQuery();
            }
        }
    }
}