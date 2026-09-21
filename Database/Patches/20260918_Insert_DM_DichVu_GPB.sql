/*
    Nguồn dữ liệu:
      - File: dịch vụ gpb.xlsx
      - Sheet: DM dịch vụ

    Phạm vi:
      - Dung dịch cố định lấy từ cột DCoDinh của các dòng TrangThaiHIS = N'Đang sử dụng'.
      - Loại dịch vụ lấy từ cột Loại Dịch vụ của các dòng TrangThaiHIS = N'Đang sử dụng'.
      - Chuẩn hóa N'không' thành N'Không' và loại khoảng trắng thừa.

    Tương thích: SQL Server 2017.
    Script có thể chạy lại: chỉ INSERT danh mục chưa tồn tại theo tên đã trim, không UPDATE dữ liệu cũ.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.utb_DM_GPB_DungDichCD', N'U') IS NULL
    THROW 50001, N'Không tìm thấy bảng dbo.utb_DM_GPB_DungDichCD.', 1;

IF OBJECT_ID(N'dbo.GPB_LOAI', N'U') IS NULL
    THROW 50002, N'Không tìm thấy bảng dbo.GPB_LOAI.', 1;

DECLARE @DungDichNguon TABLE
(
    ThuTu INT NOT NULL PRIMARY KEY,
    TenDungDichCD NVARCHAR(100) NOT NULL
);

INSERT @DungDichNguon (ThuTu, TenDungDichCD)
VALUES
    (1, N'Không'),
    (2, N'Lọ chuyên dụng'),
    (3, N'Cồn 96%'),
    (4, N'Formol đệm trung tính 10%'),
    (5, N'Ống nghiệm chuyên dụng');

DECLARE @LoaiNguon TABLE
(
    ThuTu INT NOT NULL PRIMARY KEY,
    IDLoaiUuTien INT NOT NULL,
    TenLoai NVARCHAR(100) NOT NULL
);

-- Thứ tự xuất hiện lần đầu trong sheet; khi bảng trống sẽ tạo IDLoai 1..8.
-- IDLoai = 4 tương ứng Mô bệnh học, phù hợp các SP đại thể hiện đang dùng cố định ID 4.
INSERT @LoaiNguon (ThuTu, IDLoaiUuTien, TenLoai)
VALUES
    (1, 1, N'Độc chất'),
    (2, 2, N'Khác'),
    (3, 3, N'Tế bào học'),
    (4, 4, N'Mô bệnh học'),
    (5, 5, N'Hóa mô miễn dịch'),
    (6, 6, N'Bảo quản thi hài'),
    (7, 7, N'Miễn dịch huỳnh quang'),
    (8, 8, N'Sinh học phân tử');

DECLARE @DaThemDungDich TABLE
(
    IDDungDichCD INT NOT NULL,
    TenDungDichCD NVARCHAR(100) NULL
);

DECLARE @DaThemLoai TABLE
(
    IDLoai INT NOT NULL,
    TenLoai NVARCHAR(100) NULL
);

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT dbo.utb_DM_GPB_DungDichCD (TenDungDichCD, TenDDCDVNI)
        OUTPUT inserted.IDDungDichCD, inserted.TenDungDichCD
        INTO @DaThemDungDich (IDDungDichCD, TenDungDichCD)
    SELECT src.TenDungDichCD, NULL
    FROM @DungDichNguon AS src
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.utb_DM_GPB_DungDichCD AS dst WITH (UPDLOCK, HOLDLOCK)
        WHERE UPPER(LTRIM(RTRIM(ISNULL(dst.TenDungDichCD, N'')))) =
              UPPER(LTRIM(RTRIM(src.TenDungDichCD)))
    );

    /*
       Ưu tiên ID từ 1..8 nếu ID đó đang trống. Việc này giữ IDLoai = 4 cho
       Mô bệnh học trên database mới. Tên đã tồn tại sẽ không bị cập nhật.
    */
    INSERT dbo.GPB_LOAI
        (IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB, FormatSTB, TableKetQua)
        OUTPUT inserted.IDLoai, inserted.TenLoai
        INTO @DaThemLoai (IDLoai, TenLoai)
    SELECT src.IDLoaiUuTien,
           src.TenLoai,
           N'Nguồn: dịch vụ gpb.xlsx / DM dịch vụ',
           NULL,
           0,
           5,
           'YY00000',
           NULL
    FROM @LoaiNguon AS src
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI AS byName WITH (UPDLOCK, HOLDLOCK)
        WHERE UPPER(LTRIM(RTRIM(ISNULL(byName.TenLoai, N'')))) =
              UPPER(LTRIM(RTRIM(src.TenLoai)))
    )
      AND NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI AS byId WITH (UPDLOCK, HOLDLOCK)
        WHERE byId.IDLoai = src.IDLoaiUuTien
    );

    /* Các tên còn thiếu nhưng ID ưu tiên đã được dùng sẽ nhận ID mới sau MAX(IDLoai). */
    DECLARE @IDLoaiBatDau INT;
    SELECT @IDLoaiBatDau = ISNULL(MAX(IDLoai), 0)
    FROM dbo.GPB_LOAI WITH (UPDLOCK, HOLDLOCK);

    ;WITH LoaiConThieu AS
    (
        SELECT src.ThuTu,
               src.TenLoai,
               ROW_NUMBER() OVER (ORDER BY src.ThuTu) AS SoThuTuMoi
        FROM @LoaiNguon AS src
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.GPB_LOAI AS dst WITH (UPDLOCK, HOLDLOCK)
            WHERE UPPER(LTRIM(RTRIM(ISNULL(dst.TenLoai, N'')))) =
                  UPPER(LTRIM(RTRIM(src.TenLoai)))
        )
    )
    INSERT dbo.GPB_LOAI
        (IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB, FormatSTB, TableKetQua)
        OUTPUT inserted.IDLoai, inserted.TenLoai
        INTO @DaThemLoai (IDLoai, TenLoai)
    SELECT @IDLoaiBatDau + SoThuTuMoi,
           TenLoai,
           N'Nguồn: dịch vụ gpb.xlsx / DM dịch vụ',
           NULL,
           0,
           5,
           'YY00000',
           NULL
    FROM LoaiConThieu;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT N'Đã thêm dung dịch cố định' AS KetQua,
       IDDungDichCD,
       TenDungDichCD
