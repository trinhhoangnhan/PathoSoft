using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace DTO
{
    public class MieuTaDaiTheDTO
    {
        public long MoTaDaiTheID { get; set; }
        public string SoTieuBan { get; set; }
        public string SoTieuBanTam { get; set; }
        public int TrangThaiSoTieuBan { get; set; }

        public string SoHS { get; set; }
        public string SoBN { get; set; }
        public string SoPhieu { get; set; }
        public string DVuCode { get; set; }
        public string TenDichVu { get; set; }
        public string HoTen { get; set; }
        public string NamSinh { get; set; }
        public string Tuoi { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string ChatBenhPham { get; set; }

        public string IDNguoiLamDaiThe { get; set; }
        public string TenNguoiLamDaiThe { get; set; }
        public int SlgMau { get; set; } = 1;
        public int SLgBlock { get; set; } = 1;
        public string IDCassette { get; set; }
        public string TenCassette { get; set; }
        public string KichThuocTong { get; set; }

        /// <summary>
        /// true = nhập tay: mô tả tổng hợp chỉ nối nội dung MoTaBlock theo thứ tự block,
        /// không build lại theo template tự động.
        /// false = tự động: build mô tả tổng hợp theo template hiện tại.
        /// </summary>
        public bool IsNhapTayMoTa { get; set; } = true;

        public DateTime? NgayNhanMau { get; set; }
        public DateTime? NgayMoTa { get; set; }
        public string MoTaTongHop { get; set; }
        public string GhiChu { get; set; }
        public int TrangThaiXuLy { get; set; } = 2;

        public string NguoiTao { get; set; }
        public string NguoiSua { get; set; }
        public string MayTao { get; set; }
        public string MaySua { get; set; }

        public List<MieuTaDaiTheBlockDTO> Blocks { get; set; } = new List<MieuTaDaiTheBlockDTO>();
        public List<MieuTaDaiTheHinhAnhDTO> Images { get; set; } = new List<MieuTaDaiTheHinhAnhDTO>();

        public DataTable ToBlockDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaBlock", typeof(string));
            dt.Columns.Add("TenBlock", typeof(string));
            dt.Columns.Add("ViTriLayMau", typeof(string));
            dt.Columns.Add("MoTaBlock", typeof(string));
            dt.Columns.Add("KichThuoc", typeof(string));
            dt.Columns.Add("SoLuongManhMo", typeof(int));
            dt.Columns.Add("SoLuongBlock", typeof(int));
            dt.Columns.Add("SoLuongLam", typeof(int));
            dt.Columns.Add("ThuTu", typeof(int));

            foreach (var item in Blocks.OrderBy(x => x.ThuTu))
            {
                DataRow row = dt.NewRow();
                row["MaBlock"] = item.MaBlock ?? string.Empty;
                row["TenBlock"] = (object)item.TenBlock ?? DBNull.Value;
                row["ViTriLayMau"] = (object)item.ViTriLayMau ?? DBNull.Value;
                row["MoTaBlock"] = (object)item.MoTaBlock ?? DBNull.Value;
                row["KichThuoc"] = (object)item.KichThuoc ?? DBNull.Value;
                row["SoLuongManhMo"] = item.SoLuongManhMo.HasValue ? (object)item.SoLuongManhMo.Value : DBNull.Value;
                row["SoLuongBlock"] = item.SoLuongBlock.HasValue ? (object)item.SoLuongBlock.Value : DBNull.Value;
                row["SoLuongLam"] = item.SoLuongLam.HasValue ? (object)item.SoLuongLam.Value : DBNull.Value;
                row["ThuTu"] = item.ThuTu;
                dt.Rows.Add(row);
            }
            return dt;
        }

        public DataTable ToImageDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("HinhAnhID", typeof(long));
            dt.Columns.Add("LoaiHinh", typeof(string));
            dt.Columns.Add("TenFile", typeof(string));
            dt.Columns.Add("DuongDanFile", typeof(string));
            dt.Columns.Add("MoTa", typeof(string));
            dt.Columns.Add("ThuTu", typeof(int));

            foreach (var item in Images.OrderBy(x => x.ThuTu))
            {
                DataRow row = dt.NewRow();
                row["HinhAnhID"] = item.HinhAnhID;
                row["LoaiHinh"] = (object)item.LoaiHinh ?? DBNull.Value;
                row["TenFile"] = (object)item.TenFile ?? DBNull.Value;
                row["DuongDanFile"] = (object)item.DuongDanFile ?? DBNull.Value;
                row["MoTa"] = (object)item.MoTa ?? DBNull.Value;
                row["ThuTu"] = item.ThuTu;
                dt.Rows.Add(row);
            }
            return dt;
        }

        public string BuildMoTaTongHop()
        {
            if (IsNhapTayMoTa)
                return BuildMoTaTongHopNhapTay();

            string so = FirstNonEmpty(SoTieuBan, SoTieuBanTam);
            string chatBenhPham = NormalizeText(ChatBenhPham);
            string kichThuocTong = NormalizeText(KichThuocTong);

            StringBuilder sb = new StringBuilder();
            sb.Append("Block ");
            if (!string.IsNullOrWhiteSpace(so))
            {
                sb.Append(" ").Append(so.Trim()).Append(": ");
            }

            sb.Append(" gồm ").Append(SlgMau <= 0 ? 1 : SlgMau).Append(" mô");
            sb.Append(", cắt từ ").Append(chatBenhPham);
            sb.Append(", với kích thước ").Append(kichThuocTong);
            sb.Append(", được chia thành ").Append(SLgBlock <= 0 ? 1 : SLgBlock).Append(" block.");

            if (Blocks != null && Blocks.Count > 0)
            {
                foreach (var item in Blocks.OrderBy(x => x.ThuTu))
                {
                    sb.AppendLine();
                    sb.Append(BuildMoTaBlockTongHop(item));
                }
            }

            return sb.ToString().Trim();
        }

        private string BuildMoTaTongHopNhapTay()
        {
            if (Blocks == null || Blocks.Count == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder();
            foreach (var item in Blocks.OrderBy(x => x.ThuTu))
            {
                string moTa = item == null ? string.Empty : (item.MoTaBlock ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(moTa))
                    continue;

                if (sb.Length > 0)
                    sb.AppendLine();

                sb.Append(moTa);
            }

            return sb.ToString().Trim();
        }

        private static string BuildMoTaBlockTongHop(MieuTaDaiTheBlockDTO item)
        {
            if (item == null) return string.Empty;

            string moTa = (item.MoTaBlock ?? string.Empty).Trim();

            // Nếu nội dung đã được người dùng sửa thành một câu đầy đủ theo mẫu mới
            // thì giữ nguyên để tránh lặp: "Block A cắt từ ...: Block A cắt từ ...".
            if (IsFullBlockSentence(moTa))
            {
                return moTa;
            }

            return string.Format(
                "Block {0} cắt từ {1} kích thước {2} đúc thành {3} với {4} mảnh được lên thành {5}: {6}",
                NormalizeText(item.MaBlock),
                NormalizeText(item.ViTriLayMau),
                NormalizeText(item.KichThuoc),
                FormatNumber(item.SoLuongBlock),
                FormatNumber(item.SoLuongManhMo),
                FormatNumber(item.SoLuongLam),
                string.IsNullOrWhiteSpace(moTa) ? "..." : moTa
            );
        }

        private static bool IsFullBlockSentence(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            string text = value.Trim().ToLowerInvariant();
            return text.StartsWith("block ")
                && text.Contains(" cắt từ ")
                && text.Contains(" kích thước ")
                && text.Contains(" đúc thành ");
        }

        private static string FormatNumber(int? value)
        {
            return value.HasValue ? value.Value.ToString() : "...";
        }

        private static string NormalizeText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "..." : value.Trim();
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
            return string.Empty;
        }
    }

    public class MieuTaDaiTheHinhAnhDTO
    {
        public long HinhAnhID { get; set; }
        public long MoTaDaiTheID { get; set; }
        public string SoTieuBan { get; set; }
        public string SoTieuBanTam { get; set; }
        public string LoaiHinh { get; set; }
        public string TenFile { get; set; }
        public string DuongDanFile { get; set; }
        public string MoTa { get; set; }
        public int ThuTu { get; set; }
    }

    public class MieuTaDaiTheBlockDTO
    {
        public long BlockID { get; set; }
        public long MoTaDaiTheID { get; set; }
        public string SoTieuBan { get; set; }
        public string SoTieuBanTam { get; set; }
        public string MaBlock { get; set; }
        public string TenBlock { get; set; }
        public string ViTriLayMau { get; set; }
        public string MoTaBlock { get; set; }
        public string KichThuoc { get; set; }
        public int? SoLuongManhMo { get; set; }
        public int? SoLuongBlock { get; set; }
        public int? SoLuongLam { get; set; }
        public int ThuTu { get; set; }
    }
}
