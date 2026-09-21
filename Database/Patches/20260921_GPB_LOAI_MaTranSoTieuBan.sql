/*
    PathoSoft - Ma trận cấu hình số tiêu bản theo loại dịch vụ,
    nơi thực hiện và kích thước mẫu.

    SQL Server 2017.
    Quy ước template chạy máy:
      YY   = năm 2 chữ số;
      YYYY = năm 4 chữ số;
      MM   = tháng 2 chữ số;
      0... = vùng số thứ tự.

    Ma trận nguồn dùng năm 2026 và ký hiệu x. Script chuẩn hóa, ví dụ:
      26Cxxxxx  -> YYC00000
      PK26xxxxx -> PKYY00000

    "Không check" được lưu bằng NULL và đóng vai trò wildcard.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.GPB_LOAI', N'U') IS NULL
    THROW 52100, N'Không tìm thấy bảng dbo.GPB_LOAI.', 1;
IF OBJECT_ID(N'dbo.GPB_DICHVU', N'U') IS NULL
    THROW 52101, N'Không tìm thấy bảng dbo.GPB_DICHVU.', 1;
IF OBJECT_ID(N'dbo.GPB_DM_NOITHUCHIEN', N'U') IS NULL
    THROW 52102, N'Không tìm thấy bảng dbo.GPB_DM_NOITHUCHIEN. Hãy chạy patch danh mục tiếp nhận trước.', 1;
IF OBJECT_ID(N'dbo.GPB_DM_KICHTHUOCMAU', N'U') IS NULL
    THROW 52103, N'Không tìm thấy bảng dbo.GPB_DM_KICHTHUOCMAU. Hãy chạy patch danh mục tiếp nhận trước.', 1;
IF OBJECT_ID(N'dbo.GPB_SOMAX', N'U') IS NULL
    THROW 52105, N'Không tìm thấy bảng dbo.GPB_SOMAX.', 1;
GO

IF COL_LENGTH(N'dbo.GPB_LOAI', N'ManHinhNhapKQ') IS NULL
    ALTER TABLE dbo.GPB_LOAI ADD ManHinhNhapKQ VARCHAR(50) NULL;
GO

/* Chuẩn hóa tên cũ để không tạo hai loại có cùng ý nghĩa nghiệp vụ. */
IF EXISTS
(
    SELECT 1 FROM dbo.GPB_LOAI
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Hóa mô miễn dịch'
)
AND NOT EXISTS
(
    SELECT 1 FROM dbo.GPB_LOAI
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Nhuộm hóa mô miễn dịch'
)
    UPDATE dbo.GPB_LOAI
    SET TenLoai = N'Nhuộm hóa mô miễn dịch'
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Hóa mô miễn dịch';

IF EXISTS
(
    SELECT 1 FROM dbo.GPB_LOAI
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Miễn dịch huỳnh quang'
)
AND NOT EXISTS
(
    SELECT 1 FROM dbo.GPB_LOAI
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Nhuộm miễn dịch huỳnh quang'
)
    UPDATE dbo.GPB_LOAI
    SET TenLoai = N'Nhuộm miễn dịch huỳnh quang'
    WHERE LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Miễn dịch huỳnh quang';
GO

/* Gán màn hình cho dữ liệu cũ trước khi siết NOT NULL/CHECK. */
UPDATE dbo.GPB_LOAI
SET ManHinhNhapKQ =
    CASE
        WHEN LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI LIKE N'%Pap%'
          OR LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI LIKE N'%Thin%'
            THEN 'frmKQTeBaoPAP'
        WHEN LTRIM(RTRIM(TenLoai)) COLLATE Latin1_General_100_CI_AI = N'Tế bào học'
            THEN 'frmKetQuaFNA'
        ELSE 'frmKetQuaGPB'
    END
WHERE ManHinhNhapKQ IS NULL
   OR ManHinhNhapKQ NOT IN ('frmKetQuaFNA', 'frmKetQuaGPB', 'frmKQTeBaoPAP');

ALTER TABLE dbo.GPB_LOAI ALTER COLUMN ManHinhNhapKQ VARCHAR(50) NOT NULL;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.GPB_LOAI')
      AND parent_column_id = COLUMNPROPERTY(
          OBJECT_ID(N'dbo.GPB_LOAI'), N'ManHinhNhapKQ', 'ColumnId')
)
    ALTER TABLE dbo.GPB_LOAI
    ADD CONSTRAINT DF_GPB_LOAI_ManHinhNhapKQ
        DEFAULT ('frmKetQuaGPB') FOR ManHinhNhapKQ;

IF EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.GPB_LOAI')
      AND name = N'CK_GPB_LOAI_ManHinhNhapKQ'
)
    ALTER TABLE dbo.GPB_LOAI DROP CONSTRAINT CK_GPB_LOAI_ManHinhNhapKQ;

ALTER TABLE dbo.GPB_LOAI WITH CHECK
ADD CONSTRAINT CK_GPB_LOAI_ManHinhNhapKQ
CHECK (ManHinhNhapKQ IN ('frmKetQuaFNA', 'frmKetQuaGPB', 'frmKQTeBaoPAP'));
GO

