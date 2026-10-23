// File: DTO/TTXacNhanDTO.cs
// Version: v2026.10.18.4
// Updated: 2026-10-18
// Changes: Carry the internal note saved in GPB_NHANMAU with the receiving/result transaction.

using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class TTXacNhanDTO
    {
        // Null keeps the existing note; empty text clears it when explicitly saved.
        public string GhiChuNoiBo { get; set; }
        public string NguoiLayMau { get; set; }

        public int IDDichVuConV2 { get; set; }
        public string MaDichVuConV2 { get; set; }
        public int IDLoaiDichVuV2 { get; set; }

        public string MaDaySoCapSo { get; set; }
        public int NamCapSo { get; set; }
        public long SoThuTuCapSo { get; set; }
        public int IDCauHinhSTBCapSo { get; set; }
        public string FormatSTBCapSo { get; set; }
        public long? IDChiDinh { get; set; }
        public string CodeBenhPham { get; set; }
        public string SoPhieuYeuCau { get; set; }

        long? _IDChiTietChiDinh;
        public long? IDChiTietChiDinh
        {
            get { return _IDChiTietChiDinh; }
            set { _IDChiTietChiDinh = value; }
        }

        string _SoHS;
        public string SoHS
        {
            get { return _SoHS; }
            set { _SoHS = value; }
        }

        string _SoBN;
        public string SoBN
        {
            get { return _SoBN; }
            set { _SoBN = value; }
        }

        string _SoNV;
        public string SoNV
        {
            get { return _SoNV; }
            set { _SoNV = value; }
        }

        string _HoTen;
        public string HoTen
        {
            get { return _HoTen; }
            set { _HoTen = value; }
        }

        string _NamSinh;
        public string NamSinh
        {
            get { return _NamSinh; }
            set { _NamSinh = value; }
        }

        string _Gioi;
        public string Gioi
        {
            get { return _Gioi; }
            set { _Gioi = value; }
        }

        string _Nghe;
        public string Nghe
        {
            get { return _Nghe; }
            set { _Nghe = value; }
        }

        string _Diachi;
        public string Diachi
        {
            get { return _Diachi; }
            set { _Diachi = value; }
        }

        string _ChuanDoan;
        public string ChuanDoan
        {
            get { return _ChuanDoan; }
            set { _ChuanDoan = value; }
        }

        string _DVuCode;
        public string DVuCode
        {
            get { return _DVuCode; }
            set { _DVuCode = value; }
        }

        string _TenDVu;
        public string TenDVu
        {
            get { return _TenDVu; }
            set { _TenDVu = value; }
        }
        string _LoaiBN;
        public string LoaiBN
        {
            get { return _LoaiBN; }
            set { _LoaiBN = value; }
        }

        string _PTVien;
        public string PTVien
        {
            get { return _PTVien; }
            set { _PTVien = value; }
        }

        string _PPMo;
        public string PPMo
        {
            get { return _PPMo; }
            set { _PPMo = value; }
        }

        string _CDate;
        public string CDate
        {
            get { return _CDate; }
            set { _CDate = value; }
        }

        string _NgayNhan;
        public string NgayNhan
        {
            get { return _NgayNhan; }
            set { _NgayNhan = value; }
        }

        string _NgayLayMau;
        public string NgayLayMau
        {
            get { return _NgayLayMau; }
            set { _NgayLayMau = value; }
        }

        string _KQ1;
        public string KQ1
        {
            get { return _KQ1; }
            set { _KQ1 = value; }
        }

        string _KQ2;
        public string KQ2
        {
            get { return _KQ2; }
            set { _KQ2 = value; }
        }

        string _DViChiDinh;
        public string DViChiDinh
        {
            get { return _DViChiDinh; }
            set { _DViChiDinh = value; }
        }
        //bs chi dinh
        string _IDBacSiCD ;
        public string IDBacSiCD
        {
            get { return _IDBacSiCD; }
            set { _IDBacSiCD = value; }
        }
        string _TenBSChiDinh;
        public string TenBSChiDinh
        {
            get { return _TenBSChiDinh; }
            set { _TenBSChiDinh = value; }
        }
                
        string _TenDViChiDinh;
        public string TenDViChiDinh
        {
            get { return _TenDViChiDinh; }
            set { _TenDViChiDinh = value; }
        }

        string _IDDviTHien;
        public string IDDviTHien
        {
            get { return _IDDviTHien; }
            set { _IDDviTHien = value; }
        }

        string _SoXanh;
        public string SoXanh
        {
            get { return _SoXanh; }
            set { _SoXanh = value; }
        }
        string _SoTieuBan;
        public string SoTieuBan
        {
            get { return _SoTieuBan; }
            set { _SoTieuBan = value; }
        }
        string _IDDViGuiMau;
        public string IDDViGuiMau
        {
            get { return _IDDViGuiMau; }
            set { _IDDViGuiMau = value; }
        }

        int _ThanhTien;
        public int ThanhTien
        {
            get { return _ThanhTien; }
            set { _ThanhTien = value; }
        }

        string _iddonviksk;
        public string Iddonviksk
        {
            get { return _iddonviksk; }
            set { _iddonviksk = value; }
        }
        string _tuoi;
        public string Tuoi
        {
            get { return _tuoi; }
            set { _tuoi = value; }
        }

        string _lanmo;
        public string Lanmo
        {
            get { return _lanmo; }
            set { _lanmo = value; }
        }

        string _chatBP;
        public string ChatBP
        {
            get { return _chatBP; }
            set { _chatBP = value; }
        }

        string _viTriLayMau;
        public string ViTriLayMau
        {
            get { return _viTriLayMau; }
            set { _viTriLayMau = value; }
        }

        string _DienThoai;
        public string DienThoai
        {
            get { return _DienThoai; }
            set { _DienThoai = value; }
        }

        string _NgayGioCDMau;
        public string NgayGioCDMau
        {
            get { return _NgayGioCDMau; }
            set { _NgayGioCDMau = value; }
        }

        int _SlgMau;
        public int SlgMau
        {
            get { return _SlgMau; }
            set { _SlgMau = value; }
        }
        string _DDCoDinhMau;
        public string DDCoDinhMau
        {
            get { return _DDCoDinhMau; }
            set { _DDCoDinhMau = value; }
        }
        string _Slg;
        public string Slg
        {
            get { return _Slg; }
            set { _Slg = value; }
        }

        string _NgayDongTien;
        public string NgayDongTien
        {
            get { return _NgayDongTien; }
            set { _NgayDongTien = value; }
        }
        string _NgayChiDinh;
        public string NgayChiDinh
        {
            get { return _NgayChiDinh; }
            set { _NgayChiDinh = value; }
        }

        string _Para;
        public string Para
        {
            get { return _Para; }
            set { _Para = value; }
        }

        int _IDDoiTac;
        public int IDDoiTac
        {
            get { return _IDDoiTac; }
            set { _IDDoiTac = value; }
        }


        int _DonGia;
        public int DonGia
        {
            get { return _DonGia; }
            set { _DonGia = value; }
        }

        int _DoiTuong;
        public int DoiTuong
        {
            get { return _DoiTuong; }
            set { _DoiTuong = value; }
        }

        string _Ver;
        public string Ver
        {
            get { return _Ver; }
            set { _Ver = value; }
        }


        int _IDNhanVienSale;
        public int IDNhanVienSale
        {
            get { return _IDNhanVienSale; }
            set { _IDNhanVienSale = value; }
        }

        int _TyleCK;
        public int TyleCK
        {
            get { return _TyleCK; }
            set { _TyleCK = value; }
        }

        string _DienGiaiPPMo;
        public string DienGiaiPPMo
        {
            get { return _DienGiaiPPMo; }
            set { _DienGiaiPPMo = value; }
        }

        string _ListMarker;
        public string ListMarker
        {
            get { return _ListMarker; }
            set { _ListMarker = value; }
        }
        int _SlgLo;
        public int SlgLo
        {
            get { return _SlgLo; }
            set { _SlgLo = value; }
        }
        int _IDMoTang;
        public int IDMoTang
        {
            get { return _IDMoTang; }
            set { _IDMoTang = value; }
        }

        int _IDNoiThucHien;
        public int IDNoiThucHien
        {
            get { return _IDNoiThucHien; }
            set { _IDNoiThucHien = value; }
        }

        int _IDKichThuocMau;
        public int IDKichThuocMau
        {
            get { return _IDKichThuocMau; }
            set { _IDKichThuocMau = value; }
        }

        string _NguoiNhan;
        public string NguoiNhan
        {
            get { return _NguoiNhan; }
            set { _NguoiNhan = value; }
        }

        // Null means this caller does not edit the optional receiving fields.
        public string NguoiGuiMau { get; set; }
        public string OngPhong { get; set; }
    }

    /// <summary>
    /// Trạng thái mới nhất của hồ sơ tiếp nhận tại thời điểm thao tác.
    /// Dùng để chặn cập nhật/hủy xác nhận khi đã có hoặc đã phát hành kết quả.
    /// </summary>
    public class TrangThaiTiepNhanDTO
    {
        public string SoTieuBan { get; set; }
        public long? IDChiTietChiDinh { get; set; }
        public bool TonTai { get; set; }
        public bool CoKetQua { get; set; }
        public bool DaPhatHanh { get; set; }
    }
}
