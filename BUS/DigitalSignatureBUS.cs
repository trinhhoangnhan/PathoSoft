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

        // Cấu hình chung và thông tin người ký được lưu ở hai bảng hiện có.
        public static void SaveGlobalConfiguration(DigitalSignatureConfigurationDTO item,
            string updatedBy, SqlConnection connection)
        {
            ValidateGlobal(item);
            DigitalSignatureDAO.SaveGlobalConfiguration(item, updatedBy, connection);
        }

        public static void SaveCurrentUserMapping(DigitalSignatureConfigurationDTO item,
            string loginName, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(loginName) ||
                !string.Equals(item.LoginName, loginName, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Chỉ được cập nhật tài khoản ký của người dùng đang đăng nhập.");
            if (string.IsNullOrWhiteSpace(item.SsoUserName) != string.IsNullOrWhiteSpace(item.SsoPassword))
                throw new ArgumentException("Tài khoản SSO riêng phải có cả tên và mật khẩu.");
            if (string.IsNullOrWhiteSpace(item.SsoUserName))
            {
                DigitalSignatureConfigurationDTO global = GetConfiguration(loginName, connection);
                if (string.IsNullOrWhiteSpace(global.SystemSsoUserName) ||
                    string.IsNullOrWhiteSpace(global.SystemSsoPassword))
                    throw new ArgumentException("Vui lòng cấu hình tài khoản SSO hệ thống hoặc tài khoản SSO riêng.");
            }
            ValidateUserMapping(item);
            if (item.SignatureType.HasValue && item.SignatureType.Value <= 0)
                throw new ArgumentException("Signature type phải là số nguyên dương.");
            if (string.IsNullOrWhiteSpace(item.SignatureUserName) !=
                string.IsNullOrWhiteSpace(item.SignaturePassword))
                throw new ArgumentException("Vui lòng nhập đầy đủ tài khoản và mật khẩu HSM.");
            DigitalSignatureDAO.SaveCurrentUserMapping(item, loginName, connection);
        }

        public static DigitalSignatureConfigurationDTO GetCurrentUserMapping(
            string loginName, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(loginName))
                throw new ArgumentException("Không xác định được người dùng đang đăng nhập.");
            return DigitalSignatureDAO.GetCurrentUserMapping(loginName, connection) ??
                DigitalSignatureConfigurationDTO.CreateDefault(loginName);
        }

        private static void ValidateUserMapping(DigitalSignatureConfigurationDTO item)
        {
            if (!DigitalSignatureMappingTypes.IsSupported(item.MappingType))
                throw new ArgumentException("Mapping type không có trong năm loại được HSM hỗ trợ.");
            if (string.IsNullOrWhiteSpace(item.MappingUserId) ||
                string.IsNullOrWhiteSpace(item.UserFullName))
                throw new ArgumentException("Vui lòng nhập mã ánh xạ và họ tên người ký.");
            long numericId;
            if (DigitalSignatureMappingTypes.RequiresNumericId(item.MappingType) &&
                (!long.TryParse(item.MappingUserId, out numericId) || numericId <= 0))
                throw new ArgumentException("Mã ánh xạ của HISUserId, HISNhanVienId, HISPatientId phải là số nguyên dương.");
        }

        private static void ValidateGlobal(DigitalSignatureConfigurationDTO item)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (string.IsNullOrWhiteSpace(item.SystemSsoUserName) ||
                string.IsNullOrWhiteSpace(item.SystemSsoPassword))
                throw new ArgumentException("Vui lòng nhập tài khoản SSO hệ thống bệnh viện.");
            if (item.CancelReasonCode < 0)
                throw new ArgumentException("Mã lý do hủy ký phải là số nguyên không âm.");
            if (string.IsNullOrWhiteSpace(item.SsoApiUrl) ||
                string.IsNullOrWhiteSpace(item.HsmApiUrl))
                throw new ArgumentException("Vui lòng nhập địa chỉ API SSO và HSM.");
            if (string.IsNullOrWhiteSpace(item.ClientId) ||
                string.IsNullOrWhiteSpace(item.ClientSecret) ||
                string.IsNullOrWhiteSpace(item.Scope) ||
                string.IsNullOrWhiteSpace(item.AppSignature))
                throw new ArgumentException("Vui lòng nhập đầy đủ cấu hình ứng dụng ký số.");
            if (item.TimeoutSeconds < 5 || item.TimeoutSeconds > 600)
                throw new ArgumentException("Thời gian chờ API phải từ 5 đến 600 giây.");
            if (item.SignaturePercent < 1 || item.SignaturePercent > 100 || item.SignaturePage < 1)
                throw new ArgumentException("Vị trí và tỷ lệ chữ ký không hợp lệ.");
            if (string.IsNullOrWhiteSpace(item.SignedPdfRootPath) ||
                string.IsNullOrWhiteSpace(item.FileShareUserName) ||
                string.IsNullOrWhiteSpace(item.FileSharePassword))
                throw new ArgumentException("Vui lòng nhập đầy đủ cấu hình thư mục PDF ký số.");
            if (string.IsNullOrWhiteSpace(item.SignedFileNamePattern) ||
                item.SignedFileNamePattern.IndexOf("{IDChiDinhChiTiet}", StringComparison.OrdinalIgnoreCase) < 0 ||
                item.SignedFileNamePattern.IndexOf("{CodeBenhPham}", StringComparison.OrdinalIgnoreCase) < 0)
                throw new ArgumentException("Mẫu tên file phải có {IDChiDinhChiTiet} và {CodeBenhPham}.");
        }

        public static long InsertLog(DigitalSignatureLogDTO item, SqlConnection connection)
        {
            return DigitalSignatureDAO.InsertLog(item, connection);
        }

        public static SignedPdfOutputDTO GetSignedPdfOutput(
            string soTieuBan, string loaiKetQua, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Số tiêu bản không hợp lệ.");
            string type = (loaiKetQua ?? string.Empty).Trim().ToUpperInvariant();
            if (type != "GPB" && type != "FNA" && type != "PAP")
                throw new ArgumentException("Loại kết quả không hợp lệ.");
            return DigitalSignatureDAO.GetSignedPdfOutput(soTieuBan.Trim(), type, connection);
        }

        public static ResultDoctorAccessDTO GetResultDoctorAccess(
            string soTieuBan, string loaiKetQua, SqlConnection connection)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan))
                throw new ArgumentException("Số tiêu bản không hợp lệ.");
            string type = (loaiKetQua ?? string.Empty).Trim().ToUpperInvariant();
            if (type != "GPB" && type != "FNA" && type != "PAP")
                throw new ArgumentException("Loại kết quả không hợp lệ.");
            return DigitalSignatureDAO.GetResultDoctorAccess(soTieuBan.Trim(), type, connection);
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

        public static HISDigitalSignatureContextDTO GetHisContext(
            string soTieuBan, SqlConnection connection)
        {
            return DigitalSignatureDAO.GetHisContext(soTieuBan, connection);
        }

        // Luồng ký số hiện tại truyền thêm IDChiDinh; giữ overload cũ cho
        // những màn hình còn tra cứu bằng số tiêu bản.
        public static HISDigitalSignatureContextDTO GetHisContext(
            long idChiDinh, string soTieuBan, SqlConnection connection)
        {
            return DigitalSignatureDAO.GetHisContext(idChiDinh, soTieuBan, connection);
        }

        public static HISDigitalSignatureContextDTO GetHisContext(
            string soTieuBan, long idChiDinh, SqlConnection connection)
        {
            return DigitalSignatureDAO.GetHisContext(idChiDinh, soTieuBan, connection);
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
            if (string.IsNullOrWhiteSpace(item.SignedPdfRootPath))
                throw new ArgumentException("Vui lòng nhập thư mục lưu PDF ký số.");
            if (string.IsNullOrWhiteSpace(item.FileShareUserName) ||
                string.IsNullOrWhiteSpace(item.FileSharePassword))
                throw new ArgumentException("Vui lòng nhập tài khoản Windows truy cập thư mục PDF ký số.");
            if (string.IsNullOrWhiteSpace(item.SignedFileNamePattern) ||
                item.SignedFileNamePattern.IndexOf("{IDChiDinhChiTiet}", StringComparison.OrdinalIgnoreCase) < 0 ||
                item.SignedFileNamePattern.IndexOf("{CodeBenhPham}", StringComparison.OrdinalIgnoreCase) < 0)
                throw new ArgumentException("Mẫu tên file phải có {IDChiDinhChiTiet} và {CodeBenhPham}.");
        }
    }
}
