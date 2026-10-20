// File: BUS/NhatKyKySoBUS.cs
// Version: v2026.10.18.5
// Updated: 2026-10-18
// Changes: Validate date ranges and present independent signing, HIS and cancellation status.

using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    public static class NhatKyKySoBUS
    {
        public static void Validate(NhatKyKySoSearchDTO query)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));
            if (query.TuNgay.Date < new DateTime(1753, 1, 1) || query.DenNgay.Date > new DateTime(9999, 12, 30))
                throw new ArgumentException("Ngày tra cứu phải từ 01/01/1753 đến 30/12/9999.");
            if (query.TuNgay.Date > query.DenNgay.Date)
                throw new ArgumentException("Từ ngày không được lớn hơn Đến ngày.");
            if (query.DateBasis != 0 && query.DateBasis != 1)
                throw new ArgumentException("Thời điểm lọc không hợp lệ.");
            string type = (query.LoaiKetQua ?? string.Empty).Trim().ToUpperInvariant();
            if (type.Length > 0 && type != "GPB" && type != "FNA" && type != "PAP")
                throw new ArgumentException("Loại kết quả không hợp lệ.");
            if ((query.SearchText ?? string.Empty).Length > 200)
                throw new ArgumentException("Nội dung tìm kiếm tối đa 200 ký tự.");
            if (query.PageNumber < 1 || query.PageSize < 1 || query.PageSize > 500)
                throw new ArgumentException("Thông tin phân trang không hợp lệ.");
            query.LoaiKetQua = type;
            query.SearchText = (query.SearchText ?? string.Empty).Trim();
        }

        public static async Task<NhatKyKySoPageDTO> SearchAsync(NhatKyKySoSearchDTO query, CancellationToken token)
        {
            Validate(query);
            var result = await NhatKyKySoDAO.SearchAsync(query, token).ConfigureAwait(false);
            foreach (string column in new[] { "KySoText", "HisText", "HuyKyText", "HsmHuyText" })
                result.Rows.Columns.Add(column, typeof(string));
            foreach (DataRow row in result.Rows.Rows)
            {
                int stage = Convert.ToInt32(row["CancelStage"]);
                long? order = row["IDChiTietChiDinh"] == DBNull.Value ? (long?)null : Convert.ToInt64(row["IDChiTietChiDinh"]);
                row["KySoText"] = SigningText(Convert.ToBoolean(row["IsSignedSuccess"]));
                row["HisText"] = HisText(order, Convert.ToBoolean(row["HisCompleted"]), stage);
                row["HuyKyText"] = CancellationText(stage);
                row["HsmHuyText"] = HsmCancellationText(stage,
                    row["HsmCancelSucceeded"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(row["HsmCancelSucceeded"]));
            }
            return result;
        }

        public static Task<NhatKyKySoChiTietDTO> GetDetailAsync(long logId, CancellationToken token)
        {
            if (logId <= 0) throw new ArgumentException("Mã lượt ký không hợp lệ.");
            return NhatKyKySoDAO.GetDetailAsync(logId, token);
        }

        public static string SigningText(bool success) { return success ? "Thành công" : "Không thành công"; }
        public static string HisText(long? order, bool completed, int stage)
        {
            if (!order.HasValue || order.Value <= 0) return "Ca nội bộ, không gọi HIS";
            if (stage >= 3 && stage <= 4) return "Đã rút kết quả HIS";
            if (stage == 2) return "Đã hủy URL PDF";
            return completed ? "Đã cập nhật kết quả" : "Chưa hoàn tất / chưa ghi nhận";
        }
        public static string CancellationText(int stage)
        {
            switch (stage)
            {
                case 0: return "Chưa hủy ký";
                case 1: return "Đã thử hủy HSM";
                case 2: return "Đã hủy URL HIS";
                case 3: return "Đã rút kết quả HIS";
                case 4: return "Đã hoàn tất hủy ký";
                default: return "Chưa xác định (" + stage + ")";
            }
        }
        public static string HsmCancellationText(int stage, bool? succeeded)
        {
            if (succeeded.HasValue) return succeeded.Value ? "Thành công" : "Không thành công";
            return stage == 0 ? "Chưa yêu cầu hủy" : "Chưa ghi nhận kết quả HSM";
        }
    }
}
