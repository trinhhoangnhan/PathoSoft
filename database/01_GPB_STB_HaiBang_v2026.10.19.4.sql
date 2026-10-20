-- File: database/01_GPB_STB_HaiBang_v2026.10.19.4.sql
-- Version: v2026.10.19.4 | Updated: 2026-10-19
-- GPB / SQL Server 2017. Close PathoSoft clients; select the GPB database (ConnectPhkham).
-- Run this COMPLETE file, then file 02 (read-only verification). No GO between checks/DDL.
-- Active numbering storage: GPB_LOAI_CAUHINH_STB + GPB_STB_SOMAX only.
-- Service/type catalogs and receiving/result/signature history remain normal business tables.
-- Previous definitions/config/counters/FK/index metadata are archived under one BackupRunID.
-- Fix: filter legacy unique combinations by IDLoai IS NOT NULL before master-row inserts.
-- Fix v2026.10.19.4: normalize stored fill_factor=0 to FILLFACTOR=100 for CREATE/backup DDL.
-- Retired allocation/series/audit tables are retained, but new modules do not read/write them.
-- First cutover copies the current V2 saved cursor; a rerun never imports stale V2 counters.
-- V2 overwrite (including a lower value) wins if the same series/year also exists in V1.
-- No specimen identifiers, existing receiving snapshots, results or signature logs are changed.
-- Keep the frmSoMax.cs supplied in v2026.10.19.2; this repair changes SQL only.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
IF @@TRANCOUNT<>0 THROW 54600,N'Hãy chạy script trong cửa sổ không có transaction đang mở.',1;
IF OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_LOAI_DICHVU_V2',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_DICHVU_CON_V2',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_SOMAX_V2',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_NHANMAU',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_DICHVU',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_LOAI',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KETQUAGPB',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_KQBENHPAP',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_TECH_MoTaDaiThe',N'U') IS NULL
 OR OBJECT_ID(N'dbo.GPB_CKS_SIGNATURE_LOG',N'U') IS NULL
 THROW 54601,N'Thiếu cấu trúc GPB/V2. Hãy chọn đúng DB và cài đầy đủ cấu trúc V2 hiện tại trước.',1;
IF COL_LENGTH(N'dbo.GPB_NHANMAU',N'IDDichVuConV2') IS NULL
 OR COL_LENGTH(N'dbo.GPB_NHANMAU',N'SoThuTuCapSoV2') IS NULL
 OR COL_LENGTH(N'dbo.GPB_TECH_MoTaDaiThe',N'SoTieuBanTam') IS NULL
 THROW 54602,N'Thiếu thông tin nhận mẫu V2/đại thể. Chưa bắt đầu chuyển đổi.',1;
DECLARE @RunID uniqueidentifier=NEWID(),@Sql nvarchar(max),@Json nvarchar(max),@Name sysname,
        @Definition nvarchar(max),@Kind varchar(10),@ObjectID int,@Lock int,@Already bit=0;
DECLARE @Modules TABLE(Name sysname NOT NULL PRIMARY KEY,Kind varchar(2) NOT NULL);
INSERT @Modules(Name,Kind) VALUES
 (N'ufn_GPB_STB_Format','FN'),
 (N'ufn_GPB_STB_Format_V2','FN'),
 (N'usp_GPB_STB_KhoaCapSo','P'),
 (N'usp_GPB_STB_KhoaCapSo_V2','P'),
 (N'ufn_GPB_STB_ParseSpecimen','IF'),
 (N'ufn_GPB_STB_HasUsage','FN'),
 (N'ufn_GPB_STB_NextAvailable','FN'),
 (N'ufn_GPB_STB_TiepTheo_V2','FN'),
 (N'usp_GPB_STB_Next_V2','P'),
 (N'usp_GPB_STB_DuKien_V2','P'),
 (N'usp_GPB_STB_CapSo_V2','P'),
 (N'usp_GPB_NhanMau_DichVuCon_Save_V2','P'),
 (N'usp_GPB_NhanMau_ByHIS_V2','P'),
 (N'usp_GPB_STB_DaySo_Get','P'),
 (N'usp_GPB_STB_SoMax_Get','P'),
 (N'usp_GPB_STB_SoMax_Get_V2','P'),
 (N'usp_GPB_STB_SoMax_Save','P'),
 (N'usp_GPB_STB_SoMax_Save_V2','P'),
 (N'usp_GPB_STB_SoMax_Delete','P'),
 (N'usp_GPB_STB_SoMax_Delete_V2','P'),
 (N'usp_GPB_STB_Summary_V2','P'),
 (N'usp_GPB_GetDanhSachSoTiepTheo','P'),
 (N'usp_GPB_LOAI_Get_V2','P'),
 (N'usp_GPB_DICHVU_CON_Get_V2','P'),
 (N'usp_GPB_LOAI_Save_V2','P'),
 (N'usp_GPB_LOAI_CAUHINH_STB_Get','P'),
 (N'usp_GPB_LOAI_CAUHINH_STB_Save','P'),
 (N'usp_GPB_LOAI_CAUHINH_STB_Delete','P'),
 (N'usp_GPB_DICHVU_CON_Save_V2','P'),
 (N'usp_GPB_LOAI_Resolve','P'),
 (N'usp_GPB_STB_Next','P'),
 (N'usp_GPB_STB_DuKien','P'),
 (N'usp_GPB_STB_CapSo','P');
