SET NOCOUNT ON;
BEGIN TRY
    BEGIN TRAN;
    /* =========================================================
       SEED MASTER DATA CHO HỆ THỐNG PHÂN QUYỀN
       Nguồn seed menu: frmFromMain.designer.cs
       Ghi chú:
       - File frmFromMain cho phép suy ra Category/Page/Group/MenuItem.
       - File này KHÔNG đủ để suy ra chính xác toàn bộ action trên từng form.
       - Vì vậy seed mặc định:
           1) Danh mục action chuẩn toàn hệ thống.
           2) Cây menu Category/Page/Group/Function từ frmFromMain.
           3) Mapping VIEW mặc định cho mọi Function.
       - Các action chi tiết khác (ADD/EDIT/DELETE/APPROVE/...) sẽ được scan bổ sung từ từng form chức năng.
       ========================================================= */

/* ===== 1. SEED GPB_PQ_Action ===== */
IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'VIEW')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'VIEW', N'Xem / truy cập màn hình', N'SYSTEM', 1, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Xem / truy cập màn hình',
           ActionType = N'SYSTEM',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'VIEW';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'ADD')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'ADD', N'Thêm mới', N'SYSTEM', 2, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Thêm mới',
           ActionType = N'SYSTEM',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'ADD';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'EDIT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'EDIT', N'Sửa', N'SYSTEM', 3, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Sửa',
           ActionType = N'SYSTEM',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'EDIT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'DELETE')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'DELETE', N'Xóa', N'SYSTEM', 4, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Xóa',
           ActionType = N'SYSTEM',
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'DELETE';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'PRINT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'PRINT', N'In', N'SYSTEM', 5, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'In',
           ActionType = N'SYSTEM',
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'PRINT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'APPROVE')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'APPROVE', N'Duyệt', N'BUSINESS', 6, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Duyệt',
           ActionType = N'BUSINESS',
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'APPROVE';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'UNAPPROVE')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'UNAPPROVE', N'Hủy duyệt', N'BUSINESS', 7, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Hủy duyệt',
           ActionType = N'BUSINESS',
           DisplayOrder = 7,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'UNAPPROVE';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'SUBMIT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'SUBMIT', N'Chuyển duyệt', N'BUSINESS', 8, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Chuyển duyệt',
           ActionType = N'BUSINESS',
           DisplayOrder = 8,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'SUBMIT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'CANCELSUBMIT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'CANCELSUBMIT', N'Hủy chuyển duyệt', N'BUSINESS', 9, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Hủy chuyển duyệt',
           ActionType = N'BUSINESS',
           DisplayOrder = 9,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'CANCELSUBMIT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'EXPORT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'EXPORT', N'Xuất dữ liệu', N'SYSTEM', 10, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Xuất dữ liệu',
           ActionType = N'SYSTEM',
           DisplayOrder = 10,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'EXPORT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'IMPORT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'IMPORT', N'Nhập dữ liệu', N'SYSTEM', 11, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Nhập dữ liệu',
           ActionType = N'SYSTEM',
           DisplayOrder = 11,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'IMPORT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'SEARCH')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'SEARCH', N'Tra cứu / tìm kiếm', N'SYSTEM', 12, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Tra cứu / tìm kiếm',
           ActionType = N'SYSTEM',
           DisplayOrder = 12,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'SEARCH';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'REFRESH')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'REFRESH', N'Nạp lại dữ liệu', N'SYSTEM', 13, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Nạp lại dữ liệu',
           ActionType = N'SYSTEM',
           DisplayOrder = 13,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'REFRESH';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'EXIT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'EXIT', N'Thoát màn hình', N'UI', 14, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Thoát màn hình',
           ActionType = N'UI',
           DisplayOrder = 14,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'EXIT';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'CANCEL')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'CANCEL', N'Hủy thao tác', N'UI', 15, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Hủy thao tác',
           ActionType = N'UI',
           DisplayOrder = 15,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'CANCEL';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Action WHERE ActionCode = N'SKIP')
BEGIN
    INSERT INTO dbo.GPB_PQ_Action(ActionCode, ActionName, ActionType, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'SKIP', N'Bỏ qua', N'UI', 16, 1, N'SEED');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Action
       SET ActionName = N'Bỏ qua',
           ActionType = N'UI',
           DisplayOrder = 16,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'SEED'
     WHERE ActionCode = N'SKIP';
END
GO

