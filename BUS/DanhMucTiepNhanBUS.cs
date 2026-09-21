using DAO;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public static class DanhMucTiepNhanBUS
    {
        public static DataTable GetDanhSach(LoaiDanhMucTiepNhan loai, bool baoGomNgung,
            SqlConnection connection)
        {
            return DanhMucTiepNhanDAO.GetDanhSach(loai, baoGomNgung, connection);
        }

        public static int Save(LoaiDanhMucTiepNhan loai, DanhMucTiepNhanDTO dto,
            SqlConnection connection)
        {
            if (dto == null)
                throw new ArgumentNullException("dto");

            dto.Ma = (dto.Ma ?? string.Empty).Trim();
            dto.Ten = (dto.Ten ?? string.Empty).Trim();

            if (dto.Ma.Length == 0)
                throw new ArgumentException("Mã danh mục không được để trống.");
            if (dto.Ten.Length == 0)
                throw new ArgumentException("Tên danh mục không được để trống.");
            if (dto.MacDinh && dto.TrangThai != 0)
                throw new ArgumentException(
                    "Danh mục mặc định phải có trạng thái Đang sử dụng.");

            return DanhMucTiepNhanDAO.Save(loai, dto, connection);
        }

        public static bool Delete(LoaiDanhMucTiepNhan loai, int id,
            SqlConnection connection)
        {
            if (id <= 0)
                throw new ArgumentException("Chưa chọn dữ liệu cần xóa.");

            return DanhMucTiepNhanDAO.Delete(loai, id, connection);
        }

        public static DataTable GetNhanVienNhanMau(SqlConnection connection)
        {
            return DanhMucTiepNhanDAO.GetNhanVienNhanMau(connection);
        }
    }
}
