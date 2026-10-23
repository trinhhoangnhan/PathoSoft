// v2026.10.22.7 - Thông tin bổ sung lưu cùng kết quả, không giữ control/kết nối.
namespace DTO
{
    public sealed class ResultClinicalInfoDTO
    {
        public string MaQuyTrinh { get; set; } = string.Empty;
        public string IDBacSiPhauTich { get; set; } = string.Empty;
        public string IDKTVPhauTich { get; set; } = string.Empty;
        public string TenBacSiPhauTich { get; set; } = string.Empty;
        public string TenKTVPhauTich { get; set; } = string.Empty;
        public string TenDichVuHIS { get; set; } = string.Empty;
        public string ViTriLayMau { get; set; } = string.Empty;
    }
}
