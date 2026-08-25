/*
    PathoSoft v1.1.0 - xoa toan bo chuc nang add/check whitelist

    Dung cho database GPB_PathoSoft da ton tai.
    Luu y: script se xoa vinh vien danh sach thiet bi whitelist va log truy cap
    trong hai bang GPB_SYS_DeviceWhitelist, GPB_SYS_DeviceAccessLog (neu co).
*/
USE [GPB_PathoSoft]
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_SYS_DeviceWhitelist_Save];
    DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_SYS_DeviceWhitelist_SetActive];
    DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_SYS_DeviceWhitelist_List];
    DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_SYS_DeviceWhitelist_Check];

    /* Xoa metadata phan quyen cua cac form/nut whitelist da bi loai khoi ung dung. */
    DECLARE @WhitelistFunctions TABLE
    (
        FunctionID int NOT NULL PRIMARY KEY
    );

    INSERT INTO @WhitelistFunctions (FunctionID)
    SELECT DISTINCT f.FunctionID
    FROM [dbo].[GPB_PQ_Function] AS f
    WHERE f.FunctionCode LIKE N'%Whitelist%'
       OR f.FunctionName LIKE N'%Whitelist%'
       OR f.ControlName = N'barDeviceWhitelist'
       OR f.FormName IN
          (
              N'frmDeviceWhitelist',
              N'frmDeviceWhitelistImportText',
              N'FrmDeviceNotAllowed'
          )
       OR f.HandlerName LIKE N'%DeviceWhitelist%';

    INSERT INTO @WhitelistFunctions (FunctionID)
    SELECT DISTINCT fa.FunctionID
    FROM [dbo].[GPB_PQ_FunctionAction] AS fa
    INNER JOIN [dbo].[GPB_PQ_Action] AS a
        ON a.ActionID = fa.ActionID
    WHERE
        (
            fa.ControlName LIKE N'%Whitelist%'
            OR a.ActionCode LIKE N'%.frmDeviceWhitelist.%'
            OR a.ActionCode LIKE N'%.frmDeviceWhitelistImportText.%'
            OR a.ActionCode LIKE N'%.FrmDeviceNotAllowed.%'
        )
        AND NOT EXISTS
        (
            SELECT 1
            FROM @WhitelistFunctions AS existing
            WHERE existing.FunctionID = fa.FunctionID
        );

    DECLARE @WhitelistFunctionActions TABLE
    (
        FunctionActionID bigint NOT NULL PRIMARY KEY,
        ActionID int NOT NULL
    );

    INSERT INTO @WhitelistFunctionActions (FunctionActionID, ActionID)
    SELECT DISTINCT fa.FunctionActionID, fa.ActionID
    FROM [dbo].[GPB_PQ_FunctionAction] AS fa
    INNER JOIN [dbo].[GPB_PQ_Action] AS a
        ON a.ActionID = fa.ActionID
    WHERE fa.FunctionID IN (SELECT FunctionID FROM @WhitelistFunctions)
       OR fa.ControlName LIKE N'%Whitelist%'
       OR a.ActionCode LIKE N'%.frmDeviceWhitelist.%'
       OR a.ActionCode LIKE N'%.frmDeviceWhitelistImportText.%'
       OR a.ActionCode LIKE N'%.FrmDeviceNotAllowed.%';

    DELETE uap
    FROM [dbo].[GPB_PQ_UserActionPermission] AS uap
    INNER JOIN @WhitelistFunctionActions AS obsolete
        ON obsolete.FunctionActionID = uap.FunctionActionID;

    DELETE fa
    FROM [dbo].[GPB_PQ_FunctionAction] AS fa
    INNER JOIN @WhitelistFunctionActions AS obsolete
        ON obsolete.FunctionActionID = fa.FunctionActionID;

    DELETE ufp
    FROM [dbo].[GPB_PQ_UserFunctionPermission] AS ufp
    INNER JOIN @WhitelistFunctions AS obsolete
        ON obsolete.FunctionID = ufp.FunctionID;

    DELETE f
    FROM [dbo].[GPB_PQ_Function] AS f
    INNER JOIN @WhitelistFunctions AS obsolete
        ON obsolete.FunctionID = f.FunctionID;

    DELETE a
    FROM [dbo].[GPB_PQ_Action] AS a
    WHERE
        (
            a.ActionID IN
            (
                SELECT obsolete.ActionID
                FROM @WhitelistFunctionActions AS obsolete
            )
            OR a.ActionCode LIKE N'%.frmDeviceWhitelist.%'
            OR a.ActionCode LIKE N'%.frmDeviceWhitelistImportText.%'
            OR a.ActionCode LIKE N'%.FrmDeviceNotAllowed.%'
        )
      AND NOT EXISTS
          (
              SELECT 1
              FROM [dbo].[GPB_PQ_FunctionAction] AS fa
              WHERE fa.ActionID = a.ActionID
          );

    DROP TABLE IF EXISTS [dbo].[GPB_SYS_DeviceAccessLog];
    DROP TABLE IF EXISTS [dbo].[GPB_SYS_DeviceWhitelist];

    COMMIT TRANSACTION;
    PRINT N'Da xoa toan bo add/check whitelist, metadata phan quyen va du lieu whitelist cu.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
