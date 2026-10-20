// File: DAO/NhatKyKySoDAO.cs
// Version: v2026.10.18.5
// Updated: 2026-10-18
// Changes: Query signing history only through GPB stored procedures with cancellable asynchronous connections.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public static class NhatKyKySoDAO
    {
        public static async Task<NhatKyKySoPageDTO> SearchAsync(NhatKyKySoSearchDTO query, CancellationToken token)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_CKS_SignatureLog_Search", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                command.Parameters.Add("@From", SqlDbType.DateTime).Value = query.TuNgay.Date;
                command.Parameters.Add("@ToExclusive", SqlDbType.DateTime).Value = query.DenNgay.Date.AddDays(1);
                command.Parameters.Add("@DateBasis", SqlDbType.TinyInt).Value = query.DateBasis;
                command.Parameters.Add("@LoaiKetQua", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(query.LoaiKetQua) ? (object)DBNull.Value : query.LoaiKetQua;
                command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 200).Value =
                    string.IsNullOrWhiteSpace(query.SearchText) ? (object)DBNull.Value : query.SearchText;
                command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = query.PageNumber;
                command.Parameters.Add("@PageSize", SqlDbType.Int).Value = query.PageSize;
                await connection.OpenAsync(token).ConfigureAwait(false);
                using (var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false))
                        throw new DataException("SP tra cứu chưa trả thông tin phân trang.");
                    var result = new NhatKyKySoPageDTO
                    {
                        TotalRows = Convert.ToInt64(reader["TotalRows"]),
                        PageNumber = Convert.ToInt32(reader["PageNumber"]),
                        PageSize = Convert.ToInt32(reader["PageSize"])
                    };
                    if (!await reader.NextResultAsync(token).ConfigureAwait(false))
                        throw new DataException("SP tra cứu chưa trả danh sách log ký số.");
                    result.Rows = new DataTable();
                    result.Rows.Load(reader);
                    token.ThrowIfCancellationRequested();
                    return result;
                }
            }
        }

        public static async Task<NhatKyKySoChiTietDTO> GetDetailAsync(long logId, CancellationToken token)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_CKS_SignatureLog_GetDetail", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                command.Parameters.Add("@LogID", SqlDbType.BigInt).Value = logId;
                await connection.OpenAsync(token).ConfigureAwait(false);
                using (var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(token).ConfigureAwait(false)) return null;
                    return new NhatKyKySoChiTietDTO
                    {
                        LogID = Convert.ToInt64(reader["LogID"]),
                        SoTieuBan = Text(reader, "SoTieuBan"), LoaiKetQua = Text(reader, "LoaiKetQua"),
                        HoTen = Text(reader, "HoTen"), SoHS = Text(reader, "SoHS"), SoBN = Text(reader, "SoBN"),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        CreatedBy = Text(reader, "CreatedBy"), TenNguoiThucHien = Text(reader, "TenNguoiThucHien"),
                        IsSignedSuccess = Convert.ToBoolean(reader["IsSignedSuccess"]),
                        HisCompleted = Convert.ToBoolean(reader["HisCompleted"]),
                        IDChiTietChiDinh = reader["IDChiTietChiDinh"] == DBNull.Value ? (long?)null : Convert.ToInt64(reader["IDChiTietChiDinh"]),
                        ResponseCode = Text(reader, "ResponseCode"), ResponseMessage = Text(reader, "ResponseMessage"),
                        HisMessage = Text(reader, "HisMessage"), UnsignedPdfPath = Text(reader, "UnsignedPdfPath"),
                        SignedPdfPath = Text(reader, "SignedPdfPath"), ArchivedPdfPath = Text(reader, "ArchivedPdfPath"),
                        SignedUUID = Text(reader, "SignedUUID"), SignedFileUUID = Text(reader, "SignedFileUUID"),
                        SignatureType = reader["SignatureType"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["SignatureType"]),
                        BillCode = Text(reader, "BillCode"), BillDate = Date(reader, "BillDate"),
                        Certificate = Text(reader, "Certificate"), CancelStage = Convert.ToInt32(reader["CancelStage"]),
                        CancelledDate = Date(reader, "CancelledDate"), CancelledBy = Text(reader, "CancelledBy"),
                        HsmCancelSucceeded = reader["HsmCancelSucceeded"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(reader["HsmCancelSucceeded"]),
                        HsmCancelMessage = Text(reader, "HsmCancelMessage"), LyDoTiepQuan = Text(reader, "LyDoTiepQuan"),
                        NguoiTiepQuan = Text(reader, "NguoiTiepQuan"), NgayTiepQuan = Date(reader, "NgayTiepQuan")
                    };
                }
            }
        }

        private static string Text(IDataRecord reader, string name) { return Convert.ToString(reader[name]); }
        private static DateTime? Date(IDataRecord reader, string name)
        { return reader[name] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader[name]); }
    }
}
