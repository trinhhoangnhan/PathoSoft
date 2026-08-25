// BUS: HC_PhieuDatHang_BUS (updated)
// Mô tả: Nghiệp vụ phiếu đặt hàng, tách rõ DAO, gom chi tiết, gọi transactional save.
using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
public enum TrangThaiDonDatHang
{
    KhoiTao = 0,
    ChuyenDuyet = 1,
    DuyetMua = 2,
    DatHang = 3,
    DaMuaHang = 4,
    TuChoi = 5
}

public class HC_PhieuDatHang_BUS
{
    private readonly HC_PhieuDatHang_DAO dao = new HC_PhieuDatHang_DAO();

    // Thêm phiếu đặt hàng với logic gộp chi tiết cùng MaHangHoa
    public string ThemPhieuDatHang(HC_PhieuDatHang_DTO dto, DataTable dtChiTiet)
    {
        if (dto == null) throw new ArgumentNullException(nameof(dto));
        if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
            throw new Exception("Danh sách hàng hóa trống.");

        // Sinh mã
        string maDonDatHang = dao.SinhMaPhieuDatHang();
        dto.MaDonDatHang = maDonDatHang;
        dto.NgayDatHang = dto.NgayDatHang == DateTime.MinValue ? DateTime.Now : dto.NgayDatHang;
        dto.TrangThai = dto.TrangThai; // giữ nguyên trạng thái truyền vào (mặc định 0)

        // Gom chi tiết
        var grouped = new Dictionary<string, (decimal SoLuong, decimal DonGia, string MaPhieuDeXuat)>();
        var prSet = new HashSet<string>();

        bool hasDonGia = dtChiTiet.Columns.Contains("DonGia");
        foreach (DataRow dr in dtChiTiet.Rows)
        {
            if (dr.RowState == DataRowState.Deleted) continue;
            string maHH = Convert.ToString(dr["MaHangHoa"]).Trim();
            if (string.IsNullOrEmpty(maHH)) continue;

            decimal soLuong = dr.Table.Columns.Contains("SoLuong")
                ? Convert.ToDecimal(dr["SoLuong"])
                : 0m;

            decimal donGia = hasDonGia && dr["DonGia"] != DBNull.Value
                ? Convert.ToDecimal(dr["DonGia"])
                : 0m;

            string maPhieuDX = dr.Table.Columns.Contains("MaPhieuDeXuat")
                ? Convert.ToString(dr["MaPhieuDeXuat"]).Trim()
                : string.Empty;

            if (grouped.ContainsKey(maHH))
            {
                var g = grouped[maHH];
                grouped[maHH] = (g.SoLuong + soLuong, g.DonGia > 0 ? g.DonGia : donGia, string.IsNullOrEmpty(maPhieuDX) ? g.MaPhieuDeXuat : maPhieuDX);
            }
            else
            {
                grouped[maHH] = (soLuong, donGia, maPhieuDX);
            }

            if (!string.IsNullOrEmpty(maPhieuDX))
                prSet.Add(maPhieuDX);
        }

        var detailDtos = new List<HC_PhieuDatHangCT_DTO>();
        foreach (var kv in grouped)
        {
            decimal thanhTien = kv.Value.SoLuong * kv.Value.DonGia;
            detailDtos.Add(new HC_PhieuDatHangCT_DTO
            {
                MaDonDatHang = maDonDatHang,
                MaHangHoa = kv.Key,
                MaPhieuDeXuat = kv.Value.MaPhieuDeXuat,
                SoLuong = kv.Value.SoLuong,
                DonGia = kv.Value.DonGia,
                ThanhTien = thanhTien
            });
        }

        // Transactional save (master + details + update PR state)
        dao.SavePhieuDatHangWithDetails(dto, detailDtos, prSet);

        return maDonDatHang;
    }

    // Xóa phiếu đặt hàng (chỉ trạng thái 0)
    public void XoaPhieuDatHang(string maDonDatHang)
    {
        if (string.IsNullOrWhiteSpace(maDonDatHang))
            throw new ArgumentException("Mã phiếu đặt hàng không hợp lệ.", nameof(maDonDatHang));

        DataTable dt = dao.GetPhieuDatHangByMa(maDonDatHang);
        if (dt == null || dt.Rows.Count == 0)
            throw new Exception($"Phiếu đặt hàng {maDonDatHang} không tồn tại.");

        int trangThai = Convert.ToInt32(dt.Rows[0]["TrangThai"]);
        if (trangThai != 0)
            throw new Exception("Chỉ xóa được phiếu ở trạng thái Khởi tạo.");

        dao.XoaPhieuDatHang(maDonDatHang);
    }

    // Lấy danh sách phiếu đặt hàng theo khoảng ngày (dùng SP mới)
    public DataTable GetDanhSachPhieuDatHang_ByDate(DateTime? tuNgay, DateTime? denNgay)
    {
        return dao.GetDonDatHang_ByDate(tuNgay, denNgay);
    }

    public DataTable GetChiTietDonDatHang(string maDonDatHang)
    {
        if (string.IsNullOrWhiteSpace(maDonDatHang)) throw new ArgumentException("Mã đơn đặt hàng không hợp lệ.");
        return dao.GetChiTietDonDatHang(maDonDatHang);
    }

    /// <summary>
    /// Kiểm tra tồn tại đơn đặt hàng
    /// </summary>
    public bool KiemTraTonTai(string maDonDatHang)
    {
        if (string.IsNullOrWhiteSpace(maDonDatHang))
            return false;

        return dao.CheckExists(maDonDatHang);
    }

    /// <summary>
    /// Chuyển trạng thái đơn đặt hàng
    /// </summary>
    public bool ChuyenTrangThai(
        string maDonDatHang,
        int trangThaiMoi,
        string nguoiThucHien,
        out string thongBao)
    {
        thongBao = string.Empty;

        if (string.IsNullOrWhiteSpace(maDonDatHang))
        {
            thongBao = "Mã đơn đặt hàng không hợp lệ";
            return false;
        }

        if (string.IsNullOrWhiteSpace(nguoiThucHien))
        {
            thongBao = "Người thực hiện không hợp lệ";
            return false;
        }

        int result = dao.UpdateTrangThai(
            maDonDatHang,
            (int)trangThaiMoi,
            nguoiThucHien
        );

        switch (result)
        {
            case 0:
                thongBao = "Chuyển trạng thái thành công";
                return true;

            case -1:
                thongBao = "Không tồn tại đơn đặt hàng";
                return false;

            case -2:
                thongBao = "Trạng thái không hợp lệ";
                return false;

            default:
                thongBao = "Lỗi xử lý dữ liệu";
                return false;
        }
    }

    /// <summary>
    /// Lấy danh sách đơn đặt hàng theo khoảng ngày và trạng thái
    /// </summary>
    /// <param name="tuNgay"></param>
    /// <param name="denNgay"></param>
    /// <param name="trangThai"></param>
    /// <returns></returns>
    public DataTable GetDanhSachPhieuDatHang_ByDate_TrangThai(
    DateTime? tuNgay,
    DateTime? denNgay,
    int? trangThai)
    {
        int? trangThaiValue = null;

        if (trangThai.HasValue)
            trangThaiValue = (int)trangThai.Value;

        return dao.GetDanhSachDonDatHang_ByDate_TrangThai(
            tuNgay,
            denNgay,
            trangThaiValue
        );
    }

}