/* ===== 2. SEED Category / Page / Group / Function từ frmFromMain ===== */
IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLKetQua')
BEGIN
    INSERT INTO dbo.GPB_PQ_Category(CategoryCode, CategoryName, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'CatQLKetQua', N'Quản lý kết quả GPB', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Category
       SET CategoryName = N'Quản lý kết quả GPB',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryCode = N'CatQLKetQua';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catHoaChatVatTu')
BEGIN
    INSERT INTO dbo.GPB_PQ_Category(CategoryCode, CategoryName, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'catHoaChatVatTu', N'Hoá chât vật tư', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Category
       SET CategoryName = N'Hoá chât vật tư',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryCode = N'catHoaChatVatTu';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Category(CategoryCode, CategoryName, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'CatQLMo', N'Quản lý xử lý mô', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Category
       SET CategoryName = N'Quản lý xử lý mô',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryCode = N'CatQLMo';
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catQuanTri')
BEGIN
    INSERT INTO dbo.GPB_PQ_Category(CategoryCode, CategoryName, DisplayOrder, IsActive, CreatedBy)
    VALUES (N'catQuanTri', N'Quản trị', 4, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Category
       SET CategoryName = N'Quản trị',
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryCode = N'catQuanTri';
END
GO

DECLARE @CategoryID_1 INT;
SELECT @CategoryID_1 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLKetQua';
IF @CategoryID_1 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho CatQLKetQua', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_1 AND PageCode = N'PageNhapKQ')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_1, N'PageNhapKQ', N'Nhập kết quả', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Nhập kết quả',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_1 AND PageCode = N'PageNhapKQ';
END
GO

DECLARE @CategoryID_2 INT;
SELECT @CategoryID_2 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLKetQua';
IF @CategoryID_2 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho CatQLKetQua', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_2 AND PageCode = N'PageBC_KQ_GPB')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_2, N'PageBC_KQ_GPB', N'Báo cáo', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Báo cáo',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_2 AND PageCode = N'PageBC_KQ_GPB';
END
GO

DECLARE @CategoryID_3 INT;
SELECT @CategoryID_3 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catHoaChatVatTu';
IF @CategoryID_3 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho catHoaChatVatTu', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_3 AND PageCode = N'pageQL_HCVT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_3, N'pageQL_HCVT', N'Hoá chất - Vật tư', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Hoá chất - Vật tư',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_3 AND PageCode = N'pageQL_HCVT';
END
GO

DECLARE @CategoryID_4 INT;
SELECT @CategoryID_4 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catHoaChatVatTu';
IF @CategoryID_4 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho catHoaChatVatTu', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_4 AND PageCode = N'PageBC_HCVT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_4, N'PageBC_HCVT', N'Báo cáo Hoá chất - Vật tư', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Báo cáo Hoá chất - Vật tư',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_4 AND PageCode = N'PageBC_HCVT';
END
GO

DECLARE @CategoryID_5 INT;
SELECT @CategoryID_5 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catHoaChatVatTu';
IF @CategoryID_5 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho catHoaChatVatTu', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_5 AND PageCode = N'PageQLMay')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_5, N'PageQLMay', N'Máy - Thiết bị', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Máy - Thiết bị',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_5 AND PageCode = N'PageQLMay';
END
GO

DECLARE @CategoryID_6 INT;
SELECT @CategoryID_6 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLMo';
IF @CategoryID_6 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho CatQLMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_6 AND PageCode = N'PageXlyMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_6, N'PageXlyMo', N'Xử lý mô', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Xử lý mô',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_6 AND PageCode = N'PageXlyMo';
END
GO

DECLARE @CategoryID_7 INT;
SELECT @CategoryID_7 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'CatQLMo';
IF @CategoryID_7 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho CatQLMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_7 AND PageCode = N'PageBC_XlyMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_7, N'PageBC_XlyMo', N'Báo cáo', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Báo cáo',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_7 AND PageCode = N'PageBC_XlyMo';
END
GO

DECLARE @CategoryID_8 INT;
SELECT @CategoryID_8 = CategoryID FROM dbo.GPB_PQ_Category WHERE CategoryCode = N'catQuanTri';
IF @CategoryID_8 IS NULL
    THROW 50000, N'Không tìm thấy CategoryID cho catQuanTri', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Page WHERE CategoryID = @CategoryID_8 AND PageCode = N'pageHeThong')
BEGIN
    INSERT INTO dbo.GPB_PQ_Page(CategoryID, PageCode, PageName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@CategoryID_8, N'pageHeThong', N'Hệ thống', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Page
       SET PageName = N'Hệ thống',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE CategoryID = @CategoryID_8 AND PageCode = N'pageHeThong';
END
GO

DECLARE @PageID_1 INT;
SELECT @PageID_1 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ';

IF @PageID_1 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_1 AND GroupCode = N'groupNhapKQ')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_1, N'groupNhapKQ', N'Nhập kết quả', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Nhập kết quả',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_1 AND GroupCode = N'groupNhapKQ';
END
GO

DECLARE @PageID_2 INT;
SELECT @PageID_2 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ';

IF @PageID_2 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_2 AND GroupCode = N'groupChupHinh')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_2, N'groupChupHinh', N'Chụp hình', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Chụp hình',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_2 AND GroupCode = N'groupChupHinh';
END
GO

DECLARE @PageID_3 INT;
SELECT @PageID_3 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ';

IF @PageID_3 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_3 AND GroupCode = N'groupTienIch')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_3, N'groupTienIch', N'Tiện ích', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Tiện ích',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_3 AND GroupCode = N'groupTienIch';
END
GO

DECLARE @PageID_4 INT;
SELECT @PageID_4 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB';

IF @PageID_4 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageBC_KQ_GPB', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_4 AND GroupCode = N'groupBCThuLao')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_4, N'groupBCThuLao', N'Thù Lao', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Thù Lao',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_4 AND GroupCode = N'groupBCThuLao';
END
GO

DECLARE @PageID_5 INT;
SELECT @PageID_5 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB';

IF @PageID_5 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageBC_KQ_GPB', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_5 AND GroupCode = N'groupQLLam')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_5, N'groupQLLam', N'Quản lý Lam', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Quản lý Lam',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_5 AND GroupCode = N'groupQLLam';
END
GO

DECLARE @PageID_6 INT;
SELECT @PageID_6 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT';

IF @PageID_6 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageQL_HCVT', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_6 AND GroupCode = N'groupQL_DMHC')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_6, N'groupQL_DMHC', N'Quản lý danh mục', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Quản lý danh mục',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_6 AND GroupCode = N'groupQL_DMHC';
END
GO

DECLARE @PageID_7 INT;
SELECT @PageID_7 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT';

IF @PageID_7 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageQL_HCVT', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_7 AND GroupCode = N'groupQLTaiChinh')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_7, N'groupQLTaiChinh', N'Quản lý tài chính', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Quản lý tài chính',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_7 AND GroupCode = N'groupQLTaiChinh';
END
GO

DECLARE @PageID_8 INT;
SELECT @PageID_8 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT';

IF @PageID_8 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageQL_HCVT', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_8 AND GroupCode = N'groupQLKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_8, N'groupQLKho', N'Quản lý kho', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Quản lý kho',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_8 AND GroupCode = N'groupQLKho';
END
GO

DECLARE @PageID_9 INT;
SELECT @PageID_9 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT';

IF @PageID_9 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageBC_HCVT', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_9 AND GroupCode = N'groupBaoCaoKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_9, N'groupBaoCaoKho', N'Báo cáo kho', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Báo cáo kho',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_9 AND GroupCode = N'groupBaoCaoKho';
END
GO

DECLARE @PageID_10 INT;
SELECT @PageID_10 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT';

IF @PageID_10 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageBC_HCVT', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_10 AND GroupCode = N'groupBCTaiChinhKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_10, N'groupBCTaiChinhKho', N'Báo cáo tài chính', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Báo cáo tài chính',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_10 AND GroupCode = N'groupBCTaiChinhKho';
END
GO

DECLARE @PageID_11 INT;
SELECT @PageID_11 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageQLMay';

IF @PageID_11 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageQLMay', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_11 AND GroupCode = N'groupQLMay')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_11, N'groupQLMay', N'Quản lý máy', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Quản lý máy',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_11 AND GroupCode = N'groupQLMay';
END
GO

DECLARE @PageID_12 INT;
SELECT @PageID_12 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo';

IF @PageID_12 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_12 AND GroupCode = N'groupDaiThe')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_12, N'groupDaiThe', N'Đại thể (Grossing)', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Đại thể (Grossing)',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_12 AND GroupCode = N'groupDaiThe';
END
GO

DECLARE @PageID_13 INT;
SELECT @PageID_13 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo';

IF @PageID_13 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_13 AND GroupCode = N'groupXlyMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_13, N'groupXlyMo', N'Xử lý mô (Tissue Processing)', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Xử lý mô (Tissue Processing)',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_13 AND GroupCode = N'groupXlyMo';
END
GO

DECLARE @PageID_14 INT;
SELECT @PageID_14 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo';

IF @PageID_14 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_14 AND GroupCode = N'groupDucBlock')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_14, N'groupDucBlock', N'Đúc block (Embedding)', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Đúc block (Embedding)',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_14 AND GroupCode = N'groupDucBlock';
END
GO

DECLARE @PageID_15 INT;
SELECT @PageID_15 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo';

IF @PageID_15 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_15 AND GroupCode = N'groupCatLoc')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_15, N'groupCatLoc', N'Cắt lọc (Sectioning)', 4, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Cắt lọc (Sectioning)',
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_15 AND GroupCode = N'groupCatLoc';
END
GO

DECLARE @PageID_16 INT;
SELECT @PageID_16 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo';

IF @PageID_16 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_16 AND GroupCode = N'groupNhuom')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_16, N'groupNhuom', N'Nhuộm (Staining)', 5, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Nhuộm (Staining)',
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_16 AND GroupCode = N'groupNhuom';
END
GO

DECLARE @PageID_17 INT;
SELECT @PageID_17 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageBC_XlyMo';

IF @PageID_17 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho PageBC_XlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_17 AND GroupCode = N'ribbonPageGroup18')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_17, N'ribbonPageGroup18', N'CheckPoint', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'CheckPoint',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_17 AND GroupCode = N'ribbonPageGroup18';
END
GO

DECLARE @PageID_18 INT;
SELECT @PageID_18 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong';

IF @PageID_18 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageHeThong', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_18 AND GroupCode = N'groupThietBi')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_18, N'groupThietBi', N'Thiết bị', 1, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Thiết bị',
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_18 AND GroupCode = N'groupThietBi';
END
GO

DECLARE @PageID_19 INT;
SELECT @PageID_19 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong';

IF @PageID_19 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageHeThong', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_19 AND GroupCode = N'groupDuLieu')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_19, N'groupDuLieu', N'Dữ liệu', 2, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Dữ liệu',
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_19 AND GroupCode = N'groupDuLieu';
END
GO

DECLARE @PageID_20 INT;
SELECT @PageID_20 = P.PageID
FROM dbo.GPB_PQ_Page P
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong';

IF @PageID_20 IS NULL
    THROW 50000, N'Không tìm thấy PageID cho pageHeThong', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Group WHERE PageID = @PageID_20 AND GroupCode = N'groupNguoiDung')
