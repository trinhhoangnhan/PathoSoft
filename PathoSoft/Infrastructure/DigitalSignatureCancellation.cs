// File: PathoSoft/Infrastructure/DigitalSignatureCancellation.cs
// Version: v2026.10.17.45
// Updated: 2026-10-17
// Changes: Require the saved reviewer for GPB/FNA cancellation before external calls; log actor/reason and preserve resumable HSM/PDF/HIS/GPB handling.

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    public sealed class DigitalSignatureCancellationResult
    {
        public bool HsmCancelled { get; internal set; }
        public string Warning { get; internal set; }
        public string Message { get; internal set; }
    }

    /// <summary>Thử hủy HSM; luôn tiếp tục xóa PDF và rút phát hành HIS/GPB khi HSM lỗi.</summary>
    public static class DigitalSignatureCancellation
    {
        private sealed class SignedResult
        {
            public long LogID;
            public string SignedFileUUID;
            public string ArchivedPdfPath;
            public long? IDChiDinh;
            public long? IDChiTietChiDinh;
            public string MaBacSiKetLuan;
            public int NguoiHuy;
            public int Stage;
            public bool? HsmCancelSucceeded;
            public string HsmCancelMessage;
        }

        public static bool CanCancel(string soTieuBan, string loaiKetQua)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return false;
            try
            {
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    return ReadSignedResult(soTieuBan, loaiKetQua, local) != null;
                }
            }
            catch (SqlException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        public static async Task<DigitalSignatureCancellationResult> CancelAsync(string soTieuBan, string loaiKetQua,
            string reason = "Bác sĩ đọc kết quả hủy chữ ký số")
        {
            reason = (reason ?? string.Empty).Trim();
            if (reason.Length == 0)
                throw new InvalidOperationException("Phải nhập lý do hủy ký.");
            if (reason.Length > 1000)
                throw new InvalidOperationException("Lý do hủy ký tối đa 1000 ký tự theo hợp đồng HIS.");
            DigitalSignatureConfigurationDTO configuration = null;
            SignedResult signed;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                signed = ReadSignedResult(soTieuBan, loaiKetQua, local);
                if (signed == null)
                    throw new InvalidOperationException("Không có chữ ký hợp lệ để hủy.");
            }
            Logger.Info("Bắt đầu hủy ký số | SoTieuBan=" + soTieuBan + " | LoaiKetQua=" + loaiKetQua +
                " | LoginName=" + UserDTO.LoginName + " | LogID=" + signed.LogID + " | Lý do=" + reason);
            bool hasHisOrder = signed.IDChiTietChiDinh.HasValue && signed.IDChiTietChiDinh.Value > 0;
            if (hasHisOrder && (!signed.IDChiDinh.HasValue || signed.IDChiDinh.Value <= 0 ||
                signed.NguoiHuy <= 0 || string.IsNullOrWhiteSpace(signed.ArchivedPdfPath)))
                throw new InvalidOperationException("Thiếu mã chỉ định, tài khoản hoặc đường dẫn PDF trên HIS; không thể hủy an toàn.");
            if (hasHisOrder && signed.ArchivedPdfPath.Length > 500)
                throw new InvalidOperationException("Đường dẫn PDF ký số dài quá giới hạn của HIS.");
            if (hasHisOrder && (signed.IDChiDinh.Value > int.MaxValue ||
                signed.IDChiTietChiDinh.Value > int.MaxValue))
                throw new InvalidOperationException("Mã chỉ định vượt phạm vi int của SP HIS; chưa gửi hủy ký.");
            int maBacSiHIS;
            if (hasHisOrder && (!int.TryParse(signed.MaBacSiKetLuan, out maBacSiHIS) || maBacSiHIS <= 0))
                throw new InvalidOperationException("Mã bác sĩ kết luận không hợp lệ cho HIS.");

            if (signed.Stage < 0 || signed.Stage > 3)
                throw new InvalidOperationException("Tiến độ hủy ký trong GPB không hợp lệ; cần kiểm tra log chữ ký.");

            string step = "hủy chữ ký HSM";
            bool hisUrlRevoked = hasHisOrder && signed.Stage >= 2;
            bool hisResultRevoked = hasHisOrder && signed.Stage >= 3;
            bool pdfDeleted = false;
            Exception deletionError = null;
            try
            {
                if (signed.Stage == 0)
                {
                    // HSM là bước thử độc lập. Lỗi API/SSO/UUID không chặn rút phát hành.
                    try
                    {
                        if (string.IsNullOrWhiteSpace(signed.SignedFileUUID))
                            throw new InvalidOperationException("Bản ghi chữ ký chưa lưu UUID của tệp PDF; chưa thể xác nhận hủy HSM.");
                        configuration = LoadConfiguration();
                        using (DigitalSignatureClient client = new DigitalSignatureClient(configuration))
                            await client.RemoveSignatureAsync(signed.SignedFileUUID, reason);
                        signed.HsmCancelSucceeded = true;
                        signed.HsmCancelMessage = "HSM đã xác nhận hủy chữ ký.";
                    }
                    catch (Exception hsmError)
                    {
                        signed.HsmCancelSucceeded = false;
                        signed.HsmCancelMessage = LimitMessage(hsmError.Message);
                        Logger.Warn("Hủy HSM chưa thành công; tiếp tục xóa PDF và rút phát hành HIS/GPB. LogID GPB: " +
                            signed.LogID + ". " + signed.HsmCancelMessage);
                    }
                    step = "lưu kết quả thử hủy HSM vào GPB";
                    Advance(signed.LogID, 0, 1, signed.HsmCancelSucceeded, signed.HsmCancelMessage);
                    signed.Stage = 1;
                }

                // Xóa đúng PDF lưu trữ bằng tài khoản SMB. Có thể thử lại an toàn khi file đã mất.
                step = "xóa PDF ký số trên thư mục lưu trữ";
                try
                {
                    if (configuration == null) configuration = LoadConfiguration();
                    SignedPdfStorage.DeleteArchivedSignedPdf(signed.ArchivedPdfPath,
                        configuration.SignedPdfRootPath, configuration.FileShareUserName,
                        configuration.FileSharePassword);
                    pdfDeleted = true;
                }
                catch (Exception fileError)
                {
                    deletionError = fileError;
                    Logger.Error("Chưa xóa được PDF đã ký; vẫn tiếp tục rút phát hành HIS. LogID GPB: " +
                        signed.LogID, fileError);
                }

                if (signed.Stage == 1)
                {
                    step = "hủy URL PDF trên HIS";
                    if (hasHisOrder)
                    {
                        await Task.Run(() =>
                        {
                            using (SqlConnection his = HISDatabase.OpenConnection())
                                HISIntegrationBUS.CapNhatURLPdfKySo(
                                    signed.IDChiDinh.Value, signed.IDChiTietChiDinh.Value,
                                    signed.NguoiHuy, signed.ArchivedPdfPath,
                                    reason, true, his);
                        }).ConfigureAwait(false);
                        hisUrlRevoked = true;
                    }
                    step = "lưu tiến độ hủy URL vào GPB";
                    Advance(signed.LogID, 1, 2);
                    signed.Stage = 2;
                }
                if (signed.Stage == 2)
                {
                    step = "rút trạng thái hoàn thành kết quả trên HIS";
                    if (hasHisOrder)
                    {
                        await Task.Run(() =>
                        {
                            using (SqlConnection his = HISDatabase.OpenConnection())
                                HISIntegrationBUS.XoaKetQua(signed.IDChiTietChiDinh.Value,
                                    signed.MaBacSiKetLuan, his);
                        }).ConfigureAwait(false);
                        hisResultRevoked = true;
                    }
                    step = "lưu tiến độ rút kết quả HIS vào GPB";
                    Advance(signed.LogID, 2, 3);
                    signed.Stage = 3;
                }
                if (deletionError != null)
                {
                    step = "xóa PDF ký số trên thư mục lưu trữ";
                    throw new InvalidOperationException(deletionError.Message, deletionError);
                }
                if (signed.Stage == 3)
                {
                    step = "hoàn tất hủy ký tại GPB";
                    using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                    {
                        local.Open();
                        using (SqlCommand cmd = new SqlCommand("usp_GPB_CKS_Cancel_Complete", local))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = signed.LogID;
                            cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                            cmd.Parameters.Add("@PdfDeleted", SqlDbType.Bit).Value = pdfDeleted;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                string warning = signed.HsmCancelSucceeded == true ? null :
                    "HSM chưa xác nhận hủy chữ ký; việc xóa PDF và rút phát hành HIS/GPB đã hoàn tất. " +
                    signed.HsmCancelMessage;
                string message = "Đã xóa PDF ký số lưu trữ; kết quả GPB trở về trạng thái chưa ký và chưa phát hành." +
                    (hasHisOrder ? " Đã hủy URL PDF và rút trạng thái hoàn thành kết quả trên HIS." : string.Empty);
                Logger.Info(message + " LogID GPB: " + signed.LogID + ". HSM: " + signed.HsmCancelMessage);
                return new DigitalSignatureCancellationResult
                {
                    HsmCancelled = signed.HsmCancelSucceeded == true,
                    Warning = warning,
                    Message = message + (string.IsNullOrEmpty(warning) ? string.Empty : "\r\n" + warning)
                };
            }
            catch (Exception ex)
            {
                string progress = signed.HsmCancelSucceeded == true
                    ? "HSM đã xác nhận hủy chữ ký."
                    : "HSM chưa xác nhận hủy; lỗi HSM không chặn các bước PDF/HIS/GPB.";
                progress += " PDF lưu trữ: " + (pdfDeleted ? "đã xóa hoặc không còn tồn tại" : "chưa xác nhận xóa") + ".";
                if (hasHisOrder)
                    progress += " URL HIS: " + (hisUrlRevoked ? "đã hủy" : "chưa xác nhận hủy") +
                        "; kết quả HIS: " + (hisResultRevoked ? "đã rút" : "chưa xác nhận rút") + ".";
                if (deletionError != null && step != "xóa PDF ký số trên thư mục lưu trữ")
                    progress += " Lỗi xóa PDF: " + deletionError.Message;
                if (signed.HsmCancelSucceeded != true && !string.IsNullOrEmpty(signed.HsmCancelMessage))
                    progress += "\r\nLỗi HSM: " + signed.HsmCancelMessage;
                if ((hisUrlRevoked && signed.Stage == 1) || (hisResultRevoked && signed.Stage == 2))
                    progress += " GPB chưa lưu được tiến độ của bước từ xa vừa hoàn tất; cần đối soát trước khi gửi lại.";
                else
                    progress += " Tải lại hồ sơ để tiếp tục từ tiến độ đã lưu trong GPB.";
                string message = "Hủy ký chưa hoàn tất ở bước " + step + ": " + ex.Message +
                    "\r\n" + progress + "\r\nLogID GPB: " + signed.LogID +
                    "; CancelStage gần nhất đã lưu: " + signed.Stage + ". Kết quả chưa được tiếp quản.";
                Logger.Error(message, ex);
                throw new InvalidOperationException(message, ex);
            }
        }

        private static SignedResult ReadSignedResult(string specimen, string type, SqlConnection local)
        {
            bool requiresReviewer = string.Equals(type, "GPB", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(type, "FNA", StringComparison.OrdinalIgnoreCase);
            ResultDoctorAccessDTO access = requiresReviewer
                ? ResultDoctorAccessGuard.Read(specimen, type, local) : null;
            if (requiresReviewer && !ResultDoctorAccessGuard.IsCurrentReviewer(
                access, local))
                throw new UnauthorizedAccessException(
                    "Chỉ tài khoản của bác sĩ duyệt đã lưu trên kết quả mới được hủy ký số.");
            using (SqlCommand cmd = new SqlCommand("usp_GPB_CKS_Cancel_Get", local))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 100).Value = specimen;
                cmd.Parameters.Add("@LoaiKetQua", SqlDbType.NVarChar, 20).Value = type;
                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new SignedResult
                    {
                        LogID = Convert.ToInt64(reader["LogID"]),
                        SignedFileUUID = Convert.ToString(reader["SignedFileUUID"]),
                        ArchivedPdfPath = Convert.ToString(reader["ArchivedPdfPath"]),
                        IDChiDinh = NullableLong(reader["IDChiDinh"]),
                        IDChiTietChiDinh = NullableLong(reader["IDChiTietChiDinh"]),
                        NguoiHuy = reader["NguoiHuy"] == DBNull.Value ? 0 : Convert.ToInt32(reader["NguoiHuy"]),
                        MaBacSiKetLuan = requiresReviewer ? access.ReviewerId.Trim()
                            : Convert.ToString(reader["MaBacSiKetLuan"]),
                        Stage = Convert.ToInt32(reader["CancelStage"]),
                        HsmCancelSucceeded = reader["HsmCancelSucceeded"] == DBNull.Value
                            ? (bool?)null : Convert.ToBoolean(reader["HsmCancelSucceeded"]),
                        HsmCancelMessage = Convert.ToString(reader["HsmCancelMessage"])
                    };
                }
            }
        }

        private static long? NullableLong(object value)
        {
            return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
        }

        private static DigitalSignatureConfigurationDTO LoadConfiguration()
        {
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                return DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, local);
            }
        }

        private static string LimitMessage(string message)
        {
            string value = message ?? string.Empty;
            return value.Length <= 4000 ? value : value.Substring(0, 4000);
        }

        private static void Advance(long id, byte expected, byte next,
            bool? hsmCancelSucceeded = null, string hsmCancelMessage = null)
        {
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                using (SqlCommand cmd = new SqlCommand("usp_GPB_CKS_Cancel_Advance", local))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = id;
                    cmd.Parameters.Add("@ExpectedStage", SqlDbType.TinyInt).Value = expected;
                    cmd.Parameters.Add("@NextStage", SqlDbType.TinyInt).Value = next;
                    cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                    cmd.Parameters.Add("@HsmCancelSucceeded", SqlDbType.Bit).Value =
                        hsmCancelSucceeded.HasValue ? (object)hsmCancelSucceeded.Value : DBNull.Value;
                    cmd.Parameters.Add("@HsmCancelMessage", SqlDbType.NVarChar, 4000).Value =
                        hsmCancelMessage == null ? (object)DBNull.Value : LimitMessage(hsmCancelMessage);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
