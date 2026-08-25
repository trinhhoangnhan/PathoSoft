using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class HC_TonKho_DAO
    {
        private string _strConnectPK;
        private SqlConnection conpk;

        #region Connection

        private void EnsureConnection()
        {
            if (conpk == null)
            {
                _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
                conpk = new SqlConnection(_strConnectPK);
            }

            if (conpk.State != ConnectionState.Open)
                conpk.Open();
        }

        private void CloseConnection()
        {
            if (conpk != null && conpk.State == ConnectionState.Open)
                conpk.Close();
        }

        #endregion

        #region UPSERT TỒN KHO (NHẬP KHO)

        public bool UpsertTonKho(string maKho,
                                string maHangHoa,
                                string maPhieuNhapKho,
                                string loHang,
                                string ngayHetHan,
                                string ngayNhap,
                                decimal soLuongNhap)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand(
                    "USP_HC_TonKho_Upsert", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 50).Value = maKho;
                    cmd.Parameters.Add("@MaHangHoa", SqlDbType.NVarChar, 50).Value = maHangHoa;
                    cmd.Parameters.Add("@MaPhieuNhapKho", SqlDbType.NVarChar, 50).Value = maPhieuNhapKho;
                    cmd.Parameters.Add("@LoHang", SqlDbType.NVarChar, 50)
                        .Value = string.IsNullOrWhiteSpace(loHang) ? "" : loHang;

                    cmd.Parameters.Add("@NgayHetHan", SqlDbType.VarChar, 8)
                        .Value = string.IsNullOrWhiteSpace(ngayHetHan)
                            ? (object)DBNull.Value
                            : ngayHetHan;

                    cmd.Parameters.Add("@NgayNhap", SqlDbType.VarChar, 8).Value = ngayNhap;

                    cmd.Parameters.Add("@SoLuongNhap", SqlDbType.Decimal)
                        .Value = soLuongNhap;

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        #endregion

        #region XUẤT KHO

        /// <summary>
        /// Xuất kho tự động theo FEFO
        /// </summary>
        public void XuatKhoFEFO(string maKho,string maHangHoa,decimal soLuongXuat)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand(
                    "USP_HC_TonKho_XUATKHO_FEFO", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 50).Value = maKho;
                    cmd.Parameters.Add("@MaHangHoa", SqlDbType.NVarChar, 50).Value = maHangHoa;
                    cmd.Parameters.Add("@SoLuongXuat", SqlDbType.Decimal).Value = soLuongXuat;

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        /// <summary>
        /// Xuất kho theo lô chỉ định
        /// </summary>
        public void XuatKhoTheoLo(string maKho, string maHangHoa, string loHang, decimal soLuongXuat)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_TonKho_XUATKHO_THEOLO", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 50).Value = maKho;
                    cmd.Parameters.Add("@MaHangHoa", SqlDbType.NVarChar, 50).Value = maHangHoa;
                    cmd.Parameters.Add("@LoHang", SqlDbType.NVarChar, 50).Value = loHang;
                    cmd.Parameters.Add("@SoLuongXuat", SqlDbType.Decimal).Value = soLuongXuat;

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        public void UpdateTrangThaiPhieuXuatKho(string maPhieuXuatKho, byte trangThai, string nguoiXuat)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_UpdateTrangThai", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaPhieuXuatKho", SqlDbType.NVarChar, 30).Value = maPhieuXuatKho;
                    cmd.Parameters.Add("@TrangThai", SqlDbType.TinyInt).Value = trangThai;
                    cmd.Parameters.Add("@NguoiXuat", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(nguoiXuat)
                        ? (object)DBNull.Value
                        : nguoiXuat;

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        #endregion

        #region LẤY TỔNG TỒN

       
        #endregion

        #region CẢNH BÁO HẾT HẠN

        #endregion

        #region LẤY TỒN KHO THEO KHO

      
        #endregion

        #region LẤY TỒN KHO TỔNG HỢP THEO HÀNG HÓA

     
        #endregion

        #region LẤY TỒN KHO CHI TIẾT CHO COMBO XUẤT KHO

        public DataTable GetTonKhoChiTietChoXuatKho(string maKho, string tuKhoa)
        {
            DataTable dt = new DataTable();

            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_TonKho_GetChiTietChoXuatKho", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(maKho)
                        ? (object)DBNull.Value
                        : maKho;

                    cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(tuKhoa)
                        ? (object)DBNull.Value
                        : tuKhoa;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }

        #endregion

        #region CHECK TỒN KHO CHO XUẤT KHO

        public DataTable CheckVatTuTonKho(string maHangHoa, string loHang, DateTime? ngayHetHan, string maKho)
        {
            DataTable dt = new DataTable();

            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_TonKho_CheckVatTu", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaHangHoa", SqlDbType.NVarChar, 30).Value = maHangHoa;
                    cmd.Parameters.Add("@LoHang", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(loHang)
                        ? (object)DBNull.Value
                        : loHang;

                    cmd.Parameters.Add("@NgayHetHan", SqlDbType.Date).Value = ngayHetHan.HasValue
                        ? (object)ngayHetHan.Value.Date
                        : DBNull.Value;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(maKho)
                        ? (object)DBNull.Value
                        : maKho;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }

        #endregion

        #region LƯU PHIẾU XUẤT KHO

        private DataTable BuildTvpPhieuXuatChiTiet(DataTable chiTiet)
        {
            DataTable tvp = new DataTable();
            tvp.Columns.Add("MaHangHoa", typeof(string));
            tvp.Columns.Add("MaPhieuNhapKho", typeof(string));
            tvp.Columns.Add("LoHang", typeof(string));
            tvp.Columns.Add("NgayHetHan", typeof(DateTime));
            tvp.Columns.Add("SoLuongXuat", typeof(decimal));
            tvp.Columns.Add("DonGia", typeof(decimal));

            foreach (DataRow row in chiTiet.Rows)
            {
                DataRow r = tvp.NewRow();
                r["MaHangHoa"] = Convert.ToString(row["MaHangHoa"]);
                r["MaPhieuNhapKho"] = row.Table.Columns.Contains("MaPhieuNhapKho") && row["MaPhieuNhapKho"] != DBNull.Value
                    ? (object)Convert.ToString(row["MaPhieuNhapKho"])
                    : DBNull.Value;
                r["LoHang"] = row.Table.Columns.Contains("LoHang") && row["LoHang"] != DBNull.Value
                    ? (object)Convert.ToString(row["LoHang"])
                    : DBNull.Value;
                r["NgayHetHan"] = row.Table.Columns.Contains("NgayHetHan") && row["NgayHetHan"] != DBNull.Value
                    ? (object)Convert.ToDateTime(row["NgayHetHan"]).Date
                    : DBNull.Value;
                r["SoLuongXuat"] = Convert.ToDecimal(row["SoLuong"]);
                r["DonGia"] = row.Table.Columns.Contains("DonGia") && row["DonGia"] != DBNull.Value
                    ? (object)Convert.ToDecimal(row["DonGia"])
                    : DBNull.Value;
                tvp.Rows.Add(r);
            }

            return tvp;
        }

        public string SavePhieuXuatKho(string maKho, string dienGiai, string nguoiLapPhieu, string nguoiXuat, DataTable chiTiet)
        {
            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new Exception("Không có chi tiết phiếu xuất để lưu.");

            try
            {
                EnsureConnection();

                DataTable tvp = BuildTvpPhieuXuatChiTiet(chiTiet);

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_Insert_Full", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 30).Value = maKho;
                    cmd.Parameters.Add("@NguoiLapPhieu", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(nguoiLapPhieu)
                        ? (object)DBNull.Value
                        : nguoiLapPhieu;
                    cmd.Parameters.Add("@NguoiXuat", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(nguoiXuat)
                        ? (object)DBNull.Value
                        : nguoiXuat;
                    cmd.Parameters.Add("@DienGiai", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(dienGiai)
                        ? (object)DBNull.Value
                        : dienGiai;

                    SqlParameter pCt = cmd.Parameters.AddWithValue("@CT", tvp);
                    pCt.SqlDbType = SqlDbType.Structured;
                    pCt.TypeName = "dbo.TVP_HC_PHIEUXUATKHO_CT";

                    SqlParameter pOut = new SqlParameter("@MaPhieuXuatKho", SqlDbType.NVarChar, 30)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(pOut);

                    cmd.ExecuteNonQuery();
                    return Convert.ToString(pOut.Value);
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        #endregion

        #region TRUY VẤN PHIẾU XUẤT KHO

        public DataTable GetDanhSachPhieuXuat(DateTime? tuNgay, DateTime? denNgay, byte? trangThai)
        {
            DataTable dt = new DataTable();

            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_GetList", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tuNgay.HasValue
                        ? (object)tuNgay.Value.Date
                        : DBNull.Value;

                    cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = denNgay.HasValue
                        ? (object)denNgay.Value.Date
                        : DBNull.Value;

                    cmd.Parameters.Add("@TrangThai", SqlDbType.TinyInt).Value = trangThai.HasValue
                        ? (object)trangThai.Value
                        : DBNull.Value;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }

        private static string BuildChiTietKey(string maPhieuNhapKho, string maHangHoa, string loHang, DateTime? ngayHetHan)
        {
            string d = ngayHetHan.HasValue ? ngayHetHan.Value.ToString("yyyyMMdd") : string.Empty;
            return $"{maPhieuNhapKho}|{maHangHoa}|{loHang}|{d}".ToUpperInvariant();
        }

        private static DateTime? SafeDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            DateTime d;
            return DateTime.TryParse(Convert.ToString(value), out d) ? (DateTime?)d.Date : null;
        }

        private static string SafeString(object value)
        {
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        private static decimal SafeDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            decimal d;
            return decimal.TryParse(Convert.ToString(value), out d) ? d : 0m;
        }

        private string GetMaKhoByPhieuXuat(string maPhieuXuatKho)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 MaKho FROM dbo.GPB_HC_PHIEUXUATKHO WHERE MaPhieuXuatKho = @MaPhieuXuatKho", conpk))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@MaPhieuXuatKho", SqlDbType.NVarChar, 30).Value = maPhieuXuatKho;
                object val = cmd.ExecuteScalar();
                return val == null || val == DBNull.Value ? string.Empty : Convert.ToString(val);
            }
        }

        private DataTable GetTonKhoChiTietRaw(string maKho)
        {
            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand("USP_HC_TonKho_GetChiTietChoXuatKho", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(maKho)
                    ? (object)DBNull.Value
                    : maKho;
                cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 255).Value = DBNull.Value;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private static void EnsureColumn(DataTable dt, string name, Type type)
        {
            if (!dt.Columns.Contains(name))
                dt.Columns.Add(name, type);
        }

        private static void FillWhenEmpty(DataRow target, string colName, object value)
        {
            if (!target.Table.Columns.Contains(colName))
                return;

            if (target[colName] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(target[colName])))
                target[colName] = value ?? DBNull.Value;
        }

        public DataTable GetChiTietPhieuXuat(string maPhieuXuatKho)
        {
            DataTable dt = new DataTable();

            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_GetDetail", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaPhieuXuatKho", SqlDbType.NVarChar, 30).Value = maPhieuXuatKho;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                if (dt.Rows.Count == 0)
                    return dt;

                EnsureColumn(dt, "MaKho", typeof(string));
                EnsureColumn(dt, "TenPhanLoai", typeof(string));
                EnsureColumn(dt, "MaDonViTinh", typeof(string));
                EnsureColumn(dt, "MaDonViTinhNhoNhat", typeof(string));
                EnsureColumn(dt, "TenDonViTinhNhoNhat", typeof(string));
                EnsureColumn(dt, "MaNhaSanXuat", typeof(string));
                EnsureColumn(dt, "TenNhaSanXuat", typeof(string));
                EnsureColumn(dt, "MaNhaCungCap", typeof(string));
                EnsureColumn(dt, "TenNhaCungCap", typeof(string));
                EnsureColumn(dt, "ThueSuat", typeof(decimal));
                EnsureColumn(dt, "DonGiaTruocThue", typeof(decimal));
                EnsureColumn(dt, "DonGiaSauThue", typeof(decimal));
                EnsureColumn(dt, "SoLuongTon", typeof(decimal));

                string maKho = GetMaKhoByPhieuXuat(maPhieuXuatKho);
                DataTable dtTon = GetTonKhoChiTietRaw(maKho);

                var lookup = new Dictionary<string, DataRow>();
                foreach (DataRow r in dtTon.Rows)
                {
                    string key = BuildChiTietKey(
                        SafeString(r["MaPhieuNhapKho"]),
                        SafeString(r["MaHangHoa"]),
                        SafeString(r["LoHang"]),
                        SafeDate(r["NgayHetHan"]));

                    if (!lookup.ContainsKey(key))
                        lookup.Add(key, r);
                }

                foreach (DataRow row in dt.Rows)
                {
                    row["MaKho"] = maKho;

                    string key = BuildChiTietKey(
                        SafeString(row.Table.Columns.Contains("MaPhieuNhapKho") ? row["MaPhieuNhapKho"] : null),
                        SafeString(row.Table.Columns.Contains("MaHangHoa") ? row["MaHangHoa"] : null),
                        SafeString(row.Table.Columns.Contains("LoHang") ? row["LoHang"] : null),
                        SafeDate(row.Table.Columns.Contains("NgayHetHan") ? row["NgayHetHan"] : null));

                    DataRow src;
                    if (lookup.TryGetValue(key, out src))
                    {
                        FillWhenEmpty(row, "TenHangHoa", src["TenHangHoa"]);
                        FillWhenEmpty(row, "TenPhanLoai", src["TenPhanLoai"]);
                        FillWhenEmpty(row, "MaDonViTinh", src["MaDonViTinh"]);
                        FillWhenEmpty(row, "TenDonViTinh", src["TenDonViTinh"]);
                        FillWhenEmpty(row, "MaDonViTinhNhoNhat", src["MaDonViTinhNhoNhat"]);
                        FillWhenEmpty(row, "TenDonViTinhNhoNhat", src["TenDonViTinhNhoNhat"]);
                        FillWhenEmpty(row, "MaNhaSanXuat", src["MaNhaSanXuat"]);
                        FillWhenEmpty(row, "TenNhaSanXuat", src["TenNhaSanXuat"]);
                        FillWhenEmpty(row, "MaNhaCungCap", src["MaNhaCungCap"]);
                        FillWhenEmpty(row, "TenNhaCungCap", src["TenNhaCungCap"]);

                        if (SafeDecimal(row["ThueSuat"]) <= 0m) row["ThueSuat"] = SafeDecimal(src["ThueSuat"]);
                        if (SafeDecimal(row["DonGiaTruocThue"]) <= 0m) row["DonGiaTruocThue"] = SafeDecimal(src["DonGiaTruocThue"]);
                        if (SafeDecimal(row["DonGiaSauThue"]) <= 0m) row["DonGiaSauThue"] = SafeDecimal(src["DonGiaSauThue"]);
                        if (SafeDecimal(row["SoLuongTon"]) <= 0m) row["SoLuongTon"] = SafeDecimal(src["SoLuongTon"]);
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }

        #endregion

        #region CẬP NHẬT / XOÁ PHIẾU XUẤT KHO

        public void UpdatePhieuXuatKho(string maPhieuXuatKho, string maKho, string dienGiai, string nguoiXuat, DataTable chiTiet)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho.");

            if (chiTiet == null || chiTiet.Rows.Count == 0)
                throw new Exception("Không có chi tiết phiếu xuất để cập nhật.");

            try
            {
                EnsureConnection();

                DataTable tvp = BuildTvpPhieuXuatChiTiet(chiTiet);

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_Update_Full", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaPhieuXuatKho", SqlDbType.NVarChar, 30).Value = maPhieuXuatKho;
                    cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 30).Value = maKho;
                    cmd.Parameters.Add("@NguoiXuat", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(nguoiXuat)
                        ? (object)DBNull.Value
                        : nguoiXuat;
                    cmd.Parameters.Add("@DienGiai", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(dienGiai)
                        ? (object)DBNull.Value
                        : dienGiai;

                    SqlParameter pCt = cmd.Parameters.AddWithValue("@CT", tvp);
                    pCt.SqlDbType = SqlDbType.Structured;
                    pCt.TypeName = "dbo.TVP_HC_PHIEUXUATKHO_CT";

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        public void DeletePhieuXuatKho(string maPhieuXuatKho)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuatKho))
                throw new Exception("Thiếu mã phiếu xuất kho.");

            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PXK_Delete", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MaPhieuXuatKho", SqlDbType.NVarChar, 30).Value = maPhieuXuatKho;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        #endregion

        #region DELETE TỒN KHO (HUỶ NHẬP)

        #endregion
    }
}
