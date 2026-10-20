using System;

namespace DTO
{
    public class TimKiemKQTiepNhanDTO
    {
        public string TuKhoa { get; set; }
        public string KetQua { get; set; }
        public string TenBenhNhan { get; set; }
        public string ChanDoan { get; set; }
        public string IDDViGuiMau { get; set; }
        public int? IDDoiTac { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }

        public bool HasAnyCondition()
        {
            return !string.IsNullOrWhiteSpace(TuKhoa)
                || !string.IsNullOrWhiteSpace(KetQua)
                || !string.IsNullOrWhiteSpace(TenBenhNhan)
                || !string.IsNullOrWhiteSpace(ChanDoan)
                || !string.IsNullOrWhiteSpace(IDDViGuiMau)
                || IDDoiTac.HasValue
                || TuNgay.HasValue
                || DenNgay.HasValue;
        }
    }
}