BEGIN
    INSERT INTO dbo.GPB_PQ_Group(PageID, GroupCode, GroupName, DisplayOrder, IsActive, CreatedBy)
    VALUES (@PageID_20, N'groupNguoiDung', N'Người dùng', 3, 1, N'frmFromMain');
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Group
       SET GroupName = N'Người dùng',
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE PageID = @PageID_20 AND GroupCode = N'groupNguoiDung';
END
GO

DECLARE @GroupID_1 INT;
SELECT @GroupID_1 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_1 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_1 AND FunctionCode = N'btnTiepNhan')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_1, N'btnTiepNhan', N'Tiếp nhận bệnh nhân', N'btnTiepNhan',
        N'btnTiepNhan', N'btnTiepNhan_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Tiếp nhận bệnh nhân',
           FormName = COALESCE(FormName, N'btnTiepNhan'),
           ControlName = N'btnTiepNhan',
           HandlerName = N'btnTiepNhan_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_1 AND FunctionCode = N'btnTiepNhan';
END
GO

DECLARE @GroupID_2 INT;
SELECT @GroupID_2 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_2 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_2 AND FunctionCode = N'btnTiepNhanAPI')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_2, N'btnTiepNhanAPI', N'Tiếp nhận từ HIS', N'btnTiepNhanAPI',
        N'btnTiepNhanAPI', N'btnTiepNhanAPI_ItemClick', 0, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Tiếp nhận từ HIS',
           FormName = COALESCE(FormName, N'btnTiepNhanAPI'),
           ControlName = N'btnTiepNhanAPI',
           HandlerName = N'btnTiepNhanAPI_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_2 AND FunctionCode = N'btnTiepNhanAPI';
END
GO

DECLARE @GroupID_3 INT;
SELECT @GroupID_3 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_3 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_3 AND FunctionCode = N'barButtonItem5')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_3, N'barButtonItem5', N'Danh sách đã tiếp nhận', N'barButtonItem5',
        N'barButtonItem5', N'barButtonItem5_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Danh sách đã tiếp nhận',
           FormName = COALESCE(FormName, N'barButtonItem5'),
           ControlName = N'barButtonItem5',
           HandlerName = N'barButtonItem5_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_3 AND FunctionCode = N'barButtonItem5';
END
GO

DECLARE @GroupID_4 INT;
SELECT @GroupID_4 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_4 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_4 AND FunctionCode = N'btnPAP')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_4, N'btnPAP', N'Nhập kết quả PAP', N'btnPAP',
        N'btnPAP', N'btnPAP_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Nhập kết quả PAP',
           FormName = COALESCE(FormName, N'btnPAP'),
           ControlName = N'btnPAP',
           HandlerName = N'btnPAP_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_4 AND FunctionCode = N'btnPAP';
END
GO

DECLARE @GroupID_5 INT;
SELECT @GroupID_5 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_5 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_5 AND FunctionCode = N'btnNhapKQFNA')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_5, N'btnNhapKQFNA', N'Nhập kết quả tế bào', N'btnNhapKQFNA',
        N'btnNhapKQFNA', N'btnNhapKQFNA_ItemClick', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Nhập kết quả tế bào',
           FormName = COALESCE(FormName, N'btnNhapKQFNA'),
           ControlName = N'btnNhapKQFNA',
           HandlerName = N'btnNhapKQFNA_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_5 AND FunctionCode = N'btnNhapKQFNA';
END
GO

DECLARE @GroupID_6 INT;
SELECT @GroupID_6 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_6 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_6 AND FunctionCode = N'btnKQGPB')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_6, N'btnKQGPB', N'Nhập kết quả GPB', N'btnKQGPB',
        N'btnKQGPB', N'btnKQGPB_ItemClick', 1, 6, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Nhập kết quả GPB',
           FormName = COALESCE(FormName, N'btnKQGPB'),
           ControlName = N'btnKQGPB',
           HandlerName = N'btnKQGPB_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_6 AND FunctionCode = N'btnKQGPB';
END
GO

DECLARE @GroupID_7 INT;
SELECT @GroupID_7 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupNhapKQ';

IF @GroupID_7 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhapKQ', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_7 AND FunctionCode = N'barScanKQ')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_7, N'barScanKQ', N'ScanKQ', N'barScanKQ',
        N'barScanKQ', N'barScanKQ_ItemClick', 1, 7, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'ScanKQ',
           FormName = COALESCE(FormName, N'barScanKQ'),
           ControlName = N'barScanKQ',
           HandlerName = N'barScanKQ_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 7,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_7 AND FunctionCode = N'barScanKQ';
END
GO

DECLARE @GroupID_8 INT;
SELECT @GroupID_8 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupChupHinh';

IF @GroupID_8 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupChupHinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_8 AND FunctionCode = N'btnChupHinh')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_8, N'btnChupHinh', N'Chụp hình DS', N'btnChupHinh',
        N'btnChupHinh', N'btnChupHinh_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Chụp hình DS',
           FormName = COALESCE(FormName, N'btnChupHinh'),
           ControlName = N'btnChupHinh',
           HandlerName = N'btnChupHinh_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_8 AND FunctionCode = N'btnChupHinh';
END
GO

DECLARE @GroupID_9 INT;
SELECT @GroupID_9 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupChupHinh';

IF @GroupID_9 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupChupHinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_9 AND FunctionCode = N'btnChupHinh2')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_9, N'btnChupHinh2', N'Chụp hình AF', N'btnChupHinh2',
        N'btnChupHinh2', N'btnChupHinh2_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Chụp hình AF',
           FormName = COALESCE(FormName, N'btnChupHinh2'),
           ControlName = N'btnChupHinh2',
           HandlerName = N'btnChupHinh2_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_9 AND FunctionCode = N'btnChupHinh2';
END
GO

DECLARE @GroupID_10 INT;
SELECT @GroupID_10 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupChupHinh';

IF @GroupID_10 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupChupHinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_10 AND FunctionCode = N'bbiChupHinhV2')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_10, N'bbiChupHinhV2', N'Chụp Hình V2', N'bbiChupHinhV2',
        N'bbiChupHinhV2', N'bbiChupHinhV2_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Chụp Hình V2',
           FormName = COALESCE(FormName, N'bbiChupHinhV2'),
           ControlName = N'bbiChupHinhV2',
           HandlerName = N'bbiChupHinhV2_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_10 AND FunctionCode = N'bbiChupHinhV2';
END
GO

DECLARE @GroupID_11 INT;
SELECT @GroupID_11 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupChupHinh';

IF @GroupID_11 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupChupHinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_11 AND FunctionCode = N'barToupCam')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_11, N'barToupCam', N'Chụp hình ToupCam', N'barToupCam',
        N'barToupCam', N'barToupCam_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Chụp hình ToupCam',
           FormName = COALESCE(FormName, N'barToupCam'),
           ControlName = N'barToupCam',
           HandlerName = N'barToupCam_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_11 AND FunctionCode = N'barToupCam';
END
GO

DECLARE @GroupID_12 INT;
SELECT @GroupID_12 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_12 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_12 AND FunctionCode = N'btnVietTat')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_12, N'btnVietTat', N'Viết tắt', N'btnVietTat',
        N'btnVietTat', N'btnVietTat_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Viết tắt',
           FormName = COALESCE(FormName, N'btnVietTat'),
           ControlName = N'btnVietTat',
           HandlerName = N'btnVietTat_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_12 AND FunctionCode = N'btnVietTat';
END
GO

DECLARE @GroupID_13 INT;
SELECT @GroupID_13 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_13 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_13 AND FunctionCode = N'btnThemBSCD')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_13, N'btnThemBSCD', N'BS Chỉ Định', N'btnThemBSCD',
        N'btnThemBSCD', N'btnThemBSCD_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'BS Chỉ Định',
           FormName = COALESCE(FormName, N'btnThemBSCD'),
           ControlName = N'btnThemBSCD',
           HandlerName = N'btnThemBSCD_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_13 AND FunctionCode = N'btnThemBSCD';
END
GO

