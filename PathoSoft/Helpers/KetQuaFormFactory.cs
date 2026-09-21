using BUS;
using System;
using System.Windows.Forms;

namespace PathoSoft
{
    internal static class KetQuaFormFactory
    {
        public static Form Create(string manHinhNhapKQ, int idLoai, string soTieuBan)
        {
            string formName = (manHinhNhapKQ ?? string.Empty).Trim();

            // Tương thích dữ liệu cũ chưa được gán ManHinhNhapKQ.
            if (string.IsNullOrEmpty(formName))
            {
                if (idLoai == hensu.PAP)
                    formName = DanhMucSoTieuBanBUS.ManHinhPAP;
                else if (idLoai == hensu.FNA)
                    formName = DanhMucSoTieuBanBUS.ManHinhFNA;
                else
                    formName = DanhMucSoTieuBanBUS.ManHinhGPB;
            }

            if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhPAP,
                StringComparison.OrdinalIgnoreCase))
                return new frmKQTeBaoPAP(soTieuBan);

            if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhFNA,
                StringComparison.OrdinalIgnoreCase))
                return new frmKetQuaFNA(soTieuBan);

            if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhGPB,
                StringComparison.OrdinalIgnoreCase))
                return new frmKetQuaGPB(soTieuBan);

            throw new InvalidOperationException(
                "Màn hình nhập kết quả chưa được cấu hình đúng cho loại dịch vụ.");
        }
    }
}
