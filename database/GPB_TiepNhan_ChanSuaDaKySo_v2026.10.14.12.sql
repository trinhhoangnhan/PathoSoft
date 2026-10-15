-- File: database/GPB_TiepNhan_ChanSuaDaKySo_v2026.10.14.12.sql
-- Version: v2026.10.14.12
-- Updated: 2026-10-14
-- Changes: Treat signed OR published GPB/FNA/PAP results as locked receiving records; enforce this again inside the receiving-update transaction.
-- Run on the GPB database before using the updated application.
-- Existing procedure signatures, receiving validation and update columns are preserved.
-- DaPhatHanh in the existing status DTO means locked by signing or publication; no new DTO/DLL contract is required.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_TiepNhan_GetTrangThaiHuyXacNhan
    @SoTieuBan VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Specimen VARCHAR(100)=LTRIM(RTRIM(ISNULL(@SoTieuBan,'')));
    DECLARE @TonTai BIT=0,@CoKetQua BIT=0,@DaPhatHanh BIT=0,@HisID BIGINT=NULL;
    SELECT @TonTai=1,@HisID=IDChiTietChiDinh FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@Specimen;
    -- Actual result rows are authoritative; stale receiving flags do not block cancellation.
    IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@Specimen)
       OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@Specimen)
        SET @CoKetQua=1;
    IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@Specimen
            AND (ISNULL(isPhatHanh,0)<>0 OR ISNULL(isKySo,0)<>0))
       OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@Specimen
            AND (ISNULL(isPhatHanh,0)<>0 OR ISNULL(isKySo,0)<>0))
        SET @DaPhatHanh=1;
    SELECT @Specimen AS SoTieuBan,@HisID AS IDChiTietChiDinh,
        @TonTai AS TonTai,@CoKetQua AS CoKetQua,@DaPhatHanh AS DaPhatHanh;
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
            NguoiNhan = NULLIF(@NguoiNhan, N'')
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
