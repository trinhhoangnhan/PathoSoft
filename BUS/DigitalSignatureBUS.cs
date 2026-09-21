using System;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{
    public static class DigitalSignatureBUS
    {
        public static DigitalSignatureConfigurationDTO GetConfiguration(
            string loginName, SqlConnection connection)
        {
            DigitalSignatureConfigurationDTO item =
                DigitalSignatureDAO.GetConfiguration(loginName, connection);
            return item ?? DigitalSignatureConfigurationDTO.CreateDefault(loginName);
        }

        public static void SaveConfiguration(DigitalSignatureConfigurationDTO item,
            string updatedBy, SqlConnection connection)
        {
            Validate(item);
            DigitalSignatureDAO.SaveConfiguration(item, updatedBy, connection);
        }

        public static long InsertLog(DigitalSignatureLogDTO item, SqlConnection connection)
        {
            return DigitalSignatureDAO.InsertLog(item, connection);
        }

        public static void UpdateHisStatus(long logId, bool completed, string message,
            SqlConnection connection)
        {
            DigitalSignatureDAO.UpdateHisStatus(logId, completed, message, connection);
        }

        public static void MarkPublished(string soTieuBan, string loaiKetQua,
            string updatedBy, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Số tiêu bản không hợp lệ.");
            DigitalSignatureDAO.MarkPublished(soTieuBan, loaiKetQua, updatedBy, connection);
        }

        private static void Validate(DigitalSignatureConfigurationDTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.SsoApiUrl))
                throw new ArgumentException("Vui lòng nhập địa chỉ API SSO.");
            if (string.IsNullOrWhiteSpace(item.HsmApiUrl))
                throw new ArgumentException("Vui lòng nhập địa chỉ API HSM.");
            if (string.IsNullOrWhiteSpace(item.ClientId))
                throw new ArgumentException("Vui lòng nhập client_id.");
            if (string.IsNullOrWhiteSpace(item.ClientSecret))
                throw new ArgumentException("Vui lòng nhập client_secret.");
            if (string.IsNullOrWhiteSpace(item.Scope))
                throw new ArgumentException("Vui lòng nhập scope.");
            if (string.IsNullOrWhiteSpace(item.AppSignature))
                throw new ArgumentException("Vui lòng nhập AppSignature do cổng ký số cấp.");
            if (string.IsNullOrWhiteSpace(item.LoginName))
                throw new ArgumentException("Không xác định được tài khoản PathoSoft.");
            if (string.IsNullOrWhiteSpace(item.SsoUserName) || string.IsNullOrWhiteSpace(item.SsoPassword))
                throw new ArgumentException("Vui lòng nhập tài khoản và mật khẩu SSO ký số.");
            if (string.IsNullOrWhiteSpace(item.MappingType) || string.IsNullOrWhiteSpace(item.MappingUserId))
                throw new ArgumentException("Vui lòng nhập thông tin ánh xạ người ký.");
            if (item.TimeoutSeconds < 5 || item.TimeoutSeconds > 600)
                throw new ArgumentException("Thời gian chờ API phải từ 5 đến 600 giây.");
            if (item.SignaturePercent < 1 || item.SignaturePercent > 100)
                throw new ArgumentException("Tỷ lệ chữ ký phải từ 1 đến 100%.");
            if (item.SignaturePage < 1)
                throw new ArgumentException("Trang ký phải lớn hơn hoặc bằng 1.");
        }
    }
}
