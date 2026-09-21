/*
    PathoSoft v1.7.0 - Tich hop Cong Ky So Benh Vien 175.
    - Cau hinh API chung va tai khoan ky theo LoginName.
    - Luu vet tung lan ky va trang thai cap nhat HIS.
    - Phat hanh ket qua GPB/FNA/PAP sau khi ky thanh cong.
    Script co the chay lai nhieu lan.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.GPB_CKS_SETTING', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_CKS_SETTING
        (
            SettingID INT NOT NULL CONSTRAINT PK_GPB_CKS_SETTING PRIMARY KEY,
            SsoApiUrl NVARCHAR(500) NOT NULL,
            HsmApiUrl NVARCHAR(500) NOT NULL,
            ClientId NVARCHAR(200) NOT NULL,
            ClientSecret NVARCHAR(500) NOT NULL,
            Scope NVARCHAR(500) NOT NULL,
            AppSignature NVARCHAR(200) NULL,
            Reason NVARCHAR(500) NULL,
            PositionIsFindText BIT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_FindText DEFAULT (0),
            SignaturePosition NVARCHAR(500) NULL,
            IsInitialSignature BIT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_Initial DEFAULT (0),
            SignaturePercent INT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_Percent DEFAULT (100),
            SignaturePage INT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_Page DEFAULT (1),
            SignatureCoordinates NVARCHAR(100) NULL,
            AllowInvalidSsl BIT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_InvalidSsl DEFAULT (0),
            TimeoutSeconds INT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_Timeout DEFAULT (120),
            IsActive BIT NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_Active DEFAULT (1),
            UpdatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_CKS_SETTING_UpdatedDate DEFAULT (GETDATE()),
            UpdatedBy NVARCHAR(100) NULL
        );
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.GPB_CKS_SETTING WHERE SettingID = 1)
    BEGIN
        INSERT dbo.GPB_CKS_SETTING
        (
            SettingID, SsoApiUrl, HsmApiUrl, ClientId, ClientSecret, Scope,
            AppSignature, Reason, PositionIsFindText, SignaturePosition,
            IsInitialSignature, SignaturePercent, SignaturePage,
            SignatureCoordinates, AllowInvalidSsl, TimeoutSeconds, IsActive,
            UpdatedBy
        )
        VALUES
        (
            1, N'https://sso.benhvien175.vn', N'https://192.1.1.146:1759',
            N'hsm-local-1759', N'hsm_secret', N'hsm_api offline_access',
            NULL, N'Ký và phát hành kết quả giải phẫu bệnh', 0, NULL,
            0, 100, 1, N'200,200', 0, 120, 1, N'PathoSoft_v1.7.0'
        );
    END;

    IF OBJECT_ID(N'dbo.GPB_CKS_USER_MAPPING', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_CKS_USER_MAPPING
        (
            LoginName NVARCHAR(100) NOT NULL CONSTRAINT PK_GPB_CKS_USER_MAPPING PRIMARY KEY,
            SsoUserName NVARCHAR(200) NOT NULL,
            SsoPassword NVARCHAR(500) NOT NULL,
            MappingType NVARCHAR(100) NOT NULL,
            MappingUserId NVARCHAR(200) NOT NULL,
            UserFullName NVARCHAR(300) NULL,
            CCCD NVARCHAR(50) NULL,
            SignatureType INT NULL,
            SignatureUserName NVARCHAR(200) NULL,
            SignaturePassword NVARCHAR(500) NULL,
            IsActive BIT NOT NULL CONSTRAINT DF_GPB_CKS_USER_MAPPING_Active DEFAULT (1),
            UpdatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_CKS_USER_MAPPING_UpdatedDate DEFAULT (GETDATE()),
            UpdatedBy NVARCHAR(100) NULL
        );
    END;

    IF OBJECT_ID(N'dbo.GPB_CKS_SIGNATURE_LOG', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GPB_CKS_SIGNATURE_LOG
        (
            LogID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GPB_CKS_SIGNATURE_LOG PRIMARY KEY,
            SoTieuBan NVARCHAR(100) NOT NULL,
            LoaiKetQua NVARCHAR(20) NOT NULL,
            IDChiTietChiDinh BIGINT NULL,
            UnsignedPdfPath NVARCHAR(1000) NULL,
            SignedPdfPath NVARCHAR(1000) NULL,
            SignedUUID NVARCHAR(200) NULL,
            SignatureType INT NULL,
            BillCode NVARCHAR(200) NULL,
            BillDate DATETIME NULL,
            Certificate NVARCHAR(MAX) NULL,
            ResponseCode NVARCHAR(100) NULL,
            ResponseMessage NVARCHAR(MAX) NULL,
            IsSignedSuccess BIT NOT NULL,
            HisCompleted BIT NOT NULL CONSTRAINT DF_GPB_CKS_SIGNATURE_LOG_His DEFAULT (0),
            HisMessage NVARCHAR(MAX) NULL,
            CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_CKS_SIGNATURE_LOG_Date DEFAULT (GETDATE()),
            CreatedBy NVARCHAR(100) NULL
        );
        CREATE INDEX IX_GPB_CKS_SIGNATURE_LOG_SoTieuBan
            ON dbo.GPB_CKS_SIGNATURE_LOG(SoTieuBan, CreatedDate DESC);
    END;

    IF COL_LENGTH(N'dbo.GPB_KETQUAGPB', N'isKySo') IS NULL
        ALTER TABLE dbo.GPB_KETQUAGPB ADD isKySo INT NULL;

    IF COL_LENGTH(N'dbo.GPB_KQBENHPAP', N'isKySo') IS NULL
        ALTER TABLE dbo.GPB_KQBENHPAP ADD isKySo INT NULL;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_Setting_Get
    @LoginName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.SsoApiUrl, s.HsmApiUrl, s.ClientId, s.ClientSecret, s.Scope,
           ISNULL(s.AppSignature, N'') AS AppSignature,
           ISNULL(s.Reason, N'') AS Reason,
           s.PositionIsFindText, ISNULL(s.SignaturePosition, N'') AS SignaturePosition,
           s.IsInitialSignature, s.SignaturePercent, s.SignaturePage,
           ISNULL(s.SignatureCoordinates, N'') AS SignatureCoordinates,
           s.AllowInvalidSsl, s.TimeoutSeconds, s.IsActive,
           ISNULL(u.LoginName, @LoginName) AS LoginName,
           ISNULL(u.SsoUserName, @LoginName) AS SsoUserName,
           ISNULL(u.SsoPassword, N'') AS SsoPassword,
           ISNULL(u.MappingType, N'HISLogin') AS MappingType,
           ISNULL(u.MappingUserId, @LoginName) AS MappingUserId,
           ISNULL(u.UserFullName, N'') AS UserFullName,
           ISNULL(u.CCCD, N'') AS CCCD,
           u.SignatureType,
           ISNULL(u.SignatureUserName, N'') AS SignatureUserName,
           ISNULL(u.SignaturePassword, N'') AS SignaturePassword,
           ISNULL(u.IsActive, CONVERT(BIT, 1)) AS UserIsActive
    FROM dbo.GPB_CKS_SETTING s
    LEFT JOIN dbo.GPB_CKS_USER_MAPPING u ON u.LoginName = @LoginName
    WHERE s.SettingID = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_Setting_Save
    @SsoApiUrl NVARCHAR(500), @HsmApiUrl NVARCHAR(500),
    @ClientId NVARCHAR(200), @ClientSecret NVARCHAR(500), @Scope NVARCHAR(500),
    @AppSignature NVARCHAR(200), @Reason NVARCHAR(500),
    @PositionIsFindText BIT, @SignaturePosition NVARCHAR(500),
    @IsInitialSignature BIT, @SignaturePercent INT, @SignaturePage INT,
    @SignatureCoordinates NVARCHAR(100), @AllowInvalidSsl BIT,
    @TimeoutSeconds INT, @IsActive BIT,
    @LoginName NVARCHAR(100), @SsoUserName NVARCHAR(200),
    @SsoPassword NVARCHAR(500), @MappingType NVARCHAR(100),
    @MappingUserId NVARCHAR(200), @UserFullName NVARCHAR(300), @CCCD NVARCHAR(50),
    @SignatureType INT = NULL, @SignatureUserName NVARCHAR(200) = NULL,
    @SignaturePassword NVARCHAR(500) = NULL, @UserIsActive BIT,
    @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    UPDATE dbo.GPB_CKS_SETTING
    SET SsoApiUrl=@SsoApiUrl, HsmApiUrl=@HsmApiUrl, ClientId=@ClientId,
        ClientSecret=@ClientSecret, Scope=@Scope, AppSignature=@AppSignature,
        Reason=@Reason, PositionIsFindText=@PositionIsFindText,
        SignaturePosition=@SignaturePosition, IsInitialSignature=@IsInitialSignature,
        SignaturePercent=@SignaturePercent, SignaturePage=@SignaturePage,
        SignatureCoordinates=@SignatureCoordinates, AllowInvalidSsl=@AllowInvalidSsl,
        TimeoutSeconds=@TimeoutSeconds, IsActive=@IsActive,
        UpdatedDate=GETDATE(), UpdatedBy=@UpdatedBy
    WHERE SettingID=1;

    MERGE dbo.GPB_CKS_USER_MAPPING AS target
    USING (SELECT @LoginName AS LoginName) AS source
       ON target.LoginName=source.LoginName
    WHEN MATCHED THEN UPDATE SET
        SsoUserName=@SsoUserName, SsoPassword=@SsoPassword,
        MappingType=@MappingType, MappingUserId=@MappingUserId,
        UserFullName=@UserFullName, CCCD=@CCCD, SignatureType=@SignatureType,
        SignatureUserName=@SignatureUserName, SignaturePassword=@SignaturePassword,
        IsActive=@UserIsActive, UpdatedDate=GETDATE(), UpdatedBy=@UpdatedBy
    WHEN NOT MATCHED THEN INSERT
        (LoginName,SsoUserName,SsoPassword,MappingType,MappingUserId,UserFullName,
         CCCD,SignatureType,SignatureUserName,SignaturePassword,IsActive,UpdatedBy)
        VALUES
        (@LoginName,@SsoUserName,@SsoPassword,@MappingType,@MappingUserId,@UserFullName,
         @CCCD,@SignatureType,@SignatureUserName,@SignaturePassword,@UserIsActive,@UpdatedBy);

    COMMIT TRANSACTION;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_SignatureLog_Insert
    @SoTieuBan NVARCHAR(100), @LoaiKetQua NVARCHAR(20),
    @IDChiTietChiDinh BIGINT = NULL, @UnsignedPdfPath NVARCHAR(1000) = NULL,
    @SignedPdfPath NVARCHAR(1000) = NULL, @SignedUUID NVARCHAR(200) = NULL,
    @SignatureType INT = NULL, @BillCode NVARCHAR(200) = NULL,
    @BillDate DATETIME = NULL, @Certificate NVARCHAR(MAX) = NULL,
    @ResponseCode NVARCHAR(100) = NULL, @ResponseMessage NVARCHAR(MAX) = NULL,
    @IsSignedSuccess BIT, @HisCompleted BIT, @CreatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.GPB_CKS_SIGNATURE_LOG
    (SoTieuBan,LoaiKetQua,IDChiTietChiDinh,UnsignedPdfPath,SignedPdfPath,SignedUUID,
     SignatureType,BillCode,BillDate,Certificate,ResponseCode,ResponseMessage,
     IsSignedSuccess,HisCompleted,CreatedBy)
    VALUES
    (@SoTieuBan,@LoaiKetQua,@IDChiTietChiDinh,@UnsignedPdfPath,@SignedPdfPath,@SignedUUID,
     @SignatureType,@BillCode,@BillDate,@Certificate,@ResponseCode,@ResponseMessage,
     @IsSignedSuccess,@HisCompleted,@CreatedBy);
    SELECT CONVERT(BIGINT,SCOPE_IDENTITY());
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_SignatureLog_UpdateHis
    @LogID BIGINT, @HisCompleted BIT, @HisMessage NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.GPB_CKS_SIGNATURE_LOG
    SET HisCompleted=@HisCompleted, HisMessage=@HisMessage
    WHERE LogID=@LogID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_CKS_PhatHanhKetQua
    @SoTieuBan NVARCHAR(100), @LoaiKetQua NVARCHAR(20), @UpdatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    IF UPPER(@LoaiKetQua)=N'PAP'
    BEGIN
        UPDATE dbo.GPB_KQBENHPAP
        SET isPhatHanh=1, isKySo=1, pDate=GETDATE(),
            HostUpdate=HOST_NAME(), UserNameUpdate=@UpdatedBy, cDateUpdate=GETDATE()
        WHERE SoTieuBan=@SoTieuBan;
        IF @@ROWCOUNT=0 THROW 50170, N'Không tìm thấy kết quả PAP để phát hành.', 1;
    END
    ELSE
    BEGIN
        UPDATE dbo.GPB_KETQUAGPB
        SET isPhatHanh=1, isKySo=1, UserUpdate=@UpdatedBy,
            HostUpdate=HOST_NAME(), CDateUpdate=GETDATE()
        WHERE SoTieuBan=@SoTieuBan;
        IF @@ROWCOUNT=0 THROW 50171, N'Không tìm thấy kết quả GPB/FNA để phát hành.', 1;
    END;

    COMMIT TRANSACTION;
END;
GO

BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.GPB_PQ_Function',N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.GPB_PQ_Group',N'U') IS NOT NULL
    BEGIN
        DECLARE @GroupID INT, @FunctionID INT, @SourceFunctionID INT;
        SELECT @GroupID=g.GroupID
        FROM dbo.GPB_PQ_Group g
        JOIN dbo.GPB_PQ_Page p ON p.PageID=g.PageID
        JOIN dbo.GPB_PQ_Category c ON c.CategoryID=p.CategoryID
        WHERE c.CategoryCode=N'catQuanTri' AND p.PageCode=N'pageHeThong'
          AND g.GroupCode=N'groupThietBi';

        SELECT @FunctionID=FunctionID FROM dbo.GPB_PQ_Function
        WHERE FunctionCode=N'barCauHinhKySo';

        IF @GroupID IS NOT NULL AND @FunctionID IS NULL
        BEGIN
            INSERT dbo.GPB_PQ_Function
            (GroupID,FunctionCode,FunctionName,FormName,ControlName,NamespaceName,
             AssemblyName,HandlerName,IsVisibleOnMenu,DisplayOrder,IsActive,CreatedDate,CreatedBy)
            VALUES
            (@GroupID,N'barCauHinhKySo',N'Cấu hình ký số',N'frmCauHinhKySo',
             N'barCauHinhKySo',N'PathoSoft',N'PathoSoft',N'barCauHinhKySo_ItemClick',
             1,3,1,GETDATE(),N'PathoSoft_v1.7.0');
            SET @FunctionID=CONVERT(INT,SCOPE_IDENTITY());
        END;

        SELECT TOP(1) @SourceFunctionID=FunctionID FROM dbo.GPB_PQ_Function
        WHERE FunctionCode=N'barCauHinhKetNoiHIS' AND IsActive=1;

        IF @FunctionID IS NOT NULL AND @SourceFunctionID IS NOT NULL
           AND OBJECT_ID(N'dbo.GPB_PQ_UserFunctionPermission',N'U') IS NOT NULL
        BEGIN
            INSERT dbo.GPB_PQ_UserFunctionPermission
            (UserID,FunctionID,IsAllowView,CreatedDate,CreatedBy)
            SELECT p.UserID,@FunctionID,p.IsAllowView,GETDATE(),N'PathoSoft_v1.7.0'
            FROM dbo.GPB_PQ_UserFunctionPermission p
            WHERE p.FunctionID=@SourceFunctionID
              AND NOT EXISTS
              (SELECT 1 FROM dbo.GPB_PQ_UserFunctionPermission x
               WHERE x.UserID=p.UserID AND x.FunctionID=@FunctionID);
        END;
    END;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
