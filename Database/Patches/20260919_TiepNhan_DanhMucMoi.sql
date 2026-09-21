/*
    PathoSoft - Nâng cấp màn hình tiếp nhận
    SQL Server 2017

    Thứ tự chạy:
      1. Tạo hai bảng danh mục.
      2. Bổ sung cột cho GPB_NHANMAU.
      3. Bổ sung giá trị mặc định duy nhất cho từng danh mục.
      4. Tạo SP danh mục, đồng bộ nhân viên và cập nhật các SP nhận mẫu.
*/

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.GPB_DM_NOITHUCHIEN', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_DM_NOITHUCHIEN
        (
            IDNoiThucHien INT IDENTITY(1,1) NOT NULL,
            MaNoiThucHien VARCHAR(30) NOT NULL,
            TenNoiThucHien NVARCHAR(250) NOT NULL,
            TrangThai SMALLINT NOT NULL
                CONSTRAINT DF_GPB_DM_NOITHUCHIEN_TrangThai DEFAULT (0),
            MacDinh BIT NOT NULL
                CONSTRAINT DF_GPB_DM_NOITHUCHIEN_MacDinh DEFAULT (0),
            NgayTao DATETIME NOT NULL
                CONSTRAINT DF_GPB_DM_NOITHUCHIEN_NgayTao DEFAULT (GETDATE()),
            NgayCapNhat DATETIME NULL,
            CONSTRAINT PK_GPB_DM_NOITHUCHIEN PRIMARY KEY (IDNoiThucHien),
            CONSTRAINT UQ_GPB_DM_NOITHUCHIEN_Ma UNIQUE (MaNoiThucHien),
            CONSTRAINT CK_GPB_DM_NOITHUCHIEN_TrangThai CHECK (TrangThai IN (0, 1)),
            CONSTRAINT CK_GPB_DM_NOITHUCHIEN_MacDinhTrangThai
                CHECK (MacDinh = 0 OR TrangThai = 0)
        );
    END;

    IF OBJECT_ID(N'dbo.GPB_DM_KICHTHUOCMAU', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_DM_KICHTHUOCMAU
        (
            IDKichThuocMau INT IDENTITY(1,1) NOT NULL,
            MaKichThuocMau VARCHAR(30) NOT NULL,
            TenKichThuocMau NVARCHAR(250) NOT NULL,
            TrangThai SMALLINT NOT NULL
                CONSTRAINT DF_GPB_DM_KICHTHUOCMAU_TrangThai DEFAULT (0),
            MacDinh BIT NOT NULL
                CONSTRAINT DF_GPB_DM_KICHTHUOCMAU_MacDinh DEFAULT (0),
            NgayTao DATETIME NOT NULL
                CONSTRAINT DF_GPB_DM_KICHTHUOCMAU_NgayTao DEFAULT (GETDATE()),
            NgayCapNhat DATETIME NULL,
            CONSTRAINT PK_GPB_DM_KICHTHUOCMAU PRIMARY KEY (IDKichThuocMau),
            CONSTRAINT UQ_GPB_DM_KICHTHUOCMAU_Ma UNIQUE (MaKichThuocMau),
            CONSTRAINT CK_GPB_DM_KICHTHUOCMAU_TrangThai CHECK (TrangThai IN (0, 1)),
            CONSTRAINT CK_GPB_DM_KICHTHUOCMAU_MacDinhTrangThai
                CHECK (MacDinh = 0 OR TrangThai = 0)
        );
    END;

    IF COL_LENGTH(N'dbo.GPB_DM_NOITHUCHIEN', N'MacDinh') IS NULL
        ALTER TABLE dbo.GPB_DM_NOITHUCHIEN
        ADD MacDinh BIT NOT NULL
            CONSTRAINT DF_GPB_DM_NOITHUCHIEN_MacDinh DEFAULT (0) WITH VALUES;

    IF COL_LENGTH(N'dbo.GPB_DM_KICHTHUOCMAU', N'MacDinh') IS NULL
        ALTER TABLE dbo.GPB_DM_KICHTHUOCMAU
        ADD MacDinh BIT NOT NULL
            CONSTRAINT DF_GPB_DM_KICHTHUOCMAU_MacDinh DEFAULT (0) WITH VALUES;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.GPB_DM_NOITHUCHIEN')
          AND name = N'CK_GPB_DM_NOITHUCHIEN_MacDinhTrangThai'
    )
        ALTER TABLE dbo.GPB_DM_NOITHUCHIEN WITH CHECK
        ADD CONSTRAINT CK_GPB_DM_NOITHUCHIEN_MacDinhTrangThai
            CHECK (MacDinh = 0 OR TrangThai = 0);

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.GPB_DM_KICHTHUOCMAU')
          AND name = N'CK_GPB_DM_KICHTHUOCMAU_MacDinhTrangThai'
    )
        ALTER TABLE dbo.GPB_DM_KICHTHUOCMAU WITH CHECK
        ADD CONSTRAINT CK_GPB_DM_KICHTHUOCMAU_MacDinhTrangThai
            CHECK (MacDinh = 0 OR TrangThai = 0);

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.GPB_DM_NOITHUCHIEN')
          AND name = N'UX_GPB_DM_NOITHUCHIEN_MacDinh'
    )
        CREATE UNIQUE INDEX UX_GPB_DM_NOITHUCHIEN_MacDinh
            ON dbo.GPB_DM_NOITHUCHIEN(MacDinh)
            WHERE MacDinh = 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.GPB_DM_KICHTHUOCMAU')
          AND name = N'UX_GPB_DM_KICHTHUOCMAU_MacDinh'
    )
        CREATE UNIQUE INDEX UX_GPB_DM_KICHTHUOCMAU_MacDinh
            ON dbo.GPB_DM_KICHTHUOCMAU(MacDinh)
            WHERE MacDinh = 1;

    IF COL_LENGTH(N'dbo.GPB_NHANMAU', N'IDNoiThucHien') IS NULL
        ALTER TABLE dbo.GPB_NHANMAU ADD IDNoiThucHien INT NULL;

    IF COL_LENGTH(N'dbo.GPB_NHANMAU', N'IDKichThuocMau') IS NULL
        ALTER TABLE dbo.GPB_NHANMAU ADD IDKichThuocMau INT NULL;

    IF COL_LENGTH(N'dbo.GPB_NHANMAU', N'NguoiNhan') IS NULL
        ALTER TABLE dbo.GPB_NHANMAU ADD NguoiNhan NVARCHAR(500) NULL;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = N'FK_GPB_NHANMAU_NOITHUCHIEN'
    )
    BEGIN
        ALTER TABLE dbo.GPB_NHANMAU WITH CHECK
        ADD CONSTRAINT FK_GPB_NHANMAU_NOITHUCHIEN
            FOREIGN KEY (IDNoiThucHien)
            REFERENCES dbo.GPB_DM_NOITHUCHIEN(IDNoiThucHien);
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = N'FK_GPB_NHANMAU_KICHTHUOCMAU'
    )
    BEGIN
        ALTER TABLE dbo.GPB_NHANMAU WITH CHECK
        ADD CONSTRAINT FK_GPB_NHANMAU_KICHTHUOCMAU
            FOREIGN KEY (IDKichThuocMau)
            REFERENCES dbo.GPB_DM_KICHTHUOCMAU(IDKichThuocMau);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_NOITHUCHIEN_Get
    @BaoGomNgung BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IDNoiThucHien,
        MaNoiThucHien,
        TenNoiThucHien,
        TrangThai,
        MacDinh,
        IDNoiThucHien AS ID,
        MaNoiThucHien AS Ma,
        TenNoiThucHien AS Ten,
        CASE WHEN TrangThai = 0 THEN N'Đang sử dụng' ELSE N'Ngưng' END AS TenTrangThai
    FROM dbo.GPB_DM_NOITHUCHIEN
    WHERE @BaoGomNgung = 1 OR TrangThai = 0
    ORDER BY TrangThai, MacDinh DESC, TenNoiThucHien;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_NOITHUCHIEN_Save
    @ID INT = 0,
    @Ma VARCHAR(30),
    @Ten NVARCHAR(250),
    @TrangThai SMALLINT = 0,
    @MacDinh BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SET @Ma = LTRIM(RTRIM(ISNULL(@Ma, '')));
    SET @Ten = LTRIM(RTRIM(ISNULL(@Ten, N'')));

    IF @Ma = '' OR @Ten = N''
        THROW 51001, N'Mã và tên nơi thực hiện không được để trống.', 1;

    IF @TrangThai NOT IN (0, 1)
        THROW 51002, N'Trạng thái nơi thực hiện không hợp lệ.', 1;

    IF @MacDinh = 1 AND @TrangThai <> 0
        THROW 51005, N'Nơi thực hiện mặc định phải đang sử dụng.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.GPB_DM_NOITHUCHIEN
        WHERE MaNoiThucHien = @Ma
          AND IDNoiThucHien <> @ID
    )
        THROW 51003, N'Mã nơi thực hiện đã tồn tại.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @MacDinh = 1
            UPDATE dbo.GPB_DM_NOITHUCHIEN
            SET MacDinh = 0,
                NgayCapNhat = GETDATE()
            WHERE MacDinh = 1
              AND IDNoiThucHien <> ISNULL(@ID, 0);

        IF ISNULL(@ID, 0) = 0
        BEGIN
            INSERT dbo.GPB_DM_NOITHUCHIEN
                (MaNoiThucHien, TenNoiThucHien, TrangThai, MacDinh)
            VALUES
                (@Ma, @Ten, @TrangThai, @MacDinh);

            SET @ID = CONVERT(INT, SCOPE_IDENTITY());
        END
        ELSE
        BEGIN
            UPDATE dbo.GPB_DM_NOITHUCHIEN
            SET MaNoiThucHien = @Ma,
                TenNoiThucHien = @Ten,
                TrangThai = @TrangThai,
                MacDinh = @MacDinh,
                NgayCapNhat = GETDATE()
            WHERE IDNoiThucHien = @ID;

            IF @@ROWCOUNT = 0
                THROW 51004, N'Không tìm thấy nơi thực hiện cần cập nhật.', 1;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;

    SELECT @ID AS ID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_NOITHUCHIEN_Delete
    @ID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_DM_NOITHUCHIEN
    SET TrangThai = 1,
        MacDinh = 0,
        NgayCapNhat = GETDATE()
    WHERE IDNoiThucHien = @ID;

    SELECT CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END AS Success;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_KICHTHUOCMAU_Get
    @BaoGomNgung BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IDKichThuocMau,
        MaKichThuocMau,
        TenKichThuocMau,
        TrangThai,
        MacDinh,
        IDKichThuocMau AS ID,
        MaKichThuocMau AS Ma,
        TenKichThuocMau AS Ten,
        CASE WHEN TrangThai = 0 THEN N'Đang sử dụng' ELSE N'Ngưng' END AS TenTrangThai
    FROM dbo.GPB_DM_KICHTHUOCMAU
    WHERE @BaoGomNgung = 1 OR TrangThai = 0
    ORDER BY TrangThai, MacDinh DESC, TenKichThuocMau;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_KICHTHUOCMAU_Save
    @ID INT = 0,
    @Ma VARCHAR(30),
    @Ten NVARCHAR(250),
    @TrangThai SMALLINT = 0,
    @MacDinh BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SET @Ma = LTRIM(RTRIM(ISNULL(@Ma, '')));
    SET @Ten = LTRIM(RTRIM(ISNULL(@Ten, N'')));

    IF @Ma = '' OR @Ten = N''
        THROW 51011, N'Mã và tên kích thước mẫu không được để trống.', 1;

    IF @TrangThai NOT IN (0, 1)
        THROW 51012, N'Trạng thái kích thước mẫu không hợp lệ.', 1;

    IF @MacDinh = 1 AND @TrangThai <> 0
        THROW 51015, N'Kích thước mẫu mặc định phải đang sử dụng.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.GPB_DM_KICHTHUOCMAU
        WHERE MaKichThuocMau = @Ma
          AND IDKichThuocMau <> @ID
    )
        THROW 51013, N'Mã kích thước mẫu đã tồn tại.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @MacDinh = 1
            UPDATE dbo.GPB_DM_KICHTHUOCMAU
            SET MacDinh = 0,
                NgayCapNhat = GETDATE()
            WHERE MacDinh = 1
              AND IDKichThuocMau <> ISNULL(@ID, 0);

        IF ISNULL(@ID, 0) = 0
        BEGIN
            INSERT dbo.GPB_DM_KICHTHUOCMAU
                (MaKichThuocMau, TenKichThuocMau, TrangThai, MacDinh)
            VALUES
                (@Ma, @Ten, @TrangThai, @MacDinh);

            SET @ID = CONVERT(INT, SCOPE_IDENTITY());
        END
        ELSE
        BEGIN
            UPDATE dbo.GPB_DM_KICHTHUOCMAU
            SET MaKichThuocMau = @Ma,
                TenKichThuocMau = @Ten,
                TrangThai = @TrangThai,
                MacDinh = @MacDinh,
                NgayCapNhat = GETDATE()
            WHERE IDKichThuocMau = @ID;

            IF @@ROWCOUNT = 0
                THROW 51014, N'Không tìm thấy kích thước mẫu cần cập nhật.', 1;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;

    SELECT @ID AS ID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_KICHTHUOCMAU_Delete
    @ID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_DM_KICHTHUOCMAU
    SET TrangThai = 1,
        MacDinh = 0,
        NgayCapNhat = GETDATE()
    WHERE IDKichThuocMau = @ID;

    SELECT CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END AS Success;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_NHANVIEN_GetDangSuDung
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MaNhanVien, HoTen
    FROM dbo.GPB_DM_NHANVIEN
    WHERE ISNULL(KhongDung, 0) = 0
    ORDER BY HoTen, MaNhanVien;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_DM_NHANVIEN_UpsertTuHIS
    @MaNhanVien NVARCHAR(10),
    @HoTen NVARCHAR(80),
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @MaNhanVien = LTRIM(RTRIM(ISNULL(@MaNhanVien, N'')));
    SET @HoTen = LTRIM(RTRIM(ISNULL(@HoTen, N'')));

    IF @MaNhanVien = N'' OR @HoTen = N''
        THROW 51031, N'Mã nhân viên và họ tên từ HIS không được để trống.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.GPB_DM_NHANVIEN WITH (UPDLOCK, HOLDLOCK)
        WHERE MaNhanVien = @MaNhanVien
    )
    BEGIN
        UPDATE dbo.GPB_DM_NHANVIEN
        SET HoTen = @HoTen,
            KhongDung = 0
        WHERE MaNhanVien = @MaNhanVien;

        SET @WasInserted = 0;
    END
    ELSE
    BEGIN
        INSERT dbo.GPB_DM_NHANVIEN (MaNhanVien, HoTen, KhongDung)
        VALUES (@MaNhanVien, @HoTen, 0);

        SET @WasInserted = 1;
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_InsertDaXacNhan
 @IDChiTietChiDinh BIGINT = NULL
