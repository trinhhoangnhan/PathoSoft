// File: PathoSoft/Helpers/KetQuaFormFactory.cs
// Version: v2026.10.18.10
// Updated: 2026-10-18
// Changes: Reuse a result tab by resolved screen type and specimen before constructing any new form; retain receiving V2 and legacy routing.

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
            using (var connection = new System.Data.SqlClient.SqlConnection(DTO.PathoSoftDatabase.GetConnectionString()))
            {
                connection.Open();
                string savedScreen = DichVuConV2BUS.GetManHinhNhapKQ(soTieuBan, connection);
                if (!string.IsNullOrWhiteSpace(savedScreen)) formName = savedScreen;
            }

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
