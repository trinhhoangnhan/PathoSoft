using DAO;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public class MieuTaDaiTheBUS
    {
        public static long Save(MieuTaDaiTheDTO dto, SqlConnection con)
        {
            Validate(dto);
            return MieuTaDaiTheDAO.Save(dto, con);
        }

        public static void Update(MieuTaDaiTheDTO dto, SqlConnection con)
        {
            Validate(dto);
            MieuTaDaiTheDAO.Update(dto, con);
        }

        public static DataSet GetBySoTieuBan(string soTieuBan, SqlConnection con)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return new DataSet();
            return MieuTaDaiTheDAO.GetBySoTieuBan(soTieuBan.Trim().ToUpper(), con);
        }


        public static DataTable GetReportDaiThe(string soTieuBan, SqlConnection con)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return new DataTable("ReportDaiThe");
            return MieuTaDaiTheDAO.GetReportDaiThe(soTieuBan.Trim().ToUpper(), con);
        }

        public static string TaoSoTieuBanTam(string nguoiTao, SqlConnection con)
        {
            return MieuTaDaiTheDAO.TaoSoTieuBanTam(nguoiTao, con);
        }


        public static string TaoSoTieuBanMoiTheoSomax(SqlConnection con)
        {
            return MieuTaDaiTheDAO.TaoSoTieuBanMoiTheoSomax(con);
        }

        public static void CapNhatSoMaxLoai99(string soTieuBan, SqlConnection con)
        {
            MieuTaDaiTheDAO.CapNhatSoMaxLoai99(soTieuBan, con);
        }


        public static void DeleteImage(long hinhAnhID, string soTieuBan, string tenFile, SqlConnection con)
        {
            if (hinhAnhID <= 0 && string.IsNullOrWhiteSpace(tenFile))
                return;
            MieuTaDaiTheDAO.DeleteImage(hinhAnhID, soTieuBan, tenFile, con);
        }



        public static void DeleteMoTaDaiThe(long moTaDaiTheID, string soTieuBan, SqlConnection con)
        {
            if (moTaDaiTheID <= 0 && string.IsNullOrWhiteSpace(soTieuBan))
                throw new Exception("Không xác định được dữ liệu mô tả đại thể cần xóa.");
            MieuTaDaiTheDAO.DeleteMoTaDaiThe(moTaDaiTheID, soTieuBan, con);
        }

        private static void Validate(MieuTaDaiTheDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.SoTieuBan))
                throw new Exception("Vui lòng nhập hoặc tạo số tiêu bản trước khi lưu mô tả đại thể.");
            if (dto.Blocks == null || dto.Blocks.Count == 0)
                throw new Exception("Vui lòng tạo ít nhất một block/cassette.");
        }
    }
}
