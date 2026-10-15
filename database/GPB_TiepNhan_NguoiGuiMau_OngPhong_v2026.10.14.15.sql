-- File: database/GPB_TiepNhan_NguoiGuiMau_OngPhong_v2026.10.14.15.sql
-- Version: v2026.10.14.15
-- Updated: 2026-10-14
-- Changes: Add optional sender/tube Unicode text, persist it on receiving/update,
--          and return it in both receiving searches. Existing signed-result locks remain.
-- Run this script on the GPB database before deploying the updated application.
-- Safe to rerun: existing columns/data remain. Old update callers omit these fields
-- or pass NULL to preserve existing values; an explicit empty string clears a value.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.GPB_NHANMAU', N'U') IS NULL
    THROW 52230, N'Không tìm thấy bảng dbo.GPB_NHANMAU trong database hiện tại.', 1;

IF COL_LENGTH(N'dbo.GPB_NHANMAU', N'NguoiGuiMau') IS NULL
    ALTER TABLE dbo.GPB_NHANMAU ADD NguoiGuiMau NVARCHAR(500) NULL;

IF COL_LENGTH(N'dbo.GPB_NHANMAU', N'OngPhong') IS NULL
    ALTER TABLE dbo.GPB_NHANMAU ADD OngPhong NVARCHAR(500) NULL;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_InsertDaXacNhan]
 @IDChiTietChiDinh BIGINT = NULL
