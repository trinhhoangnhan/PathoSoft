/*
    PathoSoft - hotfix cho database đã chạy script cấu trúc cũ.

    Mô hình phân quyền hiện tại dùng trực tiếp:
      - dbo.GPB_PQ_UserFunctionPermission
      - dbo.GPB_PQ_UserActionPermission

    Script này chỉ loại bỏ các view/procedure kiểu role cũ. Không xóa dữ liệu
    nghiệp vụ và không tạo các bảng GPB_PQ_UserRole/Role* không còn được dùng.
*/
USE [GPB_PathoSoft]
GO

SET NOCOUNT ON
GO

DROP VIEW IF EXISTS [dbo].[VW_GPB_PQ_UserEffectiveNodePermission]
GO

DROP VIEW IF EXISTS [dbo].[VW_GPB_PQ_UserEffectiveActionPermission]
GO

DROP PROCEDURE IF EXISTS [dbo].[usp_GPB_PQ_GetMainMenuPermissionsByUser]
GO

IF OBJECT_ID(N'dbo.GPB_PQ_UserFunctionPermission', N'U') IS NULL
    OR OBJECT_ID(N'dbo.GPB_PQ_UserActionPermission', N'U') IS NULL
BEGIN
    THROW 51000, N'Database chưa có đủ bảng phân quyền hiện tại. Nếu đây là database mới và chưa có dữ liệu, hãy tạo lại database rồi chạy bản GPB_PathoSoft_structure.sql đã sửa.', 1;
END
GO

PRINT N'Đã loại bỏ các object phân quyền kiểu cũ; các bảng phân quyền hiện tại đã tồn tại.'
GO
