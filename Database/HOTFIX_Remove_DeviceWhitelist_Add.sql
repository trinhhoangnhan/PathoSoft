/*
    PathoSoft - xóa chức năng thêm/sửa whitelist khỏi database hiện hữu.

    Giữ nguyên:
      - dữ liệu dbo.GPB_SYS_DeviceWhitelist;
      - kiểm tra thiết bị khi khởi động;
      - lịch sử dbo.GPB_SYS_DeviceAccessLog;
      - xem danh sách và khóa/mở khóa thiết bị đã tồn tại.
*/
USE [GPB_PathoSoft]
GO

SET NOCOUNT ON
SET XACT_ABORT ON
GO

DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_SYS_DeviceWhitelist_Save]
GO

BEGIN TRY
    BEGIN TRANSACTION

    DECLARE @ObsoleteFunctionActions TABLE
    (
        FunctionActionID BIGINT PRIMARY KEY,
        ActionID INT NOT NULL
    )

    INSERT INTO @ObsoleteFunctionActions (FunctionActionID, ActionID)
    SELECT fa.FunctionActionID, fa.ActionID
    FROM dbo.GPB_PQ_FunctionAction AS fa
    INNER JOIN dbo.GPB_PQ_Action AS a ON a.ActionID = fa.ActionID
    WHERE a.ActionCode LIKE N'PathoSoft.frmDeviceWhitelistImportText.%'
       OR (
            a.ActionCode LIKE N'PathoSoft.frmDeviceWhitelist.%'
            AND fa.ControlName IN
            (
                N'btnAddFromText',
                N'btnNew',
                N'btnGetCurrentDevice',
                N'btnSave'
            )
       )

    DELETE uap
    FROM dbo.GPB_PQ_UserActionPermission AS uap
    INNER JOIN @ObsoleteFunctionActions AS obsolete
        ON obsolete.FunctionActionID = uap.FunctionActionID

    DELETE fa
    FROM dbo.GPB_PQ_FunctionAction AS fa
    INNER JOIN @ObsoleteFunctionActions AS obsolete
        ON obsolete.FunctionActionID = fa.FunctionActionID

    DELETE a
    FROM dbo.GPB_PQ_Action AS a
    WHERE a.ActionID IN (SELECT ActionID FROM @ObsoleteFunctionActions)
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.GPB_PQ_FunctionAction AS fa
          WHERE fa.ActionID = a.ActionID
      )

    COMMIT TRANSACTION
    PRINT N'Đã xóa procedure ghi whitelist và metadata phân quyền của các nút thêm/sửa.'
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH
GO
