// v2026.10.22.7 - UI -> BUS -> DAO, DTO chỉ truyền dữ liệu.
using System;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class ResultClinicalInfoBUS
    {
        public static ResultClinicalInfoDTO Get(string specimen, string type, int lan, SqlConnection connection)
        {
            if (type != "GPB" && type != "FNA" && type != "PAP") throw new ArgumentException("Loại kết quả không hợp lệ.");
            if (string.IsNullOrWhiteSpace(specimen)) return new ResultClinicalInfoDTO();
            return ResultClinicalInfoDAO.Get(specimen.Trim(), type, lan, connection);
        }

        public static void Validate(ResultClinicalInfoDTO info)
        {
            if (info == null) return;
            if ((info.MaQuyTrinh ?? string.Empty).Length > 100) throw new ArgumentException("Mã quy trình tối đa 100 ký tự.");
            if ((info.IDBacSiPhauTich ?? string.Empty).Length > 100 || (info.IDKTVPhauTich ?? string.Empty).Length > 100)
                throw new ArgumentException("Mã nhân viên phẫu tích tối đa 100 ký tự.");
        }
    }
}
