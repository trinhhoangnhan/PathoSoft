CREATE PROCEDURE sp_HC_DanhmucDonvitinh_GetByCapAndTrangThai
    @CapDonViTinh INT = NULL,
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaDonViTinh,
        TenDonViTinh,
        CapDonViTinh,
        TrangThai,
        MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE 
        (@CapDonViTinh IS NULL OR CapDonViTinh = @CapDonViTinh)
        AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaDonViTinh;
END;
GO
-- Stored Procedure: Sinh mã hàng hóa tự động
CREATE PROCEDURE USP_HC_SinhMaHangHoa
    @MaPhanLoai INT,
    @MaHangHoa NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Prefix NVARCHAR(10);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(5);
    
    -- Lấy prefix từ bảng phân loại
    SELECT @Prefix = MaPrefix 
    FROM GPB_HCDM_PHANLOAI 
    WHERE MaPhanLoai = @MaPhanLoai AND TrangThai = 1;
    
    IF @Prefix IS NULL
        THROW 50033, N'Phân loại hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
    
    -- Lấy số thứ tự lớn nhất hiện tại
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaHangHoa, 5) AS INT)), 0) + 1
    FROM GPB_HCDM_HANGHOA 
    WHERE MaHangHoa LIKE @Prefix + '-%';
    
    -- Format số thứ tự thành chuỗi 5 chữ số
    SET @SoThuTuStr = RIGHT('00000' + CAST(@SoThuTu AS NVARCHAR(5)), 5);
    
    -- Tạo mã hàng hóa
    SET @MaHangHoa = @Prefix + '-' + @SoThuTuStr;
END;
GO
CREATE PROCEDURE USP_HC_KiemTraTrungMaHangHoa
    @MaHangHoa NVARCHAR(50),
    @Result BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
        SET @Result = 1;
END;
GO

-- Stored Procedure: Thêm hàng hóa
CREATE PROCEDURE USP_HC_ThemHangHoa
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm hàng hóa
        INSERT INTO GPB_HCDM_HANGHOA (
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        )
        VALUES (
            @MaHangHoa, @TenHangHoa, @TenKhac, @MaDonViTinh, @MaDonViTinhNhoNhat,
            @PhanLoaiHangHoa, @MaNhaSanXuat, @MaNhaCungCap, @ViTriLuuKho, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_HANGHOA', NULL,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Thêm hàng hóa từ CSV
CREATE PROCEDURE USP_HC_ThemHangHoaTuCSV
    @HangHoaList NVARCHAR(MAX) -- JSON chứa danh sách hàng hóa
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Tạo bảng tạm để lưu dữ liệu từ JSON
        DECLARE @TempHangHoa TABLE (
            MaHangHoa NVARCHAR(50),
            TenHangHoa NVARCHAR(255),
            TenKhac NVARCHAR(255),
            MaDonViTinh NVARCHAR(50),
            MaDonViTinhNhoNhat NVARCHAR(50),
            PhanLoaiHangHoa INT,
            MaNhaSanXuat NVARCHAR(50),
            MaNhaCungCap NVARCHAR(50),
            ViTriLuuKho NVARCHAR(100),
            TrangThai INT,
            MoTa NVARCHAR(500)
        );

        -- Parse JSON vào bảng tạm
        INSERT INTO GPB_HCDM_HANGHOA (
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        )
        SELECT 
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        FROM OPENJSON(@HangHoaList)
        WITH (
            MaHangHoa NVARCHAR(50) '$.MaHangHoa',
            TenHangHoa NVARCHAR(255) '$.TenHangHoa',
            TenKhac NVARCHAR(255) '$.TenKhac',
            MaDonViTinh NVARCHAR(50) '$.MaDonViTinh',
            MaDonViTinhNhoNhat NVARCHAR(50) '$.MaDonViTinhNhoNhat',
            PhanLoaiHangHoa INT '$.PhanLoaiHangHoa',
            MaNhaSanXuat NVARCHAR(50) '$.MaNhaSanXuat',
            MaNhaCungCap NVARCHAR(50) '$.MaNhaCungCap',
            ViTriLuuKho NVARCHAR(100) '$.ViTriLuuKho',
            TrangThai INT '$.TrangThai',
            MoTa NVARCHAR(500) '$.MoTa'
        );

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        SELECT 
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm từ CSV', N'GPB_HCDM_HANGHOA', NULL,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = t.MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm hàng hóa từ CSV: ' + t.TenHangHoa
        FROM @TempHangHoa t;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Sửa hàng hóa
CREATE PROCEDURE USP_HC_SuaHangHoa
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
            THROW 50005, N'Hàng hóa không tồn tại.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật hàng hóa
        UPDATE GPB_HCDM_HANGHOA
        SET TenHangHoa = @TenHangHoa,
            TenKhac = @TenKhac,
            MaDonViTinh = @MaDonViTinh,
            MaDonViTinhNhoNhat = @MaDonViTinhNhoNhat,
            PhanLoaiHangHoa = @PhanLoaiHangHoa,
            MaNhaSanXuat = @MaNhaSanXuat,
            MaNhaCungCap = @MaNhaCungCap,
            ViTriLuuKho = @ViTriLuuKho,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa hàng hóa (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaHangHoa
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hàng hóa có tồn tại trong kho hoặc phiếu đề xuất
        IF EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa = @MaHangHoa AND SoLuongTon > 0)
            OR EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaHangHoa = @MaHangHoa)
            THROW 50006, N'Không thể xóa hàng hóa đang có trong kho hoặc phiếu đề xuất. Chuyển trạng thái sang ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_HANGHOA
        SET TrangThai = 1
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái hàng hóa ' + @MaHangHoa + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách hàng hóa
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachHangHoa]
    @TrangThai INT = null
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hh.MaHangHoa,
        hh.TenHangHoa,
        hh.TenKhac,
        hh.MaDonViTinh,
        dvt.TenDonViTinh,
        hh.MaDonViTinhNhoNhat,
        dvt_nn.TenDonViTinh AS TenDonViTinhNhoNhat,
        hh.PhanLoaiHangHoa,
        pl.TenPhanLoai,
        hh.MaNhaSanXuat,
        nsx.TenNhaSanXuat,
        hh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        hh.ViTriLuuKho,
        hh.TrangThai,
        CASE hh.TrangThai
            WHEN 0 THEN N'Đang sử dụng'
            WHEN 1 THEN N'Ngừng sử dụng'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        hh.MoTa
    FROM GPB_HCDM_HANGHOA hh
    INNER JOIN GPB_HCDM_DONVITINH dvt ON hh.MaDonViTinh = dvt.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt_nn ON hh.MaDonViTinhNhoNhat = dvt_nn.MaDonViTinh
    INNER JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    INNER JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    INNER JOIN GPB_HCDM_NHACUNGCAP ncc ON hh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE 
        (@TrangThai  IS NULL OR hh.TrangThai = @TrangThai)
    ORDER BY hh.MaHangHoa;
END;
GO

--Stored Procedure: lấy danh sách phiếu đề xuất từ ngày đến ngày
CREATE PROCEDURE USP_HC_TimKiemPhieuDeXuat
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM GPB_HC_PHIEUDEXUAT
    WHERE ThoiGianDeXuat BETWEEN @TuNgay AND @DenNgay;
