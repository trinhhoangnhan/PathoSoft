// File: PathoSoft/Infrastructure/ResultOverrideService.cs
// Version: v2026.10.10.6
// Updated: 2026-10-10
// Changes: Allow takeover after local/HIS cancellation when HSM fails and forward the separate HSM warning.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using DTO;

namespace PathoSoft.Infrastructure
{
    internal sealed class ResultOverrideProfile
    {
        public string DoctorId;
        public bool IsChief;
        public bool CanOverride;
    }

    internal static class ResultOverrideService
    {
        public static ResultOverrideProfile GetProfile(SqlConnection connection)
        {
            if (connection.State != ConnectionState.Open) connection.Open();
            const string sql = @"SELECT TOP (1) b.IDBS,
                CONVERT(bit,CASE WHEN p.MaPhanLoai='BACSI_TRUONGKHOA' THEN 1 ELSE 0 END) IsChief,
                CONVERT(bit,CASE WHEN u.ChoPhepGhiDe=1 AND b.ChoPhepGhiDe=1 THEN 1 ELSE 0 END) CanOverride
            FROM dbo.GPB_PQ_User u
            JOIN dbo.GPB_DM_BACSI b ON b.IDBS=u.IDBS AND b.TinhTrang=0
            JOIN dbo.GPB_DM_PHANLOAINHANVIEN p
              ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien AND p.TinhTrang=0
            WHERE u.LoginName=@LoginName AND u.IsActive=1";
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                using (var reader = command.ExecuteReader())
                    return reader.Read() ? new ResultOverrideProfile
                    {
                        DoctorId = Convert.ToString(reader["IDBS"]),
                        IsChief = Convert.ToBoolean(reader["IsChief"]),
                        CanOverride = Convert.ToBoolean(reader["CanOverride"])
                    } : new ResultOverrideProfile();
            }
        }

        public static bool MayTakeover(ResultDoctorAccessDTO state,
            ResultOverrideProfile profile)
        {
            if (state == null || !state.HasResult || profile == null ||
                string.IsNullOrWhiteSpace(profile.DoctorId)) return false;
            bool reviewer = !string.IsNullOrWhiteSpace(state.ReviewerId) &&
                string.Equals(state.ReviewerId, profile.DoctorId,
                    StringComparison.OrdinalIgnoreCase);
            if (state.IsSigned) return profile.IsChief || reviewer;
            return (profile.IsChief || profile.CanOverride || reviewer) &&
                !string.Equals(state.DoctorId, profile.DoctorId,
                    StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<long> TakeoverAsync(string specimen, string type,
            string reason, string expectedDoctor, Action<string> cancellationWarningReceived = null)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("Phải ghi lý do ghi đè kết quả.");
            reason = reason.Trim();
            if (reason.Length > 1000)
                throw new InvalidOperationException("Lý do ghi đè tối đa 1000 ký tự; chưa thực hiện hủy ký.");
            bool wasSigned;
            long? previousLogId = null;
            using (var local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                var state = ResultDoctorAccessGuard.Read(specimen, type, local);
                var profile = GetProfile(local);
                if (!MayTakeover(state, profile) ||
                    !string.Equals(expectedDoctor, state.DoctorId,
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Kết quả hoặc quyền ghi đè đã thay đổi; vui lòng tải lại.");
                wasSigned = state.IsSigned;
                if (wasSigned)
                {
                    using (var command = new SqlCommand(@"SELECT TOP (1) LogID
                      FROM dbo.GPB_CKS_SIGNATURE_LOG
                      WHERE SoTieuBan=@SoTieuBan AND LoaiKetQua=@LoaiKetQua
                        AND IsSignedSuccess=1 AND CancelStage<4
                      ORDER BY LogID DESC", local))
                    {
                        command.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 100).Value = specimen;
                        command.Parameters.Add("@LoaiKetQua", SqlDbType.NVarChar, 20).Value = type;
                        object id = command.ExecuteScalar();
                        if (id != null && id != DBNull.Value) previousLogId = Convert.ToInt64(id);
                    }
                    if (!previousLogId.HasValue)
                        throw new InvalidOperationException("Không có hồ sơ chữ ký để hủy và đối soát HIS.");
                }
            }

            // HSM failure is advisory; PDF/HIS/GPB cancellation must complete before takeover.
            string cancellationWarning = null;
            if (wasSigned)
            {
                var cancellation = await DigitalSignatureCancellation.CancelAsync(specimen, type, reason);
                cancellationWarning = cancellation.Warning;
                if (!string.IsNullOrEmpty(cancellationWarning) && cancellationWarningReceived != null)
                    cancellationWarningReceived(cancellationWarning);
            }

            try
            {
                using (var local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    using (var command = new SqlCommand("usp_GPB_ResultOverride_Takeover", local))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 20).Value = specimen;
                        command.Parameters.Add("@LoaiKetQua", SqlDbType.VarChar, 10).Value = type;
                        command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                        command.Parameters.Add("@Reason", SqlDbType.NVarChar, 1000).Value = reason;
                        command.Parameters.Add("@ExpectedDoctor", SqlDbType.VarChar, 100).Value = expectedDoctor;
                        command.Parameters.Add("@WasSigned", SqlDbType.Bit).Value = wasSigned;
                        command.Parameters.Add("@PreviousSignatureLogID", SqlDbType.BigInt).Value =
                            previousLogId.HasValue ? (object)previousLogId.Value : DBNull.Value;
                        return Convert.ToInt64(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                string message = (wasSigned
                    ? "Đã xóa PDF, rút kết quả HIS (nếu có) và hủy trạng thái ký tại GPB, nhưng tiếp quản chưa hoàn tất. "
                    : "Tiếp quản kết quả tại GPB chưa hoàn tất. ") + ex.Message +
                    "\r\nTải lại hồ sơ để kiểm tra bác sĩ sở hữu và nhật ký trước khi thử tiếp quản lại." +
                    (string.IsNullOrEmpty(cancellationWarning) ? string.Empty : "\r\n" + cancellationWarning);
                Logger.Error(message, ex);
                throw new InvalidOperationException(message, ex);
            }
        }

        public static void SetAuditActor(SqlConnection connection)
        {
            using (var command = new SqlCommand(
                "EXEC sys.sp_set_session_context @key=N'GPB_Actor', @value=@LoginName", connection))
            {
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                command.ExecuteNonQuery();
            }
        }
    }
}
