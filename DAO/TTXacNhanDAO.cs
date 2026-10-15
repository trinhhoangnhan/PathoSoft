// File: DAO/TTXacNhanDAO.cs
// Version: v2026.10.14.15
// Updated: 2026-10-14
// Changes: Pass Unicode sender/tube text to receiving insert/update; retain null for callers that do not edit these fields.

using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DTO;
using System.Data.SqlClient;
namespace DAO
{
    public class TTXacNhanDAO
    {
        //public static Boolean InsertDaXacNhan(TTXacNhanDTO tt, SqlConnection conpk)
        //{
        //    bool ok = false;

        //    string sp = "usp_GPB_InsertDaXacNhan ";
        //    sp += String.Format(" {0},{1},{2},{3},{4}"
        //                        + ",{5},{6},{7},{8},{9}"
        //                        + ",{10},{11},{12},{13},{14}"
        //                        + ",{15},{16},{17},{18},{19}"
        //                        + ",{20},{21},{22},{23},{24}"
        //                        + ",{25},{26},{27},{28},{29}"
        //                        + ",{30},{31},{32},{33}, {34}"
        //                        + ",{35},{36},{37},{38}",
        //        tt.SoHS, tt.SoBN, tt.SoNV,tt.LoaiBN, tt.HoTen
        //        , tt.NamSinh, tt.Gioi, tt.NgayLayMau, tt.NgayNhan, tt.ChuanDoan
        //        , tt.DViChiDinh, tt.PTVien, tt.DVuCode, tt.IDDviTHien,tt.IDBacSiCD
        //        , tt.Nghe, tt.IDDViGuiMau,tt.ThanhTien,tt.Diachi ,tt.SoTieuBan
        //        , tt.Tuoi,tt.ChatBP, tt.DienThoai , "'2025-01-01'", tt.SlgMau
        //        , tt.DDCoDinhMau, tt.Slg, tt.NgayDongTien, tt.NgayChiDinh, tt.PPMo, tt.Para
        //        , tt.DoiTuong, tt.DonGia, tt.IDDoiTac,tt.Ver, tt.IDNhanVienSale, tt.TyleCK
        //        , tt.DienGiaiPPMo, tt.ListMarker);
        //    ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

        //    return ok;
        //}
        public static Boolean InsertDaXacNhan(TTXacNhanDTO dto, SqlConnection conn)
        {
            return InsertDaXacNhan(dto, conn, null);
        }

        /// <summary>
        /// Ghi nhận mẫu và cập nhật số lớn nhất trong cùng một transaction.
        /// Nếu INSERT nhận mẫu hoặc cập nhật số thất bại thì toàn bộ transaction bị rollback.
        /// </summary>
        public static Boolean XacNhanMau(TTXacNhanDTO dto, int loai,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conn)
        {
            return XacNhanMauCore(
                dto, loai, 0, null, 0, nam, thang, max,
                capNhatSoMax, false, conn);
        }

        public static Boolean XacNhanMau(TTXacNhanDTO dto, int loai,
            int idCauHinhSTB, string formatSTB, int lengSTB,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conn)
        {
            return XacNhanMauCore(
                dto, loai, idCauHinhSTB, formatSTB, lengSTB,
                nam, thang, max, capNhatSoMax, true, conn);
        }

        private static Boolean XacNhanMauCore(TTXacNhanDTO dto, int loai,
            int idCauHinhSTB, string formatSTB, int lengSTB,
            int nam, int thang, long max, bool capNhatSoMax,
            bool kiemTraCauHinh, SqlConnection conn)
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();

            using (SqlTransaction transaction = conn.BeginTransaction())
            {
                try
                {
                    // Đọc lại cấu hình bằng đúng dịch vụ/nơi thực hiện/kích thước mẫu
                    // trong transaction. Nếu quản trị vừa thay đổi ma trận thì không
                    // được ghi một số tiêu bản tạo từ cấu hình cũ.
                    if (capNhatSoMax && kiemTraCauHinh && !KiemTraCauHinhSoTieuBan(
                        dto, loai, idCauHinhSTB, formatSTB, lengSTB,
                        conn, transaction))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    if (capNhatSoMax && !KiemTraSoTiepTheo(
                        loai, nam, max, conn, transaction))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    if (!InsertDaXacNhan(dto, conn, transaction))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // Chỉ được cập nhật số tiêu bản sau khi INSERT nhận mẫu thành công.
                    if (capNhatSoMax && !UpdateMax(loai, nam, thang, max, conn, transaction))
                    {
                        transaction.Rollback();
                        return false;
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                        // Giữ nguyên kết quả thất bại ban đầu nếu kết nối đã bị ngắt.
                    }

                    return false;
                }
            }
        }

