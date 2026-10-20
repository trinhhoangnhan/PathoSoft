// File: PathoSoft/Infrastructure/ResultDoctorAccessGuard.cs
// Version: v2026.10.17.45
// Updated: 2026-10-17
// Changes: Add saved-reviewer membership for GPB/FNA signature actions; preserve reader/reviewer editing and the PAP default.

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft.Infrastructure
{
    // Quyền thao tác luôn dựa vào bác sĩ đã lưu trong DB, không dựa vào giá trị
    // SearchLookUpEdit (người dùng có thể đổi lựa chọn trên giao diện).
    internal sealed class ResultDoctorAccessGuard
    {
        private readonly Dictionary<Control, bool> originalEnabled =
            new Dictionary<Control, bool>();

        public static ResultDoctorAccessDTO Read(string specimen, string type,
            SqlConnection connection)
        {
            return DigitalSignatureBUS.GetResultDoctorAccess(specimen, type, connection);
        }

        public static bool IsCurrentDoctor(ResultDoctorAccessDTO result,
            SqlConnection connection, bool includeReviewer = false)
        {
            if (result == null || !result.HasResult ||
                string.IsNullOrWhiteSpace(UserDTO.LoginName)) return false;
            string currentDoctor = NhanVienGPBBUS.GetIDBacSiByLoginName(
                UserDTO.LoginName, connection);
            return !string.IsNullOrWhiteSpace(currentDoctor) &&
                (string.Equals(currentDoctor.Trim(), (result.DoctorId ?? string.Empty).Trim(),
                    StringComparison.OrdinalIgnoreCase) ||
                 (includeReviewer && string.Equals(currentDoctor.Trim(),
                    (result.ReviewerId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase)));
        }

        public static bool IsCurrentReviewer(ResultDoctorAccessDTO result,
            SqlConnection connection)
        {
            if (result == null || !result.HasResult ||
                string.IsNullOrWhiteSpace(result.ReviewerId) ||
                string.IsNullOrWhiteSpace(UserDTO.LoginName)) return false;
            string currentDoctor = NhanVienGPBBUS.GetIDBacSiByLoginName(
                UserDTO.LoginName, connection);
            return !string.IsNullOrWhiteSpace(currentDoctor) &&
                string.Equals(currentDoctor.Trim(), result.ReviewerId.Trim(),
                    StringComparison.OrdinalIgnoreCase);
        }

        public static string DeniedMessage(ResultDoctorAccessDTO result,
            bool isCurrentDoctor, bool includeReviewer = false)
        {
            if (result.IsSigned)
                return isCurrentDoctor
                    ? "Kết quả đã ký số. Hãy hủy ký trước khi sửa kết quả."
                    : "Kết quả đã ký số bởi bác sĩ thực hiện khác. " +
                      "Bạn có thể tra cứu số tiêu bản, xem và in PDF đã ký; nội dung kết quả chỉ đọc.";
            if (includeReviewer)
                return "Tài khoản đang đăng nhập không thuộc bác sĩ đọc hoặc bác sĩ duyệt của kết quả này. " +
                    "Bạn có thể tra cứu số tiêu bản, xem và in; nội dung kết quả chỉ đọc.";
            return "Kết quả này thuộc bác sĩ thực hiện khác với tài khoản đang đăng nhập. " +
                "Bạn có thể tra cứu số tiêu bản, xem và in; nội dung kết quả chỉ đọc.";
        }

        public void SetLocked(Control root, bool locked, params Control[] allowed)
        {
            if (!locked)
            {
                Restore();
                return;
            }
            foreach (Control control in Descendants(root))
            {
                if (!IsActionButton(control) || Array.IndexOf(allowed, control) >= 0)
                    continue;
                if (!originalEnabled.ContainsKey(control))
                    originalEnabled.Add(control, control.Enabled);
                control.Enabled = false;
            }
        }

        public void Restore()
        {
            foreach (KeyValuePair<Control, bool> entry in originalEnabled)
                if (!entry.Key.IsDisposed) entry.Key.Enabled = entry.Value;
            originalEnabled.Clear();
        }

        private static bool IsActionButton(Control control)
        {
            return control is DevExpress.XtraEditors.SimpleButton ||
                control is ButtonBase;
        }

        private static bool IsAtomicEditor(Control control)
        {
            return control is DevExpress.XtraEditors.BaseEdit ||
                control is DevExpress.XtraGrid.GridControl ||
                control is TextBoxBase ||
                control.GetType().FullName == "DevExpress.XtraRichEdit.RichEditControl";
        }

        private static IEnumerable<Control> Descendants(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                // Không duyệt vào editor/grid hoặc nút để tránh vô tình khóa
                // những control nội bộ của DevExpress.
                if (IsActionButton(child) || IsAtomicEditor(child)) continue;
                foreach (Control descendant in Descendants(child))
                    yield return descendant;
            }
        }
    }
}
