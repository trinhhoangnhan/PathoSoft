namespace DTO
{
    public class DeviceCheckResultDTO
    {
        public bool IsAllowed { get; set; }
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public int? DeviceWhiteId { get; set; }

        public static DeviceCheckResultDTO Denied(string statusCode, string message)
        {
            return new DeviceCheckResultDTO
            {
                IsAllowed = false,
                StatusCode = statusCode,
                Message = message
            };
        }
    }
}