        private static Boolean InsertDaXacNhan(TTXacNhanDTO dto, SqlConnection conn,
            SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("usp_GPB_InsertDaXacNhan", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;

                cmd.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value =
                    dto.IDChiTietChiDinh.HasValue && dto.IDChiTietChiDinh.Value > 0
                        ? (object)dto.IDChiTietChiDinh.Value
                        : DBNull.Value;

                // ====== STRING ======
                cmd.Parameters.Add("@SoHS", SqlDbType.VarChar).Value = dto.SoHS ?? "";
                cmd.Parameters.Add("@SoBN", SqlDbType.VarChar).Value = dto.SoBN ?? "";
                cmd.Parameters.Add("@SoNhapVien", SqlDbType.VarChar).Value = dto.SoNV ?? "";
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = dto.HoTen ?? "";
                cmd.Parameters.Add("@ChuanDoan", SqlDbType.NVarChar).Value = dto.ChuanDoan ?? "";
                cmd.Parameters.Add("@DViChiDinh", SqlDbType.NVarChar).Value = dto.DViChiDinh ?? "";
                cmd.Parameters.Add("@PTVien", SqlDbType.NVarChar).Value = dto.PTVien ?? "";
                cmd.Parameters.Add("@DVuCode", SqlDbType.VarChar).Value = dto.DVuCode ?? "";
                cmd.Parameters.Add("@DViThucHien", SqlDbType.NVarChar).Value = dto.IDDviTHien ?? "";
                cmd.Parameters.Add("@Nghe", SqlDbType.NVarChar).Value = dto.Nghe ?? "";
                cmd.Parameters.Add("@IDDViGuiMau", SqlDbType.NVarChar).Value = dto.IDDViGuiMau ?? "";
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar).Value = dto.Diachi ?? "";
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.VarChar).Value = dto.SoTieuBan ?? "";
                cmd.Parameters.Add("@ChatBP", SqlDbType.NVarChar).Value = dto.ChatBP ?? "";
                cmd.Parameters.Add("@DienThoai", SqlDbType.VarChar).Value = dto.DienThoai ?? "";
                cmd.Parameters.Add("@PPMo", SqlDbType.VarChar).Value = dto.PPMo ?? "";
                cmd.Parameters.Add("@Para", SqlDbType.VarChar).Value = dto.Para ?? "";
                cmd.Parameters.Add("@Ver", SqlDbType.VarChar).Value = dto.Ver ?? "";
                cmd.Parameters.Add("@DienGiaiPPMo", SqlDbType.NVarChar).Value = dto.DienGiaiPPMo ?? "";
                cmd.Parameters.Add("@ListMarker", SqlDbType.VarChar).Value = dto.ListMarker ?? "";
                cmd.Parameters.Add("@NguoiNhan", SqlDbType.NVarChar, 500).Value = dto.NguoiNhan ?? "";
                cmd.Parameters.Add("@NguoiGuiMau", SqlDbType.NVarChar, 500).Value =
                    (object)dto.NguoiGuiMau ?? DBNull.Value;
                cmd.Parameters.Add("@OngPhong", SqlDbType.NVarChar, 500).Value =
                    (object)dto.OngPhong ?? DBNull.Value;

