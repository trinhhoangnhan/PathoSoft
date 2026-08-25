-- Tạo bảng danh mục hàng hóa
CREATE TABLE GPB_HCDM_HANGHOA (
    MaHangHoa NVARCHAR(50) PRIMARY KEY,
    TenHangHoa NVARCHAR(255) NOT NULL, -- Tên hàng hóa
    TenKhac NVARCHAR(255), -- Tên khác của hàng hóa
    MaDonViTinh NVARCHAR(50) NOT NULL, -- Đơn vị tính cấp 1
    MaDonViTinhNhoNhat NVARCHAR(50), -- Đơn vị tính nhỏ nhất
    PhanLoaiHangHoa INT NOT NULL, -- Phân loại: 1-Hóa chất, 2-Vật tư y tế, 3-Vật tư tiêu hao, 4- Văn phòng phẩm, 5- Khác
    MaNhaSanXuat NVARCHAR(50), -- Nhà sản xuất
    MaNhaCungCap NVARCHAR(50), -- Nhà cung cấp
    ViTriLuuKho NVARCHAR(100), -- Vị trí lưu kho
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Đang sử dụng, 1: Ngừng sử dụng
    MoTa NVARCHAR(500), -- Mô tả hàng hóa
    CONSTRAINT FK_HangHoa_DonViTinh FOREIGN KEY (MaDonViTinh) REFERENCES GPB_HCDM_DONVITINH(MaDonViTinh),
    CONSTRAINT FK_HangHoa_DonViTinhNhoNhat FOREIGN KEY (MaDonViTinhNhoNhat) REFERENCES GPB_HCDM_DONVITINH(MaDonViTinh),
    CONSTRAINT FK_HangHoa_NhaSanXuat FOREIGN KEY (MaNhaSanXuat) REFERENCES GPB_HCDM_NHASANXUAT(MaNhaSanXuat),
    CONSTRAINT FK_HangHoa_NhaCungCap FOREIGN KEY (MaNhaCungCap) REFERENCES GPB_HCDM_NHACUNGCAP(MaNhaCungCap),
    CONSTRAINT CHK_PhanLoaiHangHoa CHECK (PhanLoaiHangHoa IN (1, 2, 3, 4, 5)),
    CONSTRAINT CHK_TrangThai_HangHoa CHECK (TrangThai IN (0, 1))
);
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

ALTER TABLE [dbo].[GPB_HCDM_PHANLOAI] ADD  DEFAULT ((1)) FOR [TrangThai]
-- Tạo bảng danh mục đơn vị tính
CREATE TABLE GPB_HCDM_DONVITINH (
    MaDonViTinh NVARCHAR(50) PRIMARY KEY,
    TenDonViTinh NVARCHAR(100) NOT NULL, -- Tên đơn vị tính
    CapDonViTinh INT NOT NULL, -- 1: Cấp 1, 2: Cấp nhỏ nhất
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Đang sử dụng, 1: Ngừng sử dụng
    MoTa NVARCHAR(255), -- Mô tả đơn vị tính
    CONSTRAINT CHK_CapDonViTinh CHECK (CapDonViTinh IN (1, 2)),
    CONSTRAINT CHK_TrangThai_DonViTinh CHECK (TrangThai IN (0, 1))
);
GO

-- Tạo bảng quy đổi đơn vị tính
CREATE TABLE GPB_HCDM_DONVITINH_QUYDOI (
    MaDonViTinhGoc NVARCHAR(50),
    MaDonViTinh NVARCHAR(50),
    TyLeQuyDoi DECIMAL(18, 4) NOT NULL, -- Tỷ lệ quy đổi (ví dụ: 1 thùng = 24 chai)
    MoTa NVARCHAR(255), -- Mô tả quy đổi
    PRIMARY KEY (MaDonViTinhGoc, MaDonViTinh),
    CONSTRAINT FK_QuyDoi_DonViTinhGoc FOREIGN KEY (MaDonViTinhGoc) REFERENCES GPB_HCDM_DONVITINH(MaDonViTinh),
    CONSTRAINT FK_QuyDoi_DonViTinh FOREIGN KEY (MaDonViTinh) REFERENCES GPB_HCDM_DONVITINH(MaDonViTinh)
);
GO

