/*
    PathoSoft v1.3.0
    Them menu Cau hinh ket noi HIS va sao chep quyen tu menu Phan quyen.
    Script co the chay lai nhieu lan.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.GPB_PQ_Group', N'U') IS NULL
       OR OBJECT_ID(N'dbo.GPB_PQ_Function', N'U') IS NULL
       OR OBJECT_ID(N'dbo.GPB_PQ_UserFunctionPermission', N'U') IS NULL
    BEGIN
        THROW 50000, N'Chưa có đủ các bảng phân quyền GPB_PQ_.', 1;
    END;

    DECLARE @GroupID INT;
    DECLARE @FunctionID INT;
    DECLARE @SourceFunctionID INT;

    SELECT @GroupID = G.GroupID
    FROM dbo.GPB_PQ_Group G
    INNER JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
    INNER JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
    WHERE C.CategoryCode = N'catQuanTri'
      AND P.PageCode = N'pageHeThong'
      AND G.GroupCode = N'groupThietBi';

    IF @GroupID IS NULL
    BEGIN
        THROW 50001, N'Không tìm thấy nhóm menu groupThietBi.', 1;
    END;

    SELECT @FunctionID = FunctionID
    FROM dbo.GPB_PQ_Function
    WHERE GroupID = @GroupID
      AND FunctionCode = N'barCauHinhKetNoiHIS';

    IF @FunctionID IS NULL
    BEGIN
        INSERT INTO dbo.GPB_PQ_Function
        (
            GroupID, FunctionCode, FunctionName, FormName, ControlName,
            NamespaceName, AssemblyName, HandlerName, IsVisibleOnMenu,
            DisplayOrder, IsActive, CreatedDate, CreatedBy
        )
        VALUES
        (
            @GroupID, N'barCauHinhKetNoiHIS', N'Kết nối HIS',
            N'frmCauHinhKetNoiHIS', N'barCauHinhKetNoiHIS',
            N'PathoSoft', N'PathoSoft', N'barCauHinhKetNoiHIS_ItemClick',
            1, 2, 1, GETDATE(), N'PathoSoft_v1.3.0'
        );

        SET @FunctionID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.GPB_PQ_Function
        SET FunctionName = N'Kết nối HIS',
            FormName = N'frmCauHinhKetNoiHIS',
            ControlName = N'barCauHinhKetNoiHIS',
            NamespaceName = N'PathoSoft',
            AssemblyName = N'PathoSoft',
            HandlerName = N'barCauHinhKetNoiHIS_ItemClick',
            IsVisibleOnMenu = 1,
            DisplayOrder = 2,
            IsActive = 1,
            UpdatedDate = GETDATE(),
            UpdatedBy = N'PathoSoft_v1.3.0'
        WHERE FunctionID = @FunctionID;
    END;

    /* Chỉ người đang có quyền Phân quyền mới tự động nhận quyền cấu hình HIS. */
    SELECT TOP (1) @SourceFunctionID = FunctionID
    FROM dbo.GPB_PQ_Function
    WHERE FunctionCode = N'btnPhanQuyen'
      AND IsActive = 1
    ORDER BY FunctionID;

    IF @SourceFunctionID IS NOT NULL
    BEGIN
        INSERT INTO dbo.GPB_PQ_UserFunctionPermission
        (
            UserID, FunctionID, IsAllowView, CreatedDate, CreatedBy
        )
        SELECT SourcePermission.UserID,
               @FunctionID,
               SourcePermission.IsAllowView,
               GETDATE(),
               N'PathoSoft_v1.3.0'
        FROM dbo.GPB_PQ_UserFunctionPermission SourcePermission
        WHERE SourcePermission.FunctionID = @SourceFunctionID
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.GPB_PQ_UserFunctionPermission ExistingPermission
              WHERE ExistingPermission.UserID = SourcePermission.UserID
                AND ExistingPermission.FunctionID = @FunctionID
          );
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

SELECT FunctionID, FunctionCode, FunctionName, FormName, ControlName, IsActive
FROM dbo.GPB_PQ_Function
WHERE FunctionCode = N'barCauHinhKetNoiHIS';
GO