                // ====== INT / BIT ======
                cmd.Parameters.Add("@LoaiBN", SqlDbType.Int).Value = ToInt(dto.LoaiBN);
                cmd.Parameters.Add("@NamSinh", SqlDbType.Int).Value = ToInt(dto.NamSinh);
                cmd.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = ToGioiTinh(dto.Gioi);
                cmd.Parameters.Add("@BSiChiDinh", SqlDbType.Int).Value = ToInt(dto.IDBacSiCD);
                cmd.Parameters.Add("@ThanhTien", SqlDbType.Int).Value = dto.ThanhTien;
                cmd.Parameters.Add("@Tuoi", SqlDbType.Int).Value = ToInt(dto.Tuoi);
                cmd.Parameters.Add("@SlgMau", SqlDbType.Int).Value = dto.SlgMau;
                cmd.Parameters.Add("@DDCoDinhMau", SqlDbType.Int).Value = ToInt(dto.DDCoDinhMau);
                cmd.Parameters.Add("@Slg", SqlDbType.Int).Value = ToInt(dto.Slg);
                cmd.Parameters.Add("@DoiTuong", SqlDbType.Int).Value = dto.DoiTuong;
                cmd.Parameters.Add("@DonGia", SqlDbType.Int).Value = dto.DonGia;
                cmd.Parameters.Add("@DoiTac", SqlDbType.Int).Value = dto.IDDoiTac;
                cmd.Parameters.Add("@IDNhanVienSale", SqlDbType.Int).Value = dto.IDNhanVienSale;
                cmd.Parameters.Add("@TyleCK", SqlDbType.Int).Value = dto.TyleCK;
                cmd.Parameters.Add("@SlgLo", SqlDbType.Int).Value = dto.SlgLo;
                cmd.Parameters.Add("@IDMoTang", SqlDbType.Int).Value = dto.IDMoTang;
                cmd.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = dto.IDNoiThucHien;
                cmd.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value = dto.IDKichThuocMau;

                // ====== DATE (VARCHAR NHƯNG PHẢI NULL ĐÚNG CÁCH) ======
                cmd.Parameters.Add("@NgayLayMau", SqlDbType.VarChar)
                    .Value = ToDbNull(dto.NgayLayMau);

                cmd.Parameters.Add("@NgayNhan", SqlDbType.VarChar)
                    .Value = ToDbNull(dto.NgayNhan);

                cmd.Parameters.Add("@NgayGioCDMau", SqlDbType.VarChar)
                    .Value = DBNull.Value; // SP dùng GETDATE()

                cmd.Parameters.Add("@NgayDongTien", SqlDbType.VarChar)
                    .Value = ToDbNull(dto.NgayDongTien);

                cmd.Parameters.Add("@NgayChiDinh", SqlDbType.VarChar)
                    .Value = ToDbNull(dto.NgayChiDinh);

