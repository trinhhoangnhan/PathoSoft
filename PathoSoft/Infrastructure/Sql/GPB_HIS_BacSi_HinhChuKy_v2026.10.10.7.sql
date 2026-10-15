-- File: PathoSoft/Infrastructure/Sql/GPB_HIS_BacSi_HinhChuKy_v2026.10.10.7.sql
-- Version: v2026.10.10.7
-- Updated: 2026-10-10
-- Changes: Add the local doctor signature PNG path and update the existing HIS doctor upsert procedure; safe to run again.

USE [GPB_PathoSoft];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- Chạy trên database PathoSoft trước khi dùng source v2026.10.10.7.
-- Cột local lưu ĐƯỜNG DẪN PNG, không lưu lại chuỗi ảnh Base64 từ HIS.
IF COL_LENGTH(N'dbo.utb_DM_BacSi_BV', N'NhanVien_HinhChuKy') IS NULL
    ALTER TABLE dbo.utb_DM_BacSi_BV ADD NhanVien_HinhChuKy NVARCHAR(1000) NULL;
GO

ALTER PROCEDURE [dbo].[usp_GPB_HIS_UpsertBacSi]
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
    @WasInserted BIT OUTPUT,
    @NhanVien_HinhChuKy NVARCHAR(1000) = NULL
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
            NhanVien_HinhChuKy = @NhanVien_HinhChuKy,
            NgayDongBoHIS = GETDATE()
        WHERE MaBSi = @MaBacSi;
    ELSE
    BEGIN
        INSERT dbo.utb_DM_BacSi_BV
            (MaBSi, TenBacSi, TinhTrang, MaKhoa, TenKhoa, MaNhanVien,
             TrangThaiHIS, ChucDanhHIS, ChucVuHIS, ChungChiHanhNgheHIS, NhanVien_HinhChuKy, NgayDongBoHIS)
        VALUES
            (@MaBacSi, ISNULL(@HoTen, N''), @TinhTrang, @MaKhoa, @TenKhoa, @MaNhanVien,
             @TrangThai, @ChucDanh, @ChucVu, @ChungChiHanhNghe, @NhanVien_HinhChuKy, GETDATE());
        SET @WasInserted = 1;
    END
END
GO
