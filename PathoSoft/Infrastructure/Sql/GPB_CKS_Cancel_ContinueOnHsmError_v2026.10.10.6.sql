-- File: PathoSoft/Infrastructure/Sql/GPB_CKS_Cancel_ContinueOnHsmError_v2026.10.10.6.sql
-- Version: v2026.10.10.6
-- Updated: 2026-10-10
-- Changes: Store HSM cancellation separately and allow HIS/GPB cancellation after an HSM failure.
-- Run on the local GPB_PathoSoft database before deploying the updated application.
-- HIS stored procedures and HIS schema are unchanged.
USE [GPB_PathoSoft];
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.GPB_CKS_SIGNATURE_LOG',N'U') IS NULL
    THROW 50249, N'Không tìm thấy bảng nhật ký ký số GPB.', 1;
IF COL_LENGTH(N'dbo.GPB_CKS_SIGNATURE_LOG',N'HsmCancelSucceeded') IS NULL
    ALTER TABLE dbo.GPB_CKS_SIGNATURE_LOG ADD HsmCancelSucceeded BIT NULL;
IF COL_LENGTH(N'dbo.GPB_CKS_SIGNATURE_LOG',N'HsmCancelMessage') IS NULL
    ALTER TABLE dbo.GPB_CKS_SIGNATURE_LOG ADD HsmCancelMessage NVARCHAR(4000) NULL;
GO
-- Older versions could only advance past stage 0 after HSM confirmed success.
-- Preserve recorded failures if this script is run again.
UPDATE dbo.GPB_CKS_SIGNATURE_LOG
SET HsmCancelSucceeded=1,
    HsmCancelMessage=ISNULL(HsmCancelMessage,N'HSM đã xác nhận hủy chữ ký trước khi cập nhật luồng hủy.')
WHERE CancelStage BETWEEN 1 AND 4 AND HsmCancelSucceeded IS NULL;
GO
ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Get]
    @SoTieuBan NVARCHAR(100), @LoaiKetQua NVARCHAR(20), @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Doctor NVARCHAR(100), @Reviewer NVARCHAR(100), @IsSigned INT, @IsPublished INT;
    IF UPPER(@LoaiKetQua) = N'PAP'
        SELECT @Doctor=CONVERT(NVARCHAR(100),BSTH), @Reviewer=IDBacSiDuyet, @IsSigned=ISNULL(isKySo,0),
               @IsPublished=ISNULL(isPhatHanh,0)
        FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan=@SoTieuBan;
    ELSE IF UPPER(@LoaiKetQua) IN (N'GPB', N'FNA')
        SELECT TOP (1) @Doctor=CONVERT(NVARCHAR(100),IDBacSiTH), @Reviewer=IDBacSiDuyet,
               @IsSigned=ISNULL(isKySo,0), @IsPublished=ISNULL(isPhatHanh,0)
        FROM dbo.GPB_KETQUAGPB WHERE SoTieuBan=@SoTieuBan AND ((UPPER(@LoaiKetQua)='FNA' AND Lan=3) OR (UPPER(@LoaiKetQua)='GPB' AND Lan IN (1,2))) ORDER BY Lan DESC;
    ELSE THROW 50241, N'Loại kết quả không hợp lệ.', 1;

    IF @IsSigned <> 1 OR @IsPublished <> 1 OR @IsSigned IS NULL
        THROW 50242, N'Chỉ được hủy kết quả đã ký số và phát hành.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_User u
                   WHERE u.LoginName=@LoginName AND u.IsActive=1
                     AND (CONVERT(NVARCHAR(100),u.IDBS)=@Doctor OR CONVERT(NVARCHAR(100),u.IDBS)=@Reviewer OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)))
        THROW 50243, N'Người đăng nhập phải là bác sĩ đọc kết quả.', 1;
    SELECT TOP (1) l.LogID, l.SignedFileUUID, l.ArchivedPdfPath,
           l.IDChiTietChiDinh, l.CancelStage, l.CreatedBy AS SignedBy,
           l.HsmCancelSucceeded, l.HsmCancelMessage,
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
    ORDER BY l.LogID DESC;
