using System;
using System.Data;
using DAO;

namespace BUS
{
    public class HC_TonKho_BUS
    {
        private readonly HC_TonKho_DAO _dao;

        public HC_TonKho_BUS()
        {
            _dao = new HC_TonKho_DAO();
        }

        #region NHẬP KHO

        /// <summary>
        /// Upsert tồn kho khi nhập kho
        /// </summary>
        public bool NhapKho( string maKho, string maHangHoa, string maPhieuNhapKho,
                        string loHang, string ngayHetHan, string ngayNhap,decimal soLuongNhap)
        {
            // ===== Validate nghiệp vụ =====
            if (string.IsNullOrWhiteSpace(maKho))
                throw new Exception("Chưa chọn kho.");

            if (string.IsNullOrWhiteSpace(maHangHoa))
                throw new Exception("Chưa chọn mặt hàng.");

            if (string.IsNullOrWhiteSpace(maPhieuNhapKho))
                throw new Exception("Thiếu mã phiếu nhập kho.");

            if (soLuongNhap <= 0)
                throw new Exception("Số lượng nhập phải lớn hơn 0.");

            // ===== Gọi DAO =====
            return _dao.UpsertTonKho( maKho, maHangHoa, maPhieuNhapKho, loHang,
                                        ngayHetHan, ngayNhap, soLuongNhap );
        }

        #endregion

        #region XUẤT KHO

        /// <summary>
        /// Lưu phiếu xuất kho
        /// </summary>
        public string SavePhieuXuatKho(DataTable chiTiet, string dienGiai, string nguoiLapPhieu, string nguoiXuat)
        {
            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new Exception("Phiếu xuất chưa có chi tiết hàng hóa.");

            string maKho = string.Empty;

            foreach (DataRow row in chiTiet.Rows)
            {
                if (!row.Table.Columns.Contains("MaKho") || row["MaKho"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(row["MaKho"])))
                    throw new Exception("Thiếu mã kho trong chi tiết phiếu xuất.");

                string maKhoRow = Convert.ToString(row["MaKho"]);
                if (string.IsNullOrWhiteSpace(maKho))
                    maKho = maKhoRow;
                else if (!string.Equals(maKho, maKhoRow, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Một phiếu xuất chỉ hỗ trợ một mã kho. Dữ liệu hiện tại có nhiều kho.");

                decimal soLuong = row.Table.Columns.Contains("SoLuong") && row["SoLuong"] != DBNull.Value
                    ? Convert.ToDecimal(row["SoLuong"]) : 0m;

                if (soLuong <= 0)
                    throw new Exception("Số lượng xuất phải lớn hơn 0.");
            }

            return _dao.SavePhieuXuatKho(maKho, dienGiai, nguoiLapPhieu, nguoiXuat, chiTiet);
        }

        /// <summary>
        /// Xuất kho tự động theo FEFO
        /// </summary>
        public void XuatKhoFEFO(string maKho, string maHangHoa, decimal soLuongXuat)
        {
            if (string.IsNullOrWhiteSpace(maKho))
                throw new Exception("Chưa chọn kho.");
            if (string.IsNullOrWhiteSpace(maHangHoa))
                throw new Exception("Chưa chọn mặt hàng.");
            if (soLuongXuat <= 0)
                throw new Exception("Số lượng xuất phải lớn hơn 0.");

            _dao.XuatKhoFEFO(maKho, maHangHoa, soLuongXuat);
        }

        /// <summary>
        /// Xuất kho theo lô chỉ định
        /// </summary>
        public void XuatKhoTheoLo(string maKho, string maHangHoa, string loHang, decimal soLuongXuat)
        {
            if (string.IsNullOrWhiteSpace(maKho))
                throw new Exception("Chưa chọn kho.");
            if (string.IsNullOrWhiteSpace(maHangHoa))
                throw new Exception("Chưa chọn mặt hàng.");
            if (string.IsNullOrWhiteSpace(loHang))
                throw new Exception("Chưa chọn lô hàng.");
            if (soLuongXuat <= 0)
                throw new Exception("Số lượng xuất phải lớn hơn 0.");

            _dao.XuatKhoTheoLo(maKho, maHangHoa, loHang, soLuongXuat);
        }

        public void CapNhatTrangThaiPhieuXuatKho(string maPhieuXuatKho, byte trangThai, string nguoiXuat)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho.");

            _dao.UpdateTrangThaiPhieuXuatKho(maPhieuXuatKho, trangThai, nguoiXuat);
        }

        /// <summary>
        /// Cập nhật phiếu xuất kho
        /// </summary>
        public void UpdatePhieuXuatKho(string maPhieuXuatKho, DataTable chiTiet, string dienGiai, string nguoiXuat)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho cần cập nhật.");

            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new Exception("Phiếu xuất chưa có chi tiết hàng hóa.");

            string maKho = string.Empty;

            foreach (DataRow row in chiTiet.Rows)
            {
                if (!row.Table.Columns.Contains("MaKho") || row["MaKho"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(row["MaKho"])))
                    throw new Exception("Thiếu mã kho trong chi tiết phiếu xuất.");

                string maKhoRow = Convert.ToString(row["MaKho"]);
                if (string.IsNullOrWhiteSpace(maKho))
                    maKho = maKhoRow;
                else if (!string.Equals(maKho, maKhoRow, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Một phiếu xuất chỉ hỗ trợ một mã kho. Dữ liệu hiện tại có nhiều kho.");

                decimal soLuong = row.Table.Columns.Contains("SoLuong") && row["SoLuong"] != DBNull.Value
                    ? Convert.ToDecimal(row["SoLuong"]) : 0m;

                if (soLuong <= 0)
                    throw new Exception("Số lượng xuất phải lớn hơn 0.");
            }

            _dao.UpdatePhieuXuatKho(maPhieuXuatKho, maKho, dienGiai, nguoiXuat, chiTiet);
        }

        /// <summary>
        /// Xóa phiếu xuất kho
        /// </summary>
        public void DeletePhieuXuatKho(string maPhieuXuatKho)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho cần xóa.");

            _dao.DeletePhieuXuatKho(maPhieuXuatKho);
        }

        #endregion

        #region TRUY VẤN TỒN KHO            
       
        /// <summary>
        /// Lấy tồn kho chi tiết theo lô phục vụ combobox xuất kho
        /// </summary>
        public DataTable GetTonKhoChiTietChoXuatKho(string maKho, string tuKhoa)
        {
            return _dao.GetTonKhoChiTietChoXuatKho(maKho, tuKhoa);
        }

        public DataTable GetDanhSachPhieuXuat(DateTime? tuNgay, DateTime? denNgay, byte? trangThai)
        {
            return _dao.GetDanhSachPhieuXuat(tuNgay, denNgay, trangThai);
        }

        public DataTable GetChiTietPhieuXuat(string maPhieuXuatKho)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho.");

            return _dao.GetChiTietPhieuXuat(maPhieuXuatKho);
        }

