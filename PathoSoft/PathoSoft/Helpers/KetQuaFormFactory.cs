// File: PathoSoft/Helpers/KetQuaFormFactory.cs
// Version: v2026.10.19.7
// Updated: 2026-10-19
// Changes: Use the caller-resolved result screen without another GPB lookup; retain legacy fallback and MDI tab reuse.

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
            // Caller đã xác định màn hình; không mở kết nối/đọc nhận mẫu lần nữa.
            // Tương thích dữ liệu cũ chưa được gán ManHinhNhapKQ.
            if (string.IsNullOrWhiteSpace(formName))
            {
                if (idLoai == hensu.PAP)
                    formName = DanhMucSoTieuBanBUS.ManHinhPAP;
                else if (idLoai == hensu.FNA)
                    formName = DanhMucSoTieuBanBUS.ManHinhFNA;
                else
                    formName = DanhMucSoTieuBanBUS.ManHinhGPB;
            }

            Type resultType;
            if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhPAP,
                StringComparison.OrdinalIgnoreCase))
                resultType = typeof(frmKQTeBaoPAP);
            else if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhFNA,
                StringComparison.OrdinalIgnoreCase))
                resultType = typeof(frmKetQuaFNA);
            else if (string.Equals(formName, DanhMucSoTieuBanBUS.ManHinhGPB,
                StringComparison.OrdinalIgnoreCase))
                resultType = typeof(frmKetQuaGPB);
            else
                throw new InvalidOperationException(
                    "Màn hình nhập kết quả chưa được cấu hình đúng cho loại dịch vụ.");

            frmFromMain main = MdiTabService.FindMainForm();
            Form existing = MdiTabService.FindOpenResult(main, resultType, soTieuBan);
            if (existing != null)
            {
                MdiTabService.Activate(existing);
                return existing;
            }

            Form form;
            if (resultType == typeof(frmKQTeBaoPAP))
                form = new frmKQTeBaoPAP(soTieuBan);
            else if (resultType == typeof(frmKetQuaFNA))
                form = new frmKetQuaFNA(soTieuBan);
            else
                form = new frmKetQuaGPB(soTieuBan);
            try
            {
                // Register before caller.Show(): a pending first Load already owns this specimen tab.
                MdiTabService.PrepareResult(form, main, soTieuBan);
                return form;
            }
            catch
            {
                form.Dispose();
                throw;
            }
        }
    }
}
