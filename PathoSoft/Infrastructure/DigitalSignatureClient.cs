using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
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
        private readonly HttpClient client;

        public DigitalSignatureClient(DigitalSignatureConfigurationDTO configuration)
        {
            if (configuration == null) throw new ArgumentNullException("configuration");
            this.configuration = configuration;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            HttpClientHandler handler = new HttpClientHandler();
            if (configuration.AllowInvalidSsl)
                handler.ServerCertificateCustomValidationCallback = delegate { return true; };
            client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromSeconds(configuration.TimeoutSeconds);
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

                string directory = Path.GetDirectoryName(signedPdfPath);
                if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
                File.WriteAllBytes(signedPdfPath, signedBytes);

                return new DigitalSignatureResultDTO
                {
                    IsSignedSuccess = true,
                    SignedUUID = GetString(data, "signedUUID"),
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

        private async Task<string> LoginAsync()
        {
            Dictionary<string, string> fields = new Dictionary<string, string>
            {
                { "grant_type", "password" }, { "client_id", configuration.ClientId ?? string.Empty },
                { "client_secret", configuration.ClientSecret ?? string.Empty },
                { "scope", configuration.Scope ?? string.Empty },
                { "username", configuration.SsoUserName ?? string.Empty },
                { "password", configuration.SsoPassword ?? string.Empty }
            };
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,
                BuildUrl(configuration.SsoApiUrl, "connect/bv175")))
            {
                request.Content = new FormUrlEncodedContent(fields);
                JObject response = await SendForJsonAsync(request).ConfigureAwait(false);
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
            JObject body = new JObject
            {
                ["mappingType"] = configuration.MappingType ?? "HISLogin",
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

        private async Task<JObject> SendForJsonAsync(HttpRequestMessage request)
        {
            using (HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false))
            {
                string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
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

        private static void EnsureSucceeded(JObject response, string fallback)
        {
            JToken value = response["succeeded"];
            if (value != null && value.Type != JTokenType.Null && !value.Value<bool>())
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

        public void Dispose() { client.Dispose(); }
    }
}
