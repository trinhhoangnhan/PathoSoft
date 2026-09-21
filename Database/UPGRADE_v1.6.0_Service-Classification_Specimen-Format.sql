USE [GPB_PathoSoft]
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/*
    PathoSoft v1.6.0
    - TrangThai HIS: Đang sử dụng = 0, Ngưng = 1.
    - Đồng bộ thay thế dữ liệu HIS cũ bằng snapshot mới.
    - GPB_DICHVU.IDLoaiDVu là nguồn phân loại duy nhất.
    - GPB_LOAI lưu FormatSTB/LengSTB/TableKetQua theo sotb.xlsx.
    - GPB_SOMAX lưu một bộ đếm cho mỗi loại số.
    Có thể chạy lại. Phải sao lưu database trước khi chạy.
*/
BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChucDanhHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChucDanhHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChucVuHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChucVuHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'ChungChiHanhNgheHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD ChungChiHanhNgheHIS NVARCHAR(250) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD TrangThaiHIS NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.utb_DM_BacSi_BV', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.utb_DM_BacSi_BV ADD NgayDongBoHIS DATETIME NULL;

    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD TrangThaiHIS NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DVGUIMAU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DVGUIMAU ADD NgayDongBoHIS DATETIME NULL;

    IF COL_LENGTH('dbo.GPB_DICHVU', 'TrangThaiHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD TrangThaiHIS NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_DICHVU', 'NgayDongBoHIS') IS NULL
        ALTER TABLE dbo.GPB_DICHVU ADD NgayDongBoHIS DATETIME NULL;

    ALTER TABLE dbo.GPB_LOAI ALTER COLUMN TenLoai NVARCHAR(100) NULL;
    ALTER TABLE dbo.GPB_LOAI ALTER COLUMN GhiChu NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.GPB_LOAI', 'FormatSTB') IS NULL
        ALTER TABLE dbo.GPB_LOAI ADD FormatSTB VARCHAR(100) NULL;
    IF COL_LENGTH('dbo.GPB_LOAI', 'TableKetQua') IS NULL
        ALTER TABLE dbo.GPB_LOAI ADD TableKetQua VARCHAR(128) NULL;

    /* Chuyển dữ liệu phân loại cũ sang cột chính trước khi bỏ table cũ. */
    IF OBJECT_ID('dbo.GPB_PHANLOAIDVU', 'U') IS NOT NULL
        UPDATE d
        SET d.IDLoaiDVu = COALESCE(d.IDLoaiDVu, p.IDLoai)
        FROM dbo.GPB_DICHVU d
        INNER JOIN dbo.GPB_PHANLOAIDVU p ON p.dvucode = d.DVuCode;

    MERGE dbo.GPB_LOAI AS target
    USING (VALUES
        (4,  N'Giải phẩu bệnh', N'GPB thường quy',            'HE',   0, 5, 'YYHE00000',  'GPB_KETQUAGPB'),
        (5,  N'PAP',            N'PAP',                       'P',    0, 5, 'YYP00000',   'GPB_KQBENHPAP'),
        (6,  N'FNA',            N'Tế bào',                    'CY',   0, 5, 'YYCY00000',  'GPB_KETQUAGPB'),
        (7,  N'Hóa mô',         N'Hoá mô miễn dịch',          'IHC',  0, 5, 'YYIHC0000', 'GPB_KETQUAGPB'),
        (8,  N'Nhuộm Đặt Biệt', N'các PP nhuộm đặt biệt',     'SS',   0, 5, 'YYSS0000',  'GPB_KETQUAGPB'),
        (9,  N'Nghiên cứu',     N'mã số nghiên cứu',          'RS',   0, 4, 'YYRS0000',  'GPB_KETQUAGPB'),
        (10, N'Chỉ làm Lam',    N'làm lam ngoài',             'L',    0, 5, 'YYL00000',  'GPB_KQBENHPAP'),
        (11, N'mã khách hàng',  NULL,                         'DX',   0, 4, 'YYDX00000', NULL),
        (12, N'HPV Test',       NULL,                         'HPV',  0, 4, 'YYHPV0000', 'GPB_KQ_TEST_HPV'),
        (13, N'PCR',            N'PCR GBS, CT/NG, STD 13 tác nhân', 'PCR', 0, 5, 'YYPCR00000','GPB_KQ_TEST_HPV'),
        (14, N'CTNG',           N'CTNG',                      'CTNG', 0, 4, 'YYCTNG0000','GPB_KQ_TEST_HPV'),
        (15, N'GBS',            N'GBS',                       'GBS',  0, 4, 'YYGBS0000', 'GPB_KQ_TEST_HPV'),
        (16, N'STD',            N'STD',                       'STD',  0, 4, 'YYSTD0000', 'GPB_KQ_TEST_HPV'),
        (99, N'Test',           N'Test',                      'T',    0, 5, 'YYTE00000', NULL)
    ) AS source(IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB, FormatSTB, TableKetQua)
    ON target.IDLoai = source.IDLoai
    WHEN MATCHED THEN UPDATE SET
        TenLoai = source.TenLoai, GhiChu = source.GhiChu, MaSo = source.MaSo,
        TrangThai = source.TrangThai, LengSTB = source.LengSTB,
        FormatSTB = source.FormatSTB, TableKetQua = source.TableKetQua
    WHEN NOT MATCHED THEN INSERT
        (IDLoai, TenLoai, GhiChu, MaSo, TrangThai, LengSTB, FormatSTB, TableKetQua)
    VALUES
        (source.IDLoai, source.TenLoai, source.GhiChu, source.MaSo, source.TrangThai,
         source.LengSTB, source.FormatSTB, source.TableKetQua);

    INSERT dbo.GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
    SELECT CONVERT(SMALLINT, l.IDLoai), CONVERT(SMALLINT, RIGHT(YEAR(GETDATE()), 2)), 0, 0, l.TenLoai
    FROM dbo.GPB_LOAI l
    WHERE ISNULL(l.TrangThai, 0) = 0
      AND NOT EXISTS (SELECT 1 FROM dbo.GPB_SOMAX s WHERE s.LoaiSo = l.IDLoai);

    IF OBJECT_ID('dbo.GPB_PHANLOAIDVU', 'U') IS NOT NULL
        DROP TABLE dbo.GPB_PHANLOAIDVU;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