END;
go
-- Stored Procedure: Thêm đơn vị tính
CREATE PROCEDURE USP_HC_ThemDonViTinh
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Thêm đơn vị tính
        INSERT INTO GPB_HCDM_DONVITINH (
            MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
        )
        VALUES (
            @MaDonViTinh, @TenDonViTinh, @CapDonViTinh, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_DONVITINH', NULL,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
             N'Thêm mới đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa đơn vị tính
CREATE PROCEDURE USP_HC_SuaDonViTinh
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh)
            THROW 50008, N'Đơn vị tính không tồn tại.', 1;
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật đơn vị tính
        UPDATE GPB_HCDM_DONVITINH
        SET TenDonViTinh = @TenDonViTinh,
            CapDonViTinh = @CapDonViTinh,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa đơn vị tính (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaDonViTinh
    @MaDonViTinh NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra đơn vị tính có được sử dụng trong kho hoặc danh mục hàng hóa
        IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh OR MaDonViTinhNhoNhat = @MaDonViTinh)
            OR EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa IN (SELECT MaHangHoa FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh))
            THROW 50009, N'Không thể xóa đơn vị tính đang được sử dụng trong kho hoặc danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_DONVITINH
        SET TrangThai = 1
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái đơn vị tính ' + @MaDonViTinh + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách đơn vị tính
CREATE PROCEDURE USP_HC_LayDanhSachDonViTinh
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm nhà cung cấp
CREATE PROCEDURE USP_HC_ThemNhaCungCap
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm nhà cung cấp
        INSERT INTO GPB_HCDM_NHACUNGCAP (
            MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
        )
        VALUES (
            @MaNhaCungCap, @TenNhaCungCap, @DiaChi, @SoDienThoai, @Email, @MaSoThue, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_NHACUNGCAP', NULL,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà cung cấp ' + @TenNhaCungCap
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa nhà cung cấp
CREATE PROCEDURE USP_HC_SuaNhaCungCap
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap)
            THROW 50010, N'Nhà cung cấp không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà cung cấp
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TenNhaCungCap = @TenNhaCungCap,
            DiaChi = @DiaChi,
            SoDienThoai = @SoDienThoai,
            Email = @Email,
            MaSoThue = @MaSoThue,
            TrangThai = @TrangThai
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà cung cấp ' + @TenNhaCungCap
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa nhà cung cấp (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaNhaCungCap
    @MaNhaCungCap NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TrangThai = 1
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà cung cấp ' + @MaNhaCungCap + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách nhà cung cấp
CREATE PROCEDURE USP_HC_LayDanhSachNhaCungCap
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
    FROM GPB_HCDM_NHACUNGCAP
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm nhà sản xuất
CREATE PROCEDURE USP_HC_ThemNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm nhà sản xuất
        INSERT INTO GPB_HCDM_NHASANXUAT (
            MaNhaSanXuat, TenNhaSanXuat, TrangThai
        )
        VALUES (
            @MaNhaSanXuat, @TenNhaSanXuat, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_NHASANXUAT', NULL,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa nhà sản xuất
CREATE PROCEDURE USP_HC_SuaNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat)
            THROW 50012, N'Nhà sản xuất không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà sản xuất
        UPDATE GPB_HCDM_NHASANXUAT
        SET TenNhaSanXuat = @TenNhaSanXuat,
            TrangThai = @TrangThai
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa nhà sản xuất (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHASANXUAT
        SET TrangThai = 1
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà sản xuất ' + @MaNhaSanXuat + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách nhà sản xuất
CREATE PROCEDURE USP_HC_LayDanhSachNhaSanXuat
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaSanXuat, TenNhaSanXuat, TrangThai
    FROM GPB_HCDM_NHASANXUAT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm phương thức thanh toán
CREATE PROCEDURE USP_HC_ThemPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm phương thức thanh toán
        INSERT INTO GPB_HCDM_PHUONGTHUCTT (
            MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
        )
        VALUES (
            @MaPhuongThucTT, @TenPhuongThucTT, @NganHang, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_PHUONGTHUCTT', NULL,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa phương thức thanh toán
CREATE PROCEDURE USP_HC_SuaPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT)
            THROW 50014, N'Phương thức thanh toán không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phương thức thanh toán
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TenPhuongThucTT = @TenPhuongThucTT,
            NganHang = @NganHang,
            TrangThai = @TrangThai
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa phương thức thanh toán (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TrangThai = 1
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái phương thức thanh toán ' + @MaPhuongThucTT + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách phương thức thanh toán
CREATE PROCEDURE USP_HC_LayDanhSachPhuongThucTT
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
    FROM GPB_HCDM_PHUONGTHUCTT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm phiếu đề xuất mua hàng
CREATE PROCEDURE USP_HC_ThemPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT (
            MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, MoTa, GhiChu
        )
        VALUES (
            @MaPhieuDeXuat, @NguoiDeXuat, @ThoiGianDeXuat, @ThoiGianNhanHang, @MoTa, @GhiChu
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phiếu đề xuất mua hàng ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Thêm chi tiết phiếu đề xuất mua hàng
CREATE PROCEDURE USP_HC_ThemPhieuDeXuatCT
    @MaPhieuDeXuat NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuong DECIMAL(18, 4)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50016, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa AND TrangThai = 0)
            THROW 50017, N'Hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm chi tiết phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT_CT (
            MaPhieuDeXuat, MaHangHoa, SoLuong
        )
        VALUES (
            @MaPhieuDeXuat, @MaHangHoa, @SoLuong
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT_CT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sinh mã phiếu đề xuất tự động
CREATE PROCEDURE USP_HC_SinhMaPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NgayTao NVARCHAR(6);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(3);
    
    -- Lấy ngày tháng năm hiện tại dạng YYMMDD
    SET @NgayTao = RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), MONTH(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), DAY(GETDATE())), 2);
    
    -- Lấy số thứ tự lớn nhất trong ngày
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaPhieuDeXuat, 3) AS INT)), 0) + 1
    FROM GPB_HC_PHIEUDEXUAT
    WHERE MaPhieuDeXuat LIKE 'PR-' + @NgayTao + '-%';
    
    -- Format số thứ tự thành chuỗi 3 chữ số
    SET @SoThuTuStr = RIGHT('000' + CAST(@SoThuTu AS NVARCHAR(3)), 3);
    
    -- Tạo mã phiếu đề xuất
    SET @MaPhieuDeXuat = 'PR-' + @NgayTao + '-' + @SoThuTuStr;
END;
GO

CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, 
        NguoiDuyet, ThoiGianDuyet, TrangThai, MoTa, GhiChu
    FROM GPB_HC_PHIEUDEXUAT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai
    ORDER BY ThoiGianDeXuat DESC;
END;
GO
-- Stored Procedure: Lấy chi tiết phiếu đề xuất
CREATE PROCEDURE USP_HC_LayChiTietPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdc.MaPhieuDeXuat,
        pdc.MaHangHoa,
        pdc.SoLuong,
        hh.TenHangHoa,
        dvt1.TenDonViTinh AS TenDonViTinh,
        dvt2.TenDonViTinh AS TenDonViTinhNhoNhat,
        nsx.TenNhaSanXuat,
        pl.TenPhanLoai
    FROM GPB_HC_PHIEUDEXUAT_CT pdc
    JOIN GPB_HCDM_HANGHOA hh ON pdc.MaHangHoa = hh.MaHangHoa
    JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    LEFT JOIN GPB_HCDM_DONVITINH dvt1 ON hh.MaDonViTinh = dvt1.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt2 ON hh.MaDonViTinhNhoNhat = dvt2.MaDonViTinh
    LEFT JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    WHERE pdc.MaPhieuDeXuat = @MaPhieuDeXuat;
END;
GO

-- Stored Procedure: Xóa phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_XoaPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50034, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;

        -- Lưu dữ liệu master trước khi xóa
        DECLARE @DuLieuTruoc_Master NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Lưu dữ liệu detail trước khi xóa
        DECLARE @DuLieuTruoc_Detail NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH
        );

        -- Xóa chi tiết phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Xóa master phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HC_PHIEUDEXUAT',
            JSON_QUERY('{"Master":' + ISNULL(@DuLieuTruoc_Master, '{}') + ',"Detail":' + ISNULL(@DuLieuTruoc_Detail, '[]') + '}'),
            NULL,
            N'Xóa hoàn toàn phiếu đề xuất ' + @MaPhieuDeXuat + N' và chi tiết liên quan'
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
CREATE PROCEDURE USP_HC_SuaPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50018, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET NguoiDeXuat = @NguoiDeXuat,
            ThoiGianDeXuat = @ThoiGianDeXuat,
            ThoiGianNhanHang = @ThoiGianNhanHang,
            MoTa = @MoTa,
            GhiChu = @GhiChu
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Hủy duyệt phiếu đề xuất
CREATE PROCEDURE USP_HC_HuyDuyetPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 2)
            THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái đã duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX);
        SET @DuLieuTruoc = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái về chuyển duyệt
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 1,
            NguoiDuyet = NULL,
            ThoiGianDuyet = NULL
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Hủy duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Hủy duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: xóa chi tiết phiếu đề xuất
CREATE PROCEDURE USP_HC_XoaPhieuDeXuatCT
    @MaPhieuDeXuat VARCHAR(20),
    @MaHangHoa VARCHAR(20)
