USE [GPB_PathoSoft]
GO

/*
    Chức năng: Tìm kiếm thông tin tiếp nhận và kết quả GPB/FNA/PAP.
    SQL Server: 2017+

    Tiêu chí:
      - Từ khóa tổng quát
      - Nội dung kết quả
      - Tên bệnh nhân
      - Chẩn đoán
      - Đơn vị gửi mẫu
      - Đối tác
      - Từ ngày / Đến ngày theo GPB_NHANMAU.NgayNhan

    Ghi chú:
      - Không thay đổi dữ liệu nghiệp vụ.
      - Tìm text dùng collation CI_AI để không phân biệt hoa/thường và dấu tiếng Việt.
      - GPB/FNA lấy lần kết quả mới nhất trong GPB_KETQUAGPB.
      - PAP lấy GPB_KQBENHPAP và danh sách bệnh trong GPB_KQBENHPAP_dtl.
*/

IF OBJECT_ID(N'dbo.usp_GPB_TimKiemKetQuaTiepNhan', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GPB_TimKiemKetQuaTiepNhan;
GO

CREATE PROCEDURE dbo.usp_GPB_TimKiemKetQuaTiepNhan
    @TuKhoa        NVARCHAR(250)  = NULL,
    @KetQua        NVARCHAR(1000) = NULL,
    @TenBenhNhan   NVARCHAR(250)  = NULL,
    @ChanDoan      NVARCHAR(1000) = NULL,
    @IDDViGuiMau   VARCHAR(20)    = NULL,
    @IDDoiTac      INT            = NULL,
    @TuNgay        DATE           = NULL,
    @DenNgay       DATE           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @TuKhoa      = NULLIF(LTRIM(RTRIM(@TuKhoa)), N'');
    SET @KetQua      = NULLIF(LTRIM(RTRIM(@KetQua)), N'');
    SET @TenBenhNhan = NULLIF(LTRIM(RTRIM(@TenBenhNhan)), N'');
    SET @ChanDoan    = NULLIF(LTRIM(RTRIM(@ChanDoan)), N'');
    SET @IDDViGuiMau = NULLIF(LTRIM(RTRIM(@IDDViGuiMau)), '');

    SELECT
        xn.SoTieuBan,
        xn.SoHS,
        xn.SoBN,
        xn.DVuCode,
        dv.TenDVu,
        dv.IDLoaiDVu AS IDLoai,
        ISNULL(loai.TenLoai, N'') AS TenLoai,
        xn.HoTen,
        xn.NamSinh,
        CASE WHEN xn.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhHienThi,
        xn.DienThoai,
        xn.DiaChi,
        xn.NgayLayMau,
        xn.NgayNhan,
        xn.NgayKetQua,
        xn.NgayTraKQ,
        xn.ChuanDoan,
        xn.ChatBP,
        xn.IDDViGuiMau,
        ISNULL(dvgm.TenDonVi, N'') AS TenDonVi,
        xn.IDDoiTac,
        COALESCE(NULLIF(dt.FullName, N''), NULLIF(dt.TenDoiTac, N''), N'') AS TenDoiTac,
        CASE dv.IDLoaiDVu
            WHEN 4 THEN N'GPB'
            WHEN 5 THEN N'PAP'
            WHEN 6 THEN N'FNA'
            ELSE COALESCE(NULLIF(loai.TenLoai, N''), N'Khác')
        END AS LoaiKetQua,
        CASE
            WHEN gpb.SoTieuBan IS NOT NULL
              OR pap.SoTieuBan IS NOT NULL
              OR ISNULL(xn.bKetQua1, 0) = 1
              OR ISNULL(xn.bKetQua2, 0) = 1
                THEN N'Đã có kết quả'
            ELSE N'Chưa có kết quả'
        END AS TrangThaiKetQua,
        ISNULL(resultText.KetQuaTongHop, N'') AS KetQuaTongHop,
        COALESCE(
            gpb.CDateUpdate,
            gpb.CDate,
            pap.cDateUpdate,
            pap.cDate,
            xn.NgayKetQua
        ) AS ThoiGianCapNhatKetQua,
        COALESCE(gpb.isPhatHanh, pap.isPhatHanh, 0) AS isPhatHanh
    FROM dbo.GPB_NHANMAU AS xn
    INNER JOIN dbo.GPB_DICHVU AS dv
        ON dv.DVuCode = xn.DVuCode
    LEFT JOIN dbo.GPB_LOAI AS loai
        ON loai.IDLoai = dv.IDLoaiDVu
    LEFT JOIN dbo.GPB_DVGUIMAU AS dvgm
        ON dvgm.MaDonVi = xn.IDDViGuiMau
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON dt.IDDoiTac = xn.IDDoiTac

    OUTER APPLY
    (
        SELECT TOP (1)
            kq.SoTieuBan,
            kq.Lan,
            kq.KQDaiThe,
            kq.KQViThe,
            kq.KetLuan,
            kq.GhiChu,
            kq.LoaiKQ,
            kq.CDate,
            kq.CDateUpdate,
            kq.isPhatHanh
        FROM dbo.GPB_KETQUAGPB AS kq
        WHERE kq.SoTieuBan = xn.SoTieuBan
        ORDER BY
            kq.Lan DESC,
            ISNULL(kq.CDateUpdate, kq.CDate) DESC
    ) AS gpb

    LEFT JOIN dbo.GPB_KQBENHPAP AS pap
        ON pap.SoTieuBan = xn.SoTieuBan

    OUTER APPLY
    (
        SELECT
            STUFF
            (
                (
                    SELECT N'; ' + bp.TenBenh
                    FROM dbo.GPB_KQBENHPAP_dtl AS pdtl
                    INNER JOIN dbo.GPB_BENHPAP AS bp
                        ON bp.IDBenh = pdtl.IDBenh
                    WHERE pdtl.SoTieuBan = xn.SoTieuBan
                    ORDER BY bp.sapxep, bp.IDBenh
                    FOR XML PATH(''), TYPE
                ).value('.', 'nvarchar(max)'),
                1, 2, N''
            ) AS DanhSachKetQua
    ) AS papDtl

    CROSS APPLY
    (
        SELECT CAST
        (
            LTRIM(RTRIM
            (
                CAST(N'' AS NVARCHAR(MAX))
                + CASE WHEN gpb.SoTieuBan IS NOT NULL THEN
                    N'[GPB/FNA] '
                    + CASE WHEN NULLIF(gpb.KQDaiThe, N'') IS NOT NULL THEN N'Đại thể: ' + gpb.KQDaiThe + N'; ' ELSE N'' END
                    + CASE WHEN NULLIF(gpb.KQViThe, N'') IS NOT NULL THEN N'Vi thể: ' + gpb.KQViThe + N'; ' ELSE N'' END
                    + CASE WHEN NULLIF(gpb.KetLuan, N'') IS NOT NULL THEN N'Kết luận: ' + gpb.KetLuan + N'; ' ELSE N'' END
                    + CASE WHEN NULLIF(gpb.GhiChu, N'') IS NOT NULL THEN N'Ghi chú: ' + gpb.GhiChu + N'; ' ELSE N'' END
                  ELSE N'' END
                + CASE WHEN pap.SoTieuBan IS NOT NULL THEN
                    CASE WHEN gpb.SoTieuBan IS NOT NULL THEN N' | ' ELSE N'' END
                    + N'[PAP] '
                    + CASE WHEN NULLIF(pap.KetLuan, N'') IS NOT NULL THEN N'Kết luận: ' + pap.KetLuan + N'; ' ELSE N'' END
                    + CASE WHEN NULLIF(papDtl.DanhSachKetQua, N'') IS NOT NULL THEN N'Chi tiết: ' + papDtl.DanhSachKetQua + N'; ' ELSE N'' END
                    + CASE WHEN NULLIF(pap.GhiChu, N'') IS NOT NULL THEN N'Ghi chú: ' + pap.GhiChu + N'; ' ELSE N'' END
                  ELSE N'' END
            )) AS NVARCHAR(MAX)
        ) AS KetQuaTongHop
    ) AS resultText

    WHERE
        (@IDDoiTac IS NULL OR xn.IDDoiTac = @IDDoiTac)
        AND (@IDDViGuiMau IS NULL OR xn.IDDViGuiMau = @IDDViGuiMau)
        AND (@TuNgay IS NULL OR xn.NgayNhan >= @TuNgay)
        AND (@DenNgay IS NULL OR xn.NgayNhan < DATEADD(DAY, 1, CAST(@DenNgay AS DATETIME)))
        AND
        (
            @TenBenhNhan IS NULL
            OR xn.HoTen COLLATE Latin1_General_100_CI_AI
               LIKE N'%' + @TenBenhNhan + N'%' COLLATE Latin1_General_100_CI_AI
        )
        AND
        (
            @ChanDoan IS NULL
            OR ISNULL(xn.ChuanDoan, N'') COLLATE Latin1_General_100_CI_AI
               LIKE N'%' + @ChanDoan + N'%' COLLATE Latin1_General_100_CI_AI
        )
        AND
        (
            @KetQua IS NULL
            OR ISNULL(resultText.KetQuaTongHop, N'') COLLATE Latin1_General_100_CI_AI
               LIKE N'%' + @KetQua + N'%' COLLATE Latin1_General_100_CI_AI
        )
        AND
        (
            @TuKhoa IS NULL
            OR xn.SoTieuBan COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR xn.SoHS COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR xn.SoBN COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR xn.DVuCode COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR dv.TenDVu COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR xn.HoTen COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR ISNULL(xn.DienThoai, '') LIKE N'%' + @TuKhoa + N'%'
            OR ISNULL(xn.DiaChi, N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR ISNULL(xn.ChuanDoan, N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR ISNULL(xn.ChatBP, N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR ISNULL(dvgm.TenDonVi, N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR COALESCE(NULLIF(dt.FullName, N''), NULLIF(dt.TenDoiTac, N''), N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
            OR ISNULL(resultText.KetQuaTongHop, N'') COLLATE Latin1_General_100_CI_AI LIKE N'%' + @TuKhoa + N'%' COLLATE Latin1_General_100_CI_AI
        )
    ORDER BY
        ISNULL(xn.NgayNhan, xn.CDate) DESC,
        xn.SoTieuBan DESC
    OPTION (RECOMPILE);
END
GO

/* Test nhanh
EXEC dbo.usp_GPB_TimKiemKetQuaTiepNhan
    @TuKhoa = N'P26',
    @KetQua = NULL,
    @TenBenhNhan = NULL,
    @ChanDoan = NULL,
    @IDDViGuiMau = NULL,
    @IDDoiTac = NULL,
    @TuNgay = DATEADD(DAY, -30, CAST(GETDATE() AS DATE)),
    @DenNgay = CAST(GETDATE() AS DATE);
*/