DECLARE @GroupID_14 INT;
SELECT @GroupID_14 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_14 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_14 AND FunctionCode = N'btnThemDVGui')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_14, N'btnThemDVGui', N'Đơn vị gửi mẫu', N'btnThemDVGui',
        N'btnThemDVGui', N'btnThemDVGui_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Đơn vị gửi mẫu',
           FormName = COALESCE(FormName, N'btnThemDVGui'),
           ControlName = N'btnThemDVGui',
           HandlerName = N'btnThemDVGui_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_14 AND FunctionCode = N'btnThemDVGui';
END
GO

DECLARE @GroupID_15 INT;
SELECT @GroupID_15 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_15 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_15 AND FunctionCode = N'barButtonItem4')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_15, N'barButtonItem4', N'Dịch Vụ', N'barButtonItem4',
        N'barButtonItem4', N'barButtonItem4_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Dịch Vụ',
           FormName = COALESCE(FormName, N'barButtonItem4'),
           ControlName = N'barButtonItem4',
           HandlerName = N'barButtonItem4_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_15 AND FunctionCode = N'barButtonItem4';
END
GO

DECLARE @GroupID_16 INT;
SELECT @GroupID_16 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_16 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_16 AND FunctionCode = N'barGiaDVu')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_16, N'barGiaDVu', N'Giá Dịch Vụ', N'barGiaDVu',
        N'barGiaDVu', N'barGiaDVu_ItemClick', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Giá Dịch Vụ',
           FormName = COALESCE(FormName, N'barGiaDVu'),
           ControlName = N'barGiaDVu',
           HandlerName = N'barGiaDVu_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_16 AND FunctionCode = N'barGiaDVu';
END
GO

DECLARE @GroupID_17 INT;
SELECT @GroupID_17 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_17 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_17 AND FunctionCode = N'barThemPPMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_17, N'barThemPPMo', N'PP Mổ', N'barThemPPMo',
        N'barThemPPMo', N'barThemPPMo_ItemClick', 1, 6, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'PP Mổ',
           FormName = COALESCE(FormName, N'barThemPPMo'),
           ControlName = N'barThemPPMo',
           HandlerName = N'barThemPPMo_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_17 AND FunctionCode = N'barThemPPMo';
END
GO

DECLARE @GroupID_18 INT;
SELECT @GroupID_18 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_18 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_18 AND FunctionCode = N'barSettingTGTKQ')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_18, N'barSettingTGTKQ', N'Setting TG Trả KQ', N'barSettingTGTKQ',
        N'barSettingTGTKQ', N'barSettingTGTKQ_ItemClick', 1, 7, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Setting TG Trả KQ',
           FormName = COALESCE(FormName, N'barSettingTGTKQ'),
           ControlName = N'barSettingTGTKQ',
           HandlerName = N'barSettingTGTKQ_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 7,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_18 AND FunctionCode = N'barSettingTGTKQ';
END
GO

DECLARE @GroupID_19 INT;
SELECT @GroupID_19 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageNhapKQ'
  AND G.GroupCode = N'groupTienIch';

IF @GroupID_19 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupTienIch', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_19 AND FunctionCode = N'barThemSaler')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_19, N'barThemSaler', N'Thêm Saler', N'barADDSaler',
        N'barThemSaler', N'barADDSaler_ItemClick', 1, 8, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thêm Saler',
           FormName = COALESCE(FormName, N'barADDSaler'),
           ControlName = N'barThemSaler',
           HandlerName = N'barADDSaler_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 8,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_19 AND FunctionCode = N'barThemSaler';
END
GO

DECLARE @GroupID_20 INT;
SELECT @GroupID_20 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_20 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_20 AND FunctionCode = N'btnThuLaoKQ')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_20, N'btnThuLaoKQ', N'Thù lao theo ngày kết quả', N'btnThuLaoKQ',
        N'btnThuLaoKQ', N'btnThuLaoKQ_ItemClick', 0, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thù lao theo ngày kết quả',
           FormName = COALESCE(FormName, N'btnThuLaoKQ'),
           ControlName = N'btnThuLaoKQ',
           HandlerName = N'btnThuLaoKQ_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_20 AND FunctionCode = N'btnThuLaoKQ';
END
GO

DECLARE @GroupID_21 INT;
SELECT @GroupID_21 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_21 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_21 AND FunctionCode = N'barButtonItem3')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_21, N'barButtonItem3', N'Thù lao theo ngày nhận mẫu', N'barButtonItem3',
        N'barButtonItem3', N'barButtonItem3_ItemClick', 0, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thù lao theo ngày nhận mẫu',
           FormName = COALESCE(FormName, N'barButtonItem3'),
           ControlName = N'barButtonItem3',
           HandlerName = N'barButtonItem3_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_21 AND FunctionCode = N'barButtonItem3';
END
GO

DECLARE @GroupID_22 INT;
SELECT @GroupID_22 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_22 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_22 AND FunctionCode = N'barBCThuLaoTheoDVGuiMau')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_22, N'barBCThuLaoTheoDVGuiMau', N'Báo cáo thù lao theo ĐV gửi mẫu', N'barBCThuLaoTheoDVGuiMau',
        N'barBCThuLaoTheoDVGuiMau', N'barBCThuLaoTheoDVGuiMau_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo thù lao theo ĐV gửi mẫu',
           FormName = COALESCE(FormName, N'barBCThuLaoTheoDVGuiMau'),
           ControlName = N'barBCThuLaoTheoDVGuiMau',
           HandlerName = N'barBCThuLaoTheoDVGuiMau_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_22 AND FunctionCode = N'barBCThuLaoTheoDVGuiMau';
END
GO

DECLARE @GroupID_23 INT;
SELECT @GroupID_23 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_23 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_23 AND FunctionCode = N'barButtonItem2')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_23, N'barButtonItem2', N'Thống kê thù lao theo BSTH', N'barButtonItem2',
        N'barButtonItem2', N'barButtonItem2_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thống kê thù lao theo BSTH',
           FormName = COALESCE(FormName, N'barButtonItem2'),
           ControlName = N'barButtonItem2',
           HandlerName = N'barButtonItem2_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_23 AND FunctionCode = N'barButtonItem2';
END
GO

DECLARE @GroupID_24 INT;
SELECT @GroupID_24 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_24 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_24 AND FunctionCode = N'btnTKThuLaoBSCD')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_24, N'btnTKThuLaoBSCD', N'Thống kê thù lao theo BSCD', N'btnTKThuLaoBSCD',
        N'btnTKThuLaoBSCD', N'btnTKThuLaoBSCD_ItemClick', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thống kê thù lao theo BSCD',
           FormName = COALESCE(FormName, N'btnTKThuLaoBSCD'),
           ControlName = N'btnTKThuLaoBSCD',
           HandlerName = N'btnTKThuLaoBSCD_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_24 AND FunctionCode = N'btnTKThuLaoBSCD';
END
GO

DECLARE @GroupID_25 INT;
SELECT @GroupID_25 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupBCThuLao';

IF @GroupID_25 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCThuLao', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_25 AND FunctionCode = N'bbiBCNVSale')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_25, N'bbiBCNVSale', N'Báo cáo theo NV Sale', N'bbiBCNVSale',
        N'bbiBCNVSale', N'bbiBCNVSale_ItemClick', 1, 6, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo theo NV Sale',
           FormName = COALESCE(FormName, N'bbiBCNVSale'),
           ControlName = N'bbiBCNVSale',
           HandlerName = N'bbiBCNVSale_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_25 AND FunctionCode = N'bbiBCNVSale';
END
GO

DECLARE @GroupID_26 INT;
SELECT @GroupID_26 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLKetQua'
  AND P.PageCode = N'PageBC_KQ_GPB'
  AND G.GroupCode = N'groupQLLam';

IF @GroupID_26 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLLam', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_26 AND FunctionCode = N'barTheodoiLam')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_26, N'barTheodoiLam', N'Theo dõi lam', N'barTheodoiLam',
        N'barTheodoiLam', N'barTheodoiLam_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Theo dõi lam',
           FormName = COALESCE(FormName, N'barTheodoiLam'),
           ControlName = N'barTheodoiLam',
           HandlerName = N'barTheodoiLam_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_26 AND FunctionCode = N'barTheodoiLam';
