// File: PathoSoft/Infrastructure/ResultDeleteHisSync.cs
// Version: v2026.10.14.2
// Updated: 2026-10-14
// Changes: Try HIS withdrawal once after local GPB deletion; skip connection/procedure failures without retries or blocking later signing.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    internal static class ResultDeleteHisSync
    {
        public static Task<string> TryWithdrawAsync(long logId)
        {
            // Called only AFTER the local delete SP has committed.
            // Use independent connections and keep connection waits off the UI thread.
            return Task.Run(() => TryWithdraw(logId));
        }

        private static string TryWithdraw(long logId)
        {
            bool hisSucceeded = false;
            try
            {
                long hisDetail;
                string doctor;
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    using (SqlCommand command = new SqlCommand(@"
SELECT IDChiTietChiDinh,MaBacSiKetLuan
FROM dbo.GPB_LOG_XoaKetQua WHERE LogID=@id;", local))
                    {
                        command.Parameters.Add("@id", SqlDbType.BigInt).Value = logId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("Không tìm thấy nhật ký xóa GPB.");
                            hisDetail = reader["IDChiTietChiDinh"] == DBNull.Value
                                ? 0 : Convert.ToInt64(reader["IDChiTietChiDinh"]);
                            doctor = Convert.ToString(reader["MaBacSiKetLuan"]);
                        }
                    }
                }
                if (hisDetail <= 0) return "Hồ sơ nội bộ không có chỉ định HIS.";

                // This is ConnectHIS, separate from the GPB connection. Attempt once.
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(
                    PathoSoftDatabase.GetHisConnectionString());
                builder.ConnectTimeout = 5;
                using (SqlConnection his = new SqlConnection(builder.ConnectionString))
                {
                    his.Open();
                    HISIntegrationBUS.XoaKetQua(hisDetail, doctor, his);
                }
                hisSucceeded = true;
                RecordStatus(logId, true, "HIS_GPB_XoaKetQua thành công.");
                return "Đã cập nhật trạng thái HIS.";
            }
            catch (Exception ex)
            {
                string message = hisSucceeded
                    ? "HIS đã cập nhật; cần kiểm tra việc ghi log GPB."
                    : "Không cập nhật được HIS; đã bỏ qua trong lần xóa này. Kết quả tại GPB đã xóa thành công.";
                RecordStatus(logId, hisSucceeded, message + " " + ex.Message);
                Logger.Error("Xóa kết quả | LogID=" + logId + " | " + message, ex);
                return message;
            }
        }

        private static void RecordStatus(long logId, bool success, string message)
        {
            try
            {
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    KQBUS.UpdateResultDeleteHisStatus(logId, success, message, local);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Không ghi được trạng thái HIS vào log xóa GPB. LogID=" + logId, ex);
            }
        }
    }
}
