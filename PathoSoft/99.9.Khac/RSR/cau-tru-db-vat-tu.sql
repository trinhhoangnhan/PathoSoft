USE [GPB_PathoSoft]
GO
/****** Object:  Table [dbo].[GPB_HC_AUDITLOG]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_AUDITLOG](
	[MaAuditLog] [nvarchar](50) NOT NULL,
	[ThoiGianThucHien] [datetime] NOT NULL,
	[NguoiThucHien] [nvarchar](50) NOT NULL,
	[HanhDong] [nvarchar](100) NOT NULL,
	[Bang] [nvarchar](100) NOT NULL,
	[DuLieuTruoc] [nvarchar](max) NULL,
	[DuLieuSau] [nvarchar](max) NULL,
	[MoTa] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaAuditLog] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_BOOK_THANHTOAN]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_BOOK_THANHTOAN](
	[MaBookThanhToan] [nvarchar](50) NOT NULL,
	[MaDeXuatTT] [nvarchar](50) NOT NULL,
	[MaPhuongThucTT] [nvarchar](50) NOT NULL,
	[NgayThanhToan] [date] NOT NULL,
	[NguoiThanhToan] [nvarchar](50) NOT NULL,
	[SoTienThanhToan] [decimal](18, 2) NOT NULL,
	[TyLeThanhToan] [decimal](5, 2) NULL,
	[TrangThai] [int] NOT NULL,
	[DaNhanHoaDonVAT] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaBookThanhToan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_CONGNO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_CONGNO](
	[MaCongNo] [nvarchar](50) NOT NULL,
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[SoTienConNo] [decimal](18, 2) NOT NULL,
	[TyLeThanhToan] [decimal](5, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaCongNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_DEXUATTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_DEXUATTT](
	[MaDeXuatTT] [nvarchar](50) NOT NULL,
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[NguoiDeXuat] [nvarchar](50) NOT NULL,
	[NgayDeXuat] [date] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[KetQua] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDeXuatTT] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_DEXUATTT_CT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_DEXUATTT_CT](
	[MaDeXuatTT] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[SoTienDeXuat] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDeXuatTT] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_DONDATHANG]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_DONDATHANG](
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[MaNhaCungCap] [nvarchar](50) NOT NULL,
	[NgayDatHang] [date] NOT NULL,
	[NgayGiaoHangDuKien] [date] NULL,
	[NguoiTao] [nvarchar](50) NOT NULL,
	[NguoiDuyet] [nvarchar](50) NULL,
	[NgayDuyet] [date] NULL,
	[TrangThai] [int] NOT NULL,
	[TrangThaiThanhToan] [int] NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[GhiChu] [nvarchar](500) NULL,
 CONSTRAINT [PK__GPB_HC_D__17C939D10E1B02F9] PRIMARY KEY CLUSTERED 
(
	[MaDonDatHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_DONDATHANG_CT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_DONDATHANG_CT](
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[MaPhieuDeXuat] [nvarchar](50) NULL,
	[SoLuong] [decimal](18, 4) NOT NULL,
	[DonGia] [decimal](18, 2) NOT NULL,
	[ThanhTien] [decimal](18, 2) NOT NULL,
	[TienThanhToan] [decimal](18, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonDatHang] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_HOADONVAT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_HOADONVAT](
	[MaHoaDonVAT] [nvarchar](50) NOT NULL,
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[SoHoaDon] [nvarchar](50) NOT NULL,
	[NgayPhatHanh] [date] NOT NULL,
	[TongTien] [decimal](18, 2) NOT NULL,
	[TrangThai] [int] NOT NULL,
	[FilePDF] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaHoaDonVAT] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUDEXUAT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUDEXUAT](
	[MaPhieuDeXuat] [nvarchar](50) NOT NULL,
	[MaNCC] [varchar](50) NULL,
	[NguoiDeXuat] [nvarchar](50) NOT NULL,
	[ThoiGianDeXuat] [date] NOT NULL,
	[ThoiGianNhanHang] [date] NULL,
	[NguoiChuyen] [nvarchar](50) NULL,
	[ThoiGianChuyen] [datetime] NULL,
	[NguoiDuyet] [nvarchar](50) NULL,
	[ThoiGianDuyet] [datetime] NULL,
	[TrangThai] [int] NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[GhiChu] [nvarchar](500) NULL,
	[Cdate] [datetime] NOT NULL,
	[Chost] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK__GPB_HC_P__30E665E72E85E30E] PRIMARY KEY CLUSTERED 
(
	[MaPhieuDeXuat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUDEXUAT_CT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT](
	[MaPhieuDeXuat] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[SlgTon] [decimal](18, 4) NULL,
	[SoLuong] [decimal](18, 4) NOT NULL,
	[DonGia] [int] NULL,
	[ThanhTien] [float] NULL,
	[NCC] [int] NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](50) NULL,
	[GhiChuHH] [nvarchar](1550) NULL,
 CONSTRAINT [PK__GPB_HC_P__A9951A5DDEF2B196] PRIMARY KEY CLUSTERED 
(
	[MaPhieuDeXuat] ASC,
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUNHAPKHO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUNHAPKHO](
	[MaPhieuNhapKho] [nvarchar](50) NOT NULL,
	[MaDonDatHang] [nvarchar](50) NOT NULL,
	[NguoiTao] [nvarchar](50) NOT NULL,
	[NgayTao] [date] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[MoTa] [nvarchar](500) NULL,
	[TrangThai] [int] NOT NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](250) NULL,
 CONSTRAINT [PK__GPB_HC_P__D2EC512DB5F31FC0] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhapKho] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUNHAPKHO_CT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT](
	[MaPhieuNhapKho] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[LoHang] [nvarchar](50) NOT NULL,
	[SoLuongNhap] [decimal](18, 4) NOT NULL,
	[NgayHetHan] [varchar](10) NULL,
	[DonGiaTruocThue] [decimal](18, 2) NOT NULL,
	[ThueSuat] [decimal](5, 2) NULL,
	[TienThue] [decimal](18, 2) NULL,
	[ThanhTienTruocThue] [decimal](18, 2) NULL,
	[ThanhTienSauThue] [decimal](18, 2) NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](250) NULL,
 CONSTRAINT [PK__GPB_HC_P__4B9F2E97B856794A] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhapKho] ASC,
	[MaHangHoa] ASC,
	[LoHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUXUATKHO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUXUATKHO](
	[MaPhieuXuatKho] [nvarchar](30) NOT NULL,
	[MaKho] [nvarchar](30) NOT NULL,
	[NgayXuat] [datetime] NOT NULL,
	[NguoiLapPhieu] [nvarchar](100) NULL,
	[NguoiXuat] [nvarchar](100) NULL,
	[DienGiai] [nvarchar](500) NULL,
	[TrangThai] [tinyint] NOT NULL,
	[CDate] [datetime] NOT NULL,
	[CHost] [nvarchar](128) NULL,
	[MDate] [datetime] NULL,
	[MHost] [nvarchar](128) NULL,
 CONSTRAINT [PK_GPB_HC_PHIEUXUATKHO] PRIMARY KEY CLUSTERED 
(
	[MaPhieuXuatKho] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_PHIEUXUATKHO_CT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT](
	[MaPhieuXuatKho] [nvarchar](30) NOT NULL,
	[SoDong] [int] NOT NULL,
	[MaHangHoa] [nvarchar](30) NOT NULL,
	[MaPhieuNhapKho] [nvarchar](30) NULL,
	[LoHang] [nvarchar](50) NULL,
	[NgayHetHan] [date] NULL,
	[SoLuongXuat] [decimal](18, 3) NOT NULL,
	[DonGia] [decimal](18, 2) NULL,
	[ThanhTien]  AS (isnull([SoLuongXuat],(0))*isnull([DonGia],(0))) PERSISTED,
	[TrangThai] [tinyint] NOT NULL,
	[CDate] [datetime] NOT NULL,
	[CHost] [nvarchar](128) NULL,
	[MDate] [datetime] NULL,
	[MHost] [nvarchar](128) NULL,
 CONSTRAINT [PK_GPB_HC_PHIEUXUATKHO_CT] PRIMARY KEY CLUSTERED 
(
	[MaPhieuXuatKho] ASC,
	[SoDong] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_TONKHO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HC_TONKHO](
	[MaKho] [nvarchar](50) NOT NULL,
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[MaPhieuNhapKho] [nvarchar](50) NOT NULL,
	[LoHang] [nvarchar](50) NOT NULL,
	[NgayHetHan] [varchar](8) NOT NULL,
	[NgayNhap] [varchar](8) NOT NULL,
	[SoLuongNhap] [decimal](18, 4) NOT NULL,
	[SoLuongTon] [decimal](18, 4) NOT NULL,
	[TrangThai] [tinyint] NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](250) NULL,
	[MDate] [datetime] NULL,
	[MHost] [varchar](250) NULL,
 CONSTRAINT [PK_GPB_HC_TONKHO] PRIMARY KEY CLUSTERED 
(
	[MaKho] ASC,
	[MaHangHoa] ASC,
	[MaPhieuNhapKho] ASC,
	[LoHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_DONVITINH]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_DONVITINH](
	[MaDonViTinh] [nvarchar](50) NOT NULL,
	[TenDonViTinh] [nvarchar](100) NOT NULL,
	[CapDonViTinh] [int] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[MoTa] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonViTinh] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_DONVITINH_QUYDOI]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_DONVITINH_QUYDOI](
	[MaDonViTinhGoc] [nvarchar](50) NOT NULL,
	[MaDonViTinh] [nvarchar](50) NOT NULL,
	[TyLeQuyDoi] [decimal](18, 4) NOT NULL,
	[MoTa] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonViTinhGoc] ASC,
	[MaDonViTinh] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_HANGHOA]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_HANGHOA](
	[MaHangHoa] [nvarchar](50) NOT NULL,
	[TenHangHoa] [nvarchar](255) NOT NULL,
	[TenKhac] [nvarchar](255) NULL,
	[MaDonViTinh] [nvarchar](50) NOT NULL,
	[MaDonViTinhNhoNhat] [nvarchar](50) NULL,
	[PhanLoaiHangHoa] [int] NOT NULL,
	[MaNhaSanXuat] [nvarchar](50) NULL,
	[MaNhaCungCap] [nvarchar](50) NULL,
	[ViTriLuuKho] [nvarchar](100) NULL,
	[TrangThai] [int] NOT NULL,
	[MoTa] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaHangHoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_NHACUNGCAP]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_NHACUNGCAP](
	[MaNhaCungCap] [nvarchar](50) NOT NULL,
	[TenNhaCungCap] [nvarchar](255) NOT NULL,
	[DiaChi] [nvarchar](500) NULL,
	[SoDienThoai] [nvarchar](20) NULL,
	[Email] [nvarchar](100) NULL,
	[MaSoThue] [nvarchar](50) NULL,
	[TrangThai] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNhaCungCap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_NHASANXUAT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_NHASANXUAT](
	[MaNhaSanXuat] [nvarchar](50) NOT NULL,
	[TenNhaSanXuat] [nvarchar](255) NOT NULL,
	[TrangThai] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNhaSanXuat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_PHANLOAI]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_PHANLOAI](
	[MaPhanLoai] [int] IDENTITY(1,1) NOT NULL,
	[TenPhanLoai] [nvarchar](50) NOT NULL,
	[MaPrefix] [nvarchar](10) NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaPhanLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_PHUONGTHUCTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_PHUONGTHUCTT](
	[MaPhuongThucTT] [nvarchar](50) NOT NULL,
	[TenPhuongThucTT] [nvarchar](100) NOT NULL,
	[NganHang] [nvarchar](255) NULL,
	[TrangThai] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaPhuongThucTT] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN] ADD  DEFAULT ((0)) FOR [DaNhanHoaDonVAT]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT] ADD  DEFAULT (N'Chấp nhận thanh toán') FOR [KetQua]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG] ADD  CONSTRAINT [DF__GPB_HC_DO__Trang__60C757A0]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG] ADD  CONSTRAINT [DF__GPB_HC_DO__Trang__61BB7BD9]  DEFAULT ((0)) FOR [TrangThaiThanhToan]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT] ADD  DEFAULT ((0)) FOR [TienThanhToan]
GO
ALTER TABLE [dbo].[GPB_HC_HOADONVAT] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT] ADD  CONSTRAINT [DF__GPB_HC_PH__Trang__35DCF99B]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT] ADD  CONSTRAINT [DF__GPB_HC_PH__Cdate__347EC10E]  DEFAULT (getdate()) FOR [Cdate]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT] ADD  CONSTRAINT [DF__GPB_HC_PH__Chost__3572E547]  DEFAULT (host_name()) FOR [Chost]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT] ADD  CONSTRAINT [DF_GPB_HC_PHIEUDEXUAT_CT_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT] ADD  CONSTRAINT [DF_GPB_HC_PHIEUDEXUAT_CT_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO] ADD  CONSTRAINT [DF__GPB_HC_PH__Trang__6C390A4C]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO] ADD  CONSTRAINT [DF_GPB_HC_PHIEUNHAPKHO_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO] ADD  CONSTRAINT [DF_GPB_HC_PHIEUNHAPKHO_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT] ADD  CONSTRAINT [DF_GPB_HC_PHIEUNHAPKHO_CT_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT] ADD  CONSTRAINT [DF_GPB_HC_PHIEUNHAPKHO_CT_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO] ADD  CONSTRAINT [DF_GPB_HC_PHIEUXUATKHO_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO] ADD  CONSTRAINT [DF_GPB_HC_PHIEUXUATKHO_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT] ADD  CONSTRAINT [DF_GPB_HC_CT_PHIEUXUATKHO_TrangThai]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT] ADD  CONSTRAINT [DF_GPB_HC_CT_PHIEUXUATKHO_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_TONKHO] ADD  CONSTRAINT [DF__GPB_HC_TO__LoHan__5575A085]  DEFAULT ('') FOR [LoHang]
GO
ALTER TABLE [dbo].[GPB_HC_TONKHO] ADD  CONSTRAINT [DF__GPB_HC_TO__Trang__5669C4BE]  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_TONKHO] ADD  CONSTRAINT [DF__GPB_HC_TO__CDate__575DE8F7]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_HC_TONKHO] ADD  CONSTRAINT [DF_GPB_HC_TONKHO_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HCDM_NHACUNGCAP] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HCDM_NHASANXUAT] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HCDM_PHANLOAI] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HCDM_PHUONGTHUCTT] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN]  WITH CHECK ADD  CONSTRAINT [FK_BookThanhToan_DeXuatTT] FOREIGN KEY([MaDeXuatTT])
REFERENCES [dbo].[GPB_HC_DEXUATTT] ([MaDeXuatTT])
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN] CHECK CONSTRAINT [FK_BookThanhToan_DeXuatTT]
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN]  WITH CHECK ADD  CONSTRAINT [FK_BookThanhToan_PhuongThucTT] FOREIGN KEY([MaPhuongThucTT])
REFERENCES [dbo].[GPB_HCDM_PHUONGTHUCTT] ([MaPhuongThucTT])
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN] CHECK CONSTRAINT [FK_BookThanhToan_PhuongThucTT]
GO
ALTER TABLE [dbo].[GPB_HC_CONGNO]  WITH CHECK ADD  CONSTRAINT [FK_CongNo_DonDatHang] FOREIGN KEY([MaDonDatHang])
REFERENCES [dbo].[GPB_HC_DONDATHANG] ([MaDonDatHang])
GO
ALTER TABLE [dbo].[GPB_HC_CONGNO] CHECK CONSTRAINT [FK_CongNo_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_CONGNO]  WITH CHECK ADD  CONSTRAINT [FK_CongNo_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[GPB_HCDM_HANGHOA] ([MaHangHoa])
GO
ALTER TABLE [dbo].[GPB_HC_CONGNO] CHECK CONSTRAINT [FK_CongNo_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT]  WITH CHECK ADD  CONSTRAINT [FK_DeXuatTT_DonDatHang] FOREIGN KEY([MaDonDatHang])
REFERENCES [dbo].[GPB_HC_DONDATHANG] ([MaDonDatHang])
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT] CHECK CONSTRAINT [FK_DeXuatTT_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT_CT]  WITH CHECK ADD  CONSTRAINT [FK_DeXuatTTCT_DeXuatTT] FOREIGN KEY([MaDeXuatTT])
REFERENCES [dbo].[GPB_HC_DEXUATTT] ([MaDeXuatTT])
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT_CT] CHECK CONSTRAINT [FK_DeXuatTTCT_DeXuatTT]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT_CT]  WITH CHECK ADD  CONSTRAINT [FK_DeXuatTTCT_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[GPB_HCDM_HANGHOA] ([MaHangHoa])
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT_CT] CHECK CONSTRAINT [FK_DeXuatTTCT_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG]  WITH CHECK ADD  CONSTRAINT [FK_DonDatHang_NhaCungCap] FOREIGN KEY([MaNhaCungCap])
REFERENCES [dbo].[GPB_HCDM_NHACUNGCAP] ([MaNhaCungCap])
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG] CHECK CONSTRAINT [FK_DonDatHang_NhaCungCap]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT]  WITH CHECK ADD  CONSTRAINT [FK_DonDatHangCT_DonDatHang] FOREIGN KEY([MaDonDatHang])
REFERENCES [dbo].[GPB_HC_DONDATHANG] ([MaDonDatHang])
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT] CHECK CONSTRAINT [FK_DonDatHangCT_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT]  WITH CHECK ADD  CONSTRAINT [FK_DonDatHangCT_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[GPB_HCDM_HANGHOA] ([MaHangHoa])
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT] CHECK CONSTRAINT [FK_DonDatHangCT_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT]  WITH CHECK ADD  CONSTRAINT [FK_DonDatHangCT_PhieuDeXuat] FOREIGN KEY([MaPhieuDeXuat])
REFERENCES [dbo].[GPB_HC_PHIEUDEXUAT] ([MaPhieuDeXuat])
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG_CT] CHECK CONSTRAINT [FK_DonDatHangCT_PhieuDeXuat]
GO
ALTER TABLE [dbo].[GPB_HC_HOADONVAT]  WITH CHECK ADD  CONSTRAINT [FK_HoaDonVAT_DonDatHang] FOREIGN KEY([MaDonDatHang])
REFERENCES [dbo].[GPB_HC_DONDATHANG] ([MaDonDatHang])
GO
ALTER TABLE [dbo].[GPB_HC_HOADONVAT] CHECK CONSTRAINT [FK_HoaDonVAT_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT]  WITH CHECK ADD  CONSTRAINT [FK_PhieuDeXuatCT_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[GPB_HCDM_HANGHOA] ([MaHangHoa])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT] CHECK CONSTRAINT [FK_PhieuDeXuatCT_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT]  WITH CHECK ADD  CONSTRAINT [FK_PhieuDeXuatCT_PhieuDeXuat] FOREIGN KEY([MaPhieuDeXuat])
REFERENCES [dbo].[GPB_HC_PHIEUDEXUAT] ([MaPhieuDeXuat])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT_CT] CHECK CONSTRAINT [FK_PhieuDeXuatCT_PhieuDeXuat]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhapKho_DonDatHang] FOREIGN KEY([MaDonDatHang])
REFERENCES [dbo].[GPB_HC_DONDATHANG] ([MaDonDatHang])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO] CHECK CONSTRAINT [FK_PhieuNhapKho_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhapKhoCT_HangHoa] FOREIGN KEY([MaHangHoa])
REFERENCES [dbo].[GPB_HCDM_HANGHOA] ([MaHangHoa])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT] CHECK CONSTRAINT [FK_PhieuNhapKhoCT_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhapKhoCT_PhieuNhapKho] FOREIGN KEY([MaPhieuNhapKho])
REFERENCES [dbo].[GPB_HC_PHIEUNHAPKHO] ([MaPhieuNhapKho])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO_CT] CHECK CONSTRAINT [FK_PhieuNhapKhoCT_PhieuNhapKho]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT]  WITH CHECK ADD  CONSTRAINT [FK_GPB_HC_PHIEUXUATKHO_CT_MST] FOREIGN KEY([MaPhieuXuatKho])
REFERENCES [dbo].[GPB_HC_PHIEUXUATKHO] ([MaPhieuXuatKho])
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT] CHECK CONSTRAINT [FK_GPB_HC_PHIEUXUATKHO_CT_MST]
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH_QUYDOI]  WITH CHECK ADD  CONSTRAINT [FK_QuyDoi_DonViTinh] FOREIGN KEY([MaDonViTinh])
REFERENCES [dbo].[GPB_HCDM_DONVITINH] ([MaDonViTinh])
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH_QUYDOI] CHECK CONSTRAINT [FK_QuyDoi_DonViTinh]
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH_QUYDOI]  WITH CHECK ADD  CONSTRAINT [FK_QuyDoi_DonViTinhGoc] FOREIGN KEY([MaDonViTinhGoc])
REFERENCES [dbo].[GPB_HCDM_DONVITINH] ([MaDonViTinh])
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH_QUYDOI] CHECK CONSTRAINT [FK_QuyDoi_DonViTinhGoc]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [FK_HangHoa_DonViTinh] FOREIGN KEY([MaDonViTinh])
REFERENCES [dbo].[GPB_HCDM_DONVITINH] ([MaDonViTinh])
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [FK_HangHoa_DonViTinh]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [FK_HangHoa_DonViTinhNhoNhat] FOREIGN KEY([MaDonViTinhNhoNhat])
REFERENCES [dbo].[GPB_HCDM_DONVITINH] ([MaDonViTinh])
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [FK_HangHoa_DonViTinhNhoNhat]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [FK_HangHoa_NhaCungCap] FOREIGN KEY([MaNhaCungCap])
REFERENCES [dbo].[GPB_HCDM_NHACUNGCAP] ([MaNhaCungCap])
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [FK_HangHoa_NhaCungCap]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [FK_HangHoa_NhaSanXuat] FOREIGN KEY([MaNhaSanXuat])
REFERENCES [dbo].[GPB_HCDM_NHASANXUAT] ([MaNhaSanXuat])
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [FK_HangHoa_NhaSanXuat]
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_BookThanhToan] CHECK  (([TrangThai]=(9) OR [TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_BOOK_THANHTOAN] CHECK CONSTRAINT [CHK_TrangThai_BookThanhToan]
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_DeXuatTT] CHECK  (([TrangThai]=(3) OR [TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_DEXUATTT] CHECK CONSTRAINT [CHK_TrangThai_DeXuatTT]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_DonDatHang] CHECK  (([TrangThai]=(5) OR [TrangThai]=(4) OR [TrangThai]=(3) OR [TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG] CHECK CONSTRAINT [CHK_TrangThai_DonDatHang]
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThaiThanhToan] CHECK  (([TrangThaiThanhToan]=(2) OR [TrangThaiThanhToan]=(1) OR [TrangThaiThanhToan]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_DONDATHANG] CHECK CONSTRAINT [CHK_TrangThaiThanhToan]
GO
ALTER TABLE [dbo].[GPB_HC_HOADONVAT]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_HoaDonVAT] CHECK  (([TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_HOADONVAT] CHECK CONSTRAINT [CHK_TrangThai_HoaDonVAT]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_PhieuDeXuat] CHECK  (([TrangThai]=(4) OR [TrangThai]=(3) OR [TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUDEXUAT] CHECK CONSTRAINT [CHK_TrangThai_PhieuDeXuat]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_PhieuNhapKho] CHECK  (([TrangThai]=(2) OR [TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUNHAPKHO] CHECK CONSTRAINT [CHK_TrangThai_PhieuNhapKho]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT]  WITH CHECK ADD  CONSTRAINT [CK_GPB_HC_PHIEUXUATKHO_CT_DonGia_NonNegative] CHECK  (([DonGia] IS NULL OR [DonGia]>=(0)))
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT] CHECK CONSTRAINT [CK_GPB_HC_PHIEUXUATKHO_CT_DonGia_NonNegative]
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT]  WITH CHECK ADD  CONSTRAINT [CK_GPB_HC_PHIEUXUATKHO_CT_SoLuongXuat_Positive] CHECK  (([SoLuongXuat]>(0)))
GO
ALTER TABLE [dbo].[GPB_HC_PHIEUXUATKHO_CT] CHECK CONSTRAINT [CK_GPB_HC_PHIEUXUATKHO_CT_SoLuongXuat_Positive]
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH]  WITH CHECK ADD  CONSTRAINT [CHK_CapDonViTinh] CHECK  (([CapDonViTinh]=(2) OR [CapDonViTinh]=(1)))
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH] CHECK CONSTRAINT [CHK_CapDonViTinh]
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_DonViTinh] CHECK  (([TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HCDM_DONVITINH] CHECK CONSTRAINT [CHK_TrangThai_DonViTinh]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [CHK_PhanLoaiHangHoa] CHECK  (([PhanLoaiHangHoa]=(5) OR [PhanLoaiHangHoa]=(4) OR [PhanLoaiHangHoa]=(3) OR [PhanLoaiHangHoa]=(2) OR [PhanLoaiHangHoa]=(1)))
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [CHK_PhanLoaiHangHoa]
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_HangHoa] CHECK  (([TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HCDM_HANGHOA] CHECK CONSTRAINT [CHK_TrangThai_HangHoa]
GO
ALTER TABLE [dbo].[GPB_HCDM_NHACUNGCAP]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_NhaCungCap] CHECK  (([TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HCDM_NHACUNGCAP] CHECK CONSTRAINT [CHK_TrangThai_NhaCungCap]
GO
ALTER TABLE [dbo].[GPB_HCDM_NHASANXUAT]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_NhaSanXuat] CHECK  (([TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HCDM_NHASANXUAT] CHECK CONSTRAINT [CHK_TrangThai_NhaSanXuat]
GO
ALTER TABLE [dbo].[GPB_HCDM_PHUONGTHUCTT]  WITH CHECK ADD  CONSTRAINT [CHK_TrangThai_PhuongThucTT] CHECK  (([TrangThai]=(1) OR [TrangThai]=(0)))
GO
ALTER TABLE [dbo].[GPB_HCDM_PHUONGTHUCTT] CHECK CONSTRAINT [CHK_TrangThai_PhuongThucTT]
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_CapNhatTrangThaiPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: USP_HC_CapNhatTrangThaiPhieuDeXuat
-- Mô tả: Cập nhật trạng thái của một phiếu đề xuất trong bảng GPB_HC_PHIEUDEXUAT và ghi log.
CREATE PROCEDURE [dbo].[USP_HC_CapNhatTrangThaiPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(20),
    @TrangThai INT,
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    -- Lưu dữ liệu trước khi cập nhật
    DECLARE @DuLieuTruoc NVARCHAR(MAX)
    SELECT @DuLieuTruoc = CONCAT('MaPhieuDeXuat: ', MaPhieuDeXuat, ', TrangThai: ', TrangThai)
    FROM GPB_HC_PHIEUDEXUAT
    WHERE MaPhieuDeXuat = @MaPhieuDeXuat

    -- Cập nhật trạng thái
    UPDATE GPB_HC_PHIEUDEXUAT
    SET TrangThai = @TrangThai
    WHERE MaPhieuDeXuat = @MaPhieuDeXuat

    -- Lưu dữ liệu sau khi cập nhật
    DECLARE @DuLieuSau NVARCHAR(MAX) = CONCAT('MaPhieuDeXuat: ', @MaPhieuDeXuat, ', TrangThai: ', @TrangThai)

    -- Ghi log
    INSERT INTO GPB_HC_AUDITLOG (
        MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
    )
    VALUES (
        NEWID(), GETDATE(), @NguoiThucHien, 'Cập nhật trạng thái phiếu đề xuất', 'GPB_HC_PHIEUDEXUAT', 
        @DuLieuTruoc, @DuLieuSau, 'Cập nhật trạng thái phiếu đề xuất ' + @MaPhieuDeXuat + ' thành ' + CAST(@TrangThai AS NVARCHAR(10))
    )
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ChuyenDuyetPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Chuyển duyệt phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_ChuyenDuyetPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiChuyen NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT 
					WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50004, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái sang chờ duyệt
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 1,
            NguoiChuyen = @NguoiChuyen,
			ThoiGianChuyen = getdate()
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Chuyển duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_DuyetDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để duyệt đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_DuyetDonDatHang]
    @MaDonDatHang NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái duyệt đơn đặt hàng
    UPDATE 
		GPB_HC_DONDATHANG
    SET 
		TrangThai = 1, 
		NguoiDuyet = @NguoiDuyet, 
		NgayDuyet = GETDATE()
    WHERE 
		MaDonDatHang = @MaDonDatHang;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_DuyetPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Duyệt phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_DuyetPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 1)
            THROW 50006, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái chờ duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái sang đã duyệt
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 2,
            NguoiDuyet = @NguoiDuyet,
			ThoiGianDuyet = GETDATE()
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetChiTietDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USP_HC_GetChiTietDonDatHang]
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ct.MaDonDatHang,
        ct.MaHangHoa,
        h.TenHangHoa,
        h.TenKhac AS TenKhacHangHoa,
        h.MaDonViTinh,
        dv.TenDonViTinh AS TenDonViTinh,
        h.MaDonViTinhNhoNhat,
        h.ViTriLuuKho,
        ct.MaPhieuDeXuat,
        ct.SoLuong,
        ct.DonGia,
        ct.ThanhTien,
        
		''	as NgayHetHan,
		''	as LoHang,
		10	as Thue,
		ct.ThanhTien + (ct.ThanhTien*0.1) AS ThanhToan,
        -- Thông tin đơn hàng / nhà cung cấp
        d.MaNhaCungCap,
        c.TenNhaCungCap,
        c.DiaChi AS DiaChiNhaCungCap,
        c.SoDienThoai AS DienThoaiNhaCungCap,
        c.Email AS EmailNhaCungCap
    FROM 
		dbo.GPB_HC_DONDATHANG_CT ct
		LEFT JOIN dbo.GPB_HCDM_HANGHOA h
			ON ct.MaHangHoa = h.MaHangHoa
		LEFT JOIN dbo.GPB_HCDM_DONVITINH dv
			ON h.MaDonViTinh = dv.MaDonViTinh
		LEFT JOIN dbo.GPB_HC_DONDATHANG d
			ON ct.MaDonDatHang = d.MaDonDatHang
		LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP c
			ON d.MaNhaCungCap = c.MaNhaCungCap
    WHERE 
		ct.MaDonDatHang = @MaDonDatHang
    ORDER BY ct.MaHangHoa;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetChiTietPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để lấy chi tiết phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_GetChiTietPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn chi tiết phiếu đề xuất
    SELECT 
        p.MaPhieuDeXuat,
        p.MaHangHoa,
        p.SoLuong,
        h.TenHangHoa,
        h.TenDonViTinh,
        h.TenDonViTinhNhoNhat,
        h.TenNhaSanXuat,
        h.TenPhanLoai
    FROM GPB_HC_PHIEUDEXUAT_CT p
    JOIN GPB_HC_DANHMUCHANGHOA h ON p.MaHangHoa = h.MaHangHoa
    WHERE p.MaPhieuDeXuat = @MaPhieuDeXuat;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachDonDatHang_ByDate_TrangThai]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_GetDanhSachDonDatHang_ByDate_TrangThai]
(
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @TrangThai INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        dh.MaDonDatHang,
        dh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        dh.NgayDatHang,
        dh.NgayGiaoHangDuKien,
        dh.NguoiTao,
        dh.NguoiDuyet,
        dh.NgayDuyet,
        dh.TrangThai,
        CASE dh.TrangThai
            WHEN 0 THEN N'Khởi tạo'
            WHEN 1 THEN N'Chuyển duyệt'
            WHEN 2 THEN N'Duyệt mua'
            WHEN 3 THEN N'Đặt hàng'
			WHEN 4 THEN N'Mua hàng'
			WHEN 5 THEN N'Từ chối'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        dh.TrangThaiThanhToan,
        dh.MoTa,
        dh.GhiChu
    FROM dbo.GPB_HC_DONDATHANG dh
    LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP ncc
        ON dh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE
        ( @TuNgay IS NULL OR dh.NgayDatHang >= @TuNgay )
        AND
        ( @DenNgay IS NULL OR dh.NgayDatHang <= @DenNgay )
        AND
        ( @TrangThai IS NULL OR dh.TrangThai = @TrangThai )
    ORDER BY dh.NgayDatHang DESC, dh.MaDonDatHang DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachDonDatHang_xxx]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để lấy danh sách đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_GetDanhSachDonDatHang_xxx]
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách đơn đặt hàng
    SELECT 
        MaDonDatHang,
        MaNhaCungCap,
        NgayDatHang,
        NgayGiaoHangDuKien,
        NguoiTao,
        NguoiDuyet,
        NgayDuyet,
        TrangThai,
        TrangThaiThanhToan
    FROM GPB_HC_DONDATHANG;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để lấy danh sách phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_GetDanhSachPhieuDeXuat]
    @TrangThai INT
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách phiếu đề xuất
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM GPB_HC_PHIEUDEXUAT
    WHERE @TrangThai = -1 OR TrangThai = @TrangThai;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDonDatHang_ByDate]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_HC_GetDonDatHang_ByDate]
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaDonDatHang,
        MaNhaCungCap,
        NgayDatHang,
        NgayGiaoHangDuKien,
        MoTa,
        GhiChu
        NguoiTao,
        NguoiDuyet,
        NgayDuyet,
        TrangThai,
        CASE TrangThai
            WHEN 0 THEN N'Khởi tạo'
            WHEN 1 THEN N'Chuyển duyệt'
            WHEN 2 THEN N'Duyệt mua'
            WHEN 3 THEN N'Đặt hàng'
			WHEN 4 THEN N'Mua hàng'
			WHEN 5 THEN N'Từ chối'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        TrangThaiThanhToan,
        MoTa,
        GhiChu
    FROM 
        dbo.GPB_HC_DONDATHANG
    WHERE
        (@FromDate IS NULL OR NgayDatHang >= @FromDate)
        AND (@ToDate IS NULL OR NgayDatHang <= @ToDate)
    ORDER BY 
        NgayDatHang DESC, MaDonDatHang;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyChuyenDuyetPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Hủy chuyển duyệt phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_HuyChuyenDuyetPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 1)
            THROW 50005, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái chờ duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái về khởi tạo
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 0,
            NguoiChuyen = NULL,
			ThoiGianChuyen = NULL
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Hủy chuyển duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Hủy chuyển duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyDuyetDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để hủy duyệt đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_HuyDuyetDonDatHang]
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái hủy duyệt đơn đặt hàng
    UPDATE GPB_HC_DONDATHANG
    SET TrangThai = 0, NguoiDuyet = NULL, NgayDuyet = NULL
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyDuyetPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Hủy duyệt phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_HuyDuyetPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 2)
            THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái đã duyệt.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX);
        SET @DuLieuTruoc = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật trạng thái về chuyển duyệt
        UPDATE GPB_HC_PHIEUDEXUAT
        SET TrangThai = 1,
            NguoiDuyet = NULL,
            ThoiGianDuyet = NULL
        WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Hủy duyệt', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Hủy duyệt phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_InsPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để thêm phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_InsPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATETIME,
    @ThoiGianNhanHang DATETIME NULL,
    @MoTa NVARCHAR(MAX),
    @GhiChu NVARCHAR(MAX),
    @TrangThai INT
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Thêm phiếu đề xuất
    INSERT INTO GPB_HC_PHIEUDEXUAT (MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, MoTa, GhiChu, TrangThai)
    VALUES (@MaPhieuDeXuat, @NguoiDeXuat, @ThoiGianDeXuat, @ThoiGianNhanHang, @MoTa, @GhiChu, @TrangThai);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_KiemTraTrungMaHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_KiemTraTrungMaHangHoa]
    @MaHangHoa NVARCHAR(50),
    @Result BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
        SET @Result = 1;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayChiTietPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Lấy chi tiết phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_LayChiTietPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        pdc.MaPhieuDeXuat,
        pdc.MaHangHoa,
        pdc.SoLuong,
		pdc.NCC,
		pdc.DonGia,
		pdc.ThanhTien,
		pdc.GhiChuHH,
        hh.TenHangHoa,
        dvt1.TenDonViTinh AS TenDonViTinh,
        dvt2.TenDonViTinh AS TenDonViTinhNhoNhat,
        nsx.TenNhaSanXuat,
        pl.TenPhanLoai
    FROM GPB_HC_PHIEUDEXUAT_CT pdc
    JOIN GPB_HCDM_HANGHOA hh ON pdc.MaHangHoa = hh.MaHangHoa
    JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    LEFT JOIN GPB_HCDM_DONVITINH dvt1 ON hh.MaDonViTinh = dvt1.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt2 ON hh.MaDonViTinhNhoNhat = dvt2.MaDonViTinh
    LEFT JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    WHERE pdc.MaPhieuDeXuat = @MaPhieuDeXuat;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay_xxx]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay
-- Mô tả: Lấy danh sách đơn đặt hàng theo trạng thái và khoảng thời gian từ ngày đến ngày, 
-- join với bảng GPB_HCDM_NHACUNGCAP để lấy tên nhà cung cấp.
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay_xxx]
    @TrangThai INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ddh.MaDonDatHang,
        ddh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        ddh.NgayDatHang,
        ddh.NgayGiaoHangDuKien,
        ddh.NguoiTao,
        ddh.NguoiDuyet,
        ddh.NgayDuyet,
        ddh.TrangThai,
        ddh.TrangThaiThanhToan
    FROM GPB_HC_DONDATHANG ddh
    INNER JOIN GPB_HCDM_NHACUNGCAP ncc ON ddh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE ddh.TrangThai = @TrangThai
        AND ddh.NgayDatHang BETWEEN @TuNgay AND @DenNgay
    ORDER BY ddh.NgayDatHang DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachDonViTinh]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Lấy danh sách đơn vị tính
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachDonViTinh]
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachHangHoa]
    @TrangThai INT = null
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hh.MaHangHoa,
        hh.TenHangHoa,
        hh.TenKhac,
        hh.MaDonViTinh,
        dvt.TenDonViTinh,
        hh.MaDonViTinhNhoNhat,
        dvt_nn.TenDonViTinh AS TenDonViTinhNhoNhat,
        hh.PhanLoaiHangHoa,
        pl.TenPhanLoai,
        hh.MaNhaSanXuat,
        nsx.TenNhaSanXuat,
        hh.MaNhaCungCap,
        ncc.TenNhaCungCap,
        hh.ViTriLuuKho,
        hh.TrangThai,
        CASE hh.TrangThai
            WHEN 0 THEN N'Đang sử dụng'
            WHEN 1 THEN N'Ngừng sử dụng'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        hh.MoTa
    FROM GPB_HCDM_HANGHOA hh
    INNER JOIN GPB_HCDM_DONVITINH dvt ON hh.MaDonViTinh = dvt.MaDonViTinh
    LEFT JOIN GPB_HCDM_DONVITINH dvt_nn ON hh.MaDonViTinhNhoNhat = dvt_nn.MaDonViTinh
    INNER JOIN GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    INNER JOIN GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    INNER JOIN GPB_HCDM_NHACUNGCAP ncc ON hh.MaNhaCungCap = ncc.MaNhaCungCap
    WHERE 
        (@TrangThai  IS NULL OR hh.TrangThai = @TrangThai)
    ORDER BY hh.MaHangHoa;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachNhaCungCap]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Lấy danh sách nhà cung cấp
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachNhaCungCap]
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
    FROM GPB_HCDM_NHACUNGCAP
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachNhaSanXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Lấy danh sách nhà sản xuất
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachNhaSanXuat]
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaNhaSanXuat, TenNhaSanXuat, TrangThai
    FROM GPB_HCDM_NHASANXUAT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Lấy danh sách phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachPhieuDeXuat]
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM GPB_HC_PHIEUDEXUAT
    WHERE (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY ThoiGianDeXuat DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay]
    @TrangThai INT = NULL,
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        0 AS Chon, -- Trường chọn mặc định 0
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        NguoiDuyet,
        ThoiGianDuyet,
        TrangThai,
        CASE TrangThai
            WHEN 0 THEN N'Khởi tạo'
            WHEN 1 THEN N'Chuyển duyệt'
            WHEN 2 THEN N'Duyệt mua'
            WHEN 3 THEN N'Đặt hàng'
			WHEN 4 THEN N'Mua hàng'
			WHEN 5 THEN N'Từ chối'
            ELSE N'Không xác định'
        END AS TrangThaiText,
        MoTa,
        GhiChu
    FROM GPB_HC_PHIEUDEXUAT
    WHERE (@TrangThai IS NULL OR TrangThai = @TrangThai)
      AND ThoiGianDeXuat >= @TuNgay AND ThoiGianDeXuat <= @DenNgay
    ORDER BY ThoiGianDeXuat DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhuongThucTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Lấy danh sách phương thức thanh toán
CREATE PROCEDURE [dbo].[USP_HC_LayDanhSachPhuongThucTT]
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
    FROM GPB_HCDM_PHUONGTHUCTT
    WHERE @TrangThai IS NULL OR TrangThai = @TrangThai;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_CT_Insert]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_CT_Insert]
(
    @MaPhieuNhapKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuongNhap DECIMAL(18,4),
    @LoHang NVARCHAR(50) = NULL,
    @NgayHetHan DATE = NULL,
    @DonGiaTruocThue DECIMAL(18,2),
    @ThueSuat DECIMAL(5,2) = NULL,
    @TienThue DECIMAL(18,2) = NULL,
    @ThanhTienTruocThue DECIMAL(18,2),
    @ThanhTienSauThue DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.GPB_HC_PHIEUNHAPKHO_CT
    (
        MaPhieuNhapKho,
        MaHangHoa,
        SoLuongNhap,
        LoHang,
        NgayHetHan,
        DonGiaTruocThue,
        ThueSuat,
        TienThue,
        ThanhTienTruocThue,
        ThanhTienSauThue
    )
    VALUES
    (
        @MaPhieuNhapKho,
        @MaHangHoa,
        @SoLuongNhap,
        @LoHang,
        @NgayHetHan,
        @DonGiaTruocThue,
        @ThueSuat,
        @TienThue,
        @ThanhTienTruocThue,
        @ThanhTienSauThue
    );
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_CT_Update]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_CT_Update]
(
    @MaPhieuNhapKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuongNhap DECIMAL(18,4),
    @DonGiaTruocThue DECIMAL(18,2),
    @ThueSuat DECIMAL(5,2),
    @TienThue DECIMAL(18,2),
    @ThanhTienTruocThue DECIMAL(18,2),
    @ThanhTienSauThue DECIMAL(18,2),
    @LoHang NVARCHAR(50),
    @NgayHetHan VARCHAR(10)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_HC_PHIEUNHAPKHO_CT
    SET
        SoLuongNhap = @SoLuongNhap,
        DonGiaTruocThue = @DonGiaTruocThue,
        ThueSuat = @ThueSuat,
        TienThue = @TienThue,
        ThanhTienTruocThue = @ThanhTienTruocThue,
        ThanhTienSauThue = @ThanhTienSauThue,
        LoHang = @LoHang,
        NgayHetHan = @NgayHetHan
    WHERE MaPhieuNhapKho = @MaPhieuNhapKho
      AND MaHangHoa = @MaHangHoa;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Delete]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[USP_HC_PNK_Delete]
(
    @MaPhieuNhapKho NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @MaDonDatHang NVARCHAR(50);
        DECLARE @TrangThai INT;

        -- 1. Kiểm tra trạng thái phiếu nhập
        SELECT 
            @MaDonDatHang = MaDonDatHang,
            @TrangThai = TrangThai
        FROM GPB_HC_PHIEUNHAPKHO
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;

        IF @TrangThai IS NULL
            THROW 50001, N'Phiếu nhập kho không tồn tại.', 1;

        IF @TrangThai <> 0
            THROW 50002, N'Phiếu nhập kho đã nhập kho, không thể huỷ.', 1;

        -- 2. Xoá chi tiết
        DELETE FROM GPB_HC_PHIEUNHAPKHO_CT
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;

        -- 3. Xoá header
        DELETE FROM GPB_HC_PHIEUNHAPKHO
        WHERE MaPhieuNhapKho = @MaPhieuNhapKho;

        -- 4. Rollback trạng thái PO
        UPDATE GPB_HC_DONDATHANG
        SET TrangThai = 3  -- Đặt hàng
        WHERE MaDonDatHang = @MaDonDatHang;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrMsg, 16, 1);
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GenerateMaPhieu]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_GenerateMaPhieu]
(
    @MaPhieuNhapKho NVARCHAR(50) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Prefix NVARCHAR(20);
    DECLARE @MaxSo INT;

    -- NKyyyyMM-
    SET @Prefix = 'NK' + FORMAT(GETDATE(), 'yyyyMM') + '-';

    SELECT @MaxSo = MAX(
        CAST(RIGHT(MaPhieuNhapKho, 3) AS INT)
    )
    FROM dbo.GPB_HC_PHIEUNHAPKHO
    WHERE MaPhieuNhapKho LIKE @Prefix + '%';

    IF @MaxSo IS NULL
        SET @MaxSo = 0;

    SET @MaxSo = @MaxSo + 1;

    SET @MaPhieuNhapKho = @Prefix + RIGHT('000' + CAST(@MaxSo AS VARCHAR(3)), 3);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GetDetail]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_GetDetail]
(
    @MaPhieuNhapKho NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ct.MaHangHoa,
        hh.TenHangHoa,
        ct.SoLuongNhap AS SoLuong,
        ct.LoHang,
        ct.NgayHetHan,
        ct.DonGiaTruocThue AS DonGia,
        ct.ThueSuat AS Thue,
        ct.TienThue,
        ct.ThanhTienTruocThue AS ThanhTien,
        ct.ThanhTienSauThue AS ThanhToan,
		hh.MaDonViTinh as DVT,
		dvt.TenDonViTinh AS TenDonViTinh
    FROM GPB_HC_PHIEUNHAPKHO_CT ct
    INNER JOIN GPB_HCDM_HANGHOA hh
        ON ct.MaHangHoa = hh.MaHangHoa
	inner join dbo.GPB_HCDM_DONVITINH dvt
		on dvt.MaDonViTinh = hh.MaDonViTinh
    WHERE ct.MaPhieuNhapKho = @MaPhieuNhapKho;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GetList]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_PNK_GetList]
(
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @TrangThai INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pnk.MaPhieuNhapKho,
        pnk.MaDonDatHang,
        pnk.NguoiTao,
        pnk.NgayTao,
        pnk.TrangThai,
        pnk.MoTa,
        pnk.GhiChu
    FROM dbo.GPB_HC_PHIEUNHAPKHO pnk
    WHERE
        -- Lọc theo ngày
        ( @TuNgay IS NULL OR pnk.NgayTao >= @TuNgay )
        AND
        ( @DenNgay IS NULL OR pnk.NgayTao <= @DenNgay )

        -- Lọc theo trạng thái (NULL = lấy tất cả)
        AND
        ( @TrangThai IS NULL OR pnk.TrangThai = @TrangThai )

    ORDER BY pnk.NgayTao DESC, pnk.MaPhieuNhapKho DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Insert]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_Insert]
(
    @MaPhieuNhapKho NVARCHAR(50),
    @MaDonDatHang NVARCHAR(50),
    @NguoiTao NVARCHAR(50),
    @NgayTao DATE,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.GPB_HC_PHIEUNHAPKHO
    (
        MaPhieuNhapKho,
        MaDonDatHang,
        NguoiTao,
        NgayTao,
        MoTa,
        GhiChu,
        TrangThai
    )
    VALUES
    (
        @MaPhieuNhapKho,
        @MaDonDatHang,
        @NguoiTao,
        @NgayTao,
        @MoTa,
        @GhiChu,
        0 -- Khởi tạo
    );
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Insert_Full]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_Insert_Full]
(
    @MaDonDatHang NVARCHAR(50),
    @NguoiTao NVARCHAR(50),   
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @CT dbo.TVP_HC_PHIEUNHAPKHO_CT READONLY,
    @MaPhieuNhapKho NVARCHAR(50) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        /* ===== 1. SINH MÃ PHIẾU NHẬP KHO ===== */
        DECLARE @Prefix NVARCHAR(20);
        DECLARE @MaxSo INT;

        SET @Prefix = 'NK' + FORMAT(GETDATE(), 'yyyyMM') + '-';

        SELECT @MaxSo = MAX(
            CAST(RIGHT(MaPhieuNhapKho, 3) AS INT)
        )
        FROM dbo.GPB_HC_PHIEUNHAPKHO WITH (UPDLOCK, HOLDLOCK)
        WHERE MaPhieuNhapKho LIKE @Prefix + '%';

        IF @MaxSo IS NULL SET @MaxSo = 0;
        SET @MaxSo = @MaxSo + 1;

        SET @MaPhieuNhapKho =
            @Prefix + RIGHT('000' + CAST(@MaxSo AS VARCHAR(3)), 3);

        /* ===== 2. INSERT HEADER ===== */
        INSERT INTO dbo.GPB_HC_PHIEUNHAPKHO
        (
            MaPhieuNhapKho,
            MaDonDatHang,
            NguoiTao,
            NgayTao,
            MoTa,
            GhiChu,
            TrangThai
        )
        VALUES
        (
            @MaPhieuNhapKho,
            @MaDonDatHang,
            @NguoiTao,
            getdate(),
            @MoTa,
            @GhiChu,
            0 -- Khởi tạo
        );

        /* ===== 3. INSERT DETAIL ===== */
        INSERT INTO dbo.GPB_HC_PHIEUNHAPKHO_CT
        (
            MaPhieuNhapKho,
            MaHangHoa,
            SoLuongNhap,
            LoHang,
            NgayHetHan,
            DonGiaTruocThue,
            ThueSuat,
            TienThue,
            ThanhTienTruocThue,
            ThanhTienSauThue
        )
        SELECT
            @MaPhieuNhapKho,
            MaHangHoa,
            SoLuongNhap,
            LoHang,
            NgayHetHan,
            DonGiaTruocThue,
            ThueSuat,
            TienThue,
            ThanhTienTruocThue,
            ThanhTienSauThue
        FROM @CT;

        /* ===== 4. UPDATE TRẠNG THÁI ĐƠN ĐẶT HÀNG ===== */
        UPDATE dbo.GPB_HC_DONDATHANG
        SET TrangThai = 4 -- Đã mua hàng
        WHERE MaDonDatHang = @MaDonDatHang;

        -- Kiểm tra có update được PO không
        IF @@ROWCOUNT = 0
            THROW 50001, N'Không cập nhật được trạng thái đơn đặt hàng.', 1;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrMsg, 16, 1);
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Update]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_Update]
(
    @MaPhieuNhapKho NVARCHAR(50),
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_HC_PHIEUNHAPKHO
    SET
        MoTa = @MoTa,
        GhiChu = @GhiChu
    WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_UpdateTrangThai]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PNK_UpdateTrangThai]