END
GO

DECLARE @GroupID_27 INT;
SELECT @GroupID_27 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_27 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_27 AND FunctionCode = N'bar_HC_DMHoaChat_VatTu')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_27, N'bar_HC_DMHoaChat_VatTu', N'DM Hoá Chất/Vật Tư', N'barDMHoaChat_VatTu',
        N'bar_HC_DMHoaChat_VatTu', N'barDMHoaChat_VatTu_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'DM Hoá Chất/Vật Tư',
           FormName = COALESCE(FormName, N'barDMHoaChat_VatTu'),
           ControlName = N'bar_HC_DMHoaChat_VatTu',
           HandlerName = N'barDMHoaChat_VatTu_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_27 AND FunctionCode = N'bar_HC_DMHoaChat_VatTu';
END
GO

DECLARE @GroupID_28 INT;
SELECT @GroupID_28 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_28 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_28 AND FunctionCode = N'bar_HC_NCC')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_28, N'bar_HC_NCC', N'DM Nhà Cung cấp', N'barNCC',
        N'bar_HC_NCC', N'barNCC_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'DM Nhà Cung cấp',
           FormName = COALESCE(FormName, N'barNCC'),
           ControlName = N'bar_HC_NCC',
           HandlerName = N'barNCC_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_28 AND FunctionCode = N'bar_HC_NCC';
END
GO

DECLARE @GroupID_29 INT;
SELECT @GroupID_29 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_29 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_29 AND FunctionCode = N'bar_HC_PPThanhToan')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_29, N'bar_HC_PPThanhToan', N'PP Thanh Toán', N'barPPThanhToan',
        N'bar_HC_PPThanhToan', N'barPPThanhToan_ItemClick', 0, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'PP Thanh Toán',
           FormName = COALESCE(FormName, N'barPPThanhToan'),
           ControlName = N'bar_HC_PPThanhToan',
           HandlerName = N'barPPThanhToan_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_29 AND FunctionCode = N'bar_HC_PPThanhToan';
END
GO

DECLARE @GroupID_30 INT;
SELECT @GroupID_30 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_30 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_30 AND FunctionCode = N'bar_HC_HeSoQuyChuan')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_30, N'bar_HC_HeSoQuyChuan', N'Hệ số quy chuẩn', N'barHeSoQuyChuan',
        N'bar_HC_HeSoQuyChuan', N'barHeSoQuyChuan_ItemClick', 0, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Hệ số quy chuẩn',
           FormName = COALESCE(FormName, N'barHeSoQuyChuan'),
           ControlName = N'bar_HC_HeSoQuyChuan',
           HandlerName = N'barHeSoQuyChuan_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_30 AND FunctionCode = N'bar_HC_HeSoQuyChuan';
END
GO

DECLARE @GroupID_31 INT;
SELECT @GroupID_31 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_31 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_31 AND FunctionCode = N'bar_HC_DVT')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_31, N'bar_HC_DVT', N'DM ĐVT', N'barDVT',
        N'bar_HC_DVT', N'barDVT_ItemClick', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'DM ĐVT',
           FormName = COALESCE(FormName, N'barDVT'),
           ControlName = N'bar_HC_DVT',
           HandlerName = N'barDVT_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_31 AND FunctionCode = N'bar_HC_DVT';
END
GO

DECLARE @GroupID_32 INT;
SELECT @GroupID_32 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_32 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_32 AND FunctionCode = N'bar_HC_TyLeQuyDoi')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_32, N'bar_HC_TyLeQuyDoi', N'DM Tỷ lệ quy đổi', N'barTyLeQuyDoi',
        N'bar_HC_TyLeQuyDoi', N'barTyLeQuyDoi_ItemClick', 0, 6, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'DM Tỷ lệ quy đổi',
           FormName = COALESCE(FormName, N'barTyLeQuyDoi'),
           ControlName = N'bar_HC_TyLeQuyDoi',
           HandlerName = N'barTyLeQuyDoi_ItemClick',
           IsVisibleOnMenu = 0,
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_32 AND FunctionCode = N'bar_HC_TyLeQuyDoi';
END
GO

DECLARE @GroupID_33 INT;
SELECT @GroupID_33 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQL_DMHC';

IF @GroupID_33 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQL_DMHC', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_33 AND FunctionCode = N'bar_HC_DM_NSX')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_33, N'bar_HC_DM_NSX', N'Danh mục nhà sản xuất', N'barDM_NSX',
        N'bar_HC_DM_NSX', N'barDM_NSX_ItemClick', 1, 7, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Danh mục nhà sản xuất',
           FormName = COALESCE(FormName, N'barDM_NSX'),
           ControlName = N'bar_HC_DM_NSX',
           HandlerName = N'barDM_NSX_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 7,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_33 AND FunctionCode = N'bar_HC_DM_NSX';
END
GO

DECLARE @GroupID_34 INT;
SELECT @GroupID_34 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLTaiChinh';

IF @GroupID_34 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLTaiChinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_34 AND FunctionCode = N'bbi_HC_ThanhToan')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_34, N'bbi_HC_ThanhToan', N'Thanh toán', N'bbiThanhToan',
        N'bbi_HC_ThanhToan', N'bbiThanhToan_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thanh toán',
           FormName = COALESCE(FormName, N'bbiThanhToan'),
           ControlName = N'bbi_HC_ThanhToan',
           HandlerName = N'bbiThanhToan_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_34 AND FunctionCode = N'bbi_HC_ThanhToan';
END
GO

DECLARE @GroupID_35 INT;
SELECT @GroupID_35 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLTaiChinh';

IF @GroupID_35 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLTaiChinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_35 AND FunctionCode = N'bbi_HC_HoaDon')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_35, N'bbi_HC_HoaDon', N'Hoá đơn', N'bbiHoaDon',
        N'bbi_HC_HoaDon', N'bbiHoaDon_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Hoá đơn',
           FormName = COALESCE(FormName, N'bbiHoaDon'),
           ControlName = N'bbi_HC_HoaDon',
           HandlerName = N'bbiHoaDon_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_35 AND FunctionCode = N'bbi_HC_HoaDon';
END
GO

DECLARE @GroupID_36 INT;
SELECT @GroupID_36 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLTaiChinh';

IF @GroupID_36 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLTaiChinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_36 AND FunctionCode = N'bbi_HC_CongNo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_36, N'bbi_HC_CongNo', N'Theo dõi công nợ', N'bbiCongNo',
        N'bbi_HC_CongNo', N'bbiCongNo_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Theo dõi công nợ',
           FormName = COALESCE(FormName, N'bbiCongNo'),
           ControlName = N'bbi_HC_CongNo',
           HandlerName = N'bbiCongNo_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_36 AND FunctionCode = N'bbi_HC_CongNo';
END
GO

DECLARE @GroupID_37 INT;
SELECT @GroupID_37 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLTaiChinh';

IF @GroupID_37 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLTaiChinh', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_37 AND FunctionCode = N'bbi_HC_DinhMuc')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_37, N'bbi_HC_DinhMuc', N'Định mức sử dụng', N'bbiDinhMuc',
        N'bbi_HC_DinhMuc', N'bbiDinhMuc_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Định mức sử dụng',
           FormName = COALESCE(FormName, N'bbiDinhMuc'),
           ControlName = N'bbi_HC_DinhMuc',
           HandlerName = N'bbiDinhMuc_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_37 AND FunctionCode = N'bbi_HC_DinhMuc';
END
GO

DECLARE @GroupID_38 INT;
SELECT @GroupID_38 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_38 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_38 AND FunctionCode = N'bar_HC_PhieuPR')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_38, N'bar_HC_PhieuPR', N'Phiếu đề xuất', N'barPR',
        N'bar_HC_PhieuPR', N'barPR_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Phiếu đề xuất',
           FormName = COALESCE(FormName, N'barPR'),
           ControlName = N'bar_HC_PhieuPR',
           HandlerName = N'barPR_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_38 AND FunctionCode = N'bar_HC_PhieuPR';
