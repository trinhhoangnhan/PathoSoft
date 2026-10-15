-- File: PathoSoft/Infrastructure/Sql/GPB_ResultDelete_PerTable_v2026.10.14.2.sql
-- Version: v2026.10.14.2
-- Updated: 2026-10-14
-- Changes: Use per-table insert-log/delete procedures; preserve receiving-state reset, existing log history and restore compatibility.

-- Run in LOCAL GPB before applying the C# files. SQL Server 2016 SP1 or later.
-- GPB/FNA: usp_GPB_KETQUAGPB_Delete, LanKetQua 2 => Lan 1/2; LanKetQua 3 => Lan 3.
-- PAP: usp_GPB_KQBENHPAP_Delete calls usp_GPB_KQBENHPAP_dtl_Delete in the same transaction.
-- Optional FNA image table: usp_GPB_KQFNA_HINH_DAI_THE_Delete.
-- Log tables and restore API are reused to retain both old and new recoverable deletions.
-- These deletion procedures never connect to HIS; C# tries HIS only after GPB commits.
-- Recovery example (local GPB data; restored results are unsigned/unpublished):
-- EXEC dbo.usp_GPB_ResultDelete_Restore @LogID = 123, @RestoredBy = N'operator', @Reason = N'Khoi phuc theo yeu cau';
-- Inspect history: SELECT * FROM dbo.GPB_LOG_XoaKetQua ORDER BY LogID DESC;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.GPB_NHANMAU', N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_KETQUAGPB', N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_KQBENHPAP', N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_KQBENHPAP_dtl', N'U') IS NULL
    THROW 52500, N'Phải chạy script trong database GPB có đầy đủ các bảng kết quả.', 1;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.GPB_LOG_XoaKetQua', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_LOG_XoaKetQua
        (
            LogID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GPB_LOG_XoaKetQua PRIMARY KEY,
            SoTieuBan VARCHAR(20) NOT NULL,
            LanKetQua INT NOT NULL,
            LoaiKetQua VARCHAR(10) NOT NULL,
            DeletedBy NVARCHAR(100) NOT NULL,
            DeletedAt DATETIME2(7) NOT NULL CONSTRAINT DF_GPB_LOG_XoaKQ_DeletedAt DEFAULT SYSDATETIME(),
            DeleteReason NVARCHAR(1000) NULL,
            ClientVersion NVARCHAR(50) NULL,
            Workstation NVARCHAR(128) NULL,
            SqlLogin NVARCHAR(128) NULL,
            IDChiDinh BIGINT NULL,
            IDChiTietChiDinh BIGINT NULL,
            MaBacSiKetLuan NVARCHAR(100) NULL,
            OldBKetQua1 INT NULL,
            OldBKetQua2 INT NULL,
            OldNgayKetQua DATETIME NULL,
            SnapshotTableCount INT NOT NULL CONSTRAINT DF_GPB_LOG_XoaKQ_TableCount DEFAULT (0),
            SnapshotRowCount INT NOT NULL CONSTRAINT DF_GPB_LOG_XoaKQ_RowCount DEFAULT (0),
            HisWithdrawn BIT NULL,
            HisMessage NVARCHAR(4000) NULL,
            IsRestored BIT NOT NULL CONSTRAINT DF_GPB_LOG_XoaKQ_Restored DEFAULT (0),
            RestoredBy NVARCHAR(100) NULL,
            RestoredAt DATETIME2(7) NULL,
            RestoreReason NVARCHAR(1000) NULL
        );
        CREATE INDEX IX_GPB_LOG_XoaKQ_SoTieuBan ON dbo.GPB_LOG_XoaKetQua(SoTieuBan, LogID DESC);
    END;
    IF OBJECT_ID(N'dbo.GPB_LOG_XoaKetQua_Bang', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_LOG_XoaKetQua_Bang
        (
            LogID BIGINT NOT NULL,
            SourceTable SYSNAME NOT NULL,
            ArchiveTable SYSNAME NOT NULL,
            SequenceNo INT NOT NULL,
            RowCountSaved INT NOT NULL,
            ColumnSchema XML NOT NULL,
            CONSTRAINT PK_GPB_LOG_XoaKQ_Bang PRIMARY KEY(LogID, SourceTable),
            CONSTRAINT UQ_GPB_LOG_XoaKQ_Bang_Sequence UNIQUE(LogID, SequenceNo),
            CONSTRAINT FK_GPB_LOG_XoaKQ_Bang FOREIGN KEY(LogID) REFERENCES dbo.GPB_LOG_XoaKetQua(LogID)
        );
    END;

    -- Typed archive tables preserve all columns, NULL, Unicode/RTF and binary images.
    -- CROSS JOIN prevents IDENTITY inheritance, allowing repeated snapshots of an original ID.
    DECLARE @Source SYSNAME, @Archive SYSNAME, @ObjectID INT, @ColumnSelect NVARCHAR(MAX), @DDL NVARCHAR(MAX);
    DECLARE archives CURSOR LOCAL FAST_FORWARD FOR
        SELECT SourceTable, ArchiveTable FROM (VALUES
            (N'GPB_KETQUAGPB', N'GPB_LOG_XoaKQ_GPB_FNA'),
            (N'GPB_KQBENHPAP', N'GPB_LOG_XoaKQ_PAP'),
            (N'GPB_KQBENHPAP_dtl', N'GPB_LOG_XoaKQ_PAP_ChiTiet'),
            (N'GPB_KQFNA_HINH_DAI_THE', N'GPB_LOG_XoaKQ_FNA_HinhDaiThe')
        ) AS m(SourceTable, ArchiveTable);
    OPEN archives;
    FETCH NEXT FROM archives INTO @Source, @Archive;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @ObjectID = OBJECT_ID(N'dbo.' + QUOTENAME(@Source), N'U');
        IF @ObjectID IS NOT NULL AND OBJECT_ID(N'dbo.' + QUOTENAME(@Archive), N'U') IS NULL
        BEGIN
            IF COL_LENGTH(N'dbo.' + @Source, N'SoTieuBan') IS NULL
                THROW 52501, N'Bảng kết quả/ảnh thiếu khóa SoTieuBan; chưa tạo được bảng backup.', 1;
            SELECT @ColumnSelect = STUFF((
                SELECT N',' + CASE WHEN c.system_type_id = 189
                    THEN N'CAST(t.' + QUOTENAME(c.name) + N' AS BINARY(8)) AS ' + QUOTENAME(c.name)
                    ELSE N't.' + QUOTENAME(c.name) END
                FROM sys.columns AS c WHERE c.object_id = @ObjectID
                ORDER BY c.column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 1, N'');
            SET @DDL = N'SELECT TOP (0) CAST(0 AS BIGINT) AS [ResultDeleteLogID], ' + @ColumnSelect
                + N' INTO dbo.' + QUOTENAME(@Archive)
                + N' FROM dbo.' + QUOTENAME(@Source) + N' AS t CROSS JOIN (SELECT 1 AS n) AS no_identity;'
                + N' CREATE INDEX ' + QUOTENAME(N'IX_' + @Archive + N'_LogID')
                + N' ON dbo.' + QUOTENAME(@Archive) + N'([ResultDeleteLogID]);'
                + N' ALTER TABLE dbo.' + QUOTENAME(@Archive) + N' ADD CONSTRAINT '
                + QUOTENAME(N'FK_' + @Archive + N'_LogID')
                + N' FOREIGN KEY([ResultDeleteLogID]) REFERENCES dbo.GPB_LOG_XoaKetQua(LogID);';
            EXEC sys.sp_executesql @DDL;
        END;
        FETCH NEXT FROM archives INTO @Source, @Archive;
    END;
    CLOSE archives;
    DEALLOCATE archives;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Internal metadata helper: only the fixed, owned result/archive pairs are allowed.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_ResultDelete_TableMetadata
    @SourceTable SYSNAME,
    @ArchiveTable SYSNAME,
    @AllColumns NVARCHAR(MAX) OUTPUT,
    @RestoreColumns NVARCHAR(MAX) OUTPUT,
    @ColumnSchema XML OUTPUT
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM (VALUES
        (N'GPB_KETQUAGPB', N'GPB_LOG_XoaKQ_GPB_FNA'),
        (N'GPB_KQBENHPAP', N'GPB_LOG_XoaKQ_PAP'),
        (N'GPB_KQBENHPAP_dtl', N'GPB_LOG_XoaKQ_PAP_ChiTiet'),
        (N'GPB_KQFNA_HINH_DAI_THE', N'GPB_LOG_XoaKQ_FNA_HinhDaiThe')
    ) AS m(s, a) WHERE m.s = @SourceTable AND m.a = @ArchiveTable)
        THROW 52502, N'Cặp bảng backup/khôi phục không hợp lệ.', 1;
    DECLARE @SourceID INT = OBJECT_ID(N'dbo.' + QUOTENAME(@SourceTable), N'U');
    DECLARE @ArchiveID INT = OBJECT_ID(N'dbo.' + QUOTENAME(@ArchiveTable), N'U');
    IF @SourceID IS NULL OR @ArchiveID IS NULL
        THROW 52503, N'Thiếu bảng kết quả hoặc bảng backup. Chạy lại migration trước khi xóa.', 1;
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = @ArchiveID AND (is_identity = 1 OR is_computed = 1 OR system_type_id = 189))
        THROW 52504, N'Bảng backup phải dùng cột thường để lưu đúng giá trị gốc.', 1;
    IF EXISTS (
        SELECT 1 FROM sys.columns AS c
        LEFT JOIN sys.columns AS a ON a.object_id = @ArchiveID AND a.name = c.name
        WHERE c.object_id = @SourceID AND
        (a.column_id IS NULL OR
         (c.system_type_id <> 189 AND
          (c.user_type_id <> a.user_type_id OR c.max_length <> a.max_length OR
           c.precision <> a.precision OR c.scale <> a.scale OR
           ISNULL(c.collation_name, N'') <> ISNULL(a.collation_name, N''))) OR
         (c.system_type_id = 189 AND (a.system_type_id <> 173 OR a.max_length <> 8))))
        THROW 52505, N'Cấu trúc bảng kết quả đã thay đổi; cần cập nhật bảng backup trước khi xóa.', 1;
    SELECT @AllColumns = STUFF((SELECT N',' + QUOTENAME(name)
        FROM sys.columns WHERE object_id = @SourceID
        ORDER BY column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 1, N'');
    SELECT @RestoreColumns = STUFF((SELECT N',' + QUOTENAME(name)
        FROM sys.columns WHERE object_id = @SourceID AND is_computed = 0
            AND system_type_id <> 189 AND generated_always_type = 0
        ORDER BY column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 1, N'');
    SELECT @ColumnSchema = (SELECT column_id AS [@Order], name AS [@Name],
        user_type_id AS [@Type], max_length AS [@Length], precision AS [@Precision], scale AS [@Scale],
        is_nullable AS [@Nullable], is_identity AS [@Identity], is_computed AS [@Computed],
        generated_always_type AS [@Generated], collation_name AS [@Collation]
        FROM sys.columns WHERE object_id = @SourceID ORDER BY column_id
        FOR XML PATH('Column'), ROOT('Columns'), TYPE);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KQBENHPAP_dtl_Delete
    @SoTieuBan VARCHAR(20),
    @LogID BIGINT
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @OwnTransaction BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    DECLARE @Rows INT, @Schema XML;
    BEGIN TRY
        IF @OwnTransaction = 1 BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@LogID AND SoTieuBan=@SoTieuBan)
            THROW 52601, N'Không tìm thấy nhật ký xóa tương ứng số tiêu bản.', 1;
        INSERT dbo.GPB_LOG_XoaKQ_PAP_ChiTiet
        SELECT @LogID,s.* FROM dbo.GPB_KQBENHPAP_dtl AS s WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SET @Rows=@@ROWCOUNT;
        SELECT @Schema = (SELECT column_id AS [@Order], name AS [@Name],
            user_type_id AS [@Type], max_length AS [@Length], precision AS [@Precision], scale AS [@Scale],
            is_nullable AS [@Nullable], is_identity AS [@Identity], is_computed AS [@Computed],
            generated_always_type AS [@Generated], collation_name AS [@Collation]
            FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GPB_KQBENHPAP_dtl') ORDER BY column_id
            FOR XML PATH('Column'), ROOT('Columns'), TYPE);
        INSERT dbo.GPB_LOG_XoaKetQua_Bang(LogID,SourceTable,ArchiveTable,SequenceNo,RowCountSaved,ColumnSchema)
        VALUES(@LogID,N'GPB_KQBENHPAP_dtl',N'GPB_LOG_XoaKQ_PAP_ChiTiet',2,@Rows,@Schema);
        DELETE dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan)
            THROW 52602, N'Vẫn còn dữ liệu chi tiết/ảnh sau xóa; đã hủy thao tác tại GPB.', 1;
        IF @OwnTransaction = 1 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @OwnTransaction = 1 AND XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KQFNA_HINH_DAI_THE_Delete
    @SoTieuBan VARCHAR(20),
    @LogID BIGINT
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF OBJECT_ID(N'dbo.GPB_KQFNA_HINH_DAI_THE',N'U') IS NULL RETURN;
    DECLARE @OwnTransaction BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
    DECLARE @Rows INT, @Schema XML;
    BEGIN TRY
        IF @OwnTransaction = 1 BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@LogID AND SoTieuBan=@SoTieuBan)
            THROW 52601, N'Không tìm thấy nhật ký xóa tương ứng số tiêu bản.', 1;
        INSERT dbo.GPB_LOG_XoaKQ_FNA_HinhDaiThe
        SELECT @LogID,s.* FROM dbo.GPB_KQFNA_HINH_DAI_THE AS s WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan;
        SET @Rows=@@ROWCOUNT;
        SELECT @Schema = (SELECT column_id AS [@Order], name AS [@Name],
            user_type_id AS [@Type], max_length AS [@Length], precision AS [@Precision], scale AS [@Scale],
            is_nullable AS [@Nullable], is_identity AS [@Identity], is_computed AS [@Computed],
            generated_always_type AS [@Generated], collation_name AS [@Collation]
            FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GPB_KQFNA_HINH_DAI_THE') ORDER BY column_id
            FOR XML PATH('Column'), ROOT('Columns'), TYPE);
        INSERT dbo.GPB_LOG_XoaKetQua_Bang(LogID,SourceTable,ArchiveTable,SequenceNo,RowCountSaved,ColumnSchema)
        VALUES(@LogID,N'GPB_KQFNA_HINH_DAI_THE',N'GPB_LOG_XoaKQ_FNA_HinhDaiThe',2,@Rows,@Schema);
        DELETE dbo.GPB_KQFNA_HINH_DAI_THE WHERE SoTieuBan=@SoTieuBan;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQFNA_HINH_DAI_THE WHERE SoTieuBan=@SoTieuBan)
            THROW 52602, N'Vẫn còn dữ liệu chi tiết/ảnh sau xóa; đã hủy thao tác tại GPB.', 1;
        IF @OwnTransaction = 1 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @OwnTransaction = 1 AND XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KETQUAGPB_Delete
    @SoTieuBan VARCHAR(20),
    @LanKetQua INT,
    @DeletedBy NVARCHAR(100),
    @Reason NVARCHAR(1000)=NULL,
    @ClientVersion NVARCHAR(50)=NULL,
    @LogID BIGINT=NULL OUTPUT
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @LogID=NULL;
    SET @SoTieuBan=LTRIM(RTRIM(@SoTieuBan));
    SET @DeletedBy=LTRIM(RTRIM(@DeletedBy));
    IF NULLIF(@SoTieuBan,'') IS NULL OR NULLIF(@DeletedBy,N'') IS NULL
        THROW 52606,N'Thiếu số tiêu bản hoặc người xóa.',1;
    IF @LanKetQua IS NULL OR @LanKetQua NOT IN(2,3) THROW 52603,N'Loại kết quả GPB/FNA không hợp lệ.',1;
    IF @@TRANCOUNT<>0 THROW 52607,N'Gọi SP xóa kết quả ngoài transaction khác.',1;
    DECLARE @HisOrder BIGINT,@HisDetail BIGINT,@Doctor NVARCHAR(100);
    DECLARE @Old1 INT,@Old2 INT,@OldDate DATETIME,@Rows INT,@Schema XML;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            THROW 52608,N'Không tìm thấy mẫu đã tiếp nhận.',1;
        SELECT @HisOrder=IDChiDinh,@HisDetail=IDChiTietChiDinh,
            @Old1=bKetQua1,@Old2=bKetQua2,@OldDate=NgayKetQua
        FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3)))
            THROW 52609,N'Không tìm thấy kết quả để xóa.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3)) AND ISNULL(isKySo,0)<>0)
            THROW 52610,N'Kết quả đã ký số. Phải hủy ký trước khi xóa.',1;
        SELECT TOP(1) @Doctor=CONVERT(NVARCHAR(100),IDBacSiTH)
        FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3)) ORDER BY CASE WHEN Lan=@LanKetQua THEN 0 ELSE 1 END;
        INSERT dbo.GPB_LOG_XoaKetQua(SoTieuBan,LanKetQua,LoaiKetQua,DeletedBy,DeleteReason,
            ClientVersion,Workstation,SqlLogin,IDChiDinh,IDChiTietChiDinh,MaBacSiKetLuan,
            OldBKetQua1,OldBKetQua2,OldNgayKetQua,HisMessage)
        VALUES(@SoTieuBan,@LanKetQua,CASE WHEN @LanKetQua=3 THEN 'FNA' ELSE 'GPB' END,@DeletedBy,@Reason,@ClientVersion,HOST_NAME(),ORIGINAL_LOGIN(),
            @HisOrder,@HisDetail,@Doctor,@Old1,@Old2,@OldDate,
            CASE WHEN ISNULL(@HisDetail,0)>0 THEN N'Chưa thử cập nhật HIS.' ELSE N'Hồ sơ nội bộ không có chỉ định HIS.' END);
        SET @LogID=CONVERT(BIGINT,SCOPE_IDENTITY());

        -- Log every original result column BEFORE deleting the specimen.
        INSERT dbo.GPB_LOG_XoaKQ_GPB_FNA
        SELECT @LogID,s.* FROM dbo.GPB_KETQUAGPB AS s WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3));
        SET @Rows=@@ROWCOUNT;
        SELECT @Schema = (SELECT column_id AS [@Order], name AS [@Name],
            user_type_id AS [@Type], max_length AS [@Length], precision AS [@Precision], scale AS [@Scale],
            is_nullable AS [@Nullable], is_identity AS [@Identity], is_computed AS [@Computed],
            generated_always_type AS [@Generated], collation_name AS [@Collation]
            FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GPB_KETQUAGPB') ORDER BY column_id
            FOR XML PATH('Column'), ROOT('Columns'), TYPE);
        INSERT dbo.GPB_LOG_XoaKetQua_Bang(LogID,SourceTable,ArchiveTable,SequenceNo,RowCountSaved,ColumnSchema)
        VALUES(@LogID,N'GPB_KETQUAGPB',N'GPB_LOG_XoaKQ_GPB_FNA',1,@Rows,@Schema);

        IF @LanKetQua=3 AND OBJECT_ID(N'dbo.GPB_KQFNA_HINH_DAI_THE',N'U') IS NOT NULL
            EXEC dbo.usp_GPB_KQFNA_HINH_DAI_THE_Delete @SoTieuBan,@LogID;
        DELETE dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3));
        IF EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((@LanKetQua=2 AND Lan IN (1,2)) OR (@LanKetQua=3 AND Lan=3)))
            THROW 52611,N'Vẫn còn kết quả sau xóa; đã hủy thao tác tại GPB.',1;
        IF @LanKetQua=3 AND OBJECT_ID(N'dbo.GPB_KQFNA_HINH_DAI_THE',N'U') IS NOT NULL
        BEGIN
            DECLARE @Remaining INT;
            EXEC sys.sp_executesql N'SELECT @n=COUNT(*) FROM dbo.GPB_KQFNA_HINH_DAI_THE WHERE SoTieuBan=@stb',
                N'@stb varchar(20),@n int OUTPUT',@stb=@SoTieuBan,@n=@Remaining OUTPUT;
            IF @Remaining<>0 THROW 52605,N'Trigger còn để lại ảnh FNA sau xóa; đã hủy thao tác tại GPB.',1;
        END;

        -- Keep the receiving row and reflect any remaining result type.
        DECLARE @HasResult BIT=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan) THEN 1 ELSE 0 END;
        UPDATE dbo.GPB_NHANMAU SET bKetQua1=@HasResult,bKetQua2=@HasResult,
            NgayKetQua=CASE WHEN @HasResult=0 THEN NULL ELSE NgayKetQua END
        WHERE SoTieuBan=@SoTieuBan;
        UPDATE dbo.GPB_LOG_XoaKetQua SET
            SnapshotTableCount=(SELECT COUNT(*) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID=@LogID),
            SnapshotRowCount=(SELECT SUM(RowCountSaved) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID=@LogID)
        WHERE LogID=@LogID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        SET @LogID=NULL;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_KQBENHPAP_Delete
    @SoTieuBan VARCHAR(20),
    @DeletedBy NVARCHAR(100),
    @Reason NVARCHAR(1000)=NULL,
    @ClientVersion NVARCHAR(50)=NULL,
    @LogID BIGINT=NULL OUTPUT
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @LogID=NULL;
    SET @SoTieuBan=LTRIM(RTRIM(@SoTieuBan));
    SET @DeletedBy=LTRIM(RTRIM(@DeletedBy));
    IF NULLIF(@SoTieuBan,'') IS NULL OR NULLIF(@DeletedBy,N'') IS NULL
        THROW 52606,N'Thiếu số tiêu bản hoặc người xóa.',1;
    IF @@TRANCOUNT<>0 THROW 52607,N'Gọi SP xóa kết quả ngoài transaction khác.',1;
    DECLARE @HisOrder BIGINT,@HisDetail BIGINT,@Doctor NVARCHAR(100);
    DECLARE @Old1 INT,@Old2 INT,@OldDate DATETIME,@Rows INT,@Schema XML;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            THROW 52608,N'Không tìm thấy mẫu đã tiếp nhận.',1;
        SELECT @HisOrder=IDChiDinh,@HisDetail=IDChiTietChiDinh,
            @Old1=bKetQua1,@Old2=bKetQua2,@OldDate=NgayKetQua
        FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@SoTieuBan;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            THROW 52609,N'Không tìm thấy kết quả để xóa.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan AND ISNULL(isKySo,0)<>0)
            THROW 52610,N'Kết quả đã ký số. Phải hủy ký trước khi xóa.',1;
        SELECT TOP(1) @Doctor=CONVERT(NVARCHAR(100),BSTH)
        FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
        INSERT dbo.GPB_LOG_XoaKetQua(SoTieuBan,LanKetQua,LoaiKetQua,DeletedBy,DeleteReason,
            ClientVersion,Workstation,SqlLogin,IDChiDinh,IDChiTietChiDinh,MaBacSiKetLuan,
            OldBKetQua1,OldBKetQua2,OldNgayKetQua,HisMessage)
        VALUES(@SoTieuBan,0,'PAP',@DeletedBy,@Reason,@ClientVersion,HOST_NAME(),ORIGINAL_LOGIN(),
            @HisOrder,@HisDetail,@Doctor,@Old1,@Old2,@OldDate,
            CASE WHEN ISNULL(@HisDetail,0)>0 THEN N'Chưa thử cập nhật HIS.' ELSE N'Hồ sơ nội bộ không có chỉ định HIS.' END);
        SET @LogID=CONVERT(BIGINT,SCOPE_IDENTITY());

        -- Log every original result column BEFORE deleting the specimen.
        INSERT dbo.GPB_LOG_XoaKQ_PAP
        SELECT @LogID,s.* FROM dbo.GPB_KQBENHPAP AS s WHERE SoTieuBan=@SoTieuBan;
        SET @Rows=@@ROWCOUNT;
        SELECT @Schema = (SELECT column_id AS [@Order], name AS [@Name],
            user_type_id AS [@Type], max_length AS [@Length], precision AS [@Precision], scale AS [@Scale],
            is_nullable AS [@Nullable], is_identity AS [@Identity], is_computed AS [@Computed],
            generated_always_type AS [@Generated], collation_name AS [@Collation]
            FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GPB_KQBENHPAP') ORDER BY column_id
            FOR XML PATH('Column'), ROOT('Columns'), TYPE);
        INSERT dbo.GPB_LOG_XoaKetQua_Bang(LogID,SourceTable,ArchiveTable,SequenceNo,RowCountSaved,ColumnSchema)
        VALUES(@LogID,N'GPB_KQBENHPAP',N'GPB_LOG_XoaKQ_PAP',1,@Rows,@Schema);

        EXEC dbo.usp_GPB_KQBENHPAP_dtl_Delete @SoTieuBan,@LogID;
        DELETE dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan)
            THROW 52611,N'Vẫn còn kết quả sau xóa; đã hủy thao tác tại GPB.',1;
        IF EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP_dtl WHERE SoTieuBan=@SoTieuBan)
            THROW 52604,N'Trigger còn để lại chi tiết PAP sau xóa; đã hủy thao tác tại GPB.',1;

        -- Keep the receiving row and reflect any remaining result type.
        DECLARE @HasResult BIT=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan)
            OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan) THEN 1 ELSE 0 END;
        UPDATE dbo.GPB_NHANMAU SET bKetQua1=@HasResult,bKetQua2=@HasResult,
            NgayKetQua=CASE WHEN @HasResult=0 THEN NULL ELSE NgayKetQua END
        WHERE SoTieuBan=@SoTieuBan;
        UPDATE dbo.GPB_LOG_XoaKetQua SET
            SnapshotTableCount=(SELECT COUNT(*) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID=@LogID),
            SnapshotRowCount=(SELECT SUM(RowCountSaved) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID=@LogID)
        WHERE LogID=@LogID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        SET @LogID=NULL;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_ResultDelete_HisStatus_Update
    @LogID BIGINT,
    @Success BIT,
    @Message NVARCHAR(4000) = NULL
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.GPB_LOG_XoaKetQua SET HisWithdrawn = @Success, HisMessage = @Message
    WHERE LogID = @LogID AND IsRestored = 0;
    IF @@ROWCOUNT <> 1 THROW 52513, N'Không cập nhật được trạng thái rút HIS trong log xóa.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_ResultDelete_Restore
    @LogID BIGINT,
    @RestoredBy NVARCHAR(100),
    @Reason NVARCHAR(1000) = NULL
