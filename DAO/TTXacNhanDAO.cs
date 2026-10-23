// File: DAO/TTXacNhanDAO.cs
// Version: v2026.10.18.4
// Updated: 2026-10-18
// Changes: Save the shared note atomically during receiving confirmation/update; preserve legacy callers.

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
        public static bool XacNhanMauV2(TTXacNhanDTO dto, SqlConnection connection)
        {
            if (dto == null) throw new ArgumentNullException("dto");
            if (connection.State != ConnectionState.Open) connection.Open();
            string preview = dto.SoTieuBan;
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    using (var gate = new SqlCommand("dbo.usp_GPB_STB_KhoaCapSo_V2", connection, transaction))
                    {
                        gate.CommandType = CommandType.StoredProcedure;
                        gate.ExecuteNonQuery();
                    }
                    if (dto.IDChiTietChiDinh.HasValue && dto.IDChiTietChiDinh.Value > 0)
                    {
                        using (var existing = new SqlCommand("dbo.usp_GPB_NhanMau_ByHIS_V2", connection, transaction))
                        {
                            existing.CommandType = CommandType.StoredProcedure;
                            existing.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value = dto.IDChiTietChiDinh.Value;
                            bool found;
                            using (SqlDataReader reader = existing.ExecuteReader())
                            {
                                found = reader.Read();
                                if (found)
                                {
                                    dto.SoTieuBan = Convert.ToString(reader["SoTieuBan"]);
                                    dto.IDDichVuConV2 = reader["IDDichVuConV2"] == DBNull.Value ? 0 : Convert.ToInt32(reader["IDDichVuConV2"]);
                                    dto.MaDichVuConV2 = Convert.ToString(reader["MaDichVuConV2"]);
                                    dto.IDLoaiDichVuV2 = reader["IDLoaiDichVuV2"] == DBNull.Value ? 0 : Convert.ToInt32(reader["IDLoaiDichVuV2"]);
                                    dto.NamCapSo = reader["NamCapSoV2"] == DBNull.Value ? 0 : Convert.ToInt32(reader["NamCapSoV2"]);
                                    dto.SoThuTuCapSo = reader["SoThuTuCapSoV2"] == DBNull.Value ? 0 : Convert.ToInt64(reader["SoThuTuCapSoV2"]);
                                    dto.FormatSTBCapSo = Convert.ToString(reader["MauSoTieuBanV2"]);
                                    dto.MaDaySoCapSo = Convert.ToString(reader["MaDaySo"]);
                                }
                            }
                            if (found) { transaction.Commit(); return true; }
                        }
                    }
                    // Resume an existing HIS receipt before requiring an active default for a new receipt.
                    if (dto.IDDichVuConV2 <= 0)
                    {
                        using (var children = new SqlCommand("dbo.usp_GPB_DICHVU_CON_Get_V2", connection, transaction))
                        {
                            children.CommandType = CommandType.StoredProcedure;
                            children.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = dto.DVuCode ?? string.Empty;
                            using (SqlDataReader reader = children.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException(
                                    "Dịch vụ HIS chưa có dịch vụ con V2 được cấu hình và đang sử dụng.");
                                dto.IDDichVuConV2 = Convert.ToInt32(reader["IDDichVuConV2"]);
                            }
                        }
                    }
                    using (var allocate = new SqlCommand("dbo.usp_GPB_STB_CapSo_V2", connection, transaction))
                    {
                        allocate.CommandType = CommandType.StoredProcedure;
                        allocate.Parameters.Add("@IDDichVuConV2", SqlDbType.Int).Value = dto.IDDichVuConV2;
                        allocate.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = dto.DVuCode ?? string.Empty;
                        allocate.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName ?? string.Empty;
                        using (SqlDataReader reader = allocate.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("Không nhận được số tiêu bản V2.");
                            dto.SoTieuBan = Convert.ToString(reader["SoTieuBan"]);
                            dto.MaDichVuConV2 = Convert.ToString(reader["MaDichVuCon"]);
                            dto.IDLoaiDichVuV2 = Convert.ToInt32(reader["IDLoaiV2"]);
                            dto.NamCapSo = Convert.ToInt32(reader["Nam"]);
                            dto.SoThuTuCapSo = Convert.ToInt64(reader["SoTiepTheo"]);
                            dto.MaDaySoCapSo = Convert.ToString(reader["MaDaySo"]);
                            dto.FormatSTBCapSo = Convert.ToString(reader["FormatSTB"]);
                        }
                    }
                    if (!InsertDaXacNhan(dto, connection, transaction))
                        throw new InvalidOperationException("Không ghi được nhận mẫu V2.");
                    SaveDichVuConV2(dto, true, connection, transaction);
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    dto.SoTieuBan = preview;
                    dto.SoThuTuCapSo = 0;
                    throw;
                }
            }
        }

        private static void SaveDichVuConV2(TTXacNhanDTO dto, bool isNew,
            SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = new SqlCommand("dbo.usp_GPB_NhanMau_DichVuCon_Save_V2", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = dto.SoTieuBan ?? string.Empty;
                command.Parameters.Add("@IDDichVuConV2", SqlDbType.Int).Value = dto.IDDichVuConV2;
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 20).Value = dto.DVuCode ?? string.Empty;
                command.Parameters.Add("@IsNew", SqlDbType.Bit).Value = isNew;
                command.ExecuteNonQuery();
            }
        }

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
            return XacNhanMau(dto, 0, 0, 0, 0, true, conn);
        }

        /// <summary>
        /// Ghi nhận mẫu và cập nhật số lớn nhất trong cùng một transaction.
        /// Nếu INSERT nhận mẫu hoặc cập nhật số thất bại thì toàn bộ transaction bị rollback.
        /// </summary>
        public static Boolean XacNhanMau(TTXacNhanDTO dto, int loai,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conn)
        {
            return XacNhanMauV2(dto, conn);
        }

        public static Boolean XacNhanMau(TTXacNhanDTO dto, int loai,
            int idCauHinhSTB, string formatSTB, int lengSTB,
            int nam, int thang, long max, bool capNhatSoMax, SqlConnection conn)
        {
            return XacNhanMauV2(dto, conn);
        }



        private static Boolean InsertDaXacNhan(TTXacNhanDTO dto, SqlConnection conn,
            SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("usp_GPB_InsertDaXacNhan_V2", conn))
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
                cmd.Parameters.Add("@BSiChiDinh", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(dto.IDBacSiCD) ? (object)DBNull.Value : dto.IDBacSiCD.Trim();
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
                NhanMauBoSungDAO.SaveGhiChuNoiBo(dto.SoTieuBan, dto.GhiChuNoiBo, conn, transaction);
                ResultClinicalInfoDAO.SaveNguoiLayMau(dto.SoTieuBan, dto.NguoiLayMau, conn, transaction);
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
                string.IsNullOrWhiteSpace(dto.CodeBenhPham) &&
                string.IsNullOrWhiteSpace(dto.SoPhieuYeuCau)) return;

            using (SqlCommand command = new SqlCommand(@"
UPDATE dbo.GPB_NHANMAU
SET IDChiDinh = @IDChiDinh, CodeBenhPham = @CodeBenhPham,
    SoPhieuYeuCau = @SoPhieuYeuCau
WHERE SoTieuBan = @SoTieuBan;", connection, transaction))
            {
                command.Parameters.Add("@IDChiDinh", SqlDbType.BigInt).Value =
                    dto.IDChiDinh.HasValue && dto.IDChiDinh.Value > 0
                        ? (object)dto.IDChiDinh.Value : DBNull.Value;
                command.Parameters.Add("@CodeBenhPham", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(dto.CodeBenhPham)
                        ? (object)DBNull.Value : dto.CodeBenhPham;
                command.Parameters.Add("@SoPhieuYeuCau", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(dto.SoPhieuYeuCau)
                        ? (object)DBNull.Value : dto.SoPhieuYeuCau;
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
            if (conpk.State != ConnectionState.Open) conpk.Open();
            // Older callers may not carry the new DTO properties. Recover the immutable saved identity.
            if (tt.IDDichVuConV2 <= 0)
            {
                DataTable saved = DichVuConV2DAO.GetNhanMau(tt.SoTieuBan, conpk);
                if (saved.Rows.Count > 0 && string.Equals(Convert.ToString(saved.Rows[0]["DVuCode"]),
                    tt.DVuCode, StringComparison.OrdinalIgnoreCase))
                    tt.IDDichVuConV2 = saved.Rows[0]["IDDichVuConV2"] == DBNull.Value ? 0 :
                        Convert.ToInt32(saved.Rows[0]["IDDichVuConV2"]);
            }
            using (SqlTransaction transaction = conpk.BeginTransaction())
            {
                try
                {
                    SaveDichVuConV2(tt, false, conpk, transaction);
            using (SqlCommand cmd = new SqlCommand("usp_GPB_Upd_DaXacNhan_V2", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;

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
                cmd.Parameters.Add("@BSiChiDinh", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(tt.IDBacSiCD) ? (object)DBNull.Value : tt.IDBacSiCD.Trim();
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
                NhanMauBoSungDAO.SaveGhiChuNoiBo(tt.SoTieuBan, tt.GhiChuNoiBo, conpk, transaction);
                ResultClinicalInfoDAO.SaveNguoiLayMau(tt.SoTieuBan, tt.NguoiLayMau, conpk, transaction);
                transaction.Commit();
                return true;
            }
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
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
