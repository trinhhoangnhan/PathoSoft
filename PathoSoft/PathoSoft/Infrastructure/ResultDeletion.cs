// File: PathoSoft/Infrastructure/ResultDeletion.cs
// Version: v2026.10.17.44
// Updated: 2026-10-17
// Changes: Recheck saved reader/reviewer permission for GPB/FNA deletion; preserve signed-result blocking, PAP rules, stored-procedure contract and HIS flow.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    internal sealed class ResultDeletionResult
    {
        public long LogID;
        public bool HasWarning;
        public string Message;
    }

    internal static class ResultDeletion
    {
        public static Task<ResultDeletionResult> DeleteFnaAsync(string specimen, string actor)
        {
            return DeleteAsync(specimen, "FNA", actor);
        }

        public static Task<ResultDeletionResult> DeleteAsync(string specimen,
            string resultType, string actor)
        {
            specimen = (specimen ?? string.Empty).Trim();
            resultType = (resultType ?? string.Empty).Trim().ToUpperInvariant();
            actor = (actor ?? string.Empty).Trim();
            if (specimen.Length == 0 || specimen.Length > 20)
                throw new ArgumentException("Số tiêu bản cần xóa không hợp lệ.");
            if (resultType != "GPB" && resultType != "FNA" && resultType != "PAP")
                throw new ArgumentException("Loại kết quả cần xóa không hợp lệ.");
            if (actor.Length == 0 || actor.Length > 100)
                throw new ArgumentException("Không xác định được người thực hiện xóa.");

            return Task.Run(() => Delete(specimen, resultType, actor));
        }

        private static bool IsDeletionResult(SqlDataReader reader, bool isFna)
        {
            string[] columns = isFna
                ? new[] { "LogID", "IDChiTietChiDinh", "MaBacSiKetLuan", "MasterRows", "DetailRows",
                    "HasOtherResult", "SoTieuBan", "LoaiKetQua", "RemainingFnaRows" }
                : new[] { "LogID", "IDChiTietChiDinh", "MaBacSiKetLuan", "MasterRows", "DetailRows", "HasOtherResult" };
            foreach (string column in columns)
            {
                bool found = false;
                for (int i = 0; i < reader.FieldCount; i++)
                    if (string.Equals(reader.GetName(i), column, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                if (!found) return false;
            }
            return true;
        }

        private static ResultDeletionResult Delete(string specimen, string resultType,
            string actor)
        {
            string operation = Guid.NewGuid().ToString("N");
            long logID;
            long hisDetail;
            string doctor;
            int masterRows;
            int detailRows;
            bool hasOtherResult;
            string context = "Xóa kết quả | TheoDoi=" + operation + " | SoTieuBan=" +
                specimen + " | Loai=" + resultType + " | User=" + actor;
            Logger.Info(context + " | Bắt đầu");

            try
            {
                using (var local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    var state = ResultDoctorAccessGuard.Read(specimen, resultType, local);
                    if (!state.HasResult)
                        throw new InvalidOperationException("Không còn kết quả để xóa. Hãy tải lại hồ sơ.");
                    if (state.IsSigned)
                        throw new InvalidOperationException("Kết quả đã ký số. Phải hủy ký trước khi xóa.");
                    bool includeReviewer = resultType == "GPB" || resultType == "FNA";
                    if (!ResultDoctorAccessGuard.IsCurrentDoctor(state, local, includeReviewer))
                        throw new InvalidOperationException(includeReviewer
                            ? "Bác sĩ đọc hoặc bác sĩ duyệt đã thay đổi. Hãy tải lại hồ sơ và kiểm tra quyền thao tác."
                            : "Bác sĩ thực hiện đã thay đổi. Hãy tải lại hồ sơ và kiểm tra quyền thao tác.");
                    ResultOverrideService.SetAuditActor(local);

                    string procedure = resultType == "FNA"
                        ? "dbo.usp_GPB_KETQUAFNA_Delete"
                        : resultType == "PAP" ? "dbo.usp_GPB_KQBENHPAP_Delete"
                        : "dbo.usp_GPB_KETQUAGPB_Delete";
                    Logger.Info(context + " | DatabaseGPB=" + local.Database + " | Store=" + procedure);
                    using (var command = new SqlCommand(procedure, local))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 60;
                        command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 20).Value = specimen;
                        if (resultType == "GPB")
                            command.Parameters.Add("@LanKetQua", SqlDbType.Int).Value = 2;
                        command.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 100).Value = actor;
                        command.Parameters.Add("@ExpectedDoctor", SqlDbType.VarChar, 50).Value = state.DoctorId;
                        // Ignore result sets emitted by table triggers. Accept only the final
                        // deletion contract, then drain the reader so late SQL errors surface.
                        logID = 0;
                        hisDetail = 0;
                        doctor = string.Empty;
                        masterRows = 0;
                        detailRows = 0;
                        hasOtherResult = false;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            do
                            {
                                if (!IsDeletionResult(reader, resultType == "FNA") || !reader.Read())
                                    continue;
                                if (resultType == "FNA" &&
                                    (!string.Equals(Convert.ToString(reader["SoTieuBan"]).Trim(), specimen,
                                        StringComparison.OrdinalIgnoreCase) ||
                                     !string.Equals(Convert.ToString(reader["LoaiKetQua"]), "FNA", StringComparison.OrdinalIgnoreCase) ||
                                     Convert.ToInt32(reader["RemainingFnaRows"]) != 0))
                                    throw new InvalidOperationException("Chưa xác nhận xóa đúng kết quả FNA đang chọn; chưa cập nhật HIS.");
                                logID = Convert.ToInt64(reader["LogID"]);
                                hisDetail = reader["IDChiTietChiDinh"] == DBNull.Value ? 0 : Convert.ToInt64(reader["IDChiTietChiDinh"]);
                                doctor = Convert.ToString(reader["MaBacSiKetLuan"]);
                                masterRows = Convert.ToInt32(reader["MasterRows"]);
                                detailRows = Convert.ToInt32(reader["DetailRows"]);
                                hasOtherResult = Convert.ToBoolean(reader["HasOtherResult"]);
                            }
                            while (reader.NextResult());
                        }
                        if (logID <= 0 || masterRows <= 0)
                            throw new InvalidOperationException(resultType == "FNA"
                                ? "Store xóa FNA chưa trả kết quả đúng phiên bản. Hãy cập nhật SQL v2026.10.14.10; chưa cập nhật HIS."
                                : "Chưa xác nhận được kết quả xóa tại GPB. Kiểm tra log theo số tiêu bản trước khi thao tác lại.");

                        if (resultType == "FNA")
                        {
                            using (var verify = new SqlCommand(@"
SELECT COUNT_BIG(*) FROM dbo.GPB_KETQUAGPB
WHERE SoTieuBan=@SoTieuBan AND Lan=3;", local))
                            {
                                verify.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 20).Value = specimen;
                                if (Convert.ToInt64(verify.ExecuteScalar()) != 0)
                                    throw new InvalidOperationException("Vẫn còn dòng kết quả FNA của số tiêu bản " + specimen +
                                        " trong database GPB sau lệnh xóa. Chưa cập nhật HIS; hãy tải lại và kiểm tra log.");
                            }
                            Logger.Info(context + " | Kiểm tra GPB sau xóa: số dòng FNA còn lại=0 | LogID=" + logID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(context + " | Không hoàn tất bước xóa GPB", ex);
                throw;
            }

            Logger.Info(context + " | GPB đã commit | LogID=" + logID +
                " | Master=" + masterRows + " | Detail=" + detailRows);
            bool? hisSucceeded = null;
            bool warning = false;
            string hisMessage;
            if (hasOtherResult)
            {
                warning = true;
                hisMessage = "Số tiêu bản còn kết quả khác; giữ trạng thái có kết quả tại tiếp nhận và HIS.";
            }
            else if (hisDetail <= 0)
            {
                hisMessage = "Hồ sơ nội bộ không có chỉ định HIS.";
            }
            else
            {
                try
                {
                    // ConnectHIS is independent from the local GPB transaction.
                    var settings = new SqlConnectionStringBuilder(PathoSoftDatabase.GetHisConnectionString());
                    settings.ConnectTimeout = 5;
                    using (var his = new SqlConnection(settings.ConnectionString))
                    {
                        his.Open();
                        HISIntegrationBUS.XoaKetQua(hisDetail, doctor, his);
                    }
                    hisSucceeded = true;
                    hisMessage = "Đã cập nhật trạng thái HIS.";
                }
                catch (Exception ex)
                {
                    hisSucceeded = false;
                    warning = true;
                    hisMessage = "Chưa cập nhật được HIS; đã bỏ qua trong lần xóa này. " + ex.Message;
                    Logger.Error(context + " | LogID=" + logID + " | HIS thất bại; GPB đã xóa thành công", ex);
                }
            }

            try
            {
                using (var local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                using (var command = new SqlCommand(@"
UPDATE dbo.GPB_LOG_XoaKetQua SET HisWithdrawn=@Success, HisMessage=@Message
WHERE LogID=@LogID;", local))
                {
                    command.Parameters.Add("@LogID", SqlDbType.BigInt).Value = logID;
                    command.Parameters.Add("@Success", SqlDbType.Bit).Value = hisSucceeded.HasValue
                        ? (object)hisSucceeded.Value : DBNull.Value;
                    command.Parameters.Add("@Message", SqlDbType.NVarChar, 4000).Value =
                        hisMessage.Substring(0, Math.Min(hisMessage.Length, 4000));
                    local.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                warning = true;
                hisMessage += " Không ghi được trạng thái HIS vào log DB; xem log hệ thống.";
                Logger.Error(context + " | LogID=" + logID + " | Ghi log HIS thất bại", ex);
            }
            Logger.Info(context + " | Hoàn tất | LogID=" + logID + " | " + hisMessage);
            return new ResultDeletionResult
            {
                LogID = logID,
                HasWarning = warning,
                Message = "Đã xóa kết quả " + resultType + " của số tiêu bản " + specimen +
                    (hasOtherResult ? "." : ". Hồ sơ tiếp nhận đã về trạng thái đã nhận, chưa có kết quả.") +
                    "\r\n" + hisMessage + "\r\nMã log: " + logID
            };
        }
    }
}