WITH EXECUTE AS OWNER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @RestoredBy = LTRIM(RTRIM(@RestoredBy));
    IF @LogID IS NULL OR @LogID <= 0 OR NULLIF(@RestoredBy, N'') IS NULL
        THROW 52514, N'Thiếu mã log hoặc người khôi phục.', 1;
    IF @@TRANCOUNT <> 0 THROW 52515, N'Không gọi khôi phục bên trong một transaction khác.', 1;
    DECLARE @SoTieuBan VARCHAR(20), @Lan INT, @Restored BIT, @OldDate DATETIME, @Seq INT = 0;
    DECLARE @Source SYSNAME, @Archive SYSNAME, @Columns NVARCHAR(MAX), @InsertColumns NVARCHAR(MAX);
    DECLARE @Schema XML, @SavedSchema XML, @Rows INT, @Count INT, @SQL NVARCHAR(MAX), @Predicate NVARCHAR(200);
    DECLARE @IdentityTable SYSNAME = NULL, @HadOtherResult BIT;
    DECLARE @ExpectedTables INT, @ExpectedRows INT;
    BEGIN TRY
        BEGIN TRANSACTION;
        SELECT @SoTieuBan = SoTieuBan, @Lan = LanKetQua, @Restored = IsRestored, @OldDate = OldNgayKetQua,
            @ExpectedTables = SnapshotTableCount, @ExpectedRows = SnapshotRowCount
        FROM dbo.GPB_LOG_XoaKetQua WITH (UPDLOCK,HOLDLOCK) WHERE LogID = @LogID;
        IF @SoTieuBan IS NULL THROW 52516, N'Không tìm thấy log xóa kết quả.', 1;
        IF @Restored = 1 THROW 52517, N'Log này đã được khôi phục; không chèn lại dữ liệu.', 1;
        IF @ExpectedTables <= 0 OR @ExpectedRows <= 0 OR
            (SELECT COUNT(*) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID) <> @ExpectedTables OR
            ISNULL((SELECT SUM(RowCountSaved) FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID),0) <> @ExpectedRows
            THROW 52532, N'Log thiếu thông tin bảng/số dòng backup; chưa khôi phục.', 1;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan = @SoTieuBan)
            THROW 52518, N'Hồ sơ nhận mẫu không còn tồn tại; chưa khôi phục kết quả.', 1;
        IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID AND SequenceNo = 1 AND RowCountSaved > 0)
            THROW 52519, N'Log thiếu bản sao kết quả chính; chưa khôi phục.', 1;
        SET @HadOtherResult = CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan = @SoTieuBan)
            OR EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WITH (UPDLOCK,HOLDLOCK) WHERE SoTieuBan = @SoTieuBan) THEN 1 ELSE 0 END;
        -- Restore masters first, then details/images. Do not overwrite a new result.
        WHILE EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID AND SequenceNo > @Seq)
        BEGIN
            SELECT TOP (1) @Seq = SequenceNo, @Source = SourceTable, @Archive = ArchiveTable,
                @Rows = RowCountSaved, @SavedSchema = ColumnSchema
            FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID AND SequenceNo > @Seq ORDER BY SequenceNo;
            EXEC dbo.usp_GPB_ResultDelete_TableMetadata @Source, @Archive, @Columns OUTPUT, @InsertColumns OUTPUT, @Schema OUTPUT;
            IF CONVERT(VARBINARY(MAX), CONVERT(NVARCHAR(MAX), @Schema)) <>
               CONVERT(VARBINARY(MAX), CONVERT(NVARCHAR(MAX), @SavedSchema))
                THROW 52520, N'Cấu trúc bảng khác thời điểm xóa; cần đối chiếu backup trước khi khôi phục.', 1;
            SET @Predicate = CASE WHEN @Source = N'GPB_KETQUAGPB' AND @Lan = 2 THEN N'SoTieuBan = @stb AND Lan IN (1,2)'
                WHEN @Source = N'GPB_KETQUAGPB' AND @Lan = 3 THEN N'SoTieuBan = @stb AND Lan = 3'
                WHEN @Lan = 0 AND @Source IN (N'GPB_KQBENHPAP', N'GPB_KQBENHPAP_dtl') THEN N'SoTieuBan = @stb'
                WHEN @Lan = 3 AND @Source = N'GPB_KQFNA_HINH_DAI_THE' THEN N'SoTieuBan = @stb'
                ELSE NULL END;
            IF @Predicate IS NULL THROW 52521, N'Loại bảng trong log không khớp kết quả cần khôi phục.', 1;
            SET @SQL = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Source)
                + N' WITH (UPDLOCK,HOLDLOCK) WHERE ' + @Predicate + N';';
            EXEC sys.sp_executesql @SQL, N'@stb varchar(20), @n int OUTPUT', @stb = @SoTieuBan, @n = @Count OUTPUT;
            IF @Count <> 0 THROW 52522, N'Đã có dữ liệu mới cùng kết quả; không ghi đè khi khôi phục.', 1;
            SET @SQL = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Archive)
                + N' WITH (UPDLOCK,HOLDLOCK) WHERE ResultDeleteLogID = @log AND ' + @Predicate + N';';
            EXEC sys.sp_executesql @SQL, N'@stb varchar(20), @log bigint, @n int OUTPUT',
                @stb = @SoTieuBan, @log = @LogID, @n = @Count OUTPUT;
            IF @Count <> @Rows THROW 52523, N'Bản sao không đủ số dòng; đã hủy khôi phục.', 1;
            IF EXISTS(SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Source)) AND is_identity = 1)
                SET @IdentityTable = @Source;
            SET @SQL = CASE WHEN @IdentityTable IS NOT NULL THEN
                    N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@Source) + N' ON;' ELSE N'' END
                + N'INSERT dbo.' + QUOTENAME(@Source) + N'(' + @InsertColumns + N')'
                + N' SELECT ' + @InsertColumns + N' FROM dbo.' + QUOTENAME(@Archive)
                + N' WHERE ResultDeleteLogID = @log AND ' + @Predicate + N'; SET @n = @@ROWCOUNT;'
                + CASE WHEN @IdentityTable IS NOT NULL THEN
                    N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@Source) + N' OFF;' ELSE N'' END;
            EXEC sys.sp_executesql @SQL, N'@stb varchar(20), @log bigint, @n int OUTPUT',
                @stb = @SoTieuBan, @log = @LogID, @n = @Count OUTPUT;
            IF @Count <> @Rows THROW 52524, N'Số dòng khôi phục không khớp bản sao.', 1;
            SET @IdentityTable = NULL;
        END;
        -- Withdrawal/cancellation on HIS/HSM cannot be undone by copying old flags.
        IF @Lan = 0
            UPDATE dbo.GPB_KQBENHPAP SET isKySo = 0, isPhatHanh = 0 WHERE SoTieuBan = @SoTieuBan;
        ELSE
            UPDATE dbo.GPB_KETQUAGPB SET isKySo = 0, isPhatHanh = 0
            WHERE SoTieuBan = @SoTieuBan AND ((@Lan = 2 AND Lan IN (1,2)) OR (@Lan = 3 AND Lan = 3));
        SET @Seq = 0;
        WHILE EXISTS(SELECT 1 FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID AND SequenceNo > @Seq)
        BEGIN
            SELECT TOP (1) @Seq = SequenceNo, @Source = SourceTable, @Rows = RowCountSaved
            FROM dbo.GPB_LOG_XoaKetQua_Bang WHERE LogID = @LogID AND SequenceNo > @Seq ORDER BY SequenceNo;
            SET @Predicate = CASE WHEN @Source = N'GPB_KETQUAGPB' AND @Lan = 2 THEN N'SoTieuBan = @stb AND Lan IN (1,2)'
                WHEN @Source = N'GPB_KETQUAGPB' AND @Lan = 3 THEN N'SoTieuBan = @stb AND Lan = 3'
                ELSE N'SoTieuBan = @stb' END;
            SET @SQL = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Source) + N' WHERE ' + @Predicate + N';';
            EXEC sys.sp_executesql @SQL, N'@stb varchar(20), @n int OUTPUT', @stb = @SoTieuBan, @n = @Count OUTPUT;
            IF @Count <> @Rows THROW 52524, N'Trigger làm thay đổi số dòng khôi phục; đã hủy khôi phục.', 1;
        END;
        IF (@Lan = 0 AND EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan = @SoTieuBan
                AND (ISNULL(isKySo,0) <> 0 OR ISNULL(isPhatHanh,0) <> 0)))
           OR (@Lan IN (2,3) AND EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan = @SoTieuBan
                AND ((@Lan = 2 AND Lan IN (1,2)) OR (@Lan = 3 AND Lan = 3))
                AND (ISNULL(isKySo,0) <> 0 OR ISNULL(isPhatHanh,0) <> 0)))
            THROW 52533, N'Trigger giữ trạng thái ký/phát hành sau khôi phục; đã hủy khôi phục.', 1;
        UPDATE dbo.GPB_NHANMAU SET bKetQua1 = 1, bKetQua2 = 1,
            NgayKetQua = CASE WHEN @HadOtherResult = 0 THEN @OldDate ELSE NgayKetQua END
        WHERE SoTieuBan = @SoTieuBan;
        IF @@ROWCOUNT <> 1 THROW 52525, N'Không cập nhật được nhận mẫu sau khôi phục.', 1;
        UPDATE dbo.GPB_LOG_XoaKetQua SET IsRestored = 1, RestoredBy = @RestoredBy,
            RestoredAt = SYSDATETIME(), RestoreReason = @Reason
        WHERE LogID = @LogID AND IsRestored = 0;
        IF @@ROWCOUNT <> 1 THROW 52526, N'Không cập nhật được lịch sử khôi phục.', 1;
        COMMIT TRANSACTION;
        SELECT LogID, SoTieuBan, LoaiKetQua, IsRestored, RestoredBy, RestoredAt FROM dbo.GPB_LOG_XoaKetQua WHERE LogID = @LogID;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        IF @IdentityTable IS NOT NULL
        BEGIN
            BEGIN TRY
                SET @SQL = N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@IdentityTable) + N' OFF;';
                EXEC sys.sp_executesql @SQL;
            END TRY
            BEGIN CATCH
                -- Preserve the original restore failure; the caller closes its connection.
            END CATCH;
        END;
        THROW;
    END CATCH;
END;
GO