AS
BEGIN
    DELETE FROM GPB_HC_PHIEUDEXUAT_CT
    WHERE MaPhieuDeXuat = @MaPhieuDeXuat
    AND MaHangHoa = @MaHangHoa;
END;
GO
-- Stored Procedure: Chuyển duyệt phiếu đề xuất
CREATE PROCEDURE USP_HC_ChuyenDuyetPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50018, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 1,
            NguoiDuyet = @NguoiDuyet,
            ThoiGianDuyet = GETDATE()
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Chuyển duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Duyệt phiếu đề xuất
CREATE PROCEDURE USP_HC_DuyetPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 1)
            THROW 50019, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái chuyển duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 2,
            NguoiDuyet = @NguoiDuyet,
            ThoiGianDuyet = GETDATE()
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Hủy chuyển duyệt phiếu đề xuất
CREATE PROCEDURE USP_HC_HuyChuyenDuyetPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 1)
            THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái chuyển duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái về khởi tạo
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 0,
            NguoiDuyet = NULL,
            ThoiGianDuyet = NULL
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Hủy chuyển duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Hủy chuyển duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure để tìm kiếm phiếu đề xuất theo khoảng thời gian
CREATE PROCEDURE USP_HC_TimKiemPhieuDeXuat
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách phiếu đề xuất trong khoảng thời gian
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM GPB_HC_PHIEUDEXUAT
    WHERE ThoiGianDeXuat BETWEEN @TuNgay AND @DenNgay;
END
GO

-- Stored Procedure để lấy danh sách đơn đặt hàng
CREATE PROCEDURE USP_HC_GetDanhSachDonDatHang
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách đơn đặt hàng
    SELECT 
        MaDonDatHang,
        MaNhaCungCap,
        NgayDatHang,
        NgayGiaoHangDuKien,
        NguoiTao,
        NguoiDuyet,
        NgayDuyet,
        TrangThai,
        TrangThaiThanhToan
    FROM GPB_HC_DONDATHANG;
END
GO

-- Stored Procedure để lấy chi tiết đơn đặt hàng
CREATE PROCEDURE USP_HC_GetChiTietDonDatHang
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn chi tiết đơn đặt hàng dựa trên mã đơn
    SELECT 
        MaDonDatHang,
        MaHangHoa,
        MaPhieuDeXuat,
        SoLuong,
        DonGia,
        ThanhTien,
        TienThanhToan
    FROM GPB_HC_DONDATHANG_CT
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO

-- Stored Procedure để thêm đơn đặt hàng
CREATE PROCEDURE USP_HC_ThemDonDatHang
    @MaDonDatHang NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @NgayDatHang DATETIME,
    @NgayGiaoHangDuKien DATETIME NULL,
    @NguoiTao NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50) NULL,
    @NgayDuyet DATETIME NULL,
    @TrangThai INT,
    @TrangThaiThanhToan INT
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Thêm đơn đặt hàng vào bảng
    INSERT INTO GPB_HC_DONDATHANG (MaDonDatHang, MaNhaCungCap, NgayDatHang, NgayGiaoHangDuKien, NguoiTao, NguoiDuyet, NgayDuyet, TrangThai, TrangThaiThanhToan)
    VALUES (@MaDonDatHang, @MaNhaCungCap, @NgayDatHang, @NgayGiaoHangDuKien, @NguoiTao, @NguoiDuyet, @NgayDuyet, @TrangThai, @TrangThaiThanhToan);
END
GO

-- Stored Procedure để thêm chi tiết đơn đặt hàng
CREATE PROCEDURE USP_HC_ThemDonDatHangCT
    @MaDonDatHang NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @MaPhieuDeXuat NVARCHAR(50),
    @SoLuong DECIMAL,
    @DonGia DECIMAL,
    @ThanhTien DECIMAL,
    @TienThanhToan DECIMAL
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Thêm chi tiết đơn đặt hàng vào bảng
    INSERT INTO GPB_HC_DONDATHANG_CT (MaDonDatHang, MaHangHoa, MaPhieuDeXuat, SoLuong, DonGia, ThanhTien, TienThanhToan)
    VALUES (@MaDonDatHang, @MaHangHoa, @MaPhieuDeXuat, @SoLuong, @DonGia, @ThanhTien, @TienThanhToan);
END
GO

-- Stored Procedure để xóa chi tiết đơn đặt hàng
CREATE PROCEDURE USP_HC_XoaDonDatHangCT
    @MaDonDatHang NVARCHAR(50),
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Xóa chi tiết đơn đặt hàng dựa trên mã đơn và mã hàng
    DELETE FROM GPB_HC_DONDATHANG_CT
    WHERE MaDonDatHang = @MaDonDatHang AND MaHangHoa = @MaHangHoa;
END
GO

-- Stored Procedure để xóa đơn đặt hàng
CREATE PROCEDURE USP_HC_XoaDonDatHang
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Ghi log audit trước khi xóa
    DECLARE @DuLieuTruoc NVARCHAR(MAX);
    SELECT @DuLieuTruoc = (SELECT * FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang FOR XML AUTO);
    INSERT INTO GPB_HC_AUDITLOG (DuLieuTruoc) VALUES (@DuLieuTruoc);
    
    -- Xóa chi tiết đơn đặt hàng
    DELETE FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = @MaDonDatHang;
    -- Xóa đơn đặt hàng master
    DELETE FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang;
END
GO

-- Stored Procedure để duyệt đơn đặt hàng
CREATE PROCEDURE USP_HC_DuyetDonDatHang
    @MaDonDatHang NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái duyệt đơn đặt hàng
    UPDATE GPB_HC_DONDATHANG
    SET TrangThai = 1, NguoiDuyet = @NguoiDuyet, NgayDuyet = GETDATE()
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO

-- Stored Procedure để từ chối đơn đặt hàng
CREATE PROCEDURE USP_HC_TuChoiDonDatHang
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái từ chối đơn đặt hàng
    UPDATE GPB_HC_DONDATHANG
    SET TrangThai = 2
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO

-- Stored Procedure để hủy duyệt đơn đặt hàng
CREATE PROCEDURE USP_HC_HuyDuyetDonDatHang
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái hủy duyệt đơn đặt hàng
    UPDATE GPB_HC_DONDATHANG
    SET TrangThai = 0, NguoiDuyet = NULL, NgayDuyet = NULL
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO

-- Stored Procedure để sinh mã đơn đặt hàng
CREATE PROCEDURE USP_HC_SinhMaDonDatHang
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    DECLARE @MaMax NVARCHAR(50);
    -- Lấy mã đơn đặt hàng lớn nhất
    SELECT @MaMax = MAX(MaDonDatHang) FROM GPB_HC_DONDATHANG;
    IF @MaMax IS NULL
        RETURN 'DDH001';
    ELSE
        RETURN 'DDH' + RIGHT('000' + CAST(CAST(RIGHT(@MaMax, 3) AS INT) + 1 AS NVARCHAR), 3);
