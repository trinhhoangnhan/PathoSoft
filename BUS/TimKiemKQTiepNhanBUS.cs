using DAO;
using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public static class TimKiemKQTiepNhanBUS
    {
        public static DataTable TimKiem(TimKiemKQTiepNhanDTO dieuKien, SqlConnection connection)
        {
            if (dieuKien == null)
                throw new ArgumentNullException("dieuKien");

            ChuanHoaDieuKien(dieuKien);

            if (!dieuKien.HasAnyCondition())
                throw new InvalidOperationException("Vui lòng nhập ít nhất một điều kiện tìm kiếm.");

            return TimKiemKQTiepNhanDAO.TimKiem(dieuKien, connection);
        }

        private static void ChuanHoaDieuKien(TimKiemKQTiepNhanDTO dieuKien)
        {
            dieuKien.TuKhoa = TrimToNull(dieuKien.TuKhoa);
            dieuKien.KetQua = TrimToNull(dieuKien.KetQua);
            dieuKien.TenBenhNhan = TrimToNull(dieuKien.TenBenhNhan);
            dieuKien.ChanDoan = TrimToNull(dieuKien.ChanDoan);
            dieuKien.IDDViGuiMau = TrimToNull(dieuKien.IDDViGuiMau);

            if (dieuKien.IDDoiTac.HasValue && dieuKien.IDDoiTac.Value <= 0)
                dieuKien.IDDoiTac = null;

            if (dieuKien.TuNgay.HasValue)
                dieuKien.TuNgay = dieuKien.TuNgay.Value.Date;

            if (dieuKien.DenNgay.HasValue)
                dieuKien.DenNgay = dieuKien.DenNgay.Value.Date;

            if (dieuKien.TuNgay.HasValue && dieuKien.DenNgay.HasValue
                && dieuKien.TuNgay.Value > dieuKien.DenNgay.Value)
            {
                throw new InvalidOperationException("Từ ngày không được lớn hơn Đến ngày.");
            }
        }

        private static string TrimToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
