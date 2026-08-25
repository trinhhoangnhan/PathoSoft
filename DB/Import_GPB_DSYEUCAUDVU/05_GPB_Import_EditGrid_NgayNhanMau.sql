/* ============================================================
   PATCH 05 - IMPORT EDITABLE GRID + NGAY NHAN MAU
   - Thêm GPB_DSYEUCAUDVU.NgayNhanMau
   - Cập nhật TVP + usp_GPB_DSYEUCAUDVU_ImportBatch
   - Cập nhật usp_GPB_GetDsChuaXacNhan ưu tiên NgayNhanMau
   Script có thể chạy lại an toàn trên DB hiện có.
   ============================================================ */

/*
    Chức năng import danh sách yêu cầu dịch vụ GPB
    SQL Server 2017+

    Luồng:
    1. C# tiền xử lý dữ liệu và gửi toàn bộ các dòng hợp lệ bằng Table-Valued Parameter.
    2. Stored procedure đối chiếu dịch vụ, giá theo đối tác, đơn vị gửi mẫu và dung dịch cố định.
    3. Mỗi dòng được INSERT trong TRY/CATCH riêng, dòng lỗi bị bỏ qua nhưng các dòng khác vẫn tiếp tục.
    4. Stored procedure trả kết quả RowNo/SourceRowNumber/Success/ErrorMessage cho UI ghi ngược vào file.
*/

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.GPB_DSYEUCAUDVU', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[GPB_DSYEUCAUDVU]
    (
        [ID] INT IDENTITY(1,1) NOT NULL,
        [HoTenBenhNhan] NVARCHAR(255) NOT NULL,
        [NamSinh] SMALLINT NOT NULL,
        [GioiTinh] BIT NOT NULL,
        [Para] NVARCHAR(50) NULL,
        [MaBenhNhan] VARCHAR(50) NOT NULL,
        [SoPhieu] VARCHAR(50) NOT NULL,
        [MaVaoVien] VARCHAR(50) NULL,
        [DiaChi] NVARCHAR(500) NULL,
        [DienThoai] VARCHAR(20) NULL,
        [CCCD] VARCHAR(20) NULL,
        [IDDonViGuiMau] VARCHAR(50) NULL,
        [TenDonViGuiMau] NVARCHAR(255) NULL,
        [IDBacSiChiDinh] VARCHAR(50) NULL,
        [TenBacSiChiDinh] NVARCHAR(255) NULL,
        [IDDichVu] VARCHAR(50) NOT NULL,
        [TenDichVu] NVARCHAR(500) NOT NULL,
        [DonGiaDichVu] NUMERIC(18,2) NOT NULL,
        [ChanDoanLamSang] NVARCHAR(1000) NULL,
        [SoLuongMau] INT NOT NULL CONSTRAINT [DF_GPB_DSYEUCAUDVU_SoLuongMau] DEFAULT (1),
        [MieuTaBenhPham] NVARCHAR(1000) NULL,
        [DungDichCoDinh] NVARCHAR(255) NULL,
        [IDDungDichCoDinh] VARCHAR(50) NULL,
        [NgayLayMau] DATETIME NULL,
        [NgayGuiMau] DATETIME NULL,
        [NgayNhanMau] DATETIME NULL,
        [GhiChu] NVARCHAR(1000) NULL,
        [CDate] DATETIME NOT NULL CONSTRAINT [DF_GPB_DSYEUCAUDVU_CDate] DEFAULT (GETDATE()),
        [TrangThai] INT NOT NULL CONSTRAINT [DF_GPB_DSYEUCAUDVU_TrangThai] DEFAULT (0),
        CONSTRAINT [PK_GPB_DSYEUCAUDVU] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
END;
GO

IF COL_LENGTH(N'dbo.GPB_DSYEUCAUDVU', N'NgayNhanMau') IS NULL
BEGIN
    ALTER TABLE dbo.GPB_DSYEUCAUDVU ADD NgayNhanMau DATETIME NULL;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.GPB_DSYEUCAUDVU')
      AND name = N'IX_GPB_DSYEUCAUDVU_SoPhieu_MaBenhNhan_DichVu'
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_GPB_DSYEUCAUDVU_SoPhieu_MaBenhNhan_DichVu]
        ON [dbo].[GPB_DSYEUCAUDVU] ([SoPhieu], [MaBenhNhan], [IDDichVu]);
END;
GO