IF OBJECT_ID(N'dbo.GPB_LOAI_CAUHINH_STB', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_LOAI_CAUHINH_STB
    (
        IDCauHinhSTB       INT IDENTITY(1,1) NOT NULL,
        IDLoai             INT NOT NULL,
        IDNoiThucHien      INT NULL,
        IDKichThuocMau     INT NULL,
        FormatSTB          VARCHAR(100) NOT NULL,
        LengSTB            SMALLINT NOT NULL,
        TrangThai          SMALLINT NOT NULL
            CONSTRAINT DF_GPB_LOAI_CAUHINH_STB_TrangThai DEFAULT (0),
        GhiChu             NVARCHAR(500) NULL,
        NgayTao            DATETIME NOT NULL
            CONSTRAINT DF_GPB_LOAI_CAUHINH_STB_NgayTao DEFAULT (GETDATE()),
        NgayCapNhat        DATETIME NULL,
        CONSTRAINT PK_GPB_LOAI_CAUHINH_STB
            PRIMARY KEY CLUSTERED (IDCauHinhSTB),
        CONSTRAINT FK_GPB_LOAI_CAUHINH_STB_LOAI
            FOREIGN KEY (IDLoai) REFERENCES dbo.GPB_LOAI(IDLoai),
        CONSTRAINT FK_GPB_LOAI_CAUHINH_STB_NOITHUCHIEN
            FOREIGN KEY (IDNoiThucHien)
            REFERENCES dbo.GPB_DM_NOITHUCHIEN(IDNoiThucHien),
        CONSTRAINT FK_GPB_LOAI_CAUHINH_STB_KICHTHUOCMAU
            FOREIGN KEY (IDKichThuocMau)
            REFERENCES dbo.GPB_DM_KICHTHUOCMAU(IDKichThuocMau),
        CONSTRAINT CK_GPB_LOAI_CAUHINH_STB_Leng
            CHECK (LengSTB BETWEEN 1 AND 12),
        CONSTRAINT CK_GPB_LOAI_CAUHINH_STB_TrangThai
            CHECK (TrangThai IN (0, 1))
    );

    CREATE UNIQUE INDEX UX_GPB_LOAI_CAUHINH_STB_ToHop
        ON dbo.GPB_LOAI_CAUHINH_STB
           (IDLoai, IDNoiThucHien, IDKichThuocMau);

    CREATE INDEX IX_GPB_LOAI_CAUHINH_STB_Resolve
        ON dbo.GPB_LOAI_CAUHINH_STB
           (IDLoai, TrangThai, IDNoiThucHien, IDKichThuocMau)
        INCLUDE (FormatSTB, LengSTB);
END;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @LoaiMaTran TABLE
    (
        ThuTu INT IDENTITY(1,1) NOT NULL,
        TenLoai NVARCHAR(100) NOT NULL,
        ManHinhNhapKQ VARCHAR(50) NOT NULL
    );

    INSERT @LoaiMaTran (TenLoai, ManHinhNhapKQ)
    VALUES
        (N'Mô bệnh học', 'frmKetQuaGPB'),
        (N'Tế bào học', 'frmKetQuaFNA'),
        (N'Tế bào học (Pap KSK)', 'frmKQTeBaoPAP'),
        (N'Tế bào học (Thin)', 'frmKQTeBaoPAP'),
        (N'Nhuộm đặc biệt (PAS, 3 màu, Grocott, Gomori)', 'frmKetQuaGPB'),
        (N'Nhuộm miễn dịch huỳnh quang', 'frmKetQuaGPB'),
        (N'Nhuộm hóa mô miễn dịch', 'frmKetQuaGPB');

    UPDATE l
    SET l.ManHinhNhapKQ = src.ManHinhNhapKQ
    FROM dbo.GPB_LOAI AS l
    INNER JOIN @LoaiMaTran AS src
        ON LTRIM(RTRIM(l.TenLoai)) COLLATE Latin1_General_100_CI_AI =
           LTRIM(RTRIM(src.TenLoai)) COLLATE Latin1_General_100_CI_AI;

    DECLARE @IDBatDau INT;
    SELECT @IDBatDau = ISNULL(MAX(IDLoai), 0)
    FROM dbo.GPB_LOAI WITH (UPDLOCK, HOLDLOCK);

    ;WITH LoaiThieu AS
    (
        SELECT src.TenLoai,
               src.ManHinhNhapKQ,
               ROW_NUMBER() OVER (ORDER BY src.ThuTu) AS SoThuTuMoi
        FROM @LoaiMaTran AS src
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.GPB_LOAI AS l WITH (UPDLOCK, HOLDLOCK)
            WHERE LTRIM(RTRIM(l.TenLoai)) COLLATE Latin1_General_100_CI_AI =
                  LTRIM(RTRIM(src.TenLoai)) COLLATE Latin1_General_100_CI_AI
        )
    )
    INSERT dbo.GPB_LOAI
        (IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB,
         FormatSTB, TableKetQua, ManHinhNhapKQ)
    SELECT @IDBatDau + SoThuTuMoi,
           TenLoai,
           N'Tạo từ ma trận cấu hình số tiêu bản 2026',
           NULL,
           0,
           5,
           'YY00000',
           NULL,
           ManHinhNhapKQ
    FROM LoaiThieu;

    /*
        Bảo đảm các giá trị danh mục mà ma trận sử dụng luôn tồn tại.
        Không dùng ID cố định vì hai bảng là IDENTITY và mỗi database có thể
        đã có dữ liệu khác nhau. Mã danh mục là khóa ánh xạ ổn định; tên chỉ
        là điều kiện tương thích với dữ liệu được nhập thủ công trước đây.
    */
    DECLARE @KichThuocMauCanCo TABLE
    (
        MaKichThuocMau VARCHAR(30) NOT NULL PRIMARY KEY,
        TenKichThuocMau NVARCHAR(250) NOT NULL
    );

    INSERT @KichThuocMauCanCo (MaKichThuocMau, TenKichThuocMau)
    VALUES
        ('MAU_LON', N'Mẫu lớn'),
        ('MAU_NHO', N'Mẫu nhỏ'),
        ('KSK', N'KSK'),
        ('THIN', N'Thin');

    UPDATE dm
    SET dm.TrangThai = 0
    FROM dbo.GPB_DM_KICHTHUOCMAU AS dm
    INNER JOIN @KichThuocMauCanCo AS src
        ON UPPER(LTRIM(RTRIM(dm.MaKichThuocMau))) = src.MaKichThuocMau
        OR LTRIM(RTRIM(dm.TenKichThuocMau)) COLLATE Latin1_General_100_CI_AI =
           src.TenKichThuocMau COLLATE Latin1_General_100_CI_AI
    WHERE ISNULL(dm.TrangThai, 0) <> 0;

    INSERT dbo.GPB_DM_KICHTHUOCMAU
        (MaKichThuocMau, TenKichThuocMau, TrangThai)
    SELECT src.MaKichThuocMau,
           src.TenKichThuocMau,
           0
    FROM @KichThuocMauCanCo AS src
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_DM_KICHTHUOCMAU AS dm WITH (UPDLOCK, HOLDLOCK)
        WHERE UPPER(LTRIM(RTRIM(dm.MaKichThuocMau))) = src.MaKichThuocMau
           OR LTRIM(RTRIM(dm.TenKichThuocMau)) COLLATE Latin1_General_100_CI_AI =
              src.TenKichThuocMau COLLATE Latin1_General_100_CI_AI
    );

    DECLARE @NoiThucHienCanCo TABLE
    (
        MaNoiThucHien VARCHAR(30) NOT NULL PRIMARY KEY,
        TenNoiThucHien NVARCHAR(250) NOT NULL
    );

    INSERT @NoiThucHienCanCo (MaNoiThucHien, TenNoiThucHien)
    VALUES
        ('PK41', N'Phòng khám 41'),
        ('TRONG_KHOA_GPB', N'Trong khoa GPB');

    UPDATE dm
    SET dm.TrangThai = 0
    FROM dbo.GPB_DM_NOITHUCHIEN AS dm
    INNER JOIN @NoiThucHienCanCo AS src
        ON UPPER(LTRIM(RTRIM(dm.MaNoiThucHien))) = src.MaNoiThucHien
        OR LTRIM(RTRIM(dm.TenNoiThucHien)) COLLATE Latin1_General_100_CI_AI =
           src.TenNoiThucHien COLLATE Latin1_General_100_CI_AI
    WHERE ISNULL(dm.TrangThai, 0) <> 0;

    INSERT dbo.GPB_DM_NOITHUCHIEN
        (MaNoiThucHien, TenNoiThucHien, TrangThai)
    SELECT src.MaNoiThucHien,
           src.TenNoiThucHien,
           0
    FROM @NoiThucHienCanCo AS src
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_DM_NOITHUCHIEN AS dm WITH (UPDLOCK, HOLDLOCK)
        WHERE UPPER(LTRIM(RTRIM(dm.MaNoiThucHien))) = src.MaNoiThucHien
           OR LTRIM(RTRIM(dm.TenNoiThucHien)) COLLATE Latin1_General_100_CI_AI =
              src.TenNoiThucHien COLLATE Latin1_General_100_CI_AI
    );

    DECLARE @Matrix TABLE
    (
        ThuTu INT IDENTITY(1,1) NOT NULL,
        TenLoai NVARCHAR(100) NOT NULL,
        MaKichThuocMau VARCHAR(30) NULL,
        TenKichThuocMau NVARCHAR(100) NULL,
        MaNoiThucHien VARCHAR(30) NULL,
        TenNoiThucHien NVARCHAR(100) NULL,
        FormatNguon VARCHAR(100) NOT NULL,
        FormatSTB VARCHAR(100) NOT NULL,
        LengSTB SMALLINT NOT NULL,
        GhiChu NVARCHAR(500) NULL
    );

    INSERT @Matrix
        (TenLoai, MaKichThuocMau, TenKichThuocMau,
         MaNoiThucHien, TenNoiThucHien,
         FormatNguon, FormatSTB, LengSTB, GhiChu)
    VALUES
        (N'Mô bệnh học', 'MAU_LON', N'Mẫu lớn', NULL, NULL,
         '26Cxxxxx', 'YYC00000', 5, N'Không check nơi thực hiện'),
        (N'Mô bệnh học', 'MAU_NHO', N'Mẫu nhỏ', NULL, NULL,
         '26Sxxxxx', 'YYS00000', 5, N'Không check nơi thực hiện'),
        (N'Tế bào học', NULL, NULL, 'PK41', N'Phòng khám 41',
         'PK26xxxxx', 'PKYY00000', 5, N'Không check loại mẫu'),
        (N'Tế bào học', NULL, NULL, 'TRONG_KHOA_GPB', N'Trong khoa GPB',
         '26xxxxxx', 'YY000000', 6, N'Không check loại mẫu'),
        (N'Tế bào học (Pap KSK)', 'KSK', N'KSK', NULL, NULL,
         'P26xxxxx', 'PYY00000', 5, N'Không check nơi thực hiện'),
        (N'Tế bào học (Thin)', 'THIN', N'Thin', NULL, NULL,
         'T26xxxxx', 'TYY00000', 5, N'Không check nơi thực hiện'),
        (N'Nhuộm đặc biệt (PAS, 3 màu, Grocott, Gomori)', NULL, NULL, NULL, NULL,
         '26SPxxxx', 'YYSP0000', 4, N'Không check loại mẫu và nơi thực hiện'),
        (N'Nhuộm miễn dịch huỳnh quang', NULL, NULL, NULL, NULL,
         '26IFxxxx', 'YYIF0000', 4, N'Không check loại mẫu và nơi thực hiện'),
        (N'Nhuộm hóa mô miễn dịch', NULL, NULL, NULL, NULL,
         '26HMxxxxx', 'YYHM00000', 5, N'Không check loại mẫu và nơi thực hiện');

    DECLARE @Resolved TABLE
    (
        ThuTu INT NOT NULL,
        IDLoai INT NOT NULL,
        IDKichThuocMau INT NULL,
        IDNoiThucHien INT NULL,
        FormatNguon VARCHAR(100) NOT NULL,
        FormatSTB VARCHAR(100) NOT NULL,
        LengSTB SMALLINT NOT NULL,
        GhiChu NVARCHAR(500) NULL
    );

    INSERT @Resolved
        (ThuTu, IDLoai, IDKichThuocMau, IDNoiThucHien,
         FormatNguon, FormatSTB, LengSTB, GhiChu)
    SELECT m.ThuTu,
           l.IDLoai,
           kt.IDKichThuocMau,
           nth.IDNoiThucHien,
           m.FormatNguon,
           m.FormatSTB,
           m.LengSTB,
           m.GhiChu
    FROM @Matrix AS m
    CROSS APPLY
    (
        SELECT TOP (1) loai.IDLoai
        FROM dbo.GPB_LOAI AS loai
        WHERE LTRIM(RTRIM(loai.TenLoai)) COLLATE Latin1_General_100_CI_AI =
              LTRIM(RTRIM(m.TenLoai)) COLLATE Latin1_General_100_CI_AI
        ORDER BY loai.IDLoai
    ) AS l
    OUTER APPLY
    (
        SELECT TOP (1) k.IDKichThuocMau
        FROM dbo.GPB_DM_KICHTHUOCMAU AS k
        WHERE m.MaKichThuocMau IS NOT NULL
          AND
          (
              UPPER(LTRIM(RTRIM(k.MaKichThuocMau))) = m.MaKichThuocMau
              OR LTRIM(RTRIM(k.TenKichThuocMau)) COLLATE Latin1_General_100_CI_AI =
                 LTRIM(RTRIM(m.TenKichThuocMau)) COLLATE Latin1_General_100_CI_AI
          )
        ORDER BY CASE WHEN UPPER(LTRIM(RTRIM(k.MaKichThuocMau))) = m.MaKichThuocMau
                      THEN 0 ELSE 1 END,
                 k.IDKichThuocMau
    ) AS kt
    OUTER APPLY
    (
        SELECT TOP (1) n.IDNoiThucHien
        FROM dbo.GPB_DM_NOITHUCHIEN AS n
        WHERE m.MaNoiThucHien IS NOT NULL
          AND
          (
              UPPER(LTRIM(RTRIM(n.MaNoiThucHien))) = m.MaNoiThucHien
              OR LTRIM(RTRIM(n.TenNoiThucHien)) COLLATE Latin1_General_100_CI_AI =
                 LTRIM(RTRIM(m.TenNoiThucHien)) COLLATE Latin1_General_100_CI_AI
          )
        ORDER BY CASE WHEN UPPER(LTRIM(RTRIM(n.MaNoiThucHien))) = m.MaNoiThucHien
                      THEN 0 ELSE 1 END,
                 n.IDNoiThucHien
    ) AS nth;

    IF EXISTS
    (
        SELECT 1
        FROM @Matrix AS m
        LEFT JOIN @Resolved AS r ON r.ThuTu = m.ThuTu
        WHERE r.ThuTu IS NULL
           OR (m.MaKichThuocMau IS NOT NULL AND r.IDKichThuocMau IS NULL)
           OR (m.MaNoiThucHien IS NOT NULL AND r.IDNoiThucHien IS NULL)
    )
        THROW 52104, N'Không thể tự tạo hoặc ánh xạ danh mục kích thước mẫu/nơi thực hiện. Kiểm tra quyền INSERT/UPDATE và cấu trúc hai bảng danh mục.', 1;

    /*
        Phòng trường hợp dữ liệu danh mục thực tế có nhiều tên cùng quy về
        một ID hoặc script được bổ sung thêm dòng ma trận trùng tổ hợp.
        NOT EXISTS chỉ kiểm tra bảng đích, không loại trùng giữa các dòng
        trong cùng một INSERT nên phải chuẩn hóa nguồn trước khi upsert.
    */
    ;WITH CauHinhTrung AS
    (
        SELECT ThuTu,
               ROW_NUMBER() OVER
               (
                   PARTITION BY IDLoai,
                                ISNULL(IDNoiThucHien, -1),
                                ISNULL(IDKichThuocMau, -1)
                   ORDER BY ThuTu
               ) AS STTTrung
        FROM @Resolved
    )
    DELETE FROM CauHinhTrung
    WHERE STTTrung > 1;

    /* Tắt cấu hình cũ không còn nằm trong ma trận của các loại được quản lý. */
    UPDATE c
    SET c.TrangThai = 1,
        c.NgayCapNhat = GETDATE()
    FROM dbo.GPB_LOAI_CAUHINH_STB AS c
    WHERE EXISTS (SELECT 1 FROM @Resolved AS r WHERE r.IDLoai = c.IDLoai)
      AND NOT EXISTS
      (
          SELECT 1
          FROM @Resolved AS r
          WHERE r.IDLoai = c.IDLoai
            AND (r.IDNoiThucHien = c.IDNoiThucHien
                 OR (r.IDNoiThucHien IS NULL AND c.IDNoiThucHien IS NULL))
            AND (r.IDKichThuocMau = c.IDKichThuocMau
                 OR (r.IDKichThuocMau IS NULL AND c.IDKichThuocMau IS NULL))
      );

    UPDATE c
    SET c.FormatSTB = r.FormatSTB,
        c.LengSTB = r.LengSTB,
        c.TrangThai = 0,
        c.GhiChu = CONCAT(N'Format nguồn: ', r.FormatNguon, N'. ', r.GhiChu),
        c.NgayCapNhat = GETDATE()
    FROM dbo.GPB_LOAI_CAUHINH_STB AS c
    INNER JOIN @Resolved AS r
        ON r.IDLoai = c.IDLoai
       AND (r.IDNoiThucHien = c.IDNoiThucHien
            OR (r.IDNoiThucHien IS NULL AND c.IDNoiThucHien IS NULL))
       AND (r.IDKichThuocMau = c.IDKichThuocMau
            OR (r.IDKichThuocMau IS NULL AND c.IDKichThuocMau IS NULL));

    ;WITH NguonCauHinh AS
    (
        SELECT r.*,
               ROW_NUMBER() OVER
               (
                   PARTITION BY r.IDLoai,
                                ISNULL(r.IDNoiThucHien, -1),
                                ISNULL(r.IDKichThuocMau, -1)
                   ORDER BY r.ThuTu
               ) AS STTDuyNhat
        FROM @Resolved AS r
    )
    INSERT dbo.GPB_LOAI_CAUHINH_STB
        (IDLoai, IDNoiThucHien, IDKichThuocMau,
         FormatSTB, LengSTB, TrangThai, GhiChu)
    SELECT r.IDLoai,
           r.IDNoiThucHien,
           r.IDKichThuocMau,
           r.FormatSTB,
           r.LengSTB,
           0,
           CONCAT(N'Format nguồn: ', r.FormatNguon, N'. ', r.GhiChu)
    FROM NguonCauHinh AS r
    WHERE r.STTDuyNhat = 1
      AND NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI_CAUHINH_STB AS c WITH (UPDLOCK, HOLDLOCK)
        WHERE c.IDLoai = r.IDLoai
          AND (c.IDNoiThucHien = r.IDNoiThucHien
               OR (c.IDNoiThucHien IS NULL AND r.IDNoiThucHien IS NULL))
          AND (c.IDKichThuocMau = r.IDKichThuocMau
               OR (c.IDKichThuocMau IS NULL AND r.IDKichThuocMau IS NULL))
    );

    /* Đồng bộ format đại diện ở GPB_LOAI để tương thích báo cáo/code cũ. */
    ;WITH DaiDien AS
    (
        SELECT r.*,
               ROW_NUMBER() OVER (PARTITION BY r.IDLoai ORDER BY r.ThuTu) AS STT
        FROM @Resolved AS r
    )
    UPDATE l
    SET l.FormatSTB = d.FormatSTB,
        l.LengSTB = d.LengSTB,
        l.TrangThai = 0
    FROM dbo.GPB_LOAI AS l
    INNER JOIN DaiDien AS d ON d.IDLoai = l.IDLoai AND d.STT = 1;

    /* Loại ngoài ma trận tiếp tục dùng format cũ như cấu hình wildcard. */
    ;WITH LoaiNgoaiMaTran AS
    (
        SELECT l.IDLoai,
               l.FormatSTB,
               l.LengSTB,
               ROW_NUMBER() OVER
               (
                   PARTITION BY l.IDLoai
                   ORDER BY l.IDLoai
               ) AS STTDuyNhat
        FROM dbo.GPB_LOAI AS l
        WHERE ISNULL(l.TrangThai, 0) = 0
          AND NULLIF(LTRIM(RTRIM(l.FormatSTB)), '') IS NOT NULL
          AND ISNULL(l.LengSTB, 0) BETWEEN 1 AND 12
          AND NOT EXISTS
          (
              SELECT 1
              FROM @Resolved AS r
              WHERE r.IDLoai = l.IDLoai
          )
    )
    INSERT dbo.GPB_LOAI_CAUHINH_STB
        (IDLoai, IDNoiThucHien, IDKichThuocMau,
         FormatSTB, LengSTB, TrangThai, GhiChu)
    SELECT l.IDLoai,
           NULL,
           NULL,
           l.FormatSTB,
           l.LengSTB,
           0,
           N'Chuyển đổi tự động từ GPB_LOAI.FormatSTB'
    FROM LoaiNgoaiMaTran AS l
    WHERE l.STTDuyNhat = 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.GPB_LOAI_CAUHINH_STB AS c WITH (UPDLOCK, HOLDLOCK)
          WHERE c.IDLoai = l.IDLoai
            AND c.IDNoiThucHien IS NULL
            AND c.IDKichThuocMau IS NULL
      );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Get
    @IncludeStopped BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB,
           FormatSTB, TableKetQua, ManHinhNhapKQ
    FROM dbo.GPB_LOAI
    WHERE @IncludeStopped = 1 OR ISNULL(TrangThai, 0) = 0
    ORDER BY IDLoai;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Save
    @IDLoai INT,
    @TenLoai NVARCHAR(100),
    @GhiChu NVARCHAR(500) = NULL,
    @MaSo VARCHAR(50) = NULL,
    @TrangThai SMALLINT,
    @LengSTB SMALLINT,
    @FormatSTB VARCHAR(100),
    @TableKetQua VARCHAR(128) = NULL,
    @ManHinhNhapKQ VARCHAR(50),
    @IsNew BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ManHinhNhapKQ NOT IN ('frmKetQuaFNA', 'frmKetQuaGPB', 'frmKQTeBaoPAP')
        THROW 52110, N'Màn hình nhập kết quả không hợp lệ.', 1;

    IF @IsNew = 1
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.GPB_LOAI WHERE IDLoai = @IDLoai)
            THROW 52111, N'ID loại đã tồn tại.', 1;

        INSERT dbo.GPB_LOAI
            (IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB,
             FormatSTB, TableKetQua, ManHinhNhapKQ)
        VALUES
            (@IDLoai, @TenLoai, @GhiChu, @MaSo, @TrangThai, @LengSTB,
             @FormatSTB, @TableKetQua, @ManHinhNhapKQ);
    END
    ELSE
    BEGIN
        UPDATE dbo.GPB_LOAI
        SET TenLoai = @TenLoai,
            GhiChu = @GhiChu,
            MaSo = @MaSo,
            TrangThai = @TrangThai,
            LengSTB = @LengSTB,
            FormatSTB = @FormatSTB,
            TableKetQua = @TableKetQua,
            ManHinhNhapKQ = @ManHinhNhapKQ
        WHERE IDLoai = @IDLoai;

        IF @@ROWCOUNT = 0
            THROW 52112, N'Không tìm thấy loại dịch vụ cần cập nhật.', 1;
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Stop
    @IDLoai INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.GPB_LOAI SET TrangThai = 1 WHERE IDLoai = @IDLoai;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Get
    @IDLoai INT,
    @IncludeStopped BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.IDCauHinhSTB, c.IDLoai,
           c.IDNoiThucHien, n.MaNoiThucHien, n.TenNoiThucHien,
           c.IDKichThuocMau, k.MaKichThuocMau, k.TenKichThuocMau,
           c.FormatSTB, c.LengSTB, c.TrangThai, c.GhiChu,
           c.NgayTao, c.NgayCapNhat
    FROM dbo.GPB_LOAI_CAUHINH_STB AS c
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS n
        ON n.IDNoiThucHien = c.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS k
        ON k.IDKichThuocMau = c.IDKichThuocMau
    WHERE c.IDLoai = @IDLoai
      AND (@IncludeStopped = 1 OR c.TrangThai = 0)
    ORDER BY
        CASE WHEN c.IDNoiThucHien IS NULL THEN 1 ELSE 0 END,
        CASE WHEN c.IDKichThuocMau IS NULL THEN 1 ELSE 0 END,
        n.TenNoiThucHien,
        k.TenKichThuocMau;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_CAUHINH_STB_Save
    @IDCauHinhSTB INT = 0,
    @IDLoai INT,
    @IDNoiThucHien INT = NULL,
    @IDKichThuocMau INT = NULL,
    @FormatSTB VARCHAR(100),
    @LengSTB SMALLINT,
    @TrangThai SMALLINT = 0,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @LengSTB NOT BETWEEN 1 AND 12
        THROW 52120, N'Độ dài số chạy phải từ 1 đến 12.', 1;
    IF @TrangThai NOT IN (0, 1)
        THROW 52121, N'Trạng thái cấu hình không hợp lệ.', 1;
    IF NULLIF(LTRIM(RTRIM(@FormatSTB)), '') IS NULL
        THROW 52122, N'Format số tiêu bản không được để trống.', 1;
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.GPB_LOAI
        WHERE IDLoai = @IDLoai
          AND ISNULL(TrangThai, 0) = 0
    )
        THROW 52123, N'Loại dịch vụ không tồn tại hoặc đã ngưng sử dụng.', 1;
    IF @IDNoiThucHien IS NOT NULL
       AND NOT EXISTS
       (
           SELECT 1
           FROM dbo.GPB_DM_NOITHUCHIEN
           WHERE IDNoiThucHien = @IDNoiThucHien
             AND ISNULL(TrangThai, 0) = 0
       )
        THROW 52126, N'Nơi thực hiện không tồn tại hoặc đã ngưng sử dụng.', 1;
    IF @IDKichThuocMau IS NOT NULL
       AND NOT EXISTS
       (
           SELECT 1
           FROM dbo.GPB_DM_KICHTHUOCMAU
           WHERE IDKichThuocMau = @IDKichThuocMau
             AND ISNULL(TrangThai, 0) = 0
       )
        THROW 52127, N'Kích thước mẫu không tồn tại hoặc đã ngưng sử dụng.', 1;

    DECLARE @IDKetQua INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        /*
            UPDLOCK + HOLDLOCK khóa đúng khoảng khóa của unique index,
            tránh hai phiên đồng thời cùng kiểm tra chưa tồn tại rồi cùng INSERT.
        */
        IF EXISTS
        (
            SELECT 1
            FROM dbo.GPB_LOAI_CAUHINH_STB WITH (UPDLOCK, HOLDLOCK)
            WHERE IDLoai = @IDLoai
              AND (IDNoiThucHien = @IDNoiThucHien
                   OR (IDNoiThucHien IS NULL AND @IDNoiThucHien IS NULL))
              AND (IDKichThuocMau = @IDKichThuocMau
                   OR (IDKichThuocMau IS NULL AND @IDKichThuocMau IS NULL))
              AND IDCauHinhSTB <> ISNULL(@IDCauHinhSTB, 0)
        )
            THROW 52124, N'Tổ hợp loại dịch vụ, nơi thực hiện và kích thước mẫu đã tồn tại.', 1;

        IF ISNULL(@IDCauHinhSTB, 0) = 0
        BEGIN
            INSERT dbo.GPB_LOAI_CAUHINH_STB
                (IDLoai, IDNoiThucHien, IDKichThuocMau,
                 FormatSTB, LengSTB, TrangThai, GhiChu)
            VALUES
                (@IDLoai, @IDNoiThucHien, @IDKichThuocMau,
                 UPPER(LTRIM(RTRIM(@FormatSTB))), @LengSTB, @TrangThai, @GhiChu);

            SET @IDKetQua = CONVERT(INT, SCOPE_IDENTITY());
        END
        ELSE
        BEGIN
            UPDATE dbo.GPB_LOAI_CAUHINH_STB
            SET IDLoai = @IDLoai,
                IDNoiThucHien = @IDNoiThucHien,
                IDKichThuocMau = @IDKichThuocMau,
                FormatSTB = UPPER(LTRIM(RTRIM(@FormatSTB))),
                LengSTB = @LengSTB,
                TrangThai = @TrangThai,
                GhiChu = @GhiChu,
                NgayCapNhat = GETDATE()
            WHERE IDCauHinhSTB = @IDCauHinhSTB;

            IF @@ROWCOUNT = 0
                THROW 52125, N'Không tìm thấy cấu hình số tiêu bản cần cập nhật.', 1;

            SET @IDKetQua = @IDCauHinhSTB;
        END;

        COMMIT TRANSACTION;
        SELECT @IDKetQua;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;

        IF ERROR_NUMBER() IN (2601, 2627)
            THROW 52124, N'Tổ hợp loại dịch vụ, nơi thực hiện và kích thước mẫu đã tồn tại.', 1;

        THROW;
    END CATCH;
