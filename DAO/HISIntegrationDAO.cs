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

        public static DataTable GetDanhSachChiDinh(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection connection = OpenHisConnection())
            using (SqlCommand command = CreateHisCommand("HIS_GPB_GetDanhSachChiDinh", connection))
            {
                command.Parameters.Add("@TuNgay", SqlDbType.DateTime).Value = tuNgay;
                command.Parameters.Add("@DenNgay", SqlDbType.DateTime).Value = denNgay;
                return Fill(command);
            }
        }

        public static DataTable GetDanhMuc(string action)
        {
            using (SqlConnection connection = OpenHisConnection())
            using (SqlCommand command = CreateHisCommand("HIS_GPB_GetDanhMuc", connection))
            {
                command.Parameters.Add("@Action", SqlDbType.VarChar, 100).Value = action;
                return Fill(command);
            }
        }

        public static void XacNhanDichVu(long idChiTietChiDinh, DateTime thoiGianXacNhan, string nguoiXacNhan)
        {
            using (SqlConnection connection = OpenHisConnection())
            using (SqlCommand command = CreateHisCommand("HIS_GPB_XacNhanDichVu", connection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value = idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianXacNhan", SqlDbType.DateTime).Value = thoiGianXacNhan;
                command.Parameters.Add("@NguoiXacNhan", SqlDbType.NVarChar, 100).Value = nguoiXacNhan ?? string.Empty;
                command.ExecuteNonQuery();
            }
        }

        public static void HoanThanhKetQua(long idChiTietChiDinh, DateTime thoiGianKetQua)
        {
            using (SqlConnection connection = OpenHisConnection())
            using (SqlCommand command = CreateHisCommand("HIS_GPB_HoanThanhKetQua", connection))
            {
                command.Parameters.Add("@IDChiTietChiDinh", SqlDbType.BigInt).Value = idChiTietChiDinh;
                command.Parameters.Add("@ThoiGianKetQua", SqlDbType.DateTime).Value = thoiGianKetQua;
                command.ExecuteNonQuery();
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

        public static HISSyncResultDTO DongBoBacSi(IEnumerable<HISBacSiDTO> items, SqlConnection localConnection)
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
                        if (string.IsNullOrWhiteSpace(item.MaBacSi))
                        {
                            result.BoQua++;
                            continue;
                        }

                        bool inserted = ExecuteBacSiUpsert(item, localConnection, transaction);
                        if (inserted) result.ThemMoi++; else result.CapNhat++;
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
                    foreach (HISKhoaPhongDTO item in items)
                    {
                        result.TongSo++;
                        if (string.IsNullOrWhiteSpace(item.MaKhoaPhong))
                        {
                            result.BoQua++;
                            continue;
                        }

                        bool inserted = ExecuteKhoaPhongUpsert(item, localConnection, transaction);
                        if (inserted) result.ThemMoi++; else result.CapNhat++;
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
                    foreach (HISDichVuDTO item in items)
                    {
                        result.TongSo++;
                        if (string.IsNullOrWhiteSpace(item.MaDichVu))
                        {
                            result.BoQua++;
                            continue;
                        }

                        bool inserted = ExecuteDichVuUpsert(item, localConnection, transaction);
                        if (inserted) result.ThemMoi++; else result.CapNhat++;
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

        private static bool ExecuteBacSiUpsert(HISBacSiDTO item, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = CreateLocalUpsertCommand("usp_GPB_HIS_UpsertBacSi", connection, transaction))
            {
                AddString(command, "@MaBacSi", SqlDbType.VarChar, 100, item.MaBacSi);
                AddString(command, "@HoTen", SqlDbType.NVarChar, 500, item.HoTen);
                AddString(command, "@MaKhoa", SqlDbType.VarChar, 100, item.MaKhoa);
                AddString(command, "@TenKhoa", SqlDbType.NVarChar, 500, item.TenKhoa);
                AddString(command, "@MaNhanVien", SqlDbType.VarChar, 100, item.MaNhanVien);
                AddNullableInt(command, "@TrangThai", item.TrangThai);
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
                AddNullableInt(command, "@TrangThai", item.TrangThai);
                AddNullableDate(command, "@NgayCapNhat", item.NgayCapNhat);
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
                AddNullableInt(command, "@TrangThai", item.TrangThai);
                AddNullableDate(command, "@NgayCapNhat", item.NgayCapNhat);
                SqlParameter output = command.Parameters.Add("@WasInserted", SqlDbType.Bit);
                output.Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                return output.Value != DBNull.Value && Convert.ToBoolean(output.Value);
            }
        }

        private static SqlConnection OpenHisConnection()
        {
            SqlConnection connection = new SqlConnection(PathoSoftDatabase.GetHisConnectionString());
            connection.Open();
            return connection;
        }

        private static SqlCommand CreateHisCommand(string name, SqlConnection connection)
        {
            return new SqlCommand(name, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = CommandTimeoutSeconds
            };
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

        private static void AddNullableInt(SqlCommand command, string name, int? value)
        {
            command.Parameters.Add(name, SqlDbType.Int).Value =
                value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static void AddNullableDate(SqlCommand command, string name, DateTime? value)
        {
            command.Parameters.Add(name, SqlDbType.DateTime).Value =
                value.HasValue ? (object)value.Value : DBNull.Value;
        }
    }
}
