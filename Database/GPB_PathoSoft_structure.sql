USE [GPB_PathoSoft]
GO
/****** Object:  UserDefinedTableType [dbo].[GPB_DSYEUCAUDVU_ImportType]    Script Date: 08/25/2026 08:01:10 AM ******/
CREATE TYPE [dbo].[GPB_DSYEUCAUDVU_ImportType] AS TABLE(
	[RowNo] [int] NOT NULL,
	[SourceRowNumber] [int] NOT NULL,
	[HoTenBenhNhan] [nvarchar](255) NULL,
	[NamSinh] [smallint] NULL,
	[GioiTinh] [bit] NULL,
	[Para] [nvarchar](50) NULL,
	[MaBenhNhan] [varchar](50) NULL,
	[SoPhieu] [varchar](50) NULL,
	[MaVaoVien] [varchar](50) NULL,
	[DiaChi] [nvarchar](500) NULL,
	[DienThoai] [varchar](20) NULL,
	[CCCD] [varchar](20) NULL,
	[DonViGuiMau] [nvarchar](255) NULL,
	[BacSiChiDinh] [nvarchar](255) NULL,
	[ChiDinh] [nvarchar](500) NULL,
	[ChanDoanLamSang] [nvarchar](1000) NULL,
	[SoLuongMau] [int] NULL,
	[MieuTaBenhPham] [nvarchar](1000) NULL,
	[NgayLayMau] [date] NULL,
	[NgayGuiMau] [date] NULL,
	[NgayNhanMau] [date] NULL,
	[GhiChu] [nvarchar](1000) NULL,
	[TrangThai] [int] NULL,
	PRIMARY KEY CLUSTERED 
(
	[RowNo] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO
/****** Object:  UserDefinedTableType [dbo].[GPB_TECH_MoTaDaiThe_BlockTVP]    Script Date: 08/25/2026 08:01:10 AM ******/
CREATE TYPE [dbo].[GPB_TECH_MoTaDaiThe_BlockTVP] AS TABLE(
	[MaBlock] [nvarchar](50) NOT NULL,
	[TenBlock] [nvarchar](250) NULL,
	[ViTriLayMau] [nvarchar](500) NULL,
	[MoTaBlock] [nvarchar](max) NULL,
	[KichThuoc] [nvarchar](250) NULL,
	[SoLuongManhMo] [int] NULL,
	[SoLuongBlock] [int] NULL,
	[SoLuongLam] [int] NULL,
	[ThuTu] [int] NOT NULL
)
GO
/****** Object:  UserDefinedTableType [dbo].[GPB_TECH_MoTaDaiThe_HinhAnhTVP]    Script Date: 08/25/2026 08:01:10 AM ******/
CREATE TYPE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnhTVP] AS TABLE(
	[HinhAnhID] [bigint] NULL,
	[LoaiHinh] [nvarchar](50) NULL,
	[TenFile] [nvarchar](255) NULL,
	[DuongDanFile] [nvarchar](1000) NULL,
	[MoTa] [nvarchar](500) NULL,
	[ThuTu] [int] NULL
)
GO
/****** Object:  UserDefinedTableType [dbo].[TVP_HC_PHIEUNHAPKHO_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
CREATE TYPE [dbo].[TVP_HC_PHIEUNHAPKHO_CT] AS TABLE(
	[MaHangHoa] [nvarchar](50) NULL,
	[SoLuongNhap] [decimal](18, 4) NULL,
	[LoHang] [nvarchar](50) NULL,
	[NgayHetHan] [nvarchar](10) NULL,
	[DonGiaTruocThue] [decimal](18, 2) NULL,
	[ThueSuat] [decimal](5, 2) NULL,
	[TienThue] [decimal](18, 2) NULL,
	[ThanhTienTruocThue] [decimal](18, 2) NULL,
	[ThanhTienSauThue] [decimal](18, 2) NULL
)
GO
/****** Object:  UserDefinedTableType [dbo].[TVP_HC_PHIEUXUATKHO_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
CREATE TYPE [dbo].[TVP_HC_PHIEUXUATKHO_CT] AS TABLE(
	[MaHangHoa] [nvarchar](30) NOT NULL,
	[MaPhieuNhapKho] [nvarchar](30) NULL,
	[LoHang] [nvarchar](50) NULL,
	[NgayHetHan] [date] NULL,
	[SoLuongXuat] [decimal](18, 3) NOT NULL,
	[DonGia] [decimal](18, 2) NULL
)
GO
/****** Object:  Table [dbo].[GPB_KQBENHPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_KQBENHPAP](
	[SoTieuBan] [varchar](20) NOT NULL,
	[SoPhieu] [varchar](20) NOT NULL,
	[SoHS] [varchar](20) NOT NULL,
	[KetLuan] [nvarchar](2500) NOT NULL,
	[BSTH] [varchar](50) NOT NULL,
	[KTV] [varchar](50) NOT NULL,
	[LoaiBenhPham] [smallint] NOT NULL,
	[Host] [varchar](100) NOT NULL,
	[UserName] [varchar](100) NOT NULL,
	[cDate] [datetime] NOT NULL,
	[pDate] [datetime] NOT NULL,
	[HostUpdate] [varchar](100) NULL,
	[UserNameUpdate] [varchar](100) NULL,
	[cDateUpdate] [datetime] NULL,
	[GhiChu] [nvarchar](2500) NULL,
	[isPhatHanh] [int] NULL,
	[IDDoiTac] [int] NULL,
	[KetLuan_ENG] [nvarchar](2500) NULL,
	[KetLuanRtf] [nvarchar](max) NULL,
	[KetLuan_ENGRtf] [nvarchar](max) NULL,
 CONSTRAINT [PK_GPB_KQBENHPAP] PRIMARY KEY CLUSTERED 
(
	[SoTieuBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[View_1]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[View_1]
AS
SELECT        SoTieuBan, SoPhieu, SoHS, KetLuan, BSTH, KTV, LoaiBenhPham, Host, UserName, cDate, pDate, HostUpdate, UserNameUpdate, cDateUpdate, GhiChu, isPhatHanh
FROM            dbo.GPB_KQBENHPAP
WHERE        (SoTieuBan = 'P20-00202')

GO
/****** Object:  Table [dbo].[GPB_PQ_User]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_User](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[LoginName] [nvarchar](100) NOT NULL,
	[UserName] [nvarchar](100) NOT NULL,
	[FullName] [nvarchar](255) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
	[Passwork] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_UserActionPermission]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_UserActionPermission](
	[UserActionPermissionID] [bigint] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[FunctionActionID] [bigint] NOT NULL,
	[IsAllowed] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserActionPermissionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_Action]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_Action](
	[ActionID] [int] IDENTITY(1,1) NOT NULL,
	[ActionCode] [nvarchar](100) NOT NULL,
	[ActionName] [nvarchar](255) NOT NULL,
	[ActionType] [nvarchar](50) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[ActionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_BangGiaDVu]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_BangGiaDVu](
	[IDGia] [int] IDENTITY(1000,1) NOT NULL,
	[DVuCode] [varchar](100) NOT NULL,
	[IDDoiTac] [int] NOT NULL,
	[GiaDVu] [int] NULL,
	[BatDau] [datetime] NOT NULL,
	[KetThuc] [datetime] NULL,
	[ApDung] [smallint] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](500) NULL,
	[CDateDel] [datetime] NULL,
	[CHostDel] [varchar](500) NULL,
	[CDateUpd] [datetime] NULL,
	[CHostUpd] [varchar](500) NULL,
 CONSTRAINT [PK_GPB_BangGiaDVu] PRIMARY KEY CLUSTERED 
(
	[IDGia] ASC,
	[DVuCode] ASC,
	[IDDoiTac] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_BENHPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_BENHPAP](
	[IDBenh] [smallint] IDENTITY(1,1) NOT NULL,
	[IDNhomBenh] [smallint] NOT NULL,
	[TenBenh] [nvarchar](150) NOT NULL,
	[Stop] [bit] NOT NULL,
	[sapxep] [int] NULL,
 CONSTRAINT [PK_GPB_BENHPAP] PRIMARY KEY CLUSTERED 
(
	[IDBenh] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_BIENLAI_XETNGHIEM]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_BIENLAI_XETNGHIEM](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[SoBienLai] [varchar](50) NOT NULL,
	[MaKhachHang] [varchar](50) NOT NULL,
	[HoTen] [nvarchar](150) NOT NULL,
	[NamSinh] [int] NULL,
	[GioiTinh] [tinyint] NULL,
	[DiaChi] [nvarchar](250) NULL,
	[DienThoai] [varchar](20) NULL,
	[TenXetNghiem] [nvarchar](200) NULL,
	[GhiChu] [nvarchar](300) NULL,
	[KhoaPhong] [nvarchar](150) NULL,
	[BacSiChiDinh] [nvarchar](150) NULL,
	[NgayGuiMau] [datetime] NULL,
	[NgayNhanMau] [datetime] NULL,
	[DoiTac] [nvarchar](150) NULL,
	[TrangThai] [tinyint] NOT NULL,
	[CDate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DICHVU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DICHVU](
	[DVuCode] [varchar](20) NOT NULL,
	[TenDVu] [nvarchar](1000) NOT NULL,
	[DonGia] [numeric](18, 0) NULL,
	[Xoa] [bit] NOT NULL,
	[IDDDCoDinh] [int] NULL,
	[IDLoaiDVu] [int] NULL,
	[CDate] [datetime] NULL,
	[TenDV_Short] [nvarchar](1000) NULL,
	[MaNhomDichVu] [varchar](100) NULL,
	[TenNhomDichVu] [nvarchar](500) NULL,
	[DonViTinh] [nvarchar](100) NULL,
	[TrangThaiHIS] [int] NULL,
	[NgayCapNhatHIS] [datetime] NULL,
	[NgayDongBoHIS] [datetime] NULL,
 CONSTRAINT [PK_GPB_DICHVU] PRIMARY KEY CLUSTERED 
(
	[DVuCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_BACSI]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_BACSI](
	[IDBS] [varchar](50) NOT NULL,
	[ChucDanh] [nvarchar](50) NOT NULL,
	[HoTen] [nvarchar](50) NOT NULL,
	[TinhTrang] [int] NOT NULL,
	[ChucDanh_En] [nvarchar](50) NULL,
	[HoTen_EN] [nvarchar](50) NULL,
 CONSTRAINT [PK_GPB_DM_BacSi] PRIMARY KEY CLUSTERED 
(
	[IDBS] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_CO_QUAN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_CO_QUAN](
	[IDCoQuan] [int] IDENTITY(1,1) NOT NULL,
	[MaCoQuan] [nvarchar](50) NOT NULL,
	[TenCoQuan] [nvarchar](250) NOT NULL,
	[IDNhomCoQuan] [int] NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[TinhTrang] [smallint] NULL,
 CONSTRAINT [PK_GPB_DM_CO_QUAN] PRIMARY KEY CLUSTERED 
(
	[IDCoQuan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_MARKER]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_MARKER](
	[IDMarker] [int] IDENTITY(1,1) NOT NULL,
	[TenMarker] [nvarchar](250) NULL,
	[MoTa] [nvarchar](500) NULL,
	[TinhTrang] [smallint] NULL,
 CONSTRAINT [PK_GPB_DM_MARKER] PRIMARY KEY CLUSTERED 
(
	[IDMarker] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_NHANVIEN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_NHANVIEN](
	[MaNhanVien] [nvarchar](10) NOT NULL,
	[HoTen] [nvarchar](80) NOT NULL,
	[KhongDung] [int] NOT NULL,
 CONSTRAINT [PK_GPB_DM_NHANVIEN] PRIMARY KEY CLUSTERED 
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_NHOM_CO_QUAN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_NHOM_CO_QUAN](
	[IDNhomCoQuan] [int] IDENTITY(1,1) NOT NULL,
	[MaNhom] [nvarchar](50) NOT NULL,
	[TenNhom] [nvarchar](250) NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[TinhTrang] [smallint] NULL,
 CONSTRAINT [PK_GPB_DM_NHOM_CO_QUAN] PRIMARY KEY CLUSTERED 
(
	[IDNhomCoQuan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DM_PPNHUOM]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DM_PPNHUOM](
	[IDPPNhuom] [int] NOT NULL,
	[TenPPNhuom] [nvarchar](500) NOT NULL,
	[TinhTrang] [int] NOT NULL,
 CONSTRAINT [PK_GPB_DM_PPNHUOM] PRIMARY KEY CLUSTERED 
(
	[IDPPNhuom] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DSYEUCAUDVU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DSYEUCAUDVU](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[HoTenBenhNhan] [nvarchar](255) NOT NULL,
	[NamSinh] [smallint] NOT NULL,
	[GioiTinh] [bit] NOT NULL,
	[Para] [nvarchar](50) NULL,
	[MaBenhNhan] [varchar](50) NOT NULL,
	[SoPhieu] [varchar](50) NOT NULL,
	[MaVaoVien] [varchar](50) NULL,
	[DiaChi] [nvarchar](500) NULL,
	[DienThoai] [varchar](20) NULL,
	[CCCD] [varchar](20) NULL,
	[IDDonViGuiMau] [varchar](50) NULL,
	[TenDonViGuiMau] [nvarchar](255) NULL,
	[IDBacSiChiDinh] [varchar](50) NULL,
	[TenBacSiChiDinh] [nvarchar](255) NULL,
	[IDDichVu] [varchar](50) NOT NULL,
	[TenDichVu] [nvarchar](500) NOT NULL,
	[DonGiaDichVu] [numeric](18, 2) NOT NULL,
	[ChanDoanLamSang] [nvarchar](1000) NULL,
	[SoLuongMau] [int] NOT NULL,
	[MieuTaBenhPham] [nvarchar](1000) NULL,
	[DungDichCoDinh] [nvarchar](255) NULL,
	[IDDungDichCoDinh] [varchar](50) NULL,
	[NgayLayMau] [datetime] NULL,
	[NgayGuiMau] [datetime] NULL,
	[GhiChu] [nvarchar](1000) NULL,
	[CDate] [datetime] NOT NULL,
	[TrangThai] [int] NOT NULL,
	[NgayNhanMau] [datetime] NULL,
 CONSTRAINT [PK_GPB_DSYEUCAUDVU] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_DVGUIMAU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_DVGUIMAU](
	[MaDonVi] [varchar](20) NOT NULL,
	[TenDonVi] [nvarchar](500) NULL,
	[LoaiDV] [int] NULL,
	[NgungSD] [bit] NULL,
	[IDDoiTac] [int] NULL,
	[MaKhoaCha] [varchar](100) NULL,
	[LoaiHIS] [nvarchar](100) NULL,
	[TrangThaiHIS] [int] NULL,
	[NgayCapNhatHIS] [datetime] NULL,
	[NgayDongBoHIS] [datetime] NULL,
 CONSTRAINT [PK_GPB_DVGUIMAU] PRIMARY KEY CLUSTERED 
(
	[MaDonVi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HC_AUDITLOG]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_BOOK_THANHTOAN]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_CONGNO]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_DEXUATTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_DEXUATTT_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_DONDATHANG]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_DONDATHANG_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_HOADONVAT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUDEXUAT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUDEXUAT_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUNHAPKHO]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUNHAPKHO_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUXUATKHO]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_PHIEUXUATKHO_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HC_TONKHO]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_DONVITINH]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_DONVITINH_QUYDOI]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_HANGHOA]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_NHACUNGCAP]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_NHASANXUAT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_HCDM_NHASANXUAT](
	[MaNhaSanXuat] [nvarchar](50) NOT NULL,
	[TenNhaSanXuat] [nvarchar](255) NOT NULL,
	[TrangThai] [int] NOT NULL,
	[DiaChi] [nvarchar](255) NULL,
	[SoDienThoai] [varchar](20) NULL,
	[Email] [varchar](255) NULL,
	[MaSoThue] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNhaSanXuat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_HCDM_PHANLOAI]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_HCDM_PHUONGTHUCTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  Table [dbo].[GPB_KETQUAGPB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_KETQUAGPB](
	[SoTieuBan] [varchar](20) NOT NULL,
	[Lan] [int] NOT NULL,
	[SoBN] [varchar](20) NULL,
	[KQDaiThe] [nvarchar](4000) NULL,
	[KQDaiThe_Uni] [nvarchar](3500) NOT NULL,
	[KQViThe] [nvarchar](4000) NULL,
	[KQViThe_Uni] [nvarchar](4000) NOT NULL,
	[KetLuan] [nvarchar](3500) NULL,
	[KetLuan_Uni] [nvarchar](3500) NOT NULL,
	[urlHinh] [varchar](500) NOT NULL,
	[IDBacSiTH] [varchar](50) NOT NULL,
	[IDKTV] [varchar](50) NOT NULL,
	[LoaiKQ] [int] NULL,
	[Host] [varchar](100) NULL,
	[UserName] [varchar](100) NULL,
	[CDate] [datetime] NULL,
	[HostUpdate] [varchar](100) NULL,
	[UserUpdate] [varchar](100) NULL,
	[CDateUpdate] [datetime] NULL,
	[SoLam] [int] NULL,
	[IDNguoiCat] [varchar](100) NULL,
	[NgayCat] [datetime] NULL,
	[NgayLenLam] [datetime] NULL,
	[IDPPNhuom] [nvarchar](50) NULL,
	[SoLamHM] [int] NULL,
	[SlgMauCat] [int] NULL,
	[GhiChu] [nvarchar](2500) NULL,
	[isPhatHanh] [int] NULL,
	[IDDoiTac] [int] NULL,
 CONSTRAINT [PK_GPB_KETQUAGPB_1] PRIMARY KEY CLUSTERED 
(
	[SoTieuBan] ASC,
	[Lan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_KETQUAGPB_LOG]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_KETQUAGPB_LOG](
	[LogID] [int] IDENTITY(1,1) NOT NULL,
	[SoTieuBan] [varchar](20) NULL,
	[Lan] [int] NULL,
	[ActionType] [varchar](10) NULL,
	[ActionTime] [datetime] NULL,
	[ActionByUser] [sysname] NOT NULL,
	[ActionByHost] [varchar](150) NULL,
	[ActionByApp] [varchar](150) NULL,
	[DataOld] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[LogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_KQBENHPAP_dtl]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_KQBENHPAP_dtl](
	[IDKQCT] [bigint] IDENTITY(1,1) NOT NULL,
	[SoTieuBan] [varchar](20) NOT NULL,
	[IDBenh] [smallint] NOT NULL,
	[IDNhomBenh] [smallint] NOT NULL,
 CONSTRAINT [PK_GPB_KQBENHPAP_dtl] PRIMARY KEY CLUSTERED 
(
	[IDKQCT] ASC,
	[SoTieuBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_KTV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_KTV](
	[IDKTV] [varchar](50) NOT NULL,
	[HoTen] [nvarchar](50) NOT NULL,
	[ChucDanh] [nvarchar](50) NULL,
	[stop] [bit] NOT NULL,
 CONSTRAINT [PK_GPB_KTV] PRIMARY KEY CLUSTERED 
(
	[IDKTV] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_LOAI]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_LOAI](
	[IDLoai] [int] NOT NULL,
	[TenLoai] [nvarchar](50) NULL,
	[GhiChu] [nvarchar](50) NULL,
	[MaSo] [varchar](50) NULL,
	[TrangThai] [smallint] NULL,
	[LengSTB] [smallint] NULL,
 CONSTRAINT [PK_GPB_LOAI] PRIMARY KEY CLUSTERED 
(
	[IDLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_NHANMAU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_NHANMAU](
	[SoTieuBan] [varchar](20) NOT NULL,
	[IDChiTietChiDinh] [bigint] NULL,
	[SoHS] [varchar](20) NOT NULL,
	[SoBN] [varchar](20) NOT NULL,
	[DVuCode] [varchar](20) NOT NULL,
	[SoNhapVien] [varchar](20) NULL,
	[LoaiBN] [int] NOT NULL,
	[HoTen] [nvarchar](150) NOT NULL,
	[NamSinh] [smallint] NOT NULL,
	[GioiTinh] [bit] NOT NULL,
	[DiaChi] [nvarchar](350) NULL,
	[Nghe] [nvarchar](50) NULL,
	[NgayLayMau] [datetime] NULL,
	[NgayNhan] [datetime] NULL,
	[ChuanDoan] [nvarchar](1000) NULL,
	[PPMo] [nvarchar](1000) NULL,
	[DViChiDinh] [nvarchar](2000) NULL,
	[PTVien] [nvarchar](50) NULL,
	[bKetQua1] [int] NULL,
	[bKetQua2] [int] NULL,
	[DViThucHien] [varchar](20) NULL,
	[BSiChiDinh] [nvarchar](100) NULL,
	[SoXanh] [varchar](20) NULL,
	[IDDViGuiMau] [varchar](20) NULL,
	[SoTien] [int] NULL,
	[iddonviksk] [int] NULL,
	[Tuoi] [int] NULL,
	[LanMo] [int] NULL,
	[ChatBP] [nvarchar](1000) NULL,
	[DienThoai] [varchar](22) NULL,
	[NgayGioCDMau] [varchar](50) NULL,
	[SlgMau] [int] NULL,
	[DDCoDinhMau] [int] NULL,
	[Slg] [int] NULL,
	[NgayDongTien] [varchar](30) NULL,
	[NgayKetQua] [datetime] NULL,
	[NgayTraKQ] [datetime] NULL,
	[DVNhanKQ] [varchar](20) NULL,
	[GhiChuTraKQ] [nvarchar](1500) NULL,
	[NgayChiDInh] [datetime] NULL,
	[Para] [varchar](10) NULL,
	[IDDoiTac] [int] NULL,
	[DonGia] [int] NULL,
	[DoiTuong] [smallint] NULL,
	[CDate] [datetime] NOT NULL,
	[CHost] [varchar](150) NULL,
	[CVer] [varchar](550) NULL,
	[UpdDate] [datetime] NULL,
	[UpdHost] [varchar](150) NULL,
	[UpdVer] [varchar](550) NULL,
	[IDNhanVienSale] [int] NULL,
	[TyleCK] [int] NULL,
	[DienGiaiPPMo] [nvarchar](500) NULL,
	[IDMarker] [nvarchar](500) NULL,
	[isScanedFile] [int] NULL,
	[UserUpd] [varchar](50) NULL,
	[IDCoQuan] [int] NULL,
	[SlgLo] [smallint] NULL,
 CONSTRAINT [PK_GPB_NHANMAU] PRIMARY KEY CLUSTERED 
(
	[SoTieuBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_GPB_NHANMAU_IDChiTietChiDinh]
ON [dbo].[GPB_NHANMAU] ([IDChiTietChiDinh])
WHERE [IDChiTietChiDinh] IS NOT NULL
GO
/****** Object:  Table [dbo].[GPB_NHANMAU_LOG]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_NHANMAU_LOG](
	[LogID] [int] IDENTITY(1,1) NOT NULL,
	[ActionType] [varchar](10) NULL,
	[ActionTime] [datetime] NULL,
	[ActionByHost] [varchar](150) NULL,
	[ActionByApp] [varchar](150) NULL,
	[ActionByUser] [sysname] NOT NULL,
	[SoTieuBan] [varchar](20) NULL,
	[DataOld] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[LogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_NHANVIENBANHANG]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_NHANVIENBANHANG](
	[MA_NHANVIEN] [int] IDENTITY(1,1) NOT NULL,
	[HO_TEN] [nvarchar](100) NOT NULL,
	[EMAIL] [nvarchar](100) NULL,
	[DIEN_THOAI] [nvarchar](20) NULL,
	[NGAY_TAO] [datetime] NULL,
	[NGAY_CAPNHAT] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MA_NHANVIEN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[EMAIL] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_NHATKYTHAYDOI]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_NHATKYTHAYDOI](
	[MA_NHATKY] [int] IDENTITY(1,1) NOT NULL,
	[TEN_BANG] [nvarchar](50) NOT NULL,
	[MA_GHISO] [int] NOT NULL,
	[HANH_DONG] [nvarchar](50) NOT NULL,
	[CHI_TIET] [nvarchar](max) NULL,
	[NGUOI_THUCHIEN] [nvarchar](50) NULL,
	[NGAY_THAYDOI] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MA_NHATKY] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_NHOMBENH]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_NHOMBENH](
	[IDNhomBenh] [smallint] IDENTITY(1,1) NOT NULL,
	[TenNhom] [nvarchar](150) NOT NULL,
	[Stop] [bit] NOT NULL,
 CONSTRAINT [PK_GPB_NHOMBENH] PRIMARY KEY CLUSTERED 
(
	[IDNhomBenh] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PHANLOAIDVU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PHANLOAIDVU](
	[dvucode] [varchar](20) NOT NULL,
	[IDLoai] [int] NULL,
	[TrangThai] [smallint] NULL,
 CONSTRAINT [PK_GPB_PhanLoaiDichVu] PRIMARY KEY CLUSTERED 
(
	[dvucode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_Category]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_Category](
	[CategoryID] [int] IDENTITY(1,1) NOT NULL,
	[CategoryCode] [nvarchar](100) NOT NULL,
	[CategoryName] [nvarchar](255) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[CategoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_Function]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_Function](
	[FunctionID] [int] IDENTITY(1,1) NOT NULL,
	[GroupID] [int] NOT NULL,
	[FunctionCode] [nvarchar](100) NOT NULL,
	[FunctionName] [nvarchar](255) NOT NULL,
	[FormName] [nvarchar](255) NULL,
	[ControlName] [nvarchar](255) NULL,
	[NamespaceName] [nvarchar](255) NULL,
	[AssemblyName] [nvarchar](255) NULL,
	[HandlerName] [nvarchar](255) NULL,
	[IsVisibleOnMenu] [bit] NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[FunctionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_FunctionAction]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_FunctionAction](
	[FunctionActionID] [bigint] IDENTITY(1,1) NOT NULL,
	[FunctionID] [int] NOT NULL,
	[ActionID] [int] NOT NULL,
	[ControlName] [nvarchar](255) NULL,
	[EventName] [nvarchar](255) NULL,
	[IsSystemMapped] [bit] NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[FunctionActionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_Group]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_Group](
	[GroupID] [int] IDENTITY(1,1) NOT NULL,
	[PageID] [int] NOT NULL,
	[GroupCode] [nvarchar](100) NOT NULL,
	[GroupName] [nvarchar](255) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[GroupID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_Page]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_Page](
	[PageID] [int] IDENTITY(1,1) NOT NULL,
	[CategoryID] [int] NOT NULL,
	[PageCode] [nvarchar](100) NOT NULL,
	[PageName] [nvarchar](255) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[PageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_PQ_UserFunctionPermission]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_PQ_UserFunctionPermission](
	[UserFunctionPermissionID] [bigint] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[FunctionID] [int] NOT NULL,
	[IsAllowView] [bit] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[CreatedBy] [nvarchar](100) NULL,
	[UpdatedDate] [datetime] NULL,
	[UpdatedBy] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserFunctionPermissionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_Setting_SONGAYTRAKQ_LAME]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_Setting_SONGAYTRAKQ_LAME](
	[IDCHKLame] [int] IDENTITY(1000,1) NOT NULL,
	[DVuCode] [varchar](100) NOT NULL,
	[IDDoiTac] [int] NOT NULL,
	[SoNgayTraKQ] [int] NULL,
	[BatDau] [datetime] NOT NULL,
	[KetThuc] [datetime] NULL,
	[ApDung] [smallint] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](500) NULL,
	[CDateDel] [datetime] NULL,
	[CHostDel] [varchar](500) NULL,
	[CDateUpd] [datetime] NULL,
	[CHostUpd] [varchar](500) NULL,
 CONSTRAINT [PK_GPB_THEODOILAME] PRIMARY KEY CLUSTERED 
(
	[IDCHKLame] ASC,
	[DVuCode] ASC,
	[IDDoiTac] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_SOMAX]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_SOMAX](
	[LoaiSo] [smallint] NOT NULL,
	[Nam] [smallint] NOT NULL,
	[Thang] [smallint] NULL,
	[SoMax] [bigint] NOT NULL,
	[TenLoaiSo] [nvarchar](50) NULL,
 CONSTRAINT [PK_GPB_SOMAX] PRIMARY KEY CLUSTERED 
(
	[LoaiSo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_SYS_DOITAC]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_SYS_DOITAC](
	[IDDoiTac] [int] IDENTITY(100,1) NOT NULL,
	[TenDoiTac] [nvarchar](250) NULL,
	[TuNgay] [datetime] NULL,
	[DenNgay] [datetime] NULL,
	[TrangThai] [smallint] NULL,
	[FullName] [nvarchar](4000) NULL,
	[DiaChi] [nvarchar](3050) NULL,
	[PhanHoi] [nvarchar](3050) NULL,
	[URL_Logo] [varchar](505) NULL,
	[ULR_Khac] [varchar](505) NULL,
	[DienThoai] [varchar](50) NULL,
	[NguoiDaiDien] [nvarchar](150) NULL,
	[ChucVu] [nvarchar](150) NULL,
	[CDate] [datetime] NULL,
	[CHost] [varchar](250) NULL,
	[ThongTinHD] [nvarchar](550) NULL,
 CONSTRAINT [PK_GPB_DoiTac] PRIMARY KEY CLUSTERED 
(
	[IDDoiTac] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_TECH_MoTaDaiThe]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_TECH_MoTaDaiThe](
	[MoTaDaiTheID] [bigint] IDENTITY(1,1) NOT NULL,
	[SoTieuBan] [nvarchar](50) NULL,
	[SoTieuBanTam] [nvarchar](50) NULL,
	[TrangThaiSoTieuBan] [int] NOT NULL,
	[NgayCapSoTieuBan] [datetime] NULL,
	[NguoiCapSoTieuBan] [nvarchar](50) NULL,
	[SoHS] [nvarchar](50) NULL,
	[SoBN] [nvarchar](50) NULL,
	[SoPhieu] [nvarchar](50) NULL,
	[DVuCode] [nvarchar](50) NULL,
	[TenDichVu] [nvarchar](500) NULL,
	[HoTen] [nvarchar](250) NULL,
	[NamSinh] [nvarchar](20) NULL,
	[Tuoi] [nvarchar](50) NULL,
	[GioiTinh] [nvarchar](20) NULL,
	[DiaChi] [nvarchar](500) NULL,
	[ChatBenhPham] [nvarchar](max) NULL,
	[IDNguoiLamDaiThe] [nvarchar](50) NULL,
	[TenNguoiLamDaiThe] [nvarchar](250) NULL,
	[SlgMau] [int] NOT NULL,
	[SLgBlock] [int] NOT NULL,
	[IDCassette] [nvarchar](50) NULL,
	[TenCassette] [nvarchar](250) NULL,
	[NgayNhanMau] [datetime] NULL,
	[NgayMoTa] [datetime] NULL,
	[MoTaTongHop] [nvarchar](max) NULL,
	[GhiChu] [nvarchar](max) NULL,
	[TrangThaiXuLy] [int] NOT NULL,
	[IsLocked] [bit] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[NguoiTao] [nvarchar](50) NULL,
	[NgayTao] [datetime] NOT NULL,
	[NguoiSua] [nvarchar](50) NULL,
	[NgaySua] [datetime] NULL,
	[MayTao] [nvarchar](250) NULL,
	[MaySua] [nvarchar](250) NULL,
	[KichThuocTong] [nvarchar](250) NULL,
	[SoLuongMau] [int] NULL,
 CONSTRAINT [PK_GPB_TECH_MoTaDaiThe] PRIMARY KEY CLUSTERED 
(
	[MoTaDaiTheID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_TECH_MoTaDaiThe_Block]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block](
	[BlockID] [bigint] IDENTITY(1,1) NOT NULL,
	[MoTaDaiTheID] [bigint] NOT NULL,
	[SoTieuBan] [nvarchar](50) NULL,
	[SoTieuBanTam] [nvarchar](50) NULL,
	[MaBlock] [nvarchar](50) NOT NULL,
	[TenBlock] [nvarchar](250) NULL,
	[ViTriLayMau] [nvarchar](500) NULL,
	[MoTaBlock] [nvarchar](max) NULL,
	[KichThuoc] [nvarchar](250) NULL,
	[SoLuongManhMo] [int] NULL,
	[SoLuongBlock] [int] NULL,
	[SoLuongLam] [int] NULL,
	[ThuTu] [int] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[NguoiTao] [nvarchar](50) NULL,
	[NgayTao] [datetime] NOT NULL,
	[NguoiSua] [nvarchar](50) NULL,
	[NgaySua] [datetime] NULL,
 CONSTRAINT [PK_GPB_TECH_MoTaDaiThe_Block] PRIMARY KEY CLUSTERED 
(
	[BlockID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh](
	[HinhAnhID] [bigint] IDENTITY(1,1) NOT NULL,
	[MoTaDaiTheID] [bigint] NOT NULL,
	[BlockID] [bigint] NULL,
	[SoTieuBan] [nvarchar](50) NULL,
	[SoTieuBanTam] [nvarchar](50) NULL,
	[LoaiHinh] [nvarchar](50) NULL,
	[TenFile] [nvarchar](255) NULL,
	[DuongDanFile] [nvarchar](1000) NULL,
	[MoTa] [nvarchar](500) NULL,
	[ThuTu] [int] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
	[NguoiTao] [nvarchar](50) NULL,
	[NgayTao] [datetime] NOT NULL,
	[NguoiSua] [nvarchar](50) NULL,
	[NgaySua] [datetime] NULL,
 CONSTRAINT [PK_GPB_TECH_MoTaDaiThe_HinhAnh] PRIMARY KEY CLUSTERED 
(
	[HinhAnhID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_TYLECHIETKHAU]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_TYLECHIETKHAU](
	[MA_TYLE] [int] IDENTITY(1,1) NOT NULL,
	[MA_NHANVIEN] [int] NOT NULL,
	[TY_LE] [decimal](5, 2) NOT NULL,
	[NGAY_BATDAU] [date] NOT NULL,
	[NGAY_KETTHUC] [date] NULL,
	[NGAY_TAO] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MA_TYLE] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GPB_VIETTAT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GPB_VIETTAT](
	[recid] [int] IDENTITY(10000,1) NOT NULL,
	[ChuTat] [varchar](10) NOT NULL,
	[NoiDung1] [varchar](max) NOT NULL,
	[NoiDung2] [varchar](max) NULL,
	[NoiDung1_uni] [nvarchar](max) NULL,
	[NoiDung2_uni] [nvarchar](max) NULL,
	[TinhTrang] [int] NULL,
	[CDate] [datetime] NULL,
 CONSTRAINT [PK_viettat] PRIMARY KEY NONCLUSTERED 
(
	[ChuTat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[utb_DM_BacSi_BV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[utb_DM_BacSi_BV](
	[MaBSi] [varchar](100) NOT NULL,
	[TenBacSi] [nvarchar](500) NULL,
	[TinhTrang] [smallint] NULL,
	[MaKhoa] [varchar](100) NULL,
	[TenKhoa] [nvarchar](500) NULL,
	[MaNhanVien] [varchar](100) NULL,
	[TrangThaiHIS] [int] NULL,
	[NgayDongBoHIS] [datetime] NULL,
 CONSTRAINT [PK_utb_DM_BacSi_BV] PRIMARY KEY CLUSTERED 
(
	[MaBSi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[utb_DM_GPB_DungDichCD]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[utb_DM_GPB_DungDichCD](
	[IDDungDichCD] [int] IDENTITY(1,1) NOT NULL,
	[TenDungDichCD] [nvarchar](100) NULL,
	[TenDDCDVNI] [varchar](100) NULL,
 CONSTRAINT [PK_utb_DM_GPB_DungDichCD] PRIMARY KEY CLUSTERED 
(
	[IDDungDichCD] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[utb_DM_PPMo]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[utb_DM_PPMo](
	[MaSo] [varchar](50) NOT NULL,
	[TenPhuongPhapMo] [nvarchar](2550) NULL,
	[TinhTrang] [int] NULL,
 CONSTRAINT [PK_utb_DM_PPMo] PRIMARY KEY CLUSTERED 
(
	[MaSo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[utb_SYS_ThamSo]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[utb_SYS_ThamSo](
	[MaThamSo] [varchar](50) NOT NULL,
	[IDDoiTac] [int] NOT NULL,
	[MoTa] [nvarchar](200) NULL,
	[GiaTri] [nvarchar](400) NULL,
	[ChuongTrinh] [varchar](50) NULL,
	[GhiChu] [nvarchar](50) NULL,
	[GiaTriVni] [varchar](400) NULL,
	[BK] [nvarchar](100) NULL,
	[BK1] [nvarchar](100) NULL,
	[bk2] [nvarchar](100) NULL,
	[bk4] [nvarchar](100) NULL,
 CONSTRAINT [PK_SYS_ThamSo] PRIMARY KEY CLUSTERED 
(
	[MaThamSo] ASC,
	[IDDoiTac] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[xxxGPB_NHANMAU_LOG]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[xxxGPB_NHANMAU_LOG](
	[LogID] [bigint] IDENTITY(1,1) NOT NULL,
	[SoTieuBan] [varchar](20) NOT NULL,
	[ActionType] [varchar](10) NOT NULL,
	[ActionDate] [datetime] NOT NULL,
	[OldData] [nvarchar](max) NULL,
	[NewData] [nvarchar](max) NULL,
	[UserName] [varchar](150) NULL,
	[HostName] [varchar](150) NULL,
 CONSTRAINT [PK_GPB_NHANMAU_LOG] PRIMARY KEY CLUSTERED 
(
	[LogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[xxxxGPB_User]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[xxxxGPB_User](
	[UserID] [varchar](50) NOT NULL,
	[MatKhau] [varchar](250) NULL,
	[TenUser] [nvarchar](80) NULL,
	[Cdate] [datetime] NULL,
	[TinhTrang] [int] NULL,
	[Ghichu] [nvarchar](550) NULL,
 CONSTRAINT [PK_GPB_User] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[GPB_BangGiaDVu] ADD  CONSTRAINT [DF_GPB_BangGiaDVu_ApDung]  DEFAULT ((1)) FOR [ApDung]
GO
ALTER TABLE [dbo].[GPB_BangGiaDVu] ADD  CONSTRAINT [DF_GPB_BangGiaDVu_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_BangGiaDVu] ADD  CONSTRAINT [DF_GPB_BangGiaDVu_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_BENHPAP] ADD  CONSTRAINT [DF_GPB_BENHPAP_Stop]  DEFAULT ((0)) FOR [Stop]
GO
ALTER TABLE [dbo].[GPB_BIENLAI_XETNGHIEM] ADD  CONSTRAINT [DF_GPB_BIENLAI_XETNGHIEM_NgayGuiMau]  DEFAULT (CONVERT([varchar](10),getdate(),(120))) FOR [NgayGuiMau]
GO
ALTER TABLE [dbo].[GPB_BIENLAI_XETNGHIEM] ADD  CONSTRAINT [DF_GPB_BIENLAI_XETNGHIEM_NgayNhanMau]  DEFAULT (CONVERT([varchar](10),getdate(),(120))) FOR [NgayNhanMau]
GO
ALTER TABLE [dbo].[GPB_BIENLAI_XETNGHIEM] ADD  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_BIENLAI_XETNGHIEM] ADD  CONSTRAINT [DF_GPB_BIENLAI_XETNGHIEM_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_DICHVU] ADD  CONSTRAINT [DF_GPB_DICHVU_DonGia]  DEFAULT ((0)) FOR [DonGia]
GO
ALTER TABLE [dbo].[GPB_DICHVU] ADD  CONSTRAINT [DF_GPB_DICHVU_Xoa]  DEFAULT ((0)) FOR [Xoa]
GO
ALTER TABLE [dbo].[GPB_DICHVU] ADD  CONSTRAINT [DF_GPB_DICHVU_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_DM_MARKER] ADD  CONSTRAINT [DF_GPB_DM_MARKER_TinhTrang]  DEFAULT ((0)) FOR [TinhTrang]
GO
ALTER TABLE [dbo].[GPB_DSYEUCAUDVU] ADD  CONSTRAINT [DF_GPB_DSYEUCAUDVU_SoLuongMau]  DEFAULT ((1)) FOR [SoLuongMau]
GO
ALTER TABLE [dbo].[GPB_DSYEUCAUDVU] ADD  CONSTRAINT [DF_GPB_DSYEUCAUDVU_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_DSYEUCAUDVU] ADD  CONSTRAINT [DF_GPB_DSYEUCAUDVU_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_DVGUIMAU] ADD  CONSTRAINT [DF_GPB_DVGUIMAU_TenDonVi]  DEFAULT ('') FOR [TenDonVi]
GO
ALTER TABLE [dbo].[GPB_DVGUIMAU] ADD  CONSTRAINT [DF_GPB_DVGUIMAU_LoaiDV]  DEFAULT ((1)) FOR [LoaiDV]
GO
ALTER TABLE [dbo].[GPB_DVGUIMAU] ADD  CONSTRAINT [DF_GPB_DVGUIMAU_NgungSD]  DEFAULT ((0)) FOR [NgungSD]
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
ALTER TABLE [dbo].[GPB_KETQUAGPB] ADD  CONSTRAINT [DF_GPB_KETQUAGPB_isPhatHanh]  DEFAULT ((0)) FOR [isPhatHanh]
GO
ALTER TABLE [dbo].[GPB_KETQUAGPB] ADD  CONSTRAINT [DF_GPB_KETQUAGPB_IDDoiTac]  DEFAULT ((0)) FOR [IDDoiTac]
GO
ALTER TABLE [dbo].[GPB_KETQUAGPB_LOG] ADD  DEFAULT (getdate()) FOR [ActionTime]
GO
ALTER TABLE [dbo].[GPB_KTV] ADD  CONSTRAINT [DF_GPB_KTV_stop]  DEFAULT ((0)) FOR [stop]
GO
ALTER TABLE [dbo].[GPB_LOAI] ADD  CONSTRAINT [DF_GPB_LOAI_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_SoTieuBan]  DEFAULT ('') FOR [SoTieuBan]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_NamSinh]  DEFAULT ((1900)) FOR [NamSinh]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_bKetQua]  DEFAULT ((0)) FOR [bKetQua1]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_bKetQua2]  DEFAULT ((0)) FOR [bKetQua2]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_BSihucHien]  DEFAULT ((0)) FOR [BSiChiDinh]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_SoGPB]  DEFAULT ((0)) FOR [SoXanh]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_SoTien]  DEFAULT ((0)) FOR [SoTien]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_iddonviksk]  DEFAULT ((0)) FOR [iddonviksk]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_Tuoi]  DEFAULT ((0)) FOR [Tuoi]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_LanMo]  DEFAULT ((0)) FOR [LanMo]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_ChatBP]  DEFAULT ('') FOR [ChatBP]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANVATPHAM_DienThoai]  DEFAULT ((0)) FOR [DienThoai]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_IDDoiTac]  DEFAULT ((0)) FOR [IDDoiTac]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_DonGia]  DEFAULT ((-1)) FOR [DonGia]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_DoiTuong]  DEFAULT ((-1)) FOR [DoiTuong]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_NHANMAU] ADD  CONSTRAINT [DF_GPB_NHANMAU_isScanedFile]  DEFAULT ((0)) FOR [isScanedFile]
GO
ALTER TABLE [dbo].[GPB_NHANMAU_LOG] ADD  DEFAULT (getdate()) FOR [ActionTime]
GO
ALTER TABLE [dbo].[GPB_NHANVIENBANHANG] ADD  DEFAULT (getdate()) FOR [NGAY_TAO]
GO
ALTER TABLE [dbo].[GPB_NHATKYTHAYDOI] ADD  DEFAULT (getdate()) FOR [NGAY_THAYDOI]
GO
ALTER TABLE [dbo].[GPB_PHANLOAIDVU] ADD  CONSTRAINT [DF_GPB_PHANLOAIDVU_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_PQ_Action] ADD  CONSTRAINT [DF_GPB_PQ_Action_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_Action] ADD  CONSTRAINT [DF_GPB_PQ_Action_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_Action] ADD  CONSTRAINT [DF_GPB_PQ_Action_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_Category] ADD  CONSTRAINT [DF_GPB_PQ_Category_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_Category] ADD  CONSTRAINT [DF_GPB_PQ_Category_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_Category] ADD  CONSTRAINT [DF_GPB_PQ_Category_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_Function] ADD  CONSTRAINT [DF_GPB_PQ_Function_IsVisibleOnMenu]  DEFAULT ((1)) FOR [IsVisibleOnMenu]
GO
ALTER TABLE [dbo].[GPB_PQ_Function] ADD  CONSTRAINT [DF_GPB_PQ_Function_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_Function] ADD  CONSTRAINT [DF_GPB_PQ_Function_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_Function] ADD  CONSTRAINT [DF_GPB_PQ_Function_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] ADD  CONSTRAINT [DF_GPB_PQ_FunctionAction_IsSystemMapped]  DEFAULT ((0)) FOR [IsSystemMapped]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] ADD  CONSTRAINT [DF_GPB_PQ_FunctionAction_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] ADD  CONSTRAINT [DF_GPB_PQ_FunctionAction_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] ADD  CONSTRAINT [DF_GPB_PQ_FunctionAction_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_Group] ADD  CONSTRAINT [DF_GPB_PQ_Group_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_Group] ADD  CONSTRAINT [DF_GPB_PQ_Group_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_Group] ADD  CONSTRAINT [DF_GPB_PQ_Group_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_Page] ADD  CONSTRAINT [DF_GPB_PQ_Page_DisplayOrder]  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[GPB_PQ_Page] ADD  CONSTRAINT [DF_GPB_PQ_Page_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_Page] ADD  CONSTRAINT [DF_GPB_PQ_Page_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_User] ADD  CONSTRAINT [DF_GPB_PQ_User_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[GPB_PQ_User] ADD  CONSTRAINT [DF_GPB_PQ_User_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission] ADD  CONSTRAINT [DF_GPB_PQ_UserActionPermission_IsAllowed]  DEFAULT ((0)) FOR [IsAllowed]
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission] ADD  CONSTRAINT [DF_GPB_PQ_UserActionPermission_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission] ADD  CONSTRAINT [DF_GPB_PQ_UserFunctionPermission_IsAllowView]  DEFAULT ((0)) FOR [IsAllowView]
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission] ADD  CONSTRAINT [DF_GPB_PQ_UserFunctionPermission_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[GPB_Setting_SONGAYTRAKQ_LAME] ADD  CONSTRAINT [DF_GPB_THEODOILAME_ApDung]  DEFAULT ((1)) FOR [ApDung]
GO
ALTER TABLE [dbo].[GPB_Setting_SONGAYTRAKQ_LAME] ADD  CONSTRAINT [DF_GPB_THEODOILAME_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[GPB_Setting_SONGAYTRAKQ_LAME] ADD  CONSTRAINT [DF_GPB_THEODOILAME_CHost]  DEFAULT (host_name()) FOR [CHost]
GO
ALTER TABLE [dbo].[GPB_SOMAX] ADD  CONSTRAINT [DF_GPB_SOMAX_LoaiSo]  DEFAULT ((0)) FOR [LoaiSo]
GO
ALTER TABLE [dbo].[GPB_SYS_DOITAC] ADD  CONSTRAINT [DF_GPB_DoiTac_TuNgay]  DEFAULT (getdate()) FOR [TuNgay]
GO
ALTER TABLE [dbo].[GPB_SYS_DOITAC] ADD  CONSTRAINT [DF_GPB_DoiTac_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_TrangThaiSoTieuBan]  DEFAULT ((0)) FOR [TrangThaiSoTieuBan]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_SlgMau]  DEFAULT ((1)) FOR [SlgMau]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_SLgBlock]  DEFAULT ((1)) FOR [SLgBlock]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_TrangThaiXuLy]  DEFAULT ((0)) FOR [TrangThaiXuLy]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_IsLocked]  DEFAULT ((0)) FOR [IsLocked]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_NgayTao]  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_Block_ThuTu]  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_Block_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_Block_NgayTao]  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_HinhAnh_ThuTu]  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_HinhAnh_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh] ADD  CONSTRAINT [DF_GPB_TECH_MoTaDaiThe_HinhAnh_NgayTao]  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[GPB_TYLECHIETKHAU] ADD  DEFAULT (getdate()) FOR [NGAY_TAO]
GO
ALTER TABLE [dbo].[GPB_VIETTAT] ADD  CONSTRAINT [DF_GPB_VIETTAT_TinhTrang]  DEFAULT ((0)) FOR [TinhTrang]
GO
ALTER TABLE [dbo].[GPB_VIETTAT] ADD  CONSTRAINT [DF_GPB_VIETTAT_CDate]  DEFAULT (getdate()) FOR [CDate]
GO
ALTER TABLE [dbo].[utb_DM_BacSi_BV] ADD  CONSTRAINT [DF_utb_DM_BacSi_BV_TinhTrang]  DEFAULT ((0)) FOR [TinhTrang]
GO
ALTER TABLE [dbo].[utb_DM_PPMo] ADD  CONSTRAINT [DF_utb_DM_PPMo_TinhTrang]  DEFAULT ((0)) FOR [TinhTrang]
GO
ALTER TABLE [dbo].[utb_SYS_ThamSo] ADD  CONSTRAINT [DF_utb_SYS_ThamSo_IDDoiTac]  DEFAULT ((0)) FOR [IDDoiTac]
GO
ALTER TABLE [dbo].[xxxGPB_NHANMAU_LOG] ADD  DEFAULT (getdate()) FOR [ActionDate]
GO
ALTER TABLE [dbo].[xxxxGPB_User] ADD  CONSTRAINT [DF_GPB_User_Cdate]  DEFAULT (getdate()) FOR [Cdate]
GO
ALTER TABLE [dbo].[xxxxGPB_User] ADD  CONSTRAINT [DF_GPB_User_TinhTrang]  DEFAULT ((0)) FOR [TinhTrang]
GO
ALTER TABLE [dbo].[GPB_DM_CO_QUAN]  WITH CHECK ADD  CONSTRAINT [FK_CO_QUAN_NHOM] FOREIGN KEY([IDNhomCoQuan])
REFERENCES [dbo].[GPB_DM_NHOM_CO_QUAN] ([IDNhomCoQuan])
GO
ALTER TABLE [dbo].[GPB_DM_CO_QUAN] CHECK CONSTRAINT [FK_CO_QUAN_NHOM]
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
ALTER TABLE [dbo].[GPB_PQ_Function]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_Function_Group] FOREIGN KEY([GroupID])
REFERENCES [dbo].[GPB_PQ_Group] ([GroupID])
GO
ALTER TABLE [dbo].[GPB_PQ_Function] CHECK CONSTRAINT [FK_GPB_PQ_Function_Group]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_FunctionAction_Action] FOREIGN KEY([ActionID])
REFERENCES [dbo].[GPB_PQ_Action] ([ActionID])
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] CHECK CONSTRAINT [FK_GPB_PQ_FunctionAction_Action]
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_FunctionAction_Function] FOREIGN KEY([FunctionID])
REFERENCES [dbo].[GPB_PQ_Function] ([FunctionID])
GO
ALTER TABLE [dbo].[GPB_PQ_FunctionAction] CHECK CONSTRAINT [FK_GPB_PQ_FunctionAction_Function]
GO
ALTER TABLE [dbo].[GPB_PQ_Group]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_Group_Page] FOREIGN KEY([PageID])
REFERENCES [dbo].[GPB_PQ_Page] ([PageID])
GO
ALTER TABLE [dbo].[GPB_PQ_Group] CHECK CONSTRAINT [FK_GPB_PQ_Group_Page]
GO
ALTER TABLE [dbo].[GPB_PQ_Page]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_Page_Category] FOREIGN KEY([CategoryID])
REFERENCES [dbo].[GPB_PQ_Category] ([CategoryID])
GO
ALTER TABLE [dbo].[GPB_PQ_Page] CHECK CONSTRAINT [FK_GPB_PQ_Page_Category]
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_UserActionPermission_FunctionAction] FOREIGN KEY([FunctionActionID])
REFERENCES [dbo].[GPB_PQ_FunctionAction] ([FunctionActionID])
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission] CHECK CONSTRAINT [FK_GPB_PQ_UserActionPermission_FunctionAction]
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_UserActionPermission_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[GPB_PQ_User] ([UserID])
GO
ALTER TABLE [dbo].[GPB_PQ_UserActionPermission] CHECK CONSTRAINT [FK_GPB_PQ_UserActionPermission_User]
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_UserFunctionPermission_Function] FOREIGN KEY([FunctionID])
REFERENCES [dbo].[GPB_PQ_Function] ([FunctionID])
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission] CHECK CONSTRAINT [FK_GPB_PQ_UserFunctionPermission_Function]
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission]  WITH CHECK ADD  CONSTRAINT [FK_GPB_PQ_UserFunctionPermission_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[GPB_PQ_User] ([UserID])
GO
ALTER TABLE [dbo].[GPB_PQ_UserFunctionPermission] CHECK CONSTRAINT [FK_GPB_PQ_UserFunctionPermission_User]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block]  WITH CHECK ADD  CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_Block_MoTaDaiThe] FOREIGN KEY([MoTaDaiTheID])
REFERENCES [dbo].[GPB_TECH_MoTaDaiThe] ([MoTaDaiTheID])
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_Block] CHECK CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_Block_MoTaDaiThe]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh]  WITH CHECK ADD  CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_HinhAnh_Block] FOREIGN KEY([BlockID])
REFERENCES [dbo].[GPB_TECH_MoTaDaiThe_Block] ([BlockID])
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh] CHECK CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_HinhAnh_Block]
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh]  WITH CHECK ADD  CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_HinhAnh_MoTaDaiThe] FOREIGN KEY([MoTaDaiTheID])
REFERENCES [dbo].[GPB_TECH_MoTaDaiThe] ([MoTaDaiTheID])
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe_HinhAnh] CHECK CONSTRAINT [FK_GPB_TECH_MoTaDaiThe_HinhAnh_MoTaDaiThe]
GO
ALTER TABLE [dbo].[GPB_TYLECHIETKHAU]  WITH CHECK ADD FOREIGN KEY([MA_NHANVIEN])
REFERENCES [dbo].[GPB_NHANVIENBANHANG] ([MA_NHANVIEN])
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
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe]  WITH CHECK ADD  CONSTRAINT [CK_GPB_TECH_MoTaDaiThe_CoSoTieuBanHoacSoTam] CHECK  (([SoTieuBan] IS NOT NULL OR [SoTieuBanTam] IS NOT NULL))
GO
ALTER TABLE [dbo].[GPB_TECH_MoTaDaiThe] CHECK CONSTRAINT [CK_GPB_TECH_MoTaDaiThe_CoSoTieuBanHoacSoTam]
GO
/****** Object:  StoredProcedure [dbo].[GetMDDungDichCD]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetMDDungDichCD]

AS
BEGIN
	SELECT [IDDungDichCD]
      ,[TenDungDichCD]
      ,[TenDDCDVNI]
	FROM utb_DM_GPB_DungDichCD
END

GO
/****** Object:  StoredProcedure [dbo].[sp_AutoInsert_Setting_SoNgayTraKQ_AllDoiTac]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_AutoInsert_Setting_SoNgayTraKQ_AllDoiTac]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IDDoiTac INT;
    DECLARE @TotalInserted INT = 0;
    DECLARE @CurrentDoiTac INT;
    DECLARE @LogTable TABLE (
        IDDoiTac INT,
        SoBanGhi INT
    );

    -- Cursor để duyệt từng đối tác đang hoạt động
    DECLARE cur_DoiTac CURSOR LOCAL FAST_FORWARD FOR
    SELECT [IDDoiTac]
    FROM [GPB_PathoSoft].[dbo].[GPB_SYS_DOITAC]
    WHERE [TrangThai] = 0;  -- Chỉ lấy đối tác đang hoạt động

    OPEN cur_DoiTac;
    FETCH NEXT FROM cur_DoiTac INTO @IDDoiTac;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @InsertedInThisLoop INT = 0;

        -- Chèn dữ liệu cho từng đối tác
        INSERT INTO [GPB_PathoSoft].[dbo].[GPB_Setting_SONGAYTRAKQ_LAME]
        (
            [DVuCode],
            [IDDoiTac],
            [SoNgayTraKQ],
            [BatDau],
            [KetThuc],
            [ApDung],
            [GhiChu],
            [CDate],
            [CHost]
        )
        SELECT 
            DV.[DVuCode],
            @IDDoiTac,
            CASE 
                WHEN DV.[IDLoaiDVu] = 5 THEN 3 
                ELSE 5 
            END,
            GETDATE(),
            NULL,
            1,
            N'Tạo tự động - Loại DV: ' + CAST(DV.[IDLoaiDVu] AS VARCHAR(10)),
            GETDATE(),
            HOST_NAME()
        FROM [GPB_PathoSoft].[dbo].[GPB_DICHVU] AS DV
        WHERE DV.[Xoa] = 0  -- Dịch vụ chưa bị xóa
          AND NOT EXISTS (
              SELECT 1 
              FROM [GPB_PathoSoft].[dbo].[GPB_Setting_SONGAYTRAKQ_LAME] AS S
              WHERE S.[DVuCode] = DV.[DVuCode]
                AND S.[IDDoiTac] = @IDDoiTac
          );

        -- Lưu số bản ghi đã chèn cho đối tác này
        SET @InsertedInThisLoop = @@ROWCOUNT;
        SET @TotalInserted = @TotalInserted + @InsertedInThisLoop;

        INSERT INTO @LogTable (IDDoiTac, SoBanGhi) 
        VALUES (@IDDoiTac, @InsertedInThisLoop);

        -- Lấy đối tác tiếp theo
        FETCH NEXT FROM cur_DoiTac INTO @IDDoiTac;
    END

    CLOSE cur_DoiTac;
    DEALLOCATE cur_DoiTac;

    -- Trả về kết quả tổng hợp
    SELECT 
        'THÀNH CÔNG' AS [KetQua],
        @TotalInserted AS [TongSoBanGhiDaChen],
        COUNT(*) AS [SoDoiTacDaXuLy]
    FROM @LogTable
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER;

    -- (Tùy chọn) Trả chi tiết từng đối tác
    -- SELECT * FROM @LogTable ORDER BY IDDoiTac;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GPB_AUTO_MAP_CO_QUAN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GPB_AUTO_MAP_CO_QUAN]
AS
BEGIN
    SET NOCOUNT ON;

    /* =====================================================
       1. CỔ TỬ CUNG
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'TC_CO'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%CTC%'
         OR nm.ChatBP LIKE N'%kênh%'
         OR nm.ChuanDoan LIKE N'%CTC%'
         OR kq.KQDaiThe_Uni LIKE N'%cổ tử cung%'
		  OR kq.KQDaiThe_Uni LIKE N'%cổ tử%'
      );

    /* =====================================================
       2. THÂN / LÒNG TỬ CUNG
       ===================================================== */
	   UPDATE nm
	SET IDCoQuan = cq.IDCoQuan
	FROM GPB_NHANMAU nm
	LEFT JOIN GPB_KETQUAGPB kq 
		ON nm.SoTieuBan = kq.SoTieuBan
	JOIN GPB_DM_CO_QUAN cq 
		ON cq.MaCoQuan = N'TC_THAN'
	WHERE nm.IDCoQuan IS NULL
	  AND (
			nm.ChatBP      LIKE N'%nội mạc tử cung%'
		 OR nm.ChatBP      LIKE N'%niêm mạc tử cung%'
		 OR nm.ChatBP      LIKE N'%nạo lòng tử cung%'
		 OR nm.ChatBP      LIKE N'%endometrium%'
		 OR nm.ChuanDoan   LIKE N'%nội mạc tử cung%'
		 OR kq.KQDaiThe_Uni LIKE N'%niêm mạc tử cung%'
		 OR kq.KQViThe_Uni  LIKE N'%endometrium%'
	  );


    /* =====================================================
       3. DẠ DÀY – HANG VỊ
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'DD_HANG_VI'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%dạ dày%'
         OR nm.ChatBP LIKE N'%hang vị%'
         OR kq.KQDaiThe_Uni LIKE N'%hang vị%'
         OR kq.KQViThe_Uni LIKE N'%niêm mạc dạ dày%'
      );

    /* =====================================================
       4. ĐẠI TRÀNG – CÁC ĐOẠN
       ===================================================== */

    -- Manh tràng
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'MANH_TRANG'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%manh tràng%'
         OR nm.ChuanDoan LIKE N'%manh tràng%'
         OR kq.KQDaiThe_Uni LIKE N'%manh tràng%'
      );

    -- Đại tràng xuống
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'DAI_TRANG_XUONG'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%đại tràng xuống%'
         OR nm.ChuanDoan LIKE N'%đại tràng xuống%'
         OR kq.KQDaiThe_Uni LIKE N'%đại tràng xuống%'
      );

    -- Sigma
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'DAI_TRANG_SIGMA'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%sigma%'
         OR nm.ChatBP LIKE N'%đại tràng sigma%'
         OR kq.KQDaiThe_Uni LIKE N'%sigma%'
      );

    /* =====================================================
       5. RUỘT NON
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_KETQUAGPB kq ON nm.SoTieuBan = kq.SoTieuBan
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'TA_TRANG'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%tá tràng%'
         OR kq.KQDaiThe_Uni LIKE N'%tá tràng%'
      );

    /* =====================================================
       6. DỊCH CƠ THỂ
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'DICH_MANG_PHOI'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%dịch màng phổi%';


	  UPDATE nm
		SET IDCoQuan = cq.IDCoQuan
		FROM GPB_NHANMAU nm
		JOIN GPB_KETQUAGPB kq 
			ON nm.SoTieuBan = kq.SoTieuBan
		JOIN GPB_DM_CO_QUAN cq 
			ON cq.MaCoQuan = N'DAI_TRANG_CHUNG'
		WHERE nm.IDCoQuan IS NULL
		  AND (
				nm.ChatBP LIKE N'%đại tràng%'
			 OR nm.ChuanDoan LIKE N'%đại tràng%'
		  );
	UPDATE nm
	SET IDCoQuan = cq.IDCoQuan
	FROM GPB_NHANMAU nm
	JOIN GPB_KETQUAGPB kq 
		ON nm.SoTieuBan = kq.SoTieuBan
	JOIN GPB_DM_CO_QUAN cq 
		ON cq.MaCoQuan = N'DA_DAY_CHUNG'
	WHERE nm.IDCoQuan IS NULL
	  AND (
			nm.ChatBP LIKE N'%dạ dày%'
		 OR kq.KQViThe_Uni LIKE N'%niêm mạc dạ dày%'
	  );
	  UPDATE nm
		SET IDCoQuan = cq.IDCoQuan
		FROM GPB_NHANMAU nm
		LEFT JOIN GPB_KETQUAGPB kq 
			ON nm.SoTieuBan = kq.SoTieuBan
		JOIN GPB_DM_CO_QUAN cq 
			ON cq.MaCoQuan = N'TRUC_TRANG'
		WHERE nm.IDCoQuan IS NULL
		  AND (
				nm.ChatBP      LIKE N'%trực tràng%'
			 OR nm.ChatBP      LIKE N'%rectum%'
			 OR nm.ChuanDoan   LIKE N'%trực tràng%'
			 OR nm.ChuanDoan   LIKE N'%ung thư trực tràng%'
			 OR kq.KQDaiThe_Uni LIKE N'%trực tràng%'
			 OR kq.KQViThe_Uni  LIKE N'%niêm mạc trực tràng%'
		  );
UPDATE nm
SET IDCoQuan = cq.IDCoQuan
FROM GPB_NHANMAU nm
JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'TUYEN_VU'
WHERE nm.IDCoQuan IS NULL
  AND (
        nm.ChatBP LIKE N'%vú%'
     OR nm.ChuanDoan LIKE N'%u vú%'
     OR nm.ChuanDoan LIKE N'%bướu vú%'
  );
UPDATE nm
SET IDCoQuan = cq.IDCoQuan
FROM GPB_NHANMAU nm
JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'THUC_QUAN'
WHERE nm.IDCoQuan IS NULL
  AND (
        nm.ChatBP LIKE N'%thực quản%'
     OR nm.ChuanDoan LIKE N'%thực quản%'
  );
  UPDATE GPB_NHANMAU
SET IDCoQuan = (SELECT IDCoQuan FROM GPB_DM_CO_QUAN WHERE MaCoQuan = N'TUYEN_VU')
WHERE IDCoQuan IS NULL
  AND (ChatBP LIKE N'%vú%' OR ChuanDoan LIKE N'%vú%');
/* =====================================================
       1. TUYẾN GIÁP (ưu tiên cao – rõ ràng)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'TUYEN_GIAP'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%tuyến giáp%'
         OR nm.ChatBP LIKE N'%nhân giáp%'
         OR nm.ChuanDoan LIKE N'%tuyến giáp%'
         OR nm.ChuanDoan LIKE N'%bướu giáp%'
      );

    /* =====================================================
       2. VÙNG BẸN (phải đứng trước mô mềm chung)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'VUNG_BEN'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%bẹn%'
         OR nm.ChuanDoan LIKE N'%bẹn%'
      );

    /* =====================================================
       3. VÙNG MÔNG (trước mô mềm chung)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'VUNG_MONG'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%mông%'
         OR nm.ChuanDoan LIKE N'%mông%'
      );

    /* =====================================================
       4. DA (u da, tổn thương da)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'DA'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%da%'
         OR nm.ChuanDoan LIKE N'%u da%'
         OR nm.ChuanDoan LIKE N'%tổn thương da%'
      );

    /* =====================================================
       5. MÔ DƯỚI DA (phải đứng sau DA)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'MO_DUOI_DA'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%dưới da%'
         OR nm.ChuanDoan LIKE N'%dưới da%'
      );

    /* =====================================================
       6. MÔ MỀM (KHÔNG ĐẶC HIỆU – CUỐI CÙNG)
       ===================================================== */
    UPDATE nm
    SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm
    JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan = N'MO_MEM'
    WHERE nm.IDCoQuan IS NULL
      AND (
            nm.ChatBP LIKE N'%mô mềm%'
         OR nm.ChatBP LIKE N'%phần mềm%'
         OR nm.ChuanDoan LIKE N'%mô mềm%'
         OR nm.ChuanDoan LIKE N'%u phần mềm%'
      );
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GPB_FULL_AUTO_MAP_FROM_CHUANDOAN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GPB_FULL_AUTO_MAP_FROM_CHUANDOAN]
AS
BEGIN
    SET NOCOUNT ON;

    /* =====================================================
       1. INSERT NHÓM MÔ TẠNG
    ===================================================== */
    DECLARE @Nhom TABLE (MaNhom NVARCHAR(50), TenNhom NVARCHAR(250));

    INSERT INTO @Nhom VALUES
    ('HO_HAP', N'Hệ hô hấp'),
    ('TIEU_HOA', N'Hệ tiêu hóa'),
    ('SINH_DUC_NU', N'Hệ sinh dục nữ'),
    ('SINH_DUC_NAM', N'Hệ sinh dục nam'),
    ('NOI_TIET', N'Hệ nội tiết'),
    ('HE_BACH_HUYET', N'Hệ bạch huyết'),
    ('TAI_MUI_HONG', N'Tai mũi họng'),
    ('HE_TIET_NIEU', N'Hệ tiết niệu'),
    ('DA_PHAN_MEM', N'Da – mô mềm'),
    ('DICH_CO_THE', N'Dịch cơ thể');

    INSERT INTO GPB_DM_NHOM_CO_QUAN (MaNhom, TenNhom, TinhTrang)
    SELECT n.MaNhom, n.TenNhom, 1
    FROM @Nhom n
    WHERE NOT EXISTS (
        SELECT 1 FROM GPB_DM_NHOM_CO_QUAN x WHERE x.MaNhom = n.MaNhom
    );

    /* =====================================================
       2. INSERT MÔ / TẠNG THIẾU
    ===================================================== */
    DECLARE @CQ TABLE (Ma NVARCHAR(50), Ten NVARCHAR(250), MaNhom NVARCHAR(50));

    INSERT INTO @CQ VALUES
    ('PHOI', N'Phổi', 'HO_HAP'),
    ('PHE_QUAN', N'Phế quản', 'HO_HAP'),
    ('MANG_PHOI', N'Màng phổi', 'HO_HAP'),
    ('DICH_MANG_PHOI', N'Dịch màng phổi', 'DICH_CO_THE'),

    ('DA_DAY', N'Dạ dày', 'TIEU_HOA'),
    ('RUOT_THUA', N'Ruột thừa', 'TIEU_HOA'),
    ('GAN', N'Gan', 'TIEU_HOA'),
    ('TUI_MAT', N'Túi mật', 'TIEU_HOA'),
    ('HOI_TRANG', N'Hồi tràng', 'TIEU_HOA'),

    ('CO_TU_CUNG', N'Cổ tử cung', 'SINH_DUC_NU'),
    ('THAN_TU_CUNG', N'Thân tử cung', 'SINH_DUC_NU'),
    ('AM_DAO', N'Âm đạo', 'SINH_DUC_NU'),
    ('AM_HO', N'Âm hộ', 'SINH_DUC_NU'),
    ('BUONG_TRUNG', N'Buồng trứng', 'SINH_DUC_NU'),
    ('VOI_TC', N'Vòi tử cung', 'SINH_DUC_NU'),
    ('PHAN_PHU', N'Phần phụ', 'SINH_DUC_NU'),

    ('ONG_DAN_TINH', N'Ống dẫn tinh', 'SINH_DUC_NAM'),
    ('DUONG_VAT', N'Dương vật', 'SINH_DUC_NAM'),

    ('TUYEN_GIAP', N'Tuyến giáp', 'NOI_TIET'),

    ('HACH_BACH_HUYET', N'Hạch bạch huyết', 'HE_BACH_HUYET'),

    ('XOANG_HAM', N'Xoang hàm', 'TAI_MUI_HONG'),
    ('XOANG_LE', N'Xoang lê', 'TAI_MUI_HONG'),
    ('LUOI', N'Lưỡi', 'TAI_MUI_HONG'),
    ('THANH_QUAN', N'Thanh quản', 'TAI_MUI_HONG'),

    ('BANG_QUANG', N'Bàng quang', 'HE_TIET_NIEU'),

    ('MO_MEM', N'Mô mềm', 'DA_PHAN_MEM');

    INSERT INTO GPB_DM_CO_QUAN (MaCoQuan, TenCoQuan, IDNhomCoQuan, TinhTrang)
    SELECT c.Ma, c.Ten, n.IDNhomCoQuan, 1
    FROM @CQ c
    JOIN GPB_DM_NHOM_CO_QUAN n ON n.MaNhom = c.MaNhom
    WHERE NOT EXISTS (
        SELECT 1 FROM GPB_DM_CO_QUAN x WHERE x.MaCoQuan = c.Ma
    );

    /* =====================================================
       3. UPDATE MAPPING THEO CHẨN ĐOÁN / CHATBP / ĐẠI THỂ
    ===================================================== */

    -- PHỔI
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='PHOI'
    WHERE nm.IDCoQuan IS NULL
      AND (nm.ChuanDoan LIKE N'%phổi%' OR nm.ChatBP LIKE N'%phổi%');

    -- PHẾ QUAN
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='PHE_QUAN'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%phế quản%';

    -- DỊCH MÀNG PHỔI
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='DICH_MANG_PHOI'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%dịch màng phổi%';

    -- DẠ DÀY
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='DA_DAY'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%dạ dày%';

    -- RUỘT THỪA
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='RUOT_THUA'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%ruột thừa%';

    -- TUYẾN GIÁP
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='TUYEN_GIAP'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%giáp%';

    -- HẠCH
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='HACH_BACH_HUYET'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%hạch%';

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GPB_HCDM_NHASANXUAT_INSERT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GPB_HCDM_NHASANXUAT_INSERT]
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT = 0,
    @DiaChi NVARCHAR(255) = NULL,
    @SoDienThoai VARCHAR(20) = NULL,
    @Email VARCHAR(255) = NULL,
    @MaSoThue VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaNhaSanXuat NVARCHAR(50);
    DECLARE @MaxNumber INT;

    -- Validate
    IF ISNULL(LTRIM(RTRIM(@TenNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Tên nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    IF @TrangThai NOT IN (0,1)
    BEGIN
        RAISERROR(N'Trạng thái chỉ được phép là 0 hoặc 1.', 16, 1);
        RETURN;
    END

    /* =====================================================
       Lấy số thứ tự lớn nhất hiện tại
       ===================================================== */
    SELECT @MaxNumber = MAX(
        TRY_CAST(SUBSTRING(MaNhaSanXuat, 4, LEN(MaNhaSanXuat)) AS INT)
    )
    FROM dbo.GPB_HCDM_NHASANXUAT
    WHERE MaNhaSanXuat LIKE 'NSX%';

    -- Nếu chưa có dữ liệu
    IF @MaxNumber IS NULL
        SET @MaxNumber = 0;

    SET @MaxNumber = @MaxNumber + 1;

    /* =====================================================
       Format mã: NSX0001
       ===================================================== */
    SET @MaNhaSanXuat = 'NSX' + RIGHT('0000' + CAST(@MaxNumber AS VARCHAR), 4);

    /* =====================================================
       Insert
       ===================================================== */
    INSERT INTO dbo.GPB_HCDM_NHASANXUAT
    (
        MaNhaSanXuat,
        TenNhaSanXuat,
        TrangThai,
        DiaChi,
        SoDienThoai,
        Email,
        MaSoThue
    )
    VALUES
    (
        @MaNhaSanXuat,
        @TenNhaSanXuat,
        @TrangThai,
        @DiaChi,
        @SoDienThoai,
        @Email,
        @MaSoThue
    );

    -- Trả về mã vừa tạo
    SELECT 
        @MaNhaSanXuat AS MaNhaSanXuat,
        N'Thêm nhà sản xuất thành công.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GPB_MAP_FROM_CHANDOAN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GPB_MAP_FROM_CHANDOAN]
AS
BEGIN
    SET NOCOUNT ON;

    /* =========================
       1. INSERT CƠ QUAN THIẾU
    ========================= */

    DECLARE @CQ TABLE (Ma NVARCHAR(50), Ten NVARCHAR(250), MaNhom NVARCHAR(50));

    INSERT INTO @CQ VALUES
    ('TU_CUNG', N'Tử cung', 'SINH_DUC_NU'),
    ('RUOT_NON', N'Ruột non', 'TIEU_HOA'),
    ('RUOT_THUA', N'Ruột thừa', 'TIEU_HOA'),
    ('TUI_MAT', N'Túi mật', 'TIEU_HOA'),
    ('XOANG', N'Xoang', 'TMH'),
    ('VOM_HONG', N'Vòm họng', 'TMH'),
    ('AMIDAN', N'Amidan', 'TMH'),
    ('HOC_MUI', N'Hốc mũi', 'TMH'),
    ('TUYEN_GIAP', N'Tuyến giáp', 'NOI_TIET'),
    ('TUYEN_MANG_TAI', N'Tuyến mang tai', 'NOI_TIET'),
    ('BANG_QUANG', N'Bàng quang', 'TIET_NIEU'),
    ('NIEU_QUAN', N'Niệu quản', 'TIET_NIEU'),
    ('SAU_PHUC_MAC', N'Sau phúc mạc', 'KHAC'),
    ('MANG_PHOI', N'Màng phổi', 'HO_HAP'),
    ('MANG_NGOAI_TIM', N'Màng ngoài tim', 'TIM_MACH'),
    ('THUNG_TINH', N'Thừng tinh', 'SINH_DUC_NAM');

    INSERT INTO GPB_DM_CO_QUAN (MaCoQuan, TenCoQuan, IDNhomCoQuan, TinhTrang)
    SELECT c.Ma, c.Ten, n.IDNhomCoQuan, 1
    FROM @CQ c
    JOIN GPB_DM_NHOM_CO_QUAN n ON n.MaNhom = c.MaNhom
    WHERE NOT EXISTS (
        SELECT 1 FROM GPB_DM_CO_QUAN x WHERE x.MaCoQuan = c.Ma
    );

    /* =========================
       2. UPDATE MAP TỪ CHẨN ĐOÁN
    ========================= */

    -- DẠ DÀY
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='DA_DAY'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%vị%';

    -- ĐẠI TRÀNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='DAI_TRANG'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%ĐT%';

    -- VÒI TỬ CUNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='VOI_TC'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%ngoài TC%';

    -- BUỒNG TRỨNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='BUONG_TRUNG'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%buồng trứng%';

    -- TUYẾN GIÁP
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='TUYEN_GIAP'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%thùy%';

    -- PHỔI
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='PHOI'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChuanDoan LIKE N'%phổi%';

END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GPB_MAP_FROM_CHATBP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GPB_MAP_FROM_CHATBP]
AS
BEGIN
    SET NOCOUNT ON;

    /* ===============================
       1. INSERT MÔ / TẠNG THIẾU
    =============================== */

    DECLARE @CQ TABLE (Ma NVARCHAR(50), Ten NVARCHAR(250), MaNhom NVARCHAR(50));

    INSERT INTO @CQ VALUES
    ('MO_MEM', N'Mô mềm', 'DA_PHAN_MEM'),
    ('CO_TU_CUNG', N'Cổ tử cung', 'SINH_DUC_NU'),
    ('NOI_MAC_TC', N'Nội mạc tử cung', 'SINH_DUC_NU'),
    ('AM_DAO', N'Âm đạo', 'SINH_DUC_NU'),
    ('PHAN_PHU', N'Phần phụ tử cung', 'SINH_DUC_NU'),
    ('VOI_TC', N'Vòi tử cung', 'SINH_DUC_NU'),
    ('BUONG_TRUNG', N'Buồng trứng', 'SINH_DUC_NU'),
    ('ONG_DAN_TINH', N'Ống dẫn tinh', 'SINH_DUC_NAM'),
    ('DUONG_VAT', N'Dương vật', 'SINH_DUC_NAM'),
    ('DA_DAY', N'Dạ dày', 'TIEU_HOA'),
    ('DAI_TRANG', N'Đại tràng', 'TIEU_HOA'),
    ('GAN', N'Gan', 'TIEU_HOA'),
    ('DICH_O_BUNG', N'Dịch ổ bụng', 'DICH_CO_THE'),
    ('DICH_CO_THE', N'Dịch cơ thể', 'DICH_CO_THE');

    INSERT INTO GPB_DM_CO_QUAN (MaCoQuan, TenCoQuan, IDNhomCoQuan, TinhTrang)
    SELECT c.Ma, c.Ten, n.IDNhomCoQuan, 1
    FROM @CQ c
    JOIN GPB_DM_NHOM_CO_QUAN n ON n.MaNhom = c.MaNhom
    WHERE NOT EXISTS (
        SELECT 1 FROM GPB_DM_CO_QUAN x WHERE x.MaCoQuan = c.Ma
    );

    /* ===============================
       2. UPDATE MAPPING THEO CHATBP
    =============================== */

    -- CỔ TỬ CUNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='CO_TU_CUNG'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%Cổ%';

    -- NỘI MẠC TC
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='NOI_MAC_TC'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%Nội mạc%';

    -- ÂM ĐẠO
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='AM_DAO'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%Âm đạo%';

    -- BUỒNG TRỨNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='BUONG_TRUNG'
    WHERE nm.IDCoQuan IS NULL
      AND (nm.ChatBP LIKE N'%Buồng trứng%' OR nm.ChatBP LIKE N'%OVARIAN%');

    -- VÒI TC
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='VOI_TC'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%Ống dẫn trứng%';

    -- DỊCH Ổ BỤNG
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='DICH_O_BUNG'
    WHERE nm.IDCoQuan IS NULL
      AND nm.ChatBP LIKE N'%dịch ổ bụng%';

    -- MÔ MỀM
    UPDATE nm SET IDCoQuan = cq.IDCoQuan
    FROM GPB_NHANMAU nm JOIN GPB_DM_CO_QUAN cq ON cq.MaCoQuan='MO_MEM'
    WHERE nm.IDCoQuan IS NULL
      AND (
          nm.ChatBP LIKE N'%vùng%' OR
          nm.ChatBP LIKE N'%mỏm cắt%' OR
          nm.ChatBP LIKE N'%mô xơ%'
      );

END;
GO
/****** Object:  StoredProcedure [dbo].[sp_HC_DanhmucDonvitinh_GetByCapAndTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_HC_DanhmucDonvitinh_GetByCapAndTrangThai]
    @CapDonViTinh INT = NULL,
    @TrangThai INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        MaDonViTinh,
        TenDonViTinh,
        CapDonViTinh,
        TrangThai,
        MoTa
    FROM GPB_HCDM_DONVITINH
    WHERE 
        (@CapDonViTinh IS NULL OR CapDonViTinh = @CapDonViTinh)
        AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaDonViTinh;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_HC_DanhmucPhanloai_GetAll]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_HC_DanhmucPhanloai_GetAll]
AS
BEGIN
    SELECT MaPhanLoai, TenPhanLoai, MaPrefix, TrangThai
    FROM GPB_HCDM_PHANLOAI
    WHERE TrangThai = 1;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Insert_Setting_SoNgayTraKQ_ByDoiTac]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_Insert_Setting_SoNgayTraKQ_ByDoiTac]
    @IDDoiTac INT = NULL  -- Nếu NULL: chạy cho tất cả đối tác, nếu có giá trị: chỉ chạy cho đối tác đó
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra đối tác tồn tại (nếu truyền vào)
    IF @IDDoiTac IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM [GPB_PathoSoft].[dbo].[GPB_SYS_DOITAC] WHERE [IDDoiTac] = @IDDoiTac)
        BEGIN
            RAISERROR('Đối tác với IDDoiTac = %d không tồn tại.', 16, 1, @IDDoiTac);
            RETURN;
        END
    END

    -- Bắt đầu INSERT
    INSERT INTO [GPB_PathoSoft].[dbo].[GPB_Setting_SONGAYTRAKQ_LAME]
    (
        [DVuCode],
        [IDDoiTac],
        [SoNgayTraKQ],
        [BatDau],
        [KetThuc],
        [ApDung],
        [GhiChu],
        [CDate],
        [CHost]
    )
    SELECT 
        DV.[DVuCode],
        DT.[IDDoiTac],
        CASE 
            WHEN DV.[IDLoaiDVu] = 5 THEN 3 
            ELSE 5 
        END AS [SoNgayTraKQ],
        GETDATE() AS [BatDau],           -- Bắt đầu áp dụng từ hôm nay
        NULL AS [KetThuc],               -- Không giới hạn kết thúc
        1 AS [ApDung],                   -- 1 = Đang áp dụng
        N'Tạo tự động theo loại dịch vụ' AS [GhiChu],
        GETDATE() AS [CDate],
        HOST_NAME() AS [CHost]
    FROM [GPB_PathoSoft].[dbo].[GPB_DICHVU] AS DV
    CROSS JOIN [GPB_PathoSoft].[dbo].[GPB_SYS_DOITAC] AS DT
    WHERE 
        DV.[Xoa] = 0  -- Chỉ lấy dịch vụ còn hoạt động
        AND DT.[TrangThai] = 1  -- Chỉ lấy đối tác đang hoạt động
        AND (@IDDoiTac IS NULL OR DT.[IDDoiTac] = @IDDoiTac)  -- Lọc theo đối tác nếu cần
        AND NOT EXISTS (
            -- Tránh chèn trùng
            SELECT 1 
            FROM [GPB_PathoSoft].[dbo].[GPB_Setting_SONGAYTRAKQ_LAME] AS S
            WHERE S.[DVuCode] = DV.[DVuCode]
              AND S.[IDDoiTac] = DT.[IDDoiTac]
        );

    -- Trả về số bản ghi đã chèn
    DECLARE @RowsInserted INT = @@ROWCOUNT;

    SELECT 
        'Thành công' AS [KetQua],
        @RowsInserted AS [SoBanGhiDaChen],
        CASE 
            WHEN @IDDoiTac IS NULL THEN 'Tất cả đối tác'
            ELSE 'Đối tác ID = ' + CAST(@IDDoiTac AS VARCHAR(10))
        END AS [PhạmVi]
    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER;

END-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
/****** Object:  StoredProcedure [dbo].[sp_Restore_GPB_NHANMAU_ByLogID]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_Restore_GPB_NHANMAU_ByLogID]
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ActionType VARCHAR(10);

    SELECT @ActionType = L.ActionType
    FROM GPB_NHANMAU_LOG L
    WHERE L.LogID = @LogID;

    IF @ActionType IS NULL
    BEGIN
        RAISERROR (N'Không tìm thấy LogID', 16, 1);
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRAN;

        /* =========================
           UPDATE
        ========================= */
        IF @ActionType = 'UPDATE'
        BEGIN
            UPDATE NM
            SET
                NM.IDChiTietChiDinh = J.IDChiTietChiDinh,
                NM.SoHS           = J.SoHS,
                NM.SoBN           = J.SoBN,
                NM.DVuCode        = J.DVuCode,
                NM.SoNhapVien     = J.SoNhapVien,
                NM.LoaiBN         = J.LoaiBN,
                NM.HoTen          = J.HoTen,
                NM.NamSinh        = J.NamSinh,
                NM.GioiTinh       = J.GioiTinh,
                NM.DiaChi         = J.DiaChi,
                NM.Nghe           = J.Nghe,
                NM.NgayLayMau     = J.NgayLayMau,
                NM.NgayNhan       = J.NgayNhan,
                NM.ChuanDoan      = J.ChuanDoan,
                NM.PPMo           = J.PPMo,
                NM.DViChiDinh     = J.DViChiDinh,
                NM.PTVien         = J.PTVien,
                NM.bKetQua1       = J.bKetQua1,
                NM.bKetQua2       = J.bKetQua2,
                NM.DViThucHien    = J.DViThucHien,
                NM.BSiChiDinh     = J.BSiChiDinh,
                NM.SoXanh         = J.SoXanh,
                NM.IDDViGuiMau    = J.IDDViGuiMau,
                NM.SoTien         = J.SoTien,
                NM.iddonviksk     = J.iddonviksk,
                NM.Tuoi           = J.Tuoi,
                NM.LanMo          = J.LanMo,
                NM.ChatBP         = J.ChatBP,
                NM.DienThoai      = J.DienThoai,
                NM.NgayGioCDMau   = J.NgayGioCDMau,
                NM.SlgMau         = J.SlgMau,
                NM.DDCoDinhMau    = J.DDCoDinhMau,
                NM.Slg            = J.Slg,
                NM.NgayDongTien   = J.NgayDongTien,
                NM.Para           = J.Para,
                NM.IDDoiTac       = J.IDDoiTac,
                NM.DonGia         = J.DonGia,
                NM.DoiTuong       = J.DoiTuong,
                NM.IDNhanVienSale = J.IDNhanVienSale,
                NM.TyleCK         = J.TyleCK,
                NM.DienGiaiPPMo   = J.DienGiaiPPMo,
                NM.IDMarker       = J.IDMarker,
                NM.isScanedFile   = J.isScanedFile,
                NM.UpdDate        = GETDATE(),
                NM.UpdHost        = 'RESTORE_FROM_LOG',
                NM.UpdVer         = 'ROLLBACK'
            FROM GPB_NHANMAU NM
            INNER JOIN GPB_NHANMAU_LOG L
                ON NM.SoTieuBan = L.SoTieuBan
            CROSS APPLY OPENJSON(L.DataOld)
            WITH (
                SoTieuBan       NVARCHAR(50),
                IDChiTietChiDinh BIGINT,
                SoHS            NVARCHAR(50),
                SoBN            NVARCHAR(50),
                DVuCode         NVARCHAR(50),
                SoNhapVien      NVARCHAR(50),
                LoaiBN          INT,
                HoTen           NVARCHAR(255),
                NamSinh         INT,
                GioiTinh        BIT,
                DiaChi          NVARCHAR(500),
                Nghe            NVARCHAR(255),
                NgayLayMau      DATE,
                NgayNhan        DATE,
                ChuanDoan       NVARCHAR(500),
                PPMo            NVARCHAR(50),
                DViChiDinh      NVARCHAR(50),
                PTVien          NVARCHAR(50),
                bKetQua1        INT,
                bKetQua2        INT,
                DViThucHien     NVARCHAR(50),
                BSiChiDinh      NVARCHAR(50),
                SoXanh          NVARCHAR(50),
                IDDViGuiMau     NVARCHAR(50),
                SoTien          MONEY,
                iddonviksk     INT,
                Tuoi            INT,
                LanMo           INT,
                ChatBP          NVARCHAR(255),
                DienThoai       NVARCHAR(50),
                NgayGioCDMau    DATETIME,
                SlgMau          INT,
                DDCoDinhMau     INT,
                Slg             INT,
                NgayDongTien    DATE,
                Para            NVARCHAR(255),
                IDDoiTac        INT,
                DonGia          MONEY,
                DoiTuong        INT,
                IDNhanVienSale  INT,
                TyleCK          FLOAT,
                DienGiaiPPMo    NVARCHAR(500),
                IDMarker        NVARCHAR(50),
                isScanedFile    BIT
            ) J
            WHERE L.LogID = @LogID;
        END

        /* =========================
           DELETE → INSERT
        ========================= */
        ELSE IF @ActionType = 'DELETE'
        BEGIN
            INSERT INTO GPB_NHANMAU (
                SoTieuBan, IDChiTietChiDinh, SoHS, SoBN, DVuCode, SoNhapVien, LoaiBN, HoTen,
                NamSinh, GioiTinh, DiaChi, Nghe, NgayLayMau, NgayNhan,
                ChuanDoan, PPMo, DViChiDinh, PTVien, bKetQua1, bKetQua2,
                DViThucHien, BSiChiDinh, SoXanh, IDDViGuiMau, SoTien,
                iddonviksk, Tuoi, LanMo, ChatBP, DienThoai, NgayGioCDMau,
                SlgMau, DDCoDinhMau, Slg, NgayDongTien, Para, IDDoiTac,
                DonGia, DoiTuong, CDate, CHost, CVer,
                IDNhanVienSale, TyleCK, DienGiaiPPMo, IDMarker, isScanedFile
            )
            SELECT
                J.SoTieuBan, J.IDChiTietChiDinh, J.SoHS, J.SoBN, J.DVuCode, J.SoNhapVien, J.LoaiBN, J.HoTen,
                J.NamSinh, J.GioiTinh, J.DiaChi, J.Nghe, J.NgayLayMau, J.NgayNhan,
                J.ChuanDoan, J.PPMo, J.DViChiDinh, J.PTVien, J.bKetQua1, J.bKetQua2,
                J.DViThucHien, J.BSiChiDinh, J.SoXanh, J.IDDViGuiMau, J.SoTien,
                J.iddonviksk, J.Tuoi, J.LanMo, J.ChatBP, J.DienThoai, J.NgayGioCDMau,
                J.SlgMau, J.DDCoDinhMau, J.Slg, J.NgayDongTien, J.Para, J.IDDoiTac,
                J.DonGia, J.DoiTuong, GETDATE(), 'RESTORE_FROM_LOG', 'ROLLBACK',
                J.IDNhanVienSale, J.TyleCK, J.DienGiaiPPMo, J.IDMarker, J.isScanedFile
            FROM GPB_NHANMAU_LOG L
            CROSS APPLY OPENJSON(L.DataOld)
            WITH (
                SoTieuBan       NVARCHAR(50),
                IDChiTietChiDinh BIGINT,
                SoHS            NVARCHAR(50),
                SoBN            NVARCHAR(50),
                DVuCode         NVARCHAR(50),
                SoNhapVien      NVARCHAR(50),
                LoaiBN          INT,
                HoTen           NVARCHAR(255),
                NamSinh         INT,
                GioiTinh        BIT,
                DiaChi          NVARCHAR(500),
                Nghe            NVARCHAR(255),
                NgayLayMau      DATE,
                NgayNhan        DATE,
                ChuanDoan       NVARCHAR(500),
                PPMo            NVARCHAR(50),
                DViChiDinh      NVARCHAR(50),
                PTVien          NVARCHAR(50),
                bKetQua1        INT,
                bKetQua2        INT,
                DViThucHien     NVARCHAR(50),
                BSiChiDinh      NVARCHAR(50),
                SoXanh          NVARCHAR(50),
                IDDViGuiMau     NVARCHAR(50),
                SoTien          MONEY,
                iddonviksk     INT,
                Tuoi            INT,
                LanMo           INT,
                ChatBP          NVARCHAR(255),
                DienThoai       NVARCHAR(50),
                NgayGioCDMau    DATETIME,
                SlgMau          INT,
                DDCoDinhMau     INT,
                Slg             INT,
                NgayDongTien    DATE,
                Para            NVARCHAR(255),
                IDDoiTac        INT,
                DonGia          MONEY,
                DoiTuong        INT,
                IDNhanVienSale  INT,
                TyleCK          FLOAT,
                DienGiaiPPMo    NVARCHAR(500),
                IDMarker        NVARCHAR(50),
                isScanedFile    BIT
            ) J
            WHERE L.LogID = @LogID
              AND NOT EXISTS (
                  SELECT 1
                  FROM GPB_NHANMAU NM2
                  WHERE NM2.SoTieuBan = J.SoTieuBan
              );
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_check_User]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_check_User]
@UserID AS varchar(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		UserID
		,MatKhau
		,TenUser
		,Cdate
	FROM 
		dbo.GPB_User
	WHERE 
		UserID  = @UserID
END

GO
/****** Object:  StoredProcedure [dbo].[usp_check_User_MK]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_check_User_MK]
@UserID AS varchar(50),
@MatKhau AS VARCHAR(250)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SELECT 
		UserID
		,MatKhau
		,TenUser
		,Cdate
	FROM 
		dbo.GPB_User
	WHERE 
		UserID  = @UserID
		AND MatKhau = @MatKhau
END

GO
/****** Object:  StoredProcedure [dbo].[usp_DonDatHang_CheckExists]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_DonDatHang_CheckExists]
(
    @MaDonDatHang NVARCHAR(50),
    @IsExists BIT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.GPB_HC_DONDATHANG
        WHERE MaDonDatHang = @MaDonDatHang
    )
        SET @IsExists = 1;
    ELSE
        SET @IsExists = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_DonDatHang_UpdateTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_DonDatHang_UpdateTrangThai]
(
    @MaDonDatHang NVARCHAR(50),
    @TrangThaiMoi INT,
    @NguoiThucHien NVARCHAR(50),
    @ResultCode INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Kiểm tra tồn tại
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.GPB_HC_DONDATHANG
        WHERE MaDonDatHang = @MaDonDatHang
    )
    BEGIN
        SET @ResultCode = -1;
        RETURN;
    END

    -- 2. Kiểm tra trạng thái hợp lệ
    IF @TrangThaiMoi NOT IN (0,1,2,3,4,5)
    BEGIN
        SET @ResultCode = -2;
        RETURN;
    END

    -- 3. Update trạng thái
    UPDATE dbo.GPB_HC_DONDATHANG
    SET TrangThai = @TrangThaiMoi,
        NguoiDuyet = CASE 
                        WHEN @TrangThaiMoi IN (2,4,5) THEN @NguoiThucHien
                        ELSE NguoiDuyet
                     END,
        NgayDuyet = CASE 
                        WHEN @TrangThaiMoi IN (2,4,5) THEN CAST(GETDATE() AS DATE)
                        ELSE NgayDuyet
                    END
    WHERE MaDonDatHang = @MaDonDatHang;

    SET @ResultCode = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_Get_GPB_KETQUAGPB_Current]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[usp_Get_GPB_KETQUAGPB_Current]
    @SoTieuBan VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [SoTieuBan],
        [Lan],
        [SoBN],
        [KQDaiThe],
        [KQDaiThe_Uni],
        NgayCat
        -- Thêm các cột khác nếu cần
    FROM [dbo].[GPB_KETQUAGPB]
    WHERE 
        (@SoTieuBan IS NULL OR [SoTieuBan] = @SoTieuBan)
    ORDER BY [SoTieuBan], [Lan];
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_Get_GPB_KETQUAGPB_Log]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[usp_Get_GPB_KETQUAGPB_Log]
    @SoTieuBan VARCHAR(20) = NULL,
    @ActionType VARCHAR(10) = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [LogID],
        [SoTieuBan],
        [Lan],
        [ActionType],
        [ActionTime],
        [ActionByUser],
        [ActionByHost],
        [ActionByApp],
        [DataOld]
    FROM [dbo].[GPB_KETQUAGPB_LOG]
    WHERE 
        (@SoTieuBan IS NULL OR [SoTieuBan] = @SoTieuBan)
        AND (@ActionType IS NULL OR [ActionType] = @ActionType)
        AND (@StartDate IS NULL OR [ActionTime] >= @StartDate)
        AND (@EndDate IS NULL OR [ActionTime] <= @EndDate)
    ORDER BY [ActionTime] DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_AddOrUpdateDescription]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
   4. Extended properties helper
   ========================================================= */
CREATE   PROCEDURE [dbo].[usp_GPB_AddOrUpdateDescription]
    @SchemaName SYSNAME,
    @TableName SYSNAME,
    @ColumnName SYSNAME = NULL,
    @Description NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;
    IF @ColumnName IS NULL
    BEGIN
        IF EXISTS (
            SELECT 1 FROM sys.extended_properties ep
            JOIN sys.tables t ON ep.major_id = t.object_id
            JOIN sys.schemas s ON t.schema_id = s.schema_id
            WHERE ep.name = N'MS_Description' AND s.name = @SchemaName AND t.name = @TableName AND ep.minor_id = 0
        )
            EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=@Description,
                @level0type=N'SCHEMA', @level0name=@SchemaName,
                @level1type=N'TABLE',  @level1name=@TableName;
        ELSE
            EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=@Description,
                @level0type=N'SCHEMA', @level0name=@SchemaName,
                @level1type=N'TABLE',  @level1name=@TableName;
    END
    ELSE
    BEGIN
        IF EXISTS (
            SELECT 1 FROM sys.extended_properties ep
            JOIN sys.tables t ON ep.major_id = t.object_id
            JOIN sys.schemas s ON t.schema_id = s.schema_id
            JOIN sys.columns c ON c.object_id = t.object_id AND c.column_id = ep.minor_id
            WHERE ep.name = N'MS_Description' AND s.name = @SchemaName AND t.name = @TableName AND c.name = @ColumnName
        )
            EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=@Description,
                @level0type=N'SCHEMA', @level0name=@SchemaName,
                @level1type=N'TABLE',  @level1name=@TableName,
                @level2type=N'COLUMN', @level2name=@ColumnName;
        ELSE
            EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=@Description,
                @level0type=N'SCHEMA', @level0name=@SchemaName,
                @level1type=N'TABLE',  @level1name=@TableName,
                @level2type=N'COLUMN', @level2name=@ColumnName;
    END
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCDoanhThu_ALL]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 --usp_GPB_BCDoanhThu_ALL  '2025-06-22','2025-07-22'
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCDoanhThu_ALL]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)

AS
BEGIN
-- =============================================
SELECT										
	 xn.DVuCode	
	,xn.SoTien 				                    
	,xn.LoaiBN
	,sum(xn.Slg) Slg
	,sum(xn.SlgMau) SlgMau
	,dv.TenDV_Short TenDVu	
	,xn.DonGia					

	--,dvg.TenDonVi					        
	,sum( xn.Slg * xn.SoTien ) AS ThanhTien
	,dt.TenDoiTac
	,UPPER(dt.FullName) FullName
	
FROM											
	dbo.GPB_NHANMAU xn	
	inner JOIN dbo.GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode
	left join dbo.GPB_SYS_DOITAC dt
				on xn.IDDoiTac = dt.IDDoiTac
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay	

GROUP BY
	xn.DVuCode
	,xn.SoTien 				                    
	,xn.LoaiBN									
	,xn.SoNhapVien	
	,dv.TenDV_Short	
	,xn.DonGia								
	
	,dt.TenDoiTac
	,dt.FullName
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCDoanhThu_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_BCDoanhThu_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10)
AS
BEGIN
	SELECT
		ROW_NUMBER() OVER (ORDER BY xn.DVuCode, SoTieuBan) AS STT,
		xn.SoHS,
		xn.SoBN,
		xn.SoTieuBan,
		xn.HoTen,
		xn.NamSinh,
		xn.GioiTinh,
		IIF(GioiTinh = 1, N'Nam', N'Nữ') AS gioi,

		-- Định dạng ngày dd/MM/yyyy
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,
		xn.LoaiBN,
		gd.TenDVu,
		xn.DonGia AS DonGia,
		xn.Slg,
		xn.SlgMau AS SlgMau,
		xn.DVuCode,

		-- Định dạng ngày dd/MM/yyyy
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,
		CONVERT(VARCHAR(10), xn.NgayKetQua, 103) AS NgayKQ,

		0 AS bKQ,
		'' AS KQDaiThe,
		'' AS KQViThe,
		xn.ChatBP,
		xn.Slg * xn.DonGia AS ThanhTien,
		dt.TenDoiTac,
		dt.FullName
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd 
			ON gd.DVuCode = xn.DVuCode	
		LEFT JOIN dbo.GPB_SYS_DOITAC dt
			ON xn.IDDoiTac = dt.IDDoiTac	
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
	ORDER BY 
		xn.DVuCode,
		xn.SoTieuBan;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCDoanhThu_DoiTac]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE [dbo].[usp_GPB_BCDoanhThu_DoiTac]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)

AS
BEGIN
-- =============================================
SELECT										
	 xn.DVuCode	
	,xn.SoTien 				                    
	,xn.LoaiBN
	,sum(xn.Slg) Slg
	,sum(xn.SlgMau) SlgMau
	,dv.TenDVu	
	,xn.DonGia					
	,xn.IDDViGuiMau		
	--,dvg.TenDonVi					        
	,sum( xn.Slg * xn.SoTien ) AS ThanhTien
	,dt.TenDoiTac
	,dt.FullName
FROM											
	dbo.GPB_NHANMAU xn	
	inner JOIN dbo.GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode
	left join dbo.GPB_SYS_DOITAC dt
				on xn.IDDoiTac = dt.IDDoiTac	
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay	

GROUP BY
	xn.DVuCode
	,xn.SoTien 				                    
	,xn.LoaiBN									
	,xn.SoNhapVien	
	,dv.TenDVu	
	,xn.DonGia								
	,xn.IDDViGuiMau	
	,dt.TenDoiTac
	,dt.FullName
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_BSCD]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_BSCD]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@IDBSCD VARCHAR(50)
AS
BEGIN
-- =============================================
--slg GPB + FNA								
SELECT										
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia	
	,sum(xn.Slg) Slg						    
	,sum(xn.SlgMau) SlgMau
	,sum(xn.DonGia * xn.Slg)  AS ThanhTien
FROM											
	GPB_NHANMAU xn
	INNER JOIN GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode	
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay	
	AND xn.PTVien	=	@IDBSCD
GROUP BY
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia
						
									

-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_BSTH]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_BSTH]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@IDBSTH VARCHAR(50)
AS
BEGIN
-- =============================================
--slg GPB + FNA								
SELECT										
	 xn.DVuCode	
	,dv.TenDVu
	,sum(xn.Slg) Slg		
	,sum(xn.SlgMau) SlgMau
	,xn.DonGia	
	,sum(xn.DonGia* xn.Slg)  AS ThanhTien
FROM											
	GPB_NHANMAU xn							
	INNER JOIN GPB_KETQUAGPB kq 				
				ON kq.SoTieuBan = xn.SoTieuBan	
	INNER JOIN GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode		
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay
	AND kq.IDBacSiTH	=	@IDBSTH	
GROUP BY
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia	
UNION ALL									
--slg PAP	                            	
SELECT										
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia	
	,sum(xn.Slg) Slg		
	,sum(xn.SlgMau) SlgMau
	,sum(xn.DonGia* xn.Slg)  AS ThanhTien								
FROM											
	GPB_NHANMAU xn							
	INNER JOIN GPB_KQBENHPAP kq 				
				ON kq.SoPhieu = xn.SoBN			
				AND kq.SoTieuBan = xn.SoTieuBan	
	INNER JOIN GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode		
				AND dv.Xoa	= 0					

WHERE 										
	xn.NgayNhan		>=	@tungay	
	AND xn.NgayNhan	<=	@denngay
	AND kq.BSTH		=	@IDBSTH	
GROUP BY
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia							


ORDER BY 									
	DVuCode										
							

-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_DocPAP_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_DocPAP_CT]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@MaBS VARCHAR(50) 
AS
BEGIN
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen    
		,xn.DiaChi
		,xn.NamSinh	                       
		
		, CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia as DonGia          
		,xn.Slg				AS SLg    
		,xn.SlgMau			AS SlgMau   
		,xn.Slg * xn.DonGia AS ThanhTien
		,xn.DVuCode  
		
		, CONVERT(VARCHAR(10), xn.NgayLayMau, 103) AS NgayLayMau
		, CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan
		,kq.CDate AS NgayKQ   
		,0		  AS bKQ
		,kq.KetLuan
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
		,xn.ChatBP
		,xn.Para
	FROM 
		dbo.GPB_NHANMAU			AS xn
		INNER JOIN GPB_DICHVU	AS gd 
				ON gd.DVuCode = xn.DVuCode
		INNER  JOIN GPB_KQBENHPAP AS kq 
				ON xn.SoBN = kq.SoPhieu
					AND xn.SoTieuBan = kq.SoTieuBan
					AND xn.SoHS = kq.SoHS
		INNER JOIN GPB_DM_BACSI AS bs 
				ON kq.BSTH = bs.IDBS		
	WHERE 
		xn.NgayNhan		>= 	@tungay
		AND xn.NgayNhan	<= 	@denngay	
		AND kq.BSTH		=	@MaBS		
	ORDER BY 
		xn.SoTieuBan
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_DVGuiMau]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_DVGuiMau]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@IDDViGuiMau VARCHAR(20) 
AS
BEGIN
-- =============================================
SELECT										
	 xn.DVuCode	
	,xn.SoTien 				                    
	--,xn.LoaiBN
	,sum(xn.Slg) Slg
	,sum(xn.SlgMau) SlgMau
	,dv.TenDVu	
	,xn.DonGia					
	,xn.IDDViGuiMau		
	--,dvg.TenDonVi					        
	,sum( xn.Slg * xn.SoTien ) AS ThanhTien
FROM											
	dbo.GPB_NHANMAU xn	
	inner JOIN dbo.GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay	
	AND xn.IDDViGuiMau = @IDDViGuiMau
GROUP BY
	xn.DVuCode
	,xn.SoTien 				                    
	--,xn.LoaiBN									
	,xn.SoNhapVien	
	,dv.TenDVu	
	,xn.DonGia								
	,xn.IDDViGuiMau	
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQ_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQ_CT]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@LoaiKQ INT 
AS
BEGIN
	SELECT 
		kq.*
		INTO #dt_KQPAP
	FROM 
		GPB_KQBENHPAP AS kq 
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay	
		AND 5			= @LoaiKQ		
	ORDER BY		
		kq.cDate
-- =============================================		
	SELECT 
		kq.*
		INTO #dt_KQGPB
	FROM 
		GPB_KETQUAGPB AS kq 
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND kq.LoaiKQ	= @LoaiKQ			
	ORDER BY		
		kq.cDate
-- =============================================		
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh		
		,CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia			as DonGia         
		,xn.SLg				AS SLg    
		,xn.DVuCode    		  
		,CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan		
		,CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ
	FROM 
		GPB_NHANMAU			AS xn      
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan		
							AND xn.bKetQua1 <>'0'						
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND kq.LoaiKQ	=	@LoaiKQ		
		
	UNION ALL
	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	 
		, CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNhan
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia			as DonGia             
		,xn.SLg				AS SLg    
		,xn.DVuCode    	
		, CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan
		,CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ 
	FROM 
		GPB_NHANMAU			AS xn
		INNER  JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
							AND xn.SoTieuBan = kq.SoTieuBan
							AND xn.SoHS = kq.SoHS
							AND xn.bKetQua1 <>'0'
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay		
		AND 5			= 	@LoaiKQ
	ORDER BY 
		NgayNhan	
		,xn.SoTieuBan 
-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQ_CT_All]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQ_CT_All]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
AS
BEGIN
	
-- =============================================	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia				as DonGia         
		,xn.SLg					AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan			AS NgayNhan     
		,kq.CDate				AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU				AS xn      
		INNER JOIN dbo.GPB_DICHVU	AS gd 
		ON gd.DVuCode = xn.DVuCode         
		INNER  JOIN dbo.GPB_KETQUAGPB AS kq 
		ON xn.SoBN = kq.SoBN
		AND xn.SoTieuBan = kq.SoTieuBan	
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay
		AND LEFT(xn.SoTieuBan,2) <> 'FS'	
		
UNION ALL	
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien		AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia			as DonGia           
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan		AS NgayNhan     
		,kq.CDate			AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU				AS xn 
		INNER  JOIN GPB_KETQUAGPB	AS kq 
			ON xn.SoBN = kq.SoBN
			 AND xn.SoTieuBan = kq.SoTieuBan								
			 AND kq.LoaiKQ =3
		INNER JOIN GPB_DICHVU		AS gd 
			ON gd.DVuCode = xn.DVuCode							
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) = 'FS'			
		
		
UNION ALL
	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien	AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia			as DonGia       
		,xn.SLg				AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan		AS NgayNhan     
		,kq.CDate			AS NgayKQ   
	FROM 
		dbo.GPB_NHANMAU			AS xn
		INNER  JOIN GPB_KQBENHPAP AS kq 
			ON xn.SoBN = kq.SoPhieu
			AND xn.SoTieuBan = kq.SoTieuBan
			AND xn.SoHS = kq.SoHS						
		INNER JOIN GPB_DICHVU	AS gd 
			ON gd.DVuCode = xn.DVuCode
	WHERE 
		kq.CDate		>= 	@tungay
		AND kq.CDate	<= 	@denngay		
	ORDER BY 
		xn.NgayNhan,
		kq.cDate
-- =============================================
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQXN_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQXN_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10),
@LoaiKQ INT 
AS
BEGIN

	SELECT 
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,	                       

		-- Định dạng NgayNop dd/MM/yyyy
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,         
		xn.SlgMau AS SLg,    
		xn.DVuCode,    

		-- Định dạng NgayNhan dd/MM/yyyy
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- Định dạng NgayKQ dd/MM/yyyy
		CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ,

		0 AS bKQ,
		kq.KetLuan,
		kq.KQDaiThe,
		kq.KQViThe,
		bs.ChucDanh + ' ' + bs.HoTen AS BacSi,
		kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU AS xn      
		INNER JOIN GPB_DICHVU AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
			AND xn.SoTieuBan = kq.SoTieuBan		
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS		
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay				
		AND LEFT(kq.SoTieuBan, 2) = 'FS'	
		AND LEFT(xn.SoTieuBan, 1) <> 'P'
		AND kq.LoaiKQ = @LoaiKQ			

	UNION ALL

	SELECT 
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,	                       

		-- NgayNop
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,     
		xn.SLg AS SLg,    
		xn.DVuCode,    

		-- NgayNhan
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- NgayKQ
		CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ,

		0 AS bKQ,
		kq.KetLuan,
		kq.KQDaiThe,
		kq.KQViThe,
		bs.ChucDanh + ' ' + bs.HoTen AS BacSi,
		kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU AS xn      
		INNER JOIN GPB_DICHVU AS gd ON gd.DVuCode = xn.DVuCode         
		LEFT JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
			AND xn.SoTieuBan = kq.SoTieuBan		
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS				
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay		
		AND LEFT(kq.SoTieuBan, 2) <> 'FS'	
		AND LEFT(xn.SoTieuBan, 1) <> 'P'
		AND kq.LoaiKQ = @LoaiKQ			

	UNION ALL

	SELECT
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,	                       

		-- NgayNop
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,          
		xn.SLg AS SLg,    
		xn.DVuCode,    

		-- NgayNhan
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- NgayKQ (từ GPB_KQBENHPAP)
		CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ,

		0 AS bKQ,
		kq.KetLuan,
		'' AS KQDaiThe,
		'' AS KQViThe,
		bs.ChucDanh + ' ' + bs.HoTen AS BacSi,
		kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd ON gd.DVuCode = xn.DVuCode
		LEFT JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
			AND xn.SoTieuBan = kq.SoTieuBan
			AND xn.SoHS = kq.SoHS
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.BSTH = bs.IDBS							
		
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND LEFT(xn.SoTieuBan, 1) = 'P'
		AND 5 = @LoaiKQ

	ORDER BY 
		xn.SoTieuBan;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_KQXN_CT_All]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_KQXN_CT_All]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
AS
BEGIN
	
-- =============================================	
	SELECT DISTINCT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia		as DonGia             
		,xn.SlgMau		AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan	AS NgayNhan     
		,kq.CDate		AS NgayKQ   
		,0				AS bKQ   
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS					
	WHERE 
		xn.NgayNhan		>= 	@tungay
		AND xn.NgayNhan	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) <> 'FS'
		AND LEFT(xn.SoTieuBan,1) <> 'P'
-- =============================================		
	UNION ALL	
	
	SELECT 
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia		as DonGia            
		,xn.SLg			AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan	AS NgayNhan     
		,kq.CDate		AS NgayKQ  
		,0				AS bKQ 
		,kq.KetLuan
		,kq.KQDaiThe
		,kq.KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT  JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
							AND kq.LoaiKQ =	 3			
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS			
	WHERE 
		xn.NgayNhan		>= 	@tungay
		AND xn.NgayNhan	<= 	@denngay	
		AND LEFT(xn.SoTieuBan,2) = 'FS'	
		AND LEFT(xn.SoTieuBan,1) <> 'P'
	UNION ALL
-- =============================================	
	SELECT
		xn.SoHS                            
		,xn.SoBN                           
		,xn.SoTieuBan                      
		,xn.HoTen                          
		,xn.NamSinh	                       
		,xn.NgayDongTien	AS NgayNop 
		,xn.LoaiBN                         
		,gd.TenDVu                         
		,xn.DonGia		as DonGia     
		,xn.SLg			AS SLg    
		,xn.DVuCode    
		,xn.NgayNhan	AS NgayNhan     
		,kq.CDate		AS NgayKQ  
		,0				AS bKQ 
		,kq.KetLuan
		,'' AS KQDaiThe
		,'' AS KQViThe
		,bs.ChucDanh+' '+ bs.HoTen AS BacSi
		,kq.GhiChu
	FROM 
		dbo.GPB_NHANMAU	AS xn	
		INNER JOIN GPB_DICHVU	AS gd ON gd.DVuCode = xn.DVuCode
		LEFT  JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
							AND xn.SoTieuBan = kq.SoTieuBan	
							--AND xn.bKetQua1 <>'0'
		LEFT JOIN GPB_DM_BACSI AS bs ON kq.BSTH = bs.IDBS			
	WHERE 
		xn.NgayNhan		>= 	@tungay
		AND xn.NgayNhan	<= 	@denngay
		AND LEFT(xn.SoTieuBan,1) = 'P'
	ORDER BY 
		--xn.CDate,
		xn.SoTieuBan
-- =============================================
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_Sale]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE [dbo].[usp_GPB_BCThuLao_Sale]
@tungay VARCHAR(10)
,@denngay VARCHAR(10)
,@IDSale VARCHAR(50)
AS
BEGIN
-- =============================================
--slg GPB + FNA								
SELECT										
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia	
	,sum(xn.Slg) Slg						    
	,sum(xn.SlgMau) SlgMau
	,sum(xn.DonGia * xn.Slg)  AS ThanhTien
FROM											
	GPB_NHANMAU xn
	INNER JOIN GPB_DICHVU AS dv 				
				ON dv.DVuCode = xn.DVuCode	
WHERE 										
	xn.NgayNhan		>=	@tungay  
	AND xn.NgayNhan	<=	@denngay	
	AND xn.IDNhanVienSale	=	@IDSale
GROUP BY
	 xn.DVuCode	
	,dv.TenDVu	
	,xn.DonGia
						
									

-- =============================================
	END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_Sale_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[usp_GPB_BCThuLao_Sale_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10),
@MaNVSale VARCHAR(50) 
AS
BEGIN

	SELECT
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,
		IIF(GioiTinh = 1, N'Nam', N'Nữ') AS gioi,
		xn.NamSinh,

		-- Ngày nộp (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,
		gd.TenDVu,
		xn.DonGia as DonGia,
		xn.Slg AS SLg,
		xn.SlgMau AS SlgMau,
		xn.Slg * xn.DonGia AS ThanhTien,
		xn.DVuCode,

		-- Ngày nhận (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- Ngày kết quả (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayKetQua, 103) AS NgayKQ,

		0 AS bKQ,
		'' AS KQDaiThe,
		'' AS KQViThe,
		xn.ChatBP
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd
			ON gd.DVuCode = xn.DVuCode
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND xn.IDNhanVienSale = @MaNVSale		
	ORDER BY 
		xn.SoTieuBan
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_TheoBSCD_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_TheoBSCD_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10),
@MaBS VARCHAR(50) 
AS
BEGIN

	SELECT
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,
		IIF(GioiTinh = 1, N'Nam', N'Nữ') AS gioi,
		xn.NamSinh,

		-- Ngày nộp (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,
		gd.TenDVu,
		xn.DonGia as DonGia,
		xn.Slg AS SLg,
		xn.SlgMau AS SlgMau,
		xn.Slg * xn.DonGia AS ThanhTien,
		xn.DVuCode,

		-- Ngày nhận (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- Ngày kết quả (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayKetQua, 103) AS NgayKQ,

		0 AS bKQ,
		'' AS KQDaiThe,
		'' AS KQViThe,
		xn.ChatBP
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd
			ON gd.DVuCode = xn.DVuCode
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND xn.PTVien = @MaBS		
	ORDER BY 
		xn.SoTieuBan
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_TheoBSDoc_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_TheoBSDoc_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10),
@MaBS VARCHAR(50) 
AS
BEGIN

	SELECT 
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,	                       

		-- NgayNop (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,         
		xn.SlgMau AS SLg,    
		xn.SlgMau AS SlgMau,   
		xn.Slg * xn.DonGia AS ThanhTien,
		xn.DVuCode,    

		-- NgayNhan (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- NgayKQ (dd/MM/yyyy)
		CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ,

		0 AS bKQ,
		kq.KetLuan,
		kq.KQDaiThe,
		kq.KQViThe,
		bs.ChucDanh + ' ' + bs.HoTen AS BacSi,
		kq.GhiChu,
		xn.ChatBP
	FROM 
		dbo.GPB_NHANMAU AS xn      
		INNER JOIN GPB_DICHVU AS gd ON gd.DVuCode = xn.DVuCode         
		INNER JOIN GPB_KETQUAGPB AS kq ON xn.SoBN = kq.SoBN
			AND xn.SoTieuBan = kq.SoTieuBan		
		INNER JOIN GPB_DM_BACSI AS bs ON kq.IDBacSiTH = bs.IDBS		
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND kq.IDBacSiTH = @MaBS			

	UNION ALL

	SELECT
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,	                       

		-- NgayNop (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,          
		xn.Slg AS SLg,    
		xn.SlgMau AS SlgMau,   
		xn.Slg * xn.DonGia AS ThanhTien,
		xn.DVuCode,    

		-- NgayNhan (dd/MM/yyyy)
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- NgayKQ (dd/MM/yyyy)
		CONVERT(VARCHAR(10), kq.CDate, 103) AS NgayKQ,

		0 AS bKQ,
		kq.KetLuan,
		'' AS KQDaiThe,
		'' AS KQViThe,
		bs.ChucDanh + ' ' + bs.HoTen AS BacSi,
		kq.GhiChu,
		xn.ChatBP
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd ON gd.DVuCode = xn.DVuCode
		INNER JOIN GPB_KQBENHPAP AS kq ON xn.SoBN = kq.SoPhieu
			AND xn.SoTieuBan = kq.SoTieuBan
			AND xn.SoHS = kq.SoHS
		INNER JOIN GPB_DM_BACSI AS bs ON kq.BSTH = bs.IDBS							
		
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND kq.BSTH = @MaBS		

	ORDER BY 
		xn.SoTieuBan;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_BCThuLao_TheoDVGui_CT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_GPB_BCThuLao_TheoDVGui_CT]
@tungay VARCHAR(10),
@denngay VARCHAR(10),
@MaDvGui VARCHAR(20) 
AS
BEGIN

	SELECT
		ROW_NUMBER() OVER (ORDER BY xn.DVuCode, SoTieuBan) AS STT,		
		xn.SoHS,                            
		xn.SoBN,                           
		xn.SoTieuBan,                      
		xn.HoTen,                          
		xn.NamSinh,
		xn.GioiTinh,
		IIF(GioiTinh = 1, N'Nam', N'Nữ') AS gioi,

		-- Ngày nộp
		CONVERT(VARCHAR(10), xn.NgayDongTien, 103) AS NgayNop,

		xn.LoaiBN,                         
		gd.TenDVu,                         
		xn.DonGia as DonGia,
		xn.Slg,
		xn.SlgMau AS SlgMau,
		xn.DVuCode,

		-- Ngày nhận
		CONVERT(VARCHAR(10), xn.NgayNhan, 103) AS NgayNhan,

		-- Ngày kết quả
		CONVERT(VARCHAR(10), xn.NgayKetQua, 103) AS NgayKQ,

		0 AS bKQ,
		'' AS KQDaiThe,
		'' AS KQViThe,
		xn.ChatBP,
		xn.Slg * xn.DonGia AS ThanhTien
	FROM 
		dbo.GPB_NHANMAU AS xn
		INNER JOIN GPB_DICHVU AS gd 
			ON gd.DVuCode = xn.DVuCode		
	WHERE 
		xn.NgayNhan >= @tungay
		AND xn.NgayNhan <= @denngay
		AND xn.IDDViGuiMau = @MaDvGui
	ORDER BY 
		xn.DVuCode,
		xn.SoTieuBan;

END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_CHECKTRUNG]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_CHECKTRUNG]
    @HoTen NVARCHAR(250),
    @NamSinh INT,
    @GioiTinh TINYINT,
    @DienThoai VARCHAR(50),

    -- OUTPUT
    @IsDuplicate BIT OUTPUT,
    @MatchCount INT OUTPUT,
    @FirstMatch_SoHS VARCHAR(100) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Khởi tạo output
    SET @IsDuplicate = 0;
    SET @MatchCount = 0;
    SET @FirstMatch_SoHS = NULL;

    -- Chuẩn hoá
    DECLARE 
        @src_HoTen NVARCHAR(250) = LTRIM(RTRIM(@HoTen)),
        @src_DienThoai VARCHAR(50) = LTRIM(RTRIM(@DienThoai));

    -- Kiểm tra dữ liệu đầu vào
    IF (@src_HoTen = '' OR @NamSinh IS NULL OR @GioiTinh IS NULL OR @src_DienThoai = '')
    BEGIN
        RETURN 0;
    END

    /*
       1. Trả danh sách bản ghi trùng từ GPB_NHANMAU
    */
    SELECT
        n.SoTieuBan,
        n.SoHS,
        n.SoBN,
        n.DVuCode,
        n.SoNhapVien,
        n.LoaiBN,
        n.HoTen,
        n.NamSinh,
        n.GioiTinh,
        n.DiaChi,
        n.Nghe,
        n.NgayLayMau,
        n.NgayNhan
       
    FROM GPB_PathoSoft.dbo.GPB_NHANMAU n
    WHERE
        n.HoTen COLLATE Latin1_General_CI_AI = @src_HoTen COLLATE Latin1_General_CI_AI
        AND n.NamSinh = @NamSinh
        AND n.GioiTinh = @GioiTinh
        AND LTRIM(RTRIM(ISNULL(n.DienThoai,''))) COLLATE Latin1_General_CI_AI = @src_DienThoai COLLATE Latin1_General_CI_AI
    ORDER BY n.NgayLayMau DESC;

    /*
       2. Đếm và lấy SoHS của bản ghi trùng đầu tiên
    */
    SELECT 
        @MatchCount = COUNT(*)
    FROM GPB_PathoSoft.dbo.GPB_NHANMAU n
    WHERE
        n.HoTen COLLATE Latin1_General_CI_AI = @src_HoTen COLLATE Latin1_General_CI_AI
        AND n.NamSinh = @NamSinh
        AND n.GioiTinh = @GioiTinh
        AND LTRIM(RTRIM(ISNULL(n.DienThoai,''))) COLLATE Latin1_General_CI_AI = @src_DienThoai COLLATE Latin1_General_CI_AI;

    IF @MatchCount > 0
    BEGIN
        SET @IsDuplicate = 1;

        SELECT TOP(1) 
            @FirstMatch_SoHS = SoHS
        FROM GPB_PathoSoft.dbo.GPB_NHANMAU n
        WHERE
            n.HoTen COLLATE Latin1_General_CI_AI = @src_HoTen COLLATE Latin1_General_CI_AI
            AND n.NamSinh = @NamSinh
            AND n.GioiTinh = @GioiTinh
            AND LTRIM(RTRIM(ISNULL(n.DienThoai,''))) COLLATE Latin1_General_CI_AI = @src_DienThoai COLLATE Latin1_General_CI_AI
        ORDER BY n.NgayLayMau DESC;
    END

    RETURN 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_DELETE]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/***********************************************
  PROCEDURE: USP_GPB_BIENLAI_XETNGHIEM_DELETE
  Mô tả: Xóa cứng theo ID
***********************************************/
CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_DELETE]
    @ID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.GPB_BIENLAI_XETNGHIEM WHERE ID=@ID)
        BEGIN
            ROLLBACK TRAN;
            RETURN -1;
        END

        DELETE FROM dbo.GPB_BIENLAI_XETNGHIEM WHERE ID=@ID;

        COMMIT TRAN;
        RETURN 0;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;

        DECLARE @ErrMsg NVARCHAR(4000)=ERROR_MESSAGE();
        RAISERROR('Loi trong USP_GPB_BIENLAI_XETNGHIEM_DELETE: %s',16,1,@ErrMsg);

        RETURN -2;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau]
    @DateFrom DATETIME = NULL,          -- ngày bắt đầu (NULL = không giới hạn)
    @DateTo DATETIME   = NULL          -- ngày kết thúc (NULL = không giới hạn)

AS
BEGIN
    SET NOCOUNT ON;

    -- Trả danh sách theo NgayGuiMau nằm trong khoảng [@DateFrom, @DateTo]
    SELECT *
    FROM dbo.GPB_BIENLAI_XETNGHIEM
    WHERE (@DateFrom IS NULL OR NgayGuiMau >= @DateFrom)
      AND (@DateTo   IS NULL OR NgayGuiMau <= @DateTo)
    ORDER BY NgayGuiMau DESC;

    ---- Tổng số
    --SELECT @TotalCount = COUNT(*)
    --FROM dbo.GPB_BIENLAI_XETNGHIEM
    --WHERE (@DateFrom IS NULL OR NgayGuiMau >= @DateFrom)
    --  AND (@DateTo   IS NULL OR NgayGuiMau <= @DateTo);
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau_TrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayGuiMau_TrangThai]
    @DateFrom DATETIME = NULL,
    @DateTo   DATETIME = NULL,
    @TrangThai TINYINT = NULL    -- NULL = không lọc trạng thái

AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.GPB_BIENLAI_XETNGHIEM
    WHERE (@DateFrom IS NULL OR NgayGuiMau >= @DateFrom)
      AND (@DateTo   IS NULL OR NgayGuiMau <= @DateTo)
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY NgayGuiMau DESC;

    --SELECT @TotalCount = COUNT(*)
    --FROM dbo.GPB_BIENLAI_XETNGHIEM
    --WHERE (@DateFrom IS NULL OR NgayGuiMau >= @DateFrom)
    --  AND (@DateTo   IS NULL OR NgayGuiMau <= @DateTo)
    --  AND (@TrangThai IS NULL OR TrangThai = @TrangThai);
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau]
    @DateFrom DATETIME = NULL,
    @DateTo   DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.GPB_BIENLAI_XETNGHIEM
    WHERE (@DateFrom IS NULL OR NgayNhanMau >= @DateFrom)
      AND (@DateTo   IS NULL OR NgayNhanMau <= @DateTo)
    ORDER BY NgayNhanMau DESC;

    --SELECT @TotalCount = COUNT(*)
    --FROM dbo.GPB_BIENLAI_XETNGHIEM
    --WHERE (@DateFrom IS NULL OR NgayNhanMau >= @DateFrom)
    --  AND (@DateTo   IS NULL OR NgayNhanMau <= @DateTo);
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau_TrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetByNgayNhanMau_TrangThai]
    @DateFrom DATETIME = NULL,
    @DateTo   DATETIME = NULL,
    @TrangThai TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.GPB_BIENLAI_XETNGHIEM
    WHERE (@DateFrom IS NULL OR NgayNhanMau >= @DateFrom)
      AND (@DateTo   IS NULL OR NgayNhanMau <= @DateTo)
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY NgayNhanMau DESC;

    --SELECT @TotalCount = COUNT(*)
    --FROM dbo.GPB_BIENLAI_XETNGHIEM
    --WHERE (@DateFrom IS NULL OR NgayNhanMau >= @DateFrom)
    --  AND (@DateTo   IS NULL OR NgayNhanMau <= @DateTo)
    --  AND (@TrangThai IS NULL OR TrangThai = @TrangThai);
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetPaged]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_GetPaged]
    @PageIndex INT,                        -- trang cần lấy (bắt đầu từ 1)
    @PageSize INT,                         -- kích thước trang
    @HoTen NVARCHAR(150)    = NULL,        -- lọc theo họ tên (LIKE)
    @NamSinh INT            = NULL,        -- lọc theo năm sinh (bằng)
    @DienThoai VARCHAR(50)  = NULL,        -- lọc theo điện thoại (LIKE)
    @TrangThai TINYINT      = NULL,        -- lọc theo trạng thái (NULL = không lọc)
    @SortColumn NVARCHAR(100) = NULL,      -- tên cột để sort (an toàn: chỉ cho phép một số cột)
    @SortOrder NVARCHAR(4) = 'DESC',       -- 'ASC' hoặc 'DESC'
    @TotalRows INT OUTPUT                   -- output: tổng số bản ghi khớp điều kiện
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate paging
    IF @PageIndex IS NULL OR @PageIndex < 1 SET @PageIndex = 1;
    IF @PageSize IS NULL OR @PageSize <= 0 SET @PageSize = 50;

    -- Danh sách cột được phép sort (phòng chống SQL injection)
    DECLARE @AllowedSort TABLE (Col NVARCHAR(100));
    INSERT INTO @AllowedSort (Col)
    VALUES
        ('NgayGuiMau'),
        ('NgayNhanMau'),
        ('HoTen'),
        ('NamSinh'),
        ('MaKhachHang'),
        ('SoBienLai'),
        ('TrangThai'),
        ('DienThoai');

    -- Chuẩn hoá sort order
    SET @SortOrder = UPPER(ISNULL(@SortOrder, 'DESC'));
    IF @SortOrder NOT IN ('ASC','DESC') SET @SortOrder = 'DESC';

    -- Kiểm tra SortColumn, nếu không hợp lệ -> dùng mặc định
    DECLARE @OrderBy NVARCHAR(200) = N'NgayGuiMau DESC';
    IF @SortColumn IS NOT NULL AND EXISTS (SELECT 1 FROM @AllowedSort WHERE Col = @SortColumn)
    BEGIN
        SET @OrderBy = QUOTENAME(@SortColumn) + N' ' + @SortOrder;
    END

    -- Tạo điều kiện WHERE an toàn (parameterized)
    DECLARE @where NVARCHAR(MAX) = N'1=1';
    IF @HoTen IS NOT NULL AND LTRIM(RTRIM(@HoTen)) <> ''
        SET @where += N' AND HoTen COLLATE Latin1_General_CI_AI LIKE @p_HoTen';
    IF @NamSinh IS NOT NULL
        SET @where += N' AND NamSinh = @p_NamSinh';
    IF @DienThoai IS NOT NULL AND LTRIM(RTRIM(@DienThoai)) <> ''
        SET @where += N' AND DienThoai COLLATE Latin1_General_CI_AI LIKE @p_DienThoai';
    IF @TrangThai IS NOT NULL
        SET @where += N' AND TrangThai = @p_TrangThai';

    -- Tính offset
    DECLARE @Offset INT = (@PageIndex - 1) * @PageSize;

    -- Dynamic SQL: SELECT page và COUNT
    DECLARE @sql NVARCHAR(MAX) = N'';
    DECLARE @sqlCount NVARCHAR(MAX) = N'';

    SET @sqlCount = N'
        SELECT @outTotal = COUNT(1)
        FROM dbo.GPB_BIENLAI_XETNGHIEM
        WHERE ' + @where + N';
    ';

    SET @sql = N'
        SELECT
            ID,
            SoBienLai,
            MaKhachHang,
            HoTen,
            NamSinh,
            GioiTinh,
            DiaChi,
            DienThoai,
            TenXetNghiem,
            KhoaPhong,
            BacSiChiDinh,
            NgayGuiMau,
            NgayNhanMau,
            DoiTac,
            TrangThai
        FROM dbo.GPB_BIENLAI_XETNGHIEM
        WHERE ' + @where + N'
        ORDER BY ' + @OrderBy + N'
        OFFSET @p_Offset ROWS FETCH NEXT @p_PageSize ROWS ONLY;
    ';

    -- Chuẩn bị các biến param an toàn để truyền vào sp_executesql
    DECLARE @p_HoTen NVARCHAR(150) = NULL;
    DECLARE @p_DienThoai VARCHAR(50) = NULL;
    DECLARE @p_NamSinh INT = NULL;
    DECLARE @p_TrangThai TINYINT = NULL;

    IF @HoTen IS NOT NULL AND LTRIM(RTRIM(@HoTen)) <> ''
        SET @p_HoTen = N'%' + @HoTen + N'%';

    IF @DienThoai IS NOT NULL AND LTRIM(RTRIM(@DienThoai)) <> ''
        SET @p_DienThoai = '%' + @DienThoai + '%';

    IF @NamSinh IS NOT NULL
        SET @p_NamSinh = @NamSinh;

    IF @TrangThai IS NOT NULL
        SET @p_TrangThai = @TrangThai;

    -- Thực thi COUNT trước để gán @TotalRows
    DECLARE @paramsCount NVARCHAR(4000) = N'@p_HoTen NVARCHAR(150), @p_NamSinh INT, @p_DienThoai VARCHAR(50), @p_TrangThai TINYINT, @outTotal INT OUTPUT';

    EXEC sp_executesql
        @sqlCount,
        @paramsCount,
        @p_HoTen = @p_HoTen,
        @p_NamSinh = @p_NamSinh,
        @p_DienThoai = @p_DienThoai,
        @p_TrangThai = @p_TrangThai,
        @outTotal = @TotalRows OUTPUT;

    -- Trả resultset trang hiện tại
    DECLARE @paramsPage NVARCHAR(4000) = N'@p_HoTen NVARCHAR(150), @p_NamSinh INT, @p_DienThoai VARCHAR(50), @p_TrangThai TINYINT, @p_Offset INT, @p_PageSize INT';

    EXEC sp_executesql
        @sql,
        @paramsPage,
        @p_HoTen = @p_HoTen,
        @p_NamSinh = @p_NamSinh,
        @p_DienThoai = @p_DienThoai,
        @p_TrangThai = @p_TrangThai,
        @p_Offset = @Offset,
        @p_PageSize = @PageSize;
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_INSERT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_INSERT]
    @SoBienLai VARCHAR(50)         = NULL,
    @HoTen NVARCHAR(150)           = NULL,
    @NamSinh INT                   = NULL,
    @GioiTinh TINYINT              = NULL,
    @DiaChi NVARCHAR(250)          = NULL,
    @DienThoai VARCHAR(20)         = NULL,
    @TenXetNghiem NVARCHAR(200)    = NULL,
    @GhiChu NVARCHAR(300)          = NULL,
    @KhoaPhong NVARCHAR(150)       = NULL,
    @BacSiChiDinh NVARCHAR(150)    = NULL,
    @NgayGuiMau DATETIME           = NULL,
    @NgayNhanMau DATETIME          = NULL,
    @DoiTac NVARCHAR(150)          = NULL,
    @TrangThai TINYINT             = NULL,
    @NewID INT OUTPUT,
    @MaKhachHangOut VARCHAR(50) OUTPUT,
    @ErrorMessage NVARCHAR(4000) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON; -- an toàn: nếu lỗi thì rollback tự động

    DECLARE @IsDuplicate BIT = 0;
    DECLARE @MatchCount INT = 0;
    DECLARE @FirstMatch_SoHS VARCHAR(100) = NULL;

    DECLARE @GeneratedMaKH VARCHAR(50) = NULL;

    DECLARE @LoaiSo INT = 98;
    DECLARE @CurSoMax INT;
    DECLARE @NewSo INT;
    DECLARE @YY CHAR(2);
    DECLARE @MM CHAR(2);
    DECLARE @SoFormat CHAR(4);

    DECLARE @sql NVARCHAR(MAX) = N'';
    DECLARE @cols NVARCHAR(MAX) = N'';
    DECLARE @vals NVARCHAR(MAX) = N'';
    DECLARE @paramlist NVARCHAR(MAX);

    -- init outputs
    SET @NewID = NULL;
    SET @MaKhachHangOut = NULL;
    SET @ErrorMessage = NULL;

    BEGIN TRY
        BEGIN TRAN;

        -- Validate bắt buộc để check trùng
        IF (@HoTen IS NULL OR LTRIM(RTRIM(@HoTen)) = '' 
            OR @NamSinh IS NULL 
            OR @GioiTinh IS NULL 
            --OR @DienThoai IS NULL OR LTRIM(RTRIM(@DienThoai)) = ''
			)
        BEGIN
            SET @ErrorMessage = N'Validation failed: HoTen, NamSinh, GioiTinh va DienThoai la bat buoc de kiem tra trung.';
            ROLLBACK TRAN;
            RETURN -1;
        END

        -- Gọi proc check trùng (từ GPB_NHANMAU)
        -- LƯU Ý: ở đây chúng ta truyền đúng các param OUTPUT mà proc đó khai báo:
        EXEC dbo.USP_GPB_BIENLAI_XETNGHIEM_CHECKTRUNG
            @HoTen = @HoTen,
            @NamSinh = @NamSinh,
            @GioiTinh = @GioiTinh,
            @DienThoai = @DienThoai,
            @IsDuplicate = @IsDuplicate OUTPUT,
            @MatchCount = @MatchCount OUTPUT,
            @FirstMatch_SoHS = @FirstMatch_SoHS OUTPUT;
            -- KHÔNG truyền tham số OUTPUT không tồn tại (không truyền @FirstMatchID)

        -- Nếu trùng => dùng SoHS làm MaKhachHang
        IF @IsDuplicate = 1 AND @FirstMatch_SoHS IS NOT NULL AND LTRIM(RTRIM(@FirstMatch_SoHS)) <> ''
        BEGIN
            SET @GeneratedMaKH = LTRIM(RTRIM(@FirstMatch_SoHS));
            -- không tăng SoMax
        END
        ELSE
        BEGIN
            -- Lấy SoMax với lock
            SELECT @CurSoMax = SoMax
            FROM dbo.GPB_SOMAX WITH (UPDLOCK, HOLDLOCK)
            WHERE LoaiSo = @LoaiSo;

            IF @CurSoMax IS NULL
            BEGIN
                SET @ErrorMessage = N'GPB_SOMAX khong tim thay dong cho LoaiSo = ' + CONVERT(NVARCHAR(10), @LoaiSo);
                ROLLBACK TRAN;
                RETURN -3;
            END

            SET @NewSo = @CurSoMax + 1;
            SET @YY = RIGHT(CONVERT(CHAR(4), YEAR(GETDATE())), 2);
            SET @MM = RIGHT('0' + CONVERT(VARCHAR(2), MONTH(GETDATE())), 2);
            SET @SoFormat = RIGHT('0000' + CONVERT(VARCHAR(10), @NewSo), 4);

            SET @GeneratedMaKH = 'PS' + @YY + @MM + @SoFormat;
            -- chưa update SoMax, sẽ update sau khi insert thành công
        END

        -- Build dynamic INSERT (chỉ thêm cột có giá trị)
        IF @SoBienLai IS NOT NULL
        BEGIN SET @cols += N', SoBienLai'; SET @vals += N', @SoBienLai'; END
        IF @HoTen IS NOT NULL
        BEGIN SET @cols += N', HoTen'; SET @vals += N', @HoTen'; END
        IF @NamSinh IS NOT NULL
        BEGIN SET @cols += N', NamSinh'; SET @vals += N', @NamSinh'; END
        IF @GioiTinh IS NOT NULL
        BEGIN SET @cols += N', GioiTinh'; SET @vals += N', @GioiTinh'; END
        IF @DiaChi IS NOT NULL
        BEGIN SET @cols += N', DiaChi'; SET @vals += N', @DiaChi'; END
        IF @DienThoai IS NOT NULL
        BEGIN SET @cols += N', DienThoai'; SET @vals += N', @DienThoai'; END
        IF @TenXetNghiem IS NOT NULL
        BEGIN SET @cols += N', TenXetNghiem'; SET @vals += N', @TenXetNghiem'; END
        IF @GhiChu IS NOT NULL
        BEGIN SET @cols += N', GhiChu'; SET @vals += N', @GhiChu'; END
        IF @KhoaPhong IS NOT NULL
        BEGIN SET @cols += N', KhoaPhong'; SET @vals += N', @KhoaPhong'; END
        IF @BacSiChiDinh IS NOT NULL
        BEGIN SET @cols += N', BacSiChiDinh'; SET @vals += N', @BacSiChiDinh'; END
        IF @NgayGuiMau IS NOT NULL
        BEGIN SET @cols += N', NgayGuiMau'; SET @vals += N', @NgayGuiMau'; END
        IF @NgayNhanMau IS NOT NULL
        BEGIN SET @cols += N', NgayNhanMau'; SET @vals += N', @NgayNhanMau'; END
        IF @DoiTac IS NOT NULL
        BEGIN SET @cols += N', DoiTac'; SET @vals += N', @DoiTac'; END
        IF @TrangThai IS NOT NULL
        BEGIN SET @cols += N', TrangThai'; SET @vals += N', @TrangThai'; END

        -- luôn thêm MaKhachHang
        SET @cols += N', MaKhachHang';
        SET @vals += N', @MaKhachHangParam';

        -- trim leading comma
        IF LEFT(@cols,1) = ',' SET @cols = SUBSTRING(@cols,2,LEN(@cols)-1);
        IF LEFT(@vals,1) = ',' SET @vals = SUBSTRING(@vals,2,LEN(@vals)-1);

        SET @sql = N'INSERT INTO dbo.GPB_BIENLAI_XETNGHIEM (' + @cols + N') VALUES (' + @vals + N'); SELECT SCOPE_IDENTITY() AS NewID;';
        SET @paramlist = N'@SoBienLai VARCHAR(50), @HoTen NVARCHAR(150), @NamSinh INT, @GioiTinh TINYINT, @DiaChi NVARCHAR(250), @DienThoai VARCHAR(20), @TenXetNghiem NVARCHAR(200), @GhiChu NVARCHAR(300), @KhoaPhong NVARCHAR(150), @BacSiChiDinh NVARCHAR(150), @NgayGuiMau DATETIME, @NgayNhanMau DATETIME, @DoiTac NVARCHAR(150), @TrangThai TINYINT, @MaKhachHangParam VARCHAR(50)';

        DECLARE @tmpNewID TABLE (NewID NUMERIC(18,0));

        INSERT INTO @tmpNewID (NewID)
        EXEC sp_executesql
            @sql,
            @paramlist,
            @SoBienLai = @SoBienLai,
            @HoTen = @HoTen,
            @NamSinh = @NamSinh,
            @GioiTinh = @GioiTinh,
            @DiaChi = @DiaChi,
            @DienThoai = @DienThoai,
            @TenXetNghiem = @TenXetNghiem,
            @GhiChu = @GhiChu,
            @KhoaPhong = @KhoaPhong,
            @BacSiChiDinh = @BacSiChiDinh,
            @NgayGuiMau = @NgayGuiMau,
            @NgayNhanMau = @NgayNhanMau,
            @DoiTac = @DoiTac,
            @TrangThai = @TrangThai,
            @MaKhachHangParam = @GeneratedMaKH;

        SELECT @NewID = CONVERT(INT, NewID) FROM @tmpNewID;

        IF @NewID IS NULL
        BEGIN
            SET @ErrorMessage = N'Insert khong tra ve NewID.';
            ROLLBACK TRAN;
            RETURN -2;
        END

        -- nếu MaKH vừa sinh mới (không lấy từ NHANMAU) thì cập nhật SoMax
        IF NOT (@IsDuplicate = 1 AND @FirstMatch_SoHS IS NOT NULL AND LTRIM(RTRIM(@FirstMatch_SoHS)) <> '')
        BEGIN
            UPDATE dbo.GPB_SOMAX
            SET SoMax = @NewSo
            WHERE LoaiSo = @LoaiSo;
        END

        COMMIT TRAN;

        SET @MaKhachHangOut = @GeneratedMaKH;
        SET @ErrorMessage = NULL;
        RETURN 0;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRAN;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        SET @ErrorMessage = @ErrMsg;
        RETURN -2;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_BIENLAI_XETNGHIEM_UPDATE]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/***********************************************
  PROCEDURE: USP_GPB_BIENLAI_XETNGHIEM_UPDATE
  Mô tả: Cập nhật động - chỉ cập nhật các trường được truyền (khác NULL)
  Trả về:
    0  => Thành công
   -1  => Không tìm thấy ID
   -2  => Lỗi thực thi
   -3  => Không có trường nào để cập nhật
***********************************************/
CREATE PROCEDURE [dbo].[USP_GPB_BIENLAI_XETNGHIEM_UPDATE]
    @ID INT,
    @SoBienLai VARCHAR(50)         = NULL,
    @MaKhachHang VARCHAR(50)       = NULL,
    @HoTen NVARCHAR(150)           = NULL,
    @NamSinh INT                   = NULL,
    @GioiTinh TINYINT              = NULL,
    @DiaChi NVARCHAR(250)          = NULL,
    @DienThoai VARCHAR(20)         = NULL,
    @TenXetNghiem NVARCHAR(200)    = NULL,
    @GhiChu NVARCHAR(300)          = NULL,
    @KhoaPhong NVARCHAR(150)       = NULL,
    @BacSiChiDinh NVARCHAR(150)    = NULL,
    @NgayGuiMau DATETIME           = NULL,
    @NgayNhanMau DATETIME          = NULL,
    @DoiTac NVARCHAR(150)          = NULL,
    @TrangThai TINYINT             = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RetCode INT = -2;
    DECLARE @sql NVARCHAR(MAX) = N'';
    DECLARE @setlist NVARCHAR(MAX) = N'';
    DECLARE @paramlist NVARCHAR(MAX);

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.GPB_BIENLAI_XETNGHIEM WHERE ID = @ID)
        BEGIN
            ROLLBACK TRAN;
            RETURN -1;
        END

        IF @SoBienLai IS NOT NULL SET @setlist += N'SoBienLai=@SoBienLai,';
        IF @MaKhachHang IS NOT NULL SET @setlist += N'MaKhachHang=@MaKhachHang,';
        IF @HoTen IS NOT NULL SET @setlist += N'HoTen=@HoTen,';
        IF @NamSinh IS NOT NULL SET @setlist += N'NamSinh=@NamSinh,';
        IF @GioiTinh IS NOT NULL SET @setlist += N'GioiTinh=@GioiTinh,';
        IF @DiaChi IS NOT NULL SET @setlist += N'DiaChi=@DiaChi,';
        IF @DienThoai IS NOT NULL SET @setlist += N'DienThoai=@DienThoai,';
        IF @TenXetNghiem IS NOT NULL SET @setlist += N'TenXetNghiem=@TenXetNghiem,';
        IF @GhiChu IS NOT NULL SET @setlist += N'GhiChu=@GhiChu,';
        IF @KhoaPhong IS NOT NULL SET @setlist += N'KhoaPhong=@KhoaPhong,';
        IF @BacSiChiDinh IS NOT NULL SET @setlist += N'BacSiChiDinh=@BacSiChiDinh,';
        IF @NgayGuiMau IS NOT NULL SET @setlist += N'NgayGuiMau=@NgayGuiMau,';
        IF @NgayNhanMau IS NOT NULL SET @setlist += N'NgayNhanMau=@NgayNhanMau,';
        IF @DoiTac IS NOT NULL SET @setlist += N'DoiTac=@DoiTac,';
        IF @TrangThai IS NOT NULL SET @setlist += N'TrangThai=@TrangThai,';

        IF LEN(@setlist) = 0
        BEGIN
            ROLLBACK TRAN;
            RETURN -3;
        END

        SET @setlist = LEFT(@setlist, LEN(@setlist)-1);
        SET @sql = N'UPDATE dbo.GPB_BIENLAI_XETNGHIEM SET ' + @setlist + N' WHERE ID=@ID';

        SET @paramlist = N'
            @ID INT,
            @SoBienLai VARCHAR(50),
            @MaKhachHang VARCHAR(50),
            @HoTen NVARCHAR(150),
            @NamSinh INT,
            @GioiTinh TINYINT,
            @DiaChi NVARCHAR(250),
            @DienThoai VARCHAR(20),
            @TenXetNghiem NVARCHAR(200),
            @GhiChu NVARCHAR(300),
            @KhoaPhong NVARCHAR(150),
            @BacSiChiDinh NVARCHAR(150),
            @NgayGuiMau DATETIME,
            @NgayNhanMau DATETIME,
            @DoiTac NVARCHAR(150),
            @TrangThai TINYINT';

        EXEC sp_executesql
            @sql,
            @paramlist,
            @ID=@ID,
            @SoBienLai=@SoBienLai,
            @MaKhachHang=@MaKhachHang,
            @HoTen=@HoTen,
            @NamSinh=@NamSinh,
            @GioiTinh=@GioiTinh,
            @DiaChi=@DiaChi,
            @DienThoai=@DienThoai,
            @TenXetNghiem=@TenXetNghiem,
            @GhiChu=@GhiChu,
            @KhoaPhong=@KhoaPhong,
            @BacSiChiDinh=@BacSiChiDinh,
            @NgayGuiMau=@NgayGuiMau,
            @NgayNhanMau=@NgayNhanMau,
            @DoiTac=@DoiTac,
            @TrangThai=@TrangThai;

        COMMIT TRAN;
        RETURN 0;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR('Loi trong USP_GPB_BIENLAI_XETNGHIEM_UPDATE: %s', 16, 1, @ErrMsg);

        RETURN -2;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Dashboard_GetDoiTac]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_Dashboard_GetDoiTac]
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
/****** Object:  StoredProcedure [dbo].[usp_GPB_Dashboard_Lab]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_Dashboard_Lab]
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
/****** Object:  StoredProcedure [dbo].[usp_GPB_DataTheoDoiLame]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE [dbo].[usp_GPB_DataTheoDoiLame]
@tungay AS varchar(10)
,@denngay AS varchar(10)
AS
BEGIN
	DECLARE @tungay1 CHAR(18)
	set @tungay1 = CONVERT(VARCHAR(10), CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE), 120) ;

	DECLARE @denngay1 CHAR(18)
	set @denngay1 = CONVERT(VARCHAR(10), CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE), 120) ;

	SET NOCOUNT ON;
	SELECT 
		xn.HoTen		AS hoten
		, xn.GioiTinh	AS gioi
		, ''			AS gioitinh
		, xn.NamSinh	AS namsinh
		, ''			AS tuoi
		, xn.Nghe		AS Nghe
		, xn.SoHS		AS sohs
		, xn.SoBN		AS sobn
		, xn.SoNhapVien AS sonhapvien		
		, xn.DVuCode	AS dvucode
		, pl.IDLoai
		, ddv.TenDonVi	AS tendonvi --dv chi dinh
		, xn.DViChiDinh	AS madonvi	--dv chi dinh		
		, xn.NgayLayMau	AS ngaylaymau
		, xn.NgayNhan	AS ngaynhan
		, xn.ChuanDoan	AS chandoan
		, xn.PPMo		AS ppmoid
		, xn.PTVien		AS ptvid
		, xn.bKetQua1
		, xn.bKetQua2
		, xn.IDDViGuiMau
		, xn.SoXanh
		, xn.BSiChiDinh AS idbscd
		, dv.tendvu		
		, xn.SoTien		AS sotien
		, ''			AS KQ
		, xn.DiaChi		AS diachi
		, xn.SoTieuBan 
		, xn.LanMo	
		, xn.ChatBP		AS chatbp
		, xn.DienThoai
		, xn.SlgMau		AS SoluongBP
		, xn.NgayGioCDMau		AS NgGioCoDinh
		, xn.DDCoDinhMau		AS IDdungdichcd
		, ''			AS ngaytao
		, xn.NgayTraKQ
		, xn.para
		,NgayChiDInh
		,xn.DoiTuong
		,xn.DonGia
		,xn.IDDoiTac
		,xn.SlgMau
		,ISNULL(IDNhanVienSale, 0)	AS IDNhanVienSale 
		,ISNULL(TyleCK, 0)	AS TyleCK			
		,DienGiaiPPMo	
		,dv.TenDVu
		,dv.TenDV_Short
		,dt.FullName		AS TenDoiTac
		,xn.IDMarker
		,0 as ChonFile
		,isScanedFile 
		,0 as Chon
		,isnull( sett.SoNgayTraKQ,0) SoNgayTraKQ
		,xn.NgayKetQua
		,0 as StatusTraKQ -- trường này để setting màu : đỏ là chưa có kq và Trễ hạn, Cam: trả kết quả trễ
		,N'' as TrangThaiTraKQ
		,DATEDIFF(day, xn.NgayNhan,xn.NgayKetQua) - isnull( sett.SoNgayTraKQ,0) AS SoNgayTre
	FROM
		GPB_NHANMAU				xn		
		inner join GPB_DICHVU	dv
				on xn.DVuCode = dv.DVuCode
		left join dbo.GPB_Setting_SONGAYTRAKQ_LAME sett
				on sett.IDDoiTac =  xn.IDDoiTac
				and sett.DVuCode = xn.DVuCode
		left join GPB_PHANLOAIDVU		pl
				on dv.dvucode	= pl.dvucode
		left join GPB_DVGUIMAU ddv
				on xn.DViChiDinh = ddv.MaDonVi
		left join GPB_SYS_DOITAC dt
				on xn.IDDoiTac = dt.IDDoiTac
	WHERE
			xn.NgayNhan	>=@tungay1
		AND xn.NgayNhan	<=@denngay1
	ORDER BY 
		dt.TenDoiTac,
		DViChiDinh,
		SoTieuBan
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Del_BSiBV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_Del_BSiBV]
@MaBSi varchar(100)

AS
BEGIN
	DELETE dbo.utb_DM_BacSi_BV
    WHERE MaBSi = @MaBSi
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteDaXacNhanDV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_DeleteDaXacNhanDV]
@SoTieuBan AS VARCHAR(12)
AS
BEGIN
	DELETE 
	FROM 
		dbo.GPB_NHANMAU
    WHERE 
		SoTieuBan = @SoTieuBan

END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQGPB_FNA]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE [dbo].[usp_GPB_DeleteKQGPB_FNA]
 @SoTieuBan AS VARCHAR(20)
AS
BEGIN
	DELETE FROM [dbo].[GPB_KETQUAGPB]
     WHERE SoTieuBan = @SoTieuBan
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
Create PROCEDURE [dbo].[usp_GPB_DeleteKQPAP]
 @SoTieuBan AS VARCHAR(20)
AS
BEGIN
	
	
	DELETE 
	FROM [dbo].[GPB_KQBENHPAP_dtl]
    WHERE SoTieuBan =@SoTieuBan

    DELETE 
	FROM [dbo].[GPB_KQBENHPAP]
    WHERE SoTieuBan =@SoTieuBan
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DeleteKQPAP_dtl]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_DeleteKQPAP_dtl]
 @SoTieuBan AS VARCHAR(15)
AS
BEGIN
	
	
	DELETE 
	FROM [dbo].[GPB_KQBENHPAP_dtl]
    WHERE SoTieuBan =@SoTieuBan
    
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DonViGuiMau]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_DonViGuiMau]  
   
AS  
BEGIN  
 SELECT  
	  dvi.MaDonVi  
	  ,dvi.TenDonVi   
	  ,dvi.LoaiDV
	  ,dvi.IDDoiTac
	  ,dvi.NgungSD 
	  ,dvi.MaKhoaCha
	  ,dvi.LoaiHIS
	  ,dvi.TrangThaiHIS
	  ,dvi.NgayCapNhatHIS
	  ,dvi.NgayDongBoHIS
	  ,CASE LoaiDV
        WHEN 100 THEN N'Đơn vị gửi mẫu'
        WHEN 101 THEN N'Đơn vị chỉ định'
        WHEN 102 THEN N'Cả hai'
        ELSE N'Khác' -- hoặc NULL tùy mục đích	  
    END AS TenLoaiDV
	,dt.FullName TenDoiTac
	,dt.DiaChi AS DCBenA
	,dt.DienThoai as DienThoaiBenA
	,dt.NguoiDaiDien AS DaiDienBenA
	,dt.ChucVu as ChucVuBenA
	,dt.ThongTinHD 
 FROM   
	GPB_DVGUIMAU dvi   
	inner join dbo.GPB_SYS_DOITAC dt
		on dt.IDDoiTac = dvi.IDDoiTac
 WHERE   
	dvi.NgungSD = 0  
 ORDER BY 
	dvi.MaDonVi  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DSYEUCAUDVU_ImportBatch]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_GPB_DSYEUCAUDVU_ImportBatch]
    @Rows dbo.GPB_DSYEUCAUDVU_ImportType READONLY,
    @IDDoiTac INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF;

    DECLARE @Results TABLE
    (
        [RowNo] INT NOT NULL,
        [SourceRowNumber] INT NOT NULL,
        [Success] BIT NOT NULL,
        [ID] INT NULL,
        [SoPhieu] VARCHAR(50) NULL,
        [IDDichVu] VARCHAR(50) NULL,
        [TenDichVu] NVARCHAR(500) NULL,
        [DonGiaDichVu] NUMERIC(18,2) NULL,
        [ErrorMessage] NVARCHAR(4000) NULL
    );

    DECLARE
        @RowNo INT,
        @SourceRowNumber INT,
        @HoTenBenhNhan NVARCHAR(255),
        @NamSinh SMALLINT,
        @GioiTinh BIT,
        @Para NVARCHAR(50),
        @MaBenhNhan VARCHAR(50),
        @SoPhieu VARCHAR(50),
        @MaVaoVien VARCHAR(50),
        @DiaChi NVARCHAR(500),
        @DienThoai VARCHAR(20),
        @CCCD VARCHAR(20),
        @DonViGuiMau NVARCHAR(255),
        @BacSiChiDinh NVARCHAR(255),
        @ChiDinh NVARCHAR(500),
        @ChanDoanLamSang NVARCHAR(1000),
        @SoLuongMau INT,
        @MieuTaBenhPham NVARCHAR(1000),
        @NgayLayMau DATE,
        @NgayGuiMau DATE,
        @NgayNhanMau DATE,
        @GhiChu NVARCHAR(1000),
        @TrangThai INT;

    DECLARE import_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT
            RowNo, SourceRowNumber, HoTenBenhNhan, NamSinh, GioiTinh, Para,
            MaBenhNhan, SoPhieu, MaVaoVien, DiaChi, DienThoai, CCCD,
            DonViGuiMau, BacSiChiDinh, ChiDinh, ChanDoanLamSang,
            SoLuongMau, MieuTaBenhPham, NgayLayMau, NgayGuiMau, NgayNhanMau, GhiChu, TrangThai
        FROM @Rows
        ORDER BY RowNo;

    OPEN import_cursor;
    FETCH NEXT FROM import_cursor INTO
        @RowNo, @SourceRowNumber, @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para,
        @MaBenhNhan, @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
        @DonViGuiMau, @BacSiChiDinh, @ChiDinh, @ChanDoanLamSang,
        @SoLuongMau, @MieuTaBenhPham, @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, @TrangThai;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE
            @ErrorMessage NVARCHAR(4000) = NULL,
            @NewID INT = NULL,
            @IDDichVu VARCHAR(50) = NULL,
            @TenDichVu NVARCHAR(500) = NULL,
            @DonGiaDichVu NUMERIC(18,2) = NULL,
            @IDDungDichCoDinh VARCHAR(50) = NULL,
            @DungDichCoDinh NVARCHAR(255) = NULL,
            @IDDonViGuiMau VARCHAR(50) = NULL,
            @TenDonViGuiMau NVARCHAR(255) = NULL,
            @IDBacSiChiDinh VARCHAR(50) = NULL,
            @TenBacSiChiDinh NVARCHAR(255) = NULL;

        SET @HoTenBenhNhan = NULLIF(LTRIM(RTRIM(@HoTenBenhNhan)), N'');
        SET @MaBenhNhan = NULLIF(LTRIM(RTRIM(@MaBenhNhan)), '');
        SET @SoPhieu = NULLIF(LTRIM(RTRIM(@SoPhieu)), '');
        SET @ChiDinh = NULLIF(LTRIM(RTRIM(@ChiDinh)), N'');
        SET @DonViGuiMau = NULLIF(LTRIM(RTRIM(@DonViGuiMau)), N'');
        SET @BacSiChiDinh = NULLIF(LTRIM(RTRIM(@BacSiChiDinh)), N'');

        IF @HoTenBenhNhan IS NULL SET @ErrorMessage = N'Thiếu họ tên bệnh nhân.';
        ELSE IF @NamSinh IS NULL OR @NamSinh < 1900 OR @NamSinh > YEAR(GETDATE())
            SET @ErrorMessage = N'Năm sinh không hợp lệ.';
        ELSE IF @GioiTinh IS NULL SET @ErrorMessage = N'Giới tính không hợp lệ.';
        ELSE IF @MaBenhNhan IS NULL SET @ErrorMessage = N'Thiếu mã bệnh nhân/mã HSKH.';
        ELSE IF @SoPhieu IS NULL SET @ErrorMessage = N'Thiếu số phiếu.';
        ELSE IF @ChiDinh IS NULL SET @ErrorMessage = N'Thiếu dịch vụ chỉ định.';

        /* DỊCH VỤ: giá trị SearchLookUpEdit là DVuCode. Vẫn cho phép tên để tương thích file/client cũ. */
        IF @ErrorMessage IS NULL
        BEGIN
            SELECT TOP (1)
                @IDDichVu = CONVERT(VARCHAR(50), dv.DVuCode),
                @TenDichVu = COALESCE(NULLIF(dv.TenDVu, N''), NULLIF(dv.TenDV_Short, N''), CONVERT(NVARCHAR(500), dv.DVuCode)),
                @DonGiaDichVu = COALESCE(gia.GiaDVu, dv.DonGia),
                @IDDungDichCoDinh = NULLIF(CONVERT(VARCHAR(50), dv.IDDDCoDinh), '')
            FROM dbo.GPB_DICHVU AS dv
            LEFT JOIN dbo.GPB_BANGGIADVU AS gia
                ON gia.DVuCode = dv.DVuCode
               AND gia.ApDung = 1
               AND @IDDoiTac IS NOT NULL
               AND gia.IDDoiTac = @IDDoiTac
            WHERE ISNULL(dv.Xoa, 0) = 0
              AND
              (
                    CONVERT(NVARCHAR(500), dv.DVuCode) = @ChiDinh
                 OR LTRIM(RTRIM(dv.TenDVu)) = @ChiDinh
                 OR LTRIM(RTRIM(dv.TenDV_Short)) = @ChiDinh
                 OR @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N' - %'
                 OR @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N':%'
              )
            ORDER BY
                CASE
                    WHEN CONVERT(NVARCHAR(500), dv.DVuCode) = @ChiDinh THEN 0
                    WHEN @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N' - %' THEN 1
                    WHEN @ChiDinh LIKE CONVERT(NVARCHAR(50), dv.DVuCode) + N':%' THEN 1
                    WHEN LTRIM(RTRIM(dv.TenDVu)) = @ChiDinh THEN 2
                    ELSE 3
                END,
                CASE WHEN gia.GiaDVu IS NULL THEN 1 ELSE 0 END;

            IF @IDDichVu IS NULL
                SET @ErrorMessage = N'Không tìm thấy dịch vụ chỉ định: ' + ISNULL(@ChiDinh, N'');
            ELSE IF @DonGiaDichVu IS NULL
                SET @ErrorMessage = N'Không tìm thấy đơn giá cho dịch vụ ' + @IDDichVu + N'.';
        END;

        IF @ErrorMessage IS NULL AND @IDDungDichCoDinh IS NOT NULL
        BEGIN
            SELECT TOP (1)
                @DungDichCoDinh = dd.TenDungDichCD
            FROM dbo.utb_DM_GPB_DungDichCD AS dd
            WHERE CONVERT(VARCHAR(50), dd.IDDungDichCD) = @IDDungDichCoDinh;
        END;

        /* ĐƠN VỊ GỬI MẪU: giá trị SearchLookUpEdit là MaDonVi. */
        IF @ErrorMessage IS NULL AND @DonViGuiMau IS NOT NULL
        BEGIN
            SELECT TOP (1)
                @IDDonViGuiMau = CONVERT(VARCHAR(50), dv.MaDonVi),
                @TenDonViGuiMau = dv.TenDonVi
            FROM dbo.GPB_DVGUIMAU AS dv
            WHERE ISNULL(dv.NgungSD, 0) = 0
              AND (@IDDoiTac IS NULL OR dv.IDDoiTac = @IDDoiTac)
              AND
              (
                    CONVERT(NVARCHAR(255), dv.MaDonVi) = @DonViGuiMau
                 OR LTRIM(RTRIM(dv.TenDonVi)) = @DonViGuiMau
              )
            ORDER BY CASE WHEN CONVERT(NVARCHAR(255), dv.MaDonVi) = @DonViGuiMau THEN 0 ELSE 1 END;

            IF @IDDonViGuiMau IS NULL
                SET @ErrorMessage = N'Không tìm thấy đơn vị gửi mẫu: ' + @DonViGuiMau;
        END;

        /* BÁC SĨ CHỈ ĐỊNH: giá trị SearchLookUpEdit là ptvid = MaBSi. */
        IF @ErrorMessage IS NULL AND @BacSiChiDinh IS NOT NULL
        BEGIN
            SELECT TOP (1)
                @IDBacSiChiDinh = CONVERT(VARCHAR(50), bs.MaBSi),
                @TenBacSiChiDinh = bs.TenBacSi
            FROM dbo.utb_DM_BacSi_BV AS bs
            WHERE ISNULL(bs.TinhTrang, 0) = 0
              AND
              (
                    CONVERT(NVARCHAR(255), bs.MaBSi) = @BacSiChiDinh
                 OR LTRIM(RTRIM(bs.TenBacSi)) = @BacSiChiDinh
              )
            ORDER BY CASE WHEN CONVERT(NVARCHAR(255), bs.MaBSi) = @BacSiChiDinh THEN 0 ELSE 1 END;

            IF @IDBacSiChiDinh IS NULL
                SET @ErrorMessage = N'Không tìm thấy bác sĩ chỉ định: ' + @BacSiChiDinh;
        END;

        IF @ErrorMessage IS NULL
           AND EXISTS
           (
               SELECT 1
               FROM dbo.GPB_DSYEUCAUDVU
               WHERE SoPhieu = @SoPhieu
                 AND MaBenhNhan = @MaBenhNhan
                 AND IDDichVu = @IDDichVu
           )
        BEGIN
            SET @ErrorMessage = N'Dòng dữ liệu này đã được import trước đó.';
        END;

        IF @ErrorMessage IS NULL
        BEGIN TRY
            INSERT INTO dbo.GPB_DSYEUCAUDVU
            (
                HoTenBenhNhan, NamSinh, GioiTinh, Para, MaBenhNhan,
                SoPhieu, MaVaoVien, DiaChi, DienThoai, CCCD,
                IDDonViGuiMau, TenDonViGuiMau,
                IDBacSiChiDinh, TenBacSiChiDinh,
                IDDichVu, TenDichVu, DonGiaDichVu, ChanDoanLamSang,
                SoLuongMau, MieuTaBenhPham,
                DungDichCoDinh, IDDungDichCoDinh,
                NgayLayMau, NgayGuiMau, NgayNhanMau, GhiChu, CDate, TrangThai
            )
            VALUES
            (
                @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para, @MaBenhNhan,
                @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
                @IDDonViGuiMau, @TenDonViGuiMau,
                @IDBacSiChiDinh, @TenBacSiChiDinh,
                @IDDichVu, @TenDichVu, @DonGiaDichVu, @ChanDoanLamSang,
                CASE WHEN ISNULL(@SoLuongMau, 0) <= 0 THEN 1 ELSE @SoLuongMau END,
                @MieuTaBenhPham,
                @DungDichCoDinh, @IDDungDichCoDinh,
                @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, GETDATE(), 0
            );

            SET @NewID = CONVERT(INT, SCOPE_IDENTITY());
        END TRY
        BEGIN CATCH
            SET @ErrorMessage = ERROR_MESSAGE();
        END CATCH;

        INSERT INTO @Results
        (
            RowNo, SourceRowNumber, Success, ID, SoPhieu,
            IDDichVu, TenDichVu, DonGiaDichVu, ErrorMessage
        )
        VALUES
        (
            @RowNo, @SourceRowNumber,
            CASE WHEN @ErrorMessage IS NULL THEN 1 ELSE 0 END,
            @NewID, @SoPhieu, @IDDichVu, @TenDichVu, @DonGiaDichVu, @ErrorMessage
        );

        FETCH NEXT FROM import_cursor INTO
            @RowNo, @SourceRowNumber, @HoTenBenhNhan, @NamSinh, @GioiTinh, @Para,
            @MaBenhNhan, @SoPhieu, @MaVaoVien, @DiaChi, @DienThoai, @CCCD,
            @DonViGuiMau, @BacSiChiDinh, @ChiDinh, @ChanDoanLamSang,
            @SoLuongMau, @MieuTaBenhPham, @NgayLayMau, @NgayGuiMau, @NgayNhanMau, @GhiChu, @TrangThai;
    END;

    CLOSE import_cursor;
    DEALLOCATE import_cursor;

    SELECT
        RowNo, SourceRowNumber, Success, ID, SoPhieu,
        IDDichVu, TenDichVu, DonGiaDichVu, ErrorMessage
    FROM @Results
    ORDER BY RowNo;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_DSYEUCAUDVU_UpdateTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_GPB_DSYEUCAUDVU_UpdateTrangThai]
    @ID INT,
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @TrangThai NOT IN (0, 1, 2)
    BEGIN
        RAISERROR(N'Trạng thái không hợp lệ. Chỉ chấp nhận 0, 1 hoặc 2.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.GPB_DSYEUCAUDVU
       SET TrangThai = @TrangThai
     WHERE ID = @ID;

    SELECT CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS Success;
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetBSiBV_byID]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetBSiBV_byID]
@MaBSi VARCHAR(100)
AS
BEGIN
	SELECT 
		bs.MaBSi		AS ptvid
		,bs.MaBSi		
		,bs.TenBacSi	AS HoTen
		,bs.MaKhoa
		,bs.TenKhoa
		,bs.MaNhanVien
		,bs.TrangThaiHIS
		,bs.NgayDongBoHIS
		,ROW_NUMBER() OVER(ORDER BY MaBSi ASC) AS  STT
	FROM 
		utb_DM_BacSi_BV bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.MaBSi = @MaBSi
		
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDanhSachSoTiepTheo]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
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

CREATE   PROCEDURE [dbo].[usp_GPB_GetDanhSachSoTiepTheo]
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
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDoiTac_ID]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create PROCEDURE [dbo].[usp_GPB_GetDoiTac_ID] 
@IDDoiTac int 
AS 
BEGIN 
 SELECT 
  *
 FROM dbo.GPB_SYS_DOITAC
 where TrangThai =0
 and IDDoiTac = @IDDoiTac
END 
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBenhPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBenhPAP]

AS
BEGIN
	SELECT 
		gb.IDBenh
		,gb.IDNhomBenh
		,gb.TenBenh
		,nb.TenNhom
		, 0 AS Chon
		
	FROM 	
		GPB_BENHPAP gb
		,GPB_NHOMBENH nb
	WHERE 
		nb.IDNhomBenh= gb.IDNhomBenh
		AND gb.[Stop] =0
		AND nb.[Stop] =0
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSi]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSi]  
AS  
BEGIN  
 SELECT   
  bs.IDBS AS IDNhanVien  
  ,bs.ChucDanh + ' '+bs.HoTen AS HoTen  
  ,bs.ChucDanh
  ,bs.HoTen
  ,bs.HoTen_EN
  ,bs.ChucDanh_En
 FROM   
  dbo.GPB_DM_BACSI AS  bs --HIS.dbo.utb_DM_BacSi bs   
 WHERE   
  bs.TinhTrang =0  
  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSi_ALLBV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSi_ALLBV]
AS
BEGIN
	SELECT 
		bs.MaBSi		AS ptvid
		,bs.MaBSi		
		,bs.TenBacSi	AS HoTen
		,bs.MaKhoa
		,bs.TenKhoa
		,bs.MaNhanVien
		,bs.TrangThaiHIS
		,bs.NgayDongBoHIS
		,ROW_NUMBER() OVER(ORDER BY MaBSi ASC) AS  STT
	FROM 
		utb_DM_BacSi_BV bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.TinhTrang =0
		
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsBSi_ID]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetDsBSi_ID]  
@idBs as varchar(10)
AS  
BEGIN  
 SELECT   
  bs.IDBS AS IDNhanVien  
  ,bs.ChucDanh + ' '+bs.HoTen AS HoTen  
  ,bs.ChucDanh
  ,bs.HoTen	HoTen_VN
  ,bs.HoTen_EN
  ,bs.ChucDanh_En
 FROM   
  dbo.GPB_DM_BACSI AS  bs --HIS.dbo.utb_DM_BacSi bs   
 WHERE   
 bs.IDBS =@idBs
  and bs.TinhTrang =0  
  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsChuaXacNhan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[usp_GPB_GetDsChuaXacNhan]
    @tungay AS VARCHAR(10),
    @denngay AS VARCHAR(10),
    @loaiBN AS SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE;
    DECLARE @DenNgayDate DATE;

    SET @TuNgayDate = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    SET @DenNgayDate = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          CAST(NULL AS BIGINT) AS IDChiTietChiDinh
        , yc.ID AS IDYeuCau
        , yc.HoTenBenhNhan AS hoten
        , yc.GioiTinh AS gioi
        , '' AS gioitinh
        , yc.NamSinh AS namsinh
        , YEAR(GETDATE()) - yc.NamSinh AS tuoi
        , CAST(N'' AS NVARCHAR(100)) AS Nghe
        , yc.SoPhieu AS sohs
        , yc.MaBenhNhan AS sobn
        , ISNULL(yc.MaVaoVien, '') AS sonhapvien
        , yc.IDDichVu AS dvucode
        , pl.IDLoai
        , COALESCE(ddv.TenDonVi, yc.TenDonViGuiMau, N'') AS tendonvi
        , ISNULL(yc.IDDonViGuiMau, '') AS madonvi
        , yc.NgayLayMau AS ngaylaymau
        , COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) AS ngaynhan
        , yc.ChanDoanLamSang AS chandoan
        , CAST('' AS VARCHAR(50)) AS ppmoid
        , ISNULL(yc.IDBacSiChiDinh, '') AS ptvid
        , CAST(0 AS BIT) AS bKetQua1
        , CAST(0 AS BIT) AS bKetQua2
        , ISNULL(yc.IDDonViGuiMau, '') AS IDDViGuiMau
        , CAST('' AS VARCHAR(50)) AS SoXanh
        , ISNULL(yc.IDBacSiChiDinh, '') AS idbscd
        , yc.TenBacSiChiDinh AS TenBacSiChiDinh
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS tendvu
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS sotien
        , CAST('' AS NVARCHAR(10)) AS KQ
        , yc.DiaChi AS diachi
        , CAST('' AS VARCHAR(50)) AS SoTieuBan
        , CAST(1 AS INT) AS LanMo
        , yc.MieuTaBenhPham AS chatbp
        , yc.DienThoai
        , ISNULL(yc.SoLuongMau, 1) AS SoluongBP
        , yc.NgayLayMau AS NgGioCoDinh
        , ISNULL(yc.IDDungDichCoDinh, '') AS IDdungdichcd
        , yc.CDate AS ngaytao
        , CAST(NULL AS DATETIME) AS NgayTraKQ
        , yc.Para AS para
        , COALESCE(yc.NgayGuiMau, yc.CDate) AS NgayChiDInh
        , CAST(1 AS INT) AS DoiTuong
        , CONVERT(INT, ISNULL(yc.DonGiaDichVu, 0)) AS DonGia
        , ISNULL(ddv.IDDoiTac, 100) AS IDDoiTac
        , ISNULL(yc.SoLuongMau, 1) AS SlgMau
        , CAST(0 AS INT) AS IDNhanVienSale
        , CAST(0 AS INT) AS TyleCK
        , CAST(N'' AS NVARCHAR(500)) AS DienGiaiPPMo
        , COALESCE(dv.TenDVu, yc.TenDichVu) AS TenDVu
        , COALESCE(dv.TenDV_Short, yc.TenDichVu) AS TenDV_Short
        , dt.FullName AS TenDoiTac
        , CAST('' AS VARCHAR(200)) AS IDMarker
        , CAST(0 AS INT) AS ChonFile
        , CAST(0 AS BIT) AS isScanedFile
        , CAST(0 AS INT) AS SlgLo
        , CAST(0 AS INT) AS IDMoTang
        , yc.GhiChu AS SNote
    FROM dbo.GPB_DSYEUCAUDVU AS yc
    LEFT JOIN dbo.GPB_DICHVU AS dv
        ON CONVERT(VARCHAR(50), dv.DVuCode) = yc.IDDichVu
    LEFT JOIN dbo.GPB_PHANLOAIDVU AS pl
        ON dv.DVuCode = pl.DVuCode
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv
        ON CONVERT(VARCHAR(50), ddv.MaDonVi) = yc.IDDonViGuiMau
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON ddv.IDDoiTac = dt.IDDoiTac
    WHERE yc.TrangThai = 0
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) >= @TuNgayDate
      AND COALESCE(yc.NgayNhanMau, yc.NgayGuiMau, yc.CDate) < DATEADD(DAY, 1, @DenNgayDate)
    ORDER BY COALESCE(dt.FullName, N''), yc.CDate, yc.ID;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsDaNhan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================
   1. Sửa SP hiện tại: phân biệt Đã nhận/chưa KQ và Đã có KQ
   @kq = 0: chưa có kết quả
   @kq = 1: đã có kết quả
   ============================================================ */
CREATE PROCEDURE [dbo].[usp_GPB_GetDsDaNhan]
    @tungay AS VARCHAR(10),
    @denngay AS VARCHAR(10),
    @loaiBN AS SMALLINT,
    @kq AS SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TuNgayDate DATE;
    DECLARE @DenNgayDate DATE;

    SET @TuNgayDate = CAST(STUFF(STUFF(@tungay, 5, 0, '-'), 8, 0, '-') AS DATE);
    SET @DenNgayDate = CAST(STUFF(STUFF(@denngay, 5, 0, '-'), 8, 0, '-') AS DATE);

    SELECT
          xn.IDChiTietChiDinh
        , xn.HoTen AS hoten
        , xn.GioiTinh AS gioi
        , '' AS gioitinh
        , xn.NamSinh AS namsinh
        , xn.Tuoi AS tuoi
        , xn.Nghe AS Nghe
        , xn.SoHS AS sohs
        , xn.SoBN AS sobn
        , xn.SoNhapVien AS sonhapvien
        , xn.DVuCode AS dvucode
        , pl.IDLoai
        , ddv.TenDonVi AS tendonvi
        , xn.DViChiDinh AS madonvi
        , xn.NgayLayMau AS ngaylaymau
        , xn.NgayNhan AS ngaynhan
        , xn.ChuanDoan AS chandoan
        , xn.PPMo AS ppmoid
        , xn.PTVien AS ptvid
        , xn.bKetQua1
        , xn.bKetQua2
        , xn.IDDViGuiMau
        , xn.SoXanh
        , xn.BSiChiDinh AS idbscd
        , dv.TenDVu AS tendvu
        , xn.SoTien AS sotien
        , '' AS KQ
        , xn.DiaChi AS diachi
        , xn.SoTieuBan
        , xn.LanMo
        , xn.ChatBP AS chatbp
        , xn.DienThoai
        , xn.SlgMau AS SoluongBP
        , xn.NgayGioCDMau AS NgGioCoDinh
        , xn.DDCoDinhMau AS IDdungdichcd
        , '' AS ngaytao
        , xn.NgayTraKQ
        , xn.para
        , xn.NgayChiDInh
        , xn.DoiTuong
        , xn.DonGia
        , xn.IDDoiTac
        , xn.SlgMau
        , ISNULL(xn.IDNhanVienSale, 0) AS IDNhanVienSale
        , ISNULL(xn.TyleCK, 0) AS TyleCK
        , xn.DienGiaiPPMo
        , dv.TenDVu
        , dv.TenDV_Short
        , dt.FullName AS TenDoiTac
        , xn.IDMarker
        , 0 AS ChonFile
        , xn.isScanedFile
        , xn.SlgLo
        , xn.IDCoQuan AS IDMoTang
    FROM dbo.GPB_NHANMAU AS xn
    INNER JOIN dbo.GPB_DICHVU AS dv
        ON xn.DVuCode = dv.DVuCode
    LEFT JOIN dbo.GPB_PHANLOAIDVU AS pl
        ON dv.DVuCode = pl.DVuCode
    LEFT JOIN dbo.GPB_DVGUIMAU AS ddv
        ON xn.DViChiDinh = ddv.MaDonVi
    LEFT JOIN dbo.GPB_SYS_DOITAC AS dt
        ON xn.IDDoiTac = dt.IDDoiTac
    WHERE xn.NgayNhan >= @TuNgayDate
      AND xn.NgayNhan < DATEADD(DAY, 1, @DenNgayDate)
      AND
      (
            (@kq = 0 AND ISNULL(xn.bKetQua1, 0) = 0)
         OR (@kq = 1 AND ISNULL(xn.bKetQua1, 0) = 1)
         OR (@kq NOT IN (0, 1))
      )
    ORDER BY dt.TenDoiTac, xn.DViChiDinh, xn.SoTieuBan;
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsDaNhanBySoTB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  PROCEDURE [dbo].[usp_GPB_GetDsDaNhanBySoTB]  
@SoTieuBan AS VARCHAR(12)  
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT TOP 1  
    xn.IDChiTietChiDinh
  , xn.SoHS  
  , xn.SoBN  
  , xn.HoTen  
  , xn.GioiTinh  
  , ''				AS gioi  
  , xn.NamSinh		AS namsinh  
  , ''				AS tuoi  
  , xn.DiaChi  
  , xn.SoTieuBan  
  , dv.tendvu  
  , xn.Nghe			AS Nghe   
  , xn.SoNhapVien	AS sonhapvien    
  , xn.DVuCode		AS dvucode  
  --, ISNULL(ddv.TenDonVi ,'') AS tendonvi --dv chi dinh  
  --, ''				AS tendonvi
  , xn.DViChiDinh	AS madonvi --dv chi dinh    
  , xn.NgayLayMau	AS ngaylaymau  
  , xn.NgayNhan		AS ngaynhan  
  , xn.ChuanDoan	AS chandoan  
  , xn.PPMo			AS ppmoid  
  , xn.PTVien		AS ptvid  
  , xn.BSiChiDinh  
  , xn.bKetQua1  
  , xn.bKetQua2  
  , xn.IDDViGuiMau  
  , xn.DViChiDinh
  , xn.IDDViGuiMau  MaDonVi
  , xn.SoXanh  
  , xn.BSiChiDinh	AS idbscd  
  , ''				AS KQ   
  , xn.LanMo
  , xn.ChatBP		AS chatbp
  , xn.DienThoai
  , xn.LoaiBN
  , xn.SlgMau
  , xn.NgayChiDInh
  , xn.para
  ,xn.DoiTuong
  ,xn.DonGia
  ,xn.IDDoiTac
  ,IDNhanVienSale 
  ,TyleCK			
  ,DienGiaiPPMo	
  ,xn.IDMarker
  ,IDLoaiDVu
  , loai.LengSTB
  , loai.MaSo
FROM  
  GPB_NHANMAU			xn  
  LEFT JOIN GPB_DICHVU	dv	
		ON xn.DVuCode	= dv.DVuCode  
	inner join dbo.GPB_LOAI as loai 
		on loai.IDLoai = dv.IDLoaiDVu
  --LEFT JOIN uvw_HIS_DonVi		ddv 
		--ON xn.DViChiDinh	= ddv.MaDonVi
 WHERE  
	xn.SoTieuBan = @SoTieuBan
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDSDoiTac]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDSDoiTac] 
AS 
BEGIN 
 SELECT 
  *
 FROM dbo.GPB_SYS_DOITAC
 where TrangThai =0
END 
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsDVuCoGia]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetDsDVuCoGia]  
@IDDoiTac as int
AS  
BEGIN  
	SELECT 								
		dv.DVuCode,							
		dv.TenDVu       AS TenDVuFull,		
		dv.TenDV_Short  AS TenDVu,			
		dv.DonGia,							
		dv.IDDDCoDinh,						
		dv.IDLoaiDVu,
		gia.IDGia,
		gia.GiaDVu
	FROM 								
		dbo.GPB_DICHVU dv	
		inner join dbo.GPB_BangGiaDVu gia
			on gia.DVuCode = dv.DVuCode
		left JOIN dbo.GPB_PHANLOAIDVU pl	
			ON dv.DVuCode = pl.dvucode		
	WHERE 								
		 gia.IDDoiTac =@IDDoiTac
		 and dv.Xoa =0						    
		 and gia.ApDung =1
  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDsKTV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetDsKTV]
AS
BEGIN
	SELECT 
		bs.IDKTV AS IDNhanVien
		,bs.ChucDanh+' '+ bs.HoTen  AS HoTen
	FROM 
		GPB_KTV bs 
	WHERE 
		bs.stop =0
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetDV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE  PROCEDURE [dbo].[usp_GPB_GetDV]  
@DVuCode AS VARCHAR(20)  
AS  
BEGIN  
	SELECT 
		pl.dvucode
		,l.IDLoai
		,l.TenLoai
		,l.MaSo
		,l.LengSTB
	FROM 
		dbo.GPB_PHANLOAIDVU pl
		, dbo.GPB_LOAI l
	where 
		pl.IDLoai = l.IDLoai
		and pl.dvucode = @DVuCode
	order by 
		l.IDLoai
END  
  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQ]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetKQ]  
@sobn		AS VARCHAR(15)  
,@sohs		AS VARCHAR(20)  
,@sotieuban AS VARCHAR(10)  
,@lan		AS SMALLINT
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT  
  kq.SoTieuBan  
  ,kq.KQDaiThe  
  ,kq.KQViThe  
  ,kq.KetLuan  
  ,kq.IDBacSiTH  
  ,kq.IDKTV  
  ,kq.CDate   
  ,gn.DiaChi AS DiaChi  
  ,kq.SoTieuBan  
  ,gn.PTVien   
  ,kq.KQDaiThe AS  ChatBP
  ,gn.NamSinh
  ,gn.Tuoi Tuoi
  ,kq.SoLam
  ,kq.IDNguoiCat
  ,kq.NgayCat
  ,kq.NgayLenLam
  ,kq.IDPPNhuom  
  ,kq.SoLamHM
  ,gn.SlgMau
  ,kq.SlgMauCat
  ,nvi.HoTen AS UserName
  ,nv2.HoTen AS UserUpdate
  ,kq.CDateUpdate
  ,kq.GhiChu
  ,gn.DViChiDinh
  ,gn.BSiChiDinh
  ,gn.GhiChuTraKQ AS GhiChuTraKQ
   ,gn.SoNhapVien
  ,gn.NgayTraKQ
  ,kq.isPhatHanh
  ,kq.KQDaiThe_Uni  
  ,kq.KQViThe_Uni  
  ,kq.KetLuan_Uni  
  ,kq.IDDoiTac
  ,gn.DienGiaiPPMo
 FROM  
	dbo.GPB_NHANMAU gn  
	INNER JOIN GPB_KETQUAGPB kq  
			ON kq.SoBN				= gn.SoBN  
				AND kq.SoTieuBan	= gn.SoTieuBan
	LEFT JOIN GPB_DM_NHANVIEN nvi	
			ON nvi.MaNhanVien		= kq.UserName
	LEFT JOIN GPB_DM_NHANVIEN nv2	
			ON nv2.MaNhanVien		= kq.UserUpdate
 WHERE  
  kq.SoTieuBan	= @sotieuban  
  AND kq.Lan		= @lan
END  
  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQ_STB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[usp_GPB_GetKQ_STB]  
@sotieuban AS VARCHAR(10)  
,@lan AS SMALLINT
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
 SELECT  
  kq.SoTieuBan  
  ,kq.KQDaiThe  
  ,kq.KQViThe  
  ,kq.KetLuan  
  ,kq.IDBacSiTH  
  ,kq.IDKTV  
  ,kq.CDate   
  ,gn.DiaChi AS DiaChi  
  ,kq.SoTieuBan  
  ,kq.UserName  
  ,gn.GioiTinh
  ,gn.SoHS
  ,gn.SoNhapVien
  ,gn.SoBN
  ,udv.TenDonVi as TenDViChiDinh--dvguimau
  ,gn.DienThoai  
  ,gn.ChatBP
  ,gn.HoTen
  ,gn.NamSinh
  ,gn.Tuoi
  ,gn.Nghe
  ,gn.ChuanDoan
  ,gn.NgayLayMau
  ,ptv.ChucDanh +' '+ ptv.HoTen AS PTVien
  ,''							AS  PPMo
  ,gn.NgayNhan
  ,ubs.ChucDanh +' '+ ubs.HoTen AS HoTenBSTH
  ,bsc.ChucDanh +' '+ bsc.HoTen AS HoTenBSCD   
  ,kq.IDPPNhuom
  ,kq.SoLam
  ,kq.SoLamHM
  ,gk.ChucDanh +' '+ gk.HoTen	AS HoTenKTV
  ,kq.NgayLenLam
  ,ncl.ChucDanh +' '+ ncl.HoTen AS HoTenCat
  ,kq.NgayCat
  ,gn.SlgMau
  ,gn.NgayNhan
  ,nvi.HoTen AS UserName
  ,nv2.HoTen AS UserUpdate
  ,kq.SlgMauCat
  ,kq.GhiChu
  ,gn.SoNhapVien
  ,kq.isPhatHanh
  ,gn.GhiChuTraKQ AS GhiChuTraKQ
  ,kq.KQDaiThe_Uni  
  ,kq.KQViThe_Uni  
  ,kq.KetLuan_Uni
  ,kq.IDDoiTac
  ,gn.DienGiaiPPMo
 FROM  
  GPB_KETQUAGPB kq  
  INNER JOIN dbo.GPB_NHANMAU	AS gn	
		ON gn.SoTieuBan		= kq.SoTieuBan
		AND gn.SoBN			= kq.SoBN   
  INNER JOIN GPB_DVGUIMAU		AS udv	
		ON gn.IDDViGuiMau	= udv.MaDonVi
  INNER JOIN GPB_DM_BACSI		AS ubs	
		ON kq.IDBacSiTH		= ubs.IDBS
  LEFT JOIN uvw_HIS_BacSi		AS ptv	
		ON gn.PTVien	= ptv.IDBS
  LEFT JOIN uvw_HIS_BacSi		AS bsc	
		ON gn.BSiChiDinh = bsc.IDBS
  --LEFT JOIN uvw_phongmo_PPMo	AS upp	
		--ON gn.PPMo	= upp.ppmoid
  LEFT JOIN GPB_KTV				AS gk	
		ON kq.IDKTV = gk.IDKTV
  LEFT JOIN GPB_DM_BACSI		AS ncl	
		ON kq.IDNguoiCat		= ncl.IDBS
  LEFT JOIN GPB_DM_NHANVIEN		AS nvi	
		ON nvi.MaNhanVien = kq.UserName
  LEFT JOIN GPB_DM_NHANVIEN		AS nv2	
		ON nv2.MaNhanVien = kq.UserName
 WHERE  
  kq.SoTieuBan = @sotieuban    
  AND kq.Lan = @lan  
END  

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetKQPAP]
@sotieuban AS VARCHAR(20)
,@SoHS AS VARCHAR(20)
AS
BEGIN
	SELECT
	ms.SoPhieu
	,ms.SoHS
	,ms.SoTieuBan AS SoTieuBan
	,ms.KetLuan
	,ms.KetLuanRtf
	,ms.BSTH AS IDBacSiTH
	,ms.KTV AS IDKTV
	,ms.LoaiBenhPham
	,ms.cDate
	,dt.IDBenh
	,dt.IDNhomBenh
	,gn.DiaChi 
	,gn.PTVien
	,gn.IDDViGuiMau
	,dvg.TenDonVi AS TenDViGuiMau
	--,ms.UserName
	,gn.ChatBP
	--,gn.Tuoi
	,gn.NamSinh
	,gn.Tuoi Tuoi
	,ms.GhiChu
	,nvi.HoTen AS UserName
	--,nv2.HoTen AS UserUpdate
	,N'' AS UserUpdate
	,ms.CDateUpdate
	,ms.isPhatHanh
	,gn.IDDoiTac
	
FROM
	dbo.GPB_KQBENHPAP					ms
	INNER JOIN dbo.GPB_KQBENHPAP_dtl	dt
			 ON dt.SoTieuBan = ms.SoTieuBan
	INNER JOIN dbo.GPB_NHANMAU		gn 
			ON  gn.SoTieuBan = ms.SoTieuBan											
	LEFT JOIN GPB_DVGUIMAU				dvg 
			ON gn.IDDViGuiMau = dvg.MaDonVi
	LEFT JOIN GPB_DM_NHANVIEN nvi	
			ON nvi.MaNhanVien = ms.UserName
	--LEFT JOIN GPB_DM_NHANVIEN nv2	
	--		ON nv2.MaNhanVien = ms.UserNameUpdate
WHERE 
	ms.SoTieuBan =	@sotieuban
	--AND ms.SoHS		=	@SoHS	
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetKQPAP_STB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_GetKQPAP_STB]
@sotieuban AS VARCHAR(10)  =''
AS
BEGIN
	SELECT
	ms.SoPhieu
	,ms.SoHS
	,ms.SoTieuBan AS SoTieuBan
	,ms.KetLuan
	,ms.KetLuanRtf
	,ms.BSTH AS IDBacSiTH
	,ms.KTV AS IDKTV
	,ms.LoaiBenhPham
	,ms.cDate
	,ms.UserName
	,dt.IDBenh
	,dt.IDNhomBenh
	,gn.DiaChi 	
	,gn.IDDViGuiMau
	,gn.DiaChi AS DiaChi  
	,gn.ChatBP
	,gn.NgayNhan
	,gn.GioiTinh
	,gn.SoHS
	,gn.SoNhapVien
	,gn.SoBN
	,udv.TenDonVi as TenDViChiDinh
	,gn.DienThoai  
	,gn.ChatBP
	,gn.HoTen
	,gn.NamSinh
	,gn.Tuoi
	,gn.Nghe
	,gn.ChuanDoan
	,gn.NgayLayMau
	,ubs.TenBacSi AS HoTenBSTH
	,ptv.HoTen AS PTVien
	,ms.GhiChu
	,ms.isPhatHanh
	,gn.IDDoiTac
FROM
	dbo.GPB_NHANMAU					AS gn
	INNER JOIN	dbo.GPB_KQBENHPAP		AS ms	
			ON ms.SoTieuBan		= gn.SoTieuBan				
	INNER JOIN	dbo.GPB_KQBENHPAP_dtl	AS dt	
			ON dt.SoTieuBan		= ms.SoTieuBan
	INNER JOIN	GPB_DVGUIMAU 			AS udv	
			ON gn.IDDViGuiMau	= udv.MaDonVi
	INNER JOIN	utb_DM_BacSi_BV			AS ubs	
			ON ms.BSTH			= ubs.MaBSi
	LEFT JOIN	GPB_DM_BACSI			AS ptv	
			ON gn.PTVien		= ptv.IDBS
WHERE 
	ms.SoTieuBan =	@sotieuban		
		
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetPPMo]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_GetPPMo] 
AS 
BEGIN 
 SELECT 
 MaSo [ppmoid] 
 ,MaSo
 ,TenPhuongPhapMo --[chidanh] 
 FROM utb_DM_PPMo
 where TinhTrang =0
END 
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_GetSoMax]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
--ALTER PROCEDURE [dbo].[usp_GPB_GetSoMax]
--@LoaiSo SMALLINT
--,@Nam SMALLINT
--,@Thang SMALLINT

--AS
--BEGIN
--	IF(@Thang =0)
--	BEGIN
--		SELECT 
--			sm.SoMax
--			,sm.Thang  
--			,sm.Nam
--			,lso.MaSo KyHieu
--		FROM GPB_SOMAX sm
--		inner join dbo.GPB_LOAI lso
--			on sm.LoaiSo = lso.IDLoai
--		WHERE LoaiSo = @LoaiSo
--			AND Nam = @Nam
--	END
--	ELSE
--	BEGIN
--		SELECT 
--			sm.SoMax
--			,sm.Thang  
--			,sm.Nam
--			,lso.MaSo KyHieu
--		FROM GPB_SOMAX sm
--		inner join dbo.GPB_LOAI lso
--			on sm.LoaiSo = lso.IDLoai
--		WHERE LoaiSo = @LoaiSo
--			AND Nam = @Nam
--			AND Thang = @Thang
--	END
--END


CREATE PROCEDURE [dbo].[usp_GPB_GetSoMax]
@LoaiSo SMALLINT
,@Nam SMALLINT
,@Thang SMALLINT

AS
BEGIN
    DECLARE @KyHieu VARCHAR(50);
    DECLARE @ExistsInLoai BIT = 0;
    DECLARE @ExistsInSoMax BIT = 0;

    -- Kiểm tra xem LoaiSo có tồn tại trong GPB_LOAI không
    SELECT @KyHieu = MaSo, @ExistsInLoai = 1
    FROM dbo.GPB_LOAI
    WHERE IDLoai = @LoaiSo;

    IF @ExistsInLoai = 1
    BEGIN
        IF (@Thang = 0)
        BEGIN
            -- Kiểm tra sự tồn tại trong GPB_SOMAX
            SELECT @ExistsInSoMax = 1
            FROM GPB_SOMAX
            WHERE LoaiSo = @LoaiSo AND Nam = @Nam;

            IF @ExistsInSoMax = 0
            BEGIN
                -- Init dữ liệu nếu không tồn tại
                INSERT INTO GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
                VALUES (@LoaiSo, @Nam, 0, 0, (SELECT TenLoai FROM dbo.GPB_LOAI WHERE IDLoai = @LoaiSo));
            END

            -- Select kết quả
            SELECT 
                sm.SoMax
                ,sm.Thang  
                ,sm.Nam
                ,@KyHieu AS KyHieu
            FROM GPB_SOMAX sm
            WHERE LoaiSo = @LoaiSo
                AND Nam = @Nam;
        END
        ELSE
        BEGIN
            -- Kiểm tra sự tồn tại trong GPB_SOMAX
            SELECT @ExistsInSoMax = 1
            FROM GPB_SOMAX
            WHERE LoaiSo = @LoaiSo AND Nam = @Nam AND Thang = @Thang;

            IF @ExistsInSoMax = 0
            BEGIN
                -- Init dữ liệu nếu không tồn tại
                INSERT INTO GPB_SOMAX (LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
                VALUES (@LoaiSo, @Nam, @Thang, 0, (SELECT TenLoai FROM dbo.GPB_LOAI WHERE IDLoai = @LoaiSo));
            END

            -- Select kết quả
            SELECT 
                sm.SoMax
                ,sm.Thang  
                ,sm.Nam
                ,@KyHieu AS KyHieu
            FROM GPB_SOMAX sm
            WHERE LoaiSo = @LoaiSo
                AND Nam = @Nam
                AND Thang = @Thang;
        END
    END
    ELSE
    BEGIN
        -- Nếu không tồn tại trong GPB_LOAI, có thể raise error hoặc return empty
        SELECT 
            0 AS SoMax
            ,NULL AS Thang  
            ,NULL AS Nam
            ,NULL AS KyHieu;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_HCDM_NHASANXUAT_DELETE]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


/* =========================================================
   2. Xóa nhà sản xuất theo mã
   ========================================================= */
CREATE PROCEDURE [dbo].[USP_GPB_HCDM_NHASANXUAT_DELETE]
    @MaNhaSanXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF ISNULL(LTRIM(RTRIM(@MaNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Mã nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.GPB_HCDM_NHASANXUAT
        WHERE MaNhaSanXuat = @MaNhaSanXuat
    )
    BEGIN
        RAISERROR(N'Không tìm thấy nhà sản xuất với mã đã cung cấp.', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.GPB_HCDM_NHASANXUAT
    WHERE MaNhaSanXuat = @MaNhaSanXuat;

    SELECT N'Xóa nhà sản xuất thành công.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_HCDM_NHASANXUAT_GET_ALL_BY_TRANGTHAI]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


/* =========================================================
   5. Lấy tất cả nhà sản xuất theo trạng thái
   ========================================================= */
CREATE PROCEDURE [dbo].[USP_GPB_HCDM_NHASANXUAT_GET_ALL_BY_TRANGTHAI]
    @TrangThai INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @TrangThai NOT IN (0, 1)
    BEGIN
        RAISERROR(N'Trạng thái chỉ được phép là 0 hoặc 1.', 16, 1);
        RETURN;
    END

    SELECT
        MaNhaSanXuat,
        TenNhaSanXuat,
        TrangThai,
        DiaChi,
        SoDienThoai,
        Email,
        MaSoThue
    FROM dbo.GPB_HCDM_NHASANXUAT
    WHERE TrangThai = @TrangThai
    ORDER BY TenNhaSanXuat;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_HCDM_NHASANXUAT_GET_BY_MA]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


/* =========================================================
   4. Lấy nhà sản xuất theo mã
   ========================================================= */
CREATE PROCEDURE [dbo].[USP_GPB_HCDM_NHASANXUAT_GET_BY_MA]
    @MaNhaSanXuat NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF ISNULL(LTRIM(RTRIM(@MaNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Mã nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    SELECT
        MaNhaSanXuat,
        TenNhaSanXuat,
        TrangThai,
        DiaChi,
        SoDienThoai,
        Email,
        MaSoThue
    FROM dbo.GPB_HCDM_NHASANXUAT
    WHERE MaNhaSanXuat = @MaNhaSanXuat;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_HCDM_NHASANXUAT_INSERT]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[USP_GPB_HCDM_NHASANXUAT_INSERT]
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT = 0,
    @DiaChi NVARCHAR(255) = NULL,
    @SoDienThoai VARCHAR(20) = NULL,
    @Email VARCHAR(255) = NULL,
    @MaSoThue VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaNhaSanXuat NVARCHAR(50);
    DECLARE @MaxNumber INT;

    -- Validate
    IF ISNULL(LTRIM(RTRIM(@TenNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Tên nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    IF @TrangThai NOT IN (0,1)
    BEGIN
        RAISERROR(N'Trạng thái chỉ được phép là 0 hoặc 1.', 16, 1);
        RETURN;
    END

    /* =====================================================
       Lấy số thứ tự lớn nhất hiện tại
       ===================================================== */
    SELECT @MaxNumber = MAX(
        TRY_CAST(SUBSTRING(MaNhaSanXuat, 4, LEN(MaNhaSanXuat)) AS INT)
    )
    FROM dbo.GPB_HCDM_NHASANXUAT
    WHERE MaNhaSanXuat LIKE 'NSX%';

    -- Nếu chưa có dữ liệu
    IF @MaxNumber IS NULL
        SET @MaxNumber = 0;

    SET @MaxNumber = @MaxNumber + 1;

    /* =====================================================
       Format mã: NSX0001
       ===================================================== */
    SET @MaNhaSanXuat = 'NSX' + RIGHT('0000' + CAST(@MaxNumber AS VARCHAR), 4);

    /* =====================================================
       Insert
       ===================================================== */
    INSERT INTO dbo.GPB_HCDM_NHASANXUAT
    (
        MaNhaSanXuat,
        TenNhaSanXuat,
        TrangThai,
        DiaChi,
        SoDienThoai,
        Email,
        MaSoThue
    )
    VALUES
    (
        @MaNhaSanXuat,
        @TenNhaSanXuat,
        @TrangThai,
        @DiaChi,
        @SoDienThoai,
        @Email,
        @MaSoThue
    );

    -- Trả về mã vừa tạo
    SELECT 
        @MaNhaSanXuat AS MaNhaSanXuat,
        N'Thêm nhà sản xuất thành công.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_GPB_HCDM_NHASANXUAT_UPDATE]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


/* =========================================================
   3. Cập nhật nhà sản xuất
   ========================================================= */
CREATE PROCEDURE [dbo].[USP_GPB_HCDM_NHASANXUAT_UPDATE]
    @MaNhaSanXuat NVARCHAR(50),
    @TenNhaSanXuat NVARCHAR(255),
    @TrangThai INT,
    @DiaChi NVARCHAR(255) = NULL,
    @SoDienThoai VARCHAR(20) = NULL,
    @Email VARCHAR(255) = NULL,
    @MaSoThue VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF ISNULL(LTRIM(RTRIM(@MaNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Mã nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    IF ISNULL(LTRIM(RTRIM(@TenNhaSanXuat)), '') = ''
    BEGIN
        RAISERROR(N'Tên nhà sản xuất không được để trống.', 16, 1);
        RETURN;
    END

    IF @TrangThai NOT IN (0, 1)
    BEGIN
        RAISERROR(N'Trạng thái chỉ được phép là 0 hoặc 1.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.GPB_HCDM_NHASANXUAT
        WHERE MaNhaSanXuat = @MaNhaSanXuat
    )
    BEGIN
        RAISERROR(N'Không tìm thấy nhà sản xuất để cập nhật.', 16, 1);
        RETURN;
    END

    UPDATE dbo.GPB_HCDM_NHASANXUAT
    SET
        TenNhaSanXuat = @TenNhaSanXuat,
        TrangThai = @TrangThai,
        DiaChi = @DiaChi,
        SoDienThoai = @SoDienThoai,
        Email = @Email,
        MaSoThue = @MaSoThue
    WHERE MaNhaSanXuat = @MaNhaSanXuat;

    SELECT N'Cập nhật nhà sản xuất thành công.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_Ins_BSiBV]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_Ins_BSiBV]
@MaBSi varchar(100),
@TenBacSi nvarchar(500),
@TinhTrang smallint
AS
BEGIN
	INSERT INTO dbo.utb_DM_BacSi_BV
           (MaBSi
           ,TenBacSi
           ,TinhTrang)
     VALUES
           (@MaBSi
           ,@TenBacSi
           ,@TinhTrang)
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertDaXacNhan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
    
-- =============================================    
-- Author:  <Author,,Name>    
-- Create date: <Create Date,,>    
-- Description: <Description,,>    
-- =============================================    
CREATE PROCEDURE [dbo].[usp_GPB_InsertDaXacNhan]    
 @IDChiTietChiDinh BIGINT = NULL
,@SoHS			VARCHAR(20)    
,@SoBN			VARCHAR(20)    
,@SoNhapVien	VARCHAR(20)    
,@LoaiBN		INT    
,@HoTen			NVARCHAR(150)    
,@NamSinh		INT    
,@GioiTinh		BIT    
,@NgayLayMau	VARCHAR(30)    
,@NgayNhan		VARCHAR(30)    
,@ChuanDoan		NVARCHAR(900)    
,@DViChiDinh	NVARCHAR(20)    
,@PTVien		NVARCHAR(50) 
,@DVuCode		VARCHAR(30)    
,@DViThucHien	NVARCHAR(30)    
,@BSiChiDinh	INT    
,@Nghe			NVARCHAR(50)    
,@IDDViGuiMau	NVARCHAR(20) 
,@ThanhTien		INT =0
,@DiaChi		NVARCHAR(850)=''    
,@SoTieuBan		VARCHAR(20)    
,@Tuoi			INT =0    
,@ChatBP		NVARCHAR(1050) =''
,@DienThoai		VARCHAR(22) =''
,@NgayGioCDMau	VARCHAR(50)=''    
,@SlgMau		INT =0    
,@DDCoDinhMau	INT =0
,@Slg			INT =0    
,@NgayDongTien	VARCHAR(30) 
,@NgayChiDinh	VARCHAR(30)   
,@PPMo			VARCHAR(50)
,@Para			VARCHAR(10) =''
,@DoiTuong		INT =0 
,@DonGia		INT =0 
,@DoiTac		INT =0 
,@Ver			VARCHAR(550) =''
,@IDNhanVienSale INT =0 
,@TyleCK		INT =0 
,@DienGiaiPPMo	NVARCHAR (500) =N''
,@ListMarker	VARCHAR (500) =''
,@SlgLo			int =0
,@IDMoTang		int = 0
AS    
BEGIN    
	set @Tuoi = (YEAR(GETDATE() ) - @NamSinh)
 INSERT INTO [dbo].GPB_NHANMAU
           ([IDChiTietChiDinh]
           ,[SoHS]    
           ,[SoBN]    
           ,[SoNhapVien]    
           ,[LoaiBN]    
           ,[HoTen]    
           ,[NamSinh]    
           ,[GioiTinh]    
           ,[NgayLayMau] 
		   ,NgayNhan
           ,[ChuanDoan] 
           ,[DVuCode]    
           ,[DViThucHien]    
           ,[BSiChiDinh]    
           ,[Nghe]    
           ,[IDDViGuiMau]    
           ,[SoTien]    
           ,[DiaChi]    
           ,[SoTieuBan]    
           ,[Tuoi]		
		   ,[ChatBP]
		   ,[DienThoai]
           ,[NgayGioCDMau]
           ,[SlgMau]
           ,[DDCoDinhMau]
           ,Slg
           ,NgayDongTien
		   ,PTVien
		   ,NgayChiDinh
		   ,DViChiDinh
		   ,PPMo
		   ,Para
		   ,DoiTuong
		   ,DonGia
		   ,IDDoiTac
		   ,CVer
		   ,IDNhanVienSale
		   ,TyleCK
		   ,DienGiaiPPMo
		   ,IDMarker
		   ,IDCoQuan
		   ,SlgLo
           )    
     VALUES    
           (@IDChiTietChiDinh
           ,@SoHS    
           ,@SoBN    
           ,@SoNhapVien    
           ,@LoaiBN    
           ,@HoTen    
           ,@NamSinh    
           ,@GioiTinh    
           ,@NgayLayMau      
		   ,@NgayNhan           
           ,@ChuanDoan     
           ,@DVuCode    
           ,@DViThucHien    
           ,@BSiChiDinh    
           ,@Nghe    
           ,@IDDViGuiMau    
           ,@ThanhTien    
           ,@DiaChi    
           ,@SoTieuBan    
           ,@Tuoi
		   ,@ChatBP
		   ,@DienThoai
		   ,GETDATE() 
		   ,@SlgMau
		   ,@DDCoDinhMau
		   ,@Slg
		   ,@NgayDongTien
		   ,@PTVien
		   ,@NgayChiDinh
		   ,@DViChiDinh
		   ,@PPMo
		   ,@Para
		   ,@DoiTuong	
		   ,@DonGia	
		   ,@DoiTac	
		   ,@Ver
		   ,@IDNhanVienSale
		   ,@TyleCK
		   ,@DienGiaiPPMo
		   ,@ListMarker
		   ,@IDMoTang
		   ,@SlgLo
           )    
END    

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQ]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
        
-- =============================================        
-- Author:  <Author,,Name>        
-- Create date: <Create Date,,>        
-- Description: <Description,,>        
-- =============================================        
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQ]        
 @SoBN AS VARCHAR(20)        
,@Lan AS int         
,@KQDaiThe AS NVARCHAR(max)        
,@KQViThe AS NVARCHAR(max)        
,@KetLuan AS NVARCHAR(max)        
,@urlHinh AS NVARCHAR(500)        
,@IDBacSiTH AS VARCHAR(50)         
,@CDate AS DATETIME        
,@SoTB AS VARCHAR(20)        
,@IDKTV AS VARCHAR(50)         
,@LoaiKQ AS SMALLINT =0        
,@Host AS VARCHAR(255)=''        
,@UserName AS VARCHAR(255)=''     
--add 23.01.2015  
,@SoLam AS int=NULL    
,@IDNguoiCat AS VARCHAR(50)=NULL        
,@NgayCat AS DATETIME=NULL        
,@NgayLenLam AS DATETIME=NULL       
,@IDPPNhuom AS VARCHAR(50)=NULL    
,@SoLamHM AS int=NULL
,@SoMauCat AS INT = NULL     
,@GhiChu AS NVARCHAR(max)  =NULL
--end add 
,@DoiTac AS int=NULL
,@KQDaiThe_ENG AS NVARCHAR(max)  =NULL      
,@KQViThe_ENG AS NVARCHAR(max)   =NULL     
,@KetLuan_ENG AS NVARCHAR(max)  =NULL
AS        
BEGIN        
 INSERT INTO [dbo].[GPB_KETQUAGPB]        
           ( [SoBN]        
			 ,[Lan]            
			 ,[KQDaiThe]        
			 ,[KQViThe]        
			 ,[KetLuan]          
			 ,[urlHinh]              
			 ,[IDBacSiTH]           
			 ,[CDate]        
			 ,[SoTieuBan]        
			 ,[IDKTV]        
			 ,[LoaiKQ]        
			 ,[Host]        
			 ,[UserName]
			 ,[SoLam]
			 ,[IDNguoiCat]
			 ,[NgayCat]
			 ,[NgayLenLam]
			 ,[IDPPNhuom]      
			 ,SoLamHM
			,SlgMauCat
			,GhiChu
			,[KQDaiThe_Uni]        
			,[KQViThe_Uni]        
			,[KetLuan_Uni]     
			,IDDoiTac)        
     VALUES        
           ( @SoBN          
		   ,@Lan              
		   ,@KQDaiThe_ENG        
		   ,@KQViThe_ENG        
		   ,@KetLuan_ENG        
		   ,@urlHinh         
		   ,@IDBacSiTH          
		   ,{fn CURRENT_DATE()} -- "date only"
            ,@SoTB        
            ,@IDKTV        
            ,@LoaiKQ        
            ,HOST_NAME()       
            ,@UserName
			,@SoLam 
			,@IDNguoiCat   
			,@NgayCat  
			,@NgayLenLam    
			,@IDPPNhuom
            ,@SoLamHM 
            ,@SoMauCat
			,@GhiChu
			,@KQDaiThe      
		    ,@KQViThe      
		    ,@KetLuan   
			,@DoiTac)        
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
      
-- =============================================      
-- Author:  <Author,,Name>      
-- Create date: <Create Date,,>      
-- Description: <Description,,>      
-- =============================================      
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQPAP]      
 @SoPhieu AS  varchar(20)      
,@SoTieuBan AS varchar(10)      
,@SoHS AS varchar(20)      
,@KetLuan AS nvarchar(2500)      
,@BSTH AS varchar(50)      
,@KTV AS varchar(50)      
,@LoaiBenhPham AS smallint      
,@Host AS varchar(100)      
,@UserName AS varchar(100)      
,@cDate AS datetime      
,@pDate AS datetime      
,@GhiChu  AS nvarchar(2500)  =''
,@DoiTac AS int=NULL
,@KetLuan_rft AS nvarchar(max)  =NULL
,@KetLuan_ENG AS nvarchar(2500) =NULL
,@KetLuan_ENG_rft AS nvarchar(max) =NULL
 
AS      
BEGIN      
  INSERT INTO [dbo].[GPB_KQBENHPAP]      
           ([SoPhieu]      
           ,[SoTieuBan]      
           ,[SoHS]      
           ,[KetLuan]      
           ,[BSTH]      
           ,[KTV]      
           ,[LoaiBenhPham]      
           ,[Host]      
           ,[UserName]      
           ,[cDate]      
           ,[pDate]
           ,[GhiChu]
		   ,[KetLuan_ENG]
		   ,IDDoiTac
		   ,KetLuanRtf
		   ,KetLuan_ENGRtf)     
     VALUES      
           (@SoPhieu      
           ,@SoTieuBan      
           ,@SoHS      
           ,@KetLuan      
           ,@BSTH      
           ,@KTV      
           ,@LoaiBenhPham      
           ,HOST_NAME()      
           ,@UserName      
           ,{fn CURRENT_DATE()} -- "date only"
           ,{fn CURRENT_TIMESTAMP()} --"date & time" 
           ,@GhiChu
		   ,@KetLuan_ENG
		   ,@DoiTac
		   ,@KetLuan_rft
		   ,@KetLuan_ENG_rft
		   )     
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_InsertKQPAP_dtl]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_InsertKQPAP_dtl]
@SoTieuBan AS varchar(15)
,@IDBenh AS smallint
,@IDNhomBenh AS smallint
AS
BEGIN
	 INSERT INTO [dbo].[GPB_KQBENHPAP_dtl]
           (SoTieuBan
           ,[IDBenh]
           ,[IDNhomBenh])
     VALUES
           (@SoTieuBan
           ,@IDBenh
           ,@IDNhomBenh)           
  
END


GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_GanSoTieuBanChoMoTaDaiThe]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
   11. Gán số tiêu bản chính thức cho bản ghi nhập tạm
   ========================================================= */
CREATE   PROCEDURE [dbo].[usp_GPB_TECH_GanSoTieuBanChoMoTaDaiThe]
    @MoTaDaiTheID BIGINT,
    @SoTieuBan NVARCHAR(50),
    @NguoiCapSoTieuBan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.GPB_TECH_MoTaDaiThe
        WHERE SoTieuBan = @SoTieuBan
          AND IsDeleted = 0
          AND MoTaDaiTheID <> @MoTaDaiTheID
    )
    BEGIN
        RAISERROR(N'Số tiêu bản đã tồn tại, không thể gán trùng số tiêu bản.', 16, 1);
        RETURN;
    END;

    BEGIN TRAN;

    UPDATE dbo.GPB_TECH_MoTaDaiThe
    SET SoTieuBan = @SoTieuBan,
        TrangThaiSoTieuBan = CASE WHEN TrangThaiSoTieuBan = 0 THEN 2 ELSE TrangThaiSoTieuBan END,
        NgayCapSoTieuBan = GETDATE(),
        NguoiCapSoTieuBan = @NguoiCapSoTieuBan,
        NguoiSua = @NguoiCapSoTieuBan,
        NgaySua = GETDATE()
    WHERE MoTaDaiTheID = @MoTaDaiTheID
      AND IsDeleted = 0;

    UPDATE dbo.GPB_TECH_MoTaDaiThe_Block
    SET SoTieuBan = @SoTieuBan,
        NguoiSua = @NguoiCapSoTieuBan,
        NgaySua = GETDATE()
    WHERE MoTaDaiTheID = @MoTaDaiTheID
      AND IsDeleted = 0;

    UPDATE dbo.GPB_TECH_MoTaDaiThe_HinhAnh
    SET SoTieuBan = @SoTieuBan
    WHERE MoTaDaiTheID = @MoTaDaiTheID
      AND IsDeleted = 0;

    COMMIT TRAN;
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_CapNhatSoMaxLoai99]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_CapNhatSoMaxLoai99]
    @SoTieuBan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LengSTB INT,
            @Nam INT = RIGHT(YEAR(GETDATE()),2),
            @SoNumber INT;

    SET @SoTieuBan = LTRIM(RTRIM(ISNULL(@SoTieuBan, N'')));
    IF @SoTieuBan = N'' RETURN;

    SELECT TOP 1 @LengSTB = ISNULL(NULLIF(LengSTB, 0), 5)
    FROM dbo.GPB_LOAI
    WHERE IDLoai = 4;

    IF @LengSTB IS NULL OR @LengSTB <= 0
        SET @LengSTB = 5;

    SET @SoNumber = TRY_CONVERT(INT, RIGHT(@SoTieuBan, @LengSTB));
    IF @SoNumber IS NULL RETURN;

    BEGIN TRY
        BEGIN TRAN;

        IF EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WITH (UPDLOCK, HOLDLOCK) WHERE LoaiSo = 99 AND Nam = @Nam)
        BEGIN
            UPDATE dbo.GPB_SOMAX
            SET SoMax = CASE WHEN ISNULL(SoMax, 0) < @SoNumber THEN @SoNumber ELSE SoMax END,
                TenLoaiSo = ISNULL(NULLIF(TenLoaiSo, N''), N'Số tiêu bản đại thể tạm')
            WHERE LoaiSo = 99
              AND Nam = @Nam;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.GPB_SOMAX(LoaiSo, Nam, Thang, SoMax, TenLoaiSo)
            VALUES(99, @Nam, 0, @SoNumber, N'Số tiêu bản đại thể tạm');
        END;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(N'Lỗi cập nhật GPB_SOMAX LoaiSo = 99: %s', 16, 1, @Err);
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_Delete]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* Ghi chú vận hành v4.5:
   - C# lấy root path bằng GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, conpk), giống getPathStrHinh của frmChupHinh_DSV2.
   - C# tạo thư mục năm/tháng giống CreateDir của frmChupHinh_DSV2: {root}\yyyy\yyMM.
   - Full path khi lưu/load hình đại thể: {root}\yyyy\yyMM\DT{SoTieuBan}\{TenFile}.
   - Khi lưu DB, form dùng NormalizeImageFileName(...) / Path.GetFileName(...) để chỉ truyền tên file vào TenFile và DuongDanFile.
*/

/* =========================================================
   v4.6 - Xóa toàn bộ thông tin mô tả đại thể
   - Xóa DB thật: Hình ảnh -> Block -> Header mô tả đại thể.
   - File hình vật lý được xóa ở code C# sau khi lấy danh sách path từ dữ liệu đã load.
   ========================================================= */
CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_Delete]
    @MoTaDaiTheID BIGINT = NULL,
    @SoTieuBan NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ID BIGINT;

    SELECT TOP 1 @ID = MoTaDaiTheID
    FROM dbo.GPB_TECH_MoTaDaiThe
    WHERE
        (@MoTaDaiTheID IS NOT NULL AND @MoTaDaiTheID > 0 AND MoTaDaiTheID = @MoTaDaiTheID)
        OR
        (
            ISNULL(@MoTaDaiTheID, 0) <= 0
            AND @SoTieuBan IS NOT NULL
            AND (SoTieuBan = @SoTieuBan OR SoTieuBanTam = @SoTieuBan)
        );

    IF @ID IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy dữ liệu mô tả đại thể cần xóa.', 16, 1);
        RETURN;
    END;

    BEGIN TRAN;

    DELETE FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh
    WHERE MoTaDaiTheID = @ID;

    DELETE FROM dbo.GPB_TECH_MoTaDaiThe_Block
    WHERE MoTaDaiTheID = @ID;

    DELETE FROM dbo.GPB_TECH_MoTaDaiThe
    WHERE MoTaDaiTheID = @ID;

    COMMIT TRAN;
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_GetBySoTieuBan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* Recreate GetBySoTieuBan: không dùng function SQL, trả về tên file đang lưu trong DB. */
CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_GetBySoTieuBan]
    @SoTieuBan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 *
    FROM dbo.GPB_TECH_MoTaDaiThe
    WHERE IsDeleted = 0
      AND (SoTieuBan = @SoTieuBan OR SoTieuBanTam = @SoTieuBan)
    ORDER BY MoTaDaiTheID DESC;

    DECLARE @MoTaDaiTheID BIGINT;
    SELECT TOP 1 @MoTaDaiTheID = MoTaDaiTheID
    FROM dbo.GPB_TECH_MoTaDaiThe
    WHERE IsDeleted = 0
      AND (SoTieuBan = @SoTieuBan OR SoTieuBanTam = @SoTieuBan)
    ORDER BY MoTaDaiTheID DESC;

    SELECT *
    FROM dbo.GPB_TECH_MoTaDaiThe_Block
    WHERE IsDeleted = 0
      AND MoTaDaiTheID = @MoTaDaiTheID
    ORDER BY ThuTu, BlockID;

    SELECT
        HinhAnhID,
        MoTaDaiTheID,
        BlockID,
        SoTieuBan,
        SoTieuBanTam,
        LoaiHinh,
        TenFile,
        DuongDanFile,
        MoTa,
        ThuTu,
        IsDeleted,
        NguoiTao,
        NgayTao,
        NguoiSua,
        NgaySua
    FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh
    WHERE IsDeleted = 0
      AND MoTaDaiTheID = @MoTaDaiTheID
    ORDER BY ThuTu, HinhAnhID;
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_GetForKetQuaGPB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_GetForKetQuaGPB]
    @SoDaiThe NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @SoDaiThe = LTRIM(RTRIM(ISNULL(@SoDaiThe, N'')));

    IF @SoDaiThe = N''
    BEGIN
        SELECT TOP 0
            CAST(NULL AS BIGINT) AS MoTaDaiTheID,
            CAST(NULL AS NVARCHAR(50)) AS SoTieuBan,
            CAST(NULL AS NVARCHAR(50)) AS SoTieuBanTam,
            CAST(NULL AS NVARCHAR(MAX)) AS MoTaTongHop,
            CAST(NULL AS INT) AS SLgMau,
            CAST(NULL AS INT) AS SoLuongMau,
            CAST(NULL AS INT) AS SLgBlock,
            CAST(NULL AS INT) AS TongSoLuongBlock,
            CAST(NULL AS INT) AS TongSoLuongLam,
            CAST(NULL AS DATETIME) AS NgayMoTa,
            CAST(NULL AS NVARCHAR(50)) AS IDNguoiLamDaiThe,
            CAST(NULL AS INT) AS TrangThaiSoTieuBan,
            CAST(NULL AS BIT) AS IsLocked,
            CAST(NULL AS NVARCHAR(255)) AS HinhIn1File,
            CAST(NULL AS NVARCHAR(1000)) AS HinhIn1DuongDanFile,
            CAST(NULL AS NVARCHAR(50)) AS HinhIn1LoaiHinh,
            CAST(NULL AS NVARCHAR(255)) AS HinhIn2File,
            CAST(NULL AS NVARCHAR(1000)) AS HinhIn2DuongDanFile,
            CAST(NULL AS NVARCHAR(50)) AS HinhIn2LoaiHinh;
        RETURN;
    END;

    ;WITH M AS
    (
        SELECT TOP 1 m.*
        FROM dbo.GPB_TECH_MoTaDaiThe m
        WHERE ISNULL(m.IsDeleted, 0) = 0
          AND ISNULL(m.IsLocked, 0) = 0
          AND (m.SoTieuBan = @SoDaiThe OR m.SoTieuBanTam = @SoDaiThe)
        ORDER BY m.MoTaDaiTheID DESC
    ),
    IMG AS
    (
        SELECT
            h.MoTaDaiTheID,
            h.LoaiHinh,
            h.TenFile,
            h.DuongDanFile,
            ROW_NUMBER() OVER
            (
                PARTITION BY h.MoTaDaiTheID
                ORDER BY CASE h.LoaiHinh WHEN N'IN_DAI_THE_1' THEN 1 WHEN N'IN_DAI_THE_2' THEN 2 ELSE 99 END,
                         ISNULL(h.ThuTu, 999), h.HinhAnhID
            ) AS RN
        FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh h
        INNER JOIN M ON M.MoTaDaiTheID = h.MoTaDaiTheID
        WHERE ISNULL(h.IsDeleted, 0) = 0
          AND ISNULL(h.LoaiHinh, N'') IN (N'IN_DAI_THE_1', N'IN_DAI_THE_2')
    )
    SELECT
        m.MoTaDaiTheID,
        m.SoTieuBan,
        m.SoTieuBanTam,
        m.MoTaTongHop,
        ISNULL(NULLIF(m.SlgMau, 0), 1) AS SLgMau,
        ISNULL(NULLIF(m.SlgMau, 0), 1) AS SoLuongMau,
        ISNULL(NULLIF(m.SLgBlock, 0), ISNULL(NULLIF(bl.TongSoLuongBlock, 0), 1)) AS SLgBlock,
        ISNULL(NULLIF(bl.TongSoLuongBlock, 0), ISNULL(NULLIF(m.SLgBlock, 0), 1)) AS TongSoLuongBlock,
        ISNULL(NULLIF(bl.TongSoLuongLam, 0), ISNULL(NULLIF(m.SLgBlock, 0), 1)) AS TongSoLuongLam,
        m.NgayMoTa,
        m.IDNguoiLamDaiThe,
        m.TrangThaiSoTieuBan,
        m.IsLocked,
        i1.TenFile AS HinhIn1File,
        i1.DuongDanFile AS HinhIn1DuongDanFile,
        i1.LoaiHinh AS HinhIn1LoaiHinh,
        i2.TenFile AS HinhIn2File,
        i2.DuongDanFile AS HinhIn2DuongDanFile,
        i2.LoaiHinh AS HinhIn2LoaiHinh
    FROM M m
    OUTER APPLY
    (
        SELECT
            SUM(ISNULL(b.SoLuongBlock, 0)) AS TongSoLuongBlock,
            SUM(ISNULL(b.SoLuongLam, ISNULL(b.SoLuongBlock, 0))) AS TongSoLuongLam
        FROM dbo.GPB_TECH_MoTaDaiThe_Block b
        WHERE b.MoTaDaiTheID = m.MoTaDaiTheID
          AND ISNULL(b.IsDeleted, 0) = 0
    ) bl
    LEFT JOIN IMG i1 ON i1.MoTaDaiTheID = m.MoTaDaiTheID AND i1.RN = 1
    LEFT JOIN IMG i2 ON i2.MoTaDaiTheID = m.MoTaDaiTheID AND i2.RN = 2;
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_GetImagesForKetQuaGPB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_GetImagesForKetQuaGPB]
    @SoDaiThe NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET @SoDaiThe = LTRIM(RTRIM(ISNULL(@SoDaiThe, N'')));

    IF @SoDaiThe = N''
    BEGIN
        SELECT TOP 0
            CAST(NULL AS BIGINT) AS MoTaDaiTheID,
            CAST(NULL AS NVARCHAR(50)) AS SoTieuBan,
            CAST(NULL AS NVARCHAR(50)) AS SoTieuBanTam,
            CAST(NULL AS BIT) AS IsLocked,
            CAST(NULL AS DATETIME) AS NgayMoTa,
            CAST(NULL AS NVARCHAR(255)) AS HinhIn1File,
            CAST(NULL AS NVARCHAR(1000)) AS HinhIn1DuongDanFile,
            CAST(NULL AS NVARCHAR(50)) AS HinhIn1LoaiHinh,
            CAST(NULL AS NVARCHAR(255)) AS HinhIn2File,
            CAST(NULL AS NVARCHAR(1000)) AS HinhIn2DuongDanFile,
            CAST(NULL AS NVARCHAR(50)) AS HinhIn2LoaiHinh;
        RETURN;
    END;

    ;WITH M AS
    (
        SELECT TOP 1 m.*
        FROM dbo.GPB_TECH_MoTaDaiThe m
        WHERE ISNULL(m.IsDeleted, 0) = 0
          AND (m.SoTieuBan = @SoDaiThe OR m.SoTieuBanTam = @SoDaiThe)
        ORDER BY m.MoTaDaiTheID DESC
    ),
    IMG AS
    (
        SELECT
            h.MoTaDaiTheID,
            h.LoaiHinh,
            h.TenFile,
            h.DuongDanFile,
            ROW_NUMBER() OVER
            (
                PARTITION BY h.MoTaDaiTheID
                ORDER BY CASE h.LoaiHinh WHEN N'IN_DAI_THE_1' THEN 1 WHEN N'IN_DAI_THE_2' THEN 2 ELSE 99 END,
                         ISNULL(h.ThuTu, 999), h.HinhAnhID
            ) AS RN
        FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh h
        INNER JOIN M ON M.MoTaDaiTheID = h.MoTaDaiTheID
        WHERE ISNULL(h.IsDeleted, 0) = 0
          AND ISNULL(h.LoaiHinh, N'') IN (N'IN_DAI_THE_1', N'IN_DAI_THE_2')
    )
    SELECT
        m.MoTaDaiTheID,
        m.SoTieuBan,
        m.SoTieuBanTam,
        m.IsLocked,
        m.NgayMoTa,
        i1.TenFile AS HinhIn1File,
        i1.DuongDanFile AS HinhIn1DuongDanFile,
        i1.LoaiHinh AS HinhIn1LoaiHinh,
        i2.TenFile AS HinhIn2File,
        i2.DuongDanFile AS HinhIn2DuongDanFile,
        i2.LoaiHinh AS HinhIn2LoaiHinh
    FROM M m
    LEFT JOIN IMG i1 ON i1.MoTaDaiTheID = m.MoTaDaiTheID AND i1.RN = 1
    LEFT JOIN IMG i2 ON i2.MoTaDaiTheID = m.MoTaDaiTheID AND i2.RN = 2;
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_HinhAnh_Delete]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_HinhAnh_Delete]
    @HinhAnhID BIGINT = NULL,
    @SoTieuBan NVARCHAR(50) = NULL,
    @TenFile NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh
    WHERE
        (@HinhAnhID IS NOT NULL AND @HinhAnhID > 0 AND HinhAnhID = @HinhAnhID)
        OR
        (
            (ISNULL(@HinhAnhID, 0) <= 0)
            AND NULLIF(@TenFile, N'') IS NOT NULL
            AND TenFile = @TenFile
            AND
            (
                NULLIF(@SoTieuBan, N'') IS NULL
                OR SoTieuBan = @SoTieuBan
                OR SoTieuBanTam = @SoTieuBan
            )
        );
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_LockAfterKetQuaGPB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_LockAfterKetQuaGPB]
    @SoDaiThe NVARCHAR(50),
    @SoTieuBanChinhThuc NVARCHAR(50),
    @NguoiSua NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MoTaDaiTheID BIGINT;
    SET @SoDaiThe = LTRIM(RTRIM(ISNULL(@SoDaiThe, N'')));
    SET @SoTieuBanChinhThuc = LTRIM(RTRIM(ISNULL(@SoTieuBanChinhThuc, N'')));
    IF @SoDaiThe = N'' OR @SoTieuBanChinhThuc = N'' RETURN;

    SELECT TOP 1 @MoTaDaiTheID = m.MoTaDaiTheID
    FROM dbo.GPB_TECH_MoTaDaiThe m WITH (UPDLOCK, ROWLOCK)
    WHERE ISNULL(m.IsDeleted, 0) = 0
      AND (m.SoTieuBan = @SoDaiThe OR m.SoTieuBanTam = @SoDaiThe)
    ORDER BY m.MoTaDaiTheID DESC;

    IF @MoTaDaiTheID IS NULL RETURN;

    UPDATE dbo.GPB_TECH_MoTaDaiThe
    SET SoTieuBan = @SoTieuBanChinhThuc,
        TrangThaiSoTieuBan = CASE WHEN ISNULL(TrangThaiSoTieuBan, 0) = 0 THEN 2 ELSE TrangThaiSoTieuBan END,
        TrangThaiXuLy = 4,
        IsLocked = 1,
        NguoiSua = @NguoiSua,
        NgaySua = GETDATE()
    WHERE MoTaDaiTheID = @MoTaDaiTheID;

    IF OBJECT_ID('dbo.GPB_TECH_MoTaDaiThe_Block', 'U') IS NOT NULL
    BEGIN
        UPDATE dbo.GPB_TECH_MoTaDaiThe_Block
        SET SoTieuBan = @SoTieuBanChinhThuc,
            NguoiSua = @NguoiSua,
            NgaySua = GETDATE()
        WHERE MoTaDaiTheID = @MoTaDaiTheID
          AND ISNULL(IsDeleted, 0) = 0;
    END;

    IF OBJECT_ID('dbo.GPB_TECH_MoTaDaiThe_HinhAnh', 'U') IS NOT NULL
    BEGIN
        UPDATE dbo.GPB_TECH_MoTaDaiThe_HinhAnh
        SET SoTieuBan = @SoTieuBanChinhThuc,
            NguoiSua = @NguoiSua,
            NgaySua = GETDATE()
        WHERE MoTaDaiTheID = @MoTaDaiTheID
          AND ISNULL(IsDeleted, 0) = 0;
    END;
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_Report]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* =========================================================
   v4.8 - Report in kết quả mô tả đại thể
   Nội dung report gồm:
   - Số tiêu bản, số tiêu bản tạm
   - Họ tên, năm sinh, giới tính
   - Chất bệnh phẩm
   - Mô tả đại thể tổng hợp
   - Hình ảnh đã chọn in trong GPB_TECH_MoTaDaiThe_HinhAnh.LoaiHinh
   - Số lượng mẫu, số lượng block
   - Nhân viên cắt lọc / người làm đại thể
   ========================================================= */

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_Report]
    @SoTieuBan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MoTaDaiTheID BIGINT;

    SELECT TOP 1 @MoTaDaiTheID = MoTaDaiTheID
    FROM dbo.GPB_TECH_MoTaDaiThe
    WHERE IsDeleted = 0
      AND (SoTieuBan = @SoTieuBan OR SoTieuBanTam = @SoTieuBan)
    ORDER BY MoTaDaiTheID DESC;

    ;WITH Img AS
    (
        SELECT
            ha.HinhAnhID,
            ha.LoaiHinh,
            ha.TenFile,
            ha.DuongDanFile,
            ha.ThuTu,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE ha.LoaiHinh
                        WHEN N'IN_DAI_THE_1' THEN 1
                        WHEN N'IN_DAI_THE_2' THEN 2
                        ELSE 9
                    END,
                    ha.ThuTu,
                    ha.HinhAnhID
            ) AS RN
        FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh ha
        WHERE ha.IsDeleted = 0
          AND ha.MoTaDaiTheID = @MoTaDaiTheID
          AND ISNULL(ha.LoaiHinh, N'') <> N''
    )
    SELECT
        mt.MoTaDaiTheID,
        mt.SoTieuBan,
        mt.SoTieuBanTam,
        mt.HoTen,
        mt.NamSinh,
        mt.GioiTinh,
        mt.ChatBenhPham,
        mt.MoTaTongHop,
        mt.SlgMau,
        mt.SLgBlock,
        mt.IDNguoiLamDaiThe,
        mt.TenNguoiLamDaiThe,
        mt.TenNguoiLamDaiThe AS NhanVienCatLoc,
        mt.NgayNhanMau,
        mt.NgayMoTa,
        i1.LoaiHinh AS HinhIn1LoaiHinh,
        COALESCE(NULLIF(i1.TenFile, N''), i1.DuongDanFile) AS HinhIn1FileName,
        i2.LoaiHinh AS HinhIn2LoaiHinh,
        COALESCE(NULLIF(i2.TenFile, N''), i2.DuongDanFile) AS HinhIn2FileName
    FROM dbo.GPB_TECH_MoTaDaiThe mt
    LEFT JOIN Img i1 ON i1.RN = 1
    LEFT JOIN Img i2 ON i2.RN = 2
    WHERE mt.IsDeleted = 0
      AND mt.MoTaDaiTheID = @MoTaDaiTheID;
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_Save]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_Save]
    @SoTieuBan NVARCHAR(50) = NULL,
    @SoTieuBanTam NVARCHAR(50) = NULL,
    @TrangThaiSoTieuBan INT,
    @SoHS NVARCHAR(50) = NULL,
    @SoBN NVARCHAR(50) = NULL,
    @SoPhieu NVARCHAR(50) = NULL,
    @DVuCode NVARCHAR(50) = NULL,
    @TenDichVu NVARCHAR(500) = NULL,
    @HoTen NVARCHAR(250) = NULL,
    @NamSinh NVARCHAR(20) = NULL,
    @Tuoi NVARCHAR(50) = NULL,
    @GioiTinh NVARCHAR(20) = NULL,
    @DiaChi NVARCHAR(500) = NULL,
    @ChatBenhPham NVARCHAR(MAX) = NULL,
    @IDNguoiLamDaiThe NVARCHAR(50) = NULL,
    @TenNguoiLamDaiThe NVARCHAR(250) = NULL,
    @SlgMau INT = 1,
    @SLgBlock INT = 1,
    @IDCassette NVARCHAR(50) = NULL,
    @TenCassette NVARCHAR(250) = NULL,
    @KichThuocTong NVARCHAR(250) = NULL,
    @NgayNhanMau DATETIME = NULL,
    @NgayMoTa DATETIME = NULL,
    @MoTaTongHop NVARCHAR(MAX) = NULL,
    @GhiChu NVARCHAR(MAX) = NULL,
    @TrangThaiXuLy INT = 2,
    @NguoiTao NVARCHAR(50) = NULL,
    @MayTao NVARCHAR(250) = NULL,
    @Blocks dbo.GPB_TECH_MoTaDaiThe_BlockTVP READONLY,
    @Images dbo.GPB_TECH_MoTaDaiThe_HinhAnhTVP READONLY,
    @MoTaDaiTheID BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- v4.18: Không tự chuyển SoTieuBan sang SoTieuBanTam khi TrangThaiSoTieuBan = 0.
        -- Số tiêu bản do màn hình đại thể tạo vẫn lưu trực tiếp vào trường SoTieuBan.

        SELECT TOP 1 @MoTaDaiTheID = MoTaDaiTheID
        FROM dbo.GPB_TECH_MoTaDaiThe
        WHERE IsDeleted = 0
          AND
          (
                (NULLIF(@SoTieuBan, N'') IS NOT NULL AND SoTieuBan = @SoTieuBan)
                OR
                (NULLIF(@SoTieuBanTam, N'') IS NOT NULL AND SoTieuBanTam = @SoTieuBanTam)
          )
        ORDER BY MoTaDaiTheID DESC;

        IF ISNULL(@MoTaDaiTheID, 0) > 0
        BEGIN
            EXEC dbo.usp_GPB_TECH_MoTaDaiThe_Update
                @MoTaDaiTheID = @MoTaDaiTheID,
                @SoTieuBan = @SoTieuBan,
                @SoTieuBanTam = @SoTieuBanTam,
                @TrangThaiSoTieuBan = @TrangThaiSoTieuBan,
                @SoHS = @SoHS,
                @SoBN = @SoBN,
                @SoPhieu = @SoPhieu,
                @DVuCode = @DVuCode,
                @TenDichVu = @TenDichVu,
                @HoTen = @HoTen,
                @NamSinh = @NamSinh,
                @Tuoi = @Tuoi,
                @GioiTinh = @GioiTinh,
                @DiaChi = @DiaChi,
                @ChatBenhPham = @ChatBenhPham,
                @IDNguoiLamDaiThe = @IDNguoiLamDaiThe,
                @TenNguoiLamDaiThe = @TenNguoiLamDaiThe,
                @SlgMau = @SlgMau,
                @SLgBlock = @SLgBlock,
                @IDCassette = @IDCassette,
                @TenCassette = @TenCassette,
                @KichThuocTong = @KichThuocTong,
                @NgayNhanMau = @NgayNhanMau,
                @NgayMoTa = @NgayMoTa,
                @MoTaTongHop = @MoTaTongHop,
                @GhiChu = @GhiChu,
                @TrangThaiXuLy = @TrangThaiXuLy,
                @NguoiSua = @NguoiTao,
                @MaySua = @MayTao,
                @Blocks = @Blocks,
                @Images = @Images;

            RETURN;
        END;

        BEGIN TRAN;

        IF NULLIF(@SoTieuBan, N'') IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.GPB_TECH_MoTaDaiThe WHERE SoTieuBan = @SoTieuBan AND IsDeleted = 0)
        BEGIN
            RAISERROR(N'Số tiêu bản đã tồn tại trong bảng mô tả đại thể.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END;

        IF NULLIF(@SoTieuBanTam, N'') IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.GPB_TECH_MoTaDaiThe WHERE SoTieuBanTam = @SoTieuBanTam AND IsDeleted = 0)
        BEGIN
            RAISERROR(N'Số tiêu bản tạm đã tồn tại trong bảng mô tả đại thể.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END;

        INSERT INTO dbo.GPB_TECH_MoTaDaiThe
        (
            SoTieuBan,
            SoTieuBanTam,
            TrangThaiSoTieuBan,
            NgayCapSoTieuBan,
            NguoiCapSoTieuBan,
            SoHS,
            SoBN,
            SoPhieu,
            DVuCode,
            TenDichVu,
            HoTen,
            NamSinh,
            Tuoi,
            GioiTinh,
            DiaChi,
            ChatBenhPham,
            IDNguoiLamDaiThe,
            TenNguoiLamDaiThe,
            SlgMau,
            SLgBlock,
            IDCassette,
            TenCassette,
            KichThuocTong,
            NgayNhanMau,
            NgayMoTa,
            MoTaTongHop,
            GhiChu,
            TrangThaiXuLy,
            NguoiTao,
            NgayTao,
            MayTao,
            IsLocked,
            IsDeleted
        )
        VALUES
        (
            @SoTieuBan,
            @SoTieuBanTam,
            @TrangThaiSoTieuBan,
            CASE WHEN @TrangThaiSoTieuBan IN (1, 2) THEN GETDATE() ELSE NULL END,
            CASE WHEN @TrangThaiSoTieuBan IN (1, 2) THEN @NguoiTao ELSE NULL END,
            @SoHS,
            @SoBN,
            @SoPhieu,
            @DVuCode,
            @TenDichVu,
            @HoTen,
            @NamSinh,
            @Tuoi,
            @GioiTinh,
            @DiaChi,
            @ChatBenhPham,
            @IDNguoiLamDaiThe,
            @TenNguoiLamDaiThe,
            ISNULL(NULLIF(@SlgMau, 0), 1),
            ISNULL(NULLIF(@SLgBlock, 0), 1),
            @IDCassette,
            @TenCassette,
            @KichThuocTong,
            @NgayNhanMau,
            ISNULL(@NgayMoTa, GETDATE()),
            @MoTaTongHop,
            @GhiChu,
            @TrangThaiXuLy,
            @NguoiTao,
            GETDATE(),
            @MayTao,
            0,
            0
        );

        SET @MoTaDaiTheID = SCOPE_IDENTITY();

        INSERT INTO dbo.GPB_TECH_MoTaDaiThe_Block
        (
            MoTaDaiTheID,
            SoTieuBan,
            SoTieuBanTam,
            MaBlock,
            TenBlock,
            ViTriLayMau,
            MoTaBlock,
            KichThuoc,
            SoLuongManhMo,
            SoLuongBlock,
            SoLuongLam,
            ThuTu,
            NguoiTao,
            NgayTao,
            IsDeleted
        )
        SELECT
            @MoTaDaiTheID,
            @SoTieuBan,
            @SoTieuBanTam,
            MaBlock,
            TenBlock,
            ViTriLayMau,
            MoTaBlock,
            KichThuoc,
            SoLuongManhMo,
            SoLuongBlock,
            SoLuongLam,
            ThuTu,
            @NguoiTao,
            GETDATE(),
            0
        FROM @Blocks;

        INSERT INTO dbo.GPB_TECH_MoTaDaiThe_HinhAnh
        (
            MoTaDaiTheID,
            SoTieuBan,
            SoTieuBanTam,
            LoaiHinh,
            TenFile,
            DuongDanFile,
            MoTa,
            ThuTu,
            NguoiTao,
            NgayTao,
            IsDeleted
        )
        SELECT
            @MoTaDaiTheID,
            @SoTieuBan,
            @SoTieuBanTam,
            i.LoaiHinh,
            i.TenFile,
            i.DuongDanFile,
            i.MoTa,
            ISNULL(i.ThuTu, 0),
            @NguoiTao,
            GETDATE(),
            0
        FROM @Images i
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh ha
            WHERE ha.MoTaDaiTheID = @MoTaDaiTheID
              AND ha.IsDeleted = 0
              AND ISNULL(ha.TenFile, N'') = ISNULL(i.TenFile, N'')
        );

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(N'Lỗi lưu mô tả đại thể: %s', 16, 1, @Err);
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_TaoSoTieuBanMoiTheoSomax]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_TaoSoTieuBanMoiTheoSomax]
    @SoTieuBanMoi NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaSo NVARCHAR(20),
            @LengSTB INT,
            @Nam INT = YEAR(GETDATE()),
            @NamYY CHAR(2) = RIGHT(CONVERT(CHAR(4), YEAR(GETDATE())), 2),
            @SoMax INT,
            @SoMoi INT;

    SELECT TOP 1
        @MaSo = NULLIF(LTRIM(RTRIM(MaSo)), N''),
        @LengSTB = ISNULL(NULLIF(LengSTB, 0), 5)
    FROM dbo.GPB_LOAI
    WHERE IDLoai = 4;

    IF @MaSo IS NULL
        SET @MaSo = N'B';

    IF @LengSTB IS NULL OR @LengSTB <= 0
        SET @LengSTB = 5;

    SELECT @SoMax = MAX(ISNULL(SoMax, 0))
    FROM dbo.GPB_SOMAX WITH (UPDLOCK, HOLDLOCK)
    WHERE LoaiSo IN (4, 99)
      AND (Nam = @Nam OR Nam IS NULL OR Nam = 0);

    SET @SoMoi = ISNULL(@SoMax, 0) + 1;

    SET @SoTieuBanMoi = @MaSo + @NamYY + N'-' + RIGHT(REPLICATE(N'0', @LengSTB) + CONVERT(NVARCHAR(20), @SoMoi), @LengSTB);
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_MoTaDaiThe_Update]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* =========================================================
   GPB_TECH_MoTaDaiThe v4.18
   Mục tiêu:
   - Khi Lưu/Cập nhật mô tả đại thể: INSERT/UPDATE dữ liệu theo khóa hiện có.
   - Không còn cơ chế: soft-delete toàn bộ block rồi insert lại toàn bộ block.
   - Block: UPDATE theo MoTaDaiTheID + MaBlock hoặc ThuTu; INSERT block mới; chỉ IsDeleted=1 block không còn trong danh sách gửi lên.
   - Hình ảnh: UPSERT theo HinhAnhID hoặc MoTaDaiTheID/SoTieuBan/SoTieuBanTam + TenFile; không delete/soft-delete khi Save/Update.
   - Xóa hình vẫn dùng procedure riêng usp_GPB_TECH_MoTaDaiThe_HinhAnh_Delete.
   ========================================================= */

CREATE   PROCEDURE [dbo].[usp_GPB_TECH_MoTaDaiThe_Update]
    @MoTaDaiTheID BIGINT,
    @SoTieuBan NVARCHAR(50) = NULL,
    @SoTieuBanTam NVARCHAR(50) = NULL,
    @TrangThaiSoTieuBan INT,
    @SoHS NVARCHAR(50) = NULL,
    @SoBN NVARCHAR(50) = NULL,
    @SoPhieu NVARCHAR(50) = NULL,
    @DVuCode NVARCHAR(50) = NULL,
    @TenDichVu NVARCHAR(500) = NULL,
    @HoTen NVARCHAR(250) = NULL,
    @NamSinh NVARCHAR(20) = NULL,
    @Tuoi NVARCHAR(50) = NULL,
    @GioiTinh NVARCHAR(20) = NULL,
    @DiaChi NVARCHAR(500) = NULL,
    @ChatBenhPham NVARCHAR(MAX) = NULL,
    @IDNguoiLamDaiThe NVARCHAR(50) = NULL,
    @TenNguoiLamDaiThe NVARCHAR(250) = NULL,
    @SlgMau INT = 1,
    @SLgBlock INT = 1,
    @IDCassette NVARCHAR(50) = NULL,
    @TenCassette NVARCHAR(250) = NULL,
    @KichThuocTong NVARCHAR(250) = NULL,
    @NgayNhanMau DATETIME = NULL,
    @NgayMoTa DATETIME = NULL,
    @MoTaTongHop NVARCHAR(MAX) = NULL,
    @GhiChu NVARCHAR(MAX) = NULL,
    @TrangThaiXuLy INT = 2,
    @NguoiSua NVARCHAR(50) = NULL,
    @MaySua NVARCHAR(250) = NULL,
    @Blocks dbo.GPB_TECH_MoTaDaiThe_BlockTVP READONLY,
    @Images dbo.GPB_TECH_MoTaDaiThe_HinhAnhTVP READONLY
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @OldSoTieuBan NVARCHAR(50),
                @OldSoTieuBanTam NVARCHAR(50),
                @OldTrangThai INT;

        SELECT
            @OldSoTieuBan = SoTieuBan,
            @OldSoTieuBanTam = SoTieuBanTam,
            @OldTrangThai = TrangThaiSoTieuBan
        FROM dbo.GPB_TECH_MoTaDaiThe WITH (UPDLOCK, HOLDLOCK)
        WHERE MoTaDaiTheID = @MoTaDaiTheID
          AND IsDeleted = 0;

        IF @OldTrangThai IS NULL
        BEGIN
            RAISERROR(N'Không tìm thấy dữ liệu mô tả đại thể để cập nhật.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END;

        -- v4.18: Không tự chuyển SoTieuBan sang SoTieuBanTam khi TrangThaiSoTieuBan = 0.
        -- Số tiêu bản do màn hình đại thể tạo vẫn lưu trực tiếp vào trường SoTieuBan.

        IF @TrangThaiSoTieuBan = 2 AND NULLIF(@SoTieuBan, N'') IS NOT NULL
        BEGIN
            SET @SoTieuBanTam = ISNULL(NULLIF(@SoTieuBanTam, N''), @OldSoTieuBanTam);
        END;

        IF NULLIF(@SoTieuBan, N'') IS NOT NULL
           AND EXISTS
           (
                SELECT 1
                FROM dbo.GPB_TECH_MoTaDaiThe
                WHERE SoTieuBan = @SoTieuBan
                  AND IsDeleted = 0
                  AND MoTaDaiTheID <> @MoTaDaiTheID
           )
        BEGIN
            RAISERROR(N'Số tiêu bản đã tồn tại trong bảng mô tả đại thể.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END;

        IF NULLIF(@SoTieuBanTam, N'') IS NOT NULL
           AND EXISTS
           (
                SELECT 1
                FROM dbo.GPB_TECH_MoTaDaiThe
                WHERE SoTieuBanTam = @SoTieuBanTam
                  AND IsDeleted = 0
                  AND MoTaDaiTheID <> @MoTaDaiTheID
           )
        BEGIN
            RAISERROR(N'Số tiêu bản tạm đã tồn tại trong bảng mô tả đại thể.', 16, 1);
            ROLLBACK TRAN;
            RETURN;
        END;

        UPDATE dbo.GPB_TECH_MoTaDaiThe
        SET
            SoTieuBan = @SoTieuBan,
            SoTieuBanTam = @SoTieuBanTam,
            TrangThaiSoTieuBan = @TrangThaiSoTieuBan,
            NgayCapSoTieuBan = CASE WHEN @OldSoTieuBan IS NULL AND @SoTieuBan IS NOT NULL THEN GETDATE() ELSE NgayCapSoTieuBan END,
            NguoiCapSoTieuBan = CASE WHEN @OldSoTieuBan IS NULL AND @SoTieuBan IS NOT NULL THEN @NguoiSua ELSE NguoiCapSoTieuBan END,
            SoHS = @SoHS,
            SoBN = @SoBN,
            SoPhieu = @SoPhieu,
            DVuCode = @DVuCode,
            TenDichVu = @TenDichVu,
            HoTen = @HoTen,
            NamSinh = @NamSinh,
            Tuoi = @Tuoi,
            GioiTinh = @GioiTinh,
            DiaChi = @DiaChi,
            ChatBenhPham = @ChatBenhPham,
            IDNguoiLamDaiThe = @IDNguoiLamDaiThe,
            TenNguoiLamDaiThe = @TenNguoiLamDaiThe,
            SlgMau = ISNULL(NULLIF(@SlgMau, 0), 1),
            SLgBlock = ISNULL(NULLIF(@SLgBlock, 0), 1),
            IDCassette = @IDCassette,
            TenCassette = @TenCassette,
            KichThuocTong = @KichThuocTong,
            NgayNhanMau = @NgayNhanMau,
            NgayMoTa = ISNULL(@NgayMoTa, GETDATE()),
            MoTaTongHop = @MoTaTongHop,
            GhiChu = @GhiChu,
            TrangThaiXuLy = @TrangThaiXuLy,
            NguoiSua = @NguoiSua,
            NgaySua = GETDATE(),
            MaySua = @MaySua
        WHERE MoTaDaiTheID = @MoTaDaiTheID
          AND IsDeleted = 0;

        /*
            v4.14: UPSERT block, không xóa toàn bộ rồi insert lại.
            - Match ưu tiên theo MaBlock; nếu mã block đổi từ số tạm sang số chính thức thì match theo ThuTu.
            - Chỉ đánh IsDeleted=1 các block không còn xuất hiện trong @Blocks.
        */
        ;WITH Src AS
        (
            SELECT
                MaBlock,
                TenBlock,
                ViTriLayMau,
                MoTaBlock,
                KichThuoc,
                SoLuongManhMo,
                SoLuongBlock,
                SoLuongLam,
                ThuTu
            FROM @Blocks
        )
        UPDATE b
        SET
            b.SoTieuBan = @SoTieuBan,
            b.SoTieuBanTam = @SoTieuBanTam,
            b.MaBlock = s.MaBlock,
            b.TenBlock = s.TenBlock,
            b.ViTriLayMau = s.ViTriLayMau,
            b.MoTaBlock = s.MoTaBlock,
            b.KichThuoc = s.KichThuoc,
            b.SoLuongManhMo = s.SoLuongManhMo,
            b.SoLuongBlock = s.SoLuongBlock,
            b.SoLuongLam = s.SoLuongLam,
            b.ThuTu = s.ThuTu,
            b.NguoiSua = @NguoiSua,
            b.NgaySua = GETDATE(),
            b.IsDeleted = 0
        FROM dbo.GPB_TECH_MoTaDaiThe_Block b
        INNER JOIN Src s
            ON b.MoTaDaiTheID = @MoTaDaiTheID
           AND b.IsDeleted = 0
           AND
           (
                b.MaBlock = s.MaBlock
                OR b.ThuTu = s.ThuTu
           );

        INSERT INTO dbo.GPB_TECH_MoTaDaiThe_Block
        (
            MoTaDaiTheID,
            SoTieuBan,
            SoTieuBanTam,
            MaBlock,
            TenBlock,
            ViTriLayMau,
            MoTaBlock,
            KichThuoc,
            SoLuongManhMo,
            SoLuongBlock,
            SoLuongLam,
            ThuTu,
            NguoiTao,
            NgayTao,
            IsDeleted
        )
        SELECT
            @MoTaDaiTheID,
            @SoTieuBan,
            @SoTieuBanTam,
            s.MaBlock,
            s.TenBlock,
            s.ViTriLayMau,
            s.MoTaBlock,
            s.KichThuoc,
            s.SoLuongManhMo,
            s.SoLuongBlock,
            s.SoLuongLam,
            s.ThuTu,
            @NguoiSua,
            GETDATE(),
            0
        FROM @Blocks s
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.GPB_TECH_MoTaDaiThe_Block b
            WHERE b.MoTaDaiTheID = @MoTaDaiTheID
              AND b.IsDeleted = 0
              AND
              (
                    b.MaBlock = s.MaBlock
                    OR b.ThuTu = s.ThuTu
              )
        );

        UPDATE b
        SET
            b.IsDeleted = 1,
            b.NguoiSua = @NguoiSua,
            b.NgaySua = GETDATE()
        FROM dbo.GPB_TECH_MoTaDaiThe_Block b
        WHERE b.MoTaDaiTheID = @MoTaDaiTheID
          AND b.IsDeleted = 0
          AND NOT EXISTS
          (
              SELECT 1
              FROM @Blocks s
              WHERE s.MaBlock = b.MaBlock
                 OR s.ThuTu = b.ThuTu
          );

        /* v4.14: UPSERT hình ảnh, không delete/soft-delete hình khi Save/Update. */
        UPDATE ha
        SET
            ha.MoTaDaiTheID = @MoTaDaiTheID,
            ha.SoTieuBan = @SoTieuBan,
            ha.SoTieuBanTam = @SoTieuBanTam,
            ha.LoaiHinh = i.LoaiHinh,
            ha.TenFile = i.TenFile,
            ha.DuongDanFile = i.DuongDanFile,
            ha.MoTa = i.MoTa,
            ha.ThuTu = ISNULL(i.ThuTu, ha.ThuTu),
            ha.NguoiSua = @NguoiSua,
            ha.NgaySua = GETDATE(),
            ha.IsDeleted = 0
        FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh ha
        INNER JOIN @Images i
            ON
            (
                ISNULL(i.HinhAnhID, 0) > 0
                AND ha.HinhAnhID = i.HinhAnhID
            )
            OR
            (
                ISNULL(i.HinhAnhID, 0) <= 0
                AND ISNULL(ha.TenFile, N'') = ISNULL(i.TenFile, N'')
                AND
                (
                    ha.MoTaDaiTheID = @MoTaDaiTheID
                    OR (@SoTieuBan IS NOT NULL AND ha.SoTieuBan = @SoTieuBan)
                    OR (@SoTieuBanTam IS NOT NULL AND ha.SoTieuBanTam = @SoTieuBanTam)
                )
            );

        INSERT INTO dbo.GPB_TECH_MoTaDaiThe_HinhAnh
        (
            MoTaDaiTheID,
            SoTieuBan,
            SoTieuBanTam,
            LoaiHinh,
            TenFile,
            DuongDanFile,
            MoTa,
            ThuTu,
            NguoiTao,
            NgayTao,
            IsDeleted
        )
        SELECT
            @MoTaDaiTheID,
            @SoTieuBan,
            @SoTieuBanTam,
            i.LoaiHinh,
            i.TenFile,
            i.DuongDanFile,
            i.MoTa,
            ISNULL(i.ThuTu, 0),
            @NguoiSua,
            GETDATE(),
            0
        FROM @Images i
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.GPB_TECH_MoTaDaiThe_HinhAnh ha
            WHERE
                (
                    ISNULL(i.HinhAnhID, 0) > 0
                    AND ha.HinhAnhID = i.HinhAnhID
                )
                OR
                (
                    ISNULL(ha.TenFile, N'') = ISNULL(i.TenFile, N'')
                    AND
                    (
                        ha.MoTaDaiTheID = @MoTaDaiTheID
                        OR (@SoTieuBan IS NOT NULL AND ha.SoTieuBan = @SoTieuBan)
                        OR (@SoTieuBanTam IS NOT NULL AND ha.SoTieuBanTam = @SoTieuBanTam)
                    )
                )
        );

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(N'Lỗi cập nhật mô tả đại thể: %s', 16, 1, @Err);
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TECH_TaoSoTieuBanTam]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
   6. Procedure tạo số tiêu bản tạm - chỉ cập nhật GPB_SOMAX, chưa ghi vào bảng mô tả đại thể
   Lưu ý: nếu bảng GPB_SOMAX đang dùng tên cột Loai thay vì LoaiSo, đổi LoaiSo thành Loai trong SP này.
   ========================================================= */
CREATE   PROCEDURE [dbo].[usp_GPB_TECH_TaoSoTieuBanTam]
    @NguoiTao NVARCHAR(50) = NULL,
    @SoTieuBanTam NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @LoaiSo INT = 99;
    DECLARE @Nam CHAR(2) = RIGHT(CONVERT(CHAR(4), YEAR(GETDATE())), 2);
    DECLARE @SoMax BIGINT;

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM dbo.GPB_SOMAX WITH (UPDLOCK, HOLDLOCK) WHERE LoaiSo = @LoaiSo)
        BEGIN
            INSERT INTO dbo.GPB_SOMAX (LoaiSo, SoMax) VALUES (@LoaiSo, 0);
        END;

        UPDATE dbo.GPB_SOMAX
        SET @SoMax = SoMax = ISNULL(SoMax, 0) + 1
        WHERE LoaiSo = @LoaiSo;

        SET @SoTieuBanTam = N'T' + @Nam + N'-' + RIGHT(N'00000' + CAST(@SoMax AS NVARCHAR(20)), 5);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(N'Lỗi tạo số tiêu bản tạm: %s', 16, 1, @Err);
    END CATCH
END;

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_TimKiemKetQuaTiepNhan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

CREATE   PROCEDURE [dbo].[usp_GPB_TimKiemKetQuaTiepNhan]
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
/****** Object:  StoredProcedure [dbo].[usp_GPB_Upd_DaXacNhan]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================    
-- Author:  <Author,,Name>    
-- Create date: <Create Date,,>    
-- Description: <Description,,>    
-- =============================================    
CREATE PROCEDURE [dbo].[usp_GPB_Upd_DaXacNhan]    
@HoTen			NVARCHAR(150)    
,@NamSinh		INT    
,@GioiTinh		BIT    
,@NgayLayMau	VARCHAR(30)    
,@NgayNhan		VARCHAR(30)    
,@ChuanDoan		NVARCHAR(900)    
,@DViChiDinh	NVARCHAR(900)    
,@PTVien		NVARCHAR(50) 
,@DVuCode		VARCHAR(30)    
,@BSiChiDinh	INT    
,@Nghe			NVARCHAR(50)    
,@IDDViGuiMau	NVARCHAR(50) 
,@SoTien		INT
,@DiaChi		NVARCHAR(850)=''    
,@SoTieuBan		VARCHAR(20)    
,@Tuoi			INT =0    
,@ChatBP		NVARCHAR(1050) =''
,@DienThoai		VARCHAR(22) =''
,@NgayGioCDMau	VARCHAR(50)=''    
,@SlgMau		INT =0    
,@DDCoDinhMau	INT =0
,@SoBN			VARCHAR(20)
,@SoHS			VARCHAR(20)
,@SoNhapVien	VARCHAR(20)
,@PPMo			VARCHAR(50)
,@Para			Varchar(10)=''
,@DoiTuong		INT =0 
,@DonGia		INT =0 
,@DoiTac		INT =0 
,@Ver			VARCHAR(550) = 'TEST'
,@IDNhanVienSale INT =0 
,@TyleCK		INT = 0 
,@DienGiaiPPMo	nvarchar(500) = N''
,@SlgLo			int = 0
,@IDMoTang		int = 0
AS    
BEGIN    
	--set @Tuoi = (YEAR(GETDATE() ) - @NamSinh)
UPDATE dbo.GPB_NHANMAU
	SET      
     DVuCode		= @DVuCode
    ,HoTen			= @HoTen
    ,NamSinh		= @NamSinh
    ,GioiTinh		= @GioiTinh
    ,DiaChi			= @DiaChi
    ,Nghe			= @Nghe
    ,NgayLayMau		= @NgayLayMau
    ,NgayNhan		= @NgayNhan
    ,ChuanDoan		= @ChuanDoan   
    ,DViChiDinh		= @DViChiDinh
    ,PTVien			= @PTVien          
    ,BSiChiDinh		= @BSiChiDinh
    ,IDDViGuiMau	= @IDDViGuiMau
    ,SoTien			= @SoTien
    ,Tuoi			= @Tuoi    
    ,ChatBP			= @ChatBP
    ,DienThoai		= @DienThoai
    ,NgayGioCDMau	= @NgayGioCDMau
    ,SlgMau			= @SlgMau
    ,DDCoDinhMau	= @DDCoDinhMau
	,SoHS			= @SoHS
    ,SoBN			= @SoBN
    ,SoNhapVien		= @SoNhapVien
	,PPMo			= @PPMo
	,Para			= @Para
	,DoiTuong		= @DoiTuong
	,DonGia			= @DonGia
	,IDDoiTac		= @DoiTac
	,UpdVer			= @Ver
	,IDNhanVienSale = @IDNhanVienSale
	,TyleCK			= @TyleCK
	,DienGiaiPPMo	= @DienGiaiPPMo
	,IDCoQuan		= @IDMoTang
	,SlgLo			= @SlgLo
WHERE 
	SoTieuBan		= @SoTieuBan

	IF(EXISTS (SELECT SoTieuBan 
				FROM dbo.GPB_KETQUAGPB 
				WHERE SoTieuBan = @SoTieuBan))
	BEGIN
		UPDATE dbo.GPB_KETQUAGPB
		SET SoBN = @SoBN
		WHERE SoTieuBan = @SoTieuBan
    END

    IF(EXISTS (SELECT SoTieuBan 
				FROM dbo.GPB_KQBENHPAP 
				WHERE SoTieuBan = @SoTieuBan))
	BEGIN
		UPDATE dbo.GPB_KQBENHPAP
		SET SoHS = @SoHS, SoPhieu = @SoBN
		WHERE SoTieuBan = @SoTieuBan
    END
END    

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateKQ]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
     
-- =============================================        
-- Author:  <Author,,Name>        
-- Create date: <Create Date,,>        
-- Description: <Description,,>        
-- =============================================        
CREATE PROCEDURE [dbo].[usp_GPB_UpdateKQ]        
 @SoBN		AS VARCHAR(20)         
,@KQDaiThe	AS NVARCHAR(max)        
,@KQViThe	AS NVARCHAR(max)        
,@KetLuan	AS NVARCHAR(max)        
,@urlHinh	AS NVARCHAR(500)        
,@IDBacSiTH AS VARCHAR(50)         
,@CDate		AS DATETIME        
,@SoTieuBan AS VARCHAR(30)        
,@Host		AS VARCHAR(255)=''        
,@UserName	AS VARCHAR(255)=''        
,@Lan		AS SMALLINT   
,@SoLam			AS int=0     
,@IDNguoiCat	AS VARCHAR(50)         
,@NgayCat		AS DATETIME= ''        
,@NgayLenLam	AS DATETIME= ''       
,@IDPPNhuom		AS nVARCHAR(50)=''       
,@IDKTV			AS VARCHAR(50)  
,@SoLamHM		AS INT =0
,@SoMauCat		AS INT =0
,@GhiChu		AS NVARCHAR(max)

,@DoiTac		AS int =0
--add 14.04.2025  
,@KQDaiThe_ENG AS NVARCHAR(max)  =NULL      
,@KQViThe_ENG AS NVARCHAR(max)   =NULL     
,@KetLuan_ENG AS NVARCHAR(max)  =NULL   
--end add
AS        
BEGIN        
         
  UPDATE         
   [GPB_KETQUAGPB]        
   SET               
	[KQDaiThe] = @KQDaiThe_ENG        
	,[KQViThe] = @KQViThe_ENG        
	,[KetLuan] = @KetLuan_ENG            
	,[urlHinh] = @urlHinh              
	,[IDBacSiTH]	= @IDBacSiTH           
	,[CDateUpdate]	= {fn CURRENT_DATE()} 
	,[HostUpdate]	= HOST_NAME()      
	,[UserUpdate]	= @UserName      
	,[SoLam]		= @SoLam 
	,[IDNguoiCat]	= @IDNguoiCat   
	,[NgayCat]		= @NgayCat  
	,[NgayLenLam]	= @NgayLenLam    
	,[IDPPNhuom]	= @IDPPNhuom
	,[IDKTV]		= @IDKTV
	,SoLamHM		= @SoLamHM
	,SlgMauCat		= @SoMauCat
	,GhiChu			= @GhiChu
	,[KQDaiThe_Uni]	= @KQDaiThe
	,[KQViThe_Uni]	= @KQViThe
	,[KetLuan_Uni]	= @KetLuan
	,IDDoiTac		= @DoiTac
  WHERE         
	 SoTieuBan	= @SoTieuBan        
	AND Lan			= @Lan      
         
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateKQPAP]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
      
-- =============================================      
-- Author:  <Author,,Name>      
-- Create date: <Create Date,,>      
-- Description: <Description,,>      usp_GPB_UpdateKQPAP
-- =============================================      
CREATE PROCEDURE [dbo].[usp_GPB_UpdateKQPAP]      
 @SoTieuBan		AS VARCHAR(20)       
,@KetLuan		AS NVARCHAR(2500)      
,@BSTH			AS VARCHAR(50)      
,@KTV			AS VARCHAR(50)      
,@LoaiBenhPham	AS smallint      
,@Host			AS VARCHAR(100)      
,@UserName		AS VARCHAR(100)      
,@CDate			AS DATETIME      
,@GhiChu		AS NVARCHAR(2500)     ='' 
,@DoiTac		AS int =0
,@KetLuanrft	AS NVARCHAR(max)   =N''
AS      
BEGIN      
       
  UPDATE       
   [dbo].[GPB_KQBENHPAP]      
  SET       
     [KetLuan]			= @KetLuan
    ,[BSTH]				= @BSTH
    ,[KTV]				= @KTV
    ,[LoaiBenhPham]		= @LoaiBenhPham
    ,[HostUpdate]		= HOST_NAME()
    ,[UserNameUpdate]	= @UserName        
    ,[cDateUpdate]		= {fn CURRENT_DATE()} -- "date only"
    ,[GhiChu]			= @GhiChu
	,IDDoiTac			= @DoiTac
	,KetLuanRtf		= @KetLuanrft
  WHERE  
	SoTieuBan			= @SoTieuBan
       
END 

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateSoMax]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_UpdateSoMax]
@Loai SMALLINT
,@Nam SMALLINT
,@Thang SMALLINT
,@SoMax BIGINT
AS
BEGIN
	UPDATE [dbo].[GPB_SOMAX]
   SET [Nam] = @Nam
      ,[Thang] = @Thang
      ,[SoMax] = @SoMax
 WHERE [LoaiSo] = @Loai
END

GO
/****** Object:  StoredProcedure [dbo].[usp_GPB_UpdateXN]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_GPB_UpdateXN]
 @SoBN AS VARCHAR(16)
 ,@SoTB AS VARCHAR(12)
 ,@lan AS SMALLINT
 ,@TinhTrang AS SMALLINT
AS
BEGIN
	UPDATE	
		GPB_NHANMAU
	SET       
		bKetQua1 = @TinhTrang
		,bKetQua2 = @TinhTrang
		,NgayKetQua = {fn curdate()}
	WHERE 
		SoBN = @SoBN  
		AND SoTieuBan  =@SoTB
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_CapNhatTrangThaiPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ChuyenDuyetPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_DuyetDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_DuyetPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetChiTietDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetChiTietPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachDonDatHang_ByDate_TrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachDonDatHang_xxx]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDanhSachPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_GetDonDatHang_ByDate]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyChuyenDuyetPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyDuyetDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_HuyDuyetPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_InsPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_KiemTraTrungMaHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayChiTietPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachDonDatHang_TheoTrangThai_Ngay_xxx]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachDonViTinh]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachNhaCungCap]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachNhaSanXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhieuDeXuat_TheoTrangThai_Ngay]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_LayDanhSachPhuongThucTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_CT_Insert]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_CT_Update]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Delete]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GenerateMaPhieu]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GetDetail]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_GetList]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Insert]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Insert_Full]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_Update]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PNK_UpdateTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_Delete]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USP_HC_PXK_Delete]
(
    @MaPhieuXuatKho NVARCHAR(30)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaPhieuXuatKho IS NULL OR LTRIM(RTRIM(@MaPhieuXuatKho)) = N''
    BEGIN
        THROW 50001, N'Mã phiếu xuất kho không được để trống.', 1;
    END

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.GPB_HC_PHIEUXUATKHO
            WHERE MaPhieuXuatKho = @MaPhieuXuatKho
        )
        BEGIN
            THROW 50002, N'Phiếu xuất kho không tồn tại.', 1;
        END

        -- Xóa chi tiết trước
        DELETE FROM dbo.GPB_HC_PHIEUXUATKHO_CT
        WHERE MaPhieuXuatKho = @MaPhieuXuatKho;

        -- Xóa header sau
        DELETE FROM dbo.GPB_HC_PHIEUXUATKHO
        WHERE MaPhieuXuatKho = @MaPhieuXuatKho;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;

        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_GetDetail]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_HC_PXK_GetDetail]
(
    @MaPhieuXuatKho NVARCHAR(30)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        -- Thông tin phiếu / dòng
        ct.MaPhieuXuatKho,
        ct.SoDong,
        pxk.MaKho,

        -- Thông tin hàng hóa
        ct.MaHangHoa,
        hh.TenHangHoa,
        hh.PhanLoaiHangHoa,
        pl.TenPhanLoai,

        -- ĐVT
        hh.MaDonViTinh,
        dvt.TenDonViTinh,
        hh.MaDonViTinhNhoNhat,
        dvt2.TenDonViTinh AS TenDonViTinhNhoNhat,

        -- NCC / NSX
        hh.MaNhaSanXuat,
        nsx.TenNhaSanXuat,
        hh.MaNhaCungCap,
        ncc.TenNhaCungCap,

        -- Theo lô xuất
        ct.MaPhieuNhapKho,
        ct.LoHang,
        ct.NgayHetHan,

        -- Số liệu xuất
        ct.SoLuongXuat AS SoLuong,
        ct.DonGia,
        ct.ThanhTien,

        -- Thuế / đơn giá tham chiếu từ phiếu nhập
        CAST(ISNULL(pnkct.ThueSuat, 0) AS DECIMAL(18,2)) AS ThueSuat,
        CAST(ISNULL(pnkct.DonGiaTruocThue, 0) AS DECIMAL(18,2)) AS DonGiaTruocThue,
        CAST(
            CASE
                WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
            END
            AS DECIMAL(18,2)
        ) AS DonGiaSauThue,

        -- Tồn hiện tại cùng key kho/hàng/phiếu nhập/lô
        CAST(ISNULL(tk.SoLuongTon, 0) AS DECIMAL(18,4)) AS SoLuongTon
    FROM dbo.GPB_HC_PHIEUXUATKHO_CT ct
    INNER JOIN dbo.GPB_HC_PHIEUXUATKHO pxk
        ON ct.MaPhieuXuatKho = pxk.MaPhieuXuatKho
    INNER JOIN dbo.GPB_HCDM_HANGHOA hh
        ON ct.MaHangHoa = hh.MaHangHoa
    LEFT JOIN dbo.GPB_HCDM_PHANLOAI pl
        ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt
        ON hh.MaDonViTinh = dvt.MaDonViTinh
    LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt2
        ON hh.MaDonViTinhNhoNhat = dvt2.MaDonViTinh
    LEFT JOIN dbo.GPB_HCDM_NHASANXUAT nsx
        ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP ncc
        ON hh.MaNhaCungCap = ncc.MaNhaCungCap
    LEFT JOIN dbo.GPB_HC_PHIEUNHAPKHO_CT pnkct
        ON ct.MaPhieuNhapKho = pnkct.MaPhieuNhapKho
       AND ct.MaHangHoa = pnkct.MaHangHoa
       AND ISNULL(ct.LoHang, '') = ISNULL(pnkct.LoHang, '')
    LEFT JOIN dbo.GPB_HC_TONKHO tk
        ON tk.MaKho = pxk.MaKho
       AND tk.MaHangHoa = ct.MaHangHoa
       AND tk.MaPhieuNhapKho = ct.MaPhieuNhapKho
       AND ISNULL(tk.LoHang, '') = ISNULL(ct.LoHang, '')
    WHERE ct.MaPhieuXuatKho = @MaPhieuXuatKho
    ORDER BY ct.SoDong;
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_GetList]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
3) Lấy DS phiếu xuất kho theo ngày
========================================================= */
CREATE   PROCEDURE [dbo].[USP_HC_PXK_GetList]
(
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @TrangThai TINYINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MaPhieuXuatKho,
        MaKho,
        NgayXuat,
        NguoiLapPhieu,
        NguoiXuat,
        DienGiai,
        TrangThai
    FROM dbo.GPB_HC_PHIEUXUATKHO
    WHERE (@TuNgay IS NULL OR CAST(NgayXuat AS DATE) >= @TuNgay)
      AND (@DenNgay IS NULL OR CAST(NgayXuat AS DATE) <= @DenNgay)
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY NgayXuat DESC, MaPhieuXuatKho DESC;
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_Insert_Full]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
2) Lưu full phiếu xuất kho (Header + Detail) - trả về mã phiếu
========================================================= */
CREATE   PROCEDURE [dbo].[USP_HC_PXK_Insert_Full]
(
    @MaKho NVARCHAR(30),
    @NguoiLapPhieu NVARCHAR(100) = NULL,
    @NguoiXuat NVARCHAR(100) = NULL,
    @DienGiai NVARCHAR(500) = NULL,
    @CT dbo.TVP_HC_PHIEUXUATKHO_CT READONLY,
    @MaPhieuXuatKho NVARCHAR(30) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaKho IS NULL OR LTRIM(RTRIM(@MaKho)) = N''
        THROW 50001, N'Mã kho không được để trống.', 1;

    IF NOT EXISTS (SELECT 1 FROM @CT)
        THROW 50002, N'Phiếu xuất chưa có chi tiết.', 1;

    IF EXISTS (SELECT 1 FROM @CT WHERE ISNULL(SoLuongXuat,0) <= 0)
        THROW 50003, N'Có dòng chi tiết có số lượng xuất không hợp lệ.', 1;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Prefix NVARCHAR(20) = N'XK' + FORMAT(GETDATE(), 'yyyyMM') + N'-';
        DECLARE @MaxSo INT = 0;

        SELECT @MaxSo = ISNULL(MAX(TRY_CONVERT(INT, RIGHT(MaPhieuXuatKho, 3))), 0)
        FROM dbo.GPB_HC_PHIEUXUATKHO WITH (UPDLOCK, HOLDLOCK)
        WHERE MaPhieuXuatKho LIKE @Prefix + N'%';

        SET @MaPhieuXuatKho = @Prefix + RIGHT(N'000' + CONVERT(NVARCHAR(10), @MaxSo + 1), 3);

        INSERT INTO dbo.GPB_HC_PHIEUXUATKHO
        (
            MaPhieuXuatKho, MaKho, NgayXuat, NguoiLapPhieu, NguoiXuat,
            DienGiai, TrangThai, CDate, CHost
        )
        VALUES
        (
            @MaPhieuXuatKho, @MaKho, GETDATE(), @NguoiLapPhieu, @NguoiXuat,
            @DienGiai, 1, GETDATE(), HOST_NAME()
        );

        ;WITH CT AS
        (
            SELECT
                ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS SoDong,
                MaHangHoa,
                MaPhieuNhapKho,
                LoHang,
                NgayHetHan,
                SoLuongXuat,
                DonGia
            FROM @CT
        )
        INSERT INTO dbo.GPB_HC_PHIEUXUATKHO_CT
        (
            MaPhieuXuatKho, SoDong, MaHangHoa, MaPhieuNhapKho, LoHang, NgayHetHan,
            SoLuongXuat, DonGia, TrangThai, CDate, CHost
        )
        SELECT
            @MaPhieuXuatKho, SoDong, MaHangHoa, MaPhieuNhapKho, LoHang, NgayHetHan,
            SoLuongXuat, DonGia, 1, GETDATE(), HOST_NAME()
        FROM CT;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_Update_Full]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USP_HC_PXK_Update_Full]
(
    @MaPhieuXuatKho NVARCHAR(30),
    @MaKho NVARCHAR(30),
    @NguoiXuat NVARCHAR(100) = NULL,
    @DienGiai NVARCHAR(500) = NULL,
    @CT dbo.TVP_HC_PHIEUXUATKHO_CT READONLY
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaPhieuXuatKho IS NULL OR LTRIM(RTRIM(@MaPhieuXuatKho)) = N''
        THROW 50001, N'Mã phiếu xuất kho không được để trống.', 1;

    IF @MaKho IS NULL OR LTRIM(RTRIM(@MaKho)) = N''
        THROW 50002, N'Mã kho không được để trống.', 1;

    IF NOT EXISTS (SELECT 1 FROM @CT)
        THROW 50003, N'Chi tiết phiếu xuất không được rỗng.', 1;

    IF EXISTS (SELECT 1 FROM @CT WHERE ISNULL(SoLuongXuat, 0) <= 0)
        THROW 50004, N'Số lượng xuất phải lớn hơn 0.', 1;

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.GPB_HC_PHIEUXUATKHO
            WHERE MaPhieuXuatKho = @MaPhieuXuatKho
        )
            THROW 50005, N'Phiếu xuất kho không tồn tại.', 1;

        -- Update header
        UPDATE dbo.GPB_HC_PHIEUXUATKHO
        SET
            MaKho     = @MaKho,
            NguoiXuat = @NguoiXuat,
            DienGiai  = @DienGiai,
            MDate     = GETDATE(),
            MHost     = HOST_NAME()
        WHERE MaPhieuXuatKho = @MaPhieuXuatKho;

        -- Xóa detail cũ
        DELETE FROM dbo.GPB_HC_PHIEUXUATKHO_CT
        WHERE MaPhieuXuatKho = @MaPhieuXuatKho;

        -- Insert detail mới
        ;WITH CT AS
        (
            SELECT
                ROW_NUMBER() OVER (ORDER BY (SELECT 1)) AS SoDong,
                MaHangHoa,
                MaPhieuNhapKho,
                LoHang,
                NgayHetHan,
                SoLuongXuat,
                DonGia
            FROM @CT
        )
        INSERT INTO dbo.GPB_HC_PHIEUXUATKHO_CT
        (
            MaPhieuXuatKho,
            SoDong,
            MaHangHoa,
            MaPhieuNhapKho,
            LoHang,
            NgayHetHan,
            SoLuongXuat,
            DonGia,
            TrangThai,
            CDate,
            CHost
        )
        SELECT
            @MaPhieuXuatKho,
            SoDong,
            MaHangHoa,
            MaPhieuNhapKho,
            LoHang,
            NgayHetHan,
            SoLuongXuat,
            DonGia,
            1,
            GETDATE(),
            HOST_NAME()
        FROM CT;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_PXK_UpdateTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USP_HC_PXK_UpdateTrangThai]
(
    @MaPhieuXuatKho NVARCHAR(30),
    @TrangThai TINYINT,
    @NguoiXuat NVARCHAR(100) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.GPB_HC_PHIEUXUATKHO
    SET TrangThai = @TrangThai,
        NguoiXuat = CASE 
                        WHEN @NguoiXuat IS NULL OR LTRIM(RTRIM(@NguoiXuat)) = '' 
                        THEN NguoiXuat 
                        ELSE @NguoiXuat 
                    END,
        MDate = GETDATE(),
        MHost = HOST_NAME()
    WHERE MaPhieuXuatKho = @MaPhieuXuatKho;

    UPDATE dbo.GPB_HC_PHIEUXUATKHO_CT
    SET TrangThai = @TrangThai,
        MDate = GETDATE(),
        MHost = HOST_NAME()
    WHERE MaPhieuXuatKho = @MaPhieuXuatKho;
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaPhieuDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SinhMaPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaDonViTinh]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_HANGHOA WHERE MaHangHoa = @MaHangHoa)
        --    THROW 50005, N'Hàng hóa không tồn tại.', 1;
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 0)
        --    THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 0)
        --    THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 0)
        --    THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 0)
        --    THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaNhaCungCap]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaNhaSanXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhieuDeXuatCT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_SuaPhuongThucTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemChiTietPhieuDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonDatHang_xxx]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonDatHangCT_xxx]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemDonViTinh]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap AND TrangThai = 1)
        --    THROW 50001, N'Nhà cung cấp không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_NHASANXUAT WHERE MaNhaSanXuat = @MaNhaSanXuat AND TrangThai = 1)
        --    THROW 50002, N'Nhà sản xuất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinh AND TrangThai = 1)
        --    THROW 50003, N'Đơn vị tính không hợp lệ hoặc đã ngừng sử dụng.', 1;
        --IF @MaDonViTinhNhoNhat IS NOT NULL AND NOT EXISTS (SELECT 1 FROM GPB_HCDM_DONVITINH WHERE MaDonViTinh = @MaDonViTinhNhoNhat AND TrangThai = 1)
        --    THROW 50004, N'Đơn vị tính nhỏ nhất không hợp lệ hoặc đã ngừng sử dụng.', 1;
        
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemNhaCungCap]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemNhaSanXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhieuDeXuatCT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_ThemPhuongThucTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TimKiemPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TimKiemPhieuDeXuatTheoTrangThai]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_CanhBaoHetHan]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_CheckVatTu]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[USP_HC_TonKho_CheckVatTu]
(
    @MaHangHoa NVARCHAR(30),
    @LoHang NVARCHAR(50) = NULL,
    @NgayHetHan DATE = NULL,
    @MaKho NVARCHAR(30) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaHangHoa IS NULL OR LTRIM(RTRIM(@MaHangHoa)) = N''
    BEGIN
        RAISERROR(N'Mã vật tư không được để trống.', 16, 1);
        RETURN;
    END;
    print N'Đang kiểm tra tồn kho cho vật tư: ' + @MaHangHoa
          + ISNULL(N', Lô hàng: ' + @LoHang, N'')
          + ISNULL(N', Ngày hết hạn: ' + CONVERT(NVARCHAR(10), @NgayHetHan, 120), N'')
          + ISNULL(N', Kho: ' + @MaKho, N'');
    ;WITH CTE_TON AS
    (
        SELECT
            tk.MaKho,
            tk.MaHangHoa,
            hh.TenHangHoa,
            hh.TenKhac,
            hh.MaDonViTinh,
            dvt.TenDonViTinh,
            tk.LoHang,
            TRY_CONVERT(DATE, NULLIF(tk.NgayHetHan, ''), 112) AS NgayHetHanDate,
            tk.MaPhieuNhapKho,
            CAST(ISNULL(tk.SoLuongNhap, 0) AS DECIMAL(18,3)) AS SoLuongNhap,
            CAST(ISNULL(tk.SoLuongTon, 0) AS DECIMAL(18,3)) AS SoLuongTon,
            tk.TrangThai AS TrangThaiTonKho
        FROM dbo.GPB_HC_TONKHO tk
        INNER JOIN dbo.GPB_HCDM_HANGHOA hh
            ON tk.MaHangHoa = hh.MaHangHoa
        LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt
            ON hh.MaDonViTinh = dvt.MaDonViTinh
        WHERE
            tk.MaHangHoa = @MaHangHoa
            AND (@MaKho IS NULL OR tk.MaKho = @MaKho)
            AND (@LoHang IS NULL OR tk.LoHang = @LoHang)
            AND
            (
                @NgayHetHan IS NULL
                OR TRY_CONVERT(DATE, NULLIF(tk.NgayHetHan, ''), 112) = @NgayHetHan
            )
    )

    
    SELECT
        MaKho,
        MaHangHoa,
        TenHangHoa,
        TenKhac,
        MaDonViTinh,
        TenDonViTinh,
        LoHang,
        NgayHetHanDate AS NgayHetHan,

        SUM(SoLuongNhap) AS TongSoLuongNhap,
        SUM(SoLuongTon) AS TongSoLuongTon,

        COUNT(DISTINCT MaPhieuNhapKho) AS SoPhieuNhapConTon,

        MIN(NgayHetHanDate) AS NgayHetHanGanNhat,
        MAX(NgayHetHanDate) AS NgayHetHanXaNhat,

        CASE
            WHEN SUM(SoLuongTon) > 0 THEN 1
            ELSE 0
        END AS CoTon,

        CASE
            WHEN NgayHetHanDate IS NOT NULL
                 AND NgayHetHanDate < CAST(GETDATE() AS DATE)
            THEN 1
            ELSE 0
        END AS DaHetHan,

        CASE
            WHEN SUM(SoLuongTon) <= 0 THEN N'Hết tồn'
            WHEN NgayHetHanDate IS NOT NULL
                 AND NgayHetHanDate < CAST(GETDATE() AS DATE)
            THEN N'Hết hạn'
            ELSE N'Còn tồn'
        END AS KetQuaCheck
    FROM CTE_TON
    GROUP BY
        MaKho,
        MaHangHoa,
        TenHangHoa,
        TenKhac,
        MaDonViTinh,
        TenDonViTinh,
        LoHang,
        NgayHetHanDate
    ORDER BY
        MaKho,
        LoHang,
        NgayHetHanDate;

    print N'Kiểm tra tồn kho hoàn tất cho vật tư: ' + @MaHangHoa
          + ISNULL(N', Lô hàng: ' + @LoHang, N'')
          + ISNULL(N', Ngày hết hạn: ' + CONVERT(NVARCHAR(10), @NgayHetHan, 120), N'')
          + ISNULL(N', Kho: ' + @MaKho, N'');
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetByKho]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetChiTiet]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[USP_HC_TonKho_GetChiTiet]
(
    @MaKho NVARCHAR(50) = NULL,
    @MaHangHoa NVARCHAR(50) = NULL,
    @MaPhieuNhapKho NVARCHAR(50) = NULL,
    @TrangThaiTonKho TINYINT = NULL,
    @TrangThaiHangHoa INT = NULL,
    @ChiLayConTon BIT = 1,
    @TuKhoa NVARCHAR(255) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH CTE_TONKHO AS
    (
        SELECT
            -- =========================
            -- Thông tin tồn kho
            -- =========================
            tk.MaKho,
            tk.MaHangHoa,
            tk.MaPhieuNhapKho,
            tk.LoHang,
            tk.NgayNhap,
            TRY_CONVERT(DATE, tk.NgayNhap, 112) AS NgayNhapDate,
            tk.NgayHetHan,
            TRY_CONVERT(DATE, tk.NgayHetHan, 112) AS NgayHetHanDate,
            tk.SoLuongNhap,
            tk.SoLuongTon,
            tk.TrangThai AS TrangThaiTonKho,
            CASE tk.TrangThai
                WHEN 1 THEN N'Còn tồn'
                WHEN 0 THEN N'Hết tồn'
                WHEN 2 THEN N'Hết hạn'
                ELSE N'Không xác định'
            END AS TrangThaiTonKhoText,

            CASE 
                WHEN TRY_CONVERT(DATE, tk.NgayHetHan, 112) IS NULL THEN NULL
                ELSE DATEDIFF(DAY, CAST(GETDATE() AS DATE), TRY_CONVERT(DATE, tk.NgayHetHan, 112))
            END AS SoNgayConHan,

            CASE
                WHEN TRY_CONVERT(DATE, tk.NgayHetHan, 112) IS NOT NULL
                     AND TRY_CONVERT(DATE, tk.NgayHetHan, 112) < CAST(GETDATE() AS DATE)
                THEN 1 ELSE 0
            END AS DaHetHan,

            CASE
                WHEN TRY_CONVERT(DATE, tk.NgayHetHan, 112) IS NOT NULL
                     AND TRY_CONVERT(DATE, tk.NgayHetHan, 112) >= CAST(GETDATE() AS DATE)
                     AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), TRY_CONVERT(DATE, tk.NgayHetHan, 112)) <= 30
                THEN 1 ELSE 0
            END AS SapHetHan30Ngay,

            tk.CDate AS TonKho_CDate,
            tk.CHost AS TonKho_CHost,
            tk.MDate AS TonKho_MDate,
            tk.MHost AS TonKho_MHost,

            -- Tổng tồn cùng mã hàng trong cùng kho
            SUM(tk.SoLuongTon) OVER
            (
                PARTITION BY tk.MaKho, tk.MaHangHoa
            ) AS TongSoLuongTonTheoKhoHang,

            -- Tổng tồn cùng mã hàng ở tất cả kho
            SUM(tk.SoLuongTon) OVER
            (
                PARTITION BY tk.MaHangHoa
            ) AS TongSoLuongTonTatCaKho,

            COUNT(*) OVER
            (
                PARTITION BY tk.MaKho, tk.MaHangHoa
            ) AS SoDongLoTheoKhoHang,

            -- =========================
            -- Thông tin hàng hóa
            -- =========================
            hh.TenHangHoa,
            hh.TenKhac,
            hh.MaDonViTinh,
            dvt.TenDonViTinh,
            hh.MaDonViTinhNhoNhat,
            dvt_nn.TenDonViTinh AS TenDonViTinhNhoNhat,
            hh.PhanLoaiHangHoa,
            pl.TenPhanLoai,
            pl.MaPrefix,
            hh.MaNhaSanXuat,
            nsx.TenNhaSanXuat,
            hh.MaNhaCungCap,
            ncc.TenNhaCungCap,
            ncc.DiaChi AS DiaChiNhaCungCap,
            ncc.SoDienThoai AS SoDienThoaiNhaCungCap,
            ncc.Email AS EmailNhaCungCap,
            ncc.MaSoThue AS MaSoThueNhaCungCap,
            hh.ViTriLuuKho,
            hh.TrangThai AS TrangThaiHangHoa,
            CASE hh.TrangThai
                WHEN 0 THEN N'Đang sử dụng'
                WHEN 1 THEN N'Ngừng sử dụng'
                ELSE N'Không xác định'
            END AS TrangThaiHangHoaText,
            hh.MoTa AS MoTaHangHoa,

            -- =========================
            -- Thông tin phiếu nhập
            -- =========================
            pnk.MaDonDatHang,
            pnk.NguoiTao AS NguoiTaoPhieuNhap,
            pnk.NgayTao AS NgayTaoPhieuNhap,
            pnk.TrangThai AS TrangThaiPhieuNhap,
            pnk.GhiChu AS GhiChuPhieuNhap,
            pnk.MoTa AS MoTaPhieuNhap,

            -- =========================
            -- Thông tin giá nhập / thuế
            -- =========================
            pnkct.DonGiaTruocThue,
            pnkct.ThueSuat,
            pnkct.TienThue,
            pnkct.ThanhTienTruocThue,
            pnkct.ThanhTienSauThue,

            CAST
            (
                CASE
                    WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                    ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
                END
                AS DECIMAL(18, 2)
            ) AS DonGiaSauThue,

            CAST(ISNULL(tk.SoLuongTon, 0) * ISNULL(pnkct.DonGiaTruocThue, 0) AS DECIMAL(18, 2)) AS GiaTriTonTruocThue,

            CAST
            (
                ISNULL(tk.SoLuongTon, 0) *
                ISNULL
                (
                    CASE
                        WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                        ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
                    END,
                    0
                )
                AS DECIMAL(18, 2)
            ) AS GiaTriTonSauThue

        FROM dbo.GPB_HC_TONKHO tk
        INNER JOIN dbo.GPB_HCDM_HANGHOA hh
            ON tk.MaHangHoa = hh.MaHangHoa
        LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt
            ON hh.MaDonViTinh = dvt.MaDonViTinh
        LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt_nn
            ON hh.MaDonViTinhNhoNhat = dvt_nn.MaDonViTinh
        LEFT JOIN dbo.GPB_HCDM_PHANLOAI pl
            ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
        LEFT JOIN dbo.GPB_HCDM_NHASANXUAT nsx
            ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
        LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP ncc
            ON hh.MaNhaCungCap = ncc.MaNhaCungCap
        LEFT JOIN dbo.GPB_HC_PHIEUNHAPKHO pnk
            ON tk.MaPhieuNhapKho = pnk.MaPhieuNhapKho
        LEFT JOIN dbo.GPB_HC_PHIEUNHAPKHO_CT pnkct
            ON  tk.MaPhieuNhapKho = pnkct.MaPhieuNhapKho
            AND tk.MaHangHoa     = pnkct.MaHangHoa
            AND tk.LoHang        = pnkct.LoHang
        WHERE
            (@MaKho IS NULL OR tk.MaKho = @MaKho)
            AND (@MaHangHoa IS NULL OR tk.MaHangHoa = @MaHangHoa)
            AND (@MaPhieuNhapKho IS NULL OR tk.MaPhieuNhapKho = @MaPhieuNhapKho)
            AND (@TrangThaiTonKho IS NULL OR tk.TrangThai = @TrangThaiTonKho)
            AND (@TrangThaiHangHoa IS NULL OR hh.TrangThai = @TrangThaiHangHoa)
            AND (@ChiLayConTon = 0 OR tk.SoLuongTon > 0)
            AND
            (
                @TuKhoa IS NULL
                OR tk.MaHangHoa LIKE N'%' + @TuKhoa + N'%'
                OR hh.TenHangHoa LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(hh.TenKhac, N'') LIKE N'%' + @TuKhoa + N'%'
                OR tk.LoHang LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(ncc.TenNhaCungCap, N'') LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(nsx.TenNhaSanXuat, N'') LIKE N'%' + @TuKhoa + N'%'
            )
    )
    SELECT *
    FROM CTE_TONKHO
    ORDER BY
        TenHangHoa,
        NgayHetHanDate,
        NgayNhapDate,
        LoHang;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetChiTietChoXuatKho]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
5) (Khuyến nghị) SP thay query inline load combo hàng xuất
========================================================= */
CREATE   PROCEDURE [dbo].[USP_HC_TonKho_GetChiTietChoXuatKho]
(
    @MaKho NVARCHAR(50) = NULL,
    @TuKhoa NVARCHAR(255) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        tk.MaKho,
        tk.MaPhieuNhapKho,
        tk.MaHangHoa,
        hh.TenHangHoa,
        tk.LoHang,
        TRY_CONVERT(DATE, tk.NgayHetHan, 112) AS NgayHetHan,
        CAST(ISNULL(tk.SoLuongTon, 0) AS DECIMAL(18, 2)) AS SoLuongTon,

        hh.PhanLoaiHangHoa,
        pl.TenPhanLoai,

        hh.MaDonViTinh,
        dvt.TenDonViTinh,
        hh.MaDonViTinhNhoNhat,
        dvtNn.TenDonViTinh AS TenDonViTinhNhoNhat,

        hh.MaNhaSanXuat,
        nsx.TenNhaSanXuat,

        hh.MaNhaCungCap,
        ncc.TenNhaCungCap,

        pnkct.DonGiaTruocThue,
        CAST(ISNULL(pnkct.ThueSuat, 0) AS DECIMAL(18,2)) AS ThueSuat,
        CAST(
            CASE
                WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
            END
            AS DECIMAL(18,2)
        ) AS DonGiaSauThue
    FROM dbo.GPB_HC_TONKHO tk
    INNER JOIN dbo.GPB_HCDM_HANGHOA hh ON tk.MaHangHoa = hh.MaHangHoa
    LEFT JOIN dbo.GPB_HCDM_PHANLOAI pl ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
    LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt ON hh.MaDonViTinh = dvt.MaDonViTinh
    LEFT JOIN dbo.GPB_HCDM_DONVITINH dvtNn ON hh.MaDonViTinhNhoNhat = dvtNn.MaDonViTinh
    LEFT JOIN dbo.GPB_HCDM_NHASANXUAT nsx ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
    LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP ncc ON hh.MaNhaCungCap = ncc.MaNhaCungCap
    LEFT JOIN dbo.GPB_HC_PHIEUNHAPKHO_CT pnkct
        ON tk.MaPhieuNhapKho = pnkct.MaPhieuNhapKho
       AND tk.MaHangHoa = pnkct.MaHangHoa
       AND tk.LoHang = pnkct.LoHang
    WHERE ISNULL(tk.SoLuongTon,0) >= 0
      AND (@MaKho IS NULL OR tk.MaKho = @MaKho)
      AND (
            @TuKhoa IS NULL
            OR tk.MaHangHoa LIKE N'%' + @TuKhoa + N'%'
            OR hh.TenHangHoa LIKE N'%' + @TuKhoa + N'%'
            OR ISNULL(tk.LoHang, N'') LIKE N'%' + @TuKhoa + N'%'
            OR ISNULL(nsx.TenNhaSanXuat, N'') LIKE N'%' + @TuKhoa + N'%'
      )
    ORDER BY hh.TenHangHoa, tk.LoHang, TRY_CONVERT(DATE, tk.NgayHetHan, 112);
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetTongHopTheoHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[USP_HC_TonKho_GetTongHopTheoHangHoa]
(
    @MaKho NVARCHAR(50) = NULL,
    @MaHangHoa NVARCHAR(50) = NULL,
    @TrangThaiHangHoa INT = NULL,
    @ChiLayConTon BIT = 1,
    @TuKhoa NVARCHAR(255) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH CTE_BASE AS
    (
        SELECT
            tk.MaKho,
            tk.MaHangHoa,
            tk.MaPhieuNhapKho,
            tk.LoHang,
            tk.SoLuongNhap,
            tk.SoLuongTon,
            tk.TrangThai AS TrangThaiTonKho,

            TRY_CONVERT(DATE, tk.NgayNhap, 112) AS NgayNhapDate,
            TRY_CONVERT(DATE, tk.NgayHetHan, 112) AS NgayHetHanDate,

            hh.TenHangHoa,
            hh.TenKhac,
            hh.MaDonViTinh,
            dvt.TenDonViTinh,
            hh.MaDonViTinhNhoNhat,
            dvt_nn.TenDonViTinh AS TenDonViTinhNhoNhat,
            hh.PhanLoaiHangHoa,
            pl.TenPhanLoai,
            pl.MaPrefix,
            hh.MaNhaSanXuat,
            nsx.TenNhaSanXuat,
            hh.MaNhaCungCap,
            ncc.TenNhaCungCap,
            hh.ViTriLuuKho,
            hh.TrangThai AS TrangThaiHangHoa,
            hh.MoTa AS MoTaHangHoa,

            pnkct.DonGiaTruocThue,
            pnkct.ThueSuat,
            pnkct.TienThue,
            pnkct.ThanhTienTruocThue,
            pnkct.ThanhTienSauThue,

            CAST(
                CASE
                    WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                    ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
                END
                AS DECIMAL(18, 2)
            ) AS DonGiaSauThue,

            CAST(ISNULL(tk.SoLuongTon, 0) * ISNULL(pnkct.DonGiaTruocThue, 0) AS DECIMAL(18, 2)) AS GiaTriTonTruocThue,

            CAST(
                ISNULL(tk.SoLuongTon, 0) *
                ISNULL(
                    CASE
                        WHEN NULLIF(pnkct.SoLuongNhap, 0) IS NULL THEN NULL
                        ELSE pnkct.ThanhTienSauThue / NULLIF(pnkct.SoLuongNhap, 0)
                    END,
                    0
                )
                AS DECIMAL(18, 2)
            ) AS GiaTriTonSauThue,

            CASE
                WHEN TRY_CONVERT(DATE, tk.NgayHetHan, 112) IS NOT NULL
                     AND TRY_CONVERT(DATE, tk.NgayHetHan, 112) < CAST(GETDATE() AS DATE)
                THEN 1
                ELSE 0
            END AS DaHetHan
        FROM dbo.GPB_HC_TONKHO tk
        INNER JOIN dbo.GPB_HCDM_HANGHOA hh
            ON tk.MaHangHoa = hh.MaHangHoa
        LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt
            ON hh.MaDonViTinh = dvt.MaDonViTinh
        LEFT JOIN dbo.GPB_HCDM_DONVITINH dvt_nn
            ON hh.MaDonViTinhNhoNhat = dvt_nn.MaDonViTinh
        LEFT JOIN dbo.GPB_HCDM_PHANLOAI pl
            ON hh.PhanLoaiHangHoa = pl.MaPhanLoai
        LEFT JOIN dbo.GPB_HCDM_NHASANXUAT nsx
            ON hh.MaNhaSanXuat = nsx.MaNhaSanXuat
        LEFT JOIN dbo.GPB_HCDM_NHACUNGCAP ncc
            ON hh.MaNhaCungCap = ncc.MaNhaCungCap
        LEFT JOIN dbo.GPB_HC_PHIEUNHAPKHO_CT pnkct
            ON  tk.MaPhieuNhapKho = pnkct.MaPhieuNhapKho
            AND tk.MaHangHoa      = pnkct.MaHangHoa
            AND tk.LoHang         = pnkct.LoHang
        WHERE
            (@MaKho IS NULL OR tk.MaKho = @MaKho)
            AND (@MaHangHoa IS NULL OR tk.MaHangHoa = @MaHangHoa)
            AND (@TrangThaiHangHoa IS NULL OR hh.TrangThai = @TrangThaiHangHoa)
            AND (@ChiLayConTon = 0 OR tk.SoLuongTon > 0)
            AND
            (
                @TuKhoa IS NULL
                OR tk.MaHangHoa LIKE N'%' + @TuKhoa + N'%'
                OR hh.TenHangHoa LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(hh.TenKhac, N'') LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(ncc.TenNhaCungCap, N'') LIKE N'%' + @TuKhoa + N'%'
                OR ISNULL(nsx.TenNhaSanXuat, N'') LIKE N'%' + @TuKhoa + N'%'
            )
    ),
    CTE_AGG AS
    (
        SELECT
            MaHangHoa,
            TenHangHoa,
            TenKhac,
            MaDonViTinh,
            TenDonViTinh,
            MaDonViTinhNhoNhat,
            TenDonViTinhNhoNhat,
            PhanLoaiHangHoa,
            TenPhanLoai,
            MaPrefix,
            MaNhaSanXuat,
            TenNhaSanXuat,
            MaNhaCungCap,
            TenNhaCungCap,
            ViTriLuuKho,
            TrangThaiHangHoa,
            MoTaHangHoa,

            SUM(SoLuongTon) AS TongSoLuongTon,
            SUM(CASE WHEN DaHetHan = 0 THEN SoLuongTon ELSE 0 END) AS TongSoLuongTonConHan,
            SUM(CASE WHEN DaHetHan = 1 THEN SoLuongTon ELSE 0 END) AS TongSoLuongTonHetHan,

            SUM(GiaTriTonTruocThue) AS TongGiaTriTonTruocThue,
            SUM(GiaTriTonSauThue) AS TongGiaTriTonSauThue,

            COUNT(*) AS SoDongTonChiTiet,
            COUNT(DISTINCT MaKho) AS SoKhoDangTon,
            COUNT(DISTINCT MaPhieuNhapKho) AS SoPhieuNhapDangTon,
            COUNT(DISTINCT LoHang) AS SoLoHangKhacNhau,

            MIN(NgayNhapDate) AS NgayNhapDauTien,
            MAX(NgayNhapDate) AS NgayNhapGanNhat,

            MIN(CASE WHEN DaHetHan = 0 THEN NgayHetHanDate END) AS NgayHetHanGanNhat,
            MAX(NgayHetHanDate) AS NgayHetHanXaNhat,

            MIN(
                CASE
                    WHEN DaHetHan = 0 AND NgayHetHanDate IS NOT NULL
                    THEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), NgayHetHanDate)
                END
            ) AS SoNgayConHanNganNhat
        FROM CTE_BASE
        GROUP BY
            MaHangHoa,
            TenHangHoa,
            TenKhac,
            MaDonViTinh,
            TenDonViTinh,
            MaDonViTinhNhoNhat,
            TenDonViTinhNhoNhat,
            PhanLoaiHangHoa,
            TenPhanLoai,
            MaPrefix,
            MaNhaSanXuat,
            TenNhaSanXuat,
            MaNhaCungCap,
            TenNhaCungCap,
            ViTriLuuKho,
            TrangThaiHangHoa,
            MoTaHangHoa
    )
    SELECT
        MaHangHoa,
        TenHangHoa,
        TenKhac,

        MaDonViTinh,
        TenDonViTinh,
        MaDonViTinhNhoNhat,
        TenDonViTinhNhoNhat,

        PhanLoaiHangHoa,
        TenPhanLoai,
        MaPrefix,

        MaNhaSanXuat,
        TenNhaSanXuat,

        MaNhaCungCap,
        TenNhaCungCap,

        ViTriLuuKho,
        TrangThaiHangHoa,
        CASE TrangThaiHangHoa
            WHEN 0 THEN N'Đang sử dụng'
            WHEN 1 THEN N'Ngừng sử dụng'
            ELSE N'Không xác định'
        END AS TrangThaiHangHoaText,

        MoTaHangHoa,

        TongSoLuongTon,
        TongSoLuongTonConHan,
        TongSoLuongTonHetHan,

        CAST(
            CASE
                WHEN NULLIF(TongSoLuongTon, 0) IS NULL THEN 0
                ELSE TongGiaTriTonTruocThue / NULLIF(TongSoLuongTon, 0)
            END
            AS DECIMAL(18, 2)
        ) AS DonGiaBinhQuanTonTruocThue,

        CAST(
            CASE
                WHEN NULLIF(TongSoLuongTon, 0) IS NULL THEN 0
                ELSE TongGiaTriTonSauThue / NULLIF(TongSoLuongTon, 0)
            END
            AS DECIMAL(18, 2)
        ) AS DonGiaBinhQuanTonSauThue,

        CAST(TongGiaTriTonTruocThue AS DECIMAL(18, 2)) AS TongGiaTriTonTruocThue,
        CAST(TongGiaTriTonSauThue AS DECIMAL(18, 2)) AS TongGiaTriTonSauThue,

        SoDongTonChiTiet,
        SoKhoDangTon,
        SoPhieuNhapDangTon,
        SoLoHangKhacNhau,

        NgayNhapDauTien,
        NgayNhapGanNhat,
        NgayHetHanGanNhat,
        NgayHetHanXaNhat,
        SoNgayConHanNganNhat,

        CASE
            WHEN TongSoLuongTon <= 0 THEN N'Hết tồn'
            WHEN TongSoLuongTonConHan <= 0 AND TongSoLuongTonHetHan > 0 THEN N'Chỉ còn hàng hết hạn'
            WHEN SoNgayConHanNganNhat IS NOT NULL AND SoNgayConHanNganNhat <= 30 THEN N'Sắp hết hạn'
            ELSE N'Còn tồn'
        END AS CanhBaoTonKho
    FROM CTE_AGG
    ORDER BY
        TenHangHoa,
        MaHangHoa;
END
GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_GetTongTon]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_Upsert]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_TonKho_XUATKHO_THEOLO]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USP_HC_TonKho_XUATKHO_THEOLO]
(
    @MaKho NVARCHAR(50),
    @MaHangHoa NVARCHAR(50),
    @LoHang NVARCHAR(50),
    @SoLuongXuat DECIMAL(18,4)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaKho IS NULL OR LTRIM(RTRIM(@MaKho)) = N''
        THROW 50001, N'Mã kho không được để trống.', 1;

    IF @MaHangHoa IS NULL OR LTRIM(RTRIM(@MaHangHoa)) = N''
        THROW 50002, N'Mã hàng hóa không được để trống.', 1;

    IF @LoHang IS NULL OR LTRIM(RTRIM(@LoHang)) = N''
        THROW 50003, N'Lô hàng không được để trống.', 1;

    IF ISNULL(@SoLuongXuat, 0) <= 0
        THROW 50004, N'Số lượng xuất phải lớn hơn 0.', 1;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @TongTonLo DECIMAL(18,4);

        SELECT @TongTonLo = ISNULL(SUM(SoLuongTon), 0)
        FROM dbo.GPB_HC_TONKHO
        WHERE MaKho = @MaKho
          AND MaHangHoa = @MaHangHoa
          AND LoHang = @LoHang
          AND TrangThai = 1
          AND SoLuongTon > 0;

        IF @TongTonLo <= 0
            THROW 50005, N'Không tìm thấy tồn kho theo lô chỉ định.', 1;

        IF @TongTonLo < @SoLuongXuat
            THROW 50006, N'Số lượng tồn của lô không đủ để xuất.', 1;

        DECLARE @CanXuat DECIMAL(18,4) = @SoLuongXuat;
        DECLARE @MaPhieuNhapKho NVARCHAR(50);
        DECLARE @SoLuongTon DECIMAL(18,4);

        DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
            SELECT MaPhieuNhapKho, SoLuongTon
            FROM dbo.GPB_HC_TONKHO
            WHERE MaKho = @MaKho
              AND MaHangHoa = @MaHangHoa
              AND LoHang = @LoHang
              AND TrangThai = 1
              AND SoLuongTon > 0
            ORDER BY NgayHetHan, NgayNhap, MaPhieuNhapKho;

        OPEN cur;
        FETCH NEXT FROM cur INTO @MaPhieuNhapKho, @SoLuongTon;

        WHILE @@FETCH_STATUS = 0 AND @CanXuat > 0
        BEGIN
            DECLARE @Xuat DECIMAL(18,4);
            SET @Xuat = CASE WHEN @SoLuongTon >= @CanXuat THEN @CanXuat ELSE @SoLuongTon END;

            UPDATE dbo.GPB_HC_TONKHO
            SET
                SoLuongTon = SoLuongTon - @Xuat,
                TrangThai = CASE WHEN SoLuongTon - @Xuat <= 0 THEN 0 ELSE 1 END,
                MDate = GETDATE(),
                MHost = HOST_NAME()
            WHERE MaKho = @MaKho
              AND MaHangHoa = @MaHangHoa
              AND MaPhieuNhapKho = @MaPhieuNhapKho
              AND LoHang = @LoHang;

            SET @CanXuat = @CanXuat - @Xuat;
            FETCH NEXT FROM cur INTO @MaPhieuNhapKho, @SoLuongTon;
        END

        CLOSE cur;
        DEALLOCATE cur;

        IF @CanXuat > 0
            THROW 50007, N'Phát sinh lỗi khi trừ tồn theo lô.', 1;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END

GO
/****** Object:  StoredProcedure [dbo].[USP_HC_TuChoiDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonDatHangCT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaDonViTinh]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaHangHoa]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaNhaCungCap]    Script Date: 08/25/2026 08:01:10 AM ******/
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
        delete GPB_HCDM_NHACUNGCAP        
        WHERE MaNhaCungCap = @MaNhaCungCap;
        
        -- Ghi audit log
        INSERT INTO GPB_HC_AUDITLOG (
            MaAuditLog, ThoiGianThucHien, NguoiThucHien, HanhDong, Bang, DuLieuTruoc, DuLieuSau, MoTa
        )
        VALUES (
            NEWID(), GETDATE(), SYSTEM_USER, N'Xóa', N'GPB_HCDM_NHACUNGCAP', @DuLieuTruoc,
            (SELECT * FROM GPB_HCDM_NHACUNGCAP WHERE MaNhaCungCap = @MaNhaCungCap FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            N'Xoá ' + @MaNhaCungCap + N' ra khỏi hệ thống'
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaNhaSanXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDatHang]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDeXuat]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhieuDeXuatCT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[USP_HC_XoaPhuongThucTT]    Script Date: 08/25/2026 08:01:10 AM ******/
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
/****** Object:  StoredProcedure [dbo].[usp_ins_User]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_ins_User]
@UserID varchar(50),
@MatKhau varchar(250),
@TenUser nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT INTO [dbo].[GPB_User]
           ([UserID]
           ,[MatKhau]
           ,[TenUser])
     VALUES
           (@UserID
           ,@MatKhau
           ,@TenUser
		   )
END

GO
/****** Object:  StoredProcedure [dbo].[USP_LayDanhSachMarker]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[USP_LayDanhSachMarker]
    @TinhTrang INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        IDMarker,
        TenMarker,
        MoTa,
        TinhTrang,
		0 as Chon
    FROM GPB_PathoSoft.dbo.GPB_DM_MARKER
    WHERE @TinhTrang IS NULL OR TinhTrang = @TinhTrang
    ORDER BY IDMarker;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_SYS_GPB_RestoreNhanMauFromLog]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Stored Procedure: Khôi phục dữ liệu từ GPB_NHANMAU_LOG theo LogID
CREATE PROCEDURE [dbo].[usp_SYS_GPB_RestoreNhanMauFromLog]
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @json NVARCHAR(MAX), @SoTieuBan VARCHAR(20);

    -- Lấy dữ liệu từ log
    SELECT TOP 1
        @json = DataOld,
        @SoTieuBan = SoTieuBan
    FROM dbo.GPB_NHANMAU_LOG
    WHERE LogID = @LogID;

    -- Kiểm tra log tồn tại
    IF @json IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy log với LogID = %d', 16, 1, @LogID);
        RETURN;
    END

    -- Kiểm tra bản ghi đang tồn tại hay đã bị xóa
    IF EXISTS (SELECT 1 FROM dbo.GPB_NHANMAU WHERE SoTieuBan = @SoTieuBan)
    BEGIN
        -- Restore = UPDATE
        UPDATE T
        SET 
            T.IDChiTietChiDinh = j.IDChiTietChiDinh,
            T.HoTen         = j.HoTen,
            T.NamSinh       = j.NamSinh,
            T.GioiTinh      = j.GioiTinh,
            T.DiaChi        = j.DiaChi,
            T.Nghe          = j.Nghe,
            T.NgayLayMau    = j.NgayLayMau,
            T.NgayNhan      = j.NgayNhan,
            T.ChuanDoan     = j.ChuanDoan,
            T.PPMo          = j.PPMo,
            T.DViChiDinh    = j.DViChiDinh,
            T.PTVien        = j.PTVien,
            T.BSiChiDinh    = j.BSiChiDinh,
            T.SoTien        = j.SoTien,
            T.Tuoi          = j.Tuoi,
            T.ChatBP        = j.ChatBP,
            T.DienThoai     = j.DienThoai,
            T.NgayGioCDMau  = j.NgayGioCDMau,
            T.SlgMau        = j.SlgMau,
            T.DDCoDinhMau   = j.DDCoDinhMau,
            T.SoBN          = j.SoBN,
            T.SoHS          = j.SoHS,
            T.SoNhapVien    = j.SoNhapVien,
            T.Para          = j.Para,
            T.DoiTuong      = j.DoiTuong,
            T.DonGia        = j.DonGia,
            T.IDDoiTac      = j.IDDoiTac,
            T.UpdDate       = GETDATE(),
            T.UpdHost       = HOST_NAME(),
            T.UpdVer        = 'Restored from LogID ' + CAST(@LogID AS VARCHAR)
        FROM dbo.GPB_NHANMAU T
        JOIN OPENJSON(@json)
        WITH (
            SoTieuBan     VARCHAR(20),
            IDChiTietChiDinh BIGINT,
            HoTen         NVARCHAR(50),
            NamSinh       SMALLINT,
            GioiTinh      BIT,
            DiaChi        NVARCHAR(350),
            Nghe          NVARCHAR(50),
            NgayLayMau    VARCHAR(30),
            NgayNhan      VARCHAR(30),
            ChuanDoan     NVARCHAR(1000),
            PPMo          NVARCHAR(1000),
            DViChiDinh    NVARCHAR(2000),
            PTVien        NVARCHAR(50),
            BSiChiDinh    NVARCHAR(100),
            SoTien        INT,
            Tuoi          INT,
            ChatBP        NVARCHAR(1000),
            DienThoai     VARCHAR(22),
            NgayGioCDMau  VARCHAR(50),
            SlgMau        INT,
            DDCoDinhMau   INT,
            SoBN          VARCHAR(20),
            SoHS          VARCHAR(20),
            SoNhapVien    VARCHAR(20),
            Para          VARCHAR(10),
            DoiTuong      SMALLINT,
            DonGia        INT,
            IDDoiTac      INT
        ) j ON T.SoTieuBan = j.SoTieuBan;
    END
    ELSE
    BEGIN
        -- Restore = INSERT
        INSERT INTO dbo.GPB_NHANMAU (
            SoTieuBan, IDChiTietChiDinh, HoTen, NamSinh, GioiTinh, DiaChi, Nghe, NgayLayMau, NgayNhan,
            ChuanDoan, PPMo, DViChiDinh, PTVien, BSiChiDinh, SoTien, Tuoi, ChatBP, DienThoai,
            NgayGioCDMau, SlgMau, DDCoDinhMau, SoBN, SoHS, SoNhapVien, Para, DoiTuong,
            DonGia, IDDoiTac, CDate, CHost, CVer, UpdDate, UpdHost, UpdVer
        )
        SELECT 
            j.SoTieuBan, j.IDChiTietChiDinh, j.HoTen, j.NamSinh, j.GioiTinh, j.DiaChi, j.Nghe, j.NgayLayMau, j.NgayNhan,
            j.ChuanDoan, j.PPMo, j.DViChiDinh, j.PTVien, j.BSiChiDinh, j.SoTien, j.Tuoi, j.ChatBP, j.DienThoai,
            j.NgayGioCDMau, j.SlgMau, j.DDCoDinhMau, j.SoBN, j.SoHS, j.SoNhapVien, j.Para, j.DoiTuong,
            j.DonGia, j.IDDoiTac, GETDATE(), HOST_NAME(), APP_NAME(), GETDATE(), HOST_NAME(), 'Restored from LogID ' + CAST(@LogID AS VARCHAR)
        FROM OPENJSON(@json)
        WITH (
            SoTieuBan     VARCHAR(20),
            IDChiTietChiDinh BIGINT,
            HoTen         NVARCHAR(50),
            NamSinh       SMALLINT,
            GioiTinh      BIT,
            DiaChi        NVARCHAR(350),
            Nghe          NVARCHAR(50),
            NgayLayMau    VARCHAR(30),
            NgayNhan      VARCHAR(30),
            ChuanDoan     NVARCHAR(1000),
            PPMo          NVARCHAR(1000),
            DViChiDinh    NVARCHAR(2000),
            PTVien        NVARCHAR(50),
            BSiChiDinh    NVARCHAR(100),
            SoTien        INT,
            Tuoi          INT,
            ChatBP        NVARCHAR(1000),
            DienThoai     VARCHAR(22),
            NgayGioCDMau  VARCHAR(50),
            SlgMau        INT,
            DDCoDinhMau   INT,
            SoBN          VARCHAR(20),
            SoHS          VARCHAR(20),
            SoNhapVien    VARCHAR(20),
            Para          VARCHAR(10),
            DoiTuong      SMALLINT,
            DonGia        INT,
            IDDoiTac      INT
        ) j;
    END
END
GO
/****** Object:  StoredProcedure [dbo].[usp_SYS_Restore_GPB_KETQUAGPB]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_SYS_Restore_GPB_KETQUAGPB]
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra xem LogID có tồn tại trong bảng log không
    IF NOT EXISTS (SELECT 1 FROM [dbo].[GPB_KETQUAGPB_LOG] WHERE [LogID] = @LogID)
    BEGIN
        RAISERROR ('LogID không tồn tại trong bảng GPB_KETQUAGPB_LOG.', 16, 1);
        RETURN;
    END

    DECLARE @ActionType VARCHAR(10);
    DECLARE @SoTieuBan VARCHAR(20);
    DECLARE @Lan INT;

    -- Lấy thông tin ActionType, SoTieuBan, và Lan từ bản ghi log
    SELECT 
        @ActionType = [ActionType],
        @SoTieuBan = [SoTieuBan],
        @Lan = [Lan]
    FROM [dbo].[GPB_KETQUAGPB_LOG]
    WHERE [LogID] = @LogID;

    -- Kiểm tra nếu ActionType không phải UPDATE hoặc DELETE
    IF @ActionType NOT IN ('UPDATE', 'DELETE')
    BEGIN
        RAISERROR ('ActionType không hợp lệ. Chỉ hỗ trợ khôi phục cho UPDATE hoặc DELETE.', 16, 1);
        RETURN;
    END

    -- Xử lý cho DELETE
    IF @ActionType = 'DELETE'
    BEGIN
        -- Kiểm tra xem bản ghi có đang tồn tại trong bảng GPB_KETQUAGPB không
        IF EXISTS (
            SELECT 1 
            FROM [dbo].[GPB_KETQUAGPB] 
            WHERE [SoTieuBan] = @SoTieuBan AND [Lan] = @Lan
        )
        BEGIN
            RAISERROR ('Bản ghi với SoTieuBan và Lan tương ứng đã tồn tại trong bảng GPB_KETQUAGPB.', 16, 1);
            RETURN;
        END

        -- Chèn bản ghi từ DataOld vào GPB_KETQUAGPB
        INSERT INTO [dbo].[GPB_KETQUAGPB] (
            [SoTieuBan], [Lan], [SoBN], [KQDaiThe], [KQDaiThe_Uni], [KQViThe], [KQViThe_Uni],
            [KetLuan], [KetLuan_Uni], [urlHinh], [IDBacSiTH], [IDKTV], [LoaiKQ], [Host],
            [UserName], [CDate], [HostUpdate], [UserUpdate], [CDateUpdate], [SoLam],
            [IDNguoiCat], [NgayCat], [NgayLenLam], [IDPPNhuom], [SoLamHM], [SlgMauCat],
            [GhiChu], [isPhatHanh], [IDDoiTac]
        )
        SELECT
            JSON_VALUE([DataOld], '$.SoTieuBan'),
            JSON_VALUE([DataOld], '$.Lan'),
            JSON_VALUE([DataOld], '$.SoBN'),
            JSON_VALUE([DataOld], '$.KQDaiThe'),
            JSON_VALUE([DataOld], '$.KQDaiThe_Uni'),
            JSON_VALUE([DataOld], '$.KQViThe'),
            JSON_VALUE([DataOld], '$.KQViThe_Uni'),
            JSON_VALUE([DataOld], '$.KetLuan'),
            JSON_VALUE([DataOld], '$.KetLuan_Uni'),
            JSON_VALUE([DataOld], '$.urlHinh'),
            JSON_VALUE([DataOld], '$.IDBacSiTH'),
            JSON_VALUE([DataOld], '$.IDKTV'),
            CAST(JSON_VALUE([DataOld], '$.LoaiKQ') AS INT),
            JSON_VALUE([DataOld], '$.Host'),
            JSON_VALUE([DataOld], '$.UserName'),
            CAST(JSON_VALUE([DataOld], '$.CDate') AS DATETIME),
            JSON_VALUE([DataOld], '$.HostUpdate'),
            JSON_VALUE([DataOld], '$.UserUpdate'),
            CAST(JSON_VALUE([DataOld], '$.CDateUpdate') AS DATETIME),
            CAST(JSON_VALUE([DataOld], '$.SoLam') AS INT),
            JSON_VALUE([DataOld], '$.IDNguoiCat'),
            CAST(JSON_VALUE([DataOld], '$.NgayCat') AS DATETIME),
            CAST(JSON_VALUE([DataOld], '$.NgayLenLam') AS DATETIME),
            JSON_VALUE([DataOld], '$.IDPPNhuom'),
            CAST(JSON_VALUE([DataOld], '$.SoLamHM') AS INT),
            CAST(JSON_VALUE([DataOld], '$.SlgMauCat') AS INT),
            JSON_VALUE([DataOld], '$.GhiChu'),
            CAST(JSON_VALUE([DataOld], '$.isPhatHanh') AS INT),
            CAST(JSON_VALUE([DataOld], '$.IDDoiTac') AS INT)
        FROM [dbo].[GPB_KETQUAGPB_LOG]
        WHERE [LogID] = @LogID;

        IF @@ROWCOUNT > 0
        BEGIN
            PRINT 'Khôi phục bản ghi DELETE thành công từ LogID: ' + CAST(@LogID AS VARCHAR(10));
        END
        ELSE
        BEGIN
            RAISERROR ('Khôi phục bản ghi DELETE thất bại.', 16, 1);
        END
    END
    -- Xử lý cho UPDATE
    ELSE IF @ActionType = 'UPDATE'
    BEGIN
        -- Kiểm tra xem bản ghi có tồn tại trong bảng GPB_KETQUAGPB không
        IF NOT EXISTS (
            SELECT 1 
            FROM [dbo].[GPB_KETQUAGPB] 
            WHERE [SoTieuBan] = @SoTieuBan AND [Lan] = @Lan
        )
        BEGIN
            RAISERROR ('Bản ghi với SoTieuBan và Lan tương ứng không tồn tại trong bảng GPB_KETQUAGPB để khôi phục UPDATE.', 16, 1);
            RETURN;
        END

        -- Cập nhật bản ghi từ DataOld vào GPB_KETQUAGPB
        UPDATE gpb
        SET
            gpb.[SoBN] = JSON_VALUE(log.[DataOld], '$.SoBN'),
            gpb.[KQDaiThe] = JSON_VALUE(log.[DataOld], '$.KQDaiThe'),
            gpb.[KQDaiThe_Uni] = JSON_VALUE(log.[DataOld], '$.KQDaiThe_Uni'),
            gpb.[KQViThe] = JSON_VALUE(log.[DataOld], '$.KQViThe'),
            gpb.[KQViThe_Uni] = JSON_VALUE(log.[DataOld], '$.KQViThe_Uni'),
            gpb.[KetLuan] = JSON_VALUE(log.[DataOld], '$.KetLuan'),
            gpb.[KetLuan_Uni] = JSON_VALUE(log.[DataOld], '$.KetLuan_Uni'),
            gpb.[urlHinh] = JSON_VALUE(log.[DataOld], '$.urlHinh'),
            gpb.[IDBacSiTH] = JSON_VALUE(log.[DataOld], '$.IDBacSiTH'),
            gpb.[IDKTV] = JSON_VALUE(log.[DataOld], '$.IDKTV'),
            gpb.[LoaiKQ] = CAST(JSON_VALUE(log.[DataOld], '$.LoaiKQ') AS INT),
            gpb.[Host] = JSON_VALUE(log.[DataOld], '$.Host'),
            gpb.[UserName] = JSON_VALUE(log.[DataOld], '$.UserName'),
            gpb.[CDate] = CAST(JSON_VALUE(log.[DataOld], '$.CDate') AS DATETIME),
            gpb.[HostUpdate] = JSON_VALUE(log.[DataOld], '$.HostUpdate'),
            gpb.[UserUpdate] = JSON_VALUE(log.[DataOld], '$.UserUpdate'),
            gpb.[CDateUpdate] = CAST(JSON_VALUE(log.[DataOld], '$.CDateUpdate') AS DATETIME),
            gpb.[SoLam] = CAST(JSON_VALUE(log.[DataOld], '$.SoLam') AS INT),
            gpb.[IDNguoiCat] = JSON_VALUE(log.[DataOld], '$.IDNguoiCat'),
            gpb.[NgayCat] = CAST(JSON_VALUE(log.[DataOld], '$.NgayCat') AS DATETIME),
            gpb.[NgayLenLam] = CAST(JSON_VALUE(log.[DataOld], '$.NgayLenLam') AS DATETIME),
            gpb.[IDPPNhuom] = JSON_VALUE(log.[DataOld], '$.IDPPNhuom'),
            gpb.[SoLamHM] = CAST(JSON_VALUE(log.[DataOld], '$.SoLamHM') AS INT),
            gpb.[SlgMauCat] = CAST(JSON_VALUE(log.[DataOld], '$.SlgMauCat') AS INT),
            gpb.[GhiChu] = JSON_VALUE(log.[DataOld], '$.GhiChu'),
            gpb.[isPhatHanh] = CAST(JSON_VALUE(log.[DataOld], '$.isPhatHanh') AS INT),
            gpb.[IDDoiTac] = CAST(JSON_VALUE(log.[DataOld], '$.IDDoiTac') AS INT)
        FROM [dbo].[GPB_KETQUAGPB] gpb
        INNER JOIN [dbo].[GPB_KETQUAGPB_LOG] log
            ON gpb.[SoTieuBan] = log.[SoTieuBan] AND gpb.[Lan] = log.[Lan]
        WHERE log.[LogID] = @LogID;

        IF @@ROWCOUNT > 0
        BEGIN
            PRINT 'Khôi phục bản ghi UPDATE thành công từ LogID: ' + CAST(@LogID AS VARCHAR(10));
        END
        ELSE
        BEGIN
            RAISERROR ('Khôi phục bản ghi UPDATE thất bại.', 16, 1);
        END
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_upd_User]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_upd_User]
@UserID varchar(50),
@MatKhau varchar(250),
@TenUser nvarchar(80)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

   UPDATE [dbo].[GPB_User]
	SET 
		[MatKhau] = @MatKhau
		,[TenUser] = @TenUser
	 WHERE 
		[UserID] = @UserID
	END

GO
/****** Object:  StoredProcedure [dbo].[xxxusp_GPB_GetDsBSiCD]    Script Date: 08/25/2026 08:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[xxxusp_GPB_GetDsBSiCD]
AS
BEGIN
	SELECT 
		bs.IDBS AS IDNhanVien
		,bs.ChucDanh + ' '+bs.HoTen AS HoTen
	FROM 
		uvw_HIS_BacSi bs --HIS.dbo.utb_DM_BacSi bs 
	WHERE 
		bs.NgungSD =0
		
END

GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Stored procedure lấy dữ liệu in phiếu mô tả đại thể, bao gồm thông tin hành chính, chất bệnh phẩm, mô tả đại thể tổng hợp, số lượng mẫu/block, nhân viên cắt lọc và hình ảnh được chọn in.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'PROCEDURE',@level1name=N'usp_GPB_TECH_MoTaDaiThe_Report'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: không dùng, 1: dùng, ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_BangGiaDVu', @level2type=N'COLUMN',@level2name=N'ApDung'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'100: ĐV gửi mẫu, 101: Đv chỉ định' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_DVGUIMAU', @level2type=N'COLUMN',@level2name=N'MaDonVi'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1: nội viện; 2: không thuộc BV' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_DVGUIMAU', @level2type=N'COLUMN',@level2name=N'LoaiDV'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: khởi tạo, 1: chuyển duyệt, 2: duyệt mua, 3: đặt hàng , 4: Đã mua hàng, 5: Từ chối' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_DONDATHANG', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: chưa thanh toán, 1: đang làm đề nghị thanh toán, 2: đã thanh toán' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_DONDATHANG', @level2type=N'COLUMN',@level2name=N'TrangThaiThanhToan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: khởi tạo, 1: nhập kho' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_PHIEUNHAPKHO', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N' -- 1=Còn, 0=Hết, 2=Hết hạn' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_HC_TONKHO', @level2type=N'COLUMN',@level2name=N'TrangThai'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KETQUAGPB', @level2type=N'COLUMN',@level2name=N'Lan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'CL+GPB: là mô tả đại thể; FNA: là mô tả chất bệnh phẩm' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KETQUAGPB', @level2type=N'COLUMN',@level2name=N'KQDaiThe'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'CL+GPB: là mô tả đại thể; FNA: là mô tả chất bệnh phẩm' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KETQUAGPB', @level2type=N'COLUMN',@level2name=N'KQViThe'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'id nguoi len lam ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KETQUAGPB', @level2type=N'COLUMN',@level2name=N'IDKTV'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1: Cat Lanh; 2: GPB; 3: FNA' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KETQUAGPB', @level2type=N'COLUMN',@level2name=N'LoaiKQ'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1:Phết nhúng dịch; 2:Phết tường quy' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KQBENHPAP', @level2type=N'COLUMN',@level2name=N'LoaiBenhPham'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Host sau cung up date data ket qua' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KQBENHPAP', @level2type=N'COLUMN',@level2name=N'HostUpdate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'User sau cung up date data ket qua' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KQBENHPAP', @level2type=N'COLUMN',@level2name=N'UserNameUpdate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'tg sau cung up date data ket qua' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_KQBENHPAP', @level2type=N'COLUMN',@level2name=N'cDateUpdate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'SỐ TIÊU BẢN KHI CÓ KẾT QUẢ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'SoTieuBan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1: Ngoại  trú; 2: nội trú; 3: Miễn giảm; 4: chương trình; 5: KSK' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'LoaiBN'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày set process chứng từ (thu ngân, nội trú ...)=1' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'NgayLayMau'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày xác nhận mẫu (insert vào bảng GPB_NHANMAU)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'NgayNhan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tuổi ghi nhân kêt quả giải phẩu bệnh' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'Tuoi'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'mô tả chất bệnh phẩm' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'ChatBP'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'9: mien phi, 1: thu phi' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'DoiTuong'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày gom mẫu lại và chuyển mẫu sang trường' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_NHANMAU', @level2type=N'COLUMN',@level2name=N'CDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính action.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'ActionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã action chuẩn toàn hệ thống, ví dụ VIEW, ADD, EDIT, DELETE.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'ActionCode'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị action.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'ActionName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nhóm action: SYSTEM / BUSINESS / UI.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'ActionType'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Action trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Action'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính category.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'CategoryID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã category, thường lấy theo Name control RibbonPageCategory trên frmFromMain.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'CategoryCode'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị category trên menu.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'CategoryName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Category trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Category'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính function, mỗi record tương ứng 1 menu item / 1 màn hình chức năng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'FunctionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Group.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'GroupID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã function, thường lấy theo Name control BarButtonItem.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'FunctionCode'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị chức năng trên menu.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'FunctionName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên form chức năng. Cho phép NULL ở giai đoạn seed từ frmFromMain vì designer không luôn suy ra đúng form đích.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'FormName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên control menu nguồn trên frmFromMain.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'ControlName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Namespace của form chức năng, dùng khi scan reflection.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'NamespaceName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Assembly chứa form chức năng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'AssemblyName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên ItemClick handler trên frmFromMain, dùng hỗ trợ mapping ban đầu.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'HandlerName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = hiển thị trên menu theo thiết kế gốc; 0 = control đang để Visible=false hoặc Visibility=Never.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'IsVisibleOnMenu'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong group.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Function trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Function'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính mapping function-action.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'FunctionActionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'FunctionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Action.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'ActionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên nút/control/action trên form chức năng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'ControlName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên event hoặc handler xử lý action trên form chức năng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'EventName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = tạo tự động từ scan hệ thống; 0 = khai báo / cập nhật thủ công.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'IsSystemMapped'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị action trên màn hình phân quyền.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_FunctionAction trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_FunctionAction'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính group.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'GroupID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Page.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'PageID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã group, thường lấy theo Name control RibbonPageGroup.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'GroupCode'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị group trên menu.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'GroupName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong page.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Group trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Group'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính page.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'PageID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Category.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'CategoryID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã page, thường lấy theo Name control RibbonPage.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'PageCode'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên hiển thị page trên menu.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'PageName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Thứ tự hiển thị trong category.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'DisplayOrder'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = còn sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_Page trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_Page'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính tự tăng của người dùng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'UserID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên đăng nhập duy nhất dùng khi login.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'LoginName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã hoặc tên ngắn của user dùng trong nội bộ.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'UserName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Họ tên đầy đủ hiển thị trên giao diện.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'FullName'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = đang sử dụng, 0 = ngưng sử dụng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'IsActive'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo bản ghi.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo bản ghi.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_User trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_User'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền action cho user.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'UserActionPermissionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'UserID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_FunctionAction.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'FunctionActionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = được phép thao tác action; 0 = không được phép.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'IsAllowed'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserActionPermission trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserActionPermission'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Khóa chính bản ghi phân quyền màn hình cho user.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'UserFunctionPermissionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_User.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'UserID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'FK tới GPB_PQ_Function.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'FunctionID'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 = được vào màn hình; 0 = không được vào.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'IsAllowView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'CreatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người tạo.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'CreatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ngày cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'UpdatedDate'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Người cập nhật cuối.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission', @level2type=N'COLUMN',@level2name=N'UpdatedBy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Bảng GPB_PQ_UserFunctionPermission trong hệ thống phân quyền GPB_PQ_.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_PQ_UserFunctionPermission'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: không dùng, 1: dùng, ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_Setting_SONGAYTRAKQ_LAME', @level2type=N'COLUMN',@level2name=N'ApDung'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'=GPB_LOAI.IDLoai' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_SOMAX', @level2type=N'COLUMN',@level2name=N'LoaiSo'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số tiêu bản chính thức. Với ca nhập trước, chỉ cập nhật vào dòng dữ liệu mô tả đại thể khi người dùng bấm Lưu/Cập nhật kết quả.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'SoTieuBan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số tiêu bản tạm tạo từ GPB_SOMAX với LoaiSo = 99, dùng cho ca nhập đại thể trước khi có số tiêu bản chính thức.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'SoTieuBanTam'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Trạng thái số tiêu bản: 0 = Chưa cấp; 1 = Đã có ngay từ đầu; 2 = Nhập trước sau đó gán số chính thức; 9 = Hủy/không cấp.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'TrangThaiSoTieuBan'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'ID nhân viên thực hiện mô tả đại thể, lấy từ control txtIDNguoiLamDaiThe.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'IDNguoiLamDaiThe'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số lượng mẫu gửi thực hiện dịch vụ, mặc định là 1, lấy từ txtSlgMau.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'SlgMau'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số lượng block/cassette cắt ra, bằng số cassette sử dụng, lấy từ txtSLgBlock.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'SLgBlock'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'ID loại cassette sử dụng, lấy từ txtIDCassette.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'IDCassette'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nội dung mô tả đại thể tổng hợp từ các block/cassette, dùng để đưa sang màn hình nhập kết quả.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'MoTaTongHop'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'phục vụ quy trình và báo cáo.-- TrangThaiXuLy:
-- 0 = Mới tạo / chưa nhập đầy đủ
-- 1 = Đang mô tả đại thể
-- 2 = Đã hoàn tất mô tả đại thể
-- 3 = Đã chuyển sang màn hình nhập kết quả GPB
-- 4 = Đã khóa / đã sử dụng trong kết quả
-- 9 = Hủy' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'TrangThaiXuLy'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'phục vụ kiểm soát sửa/xóa/lấy dữ liệu. -- IsLocked:
-- 0 = Chưa khóa, còn được phép sửa / còn được phép lấy sang kết quả GPB
-- 1 = Đã khóa, không cho sửa mô tả đại thể nữa' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'IsLocked'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Kích thước mô tổng thể lúc ban đầu trước khi chia block/cassette.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe', @level2type=N'COLUMN',@level2name=N'KichThuocTong'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lưu thông tin mô tả đại thể. Một ca có thể nhập trước hoặc sau khi có số tiêu bản chính thức.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Mã block mặc định = số tiêu bản hoặc số tiêu bản tạm + chữ cái A, B, C... Ví dụ T26-00001A.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'MaBlock'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Vị trí lấy mẫu. Giá trị mặc định khi tạo block là Chất bệnh phẩm.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'ViTriLayMau'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Nội dung mô tả đại thể riêng của block đang chọn ở listBlock.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'MoTaBlock'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Kích thước mô của block/cassette.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'KichThuoc'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số lượng mảnh mô của block/cassette.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'SoLuongManhMo'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số lượng block/cassette được đúc.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'SoLuongBlock'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Số lượng lam tạo ra từ block/cassette.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block', @level2type=N'COLUMN',@level2name=N'SoLuongLam'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'v4.14: Khi lưu/cập nhật mô tả đại thể, block được UPSERT theo MoTaDaiTheID + MaBlock hoặc ThuTu. Không còn xóa toàn bộ block rồi insert lại. Chỉ block không còn trong danh sách gửi lên mới được đánh IsDeleted=1.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_Block'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ghi nhận hình được chọn để in. Tối đa 2 hình: IN_DAI_THE_1, IN_DAI_THE_2. NULL nghĩa là không chọn in.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_HinhAnh', @level2type=N'COLUMN',@level2name=N'LoaiHinh'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Tên file hình đại thể, ví dụ DTB26-0000101.jpg hoặc DTT26-0000101.jpg.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_HinhAnh', @level2type=N'COLUMN',@level2name=N'TenFile'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Chỉ lưu tên file hình đại thể, không lưu full path. Code C# phải lấy Path.GetFileName(...) trước khi truyền vào insert/update. Đường dẫn đầy đủ được app ghép từ URLHINH_CONF + thư mục DT+số tiêu bản + tên file.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_HinhAnh', @level2type=N'COLUMN',@level2name=N'DuongDanFile'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'v4.14: Khi lưu/cập nhật mô tả đại thể, hình ảnh được UPSERT theo HinhAnhID hoặc số tiêu bản/tên file. Không delete/soft-delete khi Save/Update; xóa hình dùng procedure riêng.' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_TECH_MoTaDaiThe_HinhAnh'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'= null: tham số dùng chung, TiepNhan = Dùng cho tiếp nhận, ThuNgan = Dùng cho thu ngân, ....' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'utb_SYS_ThamSo', @level2type=N'COLUMN',@level2name=N'ChuongTrinh'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "GPB_KQBENHPAP"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 220
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 9
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_1'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'View_1'
GO

/****** PathoSoft v1.2.0 - HIS master-data synchronization ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GPB_HIS_UpsertBacSi]
    @MaBacSi VARCHAR(100),
    @HoTen NVARCHAR(500) = NULL,
    @MaKhoa VARCHAR(100) = NULL,
    @TenKhoa NVARCHAR(500) = NULL,
    @MaNhanVien VARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    IF EXISTS (SELECT 1 FROM dbo.utb_DM_BacSi_BV WHERE MaBSi = @MaBacSi)
    BEGIN
        UPDATE dbo.utb_DM_BacSi_BV
        SET TenBacSi = COALESCE(NULLIF(@HoTen, N''), TenBacSi),
            MaKhoa = @MaKhoa,
            TenKhoa = @TenKhoa,
            MaNhanVien = @MaNhanVien,
            TrangThaiHIS = @TrangThai,
            NgayDongBoHIS = GETDATE()
        WHERE MaBSi = @MaBacSi;
    END
    ELSE
    BEGIN
        INSERT dbo.utb_DM_BacSi_BV
            (MaBSi, TenBacSi, TinhTrang, MaKhoa, TenKhoa,
             MaNhanVien, TrangThaiHIS, NgayDongBoHIS)
        VALUES
            (@MaBacSi, ISNULL(@HoTen, N''), 0, @MaKhoa, @TenKhoa,
             @MaNhanVien, @TrangThai, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE PROCEDURE [dbo].[usp_GPB_HIS_UpsertKhoaPhong]
    @MaKhoaPhong VARCHAR(100),
    @TenKhoaPhong NVARCHAR(500) = NULL,
    @MaKhoaCha VARCHAR(100) = NULL,
    @Loai NVARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @NgayCapNhat DATETIME = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DVGUIMAU WHERE MaDonVi = @MaKhoaPhong)
    BEGIN
        UPDATE dbo.GPB_DVGUIMAU
        SET TenDonVi = COALESCE(NULLIF(@TenKhoaPhong, N''), TenDonVi),
            LoaiDV = 102,
            IDDoiTac = 100,
            MaKhoaCha = @MaKhoaCha,
            LoaiHIS = @Loai,
            TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE()
        WHERE MaDonVi = @MaKhoaPhong;
    END
    ELSE
    BEGIN
        INSERT dbo.GPB_DVGUIMAU
            (MaDonVi, TenDonVi, LoaiDV, NgungSD, IDDoiTac,
             MaKhoaCha, LoaiHIS, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaKhoaPhong, ISNULL(@TenKhoaPhong, N''), 102, 0, 100,
             @MaKhoaCha, @Loai, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END
END
GO

CREATE PROCEDURE [dbo].[usp_GPB_HIS_UpsertDichVu]
    @MaDichVu VARCHAR(100),
    @TenDichVu NVARCHAR(1000) = NULL,
    @MaNhomDichVu VARCHAR(100) = NULL,
    @TenNhomDichVu NVARCHAR(500) = NULL,
    @DonViTinh NVARCHAR(100) = NULL,
    @TrangThai INT = NULL,
    @NgayCapNhat DATETIME = NULL,
    @WasInserted BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @WasInserted = 0;

    DECLARE @IDLoaiDVu INT = TRY_CONVERT(INT, @MaNhomDichVu);
    IF @IDLoaiDVu IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.GPB_LOAI WHERE IDLoai = @IDLoaiDVu)
        SET @IDLoaiDVu = NULL;

    IF EXISTS (SELECT 1 FROM dbo.GPB_DICHVU WHERE DVuCode = @MaDichVu)
    BEGIN
        UPDATE dbo.GPB_DICHVU
        SET TenDVu = COALESCE(NULLIF(@TenDichVu, N''), TenDVu),
            IDLoaiDVu = COALESCE(IDLoaiDVu, @IDLoaiDVu),
            MaNhomDichVu = @MaNhomDichVu,
            TenNhomDichVu = @TenNhomDichVu,
            DonViTinh = @DonViTinh,
            TrangThaiHIS = @TrangThai,
            NgayCapNhatHIS = @NgayCapNhat,
            NgayDongBoHIS = GETDATE()
        WHERE DVuCode = @MaDichVu;
    END
    ELSE
    BEGIN
        INSERT dbo.GPB_DICHVU
            (DVuCode, TenDVu, DonGia, Xoa, IDDDCoDinh, IDLoaiDVu,
             CDate, TenDV_Short, MaNhomDichVu, TenNhomDichVu,
             DonViTinh, TrangThaiHIS, NgayCapNhatHIS, NgayDongBoHIS)
        VALUES
            (@MaDichVu, ISNULL(@TenDichVu, N''), 0, 0, NULL, @IDLoaiDVu,
             GETDATE(), @TenDichVu, @MaNhomDichVu, @TenNhomDichVu,
             @DonViTinh, @TrangThai, @NgayCapNhat, GETDATE());
        SET @WasInserted = 1;
    END

    SELECT @IDLoaiDVu = IDLoaiDVu
    FROM dbo.GPB_DICHVU
    WHERE DVuCode = @MaDichVu;

    IF @IDLoaiDVu IS NOT NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.GPB_PHANLOAIDVU WHERE dvucode = @MaDichVu)
            UPDATE dbo.GPB_PHANLOAIDVU
            SET IDLoai = @IDLoaiDVu
            WHERE dvucode = @MaDichVu;
        ELSE
            INSERT dbo.GPB_PHANLOAIDVU (dvucode, IDLoai, TrangThai)
            VALUES (@MaDichVu, @IDLoaiDVu, 0);
    END

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.GPB_BangGiaDVu
        WHERE DVuCode = @MaDichVu AND IDDoiTac = 100
    )
    BEGIN
        INSERT dbo.GPB_BangGiaDVu
            (DVuCode, IDDoiTac, GiaDVu, BatDau, KetThuc, ApDung, GhiChu)
        VALUES
            (@MaDichVu, 100, 0, GETDATE(), NULL, 1,
             N'Tự động tạo khi đồng bộ danh mục HIS');
    END
END
GO
