using System;

namespace DTO
{
    public class NhanVienGPBDTO
    {
        public string IDBS { get; set; }
        public int IDPhanLoaiNhanVien { get; set; }
        public bool CoChuKySo { get; set; }
        public bool ChoPhepGhiDe { get; set; }
        public int TinhTrang { get; set; }
    }

    public class GPBUserDTO
    {
        public int UserID { get; set; }
        public string LoginName { get; set; }
        public string PasswordHash { get; set; }
        public string IDBS { get; set; }
        public bool IsActive { get; set; }
        public bool ChoPhepGhiDe { get; set; }
        public string UpdatedBy { get; set; }
    }
}
