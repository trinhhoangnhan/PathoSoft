/*
    PathoSoft - Nhập kết quả PAP/FNA/GPB
    Cho phép tra cứu số tiêu bản theo dữ liệu thực tế, không phụ thuộc
    độ dài LengSTB hoặc mẫu định dạng hiển thị trên giao diện.
    SQL Server 2017
*/

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDsDaNhanBySoTB
    @SoTieuBan VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
          xn.SoHS, xn.SoBN, xn.HoTen, xn.GioiTinh, '' AS gioi,
          xn.NamSinh AS namsinh, xn.Tuoi AS tuoi, xn.DiaChi, xn.SoTieuBan,
          dv.TenDVu AS tendvu, xn.Nghe, xn.SoNhapVien AS sonhapvien,
          xn.DVuCode AS dvucode, xn.DViChiDinh AS madonvi,
          xn.NgayLayMau AS ngaylaymau, xn.NgayNhan AS ngaynhan,
          xn.ChuanDoan AS chandoan, xn.PPMo AS ppmoid, xn.PTVien AS ptvid,
          xn.BSiChiDinh, xn.bKetQua1, xn.bKetQua2, xn.IDDViGuiMau,
          xn.DViChiDinh, xn.IDDViGuiMau AS MaDonVi, xn.SoXanh,
          xn.BSiChiDinh AS idbscd, '' AS KQ, xn.LanMo,
          xn.ChatBP AS chatbp, xn.DienThoai, xn.LoaiBN, xn.SlgMau,
          xn.NgayChiDInh, xn.Para, xn.DoiTuong, xn.DonGia, xn.IDDoiTac,
          xn.IDNhanVienSale, xn.TyleCK, xn.DienGiaiPPMo, xn.IDMarker,
          loai.IDLoai, loai.IDLoai AS IDLoaiDVu, loai.LengSTB, loai.MaSo,
          xn.DDCoDinhMau, xn.SlgLo, xn.IDCoQuan AS IDMoTang,
          xn.IDNoiThucHien, nth.MaNoiThucHien, nth.TenNoiThucHien,
          xn.IDKichThuocMau, kt.MaKichThuocMau, kt.TenKichThuocMau,
          xn.NguoiNhan
    FROM dbo.GPB_NHANMAU AS xn
    LEFT JOIN dbo.GPB_DICHVU AS dv ON xn.DVuCode = dv.DVuCode
    INNER JOIN dbo.GPB_LOAI AS loai ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS nth ON nth.IDNoiThucHien = xn.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS kt ON kt.IDKichThuocMau = xn.IDKichThuocMau
    WHERE xn.SoTieuBan = LTRIM(RTRIM(@SoTieuBan));
END;
GO