(
    @MaPhieuNhapKho NVARCHAR(50),
    @TrangThai INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_HC_PHIEUNHAPKHO
    SET TrangThai = @TrangThai
    WHERE MaPhieuNhapKho = @MaPhieuNhapKho;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để sinh mã đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_SinhMaDonDatHang]
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    DECLARE @MaMax NVARCHAR(50);
    -- Lấy mã đơn đặt hàng lớn nhất
    SELECT @MaMax = MAX(MaDonDatHang) FROM GPB_HC_DONDATHANG;
    IF @MaMax IS NULL
        RETURN 'DDH001';
    ELSE
        RETURN 'DDH' + RIGHT('000' + CAST(CAST(RIGHT(@MaMax, 3) AS INT) + 1 AS NVARCHAR), 3);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Sinh mã hàng hóa tự động
CREATE PROCEDURE [dbo].[USP_HC_SinhMaHangHoa]
    @MaPhanLoai INT,
    @MaHangHoa NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Prefix NVARCHAR(10);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(5);
    
    -- Lấy prefix từ bảng phân loại
    SELECT @Prefix = MaPrefix 
    FROM GPB_HCDM_PHANLOAI 
    WHERE MaPhanLoai = @MaPhanLoai AND TrangThai = 1;
    
    IF @Prefix IS NULL
        THROW 50033, N'Phân loại hàng hóa không hợp lệ hoặc đã ngừng sử dụng.', 1;
    
    -- Lấy số thứ tự lớn nhất hiện tại
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaHangHoa, 5) AS INT)), 0) + 1
    FROM GPB_HCDM_HANGHOA 
    WHERE MaHangHoa LIKE @Prefix + '-%';
    
    -- Format số thứ tự thành chuỗi 5 chữ số
    SET @SoThuTuStr = RIGHT('00000' + CAST(@SoThuTu AS NVARCHAR(5)), 5);
    
    -- Tạo mã hàng hóa
    SET @MaHangHoa = @Prefix + '-' + @SoThuTuStr;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaPhieuDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: USP_HC_SinhMaPhieuDatHang
