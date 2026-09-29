using System;
using System.Collections.Generic;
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
            if (!File.Exists(unsignedPdfPath))
                throw new FileNotFoundException("Không tìm thấy tệp PDF cần ký.", unsignedPdfPath);

            string token = await LoginAsync().ConfigureAwait(false);
            JObject profile = await GetUserProfileAsync(token).ConfigureAwait(false);
            JObject account = SelectSignatureAccount(profile);
            string signerUserId = GetString(profile, "userId");
            if (string.IsNullOrWhiteSpace(signerUserId))
                throw new InvalidOperationException("HSM không trả về userId của người ký.");

            byte[] pdfBytes = File.ReadAllBytes(unsignedPdfPath);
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
            content["ContentHash"] = ComputeSha256Base64(pdfBytes);
            content["ContentHashIsBase64String"] = true;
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

            string url = BuildUrl(configuration.HsmApiUrl,
                "api/hsm-hub/" + Uri.EscapeDataString(appSignature) +
                "/signature?md5String=" + Uri.EscapeDataString(md5));
            using (HttpRequestMessage request = CreateBearerRequest(HttpMethod.Post, url, token))
            {
                request.Content = CreateJsonContent(body);
                JObject response = await SendForJsonAsync(request).ConfigureAwait(false);
                EnsureSucceeded(response, "Cổng ký số từ chối yêu cầu ký PDF.");
                JObject data = response["data"] as JObject;
                if (data == null) throw new InvalidOperationException("Cổng ký số không trả về dữ liệu kết quả.");

                JToken signedDataToken = data["signedData"];
                JObject signedData = signedDataToken as JObject;
                JArray signedArray = signedDataToken as JArray;
                if (signedData == null && signedArray != null && signedArray.Count > 0)
                    signedData = signedArray[0] as JObject;
                byte[] signedBytes = DecodeBytes(signedData == null ? null : signedData["signedFileData"]);
                if (!GetBoolean(data, "isSignedSuccess") || signedBytes == null || signedBytes.Length == 0)
                    throw new InvalidOperationException(FirstNonEmpty(GetString(data, "responseMessage"),
                        GetString(response, "messages"), "Cổng ký số không trả về tệp PDF đã ký."));
                string fileUuid = GetString(signedData, "signedUUID");
                if (string.IsNullOrWhiteSpace(fileUuid))
                    throw new InvalidOperationException("HSM không trả về signedData.signedUUID của tệp PDF; không thể hủy ký an toàn.");

                string directory = Path.GetDirectoryName(signedPdfPath);
                if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
                File.WriteAllBytes(signedPdfPath, signedBytes);

                return new DigitalSignatureResultDTO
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
            }
        }

        /// <summary>Hủy bằng signedData[i].signedUUID của tệp PDF, không dùng mã phiên ký.</summary>
        public async Task RemoveSignatureAsync(string signedFileUuid, int reason)
        {
            if (string.IsNullOrWhiteSpace(signedFileUuid))
                throw new ArgumentException("Không tìm thấy mã tệp PDF đã ký.", "signedFileUuid");
            string token = await LoginAsync().ConfigureAwait(false);
            JObject profile = await GetUserProfileAsync(token).ConfigureAwait(false);
            JObject audit = new JObject();
            foreach (string key in new[] { "userId", "mappingType", "userFullName",
                "khoaId", "khoaFullName", "chucDanhId", "chucDanhFullName",
                "chucVuId", "chucVuFullName" })
                if (profile[key] != null) audit[key] = profile[key].DeepClone();
            audit["MachineName"] = Environment.MachineName;
            audit["LocalIP"] = new JArray(GetLocalIpAddresses());
            string appSignature = (configuration.AppSignature ?? string.Empty).Trim();
            string md5 = ComputeMd5Upper("[" + appSignature + "]@[" + signedFileUuid + "]@[BVQY175]");
            string url = BuildUrl(configuration.HsmApiUrl,
                "api/hsm-hub/" + Uri.EscapeDataString(appSignature) +
                "/remove-signature?md5String=" + Uri.EscapeDataString(md5));
            using (HttpRequestMessage request = CreateBearerRequest(HttpMethod.Post, url, token))
            {
                request.Content = CreateJsonContent(new JObject
                {
                    ["UUID"] = signedFileUuid,
                    ["Reason"] = reason,
                    ["SignatureAudit"] = audit
                });
                JObject response = await SendForJsonAsync(request).ConfigureAwait(false);
                EnsureSucceeded(response, "Cổng ký số không chấp nhận hủy chữ ký.");
            }
        }

        private async Task<string> LoginAsync()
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
#if DEBUG
                // Hiển thị cả giá trị trước khi URL-encode để đối chiếu tài khoản SSO.
                request.Properties["PathoSoft.SsoFields"] = string.Join(Environment.NewLine,
                    fields.Select(field => field.Key + " = " + field.Value));
                ShowApiDebug("LOGIN SSO - trước khi gửi" + Environment.NewLine +
                    request.Method + " " + request.RequestUri.AbsoluteUri + Environment.NewLine +
                    "Content headers:" + Environment.NewLine + request.Content.Headers +
                    "Các trường SSO (giá trị gốc):" + Environment.NewLine +
                    Convert.ToString(request.Properties["PathoSoft.SsoFields"]));
