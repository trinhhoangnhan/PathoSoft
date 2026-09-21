/*
    Kiểm tra đối tượng phục vụ đồng bộ danh mục HIS.
    Chạy phần A trên database GPB_PathoSoft.
    Chạy phần B trên database HIS sau khi thay đúng tên database/kết nối.
    Script chỉ đọc, không thay đổi dữ liệu.
*/

SET NOCOUNT ON;

/* =========================================================
   A. DATABASE GPB_PathoSoft
   ========================================================= */
SELECT DB_NAME() AS DatabaseDangKiemTra;

DECLARE @LocalObjects TABLE
(
    ObjectName SYSNAME NOT NULL,
    ObjectType VARCHAR(2) NOT NULL
);

INSERT @LocalObjects (ObjectName, ObjectType)
VALUES
    (N'dbo.utb_DM_BacSi_BV', N'U'),
    (N'dbo.GPB_DVGUIMAU', N'U'),
    (N'dbo.GPB_DICHVU', N'U'),
    (N'dbo.usp_GPB_HIS_UpsertBacSi', N'P'),
    (N'dbo.usp_GPB_HIS_UpsertKhoaPhong', N'P'),
    (N'dbo.usp_GPB_HIS_UpsertDichVu', N'P');

SELECT ObjectName,
       CASE WHEN OBJECT_ID(ObjectName, ObjectType) IS NULL
            THEN N'THIẾU'
            ELSE N'OK'
       END AS TrangThai
FROM @LocalObjects
ORDER BY ObjectType, ObjectName;

SELECT TableName, ColumnName,
       CASE WHEN COL_LENGTH(TableName, ColumnName) IS NULL
            THEN N'THIẾU'
            ELSE N'OK'
       END AS TrangThai
FROM
(
    VALUES
        (N'dbo.utb_DM_BacSi_BV', N'TrangThaiHIS'),
        (N'dbo.utb_DM_BacSi_BV', N'NgayDongBoHIS'),
        (N'dbo.GPB_DVGUIMAU', N'TrangThaiHIS'),
        (N'dbo.GPB_DVGUIMAU', N'NgayDongBoHIS'),
        (N'dbo.GPB_DICHVU', N'TrangThaiHIS'),
        (N'dbo.GPB_DICHVU', N'NgayDongBoHIS')
) AS RequiredColumns(TableName, ColumnName)
ORDER BY TableName, ColumnName;

/* =========================================================
   B. DATABASE HIS
   Bỏ comment và chạy bằng kết nối HIS. Mỗi result set phải có
   cột TrangThai; dữ liệu cần đồng bộ phải mang giá trị N'Đang sử dụng'.
   ========================================================= */

-- IF OBJECT_ID(N'dbo.HIS_GPB_GetDanhMuc', N'P') IS NULL
--     THROW 50011, N'Thiếu stored procedure dbo.HIS_GPB_GetDanhMuc trên HIS.', 1;
--
-- EXEC dbo.HIS_GPB_GetDanhMuc @Action = 'HIS_GPB_GetDMBacSi';
-- EXEC dbo.HIS_GPB_GetDanhMuc @Action = 'HIS_GPB_GetDMKhoaPhong';
-- EXEC dbo.HIS_GPB_GetDanhMuc @Action = 'HIS_GPB_GetDMDichVu';

