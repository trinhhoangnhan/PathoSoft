// File: PathoSoft/99.9.Khac/KQService/KQService.cs
// Version: v2026.10.14.7
// Updated: 2026-10-14
// Changes: Remove the asynchronous whole-PAP-result delete API; retain PAP detail replacement and existing result services.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BUS;
using DTO;
using PathoSoft.Services.Interfaces;

namespace PathoSoft.Services
{
    /// <summary>
    /// Thin async wrappers around BUS synchronous APIs to avoid blocking UI thread in WinForms.
    /// </summary>
    public class KQService : IResultService
    {
        // ============== Interface sync members ==============
        public DataTable GetMDDungDichCD(SqlConnection conpk)
            => GetThongTinSearchBUS.GetMDDungDichCD(conpk);

        public DataTable GetDMDichVu(SqlConnection conpk)
            => GetThongTinSearchBUS.GetDMDichVu(conpk);

        public DataTable GetDSDoiTac(SqlConnection conpk)
            => GetThongTinSearchBUS.GetDSDoiTac(conpk);

        public DataTable GetDSDaXacNhan(string tu, string den, int loaiBenh, int kq, SqlConnection conpk)
            => GetThongTinSearchBUS.GetDSDaXacNhan(tu, den, loaiBenh, kq, conpk);

        // ============== Async wrappers ==============
        public Task<DataTable> GetKetQuaAsync(string soBN, string soHS, string soTieuBan, int lan, SqlConnection con)
            => Task.Run(() => KQBUS.GetKetQua(soBN, soHS, soTieuBan, lan, con));

        public Task<bool> InsertKetQuaAsync(TTKetQuaDTO kq, SqlConnection con)
            => Task.Run(() => KQBUS.InsertKetQua(kq, con));

        public Task<bool> UpdateKetQuaAsync(TTKetQuaDTO kq, SqlConnection con)
            => Task.Run(() => KQBUS.UpdateKetQua(kq, con));

        public Task<bool> UpdateXacNhanAsync(string soBN, string soTB, int lan, int tinhTrang, SqlConnection con)
            => Task.Run(() => KQBUS.UpdateXacNhan(soBN, soTB, lan, tinhTrang, con));

        public Task<DataTable> SearchDaXacNhanBySoTBAsync(string soTieuBan, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchDaXacNhanBySoTB(soTieuBan, con));

        public Task<DataTable> GetDSDaXacNhanAsync(string tuNgay, string denNgay, int loaiBN, int daCoKQ, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDSDaXacNhan(tuNgay, denNgay, loaiBN, daCoKQ, con));

        public Task<DataTable> GetDsBSiAllAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDsBSi_ALLBV(con));

        public Task<DataTable> SearchDSBacSiAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchDSBacSi(con));

        public Task<DataTable> SearchDSKTVAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchDSKTV(con));

        public Task<DataTable> SearchDonViGuiMauAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchDonViGuiMau(con));

        public Task<DataTable> GetDSDoiTacAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDSDoiTac(con));

        public Task<DataTable> GetDSDoiTac_IDAsync(int id, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDSDoiTac_ID(id, con));

        public Task<DataTable> SearchDSBacSi_IDAsync(string id, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchDSBacSi_ID(id, con));

        public Task<DataTable> SearchPhanLoaiDVAsync(string dvCode, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.SearchPhanLoaiDV(dvCode, con));

        public Task<DataTable> GetURLHinhAsync(string key, SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetURLHinh(key, con));

        public Task<DataTable> GetVietTatAllAsync(SqlConnection con)
            => Task.Run(() => VietTatBUS.GetVietTatAll(con));

        public Task<DataTable> GetMDDungDichCDAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetMDDungDichCD(con));

        public Task<DataTable> GetDMDichVuAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDMDichVu(con));

        // PAP specific wrappers
        public Task<DataTable> GetKetQuaPAPAsync(string soTieuBan, string soHS, SqlConnection con)
            => Task.Run(() => KQBUS.GetKetQuaPAP(soTieuBan, soHS, con));

        public Task<DataTable> GetDsBenhPAPAsync(SqlConnection con)
            => Task.Run(() => GetThongTinSearchBUS.GetDsBenhPAP(con));

        public Task<bool> InsertKetQuaPAPAsync(TTKetQuaPAPDTO kq, SqlConnection con)
            => Task.Run(() => KQBUS.InsertKetQuaPAP(kq, con));

        public Task<bool> UpdateKetQuaPAPAsync(TTKetQuaPAPDTO kq, SqlConnection con)
            => Task.Run(() => KQBUS.UpdateKetQuaPAP(kq, con));

        public Task<bool> InsertKetQuaPAP_dtlAsync(string soTieuBan, int idBenh, int idNhomBenh, SqlConnection con)
            => Task.Run(() => KQBUS.InsertKetQuaPAP_dtl(soTieuBan, idBenh, idNhomBenh, con));

        public Task<bool> DeleteKQPAP_dtlAsync(string soTieuBan, SqlConnection con)
            => Task.Run(() => KQBUS.DeleteKQPAP_dtl(soTieuBan, con));
    }
}
