using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    /// <summary>
    /// DAO cho bảng GPB_BIENLAI_XETNGHIEM: gọi các stored procedure truy vấn.
    /// </summary>
    public class BienLaiDao
    {
        private readonly string _connectionString;

        public BienLaiDao(string connectionString)
        {

            _connectionString = connectionString;
        }

        // Helper: map SqlDataReader -> BienLaiDto (an toàn với DBNull)
        private BienLaiDto MapReaderToDto(IDataRecord r)
        {
            var dto = new BienLaiDto();

            // Nếu bảng có ID, đọc nếu tồn tại cột "ID"
            try { dto.ID = r["ID"] != DBNull.Value ? (int?)Convert.ToInt32(r["ID"]) : null; } catch { dto.ID = null; }

            dto.SoBienLai = r["SoBienLai"] as string;
            dto.MaKhachHang = r["MaKhachHang"] as string;
            dto.HoTen = r["HoTen"] as string;
            dto.NamSinh = r["NamSinh"] != DBNull.Value ? (int?)Convert.ToInt32(r["NamSinh"]) : null;
            dto.GioiTinh = r["GioiTinh"] != DBNull.Value ? (byte?)Convert.ToByte(r["GioiTinh"]) : null;
            dto.DiaChi = r["DiaChi"] as string;
            dto.DienThoai = r["DienThoai"] as string;
            dto.TenXetNghiem = r["TenXetNghiem"] as string;
            dto.GhiChu = r["GhiChu"] as string;
            dto.KhoaPhong = r["KhoaPhong"] as string;
            dto.BacSiChiDinh = r["BacSiChiDinh"] as string;
            dto.NgayGuiMau = r["NgayGuiMau"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["NgayGuiMau"]) : null;
            dto.NgayNhanMau = r["NgayNhanMau"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["NgayNhanMau"]) : null;
            dto.DoiTac = r["DoiTac"] as string;
            dto.TrangThai = r["TrangThai"] != DBNull.Value ? (byte?)Convert.ToByte(r["TrangThai"]) : null;

            return dto;
        }

        /// <summary>
        /// Gọi USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau
        /// </summary>
        public List<BienLaiDto> GetByNgayGuiMau(DateTime? dateFrom, DateTime? dateTo)
        {
            var list = new List<BienLaiDto>();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DateFrom", (object)dateFrom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateTo", (object)dateTo ?? DBNull.Value);

                cn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapReaderToDto(rdr));
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Gọi USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau
        /// </summary>
        public List<BienLaiDto> GetByNgayNhanMau(DateTime? dateFrom, DateTime? dateTo)
        {
            var list = new List<BienLaiDto>();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DateFrom", (object)dateFrom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateTo", (object)dateTo ?? DBNull.Value);

                cn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapReaderToDto(rdr));
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Gọi USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau_TrangThai
        /// </summary>
        public List<BienLaiDto> GetByNgayGuiMau_TrangThai(DateTime? dateFrom, DateTime? dateTo, byte? trangThai)
        {
            var list = new List<BienLaiDto>();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau_TrangThai", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DateFrom", (object)dateFrom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateTo", (object)dateTo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", (object)trangThai ?? DBNull.Value);

                cn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapReaderToDto(rdr));
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Gọi USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau_TrangThai
        /// </summary>
        public List<BienLaiDto> GetByNgayNhanMau_TrangThai(DateTime? dateFrom, DateTime? dateTo, byte? trangThai)
        {
            var list = new List<BienLaiDto>();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau_TrangThai", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DateFrom", (object)dateFrom ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateTo", (object)dateTo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", (object)trangThai ?? DBNull.Value);

                cn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(MapReaderToDto(rdr));
                    }
                }
            }

            return list;
        }
    }
}