END
GO

DECLARE @GroupID_39 INT;
SELECT @GroupID_39 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_39 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_39 AND FunctionCode = N'bbt_HC_PhieuDatHang')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_39, N'bbt_HC_PhieuDatHang', N'Phiếu đặt hàng', N'bbtPhieuDatHang',
        N'bbt_HC_PhieuDatHang', N'bbtPhieuDatHang_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Phiếu đặt hàng',
           FormName = COALESCE(FormName, N'bbtPhieuDatHang'),
           ControlName = N'bbt_HC_PhieuDatHang',
           HandlerName = N'bbtPhieuDatHang_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_39 AND FunctionCode = N'bbt_HC_PhieuDatHang';
END
GO

DECLARE @GroupID_40 INT;
SELECT @GroupID_40 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_40 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_40 AND FunctionCode = N'bbi_HC_NhapKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_40, N'bbi_HC_NhapKho', N'Nhập kho', N'bbiNhapKho',
        N'bbi_HC_NhapKho', N'bbiNhapKho_ItemClick', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Nhập kho',
           FormName = COALESCE(FormName, N'bbiNhapKho'),
           ControlName = N'bbi_HC_NhapKho',
           HandlerName = N'bbiNhapKho_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_40 AND FunctionCode = N'bbi_HC_NhapKho';
END
GO

DECLARE @GroupID_41 INT;
SELECT @GroupID_41 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_41 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_41 AND FunctionCode = N'bbi_HC_XuatKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_41, N'bbi_HC_XuatKho', N'Xuất kho', N'bbiXuatKho',
        N'bbi_HC_XuatKho', N'bbiXuatKho_ItemClick', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Xuất kho',
           FormName = COALESCE(FormName, N'bbiXuatKho'),
           ControlName = N'bbi_HC_XuatKho',
           HandlerName = N'bbiXuatKho_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_41 AND FunctionCode = N'bbi_HC_XuatKho';
END
GO

DECLARE @GroupID_42 INT;
SELECT @GroupID_42 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_42 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_42 AND FunctionCode = N'bbi_HC_KiemKe')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_42, N'bbi_HC_KiemKe', N'Kiểm kê', N'bbiKiemKe',
        N'bbi_HC_KiemKe', N'bbiKiemKe_ItemClick', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Kiểm kê',
           FormName = COALESCE(FormName, N'bbiKiemKe'),
           ControlName = N'bbi_HC_KiemKe',
           HandlerName = N'bbiKiemKe_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_42 AND FunctionCode = N'bbi_HC_KiemKe';
END
GO

DECLARE @GroupID_43 INT;
SELECT @GroupID_43 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_43 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_43 AND FunctionCode = N'bbi_HC_ChotKy')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_43, N'bbi_HC_ChotKy', N'Chốt kỳ', N'bbiChotKy',
        N'bbi_HC_ChotKy', N'bbiChotKy_ItemClick', 1, 6, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Chốt kỳ',
           FormName = COALESCE(FormName, N'bbiChotKy'),
           ControlName = N'bbi_HC_ChotKy',
           HandlerName = N'bbiChotKy_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 6,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_43 AND FunctionCode = N'bbi_HC_ChotKy';
END
GO

DECLARE @GroupID_44 INT;
SELECT @GroupID_44 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_44 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_44 AND FunctionCode = N'bbi_HC_TheKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_44, N'bbi_HC_TheKho', N'Thẻ kho', N'bbiTheKho',
        N'bbi_HC_TheKho', N'bbiTheKho_ItemClick', 1, 7, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Thẻ kho',
           FormName = COALESCE(FormName, N'bbiTheKho'),
           ControlName = N'bbi_HC_TheKho',
           HandlerName = N'bbiTheKho_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 7,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_44 AND FunctionCode = N'bbi_HC_TheKho';
END
GO

DECLARE @GroupID_45 INT;
SELECT @GroupID_45 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'pageQL_HCVT'
  AND G.GroupCode = N'groupQLKho';

IF @GroupID_45 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_45 AND FunctionCode = N'bbi_HC_XemTon')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_45, N'bbi_HC_XemTon', N'Xem Tồn Kho', N'bbiXemTon',
        N'bbi_HC_XemTon', N'bbiXemTon_ItemClick', 1, 8, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Xem Tồn Kho',
           FormName = COALESCE(FormName, N'bbiXemTon'),
           ControlName = N'bbi_HC_XemTon',
           HandlerName = N'bbiXemTon_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 8,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_45 AND FunctionCode = N'bbi_HC_XemTon';
END
GO

DECLARE @GroupID_46 INT;
SELECT @GroupID_46 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBaoCaoKho';

IF @GroupID_46 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBaoCaoKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_46 AND FunctionCode = N'bbiBCTonKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_46, N'bbiBCTonKho', N'Bái cáo tồn kho', N'bbiBCTonKho',
        N'bbiBCTonKho', N'', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Bái cáo tồn kho',
           FormName = COALESCE(FormName, N'bbiBCTonKho'),
           ControlName = N'bbiBCTonKho',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_46 AND FunctionCode = N'bbiBCTonKho';
END
GO

DECLARE @GroupID_47 INT;
SELECT @GroupID_47 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBaoCaoKho';

IF @GroupID_47 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBaoCaoKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_47 AND FunctionCode = N'bbiBCNhapKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_47, N'bbiBCNhapKho', N'Báo cáo nhập kho', N'bbiBCNhapKho',
        N'bbiBCNhapKho', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo nhập kho',
           FormName = COALESCE(FormName, N'bbiBCNhapKho'),
           ControlName = N'bbiBCNhapKho',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_47 AND FunctionCode = N'bbiBCNhapKho';
END
GO

DECLARE @GroupID_48 INT;
SELECT @GroupID_48 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBaoCaoKho';

IF @GroupID_48 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBaoCaoKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_48 AND FunctionCode = N'bbiBCXuatKho')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_48, N'bbiBCXuatKho', N'Báo cáo xuất kho', N'bbiBCXuatKho',
        N'bbiBCXuatKho', N'', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo xuất kho',
           FormName = COALESCE(FormName, N'bbiBCXuatKho'),
           ControlName = N'bbiBCXuatKho',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_48 AND FunctionCode = N'bbiBCXuatKho';
END
GO

DECLARE @GroupID_49 INT;
SELECT @GroupID_49 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBaoCaoKho';

IF @GroupID_49 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBaoCaoKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_49 AND FunctionCode = N'bbiBCHieuXuat')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_49, N'bbiBCHieuXuat', N'Báo cáo hiệu suất sử dụng', N'bbiBCHieuXuat',
        N'bbiBCHieuXuat', N'', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo hiệu suất sử dụng',
           FormName = COALESCE(FormName, N'bbiBCHieuXuat'),
           ControlName = N'bbiBCHieuXuat',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_49 AND FunctionCode = N'bbiBCHieuXuat';
END
GO

DECLARE @GroupID_50 INT;
SELECT @GroupID_50 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBCTaiChinhKho';

IF @GroupID_50 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCTaiChinhKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_50 AND FunctionCode = N'bbiBCTienDoThanhToan')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_50, N'bbiBCTienDoThanhToan', N'Báo cáo tiến độ thanh toán', N'bbiBCTienDoThanhToan',
        N'bbiBCTienDoThanhToan', N'', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo tiến độ thanh toán',
           FormName = COALESCE(FormName, N'bbiBCTienDoThanhToan'),
           ControlName = N'bbiBCTienDoThanhToan',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_50 AND FunctionCode = N'bbiBCTienDoThanhToan';
END
GO

DECLARE @GroupID_51 INT;
SELECT @GroupID_51 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBCTaiChinhKho';

