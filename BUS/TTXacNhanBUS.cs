using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DAO;
using DTO;
using System.Data.SqlClient;
namespace BUS
{
    public class TTXacNhanBUS
    {
        public static Boolean InsertDaXacNhan(TTXacNhanDTO tt, SqlConnection conpk)
        {
            tt.ThanhTien = tt.DonGia;// *tt.SlgMau;
            return TTXacNhanDAO.InsertDaXacNhan(tt,  conpk);           
        }

        public static Boolean UpdateTrangThaiYeuCau(int idYeuCau, int trangThai, SqlConnection conpk)
        {
            return TTXacNhanDAO.UpdateTrangThaiYeuCau(idYeuCau, trangThai, conpk);
        }

        public static Boolean DeleteDaXacNhan(string SoTieuBan, SqlConnection conpk)
        {
            return TTXacNhanDAO.DeleteDaXacNhan(SoTieuBan, conpk);
        }

        public static DataTable GetMax(int LoaiSo, int Nam, int Thang, SqlConnection conpk)
        {
            return TTXacNhanDAO.GetMax(LoaiSo, Nam, Thang, conpk);
        }

        /// <summary>
        /// Lấy danh sách số tiếp theo để hiển thị trên màn hình tiếp nhận.
        /// </summary>
        public static DataTable GetDanhSachSoTiepTheo(SqlConnection conpk)
        {
            return TTXacNhanDAO.GetDanhSachSoTiepTheo(conpk);
        }
        public static Boolean UpdateMax(int Loai, int Nam, int Thang, int Max, SqlConnection conpk)
        {
            return TTXacNhanDAO.UpdateMax(Loai, Nam, Thang, Max, conpk);
        }

        public static Boolean Upd_TT_BenhNhan(TTXacNhanDTO tt, SqlConnection conpk)
        {
            tt.ThanhTien = tt.DonGia;// *tt.SlgMau;
            return TTXacNhanDAO.Upd_TT_BenhNhan( tt,  conpk);
        }
    }
}
