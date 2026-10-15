// File: BUS/HISIntegrationBUS.cs
// Version: v2026.10.10.9
// Updated: 2026-10-10
// Changes: Skip individual signature conversion/storage failures, continue every remaining doctor and sync doctors with a null failed-image path.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class HISIntegrationBUS
    {
        public static DataTable GetDanhSachChiDinh(
            DateTime tuNgay,
            DateTime denNgay,
            SqlConnection hisConnection,
            SqlConnection localConnection)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.");

            ValidateSeparatedConnections(hisConnection, localConnection);

            DataTable raw = HISIntegrationDAO.GetDanhSachChiDinh(
                tuNgay.Date,
                denNgay.Date.AddDays(1).AddTicks(-1),
                hisConnection);

            RequireColumns(raw, "HIS_GPB_GetDanhSachChiDinh",
                "IDChiDinh", "IDChiTietChiDinh", "MaDichVu", "TenDichVu",
                "MaBenhNhan", "Hoten", "NgaySinh", "NamSinh", "GioiTinh",
                "DiaChi", "DienThoai", "SoHoSo", "SoNhapVien", "MaKhoa",
                "TenKhoa", "MaPhong", "LoaiBenhNhan", "DoiTuong", "NgayChiDinh",
                "MaBacSiChiDinh", "TenBacSiChiDinh", "ChanDoan", "MaICD",
                "GhiChu", "BenhPham", "ViTriLayMau", "SoLuongMau",
                "DungDichCoDinh");

            Dictionary<string, DataRow> dichVuLocal = LoadDichVuLocal(localConnection);
            DataTable result = CreateDanhSachChiDinhTable();

            foreach (DataRow source in raw.Rows)
            {
                long idChiTiet = ToLong(GetValue(source, "IDChiTietChiDinh"));
                if (idChiTiet <= 0)
                    continue;

                string maDichVu = ToText(GetValue(source,
                    "MaDichVu", "DVuCode", "MaDV", "IDDichVu"));

                DataRow dichVu = null;
                if (!string.IsNullOrWhiteSpace(maDichVu))
                    dichVuLocal.TryGetValue(maDichVu, out dichVu);

                DateTime? ngaySinh = ToNullableDate(GetValue(source, "NgaySinh", "BirthDate"));
                string namSinh = ToText(GetValue(source, "NamSinh", "BirthYear"));
                if (string.IsNullOrWhiteSpace(namSinh) && ngaySinh.HasValue)
                    namSinh = ngaySinh.Value.Year.ToString();

                string tuoi = ToText(GetValue(source, "Tuoi", "Age"));
                if (string.IsNullOrWhiteSpace(tuoi))
                {
                    int birthYear;
                    if (int.TryParse(namSinh, out birthYear) && birthYear > 0)
                        tuoi = Math.Max(0, DateTime.Today.Year - birthYear).ToString();
                }

                DateTime? ngayLayMau = ToNullableDate(GetValue(source,
                    "NgayLayMau", "ThoiGianLayMau", "NgayGioLayMau"));
                DateTime? ngayChiDinh = ToNullableDate(GetValue(source,
                    "NgayChiDinh", "ThoiGianChiDinh"));
                DateTime ngayNhan = DateTime.Now;

                string maKhoa = ToText(GetValue(source,
                    "MaKhoaPhong", "MaKhoaChiDinh", "MaDonViChiDinh",
                    "MaKhoa", "IDDViGuiMau"));
                string tenKhoa = ToText(GetValue(source,
                    "TenKhoaPhong", "TenKhoaChiDinh", "TenDonViChiDinh", "TenKhoa"));
                string tenDichVu = FirstNonEmpty(
                    ToText(GetValue(source, "TenDichVu", "TenDVu")),
                    GetLocalText(dichVu, "TenDVu"));
                string gioiTinh = ToGenderText(GetValue(source, "GioiTinh", "Gioi", "Sex"));
                string benhPham = ToText(GetValue(source,
                    "BenhPham", "TenBenhPham", "ChatBenhPham", "ChatBP", "MoTaBenhPham"));
                string viTriLayMau = ToText(GetValue(source, "ViTriLayMau"));
                string dungDichCoDinh = ToText(GetValue(source, "DungDichCoDinh"));

                DataRow target = result.NewRow();
                target["IDChiDinh"] = ToLong(GetValue(source, "IDChiDinh"));
                target["IDChiTietChiDinh"] = idChiTiet;
                target["CodeBenhPhamHIS"] = ToText(GetValue(source,
                    "CodeBenhPham", "MaBenhPham", "MaBenhPhamHIS"));
                target["IDYeuCau"] = 0;
                // Mapping sheet: MaBenhNhan -> sohs, SoHoSo -> sobn.
                target["sohs"] = ToText(GetValue(source,
                    "MaBenhNhan", "SoHS", "MaHoSo", "SoPhieu", "MaPhieu"));
                target["sobn"] = ToText(GetValue(source,
                    "SoHoSo", "SoBN", "MaNguoiBenh", "SoBenhNhan"));
                target["SoNhapVien"] = ToText(GetValue(source,
                    "SoNhapVien", "MaVaoVien", "MaTiepNhan"));
                target["dvucode"] = maDichVu;
                target["TenDVu"] = tenDichVu;
                target["TenDV_Short"] = tenDichVu;
                target["hoten"] = ToText(GetValue(source,
                    "HoTen", "HoTenBenhNhan", "TenBenhNhan", "TenNguoiBenh"));
                target["namsinh"] = namSinh;
                target["tuoi"] = tuoi;
                target["Nghe"] = string.Empty;
                target["SlgLo"] = 1;
                target["IDMoTang"] = ToInt(GetValue(source, "IDMoTang", "MaMoTang"));
                target["gioi"] = ToGender(GetValue(source, "GioiTinh", "Gioi", "Sex"));
                target["gioitinh"] = gioiTinh;
                target["SoluongBP"] = PositiveOrDefault(
                    ToInt(GetValue(source, "SoLuongBenhPham", "SoluongBP", "SoLuongMau", "SoLuong")), 1);
                target["diachi"] = ToText(GetValue(source, "DiaChi", "Address"));
                target["chatbp"] = benhPham;
                target["para"] = "0";
                target["IDDoiTac"] = 100;
                SetNullableDate(target, "ngaylaymau", ngayChiDinh ?? ngayLayMau);
                target["ngaynhan"] = ngayNhan;
                target["DienThoai"] = ToText(GetValue(source,
                    "DienThoai", "SoDienThoai", "Phone"));
                target["IDDViGuiMau"] = maKhoa;
                target["ptvid"] = ToText(GetValue(source,
                    "MaBacSiChiDinh", "MaBacSi", "IDBacSiChiDinh", "MaNhanVien"));
                target["TenBacSiChiDinh"] = ToText(GetValue(source,
                    "TenBacSiChiDinh", "HoTenBacSi", "TenBacSi", "BacSiChiDinh"));
                target["IDdungdichcd"] = PositiveOrDefault(
                    ToInt(dungDichCoDinh), ToInt(GetLocalValue(dichVu, "IDDDCoDinh")));
                target["SoTieuBan"] = string.Empty;
                target["madonvi"] = maKhoa;
                target["tendonvi"] = tenKhoa;
                target["chandoan"] = ToText(GetValue(source,
                    "ChanDoan", "ChanDoanLamSang", "ChuanDoan"));
                target["LoaiBN"] = ToLoaiBenhNhan(GetValue(source, "LoaiBenhNhan"));
                target["LoaiBenhNhanHIS"] = ToText(GetValue(source, "LoaiBenhNhan"));
                target["DoiTuongHIS"] = ToText(GetValue(source, "DoiTuong"));
                target["MaPhongHIS"] = ToText(GetValue(source, "MaPhong"));
                target["MaICDHIS"] = ToText(GetValue(source, "MaICD"));
                target["GhiChuHIS"] = ToText(GetValue(source, "GhiChu"));
                target["BenhPhamHIS"] = benhPham;
                target["ViTriLayMauHIS"] = viTriLayMau;
                target["DungDichCoDinhHIS"] = dungDichCoDinh;
                SetNullableDate(target, "NgaySinhHIS", ngaySinh);
                SetNullableDate(target, "NgayChiDinhHIS", ngayChiDinh);
                target["ppmoid"] = PositiveOrDefault(ToInt(GetValue(source, "PPMo", "IDPPMo")), 1);
                target["SlgMau"] = PositiveOrDefault(
                    ToInt(GetValue(source, "SoLuongMau", "SoLuong", "SoluongBP")), 1);
                target["DonGia"] = 0;
                target["IDNhanVienSale"] = 0;
                target["TyleCK"] = 0;
                target["DienGiaiPPMo"] = string.Empty;
                target["IDMarker"] = dungDichCoDinh;
                target["IDLoaiDVu"] = ToInt(GetLocalValue(dichVu, "IDLoaiDVu"));
                target["IDLoai"] = ToInt(GetLocalValue(dichVu, "IDLoaiDVu"));
                target["bKetQua1"] = false;
                target["bKetQua2"] = false;
                target["SoXanh"] = 0;
                target["idbscd"] = ToText(GetValue(source, "MaBacSiChiDinh"));
                target["sotien"] = 0;
                target["KQ"] = string.Empty;
                target["LanMo"] = 1;
                target["ngaytao"] = string.Empty;
                SetNullableDate(target, "NgayTraKQ", null);
                SetNullableDate(target, "NgayChiDInh", ngayChiDinh);
                target["DoiTuong"] = 1;
                target["TenDoiTac"] = string.Empty;
                target["ChonFile"] = 0;
                target["isScanedFile"] = 0;
                target["IDCoQuan"] = 0;
                result.Rows.Add(target);
            }

            return result;
        }

        public static void XacNhanDichVu(
            long idChiTietChiDinh,
            string nguoiXacNhan,
            SqlConnection hisConnection)
        {
            HISIntegrationDAO.XacNhanDichVu(
                RequireHisId(idChiTietChiDinh),
                DateTime.Now,
                RequirePositiveInt(nguoiXacNhan, "NguoiXacNhan"),
                hisConnection);
        }

        public static void HuyXacNhanDichVu(
            long idChiTietChiDinh,
            string nguoiHuy,
            SqlConnection hisConnection)
        {
            HISIntegrationDAO.HuyXacNhanDichVu(
                RequireHisId(idChiTietChiDinh),
                DateTime.Now,
                RequirePositiveInt(nguoiHuy, "NguoiHuyXacNhan"),
                hisConnection);
        }

        public static bool KiemTraThongTinXoaKetQuaHIS(
            string soTieuBan, int lanKetQua, SqlConnection localConnection,
            out long idChiTietChiDinh, out string maBacSiKetLuan)
        {
            idChiTietChiDinh = 0;
            maBacSiKetLuan = string.Empty;
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Chưa có số tiêu bản để xóa kết quả.");

            long? id = HISIntegrationDAO.GetIDChiTietChiDinh(soTieuBan, localConnection);
            if (!id.HasValue || id.Value <= 0)
                return false; // Hồ sơ tạo nội bộ không cần đồng bộ HIS.

            RequireHisId(id.Value);
            idChiTietChiDinh = id.Value;
            maBacSiKetLuan = HISIntegrationDAO.GetMaBacSiKetLuan(
                soTieuBan, lanKetQua, localConnection);
            RequirePositiveInt(maBacSiKetLuan, "MaBacSiKetLuan");
            return true;
        }

        public static void XoaKetQua(
            long idChiTietChiDinh, string maBacSiKetLuan,
            SqlConnection hisConnection)
        {
            HISIntegrationDAO.XoaKetQua(
                RequireHisId(idChiTietChiDinh), DateTime.Now,
                RequirePositiveInt(maBacSiKetLuan, "MaBacSiKetLuan"),
                hisConnection);
        }

        private static int RequireHisId(long idChiTietChiDinh)
        {
            if (idChiTietChiDinh <= 0 || idChiTietChiDinh > int.MaxValue)
                throw new ArgumentException("IDChiTietChiDinh không hợp lệ cho HIS (int).");
            return (int)idChiTietChiDinh;
        }

        private static int RequirePositiveInt(string value, string parameterName)
        {
            int parsed;
            if (!int.TryParse(value, out parsed) || parsed <= 0)
                throw new ArgumentException(parameterName + " phải là mã số nguyên dương theo HIS.");
            return parsed;
        }

        public static string GetSoTieuBanDaTiepNhan(
            long idChiTietChiDinh, SqlConnection localConnection)
        {
            return HISIntegrationDAO.GetSoTieuBanDaTiepNhan(idChiTietChiDinh, localConnection);
        }

        public static void HoanThanhKetQua(
            long idChiTietChiDinh,
            string maBacSiKetLuan,
            SqlConnection hisConnection)
        {
            HISIntegrationDAO.HoanThanhKetQua(
                RequireHisId(idChiTietChiDinh),
                DateTime.Now,
                RequirePositiveInt(maBacSiKetLuan, "MaBacSiKetLuan"),
                hisConnection);
        }

        public static long? GetIDChiTietChiDinh(
            string soTieuBan, SqlConnection localConnection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                return null;
            return HISIntegrationDAO.GetIDChiTietChiDinh(soTieuBan, localConnection);
        }

        public static void CapNhatURLPdfKySo(
            long idChiDinh,
            long idChiTietChiDinh,
            int nguoiTao,
            string fileSigned,
            string ghiChuHuy,
            bool trangThai,
            SqlConnection hisConnection)
        {
            if (idChiDinh <= 0 || idChiDinh > int.MaxValue)
                throw new ArgumentException("IDChiDinh không hợp lệ cho HIS (int).");
            if (string.IsNullOrWhiteSpace(fileSigned) || fileSigned.Length > 500)
                throw new ArgumentException("Đường dẫn PDF ký số không hợp lệ hoặc dài quá 500 ký tự.");
            if (nguoiTao <= 0)
                throw new ArgumentException("Không xác định được UserID người ký để cập nhật HIS.");
            if (ghiChuHuy != null && ghiChuHuy.Length > 1000)
                throw new ArgumentException("GhiChuHuy dài quá 1000 ký tự theo hợp đồng SP HIS.");
            HISIntegrationDAO.CapNhatURLPdfKySo((int)idChiDinh,
                RequireHisId(idChiTietChiDinh), nguoiTao, fileSigned,
                ghiChuHuy, trangThai, hisConnection);
        }

        public static void ValidateDigitalSignaturePublishConnection(SqlConnection hisConnection)
        {
            HISIntegrationDAO.ValidateDigitalSignaturePublishConnection(hisConnection);
        }

        public static HISSyncResultDTO DongBoBacSi(
            SqlConnection hisConnection, SqlConnection localConnection,
            Func<HISBacSiDTO, string> saveSignatureImage = null)
        {
            ValidateSeparatedConnections(hisConnection, localConnection);
            DataTable table = HISIntegrationDAO.GetDanhMuc(
                "HIS_GPB_GetDMBacSi", hisConnection);
            RequireColumn(table, "MaBacSi", "HIS_GPB_GetDMBacSi");
            RequireColumn(table, "TrangThai", "HIS_GPB_GetDMBacSi");
            RequireColumn(table, "NhanVien_HinhChuKy", "HIS_GPB_GetDMBacSi");
            List<HISBacSiDTO> items = new List<HISBacSiDTO>();

            foreach (DataRow row in table.Rows)
            {
                object trangThaiHIS = GetValue(row, "TrangThai");
                if (!IsDangSuDung(trangThaiHIS))
                    continue;

                items.Add(new HISBacSiDTO
                {
                    MaBacSi = ToText(GetValue(row, "MaBacSi")),
                    HoTen = ToText(GetValue(row, "HoTen", "TenBacSi")),
                    MaKhoa = ToText(GetValue(row, "MaKhoa")),
                    TenKhoa = ToText(GetValue(row, "TenKhoa")),
                    MaNhanVien = ToText(GetValue(row, "MaNhanVien")),
                    TrangThai = ToText(trangThaiHIS),
                    ChucDanh = ToText(GetValue(row, "ChucDanh")),
                    ChucVu = ToText(GetValue(row, "ChucVu")),
                    ChungChiHanhNghe = ToText(GetValue(row, "ChungChiHanhNghe")),
                    NhanVienHinhChuKyBase64 = ToSignatureBase64(GetValue(row, "NhanVien_HinhChuKy")),
                    TinhTrang = MapTrangThai(trangThaiHIS)
                });
            }

            // Mỗi ảnh xử lý độc lập. Ảnh lỗi không làm dừng danh sách bác sĩ cần đồng bộ.
            List<string> imageErrors = new List<string>();
            int imageSaved = 0;
            int imageMissing = 0;
            foreach (HISBacSiDTO item in items)
            {
                if (string.IsNullOrWhiteSpace(item.MaBacSi))
                    continue;
                if (string.IsNullOrWhiteSpace(item.NhanVienHinhChuKyBase64))
                {
                    imageMissing++;
                    continue;
                }
                try
                {
                    if (saveSignatureImage == null)
                        throw new InvalidOperationException("Chưa cấu hình thao tác lưu ảnh chữ ký bác sĩ HIS.");
                    item.NhanVienHinhChuKyPath = saveSignatureImage(item);
                    if (string.IsNullOrWhiteSpace(item.NhanVienHinhChuKyPath) ||
                        item.NhanVienHinhChuKyPath.Length > 1000)
                        throw new InvalidOperationException("Đường dẫn ảnh chữ ký phải có dữ liệu và tối đa 1000 ký tự.");
                    imageSaved++;
                }
                catch (Exception ex)
                {
                    // Bác sĩ vẫn được đồng bộ thông tin; không ghi đường dẫn ảnh lỗi vào DB.
                    item.NhanVienHinhChuKyPath = null;
                    imageErrors.Add("Bác sĩ mã " + item.MaBacSi + ": " + ex.Message);
                    continue;
                }
            }

            HISSyncResultDTO result = HISIntegrationDAO.DongBoBacSi(items, localConnection);
            result.DaXuLyHinhChuKy = true;
            result.HinhChuKyDaLuu = imageSaved;
            result.HinhChuKyKhongCo = imageMissing;
            result.LoiHinhChuKy.AddRange(imageErrors);
            return result;
        }

        private static string ToSignatureBase64(object value)
        {
            byte[] bytes = value as byte[];
            return bytes == null ? ToText(value) : Convert.ToBase64String(bytes);
        }

        public static OrderingDoctorSignatureDTO GetOrderingDoctorSignature(
            string soTieuBan, SqlConnection localConnection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan) || soTieuBan.Trim().Length > 20)
                throw new ArgumentException("Số tiêu bản không hợp lệ để lấy chữ ký bác sĩ chỉ định.");
            return HISIntegrationDAO.GetOrderingDoctorSignature(soTieuBan.Trim(), localConnection);
        }

        /// <summary>
        /// Thêm/cập nhật nhân viên nhận mẫu từ danh mục bác sĩ HIS đang sử dụng.
        /// Không xóa nhân viên đã được nhập thủ công tại PathoSoft.
        /// </summary>
        public static HISSyncResultDTO DongBoNhanVienTuBacSi(
            SqlConnection hisConnection, SqlConnection localConnection)
        {
            ValidateSeparatedConnections(hisConnection, localConnection);
            DataTable table = HISIntegrationDAO.GetDanhMuc(
                "HIS_GPB_GetDMBacSi", hisConnection);
            RequireColumn(table, "MaBacSi", "HIS_GPB_GetDMBacSi");
            RequireColumn(table, "TrangThai", "HIS_GPB_GetDMBacSi");

            List<HISBacSiDTO> items = new List<HISBacSiDTO>();
            foreach (DataRow row in table.Rows)
            {
                object trangThaiHIS = GetValue(row, "TrangThai");
                if (!IsDangSuDung(trangThaiHIS))
                    continue;

                items.Add(new HISBacSiDTO
                {
                    MaBacSi = ToText(GetValue(row, "MaBacSi")),
                    MaNhanVien = FirstNonEmpty(
                        ToText(GetValue(row, "MaNhanVien")),
                        ToText(GetValue(row, "MaBacSi"))),
                    HoTen = ToText(GetValue(row, "HoTen", "TenBacSi")),
                    TrangThai = ToText(trangThaiHIS)
                });
            }

            return HISIntegrationDAO.DongBoNhanVienTuBacSi(items, localConnection);
        }

        public static HISSyncResultDTO DongBoKhoaPhong(
            SqlConnection hisConnection, SqlConnection localConnection)
        {
            ValidateSeparatedConnections(hisConnection, localConnection);
            DataTable table = HISIntegrationDAO.GetDanhMuc(
                "HIS_GPB_GetDMKhoaPhong", hisConnection);
            RequireColumn(table, "MaKhoaPhong", "HIS_GPB_GetDMKhoaPhong");
            RequireColumn(table, "TrangThai", "HIS_GPB_GetDMKhoaPhong");
            List<HISKhoaPhongDTO> items = new List<HISKhoaPhongDTO>();

            foreach (DataRow row in table.Rows)
            {
                object trangThaiHIS = GetValue(row, "TrangThai");
                if (!IsDangSuDung(trangThaiHIS))
                    continue;

                items.Add(new HISKhoaPhongDTO
                {
                    MaKhoaPhong = ToText(GetValue(row, "MaKhoaPhong")),
                    TenKhoaPhong = ToText(GetValue(row, "TenKhoaPhong")),
                    MaKhoaCha = ToText(GetValue(row, "MaKhoaCha")),
                    Loai = ToText(GetValue(row, "Loai")),
                    TrangThai = ToText(trangThaiHIS),
                    NgayCapNhat = ToNullableDate(GetValue(row, "NgayCapNhat")),
                    TinhTrang = MapTrangThai(trangThaiHIS)
                });
            }

            return HISIntegrationDAO.DongBoKhoaPhong(items, localConnection);
        }

        public static HISSyncResultDTO DongBoDichVu(
            SqlConnection hisConnection, SqlConnection localConnection)
        {
            ValidateSeparatedConnections(hisConnection, localConnection);
            DataTable table = HISIntegrationDAO.GetDanhMuc(
                "HIS_GPB_GetDMDichVu", hisConnection);
            RequireColumn(table, "MaDichVu", "HIS_GPB_GetDMDichVu");
            RequireColumn(table, "TrangThai", "HIS_GPB_GetDMDichVu");
            List<HISDichVuDTO> items = new List<HISDichVuDTO>();

            foreach (DataRow row in table.Rows)
            {
                object trangThaiHIS = GetValue(row, "TrangThai");
                if (!IsDangSuDung(trangThaiHIS))
                    continue;

                items.Add(new HISDichVuDTO
                {
                    MaDichVu = ToText(GetValue(row, "MaDichVu")),
                    TenDichVu = ToText(GetValue(row, "TenDichVu")),
                    MaNhomDichVu = ToText(GetValue(row, "MaNhomDichVu")),
                    TenNhomDichVu = ToText(GetValue(row, "TenNhomDichVu")),
                    DonViTinh = ToText(GetValue(row, "DonViTinh")),
                    TrangThai = ToText(trangThaiHIS),
                    NgayCapNhat = ToNullableDate(GetValue(row, "NgayCapNhat")),
                    TinhTrang = MapTrangThai(trangThaiHIS)
                });
            }

            return HISIntegrationDAO.DongBoDichVu(items, localConnection);
        }

        private static void ValidateSeparatedConnections(
            SqlConnection hisConnection, SqlConnection localConnection)
        {
            if (hisConnection == null)
                throw new ArgumentNullException("hisConnection");
            if (localConnection == null)
                throw new ArgumentNullException("localConnection");
            if (ReferenceEquals(hisConnection, localConnection))
            {
                throw new InvalidOperationException(
                    "Kết nối HIS và GPB phải là hai đối tượng SqlConnection độc lập.");
            }
        }

        private static DataTable CreateDanhSachChiDinhTable()
        {
            DataTable table = new DataTable("HIS_GPB_DanhSachChiDinh");
            AddColumn<long>(table, "IDChiDinh");
            AddColumn<long>(table, "IDChiTietChiDinh");
            AddColumn<string>(table, "CodeBenhPhamHIS");
            AddColumn<int>(table, "IDYeuCau");
            AddColumn<string>(table, "sohs");
            AddColumn<string>(table, "sobn");
            AddColumn<string>(table, "SoNhapVien");
            AddColumn<string>(table, "dvucode");
            AddColumn<string>(table, "TenDVu");
            AddColumn<string>(table, "TenDV_Short");
            AddColumn<string>(table, "hoten");
            AddColumn<string>(table, "namsinh");
            AddColumn<string>(table, "tuoi");
            AddColumn<string>(table, "Nghe");
            AddColumn<int>(table, "SlgLo");
            AddColumn<int>(table, "IDMoTang");
            AddColumn<bool>(table, "gioi");
            AddColumn<string>(table, "gioitinh");
            AddColumn<int>(table, "SoluongBP");
            AddColumn<string>(table, "diachi");
            AddColumn<string>(table, "chatbp");
            AddColumn<string>(table, "para");
            AddColumn<int>(table, "IDDoiTac");
            AddColumn<DateTime>(table, "ngaylaymau");
            AddColumn<DateTime>(table, "ngaynhan");
            AddColumn<string>(table, "DienThoai");
            AddColumn<string>(table, "IDDViGuiMau");
            AddColumn<string>(table, "ptvid");
            AddColumn<string>(table, "TenBacSiChiDinh");
            AddColumn<int>(table, "IDdungdichcd");
            AddColumn<string>(table, "SoTieuBan");
            AddColumn<string>(table, "madonvi");
            AddColumn<string>(table, "tendonvi");
            AddColumn<string>(table, "chandoan");
            AddColumn<int>(table, "LoaiBN");
            AddColumn<string>(table, "LoaiBenhNhanHIS");
            AddColumn<string>(table, "DoiTuongHIS");
            AddColumn<string>(table, "MaPhongHIS");
            AddColumn<string>(table, "MaICDHIS");
            AddColumn<string>(table, "GhiChuHIS");
            AddColumn<string>(table, "BenhPhamHIS");
            AddColumn<string>(table, "ViTriLayMauHIS");
            AddColumn<string>(table, "DungDichCoDinhHIS");
            AddColumn<DateTime>(table, "NgaySinhHIS");
            AddColumn<DateTime>(table, "NgayChiDinhHIS");
            AddColumn<int>(table, "ppmoid");
            AddColumn<int>(table, "SlgMau");
            AddColumn<int>(table, "DonGia");
            AddColumn<int>(table, "IDNhanVienSale");
            AddColumn<int>(table, "TyleCK");
            AddColumn<string>(table, "DienGiaiPPMo");
            AddColumn<string>(table, "IDMarker");
            AddColumn<int>(table, "IDLoaiDVu");
            AddColumn<int>(table, "IDLoai");
            AddColumn<bool>(table, "bKetQua1");
            AddColumn<bool>(table, "bKetQua2");
            AddColumn<int>(table, "SoXanh");
            AddColumn<string>(table, "idbscd");
            AddColumn<int>(table, "sotien");
            AddColumn<string>(table, "KQ");
            AddColumn<int>(table, "LanMo");
            AddColumn<DateTime>(table, "NgGioCoDinh");
            AddColumn<string>(table, "ngaytao");
            AddColumn<DateTime>(table, "NgayTraKQ");
            AddColumn<DateTime>(table, "NgayChiDInh");
            AddColumn<int>(table, "DoiTuong");
            AddColumn<string>(table, "TenDoiTac");
            AddColumn<int>(table, "ChonFile");
            AddColumn<int>(table, "isScanedFile");
            AddColumn<int>(table, "IDCoQuan");
            return table;
        }

        private static Dictionary<string, DataRow> LoadDichVuLocal(SqlConnection connection)
        {
            Dictionary<string, DataRow> result =
                new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            DataTable table = HISIntegrationDAO.GetDichVuLocal(connection);
            foreach (DataRow row in table.Rows)
            {
                string code = ToText(row["DVuCode"]);
                if (!string.IsNullOrWhiteSpace(code))
                    result[code] = row;
            }
            return result;
        }

        private static void AddColumn<T>(DataTable table, string name)
        {
            DataColumn column = table.Columns.Add(name, typeof(T));
            column.AllowDBNull = true;
        }

        private static DataColumn FindColumn(DataTable table, params string[] names)
        {
            if (table == null) return null;
            foreach (DataColumn column in table.Columns)
                foreach (string name in names)
                    if (string.Equals(column.ColumnName, name, StringComparison.OrdinalIgnoreCase))
                        return column;
            return null;
        }

        private static void RequireColumn(DataTable table, string columnName, string action)
        {
            if (FindColumn(table, columnName) == null)
                throw new InvalidOperationException(
                    action + " không trả cột bắt buộc " + columnName + ".");
        }

        private static void RequireColumns(DataTable table, string action, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
                RequireColumn(table, columnName, action);
        }

        private static object GetValue(DataRow row, params string[] names)
        {
            if (row == null) return DBNull.Value;
            DataColumn column = FindColumn(row.Table, names);
            return column == null ? DBNull.Value : row[column];
        }

        private static object GetLocalValue(DataRow row, string name)
        {
            return row == null || !row.Table.Columns.Contains(name) ? DBNull.Value : row[name];
        }

        private static string GetLocalText(DataRow row, string name)
        {
            return ToText(GetLocalValue(row, name));
        }

        private static string FirstNonEmpty(string first, string second)
        {
            return !string.IsNullOrWhiteSpace(first) ? first : second;
        }

        private static string ToText(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            string text = Convert.ToString(value).Trim();
            return string.Equals(text, "NULL", StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : text;
        }

        private static bool IsDangSuDung(object value)
        {
            return string.Equals(
                ToText(value),
                "Đang sử dụng",
                StringComparison.OrdinalIgnoreCase);
        }

        private static int MapTrangThai(object value)
        {
            string trangThai = ToText(value);
            int numericValue;
            if (int.TryParse(trangThai, out numericValue))
                return numericValue == 0 ? 0 : 1;

            if (IsDangSuDung(value))
                return 0;
            if (string.Equals(trangThai, "Ngưng", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trangThai, "Ngừng", StringComparison.OrdinalIgnoreCase))
                return 1;

            return 1;
        }

        private static int ToLoaiBenhNhan(object value)
        {
            string text = ToText(value).ToLowerInvariant();
            if (text.Contains("nội trú")) return 2;
            if (text.Contains("miễn")) return 3;
            if (text.Contains("chương trình")) return 4;
            if (text.Contains("khám sức khỏe") || text.Contains("ksk")) return 5;
            return 1;
        }

        private static string CombineBenhPham(string benhPham, string viTriLayMau)
        {
            if (string.IsNullOrWhiteSpace(benhPham))
                return viTriLayMau;
            if (string.IsNullOrWhiteSpace(viTriLayMau) ||
                string.Equals(benhPham, viTriLayMau, StringComparison.OrdinalIgnoreCase))
                return benhPham;
            return benhPham + " - Vị trí lấy mẫu: " + viTriLayMau;
        }

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            int result;
            return int.TryParse(Convert.ToString(value), out result) ? result : 0;
        }

        private static long ToLong(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            long result;
            return long.TryParse(Convert.ToString(value), out result) ? result : 0;
        }

        private static DateTime? ToNullableDate(object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)))
                return null;
            DateTime result;
            return DateTime.TryParse(Convert.ToString(value), out result) ? (DateTime?)result : null;
        }

        private static bool ToGender(object value)
        {
            string text = ToText(value).ToLowerInvariant();
            return text == "1" || text == "true" || text == "nam" || text == "male" || text == "m";
        }

        private static string ToGenderText(object value)
        {
            string text = ToText(value);
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            return ToGender(value) ? "Nam" : "Nữ";
        }

        private static int PositiveOrDefault(int value, int defaultValue)
        {
            return value > 0 ? value : defaultValue;
        }

        private static void SetNullableDate(DataRow row, string columnName, DateTime? value)
        {
            row[columnName] = value.HasValue ? (object)value.Value : DBNull.Value;
        }
    }
}