-- Tạo bảng danh mục nhà cung cấp
CREATE TABLE GPB_HCDM_NHACUNGCAP (
    MaNhaCungCap NVARCHAR(50) PRIMARY KEY,
    TenNhaCungCap NVARCHAR(255) NOT NULL, -- Tên nhà cung cấp
    DiaChi NVARCHAR(500), -- Địa chỉ
    SoDienThoai NVARCHAR(20), -- Số điện thoại
    Email NVARCHAR(100), -- Email
    MaSoThue NVARCHAR(50), -- Mã số thuế (không bắt buộc)
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Đang sử dụng, 1: Ngừng sử dụng
    CONSTRAINT CHK_TrangThai_NhaCungCap CHECK (TrangThai IN (0, 1))
);
GO

-- Tạo bảng danh mục nhà sản xuất
CREATE TABLE GPB_HCDM_NHASANXUAT (
    MaNhaSanXuat NVARCHAR(50) PRIMARY KEY,
    TenNhaSanXuat NVARCHAR(255) NOT NULL, -- Tên nhà sản xuất
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Đang sử dụng, 1: Ngừng sử dụng
    CONSTRAINT CHK_TrangThai_NhaSanXuat CHECK (TrangThai IN (0, 1))
);
GO

-- Tạo bảng danh mục phương thức thanh toán
CREATE TABLE GPB_HCDM_PHUONGTHUCTT (
    MaPhuongThucTT NVARCHAR(50) PRIMARY KEY,
    TenPhuongThucTT NVARCHAR(100) NOT NULL, -- Tên phương thức (ví dụ: Chuyển khoản, Tiền mặt)
    NganHang NVARCHAR(255), -- Thông tin ngân hàng (nếu có)
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Đang sử dụng, 1: Ngừng sử dụng
    CONSTRAINT CHK_TrangThai_PhuongThucTT CHECK (TrangThai IN (0, 1))
);
GO

-- Tạo bảng phiếu đề xuất mua hàng
CREATE TABLE GPB_HC_PHIEUDEXUAT (
    MaPhieuDeXuat NVARCHAR(50) PRIMARY KEY,
    NguoiDeXuat NVARCHAR(50) NOT NULL, -- Người đề xuất
    ThoiGianDeXuat DATE NOT NULL, -- Thời gian đề xuất
    ThoiGianNhanHang DATE, -- Thời gian nhận hàng mong muốn
    NguoiDuyet NVARCHAR(50), -- Người duyệt
    ThoiGianDuyet DATE, -- Thời gian duyệt
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Chuyển duyệt, 2: Đã duyệt, 3: Đã đặt hàng, 4: Đã mua hàng
    MoTa NVARCHAR(500), -- Mô tả
    GhiChu NVARCHAR(500), -- Ghi chú
    Cdate DATETIME NOT NULL DEFAULT(GETDATE()), -- Thời gian insert
    Chost NVARCHAR(100) NOT NULL DEFAULT(HOST_NAME()), -- Hostname khi insert
    CONSTRAINT CHK_TrangThai_PhieuDeXuat CHECK (TrangThai IN (0, 1, 2, 3, 4))
);
GO

-- Tạo bảng chi tiết phiếu đề xuất mua hàng
CREATE TABLE GPB_HC_PHIEUDEXUAT_CT (
    MaPhieuDeXuat NVARCHAR(50),
    MaHangHoa NVARCHAR(50),
    SoLuong DECIMAL(18, 4) NOT NULL, -- Số lượng đề xuất (theo đơn vị tính cấp 1)
    PRIMARY KEY (MaPhieuDeXuat, MaHangHoa),
    CONSTRAINT FK_PhieuDeXuatCT_PhieuDeXuat FOREIGN KEY (MaPhieuDeXuat) REFERENCES GPB_HC_PHIEUDEXUAT(MaPhieuDeXuat),
    CONSTRAINT FK_PhieuDeXuatCT_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa)
);
GO

-- Tạo bảng đơn đặt hàng
CREATE TABLE GPB_HC_DONDATHANG (
    MaDonDatHang NVARCHAR(50) PRIMARY KEY,
    MaNhaCungCap NVARCHAR(50) NOT NULL, -- Nhà cung cấp
    NgayDatHang DATE NOT NULL, -- Ngày đặt hàng
    NgayGiaoHangDuKien DATE, -- Ngày giao hàng dự kiến
    NguoiTao NVARCHAR(50) NOT NULL, -- Người tạo
    NguoiDuyet NVARCHAR(50), -- Người duyệt
    NgayDuyet DATE, -- Ngày duyệt
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Chuyển duyệt, 2: Đã duyệt, 3: Đang nhập hàng, 4: Đã nhập hàng, 5: Nhập đủ hàng
    TrangThaiThanhToan INT NOT NULL DEFAULT 0, -- 0: Chưa thanh toán, 1: Thanh toán 1 phần, 2: Hoàn tất
    CONSTRAINT FK_DonDatHang_NhaCungCap FOREIGN KEY (MaNhaCungCap) REFERENCES GPB_HCDM_NHACUNGCAP(MaNhaCungCap),
    CONSTRAINT CHK_TrangThai_DonDatHang CHECK (TrangThai IN (0, 1, 2, 3, 4, 5)),
    CONSTRAINT CHK_TrangThaiThanhToan CHECK (TrangThaiThanhToan IN (0, 1, 2))
);
GO