END
GO
-- Stored Procedure: Thêm đơn đặt hàng
CREATE PROCEDURE USP_HC_ThemDonDatHang
    @MaDonDatHang NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @NgayDatHang DATE,
    @NgayGiaoHangDuKien DATE = NULL,
    @NguoiTao NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50021, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm đơn đặt hàng
        INSERT INTO GPB_HC_DONDATHANG (
            MaDonDatHang, MaNhaCungCap, NgayDatHang, NgayGiaoHangDuKien, NguoiTao
        )
        VALUES (
            @MaDonDatHang, @MaNhaCungCap, @NgayDatHang, @NgayGiaoHangDuKien, @NguoiTao
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_DONDATHANG', NULL,
            (SELECT * FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới đơn đặt hàng ' + @MaDonDatHang
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Thêm chi tiết đơn đặt hàng
CREATE PROCEDURE USP_HC_ThemDonDatHangCT
    @MaDonDatHang NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @MaPhieuDeXuat NVARCHAR(50),
    @SoLuong DECIMAL(18, 4),
    @DonGia DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang AND TrangThai = 0)
            THROW 50022, N'Đơn đặt hàng không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 2)
            THROW 50023, N'Phiếu đề xuất không tồn tại hoặc chưa được duyệt.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa AND TrangThai = 0)
            THROW 50017, N'Hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Tính thành tiền
        DECLARE @ThanhTien DECIMAL(18, 2) = @SoLuong * @DonGia;
        
        -- Thêm chi tiết đơn đặt hàng
        INSERT INTO GPB_HC_DONDATHANG_CT (
            MaDonDatHang, MaHangHoa, MaPhieuDeXuat, SoLuong, DonGia, ThanhTien
        )
        VALUES (
            @MaDonDatHang, @MaHangHoa, @MaPhieuDeXuat, @SoLuong, @DonGia, @ThanhTien
        );
        
        -- Cập nhật trạng thái phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 3
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_DONDATHANG_CT', NULL,
            (SELECT * FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = @MaDonDatHang AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm chi tiết đơn đặt hàng ' + @MaDonDatHang + N' cho hàng hóa ' + @MaHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xác nhận nhập kho
CREATE PROCEDURE USP_HC_XacNhanNhapKho
    @MaPhieuNhapKho NVARCHAR(50),
    @NguoiXacNhan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho AND TrangThai = 1)
            THROW 50024, N'Phiếu nhập kho không tồn tại hoặc không ở trạng thái đang nhập.', 1;
        
        -- Kiểm tra số lượng nhập so với số lượng đặt
        DECLARE @SoLuongDat DECIMAL(18, 4), @SoLuongNhap DECIMAL(18, 4), @MaHangHoa NVARCHAR(50);
        DECLARE cur CURSOR FOR
        SELECT c.MaHangHoa, c.SoLuongNhap, d.SoLuong
        FROM GPB_HC_PHIEUNHAPKHO_CT c
        JOIN GPB_HC_DONDATHANG_CT d ON c.MaHangHoa = d.MaHangHoa
        JOIN GPB_HC_PHIEUNHAPKHO p ON c.MaPhieuNhapKho = p.MaPhieuNhapKho
        WHERE c.MaPhieuNhapKho = @MaPhieuNhapKho AND p.MaDonDatHang = d.MaDonDatHang;
        
        OPEN cur;
        FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongNhap, @SoLuongDat;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF @SoLuongNhap > @SoLuongDat
                THROW 50025, N'Số lượng nhập vượt quá số lượng đặt cho hàng hóa ' + @MaHangHoa, 1;
            FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongNhap, @SoLuongDat;
        END;
        CLOSE cur;
        DEALLOCATE cur;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái phiếu nhập kho
        UPDATE GPB_HC_PHIEUNHAPKHO
        SET TrangThai = 2
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
        
        -- Cập nhật tồn kho
        INSERT INTO GPB_HC_TONKHO (
            MaTonKho, MaHangHoa, MaPhieuNhapKho, LoHang, NgayHetHan, SoLuongTon,
            DonGiaTruocThue, ThueSuat, TienThue, ThanhTienTruocThue, ThanhTienSauThue
        )
        SELECT NEWID(), MaHangHoa, MaPhieuNhapKho, LoHang, NgayHetHan, SoLuongNhap,
               DonGiaTruocThue, ThueSuat, TienThue, ThanhTienTruocThue, ThanhTienSauThue
        FROM GPB_HC_PHIEUNHAPKHO_CT
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
        
        -- Cập nhật trạng thái đơn đặt hàng
        DECLARE @MaDonDatHang NVARCHAR(50) = (SELECT MaDonDatHang FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho);
        UPDATE GPB_HC_DONDATHANG
        SET TrangThai = CASE
            WHEN (SELECT SUM(c.SoLuongNhap) FROM GPB_HC_PHIEUNHAPKHO_CT c
                  JOIN GPB_HC_PHIEUNHAPKHO p ON c.MaPhieuNhapKho = p.MaPhieuNhapKho
                  WHERE p.MaDonDatHang = d.MaDonDatHang) >=
                 (SELECT SUM(SoLuong) FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = d.MaDonDatHang)
            THEN 5
            ELSE 4
        END
        FROM GPB_HC_DONDATHANG d
        WHERE MaDonDatHang = @MaDonDatHang;
        
        -- Cập nhật trạng thái phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 4
        WHERE MaPhieuDeXuat IN (
            SELECT MaPhieuDeXuat FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = @MaDonDatHang
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), @NguoiXacNhan, N'Xác nhận nhập kho', N'GPB_HC_PHIEUNHAPKHO', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Xác nhận nhập kho cho phiếu ' + @MaPhieuNhapKho
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Hủy xác nhận nhập kho
CREATE PROCEDURE USP_HC_HuyXacNhanNhapKho
    @MaPhieuNhapKho NVARCHAR(50),
    @NguoiHuy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho AND TrangThai = 2)
            THROW 50026, N'Phiếu nhập kho không tồn tại hoặc không ở trạng thái đã xác nhận.', 1;
        
        -- Kiểm tra tồn kho trước khi hủy
        DECLARE @MaHangHoa NVARCHAR(50), @SoLuongNhap DECIMAL(18, 4), @SoLuongTon DECIMAL(18, 4);
        DECLARE cur CURSOR FOR
        SELECT c.MaHangHoa, c.SoLuongNhap, ISNULL(SUM(t.SoLuongTon), 0)
        FROM GPB_HC_PHIEUNHAPKHO_CT c
        LEFT JOIN GPB_HC_TONKHO t ON c.MaHangHoa = t.MaHangHoa AND c.MaPhieuNhapKho = t.MaPhieuNhapKho
        WHERE c.MaPhieuNhapKho = @MaPhieuNhapKho
        GROUP BY c.MaHangHoa, c.SoLuongNhap;
        
        OPEN cur;
        FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongNhap, @SoLuongTon;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF @SoLuongNhap > @SoLuongTon
                THROW 50027, N'Không đủ số lượng tồn kho để hủy nhập kho cho hàng hóa ' + @MaHangHoa, 1;
            FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongNhap, @SoLuongTon;
        END;
        CLOSE cur;
        DEALLOCATE cur;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Xóa tồn kho
        DELETE FROM GPB_HC_TONKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
        
        -- Cập nhật trạng thái phiếu nhập kho
        UPDATE GPB_HC_PHIEUNHAPKHO
        SET TrangThai = 1
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
        
        -- Cập nhật trạng thái đơn đặt hàng
        DECLARE @MaDonDatHang NVARCHAR(50) = (SELECT MaDonDatHang FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho);
        UPDATE GPB_HC_DONDATHANG
        SET TrangThai = 3
        WHERE MaDonDatHang = @MaDonDatHang;
        
        -- Cập nhật trạng thái phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 3
        WHERE MaPhieuDeXuat IN (
            SELECT MaPhieuDeXuat FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = @MaDonDatHang
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), @NguoiHuy, N'Hủy xác nhận nhập kho', N'GPB_HC_PHIEUNHAPKHO', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUNHAPKHO WHERE MaPhieuNhapKho = @MaPhieuNhapKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Hủy xác nhận nhập kho cho phiếu ' + @MaPhieuNhapKho
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xác nhận xuất kho
CREATE PROCEDURE USP_HC_XacNhanXuatKho
    @MaPhieuXuatKho NVARCHAR(50),
    @NguoiXacNhan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUXUATKHO WHERE MaPhieuXuatKho = @MaPhieuXuatKho AND TrangThai = 0)
            THROW 50028, N'Phiếu xuất kho không tồn tại hoặc đã được xác nhận.', 1;
        
        -- Kiểm tra số lượng tồn kho
        DECLARE @MaHangHoa NVARCHAR(50), @SoLuongXuat DECIMAL(18, 4), @SoLuongTon DECIMAL(18, 4);
        DECLARE cur CURSOR FOR
        SELECT c.MaHangHoa, c.SoLuongXuat, ISNULL(SUM(t.SoLuongTon), 0)
        FROM GPB_HC_PHIEUXUATKHO_CT c
        LEFT JOIN GPB_HC_TONKHO t ON c.MaHangHoa = t.MaHangHoa
        WHERE c.MaPhieuXuatKho = @MaPhieuXuatKho
        GROUP BY c.MaHangHoa, c.SoLuongXuat;
        
        OPEN cur;
        FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongXuat, @SoLuongTon;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF @SoLuongXuat > @SoLuongTon
                THROW 50029, N'Không đủ số lượng tồn kho để xuất cho hàng hóa ' + @MaHangHoa, 1;
            FETCH NEXT FROM cur INTO @MaHangHoa, @SoLuongXuat, @SoLuongTon;
        END;
        CLOSE cur;
        DEALLOCATE cur;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUXUATKHO WHERE MaPhieuXuatKho = @MaPhieuXuatKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái phiếu xuất kho
        UPDATE GPB_HC_PHIEUXUATKHO
        SET TrangThai = 1
        WHERE MaPhieuXuatKho = @MaPhieuXuatKho;
        
        -- Cập nhật tồn kho (xuất theo ngày hết hạn gần nhất, nhập trước xuất trước, giá cao trước)
        DECLARE @MaTonKho NVARCHAR(50);
        DECLARE cur_xuat CURSOR FOR
        SELECT c.MaHangHoa, c.SoLuongXuat
        FROM GPB_HC_PHIEUXUATKHO_CT c
        WHERE c.MaPhieuXuatKho = @MaPhieuXuatKho;
        
        OPEN cur_xuat;
        FETCH NEXT FROM cur_xuat INTO @MaHangHoa, @SoLuongXuat;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            WHILE @SoLuongXuat > 0
            BEGIN
                -- Lấy lô có ngày hết hạn gần nhất hoặc nhập trước, giá cao
                SELECT TOP 1 @MaTonKho = MaTonKho
                FROM GPB_HC_TONKHO
                WHERE MaHangHoa = @MaHangHoa AND SoLuongTon > 0
                ORDER BY NgayHetHan ASC, ThoiGianNhap DESC, DonGiaTruocThue DESC;
                
                IF @MaTonKho IS NULL
                    THROW 50030, N'Không còn lô tồn kho nào cho hàng hóa ' + @MaHangHoa, 1;
                
                -- Cập nhật số lượng tồn
                UPDATE GPB_HC_TONKHO
                SET SoLuongTon = SoLuongTon - CASE 
                    WHEN SoLuongTon >= @SoLuongXuat THEN @SoLuongXuat 
                    ELSE SoLuongTon 
                END
                WHERE MaTonKho = @MaTonKho;
                
                SET @SoLuongXuat = @SoLuongXuat - (SELECT SoLuongTon FROM GPB_HC_TONKHO WHERE MaTonKho = @MaTonKho);
            END;
            FETCH NEXT FROM cur_xuat INTO @MaHangHoa, @SoLuongXuat;
        END;
        CLOSE cur_xuat;
        DEALLOCATE cur_xuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), @NguoiXacNhan, N'Xác nhận xuất kho', N'GPB_HC_PHIEUXUATKHO', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUXUATKHO WHERE MaPhieuXuatKho = @MaPhieuXuatKho FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Xác nhận xuất kho cho phiếu ' + @MaPhieuXuatKho
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

   -- Stored Procedure: Sửa chi tiết phiếu đề xuất 
   CREATE PROCEDURE USP_HC_SuaPhieuDeXuatCT @MaPhieuDeXuat NVARCHAR(50), @MaHangHoa NVARCHAR(50), @SoLuong DECIMAL(18, 4) AS BEGIN SET NOCOUNT ON; BEGIN TRY BEGIN TRANSACTION;
   -- Kiểm tra hợp lệ
    IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
        THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
    IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa)
        THROW 50021, N'Chi tiết phiếu đề xuất không tồn tại.', 1;

    -- Lưu dữ liệu trước
    DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
        SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
    );

    -- Cập nhật chi tiết phiếu
    UPDATE GPB_HC_PHIEUDEXUAT_CT
    SET SoLuong = @SoLuong
    WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa;

    -- Ghi audit log
    INSERT INTO GPB_HC_AUDITLOG (
        MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
    )
    VALUES (
        NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT_CT', @DuLieuTruoc,
        (SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
        N'Sửa chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    THROW 50000, @ErrorMessage, 1;
END CATCH;
END; GO
-- Stored Procedure: USP_HC_LayDanhSachNhaCungCap
-- Mô tả: Lấy danh sách nhà cung cấp theo trạng thái (0: đang sử dụng, 1: ngừng sử dụng).
CREATE PROCEDURE USP_HC_LayDanhSachNhaCungCap
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaCungCap,
        TenNhaCungCap,
        DiaChi,
        DienThoai,
        Email,
        TrangThai
    FROM GPB_HCDM_NHACUNGCAP
    WHERE TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay
-- Mô tả: Lấy danh sách phiếu đề xuất theo trạng thái và khoảng thời gian.
CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay
    @TrangThai INT = NULL,
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdx.MaPhieuDeXuat,
        pdx.NgayDeXuat,
        pdx.NguoiDeXuat,
        pdx.NguoiDuyet,
        pdx.NgayDuyet,
        pdx.TrangThai,
        0 AS Chon
    FROM GPB_HC_PHIEUDEXUAT pdx
    WHERE (@TrangThai IS NULL OR pdx.TrangThai = @TrangThai)
        AND pdx.NgayDeXuat BETWEEN @TuNgay AND @DenNgay
    ORDER BY pdx.NgayDeXuat DESC;
END;
GO

-- Stored Procedure: USP_HC_LayDanhSachPhieuDeXuat_DaDuyet_TheoNgay
-- Mô tả: Lấy danh sách phiếu đề xuất đã duyệt (TrangThai = 2) theo khoảng thời gian.
CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat_DaDuyet_TheoNgay
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdx.MaPhieuDeXuat,
        pdx.NgayDeXuat,
        pdx.NguoiDeXuat,
        pdx.NguoiDuyet,
        pdx.NgayDuyet,
        pdx.TrangThai
    FROM GPB_HC_PHIEUDEXUAT pdx
    WHERE pdx.TrangThai = 2
        AND pdx.NgayDeXuat BETWEEN @TuNgay AND @DenNgay
    ORDER BY pdx.NgayDeXuat DESC;
END;
GO

-- Stored Procedure: USP_HC_LayChiTietPhieuDeXuat
-- Mô tả: Lấy chi tiết phiếu đề xuất theo mã phiếu.
CREATE PROCEDURE USP_HC_LayChiTietPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdx_ct.MaPhieuDeXuat,
        pdx_ct.MaHangHoa,
        hh.TenHangHoa,
        pdx_ct.SoLuong,
        pdx_ct.DonViTinh,
        pdx_ct.GhiChu
    FROM GPB_HC_PHIEUDEXUAT_CT pdx_ct
    INNER JOIN GPB_HCDM_HANGHOA hh ON pdx_ct.MaHangHoa = hh.MaHangHoa
    WHERE pdx_ct.MaPhieuDeXuat = @MaPhieuDeXuat;
END;
GO

-- Stored Procedure: USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay
-- Mô tả: Lấy danh sách đơn đặt hàng theo trạng thái và khoảng thời gian từ ngày đến ngày, 
-- join với bảng GPB_HCDM_NHACUNGCAP để lấy tên nhà cung cấp.
CREATE PROCEDURE USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay
    @TrangThai INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ddh.MaDonDatHang,
        ddh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        ddh.NgayDatHang,
        ddh.NgayGiaoHangDuKien,
        ddh.NguoiTao,
        ddh.NguoiDuyet,
        ddh.NgayDuyet,
        ddh.TrangThai,
        ddh.TrangThaiThanhToan
    FROM GPB_HC_DONDATHANG ddh
    INNER JOIN GPB_HCDM_NHACUNGCAP ncc ON ddh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE ddh.TrangThai = @TrangThai
        AND ddh.NgayDatHang BETWEEN @TuNgay AND @DenNgay
    ORDER BY ddh.NgayDatHang DESC;
END;
GO
CREATE PROCEDURE sp_HC_DanhmucDonvitinh_GetByCapAndTrangThai
    @CapDonViTinh INT = NULL,
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaDonViTinh,
        TenDonViTinh,
        CapDonViTinh,
        TrangThai,
        MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE 
        (@CapDonViTinh IS NULL OR CapDonViTinh = @CapDonViTinh)
        AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaDonViTinh;
END;
GO
-- Stored Procedure: Sinh mã hàng hóa tự động
CREATE PROCEDURE USP_HC_SinhMaHangHoa
    @MaPhanLoai INT,
    @MaHangHoa NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Prefix NVARCHAR(10);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(5);
    
    -- Lấy prefix từ bảng phân loại
    SELECT @Prefix = MaPrefix 
    FROM GPB_HCDM_PHANLOAI 
    WHERE MaPhanLoai = @MaPhanLoai AND TrangThai = 1;
    
    IF @Prefix IS NULL
        THROW 50033, N'Phân loại hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
    
    -- Lấy số thứ tự lớn nhất hiện tại
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaHangHoa, 5) AS INT)), 0) + 1
    FROM GPB_HCDM_HANGHOA 
    WHERE MaHangHoa LIKE @Prefix + '-%';
    
    -- Format số thứ tự thành chuỗi 5 chữ số
    SET @SoThuTuStr = RIGHT('00000' + CAST(@SoThuTu AS NVARCHAR(5)), 5);
    
    -- Tạo mã hàng hóa
    SET @MaHangHoa = @Prefix + '-' + @SoThuTuStr;
