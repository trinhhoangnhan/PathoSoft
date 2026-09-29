SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =========================================================
   HỆ THỐNG PHÂN QUYỀN GPB_PQ_
   - Thiết kế theo mô hình: User -> Function -> Action
   - Cây chức năng: Category -> Page -> Group -> Function
   - Quyền thực tế lưu ở:
       + GPB_PQ_UserFunctionPermission
       + GPB_PQ_UserActionPermission
   ========================================================= */

IF OBJECT_ID('dbo.GPB_PQ_User', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_User (
        UserID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LoginName NVARCHAR(100) NOT NULL,
        UserName NVARCHAR(100) NOT NULL,
        MaNhanVien VARCHAR(100) NULL,
        FullName NVARCHAR(255) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_User_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_User_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF COL_LENGTH('dbo.GPB_PQ_User', 'MaNhanVien') IS NULL
    ALTER TABLE dbo.GPB_PQ_User ADD MaNhanVien VARCHAR(100) NULL;
GO

IF OBJECT_ID('dbo.GPB_PQ_Category', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_Category (
        CategoryID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryCode NVARCHAR(100) NOT NULL,
        CategoryName NVARCHAR(255) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_Category_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_Category_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_Category_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_Page', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_Page (
        PageID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryID INT NOT NULL,
        PageCode NVARCHAR(100) NOT NULL,
        PageName NVARCHAR(255) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_Page_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_Page_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_Page_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_Group', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_Group (
        GroupID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PageID INT NOT NULL,
        GroupCode NVARCHAR(100) NOT NULL,
        GroupName NVARCHAR(255) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_Group_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_Group_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_Group_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_Function', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_Function (
        FunctionID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        GroupID INT NOT NULL,
        FunctionCode NVARCHAR(100) NOT NULL,
        FunctionName NVARCHAR(255) NOT NULL,
        FormName NVARCHAR(255) NULL,
        ControlName NVARCHAR(255) NULL,
        NamespaceName NVARCHAR(255) NULL,
        AssemblyName NVARCHAR(255) NULL,
        HandlerName NVARCHAR(255) NULL,
        IsVisibleOnMenu BIT NOT NULL CONSTRAINT DF_GPB_PQ_Function_IsVisibleOnMenu DEFAULT(1),
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_Function_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_Function_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_Function_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_Action', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_Action (
        ActionID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ActionCode NVARCHAR(100) NOT NULL,
        ActionName NVARCHAR(255) NOT NULL,
        ActionType NVARCHAR(50) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_Action_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_Action_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_Action_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_FunctionAction', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_FunctionAction (
        FunctionActionID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FunctionID INT NOT NULL,
        ActionID INT NOT NULL,
        ControlName NVARCHAR(255) NULL,
        EventName NVARCHAR(255) NULL,
        IsSystemMapped BIT NOT NULL CONSTRAINT DF_GPB_PQ_FunctionAction_IsSystemMapped DEFAULT(0),
        DisplayOrder INT NOT NULL CONSTRAINT DF_GPB_PQ_FunctionAction_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_GPB_PQ_FunctionAction_IsActive DEFAULT(1),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_FunctionAction_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_UserFunctionPermission (
        UserFunctionPermissionID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        FunctionID INT NOT NULL,
        IsAllowView BIT NOT NULL CONSTRAINT DF_GPB_PQ_UserFunctionPermission_IsAllowView DEFAULT(0),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_UserFunctionPermission_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID('dbo.GPB_PQ_UserActionPermission', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GPB_PQ_UserActionPermission (
        UserActionPermissionID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        FunctionActionID BIGINT NOT NULL,
        IsAllowed BIT NOT NULL CONSTRAINT DF_GPB_PQ_UserActionPermission_IsAllowed DEFAULT(0),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_GPB_PQ_UserActionPermission_CreatedDate DEFAULT(GETDATE()),
        CreatedBy NVARCHAR(100) NULL,
        UpdatedDate DATETIME NULL,
        UpdatedBy NVARCHAR(100) NULL
    );
END
GO


/* ===== FOREIGN KEY ===== */
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_Page_Category')
ALTER TABLE dbo.GPB_PQ_Page ADD CONSTRAINT FK_GPB_PQ_Page_Category
    FOREIGN KEY (CategoryID) REFERENCES dbo.GPB_PQ_Category(CategoryID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_Group_Page')
ALTER TABLE dbo.GPB_PQ_Group ADD CONSTRAINT FK_GPB_PQ_Group_Page
    FOREIGN KEY (PageID) REFERENCES dbo.GPB_PQ_Page(PageID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_Function_Group')
ALTER TABLE dbo.GPB_PQ_Function ADD CONSTRAINT FK_GPB_PQ_Function_Group
    FOREIGN KEY (GroupID) REFERENCES dbo.GPB_PQ_Group(GroupID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_FunctionAction_Function')
ALTER TABLE dbo.GPB_PQ_FunctionAction ADD CONSTRAINT FK_GPB_PQ_FunctionAction_Function
    FOREIGN KEY (FunctionID) REFERENCES dbo.GPB_PQ_Function(FunctionID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_FunctionAction_Action')
ALTER TABLE dbo.GPB_PQ_FunctionAction ADD CONSTRAINT FK_GPB_PQ_FunctionAction_Action
    FOREIGN KEY (ActionID) REFERENCES dbo.GPB_PQ_Action(ActionID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_UserFunctionPermission_User')
ALTER TABLE dbo.GPB_PQ_UserFunctionPermission ADD CONSTRAINT FK_GPB_PQ_UserFunctionPermission_User
    FOREIGN KEY (UserID) REFERENCES dbo.GPB_PQ_User(UserID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_UserFunctionPermission_Function')
ALTER TABLE dbo.GPB_PQ_UserFunctionPermission ADD CONSTRAINT FK_GPB_PQ_UserFunctionPermission_Function
    FOREIGN KEY (FunctionID) REFERENCES dbo.GPB_PQ_Function(FunctionID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_UserActionPermission_User')
ALTER TABLE dbo.GPB_PQ_UserActionPermission ADD CONSTRAINT FK_GPB_PQ_UserActionPermission_User
    FOREIGN KEY (UserID) REFERENCES dbo.GPB_PQ_User(UserID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_GPB_PQ_UserActionPermission_FunctionAction')
ALTER TABLE dbo.GPB_PQ_UserActionPermission ADD CONSTRAINT FK_GPB_PQ_UserActionPermission_FunctionAction
    FOREIGN KEY (FunctionActionID) REFERENCES dbo.GPB_PQ_FunctionAction(FunctionActionID);
GO

/* ===== UNIQUE INDEX / BUSINESS KEY ===== */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_User_LoginName' AND object_id = OBJECT_ID('dbo.GPB_PQ_User'))
CREATE UNIQUE INDEX UX_GPB_PQ_User_LoginName ON dbo.GPB_PQ_User(LoginName);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_Category_CategoryCode' AND object_id = OBJECT_ID('dbo.GPB_PQ_Category'))
CREATE UNIQUE INDEX UX_GPB_PQ_Category_CategoryCode ON dbo.GPB_PQ_Category(CategoryCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_Page_Category_PageCode' AND object_id = OBJECT_ID('dbo.GPB_PQ_Page'))
CREATE UNIQUE INDEX UX_GPB_PQ_Page_Category_PageCode ON dbo.GPB_PQ_Page(CategoryID, PageCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_Group_Page_GroupCode' AND object_id = OBJECT_ID('dbo.GPB_PQ_Group'))
CREATE UNIQUE INDEX UX_GPB_PQ_Group_Page_GroupCode ON dbo.GPB_PQ_Group(PageID, GroupCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_Function_Group_FunctionCode' AND object_id = OBJECT_ID('dbo.GPB_PQ_Function'))
CREATE UNIQUE INDEX UX_GPB_PQ_Function_Group_FunctionCode ON dbo.GPB_PQ_Function(GroupID, FunctionCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_Action_ActionCode' AND object_id = OBJECT_ID('dbo.GPB_PQ_Action'))
CREATE UNIQUE INDEX UX_GPB_PQ_Action_ActionCode ON dbo.GPB_PQ_Action(ActionCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_FunctionAction_Function_Action_Control' AND object_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction'))
CREATE UNIQUE INDEX UX_GPB_PQ_FunctionAction_Function_Action_Control ON dbo.GPB_PQ_FunctionAction(FunctionID, ActionID, ControlName);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_UserFunctionPermission_User_Function' AND object_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'))
CREATE UNIQUE INDEX UX_GPB_PQ_UserFunctionPermission_User_Function ON dbo.GPB_PQ_UserFunctionPermission(UserID, FunctionID);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_GPB_PQ_UserActionPermission_User_FunctionAction' AND object_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission'))
CREATE UNIQUE INDEX UX_GPB_PQ_UserActionPermission_User_FunctionAction ON dbo.GPB_PQ_UserActionPermission(UserID, FunctionActionID);
GO

/* ===== MÔ TẢ CỘT DỮ LIỆU BẰNG EXTENDED PROPERTY ===== */

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_User trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_User trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'UserID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính tự tăng của người dùng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UserID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính tự tăng của người dùng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UserID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'LoginName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên đăng nhập duy nhất dùng khi login.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'LoginName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên đăng nhập duy nhất dùng khi login.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'LoginName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'UserName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã hoặc tên ngắn của user dùng trong nội bộ.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UserName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã hoặc tên ngắn của user dùng trong nội bộ.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UserName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'FullName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Họ tên đầy đủ hiển thị trên giao diện.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'FullName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Họ tên đầy đủ hiển thị trên giao diện.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'FullName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = đang sử dụng, 0 = ngưng sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = đang sử dụng, 0 = ngưng sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo bản ghi.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo bản ghi.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo bản ghi.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo bản ghi.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_User') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_User'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_User',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Category trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Category trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'CategoryID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'CategoryCode', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã category, thường lấy theo Name control RibbonPageCategory trên frmFromMain.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryCode';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã category, thường lấy theo Name control RibbonPageCategory trên frmFromMain.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryCode';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'CategoryName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị category trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị category trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CategoryName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Category') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Category'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Category',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Page trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Page trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'PageID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'CategoryID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CategoryID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CategoryID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'PageCode', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã page, thường lấy theo Name control RibbonPage.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageCode';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã page, thường lấy theo Name control RibbonPage.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageCode';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'PageName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị page trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị page trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'PageName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong category.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Page') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Page'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Page',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Group trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Group trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'GroupID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'PageID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'PageID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'PageID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'GroupCode', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã group, thường lấy theo Name control RibbonPageGroup.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupCode';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã group, thường lấy theo Name control RibbonPageGroup.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupCode';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'GroupName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị group trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị group trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'GroupName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong page.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Group') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Group'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Group',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Function trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Function trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'FunctionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính function, mỗi record tương ứng 1 menu item / 1 màn hình chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính function, mỗi record tương ứng 1 menu item / 1 màn hình chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'GroupID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'GroupID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'GroupID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'FunctionCode', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã function, thường lấy theo Name control BarButtonItem.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionCode';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã function, thường lấy theo Name control BarButtonItem.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionCode';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'FunctionName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị chức năng trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị chức năng trên menu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FunctionName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'FormName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên form chức năng. Cho phép NULL ở giai đoạn seed từ frmFromMain vì designer không luôn suy ra đúng form đích.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FormName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên form chức năng. Cho phép NULL ở giai đoạn seed từ frmFromMain vì designer không luôn suy ra đúng form đích.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'FormName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'ControlName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên control menu nguồn trên frmFromMain.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'ControlName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên control menu nguồn trên frmFromMain.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'ControlName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'NamespaceName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Namespace của form chức năng, dùng khi scan reflection.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'NamespaceName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Namespace của form chức năng, dùng khi scan reflection.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'NamespaceName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'AssemblyName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Assembly chứa form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'AssemblyName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Assembly chứa form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'AssemblyName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'HandlerName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên ItemClick handler trên frmFromMain, dùng hỗ trợ mapping ban đầu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'HandlerName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên ItemClick handler trên frmFromMain, dùng hỗ trợ mapping ban đầu.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'HandlerName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'IsVisibleOnMenu', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = hiển thị trên menu theo thiết kế gốc; 0 = control đang để Visible=false hoặc Visibility=Never.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'IsVisibleOnMenu';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = hiển thị trên menu theo thiết kế gốc; 0 = control đang để Visible=false hoặc Visibility=Never.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'IsVisibleOnMenu';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong group.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Function') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Function'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Function',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Action trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Action trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'ActionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'ActionCode', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Mã action chuẩn toàn hệ thống, ví dụ VIEW, ADD, EDIT, DELETE.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionCode';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã action chuẩn toàn hệ thống, ví dụ VIEW, ADD, EDIT, DELETE.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionCode';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'ActionName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'ActionType', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Nhóm action: SYSTEM / BUSINESS / UI.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionType';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nhóm action: SYSTEM / BUSINESS / UI.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'ActionType';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_Action') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_Action'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_Action',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_FunctionAction trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_FunctionAction trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'FunctionActionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính mapping function-action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'FunctionActionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính mapping function-action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'FunctionActionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'FunctionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'FunctionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'FunctionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'ActionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'ActionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Action.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'ActionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'ControlName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên nút/control/action trên form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'ControlName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên nút/control/action trên form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'ControlName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'EventName', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Tên event hoặc handler xử lý action trên form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'EventName';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên event hoặc handler xử lý action trên form chức năng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'EventName';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'IsSystemMapped', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = tạo tự động từ scan hệ thống; 0 = khai báo / cập nhật thủ công.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'IsSystemMapped';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = tạo tự động từ scan hệ thống; 0 = khai báo / cập nhật thủ công.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'IsSystemMapped';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'DisplayOrder', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị action trên màn hình phân quyền.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị action trên màn hình phân quyền.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'DisplayOrder';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'IsActive', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'IsActive';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'IsActive';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_FunctionAction') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_FunctionAction'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserFunctionPermission trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserFunctionPermission trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'UserFunctionPermissionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền màn hình cho user.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UserFunctionPermissionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền màn hình cho user.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UserFunctionPermissionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'UserID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UserID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UserID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'FunctionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'FunctionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'FunctionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'IsAllowView', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = được vào màn hình; 0 = không được vào.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'IsAllowView';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = được vào màn hình; 0 = không được vào.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'IsAllowView';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserFunctionPermission'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserActionPermission trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserActionPermission trong hệ thống phân quyền GPB_PQ_.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'UserActionPermissionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền action cho user.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UserActionPermissionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền action cho user.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UserActionPermissionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'UserID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UserID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UserID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'FunctionActionID', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_FunctionAction.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'FunctionActionID';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_FunctionAction.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'FunctionActionID';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'IsAllowed', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'1 = được phép thao tác action; 0 = không được phép.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'IsAllowed';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = được phép thao tác action; 0 = không được phép.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'IsAllowed';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'CreatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'CreatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'CreatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'CreatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'CreatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'CreatedBy';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'UpdatedDate', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedDate';
GO

IF EXISTS (SELECT 1 FROM sys.extended_properties 
           WHERE major_id = OBJECT_ID('dbo.GPB_PQ_UserActionPermission') AND minor_id = COLUMNPROPERTY(OBJECT_ID('dbo.GPB_PQ_UserActionPermission'), N'UpdatedBy', 'ColumnId') AND name = N'MS_Description')
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
ELSE
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.',
         @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission',@level2type=N'COLUMN',@level2name=N'UpdatedBy';
GO
