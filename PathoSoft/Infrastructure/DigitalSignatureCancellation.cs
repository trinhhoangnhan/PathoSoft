using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    /// <summary>Hủy chữ ký HSM, hủy URL PDF/HIS, sau đó cập nhật kết quả tại GPB.</summary>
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
        }

        public static async Task CancelAsync(string soTieuBan, string loaiKetQua)
        {
            DigitalSignatureConfigurationDTO configuration;
            SignedResult signed;
            using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                local.Open();
                signed = ReadSignedResult(soTieuBan, loaiKetQua, local);
                if (signed == null)
                    throw new InvalidOperationException("Không có chữ ký hợp lệ để hủy.");
                configuration = DigitalSignatureBUS.GetConfiguration(UserDTO.LoginName, local);
            }
            if (signed.Stage == 0 && string.IsNullOrWhiteSpace(signed.SignedFileUUID))
                throw new InvalidOperationException("Bản ghi cũ chưa lưu UUID của tệp PDF đã ký; cần đối soát với HSM trước khi hủy.");
            bool hasHisOrder = signed.IDChiTietChiDinh.HasValue && signed.IDChiTietChiDinh.Value > 0;
            if (hasHisOrder && (!signed.IDChiDinh.HasValue || signed.IDChiDinh.Value <= 0 ||
                signed.NguoiHuy <= 0 || string.IsNullOrWhiteSpace(signed.ArchivedPdfPath)))
                throw new InvalidOperationException("Thiếu mã chỉ định, tài khoản hoặc đường dẫn PDF trên HIS; không thể hủy an toàn.");
            if (hasHisOrder && signed.ArchivedPdfPath.Length > 500)
                throw new InvalidOperationException("Đường dẫn PDF ký số dài quá giới hạn của HIS.");
            int maBacSiHIS;
            if (hasHisOrder && (!int.TryParse(signed.MaBacSiKetLuan, out maBacSiHIS) || maBacSiHIS <= 0))
                throw new InvalidOperationException("Mã bác sĩ kết luận không hợp lệ cho HIS.");

            if (signed.Stage == 0)
            {
                using (DigitalSignatureClient client = new DigitalSignatureClient(configuration))
                    await client.RemoveSignatureAsync(signed.SignedFileUUID, configuration.CancelReasonCode);
                Advance(signed.LogID, 0, 1);
                signed.Stage = 1;
            }
            if (signed.Stage == 1)
            {
                if (hasHisOrder)
                    using (SqlConnection his = HISDatabase.OpenConnection())
                        HISIntegrationBUS.CapNhatURLPdfKySo(
                            signed.IDChiDinh.Value, signed.IDChiTietChiDinh.Value,
                            signed.NguoiHuy, signed.ArchivedPdfPath,
                            "Bác sĩ đọc kết quả hủy chữ ký số", true, his);
                Advance(signed.LogID, 1, 2);
                signed.Stage = 2;
            }
            if (signed.Stage == 2)
            {
                if (hasHisOrder)
                    using (SqlConnection his = HISDatabase.OpenConnection())
                        HISIntegrationBUS.XoaKetQua(signed.IDChiTietChiDinh.Value,
                            signed.MaBacSiKetLuan, his);
                Advance(signed.LogID, 2, 3);
                signed.Stage = 3;
            }
            if (signed.Stage == 3)
                using (SqlConnection local = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
                {
                    local.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_GPB_CKS_Cancel_Complete", local))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = signed.LogID;
                        cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserDTO.LoginName;
                        cmd.ExecuteNonQuery();
                    }
                }
        }

        private static SignedResult ReadSignedResult(string specimen, string type, SqlConnection local)
        {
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
                        MaBacSiKetLuan = Convert.ToString(reader["MaBacSiKetLuan"]),
                        Stage = Convert.ToInt32(reader["CancelStage"])
                    };
                }
            }
        }

        private static long? NullableLong(object value)
        {
            return value == DBNull.Value ? (long?)null : Convert.ToInt64(value);
        }

        private static void Advance(long id, byte expected, byte next)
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
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