-- Tạo bảng chi tiết đơn đặt hàng
CREATE TABLE GPB_HC_DONDATHANG_CT (
    MaDonDatHang NVARCHAR(50),
    MaHangHoa NVARCHAR(50),
    MaPhieuDeXuat NVARCHAR(50), -- Liên kết đến phiếu đề xuất
    SoLuong DECIMAL(18, 4) NOT NULL, -- Số lượng đặt
    DonGia DECIMAL(18, 2) NOT NULL, -- Đơn giá
    ThanhTien DECIMAL(18, 2) NOT NULL, -- Thành tiền
    TienThanhToan DECIMAL(18, 2) DEFAULT 0, -- Tiền đã thanh toán
    PRIMARY KEY (MaDonDatHang, MaHangHoa),
    CONSTRAINT FK_DonDatHangCT_DonDatHang FOREIGN KEY (MaDonDatHang) REFERENCES GPB_HC_DONDATHANG(MaDonDatHang),
    CONSTRAINT FK_DonDatHangCT_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa),
    CONSTRAINT FK_DonDatHangCT_PhieuDeXuat FOREIGN KEY (MaPhieuDeXuat) REFERENCES GPB_HC_PHIEUDEXUAT(MaPhieuDeXuat)
);
GO

-- Tạo bảng phiếu nhập kho
CREATE TABLE GPB_HC_PHIEUNHAPKHO (
    MaPhieuNhapKho NVARCHAR(50) PRIMARY KEY,
    MaDonDatHang NVARCHAR(50) NOT NULL, -- Liên kết đến đơn đặt hàng
    NguoiTao NVARCHAR(50) NOT NULL, -- Người tạo
    NgayTao DATE NOT NULL, -- Ngày tạo
    GhiChu NVARCHAR(500), -- Ghi chú
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Đang nhập, 2: Đã xác nhận
    CONSTRAINT FK_PhieuNhapKho_DonDatHang FOREIGN KEY (MaDonDatHang) REFERENCES GPB_HC_DONDATHANG(MaDonDatHang),
    CONSTRAINT CHK_TrangThai_PhieuNhapKho CHECK (TrangThai IN (0, 1, 2))
);
GO

-- Tạo bảng chi tiết phiếu nhập kho
CREATE TABLE GPB_HC_PHIEUNHAPKHO_CT (
    MaPhieuNhapKho NVARCHAR(50),
    MaHangHoa NVARCHAR(50),
    SoLuongNhap DECIMAL(18, 4) NOT NULL, -- Số lượng nhập
    LoHang NVARCHAR(50), -- Số lô
    NgayHetHan DATE, -- Ngày hết hạn
    DonGiaTruocThue DECIMAL(18, 2) NOT NULL, -- Đơn giá trước thuế
    ThueSuat DECIMAL(5, 2), -- Thuế suất (%)
    TienThue DECIMAL(18, 2), -- Tiền thuế
    ThanhTienTruocThue DECIMAL(18, 2), -- Thành tiền trước thuế
    ThanhTienSauThue DECIMAL(18, 2), -- Thành tiền sau thuế
    PRIMARY KEY (MaPhieuNhapKho, MaHangHoa),
    CONSTRAINT FK_PhieuNhapKhoCT_PhieuNhapKho FOREIGN KEY (MaPhieuNhapKho) REFERENCES GPB_HC_PHIEUNHAPKHO(MaPhieuNhapKho),
    CONSTRAINT FK_PhieuNhapKhoCT_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa)
);
GO

-- Tạo bảng phiếu xuất kho
CREATE TABLE GPB_HC_PHIEUXUATKHO (
    MaPhieuXuatKho NVARCHAR(50) PRIMARY KEY,
    NguoiTao NVARCHAR(50) NOT NULL, -- Người tạo
    NgayTao DATE NOT NULL, -- Ngày tạo
    LyDoXuatKho NVARCHAR(100) NOT NULL, -- Lý do xuất kho
    GhiChu NVARCHAR(500), -- Ghi chú
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Đã xác nhận
    CONSTRAINT CHK_TrangThai_PhieuXuatKho CHECK (TrangThai IN (0, 1))
);
GO

