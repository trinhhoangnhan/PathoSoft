-- File: database/GPB_FNA_DeletePhysical_v2026.10.14.10.sql
-- Version: v2026.10.14.10
-- Updated: 2026-10-14
-- Changes: Physically delete GPB_KETQUAGPB rows for the selected SoTieuBan and Lan=3; verify deletion before receiving/log commit.
-- Run this script on the GPB database before using the updated application.
-- GPB/FNA use the same table. Lan=1/2 and PAP rows are preserved.
-- Current schema has no separate FNA result-detail table.
SET NOCOUNT ON;
GO
IF OBJECT_ID(N'dbo.GPB_KETQUAGPB',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KQBENHPAP',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_NHANMAU',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_LOG_XoaKetQua',N'U') IS NULL
    THROW 52800,N'Thiếu bảng bắt buộc; hãy chạy script trên database GPB theo cấu trúc mới nhất.',1;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KETQUAFNA_Delete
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
    DECLARE @Old1 INT,@Old2 INT,@OldDate DATETIME,@MasterRows INT,@OtherRows INT,@HasOther BIT;
    DECLARE @RemainingFnaRows INT;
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
          AND Lan=3;
        IF @MasterRows=0 THROW 52805,N'Không còn kết quả để xóa. Hãy tải lại hồ sơ.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
            AND Lan=3 AND ISNULL(isKySo,0)<>0)
            THROW 52806,N'Kết quả đã ký số. Phải hủy ký trước khi xóa.',1;
        SELECT TOP(1) @Doctor=IDBacSiTH FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
            AND Lan=3;
        IF ISNULL(LTRIM(RTRIM(@Doctor)),'')<>@ExpectedDoctor
            THROW 52807,N'Bác sĩ thực hiện đã thay đổi. Hãy tải lại hồ sơ.',1;

        DELETE dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan
          AND Lan=3;
        SELECT @RemainingFnaRows=COUNT(*) FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND Lan=3;
        IF @RemainingFnaRows<>0
            THROW 52808,N'Vẫn còn dòng FNA sau lệnh DELETE; đã hủy thao tác xóa.',1;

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
        VALUES(@SoTieuBan,3,'FNA',@DeletedBy,SYSDATETIME(),
            N'Xóa kết quả từ màn hình nhập kết quả. Master='+CONVERT(NVARCHAR(20),@MasterRows)+N'; detail=0.',
            N'v2026.10.14.10',HOST_NAME(),ORIGINAL_LOGIN(),@HisOrder,@HisDetail,@Doctor,
            @Old1,@Old2,@OldDate,0,0,0,N'Đã xóa GPB; chờ bước cập nhật HIS của ứng dụng.');
        SET @LogID=CONVERT(BIGINT,SCOPE_IDENTITY());
        IF @LogID IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@LogID)
            THROW 52810,N'Không ghi được nhật ký; đã hủy thao tác xóa.',1;
        COMMIT TRANSACTION;
        SELECT @LogID AS LogID,@HisDetail AS IDChiTietChiDinh,@Doctor AS MaBacSiKetLuan,
            @MasterRows AS MasterRows,CONVERT(INT,0) AS DetailRows,@HasOther AS HasOtherResult,
            @SoTieuBan AS SoTieuBan,CONVERT(VARCHAR(10),'FNA') AS LoaiKetQua,@RemainingFnaRows AS RemainingFnaRows;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
