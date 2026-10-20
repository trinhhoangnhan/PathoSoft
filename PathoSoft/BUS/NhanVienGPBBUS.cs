using System;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class NhanVienGPBBUS
    {
        public static DataTable GetPhanLoai(SqlConnection connection) { return NhanVienGPBDAO.GetPhanLoai(connection); }
        public static DataTable GetNguonChuaChon(SqlConnection connection) { return NhanVienGPBDAO.GetNguonChuaChon(connection); }
        public static DataTable GetDanhSach(SqlConnection connection) { return NhanVienGPBDAO.GetDanhSach(connection); }
        public static DataTable GetDangSuDung(SqlConnection connection) { return NhanVienGPBDAO.GetDangSuDung(connection); }
        public static DataTable GetUsers(SqlConnection connection) { return NhanVienGPBDAO.GetUsers(connection); }

        public static string GetIDBacSiByLoginName(string loginName, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(loginName)) return string.Empty;
            return NhanVienGPBDAO.GetIDBacSiByLoginName(loginName.Trim(), connection);
        }

        public static void Add(NhanVienGPBDTO item, string updatedBy, SqlConnection connection)
        {
            ValidateStaff(item);
            NhanVienGPBDAO.Add(item, updatedBy, connection);
        }

        public static void Update(NhanVienGPBDTO item, string updatedBy, SqlConnection connection)
        {
            ValidateStaff(item);
            NhanVienGPBDAO.Update(item, updatedBy, connection);
        }

        public static void Remove(string idBS, string updatedBy, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(idBS)) throw new ArgumentException("Chưa chọn nhân viên GPB cần bỏ.");
            NhanVienGPBDAO.Remove(idBS.Trim(), updatedBy, connection);
        }

        public static void SaveUser(GPBUserDTO item, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.IDBS)) throw new ArgumentException("Vui lòng chọn nhân viên GPB.");
            if (string.IsNullOrWhiteSpace(item.LoginName)) throw new ArgumentException("Vui lòng nhập tên đăng nhập.");
            if (item.UserID <= 0 && string.IsNullOrWhiteSpace(item.PasswordHash))
                throw new ArgumentException("Vui lòng nhập mật khẩu cho tài khoản mới.");
            NhanVienGPBDAO.SaveUser(item, connection);
        }

        public static void DeactivateUser(int userId, string updatedBy, SqlConnection connection)
        {
            if (userId <= 0) throw new ArgumentException("Chưa chọn tài khoản cần ngưng.");
            NhanVienGPBDAO.DeactivateUser(userId, updatedBy, connection);
        }

        public static bool CanUseDigitalSignature(string loginName, SqlConnection connection)
        {
            return NhanVienGPBDAO.CanUseDigitalSignature(loginName, connection);
        }

        private static void ValidateStaff(NhanVienGPBDTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.IDBS)) throw new ArgumentException("Chưa chọn nhân viên bệnh viện.");
            if (item.IDPhanLoaiNhanVien <= 0) throw new ArgumentException("Vui lòng chọn phân loại nhân viên.");
        }
    }
}
