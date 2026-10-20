-- File: database/02_GPB_STB_KiemTra_HaiBang_v2026.10.19.4.sql
-- Version: v2026.10.19.4 | Updated: 2026-10-19
-- Read-only verification after file 01. Run in the same GPB database.
SET NOCOUNT ON;
IF COL_LENGTH(N'dbo.GPB_LOAI_CAUHINH_STB',N'LaDaySoChinh') IS NULL
 OR COL_LENGTH(N'dbo.GPB_STB_SOMAX',N'IDCauHinhSTB') IS NULL
 THROW 54630,N'Chưa có cấu trúc hai bảng. Chạy toàn bộ script 01 trước.',1;
IF NOT EXISTS(SELECT 1 FROM sys.extended_properties WHERE major_id=OBJECT_ID(N'dbo.GPB_STB_SOMAX')
   AND minor_id=0 AND name=N'GPB_STB_TwoTableMigration')
 THROW 54631,N'Chưa có dấu hoàn tất chuyển đổi hai bảng.',1;
SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')) AS SQLServer,DB_NAME() AS DatabaseGPB,
 value AS LanChuyenDoiDau FROM sys.extended_properties WHERE major_id=OBJECT_ID(N'dbo.GPB_STB_SOMAX')
 AND minor_id=0 AND name=N'GPB_STB_TwoTableMigration';


-- The old unfiltered UNIQUE index rejects a second (NULL,NULL,NULL) master row.
-- Inspect metadata only; this verification never inserts/deletes test configuration rows.
SELECT i.name,i.is_unique,i.is_disabled,i.filter_definition,i.fill_factor AS FillFactorLuu,
 CASE WHEN i.fill_factor=0 THEN 100 ELSE i.fill_factor END AS FillFactorHieuLuc
FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB')
 AND i.name=N'UX_GPB_LOAI_CAUHINH_STB_ToHop';
IF NOT EXISTS(SELECT 1 FROM sys.indexes i
 WHERE i.object_id=OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB') AND i.name=N'UX_GPB_LOAI_CAUHINH_STB_ToHop'
 AND i.is_unique=1 AND i.type=2 AND i.is_disabled=0 AND i.has_filter=1
 AND UPPER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
     i.filter_definition,N'[',N''),N']',N''),N'(',N''),N')',N''),N' ',N''),NCHAR(9),N''),NCHAR(13),N''),NCHAR(10),N''))=N'IDLOAIISNOTNULL'
 AND (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id=i.object_id AND k.index_id=i.index_id AND k.key_ordinal>0)=3
 AND (SELECT COUNT(*) FROM sys.index_columns k JOIN sys.columns c ON c.object_id=k.object_id AND c.column_id=k.column_id
      WHERE k.object_id=i.object_id AND k.index_id=i.index_id AND k.key_ordinal>0
       AND c.name IN(N'IDLoai',N'IDNoiThucHien',N'IDKichThuocMau'))=3)
 THROW 54653,N'Index tổ hợp cũ chưa được lọc đúng theo IDLoai IS NOT NULL. Chạy đầy đủ script 01 bản v2026.10.19.4.',1;
IF EXISTS(SELECT 1 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE IDLoai IS NOT NULL
 GROUP BY IDLoai,IDNoiThucHien,IDKichThuocMau HAVING COUNT_BIG(*)>1)
 THROW 54654,N'Có tổ hợp cấu hình cũ bị trùng; cần đối chiếu trước khi tiếp nhận.',1;

-- Fresh compilation after the guarded schema checks (file can also diagnose an older database).
EXEC sys.sp_executesql N'
SELECT c.IDCauHinhSTB,c.IDLoaiV2,c.MaDaySo,c.TenDaySo,c.FormatSTB,c.LengSTB,c.TrangThai,
       ISNULL(s.SoMax,0) AS SoMaxNamHienTai,
       dbo.ufn_GPB_STB_NextAvailable(c.MaDaySo,CONVERT(smallint,YEAR(GETDATE())),ISNULL(s.SoMax,0),CONVERT(date,GETDATE())) AS SoTiepTheo
FROM dbo.GPB_LOAI_CAUHINH_STB c LEFT JOIN dbo.GPB_STB_SOMAX s ON s.MaDaySo=c.MaDaySo AND s.Nam=YEAR(GETDATE())
WHERE c.LaDaySoChinh=1 ORDER BY c.IDLoaiV2,c.MaDaySo;

IF EXISTS(SELECT 1 FROM dbo.GPB_STB_SOMAX s LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB c
 ON c.IDCauHinhSTB=s.IDCauHinhSTB AND c.MaDaySo=s.MaDaySo AND c.LaDaySoChinh=1 WHERE c.IDCauHinhSTB IS NULL)
 THROW 54632,N''Có bộ đếm không trỏ đúng cấu hình dãy.'',1;
IF EXISTS(SELECT 1 FROM dbo.GPB_LOAI_DICHVU_V2 l LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB c
 ON c.IDLoaiV2=l.IDLoaiV2 AND c.LaDaySoChinh=1 WHERE c.IDCauHinhSTB IS NULL)
 THROW 54633,N''Có loại V2 chưa có cấu hình dãy số.'',1;

-- Equal historical formats may remain under distinct legacy/V2 codes.
-- The common transaction lock and clinical/log checks protect real specimen uniqueness.
SELECT FormatSTB,LengSTB,COUNT(*) AS SoMaDayCungDinhDang
 FROM dbo.GPB_LOAI_CAUHINH_STB WHERE LaDaySoChinh=1 GROUP BY FormatSTB,LengSTB HAVING COUNT(*)>1;
';

-- These two resultsets are the contracts consumed by the existing So Max form.
EXEC dbo.usp_GPB_LOAI_Get_V2 @BaoGomNgung=0;
EXEC dbo.usp_GPB_STB_SoMax_Get_V2;

-- Any remaining *SQL module* reference to an old table is reported for local/custom code review.
-- The historical table data is deliberately not deleted. Lock resource strings are not dependencies.
SELECT DISTINCT OBJECT_SCHEMA_NAME(d.referencing_id)+N'.'+OBJECT_NAME(d.referencing_id) AS ModuleConPhuThuoc,
 d.referenced_entity_name AS BangCu
FROM sys.sql_expression_dependencies d
WHERE d.referenced_entity_name IN(N'GPB_STB_DAYSO',N'GPB_SOMAX_V2',N'GPB_STB_CAPSO_V2',N'GPB_STB_CAPSO',
 N'GPB_STB_SOMAX_AUDIT',N'GPB_SOMAX_AUDIT_V2',N'GPB_STB_GHIDE_LOG_V2')
ORDER BY ModuleConPhuThuoc,BangCu;

SELECT TOP(20) RunID,MIN(BackupDate) AS BackupDate,COUNT(*) AS SoObjectBackup
FROM dbo.GPB_SQL_BACKUP_V2 WHERE BackupVersion='v2026.10.19.4'
GROUP BY RunID ORDER BY BackupDate DESC;
PRINT N'Đã kiểm tra cấu trúc, cấu hình và bộ đếm hai bảng. Chạy thử tiếp nhận/ghi đè trên môi trường thử nghiệm trước khi mở lại toàn bộ máy trạm.';
