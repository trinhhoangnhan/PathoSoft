using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using DTO;  

namespace BUS
{
    /// <summary>
    /// BUS: xử lý nghiệp vụ trước khi gọi DAO.
    /// Ví dụ: chuẩn hoá DateTo về END-OF-DAY, validate, trim chuỗi...
    /// </summary>
    public class BienLaiBus
    {
        private readonly BienLaiDao _dao;

        public BienLaiBus(string connectionString)
        {
            _dao = new BienLaiDao(connectionString);
        }

        // Helper: normalize DateTo -> end of day so that passing '2025-11-18' includes entire day
        private DateTime? NormalizeDateTo(DateTime? dateTo)
        {
            if (!dateTo.HasValue) return null;
            // Set to 23:59:59.997 to be SQL Server compatible with datetime
            var d = dateTo.Value.Date.AddDays(1).AddMilliseconds(-3);
            return d;
        }

        // Validate DateFrom <= DateTo
        private void ValidateDateRange(DateTime? from, DateTime? to)
        {
            if (from.HasValue && to.HasValue && from.Value > to.Value)
            {
                throw new ArgumentException("DateFrom không thể lớn hơn DateTo.");
            }
        }

        // Trim strings and basic normalization for phone if needed
        private string NormalizeString(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        /// <summary>
        /// Lấy theo ngày gửi mẫu
        /// </summary>
        public List<BienLaiDto> GetByNgayGuiMau(DateTime? dateFrom, DateTime? dateTo)
        {
            var dtFrom = dateFrom;
            var dtTo = NormalizeDateTo(dateTo);
            ValidateDateRange(dtFrom, dtTo);
            return _dao.GetByNgayGuiMau(dtFrom, dtTo);
        }

        /// <summary>
        /// Lấy theo ngày nhận mẫu
        /// </summary>
        public List<BienLaiDto> GetByNgayNhanMau(DateTime? dateFrom, DateTime? dateTo)
        {
            var dtFrom = dateFrom;
            var dtTo = NormalizeDateTo(dateTo);
            ValidateDateRange(dtFrom, dtTo);
            return _dao.GetByNgayNhanMau(dtFrom, dtTo);
        }

        /// <summary>
        /// Lấy theo ngày gửi mẫu + trạng thái
        /// </summary>
        public List<BienLaiDto> GetByNgayGuiMau_TrangThai(DateTime? dateFrom, DateTime? dateTo, byte? trangThai)
        {
            var dtFrom = dateFrom;
            var dtTo = NormalizeDateTo(dateTo);
            ValidateDateRange(dtFrom, dtTo);
            return _dao.GetByNgayGuiMau_TrangThai(dtFrom, dtTo, trangThai);
        }

        /// <summary>
        /// Lấy theo ngày nhận mẫu + trạng thái
        /// </summary>
        public List<BienLaiDto> GetByNgayNhanMau_TrangThai(DateTime? dateFrom, DateTime? dateTo, byte? trangThai)
        {
            var dtFrom = dateFrom;
            var dtTo = NormalizeDateTo(dateTo);
            ValidateDateRange(dtFrom, dtTo);
            return _dao.GetByNgayNhanMau_TrangThai(dtFrom, dtTo, trangThai);
        }
    }
}
