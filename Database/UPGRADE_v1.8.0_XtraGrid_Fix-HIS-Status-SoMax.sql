USE [GPB_PathoSoft]
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/*
    PathoSoft v1.8.0
    - Tách trạng thái chữ HIS (TrangThaiHIS) khỏi trạng thái số nội bộ.
    - Quy đổi: Đang sử dụng = 0; Ngưng/Ngừng và giá trị khác = 1.
    - Có thể chạy lại nhiều lần.
*/
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID('dbo.utb_DM_BacSi_BV', 'U') IS NULL
        THROW 51000, N'Không tìm thấy bảng dbo.utb_DM_BacSi_BV.', 1;
    IF OBJECT_ID('dbo.GPB_DVGUIMAU', 'U') IS NULL
        THROW 51000, N'Không tìm thấy bảng dbo.GPB_DVGUIMAU.', 1;
    IF OBJECT_ID('dbo.GPB_DICHVU', 'U') IS NULL
        THROW 51000, N'Không tìm thấy bảng dbo.GPB_DICHVU.', 1;

    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'MaKhoa') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD MaKhoa VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'TenKhoa') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD TenKhoa NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'MaNhanVien') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD MaNhanVien VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChucDanhHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChucDanhHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChucVuHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChucVuHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChungChiHanhNgheHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChungChiHanhNgheHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD TrangThaiHIS NVARCHAR(100) NULL;
    ELSE
        ALTER TABLE dbo.utb_DM_BacSi_BV ALTER COLUMN TrangThaiHIS NVARCHAR(100) NULL;

    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'MaKhoaCha') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD MaKhoaCha VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'LoaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD LoaiHIS NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'NgayCapNhatHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD NgayCapNhatHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD TrangThaiHIS NVARCHAR(100) NULL;
    ELSE
        ALTER TABLE dbo.GPB_DVGUIMAU ALTER COLUMN TrangThaiHIS NVARCHAR(100) NULL;

    IF COL_LENGTH('dbo.GPB_DICHVU', 'MaNhomDichVu') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD MaNhomDichVu VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'TenNhomDichVu') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD TenNhomDichVu NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'DonViTinh') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD DonViTinh NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'NgayCapNhatHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD NgayCapNhatHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD TrangThaiHIS NVARCHAR(100) NULL;
    ELSE
        ALTER TABLE dbo.GPB_DICHVU ALTER COLUMN TrangThaiHIS NVARCHAR(100) NULL;

    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD NgayDongBoHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD NgayDongBoHIS DATETIME NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD NgayDongBoHIS DATETIME NULL;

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
    @TrangThai NVARCHAR(100) = NULL,
    @ChucDanh NVARCHAR(250) = NULL,
    @ChucVu NVARCHAR(250) = NULL,
    @ChungChiHanhNghe NVARCHAR(250) = NULL,
    @TinhTrang INT,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;
    SET @TinhTrang = CASE
        WHEN LTRIM(RTRIM(ISNULL(@TrangThai, N''))) COLLATE Vietnamese_CI_AI = N'Đang sử dụng' THEN 0
        ELSE 1
    END;

    IF EXISTS (SELECT 1 FROM dbo.utb_DM_BacSi_BV WHERE MaBSi = @MaBacSi)
        UPDATE dbo.utb_DM_BacSi_BV
        SET TenBacSi = ISNULL(NULLIF(@HoTen, N''), TenBacSi),
            TinhTrang = @TinhTrang,
            MaKhoa = @MaKhoa,
            TenKhoa = @TenKhoa,
            MaNhanVien = @MaNhanVien,
            TrangThaiHIS = @TrangThai,
            ChucDanhHIS = @ChucDanh,
            ChucVuHIS = @ChucVu,
            ChungChiHanhNgheHIS = @ChungChiHanhNghe,
            NgayDongBoHIS = GETDATE()
        WHERE MaBSi = @MaBacSi;
    ELSE
    BEGIN
        INSERT dbo.utb_DM_BacSi_BV
            (MaBSi, TenBacSi, TinhTrang, MaKhoa, TenKhoa, MaNhanVien,
             TrangThaiHIS, ChucDanhHIS, ChucVuHIS, ChungChiHanhNgheHIS, NgayDongBoHIS)
        VALUES
            (@MaBacSi, ISNULL(@HoTen, N''), @TinhTrang, @MaKhoa, @TenKhoa, @MaNhanVien,
             @TrangThai, @ChucDanh, @ChucVu, @ChungChiHanhNghe, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertKhoaPhong
    @MaKhoaPhong VARCHAR(100),
    @TenKhoaPhong NVARCHAR(500) = NULL,
    @MaKhoaCha VARCHAR(100) = NULL,
    @Loai NVARCHAR(100) = NULL,
    @TrangThai NVARCHAR(100) = NULL,
    @NgayCapNhat DATETIME = NULL,
    @TinhTrang INT,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;
    SET @TinhTrang = CASE
        WHEN LTRIM(RTRIM(ISNULL(@TrangThai, N''))) COLLATE Vietnamese_CI_AI = N'Đang sử dụng' THEN 0
        ELSE 1
    END;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DVGUIMAU WHERE MaDonVi = @MaKhoaPhong)
        UPDATE dbo.GPB_DVGUIMAU
        SET TenDonVi = ISNULL(NULLIF(@TenKhoaPhong, N''), TenDonVi),
            LoaiDV = 102,
            NgungSD = @TinhTrang,
            IDDoiTac = 100,
            MaKhoaCha = @MaKhoaCha,
            LoaiHIS = @Loai,
            TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE()
        WHERE MaDonVi = @MaKhoaPhong;
    ELSE
    BEGIN
        INSERT dbo.GPB_DVGUIMAU
            (MaDonVi, TenDonVi, LoaiDV, NgungSD, IDDoiTac, MaKhoaCha,
             LoaiHIS, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaKhoaPhong, ISNULL(@TenKhoaPhong, N''), 102, @TinhTrang, 100, @MaKhoaCha,
             @Loai, @TrangThai, @NgayCapNhat, GETDATE());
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
    @TrangThai NVARCHAR(100) = NULL,
    @NgayCapNhat DATETIME = NULL,
    @TinhTrang INT,
    @IDLoaiDVuLocal INT = NULL,
    @IDDDCoDinhLocal INT = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;
    SET @TinhTrang = CASE
        WHEN LTRIM(RTRIM(ISNULL(@TrangThai, N''))) COLLATE Vietnamese_CI_AI = N'Đang sử dụng' THEN 0
        ELSE 1
    END;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DICHVU WHERE DVuCode = @MaDichVu)
        UPDATE dbo.GPB_DICHVU
        SET TenDVu = ISNULL(NULLIF(@TenDichVu, N''), TenDVu),
            Xoa = @TinhTrang,
            IDLoaiDVu = COALESCE(@IDLoaiDVuLocal, IDLoaiDVu),
            IDDDCoDinh = COALESCE(@IDDDCoDinhLocal, IDDDCoDinh),
            MaNhomDichVu = @MaNhomDichVu,
            TenNhomDichVu = @TenNhomDichVu,
            DonViTinh = @DonViTinh,
            TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE()
        WHERE DVuCode = @MaDichVu;
    ELSE
    BEGIN
        INSERT dbo.GPB_DICHVU
            (DVuCode, TenDVu, DonGia, Xoa, IDDDCoDinh, IDLoaiDVu, CDate, TenDV_Short,
             MaNhomDichVu, TenNhomDichVu, DonViTinh, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaDichVu, ISNULL(@TenDichVu, N''), 0, @TinhTrang, @IDDDCoDinhLocal,
             @IDLoaiDVuLocal, GETDATE(), @TenDichVu, @MaNhomDichVu, @TenNhomDichVu,
             @DonViTinh, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END

    IF NOT EXISTS (
        SELECT 1 FROM dbo.GPB_BangGiaDVu
        WHERE DVuCode = @MaDichVu AND IDDoiTac = 100)
        INSERT dbo.GPB_BangGiaDVu
            (DVuCode, IDDoiTac, GiaDVu, BatDau, KetThuc, ApDung, GhiChu)
        VALUES
            (@MaDichVu, 100, 0, GETDATE(), NULL, 1,
             N'Tự động tạo khi đồng bộ danh mục HIS');
END
GO

PRINT N'Đã cập nhật kiểu TrangThaiHIS và mapping: Đang sử dụng = 0; Ngưng = 1.';
GO
