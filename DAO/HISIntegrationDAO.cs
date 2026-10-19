// File: DAO/HISIntegrationDAO.cs
// Version: v2026.10.18.1
// Updated: 2026-10-18
// Changes: Preserve HIS root identities and GPB child settings by updating services in place during synchronization.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class HISIntegrationDAO
    {
        private const int CommandTimeoutSeconds = 120;

        public static void ValidateDigitalSignaturePublishConnection(SqlConnection hisConnection)
        {
            EnsureHisConnection(hisConnection);
            EnsureHisProcedure("dbo.HIS_GPB_CapNhatURL_PDFKySo", hisConnection);
            EnsureHisProcedure("dbo.HIS_GPB_HoanThanhKetQua", hisConnection);
        }

        public static DataTable GetDanhSachChiDinh(
            DateTime tuNgay, DateTime denNgay, SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "HIS_GPB_GetDanhSachChiDinh", hisConnection))
            {
                command.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value = tuNgay;
                command.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value = denNgay;
                return Fill(command);
            }
        }

        public static DataTable GetDanhMuc(string action, SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "HIS_GPB_GetDanhMuc", hisConnection))
            {
                command.Parameters.Add("@Action", SqlDbType.VarChar, 100).Value = action;
                return Fill(command);
            }
        }

        public static void XacNhanDichVu(
            int idChiTietChiDinh,
            DateTime thoiGianXacNhan,
            int nguoiXacNhan,
            SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "dbo.HIS_GPB_XacNhanDichVu", hisConnection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.Int).Value = idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianXacNhan", SqlDbType.DateTime).Value = thoiGianXacNhan;
                command.Parameters.Add("@NguoiXacNhan", SqlDbType.Int).Value = nguoiXacNhan;
                SqlParameter success = command.Parameters.Add("@Success", SqlDbType.Bit);
                success.Direction = ParameterDirection.Output;
                SqlParameter message = command.Parameters.Add("@Message", SqlDbType.NVarChar, 50);
                message.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                EnsureHisSuccess("HIS_GPB_XacNhanDichVu", success, message, null);
            }
        }

        public static void HuyXacNhanDichVu(
            int idChiTietChiDinh,
            DateTime thoiGianHuyXacNhan,
            int nguoiHuyXacNhan,
            SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "dbo.HIS_GPB_HuyXacNhanDichVu", hisConnection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.Int).Value =
                    idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianHuyXacNhan", SqlDbType.DateTime).Value =
                    thoiGianHuyXacNhan;
                command.Parameters.Add("@NguoiHuyXacNhan", SqlDbType.Int).Value =
                    nguoiHuyXacNhan;
                SqlParameter success = command.Parameters.Add("@Success", SqlDbType.Bit);
                success.Direction = ParameterDirection.Output;
                SqlParameter message = command.Parameters.Add("@Message", SqlDbType.NVarChar, 50);
                message.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                EnsureHisSuccess("HIS_GPB_HuyXacNhanDichVu", success, message, null);
            }
        }

        public static void XoaKetQua(
            int idChiTietChiDinh,
            DateTime thoiGianKetQua,
            int maBacSiKetLuan,
            SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand("dbo.HIS_GPB_XoaKetQua", hisConnection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.Int).Value = idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianKetQua", SqlDbType.DateTime).Value = thoiGianKetQua;
                command.Parameters.Add("@MaBacSiKetLuan", SqlDbType.Int).Value = maBacSiKetLuan;
                SqlParameter success = command.Parameters.Add("@Success", SqlDbType.Bit);
                success.Direction = ParameterDirection.Output;
                SqlParameter message = command.Parameters.Add("@Message", SqlDbType.NVarChar, 50);
                message.Direction = ParameterDirection.Output;
                SqlParameter error = command.Parameters.Add("@Error", SqlDbType.NVarChar, 4000);
                error.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                EnsureHisSuccess("HIS_GPB_XoaKetQua", success, message, error);
            }
        }

        private static void EnsureHisSuccess(
            string procedure, SqlParameter success, SqlParameter message, SqlParameter error)
        {
            if (success.Value != null && success.Value != DBNull.Value &&
                Convert.ToBoolean(success.Value))
                return;

            string detail = error == null || error.Value == DBNull.Value
                ? string.Empty : Convert.ToString(error.Value);
            if (string.IsNullOrWhiteSpace(detail))
                detail = message.Value == DBNull.Value
                    ? string.Empty : Convert.ToString(message.Value);
            throw new InvalidOperationException(procedure + " không thành công. " +
                (string.IsNullOrWhiteSpace(detail) ? "HIS không trả về lý do." : detail));
        }

        public static void HoanThanhKetQua(
            int idChiTietChiDinh,
            DateTime thoiGianKetQua,
            int maBacSiKetLuan,
            SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "dbo.HIS_GPB_HoanThanhKetQua", hisConnection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.Int).Value = idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianKetQua", SqlDbType.DateTime).Value = thoiGianKetQua;
                command.Parameters.Add("@MaBacSiKetLuan", SqlDbType.Int).Value = maBacSiKetLuan;
                SqlParameter success = command.Parameters.Add("@Success", SqlDbType.Bit);
                success.Direction = ParameterDirection.Output;
                SqlParameter message = command.Parameters.Add("@Message", SqlDbType.NVarChar, 50);
                message.Direction = ParameterDirection.Output;
                SqlParameter error = command.Parameters.Add("@Error", SqlDbType.NVarChar, 4000);
                error.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                EnsureHisSuccess("HIS_GPB_HoanThanhKetQua", success, message, error);
            }
        }

        public static void CapNhatURLPdfKySo(
            int idChiDinh,
            int idChiTietChiDinh,
            int nguoiTao,
            string fileSigned,
            string ghiChuHuy,
            bool trangThai,
            SqlConnection hisConnection)
        {
            EnsureOpen(hisConnection);
            using (SqlCommand command = CreateHisCommand(
                "dbo.HIS_GPB_CapNhatURL_PDFKySo", hisConnection))
            {
                command.Parameters.Add("@IDChiDinh", SqlDbType.Int).Value = idChiDinh;
                command.Parameters.Add("@IDChiDinhChiTiet", SqlDbType.Int).Value = idChiTietChiDinh;
                command.Parameters.Add("@NguoiTao", SqlDbType.Int).Value = nguoiTao;
                command.Parameters.Add("@FileSigned", SqlDbType.NVarChar, 500).Value = fileSigned;
                command.Parameters.Add("@GhiChuHuy", SqlDbType.NVarChar, 1000).Value =
                    string.IsNullOrWhiteSpace(ghiChuHuy) ? (object)DBNull.Value : ghiChuHuy;
                command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;
                SqlParameter success = command.Parameters.Add("@Success", SqlDbType.Bit);
                success.Direction = ParameterDirection.Output;
                SqlParameter message = command.Parameters.Add("@Message", SqlDbType.NVarChar, 50);
                message.Direction = ParameterDirection.Output;
                SqlParameter error = command.Parameters.Add("@Error", SqlDbType.NVarChar, 4000);
                error.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                EnsureHisSuccess("HIS_GPB_CapNhatURL_PDFKySo", success, message, error);
            }
        }

        public static DataTable GetDichVuLocal(SqlConnection localConnection)
        {
            const string sql = @"
SELECT d.DVuCode, d.TenDVu, d.IDDDCoDinh, d.IDLoaiDVu,
       ISNULL((SELECT TOP 1 bg.GiaDVu
               FROM dbo.GPB_BangGiaDVu bg
               WHERE bg.DVuCode = d.DVuCode AND bg.IDDoiTac = 100
               ORDER BY bg.ApDung DESC, bg.BatDau DESC, bg.IDGia DESC), 0) AS GiaDVu
FROM dbo.GPB_DICHVU d;";

            using (SqlCommand command = new SqlCommand(sql, localConnection))
            {
                EnsureOpen(localConnection);
                return Fill(command);
            }
        }

        public static string GetSoTieuBanDaTiepNhan(long idChiTietChiDinh, SqlConnection localConnection)
        {
            const string sql = @"
SELECT TOP 1 SoTieuBan
FROM dbo.GPB_NHANMAU
WHERE IDChiTietChiDinh = @IDChiTietChiDinh;";

            using (SqlCommand command = new SqlCommand(sql, localConnection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value = idChiTietChiDinh;
                EnsureOpen(localConnection);
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? string.Empty : Convert.ToString(result);
            }
        }

        public static long? GetIDChiTietChiDinh(string soTieuBan, SqlConnection localConnection)
        {
            const string sql = @"
SELECT TOP 1 IDChiTietChiDinh
FROM dbo.GPB_NHANMAU
WHERE SoTieuBan = @SoTieuBan AND IDChiTietChiDinh IS NOT NULL;";

            using (SqlCommand command = new SqlCommand(sql, localConnection))
            {
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan ?? string.Empty;
                EnsureOpen(localConnection);
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? (long?)null : Convert.ToInt64(result);
            }
        }

        // Compatibility API for BUS versions that still resolve the concluding doctor.
        // Reads the GPB result using the local connection; does not update HIS or delete data.
        public static string GetMaBacSiKetLuan(
            string soTieuBan, int lanKetQua, SqlConnection localConnection)
        {
            if (lanKetQua != 0 && lanKetQua != 2 && lanKetQua != 3)
                throw new ArgumentException("Loại kết quả không hợp lệ.");

            const string papSql = @"
SELECT TOP (1) BSTH FROM dbo.GPB_KQBENHPAP
WHERE SoTieuBan = @SoTieuBan;";
            const string gpbSql = @"
SELECT TOP (1) IDBacSiTH FROM dbo.GPB_KETQUAGPB
WHERE SoTieuBan = @SoTieuBan
  AND (Lan = @LanKetQua OR (@LanKetQua = 2 AND Lan = 1))
ORDER BY CASE WHEN Lan = @LanKetQua THEN 0 ELSE 1 END;";

            using (SqlCommand command = new SqlCommand(
                lanKetQua == 0 ? papSql : gpbSql, localConnection))
            {
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 100).Value = soTieuBan;
                if (lanKetQua != 0)
                    command.Parameters.Add("@LanKetQua", SqlDbType.Int).Value = lanKetQua;
                EnsureOpen(localConnection);
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value
                    ? string.Empty : Convert.ToString(result);
            }
        }

        public static HISSyncResultDTO DongBoBacSi(IEnumerable<HISBacSiDTO> items, SqlConnection localConnection)
        {
            HISSyncResultDTO result = new HISSyncResultDTO();
            EnsureOpen(localConnection);

            using (SqlTransaction transaction = localConnection.BeginTransaction())
            {
                try
                {
                    result.DaXoa = DeleteDanhMucCu(
                        "DELETE dbo.utb_DM_BacSi_BV WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        localConnection, transaction);

                    foreach (HISBacSiDTO item in items)
                    {
                        result.TongSo++;
                        if (string.IsNullOrWhiteSpace(item.MaBacSi))
                        {
                            result.BoQua++;
                            continue;
                        }

                        if (ExecuteBacSiUpsert(item, localConnection, transaction)) result.ThemMoi++;
                        else result.CapNhat++;
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return result;
        }

        public static HISSyncResultDTO DongBoNhanVienTuBacSi(
            IEnumerable<HISBacSiDTO> items, SqlConnection localConnection)
        {
            HISSyncResultDTO result = new HISSyncResultDTO();
            EnsureOpen(localConnection);

            using (SqlTransaction transaction = localConnection.BeginTransaction())
            {
                try
                {
                    foreach (HISBacSiDTO item in items)
                    {
                        result.TongSo++;
                        string maNhanVien = (item.MaNhanVien ?? string.Empty).Trim();
                        string hoTen = (item.HoTen ?? string.Empty).Trim();

                        // GPB_DM_NHANVIEN.MaNhanVien hiện có độ dài tối đa 10 ký tự.
                        // Không tự cắt mã để tránh tạo trùng hoặc sai định danh nhân viên.
                        if (maNhanVien.Length == 0 || maNhanVien.Length > 10 ||
                            hoTen.Length == 0)
                        {
                            result.BoQua++;
                            continue;
                        }

                        if (hoTen.Length > 80)
                            hoTen = hoTen.Substring(0, 80);

                        if (ExecuteNhanVienUpsert(
                                maNhanVien, hoTen, localConnection, transaction))
                            result.ThemMoi++;
                        else
                            result.CapNhat++;
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return result;
        }

        public static HISSyncResultDTO DongBoKhoaPhong(IEnumerable<HISKhoaPhongDTO> items, SqlConnection localConnection)
        {
            HISSyncResultDTO result = new HISSyncResultDTO();
            EnsureOpen(localConnection);

            using (SqlTransaction transaction = localConnection.BeginTransaction())
            {
                try
                {
                    result.DaXoa = DeleteDanhMucCu(
                        "DELETE dbo.GPB_DVGUIMAU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        localConnection, transaction);

                    foreach (HISKhoaPhongDTO item in items)
                    {
                        result.TongSo++;
                        if (string.IsNullOrWhiteSpace(item.MaKhoaPhong))
                        {
                            result.BoQua++;
                            continue;
                        }

                        if (ExecuteKhoaPhongUpsert(item, localConnection, transaction)) result.ThemMoi++;
                        else result.CapNhat++;
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return result;
        }

        public static HISSyncResultDTO DongBoDichVu(IEnumerable<HISDichVuDTO> items, SqlConnection localConnection)
        {
            HISSyncResultDTO result = new HISSyncResultDTO();
            EnsureOpen(localConnection);

            using (SqlTransaction transaction = localConnection.BeginTransaction())
            {
                try
                {
                    Dictionary<string, int?> loaiDichVuCu = LoadNullableIntByCode(
                        "SELECT DVuCode, IDLoaiDVu FROM dbo.GPB_DICHVU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        "DVuCode", "IDLoaiDVu", localConnection, transaction);
                    Dictionary<string, int?> dungDichCu = LoadNullableIntByCode(
                        "SELECT DVuCode, IDDDCoDinh FROM dbo.GPB_DICHVU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        "DVuCode", "IDDDCoDinh", localConnection, transaction);

                    Dictionary<string, int?> noiThucHienCu = LoadNullableIntByCode(
                        "SELECT DVuCode, IDNoiThucHien FROM dbo.GPB_DICHVU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        "DVuCode", "IDNoiThucHien", localConnection, transaction);

                    Dictionary<string, int?> kichThuocMauCu = LoadNullableIntByCode(
                        "SELECT DVuCode, IDKichThuocMauMacDinh FROM dbo.GPB_DICHVU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        "DVuCode", "IDKichThuocMauMacDinh", localConnection, transaction);

                    // Preserve locally configured staining defaults before HIS replaces its catalog rows.
                    DataTable hoaChatNhuomCu = new DataTable();
                    using (var command = new SqlCommand(
                        "SELECT DVuCode, IDMarkerMacDinh FROM dbo.GPB_DICHVU WHERE NgayDongBoHIS IS NOT NULL OR TrangThaiHIS IS NOT NULL;",
                        localConnection, transaction))
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(hoaChatNhuomCu);
                    }
                    var markerByCode = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    foreach (DataRow row in hoaChatNhuomCu.Rows)
                        markerByCode[Convert.ToString(row["DVuCode"])] = row["IDMarkerMacDinh"];

                    // Preserve parent keys and all child settings during HIS synchronization.
                    using (var prepare = new SqlCommand("dbo.usp_GPB_HIS_PrepareDichVuSync_V2", localConnection, transaction))
                    {
                        prepare.CommandType = CommandType.StoredProcedure;
                        prepare.ExecuteNonQuery();
                    }
                    result.DaXoa = 0;

                    foreach (HISDichVuDTO item in items)
                    {
                        result.TongSo++;
                        if (string.IsNullOrWhiteSpace(item.MaDichVu))
                        {
                            result.BoQua++;
                            continue;
                        }

                        int? value;
                        if (loaiDichVuCu.TryGetValue(item.MaDichVu, out value))
                            item.IDLoaiDVuLocal = value;
                        if (dungDichCu.TryGetValue(item.MaDichVu, out value))
                            item.IDDDCoDinhLocal = value;

                        if (ExecuteDichVuUpsert(item, localConnection, transaction)) result.ThemMoi++;
                        else result.CapNhat++;
                        if (kichThuocMauCu.TryGetValue(item.MaDichVu, out value))
                        {
                            using (var setSize = new SqlCommand(
                                "UPDATE dbo.GPB_DICHVU SET IDKichThuocMauMacDinh=@Size WHERE DVuCode=@Code",
                                localConnection, transaction))
                            {
                                setSize.Parameters.Add("@Size", SqlDbType.Int).Value =
                                    value.HasValue ? (object)value.Value : DBNull.Value;
                                setSize.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = item.MaDichVu;
                                setSize.ExecuteNonQuery();
                            }
                        }
                        object markerIds;
                        if (markerByCode.TryGetValue(item.MaDichVu, out markerIds))
                        {
                            using (var setMarkers = new SqlCommand(
                                "UPDATE dbo.GPB_DICHVU SET IDMarkerMacDinh=@MarkerIds WHERE DVuCode=@Code",
                                localConnection, transaction))
                            {
                                setMarkers.Parameters.Add("@MarkerIds", SqlDbType.NVarChar, 500).Value = markerIds;
                                setMarkers.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = item.MaDichVu;
                                setMarkers.ExecuteNonQuery();
                            }
                        }
                        if (noiThucHienCu.TryGetValue(item.MaDichVu, out value) && value.HasValue)
                        {
                            using (var setPlace = new SqlCommand(
                                "UPDATE dbo.GPB_DICHVU SET IDNoiThucHien=@Place WHERE DVuCode=@Code",
                                localConnection, transaction))
                            {
                                setPlace.Parameters.Add("@Place", SqlDbType.Int).Value = value.Value;
                                setPlace.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = item.MaDichVu;
                                setPlace.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return result;
        }

        public static OrderingDoctorSignatureDTO GetOrderingDoctorSignature(
            string soTieuBan, SqlConnection localConnection)
        {
            EnsureOpen(localConnection);
            // Các SP nhận mẫu trả GPB_NHANMAU.PTVien AS ptvid: đây là mã MaBSi để lấy ảnh.
            const string sql = @"
SELECT LTRIM(RTRIM(n.PTVien)) AS ptvid, b.NhanVien_HinhChuKy
FROM dbo.GPB_NHANMAU AS n
LEFT JOIN dbo.utb_DM_BacSi_BV AS b ON b.MaBSi = LTRIM(RTRIM(n.PTVien))
WHERE n.SoTieuBan = @SoTieuBan;";
            using (SqlCommand command = new SqlCommand(sql, localConnection))
            {
                command.CommandTimeout = CommandTimeoutSeconds;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 20).Value = soTieuBan;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Không tìm thấy hồ sơ nhận mẫu để lấy bác sĩ chỉ định.");
                    return new OrderingDoctorSignatureDTO
                    {
                        MaBacSi = reader.IsDBNull(0) ? null : Convert.ToString(reader.GetValue(0)).Trim(),
                        FilePath = reader.IsDBNull(1) ? null : Convert.ToString(reader.GetValue(1)).Trim()
                    };
                }
            }
        }

        private static bool ExecuteBacSiUpsert(HISBacSiDTO item, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = CreateLocalUpsertCommand("usp_GPB_HIS_UpsertBacSi", connection, transaction))
            {
                AddString(command, "@MaBacSi", SqlDbType.VarChar, 100, item.MaBacSi);
                AddString(command, "@HoTen", SqlDbType.NVarChar, 500, item.HoTen);
                AddString(command, "@MaKhoa", SqlDbType.VarChar, 100, item.MaKhoa);
                AddString(command, "@TenKhoa", SqlDbType.NVarChar, 500, item.TenKhoa);
                AddString(command, "@MaNhanVien", SqlDbType.VarChar, 100, item.MaNhanVien);
                AddString(command, "@TrangThai", SqlDbType.NVarChar, 100, item.TrangThai);
                AddString(command, "@ChucDanh", SqlDbType.NVarChar, 250, item.ChucDanh);
                AddString(command, "@ChucVu", SqlDbType.NVarChar, 250, item.ChucVu);
                AddString(command, "@ChungChiHanhNghe", SqlDbType.NVarChar, 250, item.ChungChiHanhNghe);
                AddString(command, "@NhanVien_HinhChuKy", SqlDbType.NVarChar, 1000, item.NhanVienHinhChuKyPath);
                command.Parameters.Add("@TinhTrang", SqlDbType.Int).Value = item.TinhTrang;
                SqlParameter output = command.Parameters.Add("@WasInserted", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return output.Value != DBNull.Value && Convert.ToBoolean(output.Value);
            }
        }

        private static bool ExecuteNhanVienUpsert(
            string maNhanVien, string hoTen,
            SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = CreateLocalUpsertCommand(
                "usp_GPB_DM_NHANVIEN_UpsertTuHIS", connection, transaction))
            {
                AddString(command, "@MaNhanVien", SqlDbType.NVarChar, 10, maNhanVien);
                AddString(command, "@HoTen", SqlDbType.NVarChar, 80, hoTen);
                SqlParameter output = command.Parameters.Add("@WasInserted", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return output.Value != DBNull.Value && Convert.ToBoolean(output.Value);
            }
        }

        private static bool ExecuteKhoaPhongUpsert(HISKhoaPhongDTO item, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = CreateLocalUpsertCommand("usp_GPB_HIS_UpsertKhoaPhong", connection, transaction))
            {
                AddString(command, "@MaKhoaPhong", SqlDbType.VarChar, 100, item.MaKhoaPhong);
                AddString(command, "@TenKhoaPhong", SqlDbType.NVarChar, 500, item.TenKhoaPhong);
                AddString(command, "@MaKhoaCha", SqlDbType.VarChar, 100, item.MaKhoaCha);
                AddString(command, "@Loai", SqlDbType.NVarChar, 100, item.Loai);
                AddString(command, "@TrangThai", SqlDbType.NVarChar, 100, item.TrangThai);
                AddNullableDate(command, "@NgayCapNhat", item.NgayCapNhat);
                command.Parameters.Add("@TinhTrang", SqlDbType.Int).Value = item.TinhTrang;
                SqlParameter output = command.Parameters.Add("@WasInserted", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return output.Value != DBNull.Value && Convert.ToBoolean(output.Value);
            }
        }

        private static bool ExecuteDichVuUpsert(HISDichVuDTO item, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = CreateLocalUpsertCommand("usp_GPB_HIS_UpsertDichVu", connection, transaction))
            {
                AddString(command, "@MaDichVu", SqlDbType.VarChar, 100, item.MaDichVu);
                AddString(command, "@TenDichVu", SqlDbType.NVarChar, 1000, item.TenDichVu);
                AddString(command, "@MaNhomDichVu", SqlDbType.VarChar, 100, item.MaNhomDichVu);
                AddString(command, "@TenNhomDichVu", SqlDbType.NVarChar, 500, item.TenNhomDichVu);
                AddString(command, "@DonViTinh", SqlDbType.NVarChar, 100, item.DonViTinh);
                AddString(command, "@TrangThai", SqlDbType.NVarChar, 100, item.TrangThai);
                AddNullableDate(command, "@NgayCapNhat", item.NgayCapNhat);
                command.Parameters.Add("@TinhTrang", SqlDbType.Int).Value = item.TinhTrang;
                command.Parameters.Add("@IDLoaiDVuLocal", SqlDbType.Int).Value =
                    item.IDLoaiDVuLocal.HasValue ? (object)item.IDLoaiDVuLocal.Value : DBNull.Value;
                command.Parameters.Add("@IDDDCoDinhLocal", SqlDbType.Int).Value =
                    item.IDDDCoDinhLocal.HasValue ? (object)item.IDDDCoDinhLocal.Value : DBNull.Value;
                SqlParameter output = command.Parameters.Add("@WasInserted", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return output.Value != DBNull.Value && Convert.ToBoolean(output.Value);
            }
        }

        private static SqlCommand CreateHisCommand(string name, SqlConnection connection)
        {
            EnsureHisConnection(connection);
            return new SqlCommand(name, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = CommandTimeoutSeconds
            };
        }

        private static void EnsureHisConnection(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");

            SqlConnectionStringBuilder expected = new SqlConnectionStringBuilder(
                PathoSoftDatabase.GetHisConnectionString());
            SqlConnectionStringBuilder gpb = new SqlConnectionStringBuilder(
                PathoSoftDatabase.GetConnectionString());
            if (string.Equals(expected.DataSource, gpb.DataSource, StringComparison.OrdinalIgnoreCase)
                && string.Equals(expected.InitialCatalog, gpb.InitialCatalog, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "ConnectHIS đang trỏ cùng server/database với kết nối GPB. " +
                    "Vui lòng cấu hình đúng server và database HIS.");

            if (!string.Equals(connection.DataSource, expected.DataSource,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Kết nối gọi SP HIS không đúng server của ConnectHIS. " +
                    "Server hiện tại: " + connection.DataSource +
                    "; server ConnectHIS: " + expected.DataSource + ".");

            EnsureOpen(connection);
            if (!string.Equals(connection.Database, expected.InitialCatalog,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Kết nối gọi SP HIS không đúng database của ConnectHIS. " +
                    "Server: " + connection.DataSource +
                    "; database hiện tại: " + connection.Database +
                    "; database ConnectHIS: " + expected.InitialCatalog + ".");
        }

        private static void EnsureHisProcedure(string procedure, SqlConnection connection)
        {
            const string sql = @"
SELECT OBJECT_ID(@ProcedureName, N'P') AS ProcedureId,
       HAS_PERMS_BY_NAME(@ProcedureName, N'OBJECT', N'EXECUTE') AS CanExecute;";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = CommandTimeoutSeconds;
                command.Parameters.Add("@ProcedureName", SqlDbType.NVarChar, 256).Value = procedure;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || reader["ProcedureId"] == DBNull.Value)
                        throw new InvalidOperationException(
                            "Không tìm thấy hoặc tài khoản không nhìn thấy SP " + procedure +
                            " trên HIS (server: " + connection.DataSource +
                            "; database: " + connection.Database + "). " +
                            "Kiểm tra ConnectHIS, schema dbo và việc triển khai SP trên HIS.");
                    if (reader["CanExecute"] == DBNull.Value ||
                        Convert.ToInt32(reader["CanExecute"]) != 1)
                        throw new InvalidOperationException(
                            "Tài khoản ConnectHIS chưa có quyền EXECUTE SP " + procedure +
                            " trên HIS (server: " + connection.DataSource +
                            "; database: " + connection.Database + ").");
                }
            }
        }

        private static SqlCommand CreateLocalUpsertCommand(
            string name, SqlConnection connection, SqlTransaction transaction)
        {
            return new SqlCommand(name, connection, transaction)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = CommandTimeoutSeconds
            };
        }

        private static DataTable Fill(SqlCommand command)
        {
            DataTable table = new DataTable();
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(table);
            }
            return table;
        }

        private static void EnsureOpen(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }

        private static void AddString(
            SqlCommand command, string name, SqlDbType type, int size, string value)
        {
            command.Parameters.Add(name, type, size).Value =
                string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static int DeleteDanhMucCu(
            string sql, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.CommandTimeout = CommandTimeoutSeconds;
                return command.ExecuteNonQuery();
            }
        }

        private static Dictionary<string, int?> LoadNullableIntByCode(
            string sql, string codeColumn, string valueColumn,
            SqlConnection connection, SqlTransaction transaction)
        {
            Dictionary<string, int?> result =
                new Dictionary<string, int?>(StringComparer.OrdinalIgnoreCase);
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string code = Convert.ToString(reader[codeColumn]);
                    if (string.IsNullOrWhiteSpace(code))
                        continue;
                    result[code] = reader[valueColumn] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader[valueColumn]);
                }
            }
            return result;
        }

        private static void AddNullableDate(SqlCommand command, string name, DateTime? value)
        {
            command.Parameters.Add(name, SqlDbType.DateTime).Value =
                value.HasValue ? (object)value.Value : DBNull.Value;
        }
    }
}