-- Mô tả: Tạo mã phiếu đặt hàng theo định dạng PLYYYYMM-XXX.
CREATE PROCEDURE [dbo].[USP_HC_SinhMaPhieuDatHang]
    @MaDonDatHang NVARCHAR(20) OUTPUT
AS
BEGIN
    DECLARE @YearMonth NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM')
    DECLARE @Sequence INT
    DECLARE @MaxCode NVARCHAR(20)

    SELECT @MaxCode = MAX(MaDonDatHang)
    FROM GPB_HC_DONDATHANG
    WHERE MaDonDatHang LIKE 'PL' + @YearMonth + '%'

    IF @MaxCode IS NULL
        SET @Sequence = 1
    ELSE
        SET @Sequence = CAST(RIGHT(@MaxCode, 3) AS INT) + 1

    SET @MaDonDatHang = 'PL' + @YearMonth + '-' + RIGHT('00' + CAST(@Sequence AS NVARCHAR(3)), 3)
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Sinh mã phiếu đề xuất tự động
CREATE PROCEDURE [dbo].[USP_HC_SinhMaPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NgayTao NVARCHAR(6);
    DECLARE @SoThuTu INT;
    DECLARE @SoThuTuStr NVARCHAR(3);
    
    -- Lấy ngày tháng năm hiện tại dạng YYMMDD
    SET @NgayTao = RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), MONTH(GETDATE())), 2) +
                   RIGHT('0' + CONVERT(NVARCHAR(2), DAY(GETDATE())), 2);
    
    -- Lấy số thứ tự lớn nhất trong ngày
    SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaPhieuDeXuat, 3) AS INT)), 0) + 1
    FROM GPB_HC_PHIEUDEXUAT
    WHERE MaPhieuDeXuat LIKE 'PR-' + @NgayTao + '-%';
    
    -- Format số thứ tự thành chuỗi 3 chữ số
    SET @SoThuTuStr = RIGHT('000' + CAST(@SoThuTu AS NVARCHAR(3)), 3);
    
    -- Tạo mã phiếu đề xuất
    SET @MaPhieuDeXuat = 'PR-' + @NgayTao + '-' + @SoThuTuStr;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaDonViTinh]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa đơn vị tính
