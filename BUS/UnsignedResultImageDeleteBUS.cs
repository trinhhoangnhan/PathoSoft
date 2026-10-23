// File: BUS/UnsignedResultImageDeleteBUS.cs
// Version: v2026.10.22.3
// Updated: 2026-10-22
// Changes: Add unsigned-result-only image deletion without changing existing result workflows.
using System;
using System.IO;
using System.Threading.Tasks;
using DAO;
using DTO;

namespace BUS
{
    /// <summary>Điều phối riêng chức năng xóa qua menu mới, dùng lại xác thực và khóa ghi ảnh hiện có.</summary>
    public static class UnsignedResultImageDeleteBUS
    {
        /// <summary>Đọc trạng thái DB nền cho menu; khi lỗi, UI giữ menu ở trạng thái vô hiệu.</summary>
        public static Task<UnsignedResultImageDeleteDecisionDTO> CheckAsync(UnsignedResultImageDeleteRequestDTO request)
        {
            var captured = Capture(request);
            return Task.Run(() => Decide(UnsignedResultImageDeleteDAO.ReadState(captured), captured.ResultType));
        }

        /// <summary>
        /// Giữ chính sách sửa đã có: GPB/FNA cho BS đọc hoặc duyệt, PAP cho BS đọc;
        /// chưa có kết quả được thao tác ảnh. Đã ký hoặc đã phát hành luôn bị từ chối.
        /// </summary>
        public static UnsignedResultImageDeleteDecisionDTO Decide(UnsignedResultImageDeleteStateDTO state, string resultType)
        {
            string type = NormalizeType(resultType);
            bool allowed = false;
            string reason;
            if (state == null) reason = "Chưa kiểm tra được trạng thái kết quả.";
            else if (state.IsSigned || state.IsPublished) reason = "Kết quả đã ký/phát hành. Không được xóa hình.";
            else if (!state.HasResult) { allowed = true; reason = "Xóa hình đang chọn."; }
            else
            {
                string actor = (state.ActorDoctorId ?? string.Empty).Trim();
                allowed = actor.Length > 0 && (string.Equals(actor, (state.DoctorId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase) ||
                    (type != "PAP" && string.Equals(actor, (state.ReviewerId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase)));
                reason = allowed ? "Xóa hình đang chọn." : "Tài khoản hiện tại không có quyền sửa kết quả này.";
            }
            return new UnsignedResultImageDeleteDecisionDTO { Allowed = allowed, Reason = reason };
        }

        /// <summary>Chụp DTO và giao việc SQL/UNC/file cho worker; không đưa control lên nền.</summary>
        public static Task DeleteAsync(UnsignedResultImageDeleteRequestDTO request,
            Action<ImageStorageSettingDTO> authenticate, Func<IDisposable> acquireWriteScope)
        {
            var captured = Capture(request);
            if (authenticate == null || acquireWriteScope == null) throw new ArgumentNullException("storageServices");
            return Task.Run(() => DeleteCore(captured, authenticate, acquireWriteScope,
                UnsignedResultImageDeleteDAO.OpenScope, ImageStorageSettingBUS.Get));
        }

        /// <summary>Luồng đồng bộ trên worker, với vòng đời scope có thể kiểm chứng độc lập.</summary>
        internal static void DeleteCore(UnsignedResultImageDeleteRequestDTO request,
            Action<ImageStorageSettingDTO> authenticate, Func<IDisposable> acquireWriteScope,
            Func<UnsignedResultImageDeleteRequestDTO, IUnsignedResultImageDeleteScope> openScope,
            Func<ImageStorageSettingDTO> readSetting)
        {
            ImageStorageSettingDTO setting = request.StorageSetting ?? readSetting();
            try
            {
                ImageStorageSettingBUS.Validate(setting);
                string name = (request.Slot == 1 ? "x100_" : "x400_") + request.Specimen + ".jpg";
                DateTime date = request.ImageDate == default(DateTime) ? DateTime.Today : request.ImageDate;
                string storageRoot = Path.GetFullPath(setting.RootPath.Trim());
                var paths = new UnsignedResultImageDeletePathsDTO
                {
                    StorageRoot = storageRoot, CacheRoot = Path.GetFullPath(request.StartupPath),
                    StorageFile = Path.Combine(storageRoot, date.ToString("yyyy"), date.ToString("yyMM"), name),
                    CacheFile = Path.Combine(request.StartupPath, "PictureTemp", name)
                };
                authenticate(setting);
                // Thứ tự khóa đồng nhất với luồng ghi ảnh cũ: khóa ảnh trước, DB sau.
                using (var write = acquireWriteScope())
                {
                    if (write == null) throw new InvalidOperationException("Không lấy được khóa ghi hình.");
                    using (var scope = openScope(request))
                    {
                        var decision = Decide(scope.State, request.ResultType);
                        if (!decision.Allowed) throw new InvalidOperationException(decision.Reason);
                        UnsignedResultImageDeleteDAO.DeleteFiles(paths);
                        scope.Complete();
                    }
                }
            }
            finally
            {
                if (setting != null) { setting.WindowsUserName = string.Empty; setting.WindowsPassword = string.Empty; }
            }
        }

        /// <summary>Kiểm tra mã tiêu bản, slot và đường dẫn trước khi chụp yêu cầu cho worker.</summary>
        private static UnsignedResultImageDeleteRequestDTO Capture(UnsignedResultImageDeleteRequestDTO request)
        {
            if (request == null) throw new ArgumentNullException("request");
            var captured = request.Copy();
            captured.Specimen = (captured.Specimen ?? string.Empty).Trim();
            captured.ResultType = NormalizeType(captured.ResultType);
            captured.LoginName = (captured.LoginName ?? string.Empty).Trim();
            if (captured.Specimen.Length == 0 || captured.Specimen.Length > 100 || captured.Specimen == "." || captured.Specimen == ".." ||
                captured.Specimen.IndexOfAny("<>:\"/\\|?*".ToCharArray()) >= 0 || Array.Exists(captured.Specimen.ToCharArray(), char.IsControl))
                throw new ArgumentException("Số tiêu bản không hợp lệ để xóa hình.");
            if (captured.LoginName.Length == 0 || captured.LoginName.Length > 100)
                throw new ArgumentException("Chưa xác định được tài khoản thao tác.");
            if (captured.Slot != 1 && captured.Slot != 2) throw new ArgumentException("Chỉ hỗ trợ hai ô hình vi thể.");
            if (string.IsNullOrWhiteSpace(captured.StartupPath) || !Path.IsPathRooted(captured.StartupPath))
                throw new ArgumentException("Thư mục ứng dụng không hợp lệ.");
            return captured;
        }

        /// <summary>Whitelist loại kết quả; không cho giá trị bên ngoài chọn bảng SQL.</summary>
        private static string NormalizeType(string resultType)
        {
            string type = (resultType ?? string.Empty).Trim().ToUpperInvariant();
            if (type != "GPB" && type != "FNA" && type != "PAP") throw new ArgumentException("Loại kết quả không hợp lệ.");
            return type;
        }
    }
}
