/*
    PathoSoft - Cập nhật màn hình phân loại dịch vụ theo ma trận số tiêu bản.
    SQL Server 2017.

    Chạy sau file: 20260921_GPB_LOAI_MaTranSoTieuBan.sql
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.GPB_DICHVU', N'U') IS NULL
    THROW 52200, N'Không tìm thấy bảng dbo.GPB_DICHVU.', 1;
IF OBJECT_ID(N'dbo.GPB_LOAI', N'U') IS NULL
    THROW 52201, N'Không tìm thấy bảng dbo.GPB_LOAI.', 1;
IF OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB', N'U') IS NULL
    THROW 52202, N'Không tìm thấy bảng dbo.GPB_LOAI_CAUHINH_STB. Hãy chạy patch ma trận số tiêu bản trước.', 1;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DICHVU_PHANLOAI_Get
    @IDLoai INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI
        WHERE IDLoai = @IDLoai
          AND ISNULL(TrangThai, 0) = 0
    )
        THROW 52203, N'Loại dịch vụ không tồn tại hoặc đã ngưng sử dụng.', 1;

    SELECT d.DVuCode,
           d.TenDVu,
           d.TenDV_Short,
           d.IDLoaiDVu,
           l.TenLoai AS TenLoaiHienTai,
           l.ManHinhNhapKQ AS ManHinhNhapKQHienTai,
           ISNULL(cfg.SoCauHinhSTB, 0) AS SoCauHinhSTB,
           CAST(CASE WHEN d.IDLoaiDVu = @IDLoai THEN 1 ELSE 0 END AS BIT)
               AS IsSelected,
           d.Xoa
    FROM dbo.GPB_DICHVU AS d
    LEFT JOIN dbo.GPB_LOAI AS l ON l.IDLoai = d.IDLoaiDVu
    OUTER APPLY
    (
        SELECT COUNT_BIG(1) AS SoCauHinhSTB
        FROM dbo.GPB_LOAI_CAUHINH_STB AS c
        WHERE c.IDLoai = d.IDLoaiDVu
          AND c.TrangThai = 0
    ) AS cfg
    WHERE ISNULL(d.Xoa, 0) = 0
    ORDER BY d.TenDVu, d.DVuCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DICHVU_PHANLOAI_Save
    @IDLoai INT,
    @DanhSachMaDichVu XML
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI
        WHERE IDLoai = @IDLoai
          AND ISNULL(TrangThai, 0) = 0
    )
        THROW 52204, N'Loại dịch vụ không tồn tại hoặc đã ngưng sử dụng.', 1;

    DECLARE @DichVuChon TABLE
    (
        DVuCode VARCHAR(100) NOT NULL PRIMARY KEY
    );

    IF @DanhSachMaDichVu IS NOT NULL
    BEGIN
        INSERT @DichVuChon (DVuCode)
        SELECT DISTINCT parsed.DVuCode
        FROM @DanhSachMaDichVu.nodes('/DichVus/DichVu') AS item(node)
        CROSS APPLY
        (
            SELECT NULLIF(
                LTRIM(RTRIM(item.node.value('(./@Ma)[1]', 'VARCHAR(100)'))),
                '') AS DVuCode
        ) AS parsed
        WHERE parsed.DVuCode IS NOT NULL;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM @DichVuChon AS selected
        LEFT JOIN dbo.GPB_DICHVU AS d ON d.DVuCode = selected.DVuCode
        WHERE d.DVuCode IS NULL OR ISNULL(d.Xoa, 0) <> 0
    )
        THROW 52205, N'Danh sách có dịch vụ không tồn tại hoặc đã ngưng sử dụng. Hãy làm mới màn hình và lưu lại.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        /* Bỏ các dịch vụ không còn được chọn khỏi loại hiện tại. */
        UPDATE d
        SET d.IDLoaiDVu = NULL
        FROM dbo.GPB_DICHVU AS d WITH (UPDLOCK, HOLDLOCK)
        WHERE d.IDLoaiDVu = @IDLoai
          AND NOT EXISTS
          (
              SELECT 1
              FROM @DichVuChon AS selected
              WHERE selected.DVuCode = d.DVuCode
          );

        /* Gán mới hoặc chuyển loại cho toàn bộ dịch vụ được chọn. */
        UPDATE d
        SET d.IDLoaiDVu = @IDLoai
        FROM dbo.GPB_DICHVU AS d WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN @DichVuChon AS selected
            ON selected.DVuCode = d.DVuCode
        WHERE ISNULL(d.Xoa, 0) = 0
          AND ISNULL(d.IDLoaiDVu, -1) <> @IDLoai;

        COMMIT TRANSACTION;

        SELECT COUNT(1) AS SoDichVuDaPhanLoai
        FROM dbo.GPB_DICHVU
        WHERE IDLoaiDVu = @IDLoai
          AND ISNULL(Xoa, 0) = 0;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

/*
    Màn hình dùng nút "Ngưng sử dụng" thay vì xóa vật lý.
    Giữ lại cấu hình để tra cứu lịch sử và tránh mất dấu cấu hình đã từng cấp số.
*/
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Delete
    @IDCauHinhSTB INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_LOAI_CAUHINH_STB
    SET TrangThai = 1,
        NgayCapNhat = GETDATE()
    WHERE IDCauHinhSTB = @IDCauHinhSTB;

    IF @@ROWCOUNT = 0
        THROW 52206, N'Không tìm thấy cấu hình số tiêu bản cần ngưng sử dụng.', 1;
END;
GO

/* Kiểm tra nhanh sau khi cài đặt. */
SELECT l.IDLoai,
       l.TenLoai,
       l.ManHinhNhapKQ,
       COUNT(DISTINCT d.DVuCode) AS SoDichVu,
       COUNT(DISTINCT c.IDCauHinhSTB) AS SoCauHinhSTB
FROM dbo.GPB_LOAI AS l
LEFT JOIN dbo.GPB_DICHVU AS d
    ON d.IDLoaiDVu = l.IDLoai
   AND ISNULL(d.Xoa, 0) = 0
LEFT JOIN dbo.GPB_LOAI_CAUHINH_STB AS c
    ON c.IDLoai = l.IDLoai
   AND c.TrangThai = 0
WHERE ISNULL(l.TrangThai, 0) = 0
GROUP BY l.IDLoai, l.TenLoai, l.ManHinhNhapKQ
ORDER BY l.IDLoai;
GO