FROM @DaThemDungDich
ORDER BY IDDungDichCD;

SELECT N'Đã thêm loại dịch vụ' AS KetQua,
       IDLoai,
       TenLoai
FROM @DaThemLoai
ORDER BY IDLoai;

SELECT IDDungDichCD, TenDungDichCD, TenDDCDVNI
FROM dbo.utb_DM_GPB_DungDichCD
WHERE EXISTS
(
    SELECT 1
    FROM @DungDichNguon AS src
    WHERE UPPER(LTRIM(RTRIM(ISNULL(dbo.utb_DM_GPB_DungDichCD.TenDungDichCD, N'')))) =
          UPPER(LTRIM(RTRIM(src.TenDungDichCD)))
)
ORDER BY IDDungDichCD;

SELECT IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB, FormatSTB, TableKetQua
FROM dbo.GPB_LOAI
WHERE EXISTS
(
    SELECT 1
    FROM @LoaiNguon AS src
    WHERE UPPER(LTRIM(RTRIM(ISNULL(dbo.GPB_LOAI.TenLoai, N'')))) =
          UPPER(LTRIM(RTRIM(src.TenLoai)))
)
ORDER BY IDLoai;

IF NOT EXISTS
(
    SELECT 1
    FROM dbo.GPB_LOAI
    WHERE IDLoai = 4
      AND UPPER(LTRIM(RTRIM(ISNULL(TenLoai, N'')))) = UPPER(N'Mô bệnh học')
)
BEGIN
    PRINT N'CẢNH BÁO: IDLoai = 4 không phải Mô bệnh học. Hãy kiểm tra các SP đại thể đang dùng cố định IDLoai = 4.';
END;