#endif
                JObject response = await SendForJsonAsync(request, true).ConfigureAwait(false);
                string token = GetString(response, "access_token");
                if (string.IsNullOrWhiteSpace(token) && response["data"] is JObject)
                    token = GetString((JObject)response["data"], "access_token");
                if (string.IsNullOrWhiteSpace(token))
                    throw new InvalidOperationException(FirstNonEmpty(GetString(response, "error_description"),
                        GetString(response, "error"), "SSO không trả về access_token."));
                return token;
            }
        }

        private async Task<JObject> GetUserProfileAsync(string token)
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
                JObject response = await SendForJsonAsync(request).ConfigureAwait(false);
                EnsureSucceeded(response, "Không lấy được hồ sơ người ký từ HSM.");
                JObject data = response["data"] as JObject;
                if (data == null) throw new InvalidOperationException("HSM không trả về hồ sơ người ký.");
                return data;
            }
        }

        private JObject SelectSignatureAccount(JObject profile)
        {
            JArray accounts = profile["signatureAccounts"] as JArray;
            if (configuration.SignatureType.HasValue && accounts != null)
            {
                JObject selected = accounts.OfType<JObject>().FirstOrDefault(x =>
                    GetNullableInt(x, "signatureType") == configuration.SignatureType);
                if (selected != null) return selected;
            }
            return profile["signatureAccountDefault"] as JObject ??
                (accounts == null ? null : accounts.OfType<JObject>().FirstOrDefault());
        }

        private async Task<JObject> SendForJsonAsync(HttpRequestMessage request, bool isSso = false)
        {
#if DEBUG
            // Điểm chung cho LoginAsync, lấy profile, ký và hủy ký: hiện đúng request
            // đã gửi cùng phản hồi, bao gồm URL/query, headers và body nguyên văn.
            StringBuilder details = new StringBuilder();
            details.AppendLine("REQUEST")
                .AppendLine(request.Method + " " + request.RequestUri.AbsoluteUri)
                .AppendLine("Headers:").AppendLine(request.Headers.ToString());
            if (request.Content != null)
            {
                details.AppendLine("Content headers:")
                    .AppendLine(request.Content.Headers.ToString())
                    .AppendLine("Body:")
                    .AppendLine(await request.Content.ReadAsStringAsync().ConfigureAwait(false));
            }
            object ssoFields;
            if (request.Properties.TryGetValue("PathoSoft.SsoFields", out ssoFields))
                details.AppendLine("SSO fields (giá trị gốc):")
                    .AppendLine(Convert.ToString(ssoFields));
#endif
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
#if DEBUG
                ShowApiDebug(details.AppendLine("RESPONSE / CONNECTION ERROR:")
                    .AppendLine(reportedError.ToString()).ToString());
#endif
                if (!object.ReferenceEquals(reportedError, ex)) throw reportedError;
                throw;
            }
            using (HttpResponseMessage response = httpResponse)
            {
                string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#if DEBUG
                details.AppendLine("RESPONSE")
                    .AppendLine("HTTP " + (int)response.StatusCode + " " + response.ReasonPhrase)
                    .AppendLine("Headers:").AppendLine(response.Headers.ToString())
                    .AppendLine("Content headers:").AppendLine(response.Content.Headers.ToString())
                    .AppendLine("Body:").AppendLine(raw);
                ShowApiDebug(details.ToString());
#endif
                JObject json;
                try { json = string.IsNullOrWhiteSpace(raw) ? new JObject() : JObject.Parse(raw); }
                catch (JsonException)
                {
                    throw new InvalidOperationException("API ký số trả dữ liệu không hợp lệ. HTTP " +
                        (int)response.StatusCode + ": " + raw);
                }
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException(FirstNonEmpty(GetString(json, "error_description"),
                        GetString(json, "message"), GetString(json, "messages"),
                        "API ký số trả về HTTP " + (int)response.StatusCode + "."));
                return json;
            }
        }

#if DEBUG
        private static void ShowApiDebug(string details)
        {
            System.Diagnostics.Debug.WriteLine(details);
            try
            {
                System.Windows.Forms.MessageBox.Show(details, "DEBUG - API ký số BV175",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Cửa sổ chẩn đoán không được làm thay đổi kết quả gọi API.
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }
#endif

        private static void EnsureSucceeded(JObject response, string fallback)
        {
            JToken value = response["succeeded"];
            if (value == null || value.Type != JTokenType.Boolean || !value.Value<bool>())
                throw new InvalidOperationException(FirstNonEmpty(GetString(response, "messages"),
                    GetString(response, "message"), fallback));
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

        private static string ComputeSha256Base64(byte[] value)
        {
            using (SHA256 sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(value));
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
