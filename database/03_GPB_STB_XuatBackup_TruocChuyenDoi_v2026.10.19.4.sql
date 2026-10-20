-- File: database/03_GPB_STB_XuatBackup_TruocChuyenDoi_v2026.10.19.4.sql
-- Version: v2026.10.19.4 | Updated: 2026-10-19
-- Read-only export of SQL/data/schema/FK/index snapshots (v2026.10.19.2, v2026.10.19.3 or v2026.10.19.4).
-- This file DOES NOT revert counters, delete samples, or execute an old module definition.
-- The original RunID is kept by the migration marker even after rerunning installer 01.
SET NOCOUNT ON;
DECLARE @RunID uniqueidentifier=NULL;
-- Optional: set @RunID to a specific BackupRunID printed by file 01.
IF @RunID IS NULL
 SELECT @RunID=TRY_CONVERT(uniqueidentifier,CONVERT(varchar(36),value))
 FROM sys.extended_properties WHERE major_id=OBJECT_ID(N'dbo.GPB_STB_SOMAX')
 AND minor_id=0 AND name=N'GPB_STB_TwoTableMigration';
IF @RunID IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.GPB_SQL_BACKUP_V2 WHERE RunID=@RunID AND BackupVersion IN('v2026.10.19.2','v2026.10.19.3','v2026.10.19.4'))
 THROW 54640,N'Không tìm thấy backup của lần chuyển đổi đã chọn.',1;
SELECT @RunID AS BackupRunID,DB_NAME() AS DatabaseGPB;
SELECT BackupID,ObjectName,ObjectType,[Definition] AS DinhNghiaSQLCu,BackupDate
FROM dbo.GPB_SQL_BACKUP_V2 WHERE RunID=@RunID AND ObjectType IN('P','FN','IF','MISSING','FK','INDEX') ORDER BY BackupID;
SELECT BackupID,ObjectName,ObjectType,DataJson AS DuLieuHoacCauTrucCu,BackupDate
FROM dbo.GPB_SQL_BACKUP_V2 WHERE RunID=@RunID AND ObjectType IN('TABLE','SCHEMA','INDEX') ORDER BY BackupID;
-- ObjectType=INDEX contains reconstructable CREATE INDEX text and original metadata JSON.
-- In v2026.10.19.4, stored fill_factor=0 remains in JSON; DDL uses equivalent FILLFACTOR=100.
-- A NULL index definition with Existed=false means it was absent before this run.
-- For the index before the repair, set @RunID to file 01 v2026.10.19.4's BackupRunID;
-- the migration marker remains the original cutover RunID when already installed.
-- Before returning to an older build, restore a verified full GPB database backup from before cutover,
-- or reconcile current counters/samples with these snapshots. Replaying old counter JSON after
-- new receipts have been created would lose their cursor and is not an automatic rollback method.
