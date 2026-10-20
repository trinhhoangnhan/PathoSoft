using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DAO;
using System.Data.SqlClient;
using System.Data;

namespace BUS
{
    public class NhanVienService_BUS
    {
        private NhanVienServiceDAO dal = new NhanVienServiceDAO();

        public DataTable LayDanhSachNhanVienBanHang(SqlConnection conn)
        {
            return dal.LayDanhSachNhanVienBanHang(conn);
        }
        public int  ThemNhanVienBanHang(string hoTen, string email, string dienThoai, SqlConnection conn)
        {
            if (string.IsNullOrEmpty(hoTen) || hoTen.Trim().Length == 0 || string.IsNullOrEmpty(email) || email.Trim().Length == 0)
                throw new ArgumentException("Họ tên và email là bắt buộc.");
            return dal.ThemNhanVienBanHang(hoTen, email, dienThoai, conn);
        }

        public void CapNhatNhanVienBanHang(int maNhanVien, string hoTen, string email, string dienThoai, SqlConnection conn)
        {
            if (maNhanVien <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            if (string.IsNullOrEmpty(hoTen) || hoTen.Trim().Length == 0 || string.IsNullOrEmpty(email) || email.Trim().Length == 0)
                throw new ArgumentException("Họ tên và email là bắt buộc.");
            dal.CapNhatNhanVienBanHang(maNhanVien, hoTen, email, dienThoai, conn);
        }

        public void XoaNhanVienBanHang(int maNhanVien, SqlConnection conn)
        {
            if (maNhanVien <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            dal.XoaNhanVienBanHang(maNhanVien, conn);
        }

        public void ThemTyLeChietKhau(int maNhanVien, decimal tyLe, DateTime ngayBatDau, DateTime? ngayKetThuc, SqlConnection conn)
        {
            if (maNhanVien <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            if (tyLe < 0 || tyLe > 100) throw new ArgumentException("Tỷ lệ chiết khấu phải từ 0 đến 100.");
            if (ngayKetThuc.HasValue && ngayKetThuc < ngayBatDau) throw new ArgumentException("Ngày kết thúc không được sớm hơn ngày bắt đầu.");
            dal.ThemTyLeChietKhau(maNhanVien, tyLe, ngayBatDau, ngayKetThuc, conn);
        }

        public DataTable LayDanhSachTyLeChietKhau(int maNhanVien, SqlConnection conn)
        {
            if (maNhanVien <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            return dal.LayDanhSachTyLeChietKhau(maNhanVien, conn);
        }

        public void CapNhatTyLeChietKhau(int maTyLe, decimal tyLe, DateTime ngayBatDau, DateTime? ngayKetThuc, SqlConnection conn)
        {
            if (maTyLe <= 0) throw new ArgumentException("Mã tỷ lệ không hợp lệ.");
            if (tyLe < 0 || tyLe > 100) throw new ArgumentException("Tỷ lệ chiết khấu phải từ 0 đến 100.");
            if (ngayKetThuc.HasValue && ngayKetThuc < ngayBatDau) throw new ArgumentException("Ngày kết thúc không được sớm hơn ngày bắt đầu.");
            dal.CapNhatTyLeChietKhau(maTyLe, tyLe, ngayBatDau, ngayKetThuc, conn);
        }

        public void XoaTyLeChietKhau(int maTyLe, SqlConnection conn)
        {
            if (maTyLe <= 0) throw new ArgumentException("Mã tỷ lệ không hợp lệ.");
            dal.XoaTyLeChietKhau(maTyLe, conn);
        }

        public DataTable LayDanhSachNhatKy( SqlConnection conn)
        {
            return dal.LayDanhSachNhatKy(conn);
        }
    }
}
