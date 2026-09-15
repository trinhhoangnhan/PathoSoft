USE [GPB_PathoSoft]
GO
/****** Object:  Table [dbo].[GPB_BangGiaDVu]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_BENHPAP]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_BIENLAI_XETNGHIEM]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DICHVU]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_BACSI]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_CO_QUAN]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_MARKER]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_NHANVIEN]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_NHOM_CO_QUAN]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DM_PPNHUOM]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DSYEUCAUDVU]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_DVGUIMAU]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_KTV]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_LOAI]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_NHANVIENBANHANG]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_NHOMBENH]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PHANLOAIDVU]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_Action]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_Category]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_Function]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_FunctionAction]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_Group]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_Page]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_User]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_UserActionPermission]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_PQ_UserFunctionPermission]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_Setting_SONGAYTRAKQ_LAME]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_SOMAX]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_SYS_DOITAC]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[GPB_VIETTAT]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[utb_DM_BacSi_BV]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[utb_DM_GPB_DungDichCD]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[utb_DM_PPMo]    Script Date: 08/25/2026 08:02:53 AM ******/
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
/****** Object:  Table [dbo].[utb_SYS_ThamSo]    Script Date: 08/25/2026 08:02:53 AM ******/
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
ALTER TABLE [dbo].[GPB_KTV] ADD  CONSTRAINT [DF_GPB_KTV_stop]  DEFAULT ((0)) FOR [stop]
GO
ALTER TABLE [dbo].[GPB_LOAI] ADD  CONSTRAINT [DF_GPB_LOAI_TrangThai]  DEFAULT ((0)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GPB_NHANVIENBANHANG] ADD  DEFAULT (getdate()) FOR [NGAY_TAO]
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
ALTER TABLE [dbo].[GPB_DM_CO_QUAN]  WITH CHECK ADD  CONSTRAINT [FK_CO_QUAN_NHOM] FOREIGN KEY([IDNhomCoQuan])
REFERENCES [dbo].[GPB_DM_NHOM_CO_QUAN] ([IDNhomCoQuan])
GO
ALTER TABLE [dbo].[GPB_DM_CO_QUAN] CHECK CONSTRAINT [FK_CO_QUAN_NHOM]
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
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0: không dùng, 1: dùng, ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_BangGiaDVu', @level2type=N'COLUMN',@level2name=N'ApDung'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'100: ĐV gửi mẫu, 101: Đv chỉ định' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_DVGUIMAU', @level2type=N'COLUMN',@level2name=N'MaDonVi'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1: nội viện; 2: không thuộc BV' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GPB_DVGUIMAU', @level2type=N'COLUMN',@level2name=N'LoaiDV'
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
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'= null: tham số dùng chung, TiepNhan = Dùng cho tiếp nhận, ThuNgan = Dùng cho thu ngân, ....' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'utb_SYS_ThamSo', @level2type=N'COLUMN',@level2name=N'ChuongTrinh'
GO
