using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class HC_PhieuNhapKho_BUS
    {
        private readonly HC_PhieuNhapKho_DAO dao = new HC_PhieuNhapKho_DAO();

        public DataTable GetList(DateTime? tuNgay, DateTime? denNgay, int? trangThai)
        {
            return dao.GetList(tuNgay, denNgay, trangThai);
        }

        public DataTable GetDetail(string maPhieuNhapKho)
        {
            if (string.IsNullOrWhiteSpace(maPhieuNhapKho))
                return new DataTable();

            return dao.GetDetail(maPhieuNhapKho);
        }

        public bool Insert(HC_PhieuNhapKho_DTO dto)
        {
            return dao.Insert(dto);
        }

        public bool Insert(HC_PhieuNhapKho_DTO dto, SqlConnection conn, SqlTransaction tran)
        {
            return dao.Insert(dto, conn, tran);
        }

        /// <summary>
        /// Lưu phiếu nhập kho (Header + Detail)
        /// </summary>
        public string Insert(string maDonDatHang,  string nguoiTao,
                            string moTa,string ghiChu, DataTable dtCT)
        {
            // ===== Nghiệp vụ =====
            if (string.IsNullOrWhiteSpace(maDonDatHang))
                throw new Exception("Mã đơn đặt hàng không hợp lệ.");

            if (dtCT == null || dtCT.Rows.Count == 0)
                throw new Exception("Phiếu nhập kho chưa có chi tiết.");

            return dao.InsertFull( maDonDatHang,
                                    nguoiTao,                                  
                                    moTa,
                                    ghiChu,
                                    dtCT  );
        }

        public string GenerateMaPhieuNhapKho(SqlConnection conn, SqlTransaction tran)
        {
            return dao.GenerateMaPhieuNhapKho(conn, tran);
        }

        public bool Update(HC_PhieuNhapKho_DTO dto)
        {
            return dao.Update(dto);
        }

        public bool HuyPhieuNhapKho(string maPhieuNhapKho)
        {
            if (string.IsNullOrWhiteSpace(maPhieuNhapKho))
                throw new Exception("Chưa chọn phiếu nhập kho.");

            return dao.Delete(maPhieuNhapKho);
        }


        public bool UpdateTrangThai(string maPhieuNhapKho, int trangThai)
        {
            return dao.UpdateTrangThai(maPhieuNhapKho, trangThai);
        }
    }

}