END;
GO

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
        THROW 52128, N'Không tìm thấy cấu hình số tiêu bản cần ngưng sử dụng.', 1;
END;
GO

/* Giữ API tra phân loại cũ cho màn hình kết quả/camera không cần sinh số. */
CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_GetByDichVu
    @DVuCode VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.DVuCode AS dvucode,
           l.IDLoai, l.TenLoai, l.MaSo,
           l.LengSTB, l.FormatSTB, l.TableKetQua, l.ManHinhNhapKQ
    FROM dbo.GPB_DICHVU AS d
    INNER JOIN dbo.GPB_LOAI AS l ON l.IDLoai = d.IDLoaiDVu
    WHERE d.DVuCode = @DVuCode
      AND ISNULL(d.Xoa, 0) = 0
      AND ISNULL(l.TrangThai, 0) = 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_Resolve
    @DVuCode VARCHAR(100),
    @IDNoiThucHien INT = NULL,
    @IDKichThuocMau INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.DVuCode AS dvucode,
           l.IDLoai, l.TenLoai, l.MaSo, l.TableKetQua, l.ManHinhNhapKQ,
           c.IDCauHinhSTB, c.IDNoiThucHien, c.IDKichThuocMau,
           c.LengSTB, c.FormatSTB
    FROM dbo.GPB_DICHVU AS d
    INNER JOIN dbo.GPB_LOAI AS l ON l.IDLoai = d.IDLoaiDVu
    CROSS APPLY
    (
        SELECT TOP (1) cfg.IDCauHinhSTB,
               cfg.IDNoiThucHien, cfg.IDKichThuocMau,
               cfg.LengSTB, cfg.FormatSTB
        FROM dbo.GPB_LOAI_CAUHINH_STB AS cfg
        WHERE cfg.IDLoai = l.IDLoai
          AND cfg.TrangThai = 0
          AND (cfg.IDNoiThucHien IS NULL
               OR cfg.IDNoiThucHien = @IDNoiThucHien)
          AND (cfg.IDKichThuocMau IS NULL
               OR cfg.IDKichThuocMau = @IDKichThuocMau)
        ORDER BY
            (CASE WHEN cfg.IDNoiThucHien IS NULL THEN 0 ELSE 1 END
             + CASE WHEN cfg.IDKichThuocMau IS NULL THEN 0 ELSE 1 END) DESC,
            cfg.IDCauHinhSTB
    ) AS c
    WHERE d.DVuCode = @DVuCode
      AND ISNULL(d.Xoa, 0) = 0
      AND ISNULL(l.TrangThai, 0) = 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_LOAI_GetManHinhNhapKQ
    @IDLoai INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ManHinhNhapKQ
    FROM dbo.GPB_LOAI
    WHERE IDLoai = @IDLoai;