-- Tạo bảng chi tiết phiếu xuất kho
CREATE TABLE GPB_HC_PHIEUXUATKHO_CT (
    MaPhieuXuatKho NVARCHAR(50),
    MaHangHoa NVARCHAR(50),
    MaTonKho NVARCHAR(50), -- Liên kết đến lô tồn kho
    SoLuongXuat DECIMAL(18, 4) NOT NULL, -- Số lượng xuất
    PRIMARY KEY (MaPhieuXuatKho, MaHangHoa, MaTonKho),
    CONSTRAINT FK_PhieuXuatKhoCT_PhieuXuatKho FOREIGN KEY (MaPhieuXuatKho) REFERENCES GPB_HC_PHIEUXUATKHO(MaPhieuXuatKho),
    CONSTRAINT FK_PhieuXuatKhoCT_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa),
    CONSTRAINT FK_PhieuXuatKhoCT_TonKho FOREIGN KEY (MaTonKho) REFERENCES GPB_HC_TONKHO(MaTonKho)
);
GO

-- Tạo bảng đề xuất thanh toán
CREATE TABLE GPB_HC_DEXUATTT (
    MaDeXuatTT NVARCHAR(50) PRIMARY KEY,
    MaDonDatHang NVARCHAR(50) NOT NULL, -- Liên kết đến đơn đặt hàng
    NguoiDeXuat NVARCHAR(50) NOT NULL, -- Người đề xuất
    NgayDeXuat DATE NOT NULL, -- Ngày đề xuất
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Chuyển duyệt, 2: Chấp thuận, 3: Từ chối
    KetQua NVARCHAR(255) DEFAULT N'Chấp nhận thanh toán', -- Kết quả (lý do từ chối)
    CONSTRAINT FK_DeXuatTT_DonDatHang FOREIGN KEY (MaDonDatHang) REFERENCES GPB_HC_DONDATHANG(MaDonDatHang),
    CONSTRAINT CHK_TrangThai_DeXuatTT CHECK (TrangThai IN (0, 1, 2, 3))
);
GO

-- Tạo bảng chi tiết đề xuất thanh toán
CREATE TABLE GPB_HC_DEXUATTT_CT (
    MaDeXuatTT NVARCHAR(50),
    MaHangHoa NVARCHAR(50),
    SoTienDeXuat DECIMAL(18, 2) NOT NULL, -- Số tiền đề xuất thanh toán
    PRIMARY KEY (MaDeXuatTT, MaHangHoa),
    CONSTRAINT FK_DeXuatTTCT_DeXuatTT FOREIGN KEY (MaDeXuatTT) REFERENCES GPB_HC_DEXUATTT(MaDeXuatTT),
    CONSTRAINT FK_DeXuatTTCT_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa)
);
GO

-- Tạo bảng book toán thanh toán
CREATE TABLE GPB_HC_BOOK_THANHTOAN (
    MaBookThanhToan NVARCHAR(50) PRIMARY KEY,
    MaDeXuatTT NVARCHAR(50) NOT NULL, -- Liên kết đến đề xuất thanh toán
    MaPhuongThucTT NVARCHAR(50) NOT NULL, -- Phương thức thanh toán
    NgayThanhToan DATE NOT NULL, -- Ngày thanh toán
    NguoiThanhToan NVARCHAR(50) NOT NULL, -- Người thanh toán
    SoTienThanhToan DECIMAL(18, 2) NOT NULL, -- Số tiền thanh toán
    TyLeThanhToan DECIMAL(5, 2), -- Tỷ lệ thanh toán (%)
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Khởi tạo, 1: Trình ký, 2: Hoàn tất, 9: Bị từ chối
    DaNhanHoaDonVAT BIT NOT NULL DEFAULT 0, -- Đã nhận hóa đơn VAT
    CONSTRAINT FK_BookThanhToan_DeXuatTT FOREIGN KEY (MaDeXuatTT) REFERENCES GPB_HC_DEXUATTT(MaDeXuatTT),
    CONSTRAINT FK_BookThanhToan_PhuongThucTT FOREIGN KEY (MaPhuongThucTT) REFERENCES GPB_HCDM_PHUONGTHUCTT(MaPhuongThucTT),
    CONSTRAINT CHK_TrangThai_BookThanhToan CHECK (TrangThai IN (0, 1, 2, 9))
);
GO