IF @GroupID_51 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCTaiChinhKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_51 AND FunctionCode = N'bbiBCCongNo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_51, N'bbiBCCongNo', N'Báo cáo công nợ', N'bbiBCCongNo',
        N'bbiBCCongNo', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo công nợ',
           FormName = COALESCE(FormName, N'bbiBCCongNo'),
           ControlName = N'bbiBCCongNo',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_51 AND FunctionCode = N'bbiBCCongNo';
END
GO

DECLARE @GroupID_52 INT;
SELECT @GroupID_52 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBCTaiChinhKho';

IF @GroupID_52 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCTaiChinhKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_52 AND FunctionCode = N'bbiBCHieuSuat')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_52, N'bbiBCHieuSuat', N'Báo cáo hiệu suất sử dụng HC', N'bbiBCHieuSuat',
        N'bbiBCHieuSuat', N'', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo hiệu suất sử dụng HC',
           FormName = COALESCE(FormName, N'bbiBCHieuSuat'),
           ControlName = N'bbiBCHieuSuat',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_52 AND FunctionCode = N'bbiBCHieuSuat';
END
GO

DECLARE @GroupID_53 INT;
SELECT @GroupID_53 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageBC_HCVT'
  AND G.GroupCode = N'groupBCTaiChinhKho';

IF @GroupID_53 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupBCTaiChinhKho', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_53 AND FunctionCode = N'bbiBCTTSuDung')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_53, N'bbiBCTTSuDung', N'Báo cáo Tình trạng sử dụng', N'bbiBCTTSuDung',
        N'bbiBCTTSuDung', N'', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Báo cáo Tình trạng sử dụng',
           FormName = COALESCE(FormName, N'bbiBCTTSuDung'),
           ControlName = N'bbiBCTTSuDung',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_53 AND FunctionCode = N'bbiBCTTSuDung';
END
GO

DECLARE @GroupID_54 INT;
SELECT @GroupID_54 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageQLMay'
  AND G.GroupCode = N'groupQLMay';

IF @GroupID_54 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLMay', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_54 AND FunctionCode = N'barLyLichMay')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_54, N'barLyLichMay', N'Lý lịch máy', N'barLyLichMay',
        N'barLyLichMay', N'', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Lý lịch máy',
           FormName = COALESCE(FormName, N'barLyLichMay'),
           ControlName = N'barLyLichMay',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_54 AND FunctionCode = N'barLyLichMay';
END
GO

DECLARE @GroupID_55 INT;
SELECT @GroupID_55 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catHoaChatVatTu'
  AND P.PageCode = N'PageQLMay'
  AND G.GroupCode = N'groupQLMay';

IF @GroupID_55 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupQLMay', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_55 AND FunctionCode = N'barKiemTraMay')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_55, N'barKiemTraMay', N'Kiểm tra máy', N'barKiemTraMay',
        N'barKiemTraMay', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Kiểm tra máy',
           FormName = COALESCE(FormName, N'barKiemTraMay'),
           ControlName = N'barKiemTraMay',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_55 AND FunctionCode = N'barKiemTraMay';
END
GO

DECLARE @GroupID_56 INT;
SELECT @GroupID_56 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupDaiThe';

IF @GroupID_56 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupDaiThe', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_56 AND FunctionCode = N'bbiGrossing')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_56, N'bbiGrossing', N'Xử lý đại thể', N'bbiGrossing',
        N'bbiGrossing', N'bbiGrossing_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Xử lý đại thể',
           FormName = COALESCE(FormName, N'bbiGrossing'),
           ControlName = N'bbiGrossing',
           HandlerName = N'bbiGrossing_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_56 AND FunctionCode = N'bbiGrossing';
END
GO

DECLARE @GroupID_57 INT;
SELECT @GroupID_57 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupDaiThe';

IF @GroupID_57 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupDaiThe', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_57 AND FunctionCode = N'barTempDaiThe')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_57, N'barTempDaiThe', N'Template Miêu tả đại thể', N'barTempDaiThe',
        N'barTempDaiThe', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Template Miêu tả đại thể',
           FormName = COALESCE(FormName, N'barTempDaiThe'),
           ControlName = N'barTempDaiThe',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_57 AND FunctionCode = N'barTempDaiThe';
END
GO

DECLARE @GroupID_58 INT;
SELECT @GroupID_58 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupXlyMo';

IF @GroupID_58 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_58 AND FunctionCode = N'bbiTissueProcessing')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_58, N'bbiTissueProcessing', N'Xử lý mô', N'bbiTissueProcessing',
        N'bbiTissueProcessing', N'bbiTissueProcessing_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Xử lý mô',
           FormName = COALESCE(FormName, N'bbiTissueProcessing'),
           ControlName = N'bbiTissueProcessing',
           HandlerName = N'bbiTissueProcessing_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_58 AND FunctionCode = N'bbiTissueProcessing';
END
GO

DECLARE @GroupID_59 INT;
SELECT @GroupID_59 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupXlyMo';

IF @GroupID_59 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_59 AND FunctionCode = N'barDMMayXlyMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_59, N'barDMMayXlyMo', N'DM máy xử lý mô', N'barDMMayXlyMo',
        N'barDMMayXlyMo', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'DM máy xử lý mô',
           FormName = COALESCE(FormName, N'barDMMayXlyMo'),
           ControlName = N'barDMMayXlyMo',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_59 AND FunctionCode = N'barDMMayXlyMo';
END
GO

DECLARE @GroupID_60 INT;
SELECT @GroupID_60 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupXlyMo';

IF @GroupID_60 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupXlyMo', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_60 AND FunctionCode = N'barProtocolXlyMo')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_60, N'barProtocolXlyMo', N'Protocol xử lý mô', N'barProtocolXlyMo',
        N'barProtocolXlyMo', N'', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Protocol xử lý mô',
           FormName = COALESCE(FormName, N'barProtocolXlyMo'),
           ControlName = N'barProtocolXlyMo',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_60 AND FunctionCode = N'barProtocolXlyMo';
END
GO

DECLARE @GroupID_61 INT;
SELECT @GroupID_61 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupDucBlock';

IF @GroupID_61 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupDucBlock', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_61 AND FunctionCode = N'bbiEmbedding')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_61, N'bbiEmbedding', N'Đúc block paraffin', N'bbiEmbedding',
        N'bbiEmbedding', N'bbiEmbedding_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Đúc block paraffin',
           FormName = COALESCE(FormName, N'bbiEmbedding'),
           ControlName = N'bbiEmbedding',
           HandlerName = N'bbiEmbedding_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_61 AND FunctionCode = N'bbiEmbedding';
END
GO

DECLARE @GroupID_62 INT;
SELECT @GroupID_62 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupCatLoc';

IF @GroupID_62 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupCatLoc', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_62 AND FunctionCode = N'bbiSectioning')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_62, N'bbiSectioning', N'Cắt lọc', N'bbiSectioning',
        N'bbiSectioning', N'bbiSectioning_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Cắt lọc',
           FormName = COALESCE(FormName, N'bbiSectioning'),
           ControlName = N'bbiSectioning',
           HandlerName = N'bbiSectioning_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_62 AND FunctionCode = N'bbiSectioning';
END
GO

DECLARE @GroupID_63 INT;
SELECT @GroupID_63 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupNhuom';

IF @GroupID_63 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhuom', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_63 AND FunctionCode = N'bbiStaining')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_63, N'bbiStaining', N'Nhuộm', N'bbiStaining',
        N'bbiStaining', N'bbiStaining_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Nhuộm',
           FormName = COALESCE(FormName, N'bbiStaining'),
           ControlName = N'bbiStaining',
           HandlerName = N'bbiStaining_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_63 AND FunctionCode = N'bbiStaining';
END
GO

DECLARE @GroupID_64 INT;
SELECT @GroupID_64 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupNhuom';

IF @GroupID_64 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhuom', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_64 AND FunctionCode = N'barDMMayNhuom')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_64, N'barDMMayNhuom', N'Danh mục máy nhuộm', N'barDMMayNhuom',
        N'barDMMayNhuom', N'', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Danh mục máy nhuộm',
           FormName = COALESCE(FormName, N'barDMMayNhuom'),
           ControlName = N'barDMMayNhuom',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_64 AND FunctionCode = N'barDMMayNhuom';