BEGIN TRY
 BEGIN TRANSACTION;
 EXEC @Lock=sys.sp_getapplock @Resource=N'GPB_STB_CAPSO_V2',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
 IF @Lock<0 THROW 54603,N'Chưa lấy được khóa cấp số V2. Hãy đóng ứng dụng rồi chạy lại.',1;
 EXEC @Lock=sys.sp_getapplock @Resource=N'GPB_STB_ANNUAL',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
 IF @Lock<0 THROW 54603,N'Chưa lấy được khóa cấp số cũ. Hãy đóng ứng dụng rồi chạy lại.',1;
 IF OBJECT_ID(N'dbo.GPB_SQL_BACKUP_V2',N'U') IS NULL
  CREATE TABLE dbo.GPB_SQL_BACKUP_V2
  (BackupID bigint IDENTITY PRIMARY KEY,RunID uniqueidentifier NOT NULL,ObjectName nvarchar(261) NOT NULL,
   ObjectType varchar(10) NOT NULL,[Definition] nvarchar(max) NULL,DataJson nvarchar(max) NULL,
   BackupVersion varchar(30) NOT NULL,BackupDate datetime2 NOT NULL DEFAULT SYSDATETIME());
 IF EXISTS(SELECT 1 FROM sys.extended_properties WHERE major_id=OBJECT_ID(N'dbo.GPB_STB_SOMAX')
           AND minor_id=0 AND name=N'GPB_STB_TwoTableMigration') SET @Already=1;

 -- Archive actual installed modules, including local fixes, before any replacement.
 DECLARE ModuleBackup CURSOR LOCAL FAST_FORWARD FOR SELECT Name,Kind FROM @Modules ORDER BY Name;
 OPEN ModuleBackup;
 FETCH NEXT FROM ModuleBackup INTO @Name,@Kind;
 WHILE @@FETCH_STATUS=0
 BEGIN
  SET @ObjectID=OBJECT_ID(N'dbo.'+QUOTENAME(@Name));
  SET @Definition=NULL;
  IF @ObjectID IS NOT NULL
  BEGIN
   IF NOT EXISTS(SELECT 1 FROM sys.objects WHERE object_id=@ObjectID AND type=@Kind)
    THROW 54604,N'Tên module cấp số đang thuộc loại object khác. Chưa ghi đè.',1;
   SET @Definition=OBJECT_DEFINITION(@ObjectID);
   IF @Definition IS NULL THROW 54605,N'Không đọc được định nghĩa SQL hiện tại để backup. Chưa ghi đè.',1;
  END;
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,[Definition],BackupVersion)
   VALUES(@RunID,N'dbo.'+@Name,CASE WHEN @ObjectID IS NULL THEN 'MISSING' ELSE @Kind END,@Definition,'v2026.10.19.4');
  FETCH NEXT FROM ModuleBackup INTO @Name,@Kind;
 END;
 CLOSE ModuleBackup;
 DEALLOCATE ModuleBackup;

 -- Small configuration/counter snapshots only. Old per-specimen journals remain untouched in place.
 DECLARE TableBackup CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM (VALUES
  (N'GPB_LOAI_CAUHINH_STB'),(N'GPB_STB_SOMAX'),(N'GPB_SOMAX_V2'),
  (N'GPB_LOAI_DICHVU_V2'),(N'GPB_STB_DAYSO')) x(Name);
 OPEN TableBackup;
 FETCH NEXT FROM TableBackup INTO @Name;
 WHILE @@FETCH_STATUS=0
 BEGIN
  SET @Json=NULL;
  IF OBJECT_ID(N'dbo.'+QUOTENAME(@Name),N'U') IS NOT NULL
  BEGIN
   SET @Sql=N'SELECT @J=(SELECT * FROM dbo.'+QUOTENAME(@Name)+N' FOR JSON PATH,INCLUDE_NULL_VALUES);';
   EXEC sys.sp_executesql @Sql,N'@J nvarchar(max) OUTPUT',@J=@Json OUTPUT;
  END;
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,DataJson,BackupVersion)
   VALUES(@RunID,N'dbo.'+@Name,'TABLE',@Json,'v2026.10.19.4');
  SELECT @Json=(SELECT c.name AS ColumnName,TYPE_NAME(c.user_type_id) AS SqlType,c.max_length,c.[precision],c.[scale],c.is_nullable,c.is_identity
    FROM sys.columns c WHERE c.object_id=OBJECT_ID(N'dbo.'+QUOTENAME(@Name)) ORDER BY c.column_id FOR JSON PATH);
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,DataJson,BackupVersion)
   VALUES(@RunID,N'dbo.'+@Name,'SCHEMA',@Json,'v2026.10.19.4');
  FETCH NEXT FROM TableBackup INTO @Name;
 END;
 CLOSE TableBackup;
 DEALLOCATE TableBackup;

 -- Only remove the two active tables' links to the retired series table; keep its historical FKs.
 DECLARE @Parent nvarchar(261),@FK sysname,@Undo nvarchar(max);
 DECLARE FKBackup CURSOR LOCAL FAST_FORWARD FOR
 SELECT QUOTENAME(OBJECT_SCHEMA_NAME(f.parent_object_id))+N'.'+QUOTENAME(OBJECT_NAME(f.parent_object_id)),f.name,
  N'ALTER TABLE '+QUOTENAME(OBJECT_SCHEMA_NAME(f.parent_object_id))+N'.'+QUOTENAME(OBJECT_NAME(f.parent_object_id))+
  CASE WHEN f.is_not_trusted=1 THEN N' WITH NOCHECK' ELSE N' WITH CHECK' END+N' ADD CONSTRAINT '+QUOTENAME(f.name)+
  N' FOREIGN KEY('+pc.Cols+N') REFERENCES '+QUOTENAME(OBJECT_SCHEMA_NAME(f.referenced_object_id))+N'.'+QUOTENAME(OBJECT_NAME(f.referenced_object_id))+N'('+rc.Cols+N');'+
  CASE WHEN f.is_disabled=1 THEN N' ALTER TABLE '+QUOTENAME(OBJECT_SCHEMA_NAME(f.parent_object_id))+N'.'+QUOTENAME(OBJECT_NAME(f.parent_object_id))+N' NOCHECK CONSTRAINT '+QUOTENAME(f.name)+N';' ELSE N'' END
 FROM sys.foreign_keys f
 CROSS APPLY(SELECT STRING_AGG(CONVERT(nvarchar(max),QUOTENAME(c.name)),N',') WITHIN GROUP(ORDER BY k.constraint_column_id) AS Cols
  FROM sys.foreign_key_columns k JOIN sys.columns c ON c.object_id=k.parent_object_id AND c.column_id=k.parent_column_id WHERE k.constraint_object_id=f.object_id) pc
 CROSS APPLY(SELECT STRING_AGG(CONVERT(nvarchar(max),QUOTENAME(c.name)),N',') WITHIN GROUP(ORDER BY k.constraint_column_id) AS Cols
  FROM sys.foreign_key_columns k JOIN sys.columns c ON c.object_id=k.referenced_object_id AND c.column_id=k.referenced_column_id WHERE k.constraint_object_id=f.object_id) rc
 WHERE f.parent_object_id IN(OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB'),OBJECT_ID(N'dbo.GPB_STB_SOMAX'))
   AND f.referenced_object_id=OBJECT_ID(N'dbo.GPB_STB_DAYSO');
 OPEN FKBackup;
 FETCH NEXT FROM FKBackup INTO @Parent,@FK,@Undo;
 WHILE @@FETCH_STATUS=0
 BEGIN
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,[Definition],BackupVersion)
   VALUES(@RunID,@Parent+N'.'+QUOTENAME(@FK),'FK',@Undo,'v2026.10.19.4');
  SET @Sql=N'ALTER TABLE '+@Parent+N' DROP CONSTRAINT '+QUOTENAME(@FK)+N';';
  EXEC sys.sp_executesql @Sql;
  FETCH NEXT FROM FKBackup INTO @Parent,@FK,@Undo;
 END;
 CLOSE FKBackup;
 DEALLOCATE FKBackup;

 -- v2026.10.19.4: SQL Server treats NULL as a value in a UNIQUE index.
 -- Keep uniqueness for legacy combinations; master-series rows have IDLoai=NULL.
 -- Archive before DROP; recreate after ALTER COLUMN and before inserting master rows.
 DECLARE @ConfigID int=OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB'),@LegacyRowCount bigint,
   @IndexID int,@IndexName sysname,@Keys nvarchar(max),@Includes nvarchar(max),
   @OldFilter nvarchar(max),@NormalizedFilter nvarchar(max),@Options nvarchar(max),
   @CreateBase nvarchar(max),@CreateOld nvarchar(max),@CreateNew nvarchar(max),
   @IndexJson nvarchar(max),@Filegroup sysname,@Compression nvarchar(60),
   @IndexError nvarchar(2048),@NeedsNullable bit;
 DECLARE @LegacyIndexes TABLE(Name sysname PRIMARY KEY,CreateSql nvarchar(max) NOT NULL,NeedsRebuild bit NOT NULL);
 SELECT @LegacyRowCount=COUNT_BIG(*) FROM dbo.GPB_LOAI_CAUHINH_STB WITH(TABLOCKX,HOLDLOCK);
 SELECT @NeedsNullable=CASE WHEN is_nullable=0 THEN 1 ELSE 0 END
 FROM sys.columns WHERE object_id=@ConfigID AND name=N'IDLoai';
 IF EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDLoai IS NOT NULL
           GROUP BY IDLoai,IDNoiThucHien,IDKichThuocMau HAVING COUNT_BIG(*)>1)
  THROW 54650,N'Cấu hình cũ có tổ hợp IDLoai/nơi thực hiện/kích thước bị trùng. Chưa thay đổi dữ liệu; cần kiểm tra các dòng này.',1;

 -- Also normalize an equivalent legacy index if its local name differs.
 DECLARE LegacyIndexBackup CURSOR LOCAL FAST_FORWARD FOR
 SELECT i.index_id,i.name FROM sys.indexes i WHERE i.object_id=@ConfigID
 AND (i.name=N'UX_GPB_LOAI_CAUHINH_STB_ToHop' OR
   (i.is_unique=1
    AND (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id=i.object_id AND k.index_id=i.index_id AND k.key_ordinal>0)=3
    AND (SELECT COUNT(*) FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
         WHERE k.object_id=i.object_id AND k.index_id=i.index_id AND k.key_ordinal>0
           AND c.name IN(N'IDLoai',N'IDNoiThucHien',N'IDKichThuocMau'))=3))
 ORDER BY i.index_id;
 OPEN LegacyIndexBackup;
 FETCH NEXT FROM LegacyIndexBackup INTO @IndexID,@IndexName;
 WHILE @@FETCH_STATUS=0
 BEGIN
  IF NOT EXISTS(SELECT 1 FROM sys.indexes i JOIN sys.data_spaces ds ON ds.data_space_id=i.data_space_id
       WHERE i.object_id=@ConfigID AND i.index_id=@IndexID AND i.is_unique=1 AND i.type=2
         AND i.is_primary_key=0 AND i.is_unique_constraint=0 AND i.is_disabled=0 AND i.is_hypothetical=0 AND ds.type='FG')
     OR (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id=@ConfigID AND k.index_id=@IndexID AND k.key_ordinal>0)<>3
     OR (SELECT COUNT(*) FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
         WHERE k.object_id=@ConfigID AND k.index_id=@IndexID AND k.key_ordinal>0
           AND c.name IN(N'IDLoai',N'IDNoiThucHien',N'IDKichThuocMau'))<>3
     OR EXISTS(SELECT 1 FROM sys.foreign_keys WHERE referenced_object_id=@ConfigID AND key_index_id=@IndexID)
  BEGIN
   SET @IndexError=N'Index '+QUOTENAME(@IndexName)+N' khác cấu trúc tổ hợp cũ được hỗ trợ hoặc đang được FK tham chiếu. Đã rollback, chưa bỏ ràng buộc.';
   THROW 54651,@IndexError,1;
  END;
  SELECT @OldFilter=i.filter_definition,@Filegroup=ds.name FROM sys.indexes i
    JOIN sys.data_spaces ds ON ds.data_space_id=i.data_space_id WHERE i.object_id=@ConfigID AND i.index_id=@IndexID;
  SET @NormalizedFilter=UPPER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
    COALESCE(@OldFilter,N''),N'[',N''),N']',N''),N'(',N''),N')',N''),N' ',N''),NCHAR(9),N''),NCHAR(13),N''),NCHAR(10),N''));
  IF @NormalizedFilter NOT IN(N'',N'IDLOAIISNOTNULL')
  BEGIN
   SET @IndexError=N'Index '+QUOTENAME(@IndexName)+N' có điều kiện lọc riêng. Đã rollback để giữ cấu hình hiện tại.';
   THROW 54652,@IndexError,1;
  END;
  SELECT @Keys=STRING_AGG(CONVERT(nvarchar(max),QUOTENAME(c.name)+CASE WHEN k.is_descending_key=1 THEN N' DESC' ELSE N' ASC' END),N',')
    WITHIN GROUP(ORDER BY k.key_ordinal)
  FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
  WHERE k.object_id=@ConfigID AND k.index_id=@IndexID AND k.key_ordinal>0;
  SELECT @Includes=STRING_AGG(CONVERT(nvarchar(max),QUOTENAME(c.name)),N',') WITHIN GROUP(ORDER BY k.index_column_id)
  FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
  WHERE k.object_id=@ConfigID AND k.index_id=@IndexID AND k.is_included_column=1;
  SELECT @Compression=data_compression_desc FROM sys.partitions WHERE object_id=@ConfigID AND index_id=@IndexID AND partition_number=1;
  SELECT @Options=N' WITH (PAD_INDEX='+CASE WHEN i.is_padded=1 THEN N'ON' ELSE N'OFF' END+
    -- Metadata 0 means full pages (same as 100); CREATE INDEX requires 1..100.
    N', FILLFACTOR='+CONVERT(nvarchar(3),CASE WHEN i.fill_factor=0 THEN 100 ELSE i.fill_factor END)+
    N', STATISTICS_NORECOMPUTE='+CASE WHEN s.no_recompute=1 THEN N'ON' ELSE N'OFF' END+
    N', ALLOW_ROW_LOCKS='+CASE WHEN i.allow_row_locks=1 THEN N'ON' ELSE N'OFF' END+
    N', ALLOW_PAGE_LOCKS='+CASE WHEN i.allow_page_locks=1 THEN N'ON' ELSE N'OFF' END+
    N', DATA_COMPRESSION='+@Compression
  FROM sys.indexes i JOIN sys.stats s ON s.object_id=i.object_id AND s.stats_id=i.index_id
  WHERE i.object_id=@ConfigID AND i.index_id=@IndexID;
  SET @CreateBase=N'CREATE UNIQUE NONCLUSTERED INDEX '+QUOTENAME(@IndexName)+N' ON dbo.[GPB_LOAI_CAUHINH_STB] ('+@Keys+N')'+
    CASE WHEN @Includes IS NOT NULL THEN N' INCLUDE ('+@Includes+N')' ELSE N'' END;
  SELECT @CreateOld=@CreateBase+CASE WHEN @OldFilter IS NOT NULL THEN N' WHERE '+@OldFilter ELSE N'' END+
    @Options+N', IGNORE_DUP_KEY='+CASE WHEN ignore_dup_key=1 THEN N'ON' ELSE N'OFF' END+N') ON '+QUOTENAME(@Filegroup)+N';'
  FROM sys.indexes WHERE object_id=@ConfigID AND index_id=@IndexID;
  SET @CreateNew=@CreateBase+N' WHERE [IDLoai] IS NOT NULL'+@Options+N', IGNORE_DUP_KEY=OFF) ON '+QUOTENAME(@Filegroup)+N';';
  SELECT @IndexJson=(SELECT i.name,i.type_desc,i.is_unique,i.is_primary_key,i.is_unique_constraint,
      i.is_disabled,i.is_hypothetical,i.filter_definition,i.fill_factor,i.is_padded,i.ignore_dup_key,
      i.allow_row_locks,i.allow_page_locks,ds.name AS FilegroupName,s.no_recompute,@Compression AS DataCompression,
      JSON_QUERY((SELECT c.name,k.key_ordinal,k.is_descending_key,k.is_included_column,k.index_column_id
        FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
        WHERE k.object_id=i.object_id AND k.index_id=i.index_id ORDER BY k.index_column_id FOR JSON PATH)) AS IndexColumns
    FROM sys.indexes i JOIN sys.data_spaces ds ON ds.data_space_id=i.data_space_id
      JOIN sys.stats s ON s.object_id=i.object_id AND s.stats_id=i.index_id
    WHERE i.object_id=@ConfigID AND i.index_id=@IndexID FOR JSON PATH,INCLUDE_NULL_VALUES);
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,[Definition],DataJson,BackupVersion)
   VALUES(@RunID,N'dbo.GPB_LOAI_CAUHINH_STB.'+@IndexName,'INDEX',@CreateOld,@IndexJson,'v2026.10.19.4');
  INSERT @LegacyIndexes(Name,CreateSql,NeedsRebuild)
   VALUES(@IndexName,@CreateNew,CASE WHEN @NeedsNullable=1 OR @OldFilter IS NULL THEN 1 ELSE 0 END);
  FETCH NEXT FROM LegacyIndexBackup INTO @IndexID,@IndexName;
 END;
 CLOSE LegacyIndexBackup;
 DEALLOCATE LegacyIndexBackup;

 -- Plan before mutating: an unexpected second index must not leave a half-applied patch.
 IF NOT EXISTS(SELECT 1 FROM @LegacyIndexes WHERE Name=N'UX_GPB_LOAI_CAUHINH_STB_ToHop')
 BEGIN
  INSERT dbo.GPB_SQL_BACKUP_V2(RunID,ObjectName,ObjectType,[Definition],DataJson,BackupVersion)
   VALUES(@RunID,N'dbo.GPB_LOAI_CAUHINH_STB.UX_GPB_LOAI_CAUHINH_STB_ToHop','INDEX',NULL,N'{"Existed":false}','v2026.10.19.4');
  INSERT @LegacyIndexes(Name,CreateSql,NeedsRebuild) VALUES(N'UX_GPB_LOAI_CAUHINH_STB_ToHop',
   N'CREATE UNIQUE NONCLUSTERED INDEX [UX_GPB_LOAI_CAUHINH_STB_ToHop] ON dbo.[GPB_LOAI_CAUHINH_STB] ([IDLoai],[IDNoiThucHien],[IDKichThuocMau]) WHERE [IDLoai] IS NOT NULL;',1);
 END;
 DECLARE LegacyIndexDrop CURSOR LOCAL FAST_FORWARD FOR SELECT li.Name FROM @LegacyIndexes li
   WHERE li.NeedsRebuild=1 AND EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=@ConfigID AND i.name=li.Name);
 OPEN LegacyIndexDrop;
 FETCH NEXT FROM LegacyIndexDrop INTO @IndexName;
 WHILE @@FETCH_STATUS=0
 BEGIN
  SET @Sql=N'DROP INDEX '+QUOTENAME(@IndexName)+N' ON dbo.[GPB_LOAI_CAUHINH_STB];';
  EXEC sys.sp_executesql @Sql;
  FETCH NEXT FROM LegacyIndexDrop INTO @IndexName;
 END;
 CLOSE LegacyIndexDrop;
 DEALLOCATE LegacyIndexDrop;

 -- Additive config/counter columns; separate compilation avoids invalid-column errors.
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'IF COL_LENGTH(N''dbo.GPB_LOAI_CAUHINH_STB'',N''MaDaySo'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB ADD MaDaySo varchar(50) NULL;
IF COL_LENGTH(N''dbo.GPB_LOAI_CAUHINH_STB'',N''IDLoaiV2'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB ADD IDLoaiV2 int NULL;
IF COL_LENGTH(N''dbo.GPB_LOAI_CAUHINH_STB'',N''LaDaySoChinh'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB ADD LaDaySoChinh bit NOT NULL CONSTRAINT DF_GPB_STB_Config_Master_202610192 DEFAULT(0);
IF COL_LENGTH(N''dbo.GPB_LOAI_CAUHINH_STB'',N''TenDaySo'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB ADD TenDaySo nvarchar(200) NULL;
-- V2 config rows have a distinct IDLoaiV2; never insert V2 IDs into the old GPB_LOAI key.
IF EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N''dbo.GPB_LOAI_CAUHINH_STB'') AND name=N''IDLoai'' AND is_nullable=0)
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB ALTER COLUMN IDLoai int NULL;
IF OBJECT_ID(N''dbo.GPB_STB_SOMAX'',N''U'') IS NULL
 CREATE TABLE dbo.GPB_STB_SOMAX
 (MaDaySo varchar(50) NOT NULL,Nam smallint NOT NULL,SoMax bigint NOT NULL,SoDaCap bigint NOT NULL,
  NgayCapNhat datetime2 NOT NULL CONSTRAINT DF_GPB_STB_SOMAX_Ngay DEFAULT SYSDATETIME(),
  NguoiCapNhat nvarchar(100) NULL,
  CONSTRAINT PK_GPB_STB_SOMAX PRIMARY KEY(MaDaySo,Nam),
  CONSTRAINT CK_GPB_STB_SOMAX CHECK(Nam BETWEEN 1000 AND 9999 AND SoMax>=SoDaCap AND SoDaCap>=0));
IF COL_LENGTH(N''dbo.GPB_STB_SOMAX'',N''IDCauHinhSTB'') IS NULL
 ALTER TABLE dbo.GPB_STB_SOMAX ADD IDCauHinhSTB int NULL;
';
    EXEC sys.sp_executesql @Sql;

 -- Restore legacy uniqueness AFTER nullable-column DDL and BEFORE master-row migration.
 DECLARE LegacyIndexCreate CURSOR LOCAL FAST_FORWARD FOR SELECT CreateSql FROM @LegacyIndexes WHERE NeedsRebuild=1;
 OPEN LegacyIndexCreate;
 FETCH NEXT FROM LegacyIndexCreate INTO @Sql;
 WHILE @@FETCH_STATUS=0
 BEGIN
  EXEC sys.sp_executesql @Sql;
  FETCH NEXT FROM LegacyIndexCreate INTO @Sql;
 END;
 CLOSE LegacyIndexCreate;
 DEALLOCATE LegacyIndexCreate;

 -- The pure formatter is needed by first-cutover validation.
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_Format
(@Format VARCHAR(100), @Leng SMALLINT, @So BIGINT, @Ngay DATE)
RETURNS VARCHAR(100)
AS
BEGIN
    SET @Format=UPPER(LTRIM(RTRIM(@Format)));
    IF @Ngay IS NULL OR @So<1 OR @Leng NOT BETWEEN 1 AND 12 OR CHARINDEX(''YY'',@Format)=0 RETURN NULL;
    DECLARE @Start INT=CHARINDEX(''0'',@Format), @Count INT=0, @N VARCHAR(20)=CONVERT(VARCHAR(20),@So);
    IF @Start=0 OR LEN(@N)>@Leng RETURN NULL;
    WHILE SUBSTRING(@Format,@Start+@Count,1)=''0'' SET @Count+=1;
    IF @Count<>@Leng OR CHARINDEX(''0'',SUBSTRING(@Format,@Start+@Count,100))>0 RETURN NULL;
    -- Locate the sequence placeholder BEFORE replacing years/months ending in zero.
    DECLARE @Number VARCHAR(12)=RIGHT(REPLICATE(''0'',@Leng)+@N,@Leng);
    DECLARE @Prefix VARCHAR(100)=LEFT(@Format,@Start-1), @Suffix VARCHAR(100)=SUBSTRING(@Format,@Start+@Count,100);
    SET @Prefix=REPLACE(REPLACE(REPLACE(@Prefix,''YYYY'',CONVERT(CHAR(4),YEAR(@Ngay))),
        ''YY'',RIGHT(CONVERT(CHAR(4),YEAR(@Ngay)),2)),''MM'',RIGHT(''0''+CONVERT(VARCHAR(2),MONTH(@Ngay)),2));
    SET @Suffix=REPLACE(REPLACE(REPLACE(@Suffix,''YYYY'',CONVERT(CHAR(4),YEAR(@Ngay))),
        ''YY'',RIGHT(CONVERT(CHAR(4),YEAR(@Ngay)),2)),''MM'',RIGHT(''0''+CONVERT(VARCHAR(2),MONTH(@Ngay)),2));
    RETURN @Prefix+@Number+@Suffix;
END;';
    EXEC sys.sp_executesql @Sql;
 IF @Already=0
 BEGIN
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- This block executes once. A rerun of the installer does not copy old counters again.
UPDATE dbo.GPB_LOAI_CAUHINH_STB SET MaDaySo=COALESCE(UPPER(NULLIF(LTRIM(RTRIM(MaDaySo)),'''')),
    ''STB_''+CONVERT(varchar(12),IDCauHinhSTB)),FormatSTB=UPPER(LTRIM(RTRIM(FormatSTB)));
UPDATE dbo.GPB_STB_SOMAX SET MaDaySo=UPPER(LTRIM(RTRIM(MaDaySo)));
IF EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB GROUP BY MaDaySo
          HAVING MIN(FormatSTB)<>MAX(FormatSTB) OR MIN(LengSTB)<>MAX(LengSTB))
 THROW 54610,N''Cùng mã dãy nhưng khác định dạng hoặc độ dài. Chưa chuyển dữ liệu; xem bản backup để đối chiếu.'',1;

-- A master row has IDLoai=NULL. Existing V1 binding rows/IDs are retained unchanged.
INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,LaDaySoChinh,MaDaySo,TenDaySo,FormatSTB,LengSTB,TrangThai)
SELECT NULL,1,c.MaDaySo,COALESCE(MAX(l.TenLoai),CONVERT(nvarchar(200),c.MaDaySo)),MIN(c.FormatSTB),MIN(c.LengSTB),MIN(c.TrangThai)
FROM dbo.GPB_LOAI_CAUHINH_STB c LEFT JOIN dbo.GPB_LOAI l ON l.IDLoai=c.IDLoai
WHERE c.LaDaySoChinh=0 AND NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB m WHERE m.MaDaySo=c.MaDaySo AND m.LaDaySoChinh=1)
GROUP BY c.MaDaySo;

-- Preserve old series that have counters even when no service is currently bound to them.
IF OBJECT_ID(N''dbo.GPB_STB_DAYSO'',N''U'') IS NOT NULL
 EXEC(N''INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,LaDaySoChinh,MaDaySo,TenDaySo,FormatSTB,LengSTB,TrangThai)
   SELECT NULL,1,UPPER(LTRIM(RTRIM(d.MaDaySo))),d.TenDaySo,UPPER(LTRIM(RTRIM(d.FormatSTB))),d.LengSTB,1 FROM dbo';
    SET @Sql+=N'.GPB_STB_DAYSO d
   WHERE NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB c WHERE c.MaDaySo=UPPER(LTRIM(RTRIM(d.MaDaySo))) AND c.LaDaySoChinh=1);'');

DECLARE @Type int,@Code varchar(30),@Name nvarchar(200),@Symbol varchar(10),@Length smallint,
        @Status smallint,@Pattern varchar(100),@Config int;
DECLARE TypeCursor CURSOR LOCAL FAST_FORWARD FOR
 SELECT IDLoaiV2,MaLoai,TenLoai,KyHieu,LengSTB,TrangThai FROM dbo.GPB_LOAI_DICHVU_V2 ORDER BY IDLoaiV2;
OPEN TypeCursor;
FETCH NEXT FROM TypeCursor INTO @Type,@Code,@Name,@Symbol,@Length,@Status;
WHILE @@FETCH_STATUS=0
BEGIN
 SET @Code=UPPER(LTRIM(RTRIM(@Code)));
 SET @Pattern=''YY''+@Symbol+REPLICATE(''0'',@Length);
 SET @Config=NULL;
 SELECT @Config=IDCauHinhSTB FROM dbo.GPB_LOAI_CAUHINH_STB WHERE MaDaySo=@Code AND LaDaySoChinh=1;
 IF @Config IS NOT NULL AND EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDCauHinhSTB=@Config
     AND (FormatSTB<>@Pattern OR LengSTB<>@Length))
  THROW 54611,N''Mã loại V2 trùng mã dãy cũ nhưng định dạng khác. Chưa thay đổi dữ liệu; cần đối chiếu cấu hình.'',1;
 IF @Config IS NULL
  INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,IDLoaiV2,LaDaySoChinh,MaDaySo,TenDaySo,FormatSTB,LengSTB,TrangThai)
  VALUES(NULL,@Type,1,@Code,@Name,@Pattern,@Length,@Status);
 ELSE UPDATE dbo.GPB_LOAI_CAUHINH_STB SET IDLoaiV2=@Type,TenDaySo=@Name,TrangThai=@Status WHERE IDCauHinhSTB=@Config;
 FETCH NEXT FROM TypeCursor INTO @Type,@Code,@Name,@Symbol,@Length,@Status;
END;
CLOSE TypeCursor;
DEALLOCATE TypeCursor;

IF EXISTS(SE';
    SET @Sql+=N'LECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE LaDaySoChinh=1
          AND (dbo.ufn_GPB_STB_Format(FormatSTB,LengSTB,1,CONVERT(date,GETDATE())) IS NULL
            OR LEN(dbo.ufn_GPB_STB_Format(FormatSTB,LengSTB,1,CONVERT(date,GETDATE())))>COL_LENGTH(N''dbo.GPB_NHANMAU'',N''SoTieuBan'')))
 THROW 54612,N''Có dãy số cũ không hợp lệ. Sửa cấu hình trước khi chuyển đổi.'',1;
IF EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX s WHERE NOT EXISTS
          (SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB c WHERE c.MaDaySo=s.MaDaySo AND c.LaDaySoChinh=1))
 THROW 54613,N''Bộ đếm cũ không có cấu hình định dạng tương ứng. Chưa chuyển đổi.'',1;

-- The running receiving/max forms use V2. Its saved cursor wins on the same series/year,
-- including an intentional lower overwrite. Do not replace it with MAX(issued-history).
UPDATE target SET SoMax=source.SoMax,SoDaCap=source.SoMax,
    NgayCapNhat=source.NgayCapNhat,NguoiCapNhat=source.NguoiCapNhat
FROM dbo.GPB_STB_SOMAX target
JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.MaDaySo=target.MaDaySo AND c.LaDaySoChinh=1
JOIN dbo.GPB_SOMAX_V2 source ON source.IDLoaiV2=c.IDLoaiV2 AND source.Nam=target.Nam;
INSERT dbo.GPB_STB_SOMAX(MaDaySo,Nam,SoMax,SoDaCap,NguoiCapNhat,NgayCapNhat)
 SELECT c.MaDaySo,s.Nam,s.SoMax,s.SoMax,s.NguoiCapNhat,s.NgayCapNhat
 FROM dbo.GPB_SOMAX_V2 s JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDLoaiV2=s.IDLoaiV2 AND c.LaDaySoChinh=1
 WHERE NOT EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX t WHERE t.MaDaySo=c.MaDaySo AND t.Nam=s.Nam);
UPDATE s SET IDCauHinhSTB=c.IDCauHinhSTB';
    SET @Sql+=N'
 FROM dbo.GPB_STB_SOMAX s JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.MaDaySo=s.MaDaySo AND c.LaDaySoChinh=1;
IF EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX s JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDCauHinhSTB=s.IDCauHinhSTB
          WHERE s.SoMax<0 OR s.SoMax>=POWER(CONVERT(bigint,10),c.LengSTB))
 THROW 54614,N''Số max hiện tại vượt độ dài cấu hình. Chưa chuyển đổi.'',1;
';
    EXEC sys.sp_executesql @Sql;
 END;
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'IF EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX WHERE IDCauHinhSTB IS NULL)
 THROW 54615,N''Bộ đếm chưa liên kết đầy đủ với bảng cấu hình.'',1;
IF EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N''dbo.GPB_STB_SOMAX'') AND name=N''IDCauHinhSTB'' AND is_nullable=1)
 ALTER TABLE dbo.GPB_STB_SOMAX ALTER COLUMN IDCauHinhSTB int NOT NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N''dbo.GPB_LOAI_CAUHINH_STB'') AND name=N''UX_GPB_STB_Master_202610192'')
 CREATE UNIQUE INDEX UX_GPB_STB_Master_202610192 ON dbo.GPB_LOAI_CAUHINH_STB(MaDaySo)
 WHERE LaDaySoChinh=1 AND MaDaySo IS NOT NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N''dbo.GPB_LOAI_CAUHINH_STB'') AND name=N''UX_GPB_STB_TypeV2_202610192'')
 CREATE UNIQUE INDEX UX_GPB_STB_TypeV2_202610192 ON dbo.GPB_LOAI_CAUHINH_STB(IDLoaiV2)
 WHERE IDLoaiV2 IS NOT NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N''dbo.GPB_LOAI_CAUHINH_STB'') AND name=N''UX_GPB_STB_ConfigCode_202610192'')
 CREATE UNIQUE INDEX UX_GPB_STB_ConfigCode_202610192 ON dbo.GPB_LOAI_CAUHINH_STB(IDCauHinhSTB,MaDaySo);
IF OBJECT_ID(N''dbo.FK_GPB_STB_CounterConfig_202610192'',N''F'') IS NULL
 ALTER TABLE dbo.GPB_STB_SOMAX WITH CHECK ADD CONSTRAINT FK_GPB_STB_CounterConfig_202610192
 FOREIGN KEY(IDCauHinhSTB,MaDaySo) REFERENCES dbo.GPB_LOAI_CAUHINH_STB(IDCauHinhSTB,MaDaySo);
IF OBJECT_ID(N''dbo.FK_GPB_STB_ConfigTypeV2_202610192'',N''F'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB WITH CHECK ADD CONSTRAINT FK_GPB_STB_Co';
    SET @Sql+=N'nfigTypeV2_202610192
 FOREIGN KEY(IDLoaiV2) REFERENCES dbo.GPB_LOAI_DICHVU_V2(IDLoaiV2);
IF OBJECT_ID(N''dbo.CK_GPB_STB_Master_202610192'',N''C'') IS NULL
 ALTER TABLE dbo.GPB_LOAI_CAUHINH_STB WITH CHECK ADD CONSTRAINT CK_GPB_STB_Master_202610192 CHECK
 ((LaDaySoChinh=1 AND IDLoai IS NULL AND MaDaySo IS NOT NULL AND TenDaySo IS NOT NULL)
   OR (LaDaySoChinh=0 AND IDLoaiV2 IS NULL));
';
    EXEC sys.sp_executesql @Sql;

 -- Install ufn_GPB_STB_Format_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_Format_V2
(@Nam SMALLINT,@KyHieu VARCHAR(10),@Leng SMALLINT,@So BIGINT)
RETURNS VARCHAR(20)
AS
BEGIN
 IF @Nam NOT BETWEEN 2000 AND 2099 OR @Leng NOT BETWEEN 1 AND 8 OR @So<1
    OR @So>=POWER(CONVERT(BIGINT,10),@Leng) OR LEN(ISNULL(@KyHieu,''''))+@Leng+2>10 RETURN NULL;
 RETURN RIGHT(CONVERT(VARCHAR(4),@Nam),2)+ISNULL(@KyHieu,'''')+
        RIGHT(REPLICATE(''0'',@Leng)+CONVERT(VARCHAR(20),@So),@Leng);
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_KhoaCapSo
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_KhoaCapSo
AS
BEGIN
 SET NOCOUNT ON;
 IF @@TRANCOUNT=0 THROW 54500,N''Cấp số phải nằm trong transaction nhận mẫu.'',1;
 DECLARE @Lock int;
 -- Same order for all new writers; also excludes writers from the previous V1/V2 release.
 EXEC @Lock=sys.sp_getapplock @Resource=N''GPB_STB_CAPSO_V2'',@LockMode=''Exclusive'',@LockOwner=''Transaction'',@LockTimeout=15000;
 IF @Lock<0 THROW 54501,N''Chưa lấy được khóa cấp số. Hãy thử lại.'',1;
 EXEC @Lock=sys.sp_getapplock @Resource=N''GPB_STB_ANNUAL'',@LockMode=''Exclusive'',@LockOwner=''Transaction'',@LockTimeout=15000;
 IF @Lock<0 THROW 54501,N''Chưa lấy được khóa cấp số. Hãy thử lại.'',1;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_KhoaCapSo_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_KhoaCapSo_V2
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_KhoaCapSo;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install ufn_GPB_STB_ParseSpecimen
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_ParseSpecimen
(@Format varchar(100),@Leng smallint,@SoTieuBan varchar(100))
RETURNS TABLE
AS
RETURN
(
 SELECT CONVERT(smallint,y.Nam) AS Nam,a.So AS SoThuTu
 FROM (SELECT CHARINDEX(''0'',@Format) AS SPos,
       CASE WHEN CHARINDEX(''YYYY'',@Format)>0 THEN CHARINDEX(''YYYY'',@Format) ELSE CHARINDEX(''YY'',@Format) END AS YPos,
       CASE WHEN CHARINDEX(''YYYY'',@Format)>0 THEN 4 ELSE 2 END AS YLen,
       CHARINDEX(''MM'',@Format) AS MPos) p
 CROSS APPLY(SELECT TRY_CONVERT(int,SUBSTRING(@SoTieuBan,p.YPos,p.YLen)) AS Y,
       TRY_CONVERT(bigint,SUBSTRING(@SoTieuBan,p.SPos,CASE WHEN @Leng>0 THEN @Leng ELSE 0 END)) AS So,
       CASE WHEN p.MPos=0 THEN 1 ELSE TRY_CONVERT(int,SUBSTRING(@SoTieuBan,p.MPos,2)) END AS M) a
 CROSS APPLY(SELECT CASE WHEN p.YLen=2 THEN 2000+a.Y ELSE a.Y END AS Nam) y
 CROSS APPLY(SELECT TRY_CONVERT(date,CONCAT(y.Nam,RIGHT(''0''+CONVERT(varchar(2),a.M),2),''01''),112) AS Ngay) dt
 WHERE p.SPos>0 AND p.YPos>0 AND @Leng BETWEEN 1 AND 12 AND y.Nam BETWEEN 1000 AND 9999
 AND a.So>0 AND dt.Ngay IS NOT NULL AND DATALENGTH(@SoTieuBan)=LEN(@Format)
 AND dbo.ufn_GPB_STB_Format(@Format,@Leng,a.So,dt.Ngay) COLLATE Latin1_General_100_BIN2
     =@SoTieuBan COLLATE Latin1_General_100_BIN2
);';
    EXEC sys.sp_executesql @Sql;

 -- Install ufn_GPB_STB_HasUsage
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_HasUsage
(@MaDaySo varchar(50),@Nam smallint)
RETURNS bit
AS
BEGIN
 DECLARE @Format varchar(100),@Leng smallint;
 SELECT @Format=FormatSTB,@Leng=LengSTB FROM dbo.GPB_LOAI_CAUHINH_STB
 WHERE MaDaySo=@MaDaySo AND LaDaySoChinh=1;
 IF EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX WHERE MaDaySo=@MaDaySo
    AND (@Nam IS NULL OR Nam=@Nam) AND (SoMax>0 OR SoDaCap>0)) RETURN 1;
 IF @Format IS NULL RETURN 0;
 IF EXISTS
 (SELECT 1 FROM
   (SELECT CONVERT(varchar(100),SoTieuBan) AS SoTieuBan FROM dbo.GPB_NHANMAU
    UNION SELECT CONVERT(varchar(100),SoTieuBan) FROM dbo.GPB_KETQUAGPB
    UNION SELECT CONVERT(varchar(100),SoTieuBan) FROM dbo.GPB_KQBENHPAP
    UNION SELECT CONVERT(varchar(100),SoTieuBan) FROM dbo.GPB_TECH_MoTaDaiThe
    UNION SELECT CONVERT(varchar(100),SoTieuBanTam) FROM dbo.GPB_TECH_MoTaDaiThe
    UNION SELECT CONVERT(varchar(100),SoTieuBan) FROM dbo.GPB_CKS_SIGNATURE_LOG) n
  CROSS APPLY dbo.ufn_GPB_STB_ParseSpecimen(@Format,@Leng,n.SoTieuBan) p
  WHERE @Nam IS NULL OR p.Nam=@Nam) RETURN 1;
 RETURN 0;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install ufn_GPB_STB_NextAvailable
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_NextAvailable
(@MaDaySo varchar(50),@Nam smallint,@SoMax bigint,@Ngay date)
RETURNS bigint
AS
BEGIN
 DECLARE @Format varchar(100),@Leng smallint,@Code varchar(100),@Next bigint=ISNULL(@SoMax,0)+1;
 SELECT @Format=FormatSTB,@Leng=LengSTB FROM dbo.GPB_LOAI_CAUHINH_STB
 WHERE MaDaySo=@MaDaySo AND LaDaySoChinh=1;
 IF @Leng IS NULL OR @SoMax<0 OR @Nam NOT BETWEEN 1000 AND 9999 RETURN NULL;
 SET @Ngay=ISNULL(@Ngay,DATEFROMPARTS(@Nam,1,1));
 IF YEAR(@Ngay)<>@Nam RETURN NULL;
 WHILE @Next<POWER(CONVERT(bigint,10),@Leng)
 BEGIN
  SET @Code=dbo.ufn_GPB_STB_Format(@Format,@Leng,@Next,@Ngay);
  IF @Code IS NULL RETURN NULL;
  IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WHERE SoTieuBan=@Code)
    AND NOT EXISTS(SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@Code)
    AND NOT EXISTS(SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@Code)
    AND NOT EXISTS(SELECT 1 FROM dbo.GPB_TECH_MoTaDaiThe WHERE SoTieuBan=@Code OR SoTieuBanTam=@Code)
    AND NOT EXISTS(SELECT 1 FROM dbo.GPB_CKS_SIGNATURE_LOG WHERE SoTieuBan=@Code) RETURN @Next;
  SET @Next+=1;
 END;
 RETURN NULL;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install ufn_GPB_STB_TiepTheo_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER FUNCTION dbo.ufn_GPB_STB_TiepTheo_V2
(@IDLoaiV2 int,@Nam smallint,@SoMax bigint)
RETURNS bigint
AS
BEGIN
 DECLARE @Ma varchar(50);
 SELECT @Ma=MaDaySo FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDLoaiV2=@IDLoaiV2 AND LaDaySoChinh=1;
 RETURN dbo.ufn_GPB_STB_NextAvailable(@Ma,@Nam,@SoMax,DATEFROMPARTS(@Nam,1,1));
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_Next_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_Next_V2
 @IDDichVuConV2 int,@DVuCode varchar(20),@CapSo bit=0,@NguoiTao nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 IF @CapSo IS NULL OR @CapSo NOT IN(0,1) THROW 54502,N''Tham số cấp số không hợp lệ.'',1;
 IF @CapSo=1 EXEC dbo.usp_GPB_STB_KhoaCapSo;
 DECLARE @ID int,@IDLoai int,@Ma varchar(50),@Format varchar(100),@Leng smallint,@MaCon varchar(50),
   @Ngay date=CONVERT(date,GETDATE()),@Nam smallint,@SoMax bigint,@Next bigint,@SoTB varchar(100);
 SET @Nam=YEAR(@Ngay);
 SELECT @ID=s.IDCauHinhSTB,@IDLoai=c.IDLoaiV2,@Ma=s.MaDaySo,@Format=s.FormatSTB,@Leng=s.LengSTB,@MaCon=c.MaDichVuCon
 FROM dbo.GPB_DICHVU_CON_V2 c
 JOIN dbo.GPB_DICHVU d ON d.DVuCode=c.DVuCode
 JOIN dbo.GPB_LOAI_CAUHINH_STB s ON s.IDLoaiV2=c.IDLoaiV2 AND s.LaDaySoChinh=1
 WHERE c.IDDichVuConV2=@IDDichVuConV2 AND c.DVuCode=@DVuCode AND c.Xoa=0 AND ISNULL(d.Xoa,0)=0 AND s.TrangThai=0;
 IF @ID IS NULL THROW 54503,N''Dịch vụ con chưa có cấu hình cấp số hoặc đã ngưng sử dụng.'',1;
 IF @Nam NOT BETWEEN 2000 AND 2099 THROW 54504,N''Năm ngoài phạm vi định dạng số V2.'',1;
 IF LEN(@Ma)>30 THROW 54505,N''Mã dãy V2 vượt 30 ký tự.'',1;
 SELECT @SoMax=SoMax FROM dbo.GPB_STB_SOMAX WHERE MaDaySo=@Ma AND Nam=@Nam;
 SET @Next=dbo.ufn_GPB_STB_NextAvailable(@Ma,@Nam,ISNULL(@SoMax,0),@Ngay);
 IF @Next IS NULL THROW 54506,N''Dãy số đã hết số hoặc cấu hình không hợp lệ.'',1;
 SET @SoTB=dbo.ufn_GPB_STB_Format(@Format,@Leng,@';
    SET @Sql+=N'Next,@Ngay);
 IF LEN(@SoTB)>COL_LENGTH(N''dbo.GPB_NHANMAU'',N''SoTieuBan'') THROW 54507,N''Số tiêu bản vượt độ dài cột nhận mẫu.'',1;
 IF @CapSo=1
 BEGIN
  UPDATE dbo.GPB_STB_SOMAX SET SoMax=@Next,SoDaCap=@Next,IDCauHinhSTB=@ID,
       NgayCapNhat=SYSDATETIME(),NguoiCapNhat=@NguoiTao WHERE MaDaySo=@Ma AND Nam=@Nam;
  IF @@ROWCOUNT=0
   INSERT dbo.GPB_STB_SOMAX(MaDaySo,Nam,SoMax,SoDaCap,IDCauHinhSTB,NguoiCapNhat)
   VALUES(@Ma,@Nam,@Next,@Next,@ID,@NguoiTao);
 END;
 SELECT @SoTB AS SoTieuBan,@IDLoai AS IDLoaiV2,CONVERT(varchar(30),@Ma) AS MaDaySo,
   @Nam AS Nam,@Next AS SoTiepTheo,@Leng AS LengSTB,@Format AS FormatSTB,@MaCon AS MaDichVuCon;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_DuKien_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_DuKien_V2 @IDDichVuConV2 int,@DVuCode varchar(20)
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_Next_V2 @IDDichVuConV2,@DVuCode,0,NULL;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_CapSo_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_CapSo_V2
 @IDDichVuConV2 int,@DVuCode varchar(20),@NguoiTao nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_Next_V2 @IDDichVuConV2,@DVuCode,1,@NguoiTao;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_NhanMau_DichVuCon_Save_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_NhanMau_DichVuCon_Save_V2
 @SoTieuBan varchar(100),@IDDichVuConV2 int,@DVuCode varchar(20),@IsNew bit=0
AS
BEGIN
 SET NOCOUNT ON;
 IF @@TRANCOUNT=0 THROW 54508,N''Lưu thông tin cấp số phải cùng transaction nhận mẫu.'',1;
 IF @IsNew=0
 BEGIN
  IF NOT EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU WITH(UPDLOCK,HOLDLOCK) WHERE SoTieuBan=@SoTieuBan
    AND ((IDDichVuConV2=@IDDichVuConV2 AND DVuCode=@DVuCode) OR (IDDichVuConV2 IS NULL AND @IDDichVuConV2=0)))
   THROW 54509,N''Hồ sơ đã nhận phải giữ dịch vụ con và dịch vụ HIS đã cấp số.'',1;
  RETURN;
 END;
 IF ISNULL(APPLOCK_MODE(N''public'',N''GPB_STB_CAPSO_V2'',N''Transaction''),N''NoLock'')<>N''Exclusive''
  THROW 54510,N''Chưa giữ khóa cấp số khi lưu nhận mẫu.'',1;
 -- Parse the actual allocated specimen, not GETDATE(), including a transaction spanning New Year.
 DECLARE @Config int,@Nam smallint,@So bigint,@Format varchar(100),@Leng smallint,@Loai int,@Ma varchar(50);
 SELECT @Config=s.IDCauHinhSTB,@Format=s.FormatSTB,@Leng=s.LengSTB,@Loai=s.IDLoaiV2,@Ma=s.MaDaySo,
     @Nam=p.Nam,@So=p.SoThuTu
 FROM dbo.GPB_LOAI_CAUHINH_STB s
 JOIN dbo.GPB_DICHVU_CON_V2 c ON c.IDLoaiV2=s.IDLoaiV2 AND c.IDDichVuConV2=@IDDichVuConV2 AND c.DVuCode=@DVuCode
 CROSS APPLY dbo.ufn_GPB_STB_ParseSpecimen(s.FormatSTB,s.LengSTB,@SoTieuBan) p
 WHERE s.LaDaySoChinh=1;
 IF @Nam IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX
    WHERE MaDaySo=@Ma AND Nam=@Nam AND SoMax=@So AND IDC';
    SET @Sql+=N'auHinhSTB=@Config)
  THROW 54511,N''Số tiêu bản không khớp lần cấp số trong transaction nhận mẫu.'',1;
 UPDATE n SET IDDichVuConV2=c.IDDichVuConV2,MaDichVuConV2=c.MaDichVuCon,TenDichVuConV2=c.TenDVu,
   IDLoaiDichVuV2=@Loai,NamCapSoV2=@Nam,SoThuTuCapSoV2=@So,MauSoTieuBanV2=@Format,
   ManHinhNhapKQV2=l.ManHinhNhapKQ
 FROM dbo.GPB_NHANMAU n
 JOIN dbo.GPB_DICHVU_CON_V2 c ON c.IDDichVuConV2=@IDDichVuConV2 AND c.DVuCode=@DVuCode
 JOIN dbo.GPB_LOAI_DICHVU_V2 l ON l.IDLoaiV2=c.IDLoaiV2
 WHERE n.SoTieuBan=@SoTieuBan AND n.DVuCode=@DVuCode;
 IF @@ROWCOUNT<>1 THROW 54512,N''Không lưu được thông tin dịch vụ con trên nhận mẫu.'',1;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_NhanMau_ByHIS_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_NhanMau_ByHIS_V2 @IDChiTietChiDinh bigint
AS
BEGIN
 SET NOCOUNT ON;
 SELECT TOP(1) n.SoTieuBan,n.IDDichVuConV2,n.MaDichVuConV2,n.IDLoaiDichVuV2,
    n.NamCapSoV2,n.SoThuTuCapSoV2,n.MauSoTieuBanV2,COALESCE(c.MaDaySo,l.MaLoai) AS MaDaySo
 FROM dbo.GPB_NHANMAU n
 LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDLoaiV2=n.IDLoaiDichVuV2 AND c.LaDaySoChinh=1
 LEFT JOIN dbo.GPB_LOAI_DICHVU_V2 l ON l.IDLoaiV2=n.IDLoaiDichVuV2
 WHERE n.IDChiTietChiDinh=@IDChiTietChiDinh ORDER BY n.NgayNhan,n.SoTieuBan;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_DaySo_Get
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_DaySo_Get
AS
BEGIN
 SET NOCOUNT ON;
 SELECT MaDaySo,TenDaySo,FormatSTB,LengSTB,YEAR(GETDATE()) AS NamHeThong
 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE LaDaySoChinh=1 AND TrangThai=0 ORDER BY TenDaySo,MaDaySo;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Get
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Get
AS
BEGIN
 SET NOCOUNT ON;
 ;WITH Counters AS
 (SELECT MaDaySo,Nam,SoMax,SoDaCap,NgayCapNhat,NguoiCapNhat FROM dbo.GPB_STB_SOMAX
  UNION ALL
  SELECT c.MaDaySo,CONVERT(smallint,YEAR(GETDATE())),CONVERT(bigint,0),CONVERT(bigint,0),CONVERT(datetime2,NULL),CONVERT(nvarchar(100),NULL)
  FROM dbo.GPB_LOAI_CAUHINH_STB c WHERE c.LaDaySoChinh=1 AND NOT EXISTS
   (SELECT 1 FROM dbo.GPB_STB_SOMAX s WHERE s.MaDaySo=c.MaDaySo AND s.Nam=YEAR(GETDATE())))
 SELECT c.MaDaySo,c.TenDaySo,s.Nam,s.SoMax,s.SoDaCap,
   dbo.ufn_GPB_STB_NextAvailable(c.MaDaySo,s.Nam,s.SoMax,
     CASE WHEN s.Nam=YEAR(GETDATE()) THEN CONVERT(date,GETDATE()) ELSE DATEFROMPARTS(s.Nam,1,1) END) AS SoTiepTheo,
   c.FormatSTB,c.LengSTB,s.NgayCapNhat,s.NguoiCapNhat,c.IDLoaiV2
 FROM Counters s JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.MaDaySo=s.MaDaySo AND c.LaDaySoChinh=1
 ORDER BY s.Nam DESC,c.TenDaySo,c.MaDaySo;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Get_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Get_V2
AS
BEGIN
 SET NOCOUNT ON;
 ;WITH Counters AS
 (SELECT MaDaySo,Nam,SoMax,SoDaCap,NgayCapNhat,NguoiCapNhat FROM dbo.GPB_STB_SOMAX
  UNION ALL
  SELECT c.MaDaySo,CONVERT(smallint,YEAR(GETDATE())),CONVERT(bigint,0),CONVERT(bigint,0),CONVERT(datetime2,NULL),CONVERT(nvarchar(100),NULL)
  FROM dbo.GPB_LOAI_CAUHINH_STB c WHERE c.LaDaySoChinh=1 AND c.IDLoaiV2 IS NOT NULL AND NOT EXISTS
   (SELECT 1 FROM dbo.GPB_STB_SOMAX s WHERE s.MaDaySo=c.MaDaySo AND s.Nam=YEAR(GETDATE())))
 SELECT CONVERT(varchar(30),c.MaDaySo) AS MaDaySo,c.TenDaySo,s.Nam,s.SoMax,s.SoDaCap,
   dbo.ufn_GPB_STB_NextAvailable(c.MaDaySo,s.Nam,s.SoMax,DATEFROMPARTS(s.Nam,1,1)) AS SoTiepTheo,
   c.FormatSTB,c.LengSTB,s.NgayCapNhat,s.NguoiCapNhat
 FROM Counters s JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.MaDaySo=s.MaDaySo AND c.LaDaySoChinh=1 AND c.IDLoaiV2 IS NOT NULL
 ORDER BY s.Nam DESC,c.IDLoaiV2;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Save
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Save
 @MaDaySo varchar(50),@Nam smallint,@SoMax bigint,@TenDaySo nvarchar(200)=NULL,@NguoiCapNhat nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 IF @SoMax IS NULL OR @SoMax<0 OR @Nam IS NULL OR @Nam NOT BETWEEN 1000 AND 9999
  THROW 54520,N''Năm hoặc số max không hợp lệ.'',1;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  SET @MaDaySo=UPPER(LTRIM(RTRIM(@MaDaySo)));
  DECLARE @ID int,@Leng smallint;
  SELECT @ID=IDCauHinhSTB,@Leng=LengSTB FROM dbo.GPB_LOAI_CAUHINH_STB
  WHERE MaDaySo=@MaDaySo AND LaDaySoChinh=1 AND TrangThai=0;
  IF @ID IS NULL THROW 54521,N''Dãy số không tồn tại hoặc đang ngưng sử dụng.'',1;
  IF @SoMax>=POWER(CONVERT(bigint,10),@Leng) THROW 54522,N''Số max vượt độ dài cấu hình.'',1;
  -- The only cursor is the selected series/year. No per-number reservation remains to release.
  UPDATE dbo.GPB_STB_SOMAX SET SoMax=@SoMax,SoDaCap=@SoMax,IDCauHinhSTB=@ID,
    NgayCapNhat=SYSDATETIME(),NguoiCapNhat=@NguoiCapNhat WHERE MaDaySo=@MaDaySo AND Nam=@Nam;
  IF @@ROWCOUNT=0 INSERT dbo.GPB_STB_SOMAX(MaDaySo,Nam,SoMax,SoDaCap,IDCauHinhSTB,NguoiCapNhat)
    VALUES(@MaDaySo,@Nam,@SoMax,@SoMax,@ID,@NguoiCapNhat);
  IF NULLIF(LTRIM(RTRIM(@TenDaySo)),N'''') IS NOT NULL
   UPDATE dbo.GPB_LOAI_CAUHINH_STB SET TenDaySo=LTRIM(RTRIM(@TenDaySo)),NgayCapNhat=GETDATE()
   WHERE IDCauHinhSTB=@ID;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_';
    SET @Sql+=N'STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Save_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Save_V2
 @MaDaySo varchar(30),@Nam smallint,@SoMax bigint,@NguoiCapNhat nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 IF @Nam IS NULL OR @Nam NOT BETWEEN 2000 AND 2099 THROW 54523,N''Năm V2 phải từ 2000 đến 2099.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE MaDaySo=@MaDaySo AND LaDaySoChinh=1 AND IDLoaiV2 IS NOT NULL)
  THROW 54524,N''Không tìm thấy dãy số V2.'',1;
 EXEC dbo.usp_GPB_STB_SoMax_Save @MaDaySo=@MaDaySo,@Nam=@Nam,@SoMax=@SoMax,@NguoiCapNhat=@NguoiCapNhat;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Delete
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Delete
 @MaDaySo varchar(50),@Nam smallint,@NguoiThucHien nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  IF @Nam IS NULL OR @Nam NOT BETWEEN 1000 AND 9999 THROW 54525,N''Năm không hợp lệ.'',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX WHERE MaDaySo=@MaDaySo AND Nam=@Nam)
   THROW 54526,N''Chưa có bộ đếm được lưu cho dãy và năm đang chọn.'',1;
  IF dbo.ufn_GPB_STB_HasUsage(@MaDaySo,@Nam)=1
   THROW 54527,N''Bộ đếm đã có mốc lớn hơn 0 hoặc còn hồ sơ/lịch sử. Hãy dùng chức năng ghi đè số max.'',1;
  DELETE dbo.GPB_STB_SOMAX WHERE MaDaySo=@MaDaySo AND Nam=@Nam;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_SoMax_Delete_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_SoMax_Delete_V2
 @MaDaySo varchar(30),@Nam smallint,@NguoiCapNhat nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_SoMax_Delete @MaDaySo=@MaDaySo,@Nam=@Nam,@NguoiThucHien=@NguoiCapNhat;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_Summary_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_Summary_V2
AS
BEGIN
 SET NOCOUNT ON;
 SELECT c.IDLoaiV2 AS LoaiSo,c.TenDaySo AS TenLoaiSo,YEAR(GETDATE()) AS Nam,
    ISNULL(s.SoMax,0) AS SoMax,n.So AS SoTiepTheo,
    dbo.ufn_GPB_STB_Format(c.FormatSTB,c.LengSTB,n.So,CONVERT(date,GETDATE())) AS SoTieuBanTiepTheo
 FROM dbo.GPB_LOAI_CAUHINH_STB c LEFT JOIN dbo.GPB_STB_SOMAX s ON s.MaDaySo=c.MaDaySo AND s.Nam=YEAR(GETDATE())
 CROSS APPLY(SELECT dbo.ufn_GPB_STB_NextAvailable(c.MaDaySo,CONVERT(smallint,YEAR(GETDATE())),ISNULL(s.SoMax,0),CONVERT(date,GETDATE())) AS So) n
 WHERE c.LaDaySoChinh=1 AND c.IDLoaiV2 IS NOT NULL AND c.TrangThai=0 ORDER BY c.IDLoaiV2;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_GetDanhSachSoTiepTheo
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDanhSachSoTiepTheo
AS
BEGIN
 SET NOCOUNT ON;
 SELECT c.MaDaySo,c.TenDaySo AS TenLoaiSo,ISNULL(s.SoMax,0) AS SoMax,n.So AS SoTiepTheo,
    YEAR(GETDATE()) AS Nam,0 AS Thang,c.FormatSTB,c.LengSTB
 FROM dbo.GPB_LOAI_CAUHINH_STB c LEFT JOIN dbo.GPB_STB_SOMAX s ON s.MaDaySo=c.MaDaySo AND s.Nam=YEAR(GETDATE())
 CROSS APPLY(SELECT dbo.ufn_GPB_STB_NextAvailable(c.MaDaySo,CONVERT(smallint,YEAR(GETDATE())),ISNULL(s.SoMax,0),CONVERT(date,GETDATE())) AS So) n
 WHERE c.LaDaySoChinh=1 AND c.TrangThai=0 ORDER BY c.TenDaySo,c.MaDaySo;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_Get_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Get_V2 @BaoGomNgung bit=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT l.IDLoaiV2,l.MaLoai,l.TenLoai,
   COALESCE(SUBSTRING(c.FormatSTB,3,CASE WHEN LEN(c.FormatSTB)>=2+c.LengSTB THEN LEN(c.FormatSTB)-2-c.LengSTB ELSE 0 END),l.KyHieu) AS KyHieu,
   COALESCE(c.LengSTB,l.LengSTB) AS LengSTB,l.ManHinhNhapKQ,COALESCE(c.TrangThai,l.TrangThai) AS TrangThai,
   l.NgayTao,l.NgayCapNhat,l.NguoiCapNhat,COALESCE(c.MaDaySo,l.MaLoai) AS MaDaySo,
   COALESCE(c.TenDaySo,l.TenLoai) AS TenDaySo,
   COALESCE(c.FormatSTB,''YY''+l.KyHieu+REPLICATE(''0'',l.LengSTB)) AS FormatSTB
 FROM dbo.GPB_LOAI_DICHVU_V2 l LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDLoaiV2=l.IDLoaiV2 AND c.LaDaySoChinh=1
 WHERE @BaoGomNgung=1 OR (c.IDCauHinhSTB IS NOT NULL AND c.TrangThai=0) ORDER BY l.IDLoaiV2;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_DICHVU_CON_Get_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_DICHVU_CON_Get_V2
 @DVuCode varchar(20)=NULL,@BaoGomNgung bit=0,@ChoCauHinh bit=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT c.*,d.TenDVu AS TenDVuGoc,l.MaLoai,l.TenLoai,
   SUBSTRING(s.FormatSTB,3,CASE WHEN LEN(s.FormatSTB)>=2+s.LengSTB THEN LEN(s.FormatSTB)-2-s.LengSTB ELSE 0 END) AS KyHieu,
   s.LengSTB,l.ManHinhNhapKQ,s.FormatSTB
 FROM dbo.GPB_DICHVU_CON_V2 c JOIN dbo.GPB_DICHVU d ON d.DVuCode=c.DVuCode
 LEFT JOIN dbo.GPB_LOAI_DICHVU_V2 l ON l.IDLoaiV2=c.IDLoaiV2
 LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB s ON s.IDLoaiV2=c.IDLoaiV2 AND s.LaDaySoChinh=1
 WHERE (@DVuCode IS NULL OR c.DVuCode=@DVuCode)
 AND (@BaoGomNgung=1 OR (c.Xoa=0 AND ISNULL(d.Xoa,0)=0 AND ISNULL(s.TrangThai,1)=0))
 AND (@ChoCauHinh=1 OR s.IDCauHinhSTB IS NOT NULL)
 ORDER BY c.MacDinh DESC,c.ThuTu,c.IDDichVuConV2;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_Save_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Save_V2
 @IDLoaiV2 int=0,@MaLoai varchar(30),@TenLoai nvarchar(200),@KyHieu varchar(10),
 @LengSTB smallint=5,@ManHinhNhapKQ varchar(50),@TrangThai smallint=0,@NguoiCapNhat nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 SET @MaLoai=UPPER(LTRIM(RTRIM(@MaLoai)));
 SET @KyHieu=UPPER(LTRIM(RTRIM(ISNULL(@KyHieu,''''))));
 SET @TenLoai=LTRIM(RTRIM(@TenLoai));
 IF @IDLoaiV2 IS NULL OR @IDLoaiV2<0 OR NULLIF(@MaLoai,'''') IS NULL OR NULLIF(@TenLoai,N'''') IS NULL OR @TrangThai IS NULL OR @TrangThai NOT IN(0,1)
  THROW 54530,N''Mã, tên hoặc trạng thái loại không hợp lệ.'',1;
 IF @ManHinhNhapKQ IS NULL OR @ManHinhNhapKQ NOT IN(''frmKetQuaGPB'',''frmKetQuaFNA'',''frmKQTeBaoPAP'')
  OR @KyHieu COLLATE Latin1_General_100_BIN2 LIKE ''%[^A-Z]%''
  OR dbo.ufn_GPB_STB_Format_V2(CONVERT(smallint,YEAR(GETDATE())),@KyHieu,@LengSTB,1) IS NULL
  THROW 54531,N''Ký hiệu, độ dài hoặc màn hình kết quả V2 không hợp lệ.'',1;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  IF @IDLoaiV2<>0 AND NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_DICHVU_V2 WHERE IDLoaiV2=@IDLoaiV2 AND MaLoai=@MaLoai)
   THROW 54532,N''Mã loại đã tạo phải giữ nguyên. Kiểm tra loại hoặc tạo loại mới.'',1;
  DECLARE @ID int,@Owner int,@OldFormat varchar(100),@OldLeng smallint,@Format varchar(100)=''YY''+@KyHieu+REPLICATE(''0'',@LengSTB);
  SELECT @ID=IDCauHinhSTB,@Owner=IDLoaiV2,@OldFormat=FormatSTB,@OldLeng=LengSTB
  FROM dbo.';
    SET @Sql+=N'GPB_LOAI_CAUHINH_STB WHERE MaDaySo=@MaLoai AND LaDaySoChinh=1;
  IF @Owner IS NOT NULL AND @Owner<>@IDLoaiV2 THROW 54533,N''Mã dãy đang thuộc loại V2 khác.'',1;
  IF @ID IS NOT NULL AND (@OldFormat<>@Format OR @OldLeng<>@LengSTB) AND dbo.ufn_GPB_STB_HasUsage(@MaLoai,NULL)=1
   THROW 54534,N''Dãy đã sử dụng; không đổi ký hiệu hoặc độ dài. Hãy tạo dãy mới.'',1;
  IF @IDLoaiV2=0
  BEGIN
   INSERT dbo.GPB_LOAI_DICHVU_V2(MaLoai,TenLoai,KyHieu,LengSTB,ManHinhNhapKQ,TrangThai,NguoiCapNhat)
   VALUES(@MaLoai,@TenLoai,@KyHieu,@LengSTB,@ManHinhNhapKQ,@TrangThai,@NguoiCapNhat);
   SET @IDLoaiV2=CONVERT(int,SCOPE_IDENTITY());
  END
  ELSE UPDATE dbo.GPB_LOAI_DICHVU_V2 SET TenLoai=@TenLoai,KyHieu=@KyHieu,LengSTB=@LengSTB,
    ManHinhNhapKQ=@ManHinhNhapKQ,TrangThai=@TrangThai,NgayCapNhat=SYSDATETIME(),NguoiCapNhat=@NguoiCapNhat WHERE IDLoaiV2=@IDLoaiV2;
  -- The catalog keeps compatibility fields; allocation reads format/length/status from the config table.
  IF @ID IS NULL
   INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,IDLoaiV2,LaDaySoChinh,MaDaySo,TenDaySo,FormatSTB,LengSTB,TrangThai)
   VALUES(NULL,@IDLoaiV2,1,@MaLoai,@TenLoai,@Format,@LengSTB,@TrangThai);
  ELSE
   UPDATE dbo.GPB_LOAI_CAUHINH_STB SET IDLoaiV2=@IDLoaiV2,TenDaySo=@TenLoai,FormatSTB=@Format,
     LengSTB=@LengSTB,TrangThai=@TrangThai,NgayCapNhat=GETDATE() WHERE IDCauHinhSTB=@ID;
  UPDATE dbo.GPB_LOAI_CAUHINH_STB SET FormatSTB=@Format,LengSTB=@LengSTB,NgayCapNhat=GETDATE()
    WHERE MaDaySo=@MaLoai AND LaDaySoChinh=0;
  COMMIT TRAN';
    SET @Sql+=N'SACTION;
  SELECT @IDLoaiV2;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_CAUHINH_STB_Get
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Get @IDLoai int,@IncludeStopped bit=0
AS
BEGIN
 SET NOCOUNT ON;
 SELECT c.IDCauHinhSTB,c.IDLoai,c.IDNoiThucHien,n.MaNoiThucHien,n.TenNoiThucHien,
    c.IDKichThuocMau,k.MaKichThuocMau,k.TenKichThuocMau,c.MaDaySo,
    m.FormatSTB,m.LengSTB,c.TrangThai,c.GhiChu,c.NgayTao,c.NgayCapNhat
 FROM dbo.GPB_LOAI_CAUHINH_STB c
 JOIN dbo.GPB_LOAI_CAUHINH_STB m ON m.MaDaySo=c.MaDaySo AND m.LaDaySoChinh=1
 LEFT JOIN dbo.GPB_DM_NOITHUCHIEN n ON n.IDNoiThucHien=c.IDNoiThucHien
 LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU k ON k.IDKichThuocMau=c.IDKichThuocMau
 WHERE c.IDLoai=@IDLoai AND c.LaDaySoChinh=0 AND (@IncludeStopped=1 OR c.TrangThai=0)
 ORDER BY CASE WHEN c.IDNoiThucHien IS NULL THEN 1 ELSE 0 END,
   CASE WHEN c.IDKichThuocMau IS NULL THEN 1 ELSE 0 END,n.TenNoiThucHien,k.TenKichThuocMau;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_CAUHINH_STB_Save
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Save
 @IDCauHinhSTB int=0,@IDLoai int,@IDNoiThucHien int=NULL,@IDKichThuocMau int=NULL,
 @FormatSTB varchar(100),@LengSTB smallint,@TrangThai smallint=0,@GhiChu nvarchar(500)=NULL,@MaDaySo varchar(50)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 SET @FormatSTB=UPPER(LTRIM(RTRIM(@FormatSTB)));
 SET @MaDaySo=UPPER(NULLIF(LTRIM(RTRIM(@MaDaySo)),''''));
 IF @TrangThai IS NULL OR @TrangThai NOT IN(0,1) OR dbo.ufn_GPB_STB_Format(@FormatSTB,@LengSTB,1,CONVERT(date,GETDATE())) IS NULL
  THROW 54540,N''Định dạng, độ dài hoặc trạng thái cấu hình không hợp lệ.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI WHERE IDLoai=@IDLoai) THROW 54541,N''Loại dịch vụ cũ không tồn tại.'',1;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  IF @IDCauHinhSTB<>0 AND NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDCauHinhSTB=@IDCauHinhSTB AND LaDaySoChinh=0)
   THROW 54542,N''Không tìm thấy cấu hình loại dịch vụ cần cập nhật.'',1;
  IF @MaDaySo IS NULL SELECT TOP(1) @MaDaySo=MaDaySo FROM dbo.GPB_LOAI_CAUHINH_STB
    WHERE LaDaySoChinh=1 AND FormatSTB=@FormatSTB AND LengSTB=@LengSTB ORDER BY IDCauHinhSTB;
  IF @MaDaySo IS NULL SET @MaDaySo=''STB_''+REPLACE(CONVERT(varchar(36),NEWID()),''-'','''');
  DECLARE @ID int,@OldFormat varchar(100),@OldLeng smallint,@IDV2 int;
  SELECT @ID=IDCauHinhSTB,@OldFormat=FormatSTB,@OldLeng=LengSTB,@IDV2=IDLoaiV2
    FROM dbo.GPB_LOAI_CAUHIN';
    SET @Sql+=N'H_STB WHERE MaDaySo=@MaDaySo AND LaDaySoChinh=1;
  IF @ID IS NOT NULL AND (@OldFormat<>@FormatSTB OR @OldLeng<>@LengSTB)
  BEGIN
   IF dbo.ufn_GPB_STB_HasUsage(@MaDaySo,NULL)=1 THROW 54543,N''Dãy đã sử dụng; không được đổi định dạng hoặc độ dài.'',1;
   IF @IDV2 IS NOT NULL THROW 54544,N''Hãy sửa định dạng dãy V2 tại màn hình cấu hình loại V2.'',1;
  END;
  IF @ID IS NULL AND EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE LaDaySoChinh=1 AND FormatSTB=@FormatSTB AND LengSTB=@LengSTB)
   THROW 54545,N''Định dạng đã thuộc mã dãy khác. Chọn mã đó hoặc để trống mã dãy.'',1;
  IF EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDLoai=@IDLoai AND LaDaySoChinh=0 AND IDCauHinhSTB<>@IDCauHinhSTB
    AND ISNULL(IDNoiThucHien,-1)=ISNULL(@IDNoiThucHien,-1) AND ISNULL(IDKichThuocMau,-1)=ISNULL(@IDKichThuocMau,-1))
   THROW 54546,N''Tổ hợp loại, nơi thực hiện và kích thước mẫu đã tồn tại.'',1;
  IF @ID IS NULL
  BEGIN
   INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,LaDaySoChinh,MaDaySo,TenDaySo,FormatSTB,LengSTB,TrangThai)
    SELECT NULL,1,@MaDaySo,TenLoai,@FormatSTB,@LengSTB,0 FROM dbo.GPB_LOAI WHERE IDLoai=@IDLoai;
  END
  ELSE UPDATE dbo.GPB_LOAI_CAUHINH_STB SET FormatSTB=@FormatSTB,LengSTB=@LengSTB,NgayCapNhat=GETDATE()
    WHERE MaDaySo=@MaDaySo;
  IF @IDCauHinhSTB=0
  BEGIN
   INSERT dbo.GPB_LOAI_CAUHINH_STB(IDLoai,IDNoiThucHien,IDKichThuocMau,MaDaySo,FormatSTB,LengSTB,TrangThai,GhiChu)
   VALUES(@IDLoai,@IDNoiThucHien,@IDKichThuocMau,@MaDaySo,@FormatSTB,@LengSTB,@TrangThai,@GhiChu);
   S';
    SET @Sql+=N'ET @IDCauHinhSTB=CONVERT(int,SCOPE_IDENTITY());
  END
  ELSE UPDATE dbo.GPB_LOAI_CAUHINH_STB SET IDLoai=@IDLoai,IDNoiThucHien=@IDNoiThucHien,
    IDKichThuocMau=@IDKichThuocMau,MaDaySo=@MaDaySo,FormatSTB=@FormatSTB,LengSTB=@LengSTB,
    TrangThai=@TrangThai,GhiChu=@GhiChu,NgayCapNhat=GETDATE() WHERE IDCauHinhSTB=@IDCauHinhSTB;
  UPDATE m SET TrangThai=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB b
       WHERE b.MaDaySo=m.MaDaySo AND b.LaDaySoChinh=0 AND b.TrangThai=0) THEN 0 ELSE 1 END
   FROM dbo.GPB_LOAI_CAUHINH_STB m WHERE m.MaDaySo=@MaDaySo AND m.LaDaySoChinh=1 AND m.IDLoaiV2 IS NULL;
  COMMIT TRANSACTION;
  SELECT @IDCauHinhSTB;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_CAUHINH_STB_Delete
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Delete @IDCauHinhSTB int
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  UPDATE dbo.GPB_LOAI_CAUHINH_STB SET TrangThai=1,NgayCapNhat=GETDATE() WHERE IDCauHinhSTB=@IDCauHinhSTB AND LaDaySoChinh=0;
  IF @@ROWCOUNT=0 THROW 54547,N''Không tìm thấy cấu hình loại dịch vụ cần ngưng.'',1;
  UPDATE m SET TrangThai=CASE WHEN EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB b
       WHERE b.MaDaySo=m.MaDaySo AND b.LaDaySoChinh=0 AND b.TrangThai=0) THEN 0 ELSE 1 END
   FROM dbo.GPB_LOAI_CAUHINH_STB m JOIN dbo.GPB_LOAI_CAUHINH_STB changed ON changed.MaDaySo=m.MaDaySo
   WHERE changed.IDCauHinhSTB=@IDCauHinhSTB AND m.LaDaySoChinh=1 AND m.IDLoaiV2 IS NULL;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_DICHVU_CON_Save_V2
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_DICHVU_CON_Save_V2
 @IDDichVuConV2 INT=0,@MaDichVuCon VARCHAR(50),@DVuCode VARCHAR(20),
 @TenDVu NVARCHAR(1000),@TenDV_Short NVARCHAR(1000)=NULL,@IDLoaiV2 INT,
 @IDDDCoDinh INT=NULL,@IDMarkerMacDinh NVARCHAR(500)=NULL,@IDNoiThucHien INT=NULL,
 @IDKichThuocMauMacDinh INT=NULL,@NoiThucHienMoTa NVARCHAR(250)=NULL,
 @DonGia NUMERIC(18,0)=NULL,@MacDinh BIT=0,@ThuTu INT=0,@Xoa BIT=0,
 @NguoiCapNhat NVARCHAR(100)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 SET @MaDichVuCon=UPPER(LTRIM(RTRIM(@MaDichVuCon)));
 IF NULLIF(@MaDichVuCon,'''') IS NULL OR NULLIF(LTRIM(RTRIM(@TenDVu)),N'''') IS NULL
  THROW 54020,N''Phải nhập mã và tên dịch vụ con.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.GPB_DICHVU WHERE DVuCode=@DVuCode)
  THROW 54021,N''Dịch vụ HIS gốc không tồn tại.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.GPB_LOAI_DICHVU_V2 WHERE IDLoaiV2=@IDLoaiV2)
  THROW 54022,N''Phải chọn loại cấp số V2.'',1;
 IF @Xoa=1 SET @MacDinh=0;
 BEGIN TRY
  BEGIN TRAN;
  EXEC dbo.usp_GPB_STB_KhoaCapSo;
  IF EXISTS(SELECT 1 FROM dbo.GPB_DICHVU_CON_V2 c WHERE c.IDDichVuConV2=@IDDichVuConV2
    AND (c.DVuCode<>@DVuCode OR c.MaDichVuCon<>@MaDichVuCon OR ISNULL(c.IDLoaiV2,0)<>@IDLoaiV2)
    AND EXISTS(SELECT 1 FROM dbo.GPB_NHANMAU n WHERE n.IDDichVuConV2=c.IDDichVuConV2))
   THROW 54023,N''Dịch vụ con đã dùng; không đổi mã, dịch vụ gốc hoặc loại cấp số.'',1;
  IF @MacDinh=1
   UPDATE dbo.GPB_DICHVU_CON_V2 SET MacDinh=0 WHERE DVuC';
    SET @Sql+=N'ode=@DVuCode AND IDDichVuConV2<>@IDDichVuConV2;
  IF @IDDichVuConV2=0
  BEGIN
   INSERT dbo.GPB_DICHVU_CON_V2(MaDichVuCon,DVuCode,TenDVu,TenDV_Short,IDLoaiV2,IDDDCoDinh,
    IDMarkerMacDinh,IDNoiThucHien,IDKichThuocMauMacDinh,NoiThucHienMoTa,DonGia,MacDinh,ThuTu,Xoa,
    IDLoaiDVuGoc,MaNhomDichVu,TenNhomDichVu,DonViTinh,NguoiCapNhat)
   SELECT @MaDichVuCon,@DVuCode,@TenDVu,@TenDV_Short,@IDLoaiV2,@IDDDCoDinh,
    @IDMarkerMacDinh,@IDNoiThucHien,@IDKichThuocMauMacDinh,@NoiThucHienMoTa,@DonGia,@MacDinh,@ThuTu,@Xoa,
    d.IDLoaiDVu,d.MaNhomDichVu,d.TenNhomDichVu,d.DonViTinh,@NguoiCapNhat
   FROM dbo.GPB_DICHVU d WHERE d.DVuCode=@DVuCode;
   SET @IDDichVuConV2=CONVERT(INT,SCOPE_IDENTITY());
  END
  ELSE
  BEGIN
   UPDATE dbo.GPB_DICHVU_CON_V2 SET MaDichVuCon=@MaDichVuCon,DVuCode=@DVuCode,TenDVu=@TenDVu,
    TenDV_Short=@TenDV_Short,IDLoaiV2=@IDLoaiV2,IDDDCoDinh=@IDDDCoDinh,IDMarkerMacDinh=@IDMarkerMacDinh,
    IDNoiThucHien=@IDNoiThucHien,IDKichThuocMauMacDinh=@IDKichThuocMauMacDinh,
    NoiThucHienMoTa=@NoiThucHienMoTa,DonGia=@DonGia,MacDinh=@MacDinh,ThuTu=@ThuTu,Xoa=@Xoa,
    NgayCapNhat=SYSDATETIME(),NguoiCapNhat=@NguoiCapNhat
   WHERE IDDichVuConV2=@IDDichVuConV2;
   IF @@ROWCOUNT<>1 THROW 54024,N''Không tìm thấy dịch vụ con cần cập nhật.'',1;
  END;
  COMMIT; SELECT @IDDichVuConV2;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK; THROW;
 END CATCH;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_LOAI_Resolve
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Resolve
 @DVuCode varchar(100),@IDNoiThucHien int=NULL,@IDKichThuocMau int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT TOP(1) d.DVuCode AS dvucode,l.IDLoai,l.TenLoai,l.MaSo,l.TableKetQua,l.ManHinhNhapKQ,
   c.IDCauHinhSTB,c.IDNoiThucHien,c.IDKichThuocMau,m.FormatSTB,m.LengSTB,c.MaDaySo
 FROM dbo.GPB_DICHVU d JOIN dbo.GPB_LOAI l ON l.IDLoai=d.IDLoaiDVu
 JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDLoai=l.IDLoai AND c.LaDaySoChinh=0
 JOIN dbo.GPB_LOAI_CAUHINH_STB m ON m.MaDaySo=c.MaDaySo AND m.LaDaySoChinh=1
 WHERE d.DVuCode=@DVuCode AND ISNULL(d.Xoa,0)=0 AND ISNULL(l.TrangThai,0)=0 AND c.TrangThai=0 AND m.TrangThai=0
 AND (c.IDNoiThucHien IS NULL OR c.IDNoiThucHien=@IDNoiThucHien)
 AND (c.IDKichThuocMau IS NULL OR c.IDKichThuocMau=@IDKichThuocMau)
 ORDER BY (CASE WHEN c.IDNoiThucHien IS NULL THEN 0 ELSE 1 END+CASE WHEN c.IDKichThuocMau IS NULL THEN 0 ELSE 1 END) DESC,c.IDCauHinhSTB;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_Next
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_Next
 @DVuCode varchar(100),@IDNoiThucHien int=NULL,@IDKichThuocMau int=NULL,@CapSo bit=0,@NguoiTao nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 IF @CapSo=1 EXEC dbo.usp_GPB_STB_KhoaCapSo;
 DECLARE @Config int,@Master int,@Loai int,@Ma varchar(50),@Format varchar(100),@Leng smallint,
   @Ngay date=CONVERT(date,GETDATE()),@Nam smallint,@So bigint,@STB varchar(100);
 SET @Nam=YEAR(@Ngay);
 SELECT TOP(1) @Config=c.IDCauHinhSTB,@Master=m.IDCauHinhSTB,@Loai=l.IDLoai,@Ma=m.MaDaySo,@Format=m.FormatSTB,@Leng=m.LengSTB
 FROM dbo.GPB_DICHVU d JOIN dbo.GPB_LOAI l ON l.IDLoai=d.IDLoaiDVu
 JOIN dbo.GPB_LOAI_CAUHINH_STB c ON c.IDLoai=l.IDLoai AND c.LaDaySoChinh=0
 JOIN dbo.GPB_LOAI_CAUHINH_STB m ON m.MaDaySo=c.MaDaySo AND m.LaDaySoChinh=1
 WHERE d.DVuCode=@DVuCode AND ISNULL(d.Xoa,0)=0 AND ISNULL(l.TrangThai,0)=0 AND c.TrangThai=0 AND m.TrangThai=0
 AND (c.IDNoiThucHien IS NULL OR c.IDNoiThucHien=@IDNoiThucHien)
 AND (c.IDKichThuocMau IS NULL OR c.IDKichThuocMau=@IDKichThuocMau)
 ORDER BY (CASE WHEN c.IDNoiThucHien IS NULL THEN 0 ELSE 1 END+CASE WHEN c.IDKichThuocMau IS NULL THEN 0 ELSE 1 END) DESC,c.IDCauHinhSTB;
 IF @Config IS NULL THROW 54550,N''Chưa có cấu hình cấp số cho dịch vụ đang chọn.'',1;
 SELECT @So=SoMax FROM dbo.GPB_STB_SOMAX WHERE MaDaySo=@Ma AND Nam=@Nam;
 SET @So=dbo.ufn_GPB_STB_NextAvailable(@Ma,@Nam,ISNULL(@So,0),@Ngay);
 IF @So IS NULL THROW 54551,N''Dãy';
    SET @Sql+=N' số đã hết hoặc cấu hình không hợp lệ.'',1;
 SET @STB=dbo.ufn_GPB_STB_Format(@Format,@Leng,@So,@Ngay);
 IF LEN(@STB)>COL_LENGTH(N''dbo.GPB_NHANMAU'',N''SoTieuBan'') THROW 54552,N''Số tiêu bản vượt độ dài cột nhận mẫu.'',1;
 IF @CapSo=1
 BEGIN
  UPDATE dbo.GPB_STB_SOMAX SET SoMax=@So,SoDaCap=@So,IDCauHinhSTB=@Master,
    NgayCapNhat=SYSDATETIME(),NguoiCapNhat=@NguoiTao WHERE MaDaySo=@Ma AND Nam=@Nam;
  IF @@ROWCOUNT=0 INSERT dbo.GPB_STB_SOMAX(MaDaySo,Nam,SoMax,SoDaCap,IDCauHinhSTB,NguoiCapNhat)
   VALUES(@Ma,@Nam,@So,@So,@Master,@NguoiTao);
 END;
 SELECT @STB AS SoTieuBan,@Ma AS MaDaySo,@Nam AS Nam,@So AS SoTiepTheo,
   @Config AS IDCauHinhSTB,@Loai AS IDLoai,@Format AS FormatSTB,@Leng AS LengSTB;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_DuKien
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_DuKien
 @DVuCode varchar(100),@IDNoiThucHien int=NULL,@IDKichThuocMau int=NULL
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_Next @DVuCode,@IDNoiThucHien,@IDKichThuocMau,0,NULL;
END;';
    EXEC sys.sp_executesql @Sql;

 -- Install usp_GPB_STB_CapSo
    SET @Sql=CAST(N'' AS nvarchar(max));
    SET @Sql+=N'-- Version: v2026.10.19.4 | Two-table specimen numbering.
CREATE OR ALTER PROCEDURE dbo.usp_GPB_STB_CapSo
 @DVuCode varchar(100),@IDNoiThucHien int=NULL,@IDKichThuocMau int=NULL,@NguoiTao nvarchar(100)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 EXEC dbo.usp_GPB_STB_Next @DVuCode,@IDNoiThucHien,@IDKichThuocMau,1,@NguoiTao;
END;';
    EXEC sys.sp_executesql @Sql;

 IF EXISTS(SELECT 1 FROM @Modules m WHERE OBJECT_ID(N'dbo.'+QUOTENAME(m.Name),m.Kind) IS NULL)
  THROW 54620,N'Chưa cài đủ module cấp số. Đã rollback toàn bộ lần chuyển đổi này.',1;
 IF EXISTS(SELECT 1 FROM sys.sql_expression_dependencies d JOIN @Modules m ON OBJECT_ID(N'dbo.'+m.Name)=d.referencing_id
   WHERE d.referenced_entity_name IN(N'GPB_STB_DAYSO',N'GPB_SOMAX_V2',N'GPB_STB_CAPSO_V2',N'GPB_STB_CAPSO',N'GPB_STB_SOMAX_AUDIT',N'GPB_SOMAX_AUDIT_V2',N'GPB_STB_GHIDE_LOG_V2'))
  THROW 54621,N'Có module mới còn phụ thuộc bảng cấp số cũ. Đã rollback.',1;
 IF @Already=0
 BEGIN
  DECLARE @Marker varchar(36)=CONVERT(varchar(36),@RunID);
  EXEC sys.sp_addextendedproperty @name=N'GPB_STB_TwoTableMigration',@value=@Marker,
   @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_STB_SOMAX';
 END;
 COMMIT TRANSACTION;
 SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')) AS SQLServer,DB_NAME() AS DatabaseGPB,
   @RunID AS BackupRunID,@Already AS DaChuyenDoiTruocDo,
   N'Đã cài cấp số hai bảng v2026.10.19.4' AS KetQua;
 SELECT ObjectName,ObjectType,BackupDate FROM dbo.GPB_SQL_BACKUP_V2 WHERE RunID=@RunID ORDER BY BackupID;
END TRY
BEGIN CATCH
 IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
