USE [GPB_PathoSoft]
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_Dashboard_GetDoiTac
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST(0 AS INT) AS IDDoiTac,
        CAST(N'Tất cả đối tác' AS NVARCHAR(4000)) AS TenDoiTac
    UNION ALL
    SELECT
        dt.IDDoiTac,
        COALESCE(NULLIF(LTRIM(RTRIM(dt.FullName)), N''),
                 NULLIF(LTRIM(RTRIM(dt.TenDoiTac)), N''),
                 N'Đối tác #' + CONVERT(NVARCHAR(20), dt.IDDoiTac)) AS TenDoiTac
    FROM dbo.GPB_SYS_DOITAC AS dt
    ORDER BY IDDoiTac;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GPB_Dashboard_Lab
    @TuNgay DATE,
    @DenNgay DATE,
    @IDDoiTac INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @TuNgay IS NULL SET @TuNgay = CAST(GETDATE() AS DATE);
    IF @DenNgay IS NULL SET @DenNgay = @TuNgay;
    IF @DenNgay < @TuNgay
    BEGIN
        DECLARE @Tmp DATE = @TuNgay;
        SET @TuNgay = @DenNgay;
        SET @DenNgay = @Tmp;
    END;
    IF ISNULL(@IDDoiTac, 0) = 0 SET @IDDoiTac = NULL;

    DECLARE @DenNgayExclusive DATETIME = DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME));
    DECLARE @Now DATETIME = GETDATE();

    /* ==========================================================
       1. Chuẩn hóa trạng thái kết quả theo Số tiêu bản.
       GPB/FNA/Cắt lạnh dùng GPB_KETQUAGPB; PAP dùng GPB_KQBENHPAP.
       ========================================================== */
    IF OBJECT_ID('tempdb..#ResultState') IS NOT NULL DROP TABLE #ResultState;

    ;WITH KQ_GPB AS
    (
        SELECT
            kq.SoTieuBan,
            CAST(1 AS INT) AS HasResult,
            MAX(CASE
                    WHEN NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan_Uni, N''))), N'') IS NOT NULL
                      OR NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan, N''))), N'') IS NOT NULL
                    THEN 1 ELSE 0
                END) AS HasConclusion,
            MAX(CASE WHEN ISNULL(kq.isPhatHanh, 0) = 1 THEN 1 ELSE 0 END) AS IsPublished,
            MIN(kq.CDate) AS ResultDate,
            MIN(CASE
                    WHEN NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan_Uni, N''))), N'') IS NOT NULL
                      OR NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan, N''))), N'') IS NOT NULL
                    THEN COALESCE(kq.CDateUpdate, kq.CDate)
                END) AS ConclusionDate
        FROM dbo.GPB_KETQUAGPB AS kq
        GROUP BY kq.SoTieuBan
    ),
    KQ_PAP AS
    (
        SELECT
            kq.SoTieuBan,
            CAST(1 AS INT) AS HasResult,
            MAX(CASE
                    WHEN NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan, N''))), N'') IS NOT NULL
                    THEN 1 ELSE 0
                END) AS HasConclusion,
            MAX(CASE WHEN ISNULL(kq.isPhatHanh, 0) = 1 THEN 1 ELSE 0 END) AS IsPublished,
            MIN(kq.cDate) AS ResultDate,
            MIN(CASE
                    WHEN NULLIF(LTRIM(RTRIM(ISNULL(kq.KetLuan, N''))), N'') IS NOT NULL
                    THEN COALESCE(kq.cDateUpdate, kq.cDate)
                END) AS ConclusionDate
        FROM dbo.GPB_KQBENHPAP AS kq
        GROUP BY kq.SoTieuBan
    ),
    ResultUnion AS
    (
        SELECT * FROM KQ_GPB
        UNION ALL
        SELECT * FROM KQ_PAP
    )
    SELECT
        ru.SoTieuBan,
        MAX(ru.HasResult) AS HasResult,
        MAX(ru.HasConclusion) AS HasConclusion,
        MAX(ru.IsPublished) AS IsPublished,
        MIN(ru.ResultDate) AS ResultDate,
        MIN(ru.ConclusionDate) AS ConclusionDate
    INTO #ResultState
    FROM ResultUnion AS ru
    GROUP BY ru.SoTieuBan;

    CREATE UNIQUE CLUSTERED INDEX IX_ResultState_SoTieuBan
        ON #ResultState(SoTieuBan);

    /* ==========================================================
       2. Cohort nhận mẫu trong khoảng ngày được chọn.
       ========================================================== */
    IF OBJECT_ID('tempdb..#Base') IS NOT NULL DROP TABLE #Base;

    SELECT
        nm.SoTieuBan,
        nm.SoHS,
        nm.SoBN,
        nm.HoTen,
        nm.NamSinh,
        nm.GioiTinh,
        nm.DVuCode,
        COALESCE(dv.TenDV_Short, dv.TenDVu, nm.DVuCode) AS TenDVu,
        nm.IDDoiTac,
        COALESCE(NULLIF(LTRIM(RTRIM(dt.FullName)), N''),
                 NULLIF(LTRIM(RTRIM(dt.TenDoiTac)), N''),
                 N'Chưa xác định') AS TenDoiTac,
        nm.IDDViGuiMau,
        nm.DViChiDinh,
        nm.NgayLayMau,
        nm.NgayNhan,
        nm.NgayKetQua,
        nm.NgayTraKQ,
        ISNULL(nm.bKetQua1, 0) AS bKetQua1,
        ISNULL(rs.HasResult, 0) AS HasResult,
        ISNULL(rs.HasConclusion, 0) AS HasConclusion,
        ISNULL(rs.IsPublished, 0) AS IsPublished,
        rs.ResultDate,
        rs.ConclusionDate,
        CASE
            WHEN mt.MoTaDaiTheID IS NOT NULL
             AND NULLIF(LTRIM(RTRIM(ISNULL(mt.MoTaTongHop, N''))), N'') IS NOT NULL
            THEN 1 ELSE 0
        END AS HasGrossDescription,
        ISNULL(mt.SLgBlock, 0) AS BlockCount,
        sla.SoNgayTraKQ,
        CASE
            WHEN nm.NgayNhan IS NULL THEN NULL
            ELSE DATEDIFF(DAY, nm.NgayNhan, @Now)
        END AS SoNgayDangCho,
        CASE
            WHEN ISNULL(rs.HasConclusion, 0) = 0
             AND ISNULL(sla.SoNgayTraKQ, 0) > 0
             AND nm.NgayNhan IS NOT NULL
             AND DATEDIFF(DAY, nm.NgayNhan, @Now) > sla.SoNgayTraKQ
            THEN DATEDIFF(DAY, nm.NgayNhan, @Now) - sla.SoNgayTraKQ
            ELSE 0
        END AS SoNgayTre,
        CASE
            WHEN ISNULL(rs.HasConclusion, 0) = 0
             AND ISNULL(sla.SoNgayTraKQ, 0) > 0
             AND nm.NgayNhan IS NOT NULL
             AND DATEDIFF(DAY, nm.NgayNhan, @Now) > sla.SoNgayTraKQ
            THEN 1 ELSE 0
        END AS IsOverdue,
        CASE
            WHEN ISNULL(rs.IsPublished, 0) = 1 THEN 4
            WHEN ISNULL(rs.HasConclusion, 0) = 1 THEN 3
            WHEN ISNULL(rs.HasResult, 0) = 1 THEN 2
            ELSE 1
        END AS StatusCode,
        CASE
            WHEN ISNULL(rs.IsPublished, 0) = 1 THEN N'Đã phát hành'
            WHEN ISNULL(rs.HasConclusion, 0) = 1 THEN N'Đã kết luận - chưa phát hành'
            WHEN ISNULL(rs.HasResult, 0) = 1 THEN N'Đã nhập KQ - chưa kết luận'
            ELSE N'Chưa nhập kết quả'
        END AS TrangThaiXuLy
    INTO #Base
    FROM dbo.GPB_NHANMAU AS nm
    LEFT JOIN dbo.GPB_DICHVU AS dv
        ON dv.DVuCode = nm.DVuCode
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON dt.IDDoiTac = nm.IDDoiTac
    LEFT JOIN #ResultState AS rs
        ON rs.SoTieuBan = nm.SoTieuBan
    OUTER APPLY
    (
        SELECT TOP (1)
            t.MoTaDaiTheID,
            t.MoTaTongHop,
            t.SLgBlock
        FROM dbo.GPB_TECH_MoTaDaiThe AS t
        WHERE t.IsDeleted = 0
          AND t.SoTieuBan = nm.SoTieuBan
        ORDER BY COALESCE(t.NgaySua, t.NgayTao) DESC, t.MoTaDaiTheID DESC
    ) AS mt
    OUTER APPLY
    (
        SELECT TOP (1)
            s.SoNgayTraKQ
        FROM dbo.GPB_Setting_SONGAYTRAKQ_LAME AS s
        WHERE s.DVuCode = nm.DVuCode
          AND s.IDDoiTac = nm.IDDoiTac
          AND ISNULL(s.ApDung, 0) = 1
          AND (nm.NgayNhan IS NULL OR s.BatDau <= nm.NgayNhan)
          AND (s.KetThuc IS NULL OR nm.NgayNhan IS NULL OR s.KetThuc >= nm.NgayNhan)
        ORDER BY s.BatDau DESC, s.CDate DESC
    ) AS sla
    WHERE nm.NgayNhan >= @TuNgay
      AND nm.NgayNhan < @DenNgayExclusive
      AND (@IDDoiTac IS NULL OR nm.IDDoiTac = @IDDoiTac);

    CREATE UNIQUE CLUSTERED INDEX IX_Base_SoTieuBan ON #Base(SoTieuBan);
    CREATE INDEX IX_Base_NgayNhan ON #Base(NgayNhan);
    CREATE INDEX IX_Base_DVuCode ON #Base(DVuCode);
    CREATE INDEX IX_Base_IDDoiTac ON #Base(IDDoiTac);

    /* ==========================================================
       Result set 1: KPI tổng quan.
       ========================================================== */
    DECLARE @ChuaXacNhan INT = 0;

    SELECT @ChuaXacNhan = COUNT(*)
    FROM dbo.GPB_DSYEUCAUDVU AS yc
    LEFT JOIN dbo.GPB_DVGUIMAU AS dvg
        ON CONVERT(VARCHAR(50), dvg.MaDonVi) = yc.IDDonViGuiMau
    WHERE yc.TrangThai = 0
      AND COALESCE(yc.NgayGuiMau, yc.CDate) >= @TuNgay
      AND COALESCE(yc.NgayGuiMau, yc.CDate) < @DenNgayExclusive
      AND (@IDDoiTac IS NULL OR dvg.IDDoiTac = @IDDoiTac);

    SELECT
        @ChuaXacNhan AS ChuaXacNhan,
        COUNT(*) AS TongNhanMau,
        SUM(CASE WHEN HasResult = 1 THEN 1 ELSE 0 END) AS DaNhapKetQua,
        SUM(CASE WHEN HasConclusion = 1 THEN 1 ELSE 0 END) AS DaKetLuan,
        SUM(CASE WHEN IsPublished = 1 THEN 1 ELSE 0 END) AS DaPhatHanh,
        SUM(CASE WHEN HasConclusion = 0 THEN 1 ELSE 0 END) AS ChuaKetLuan,
        SUM(CASE WHEN IsOverdue = 1 THEN 1 ELSE 0 END) AS QuaHan,
        SUM(CASE WHEN HasGrossDescription = 1 THEN 1 ELSE 0 END) AS DaMoTaDaiThe,
        SUM(BlockCount) AS TongBlock,
        SUM(CASE WHEN ISNULL(SoNgayTraKQ, 0) <= 0 THEN 1 ELSE 0 END) AS ChuaCauHinhSLA,
        SUM(CASE
                WHEN (bKetQua1 = 1 AND HasResult = 0)
                  OR (bKetQua1 = 0 AND HasResult = 1)
                THEN 1 ELSE 0
            END) AS LechTrangThaiKQ,
        CAST(CASE WHEN COUNT(*) = 0 THEN 0
                  ELSE 100.0 * SUM(CASE WHEN HasConclusion = 1 THEN 1 ELSE 0 END) / COUNT(*)
             END AS DECIMAL(6,2)) AS TyLeKetLuan,
        CAST(AVG(CASE
                    WHEN HasConclusion = 1
                     AND NgayNhan IS NOT NULL
                     AND COALESCE(ConclusionDate, NgayKetQua, ResultDate) IS NOT NULL
                    THEN DATEDIFF(MINUTE, NgayNhan, COALESCE(ConclusionDate, NgayKetQua, ResultDate)) / 1440.0
                 END) AS DECIMAL(10,2)) AS TATTrungBinhNgay
    FROM #Base;

    /* ==========================================================
       Result set 2: Xu hướng theo ngày nhận mẫu (cohort).
       ========================================================== */
    ;WITH Ngay AS
    (
        SELECT @TuNgay AS Ngay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay)
        FROM Ngay
        WHERE Ngay < @DenNgay
    )
    SELECT
        n.Ngay,
        COUNT(b.SoTieuBan) AS NhanMau,
        SUM(CASE WHEN b.HasResult = 1 THEN 1 ELSE 0 END) AS DaNhapKetQua,
        SUM(CASE WHEN b.HasConclusion = 1 THEN 1 ELSE 0 END) AS DaKetLuan,
        SUM(CASE WHEN b.IsOverdue = 1 THEN 1 ELSE 0 END) AS QuaHan
    FROM Ngay AS n
    LEFT JOIN #Base AS b
        ON b.NgayNhan >= n.Ngay
       AND b.NgayNhan < DATEADD(DAY, 1, n.Ngay)
    GROUP BY n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 32767);

    /* ==========================================================
       Result set 3: Theo dịch vụ.
       ========================================================== */
    SELECT
        DVuCode,
        MAX(TenDVu) AS TenDVu,
        COUNT(*) AS NhanMau,
        SUM(CASE WHEN HasResult = 1 THEN 1 ELSE 0 END) AS DaNhapKetQua,
        SUM(CASE WHEN HasConclusion = 1 THEN 1 ELSE 0 END) AS DaKetLuan,
        SUM(CASE WHEN HasConclusion = 0 THEN 1 ELSE 0 END) AS TonChuaKetLuan,
        SUM(CASE WHEN IsOverdue = 1 THEN 1 ELSE 0 END) AS QuaHan,
        CAST(CASE WHEN COUNT(*) = 0 THEN 0
                  ELSE 100.0 * SUM(CASE WHEN HasConclusion = 1 THEN 1 ELSE 0 END) / COUNT(*)
             END AS DECIMAL(6,2)) AS TyLeKetLuan
    FROM #Base
    GROUP BY DVuCode
    ORDER BY NhanMau DESC, DVuCode;

    /* ==========================================================
       Result set 4: Theo đối tác.
       ========================================================== */
    SELECT
        ISNULL(IDDoiTac, 0) AS IDDoiTac,
        MAX(TenDoiTac) AS TenDoiTac,
        COUNT(*) AS NhanMau,
        SUM(CASE WHEN HasResult = 1 THEN 1 ELSE 0 END) AS DaNhapKetQua,
        SUM(CASE WHEN HasConclusion = 1 THEN 1 ELSE 0 END) AS DaKetLuan,
        SUM(CASE WHEN HasConclusion = 0 THEN 1 ELSE 0 END) AS TonChuaKetLuan,
        SUM(CASE WHEN IsOverdue = 1 THEN 1 ELSE 0 END) AS QuaHan,
        CAST(AVG(CASE
                    WHEN HasConclusion = 1
                     AND NgayNhan IS NOT NULL
                     AND COALESCE(ConclusionDate, NgayKetQua, ResultDate) IS NOT NULL
                    THEN DATEDIFF(MINUTE, NgayNhan, COALESCE(ConclusionDate, NgayKetQua, ResultDate)) / 1440.0
                 END) AS DECIMAL(10,2)) AS TATTrungBinhNgay
    FROM #Base
    GROUP BY ISNULL(IDDoiTac, 0)
    ORDER BY NhanMau DESC, TenDoiTac;

    /* ==========================================================
       Result set 5: Worklist tồn đọng cần xử lý.
       ========================================================== */
    SELECT
        SoTieuBan,
        HoTen,
        NamSinh,
        DVuCode,
        TenDVu,
        TenDoiTac,
        NgayNhan,
        SoNgayDangCho,
        SoNgayTraKQ,
        SoNgayTre,
        IsOverdue,
        TrangThaiXuLy,
        HasGrossDescription,
        BlockCount,
        bKetQua1,
        HasResult
    FROM #Base
    WHERE HasConclusion = 0
    ORDER BY IsOverdue DESC, SoNgayTre DESC, NgayNhan, SoTieuBan;

    /* ==========================================================
       Result set 6: Cảnh báo chất lượng dữ liệu/cấu hình.
       ========================================================== */
    SELECT
        SoTieuBan,
        HoTen,
        DVuCode,
        TenDVu,
        TenDoiTac,
        NgayNhan,
        CASE
            WHEN bKetQua1 = 1 AND HasResult = 0
                THEN N'bKetQua1 = 1 nhưng không có bản ghi trong bảng kết quả'
            WHEN bKetQua1 = 0 AND HasResult = 1
                THEN N'Đã có bản ghi kết quả nhưng bKetQua1 vẫn = 0'
            WHEN ISNULL(SoNgayTraKQ, 0) <= 0
                THEN N'Chưa có cấu hình SLA số ngày trả kết quả'
            ELSE N''
        END AS CanhBao
    FROM #Base
    WHERE (bKetQua1 = 1 AND HasResult = 0)
       OR (bKetQua1 = 0 AND HasResult = 1)
       OR ISNULL(SoNgayTraKQ, 0) <= 0
    ORDER BY NgayNhan, SoTieuBan;
END
GO