END;
GO
CREATE PROCEDURE USP_HC_KiemTraTrungMaHangHoa
    @MaHangHoa NVARCHAR(50),
    @Result BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
        SET @Result = 1;
END;
GO

-- Stored Procedure: Thêm hàng hóa
CREATE PROCEDURE USP_HC_ThemHangHoa
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm hàng hóa
        INSERT INTO GPB_HCDM_HANGHOA (
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        )
        VALUES (
            @MaHangHoa, @TenHangHoa, @TenKhac, @MaDonViTinh, @MaDonViTinhNhoNhat,
            @PhanLoaiHangHoa, @MaNhaSanXuat, @MaNhaCungCap, @ViTriLuuKho, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_HANGHOA', NULL,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Thêm hàng hóa từ CSV
CREATE PROCEDURE USP_HC_ThemHangHoaTuCSV
    @HangHoaList NVARCHAR(MAX) -- JSON chứa danh sách hàng hóa
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Tạo bảng tạm để lưu dữ liệu từ JSON
        DECLARE @TempHangHoa TABLE (
            MaHangHoa NVARCHAR(50),
            TenHangHoa NVARCHAR(255),
            TenKhac NVARCHAR(255),
            MaDonViTinh NVARCHAR(50),
            MaDonViTinhNhoNhat NVARCHAR(50),
            PhanLoaiHangHoa INT,
            MaNhaSanXuat NVARCHAR(50),
            MaNhaCungCap NVARCHAR(50),
            ViTriLuuKho NVARCHAR(100),
            TrangThai INT,
            MoTa NVARCHAR(500)
        );

        -- Parse JSON vào bảng tạm
        INSERT INTO GPB_HCDM_HANGHOA (
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        )
        SELECT 
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        FROM OPENJSON(@HangHoaList)
        WITH (
            MaHangHoa NVARCHAR(50) '$.MaHangHoa',
            TenHangHoa NVARCHAR(255) '$.TenHangHoa',
            TenKhac NVARCHAR(255) '$.TenKhac',
            MaDonViTinh NVARCHAR(50) '$.MaDonViTinh',
            MaDonViTinhNhoNhat NVARCHAR(50) '$.MaDonViTinhNhoNhat',
            PhanLoaiHangHoa INT '$.PhanLoaiHangHoa',
            MaNhaSanXuat NVARCHAR(50) '$.MaNhaSanXuat',
            MaNhaCungCap NVARCHAR(50) '$.MaNhaCungCap',
            ViTriLuuKho NVARCHAR(100) '$.ViTriLuuKho',
            TrangThai INT '$.TrangThai',
            MoTa NVARCHAR(500) '$.MoTa'
        );

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        SELECT 
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm từ CSV', N'GPB_HCDM_HANGHOA', NULL,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = t.MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm hàng hóa từ CSV: ' + t.TenHangHoa
        FROM @TempHangHoa t;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Sửa hàng hóa
CREATE PROCEDURE USP_HC_SuaHangHoa
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
            THROW 50005, N'Hàng hóa không tồn tại.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật hàng hóa
        UPDATE GPB_HCDM_HANGHOA
        SET TenHangHoa = @TenHangHoa,
            TenKhac = @TenKhac,
            MaDonViTinh = @MaDonViTinh,
            MaDonViTinhNhoNhat = @MaDonViTinhNhoNhat,
            PhanLoaiHangHoa = @PhanLoaiHangHoa,
            MaNhaSanXuat = @MaNhaSanXuat,
            MaNhaCungCap = @MaNhaCungCap,
            ViTriLuuKho = @ViTriLuuKho,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa hàng hóa (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaHangHoa
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hàng hóa có tồn tại trong kho hoặc phiếu đề xuất
        IF EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa = @MaHangHoa AND SoLuongTon > 0)
            OR EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaHangHoa = @MaHangHoa)
            THROW 50006, N'Không thể xóa hàng hóa đang có trong kho hoặc phiếu đề xuất. Chuyển trạng thái sang ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_HANGHOA
        SET TrangThai = 1
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái hàng hóa ' + @MaHangHoa + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách hàng hóa
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachHangHoa]
    @TrangThai INT = null
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hh.MaHangHoa,
        hh.TenHangHoa,
        hh.TenKhac,
        hh.MaDonViTinh,
        dvt.TenDonViTinh,
        hh.MaDonViTinhNhoNhat,
        dvt_nn.TenDonViTinh AS TenDonViTinhNhoNhat,
        hh.PhanLoaiHangHoa,
        pl.TenPhanLoai,
        hh.MaNhaSanXuat,
        nsx.TenNhaSanXuat,
        hh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        hh.ViTriLuuKho,
        hh.TrangThai,
        CASE hh.TrangThai
            WHEN 0 THEN N'Đang sử dụng'
            WHEN 1 THEN N'Ngừng sử dụng'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        hh.MoTa
    FROM GPB_HCDM_HANGHOA hh
    INNER JOIN GPB_HCDM_DONVITINH dvt ON hh.MaDonViTinh = dvt.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt_nn ON hh.MaDonViTinhNhoNhat = dvt_nn.MaDonViTinh
    INNER JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    INNER JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    INNER JOIN GPB_HCDM_NHACUNGCAP ncc ON hh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE 
        (@TrangThai  IS NULL OR hh.TrangThai = @TrangThai)
    ORDER BY hh.MaHangHoa;