END;
GO

/* Đọc số hiện tại không còn tự UPDATE/reset counter khi chỉ preview. */
CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetSoMax
    @LoaiSo INT,
    @Nam INT,
    @Thang INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.LoaiSo,
           CONVERT(SMALLINT, @Nam) AS Nam,
           CONVERT(SMALLINT, @Thang) AS Thang,
           CASE WHEN s.Nam = @Nam THEN s.SoMax ELSE CONVERT(BIGINT, 0) END AS SoMax,
           l.MaSo AS KyHieu,
           l.LengSTB,
           l.FormatSTB,
           l.TableKetQua
    FROM dbo.GPB_SOMAX AS s
    INNER JOIN dbo.GPB_LOAI AS l ON l.IDLoai = s.LoaiSo
    WHERE s.LoaiSo = @LoaiSo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_UpdateSoMax
    @LoaiSo INT,
    @Nam INT,
    @Thang INT,
    @SoMax BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WHERE LoaiSo = @LoaiSo)
        UPDATE dbo.GPB_SOMAX
        SET Nam = @Nam,
            Thang = @Thang,
            SoMax = @SoMax
        WHERE LoaiSo = @LoaiSo;
    ELSE
        INSERT dbo.GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
        SELECT @LoaiSo, @Nam, @Thang, @SoMax, TenLoai
        FROM dbo.GPB_LOAI
        WHERE IDLoai = @LoaiSo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDanhSachSoTiepTheo
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Nam SMALLINT =
        CONVERT(SMALLINT, RIGHT(CONVERT(VARCHAR(4), YEAR(GETDATE())), 2));

    SELECT s.LoaiSo,
           COALESCE(l.TenLoai, s.TenLoaiSo) AS TenLoaiSo,
           CASE WHEN s.Nam = @Nam THEN s.SoMax ELSE CONVERT(BIGINT, 0) END AS SoMax,
           CASE WHEN s.Nam = @Nam THEN s.SoMax + 1 ELSE CONVERT(BIGINT, 1) END AS SoTiepTheo,
           @Nam AS Nam,
           s.Thang,
           l.FormatSTB,
           l.LengSTB
    FROM dbo.GPB_SOMAX AS s
    LEFT JOIN dbo.GPB_LOAI AS l ON l.IDLoai = s.LoaiSo
    WHERE ISNULL(l.TrangThai, 0) = 0
    ORDER BY s.LoaiSo;
END;
GO

/* Kết quả kiểm tra sau cài đặt. */
SELECT l.IDLoai, l.TenLoai, l.ManHinhNhapKQ,
       c.IDCauHinhSTB,
       COALESCE(n.TenNoiThucHien, N'Không check') AS NoiThucHien,
       COALESCE(k.TenKichThuocMau, N'Không check') AS KichThuocMau,
       c.FormatSTB, c.LengSTB, c.TrangThai, c.GhiChu
FROM dbo.GPB_LOAI AS l
INNER JOIN dbo.GPB_LOAI_CAUHINH_STB AS c ON c.IDLoai = l.IDLoai
LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS n
    ON n.IDNoiThucHien = c.IDNoiThucHien
LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS k
    ON k.IDKichThuocMau = c.IDKichThuocMau
WHERE c.TrangThai = 0
ORDER BY l.TenLoai, c.IDCauHinhSTB;
GO
