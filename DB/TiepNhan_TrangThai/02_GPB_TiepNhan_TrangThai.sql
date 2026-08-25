/*
    Bổ sung lọc trạng thái cho màn hình tiếp nhận GPB
    SQL Server 2017

    Quy ước UI:
      0 = Chưa xác nhận  -> GPB_DSYEUCAUDVU.TrangThai = 0
      1 = Đã nhận        -> GPB_NHANMAU.bKetQua1 = 0
      2 = Đã có KQ       -> GPB_NHANMAU.bKetQua1 = 1
*/
GO

/* ============================================================
   1. Sửa SP hiện tại: phân biệt Đã nhận/chưa KQ và Đã có KQ
   @kq = 0: chưa có kết quả
   @kq = 1: đã có kết quả
   ============================================================ */
ALTER PROCEDURE [dbo].[usp_GPB_GetDsDaNhan]
    @tungay AS VARCHAR(10),
    @denngay AS VARCHAR(10),
    @loaiBN AS SMALLINT,
    @kq AS SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE;
    DECLARE @DenNgayDate DATE;

    SET @TuNgayDate = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    SET @DenNgayDate = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          xn.HoTen AS hoten
        , xn.GioiTinh AS gioi
        , '' AS gioitinh
        , xn.NamSinh AS namsinh
        , xn.Tuoi AS tuoi
        , xn.Nghe AS Nghe
        , xn.SoHS AS sohs
        , xn.SoBN AS sobn
        , xn.SoNhapVien AS sonhapvien
        , xn.DVuCode AS dvucode
        , pl.IDLoai
        , ddv.TenDonVi AS tendonvi
        , xn.DViChiDinh AS madonvi
        , xn.NgayLayMau AS ngaylaymau
        , xn.NgayNhan AS ngaynhan
        , xn.ChuanDoan AS chandoan
        , xn.PPMo AS ppmoid
        , xn.PTVien AS ptvid
        , xn.bKetQua1
        , xn.bKetQua2
        , xn.IDDViGuiMau
        , xn.SoXanh
        , xn.BSiChiDinh AS idbscd
        , dv.TenDVu AS tendvu
        , xn.SoTien AS sotien
        , '' AS KQ
        , xn.DiaChi AS diachi
        , xn.SoTieuBan
        , xn.LanMo
        , xn.ChatBP AS chatbp
        , xn.DienThoai
        , xn.SlgMau AS SoluongBP
        , xn.NgayGioCDMau AS NgGioCoDinh
        , xn.DDCoDinhMau AS IDdungdichcd
        , '' AS ngaytao
        , xn.NgayTraKQ
        , xn.para
        , xn.NgayChiDInh
        , xn.DoiTuong
        , xn.DonGia
        , xn.IDDoiTac
        , xn.SlgMau
        , ISNULL(xn.IDNhanVienSale, 0) AS IDNhanVienSale
        , ISNULL(xn.TyleCK, 0) AS TyleCK
        , xn.DienGiaiPPMo
        , dv.TenDVu
        , dv.TenDV_Short
        , dt.FullName AS TenDoiTac
        , xn.IDMarker
        , 0 AS ChonFile
        , xn.isScanedFile
        , xn.SlgLo
        , xn.IDCoQuan AS IDMoTang
    FROM dbo.GPB_NHANMAU AS xn
    INNER JOIN dbo.GPB_DICHVU AS dv
        ON xn.DVuCode = dv.DVuCode
    LEFT JOIN dbo.GPB_PHANLOAIDVU AS pl
        ON dv.DVuCode = pl.DVuCode
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv
        ON xn.DViChiDinh = ddv.MaDonVi
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON xn.IDDoiTac = dt.IDDoiTac
    WHERE xn.NgayNhan >= @TuNgayDate
      AND xn.NgayNhan < DATEADD(DAY, 1, @DenNgayDate)
      AND
      (
            (@kq = 0 AND ISNULL(xn.bKetQua1, 0) = 0)
         OR (@kq = 1 AND ISNULL(xn.bKetQua1, 0) = 1)
         OR (@kq NOT IN (0, 1))
      )
    ORDER BY dt.TenDoiTac, xn.DViChiDinh, xn.SoTieuBan;
END
GO

/* ============================================================
   2. Danh sách CHƯA XÁC NHẬN từ bảng import.
   Trả về alias/cấu trúc tương thích với usp_GPB_GetDsDaNhan
   để frmTiepNhan dùng chung GridView và logic mapping hiện tại.
   ============================================================ */