END;
GO

--Stored Procedure: lấy danh sách phiếu đề xuất từ ngày đến ngày
CREATE PROCEDURE USP_HC_TimKiemPhieuDeXuat
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM GPB_HC_PHIEUDEXUAT
    WHERE ThoiGianDeXuat BETWEEN @TuNgay AND @DenNgay;
END;
go
-- Stored Procedure: Thêm đơn vị tính
CREATE PROCEDURE USP_HC_ThemDonViTinh
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Thêm đơn vị tính
        INSERT INTO GPB_HCDM_DONVITINH (
            MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
        )
        VALUES (
            @MaDonViTinh, @TenDonViTinh, @CapDonViTinh, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_DONVITINH', NULL,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
             N'Thêm mới đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa đơn vị tính
CREATE PROCEDURE USP_HC_SuaDonViTinh
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh)
            THROW 50008, N'Đơn vị tính không tồn tại.', 1;
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật đơn vị tính
        UPDATE GPB_HCDM_DONVITINH
        SET TenDonViTinh = @TenDonViTinh,
            CapDonViTinh = @CapDonViTinh,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa đơn vị tính (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaDonViTinh
    @MaDonViTinh NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra đơn vị tính có được sử dụng trong kho hoặc danh mục hàng hóa
        IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh OR MaDonViTinhNhoNhat = @MaDonViTinh)
            OR EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa IN (SELECT MaHangHoa FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh))
            THROW 50009, N'Không thể xóa đơn vị tính đang được sử dụng trong kho hoặc danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_DONVITINH
        SET TrangThai = 1
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái đơn vị tính ' + @MaDonViTinh + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách đơn vị tính
CREATE PROCEDURE USP_HC_LayDanhSachDonViTinh
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm nhà cung cấp
CREATE PROCEDURE USP_HC_ThemNhaCungCap
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm nhà cung cấp
        INSERT INTO GPB_HCDM_NHACUNGCAP (
            MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
        )
        VALUES (
            @MaNhaCungCap, @TenNhaCungCap, @DiaChi, @SoDienThoai, @Email, @MaSoThue, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_NHACUNGCAP', NULL,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà cung cấp ' + @TenNhaCungCap
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa nhà cung cấp
CREATE PROCEDURE USP_HC_SuaNhaCungCap
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap)
            THROW 50010, N'Nhà cung cấp không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà cung cấp
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TenNhaCungCap = @TenNhaCungCap,
            DiaChi = @DiaChi,
            SoDienThoai = @SoDienThoai,
            Email = @Email,
            MaSoThue = @MaSoThue,
            TrangThai = @TrangThai
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà cung cấp ' + @TenNhaCungCap
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa nhà cung cấp (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaNhaCungCap
    @MaNhaCungCap NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TrangThai = 1
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà cung cấp ' + @MaNhaCungCap + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách nhà cung cấp
CREATE PROCEDURE USP_HC_LayDanhSachNhaCungCap
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
    FROM GPB_HCDM_NHACUNGCAP
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm nhà sản xuất
CREATE PROCEDURE USP_HC_ThemNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm nhà sản xuất
        INSERT INTO GPB_HCDM_NHASANXUAT (
            MaNhaSanXuat, TenNhaSanXuat, TrangThai
        )
        VALUES (
            @MaNhaSanXuat, @TenNhaSanXuat, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_NHASANXUAT', NULL,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa nhà sản xuất
CREATE PROCEDURE USP_HC_SuaNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat)
            THROW 50012, N'Nhà sản xuất không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà sản xuất
        UPDATE GPB_HCDM_NHASANXUAT
        SET TenNhaSanXuat = @TenNhaSanXuat,
            TrangThai = @TrangThai
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa nhà sản xuất (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaNhaSanXuat
    @MaNhaSanXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHASANXUAT
        SET TrangThai = 1
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà sản xuất ' + @MaNhaSanXuat + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách nhà sản xuất
CREATE PROCEDURE USP_HC_LayDanhSachNhaSanXuat
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaSanXuat, TenNhaSanXuat, TrangThai
    FROM GPB_HCDM_NHASANXUAT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm phương thức thanh toán
CREATE PROCEDURE USP_HC_ThemPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm phương thức thanh toán
        INSERT INTO GPB_HCDM_PHUONGTHUCTT (
            MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
        )
        VALUES (
            @MaPhuongThucTT, @TenPhuongThucTT, @NganHang, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_PHUONGTHUCTT', NULL,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sửa phương thức thanh toán
CREATE PROCEDURE USP_HC_SuaPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT)
            THROW 50014, N'Phương thức thanh toán không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phương thức thanh toán
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TenPhuongThucTT = @TenPhuongThucTT,
            NganHang = @NganHang,
            TrangThai = @TrangThai
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Xóa phương thức thanh toán (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE USP_HC_XoaPhuongThucTT
    @MaPhuongThucTT NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TrangThai = 1
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái phương thức thanh toán ' + @MaPhuongThucTT + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách phương thức thanh toán
CREATE PROCEDURE USP_HC_LayDanhSachPhuongThucTT
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
    FROM GPB_HCDM_PHUONGTHUCTT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;
GO

-- Stored Procedure: Thêm phiếu đề xuất mua hàng
CREATE PROCEDURE USP_HC_ThemPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT (
            MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, MoTa, GhiChu
        )
        VALUES (
            @MaPhieuDeXuat, @NguoiDeXuat, @ThoiGianDeXuat, @ThoiGianNhanHang, @MoTa, @GhiChu
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phiếu đề xuất mua hàng ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Thêm chi tiết phiếu đề xuất mua hàng
CREATE PROCEDURE USP_HC_ThemPhieuDeXuatCT
    @MaPhieuDeXuat NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuong DECIMAL(18, 4)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50016, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa AND TrangThai = 0)
            THROW 50017, N'Hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm chi tiết phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT_CT (
            MaPhieuDeXuat, MaHangHoa, SoLuong
        )
        VALUES (
            @MaPhieuDeXuat, @MaHangHoa, @SoLuong
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT_CT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Sinh mã phiếu đề xuất tự động
CREATE PROCEDURE USP_HC_SinhMaPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NgayTao NVARCHAR(6);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(3);
    
    -- Lấy ngày tháng năm hiện tại dạng YYMMDD
    SET @NgayTao = RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), MONTH(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), DAY(GETDATE())), 2);
    
    -- Lấy số thứ tự lớn nhất trong ngày
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaPhieuDeXuat, 3) AS INT)), 0) + 1
    FROM GPB_HC_PHIEUDEXUAT
    WHERE MaPhieuDeXuat LIKE 'PR-' + @NgayTao + '-%';
    
    -- Format số thứ tự thành chuỗi 3 chữ số
    SET @SoThuTuStr = RIGHT('000' + CAST(@SoThuTu AS NVARCHAR(3)), 3);
    
    -- Tạo mã phiếu đề xuất
    SET @MaPhieuDeXuat = 'PR-' + @NgayTao + '-' + @SoThuTuStr;
