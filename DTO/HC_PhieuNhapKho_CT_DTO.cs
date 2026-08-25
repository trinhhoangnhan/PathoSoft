using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HC_PhieuNhapKho_CT_DTO
    {
        public string MaPhieuNhapKho { get; set; }
        public string MaHangHoa { get; set; }
        public decimal SoLuongNhap { get; set; }
        public string LoHang { get; set; }
        public string NgayHetHan { get; set; }
        public decimal DonGiaTruocThue { get; set; }
        public decimal? ThueSuat { get; set; }
        public decimal? TienThue { get; set; }
        public decimal ThanhTienTruocThue { get; set; }
        public decimal ThanhTienSauThue { get; set; }
    }

}
