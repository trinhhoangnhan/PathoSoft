/* ============================================================
   Popup số tiếp theo trên màn hình tiếp nhận
   SQL Server 2017

   Quy tắc:
   - GPB_SOMAX.Nam đang lưu 2 chữ số cuối của năm, ví dụ 26 = 2026.
   - Số thứ tự hiện tại đang chạy theo NĂM. Cột Thang chỉ là tháng cập nhật
     gần nhất, không dùng để reset số.
   - Nếu dòng thuộc năm hiện tại: SoTiepTheo = SoMax + 1.
   - Nếu chưa sang năm hiện tại: SoTiepTheo = 1.
   - SP này CHỈ để preview; không update/cấp số để tránh tranh chấp đồng thời.
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.usp_GPB_GetDanhSachSoTiepTheo
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NamHienTai SMALLINT = CONVERT(SMALLINT, RIGHT(CONVERT(VARCHAR(4), YEAR(GETDATE())), 2));

    SELECT
        sm.LoaiSo,
        sm.Nam,
        sm.Thang,
        ISNULL(sm.SoMax, 0) AS SoMax,
        CASE
            WHEN ISNULL(sm.Nam, -1) = @NamHienTai
                THEN ISNULL(sm.SoMax, 0) + 1
            ELSE 1
        END AS SoTiepTheo,
        sm.TenLoaiSo
    FROM dbo.GPB_SOMAX sm
    ORDER BY sm.LoaiSo;
END
GO

-- Test:
EXEC dbo.usp_GPB_GetDanhSachSoTiepTheo;
GO
