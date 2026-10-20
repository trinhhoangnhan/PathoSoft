using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class HC_PhieuNhapKho_CT_BUS
    {
        private readonly HC_PhieuNhapKho_CT_DAO dao = new HC_PhieuNhapKho_CT_DAO();
        //===================== INSERT =====================
        public bool Insert(HC_PhieuNhapKho_CT_DTO dto)
        {
            return dao.Insert(dto);
        }
        public bool Insert(HC_PhieuNhapKho_CT_DTO dto, SqlConnection conn, SqlTransaction tran)
        {
            return dao.Insert(dto, conn, tran);
        }

        //======================== UPDATE ===========================
        public bool Update(HC_PhieuNhapKho_CT_DTO dto)
        {
            if (dto == null)
                throw new Exception("Dữ liệu chi tiết không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dto.MaPhieuNhapKho))
                throw new Exception("Thiếu mã phiếu nhập kho.");

            if (string.IsNullOrWhiteSpace(dto.MaHangHoa))
                throw new Exception("Thiếu mã hàng hoá.");

            return dao.Update(dto);
        }
    }

}
