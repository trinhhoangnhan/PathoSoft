USE [GPB_PathoSoft]
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/*
    PathoSoft v1.2.0 - nâng cấp database hiện hữu cho tích hợp HIS.
    Sao lưu database trước khi chạy. Script có thể chạy lại an toàn.
*/
BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.GPB_NHANMAU', 'IDChiTietChiDinh') IS NULL
        ALTER TABLE dbo.GPB_NHANMAU ADD IDChiTietChiDinh BIGINT NULL;

    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'MaKhoa') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD MaKhoa VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'TenKhoa') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD TenKhoa NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'MaNhanVien') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD MaNhanVien VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD TrangThaiHIS INT NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD NgayDongBoHIS DATETIME NULL;
    ALTER TABLE dbo.utb_DM_BacSi_BV ALTER COLUMN TenBacSi NVARCHAR(500) NULL;

    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'MaKhoaCha') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD MaKhoaCha VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'LoaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD LoaiHIS NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD TrangThaiHIS INT NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'NgayCapNhatHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD NgayCapNhatHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD NgayDongBoHIS DATETIME NULL;

    IF COL_LENGTH('dbo.GPB_DICHVU', 'MaNhomDichVu') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD MaNhomDichVu VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'TenNhomDichVu') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD TenNhomDichVu NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'DonViTinh') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD DonViTinh NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD TrangThaiHIS INT NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'NgayCapNhatHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD NgayCapNhatHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD NgayDongBoHIS DATETIME NULL;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID('dbo.GPB_NHANMAU')
          AND name = 'UX_GPB_NHANMAU_IDChiTietChiDinh'
    )
    BEGIN
        IF EXISTS
        (
            SELECT IDChiTietChiDinh
            FROM dbo.GPB_NHANMAU
            WHERE IDChiTietChiDinh IS NOT NULL
            GROUP BY IDChiTietChiDinh
            HAVING COUNT(*) > 1
        )
            THROW 51000, N'Có IDChiTietChiDinh trùng trong GPB_NHANMAU. Hãy xử lý dữ liệu trùng trước khi chạy lại.', 1;

        CREATE UNIQUE NONCLUSTERED INDEX UX_GPB_NHANMAU_IDChiTietChiDinh
            ON dbo.GPB_NHANMAU(IDChiTietChiDinh)
            WHERE IDChiTietChiDinh IS NOT NULL;
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertBacSi
    @MaBacSi VARCHAR(100),
    @HoTen NVARCHAR(500) = NULL,
    @MaKhoa VARCHAR(100) = NULL,
    @TenKhoa NVARCHAR(500) = NULL,
    @MaNhanVien VARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    IF EXISTS (SELECT 1 FROM dbo.utb_DM_BacSi_BV WHERE MaBSi = @MaBacSi)
        UPDATE dbo.utb_DM_BacSi_BV
        SET TenBacSi = COALESCE(NULLIF(@HoTen, N''), TenBacSi),
            MaKhoa = @MaKhoa, TenKhoa = @TenKhoa,
            MaNhanVien = @MaNhanVien, TrangThaiHIS = @TrangThai,
            NgayDongBoHIS = GETDATE()
        WHERE MaBSi = @MaBacSi;
    ELSE
    BEGIN
        INSERT dbo.utb_DM_BacSi_BV
            (MaBSi, TenBacSi, TinhTrang, MaKhoa, TenKhoa,
             MaNhanVien, TrangThaiHIS, NgayDongBoHIS)
        VALUES
            (@MaBacSi, ISNULL(@HoTen, N''), 0, @MaKhoa, @TenKhoa,
             @MaNhanVien, @TrangThai, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertKhoaPhong
    @MaKhoaPhong VARCHAR(100),
    @TenKhoaPhong NVARCHAR(500) = NULL,
    @MaKhoaCha VARCHAR(100) = NULL,
    @Loai NVARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @NgayCapNhat DATETIME = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DVGUIMAU WHERE MaDonVi = @MaKhoaPhong)
        UPDATE dbo.GPB_DVGUIMAU
        SET TenDonVi = COALESCE(NULLIF(@TenKhoaPhong, N''), TenDonVi),
            LoaiDV = 102, IDDoiTac = 100, MaKhoaCha = @MaKhoaCha,
            LoaiHIS = @Loai, TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat, NgayDongBoHIS = GETDATE()
        WHERE MaDonVi = @MaKhoaPhong;
    ELSE
    BEGIN
        INSERT dbo.GPB_DVGUIMAU
            (MaDonVi, TenDonVi, LoaiDV, NgungSD, IDDoiTac,
             MaKhoaCha, LoaiHIS, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaKhoaPhong, ISNULL(@TenKhoaPhong, N''), 102, 0, 100,
             @MaKhoaCha, @Loai, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertDichVu
    @MaDichVu VARCHAR(100),
    @TenDichVu NVARCHAR(1000) = NULL,
    @MaNhomDichVu VARCHAR(100) = NULL,
    @TenNhomDichVu NVARCHAR(500) = NULL,
    @DonViTinh NVARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @NgayCapNhat DATETIME = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    DECLARE @IDLoaiDVu INT = TRY_CONVERT(INT, @MaNhomDichVu);
    IF @IDLoaiDVu IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.GPB_LOAI WHERE IDLoai = @IDLoaiDVu)
        SET @IDLoaiDVu = NULL;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DICHVU WHERE DVuCode = @MaDichVu)
        UPDATE dbo.GPB_DICHVU
        SET TenDVu = COALESCE(NULLIF(@TenDichVu, N''), TenDVu),
            IDLoaiDVu = COALESCE(IDLoaiDVu, @IDLoaiDVu),
            MaNhomDichVu = @MaNhomDichVu,
            TenNhomDichVu = @TenNhomDichVu, DonViTinh = @DonViTinh,
            TrangThaiHIS = @TrangThai, NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE()
        WHERE DVuCode = @MaDichVu;
    ELSE
    BEGIN
        INSERT dbo.GPB_DICHVU
            (DVuCode, TenDVu, DonGia, Xoa, IDDDCoDinh, IDLoaiDVu,
             CDate, TenDV_Short, MaNhomDichVu, TenNhomDichVu,
             DonViTinh, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaDichVu, ISNULL(@TenDichVu, N''), 0, 0, NULL, @IDLoaiDVu,
             GETDATE(), @TenDichVu, @MaNhomDichVu, @TenNhomDichVu,
             @DonViTinh, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END

    SELECT @IDLoaiDVu = IDLoaiDVu
    FROM dbo.GPB_DICHVU
    WHERE DVuCode = @MaDichVu;

    IF @IDLoaiDVu IS NOT NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.GPB_PHANLOAIDVU WHERE dvucode = @MaDichVu)
            UPDATE dbo.GPB_PHANLOAIDVU
            SET IDLoai = @IDLoaiDVu
            WHERE dvucode = @MaDichVu;
        ELSE
            INSERT dbo.GPB_PHANLOAIDVU (dvucode, IDLoai, TrangThai)
            VALUES (@MaDichVu, @IDLoaiDVu, 0);
    END

    IF NOT EXISTS
       (SELECT 1 FROM dbo.GPB_BangGiaDVu WHERE DVuCode = @MaDichVu AND IDDoiTac = 100)
        INSERT dbo.GPB_BangGiaDVu
            (DVuCode, IDDoiTac, GiaDVu, BatDau, KetThuc, ApDung, GhiChu)
        VALUES
            (@MaDichVu, 100, 0, GETDATE(), NULL, 1,
             N'Tự động tạo khi đồng bộ danh mục HIS');
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_InsertDaXacNhan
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
,@PPMo VARCHAR(50)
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
        IDNhanVienSale, TyleCK, DienGiaiPPMo, IDMarker, IDCoQuan, SlgLo
    )
    VALUES
    (
        @IDChiTietChiDinh, @SoHS, @SoBN, @SoNhapVien, @LoaiBN, @HoTen,
        @NamSinh, @GioiTinh, @NgayLayMau, @NgayNhan, @ChuanDoan, @DVuCode,
        @DViThucHien, @BSiChiDinh, @Nghe, @IDDViGuiMau, @ThanhTien, @DiaChi,
        @SoTieuBan, @Tuoi, @ChatBP, @DienThoai, GETDATE(), @SlgMau,
        @DDCoDinhMau, @Slg, @NgayDongTien, @PTVien, @NgayChiDinh,
        @DViChiDinh, @PPMo, @Para, @DoiTuong, @DonGia, @DoiTac, @Ver,
        @IDNhanVienSale, @TyleCK, @DienGiaiPPMo, @ListMarker, @IDMoTang, @SlgLo
    );
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDsBSi_ALLBV
AS
BEGIN
    SET NOCOUNT ON;
    SELECT bs.MaBSi AS ptvid, bs.MaBSi, bs.TenBacSi AS HoTen,
           bs.MaKhoa, bs.TenKhoa, bs.MaNhanVien,
           bs.TrangThaiHIS, bs.NgayDongBoHIS,
           ROW_NUMBER() OVER(ORDER BY bs.MaBSi) AS STT
    FROM dbo.utb_DM_BacSi_BV bs
    WHERE bs.TinhTrang = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DonViGuiMau
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dvi.MaDonVi, dvi.TenDonVi, dvi.LoaiDV, dvi.IDDoiTac,
           dvi.NgungSD, dvi.MaKhoaCha, dvi.LoaiHIS, dvi.TrangThaiHIS,
           dvi.NgayCapNhatHIS, dvi.NgayDongBoHIS,
           CASE dvi.LoaiDV
             WHEN 100 THEN N'Đơn vị gửi mẫu'
             WHEN 101 THEN N'Đơn vị chỉ định'
             WHEN 102 THEN N'Cả hai'
             ELSE N'Khác'
           END AS TenLoaiDV,
           dt.FullName AS TenDoiTac, dt.DiaChi AS DCBenA,
           dt.DienThoai AS DienThoaiBenA,
           dt.NguoiDaiDien AS DaiDienBenA, dt.ChucVu AS ChucVuBenA,
           dt.ThongTinHD
    FROM dbo.GPB_DVGUIMAU dvi
    INNER JOIN dbo.GPB_SYS_DOITAC dt ON dt.IDDoiTac = dvi.IDDoiTac
    WHERE dvi.NgungSD = 0
    ORDER BY dvi.MaDonVi;
END
GO

PRINT N'PathoSoft v1.2.0: nâng cấp tích hợp HIS hoàn tất.';
GO