CREATE PROCEDURE [dbo].[USP_HC_SuaDonViTinh]
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh)
            THROW 50008, N'Đơn vị tính không tồn tại.', 1;
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật đơn vị tính
        UPDATE GPB_HCDM_DONVITINH
        SET TenDonViTinh = @TenDonViTinh,
            CapDonViTinh = @CapDonViTinh,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa hàng hóa
CREATE PROCEDURE [dbo].[USP_HC_SuaHangHoa]
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
            THROW 50005, N'Hàng hóa không tồn tại.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật hàng hóa
        UPDATE GPB_HCDM_HANGHOA
        SET TenHangHoa = @TenHangHoa,
            TenKhac = @TenKhac,
            MaDonViTinh = @MaDonViTinh,
            MaDonViTinhNhoNhat = @MaDonViTinhNhoNhat,
            PhanLoaiHangHoa = @PhanLoaiHangHoa,
            MaNhaSanXuat = @MaNhaSanXuat,
            MaNhaCungCap = @MaNhaCungCap,
            ViTriLuuKho = @ViTriLuuKho,
            TrangThai = @TrangThai,
            MoTa = @MoTa
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaNhaCungCap]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa nhà cung cấp
CREATE PROCEDURE [dbo].[USP_HC_SuaNhaCungCap]
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap)
            THROW 50010, N'Nhà cung cấp không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà cung cấp
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TenNhaCungCap = @TenNhaCungCap,
            DiaChi = @DiaChi,
            SoDienThoai = @SoDienThoai,
            Email = @Email,
            MaSoThue = @MaSoThue,
            TrangThai = @TrangThai
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà cung cấp ' + @TenNhaCungCap
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaNhaSanXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa nhà sản xuất
CREATE PROCEDURE [dbo].[USP_HC_SuaNhaSanXuat]
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat)
            THROW 50012, N'Nhà sản xuất không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật nhà sản xuất
        UPDATE GPB_HCDM_NHASANXUAT
        SET TenNhaSanXuat = @TenNhaSanXuat,
            TrangThai = @TrangThai
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_SuaPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50),
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
	@MaNCC int,
    @GhiChu NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 
					FROM GPB_HC_PHIEUDEXUAT 
					WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50033, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
						SELECT * 
						FROM GPB_HC_PHIEUDEXUAT 
						WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phiếu đề xuất
        UPDATE GPB_HC_PHIEUDEXUAT
        SET 
			NguoiDeXuat			= @NguoiDeXuat,
            ThoiGianDeXuat		= @ThoiGianDeXuat,
            ThoiGianNhanHang	= @ThoiGianNhanHang,
            MoTa				= @MoTa,
            GhiChu				= @GhiChu
        WHERE 
			MaPhieuDeXuat		= @MaPhieuDeXuat;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhieuDeXuatCT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

   -- Stored Procedure: Sửa chi tiết phiếu đề xuất 