END;
GO

CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, 
        NguoiDuyet, ThoiGianDuyet, TrangThai, MoTa, GhiChu
    FROM GPB_HC_PHIEUDEXUAT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai
    ORDER BY ThoiGianDeXuat DESC;
END;
GO
-- Stored Procedure: Lấy chi tiết phiếu đề xuất
CREATE PROCEDURE USP_HC_LayChiTietPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdc.MaPhieuDeXuat,
        pdc.MaHangHoa,
        pdc.SoLuong,
        hh.TenHangHoa,
        dvt1.TenDonViTinh AS TenDonViTinh,
        dvt2.TenDonViTinh AS TenDonViTinhNhoNhat,
        nsx.TenNhaSanXuat,
        pl.TenPhanLoai
    FROM GPB_HC_PHIEUDEXUAT_CT pdc
    JOIN GPB_HCDM_HANGHOA hh ON pdc.MaHangHoa = hh.MaHangHoa
    JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    LEFT JOIN GPB_HCDM_DONVITINH dvt1 ON hh.MaDonViTinh = dvt1.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt2 ON hh.MaDonViTinhNhoNhat = dvt2.MaDonViTinh
    LEFT JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    WHERE pdc.MaPhieuDeXuat = @MaPhieuDeXuat;
END;
GO

-- Stored Procedure: Xóa phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_XoaPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50034, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;

        -- Lưu dữ liệu master trước khi xóa
        DECLARE @DuLieuTruoc_Master NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Lưu dữ liệu detail trước khi xóa
        DECLARE @DuLieuTruoc_Detail NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH
        );

        -- Xóa chi tiết phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Xóa master phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HC_PHIEUDEXUAT',
            JSON_QUERY('{"Master":' + ISNULL(@DuLieuTruoc_Master, '{}') + ',"Detail":' + ISNULL(@DuLieuTruoc_Detail, '[]') + '}'),
            NULL,
            N'Xóa hoàn toàn phiếu đề xuất ' + @MaPhieuDeXuat + N' và chi tiết liên quan'
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
CREATE PROCEDURE USP_HC_SuaPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50018, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET NguoiDeXuat = @NguoiDeXuat,
            ThoiGianDeXuat = @ThoiGianDeXuat,
            ThoiGianNhanHang = @ThoiGianNhanHang,
            MoTa = @MoTa,
            GhiChu = @GhiChu
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Stored Procedure: Duyệt phiếu đề xuất
CREATE PROCEDURE USP_HC_DuyetPhieuDeXuat
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 1)
            THROW 50019, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái chuyển duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 2,
            NguoiDuyet = @NguoiDuyet,
            ThoiGianDuyet = GETDATE()
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: Lấy danh sách phiếu đề xuất đã duyệt theo khoảng thời gian
CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat_DaDuyet_TheoNgay
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        NguoiDuyet,
        ThoiGianDuyet,
        TrangThai,
        MoTa,
        GhiChu
    FROM GPB_HC_PHIEUDEXUAT
    WHERE TrangThai = 2
      AND ThoiGianDeXuat >= @TuNgay AND ThoiGianDeXuat <= @DenNgay
    ORDER BY ThoiGianDeXuat DESC;
END;
GO

-- Lấy danh sách phiếu đề xuất theo trạng thái và khoảng thời gian, thêm trường Chon mặc định 0
CREATE PROCEDURE USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay
    @TrangThai INT = NULL,
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        0 AS Chon, -- Trường chọn mặc định 0
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        NguoiDuyet,
        ThoiGianDuyet,
        TrangThai,
        MoTa,
        GhiChu
    FROM GPB_HC_PHIEUDEXUAT
    WHERE (@TrangThai IS NULL OR TrangThai = @TrangThai)
      AND ThoiGianDeXuat >= @TuNgay AND ThoiGianDeXuat <= @DenNgay
    ORDER BY ThoiGianDeXuat DESC;
END;
GO
-- Stored Procedure: Thêm phiếu đề xuất mua hàng, sinh mã tự động và trả về mã phiếu
CREATE PROCEDURE USP_HC_ThemPhieuDeXuat_Auto
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @MaPhieuDeXuat NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        -- Sinh mã phiếu đề xuất tự động
        DECLARE @NgayTao NVARCHAR(6);
        DECLARE @SoThuTu INT;
        DECLARE @SoThuTuStr NVARCHAR(3);
        -- Lấy ngày tháng năm hiện tại dạng YYMMDD
        SET @NgayTao = RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2) +
                       RIGHT('0' + CONVERT(NVARCHAR(2), MONTH(GETDATE())), 2) +
                       RIGHT('0' + CONVERT(NVARCHAR(2), DAY(GETDATE())), 2);
        -- Lấy số thứ tự lớn nhất trong ngày
        SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaPhieuDeXuat, 3) AS INT)), 0) + 1
        FROM GPB_HC_PHIEUDEXUAT
        WHERE MaPhieuDeXuat LIKE 'PR-' + @NgayTao + '-%';
        -- Format số thứ tự thành chuỗi 3 chữ số
        SET @SoThuTuStr = RIGHT('000' + CAST(@SoThuTu AS NVARCHAR(3)), 3);
        -- Tạo mã phiếu đề xuất
        SET @MaPhieuDeXuat = 'PR-' + @NgayTao + '-' + @SoThuTuStr;
        -- Thêm phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT (
            MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, MoTa, GhiChu
        )
        VALUES (
            @MaPhieuDeXuat, @NguoiDeXuat, @ThoiGianDeXuat, @ThoiGianNhanHang, @MoTa, @GhiChu
        );
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phiếu đề xuất mua hàng ' + @MaPhieuDeXuat
        );
        COMMIT TRANSACTION;
        -- Trả về mã phiếu vừa tạo
        SELECT @MaPhieuDeXuat AS MaPhieuDeXuat;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
-- Artifact ID: d1bb8e53-9b4d-4b6d-b097-bc10d1d0e1ce
-- Artifact Version ID: e2c4f7a9-5b8c-4d3f-a1b6-3e7d9f2a7f9d
-- Mô tả: Script SQL Server chứa các stored procedure để quản lý chi tiết phiếu đề xuất mua hàng.
-- Bao gồm stored procedure để sửa và xóa chi tiết phiếu đề xuất.
-- Định dạng: .sql, tương thích với SQL Server.

-- Stored Procedure: USP_HC_SuaPhieuDeXuatCT
-- Mô tả: Sửa chi tiết phiếu đề xuất trong bảng GPB_HC_PHIEUDEXUAT_CT.
-- Tham số:
--   @MaPhieuDeXuat: Mã phiếu đề xuất (NVARCHAR(50)).
--   @MaHangHoa: Mã hàng hóa (NVARCHAR(50)).
--   @SoLuong: Số lượng hàng hóa (DECIMAL(18,4)).
-- Logic:
--   Kiểm tra phiếu tồn tại và ở trạng thái Khởi tạo (TrangThai = 0).
--   Kiểm tra chi tiết phiếu tồn tại.
--   Lưu dữ liệu trước khi sửa vào audit log.
--   Cập nhật số lượng trong bảng GPB_HC_PHIEUDEXUAT_CT.
--   Ghi audit log với dữ liệu sau khi sửa.
CREATE PROCEDURE USP_HC_SuaPhieuDeXuatCT
    @MaPhieuDeXuat NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuong DECIMAL(18, 4)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa)
            THROW 50021, N'Chi tiết phiếu đề xuất không tồn tại.', 1;

        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Cập nhật chi tiết phiếu
        UPDATE GPB_HC_PHIEUDEXUAT_CT
        SET SoLuong = @SoLuong
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT_CT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO

-- Stored Procedure: USP_HC_XoaPhieuDeXuatCT
-- Mô tả: Xóa chi tiết phiếu đề xuất trong bảng GPB_HC_PHIEUDEXUAT_CT.
-- Tham số:
--   @MaPhieuDeXuat: Mã phiếu đề xuất (NVARCHAR(50)).
--   @MaHangHoa: Mã hàng hóa (NVARCHAR(50)).
-- Logic:
--   Kiểm tra phiếu tồn tại và ở trạng thái Khởi tạo (TrangThai = 0).
--   Kiểm tra chi tiết phiếu tồn tại.
--   Lưu dữ liệu trước khi xóa vào audit log.
--   Xóa chi tiết phiếu khỏi bảng GPB_HC_PHIEUDEXUAT_CT.
--   Ghi audit log với dữ liệu sau khi xóa.
CREATE PROCEDURE USP_HC_XoaPhieuDeXuatCT
    @MaPhieuDeXuat NVARCHAR(50),
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50022, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa)
            THROW 50023, N'Chi tiết phiếu đề xuất không tồn tại.', 1;

        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Xóa chi tiết phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT_CT
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HC_PHIEUDEXUAT_CT', @DuLieuTruoc,
            NULL,
            N'Xóa chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO