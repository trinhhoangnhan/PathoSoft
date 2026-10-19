-- File: database/01_GPB_PQ_MenuSync_SysAdmin_v2026.10.18.11.sql
-- Version: v2026.10.18.11
-- Updated: 2026-10-18
-- Chạy trên DATABASE GPB, SQL Server 2017. Không chạy trên HIS.
-- Giữ nguyên schema, ID và quyền của user khác. Không xóa menu/action cũ.
-- Tài khoản mẫu: SysAdmin / SysAdmin@2026! (đổi mật khẩu sau lần đăng nhập đầu).
-- Passwork được mã hóa đúng Uit.it_Encryt.EncryptMD5(password, true) hiện hành.
-- Chạy lại KHÔNG ghi đè mật khẩu, IDBS hoặc MaNhanVien của SysAdmin đã có.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF OBJECT_ID(N'dbo.GPB_PQ_User',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_Category',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_Page',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_Group',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_Function',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_Action',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_FunctionAction',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_UserFunctionPermission',N'U') IS NULL
   OR OBJECT_ID(N'dbo.GPB_PQ_UserActionPermission',N'U') IS NULL
    THROW 51000,N'Không tìm thấy đầy đủ bảng phân quyền GPB_PQ trên database hiện tại.',1;

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.usp_GPB_PQ_SysAdmin_EnsureAndGrant_V11
    @InitialPasswork varchar(255)=NULL,
    @Actor nvarchar(100)=N''SYSTEM'',
    @UserID int=NULL OUTPUT,
    @MenuGrantCount int=NULL OUTPUT,
    @ActionGrantCount int=NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @OwnTran bit=CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END,@LockResult int;
    BEGIN TRY
        IF @OwnTran=1 BEGIN TRANSACTION;
        EXEC @LockResult=sys.sp_getapplock @Resource=N''GPB_PQ_MENU_SYNC_V11'',
            @LockMode=N''Exclusive'',@LockOwner=N''Transaction'',@LockTimeout=30000;
        IF @LockResult<0 THROW 51001,N''Đang có phiên đồng bộ phân quyền khác. Hãy thử lại.'',1;
        IF (SELECT COUNT(*) FROM dbo.GPB_PQ_User WITH(UPDLOCK,HOLDLOCK)
            WHERE UPPER(LTRIM(RTRIM(LoginName)))=N''SYSADMIN'')>1
            THROW 51002,N''Trùng tài khoản SysAdmin trong GPB_PQ_User. Cần xử lý trùng trước khi đồng bộ.'',1;
        SET @UserID=NULL;
        SELECT @UserID=UserID FROM dbo.GPB_PQ_User WITH(UPDLOCK,HOLDLOCK)
            WHERE UPPER(LTRIM(RTRIM(LoginName)))=N''SYSADMIN'';
        IF @UserID IS NULL
        BEGIN
            IF NULLIF(@InitialPasswork,'''') IS NULL
                THROW 51003,N''Chưa có SysAdmin. Hãy chạy script 01_GPB_PQ_MenuSync_SysAdmin_v2026.10.18.11.sql trước.'',1;
            INSERT dbo.GPB_PQ_User(LoginName,UserName,FullName,IsActive,CreatedDate,CreatedBy,Passwork,ChoPhepGhiDe)
            VALUES(N''SysAdmin'',N''SysAdmin'',N''Quản trị hệ thống'',1,GETDATE(),@Actor,@InitialPasswork,1);
            SET @UserID=CONVERT(int,SCOPE_IDENTITY());
        END
        -- Chỉ kích hoạt tài khoản quản trị được yêu cầu, không thay đổi định danh bác sĩ/mật khẩu cũ.
        UPDATE dbo.GPB_PQ_User SET IsActive=1,ChoPhepGhiDe=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor
            WHERE UserID=@UserID;
        UPDATE dbo.GPB_PQ_UserFunctionPermission SET IsAllowView=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor
            WHERE UserID=@UserID AND IsAllowView=0;
        INSERT dbo.GPB_PQ_UserFunctionPermission(UserID,FunctionID,IsAllowView,CreatedDate,CreatedBy)
            SELECT @UserID,f.FunctionID,1,GETDATE(),@Actor FROM dbo.GPB_PQ_Function f
            WHERE NOT EXISTS(SELECT 1 FROM dbo.GPB_PQ_UserFunctionPermission p WITH(UPDLOCK,HOLDLOCK)
                WHERE p.UserID=@UserID AND p.FunctionID=f.FunctionID);
        UPDATE dbo.GPB_PQ_UserActionPermission SET IsAllowed=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor
            WHERE UserID=@UserID AND IsAllowed=0;
        INSERT dbo.GPB_PQ_UserActionPermission(UserID,FunctionActionID,IsAllowed,CreatedDate,CreatedBy)
            SELECT @UserID,a.FunctionActionID,1,GETDATE(),@Actor FROM dbo.GPB_PQ_FunctionAction a
            WHERE NOT EXISTS(SELECT 1 FROM dbo.GPB_PQ_UserActionPermission p WITH(UPDLOCK,HOLDLOCK)
                WHERE p.UserID=@UserID AND p.FunctionActionID=a.FunctionActionID);
        SELECT @MenuGrantCount=COUNT(*) FROM dbo.GPB_PQ_UserFunctionPermission WHERE UserID=@UserID AND IsAllowView=1;
        SELECT @ActionGrantCount=COUNT(*) FROM dbo.GPB_PQ_UserActionPermission WHERE UserID=@UserID AND IsAllowed=1;
        IF @OwnTran=1 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @OwnTran=1 AND XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;';
    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.usp_GPB_PQ_Menu_Synchronize_V11
    @Payload xml,
    @Actor nvarchar(100)=N''SYSTEM'',
    @FunctionID int=NULL -- Chỉ dùng khi màn hình đồng bộ action lưu một chức năng đã có.
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @OwnTran bit=CASE WHEN @@TRANCOUNT=0 THEN 1 ELSE 0 END,@LockResult int;
    BEGIN TRY
        IF @OwnTran=1 BEGIN TRANSACTION;
        EXEC @LockResult=sys.sp_getapplock @Resource=N''GPB_PQ_MENU_SYNC_V11'',
            @LockMode=N''Exclusive'',@LockOwner=N''Transaction'',@LockTimeout=30000;
        IF @LockResult<0 THROW 51001,N''Đang có phiên đồng bộ phân quyền khác. Hãy thử lại.'',1;
        IF @Payload IS NULL OR @Payload.exist(''/MenuSync'')<>1
            THROW 51004,N''Payload đồng bộ menu không hợp lệ.'',1;
        IF @FunctionID IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.GPB_PQ_Function WHERE FunctionID=@FunctionID)
            THROW 51005,N''Chức năng cần đồng bộ action không tồn tại.'',1;

        SELECT n.value(''(@key)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT NodeKey,
            n.value(''(@parent)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT ParentKey,
            n.value(''(@kind)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT Kind,
            n.value(''(@code)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT Code,
            n.value(''(@name)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT Name,
            n.value(''(@control)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT ControlName,
            n.value(''(@form)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT FormName,
            n.value(''(@assembly)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT AssemblyName,
            n.value(''(@ns)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT NamespaceName,
            n.value(''(@handler)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT HandlerName,
            n.value(''(@order)[1]'',''int'') SortOrder
        INTO #RawNodes FROM @Payload.nodes(''/MenuSync/Nodes/Node'') AS t(n);
        IF @FunctionID IS NULL AND NOT EXISTS(SELECT 1 FROM #RawNodes WHERE Kind=N''MenuItem'')
            THROW 51006,N''Chưa có menu để đồng bộ.'',1;
        IF @FunctionID IS NOT NULL AND EXISTS(SELECT 1 FROM #RawNodes)
            THROW 51007,N''Đồng bộ action không được kèm thay đổi cây menu.'',1;
        IF EXISTS(SELECT 1 FROM #RawNodes WHERE NULLIF(LTRIM(RTRIM(NodeKey)),N'''') IS NULL
            OR DATALENGTH(NodeKey)>900 OR DATALENGTH(ParentKey)>900
            OR NULLIF(LTRIM(RTRIM(Code)),N'''') IS NULL OR DATALENGTH(Code)>200
            OR NULLIF(LTRIM(RTRIM(Name)),N'''') IS NULL OR DATALENGTH(Name)>510
            OR DATALENGTH(ControlName)>510 OR DATALENGTH(FormName)>510
            OR DATALENGTH(AssemblyName)>510 OR DATALENGTH(NamespaceName)>510 OR DATALENGTH(HandlerName)>510
            OR Kind IS NULL OR Kind NOT IN(N''Category'',N''Page'',N''Group'',N''MenuItem''))
            THROW 51008,N''Dữ liệu menu rỗng, sai loại hoặc vượt độ dài cột DB.'',1;
        IF EXISTS(SELECT NodeKey FROM #RawNodes GROUP BY NodeKey HAVING COUNT(*)>1)
            THROW 51009,N''Trùng khóa menu trong gói đồng bộ.'',1;
        IF EXISTS(SELECT Kind,ParentKey,Code FROM #RawNodes GROUP BY Kind,ParentKey,Code HAVING COUNT(*)>1)
            THROW 51010,N''Trùng mã menu trong cùng cấp cha.'',1;
        IF EXISTS(SELECT 1 FROM #RawNodes n LEFT JOIN #RawNodes p ON p.NodeKey=n.ParentKey
            WHERE (n.Kind=N''Category'' AND ISNULL(n.ParentKey,N'''')<>N'''')
               OR (n.Kind<>N''Category'' AND (p.NodeKey IS NULL
                    OR p.Kind<>CASE n.Kind WHEN N''Page'' THEN N''Category'' WHEN N''Group'' THEN N''Page'' ELSE N''Group'' END)))
            THROW 51011,N''Cây menu thiếu cha hoặc sai thứ tự Category/Page/Group/MenuItem.'',1;

        CREATE TABLE #Nodes(NodeKey nvarchar(450) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
            ParentKey nvarchar(450) COLLATE DATABASE_DEFAULT,Kind nvarchar(20) COLLATE DATABASE_DEFAULT,
            Code nvarchar(100) COLLATE DATABASE_DEFAULT,Name nvarchar(255),ControlName nvarchar(255),
            FormName nvarchar(255),AssemblyName nvarchar(255),NamespaceName nvarchar(255),HandlerName nvarchar(255),
            SortOrder int,DbID int NULL);
        INSERT #Nodes(NodeKey,ParentKey,Kind,Code,Name,ControlName,FormName,AssemblyName,NamespaceName,HandlerName,SortOrder)
            SELECT NodeKey,ParentKey,Kind,Code,Name,ControlName,FormName,AssemblyName,NamespaceName,HandlerName,SortOrder
            FROM #RawNodes;
        DECLARE @Key nvarchar(450),@Parent nvarchar(450),@Kind nvarchar(20),@Code nvarchar(100),@Name nvarchar(255),
            @Control nvarchar(255),@Form nvarchar(255),@Assembly nvarchar(255),@Namespace nvarchar(255),@Handler nvarchar(255),
            @Sort int,@ParentID int,@ID int,@DuplicateCount int;
        DECLARE NodesCursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT NodeKey,ParentKey,Kind,Code,Name,ControlName,FormName,AssemblyName,NamespaceName,HandlerName,SortOrder
            FROM #Nodes ORDER BY CASE Kind WHEN N''Category'' THEN 0 WHEN N''Page'' THEN 1 WHEN N''Group'' THEN 2 ELSE 3 END,SortOrder,NodeKey;
        OPEN NodesCursor;
        FETCH NEXT FROM NodesCursor INTO @Key,@Parent,@Kind,@Code,@Name,@Control,@Form,@Assembly,@Namespace,@Handler,@Sort;
        WHILE @@FETCH_STATUS=0
        BEGIN
            SET @ID=NULL; SET @ParentID=NULL;
            SELECT @ParentID=DbID FROM #Nodes WHERE NodeKey=@Parent;
            IF @Kind<>N''Category'' AND @ParentID IS NULL THROW 51012,N''Chưa xác định được ID menu cha.'',1;
            IF @Kind=N''Category''
            BEGIN
                SELECT @DuplicateCount=COUNT(*),@ID=MIN(CategoryID) FROM dbo.GPB_PQ_Category WITH(UPDLOCK,HOLDLOCK)
                    WHERE CategoryCode=@Code;
                IF @DuplicateCount>1 THROW 51019,N''Trùng mã Category trong cùng cấp cha ở DB. Cần kiểm tra dữ liệu phân quyền.'',1;
                IF @ID IS NULL
                BEGIN
                    INSERT dbo.GPB_PQ_Category(CategoryCode,CategoryName,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                    VALUES(@Code,@Name,@Sort,1,GETDATE(),@Actor);
                    SET @ID=CONVERT(int,SCOPE_IDENTITY());
                END
                ELSE UPDATE dbo.GPB_PQ_Category SET CategoryName=@Name,DisplayOrder=@Sort,
                    IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE CategoryID=@ID;
            END
            IF @Kind=N''Page''
            BEGIN
                SELECT @DuplicateCount=COUNT(*),@ID=MIN(PageID) FROM dbo.GPB_PQ_Page WITH(UPDLOCK,HOLDLOCK)
                    WHERE PageCode=@Code AND CategoryID=@ParentID;
                IF @DuplicateCount>1 THROW 51019,N''Trùng mã Page trong cùng cấp cha ở DB. Cần kiểm tra dữ liệu phân quyền.'',1;
                IF @ID IS NULL
                BEGIN
                    INSERT dbo.GPB_PQ_Page(CategoryID,PageCode,PageName,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                    VALUES(@ParentID,@Code,@Name,@Sort,1,GETDATE(),@Actor);
                    SET @ID=CONVERT(int,SCOPE_IDENTITY());
                END
                ELSE UPDATE dbo.GPB_PQ_Page SET PageName=@Name,DisplayOrder=@Sort,
                    IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE PageID=@ID;
            END
            IF @Kind=N''Group''
            BEGIN
                SELECT @DuplicateCount=COUNT(*),@ID=MIN(GroupID) FROM dbo.GPB_PQ_Group WITH(UPDLOCK,HOLDLOCK)
                    WHERE GroupCode=@Code AND PageID=@ParentID;
                IF @DuplicateCount>1 THROW 51019,N''Trùng mã Group trong cùng cấp cha ở DB. Cần kiểm tra dữ liệu phân quyền.'',1;
                IF @ID IS NULL
                BEGIN
                    INSERT dbo.GPB_PQ_Group(PageID,GroupCode,GroupName,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                    VALUES(@ParentID,@Code,@Name,@Sort,1,GETDATE(),@Actor);
                    SET @ID=CONVERT(int,SCOPE_IDENTITY());
                END
                ELSE UPDATE dbo.GPB_PQ_Group SET GroupName=@Name,DisplayOrder=@Sort,
                    IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE GroupID=@ID;
            END
            IF @Kind=N''MenuItem''
            BEGIN
                SELECT @DuplicateCount=COUNT(*),@ID=MIN(FunctionID) FROM dbo.GPB_PQ_Function WITH(UPDLOCK,HOLDLOCK)
                    WHERE FunctionCode=@Code AND GroupID=@ParentID;
                IF @DuplicateCount>1 THROW 51019,N''Trùng mã Function trong cùng cấp cha ở DB. Cần kiểm tra dữ liệu phân quyền.'',1;
                IF @ID IS NULL
                BEGIN
                    INSERT dbo.GPB_PQ_Function(GroupID,FunctionCode,FunctionName,FormName,ControlName,NamespaceName,AssemblyName,HandlerName,IsVisibleOnMenu,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                    VALUES(@ParentID,@Code,@Name,NULLIF(@Form,N''''),NULLIF(@Control,N''''),NULLIF(@Namespace,N''''),NULLIF(@Assembly,N''''),NULLIF(@Handler,N''''),1,@Sort,1,GETDATE(),@Actor);
                    SET @ID=CONVERT(int,SCOPE_IDENTITY());
                END
                ELSE UPDATE dbo.GPB_PQ_Function SET FunctionName=@Name,FormName=NULLIF(@Form,N''''),ControlName=NULLIF(@Control,N''''),NamespaceName=NULLIF(@Namespace,N''''),AssemblyName=NULLIF(@Assembly,N''''),HandlerName=NULLIF(@Handler,N''''),IsVisibleOnMenu=1,DisplayOrder=@Sort,
                    IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE FunctionID=@ID;
            END
            UPDATE #Nodes SET DbID=@ID WHERE NodeKey=@Key;
            FETCH NEXT FROM NodesCursor INTO @Key,@Parent,@Kind,@Code,@Name,@Control,@Form,@Assembly,@Namespace,@Handler,@Sort;
        END
        CLOSE NodesCursor;
        DEALLOCATE NodesCursor;

        SELECT a.value(''(@function)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT FunctionKey,
            a.value(''(@code)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT Code,
            a.value(''(@name)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT Name,
            a.value(''(@control)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT ControlName,
            a.value(''(@event)[1]'',''nvarchar(max)'') COLLATE DATABASE_DEFAULT EventName,
            a.value(''(@order)[1]'',''int'') SortOrder
        INTO #RawActions FROM @Payload.nodes(''/MenuSync/Actions/Action'') AS t(a);
        IF EXISTS(SELECT 1 FROM #RawActions WHERE NULLIF(LTRIM(RTRIM(Code)),N'''') IS NULL OR DATALENGTH(Code)>200
            OR NULLIF(LTRIM(RTRIM(Name)),N'''') IS NULL OR DATALENGTH(Name)>510 OR DATALENGTH(FunctionKey)>900
            OR DATALENGTH(ControlName)>510 OR DATALENGTH(EventName)>510
            OR (Code<>N''VIEW'' AND (NULLIF(ControlName,N'''') IS NULL OR NULLIF(EventName,N'''') IS NULL)))
            THROW 51013,N''Dữ liệu action rỗng hoặc vượt độ dài cột DB.'',1;
        IF EXISTS(SELECT FunctionKey,Code,ControlName FROM #RawActions
            GROUP BY FunctionKey,Code,ControlName HAVING COUNT(*)>1)
            THROW 51014,N''Trùng action trong cùng menu.'',1;
        IF @FunctionID IS NULL AND EXISTS(SELECT 1 FROM #RawActions a LEFT JOIN #Nodes n ON n.NodeKey=a.FunctionKey
            WHERE n.DbID IS NULL OR n.Kind<>N''MenuItem'')
            THROW 51015,N''Action chưa có menu tương ứng.'',1;
        IF @FunctionID IS NOT NULL AND NOT EXISTS(SELECT 1 FROM #RawActions)
            THROW 51016,N''Chưa có action để đồng bộ.'',1;
        DECLARE @ActionCode nvarchar(100),@ActionName nvarchar(255),@Event nvarchar(255),@ActionID int,@FunctionActionID bigint,
            @TargetFunctionID int,@ActionType nvarchar(50);
        DECLARE ActionsCursor CURSOR LOCAL FAST_FORWARD FOR
            SELECT COALESCE(@FunctionID,n.DbID),a.Code,a.Name,a.ControlName,a.EventName,a.SortOrder
            FROM #RawActions a LEFT JOIN #Nodes n ON n.NodeKey=a.FunctionKey ORDER BY a.SortOrder;
        OPEN ActionsCursor;
        FETCH NEXT FROM ActionsCursor INTO @TargetFunctionID,@ActionCode,@ActionName,@Control,@Event,@Sort;
        WHILE @@FETCH_STATUS=0
        BEGIN
            SET @ActionID=NULL; SET @FunctionActionID=NULL;
            SET @ActionType=CASE WHEN @ActionCode=N''VIEW'' THEN N''SYSTEM'' ELSE N''UI'' END;
            SELECT @DuplicateCount=COUNT(*),@ActionID=MIN(ActionID) FROM dbo.GPB_PQ_Action WITH(UPDLOCK,HOLDLOCK)
                WHERE ActionCode=@ActionCode;
            IF @DuplicateCount>1 THROW 51017,N''Trùng ActionCode đã có trong DB. Cần kiểm tra dữ liệu phân quyền.'',1;
            IF @ActionID IS NULL
            BEGIN
                INSERT dbo.GPB_PQ_Action(ActionCode,ActionName,ActionType,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                VALUES(@ActionCode,@ActionName,@ActionType,@Sort,1,GETDATE(),@Actor);
                SET @ActionID=CONVERT(int,SCOPE_IDENTITY());
            END
            ELSE UPDATE dbo.GPB_PQ_Action SET ActionName=@ActionName,ActionType=@ActionType,
                IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE ActionID=@ActionID;
            SELECT @DuplicateCount=COUNT(*),@FunctionActionID=MIN(FunctionActionID)
                FROM dbo.GPB_PQ_FunctionAction WITH(UPDLOCK,HOLDLOCK)
                WHERE FunctionID=@TargetFunctionID AND ActionID=@ActionID AND ISNULL(ControlName,N'''')=ISNULL(@Control,N'''');
            IF @DuplicateCount>1 THROW 51018,N''Trùng mapping FunctionAction đã có trong DB.'',1;
            IF @FunctionActionID IS NULL
                INSERT dbo.GPB_PQ_FunctionAction(FunctionID,ActionID,ControlName,EventName,IsSystemMapped,DisplayOrder,IsActive,CreatedDate,CreatedBy)
                VALUES(@TargetFunctionID,@ActionID,NULLIF(@Control,N''''),NULLIF(@Event,N''''),1,@Sort,1,GETDATE(),@Actor);
            ELSE UPDATE dbo.GPB_PQ_FunctionAction SET EventName=NULLIF(@Event,N''''),IsSystemMapped=1,DisplayOrder=@Sort,
                IsActive=1,UpdatedDate=GETDATE(),UpdatedBy=@Actor WHERE FunctionActionID=@FunctionActionID;
            FETCH NEXT FROM ActionsCursor INTO @TargetFunctionID,@ActionCode,@ActionName,@Control,@Event,@Sort;
        END
        CLOSE ActionsCursor;
        DEALLOCATE ActionsCursor;
        DECLARE @UserID int,@MenuGrants int,@ActionGrants int,
            @Menus int=(SELECT COUNT(*) FROM #Nodes WHERE Kind=N''MenuItem''),
            @Actions int=(SELECT COUNT(*) FROM #RawActions);
        EXEC dbo.usp_GPB_PQ_SysAdmin_EnsureAndGrant_V11 @Actor=@Actor,@UserID=@UserID OUTPUT,
            @MenuGrantCount=@MenuGrants OUTPUT,@ActionGrantCount=@ActionGrants OUTPUT;
        IF @OwnTran=1 COMMIT TRANSACTION;
        SELECT @Menus MenuCount,@Actions ActionCount,@UserID SysAdminUserID,
            @MenuGrants MenuGrantCount,@ActionGrants ActionGrantCount;
    END TRY
    BEGIN CATCH
        IF @OwnTran=1 AND XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;';
    EXEC sys.sp_executesql N'CREATE OR ALTER PROCEDURE dbo.usp_GPB_PQ_Menu_Catalog_V11
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH CategoryNodes AS
    (
        SELECT c.CategoryID,c.CategoryCode,c.CategoryName,
            CONVERT(nvarchar(450),N''Category::''+REPLACE(REPLACE(LTRIM(RTRIM(c.CategoryCode)),N'' '',N''''),N''|'',N'''')) NodeKey
        FROM dbo.GPB_PQ_Category c
    ), PageNodes AS
    (
        SELECT p.PageID,p.PageCode,p.PageName,
            CONVERT(nvarchar(450),N''Page:''+c.NodeKey+N'':''+REPLACE(REPLACE(LTRIM(RTRIM(p.PageCode)),N'' '',N''''),N''|'',N'''')) NodeKey
        FROM dbo.GPB_PQ_Page p JOIN CategoryNodes c ON c.CategoryID=p.CategoryID
    ), GroupNodes AS
    (
        SELECT g.GroupID,g.GroupCode,g.GroupName,
            CONVERT(nvarchar(450),N''Group:''+p.NodeKey+N'':''+REPLACE(REPLACE(LTRIM(RTRIM(g.GroupCode)),N'' '',N''''),N''|'',N'''')) NodeKey
        FROM dbo.GPB_PQ_Group g JOIN PageNodes p ON p.PageID=g.PageID
    )
    SELECT NodeKey,N''Category'' FunctionType,CategoryCode FunctionCode,CategoryName FunctionName,
        0 FunctionID,CAST(NULL AS nvarchar(255)) FormName,CAST(NULL AS nvarchar(255)) AssemblyName FROM CategoryNodes
    UNION ALL
    SELECT NodeKey,N''Page'',PageCode,PageName,0,NULL,NULL FROM PageNodes
    UNION ALL
    SELECT NodeKey,N''Group'',GroupCode,GroupName,0,NULL,NULL FROM GroupNodes
    UNION ALL
    SELECT CONVERT(nvarchar(450),N''MenuItem:''+g.NodeKey+N'':''+REPLACE(REPLACE(LTRIM(RTRIM(f.FunctionCode)),N'' '',N''''),N''|'',N'''')),
        N''MenuItem'',f.FunctionCode,f.FunctionName,f.FunctionID,f.FormName,f.AssemblyName
        FROM dbo.GPB_PQ_Function f JOIN GroupNodes g ON g.GroupID=f.GroupID;
END;';
DECLARE @UserID int,@MenuCount int,@ActionCount int;
EXEC dbo.usp_GPB_PQ_SysAdmin_EnsureAndGrant_V11
    @InitialPasswork='RnvPJRwZ0QuxEY2g2aEwUA==',@Actor=N'INSTALL_V2026.10.18.11',@UserID=@UserID OUTPUT,
    @MenuGrantCount=@MenuCount OUTPUT,@ActionGrantCount=@ActionCount OUTPUT;
SELECT @UserID SysAdminUserID,@MenuCount MenuGrantCount,@ActionCount ActionGrantCount;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