CREATE PROCEDURE [dbo].[USP_HC_SuaPhieuDeXuatCT] 
@MaPhieuDeXuat NVARCHAR(50),
@MaHangHoa NVARCHAR(50),
@SoLuong DECIMAL(18,2),
@SlgTon DECIMAL(18,2),
@DonGia int,
@ThanhTien float,
@NCC int,
@GhiChu NVARCHAR(500)
AS BEGIN 
	SET NOCOUNT ON; 
	BEGIN TRY 
		BEGIN TRANSACTION;
		-- Kiểm tra hợp lệ
		IF NOT EXISTS (SELECT 1 
						FROM GPB_HC_PHIEUDEXUAT 
						WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
			THROW 50020, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
		IF NOT EXISTS (SELECT 1 
						FROM GPB_HC_PHIEUDEXUAT_CT 
						WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa)
			THROW 50021, N'Chi tiết phiếu đề xuất không tồn tại.', 1;

		-- Lưu dữ liệu trước
		DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
			SELECT * 
			FROM GPB_HC_PHIEUDEXUAT_CT 
			WHERE 
				MaPhieuDeXuat = @MaPhieuDeXuat 
				AND MaHangHoa = @MaHangHoa 
			FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
		);

		-- Cập nhật chi tiết phiếu
		UPDATE GPB_HC_PHIEUDEXUAT_CT
		SET SoLuong = @SoLuong	,	
			SlgTon =  @SlgTon,
			DonGia = @DonGia ,
			ThanhTien = @ThanhTien ,
			GhiChuHH	= @GhiChu,
			NCC = @NCC 
		WHERE 
			MaPhieuDeXuat = @MaPhieuDeXuat 
			AND MaHangHoa = @MaHangHoa;

		-- Ghi audit log
		INSERT INTO GPB_HC_AUDITLOG (
			MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
		)
		VALUES (
			NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HC_PHIEUDEXUAT_CT', @DuLieuTruoc,
			(SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
			N'Sửa chi tiết phiếu đề xuất ' + @MaPhieuDeXuat + N' cho hàng hóa ' + @MaHangHoa
		);

		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION;
		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		THROW 50000, @ErrorMessage, 1;
	END CATCH;
END; 
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhuongThucTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Sửa phương thức thanh toán
CREATE PROCEDURE [dbo].[USP_HC_SuaPhuongThucTT]
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT)
            THROW 50014, N'Phương thức thanh toán không tồn tại.', 1;
        IF @TrangThai = 1 AND EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Cập nhật phương thức thanh toán
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TenPhuongThucTT = @TenPhuongThucTT,
            NganHang = @NganHang,
            TrangThai = @TrangThai
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Sửa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Sửa thông tin phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemChiTietPhieuDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: USP_HC_ThemChiTietPhieuDatHang
-- Mô tả: Thêm chi tiết phiếu đặt hàng vào bảng GPB_HC_DONDATHANG_CT và ghi log.
CREATE PROCEDURE [dbo].[USP_HC_ThemChiTietPhieuDatHang]
    @MaDonDatHang NVARCHAR(20),
    @MaHangHoa NVARCHAR(20),
    @MaPhieuDeXuat NVARCHAR(20),
    @SoLuong DECIMAL(18,2),
    @DonGia DECIMAL(18,2),
    @ThanhTien DECIMAL(18,2),
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    -- Lưu dữ liệu trước khi thêm
    DECLARE @DuLieuSau NVARCHAR(MAX) = CONCAT(
        'MaDonDatHang: ', @MaDonDatHang, 
        ', MaHangHoa: ', @MaHangHoa, 
        ', MaPhieuDeXuat: ', @MaPhieuDeXuat, 
        ', SoLuong: ', @SoLuong, 
        ', DonGia: ', @DonGia, 
        ', ThanhTien: ', @ThanhTien
    );

    -- Thêm chi tiết phiếu đặt hàng
    INSERT INTO GPB_HC_DONDATHANG_CT (
        MaDonDatHang, MaHangHoa, MaPhieuDeXuat, SoLuong, DonGia, ThanhTien, TienThanhToan
    )
    VALUES (
        @MaDonDatHang, @MaHangHoa, @MaPhieuDeXuat, @SoLuong, @DonGia, @ThanhTien, 0
    )

    -- Ghi log
    INSERT INTO GPB_HC_AUDITLOG (
        MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
    )
    VALUES (
        NEWID(), GETDATE(), @NguoiThucHien, 'Thêm chi tiết phiếu đặt hàng', 'GPB_HC_DONDATHANG_CT', NULL, @DuLieuSau, 
        'Thêm chi tiết phiếu đặt hàng ' + @MaDonDatHang + ' cho hàng hóa ' + @MaHangHoa
    )
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonDatHang_xxx]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để thêm đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_ThemDonDatHang_xxx]
    @MaDonDatHang NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @NgayDatHang DATETIME,
    @NgayGiaoHangDuKien DATETIME NULL,
    @NguoiTao NVARCHAR(50),
    @NguoiDuyet NVARCHAR(50) NULL,
    @NgayDuyet DATETIME NULL,
    @TrangThai INT,
    @TrangThaiThanhToan INT
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Thêm đơn đặt hàng vào bảng
    INSERT INTO GPB_HC_DONDATHANG (MaDonDatHang, MaNhaCungCap, NgayDatHang, NgayGiaoHangDuKien, NguoiTao, NguoiDuyet, NgayDuyet, TrangThai, TrangThaiThanhToan)
    VALUES (@MaDonDatHang, @MaNhaCungCap, @NgayDatHang, @NgayGiaoHangDuKien, @NguoiTao, @NguoiDuyet, @NgayDuyet, @TrangThai, @TrangThaiThanhToan);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonDatHangCT_xxx]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để thêm chi tiết đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_ThemDonDatHangCT_xxx]
    @MaDonDatHang NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @MaPhieuDeXuat NVARCHAR(50),
    @SoLuong DECIMAL,
    @DonGia DECIMAL,
    @ThanhTien DECIMAL,
    @TienThanhToan DECIMAL
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Thêm chi tiết đơn đặt hàng vào bảng
    INSERT INTO GPB_HC_DONDATHANG_CT (MaDonDatHang, MaHangHoa, MaPhieuDeXuat, SoLuong, DonGia, ThanhTien, TienThanhToan)
    VALUES (@MaDonDatHang, @MaHangHoa, @MaPhieuDeXuat, @SoLuong, @DonGia, @ThanhTien, @TienThanhToan);
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonViTinh]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm đơn vị tính
CREATE PROCEDURE [dbo].[USP_HC_ThemDonViTinh]
    @MaDonViTinh NVARCHAR(50),
    @TenDonViTinh NVARCHAR(100),
    @CapDonViTinh INT,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF @CapDonViTinh NOT IN (1, 2)
            THROW 50007, N'Cấp đơn vị tính không hợp lệ. Chỉ được là 1 hoặc 2.', 1;
        
        -- Thêm đơn vị tính
        INSERT INTO GPB_HCDM_DONVITINH (
            MaDonViTinh, TenDonViTinh, CapDonViTinh, TrangThai, MoTa
        )
        VALUES (
            @MaDonViTinh, @TenDonViTinh, @CapDonViTinh, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_DONVITINH', NULL,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),N'Thêm mới đơn vị tính ' + @TenDonViTinh
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Thêm hàng hóa
CREATE PROCEDURE [dbo].[USP_HC_ThemHangHoa]
    @MaHangHoa NVARCHAR(50),
    @TenHangHoa NVARCHAR(255),
    @TenKhac NVARCHAR(255) = NULL,
    @MaDonViTinh NVARCHAR(50),
    @MaDonViTinhNhoNhat NVARCHAR(50) = NULL,
    @PhanLoaiHangHoa INT,
    @MaNhaSanXuat NVARCHAR(50),
    @MaNhaCungCap NVARCHAR(50),
    @ViTriLuuKho NVARCHAR(100) = NULL,
    @TrangThai INT = 0,
    @MoTa NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
            THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
            THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
            THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
            THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
        -- Thêm hàng hóa
        INSERT INTO GPB_HCDM_HANGHOA (
            MaHangHoa, TenHangHoa, TenKhac, MaDonViTinh, MaDonViTinhNhoNhat,
            PhanLoaiHangHoa, MaNhaSanXuat, MaNhaCungCap, ViTriLuuKho, TrangThai, MoTa
        )
        VALUES (
            @MaHangHoa, @TenHangHoa, @TenKhac, @MaDonViTinh, @MaDonViTinhNhoNhat,
            @PhanLoaiHangHoa, @MaNhaSanXuat, @MaNhaCungCap, @ViTriLuuKho, @TrangThai, @MoTa
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_HANGHOA', NULL,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới hàng hóa ' + @TenHangHoa
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemNhaCungCap]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm nhà cung cấp
CREATE PROCEDURE [dbo].[USP_HC_ThemNhaCungCap]
    @MaNhaCungCap NVARCHAR(50),
    @TenNhaCungCap NVARCHAR(255),
    @DiaChi NVARCHAR(500) = NULL,
    @SoDienThoai NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaSoThue NVARCHAR(50) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate required input
    IF @TenNhaCungCap IS NULL OR LTRIM(RTRIM(@TenNhaCungCap)) = ''
    BEGIN
        THROW 50001, N'TenNhaCungCap is required.', 1;
    END

    BEGIN TRY
        -- Use SERIALIZABLE isolation to prevent race when generating sequential code
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        -- Generate MaNhaCungCap if not provided or empty
        IF @MaNhaCungCap IS NULL OR LTRIM(RTRIM(@MaNhaCungCap)) = ''
        BEGIN
            DECLARE @MaxSeq INT;
            SELECT @MaxSeq = MAX(TRY_CONVERT(INT, RIGHT(MaNhaCungCap, 4)))
            FROM dbo.GPB_HCDM_NHACUNGCAP
            WHERE MaNhaCungCap LIKE 'NCC[0-9][0-9][0-9][0-9]';

            SET @MaxSeq = ISNULL(@MaxSeq, 0);
            SET @MaNhaCungCap = N'NCC' + RIGHT(N'0000' + CAST(@MaxSeq + 1 AS NVARCHAR(4)), 4);
        END

        -- Ensure MaNhaCungCap is unique
        IF EXISTS (SELECT 1 FROM dbo.GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap)
        BEGIN
            THROW 50002, N'MaNhaCungCap already exists.', 1;
        END

        -- Insert supplier (explicit schema and columns)
        INSERT INTO dbo.GPB_HCDM_NHACUNGCAP (
            MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
        )
        VALUES (
            @MaNhaCungCap, @TenNhaCungCap, @DiaChi, @SoDienThoai, @Email, @MaSoThue, @TrangThai
        );

        -- Insert audit log with explicit JSON column list and proper conversions
        INSERT INTO dbo.GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            CONVERT(NVARCHAR(36), NEWID()), -- MaAuditLog
            GETDATE(),                       -- ThoiGianThucHien
            SYSTEM_USER,                     -- NguoiThucHien
            N'Thêm',                         -- HanhDong
            N'GPB_HCDM_NHACUNGCAP',          -- Bang
            NULL,                            -- DuLieuTruoc
            (SELECT MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai, Email, MaSoThue, TrangThai
             FROM dbo.GPB_HCDM_NHACUNGCAP
             WHERE MaNhaCungCap = @MaNhaCungCap
             FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà cung cấp ' + @TenNhaCungCap
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        -- Rethrow original error
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemNhaSanXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm nhà sản xuất
CREATE PROCEDURE [dbo].[USP_HC_ThemNhaSanXuat]
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm nhà sản xuất
        INSERT INTO GPB_HCDM_NHASANXUAT (
            MaNhaSanXuat, TenNhaSanXuat, TrangThai
        )
        VALUES (
            @MaNhaSanXuat, @TenNhaSanXuat, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_NHASANXUAT', NULL,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới nhà sản xuất ' + @TenNhaSanXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: USP_HC_ThemPhieuDatHang
-- Mô tả: Thêm một phiếu đặt hàng mới vào bảng GPB_HC_DONDATHANG.
CREATE PROCEDURE [dbo].[USP_HC_ThemPhieuDatHang]
    @MaDonDatHang NVARCHAR(20),
    @MaNhaCungCap NVARCHAR(20),
    @NgayDatHang DATETIME,
    @NgayGiaoHangDuKien DATETIME,
    @NguoiTao NVARCHAR(50),
	@MoTa NVARCHAR(255) = NULL,
	@GhiChu NVARCHAR(255) = NULL,
    @TrangThai INT
AS
BEGIN
    INSERT INTO GPB_HC_DONDATHANG 
	(
        MaDonDatHang, 
		MaNhaCungCap, 
		NgayDatHang, 
		NgayGiaoHangDuKien, 
		MoTa,
		GhiChu,
		NguoiTao, 
		TrangThai, 
		TrangThaiThanhToan
    )
    VALUES (
        @MaDonDatHang, 
		@MaNhaCungCap,
		@NgayDatHang, 
		@NgayGiaoHangDuKien, 
		@MoTa,
		@GhiChu,
		@NguoiTao, 
		@TrangThai, 
		0
    )
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_ThemPhieuDeXuat]
    @NguoiDeXuat NVARCHAR(50),
    @ThoiGianDeXuat DATE,
    @ThoiGianNhanHang DATE = NULL,
    @MoTa NVARCHAR(500) = NULL,
    @GhiChu NVARCHAR(500) = NULL,
    @MaPhieuDeXuat NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        -- Sinh mã phiếu đề xuất tự động
        DECLARE @NgayTao NVARCHAR(6);
        DECLARE @SoThuTu INT;
        DECLARE @SoThuTuStr NVARCHAR(3);
        -- Lấy ngày tháng năm hiện tại dạng YYMMDD
        SET @NgayTao = RIGHT(CONVERT(NVARCHAR(4), YEAR(GETDATE())), 2) +
                       RIGHT('0' + CONVERT(NVARCHAR(2), MONTH(GETDATE())), 2) +
                       RIGHT('0' + CONVERT(NVARCHAR(2), DAY(GETDATE())), 2);
        -- Lấy số thứ tự lớn nhất trong ngày
        SELECT @SoThuTu = ISNULL(MAX(CAST(RIGHT(MaPhieuDeXuat, 3) AS INT)), 0) + 1
        FROM GPB_HC_PHIEUDEXUAT
        WHERE MaPhieuDeXuat LIKE 'PR-' + @NgayTao + '-%';
        -- Format số thứ tự thành chuỗi 3 chữ số
        SET @SoThuTuStr = RIGHT('000' + CAST(@SoThuTu AS NVARCHAR(3)), 3);
        -- Tạo mã phiếu đề xuất
        SET @MaPhieuDeXuat = 'PR-' + @NgayTao + '-' + @SoThuTuStr;
        -- Thêm phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT (
            MaPhieuDeXuat, NguoiDeXuat, ThoiGianDeXuat, ThoiGianNhanHang, MoTa, GhiChu
        )
        VALUES (
            @MaPhieuDeXuat, @NguoiDeXuat, @ThoiGianDeXuat, @ThoiGianNhanHang, @MoTa, @GhiChu
        );
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phiếu đề xuất mua hàng ' + @MaPhieuDeXuat
        );
        COMMIT TRANSACTION;
        -- Trả về mã phiếu vừa tạo
        SELECT @MaPhieuDeXuat AS MaPhieuDeXuat;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDeXuatCT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm chi tiết phiếu đề xuất
CREATE PROCEDURE [dbo].[USP_HC_ThemPhieuDeXuatCT]
    @MaPhieuDeXuat NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuong DECIMAL(18,2),
	@SlgTon DECIMAL(18,2),
	@DonGia int,
	@ThanhTien float,
	@NCC int
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra phiếu đề xuất tồn tại và ở trạng thái khởi tạo
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50002, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;
        
        -- Kiểm tra hàng hóa tồn tại
        IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa AND TrangThai = 0)
            THROW 50003, N'Hàng hóa không tồn tại hoặc không ở trạng thái sử dụng.', 1;
        
        -- Thêm chi tiết phiếu đề xuất
        INSERT INTO GPB_HC_PHIEUDEXUAT_CT (
            MaPhieuDeXuat, MaHangHoa, SoLuong, SlgTon, DonGia, ThanhTien, NCC
        )
        VALUES (
            @MaPhieuDeXuat, @MaHangHoa, @SoLuong, @SlgTon, @DonGia, @ThanhTien, @NCC
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HC_PHIEUDEXUAT_CT', NULL,
            (SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm chi tiết phiếu đề xuất ' + @MaPhieuDeXuat
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhuongThucTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Thêm phương thức thanh toán
CREATE PROCEDURE [dbo].[USP_HC_ThemPhuongThucTT]
    @MaPhuongThucTT NVARCHAR(50),
    @TenPhuongThucTT NVARCHAR(100),
    @NganHang NVARCHAR(255) = NULL,
    @TrangThai INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Thêm phương thức thanh toán
        INSERT INTO GPB_HCDM_PHUONGTHUCTT (
            MaPhuongThucTT, TenPhuongThucTT, NganHang, TrangThai
        )
        VALUES (
            @MaPhuongThucTT, @TenPhuongThucTT, @NganHang, @TrangThai
        );
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Thêm', N'GPB_HCDM_PHUONGTHUCTT', NULL,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Thêm mới phương thức thanh toán ' + @TenPhuongThucTT
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TimKiemPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure để tìm kiếm phiếu đề xuất theo khoảng thời gian
CREATE PROCEDURE [dbo].[USP_HC_TimKiemPhieuDeXuat]
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách phiếu đề xuất trong khoảng thời gian
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai,
		MaNCC,
		NguoiChuyen,
		ThoiGianChuyen,
		NguoiDuyet,
		ThoiGianDuyet,		
		0 as Chon
    FROM GPB_HC_PHIEUDEXUAT
    WHERE 
		ThoiGianDeXuat >= @TuNgay 
		AND ThoiGianDeXuat <= @DenNgay
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TimKiemPhieuDeXuatTheoTrangThai]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- Stored Procedure để tìm kiếm phiếu đề xuất theo khoảng thời gian và trạng thái
CREATE PROCEDURE [dbo].[USP_HC_TimKiemPhieuDeXuatTheoTrangThai]
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @TrangThai INT
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Truy vấn danh sách phiếu đề xuất trong khoảng thời gian và trạng thái
    SELECT 
        MaPhieuDeXuat,
        NguoiDeXuat,
        ThoiGianDeXuat,
        ThoiGianNhanHang,
        MoTa,
        GhiChu,
        TrangThai
    FROM 
		GPB_HC_PHIEUDEXUAT
    WHERE 
	ThoiGianDeXuat BETWEEN @TuNgay AND @DenNgay 
	AND TrangThai = @TrangThai;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_CanhBaoHetHan]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_TonKho_CanhBaoHetHan]
    @MaKho NVARCHAR(50) = NULL,
    @SoNgay INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NgayCanhBao VARCHAR(8);
    SET @NgayCanhBao = CONVERT(
        VARCHAR(8),
        DATEADD(DAY, @SoNgay, GETDATE()),
        112
    );

    SELECT 
        tk.MaKho,
        tk.MaHangHoa,
        tk.MaPhieuNhapKho,
        tk.LoHang,
        tk.NgayHetHan,
        tk.NgayNhap,
        tk.SoLuongTon,
        hh.TenHangHoa,
        DATEDIFF(
            DAY,
            GETDATE(),
            CONVERT(DATE, tk.NgayHetHan, 112)
        ) AS SoNgayConLai
    FROM GPB_HC_TONKHO tk
    INNER JOIN GPB_HCDM_HANGHOA hh
        ON tk.MaHangHoa = hh.MaHangHoa
    WHERE tk.TrangThai = 1
      AND tk.SoLuongTon > 0
      AND tk.NgayHetHan IS NOT NULL
      AND tk.NgayHetHan <= @NgayCanhBao
      AND (@MaKho IS NULL OR tk.MaKho = @MaKho)
    ORDER BY tk.NgayHetHan;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetByKho]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_TonKho_GetByKho]
    @MaKho NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        tk.MaKho,
        tk.MaHangHoa,
        tk.MaPhieuNhapKho,
        tk.LoHang,
        tk.NgayHetHan,
        tk.NgayNhap,
        tk.SoLuongNhap,
        tk.SoLuongTon,
        tk.TrangThai,
        hh.TenHangHoa
    FROM GPB_HC_TONKHO tk
    INNER JOIN GPB_HCDM_HANGHOA hh
        ON tk.MaHangHoa = hh.MaHangHoa
    WHERE tk.MaKho = @MaKho
      AND tk.SoLuongTon > 0
      AND tk.TrangThai = 1
    ORDER BY hh.TenHangHoa, tk.NgayHetHan;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetTongTon]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_TonKho_GetTongTon]
    @MaKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SUM(SoLuongTon) AS TongTon
    FROM GPB_HC_TONKHO
    WHERE MaKho = @MaKho
      AND MaHangHoa = @MaHangHoa
      AND SoLuongTon > 0
      AND TrangThai = 1;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_Upsert]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_TonKho_Upsert]