        /// <summary>
        /// Check tồn kho theo mã hàng/lô/hạn dùng/kho
        /// </summary>
        public DataTable CheckVatTuTonKho(string maHangHoa, string loHang, DateTime? ngayHetHan, string maKho)
        {
            if (string.IsNullOrWhiteSpace(maHangHoa))
                throw new Exception("Chưa chọn mặt hàng.");

            return _dao.CheckVatTuTonKho(maHangHoa, loHang, ngayHetHan, maKho);
        }

        /// <summary>
        /// Validate số lượng xuất có vượt tồn hay không
        /// </summary>
        public bool ValidateSoLuongXuat(string maHangHoa, string loHang, DateTime? ngayHetHan, string maKho, decimal soLuongXuat, out decimal tongSoLuongTon, out string thongBao)
        {
            tongSoLuongTon = 0;
            thongBao = string.Empty;

            if (soLuongXuat <= 0)
            {
                thongBao = "Số lượng xuất phải lớn hơn 0.";
                return false;
            }

            DataTable dt = CheckVatTuTonKho(maHangHoa, loHang, ngayHetHan, maKho);
            if (dt == null || dt.Rows.Count == 0)
            {
                thongBao = "Không tìm thấy tồn kho cho vật tư đã chọn.";
                return false;
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row.Table.Columns.Contains("TongSoLuongTon") && row["TongSoLuongTon"] != DBNull.Value)
                    tongSoLuongTon += Convert.ToDecimal(row["TongSoLuongTon"]);
            }

            if (tongSoLuongTon <= 0)
            {
                thongBao = "Vật tư đã hết tồn.";
                return false;
            }

            if (soLuongXuat > tongSoLuongTon)
            {
                thongBao = $"Số lượng xuất ({soLuongXuat:#,##0.###}) vượt tồn hiện có ({tongSoLuongTon:#,##0.###}).";
                return false;
            }

            return true;
        }

        #endregion

        #region ROLLBACK / HUỲ NHẬP KHO

       
        #endregion
    }
}
