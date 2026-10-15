-- File: database/GPB_CKS_UserMapping_Admin_v2026.10.14.18.sql
-- Version: v2026.10.14.18
-- Updated: 2026-10-14
-- Changes: Independent admin user-mapping APIs and menu registration.
-- Run on the GPB database before deploying the rebuilt application.
-- Existing GPB_CKS_USER_MAPPING rows and self-service/runtime SPs are preserved.
-- First registration grants this function to active users already allowed to open
-- btnPhanQuyen. Reruns preserve explicit grants/denies of the new function.
-- Further delegation/revocation uses the existing Phan quyen screen.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER FUNCTION dbo.ufn_GPB_CKS_UserMapping_CanManage
(
    @ActorLoginName NVARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Allowed BIT = 0;
    IF EXISTS
    (
        SELECT 1
        FROM dbo.GPB_PQ_User u
        INNER JOIN dbo.GPB_PQ_UserFunctionPermission r ON r.UserID = u.UserID AND r.IsAllowView = 1
        INNER JOIN dbo.GPB_PQ_Function f ON f.FunctionID = r.FunctionID AND f.IsActive = 1
        INNER JOIN dbo.GPB_PQ_Group g ON g.GroupID = f.GroupID AND g.IsActive = 1
        INNER JOIN dbo.GPB_PQ_Page p ON p.PageID = g.PageID AND p.IsActive = 1
        INNER JOIN dbo.GPB_PQ_Category c ON c.CategoryID = p.CategoryID AND c.IsActive = 1
        WHERE u.LoginName = @ActorLoginName AND u.IsActive = 1
          AND f.ControlName = N'barCauHinhMappingKySo'
    ) SET @Allowed = 1;
    RETURN @Allowed;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_UserMapping_CanManage
    @ActorLoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dbo.ufn_GPB_CKS_UserMapping_CanManage(@ActorLoginName) AS CanManage;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_UserMapping_AdminUsers
    @ActorLoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.ufn_GPB_CKS_UserMapping_CanManage(@ActorLoginName) = 0
        THROW 52320, N'Bạn không có quyền cấu hình mapping ký số cho người dùng.', 1;
    -- User selection contains no passwords, tokens or mapping credentials.
    SELECT u.UserID, u.LoginName,
        COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), N''), NULLIF(u.UserName, N''), u.LoginName) AS FullName,
        u.IsActive,
        CONVERT(BIT, CASE WHEN m.LoginName IS NULL THEN 0 ELSE 1 END) AS HasMapping,
        ISNULL(m.IsActive, CONVERT(BIT, 0)) AS MappingIsActive
    FROM dbo.GPB_PQ_User u
    LEFT JOIN dbo.GPB_CKS_USER_MAPPING m ON m.LoginName = u.LoginName
    ORDER BY u.LoginName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_UserMapping_AdminGet
    @ActorLoginName NVARCHAR(100), @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.ufn_GPB_CKS_UserMapping_CanManage(@ActorLoginName) = 0
        THROW 52320, N'Bạn không có quyền cấu hình mapping ký số cho người dùng.', 1;
    SET @LoginName = LTRIM(RTRIM(ISNULL(@LoginName, N'')));
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WHERE LoginName = @LoginName)
        THROW 52321, N'Không tìm thấy người dùng PathoSoft được chọn để mapping.', 1;
    EXEC dbo.usp_GPB_CKS_UserMapping_Get @LoginName = @LoginName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_UserMapping_AdminSave
    @ActorLoginName NVARCHAR(100),
    @LoginName NVARCHAR(100), @SsoUserName NVARCHAR(200),
    @SsoPassword NVARCHAR(500), @MappingType NVARCHAR(100),
    @MappingUserId NVARCHAR(200), @UserFullName NVARCHAR(300) = NULL,
    @CCCD NVARCHAR(50) = NULL, @SignatureType INT = NULL,
    @SignatureUserName NVARCHAR(200) = NULL,
    @SignaturePassword NVARCHAR(500) = NULL,
    @UserIsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @ActorLoginName = LTRIM(RTRIM(ISNULL(@ActorLoginName, N'')));
    SET @LoginName = LTRIM(RTRIM(ISNULL(@LoginName, N'')));
    IF dbo.ufn_GPB_CKS_UserMapping_CanManage(@ActorLoginName) = 0
        THROW 52320, N'Bạn không có quyền cấu hình mapping ký số cho người dùng.', 1;
    IF @SignatureType IS NOT NULL AND @SignatureType <= 0
        THROW 52322, N'Signature type phải là số nguyên dương hoặc để trống.', 1;
    IF (NULLIF(LTRIM(RTRIM(@SignatureUserName)), N'') IS NULL AND ISNULL(@SignaturePassword, N'') <> N'')
       OR (NULLIF(LTRIM(RTRIM(@SignatureUserName)), N'') IS NOT NULL AND ISNULL(@SignaturePassword, N'') = N'')
        THROW 52323, N'Vui lòng nhập đầy đủ tài khoản và mật khẩu HSM.', 1;
    SET @SsoUserName = LTRIM(RTRIM(ISNULL(@SsoUserName, N'')));
    SET @SsoPassword = ISNULL(@SsoPassword, N'');
    SET @MappingType = LTRIM(RTRIM(ISNULL(@MappingType, N'')));
    SET @MappingUserId = LTRIM(RTRIM(ISNULL(@MappingUserId, N'')));
    IF NULLIF(LTRIM(RTRIM(@LoginName)), N'') IS NULL OR
       @MappingType NOT IN (N'HISUserId', N'HISNhanVienId', N'HISLogin',
                            N'HISPatientId', N'HINNOUserId') OR
       @MappingUserId = N'' OR NULLIF(LTRIM(RTRIM(@UserFullName)), N'') IS NULL
        THROW 50002, N'Thông tin ánh xạ hoặc họ tên người ký không hợp lệ.', 1;
    IF @MappingType IN (N'HISUserId', N'HISNhanVienId', N'HISPatientId')
       AND (TRY_CONVERT(BIGINT, @MappingUserId) IS NULL OR TRY_CONVERT(BIGINT, @MappingUserId) <= 0)
        THROW 50003, N'Mã ánh xạ HIS phải là số nguyên dương.', 1;
    IF (NULLIF(LTRIM(RTRIM(@SsoUserName)), N'') IS NULL AND @SsoPassword <> N'') OR
       (NULLIF(LTRIM(RTRIM(@SsoUserName)), N'') IS NOT NULL AND @SsoPassword = N'')
        THROW 50004, N'Phải nhập đủ tài khoản và mật khẩu SSO riêng.', 1;
    IF @SsoUserName = N'' AND NOT EXISTS
       (SELECT 1 FROM dbo.GPB_CKS_SETTING WHERE SettingID = 1
        AND NULLIF(LTRIM(RTRIM(SystemSsoUserName)), N'') IS NOT NULL
        AND NULLIF(SystemSsoPassword, N'') IS NOT NULL)
        THROW 50005, N'Chưa cấu hình tài khoản SSO hệ thống.', 1;

    BEGIN TRY
    BEGIN TRANSACTION;
    IF dbo.ufn_GPB_CKS_UserMapping_CanManage(@ActorLoginName) = 0
        THROW 52320, N'Quyền cấu hình mapping ký số đã thay đổi. Vui lòng tải lại.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_User WITH (UPDLOCK, HOLDLOCK) WHERE LoginName = @LoginName)
        THROW 52321, N'Không tìm thấy người dùng PathoSoft được chọn để mapping.', 1;
    IF EXISTS (SELECT 1 FROM dbo.GPB_CKS_USER_MAPPING WITH (UPDLOCK, HOLDLOCK)
               WHERE LoginName=@LoginName)
        UPDATE dbo.GPB_CKS_USER_MAPPING
        SET SsoUserName=@SsoUserName, SsoPassword=@SsoPassword,
            MappingType=@MappingType, MappingUserId=@MappingUserId,
            UserFullName=@UserFullName, CCCD=@CCCD, SignatureType=@SignatureType,
            SignatureUserName=@SignatureUserName, SignaturePassword=@SignaturePassword,
            IsActive=@UserIsActive, UpdatedDate=GETDATE(), UpdatedBy=@ActorLoginName
        WHERE LoginName=@LoginName;
    ELSE
        INSERT dbo.GPB_CKS_USER_MAPPING
            (LoginName, SsoUserName, SsoPassword, MappingType, MappingUserId,
             UserFullName, CCCD, SignatureType, SignatureUserName,
             SignaturePassword, IsActive, UpdatedDate, UpdatedBy)
        VALUES
            (@LoginName, @SsoUserName, @SsoPassword, @MappingType, @MappingUserId,
             @UserFullName, @CCCD, @SignatureType, @SignatureUserName,
             @SignaturePassword, @UserIsActive, GETDATE(), @ActorLoginName);
    COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- Register under the existing He thong / Nguoi dung permission hierarchy.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @PageID INT, @GroupID INT, @FunctionID INT, @IsNew BIT = 0;
    SELECT TOP (1) @PageID = p.PageID
    FROM dbo.GPB_PQ_Page p INNER JOIN dbo.GPB_PQ_Category c ON c.CategoryID = p.CategoryID
    WHERE p.PageCode = N'pageHeThong' AND p.IsActive = 1 AND c.IsActive = 1
    ORDER BY p.PageID;
    IF @PageID IS NULL
        THROW 52324, N'Chưa có menu Hệ thống trong danh mục phân quyền. Đồng bộ menu trước rồi chạy lại script.', 1;

    SELECT TOP (1) @GroupID = GroupID FROM dbo.GPB_PQ_Group WITH (UPDLOCK, HOLDLOCK)
    WHERE PageID = @PageID AND GroupCode = N'groupNguoiDung';
    IF @GroupID IS NULL
    BEGIN
        INSERT dbo.GPB_PQ_Group (PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedDate, CreatedBy)
        VALUES (@PageID, N'groupNguoiDung', N'Người dùng', 10, 1, GETDATE(), SUSER_SNAME());
        SET @GroupID = CONVERT(INT, SCOPE_IDENTITY());
    END;

    IF (SELECT COUNT(*) FROM dbo.GPB_PQ_Function
        WHERE ControlName = N'barCauHinhMappingKySo' OR FunctionCode = N'barCauHinhMappingKySo') > 1
        THROW 52325, N'Chức năng Mapping ký số đang bị trùng trong danh mục phân quyền.', 1;
    SELECT @FunctionID = FunctionID FROM dbo.GPB_PQ_Function WITH (UPDLOCK, HOLDLOCK)
    WHERE ControlName = N'barCauHinhMappingKySo' OR FunctionCode = N'barCauHinhMappingKySo';
    IF @FunctionID IS NULL
    BEGIN
        INSERT dbo.GPB_PQ_Function (GroupID, FunctionCode, FunctionName, FormName, ControlName,
            NamespaceName, AssemblyName, HandlerName, IsVisibleOnMenu, DisplayOrder, IsActive, CreatedDate, CreatedBy)
        VALUES (@GroupID, N'barCauHinhMappingKySo', N'Mapping ký số', N'frmCauHinhMappingKySo',
            N'barCauHinhMappingKySo', N'PathoSoft', N'PathoSoft', N'barCauHinhMappingKySo_ItemClick',
            1, 15, 1, GETDATE(), SUSER_SNAME());
        SET @FunctionID = CONVERT(INT, SCOPE_IDENTITY());
        SET @IsNew = 1;
    END
    ELSE
        UPDATE dbo.GPB_PQ_Function
        SET GroupID = @GroupID, FunctionName = N'Mapping ký số', FormName = N'frmCauHinhMappingKySo',
            ControlName = N'barCauHinhMappingKySo', NamespaceName = N'PathoSoft', AssemblyName = N'PathoSoft',
            HandlerName = N'barCauHinhMappingKySo_ItemClick', IsVisibleOnMenu = 1,
            UpdatedDate = GETDATE(), UpdatedBy = SUSER_SNAME()
        WHERE FunctionID = @FunctionID;

    IF @IsNew = 1
        INSERT dbo.GPB_PQ_UserFunctionPermission (UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy)
        SELECT DISTINCT u.UserID, @FunctionID, 1, GETDATE(), SUSER_SNAME()
        FROM dbo.GPB_PQ_User u
        INNER JOIN dbo.GPB_PQ_UserFunctionPermission r ON r.UserID = u.UserID AND r.IsAllowView = 1
        INNER JOIN dbo.GPB_PQ_Function f ON f.FunctionID = r.FunctionID AND f.IsActive = 1
        WHERE u.IsActive = 1 AND f.ControlName = N'btnPhanQuyen'
          AND NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_UserFunctionPermission currentGrant
              WHERE currentGrant.UserID = u.UserID AND currentGrant.FunctionID = @FunctionID);

    COMMIT TRANSACTION;
    SELECT @FunctionID AS FunctionID, N'barCauHinhMappingKySo' AS ControlName,
        (SELECT COUNT(*) FROM dbo.GPB_PQ_UserFunctionPermission
         WHERE FunctionID = @FunctionID AND IsAllowView = 1) AS SoUserDuocCapQuyen;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