@MaKho NVARCHAR(50),
@MaHangHoa NVARCHAR(50),
@MaPhieuNhapKho NVARCHAR(50),
@LoHang NVARCHAR(50) = '',
@NgayHetHan VARCHAR(8) = NULL,
@NgayNhap VARCHAR(8),
@SoLuongNhap DECIMAL(18,4)
AS
BEGIN
    SET NOCOUNT ON;

    SET @LoHang = ISNULL(@LoHang, '');

    UPDATE GPB_HC_TONKHO WITH (UPDLOCK)
    SET 
        SoLuongNhap = SoLuongNhap + @SoLuongNhap,
        SoLuongTon  = SoLuongTon  + @SoLuongNhap,
        TrangThai   = 1,
        MDate       = GETDATE()
    WHERE MaKho = @MaKho
        AND MaHangHoa = @MaHangHoa
        AND MaPhieuNhapKho = @MaPhieuNhapKho
        AND LoHang = @LoHang;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO GPB_HC_TONKHO (
            MaKho, MaHangHoa, MaPhieuNhapKho, LoHang,
            NgayHetHan, NgayNhap, SoLuongNhap, SoLuongTon, TrangThai
        )
        VALUES (
            @MaKho, @MaHangHoa, @MaPhieuNhapKho, @LoHang,
            @NgayHetHan, @NgayNhap, @SoLuongNhap, @SoLuongNhap, 1
        );
    END
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_XUATKHO_FEFO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_TonKho_XUATKHO_FEFO]
(
    @MaKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @SoLuongXuat DECIMAL(18,4)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @SoLuongCanXuat DECIMAL(18,4) = @SoLuongXuat;
        DECLARE @MaPhieuNhapKho NVARCHAR(50);
        DECLARE @LoHang NVARCHAR(50);
        DECLARE @SoLuongTon DECIMAL(18,4);

        DECLARE curTonKho CURSOR LOCAL FAST_FORWARD FOR
        SELECT MaPhieuNhapKho, LoHang, SoLuongTon
        FROM GPB_HC_TONKHO
        WHERE MaKho = @MaKho
          AND MaHangHoa = @MaHangHoa
          AND SoLuongTon > 0
          AND TrangThai = 1
        ORDER BY NgayHetHan, NgayNhap;

        OPEN curTonKho;
        FETCH NEXT FROM curTonKho INTO @MaPhieuNhapKho, @LoHang, @SoLuongTon;

        WHILE @@FETCH_STATUS = 0 AND @SoLuongCanXuat > 0
        BEGIN
            DECLARE @Xuat DECIMAL(18,4);

            SET @Xuat = CASE 
                            WHEN @SoLuongTon >= @SoLuongCanXuat 
                            THEN @SoLuongCanXuat 
                            ELSE @SoLuongTon 
                        END;

            UPDATE GPB_HC_TONKHO
            SET 
                SoLuongTon = SoLuongTon - @Xuat,
                TrangThai = CASE 
                                WHEN SoLuongTon - @Xuat <= 0 THEN 0 
                                ELSE 1 
                            END,
                MDate = GETDATE()
            WHERE MaKho = @MaKho
              AND MaHangHoa = @MaHangHoa
              AND MaPhieuNhapKho = @MaPhieuNhapKho
              AND LoHang = @LoHang;

            SET @SoLuongCanXuat = @SoLuongCanXuat - @Xuat;

            FETCH NEXT FROM curTonKho INTO @MaPhieuNhapKho, @LoHang, @SoLuongTon;
        END

        CLOSE curTonKho;
        DEALLOCATE curTonKho;

        IF @SoLuongCanXuat > 0
            THROW 50001, N'Số lượng tồn không đủ để xuất kho.', 1;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_XUATKHO_THEOLO]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[USP_HC_TonKho_XUATKHO_THEOLO]