,@SoHS VARCHAR(20)
,@SoBN VARCHAR(20)
,@SoNhapVien VARCHAR(20)
,@LoaiBN INT
,@HoTen NVARCHAR(150)
,@NamSinh INT
,@GioiTinh BIT
,@NgayLayMau VARCHAR(30)
,@NgayNhan VARCHAR(30)
,@ChuanDoan NVARCHAR(900)
,@DViChiDinh NVARCHAR(20)
,@PTVien NVARCHAR(50)
,@DVuCode VARCHAR(30)
,@DViThucHien NVARCHAR(30)
,@BSiChiDinh INT
,@Nghe NVARCHAR(50)
,@IDDViGuiMau NVARCHAR(20)
,@ThanhTien INT = 0
,@DiaChi NVARCHAR(850) = N''
,@SoTieuBan VARCHAR(20)
,@Tuoi INT = 0
,@ChatBP NVARCHAR(1050) = N''
,@DienThoai VARCHAR(22) = ''
,@NgayGioCDMau VARCHAR(50) = ''
,@SlgMau INT = 0
,@DDCoDinhMau INT = 0
,@Slg INT = 0
,@NgayDongTien VARCHAR(30)
,@NgayChiDinh VARCHAR(30)
,@PPMo VARCHAR(50) = ''
,@Para VARCHAR(10) = ''
,@DoiTuong INT = 0
,@DonGia INT = 0
,@DoiTac INT = 0
,@Ver VARCHAR(550) = ''
,@IDNhanVienSale INT = 0
,@TyleCK INT = 0
,@DienGiaiPPMo NVARCHAR(500) = N''
,@ListMarker VARCHAR(500) = ''
,@SlgLo INT = 0
,@IDMoTang INT = 0
,@IDNoiThucHien INT = 0
,@IDKichThuocMau INT = 0
,@NguoiNhan NVARCHAR(500) = N''
,@NguoiGuiMau NVARCHAR(500) = NULL
,@OngPhong NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Tuoi = YEAR(GETDATE()) - @NamSinh;

    INSERT dbo.GPB_NHANMAU
    (
        IDChiTietChiDinh, SoHS, SoBN, SoNhapVien, LoaiBN, HoTen,
        NamSinh, GioiTinh, NgayLayMau, NgayNhan, ChuanDoan, DVuCode,
        DViThucHien, BSiChiDinh, Nghe, IDDViGuiMau, SoTien, DiaChi,
        SoTieuBan, Tuoi, ChatBP, DienThoai, NgayGioCDMau, SlgMau,
        DDCoDinhMau, Slg, NgayDongTien, PTVien, NgayChiDinh,
        DViChiDinh, PPMo, Para, DoiTuong, DonGia, IDDoiTac, CVer,
        IDNhanVienSale, TyleCK, DienGiaiPPMo, IDMarker, IDCoQuan, SlgLo,
        IDNoiThucHien, IDKichThuocMau, NguoiNhan, NguoiGuiMau, OngPhong
    )
    VALUES
    (
        @IDChiTietChiDinh, @SoHS, @SoBN, @SoNhapVien, @LoaiBN, @HoTen,
        @NamSinh, @GioiTinh, @NgayLayMau, @NgayNhan, @ChuanDoan, @DVuCode,
        @DViThucHien, @BSiChiDinh, @Nghe, @IDDViGuiMau, @ThanhTien, @DiaChi,
        @SoTieuBan, @Tuoi, @ChatBP, @DienThoai, GETDATE(), @SlgMau,
        @DDCoDinhMau, @Slg, @NgayDongTien, @PTVien, @NgayChiDinh,
        @DViChiDinh, ISNULL(@PPMo, ''), @Para, @DoiTuong, @DonGia, @DoiTac, @Ver,
        ISNULL(@IDNhanVienSale, 0), ISNULL(@TyleCK, 0), ISNULL(@DienGiaiPPMo, N''),
        @ListMarker, ISNULL(@IDMoTang, 0), @SlgLo,
        NULLIF(@IDNoiThucHien, 0), NULLIF(@IDKichThuocMau, 0), NULLIF(@NguoiNhan, N''),
        NULLIF(LTRIM(RTRIM(@NguoiGuiMau)), N''), NULLIF(LTRIM(RTRIM(@OngPhong)), N'')
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_Upd_DaXacNhan
 @HoTen NVARCHAR(150)
,@NamSinh INT
,@GioiTinh BIT
,@NgayLayMau VARCHAR(30)
,@NgayNhan VARCHAR(30)
,@ChuanDoan NVARCHAR(900)
,@DViChiDinh NVARCHAR(900)
,@PTVien NVARCHAR(50)
,@DVuCode VARCHAR(30)
,@BSiChiDinh INT
,@Nghe NVARCHAR(50)
,@IDDViGuiMau NVARCHAR(50)
,@SoTien INT
,@DiaChi NVARCHAR(850) = N''
,@SoTieuBan VARCHAR(100)
,@Tuoi INT = 0
,@ChatBP NVARCHAR(1050) = N''
,@DienThoai VARCHAR(22) = ''
,@NgayGioCDMau VARCHAR(50) = ''
,@SlgMau INT = 0
,@DDCoDinhMau INT = 0
,@SoBN VARCHAR(20)
,@SoHS VARCHAR(20)
,@SoNhapVien VARCHAR(20)
,@PPMo VARCHAR(50) = ''
,@Para VARCHAR(10) = ''
,@DoiTuong INT = 0
,@DonGia INT = 0
,@DoiTac INT = 0
,@Ver VARCHAR(550) = 'TEST'
,@IDNhanVienSale INT = 0
,@TyleCK INT = 0
,@DienGiaiPPMo NVARCHAR(500) = N''
,@SlgLo INT = 0
,@IDMoTang INT = 0
,@IDNoiThucHien INT = 0
,@IDKichThuocMau INT = 0
,@NguoiNhan NVARCHAR(500) = N''
,@ListMarker VARCHAR(500) = ''
,@ViTriLayMau NVARCHAR(500) = N''
,@NguoiGuiMau NVARCHAR(500) = NULL
,@OngPhong NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SoTieuBanChuan VARCHAR(100) = LTRIM(RTRIM(ISNULL(@SoTieuBan, '')));
    DECLARE @NgayLayMauValue DATETIME = TRY_CONVERT(DATETIME, NULLIF(LTRIM(RTRIM(@NgayLayMau)), ''), 120);
    DECLARE @NgayNhanValue DATETIME = TRY_CONVERT(DATETIME, NULLIF(LTRIM(RTRIM(@NgayNhan)), ''), 120);
    DECLARE @LoaiDichVuCu INT;
    DECLARE @LoaiDichVuMoi INT;

    IF @NgayLayMauValue IS NULL OR @NgayNhanValue IS NULL
        THROW 52206, N'Ngày lấy mẫu hoặc ngày nhận mẫu không hợp lệ.', 1;

    IF @NgayNhanValue < @NgayLayMauValue
        THROW 52207, N'Ngày nhận mẫu phải lớn hơn ngày lấy mẫu.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        SELECT @LoaiDichVuCu = dv.IDLoaiDVu
        FROM dbo.GPB_NHANMAU AS nm WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.GPB_DICHVU AS dv ON dv.DVuCode = nm.DVuCode
        WHERE nm.SoTieuBan = @SoTieuBanChuan;

        IF @@ROWCOUNT = 0
            THROW 52208, N'Không tìm thấy hồ sơ nhận mẫu cần cập nhật.', 1;

        SELECT @LoaiDichVuMoi = dv.IDLoaiDVu
        FROM dbo.GPB_DICHVU AS dv
        WHERE dv.DVuCode = @DVuCode
          AND ISNULL(dv.Xoa, 0) = 0;

        IF @LoaiDichVuMoi IS NULL
            THROW 52209, N'Dịch vụ cập nhật không tồn tại hoặc đã ngừng sử dụng.', 1;

        IF ISNULL(@LoaiDichVuCu, -1) <> ISNULL(@LoaiDichVuMoi, -2)
            THROW 52210, N'Chỉ được đổi sang dịch vụ cùng loại với dịch vụ đã tiếp nhận.', 1;

        IF EXISTS
        (
            SELECT 1 FROM dbo.GPB_KETQUAGPB WITH (UPDLOCK, HOLDLOCK)
            WHERE SoTieuBan = @SoTieuBanChuan
              AND (ISNULL(isPhatHanh, 0) <> 0 OR ISNULL(isKySo, 0) <> 0)
        )
        OR EXISTS
        (
            SELECT 1 FROM dbo.GPB_KQBENHPAP WITH (UPDLOCK, HOLDLOCK)
            WHERE SoTieuBan = @SoTieuBanChuan
              AND (ISNULL(isPhatHanh, 0) <> 0 OR ISNULL(isKySo, 0) <> 0)
        )
            THROW 52211, N'Số tiêu bản đã ký số hoặc phát hành kết quả nên không được cập nhật thông tin.', 1;

        UPDATE dbo.GPB_NHANMAU
        SET DVuCode = @DVuCode,
            HoTen = @HoTen,
            NamSinh = @NamSinh,
            GioiTinh = @GioiTinh,
            DiaChi = @DiaChi,
            Nghe = @Nghe,
            NgayLayMau = @NgayLayMauValue,
            NgayNhan = @NgayNhanValue,
            ChuanDoan = @ChuanDoan,
            DViChiDinh = @DViChiDinh,
            PTVien = @PTVien,
            BSiChiDinh = @BSiChiDinh,
            IDDViGuiMau = @IDDViGuiMau,
            SoTien = @SoTien,
            Tuoi = @Tuoi,
            ChatBP = @ChatBP,
            ViTriLayMau = NULLIF(LTRIM(RTRIM(@ViTriLayMau)), N''),
            DienThoai = @DienThoai,
            NgayGioCDMau = NULLIF(@NgayGioCDMau, ''),
            SlgMau = @SlgMau,
            DDCoDinhMau = @DDCoDinhMau,
            SoHS = @SoHS,
            SoBN = @SoBN,
            SoNhapVien = @SoNhapVien,
            PPMo = ISNULL(@PPMo, ''),
            Para = @Para,
            DoiTuong = @DoiTuong,
            DonGia = @DonGia,
            IDDoiTac = @DoiTac,
            UpdDate = GETDATE(),
            UpdHost = HOST_NAME(),
            UpdVer = @Ver,
            UserUpd = LEFT(SUSER_SNAME(), 50),
            IDNhanVienSale = ISNULL(@IDNhanVienSale, 0),
            TyleCK = ISNULL(@TyleCK, 0),
            DienGiaiPPMo = ISNULL(@DienGiaiPPMo, N''),
            IDCoQuan = ISNULL(@IDMoTang, 0),
            SlgLo = @SlgLo,
            IDMarker = NULLIF(@ListMarker, ''),
            IDNoiThucHien = NULLIF(@IDNoiThucHien, 0),
            IDKichThuocMau = NULLIF(@IDKichThuocMau, 0),
            NguoiNhan = NULLIF(@NguoiNhan, N''),
            NguoiGuiMau = CASE WHEN @NguoiGuiMau IS NULL THEN NguoiGuiMau
                ELSE NULLIF(LTRIM(RTRIM(@NguoiGuiMau)), N'') END,
            OngPhong = CASE WHEN @OngPhong IS NULL THEN OngPhong
                ELSE NULLIF(LTRIM(RTRIM(@OngPhong)), N'') END
        WHERE SoTieuBan = @SoTieuBanChuan;

        IF @@ROWCOUNT <> 1
            THROW 52212, N'Cập nhật hồ sơ nhận mẫu không thành công.', 1;

        UPDATE dbo.GPB_KETQUAGPB
        SET SoBN = @SoBN
        WHERE SoTieuBan = @SoTieuBanChuan;

        UPDATE dbo.GPB_KQBENHPAP
        SET SoHS = @SoHS,
            SoPhieu = @SoBN
        WHERE SoTieuBan = @SoTieuBanChuan;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_GetDsDaNhan]
    @tungay VARCHAR(10),
    @denngay VARCHAR(10),
    @loaiBN SMALLINT,
    @kq SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE = TRY_CONVERT(DATE, STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-'));
    DECLARE @DenNgayDate DATE = TRY_CONVERT(DATE, STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-'));

    IF @TuNgayDate IS NULL OR @DenNgayDate IS NULL
        THROW 52213, N'Khoảng ngày tìm kiếm không hợp lệ.', 1;

    SELECT
          xn.HoTen AS hoten, xn.GioiTinh AS gioi, '' AS gioitinh,
          xn.NamSinh AS namsinh, xn.Tuoi AS tuoi, xn.Nghe,
          xn.SoHS AS sohs, xn.SoBN AS sobn, xn.SoNhapVien AS sonhapvien,
          xn.DVuCode AS dvucode, loai.IDLoai, dv.IDLoaiDVu,
          ddv.TenDonVi AS tendonvi, xn.DViChiDinh AS madonvi,
          xn.NgayLayMau AS ngaylaymau, xn.NgayNhan AS ngaynhan,
          xn.ChuanDoan AS chandoan, xn.PPMo AS ppmoid, xn.PTVien AS ptvid,
          xn.bKetQua1, xn.bKetQua2, xn.IDDViGuiMau, xn.SoXanh,
          xn.BSiChiDinh AS idbscd, dv.TenDVu AS tendvu, xn.SoTien AS sotien,
          '' AS KQ, xn.DiaChi AS diachi, xn.SoTieuBan, xn.LanMo,
          xn.ChatBP AS chatbp, xn.ViTriLayMau, xn.DienThoai,
          xn.SlgMau AS SoluongBP, xn.NgayGioCDMau AS NgGioCoDinh,
          xn.DDCoDinhMau AS IDdungdichcd, '' AS ngaytao,
          xn.NgayTraKQ, xn.Para, xn.NgayChiDInh, xn.DoiTuong,
          xn.DonGia, xn.IDDoiTac, xn.SlgMau,
          ISNULL(xn.IDNhanVienSale, 0) AS IDNhanVienSale,
          ISNULL(xn.TyleCK, 0) AS TyleCK, xn.DienGiaiPPMo,
          dv.TenDVu, dv.TenDV_Short, dt.FullName AS TenDoiTac,
          xn.IDMarker, 0 AS ChonFile, xn.isScanedFile, xn.SlgLo,
          xn.IDCoQuan AS IDMoTang, xn.IDChiTietChiDinh,
          xn.IDNoiThucHien, nth.MaNoiThucHien, nth.TenNoiThucHien,
          xn.IDKichThuocMau, kt.MaKichThuocMau, kt.TenKichThuocMau,
          xn.NguoiNhan,
          CONVERT(BIT, CASE WHEN ISNULL(xn.bKetQua1, 0) = 1
                                OR ISNULL(xn.bKetQua2, 0) = 1
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB kq WHERE kq.SoTieuBan = xn.SoTieuBan)
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP pap WHERE pap.SoTieuBan = xn.SoTieuBan)
                            THEN 1 ELSE 0 END) AS CoKetQua,
          CONVERT(BIT, CASE WHEN EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB kq WHERE kq.SoTieuBan = xn.SoTieuBan AND ISNULL(kq.isPhatHanh, 0) = 1)
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP pap WHERE pap.SoTieuBan = xn.SoTieuBan AND ISNULL(pap.isPhatHanh, 0) = 1)
                            THEN 1 ELSE 0 END) AS DaPhatHanh,
          xn.NguoiGuiMau, xn.OngPhong
    FROM dbo.GPB_NHANMAU AS xn
    INNER JOIN dbo.GPB_DICHVU AS dv ON xn.DVuCode = dv.DVuCode
    LEFT JOIN dbo.GPB_LOAI AS loai ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv ON xn.DViChiDinh = ddv.MaDonVi
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt ON xn.IDDoiTac = dt.IDDoiTac
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS nth ON nth.IDNoiThucHien = xn.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS kt ON kt.IDKichThuocMau = xn.IDKichThuocMau
    WHERE xn.NgayNhan >= @TuNgayDate
      AND xn.NgayNhan < DATEADD(DAY, 1, @DenNgayDate)
      AND
      (
            (@kq = 0 AND ISNULL(xn.bKetQua1, 0) = 0)
         OR (@kq = 1 AND ISNULL(xn.bKetQua1, 0) = 1)
         OR (@kq NOT IN (0, 1))
      )
    ORDER BY dt.FullName, xn.DViChiDinh, xn.SoTieuBan;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_GetDsDaNhanBySoTB]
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
          xn.ChatBP AS chatbp, xn.ViTriLayMau, xn.DienThoai,
          xn.LoaiBN, xn.SlgMau, xn.NgayChiDInh, xn.Para,
          xn.DoiTuong, xn.DonGia, xn.IDDoiTac, xn.IDNhanVienSale,
          xn.TyleCK, xn.DienGiaiPPMo, xn.IDMarker,
          loai.IDLoai, dv.IDLoaiDVu, loai.LengSTB, loai.MaSo,
          xn.DDCoDinhMau, xn.SlgLo, xn.IDCoQuan AS IDMoTang,
          xn.IDChiTietChiDinh,
          xn.IDNoiThucHien, nth.MaNoiThucHien, nth.TenNoiThucHien,
          xn.IDKichThuocMau, kt.MaKichThuocMau, kt.TenKichThuocMau,
          xn.NguoiNhan,
          CONVERT(BIT, CASE WHEN ISNULL(xn.bKetQua1, 0) = 1
                                OR ISNULL(xn.bKetQua2, 0) = 1
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB kq WHERE kq.SoTieuBan = xn.SoTieuBan)
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP pap WHERE pap.SoTieuBan = xn.SoTieuBan)
                            THEN 1 ELSE 0 END) AS CoKetQua,
          CONVERT(BIT, CASE WHEN EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB kq WHERE kq.SoTieuBan = xn.SoTieuBan AND ISNULL(kq.isPhatHanh, 0) = 1)
                                OR EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP pap WHERE pap.SoTieuBan = xn.SoTieuBan AND ISNULL(pap.isPhatHanh, 0) = 1)
                            THEN 1 ELSE 0 END) AS DaPhatHanh,
          xn.NguoiGuiMau, xn.OngPhong
    FROM dbo.GPB_NHANMAU AS xn
    LEFT JOIN dbo.GPB_DICHVU AS dv ON xn.DVuCode = dv.DVuCode
    INNER JOIN dbo.GPB_LOAI AS loai ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS nth ON nth.IDNoiThucHien = xn.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS kt ON kt.IDKichThuocMau = xn.IDKichThuocMau
    WHERE xn.SoTieuBan = LTRIM(RTRIM(@SoTieuBan));
END;
GO
