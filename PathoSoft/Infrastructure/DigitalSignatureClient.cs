// File: PathoSoft/Infrastructure/DigitalSignatureClient.cs
// Version: v2026.10.10.5
// Updated: 2026-10-10
// Changes: Serialize cancellation audit identifiers as JSON strings and retain the entered override reason.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PathoSoft.Infrastructure
{
    /// <summary>Client độc lập cho luồng SSO -> hồ sơ HSM -> ký PDF của BV175.</summary>
    public sealed class DigitalSignatureClient : IDisposable
    {
        private readonly DigitalSignatureConfigurationDTO configuration;
        private readonly HttpClient ssoClient;
        private readonly HttpClient hsmClient;
        private string ssoCertificateError;
        private string hsmCertificateError;
        private bool hsmCertificateRejected;
        private static readonly object signatureLogSync = new object();

        // Một file mỗi ngày, nằm cạnh PathoSoft.exe/log. Lỗi ghi log không được làm hỏng quá trình ký.
        private static void LogSigning(string id, string step, string status, string detail = null)
        {
            try
            {
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log");
                string file = Path.Combine(directory, "ky-so-" +
                    DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".log");
                string entry = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz",
                    CultureInfo.InvariantCulture) + " | " + id + " | " + step + " | " + status +
                    (string.IsNullOrEmpty(detail) ? string.Empty : " | " + detail) + Environment.NewLine;
                lock (signatureLogSync)
                {
                    Directory.CreateDirectory(directory);
                    File.AppendAllText(file, entry, new UTF8Encoding(false));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Không ghi được log ký số: " + ex.GetType().Name);
            }
        }

        // Chỉ dùng với mã/thông điệp ngắn của API, tuyệt đối không truyền request, token hay PDF.
        private string SafeLogText(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "(trống)";
            foreach (string marker in new[] { "password", "secret", "token", "bearer",
                "signingfiledata", "signedfiledata", "base64", "signatureby" })
                if (value.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0)
                    return "[ẩn thông tin nhạy cảm]";
            string oneLine = value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
            foreach (string secret in new[] { configuration.ClientSecret,
                configuration.SsoPassword, configuration.SystemSsoPassword,
                configuration.SignaturePassword })
                if (!string.IsNullOrEmpty(secret))
                    oneLine = oneLine.Replace(secret, "[ẩn]");
            oneLine = Regex.Replace(oneLine, @"[A-Za-z0-9+/=_-]{40,}", "[ẩn chuỗi dài]");
            return oneLine.Length > 300 ? oneLine.Substring(0, 300) + "..." : oneLine;
        }

        // Ghi toàn bộ cấu trúc profile, chỉ che bí mật và dữ liệu ảnh/chữ ký.
        // Dùng bản sao để tuyệt đối không thay đổi profile gửi đi ký.
        private void LogSignerProfile(string logId, JObject profile)
        {
            LogJsonPayload(logId, "Lấy hồ sơ người ký", "NỘI DUNG PROFILE", "profile", profile);
        }

        private void LogJsonPayload(string logId, string step, string status, string label, JObject payload)
        {
            if (logId == null || payload == null) return;
            try
            {
                JObject snapshot = (JObject)payload.DeepClone();
                List<JProperty> properties = snapshot.Descendants().OfType<JProperty>().ToList();
                HashSet<string> secrets = new HashSet<string>(StringComparer.Ordinal);
                foreach (string secret in new[] { configuration.ClientSecret,
                    configuration.SsoPassword, configuration.SystemSsoPassword,
                    configuration.SignaturePassword })
                    if (!string.IsNullOrEmpty(secret)) secrets.Add(secret);
                foreach (JProperty property in properties)
                {
                    string field = new string(property.Name.Where(char.IsLetterOrDigit).ToArray())
                        .ToLowerInvariant();
                    bool isSecret = field.Contains("password") || field.Contains("passwd") ||
                        field == "pwd" || field.Contains("secret") || field.Contains("token") ||
                        field.Contains("authorization") || field.Contains("privatekey") ||
                        field.Contains("apikey") || field.Contains("cookie") ||
                        field == "bearer" || field == "pin" || field == "otp";
                    bool isBinary = field.Contains("signatureimage") ||
                        field.Contains("signingfiledata") || field.Contains("signedfiledata") ||
                        field == "signedvalue";
                    if (!isSecret && !isBinary) continue;
                    if (isSecret && property.Value.Type == JTokenType.String)
                    {
                        string secret = property.Value.Value<string>();
                        if (!string.IsNullOrEmpty(secret)) secrets.Add(secret);
                    }
                    if (property.Value.Type != JTokenType.Null)
                        property.Value = isSecret ? "[đã ẩn]" :
                            DescribeBinaryPayloadForLog(property.Value);
                }
                // Che cả giá trị bí mật nếu HSM lặp lại chúng trong trường văn bản khác.
                foreach (JValue value in snapshot.Descendants().OfType<JValue>())
                {
                    if (value.Type == JTokenType.Bytes)
                    {
                        value.Value = DescribeBinaryPayloadForLog(value);
                        continue;
                    }
                    if (value.Type != JTokenType.String) continue;
                    string text = value.Value<string>();
                    foreach (string secret in secrets.OrderByDescending(x => x.Length))
                        text = secret.Length < 4
                            ? (text == secret ? "[đã ẩn]" : text)
                            : text.Replace(secret, "[đã ẩn]");
                    value.Value = text;
                }
                // JSON một dòng: giữ đủ nội dung, không dùng SafeLogText (giới hạn 300 ký tự).
                LogSigning(logId, step, status, label + "=" + snapshot.ToString(Formatting.None));
            }
            catch (Exception ex)
            {
                // Chẩn đoán không được làm thất bại thao tác ký hoặc lộ JSON nguyên gốc.
                LogSigning(logId, step, "KHÔNG GHI ĐƯỢC " + label.ToUpperInvariant(),
                    "errorType=" + ex.GetType().Name);
            }
        }

        private static string DescribeBinaryPayloadForLog(JToken value)
        {
            string size = string.Empty;
            if (value.Type == JTokenType.String)
                size = "; chars=" + value.Value<string>().Length;
            else if (value is JArray)
                size = "; items=" + ((JArray)value).Count;
            else if (value.Type == JTokenType.Bytes)
                size = "; bytes=" + value.Value<byte[]>().Length;
            return "[đã ẩn dữ liệu PDF/ảnh/chữ ký; type=" + value.Type + size + "]";
        }

        public DigitalSignatureClient(DigitalSignatureConfigurationDTO configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            this.configuration = configuration;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            // Ghi lại lỗi chứng chỉ SSO nhưng vẫn bắt buộc xác thực đầy đủ.
            // Tùy chọn bỏ qua xác thực SSL chỉ áp dụng cho host/cổng HSM được cấu hình.
            HttpClientHandler ssoHandler = new HttpClientHandler();
            ssoHandler.ServerCertificateCustomValidationCallback =
                (request, certificate, chain, errors) =>
                {
                    if (errors == SslPolicyErrors.None) return true;
                    ssoCertificateError = DescribeCertificateError("SSO", errors, certificate, chain);
                    return false;
                };
            ssoClient = new HttpClient(ssoHandler);
            HttpClientHandler hsmHandler = new HttpClientHandler();
            hsmHandler.ServerCertificateCustomValidationCallback =
                (request, certificate, chain, errors) =>
                {
                    if (errors == SslPolicyErrors.None) return true;
                    hsmCertificateError = DescribeCertificateError("HSM", errors, certificate, chain);
                    bool accepted = configuration.AllowInvalidSsl && certificate != null &&
                        IsConfiguredHsmRequest(request);
                    hsmCertificateRejected = !accepted;
                    return accepted;
                };
            hsmClient = new HttpClient(hsmHandler);
            ssoClient.Timeout = TimeSpan.FromSeconds(configuration.TimeoutSeconds);
            hsmClient.Timeout = TimeSpan.FromSeconds(configuration.TimeoutSeconds);
        }

        private bool IsConfiguredHsmRequest(HttpRequestMessage request)
        {
            Uri endpoint;
            return request != null && request.RequestUri != null &&
                Uri.TryCreate(configuration.HsmApiUrl, UriKind.Absolute, out endpoint) &&
                string.Equals(endpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(request.RequestUri.Scheme, endpoint.Scheme, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(request.RequestUri.Host, endpoint.Host, StringComparison.OrdinalIgnoreCase) &&
                request.RequestUri.Port == endpoint.Port;
        }

        private static string DescribeCertificateError(string endpoint, SslPolicyErrors errors,
            X509Certificate2 certificate, X509Chain chain)
        {
            try
            {
                string chainErrors = chain == null ? string.Empty : string.Join("; ",
                    chain.ChainStatus.Select(x => x.Status + ": " +
                        (x.StatusInformation ?? string.Empty).Trim()));
                if (certificate == null)
                    return "Lỗi chứng chỉ " + endpoint + ": " + errors + "; máy chủ không cung cấp chứng chỉ" +
                        (string.IsNullOrWhiteSpace(chainErrors) ? string.Empty : "; Chain=" + chainErrors);

                X509Extension san = certificate.Extensions["2.5.29.17"];
                return "Lỗi chứng chỉ " + endpoint + ": " + errors +
                    "; Subject=" + certificate.Subject + "; Issuer=" + certificate.Issuer +
                    "; NotBefore=" + certificate.NotBefore.ToString("yyyy-MM-dd HH:mm:ss") +
                    "; NotAfter=" + certificate.NotAfter.ToString("yyyy-MM-dd HH:mm:ss") +
                    (san == null ? "; SAN=(không có)" : "; SAN=" + san.Format(false)) +
                    (string.IsNullOrWhiteSpace(chainErrors) ? string.Empty : "; Chain=" + chainErrors);
            }
            catch (Exception)
            {
                // Chẩn đoán không được làm thay đổi quyết định xác thực TLS.
                return "Lỗi chứng chỉ " + endpoint + ": " + errors;
            }
        }

        private static bool HasAuthenticationError(Exception exception)
        {
            for (Exception current = exception; current != null; current = current.InnerException)
                if (current is AuthenticationException) return true;
            return false;
        }

        public async Task<string> TestConnectionAsync()
        {
            string token = await LoginAsync().ConfigureAwait(false);
            JObject profile = await GetUserProfileAsync(token).ConfigureAwait(false);
            string name = GetString(profile, "userFullName");
            string userId = GetString(profile, "userId");
            return string.IsNullOrWhiteSpace(name) ? userId : name + " (" + userId + ")";
        }

        public async Task<JArray> GetActiveSignatureTypesAsync()
        {
            string token = await LoginAsync().ConfigureAwait(false);
            using (HttpRequestMessage request = CreateBearerRequest(
                HttpMethod.Get, BuildUrl(configuration.HsmApiUrl, "api/hsm-hub"), token))
            {
                JObject response = await SendForJsonAsync(request).ConfigureAwait(false);
                EnsureSucceeded(response, "Không lấy được danh sách loại chữ ký HSM.");
                return response["data"] as JArray ?? new JArray();
            }
        }

        public async Task<DigitalSignatureResultDTO> SignPdfAsync(
            string unsignedPdfPath, string signedPdfPath)
        {
            string logId = Guid.NewGuid().ToString("N");
            string step = "Kiểm tra PDF";
            Stopwatch elapsed = Stopwatch.StartNew();
            LogSigning(logId, step, "BẮT ĐẦU");
            try
            {
                if (!File.Exists(unsignedPdfPath))
                    throw new FileNotFoundException("Không tìm thấy tệp PDF cần ký.", unsignedPdfPath);
                LogSigning(logId, step, "THÀNH CÔNG");

                step = "Đăng nhập SSO";
                LogSigning(logId, step, "BẮT ĐẦU");
                string token = await LoginAsync(logId).ConfigureAwait(false);
                LogSigning(logId, step, "THÀNH CÔNG");

                step = "Lấy hồ sơ người ký";
                LogSigning(logId, step, "BẮT ĐẦU");
                JObject profile = await GetUserProfileAsync(token, logId).ConfigureAwait(false);
                LogSigning(logId, step, "THÀNH CÔNG");

                step = "Chọn tài khoản ký và chuẩn bị PDF";
                LogSigning(logId, step, "BẮT ĐẦU");
                LogAvailableSignatureAccounts(logId, profile);
                JObject account = SelectSignatureAccount(profile);
                string signerUserId = GetString(profile, "userId");
                if (string.IsNullOrWhiteSpace(signerUserId))
                    throw new InvalidOperationException("HSM không trả về userId của người ký.");

                byte[] pdfBytes = File.ReadAllBytes(unsignedPdfPath);
                LogSigning(logId, step, "THÀNH CÔNG", "pdfBytes=" + pdfBytes.Length);
                string appSignature = configuration.AppSignature.Trim();
                string md5 = ComputeMd5Upper("[" + appSignature + "]@[" + signerUserId + "]@[BVQY175]");

                JObject signatureBy = (JObject)profile.DeepClone();
                signatureBy.Remove("signatureAccountDefault");
                signatureBy.Remove("signatureAccounts");
                signatureBy["MachineName"] = Environment.MachineName;
                signatureBy["LocalIP"] = new JArray(GetLocalIpAddresses());

                int? signatureType = configuration.SignatureType;
                if (!signatureType.HasValue && account != null)
                    signatureType = GetNullableInt(account, "signatureType");
                string signatureTypeName = account == null ? null : GetString(account, "signatureTypeName");
                string accountUserName = FirstNonEmpty(configuration.SignatureUserName,
                    account == null ? null : GetString(account, "username"));
                string accountPassword = FirstNonEmpty(configuration.SignaturePassword,
                    account == null ? null : GetString(account, "password"));

                JObject body = new JObject();
                body["SignatureBy"] = signatureBy;
                body["signatureType"] = signatureType.HasValue
                    ? (JToken)new JValue(signatureType.Value) : JValue.CreateNull();
                body["username"] = accountUserName;
                body["password"] = accountPassword;
                body["reason"] = configuration.Reason ?? string.Empty;
                body["signatureImage"] = profile["signatureImage"] == null
                    ? JValue.CreateNull() : profile["signatureImage"].DeepClone();

                JObject positionAtPage = new JObject();
                positionAtPage[configuration.SignaturePage.ToString()] =
                    configuration.SignatureCoordinates ?? "200,200";
                JObject content = new JObject();
                content["mimeType"] = "application/pdf";
                content["SigningFileName"] = Path.GetFileName(unsignedPdfPath);
                content["SigningFileData"] = Convert.ToBase64String(pdfBytes);
                // Ký PDF gửi file qua SigningFileData; ContentHash chỉ dùng cho XML/SHA-256.
                content["Configuration"] = new JObject
                {
                    ["PositionIsFindText"] = configuration.PositionIsFindText,
                    ["SignaturePosition"] = configuration.SignaturePosition ?? string.Empty,
                    ["IsInitialSignature"] = configuration.IsInitialSignature,
                    ["SignaturePercent"] = configuration.SignaturePercent,
                    ["signatureAtPage"] = positionAtPage
                };
                // Giữ đúng chính tả signtureContents trong tài liệu API BV175.
                body["signtureContents"] = new JArray(content);
                LogSigning(logId, step, "CHUẨN BỊ REQUEST PDF", "mimeType=application/pdf; " +
                    "signatureType=" + (signatureType.HasValue ? signatureType.Value.ToString() : "null") +
                    "; signatureTypeName=" + SafeLogText(signatureTypeName) +
                    "; hasContentHash=False; pdfBytes=" + pdfBytes.Length);
                // Ghi bản sao body đã che thông tin nhạy cảm trước khi gửi HSM.
                LogJsonPayload(logId, step, "NỘI DUNG BODY", "body", body);
                string url = BuildUrl(configuration.HsmApiUrl,
                    "api/hsm-hub/" + Uri.EscapeDataString(appSignature) +
                    "/signature?md5String=" + Uri.EscapeDataString(md5));
                step = "Gửi yêu cầu ký HSM";
                LogSigning(logId, step, "BẮT ĐẦU");
                using (HttpRequestMessage request = CreateBearerRequest(HttpMethod.Post, url, token))
                {
                    request.Content = CreateJsonContent(body);
                    JObject response = await SendForJsonAsync(request, false, logId, "HSM ký PDF")
                        .ConfigureAwait(false);
                    LogSigning(logId, step, "ĐÃ NHẬN PHẢN HỒI", "succeeded=" +
                        GetString(response, "succeeded"));
                    EnsureSucceeded(response, "Cổng ký số từ chối yêu cầu ký PDF.");
                    step = "Kiểm tra dữ liệu PDF đã ký";
                    LogSigning(logId, step, "BẮT ĐẦU");
                    JObject data = response["data"] as JObject;
                    if (data == null) throw new InvalidOperationException("Cổng ký số không trả về dữ liệu kết quả.");

                    LogSigning(logId, step, "PHẢN HỒI HSM", "isSignedSuccess=" +
                        GetString(data, "isSignedSuccess") + "; responseCode=" +
                        SafeLogText(GetString(data, "responseCode")) + "; responseMessage=" +
                        SafeLogText(GetString(data, "responseMessage")) +
                        "; signatureType=" + SafeLogText(GetString(data, "signatureType")));

                    if (!GetBoolean(data, "isSignedSuccess"))
                        throw new InvalidOperationException("HSM không xác nhận ký thành công " +
                            "(data.isSignedSuccess=false). " + FirstNonEmpty(
                                GetString(data, "responseMessage"), GetString(response, "messages"),
                                "Kiểm tra mã phản hồi: " + GetString(data, "responseCode")));

                    // Tài liệu BV175 mô tả signedData là danh sách. Một số phiên bản
                    // HSM trả một object; chấp nhận cả hai và kiểm tra trước khi đọc.
                    JToken signedDataToken = data.GetValue("signedData", StringComparison.OrdinalIgnoreCase);
                    LogSigning(logId, step, "KIỂM TRA signedData", "type=" +
                        (signedDataToken == null ? "missing" : signedDataToken.Type.ToString()) +
                        "; count=" + (signedDataToken is JArray ? ((JArray)signedDataToken).Count :
                        signedDataToken is JObject ? 1 : 0));

                    JArray signedArray = signedDataToken as JArray;

                    JObject signedObject = signedDataToken as JObject;
                    if (signedArray == null && signedObject == null)
                        throw new InvalidOperationException("HSM báo ký thành công nhưng " +
                            "data.signedData bị thiếu hoặc sai kiểu (" +
                            (signedDataToken == null ? "thiếu" : signedDataToken.Type.ToString()) +
                            "). Cần danh sách file đã ký hoặc một object file đã ký.");

                    JObject signedData = null;
                    byte[] signedBytes = null;
                    IEnumerable<JObject> files = signedArray == null
                        ? new[] { signedObject }
                        : signedArray.OfType<JObject>();
                    bool hasPdfWithoutUuid = false;
                    int inspectedFiles = 0;
                    int missingPdfData = 0;
                    int invalidPdfData = 0;
                    foreach (JObject file in files)
                    {
                        inspectedFiles++;
                        JToken fileData = file.GetValue("signedFileData", StringComparison.OrdinalIgnoreCase);
                        // Ghi tên trường và kiểu dữ liệu, không ghi signedValue/PDF/UUID.
                        if (inspectedFiles <= 3)
                        {
                            string keys = string.Join(",", file.Properties().Take(20)
                                .Select(p => Regex.Replace(p.Name, @"[^A-Za-z0-9_-]", "_").Substring(
                                    0, Math.Min(p.Name.Length, 60))));
                            LogSigning(logId, step, "CẤU TRÚC signedData", "item=" + inspectedFiles +
                                "; fieldCount=" + file.Properties().Count() + "; keys=" + keys +
                                "; mimeType=" + SafeLogText(GetString(file, "mimeType")) +
                                "; signedFileDataType=" +
                                (fileData == null ? "missing" : fileData.Type.ToString()) +
                                "; hasSignedValue=" +
                                (file.GetValue("signedValue", StringComparison.OrdinalIgnoreCase) != null) +
                                "; isFDFFile=" + SafeLogText(GetString(file, "isFDFFile")));
                        }
                        if (fileData == null || fileData.Type == JTokenType.Null)
                        {
                            missingPdfData++;
                            continue;
                        }
                        byte[] bytes = DecodeBytes(fileData);
                        if (bytes == null || bytes.Length < 5 ||
                            bytes[0] != (byte)'%' || bytes[1] != (byte)'P' ||
                            bytes[2] != (byte)'D' || bytes[3] != (byte)'F' ||
                            bytes[4] != (byte)'-' ||
                            !string.Equals(GetString(file, "mimeType"), "application/pdf",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            invalidPdfData++;
                            continue;
                        }
                        if (string.IsNullOrWhiteSpace(GetString(file, "signedUUID")))
                        {
                            hasPdfWithoutUuid = true;
                            continue;
                        }
                        signedData = file;
                        signedBytes = bytes;
                        break;
                    }
                    LogSigning(logId, step, signedData == null ? "KHÔNG HỢP LỆ" : "THÀNH CÔNG",
                        "inspectedFiles=" + inspectedFiles + "; signedBytes=" +
                        (signedBytes == null ? 0 : signedBytes.Length) +
                        "; missingPdfData=" + missingPdfData + "; invalidPdfData=" +
                        invalidPdfData + "; missingFileUuid=" + hasPdfWithoutUuid);
                    if (signedData == null)
                        throw new InvalidOperationException(hasPdfWithoutUuid
                            ? "HSM trả về PDF đã ký nhưng thiếu signedData[i].signedUUID; " +
                              "không thể hủy ký an toàn."
                            : "HSM báo ký thành công nhưng data.signedData không có PDF đã ký " +
                              "(signedFileData thiếu hoặc không hợp lệ). Loại ký " +
                              (signatureType.HasValue ? signatureType.Value.ToString() : "không xác định") +
                              " đang trả về dữ liệu chữ ký mà không trả file PDF; " +
                              "kiểm tra quyền ký PDF của tài khoản với BV175 và danh sách loại ký trong log.");
                    string fileUuid = GetString(signedData, "signedUUID");
                    step = "Lưu PDF đã ký";
                    LogSigning(logId, step, "BẮT ĐẦU", "signedBytes=" + signedBytes.Length);
                    string directory = Path.GetDirectoryName(signedPdfPath);
                    if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
                    File.WriteAllBytes(signedPdfPath, signedBytes);
                    LogSigning(logId, step, "THÀNH CÔNG");
                    DigitalSignatureResultDTO result = new DigitalSignatureResultDTO
                    {
                        IsSignedSuccess = true,
                        SignedUUID = GetString(data, "signedUUID"),
                        SignedFileUUID = fileUuid,
                        SignatureType = GetNullableInt(data, "signatureType") ?? signatureType,
                        BillCode = GetString(data, "billCode"),
                        BillDate = GetNullableDate(data, "billDate"),
                        ResponseCode = GetString(data, "responseCode"),
                        ResponseMessage = GetString(data, "responseMessage"),
                        Certificate = GetTokenText(data["certificate"]),
                        SignedFileName = GetString(signedData, "signedFileName"),
                        SignedFileData = signedBytes,
                        SignedFilePath = signedPdfPath,
                        SignerUserId = signerUserId
                    };
                    LogSigning(logId, "Ký PDF", "HOÀN TẤT", "elapsedMs=" + elapsed.ElapsedMilliseconds);
                    return result;
                }
            }
            catch (Exception ex)
            {
                LogSigning(logId, step, "THẤT BẠI", "errorType=" + ex.GetType().Name +
                    "; hresult=" + ex.HResult.ToString("X8", CultureInfo.InvariantCulture) +
                    "; elapsedMs=" + elapsed.ElapsedMilliseconds);
                throw;
            }
        }

        /// <summary>Hủy bằng signedData[i].signedUUID của tệp PDF, không dùng mã phiên ký.</summary>
        public async Task RemoveSignatureAsync(string signedFileUuid, string reason)
        {
            string logId = Guid.NewGuid().ToString("N");
            string step = "Kiểm tra yêu cầu hủy ký";
            try
            {
                signedFileUuid = (signedFileUuid ?? string.Empty).Trim();
                reason = (reason ?? string.Empty).Trim();
                string appSignature = (configuration.AppSignature ?? string.Empty).Trim();
                if (signedFileUuid.Length == 0)
                    throw new ArgumentException("Không tìm thấy mã tệp PDF đã ký.", "signedFileUuid");
                if (appSignature.Length == 0)
                    throw new InvalidOperationException("Chưa cấu hình AppSignature để hủy ký.");
                if (reason.Length == 0)
                    throw new ArgumentException("Phải nhập nội dung lý do hủy ký.", "reason");

                step = "Đăng nhập SSO để hủy ký";
                string token = await LoginAsync(logId).ConfigureAwait(false);
                step = "Lấy hồ sơ người hủy ký";
                JObject profile = await GetUserProfileAsync(token, logId).ConfigureAwait(false);
                step = "Kiểm tra SignatureAudit hủy ký";
                JObject audit = BuildCancellationAudit(profile);
                JObject body = new JObject
                {
                    ["UUID"] = signedFileUuid,
                    ["Reason"] = reason,
                    ["SignatureAudit"] = audit
                };
                LogJsonPayload(logId, step, "NỘI DUNG BODY HỦY KÝ", "body", body);
                string md5 = ComputeMd5Upper("[" + appSignature + "]@[" + signedFileUuid + "]@[BVQY175]");
                string url = BuildUrl(configuration.HsmApiUrl,
                    "api/hsm-hub/" + Uri.EscapeDataString(appSignature) +
                    "/remove-signature?md5String=" + Uri.EscapeDataString(md5));
                step = "HSM hủy chữ ký";
                using (HttpRequestMessage request = CreateBearerRequest(HttpMethod.Post, url, token))
                {
                    request.Content = CreateJsonContent(body);
                    JObject response = await SendForJsonAsync(request, false, logId, step)
                        .ConfigureAwait(false);
                    EnsureSucceeded(response, "Cổng ký số không chấp nhận hủy chữ ký.");
                }
                LogSigning(logId, step, "THÀNH CÔNG");
            }
            catch (Exception ex)
            {
                LogSigning(logId, step, "THẤT BẠI", "error=" + SafeLogText(ex.Message));
                throw new InvalidOperationException(step + " thất bại. " + ex.Message +
                    "\r\nMã theo dõi hủy ký: " + logId +
                    ". Xem log/ky-so-" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) +
                    ".log.", ex);
            }
        }

        private static JObject BuildCancellationAudit(JObject profile)
        {
            if (profile == null)
                throw new InvalidOperationException("HSM không trả về hồ sơ người hủy ký.");
            JObject audit = new JObject();
            foreach (string field in new[] { "userId", "mappingType", "userFullName" })
            {
                string value = GetString(profile, field).Trim();
                if (value.Length == 0)
                    throw new InvalidOperationException("Hồ sơ người hủy ký thiếu " + field + ".");
                audit[field] = value;
            }
            if (!DigitalSignatureMappingTypes.IsSupported(GetString(audit, "mappingType")))
                throw new InvalidOperationException("mappingType của người hủy ký không đúng hợp đồng BV175.");

            // Gửi mã dưới dạng JSON string; giữ nguyên mã do hồ sơ HSM trả về.
            foreach (string field in new[] { "khoaId", "chucDanhId", "chucVuId" })
            {
                JToken token = profile.GetValue(field, StringComparison.OrdinalIgnoreCase);
                if (token == null || (token.Type != JTokenType.String && token.Type != JTokenType.Integer))
                    throw new InvalidOperationException("SignatureAudit." + field +
                        " phải có giá trị chuỗi hoặc số nguyên trong hồ sơ HSM. " +
                        "Kiểm tra ánh xạ người hủy ký và dữ liệu nhân sự trên HIS/HSM.");
                string value = GetTokenText(token).Trim();
                if (value.Length == 0)
                    throw new InvalidOperationException("Hồ sơ người hủy ký thiếu " + field + ".");
                audit[field] = value;
            }
            foreach (string field in new[] { "khoaFullName", "chucDanhFullName", "chucVuFullName" })
                audit[field] = GetString(profile, field);
            audit["MachineName"] = Environment.MachineName;
            audit["LocalIP"] = new JArray(GetLocalIpAddresses());
            return audit;
        }

        private async Task<string> LoginAsync(string logId = null)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>
            {
                { "grant_type", "password" }, { "client_id", configuration.ClientId ?? string.Empty },
                { "client_secret", configuration.ClientSecret ?? string.Empty },
                { "scope", configuration.Scope ?? string.Empty },
                { "username", string.IsNullOrWhiteSpace(configuration.SystemSsoUserName)
                    ? configuration.SsoUserName ?? string.Empty : configuration.SystemSsoUserName },
                { "password", string.IsNullOrWhiteSpace(configuration.SystemSsoPassword)
                    ? configuration.SsoPassword ?? string.Empty : configuration.SystemSsoPassword }
            };
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,
                BuildUrl(configuration.SsoApiUrl, "connect/bv175")))
            {
                request.Content = new FormUrlEncodedContent(fields);
                JObject response = await SendForJsonAsync(request, true, logId, "SSO")
                    .ConfigureAwait(false);
                string token = GetString(response, "access_token");
                if (string.IsNullOrWhiteSpace(token) && response["data"] is JObject)
                    token = GetString((JObject)response["data"], "access_token");
                if (string.IsNullOrWhiteSpace(token))
                    throw new InvalidOperationException(FirstNonEmpty(GetString(response, "error_description"),
                        GetString(response, "error"), "SSO không trả về access_token."));
                return token;
            }
        }

        private async Task<JObject> GetUserProfileAsync(string token, string logId = null)
        {
            if (!DigitalSignatureMappingTypes.IsSupported(configuration.MappingType) ||
                string.IsNullOrWhiteSpace(configuration.MappingUserId) ||
                string.IsNullOrWhiteSpace(configuration.UserFullName))
                throw new InvalidOperationException("Cấu hình người ký cần mappingType hợp lệ, mã ánh xạ và họ tên người ký.");
            long mappedId;
            if (DigitalSignatureMappingTypes.RequiresNumericId(configuration.MappingType) &&
                (!long.TryParse(configuration.MappingUserId, out mappedId) || mappedId <= 0))
                throw new InvalidOperationException("Mã ánh xạ HISUserId, HISNhanVienId, HISPatientId phải là số nguyên dương.");
            JObject body = new JObject
            {
                ["mappingType"] = configuration.MappingType,
                ["userId"] = configuration.MappingUserId ?? string.Empty,
                ["userFullName"] = configuration.UserFullName ?? string.Empty,
                ["cccd"] = configuration.CCCD ?? string.Empty
            };
            using (HttpRequestMessage request = CreateBearerRequest(HttpMethod.Post,
                BuildUrl(configuration.HsmApiUrl, "api/hsm-hub/user-profile"), token))
            {
                request.Content = CreateJsonContent(body);
                JObject response = await SendForJsonAsync(request, false, logId, "HSM hồ sơ")
                    .ConfigureAwait(false);
                EnsureSucceeded(response, "Không lấy được hồ sơ người ký từ HSM.");
                JObject data = response["data"] as JObject;
                if (data == null) throw new InvalidOperationException("HSM không trả về hồ sơ người ký.");
                LogSignerProfile(logId, data);
                return data;
            }
        }

        private JObject SelectSignatureAccount(JObject profile)
        {
            JArray accounts = profile["signatureAccounts"] as JArray;
            if (configuration.SignatureType.HasValue)
            {
                JObject selected = accounts == null ? null : accounts.OfType<JObject>().FirstOrDefault(x =>
                    GetNullableInt(x, "signatureType") == configuration.SignatureType);
                if (selected == null && profile["signatureAccountDefault"] is JObject)
                {
                    JObject defaultAccount = (JObject)profile["signatureAccountDefault"];
                    if (GetNullableInt(defaultAccount, "signatureType") == configuration.SignatureType)
                        selected = defaultAccount;
                }
                if (selected != null) return selected;
                // Không được lấy thông tin đăng nhập của một tài khoản khác để ký với mã đã cấu hình.
                throw new InvalidOperationException("Loại chữ ký HSM " +
                    configuration.SignatureType.Value + " không có trong hồ sơ người ký. " +
                    "Hãy chọn một mã được cấp trong log ký số hoặc liên hệ BV175 để cấp quyền ký PDF.");
            }
            return profile["signatureAccountDefault"] as JObject ??
                (accounts == null ? null : accounts.OfType<JObject>().FirstOrDefault());
        }

        private void LogAvailableSignatureAccounts(string logId, JObject profile)
        {
            JArray accounts = profile["signatureAccounts"] as JArray;
            JObject defaultAccount = profile["signatureAccountDefault"] as JObject;
            List<JObject> candidates = accounts == null
                ? new List<JObject>() : accounts.OfType<JObject>().ToList();
            if (defaultAccount != null && !candidates.Any(x =>
                GetNullableInt(x, "signatureType") == GetNullableInt(defaultAccount, "signatureType")))
                candidates.Add(defaultAccount);
            string available = string.Join(", ", candidates.Take(20).Select(x =>
                (GetNullableInt(x, "signatureType") == null ? "?" :
                    GetNullableInt(x, "signatureType").Value.ToString()) + ":" +
                SafeLogText(GetString(x, "signatureTypeName"))));
            LogSigning(logId, "Chọn tài khoản ký và chuẩn bị PDF", "CÁC LOẠI ĐƯỢC CẤP",
                "configuredType=" + (configuration.SignatureType.HasValue
                    ? configuration.SignatureType.Value.ToString() : "mặc định") +
                "; defaultType=" + (defaultAccount == null ? "không có" :
                    GetString(defaultAccount, "signatureType")) +
                "; count=" + candidates.Count + "; types=" +
                (available.Length == 0 ? "không có" : available));
        }

        private async Task<JObject> SendForJsonAsync(HttpRequestMessage request, bool isSso = false,
            string logId = null, string apiStep = null)
        {
            HttpResponseMessage httpResponse;
            try
            {
                if (isSso)
                    ssoCertificateError = null;
                else
                {
                    hsmCertificateError = null;
                    hsmCertificateRejected = false;
                }
                httpResponse = await (isSso ? ssoClient : hsmClient)
                    .SendAsync(request).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                string certificateError = isSso ? ssoCertificateError :
                    hsmCertificateRejected ? hsmCertificateError : null;
                Exception reportedError = ex;
                if (!string.IsNullOrWhiteSpace(certificateError))
                    reportedError = new InvalidOperationException(certificateError +
                        ". URL: " + request.RequestUri.AbsoluteUri +
                        (isSso ? string.Empty : ". Cho phép SSL nội bộ HSM=" +
                            configuration.AllowInvalidSsl) +
                        ". Kiểm tra tên/IP trong SAN, thời hạn, đồng hồ máy trạm và chuỗi CA tin cậy.", ex);
                else if (HasAuthenticationError(ex))
                    reportedError = new InvalidOperationException("Kết nối TLS đến " +
                        (isSso ? "SSO" : "HSM") + " thất bại. URL: " +
                        request.RequestUri.AbsoluteUri +
                        ". Kiểm tra chứng chỉ máy chủ và thông tin TLS trong inner exception.", ex);
                if (logId != null)
                    LogSigning(logId, apiStep ?? "HTTP", "LỖI KẾT NỐI",
                        "errorType=" + reportedError.GetType().Name +
                        "; certificateRejected=" + (certificateError != null) +
                        "; detail=" + DescribeConnectionFailure(ex));
                if (!object.ReferenceEquals(reportedError, ex)) throw reportedError;
                throw;
            }
            using (HttpResponseMessage response = httpResponse)
            {
                string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (logId != null)
                    LogSigning(logId, apiStep ?? "HTTP", "PHẢN HỒI",
                        "httpStatus=" + (int)response.StatusCode + "; responseBytes=" +
                        Encoding.UTF8.GetByteCount(raw));
                JObject json;
                try { json = string.IsNullOrWhiteSpace(raw) ? new JObject() : JObject.Parse(raw); }
                catch (JsonException)
                {
                    if (logId != null)
                        LogSigning(logId, apiStep ?? "HTTP", "JSON KHÔNG HỢP LỆ");
                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = SafeLogText(raw);
                        if (logId != null)
                            LogSigning(logId, apiStep ?? "HTTP", "HTTP THẤT BẠI",
                                "httpStatus=" + (int)response.StatusCode + "; error=" + detail);
                        throw new InvalidOperationException((apiStep ?? (isSso ? "SSO" : "HSM")) +
                            " trả về HTTP " + (int)response.StatusCode +
                            ". Phản hồi không phải JSON object. " + detail);
                    }
                    throw new InvalidOperationException((apiStep ?? (isSso ? "SSO" : "HSM")) +
                        " trả dữ liệu không phải JSON hợp lệ. HTTP " + (int)response.StatusCode + ".");
                }
                if (!response.IsSuccessStatusCode)
                {
                    string detail = DescribeApiError(json);
                    if (logId != null)
                        LogSigning(logId, apiStep ?? "HTTP", "HTTP THẤT BẠI",
                            "httpStatus=" + (int)response.StatusCode + "; error=" +
                            detail + "; traceId=" + SafeLogText(GetString(json, "traceId")));
                    throw new InvalidOperationException((apiStep ?? (isSso ? "SSO" : "HSM")) +
                        " trả về HTTP " + (int)response.StatusCode + ". " +
                        (string.IsNullOrWhiteSpace(detail)
                            ? "API không trả thông tin lỗi chi tiết." : detail));
                }
                if (logId != null && json["succeeded"] != null &&
                    string.Equals(GetString(json, "succeeded"), "false",
                        StringComparison.OrdinalIgnoreCase))
                    LogSigning(logId, apiStep ?? "HTTP", "API TỪ CHỐI",
                        "message=" + DescribeApiError(json));
                return json;
            }
        }

        private string DescribeApiError(JObject response)
        {
            List<string> details = new List<string>();
            foreach (string field in new[] { "error_description", "message", "messages", "detail", "errors", "error" })
                AppendApiError(response.GetValue(field, StringComparison.OrdinalIgnoreCase),
                    string.Empty, details);
            if (details.Count == 0)
                AppendApiError(response.GetValue("title", StringComparison.OrdinalIgnoreCase),
                    string.Empty, details);
            string result = string.Join("; ", details.Distinct().ToArray());
            return result.Length > 2000 ? result.Substring(0, 2000) + "..." : result;
        }

        private void AppendApiError(JToken token, string path, List<string> details)
        {
            if (token == null || token.Type == JTokenType.Null || details.Count >= 12) return;
            JObject fields = token as JObject;
            if (fields != null)
            {
                foreach (JProperty field in fields.Properties())
                    AppendApiError(field.Value,
                        string.IsNullOrEmpty(path) ? field.Name : path + "." + field.Name, details);
                return;
            }
            JArray items = token as JArray;
            if (items != null)
            {
                foreach (JToken item in items) AppendApiError(item, path, details);
                return;
            }
            string value = GetTokenText(token);
            if (!string.IsNullOrWhiteSpace(value))
                details.Add(SafeLogText(string.IsNullOrEmpty(path) ? value : path + ": " + value));
        }

        private void EnsureSucceeded(JObject response, string fallback)
        {
            JToken value = response["succeeded"];
            if (value == null || value.Type != JTokenType.Boolean || !value.Value<bool>())
                throw new InvalidOperationException(FirstNonEmpty(DescribeApiError(response), fallback));
        }

        private static HttpRequestMessage CreateBearerRequest(HttpMethod method, string url, string token)
        {
            HttpRequestMessage request = new HttpRequestMessage(method, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return request;
        }

        private static StringContent CreateJsonContent(JObject body)
        {
            return new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json");
        }

        private static string BuildUrl(string root, string relative)
        {
            return (root ?? string.Empty).TrimEnd('/') + "/" + relative.TrimStart('/');
        }

        private static string ComputeMd5Upper(string value)
        {
            using (MD5 md5 = MD5.Create())
                return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "");
        }

        private static string DescribeConnectionFailure(Exception error)
        {
            string detail = string.Empty;
            for (Exception current = error; current != null; current = current.InnerException)
            {
                if (detail.Length > 0) detail += ">";
                detail += current.GetType().Name;
                WebException web = current as WebException;
                if (web != null) detail += "(" + web.Status + ")";
                SocketException socket = current as SocketException;
                if (socket != null) detail += "(" + socket.SocketErrorCode + ")";
                if (detail.Length > 200) break;
            }
            return detail.Length > 200 ? detail.Substring(0, 200) : detail;
        }

        private static IEnumerable<string> GetLocalIpAddresses()
        {
            try
            {
                return Dns.GetHostAddresses(Dns.GetHostName())
                    .Where(x => x.AddressFamily == AddressFamily.InterNetwork)
                    .Select(x => x.ToString()).ToArray();
            }
            catch { return new[] { "127.0.0.1" }; }
        }

        private static byte[] DecodeBytes(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return null;
            if (token.Type == JTokenType.Bytes) return token.Value<byte[]>();
            if (token is JArray)
            {
                try { return ((JArray)token).Select(x => x.Value<byte>()).ToArray(); }
                catch (Exception) { return null; }
            }
            try { return Convert.FromBase64String(token.Value<string>()); }
            catch { return null; }
        }

        private static string GetString(JObject item, string name)
        {
            return item == null ? string.Empty : GetTokenText(item.GetValue(name, StringComparison.OrdinalIgnoreCase));
        }

        private static string GetTokenText(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null) return string.Empty;
            return token.Type == JTokenType.String ? token.Value<string>() : token.ToString(Formatting.None);
        }

        private static bool GetBoolean(JObject item, string name)
        {
            bool result;
            return bool.TryParse(GetString(item, name), out result) && result;
        }

        private static int? GetNullableInt(JObject item, string name)
        {
            int result;
            return int.TryParse(GetString(item, name), out result) ? result : (int?)null;
        }

        private static DateTime? GetNullableDate(JObject item, string name)
        {
            DateTime result;
            return DateTime.TryParse(GetString(item, name), out result) ? result : (DateTime?)null;
        }

        private static string FirstNonEmpty(params string[] values)
        {
            return values == null ? string.Empty :
                values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? string.Empty;
        }

        public void Dispose()
        {
            ssoClient.Dispose();
            hsmClient.Dispose();
        }
    }
}
