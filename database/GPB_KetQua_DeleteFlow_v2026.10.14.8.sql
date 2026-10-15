-- File: database/GPB_KetQua_DeleteFlow_v2026.10.14.8.sql
-- Version: v2026.10.14.8
-- Updated: 2026-10-14
-- Changes: Delete the selected result master/details, recalculate receiving state and record the action in one GPB transaction.
-- Run in the GPB database using the uploaded pathsoft_14.10.26.sql schema, before deploying the new application.
-- GPB: GPB_KETQUAGPB.Lan IN(1,2); FNA: Lan=3. This schema has no separate GPB/FNA detail table.
-- PAP: delete GPB_KQBENHPAP_dtl before GPB_KQBENHPAP, by SoTieuBan.
-- GPB_LOG_XoaKetQua records action metadata; this flow does not create restore snapshots.
-- HIS is called by the application only after the local transaction has committed.

SET NOCOUNT ON;
GO
IF OBJECT_ID(N'dbo.GPB_NHANMAU',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KETQUAGPB',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KQBENHPAP',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KQBENHPAP_dtl',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_LOG_XoaKetQua',N'U') IS NULL
    THROW 52800,N'Thiếu bảng bắt buộc. Hãy chạy trên DB GPB theo cấu trúc pathsoft_14.10.26.sql.',1;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KETQUAGPB_Delete
    @SoTieuBan VARCHAR(20),
    @LanKetQua INT,
    @DeletedBy NVARCHAR(100),
    @ExpectedDoctor VARCHAR(50)
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @SoTieuBan=LTRIM(RTRIM(@SoTieuBan));
    SET @DeletedBy=LTRIM(RTRIM(@DeletedBy));
    SET @ExpectedDoctor=LTRIM(RTRIM(@ExpectedDoctor));
    IF NULLIF(@SoTieuBan,'') IS NULL OR NULLIF(@DeletedBy,N'') IS NULL
       OR NULLIF(@ExpectedDoctor,'') IS NULL
        THROW 52801,N'Thiếu số tiêu bản, người xóa hoặc bác sĩ thực hiện.',1;
    IF @LanKetQua IS NULL OR @LanKetQua NOT IN(2,3)
        THROW 52802,N'Loại kết quả GPB/FNA không hợp lệ.',1;
    IF @@TRANCOUNT<>0 THROW 52803,N'Không gọi xóa kết quả trong transaction khác.',1;

    DECLARE @LogID BIGINT,@HisOrder BIGINT,@HisDetail BIGINT,@Doctor VARCHAR(50);
    DECLARE @Old1 INT,@Old2 INT,@OldDate DATETIME,@MasterRows INT,@OtherRows INT,@HasOther BIT;
    DECLARE @Type VARCHAR(10)=CASE WHEN @LanKetQua=3 THEN 'FNA' ELSE 'GPB' END;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            THROW 52804,N'Không tìm thấy hồ sơ tiếp nhận.',1;
        SELECT @HisOrder=IDChiDinh,@HisDetail=IDChiTietChiDinh,
            @Old1=bKetQua1,@Old2=bKetQua2,@OldDate=NgayKetQua
        FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan;

        -- Lock this specimen's result ranges, including other types, before changing status.
        SELECT @OtherRows=COUNT(*) FROM dbo.GPB_KETQUAGPB WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SELECT @OtherRows=COUNT(*) FROM dbo.GPB_KQBENHPAP WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SELECT @MasterRows=COUNT(*) FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND ((@LanKetQua=2 AND Lan IN(1,2)) OR (@LanKetQua=3 AND Lan=3));
        IF @MasterRows=0 THROW 52805,N'Không còn kết quả để xóa. Hãy tải lại hồ sơ.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
            AND ((@LanKetQua=2 AND Lan IN(1,2)) OR (@LanKetQua=3 AND Lan=3)) AND ISNULL(isKySo,0)<>0)
            THROW 52806,N'Kết quả đã ký số. Phải hủy ký trước khi xóa.',1;
        SELECT TOP(1) @Doctor=IDBacSiTH FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
            AND ((@LanKetQua=2 AND Lan IN(1,2)) OR (@LanKetQua=3 AND Lan=3))
            ORDER BY CASE WHEN Lan=@LanKetQua THEN 0 ELSE 1 END;
        IF ISNULL(LTRIM(RTRIM(@Doctor)),'')<>@ExpectedDoctor
            THROW 52807,N'Bác sĩ thực hiện đã thay đổi. Hãy tải lại hồ sơ.',1;

        DELETE dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND ((@LanKetQua=2 AND Lan IN(1,2)) OR (@LanKetQua=3 AND Lan=3));
        IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND ((@LanKetQua=2 AND Lan IN(1,2)) OR (@LanKetQua=3 AND Lan=3)))
            THROW 52808,N'Chưa xóa hết kết quả; đã hủy thao tác xóa.',1;

        SET @HasOther=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan)
            OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan) THEN 1 ELSE 0 END;
        UPDATE dbo.GPB_NHANMAU SET bKetQua1=@HasOther,bKetQua2=@HasOther,
            NgayKetQua=CASE WHEN @HasOther=0 THEN NULL ELSE NgayKetQua END
        WHERE SoTieuBan=@SoTieuBan;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan
            AND bKetQua1=@HasOther AND bKetQua2=@HasOther AND (@HasOther=1 OR NgayKetQua IS NULL))
            THROW 52809,N'Không cập nhật được trạng thái tiếp nhận; đã hủy thao tác xóa.',1;

        INSERT dbo.GPB_LOG_XoaKetQua
            (SoTieuBan,LanKetQua,LoaiKetQua,DeletedBy,DeletedAt,DeleteReason,ClientVersion,
             Workstation,SqlLogin,IDChiDinh,IDChiTietChiDinh,MaBacSiKetLuan,
             OldBKetQua1,OldBKetQua2,OldNgayKetQua,SnapshotTableCount,SnapshotRowCount,IsRestored,HisMessage)
        VALUES(@SoTieuBan,@LanKetQua,@Type,@DeletedBy,SYSDATETIME(),
            N'Xóa kết quả từ màn hình nhập kết quả. Master='+CONVERT(NVARCHAR(20),@MasterRows)+N'; detail=0.',
            N'v2026.10.14.8',HOST_NAME(),ORIGINAL_LOGIN(),@HisOrder,@HisDetail,@Doctor,
            @Old1,@Old2,@OldDate,0,0,0,N'Đã xóa GPB; chờ bước cập nhật HIS của ứng dụng.');
        SET @LogID=CONVERT(BIGINT,SCOPE_IDENTITY());
        IF @LogID IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@LogID)
            THROW 52810,N'Không ghi được nhật ký; đã hủy thao tác xóa.',1;
        COMMIT TRANSACTION;
        SELECT @LogID AS LogID,@HisDetail AS IDChiTietChiDinh,@Doctor AS MaBacSiKetLuan,
            @MasterRows AS MasterRows,CONVERT(INT,0) AS DetailRows,@HasOther AS HasOtherResult;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KQBENHPAP_Delete
    @SoTieuBan VARCHAR(20),
    @DeletedBy NVARCHAR(100),
    @ExpectedDoctor VARCHAR(50)
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @SoTieuBan=LTRIM(RTRIM(@SoTieuBan));
    SET @DeletedBy=LTRIM(RTRIM(@DeletedBy));
    SET @ExpectedDoctor=LTRIM(RTRIM(@ExpectedDoctor));
    IF NULLIF(@SoTieuBan,'') IS NULL OR NULLIF(@DeletedBy,N'') IS NULL
       OR NULLIF(@ExpectedDoctor,'') IS NULL
        THROW 52801,N'Thiếu số tiêu bản, người xóa hoặc bác sĩ thực hiện.',1;
    IF @@TRANCOUNT<>0 THROW 52803,N'Không gọi xóa kết quả trong transaction khác.',1;

    DECLARE @LogID BIGINT,@HisOrder BIGINT,@HisDetail BIGINT,@Doctor VARCHAR(50);
    DECLARE @Old1 INT,@Old2 INT,@OldDate DATETIME,@DetailRows INT,@OtherRows INT,@HasOther BIT;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            THROW 52804,N'Không tìm thấy hồ sơ tiếp nhận.',1;
        SELECT @HisOrder=IDChiDinh,@HisDetail=IDChiTietChiDinh,
            @Old1=bKetQua1,@Old2=bKetQua2,@OldDate=NgayKetQua
        FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan;

        SELECT @OtherRows=COUNT(*) FROM dbo.GPB_KETQUAGPB WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SELECT @OtherRows=COUNT(*) FROM dbo.GPB_KQBENHPAP WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SELECT @DetailRows=COUNT(*) FROM dbo.GPB_KQBENHPAP_dtl WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan)
            THROW 52805,N'Không còn kết quả để xóa. Hãy tải lại hồ sơ.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan AND ISNULL(isKySo,0)<>0)
            THROW 52806,N'Kết quả đã ký số. Phải hủy ký trước khi xóa.',1;
        SELECT @Doctor=BSTH FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
        IF ISNULL(LTRIM(RTRIM(@Doctor)),'')<>@ExpectedDoctor
            THROW 52807,N'Bác sĩ thực hiện đã thay đổi. Hãy tải lại hồ sơ.',1;

        DELETE dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan;
        DELETE dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan)
          OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan)
            THROW 52808,N'Chưa xóa hết master/detail PAP; đã hủy thao tác xóa.',1;

        SET @HasOther=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan)
            OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan) THEN 1 ELSE 0 END;
        UPDATE dbo.GPB_NHANMAU SET bKetQua1=@HasOther,bKetQua2=@HasOther,
            NgayKetQua=CASE WHEN @HasOther=0 THEN NULL ELSE NgayKetQua END
        WHERE SoTieuBan=@SoTieuBan;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan
            AND bKetQua1=@HasOther AND bKetQua2=@HasOther AND (@HasOther=1 OR NgayKetQua IS NULL))
            THROW 52809,N'Không cập nhật được trạng thái tiếp nhận; đã hủy thao tác xóa.',1;

        INSERT dbo.GPB_LOG_XoaKetQua
            (SoTieuBan,LanKetQua,LoaiKetQua,DeletedBy,DeletedAt,DeleteReason,ClientVersion,
             Workstation,SqlLogin,IDChiDinh,IDChiTietChiDinh,MaBacSiKetLuan,
             OldBKetQua1,OldBKetQua2,OldNgayKetQua,SnapshotTableCount,SnapshotRowCount,IsRestored,HisMessage)
        VALUES(@SoTieuBan,0,'PAP',@DeletedBy,SYSDATETIME(),
            N'Xóa kết quả từ màn hình nhập kết quả. Master=1; detail='+CONVERT(NVARCHAR(20),@DetailRows)+N'.',
            N'v2026.10.14.8',HOST_NAME(),ORIGINAL_LOGIN(),@HisOrder,@HisDetail,@Doctor,
            @Old1,@Old2,@OldDate,0,0,0,N'Đã xóa GPB; chờ bước cập nhật HIS của ứng dụng.');
        SET @LogID=CONVERT(BIGINT,SCOPE_IDENTITY());
        IF @LogID IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@LogID)
            THROW 52810,N'Không ghi được nhật ký; đã hủy thao tác xóa.',1;
        COMMIT TRANSACTION;
        SELECT @LogID AS LogID,@HisDetail AS IDChiTietChiDinh,@Doctor AS MaBacSiKetLuan,
            CONVERT(INT,1) AS MasterRows,@DetailRows AS DetailRows,@HasOther AS HasOtherResult;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
