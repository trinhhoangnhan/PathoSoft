-- PathoSoft v2026.10.19.11 | Run on the GPB database, SQL Server 2017.
-- Add three read-only procedures. No data/schema/counter change or legacy table restoration.
-- Requires installed two-table runtime v2026.10.19.4 (may already have xxx_ archived tables from .5).
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB', N'U') IS NULL
 OR COL_LENGTH(N'dbo.GPB_LOAI_CAUHINH_STB', N'LaDaySoChinh') IS NULL
 OR OBJECT_ID(N'dbo.GPB_STB_SOMAX', N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_LOAI_DICHVU_V2', N'U') IS NULL
 OR OBJECT_ID(N'dbo.usp_GPB_LOAI_Get_V2', N'P') IS NULL
 OR OBJECT_ID(N'dbo.usp_GPB_STB_SoMax_Get_V2', N'P') IS NULL
 OR OBJECT_ID(N'dbo.usp_GPB_DICHVU_CON_Get_V2', N'P') IS NULL
 OR OBJECT_ID(N'dbo.ufn_GPB_STB_NextAvailable', N'FN') IS NULL
 OR OBJECT_ID(N'dbo.ufn_GPB_STB_Format', N'FN') IS NULL
 OR OBJECT_ID(N'dbo.GPB_PQ_User', N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_DM_BACSI', N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_DM_PHANLOAINHANVIEN', N'U') IS NULL
 THROW 54900, N'Không đúng database GPB hoặc chưa có bộ cấp số hai bảng. Chưa cài đặt SP mới.', 1;

BEGIN TRY
 BEGIN TRANSACTION;
 EXEC sys.sp_executesql N'-- Version: v2026.10.19.11
CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_ResultSignerUsers_Get_V2
    @ReviewerId nvarchar(50) = NULL,
    @ReaderId nvarchar(50) = NULL,
    @ActorLogin nvarchar(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @ReviewerId = NULLIF(LTRIM(RTRIM(@ReviewerId)), N'''');
    SET @ReaderId = NULLIF(LTRIM(RTRIM(@ReaderId)), N'''');
    SELECT u.LoginName,
        CONVERT(nvarchar(50), b.IDBS) AS DoctorId,
        CONVERT(bit, CASE WHEN ISNULL(b.CoChuKySo, 0) = 1
            AND p.TinhTrang = 0 AND p.MaPhanLoai IN (''BACSI'',''KYTHUATVIEN'',''BACSI_TRUONGKHOA'')
            THEN 1 ELSE 0 END) AS CanSign,
        CASE WHEN CONVERT(nvarchar(50), b.IDBS) = @ReviewerId THEN 0 ELSE 1 END AS RoleOrder
    FROM dbo.GPB_PQ_User AS u
    JOIN dbo.GPB_DM_BACSI AS b ON b.IDBS = u.IDBS
    LEFT JOIN dbo.GPB_DM_PHANLOAINHANVIEN AS p ON p.IDPhanLoaiNhanVien = b.IDPhanLoaiNhanVien
    WHERE u.IsActive = 1 AND b.TinhTrang = 0
        AND (CONVERT(nvarchar(50), b.IDBS) = @ReviewerId OR CONVERT(nvarchar(50), b.IDBS) = @ReaderId)
    ORDER BY RoleOrder, CASE WHEN u.LoginName = @ActorLogin THEN 0 ELSE 1 END, u.UserID;
END;
';

 EXEC sys.sp_executesql N'-- Version: v2026.10.19.11
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_QuanTri_Get_V2
AS
BEGIN
    SET NOCOUNT ON;
    -- Exactly three result sets; all runtime numbering objects remain unchanged.
    EXEC dbo.usp_GPB_LOAI_Get_V2 @BaoGomNgung = 1;
    EXEC dbo.usp_GPB_STB_SoMax_Get_V2;
    EXEC dbo.usp_GPB_DICHVU_CON_Get_V2 @DVuCode = NULL, @BaoGomNgung = 1, @ChoCauHinh = 1;
END;
';

 EXEC sys.sp_executesql N'-- Version: v2026.10.19.11
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_QuanTri_Preview_V2
    @MaDaySo varchar(30),
    @Nam smallint,
    @SoMax bigint
AS
BEGIN
    SET NOCOUNT ON;
    SET @MaDaySo = UPPER(LTRIM(RTRIM(@MaDaySo)));
    IF NULLIF(@MaDaySo, '''') IS NULL OR @Nam IS NULL OR @Nam NOT BETWEEN 2000 AND 2099
        OR @SoMax IS NULL OR @SoMax < 0
        THROW 54910, N''Chọn loại, năm 2000–2099 và số max không âm.'', 1;
    DECLARE @Format varchar(100), @Leng smallint, @Next bigint,
        @Date date = CASE WHEN @Nam = YEAR(GETDATE()) THEN CONVERT(date, GETDATE()) ELSE DATEFROMPARTS(@Nam, 1, 1) END;
    SELECT @Format = FormatSTB, @Leng = LengSTB
    FROM dbo.GPB_LOAI_CAUHINH_STB
    WHERE MaDaySo = @MaDaySo AND LaDaySoChinh = 1 AND IDLoaiV2 IS NOT NULL AND TrangThai = 0;
    IF @Format IS NULL OR @Leng IS NULL
        THROW 54911, N''Loại chưa có cấu hình cấp số đang sử dụng.'', 1;
    IF @SoMax >= POWER(CONVERT(bigint, 10), @Leng)
        THROW 54912, N''Số max vượt số chữ số của cấu hình.'', 1;
    -- Pure preview: uses the installed collision check; no reservation, update or allocation.
    SET @Next = dbo.ufn_GPB_STB_NextAvailable(@MaDaySo, @Nam, @SoMax, @Date);
    SELECT @MaDaySo AS MaDaySo, @Nam AS Nam, @SoMax AS SoMax,
        @Next AS SoTiepTheo, dbo.ufn_GPB_STB_Format(@Format, @Leng, @Next, @Date) AS SoTieuBanDuKien,
        @Format AS FormatSTB, @Leng AS LengSTB;
END;
';

 COMMIT TRANSACTION;
 PRINT N'Đã cài ba SP phục vụ chọn người ký và quản trị/xem trước số tiêu bản v2026.10.19.11.';
END TRY
BEGIN CATCH
 IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