END;
GO

ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Advance]
    @LogID BIGINT, @ExpectedStage TINYINT, @NextStage TINYINT,
    @LoginName NVARCHAR(100),
    @HsmCancelSucceeded BIT = NULL, @HsmCancelMessage NVARCHAR(4000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @NextStage <> @ExpectedStage + 1 OR @NextStage NOT BETWEEN 1 AND 3
        THROW 50244, N'Bước hủy ký không hợp lệ.', 1;
    -- Stage 1: HSM attempt completed, regardless of its outcome.
    -- Stage 2: HIS URL revoked. Stage 3: HIS result revoked. Stage 4: GPB cancelled.
    UPDATE l SET CancelStage=@NextStage,
        HsmCancelSucceeded=CASE WHEN @ExpectedStage=0
            THEN ISNULL(@HsmCancelSucceeded,1) ELSE l.HsmCancelSucceeded END,
        HsmCancelMessage=CASE WHEN @ExpectedStage=0
            THEN ISNULL(@HsmCancelMessage,N'HSM đã xác nhận hủy chữ ký.') ELSE l.HsmCancelMessage END
    FROM dbo.GPB_CKS_SIGNATURE_LOG l
    JOIN dbo.GPB_PQ_User u ON u.LoginName=@LoginName AND u.IsActive=1
    WHERE l.LogID=@LogID AND l.CancelStage=@ExpectedStage
      AND l.IsSignedSuccess=1 AND l.CancelledDate IS NULL
      AND ((l.LoaiKetQua=N'PAP' AND EXISTS
             (SELECT 1 FROM dbo.GPB_KQBENHPAP k
              WHERE k.SoTieuBan=l.SoTieuBan AND (k.BSTH=u.IDBS OR k.IDBacSiDuyet=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)) AND k.isKySo=1))
        OR (l.LoaiKetQua IN (N'GPB',N'FNA') AND EXISTS
             (SELECT 1 FROM dbo.GPB_KETQUAGPB k
              WHERE k.SoTieuBan=l.SoTieuBan AND (k.IDBacSiTH=u.IDBS OR k.IDBacSiDuyet=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0))
                AND ((l.LoaiKetQua=N'FNA' AND k.Lan=3) OR (l.LoaiKetQua=N'GPB' AND k.Lan IN (1,2) AND k.Lan=(SELECT MAX(v.Lan) FROM dbo.GPB_KETQUAGPB v WHERE v.SoTieuBan=k.SoTieuBan AND v.Lan IN (1,2)))) AND k.isKySo=1)));
    IF @@ROWCOUNT <> 1 THROW 50245, N'Trạng thái hủy ký đã thay đổi hoặc không đúng bác sĩ.', 1;
END;
GO

ALTER PROCEDURE [dbo].[usp_GPB_CKS_Cancel_Complete]
    @LogID BIGINT, @LoginName NVARCHAR(100), @PdfDeleted BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @PdfDeleted IS NOT NULL AND @PdfDeleted <> 1
        THROW 50248, N'Chưa xác nhận xóa PDF ký số lưu trữ.', 1;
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
        WHERE k.SoTieuBan=@SoTieuBan AND (k.BSTH=u.IDBS OR k.IDBacSiDuyet=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0)) AND u.IsActive=1
          AND k.isKySo=1 AND k.isPhatHanh=1;
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.GPB_KETQUAGPB k
                       JOIN dbo.GPB_PQ_User u ON u.LoginName=@LoginName AND u.IsActive=1
                       WHERE k.SoTieuBan=@SoTieuBan AND (k.IDBacSiTH=u.IDBS OR k.IDBacSiDuyet=u.IDBS OR EXISTS (SELECT 1 FROM dbo.GPB_DM_BACSI b JOIN dbo.GPB_DM_PHANLOAINHANVIEN p ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien WHERE b.IDBS=u.IDBS AND b.TinhTrang=0 AND p.MaPhanLoai='BACSI_TRUONGKHOA' AND p.TinhTrang=0))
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
        HisCompleted=0,
        HisMessage=N'Đã hủy trạng thái ký số/phát hành tại GPB và rút trạng thái HIS (nếu có).'
            + CASE WHEN @PdfDeleted=1 THEN N' Đã xóa PDF ký số lưu trữ.' ELSE N'' END
            + CASE WHEN HsmCancelSucceeded=1 THEN N' HSM đã xác nhận hủy chữ ký.'
                   ELSE N' HSM chưa xác nhận hủy chữ ký. ' + ISNULL(HsmCancelMessage,N'') END
    WHERE LogID=@LogID AND CancelStage=3;
    COMMIT TRANSACTION;
END;
GO