(
    @MaKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @LoHang NVARCHAR(50),
    @SoLuongXuat DECIMAL(18,4)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @SoLuongTon DECIMAL(18,4);

        SELECT @SoLuongTon = SoLuongTon
        FROM GPB_HC_TONKHO
        WHERE MaKho = @MaKho
          AND MaHangHoa = @MaHangHoa
          AND LoHang = @LoHang
          AND TrangThai = 1;

        IF @SoLuongTon IS NULL
            THROW 50001, N'Không tìm thấy lô hàng trong kho.', 1;

        IF @SoLuongTon < @SoLuongXuat
            THROW 50002, N'Số lượng tồn của lô không đủ để xuất.', 1;

        UPDATE GPB_HC_TONKHO
        SET 
            SoLuongTon = SoLuongTon - @SoLuongXuat,
            TrangThai = CASE 
                            WHEN SoLuongTon - @SoLuongXuat <= 0 THEN 0 
                            ELSE 1 
                        END,
            MDate = GETDATE()
        WHERE MaKho = @MaKho
          AND MaHangHoa = @MaHangHoa
          AND LoHang = @LoHang;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TuChoiDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để từ chối đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_TuChoiDonDatHang]
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Cập nhật trạng thái từ chối đơn đặt hàng
    UPDATE GPB_HC_DONDATHANG
    SET TrangThai = 2
    WHERE MaDonDatHang = @MaDonDatHang;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để xóa đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_XoaDonDatHang]
    @MaDonDatHang NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Ghi log audit trước khi xóa
    DECLARE @DuLieuTruoc NVARCHAR(MAX);
    SELECT @DuLieuTruoc = (SELECT * FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang FOR XML AUTO);
    INSERT INTO GPB_HC_AUDITLOG (DuLieuTruoc) VALUES (@DuLieuTruoc);
    
    -- Xóa chi tiết đơn đặt hàng
    DELETE FROM GPB_HC_DONDATHANG_CT WHERE MaDonDatHang = @MaDonDatHang;
    -- Xóa đơn đặt hàng master
    DELETE FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonDatHangCT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure để xóa chi tiết đơn đặt hàng
