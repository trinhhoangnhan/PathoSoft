namespace DTO
{
    /// <summary>
    /// DTO cho danh mục phân loại hàng hóa
    /// </summary>
    public class DanhMucPhanLoai_DTO
    {
        public int MaPhanLoai { get; set; }
        public string TenPhanLoai { get; set; }
        public string MaPrefix { get; set; }
        public int TrangThai { get; set; }

        public DanhMucPhanLoai_DTO() { }
    }
}