END
GO

DECLARE @GroupID_65 INT;
SELECT @GroupID_65 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupNhuom';

IF @GroupID_65 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhuom', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_65 AND FunctionCode = N'barDMHoaChatNhuom')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_65, N'barDMHoaChatNhuom', N'Danh mục hoá chất nhuộm', N'barDMHoaChatNhuom',
        N'barDMHoaChatNhuom', N'', 1, 3, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Danh mục hoá chất nhuộm',
           FormName = COALESCE(FormName, N'barDMHoaChatNhuom'),
           ControlName = N'barDMHoaChatNhuom',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 3,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_65 AND FunctionCode = N'barDMHoaChatNhuom';
END
GO

DECLARE @GroupID_66 INT;
SELECT @GroupID_66 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupNhuom';

IF @GroupID_66 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhuom', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_66 AND FunctionCode = N'barProtocolNhuom')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_66, N'barProtocolNhuom', N'Protocol Nhuộm', N'barProtocolNhuom',
        N'barProtocolNhuom', N'', 1, 4, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Protocol Nhuộm',
           FormName = COALESCE(FormName, N'barProtocolNhuom'),
           ControlName = N'barProtocolNhuom',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 4,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_66 AND FunctionCode = N'barProtocolNhuom';
END
GO

DECLARE @GroupID_67 INT;
SELECT @GroupID_67 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageXlyMo'
  AND G.GroupCode = N'groupNhuom';

IF @GroupID_67 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNhuom', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_67 AND FunctionCode = N'barDMDinhMucHC')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_67, N'barDMDinhMucHC', N'Danh mục định mức', N'barDMDinhMucHC',
        N'barDMDinhMucHC', N'', 1, 5, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Danh mục định mức',
           FormName = COALESCE(FormName, N'barDMDinhMucHC'),
           ControlName = N'barDMDinhMucHC',
           HandlerName = N'',
           IsVisibleOnMenu = 1,
           DisplayOrder = 5,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_67 AND FunctionCode = N'barDMDinhMucHC';
END
GO

DECLARE @GroupID_68 INT;
SELECT @GroupID_68 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'CatQLMo'
  AND P.PageCode = N'PageBC_XlyMo'
  AND G.GroupCode = N'ribbonPageGroup18';

IF @GroupID_68 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho ribbonPageGroup18', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_68 AND FunctionCode = N'bbiCheckPoint')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_68, N'bbiCheckPoint', N'Check Point Tissue', N'bbiCheckPoint',
        N'bbiCheckPoint', N'bbiCheckPoint_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Check Point Tissue',
           FormName = COALESCE(FormName, N'bbiCheckPoint'),
           ControlName = N'bbiCheckPoint',
           HandlerName = N'bbiCheckPoint_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_68 AND FunctionCode = N'bbiCheckPoint';
END
GO

DECLARE @GroupID_69 INT;
SELECT @GroupID_69 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong'
  AND G.GroupCode = N'groupThietBi';

IF @GroupID_69 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupThietBi', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_69 AND FunctionCode = N'barMayIn')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_69, N'barMayIn', N'Máy In', N'frmMayIn',
        N'barMayIn', N'frmMayIn_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Máy In',
           FormName = COALESCE(FormName, N'frmMayIn'),
           ControlName = N'barMayIn',
           HandlerName = N'frmMayIn_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_69 AND FunctionCode = N'barMayIn';
END
GO

DECLARE @GroupID_70 INT;
SELECT @GroupID_70 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong'
  AND G.GroupCode = N'groupDuLieu';

IF @GroupID_70 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupDuLieu', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_70 AND FunctionCode = N'barButtonItem25')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_70, N'barButtonItem25', N'Xem log', N'barXemLog',
        N'barButtonItem25', N'barXemLog_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Xem log',
           FormName = COALESCE(FormName, N'barXemLog'),
           ControlName = N'barButtonItem25',
           HandlerName = N'barXemLog_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_70 AND FunctionCode = N'barButtonItem25';
END
GO

DECLARE @GroupID_71 INT;
SELECT @GroupID_71 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong'
  AND G.GroupCode = N'groupNguoiDung';

IF @GroupID_71 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNguoiDung', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_71 AND FunctionCode = N'barButtonItem22')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_71, N'barButtonItem22', N'Người dùng', N'barButtonItem1',
        N'barButtonItem22', N'barButtonItem1_ItemClick', 1, 1, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Người dùng',
           FormName = COALESCE(FormName, N'barButtonItem1'),
           ControlName = N'barButtonItem22',
           HandlerName = N'barButtonItem1_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 1,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_71 AND FunctionCode = N'barButtonItem22';
END
GO

DECLARE @GroupID_72 INT;
SELECT @GroupID_72 = G.GroupID
FROM dbo.GPB_PQ_Group G
JOIN dbo.GPB_PQ_Page P ON P.PageID = G.PageID
JOIN dbo.GPB_PQ_Category C ON C.CategoryID = P.CategoryID
WHERE C.CategoryCode = N'catQuanTri'
  AND P.PageCode = N'pageHeThong'
  AND G.GroupCode = N'groupNguoiDung';

IF @GroupID_72 IS NULL
    THROW 50000, N'Không tìm thấy GroupID cho groupNguoiDung', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.GPB_PQ_Function WHERE GroupID = @GroupID_72 AND FunctionCode = N'btnMatKhau1')
BEGIN
    INSERT INTO dbo.GPB_PQ_Function
    (
        GroupID, FunctionCode, FunctionName, FormName, ControlName, HandlerName, IsVisibleOnMenu,
        DisplayOrder, IsActive, CreatedBy
    )
    VALUES
    (
        @GroupID_72, N'btnMatKhau1', N'Mật khẩu', N'btnMatKhau',
        N'btnMatKhau1', N'btnMatKhau_ItemClick', 1, 2, 1, N'frmFromMain'
    );
END
ELSE
BEGIN
    UPDATE dbo.GPB_PQ_Function
       SET FunctionName = N'Mật khẩu',
           FormName = COALESCE(FormName, N'btnMatKhau'),
           ControlName = N'btnMatKhau1',
           HandlerName = N'btnMatKhau_ItemClick',
           IsVisibleOnMenu = 1,
           DisplayOrder = 2,
           IsActive = 1,
           UpdatedDate = GETDATE(),
           UpdatedBy = N'frmFromMain'
     WHERE GroupID = @GroupID_72 AND FunctionCode = N'btnMatKhau1';
END
GO

/* ===== 3. Seed VIEW mặc định cho mọi Function ===== */
DECLARE @ActionID_VIEW INT;
SELECT @ActionID_VIEW = ActionID FROM dbo.GPB_PQ_Action WHERE ActionCode = N'VIEW';
IF @ActionID_VIEW IS NULL
    THROW 50000, N'Không tìm thấy Action VIEW trong GPB_PQ_Action.', 1;

INSERT INTO dbo.GPB_PQ_FunctionAction(FunctionID, ActionID, ControlName, EventName, IsSystemMapped, DisplayOrder, IsActive, CreatedBy)
SELECT F.FunctionID,
       @ActionID_VIEW,
       F.ControlName,
       F.HandlerName,
       1,
       1,
       1,
       N'SEED-VIEW'
FROM dbo.GPB_PQ_Function F
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.GPB_PQ_FunctionAction FA
    WHERE FA.FunctionID = F.FunctionID
      AND FA.ActionID = @ActionID_VIEW
      AND ISNULL(FA.ControlName, N'') = ISNULL(F.ControlName, N'')
);
GO

COMMIT TRAN;
PRINT N'Seed dữ liệu GPB_PQ_ hoàn tất.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @Line INT = ERROR_LINE();
    THROW 50000, N'Lỗi seed dữ liệu GPB_PQ_ tại dòng ' + CAST(@Line AS NVARCHAR(20)) + N': ' + @Err, 1;
END CATCH;
GO