CREATE PROCEDURE [dbo].[USP_HC_XoaDonDatHangCT]
    @MaDonDatHang NVARCHAR(50),
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    -- Thiết lập không đếm số hàng bị ảnh hưởng
    SET NOCOUNT ON;
    -- Xóa chi tiết đơn đặt hàng dựa trên mã đơn và mã hàng
    DELETE FROM GPB_HC_DONDATHANG_CT
    WHERE MaDonDatHang = @MaDonDatHang AND MaHangHoa = @MaHangHoa;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonViTinh]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Xóa đơn vị tính (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE [dbo].[USP_HC_XoaDonViTinh]
    @MaDonViTinh NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra đơn vị tính có được sử dụng trong kho hoặc danh mục hàng hóa
        IF EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh OR MaDonViTinhNhoNhat = @MaDonViTinh)
            OR EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa IN (SELECT MaHangHoa FROM GPB_HCDM_HANGHOA WHERE MaDonViTinh = @MaDonViTinh))
            THROW 50009, N'Không thể xóa đơn vị tính đang được sử dụng trong kho hoặc danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_DONVITINH
        SET TrangThai = 1
        WHERE MaDonViTinh = @MaDonViTinh;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_DONVITINH', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái đơn vị tính ' + @MaDonViTinh + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaHangHoa]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Xóa hàng hóa (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE [dbo].[USP_HC_XoaHangHoa]
    @MaHangHoa NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hàng hóa có tồn tại trong kho hoặc phiếu đề xuất
        IF EXISTS (SELECT 1 FROM GPB_HC_TONKHO WHERE MaHangHoa = @MaHangHoa AND SoLuongTon > 0)
            OR EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaHangHoa = @MaHangHoa)
            THROW 50006, N'Không thể xóa hàng hóa đang có trong kho hoặc phiếu đề xuất. Chuyển trạng thái sang ngừng sử dụng.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_HANGHOA
        SET TrangThai = 1
        WHERE MaHangHoa = @MaHangHoa;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_HANGHOA', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái hàng hóa ' + @MaHangHoa + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaNhaCungCap]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Xóa nhà cung cấp (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE [dbo].[USP_HC_XoaNhaCungCap]
    @MaNhaCungCap NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_DONDATHANG 
            WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai NOT IN (4, 5) AND TrangThaiThanhToan != 2
        )
            THROW 50011, N'Không thể ngừng sử dụng nhà cung cấp có đơn hàng chưa hoàn thành hoặc chưa thanh toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHACUNGCAP
        SET TrangThai = 1
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà cung cấp ' + @MaNhaCungCap + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaNhaSanXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Xóa nhà sản xuất (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE [dbo].[USP_HC_XoaNhaSanXuat]
    @MaNhaSanXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0
        )
            THROW 50013, N'Không thể ngừng sử dụng nhà sản xuất đang được sử dụng trong danh mục hàng hóa.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_NHASANXUAT
        SET TrangThai = 1
        WHERE MaNhaSanXuat = @MaNhaSanXuat;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHASANXUAT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái nhà sản xuất ' + @MaNhaSanXuat + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDatHang]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: USP_HC_XoaPhieuDatHang
-- Mô tả: Xóa phiếu đặt hàng và chi tiết phiếu trong bảng GPB_HC_DONDATHANG và GPB_HC_DONDATHANG_CT.
-- Tham số:
--   @MaDonDatHang: Mã phiếu đặt hàng (NVARCHAR(50)).
--   @NguoiThucHien: Người thực hiện xóa (NVARCHAR(50)).
-- Logic:
--   Kiểm tra phiếu tồn tại và ở trạng thái Khởi tạo (TrangThai = 0).
--   Lưu dữ liệu trước khi xóa vào audit log.
--   Xóa chi tiết phiếu trước, sau đó xóa phiếu master.
--   Ghi audit log với dữ liệu sau khi xóa.
CREATE PROCEDURE [dbo].[USP_HC_XoaPhieuDatHang]
    @MaDonDatHang NVARCHAR(50),
    @NguoiThucHien NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
            IF NOT EXISTS (
            SELECT 1
            FROM dbo.GPB_HC_DONDATHANG
            WHERE MaDonDatHang = @MaDonDatHang
              AND TrangThai = 0
        )
            THROW 50030, N'Phiếu đặt hàng không tồn tại hoặc không ở trạng thái khởi tạo.', 1;

        -- Lấy mã phiếu đề xuất liên quan trước khi xóa
        DECLARE @MaPhieuDeXuat NVARCHAR(50);

        SELECT TOP (1)
            @MaPhieuDeXuat = MaPhieuDeXuat
        FROM dbo.GPB_HC_DONDATHANG_CT
        WHERE MaDonDatHang = @MaDonDatHang;

        -- Lưu dữ liệu trước khi xóa (phiếu master)
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT *
            FROM dbo.GPB_HC_DONDATHANG
            WHERE MaDonDatHang = @MaDonDatHang
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Lưu dữ liệu chi tiết phiếu trước khi xóa
        DECLARE @DuLieuChiTietTruoc NVARCHAR(MAX) = (
            SELECT *
            FROM dbo.GPB_HC_DONDATHANG_CT
            WHERE MaDonDatHang = @MaDonDatHang
            FOR JSON PATH
        );

        -- Xóa chi tiết phiếu
        DELETE FROM dbo.GPB_HC_DONDATHANG_CT
        WHERE MaDonDatHang = @MaDonDatHang;

        -- Xóa phiếu master
        DELETE FROM dbo.GPB_HC_DONDATHANG
        WHERE MaDonDatHang = @MaDonDatHang;

        -- Cập nhật trạng thái phiếu đề xuất về 2 sau khi xóa phiếu đặt hàng
        IF @MaPhieuDeXuat IS NOT NULL
        BEGIN
            UPDATE dbo.GPB_HC_PHIEUDEXUAT
            SET TrangThai = 2
            WHERE MaPhieuDeXuat = @MaPhieuDeXuat;
        END

        -- Ghi audit log
        INSERT INTO dbo.GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), @NguoiThucHien, N'Xóa', N'GPB_HC_DONDATHANG',
            @DuLieuTruoc, NULL, N'Xóa phiếu đặt hàng ' + @MaDonDatHang
        );

        -- Ghi audit log cho chi tiết phiếu
        IF @DuLieuChiTietTruoc IS NOT NULL
        BEGIN
            INSERT INTO dbo.GPB_HC_AUDITLOG (
                MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
            )
            VALUES (
                NEWID(), GETDATE(), @NguoiThucHien, N'Xóa', N'GPB_HC_DONDATHANG_CT',
                @DuLieuChiTietTruoc, NULL, N'Xóa chi tiết phiếu đặt hàng ' + @MaDonDatHang
            );
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDeXuat]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_XoaPhieuDeXuat]
    @MaPhieuDeXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra hợp lệ
        IF NOT EXISTS (SELECT 1 FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat AND TrangThai = 0)
            THROW 50034, N'Phiếu đề xuất không tồn tại hoặc không ở trạng thái khởi tạo.', 1;

        -- Lưu dữ liệu master trước khi xóa
        DECLARE @DuLieuTruoc_Master NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );

        -- Lưu dữ liệu detail trước khi xóa
        DECLARE @DuLieuTruoc_Detail NVARCHAR(MAX) = (
            SELECT * FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat FOR JSON PATH
        );

        -- Xóa chi tiết phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT_CT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Xóa master phiếu
        DELETE FROM GPB_HC_PHIEUDEXUAT WHERE MaPhieuDeXuat = @MaPhieuDeXuat;

        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HC_PHIEUDEXUAT',
            JSON_QUERY('{"Master":' + ISNULL(@DuLieuTruoc_Master, '{}') + ',"Detail":' + ISNULL(@DuLieuTruoc_Detail, '[]') + '}'),
            NULL,
            N'Xóa hoàn toàn phiếu đề xuất ' + @MaPhieuDeXuat + N' và chi tiết liên quan'
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDeXuatCT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_XoaPhieuDeXuatCT]
    @MaPhieuDeXuat VARCHAR(20),
    @MaHangHoa VARCHAR(20)
AS
BEGIN
    DELETE FROM GPB_HC_PHIEUDEXUAT_CT
    WHERE MaPhieuDeXuat = @MaPhieuDeXuat
    AND MaHangHoa = @MaHangHoa;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhuongThucTT]    Script Date: 03/28/2026 09:50:39 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure: Xóa phương thức thanh toán (chuyển trạng thái ngừng sử dụng)
CREATE PROCEDURE [dbo].[USP_HC_XoaPhuongThucTT]
    @MaPhuongThucTT NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra hợp lệ
        IF EXISTS (
            SELECT 1 FROM GPB_HC_BOOK_THANHTOAN WHERE MaPhuongThucTT = @MaPhuongThucTT AND TrangThai != 2
        )
            THROW 50015, N'Không thể ngừng sử dụng phương thức thanh toán đang được sử dụng trong book toán.', 1;
        
        -- Lưu dữ liệu trước
        DECLARE @DuLieuTruoc NVARCHAR(MAX) = (
            SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        );
        
        -- Chuyển trạng thái sang ngừng sử dụng
        UPDATE GPB_HCDM_PHUONGTHUCTT
        SET TrangThai = 1
        WHERE MaPhuongThucTT = @MaPhuongThucTT;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_PHUONGTHUCTT', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_PHUONGTHUCTT WHERE MaPhuongThucTT = @MaPhuongThucTT FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Chuyển trạng thái phương thức thanh toán ' + @MaPhuongThucTT + N' sang ngừng sử dụng'
        );
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH;
END;

GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: khởi tạo, 1: chuyển duyệt, 2: duyệt mua, 3: đặt hàng , 4: Đã mua hàng, 5: Từ chối' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_DONDATHANG', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: chưa thanh toán, 1: đang làm đề nghị thanh toán, 2: đã thanh toán' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_DONDATHANG', @level2type=N'COLUMN',@level2name=N'TrangThaiThanhToan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: khởi tạo, 1: nhập kho' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_PHIEUNHAPKHO', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N' -- 1=Còn, 0=Hết, 2=Hết hạn' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_TONKHO', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