-- Tạo bảng hóa đơn VAT
CREATE TABLE GPB_HC_HOADONVAT (
    MaHoaDonVAT NVARCHAR(50) PRIMARY KEY,
    MaDonDatHang NVARCHAR(50) NOT NULL, -- Liên kết đến đơn đặt hàng
    SoHoaDon NVARCHAR(50) NOT NULL, -- Số hóa đơn
    NgayPhatHanh DATE NOT NULL, -- Ngày phát hành
    TongTien DECIMAL(18, 2) NOT NULL, -- Tổng tiền
    TrangThai INT NOT NULL DEFAULT 0, -- 0: Chưa nhận, 1: Đã kiểm tra, 2: Đã nhận
    FilePDF NVARCHAR(255), -- Đường dẫn file PDF
    CONSTRAINT FK_HoaDonVAT_DonDatHang FOREIGN KEY (MaDonDatHang) REFERENCES GPB_HC_DONDATHANG(MaDonDatHang),
    CONSTRAINT CHK_TrangThai_HoaDonVAT CHECK (TrangThai IN (0, 1, 2))
);
GO

-- Tạo bảng công nợ
CREATE TABLE GPB_HC_CONGNO (
    MaCongNo NVARCHAR(50) PRIMARY KEY,
    MaDonDatHang NVARCHAR(50) NOT NULL, -- Liên kết đến đơn đặt hàng
    MaHangHoa NVARCHAR(50) NOT NULL, -- Liên kết đến hàng hóa
    SoTienConNo DECIMAL(18, 2) NOT NULL, -- Số tiền công nợ
    TyLeThanhToan DECIMAL(5, 2), -- Tỷ lệ thanh toán (%)
    CONSTRAINT FK_CongNo_DonDatHang FOREIGN KEY (MaDonDatHang) REFERENCES GPB_HC_DONDATHANG(MaDonDatHang),
    CONSTRAINT FK_CongNo_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa)
);
GO

-- Tạo bảng tồn kho
CREATE TABLE GPB_HC_TONKHO (
    MaTonKho NVARCHAR(50) PRIMARY KEY,
    MaHangHoa NVARCHAR(50) NOT NULL, -- Liên kết đến hàng hóa
    MaPhieuNhapKho NVARCHAR(50) NOT NULL, -- Liên kết đến phiếu nhập kho
    LoHang NVARCHAR(50), -- Số lô
    NgayHetHan DATE, -- Ngày hết hạn
    SoLuongTon DECIMAL(18, 4) NOT NULL, -- Số lượng tồn
    DonGiaTruocThue DECIMAL(18, 2), -- Đơn giá trước thuế
    ThueSuat DECIMAL(5, 2), -- Thuế suất (%)
    TienThue DECIMAL(18, 2), -- Tiền thuế
    ThanhTienTruocThue DECIMAL(18, 2), -- Thành tiền trước thuế
    ThanhTienSauThue DECIMAL(18, 2), -- Thành tiền sau thuế
    SoLuongTonToiThieu DECIMAL(18, 4), -- Số lượng tồn tối thiểu
    CONSTRAINT FK_TonKho_HangHoa FOREIGN KEY (MaHangHoa) REFERENCES GPB_HCDM_HANGHOA(MaHangHoa),
    CONSTRAINT FK_TonKho_PhieuNhapKho FOREIGN KEY (MaPhieuNhapKho) REFERENCES GPB_HC_PHIEUNHAPKHO(MaPhieuNhapKho)
);
GO

-- Tạo bảng audit log
CREATE TABLE GPB_HC_AUDITLOG (
    MaAuditLog NVARCHAR(50) PRIMARY KEY,
    ThoiGianThucHien DATETIME NOT NULL, -- Thời gian thực hiện
    NguoiThucHien NVARCHAR(50) NOT NULL, -- Người thực hiện
    HanhDong NVARCHAR(100) NOT NULL, -- Hành động (Tạo, Sửa, Xóa, Xác nhận nhập/xuất kho)
    Bang NVARCHAR(100) NOT NULL, -- Bảng thực hiện hành động
    DuLieuTruoc NVARCHAR(MAX), -- Dữ liệu trước (JSON)
    DuLieuSau NVARCHAR(MAX), -- Dữ liệu sau (JSON)
    MoTa NVARCHAR(500) -- Mô tả hành động
);
GO

CREATE NONCLUSTERED INDEX IX_GPB_HC_PHIEUDEXUAT_MaPhieuDeXuat
ON GPB_HC_PHIEUDEXUAT(MaPhieuDeXuat);
GO