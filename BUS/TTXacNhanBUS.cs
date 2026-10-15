// File: BUS/TTXacNhanBUS.cs
// Version: v2026.10.14.5
// Updated: 2026-10-14
// Changes: Allow internal specimens without HIS identifiers; expose atomic cancellation with captured image metadata.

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

        /// <summary>
        /// Xác nhận nhận mẫu và chỉ cập nhật số tiêu bản khi INSERT thành công.
        /// Hai thao tác được DAO thực hiện trong cùng một transaction.
        /// </summary>
        public static Boolean XacNhanMau(TTXacNhanDTO tt, int loai,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conpk)
        {
            tt.ThanhTien = tt.DonGia;// *tt.SlgMau;
            return TTXacNhanDAO.XacNhanMau(
                tt, loai, nam, thang, max, capNhatSoMax, conpk);
        }

        /// <summary>
        /// Xác nhận theo ma trận cấu hình số tiêu bản mới.
        /// </summary>
        public static Boolean XacNhanMau(TTXacNhanDTO tt, int loai,
            int idCauHinhSTB, string formatSTB, int lengSTB,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conpk)
        {
            tt.ThanhTien = tt.DonGia;// *tt.SlgMau;

            if (capNhatSoMax)
            {
                if (loai <= 0 || idCauHinhSTB <= 0)
                    throw new InvalidOperationException(
                        "Chưa xác định được cấu hình số tiêu bản.");

                string soTieuBan = DanhMucSoTieuBanBUS.TaoSoTieuBan(
                    formatSTB, lengSTB, max, DateTime.Today);
                if (!string.Equals(soTieuBan, tt.SoTieuBan,
                    StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        "Số tiêu bản không còn phù hợp với cấu hình đang chọn. Hãy tạo lại số tiêu bản.");
            }

            return TTXacNhanDAO.XacNhanMau(
                tt, loai, idCauHinhSTB, formatSTB, lengSTB,
                nam, thang, max, capNhatSoMax, conpk);
        }

        public static Boolean UpdateTrangThaiYeuCau(int idYeuCau, int trangThai, SqlConnection conpk)
        {
            return TTXacNhanDAO.UpdateTrangThaiYeuCau(idYeuCau, trangThai, conpk);
        }

        public static Boolean DeleteDaXacNhan(string SoTieuBan, SqlConnection conpk)
        {
            return TTXacNhanDAO.DeleteDaXacNhan(SoTieuBan, conpk);
        }

        public static TrangThaiTiepNhanDTO GetTrangThaiTiepNhan(
            string soTieuBan, SqlConnection conpk)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
            {
                return new TrangThaiTiepNhanDTO
                {
                    SoTieuBan = string.Empty,
                    TonTai = false
                };
            }

            return TTXacNhanDAO.GetTrangThaiTiepNhan(
                soTieuBan.Trim(), conpk);
        }

        public static bool HuyXacNhanLocal(string soTieuBan,
            long idChiTietChiDinh, SqlConnection conpk)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Số tiêu bản không hợp lệ.");
            if (idChiTietChiDinh < 0)
                throw new ArgumentException("ID chi tiết chỉ định HIS không hợp lệ.");

            return TTXacNhanDAO.HuyXacNhanLocal(
                soTieuBan.Trim(), idChiTietChiDinh, conpk);
        }

        public static DataSet HuyXacNhanWithFiles(string soTieuBan,
            long idChiTietChiDinh, SqlConnection conpk)
        {
            soTieuBan = (soTieuBan ?? string.Empty).Trim();
            if (soTieuBan.Length == 0 || soTieuBan.Length > 20)
                throw new ArgumentException("Số tiêu bản không hợp lệ.");
            if (idChiTietChiDinh < 0)
                throw new ArgumentException("ID chi tiết chỉ định HIS không hợp lệ.");
            return TTXacNhanDAO.HuyXacNhanWithFiles(soTieuBan, idChiTietChiDinh, conpk);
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
        public static Boolean UpdateMax(int Loai, int Nam, int Thang, long Max, SqlConnection conpk)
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
