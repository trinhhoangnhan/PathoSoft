using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace DAO
{
    public class NhanVienServiceDAO
    {
        public DataTable LayDanhSachNhanVienBanHang(SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand(
                   @"SELECT NV.MA_NHANVIEN, NV.HO_TEN, NV.EMAIL, NV.DIEN_THOAI, NV.NGAY_TAO, NV.NGAY_CAPNHAT,
                             CK.TY_LE, CK.NGAY_BATDAU, CK.NGAY_KETTHUC
                      FROM GPB_NHANVIENBANHANG NV
                      LEFT JOIN GPB_TYLECHIETKHAU CK ON NV.MA_NHANVIEN = CK.MA_NHANVIEN
                      AND (CK.NGAY_KETTHUC IS NULL OR CK.NGAY_KETTHUC >= GETDATE())
                      AND CK.NGAY_BATDAU <= GETDATE()", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;           
        }

        private void GhiNhatKy(string tenBang, int maGhiSo, string hanhDong, string chiTiet, 
                                string nguoiThucHien, SqlConnection conn, SqlTransaction tran)
        {
            try
            {               
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO GPB_NHATKYTHAYDOI (TEN_BANG, MA_GHISO, HANH_DONG, CHI_TIET, NGUOI_THUCHIEN, NGAY_THAYDOI) " +
                    "VALUES (@TenBang, @MaGhiSo, @HanhDong, @ChiTiet, @NguoiThucHien, GETDATE())", conn);
                if (tran != null)
                    cmd.Transaction = tran;

                cmd.Parameters.AddWithValue("@TenBang", tenBang);
                cmd.Parameters.AddWithValue("@MaGhiSo", maGhiSo);
                cmd.Parameters.AddWithValue("@HanhDong", hanhDong);
                cmd.Parameters.AddWithValue("@ChiTiet", chiTiet);
                cmd.Parameters.AddWithValue("@NguoiThucHien", nguoiThucHien);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                
            }            
        }

        public int ThemNhanVienBanHang(string hoTen, string email, string dienThoai, SqlConnection conn)
        {            
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO GPB_NHANVIENBANHANG (HO_TEN, EMAIL, DIEN_THOAI, NGAY_TAO) " +
            "OUTPUT INSERTED.MA_NHANVIEN " +
            "VALUES (@HoTen, @Email, @DienThoai, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@HoTen", hoTen);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@DienThoai", dienThoai);
            int maNhanVien = (int)cmd.ExecuteScalar();
            // Ghi nhật ký trong transaction với string.Format
            GhiNhatKy("GPB_NHANVIENBANHANG", maNhanVien, "THÊM",
                string.Format("Thêm nhân viên: {0}, {1}, {2}", hoTen, email, dienThoai),
            "Hệ thống", conn, null);
            return maNhanVien;
                
        }

        public void CapNhatNhanVienBanHang(int maNhanVien, string hoTen, string email, string dienThoai, SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE GPB_NHANVIENBANHANG SET HO_TEN = @HoTen, EMAIL = @Email, DIEN_THOAI = @DienThoai, NGAY_CAPNHAT = GETDATE() " +
                "WHERE MA_NHANVIEN = @MaNhanVien", conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
            cmd.Parameters.AddWithValue("@HoTen", hoTen);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@DienThoai", dienThoai);
            cmd.ExecuteNonQuery();
            // Ghi nhật ký trong transaction với string.Format
            GhiNhatKy("GPB_NHANVIENBANHANG", maNhanVien, "CẬP NHẬT",
                string.Format("Cập nhật nhân viên: {0}, {1}, {2}", hoTen, email, dienThoai),
                "Hệ thống", conn, null);
        }

        public void XoaNhanVienBanHang(int maNhanVien, SqlConnection conn)
        {
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    // Lấy danh sách MA_TYLE của các tỷ lệ chiết khấu liên quan
                    SqlCommand cmdSelectTyLe = new SqlCommand(
                        "SELECT MA_TYLE FROM GPB_TYLECHIETKHAU WHERE MA_NHANVIEN = @MaNhanVien", conn, tran);
                    cmdSelectTyLe.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmdSelectTyLe);
                    DataTable dtTyLe = new DataTable();
                    adapter.Fill(dtTyLe);

                    // Xóa các bản ghi trong GPB_TYLECHIETKHAU và ghi nhật ký
                    SqlCommand cmdDeleteTyLe = new SqlCommand(
                        "DELETE FROM GPB_TYLECHIETKHAU WHERE MA_NHANVIEN = @MaNhanVien", conn, tran);
                    cmdDeleteTyLe.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    cmdDeleteTyLe.ExecuteNonQuery();

                    // Ghi nhật ký cho từng MA_TYLE bị xóa
                    foreach (DataRow row in dtTyLe.Rows)
                    {
                        int maTyLe = (int)row["MA_TYLE"];
                        GhiNhatKy("GPB_TYLECHIETKHAU", maTyLe, "XÓA",
                            string.Format("Xóa tỷ lệ chiết khấu ID: {0} của Nhân viên ID: {1}", maTyLe, maNhanVien),
                            "Hệ thống", conn, tran);
                    }

                    // Xóa nhân viên từ GPB_NHANVIENBANHANG
                    SqlCommand cmdNhanVien = new SqlCommand(
                        "DELETE FROM GPB_NHANVIENBANHANG WHERE MA_NHANVIEN = @MaNhanVien", conn, tran);
                    cmdNhanVien.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    cmdNhanVien.ExecuteNonQuery();

                    // Ghi nhật ký cho nhân viên
                    GhiNhatKy("GPB_NHANVIENBANHANG", maNhanVien, "XÓA",
                        string.Format("Xóa nhân viên ID: {0}", maNhanVien),
                        "Hệ thống", conn, tran);

                    tran.Commit();
                }
                catch (Exception)
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public void ThemTyLeChietKhau(int maNhanVien, decimal tyLe, DateTime ngayBatDau, DateTime? ngayKetThuc, SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO GPB_TYLECHIETKHAU (MA_NHANVIEN, TY_LE, NGAY_BATDAU, NGAY_KETTHUC, NGAY_TAO) " +
                "OUTPUT INSERTED.MA_TYLE " +
                "VALUES (@MaNhanVien, @TyLe, @NgayBatDau, @NgayKetThuc, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
            cmd.Parameters.AddWithValue("@TyLe", tyLe);
            cmd.Parameters.AddWithValue("@NgayBatDau", ngayBatDau);
            cmd.Parameters.AddWithValue("@NgayKetThuc", (object)ngayKetThuc ?? DBNull.Value);
            int maTyLe = (int)cmd.ExecuteScalar();
            // Sử dụng string.Format để tạo chuỗi chi tiết
            GhiNhatKy("GPB_TYLECHIETKHAU", maTyLe, "THÊM",
                        string.Format("Thêm tỷ lệ chiết khấu: {0}% cho Nhân viên ID: {1}", tyLe, maNhanVien),
                        "Hệ thống", conn, null);
        }

        public DataTable LayDanhSachTyLeChietKhau(int maNhanVien, SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM GPB_TYLECHIETKHAU WHERE MA_NHANVIEN = @MaNhanVien", conn);
            cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;            
        }

        public void CapNhatTyLeChietKhau(int maTyLe, decimal tyLe, DateTime ngayBatDau, DateTime? ngayKetThuc, SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE GPB_TYLECHIETKHAU SET TY_LE = @TyLe, NGAY_BATDAU = @NgayBatDau, " +
                "NGAY_KETTHUC = @NgayKetThuc WHERE MA_TYLE = @MaTyLe", conn);
            cmd.Parameters.AddWithValue("@MaTyLe", maTyLe);
            cmd.Parameters.AddWithValue("@TyLe", tyLe);
            cmd.Parameters.AddWithValue("@NgayBatDau", ngayBatDau);
            cmd.Parameters.AddWithValue("@NgayKetThuc", (object)ngayKetThuc ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            // Sử dụng string.Format để tạo chuỗi chi tiết
            GhiNhatKy("GPB_TYLECHIETKHAU", maTyLe, "CẬP NHẬT",
                string.Format("Cập nhật tỷ lệ chiết khấu: {0}%", tyLe),
                "Hệ thống", conn, null);           
        }

        public void XoaTyLeChietKhau(int maTyLe, SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM GPB_TYLECHIETKHAU WHERE MA_TYLE = @MaTyLe", conn);
            cmd.Parameters.AddWithValue("@MaTyLe", maTyLe);
            cmd.ExecuteNonQuery();
            // Ghi nhật ký trong transaction với string.Format
            GhiNhatKy("GPB_TYLECHIETKHAU", maTyLe, "XÓA",
                string.Format("Xóa tỷ lệ chiết khấu ID: {0}", maTyLe),
                "Hệ thống", conn, null);            
        }

        public DataTable LayDanhSachNhatKy(SqlConnection conn)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM GPB_NHATKYTHAYDOI ORDER BY NGAY_THAYDOI DESC", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
            
        }
    }
}   