IF OBJECT_ID(N'dbo.usp_GPB_GetDsChuaXacNhan', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.usp_GPB_GetDsChuaXacNhan AS BEGIN SET NOCOUNT ON; END');
GO

ALTER PROCEDURE dbo.usp_GPB_GetDsChuaXacNhan
    @tungay AS VARCHAR(10),
    @denngay AS VARCHAR(10),
    @loaiBN AS SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE;
    DECLARE @DenNgayDate DATE;

    SET @TuNgayDate = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    SET @DenNgayDate = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          yc.ID AS IDYeuCau
        , yc.HoTenBenhNhan AS hoten
        , yc.GioiTinh AS gioi
        , '' AS gioitinh
        , yc.NamSinh AS namsinh
        , YEAR(GETDATE()) - yc.NamSinh AS tuoi
        , CAST(N'' AS NVARCHAR(100)) AS Nghe
        , yc.SoPhieu AS sohs
        , yc.MaBenhNhan AS sobn
        , ISNULL(yc.MaVaoVien, '') AS sonhapvien
        , yc.IDDichVu AS dvucode
        , pl.IDLoai
        , COALESCE(ddv.TenDonVi, yc.TenDonViGuiMau, N'') AS tendonvi
        , ISNULL(yc.IDDonViGuiMau, '') AS madonvi
        , yc.NgayLayMau AS ngaylaymau
        , COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) AS ngaynhan
        , yc.ChanDoanLamSang AS chandoan
        , CAST('' AS VARCHAR(50)) AS ppmoid
        , CAST('' AS VARCHAR(50)) AS ptvid
        , CAST(0 AS BIT) AS bKetQua1
        , CAST(0 AS BIT) AS bKetQua2
        , ISNULL(yc.IDDonViGuiMau, '') AS IDDViGuiMau
        , CAST('' AS VARCHAR(50)) AS SoXanh
        , ISNULL(yc.IDBacSiChiDinh, '') AS idbscd
        , yc.TenBacSiChiDinh AS TenBacSiChiDinh
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS tendvu
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS sotien
        , CAST('' AS NVARCHAR(10)) AS KQ
        , yc.DiaChi AS diachi
        , CAST('' AS VARCHAR(50)) AS SoTieuBan
        , CAST(1 AS INT) AS LanMo
        , yc.MieuTaBenhPham AS chatbp
        , yc.DienThoai
        , ISNULL(yc.SoLuongMau, 1) AS SoluongBP
        , yc.NgayLayMau AS NgGioCoDinh
        , ISNULL(yc.IDDungDichCoDinh, '') AS IDdungdichcd
        , yc.CDate AS ngaytao
        , CAST(NULL AS DATETIME) AS NgayTraKQ
        , yc.Para AS para
        , COALESCE(yc.NgayGuiMau, yc.CDate) AS NgayChiDInh
        , CAST(1 AS INT) AS DoiTuong
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS DonGia
        , ISNULL(ddv.IDDoiTac, 100) AS IDDoiTac
        , ISNULL(yc.SoLuongMau, 1) AS SlgMau
        , CAST(0 AS INT) AS IDNhanVienSale
        , CAST(0 AS INT) AS TyleCK
        , CAST(N'' AS NVARCHAR(500)) AS DienGiaiPPMo
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS TenDVu
        , COALESCE(dv.TenDV_Short, yc.TenDichVu) AS TenDV_Short
        , dt.FullName AS TenDoiTac
        , CAST('' AS VARCHAR(200)) AS IDMarker
        , CAST(0 AS INT) AS ChonFile
        , CAST(0 AS BIT) AS isScanedFile
        , CAST(0 AS INT) AS SlgLo
        , CAST(0 AS INT) AS IDMoTang
        , yc.GhiChu AS SNote
    FROM dbo.GPB_DSYEUCAUDVU AS yc
    LEFT JOIN dbo.GPB_DICHVU AS dv
        ON CONVERT(VARCHAR(50), dv.DVuCode) = yc.IDDichVu
    LEFT JOIN dbo.GPB_PHANLOAIDVU AS pl
        ON dv.DVuCode = pl.DVuCode
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv
        ON CONVERT(VARCHAR(50), ddv.MaDonVi) = yc.IDDonViGuiMau
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON ddv.IDDoiTac = dt.IDDoiTac
    WHERE yc.TrangThai = 0
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) >= @TuNgayDate
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) < DATEADD(DAY, 1, @DenNgayDate)
    ORDER BY COALESCE(dt.FullName, N''), yc.CDate, yc.ID;
END
GO

/* ============================================================
   3. Sau khi tiếp nhận thành công vào GPB_NHANMAU,
      cập nhật bản ghi nguồn GPB_DSYEUCAUDVU = Đã nhận.
   ============================================================ */
IF OBJECT_ID(N'dbo.usp_GPB_DSYEUCAUDVU_UpdateTrangThai', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.usp_GPB_DSYEUCAUDVU_UpdateTrangThai AS BEGIN SET NOCOUNT ON; END');
GO

ALTER PROCEDURE dbo.usp_GPB_DSYEUCAUDVU_UpdateTrangThai
    @ID INT,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @TrangThai NOT IN (0, 1, 2)
    BEGIN
        RAISERROR(N'Trạng thái không hợp lệ. Chỉ chấp nhận 0, 1 hoặc 2.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.GPB_DSYEUCAUDVU
       SET TrangThai = @TrangThai
     WHERE ID = @ID;

    SELECT CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS Success;
END
GO
