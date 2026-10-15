using System;

namespace DTO
{
    public static class DigitalSignatureMappingTypes
    {
        public static bool IsSupported(string value)
        {
            return value == "HISUserId" || value == "HISNhanVienId" ||
                value == "HISLogin" || value == "HISPatientId" ||
                value == "HINNOUserId";
        }

        public static bool RequiresNumericId(string value)
        {
            return value == "HISUserId" || value == "HISNhanVienId" ||
                value == "HISPatientId";
        }
    }

    public class DigitalSignatureConfigurationDTO
    {
        public string SsoApiUrl { get; set; }
        public string HsmApiUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Scope { get; set; }
        public string AppSignature { get; set; }
        public string Reason { get; set; }
        public bool PositionIsFindText { get; set; }
        public string SignaturePosition { get; set; }
        public bool IsInitialSignature { get; set; }
        public int SignaturePercent { get; set; }
        public int SignaturePage { get; set; }
        public string SignatureCoordinates { get; set; }
        public bool AllowInvalidSsl { get; set; }
        public int TimeoutSeconds { get; set; }
        public bool IsActive { get; set; }
        public string SignedPdfRootPath { get; set; }
        public string FileShareUserName { get; set; }
        public string FileSharePassword { get; set; }
        public string SignedFileNamePattern { get; set; }
        public string SystemSsoUserName { get; set; }
        public string SystemSsoPassword { get; set; }
        public int CancelReasonCode { get; set; }

        public string LoginName { get; set; }
        public string SsoUserName { get; set; }
        public string SsoPassword { get; set; }
        public string MappingType { get; set; }
        public string MappingUserId { get; set; }
        public string UserFullName { get; set; }
        public string CCCD { get; set; }
        public int? SignatureType { get; set; }
        public string SignatureUserName { get; set; }
        public string SignaturePassword { get; set; }
        public bool UserIsActive { get; set; }

        public static DigitalSignatureConfigurationDTO CreateDefault(string loginName)
        {
            return new DigitalSignatureConfigurationDTO
            {
                SsoApiUrl = "https://sso.benhvien175.vn",
                HsmApiUrl = "https://192.1.1.146:1759",
                ClientId = "hsm-local-1759",
                ClientSecret = "hsm_secret",
                Scope = "hsm_api offline_access",
                AppSignature = string.Empty,
                Reason = "Ký và phát hành kết quả giải phẫu bệnh",
                PositionIsFindText = false,
                SignaturePosition = string.Empty,
                IsInitialSignature = false,
                SignaturePercent = 100,
                SignaturePage = 1,
                CancelReasonCode = 1,
                SignatureCoordinates = "200,200",
                AllowInvalidSsl = false,
                TimeoutSeconds = 120,
                IsActive = true,
                SignedPdfRootPath = @"\\192.1.1.124\Signed_PDF_GPB$",
                SignedFileNamePattern = "{IDChiDinhChiTiet}_{CodeBenhPham}_signed_0.pdf",
                LoginName = loginName ?? string.Empty,
                SsoUserName = loginName ?? string.Empty,
                MappingType = "HISLogin",
                MappingUserId = loginName ?? string.Empty,
                UserIsActive = true
            };
        }
    }

    public class DigitalSignatureResultDTO
    {
        public bool IsSignedSuccess { get; set; }
        // data.signedUUID identifies the signing session.
        public string SignedUUID { get; set; }
        // data.signedData[i].signedUUID identifies the file for remove-signature.
        public string SignedFileUUID { get; set; }
        public int? SignatureType { get; set; }
        public string BillCode { get; set; }
        public DateTime? BillDate { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string Certificate { get; set; }
        public string SignedFileName { get; set; }
        public byte[] SignedFileData { get; set; }
        public string SignedFilePath { get; set; }
        public string SignerUserId { get; set; }
    }

    public class DigitalSignatureLogDTO
    {
        public long LogID { get; set; }
        public string SoTieuBan { get; set; }
        public string LoaiKetQua { get; set; }
        public long? IDChiTietChiDinh { get; set; }
        public string UnsignedPdfPath { get; set; }
        public string SignedPdfPath { get; set; }
        public string ArchivedPdfPath { get; set; }
        public string SignedUUID { get; set; }
        public string SignedFileUUID { get; set; }
        public int? SignatureType { get; set; }
        public string BillCode { get; set; }
        public DateTime? BillDate { get; set; }
        public string Certificate { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public bool IsSignedSuccess { get; set; }
        public bool HisCompleted { get; set; }
        public string CreatedBy { get; set; }
    }

    public class DigitalSignaturePublishResultDTO
    {
        public DigitalSignatureResultDTO SignatureResult { get; set; }
        public bool HisCompleted { get; set; }
        public bool HasHisOrder { get; set; }
        public string SignedFilePath { get; set; }
        public string ArchivedFilePath { get; set; }
    }

    public class SignedPdfOutputDTO
    {
        public bool IsSigned { get; set; }
        public string SignedPdfPath { get; set; }
        public string ArchivedPdfPath { get; set; }
    }

    public class ResultDoctorAccessDTO
    {
        public bool HasResult { get; set; }
        public bool IsSigned { get; set; }
        public string DoctorId { get; set; }
        public string ReviewerId { get; set; }
    }

    public class HISDigitalSignatureContextDTO
    {
        public long? IDChiDinh { get; set; }
        public long? IDChiTietChiDinh { get; set; }
        public string CodeBenhPham { get; set; }
        public int NguoiTao { get; set; }
    }
}