,@SoHS VARCHAR(20)
,@SoBN VARCHAR(20)
,@SoNhapVien VARCHAR(20)
,@LoaiBN INT
,@HoTen NVARCHAR(150)
,@NamSinh INT
,@GioiTinh BIT
,@NgayLayMau VARCHAR(30)
,@NgayNhan VARCHAR(30)
,@ChuanDoan NVARCHAR(900)
,@DViChiDinh NVARCHAR(20)
,@PTVien NVARCHAR(50)
,@DVuCode VARCHAR(30)
,@DViThucHien NVARCHAR(30)
,@BSiChiDinh INT
,@Nghe NVARCHAR(50)
,@IDDViGuiMau NVARCHAR(20)
,@ThanhTien INT = 0
,@DiaChi NVARCHAR(850) = N''
,@SoTieuBan VARCHAR(20)
,@Tuoi INT = 0
,@ChatBP NVARCHAR(1050) = N''
,@DienThoai VARCHAR(22) = ''
,@NgayGioCDMau VARCHAR(50) = ''
,@SlgMau INT = 0
,@DDCoDinhMau INT = 0
,@Slg INT = 0
,@NgayDongTien VARCHAR(30)
,@NgayChiDinh VARCHAR(30)
,@PPMo VARCHAR(50) = ''
,@Para VARCHAR(10) = ''
,@DoiTuong INT = 0
,@DonGia INT = 0
,@DoiTac INT = 0
,@Ver VARCHAR(550) = ''
,@IDNhanVienSale INT = 0
,@TyleCK INT = 0
,@DienGiaiPPMo NVARCHAR(500) = N''
,@ListMarker VARCHAR(500) = ''
,@SlgLo INT = 0
,@IDMoTang INT = 0
,@IDNoiThucHien INT = 0
,@IDKichThuocMau INT = 0
,@NguoiNhan NVARCHAR(500) = N''
AS
BEGIN
    SET NOCOUNT ON;
    SET @Tuoi = YEAR(GETDATE()) - @NamSinh;

    INSERT dbo.GPB_NHANMAU
    (
        IDChiTietChiDinh, SoHS, SoBN, SoNhapVien, LoaiBN, HoTen,
        NamSinh, GioiTinh, NgayLayMau, NgayNhan, ChuanDoan, DVuCode,
        DViThucHien, BSiChiDinh, Nghe, IDDViGuiMau, SoTien, DiaChi,
        SoTieuBan, Tuoi, ChatBP, DienThoai, NgayGioCDMau, SlgMau,
        DDCoDinhMau, Slg, NgayDongTien, PTVien, NgayChiDinh,
        DViChiDinh, PPMo, Para, DoiTuong, DonGia, IDDoiTac, CVer,
        IDNhanVienSale, TyleCK, DienGiaiPPMo, IDMarker, IDCoQuan, SlgLo,
        IDNoiThucHien, IDKichThuocMau, NguoiNhan
    )
    VALUES
    (
        @IDChiTietChiDinh, @SoHS, @SoBN, @SoNhapVien, @LoaiBN, @HoTen,
        @NamSinh, @GioiTinh, @NgayLayMau, @NgayNhan, @ChuanDoan, @DVuCode,
        @DViThucHien, @BSiChiDinh, @Nghe, @IDDViGuiMau, @ThanhTien, @DiaChi,
        @SoTieuBan, @Tuoi, @ChatBP, @DienThoai, GETDATE(), @SlgMau,
        @DDCoDinhMau, @Slg, @NgayDongTien, @PTVien, @NgayChiDinh,
        @DViChiDinh, ISNULL(@PPMo, ''), @Para, @DoiTuong, @DonGia, @DoiTac, @Ver,
        ISNULL(@IDNhanVienSale, 0), ISNULL(@TyleCK, 0), ISNULL(@DienGiaiPPMo, N''),
        @ListMarker, ISNULL(@IDMoTang, 0), @SlgLo,
        NULLIF(@IDNoiThucHien, 0), NULLIF(@IDKichThuocMau, 0), NULLIF(@NguoiNhan, N'')
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_Upd_DaXacNhan
 @HoTen NVARCHAR(150)
,@NamSinh INT
,@GioiTinh BIT
,@NgayLayMau VARCHAR(30)
,@NgayNhan VARCHAR(30)
,@ChuanDoan NVARCHAR(900)
,@DViChiDinh NVARCHAR(900)
,@PTVien NVARCHAR(50)
,@DVuCode VARCHAR(30)
,@BSiChiDinh INT
,@Nghe NVARCHAR(50)
,@IDDViGuiMau NVARCHAR(50)
,@SoTien INT
,@DiaChi NVARCHAR(850) = N''
,@SoTieuBan VARCHAR(20)
,@Tuoi INT = 0
,@ChatBP NVARCHAR(1050) = N''
,@DienThoai VARCHAR(22) = ''
,@NgayGioCDMau VARCHAR(50) = ''
,@SlgMau INT = 0
,@DDCoDinhMau INT = 0
,@SoBN VARCHAR(20)
,@SoHS VARCHAR(20)
,@SoNhapVien VARCHAR(20)
,@PPMo VARCHAR(50) = ''
,@Para VARCHAR(10) = ''
,@DoiTuong INT = 0
,@DonGia INT = 0
,@DoiTac INT = 0
,@Ver VARCHAR(550) = 'TEST'
,@IDNhanVienSale INT = 0
,@TyleCK INT = 0
,@DienGiaiPPMo NVARCHAR(500) = N''
,@SlgLo INT = 0
,@IDMoTang INT = 0
,@IDNoiThucHien INT = 0
,@IDKichThuocMau INT = 0
,@NguoiNhan NVARCHAR(500) = N''
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_NHANMAU
    SET DVuCode = @DVuCode,
        HoTen = @HoTen,
        NamSinh = @NamSinh,
        GioiTinh = @GioiTinh,
        DiaChi = @DiaChi,
        Nghe = @Nghe,
        NgayLayMau = @NgayLayMau,
        NgayNhan = @NgayNhan,
        ChuanDoan = @ChuanDoan,
        DViChiDinh = @DViChiDinh,
        PTVien = @PTVien,
        BSiChiDinh = @BSiChiDinh,
        IDDViGuiMau = @IDDViGuiMau,
        SoTien = @SoTien,
        Tuoi = @Tuoi,
        ChatBP = @ChatBP,
        DienThoai = @DienThoai,
        NgayGioCDMau = @NgayGioCDMau,
        SlgMau = @SlgMau,
        DDCoDinhMau = @DDCoDinhMau,
        SoHS = @SoHS,
        SoBN = @SoBN,
        SoNhapVien = @SoNhapVien,
        PPMo = ISNULL(@PPMo, ''),
        Para = @Para,
        DoiTuong = @DoiTuong,
        DonGia = @DonGia,
        IDDoiTac = @DoiTac,
        UpdVer = @Ver,
        IDNhanVienSale = ISNULL(@IDNhanVienSale, 0),
        TyleCK = ISNULL(@TyleCK, 0),
        DienGiaiPPMo = ISNULL(@DienGiaiPPMo, N''),
        IDCoQuan = ISNULL(@IDMoTang, 0),
        SlgLo = @SlgLo,
        IDNoiThucHien = NULLIF(@IDNoiThucHien, 0),
        IDKichThuocMau = NULLIF(@IDKichThuocMau, 0),
        NguoiNhan = NULLIF(@NguoiNhan, N'')
    WHERE SoTieuBan = @SoTieuBan;

    IF @@ROWCOUNT = 0
        THROW 51021, N'Không tìm thấy hồ sơ nhận mẫu cần cập nhật.', 1;

    IF EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan = @SoTieuBan)
        UPDATE dbo.GPB_KETQUAGPB SET SoBN = @SoBN WHERE SoTieuBan = @SoTieuBan;

    IF EXISTS (SELECT 1 FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan = @SoTieuBan)
        UPDATE dbo.GPB_KQBENHPAP
        SET SoHS = @SoHS, SoPhieu = @SoBN
        WHERE SoTieuBan = @SoTieuBan;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDsDaNhan
    @tungay VARCHAR(10),
    @denngay VARCHAR(10),
    @loaiBN SMALLINT,
    @kq SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    DECLARE @DenNgayDate DATE = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          xn.HoTen AS hoten, xn.GioiTinh AS gioi, '' AS gioitinh,
          xn.NamSinh AS namsinh, xn.Tuoi AS tuoi, xn.Nghe,
          xn.SoHS AS sohs, xn.SoBN AS sobn, xn.SoNhapVien AS sonhapvien,
          xn.DVuCode AS dvucode, loai.IDLoai,
          ddv.TenDonVi AS tendonvi, xn.DViChiDinh AS madonvi,
          xn.NgayLayMau AS ngaylaymau, xn.NgayNhan AS ngaynhan,
          xn.ChuanDoan AS chandoan, xn.PPMo AS ppmoid, xn.PTVien AS ptvid,
          xn.bKetQua1, xn.bKetQua2, xn.IDDViGuiMau, xn.SoXanh,
          xn.BSiChiDinh AS idbscd, dv.TenDVu AS tendvu, xn.SoTien AS sotien,
          '' AS KQ, xn.DiaChi AS diachi, xn.SoTieuBan, xn.LanMo,
          xn.ChatBP AS chatbp, xn.DienThoai, xn.SlgMau AS SoluongBP,
          xn.NgayGioCDMau AS NgGioCoDinh, xn.DDCoDinhMau AS IDdungdichcd,
          '' AS ngaytao, xn.NgayTraKQ, xn.Para, xn.NgayChiDInh,
          xn.DoiTuong, xn.DonGia, xn.IDDoiTac, xn.SlgMau,
          ISNULL(xn.IDNhanVienSale, 0) AS IDNhanVienSale,
          ISNULL(xn.TyleCK, 0) AS TyleCK, xn.DienGiaiPPMo,
          dv.TenDVu, dv.TenDV_Short, dt.FullName AS TenDoiTac,
          xn.IDMarker, 0 AS ChonFile, xn.isScanedFile, xn.SlgLo,
          xn.IDCoQuan AS IDMoTang, xn.IDChiTietChiDinh,
          xn.IDNoiThucHien, nth.MaNoiThucHien, nth.TenNoiThucHien,
          xn.IDKichThuocMau, kt.MaKichThuocMau, kt.TenKichThuocMau,
          xn.NguoiNhan
    FROM dbo.GPB_NHANMAU AS xn
    INNER JOIN dbo.GPB_DICHVU AS dv ON xn.DVuCode = dv.DVuCode
    LEFT JOIN dbo.GPB_LOAI AS loai ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv ON xn.DViChiDinh = ddv.MaDonVi
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt ON xn.IDDoiTac = dt.IDDoiTac
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS nth ON nth.IDNoiThucHien = xn.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS kt ON kt.IDKichThuocMau = xn.IDKichThuocMau
    WHERE xn.NgayNhan >= @TuNgayDate
      AND xn.NgayNhan < DATEADD(DAY, 1, @DenNgayDate)
      AND
      (
            (@kq = 0 AND ISNULL(xn.bKetQua1, 0) = 0)
         OR (@kq = 1 AND ISNULL(xn.bKetQua1, 0) = 1)
         OR (@kq NOT IN (0, 1))
      )
    ORDER BY dt.FullName, xn.DViChiDinh, xn.SoTieuBan;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDsDaNhanBySoTB
    @SoTieuBan VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
          xn.SoHS, xn.SoBN, xn.HoTen, xn.GioiTinh, '' AS gioi,
          xn.NamSinh AS namsinh, xn.Tuoi AS tuoi, xn.DiaChi, xn.SoTieuBan,
          dv.TenDVu AS tendvu, xn.Nghe, xn.SoNhapVien AS sonhapvien,
          xn.DVuCode AS dvucode, xn.DViChiDinh AS madonvi,
          xn.NgayLayMau AS ngaylaymau, xn.NgayNhan AS ngaynhan,
          xn.ChuanDoan AS chandoan, xn.PPMo AS ppmoid, xn.PTVien AS ptvid,
          xn.BSiChiDinh, xn.bKetQua1, xn.bKetQua2, xn.IDDViGuiMau,
          xn.DViChiDinh, xn.IDDViGuiMau AS MaDonVi, xn.SoXanh,
          xn.BSiChiDinh AS idbscd, '' AS KQ, xn.LanMo,
          xn.ChatBP AS chatbp, xn.DienThoai, xn.LoaiBN, xn.SlgMau,
          xn.NgayChiDInh, xn.Para, xn.DoiTuong, xn.DonGia, xn.IDDoiTac,
          xn.IDNhanVienSale, xn.TyleCK, xn.DienGiaiPPMo, xn.IDMarker,
          loai.IDLoai, loai.IDLoai AS IDLoaiDVu, loai.LengSTB, loai.MaSo,
          xn.DDCoDinhMau, xn.SlgLo, xn.IDCoQuan AS IDMoTang,
          xn.IDNoiThucHien, nth.MaNoiThucHien, nth.TenNoiThucHien,
          xn.IDKichThuocMau, kt.MaKichThuocMau, kt.TenKichThuocMau,
          xn.NguoiNhan
    FROM dbo.GPB_NHANMAU AS xn
    LEFT JOIN dbo.GPB_DICHVU AS dv ON xn.DVuCode = dv.DVuCode
    INNER JOIN dbo.GPB_LOAI AS loai ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DM_NOITHUCHIEN AS nth ON nth.IDNoiThucHien = xn.IDNoiThucHien
    LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU AS kt ON kt.IDKichThuocMau = xn.IDKichThuocMau
    WHERE xn.SoTieuBan = @SoTieuBan;
END;
GO