                string sqlDebug = cmd.ToExecutableSql();
                cmd.ExecuteNonQuery();
                UpdateHisMetadata(conn, transaction, dto);
                UpdateViTriLayMau(conn, transaction, dto.SoTieuBan, dto.ViTriLayMau);
                return true;
            }
        }

        #region ===== HELPER =====

        private static int ToInt(string value)
        {
            int.TryParse(value, out int result);
            return result;
        }

        private static bool ToGioiTinh(string gioi)
        {
            if (string.IsNullOrEmpty(gioi)) return false;
            return gioi == "1" || gioi.ToLower() == "nam";
        }

        private static object ToDbNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Trim().ToUpper() == "NULL")
                return DBNull.Value;

            return value;
        }

        private static void UpdateViTriLayMau(SqlConnection connection,
            SqlTransaction transaction, string soTieuBan, string viTriLayMau)
        {
            using (SqlCommand checkCommand = new SqlCommand(
                "SELECT COL_LENGTH('dbo.GPB_NHANMAU', 'ViTriLayMau')",
                connection, transaction))
            {
                object columnLength = checkCommand.ExecuteScalar();
                if (columnLength == null || columnLength == DBNull.Value)
                    return;
            }

            using (SqlCommand updateCommand = new SqlCommand(
                "UPDATE dbo.GPB_NHANMAU SET ViTriLayMau = @ViTriLayMau WHERE SoTieuBan = @SoTieuBan",
                connection, transaction))
            {
                updateCommand.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 50).Value =
                    (object)soTieuBan ?? string.Empty;
                updateCommand.Parameters.Add("@ViTriLayMau", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(viTriLayMau)
                        ? (object)DBNull.Value
                        : viTriLayMau.Trim();
                updateCommand.ExecuteNonQuery();
            }
        }

        private static void UpdateHisMetadata(SqlConnection connection,
            SqlTransaction transaction, TTXacNhanDTO dto)
        {
            if ((!dto.IDChiDinh.HasValue || dto.IDChiDinh.Value <= 0) &&
                string.IsNullOrWhiteSpace(dto.CodeBenhPham)) return;

            using (SqlCommand command = new SqlCommand(@"
UPDATE dbo.GPB_NHANMAU
SET IDChiDinh = @IDChiDinh, CodeBenhPham = @CodeBenhPham
WHERE SoTieuBan = @SoTieuBan;", connection, transaction))
            {
                command.Parameters.Add("@IDChiDinh", SqlDbType.BigInt).Value =
                    dto.IDChiDinh.HasValue && dto.IDChiDinh.Value > 0
                        ? (object)dto.IDChiDinh.Value : DBNull.Value;
                command.Parameters.Add("@CodeBenhPham", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(dto.CodeBenhPham)
                        ? (object)DBNull.Value : dto.CodeBenhPham;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = dto.SoTieuBan;
                command.ExecuteNonQuery();
            }
        }

        #endregion

        /// <summary>
        /// Cập nhật trạng thái yêu cầu đã import sau khi tiếp nhận thành công.
        /// 0 = chưa xác nhận, 1 = đã nhận, 2 = đã có kết quả.
        /// </summary>
        public static Boolean UpdateTrangThaiYeuCau(int idYeuCau, int trangThai, SqlConnection conn)
        {
            using (SqlCommand cmd = new SqlCommand("usp_GPB_DSYEUCAUDVU_UpdateTrangThai", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = idYeuCau;
                cmd.Parameters.Add("@TrangThai", SqlDbType.Int).Value = trangThai;

                if (conn.State != ConnectionState.Open)
                    conn.Open();

                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
            }
        }

        public static Boolean DeleteDaXacNhan(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteDaXacNhanDV ";
            sp += String.Format("'{0}'", @SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }

        public static TrangThaiTiepNhanDTO GetTrangThaiTiepNhan(
            string soTieuBan, SqlConnection conpk)
        {
            using (SqlCommand cmd = new SqlCommand(
                "dbo.usp_GPB_TiepNhan_GetTrangThaiHuyXacNhan", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value =
                    (soTieuBan ?? string.Empty).Trim();

                if (conpk.State != ConnectionState.Open)
                    conpk.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new TrangThaiTiepNhanDTO
                        {
                            SoTieuBan = soTieuBan ?? string.Empty,
                            TonTai = false
                        };
                    }

                    return new TrangThaiTiepNhanDTO
                    {
                        SoTieuBan = Convert.ToString(reader["SoTieuBan"]),
                        IDChiTietChiDinh = reader["IDChiTietChiDinh"] == DBNull.Value
                            ? (long?)null
                            : Convert.ToInt64(reader["IDChiTietChiDinh"]),
                        TonTai = Convert.ToBoolean(reader["TonTai"]),
                        CoKetQua = Convert.ToBoolean(reader["CoKetQua"]),
                        DaPhatHanh = Convert.ToBoolean(reader["DaPhatHanh"])
                    };
                }
            }
        }

        public static bool HuyXacNhanLocal(string soTieuBan,
            long idChiTietChiDinh, SqlConnection conpk)
        {
            DataSet result = HuyXacNhanWithFiles(soTieuBan, idChiTietChiDinh, conpk);
            return result.Tables.Count > 0 && result.Tables[0].Rows.Count == 1 &&
                Convert.ToInt32(result.Tables[0].Rows[0]["KetQua"]) == 1;
        }

        public static DataSet HuyXacNhanWithFiles(string soTieuBan,
            long idChiTietChiDinh, SqlConnection conpk)
        {
            if (conpk == null) throw new ArgumentNullException("conpk");
            bool shouldClose = conpk.State != ConnectionState.Open;
            try
            {
                if (shouldClose) conpk.Open();
                using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TiepNhan_HuyXacNhanLocal", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan.Trim();
                    cmd.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value = idChiTietChiDinh;
                    DataSet result = new DataSet();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) adapter.Fill(result);
                    return result;
                }
            }
            finally
            {
                if (shouldClose) conpk.Close();
            }
        }

        public static DataTable GetMax(int LoaiSo, int Nam, int Thang, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetSoMax ";
            sp += String.Format(" {0},{1},{2}", LoaiSo, Nam, Thang);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        /// <summary>
        /// Lấy danh sách số tiếp theo của các loại số trong GPB_SOMAX.
        /// Chỉ dùng để hiển thị cảnh báo/preview, không dùng để cấp số chính thức.
        /// </summary>
        public static DataTable GetDanhSachSoTiepTheo(SqlConnection conpk)
        {
            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand("usp_GPB_GetDanhSachSoTiepTheo", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (conpk.State != ConnectionState.Open)
                    conpk.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public static Boolean UpdateMax(int Loai , int Nam, int Thang, long Max, SqlConnection conpk)
        {
            return UpdateMax(Loai, Nam, Thang, Max, conpk, null);
        }

        private static Boolean UpdateMax(int loai, int nam, int thang, long max,
            SqlConnection conn, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("usp_GPB_UpdateSoMax", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@LoaiSo", SqlDbType.Int).Value = loai;
                cmd.Parameters.Add("@Nam", SqlDbType.Int).Value = nam;
                cmd.Parameters.Add("@Thang", SqlDbType.Int).Value = thang;
                cmd.Parameters.Add("@SoMax", SqlDbType.BigInt).Value = max;

                if (conn.State != ConnectionState.Open)
                    conn.Open();

                cmd.ExecuteNonQuery();
                return true;
            }
        }

        private static bool KiemTraSoTiepTheo(int loai, int nam, long soTiepTheo,
            SqlConnection conn, SqlTransaction transaction)
        {
            const string sql = @"
SELECT CASE
           WHEN Nam = @Nam THEN SoMax + 1
           ELSE 1
       END
FROM dbo.GPB_SOMAX WITH (UPDLOCK, HOLDLOCK)
WHERE LoaiSo = @LoaiSo;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, transaction))
            {
                cmd.Parameters.Add("@LoaiSo", SqlDbType.Int).Value = loai;
                cmd.Parameters.Add("@Nam", SqlDbType.Int).Value = nam;
                object current = cmd.ExecuteScalar();
                long expected = current == null || current == DBNull.Value
                    ? 1L
                    : Convert.ToInt64(current);
                return soTiepTheo == expected;
            }
        }

        /// <summary>
        /// Khóa và resolve lại cấu hình số tiêu bản đang hiệu lực. Thứ tự ưu tiên
        /// giống dbo.usp_GPB_LOAI_Resolve: cấu hình cụ thể được ưu tiên hơn wildcard.
        /// </summary>
        private static bool KiemTraCauHinhSoTieuBan(
            TTXacNhanDTO dto, int loai, int idCauHinhSTB,
            string formatSTB, int lengSTB,
            SqlConnection conn, SqlTransaction transaction)
        {
            const string sql = @"
SELECT TOP (1)
       l.IDLoai,
       c.IDCauHinhSTB,
       c.FormatSTB,
       c.LengSTB
FROM dbo.GPB_DICHVU AS d WITH (UPDLOCK, HOLDLOCK)
INNER JOIN dbo.GPB_LOAI AS l WITH (UPDLOCK, HOLDLOCK)
    ON l.IDLoai = d.IDLoaiDVu
INNER JOIN dbo.GPB_LOAI_CAUHINH_STB AS c WITH (UPDLOCK, HOLDLOCK)
    ON c.IDLoai = l.IDLoai
WHERE d.DVuCode = @DVuCode
  AND ISNULL(d.Xoa, 0) = 0
  AND ISNULL(l.TrangThai, 0) = 0
  AND c.TrangThai = 0
  AND (c.IDNoiThucHien IS NULL OR c.IDNoiThucHien = @IDNoiThucHien)
  AND (c.IDKichThuocMau IS NULL OR c.IDKichThuocMau = @IDKichThuocMau)
ORDER BY
    (CASE WHEN c.IDNoiThucHien IS NULL THEN 0 ELSE 1 END
     + CASE WHEN c.IDKichThuocMau IS NULL THEN 0 ELSE 1 END) DESC,
    c.IDCauHinhSTB;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, transaction))
            {
                cmd.Parameters.Add("@DVuCode", SqlDbType.VarChar, 100).Value =
                    dto.DVuCode ?? string.Empty;
                cmd.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value =
                    dto.IDNoiThucHien > 0
                        ? (object)dto.IDNoiThucHien
                        : DBNull.Value;
                cmd.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value =
                    dto.IDKichThuocMau > 0
                        ? (object)dto.IDKichThuocMau
                        : DBNull.Value;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    int currentLoai = Convert.ToInt32(reader["IDLoai"]);
                    int currentCauHinh = Convert.ToInt32(reader["IDCauHinhSTB"]);
                    int currentLength = Convert.ToInt32(reader["LengSTB"]);
                    string currentFormat = Convert.ToString(reader["FormatSTB"]);

                    return currentLoai == loai
                        && currentCauHinh == idCauHinhSTB
                        && currentLength == lengSTB
                        && string.Equals(
                            (currentFormat ?? string.Empty).Trim(),
                            (formatSTB ?? string.Empty).Trim(),
                            StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        //public static Boolean Upd_TT_BenhNhan(TTXacNhanDTO tt, SqlConnection conpk)
        //{
        //    bool ok = false;

        //    string sp = "usp_GPB_Upd_DaXacNhan ";
        //    sp += String.Format(" {0},{1},{2},{3},{4}"
        //                        + ",{5},{6},{7},{8},{9}"
        //                        + ",{10},{11},{12},{13},{14}"
        //                        + ",{15},{16},{17},{18},{19}"
        //                        + ",{20},{21},{22},{23},{24}"
        //                        + ",{25},{26},{27},{28},{29}"
        //                        + ",{30},{31},{32}",
        //        tt.HoTen, tt.NamSinh, tt.Gioi, tt.NgayLayMau, tt.NgayNhan
        //        , tt.ChuanDoan, tt.DViChiDinh, tt.PTVien, tt.DVuCode, tt.IDBacSiCD
        //        , tt.Nghe, tt.IDDViGuiMau, tt.ThanhTien, tt.Diachi, tt.SoTieuBan
        //        , tt.Tuoi, tt.ChatBP, tt.DienThoai, tt.NgayGioCDMau, tt.SlgMau
        //        , tt.DDCoDinhMau,tt.SoBN, tt.SoHS, tt.SoNV, tt.PPMo, tt.Para
        //        , tt.DoiTuong, tt.DonGia,tt.IDDoiTac,tt.Ver
        //        , tt.IDNhanVienSale, tt.TyleCK, tt.DienGiaiPPMo, tt.SlgLo, tt.IDMoTang);
        //    ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

        //    return ok;
        //}
        public static bool Upd_TT_BenhNhan(TTXacNhanDTO tt, SqlConnection conpk)
        {
            using (SqlCommand cmd = new SqlCommand("usp_GPB_Upd_DaXacNhan", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ===== STRING / NVARCHAR =====
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 150).Value = tt.HoTen ?? "";
                cmd.Parameters.Add("@ChuanDoan", SqlDbType.NVarChar, 900).Value = tt.ChuanDoan ?? "";
                cmd.Parameters.Add("@DViChiDinh", SqlDbType.NVarChar, 900).Value = tt.DViChiDinh ?? "";
                cmd.Parameters.Add("@PTVien", SqlDbType.NVarChar, 50).Value = tt.PTVien ?? "";
                cmd.Parameters.Add("@DVuCode", SqlDbType.VarChar, 30).Value = tt.DVuCode ?? "";
                cmd.Parameters.Add("@Nghe", SqlDbType.NVarChar, 50).Value = tt.Nghe ?? "";
                cmd.Parameters.Add("@IDDViGuiMau", SqlDbType.NVarChar, 50).Value = tt.IDDViGuiMau ?? "";
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 850).Value = tt.Diachi ?? "";
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = tt.SoTieuBan ?? "";
                cmd.Parameters.Add("@ChatBP", SqlDbType.NVarChar, 1050).Value = tt.ChatBP ?? "";
                cmd.Parameters.Add("@DienThoai", SqlDbType.VarChar, 22).Value = tt.DienThoai ?? "";
                cmd.Parameters.Add("@PPMo", SqlDbType.VarChar, 50).Value = tt.PPMo ?? "";
                cmd.Parameters.Add("@Para", SqlDbType.VarChar, 10).Value = tt.Para ?? "";
                cmd.Parameters.Add("@Ver", SqlDbType.VarChar, 550).Value = tt.Ver ?? "TEST";
                cmd.Parameters.Add("@DienGiaiPPMo", SqlDbType.NVarChar, 500).Value = tt.DienGiaiPPMo ?? "";
                cmd.Parameters.Add("@NguoiNhan", SqlDbType.NVarChar, 500).Value = tt.NguoiNhan ?? "";
                cmd.Parameters.Add("@NguoiGuiMau", SqlDbType.NVarChar, 500).Value =
                    (object)tt.NguoiGuiMau ?? DBNull.Value;
                cmd.Parameters.Add("@OngPhong", SqlDbType.NVarChar, 500).Value =
                    (object)tt.OngPhong ?? DBNull.Value;
                cmd.Parameters.Add("@ListMarker", SqlDbType.VarChar, 500).Value = tt.ListMarker ?? "";
                cmd.Parameters.Add("@ViTriLayMau", SqlDbType.NVarChar, 500).Value = tt.ViTriLayMau ?? "";

                // ===== INT / BIT =====
                cmd.Parameters.Add("@NamSinh", SqlDbType.Int).Value = ToInt(tt.NamSinh);
                cmd.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = ToGioiTinh(tt.Gioi);
                cmd.Parameters.Add("@BSiChiDinh", SqlDbType.Int).Value = ToInt(tt.IDBacSiCD);
                cmd.Parameters.Add("@SoTien", SqlDbType.Int).Value = tt.ThanhTien;
                cmd.Parameters.Add("@Tuoi", SqlDbType.Int).Value = ToInt(tt.Tuoi);
                cmd.Parameters.Add("@SlgMau", SqlDbType.Int).Value = tt.SlgMau;
                cmd.Parameters.Add("@DDCoDinhMau", SqlDbType.Int).Value = ToInt(tt.DDCoDinhMau);
                cmd.Parameters.Add("@DoiTuong", SqlDbType.Int).Value = tt.DoiTuong;
                cmd.Parameters.Add("@DonGia", SqlDbType.Int).Value = tt.DonGia;
                cmd.Parameters.Add("@DoiTac", SqlDbType.Int).Value = tt.IDDoiTac;
                cmd.Parameters.Add("@IDNhanVienSale", SqlDbType.Int).Value = tt.IDNhanVienSale;
                cmd.Parameters.Add("@TyleCK", SqlDbType.Int).Value = tt.TyleCK;
                cmd.Parameters.Add("@SlgLo", SqlDbType.Int).Value = tt.SlgLo;
                cmd.Parameters.Add("@IDMoTang", SqlDbType.Int).Value = tt.IDMoTang;
                cmd.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value = tt.IDNoiThucHien;
                cmd.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value = tt.IDKichThuocMau;

                // ===== KEY =====
                cmd.Parameters.Add("@SoBN", SqlDbType.VarChar, 20).Value = tt.SoBN ?? "";
                cmd.Parameters.Add("@SoHS", SqlDbType.VarChar, 20).Value = tt.SoHS ?? "";
                cmd.Parameters.Add("@SoNhapVien", SqlDbType.VarChar, 20).Value = tt.SoNV ?? "";

                // ===== DATE (VARCHAR nhưng NULL chuẩn) =====
                cmd.Parameters.Add("@NgayLayMau", SqlDbType.VarChar, 30).Value = ToDbNull(tt.NgayLayMau);
                cmd.Parameters.Add("@NgayNhan", SqlDbType.VarChar, 30).Value = ToDbNull(tt.NgayNhan);
                cmd.Parameters.Add("@NgayGioCDMau", SqlDbType.VarChar, 50).Value = ToDbNull(tt.NgayGioCDMau);

                if (conpk.State != ConnectionState.Open)
                    conpk.Open();

                cmd.ExecuteNonQuery();
                return true;
            }
        }


        public static Boolean del_KQPAP(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteDaXacNhanDV ";
            sp += String.Format("'{0}'", @SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }
    }
}
