namespace DTO
{
    public enum LoaiDanhMucTiepNhan
    {
        NoiThucHien = 1,
        KichThuocMau = 2
    }

    public class DanhMucTiepNhanDTO
    {
        public int ID { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public short TrangThai { get; set; }
        public bool MacDinh { get; set; }
    }
}