IF OBJECT_ID(N'dbo.usp_GPB_DSYEUCAUDVU_ImportBatch', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GPB_DSYEUCAUDVU_ImportBatch;
GO

IF TYPE_ID(N'dbo.GPB_DSYEUCAUDVU_ImportType') IS NOT NULL
    DROP TYPE dbo.GPB_DSYEUCAUDVU_ImportType;
GO

CREATE TYPE dbo.GPB_DSYEUCAUDVU_ImportType AS TABLE
(
    [RowNo] INT NOT NULL,
    [SourceRowNumber] INT NOT NULL,
    [HoTenBenhNhan] NVARCHAR(255) NULL,
    [NamSinh] SMALLINT NULL,
    [GioiTinh] BIT NULL,
    [Para] NVARCHAR(50) NULL,
    [MaBenhNhan] VARCHAR(50) NULL,
    [SoPhieu] VARCHAR(50) NULL,
    [MaVaoVien] VARCHAR(50) NULL,
    [DiaChi] NVARCHAR(500) NULL,
    [DienThoai] VARCHAR(20) NULL,
    [CCCD] VARCHAR(20) NULL,
    [DonViGuiMau] NVARCHAR(255) NULL,
    [BacSiChiDinh] NVARCHAR(255) NULL,
    [ChiDinh] NVARCHAR(500) NULL,
    [ChanDoanLamSang] NVARCHAR(1000) NULL,
    [SoLuongMau] INT NULL,
    [MieuTaBenhPham] NVARCHAR(1000) NULL,
    [NgayLayMau] DATE NULL,
    [NgayGuiMau] DATE NULL,
    [NgayNhanMau] DATE NULL,
    [GhiChu] NVARCHAR(1000) NULL,
    [TrangThai] INT NULL,
    PRIMARY KEY ([RowNo])
);
GO

CREATE PROCEDURE dbo.usp_GPB_DSYEUCAUDVU_ImportBatch
    @Rows dbo.GPB_DSYEUCAUDVU_ImportType READONLY,
    @IDDoiTac INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF;

    DECLARE @Results TABLE
    (
        [RowNo] INT NOT NULL,
        [SourceRowNumber] INT NOT NULL,
        [Success] BIT NOT NULL,
        [ID] INT NULL,
        [SoPhieu] VARCHAR(50) NULL,
        [IDDichVu] VARCHAR(50) NULL,
        [TenDichVu] NVARCHAR(500) NULL,
        [DonGiaDichVu] NUMERIC(18,2) NULL,
        [ErrorMessage] NVARCHAR(4000) NULL
    );

    DECLARE
        @RowNo INT,
        @SourceRowNumber INT,
        @HoTenBenhNhan NVARCHAR(255),
        @NamSinh SMALLINT,
        @GioiTinh BIT,
        @Para NVARCHAR(50),
        @MaBenhNhan VARCHAR(50),
        @SoPhieu VARCHAR(50),
        @MaVaoVien VARCHAR(50),
        @DiaChi NVARCHAR(500),
        @DienThoai VARCHAR(20),
        @CCCD VARCHAR(20),
        @DonViGuiMau NVARCHAR(255),
        @BacSiChiDinh NVARCHAR(255),
        @ChiDinh NVARCHAR(500),
        @ChanDoanLamSang NVARCHAR(1000),
        @SoLuongMau INT,
        @MieuTaBenhPham NVARCHAR(1000),
        @NgayLayMau DATE,
        @NgayGuiMau DATE,
        @NgayNhanMau DATE,
        @GhiChu NVARCHAR(1000),
        @TrangThai INT;

    DECLARE import_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT
            RowNo, SourceRowNumber, HoTenBenhNhan, NamSinh, GioiTinh, Para,
            MaBenhNhan, SoPhieu, MaVaoVien, DiaChi, DienThoai, CCCD,
            DonViGuiMau, BacSiChiDinh, ChiDinh, ChanDoanLamSang,
            SoLuongMau, MieuTaBenhPham, NgayLayMau, NgayGuiMau, NgayNhanMau, GhiChu, TrangThai
        FROM @Rows
        ORDER BY RowNo;

    OPEN import_cursor;
    FETCH NEXT FROM import_cursor INTO
        @RowNo, @SourceRowNumber, @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para,
        @MaBenhNhan, @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
        @DonViGuiMau, @BacSiChiDinh, @ChiDinh, @ChanDoanLamSang,
        @SoLuongMau, @MieuTaBenhPham, @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, @TrangThai;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE
            @ErrorMessage NVARCHAR(4000) = NULL,
            @NewID INT = NULL,
            @IDDichVu VARCHAR(50) = NULL,
            @TenDichVu NVARCHAR(500) = NULL,
            @DonGiaDichVu NUMERIC(18,2) = NULL,
            @IDDungDichCoDinh VARCHAR(50) = NULL,
            @DungDichCoDinh NVARCHAR(255) = NULL,
            @IDDonViGuiMau VARCHAR(50) = NULL,
            @TenDonViGuiMau NVARCHAR(255) = NULL;

        SET @HoTenBenhNhan = NULLIF(LTRIM(RTRIM(@HoTenBenhNhan)), N'');
        SET @MaBenhNhan = NULLIF(LTRIM(RTRIM(@MaBenhNhan)), '');
        SET @SoPhieu = NULLIF(LTRIM(RTRIM(@SoPhieu)), '');
        SET @ChiDinh = NULLIF(LTRIM(RTRIM(@ChiDinh)), N'');
        SET @DonViGuiMau = NULLIF(LTRIM(RTRIM(@DonViGuiMau)), N'');
        SET @BacSiChiDinh = NULLIF(LTRIM(RTRIM(@BacSiChiDinh)), N'');

        IF @HoTenBenhNhan IS NULL SET @ErrorMessage = N'Thiếu họ tên bệnh nhân.';
        ELSE IF @NamSinh IS NULL OR @NamSinh < 1900 OR @NamSinh > YEAR(GETDATE())
            SET @ErrorMessage = N'Năm sinh không hợp lệ.';
        ELSE IF @GioiTinh IS NULL SET @ErrorMessage = N'Giới tính không hợp lệ.';
        ELSE IF @MaBenhNhan IS NULL SET @ErrorMessage = N'Thiếu mã bệnh nhân/mã HSKH.';
        ELSE IF @SoPhieu IS NULL SET @ErrorMessage = N'Thiếu số phiếu.';
        ELSE IF @ChiDinh IS NULL SET @ErrorMessage = N'Thiếu chỉ định hoặc mã dịch vụ.';

        IF @ErrorMessage IS NULL
        BEGIN
            SELECT TOP (1)
                @IDDichVu = CONVERT(VARCHAR(50), dv.DVuCode),
                @TenDichVu = COALESCE(NULLIF(dv.TenDVu, N''), NULLIF(dv.TenDV_Short, N''), CONVERT(NVARCHAR(500), dv.DVuCode)),
                @DonGiaDichVu = COALESCE(gia.GiaDVu, dv.DonGia),
                @IDDungDichCoDinh = NULLIF(CONVERT(VARCHAR(50), dv.IDDDCoDinh), '')
            FROM dbo.GPB_DICHVU AS dv
            LEFT JOIN dbo.GPB_BANGGIADVU AS gia
                ON gia.DVuCode = dv.DVuCode
               AND gia.ApDung = 1
               AND @IDDoiTac IS NOT NULL
               AND gia.IDDoiTac = @IDDoiTac
            WHERE ISNULL(dv.Xoa, 0) = 0
              AND
              (
                    CONVERT(NVARCHAR(500), dv.DVuCode) = @ChiDinh
                 OR LTRIM(RTRIM(dv.TenDVu)) = @ChiDinh
                 OR LTRIM(RTRIM(dv.TenDV_Short)) = @ChiDinh
                 OR @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N' - %'
                 OR @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N':%'
              )
            ORDER BY
                CASE
                    WHEN CONVERT(NVARCHAR(500), dv.DVuCode) = @ChiDinh THEN 0
                    WHEN @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N' - %' THEN 1
                    WHEN @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N':%' THEN 1
                    WHEN LTRIM(RTRIM(dv.TenDVu)) = @ChiDinh THEN 2
                    ELSE 3
                END,
                CASE WHEN gia.GiaDVu IS NULL THEN 1 ELSE 0 END;

            IF @IDDichVu IS NULL
                SET @ErrorMessage = N'Không tìm thấy dịch vụ theo cột Chỉ định: ' + ISNULL(@ChiDinh, N'');
            ELSE IF @DonGiaDichVu IS NULL
                SET @ErrorMessage = N'Không tìm thấy đơn giá cho dịch vụ ' + @IDDichVu + N'.';
        END;

        IF @ErrorMessage IS NULL AND @IDDungDichCoDinh IS NOT NULL
        BEGIN
            SELECT TOP (1)
                @DungDichCoDinh = dd.TenDungDichCD
            FROM dbo.utb_DM_GPB_DungDichCD AS dd
            WHERE CONVERT(VARCHAR(50), dd.IDDungDichCD) = @IDDungDichCoDinh;
        END;

        IF @ErrorMessage IS NULL AND @DonViGuiMau IS NOT NULL
        BEGIN
            SELECT TOP (1)
                @IDDonViGuiMau = CONVERT(VARCHAR(50), dv.MaDonVi),
                @TenDonViGuiMau = dv.TenDonVi
            FROM dbo.GPB_DVGUIMAU AS dv
            WHERE ISNULL(dv.NgungSD, 0) = 0
              AND (@IDDoiTac IS NULL OR dv.IDDoiTac = @IDDoiTac)
              AND
              (
                    CONVERT(NVARCHAR(255), dv.MaDonVi) = @DonViGuiMau
                 OR LTRIM(RTRIM(dv.TenDonVi)) = @DonViGuiMau
              )
            ORDER BY CASE WHEN CONVERT(NVARCHAR(255), dv.MaDonVi) = @DonViGuiMau THEN 0 ELSE 1 END;

            IF @TenDonViGuiMau IS NULL SET @TenDonViGuiMau = @DonViGuiMau;
        END;

        IF @ErrorMessage IS NULL
           AND EXISTS
           (
               SELECT 1
               FROM dbo.GPB_DSYEUCAUDVU
               WHERE SoPhieu = @SoPhieu
                 AND MaBenhNhan = @MaBenhNhan
                 AND IDDichVu = @IDDichVu
           )
        BEGIN
            SET @ErrorMessage = N'Dòng dữ liệu này đã được import trước đó.';
        END;

        IF @ErrorMessage IS NULL
        BEGIN TRY
            INSERT INTO dbo.GPB_DSYEUCAUDVU
            (
                HoTenBenhNhan, NamSinh, GioiTinh, Para, MaBenhNhan,
                SoPhieu, MaVaoVien, DiaChi, DienThoai, CCCD,
                IDDonViGuiMau, TenDonViGuiMau,
                IDBacSiChiDinh, TenBacSiChiDinh,
                IDDichVu, TenDichVu, DonGiaDichVu, ChanDoanLamSang,
                SoLuongMau, MieuTaBenhPham,
                DungDichCoDinh, IDDungDichCoDinh,
                NgayLayMau, NgayGuiMau, NgayNhanMau, GhiChu, CDate, TrangThai
            )
            VALUES
            (
                @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para, @MaBenhNhan,
                @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
                @IDDonViGuiMau, @TenDonViGuiMau,
                NULL, @BacSiChiDinh,
                @IDDichVu, @TenDichVu, @DonGiaDichVu, @ChanDoanLamSang,
                CASE WHEN ISNULL(@SoLuongMau, 0) <= 0 THEN 1 ELSE @SoLuongMau END,
                @MieuTaBenhPham,
                @DungDichCoDinh, @IDDungDichCoDinh,
                @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, GETDATE(), 0
            );

            SET @NewID = CONVERT(INT, SCOPE_IDENTITY());
        END TRY
        BEGIN CATCH
            SET @ErrorMessage = ERROR_MESSAGE();
        END CATCH;

        INSERT INTO @Results
        (
            RowNo, SourceRowNumber, Success, ID, SoPhieu,
            IDDichVu, TenDichVu, DonGiaDichVu, ErrorMessage
        )
        VALUES
        (
            @RowNo, @SourceRowNumber,
            CASE WHEN @ErrorMessage IS NULL THEN 1 ELSE 0 END,
            @NewID, @SoPhieu, @IDDichVu, @TenDichVu, @DonGiaDichVu, @ErrorMessage
        );

        FETCH NEXT FROM import_cursor INTO
            @RowNo, @SourceRowNumber, @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para,
            @MaBenhNhan, @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
            @DonViGuiMau, @BacSiChiDinh, @ChiDinh, @ChanDoanLamSang,
            @SoLuongMau, @MieuTaBenhPham, @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, @TrangThai;
    END;

    CLOSE import_cursor;
    DEALLOCATE import_cursor;

    SELECT
        RowNo, SourceRowNumber, Success, ID, SoPhieu,
        IDDichVu, TenDichVu, DonGiaDichVu, ErrorMessage
    FROM @Results
    ORDER BY RowNo;
END;
GO


/* Cập nhật danh sách Chưa xác nhận theo ngày nhận mẫu */
IF OBJECT_ID(N'dbo.usp_GPB_GetDsChuaXacNhan', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.usp_GPB_GetDsChuaXacNhan AS BEGIN SET NOCOUNT ON; END');
GO

ALTER PROCEDURE dbo.usp_GPB_GetDsChuaXacNhan
    @tungay AS VARCHAR(10),
    @denngay AS VARCHAR(10),
    @loaiBN AS SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE;
    DECLARE @DenNgayDate DATE;

    SET @TuNgayDate = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    SET @DenNgayDate = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          yc.ID AS IDYeuCau
        , yc.HoTenBenhNhan AS hoten
        , yc.GioiTinh AS gioi
        , '' AS gioitinh
        , yc.NamSinh AS namsinh
        , YEAR(GETDATE()) - yc.NamSinh AS tuoi
        , CAST(N'' AS NVARCHAR(100)) AS Nghe
        , yc.SoPhieu AS sohs
        , yc.MaBenhNhan AS sobn
        , ISNULL(yc.MaVaoVien, '') AS sonhapvien
        , yc.IDDichVu AS dvucode
        , pl.IDLoai
        , COALESCE(ddv.TenDonVi, yc.TenDonViGuiMau, N'') AS tendonvi
        , ISNULL(yc.IDDonViGuiMau, '') AS madonvi
        , yc.NgayLayMau AS ngaylaymau
        , COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) AS ngaynhan
        , yc.ChanDoanLamSang AS chandoan
        , CAST('' AS VARCHAR(50)) AS ppmoid
        , CAST('' AS VARCHAR(50)) AS ptvid
        , CAST(0 AS BIT) AS bKetQua1
        , CAST(0 AS BIT) AS bKetQua2
        , ISNULL(yc.IDDonViGuiMau, '') AS IDDViGuiMau
        , CAST('' AS VARCHAR(50)) AS SoXanh
        , ISNULL(yc.IDBacSiChiDinh, '') AS idbscd
        , yc.TenBacSiChiDinh AS TenBacSiChiDinh
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS tendvu
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS sotien
        , CAST('' AS NVARCHAR(10)) AS KQ
        , yc.DiaChi AS diachi
        , CAST('' AS VARCHAR(50)) AS SoTieuBan
        , CAST(1 AS INT) AS LanMo
        , yc.MieuTaBenhPham AS chatbp
        , yc.DienThoai
        , ISNULL(yc.SoLuongMau, 1) AS SoluongBP
        , yc.NgayLayMau AS NgGioCoDinh
        , ISNULL(yc.IDDungDichCoDinh, '') AS IDdungdichcd
        , yc.CDate AS ngaytao
        , CAST(NULL AS DATETIME) AS NgayTraKQ
        , yc.Para AS para
        , COALESCE(yc.NgayGuiMau, yc.CDate) AS NgayChiDInh
        , CAST(1 AS INT) AS DoiTuong
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS DonGia
        , ISNULL(ddv.IDDoiTac, 100) AS IDDoiTac
        , ISNULL(yc.SoLuongMau, 1) AS SlgMau
        , CAST(0 AS INT) AS IDNhanVienSale
        , CAST(0 AS INT) AS TyleCK
        , CAST(N'' AS NVARCHAR(500)) AS DienGiaiPPMo
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS TenDVu
        , COALESCE(dv.TenDV_Short, yc.TenDichVu) AS TenDV_Short
        , dt.FullName AS TenDoiTac
        , CAST('' AS VARCHAR(200)) AS IDMarker
        , CAST(0 AS INT) AS ChonFile
        , CAST(0 AS BIT) AS isScanedFile
        , CAST(0 AS INT) AS SlgLo
        , CAST(0 AS INT) AS IDMoTang
        , yc.GhiChu AS SNote
    FROM dbo.GPB_DSYEUCAUDVU AS yc
    LEFT JOIN dbo.GPB_DICHVU AS dv
        ON CONVERT(VARCHAR(50), dv.DVuCode) = yc.IDDichVu
    LEFT JOIN dbo.GPB_PHANLOAIDVU AS pl
        ON dv.DVuCode = pl.DVuCode
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv
        ON CONVERT(VARCHAR(50), ddv.MaDonVi) = yc.IDDonViGuiMau
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON ddv.IDDoiTac = dt.IDDoiTac
    WHERE yc.TrangThai = 0
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) >= @TuNgayDate
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) < DATEADD(DAY, 1, @DenNgayDate)
    ORDER BY COALESCE(dt.FullName, N''), yc.CDate, yc.ID;
END
GO