/* View tương thích cho các báo cáo cũ; dữ liệu thật chỉ nằm ở GPB_DICHVU.IDLoaiDVu. */
CREATE OR ALTER VIEW dbo.GPB_PHANLOAIDVU
AS
    SELECT DVuCode AS dvucode, IDLoaiDVu AS IDLoai,
           CONVERT(SMALLINT, ISNULL(Xoa, 0)) AS TrangThai
    FROM dbo.GPB_DICHVU;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertBacSi
    @MaBacSi VARCHAR(100), @HoTen NVARCHAR(500) = NULL,
    @MaKhoa VARCHAR(100) = NULL, @TenKhoa NVARCHAR(500) = NULL,
    @MaNhanVien VARCHAR(100) = NULL, @TrangThai NVARCHAR(100) = NULL,
    @ChucDanh NVARCHAR(250) = NULL, @ChucVu NVARCHAR(250) = NULL,
    @ChungChiHanhNghe NVARCHAR(250) = NULL, @TinhTrang INT,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET @WasInserted = 0;
    IF EXISTS (SELECT 1 FROM dbo.utb_DM_BacSi_BV WHERE MaBSi = @MaBacSi)
        UPDATE dbo.utb_DM_BacSi_BV SET TenBacSi = ISNULL(NULLIF(@HoTen, N''), TenBacSi),
            TinhTrang = @TinhTrang, MaKhoa = @MaKhoa, TenKhoa = @TenKhoa,
            MaNhanVien = @MaNhanVien, TrangThaiHIS = @TrangThai,
            ChucDanhHIS = @ChucDanh, ChucVuHIS = @ChucVu,
            ChungChiHanhNgheHIS = @ChungChiHanhNghe, NgayDongBoHIS = GETDATE()
        WHERE MaBSi = @MaBacSi;
    ELSE
    BEGIN
        INSERT dbo.utb_DM_BacSi_BV
            (MaBSi, TenBacSi, TinhTrang, MaKhoa, TenKhoa, MaNhanVien, TrangThaiHIS,
             ChucDanhHIS, ChucVuHIS, ChungChiHanhNgheHIS, NgayDongBoHIS)
        VALUES (@MaBacSi, ISNULL(@HoTen, N''), @TinhTrang, @MaKhoa, @TenKhoa,
                @MaNhanVien, @TrangThai, @ChucDanh, @ChucVu, @ChungChiHanhNghe, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertKhoaPhong
    @MaKhoaPhong VARCHAR(100), @TenKhoaPhong NVARCHAR(500) = NULL,
    @MaKhoaCha VARCHAR(100) = NULL, @Loai NVARCHAR(100) = NULL,
    @TrangThai NVARCHAR(100) = NULL, @NgayCapNhat DATETIME = NULL,
    @TinhTrang INT, @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET @WasInserted = 0;
    IF EXISTS (SELECT 1 FROM dbo.GPB_DVGUIMAU WHERE MaDonVi = @MaKhoaPhong)
        UPDATE dbo.GPB_DVGUIMAU SET TenDonVi = ISNULL(NULLIF(@TenKhoaPhong, N''), TenDonVi),
            LoaiDV = 102, NgungSD = @TinhTrang, IDDoiTac = 100, MaKhoaCha = @MaKhoaCha,
            LoaiHIS = @Loai, TrangThaiHIS = @TrangThai, NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE() WHERE MaDonVi = @MaKhoaPhong;
    ELSE
    BEGIN
        INSERT dbo.GPB_DVGUIMAU
            (MaDonVi, TenDonVi, LoaiDV, NgungSD, IDDoiTac, MaKhoaCha,
             LoaiHIS, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES (@MaKhoaPhong, ISNULL(@TenKhoaPhong, N''), 102, @TinhTrang, 100,
                @MaKhoaCha, @Loai, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_HIS_UpsertDichVu
    @MaDichVu VARCHAR(100), @TenDichVu NVARCHAR(1000) = NULL,
    @MaNhomDichVu VARCHAR(100) = NULL, @TenNhomDichVu NVARCHAR(500) = NULL,
    @DonViTinh NVARCHAR(100) = NULL, @TrangThai NVARCHAR(100) = NULL,
    @NgayCapNhat DATETIME = NULL, @TinhTrang INT,
    @IDLoaiDVuLocal INT = NULL, @IDDDCoDinhLocal INT = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET @WasInserted = 0;
    IF EXISTS (SELECT 1 FROM dbo.GPB_DICHVU WHERE DVuCode = @MaDichVu)
        UPDATE dbo.GPB_DICHVU SET TenDVu = ISNULL(NULLIF(@TenDichVu, N''), TenDVu),
            Xoa = @TinhTrang, IDLoaiDVu = COALESCE(@IDLoaiDVuLocal, IDLoaiDVu),
            IDDDCoDinh = COALESCE(@IDDDCoDinhLocal, IDDDCoDinh),
            MaNhomDichVu = @MaNhomDichVu, TenNhomDichVu = @TenNhomDichVu,
            DonViTinh = @DonViTinh, TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat, NgayDongBoHIS = GETDATE()
        WHERE DVuCode = @MaDichVu;
    ELSE
    BEGIN
        INSERT dbo.GPB_DICHVU
            (DVuCode, TenDVu, DonGia, Xoa, IDDDCoDinh, IDLoaiDVu, CDate, TenDV_Short,
             MaNhomDichVu, TenNhomDichVu, DonViTinh, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES (@MaDichVu, ISNULL(@TenDichVu, N''), 0, @TinhTrang, @IDDDCoDinhLocal,
                @IDLoaiDVuLocal, GETDATE(), @TenDichVu, @MaNhomDichVu, @TenNhomDichVu,
                @DonViTinh, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_BangGiaDVu WHERE DVuCode = @MaDichVu AND IDDoiTac = 100)
        INSERT dbo.GPB_BangGiaDVu (DVuCode, IDDoiTac, GiaDVu, BatDau, KetThuc, ApDung, GhiChu)
        VALUES (@MaDichVu, 100, 0, GETDATE(), NULL, 1, N'Tự động tạo khi đồng bộ danh mục HIS');
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetSoMax
    @LoaiSo INT, @Nam INT, @Thang INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WHERE LoaiSo = @LoaiSo AND Nam <> @Nam)
        UPDATE dbo.GPB_SOMAX SET Nam = @Nam, Thang = @Thang, SoMax = 0 WHERE LoaiSo = @LoaiSo;
    SELECT s.LoaiSo, s.Nam, s.Thang, s.SoMax, l.MaSo AS KyHieu,
           l.LengSTB, l.FormatSTB, l.TableKetQua
    FROM dbo.GPB_SOMAX s INNER JOIN dbo.GPB_LOAI l ON l.IDLoai = s.LoaiSo
    WHERE s.LoaiSo = @LoaiSo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_UpdateSoMax
    @LoaiSo INT, @Nam INT, @Thang INT, @SoMax BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WHERE LoaiSo = @LoaiSo)
        UPDATE dbo.GPB_SOMAX SET Nam = @Nam, Thang = @Thang, SoMax = @SoMax WHERE LoaiSo = @LoaiSo;
    ELSE
        INSERT dbo.GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
        SELECT @LoaiSo, @Nam, @Thang, @SoMax, TenLoai FROM dbo.GPB_LOAI WHERE IDLoai = @LoaiSo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDanhSachSoTiepTheo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.LoaiSo, COALESCE(l.TenLoai, s.TenLoaiSo) AS TenLoaiSo,
           s.SoMax, s.SoMax + 1 AS SoTiepTheo, s.Nam, s.Thang,
           l.FormatSTB, l.LengSTB
    FROM dbo.GPB_SOMAX s LEFT JOIN dbo.GPB_LOAI l ON l.IDLoai = s.LoaiSo
    WHERE ISNULL(l.TrangThai, 0) = 0
    ORDER BY s.LoaiSo;
END
GO

/* Đăng ký ba menu mới để cơ chế phân quyền không tự ẩn chúng. */
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @GroupID INT, @SourceFunctionID INT;
    SELECT @GroupID = g.GroupID
    FROM dbo.GPB_PQ_Group g
    INNER JOIN dbo.GPB_PQ_Page p ON p.PageID = g.PageID
    INNER JOIN dbo.GPB_PQ_Category c ON c.CategoryID = p.CategoryID
    WHERE c.CategoryCode = N'CatQLKetQua'
      AND p.PageCode = N'PageNhapKQ'
      AND g.GroupCode = N'groupTienIch';

    SELECT TOP (1) @SourceFunctionID = FunctionID
    FROM dbo.GPB_PQ_Function
    WHERE FunctionCode = N'barButtonItem4' AND IsActive = 1
    ORDER BY FunctionID;

    IF @GroupID IS NOT NULL
    BEGIN
        DECLARE @Menus TABLE
        (
            FunctionCode NVARCHAR(100), FunctionName NVARCHAR(255),
            FormName NVARCHAR(255), HandlerName NVARCHAR(255), DisplayOrder INT
        );
        INSERT @Menus VALUES
            (N'barLoaiDichVu', N'Loại dịch vụ / Format STB', N'frmLoaiDichVu', N'barLoaiDichVu_ItemClick', 20),
            (N'barPhanLoaiDichVu', N'Phân loại dịch vụ', N'frmPhanLoaiDichVu', N'barPhanLoaiDichVu_ItemClick', 21),
            (N'barSoMax', N'Số tiêu bản tối đa', N'frmSoMax', N'barSoMax_ItemClick', 22);

        DECLARE @Code NVARCHAR(100), @Name NVARCHAR(255), @Form NVARCHAR(255),
                @Handler NVARCHAR(255), @Order INT, @FunctionID INT;
        DECLARE menu_cursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT FunctionCode, FunctionName, FormName, HandlerName, DisplayOrder FROM @Menus;
        OPEN menu_cursor;
        FETCH NEXT FROM menu_cursor INTO @Code, @Name, @Form, @Handler, @Order;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            SELECT @FunctionID = FunctionID FROM dbo.GPB_PQ_Function
            WHERE GroupID = @GroupID AND FunctionCode = @Code;
            IF @FunctionID IS NULL
            BEGIN
                INSERT dbo.GPB_PQ_Function
                    (GroupID, FunctionCode, FunctionName, FormName, ControlName,
                     NamespaceName, AssemblyName, HandlerName, IsVisibleOnMenu,
                     DisplayOrder, IsActive, CreatedDate, CreatedBy)
                VALUES (@GroupID, @Code, @Name, @Form, @Code, N'PathoSoft', N'PathoSoft',
                        @Handler, 1, @Order, 1, GETDATE(), N'PathoSoft_v1.6.0');
                SET @FunctionID = CONVERT(INT, SCOPE_IDENTITY());
            END
            ELSE
                UPDATE dbo.GPB_PQ_Function SET FunctionName = @Name, FormName = @Form,
                    ControlName = @Code, HandlerName = @Handler, IsVisibleOnMenu = 1,
                    DisplayOrder = @Order, IsActive = 1, UpdatedDate = GETDATE(),
                    UpdatedBy = N'PathoSoft_v1.6.0' WHERE FunctionID = @FunctionID;

            IF @SourceFunctionID IS NOT NULL
                INSERT dbo.GPB_PQ_UserFunctionPermission
                    (UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy)
                SELECT p.UserID, @FunctionID, p.IsAllowView, GETDATE(), N'PathoSoft_v1.6.0'
                FROM dbo.GPB_PQ_UserFunctionPermission p
                WHERE p.FunctionID = @SourceFunctionID
                  AND NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_UserFunctionPermission x
                                  WHERE x.UserID = p.UserID AND x.FunctionID = @FunctionID);

            SET @FunctionID = NULL;
            FETCH NEXT FROM menu_cursor INTO @Code, @Name, @Form, @Handler, @Order;
        END
        CLOSE menu_cursor; DEALLOCATE menu_cursor;
    END
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('local', 'menu_cursor') >= 0
        CLOSE menu_cursor;
    IF CURSOR_STATUS('local', 'menu_cursor') > -3
        DEALLOCATE menu_cursor;
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO
