USE [GPB_PathoSoft];

GO

IF COL_LENGTH('dbo.GPB_DM_BACSI','ChoPhepGhiDe') IS NULL ALTER TABLE dbo.GPB_DM_BACSI ADD ChoPhepGhiDe bit NOT NULL CONSTRAINT DF_GPB_DM_BACSI_GhiDe DEFAULT(0);

GO

IF COL_LENGTH('dbo.GPB_PQ_User','ChoPhepGhiDe') IS NULL ALTER TABLE dbo.GPB_PQ_User ADD ChoPhepGhiDe bit NOT NULL CONSTRAINT DF_GPB_PQ_User_GhiDe DEFAULT(0);

GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_DM_PHANLOAINHANVIEN WHERE MaPhanLoai='BACSI_TRUONGKHOA') INSERT dbo.GPB_DM_PHANLOAINHANVIEN (MaPhanLoai,TenPhanLoai,ThuTu,TinhTrang,CreatedDate) VALUES ('BACSI_TRUONGKHOA',N'Bác sĩ trưởng khoa',5,0,GETDATE());

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_Add]
    @IDBS VARCHAR(100), @IDPhanLoaiNhanVien INT, @CoChuKySo BIT, @ChoPhepGhiDe BIT,
    @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_DM_PHANLOAINHANVIEN
                   WHERE IDPhanLoaiNhanVien = @IDPhanLoaiNhanVien AND TinhTrang = 0)
        THROW 50200, N'Phân loại nhân viên không hợp lệ.', 1;
    IF EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI WHERE IDBS = @IDBS)
        THROW 50201, N'Nhân viên đã có trong danh sách GPB.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.utb_DM_BacSi_BV WHERE MaBSi = @IDBS AND TinhTrang = 0)
        THROW 50202, N'Nhân viên bệnh viện không tồn tại hoặc đã ngưng sử dụng.', 1;

    INSERT dbo.GPB_DM_BACSI
    (IDBS, ChucDanh, HoTen, TinhTrang, ChucDanh_En, HoTen_EN,
     IDPhanLoaiNhanVien, CoChuKySo, ChoPhepGhiDe, MaNhanVien, MaKhoa, TenKhoa,
     CreatedDate, UpdatedDate, UpdatedBy)
    SELECT h.MaBSi, LEFT(ISNULL(h.ChucDanhHIS, N''), 250),
           h.TenBacSi, 0, NULL, NULL,
           @IDPhanLoaiNhanVien, @CoChuKySo, @ChoPhepGhiDe, h.MaNhanVien, h.MaKhoa, h.TenKhoa,
           GETDATE(), GETDATE(), @UpdatedBy
    FROM dbo.utb_DM_BacSi_BV h WHERE h.MaBSi = @IDBS;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_Update]
    @IDBS VARCHAR(100), @IDPhanLoaiNhanVien INT, @CoChuKySo BIT, @ChoPhepGhiDe BIT,
    @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_DM_PHANLOAINHANVIEN
                   WHERE IDPhanLoaiNhanVien = @IDPhanLoaiNhanVien AND TinhTrang = 0)
        THROW 50203, N'Phân loại nhân viên không hợp lệ.', 1;
    UPDATE dbo.GPB_DM_BACSI
    SET IDPhanLoaiNhanVien = @IDPhanLoaiNhanVien,
        CoChuKySo = @CoChuKySo, ChoPhepGhiDe = @ChoPhepGhiDe,
        UpdatedDate = GETDATE(), UpdatedBy = @UpdatedBy
    WHERE IDBS = @IDBS;
    IF @ChoPhepGhiDe = 0
        UPDATE dbo.GPB_PQ_User SET ChoPhepGhiDe=0 WHERE IDBS=@IDBS;
    IF @@ROWCOUNT = 0 AND NOT EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI WHERE IDBS=@IDBS)
        THROW 50204, N'Không tìm thấy nhân viên GPB.', 1;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_Remove]
    @IDBS VARCHAR(100), @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    UPDATE dbo.GPB_PQ_User
    SET IsActive = 0, ChoPhepGhiDe=0, UpdatedDate = GETDATE(), UpdatedBy = @UpdatedBy
    WHERE IDBS = @IDBS;
    DELETE dbo.GPB_DM_BACSI WHERE IDBS = @IDBS;
    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50205, N'Không tìm thấy nhân viên GPB để loại bỏ.', 1;
    END;
    COMMIT TRANSACTION;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_DongBoTrangThai]
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE b
    SET b.TinhTrang = 1, b.UpdatedDate = GETDATE(), b.UpdatedBy = N'HIS_STATUS'
    FROM dbo.GPB_DM_BACSI b
    LEFT JOIN dbo.utb_DM_BacSi_BV h ON h.MaBSi = b.IDBS
    WHERE b.MaNhanVien IS NOT NULL
      AND (h.MaBSi IS NULL OR ISNULL(h.TinhTrang, 1) <> 0)
      AND b.TinhTrang = 0;

    UPDATE u
    SET u.IsActive = 0, u.ChoPhepGhiDe=0, u.UpdatedDate = GETDATE(), u.UpdatedBy = N'HIS_STATUS'
    FROM dbo.GPB_PQ_User u
    JOIN dbo.GPB_DM_BACSI b ON b.IDBS = u.IDBS
    WHERE b.TinhTrang <> 0 AND u.IsActive = 1;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_GetDanhSach]
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_GPB_NHANVIEN_GPB_DongBoTrangThai;
    SELECT b.IDBS, b.MaNhanVien, b.HoTen, b.MaKhoa, b.TenKhoa,
           b.IDPhanLoaiNhanVien, p.TenPhanLoai, b.CoChuKySo, b.ChoPhepGhiDe,
           b.TinhTrang,
           CONVERT(BIT, CASE WHEN EXISTS
               (SELECT 1 FROM dbo.GPB_PQ_User u WHERE u.IDBS = b.IDBS) THEN 1 ELSE 0 END) AS DaTaoUser,
           (SELECT TOP (1) u.LoginName FROM dbo.GPB_PQ_User u
            WHERE u.IDBS = b.IDBS ORDER BY u.UserID) AS LoginName
    FROM dbo.GPB_DM_BACSI b
    JOIN dbo.GPB_DM_PHANLOAINHANVIEN p
      ON p.IDPhanLoaiNhanVien = b.IDPhanLoaiNhanVien
    ORDER BY b.TinhTrang, b.HoTen;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_NHANVIEN_GPB_GetDangSuDung]
AS
BEGIN
    SET NOCOUNT ON;

    EXEC dbo.usp_GPB_NHANVIEN_GPB_DongBoTrangThai;

    SELECT  b.IDBS,
            COALESCE(NULLIF(b.MaNhanVien, ''), b.IDBS) AS MaNhanVien,
            COALESCE(NULLIF(b.MaNhanVien, ''), b.IDBS) AS UserName,
            b.HoTen,
            b.MaKhoa,
            b.TenKhoa,
            p.TenPhanLoai,
            b.CoChuKySo, b.ChoPhepGhiDe,
            CONVERT(BIT, CASE WHEN EXISTS
            (
                SELECT 1
                FROM dbo.GPB_PQ_User AS u
                WHERE u.IDBS = b.IDBS
            ) THEN 1 ELSE 0 END) AS DaTaoUser
    FROM dbo.GPB_DM_BACSI AS b
    INNER JOIN dbo.GPB_DM_PHANLOAINHANVIEN AS p
        ON p.IDPhanLoaiNhanVien = b.IDPhanLoaiNhanVien
    WHERE b.TinhTrang = 0
      AND p.TinhTrang = 0
    ORDER BY b.HoTen;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_PQ_User_Get]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserID, u.LoginName, u.UserName, u.FullName, u.IsActive,
           u.CreatedDate, u.UpdatedDate, u.UpdatedBy, u.IDBS,
           u.MaNhanVien, p.TenPhanLoai, u.ChoPhepGhiDe, b.ChoPhepGhiDe AS QuyenGhiDeNhanSu
    FROM dbo.GPB_PQ_User AS u
    LEFT JOIN dbo.GPB_DM_BACSI AS b ON b.IDBS = u.IDBS
    LEFT JOIN dbo.GPB_DM_PHANLOAINHANVIEN AS p
      ON p.IDPhanLoaiNhanVien = b.IDPhanLoaiNhanVien
    ORDER BY u.LoginName;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_PQ_User_SaveFromNhanVien]
    @UserID INT, @LoginName NVARCHAR(100), @PasswordHash VARCHAR(255) = NULL,
    @IDBS VARCHAR(100), @IsActive BIT, @ChoPhepGhiDe BIT, @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @FullName NVARCHAR(500), @MaNhanVien VARCHAR(100), @StaffActive BIT;

    SET @LoginName = LTRIM(RTRIM(@LoginName));
    IF NULLIF(@LoginName, N'') IS NULL
        THROW 50224, N'Vui lòng nhập tên đăng nhập.', 1;

    SELECT @FullName = HoTen,
           @MaNhanVien = NULLIF(LTRIM(RTRIM(MaNhanVien)), ''),
           @StaffActive = CONVERT(BIT, CASE WHEN TinhTrang = 0 THEN 1 ELSE 0 END)
    FROM dbo.GPB_DM_BACSI WHERE IDBS = @IDBS;

    IF @FullName IS NULL THROW 50210, N'Nhân viên chưa có trong danh sách GPB.', 1;
    IF @ChoPhepGhiDe = 1 AND NOT EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI WHERE IDBS=@IDBS AND ChoPhepGhiDe=1 AND TinhTrang=0)
        THROW 50225, N'Nhân sự chưa được cấp quyền ghi đè.', 1;
    IF @IsActive = 1 AND @StaffActive = 0
        THROW 50211, N'Không thể mở tài khoản cho nhân viên GPB đã ngưng.', 1;

    IF @UserID <= 0
    BEGIN
        IF NULLIF(@PasswordHash, '') IS NULL
            THROW 50212, N'Tài khoản mới phải có mật khẩu.', 1;
        IF EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WHERE LoginName = @LoginName)
            THROW 50213, N'Tên đăng nhập đã tồn tại.', 1;
        IF EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WHERE IDBS = @IDBS)
            THROW 50214, N'Nhân viên này đã được tạo tài khoản.', 1;

        INSERT dbo.GPB_PQ_User
        (LoginName, UserName, MaNhanVien, FullName, IsActive, CreatedDate, CreatedBy,
         UpdatedDate, UpdatedBy, Passwork, IDBS, ChoPhepGhiDe)
        VALUES (@LoginName, @LoginName, @MaNhanVien, LEFT(@FullName, 255), @IsActive,
                GETDATE(), @UpdatedBy, GETDATE(), @UpdatedBy, @PasswordHash, @IDBS, @ChoPhepGhiDe);
    END
    ELSE
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WHERE IDBS = @IDBS AND UserID <> @UserID)
            THROW 50215, N'Nhân viên này đã liên kết với tài khoản khác.', 1;
        IF EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WHERE UserID = @UserID AND LoginName <> @LoginName)
            THROW 50218, N'Không thể đổi tên đăng nhập tại màn hình này.', 1;

        UPDATE u
        SET UserName = u.LoginName,
            MaNhanVien = @MaNhanVien,
            FullName = LEFT(@FullName, 255),
            IDBS = @IDBS,
            IsActive = @IsActive, ChoPhepGhiDe = @ChoPhepGhiDe,
            Passwork = CASE WHEN NULLIF(@PasswordHash, '') IS NULL THEN u.Passwork ELSE @PasswordHash END,
            UpdatedDate = GETDATE(), UpdatedBy = @UpdatedBy
        FROM dbo.GPB_PQ_User AS u
        WHERE u.UserID = @UserID;
        IF @@ROWCOUNT = 0 THROW 50216, N'Không tìm thấy tài khoản cần cập nhật.', 1;
    END;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Get]
    @SoTieuBan NVARCHAR(100), @LoaiKetQua NVARCHAR(20), @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Doctor NVARCHAR(100), @IsSigned INT, @IsPublished INT;
    IF UPPER(@LoaiKetQua) = N'PAP'
        SELECT @Doctor=CONVERT(NVARCHAR(100),BSTH), @IsSigned=ISNULL(isKySo,0),
               @IsPublished=ISNULL(isPhatHanh,0)
        FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
    ELSE IF UPPER(@LoaiKetQua) IN (N'GPB', N'FNA')
        SELECT TOP (1) @Doctor=CONVERT(NVARCHAR(100),IDBacSiTH),
               @IsSigned=ISNULL(isKySo,0), @IsPublished=ISNULL(isPhatHanh,0)
        FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((UPPER(@LoaiKetQua)='FNA' AND Lan=3) OR (UPPER(@LoaiKetQua)='GPB' AND Lan IN (1,2))) ORDER BY Lan DESC;
    ELSE THROW 50241, N'Loại kết quả không hợp lệ.', 1;

    IF @IsSigned <> 1 OR @IsPublished <> 1 OR @IsSigned IS NULL
        THROW 50242, N'Chỉ được hủy kết quả đã ký số và phát hành.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_User u
                   WHERE u.LoginName=@LoginName AND u.IsActive=1
                     AND (CONVERT(NVARCHAR(100),u.IDBS)=@Doctor OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)))
        THROW 50243, N'Người đăng nhập phải là bác sĩ đọc kết quả.', 1;
    SELECT TOP (1) l.LogID, l.SignedFileUUID, l.ArchivedPdfPath,
           l.IDChiTietChiDinh, l.CancelStage, l.CreatedBy AS SignedBy,
           nm.IDChiDinh,
           (SELECT TOP (1) u.UserID FROM dbo.GPB_PQ_User u
            WHERE u.LoginName=@LoginName AND u.IsActive=1) AS NguoiHuy,
           @Doctor AS MaBacSiKetLuan
    FROM dbo.GPB_CKS_SIGNATURE_LOG l
    LEFT JOIN dbo.GPB_NHANMAU nm ON nm.SoTieuBan=l.SoTieuBan
       AND nm.IDChiTietChiDinh=l.IDChiTietChiDinh
    WHERE l.SoTieuBan=@SoTieuBan AND l.LoaiKetQua=@LoaiKetQua
      AND l.IsSignedSuccess=1 AND l.CancelStage < 4
      AND l.LogID=(SELECT MAX(x.LogID) FROM dbo.GPB_CKS_SIGNATURE_LOG x
                   WHERE x.SoTieuBan=@SoTieuBan AND x.LoaiKetQua=@LoaiKetQua
                     AND x.IsSignedSuccess=1 AND x.CancelStage < 4)
      AND (l.CancelStage > 0 OR NULLIF(LTRIM(RTRIM(l.SignedFileUUID)), N'') IS NOT NULL)
    ORDER BY l.LogID DESC;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Advance]
    @LogID BIGINT, @ExpectedStage TINYINT, @NextStage TINYINT,
    @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF @NextStage <> @ExpectedStage + 1 OR @NextStage NOT BETWEEN 1 AND 3
        THROW 50244, N'Bước hủy ký không hợp lệ.', 1;
    UPDATE l SET CancelStage=@NextStage
    FROM dbo.GPB_CKS_SIGNATURE_LOG l
    JOIN dbo.GPB_PQ_User u ON u.LoginName=@LoginName AND u.IsActive=1
    WHERE l.LogID=@LogID AND l.CancelStage=@ExpectedStage
      AND l.IsSignedSuccess=1 AND l.CancelledDate IS NULL
      AND ((l.LoaiKetQua=N'PAP' AND EXISTS
             (SELECT 1 FROM dbo.GPB_KQBENHPAP k
              WHERE k.SoTieuBan=l.SoTieuBan AND (k.BSTH=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)) AND k.isKySo=1))
        OR (l.LoaiKetQua IN (N'GPB',N'FNA') AND EXISTS
             (SELECT 1 FROM dbo.GPB_KETQUAGPB k
              WHERE k.SoTieuBan=l.SoTieuBan AND (k.IDBacSiTH=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0))
                AND ((l.LoaiKetQua=N'FNA' AND k.Lan=3) OR (l.LoaiKetQua=N'GPB' AND k.Lan IN (1,2) AND k.Lan=(SELECT MAX(v.Lan) FROM dbo.GPB_KETQUAGPB v WHERE v.SoTieuBan=k.SoTieuBan AND v.Lan IN (1,2)))) AND k.isKySo=1)));
    IF @@ROWCOUNT <> 1 THROW 50245, N'Trạng thái hủy ký đã thay đổi hoặc không đúng bác sĩ.', 1;
END;

GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Complete]
    @LogID BIGINT, @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    DECLARE @SoTieuBan NVARCHAR(100), @LoaiKetQua NVARCHAR(20);
    SELECT @SoTieuBan=l.SoTieuBan, @LoaiKetQua=l.LoaiKetQua
    FROM dbo.GPB_CKS_SIGNATURE_LOG l WITH (UPDLOCK, HOLDLOCK)
    WHERE l.LogID=@LogID AND l.CancelStage=3 AND l.CancelledDate IS NULL
      AND l.IsSignedSuccess=1
      AND @LogID=(SELECT MAX(x.LogID) FROM dbo.GPB_CKS_SIGNATURE_LOG x
                  WHERE x.SoTieuBan=l.SoTieuBan AND x.LoaiKetQua=l.LoaiKetQua
                    AND x.IsSignedSuccess=1);
    IF @SoTieuBan IS NULL THROW 50246, N'Chữ ký đã hủy hoặc có lần ký mới hơn.', 1;
    IF @LoaiKetQua=N'PAP'
        UPDATE k SET isKySo=0, isPhatHanh=0, HostUpdate=HOST_NAME(),
                     UserNameUpdate=@LoginName, cDateUpdate=GETDATE()
        FROM dbo.GPB_KQBENHPAP k JOIN dbo.GPB_PQ_User u ON u.LoginName=@LoginName
        WHERE k.SoTieuBan=@SoTieuBan AND (k.BSTH=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)) AND u.IsActive=1
          AND k.isKySo=1 AND k.isPhatHanh=1;
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB k
                       JOIN dbo.GPB_PQ_User u ON u.LoginName=@LoginName AND u.IsActive=1
                       WHERE k.SoTieuBan=@SoTieuBan AND (k.IDBacSiTH=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0))
                         AND ((@LoaiKetQua=N'FNA' AND k.Lan=3) OR (@LoaiKetQua=N'GPB' AND k.Lan IN (1,2) AND k.Lan=(SELECT MAX(x.Lan) FROM dbo.GPB_KETQUAGPB x WHERE x.SoTieuBan=k.SoTieuBan AND x.Lan IN (1,2)))))
            THROW 50243, N'Người đăng nhập phải là bác sĩ đọc kết quả.', 1;
        -- The existing publish procedure signs every Lan for a specimen.
        UPDATE k SET isKySo=0, isPhatHanh=0, HostUpdate=HOST_NAME(),
                     UserUpdate=@LoginName, CDateUpdate=GETDATE()
        FROM dbo.GPB_KETQUAGPB k
        WHERE k.SoTieuBan=@SoTieuBan AND k.isKySo=1 AND k.isPhatHanh=1 AND ((@LoaiKetQua=N'FNA' AND k.Lan=3) OR (@LoaiKetQua=N'GPB' AND k.Lan IN (1,2)));
    END;
    IF @@ROWCOUNT < 1 THROW 50247, N'Không thể đưa kết quả về trạng thái chưa ký.', 1;
    UPDATE dbo.GPB_CKS_SIGNATURE_LOG SET CancelStage=4,
        CancelledDate=GETDATE(), CancelledBy=@LoginName,
        HisCompleted=0, HisMessage=N'Đã hủy chữ ký và rút trạng thái phát hành.'
    WHERE LogID=@LogID AND CancelStage=3;
    COMMIT TRANSACTION;
END;

GO
