using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Text;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmDeviceWhitelistImportText : XtraForm
    {
        private readonly DeviceWhitelistBUS _bus;
        private DeviceWhitelistDTO _parsedDevice;

        public int SavedDeviceWhiteId { get; private set; }

        public frmDeviceWhitelistImportText()
        {
            InitializeComponent();
            _bus = new DeviceWhitelistBUS();
            SavedDeviceWhiteId = 0;
        }

        private void frmDeviceWhitelistImportText_Load(object sender, EventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (!string.IsNullOrWhiteSpace(text) && text.IndexOf("DeviceKey:", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        memoRawText.Text = text;
                        ParseRawText(false);
                    }
                }
            }
            catch
            {
                // Không bắt buộc đọc clipboard thành công.
            }
        }

        private void btnPasteClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Clipboard.ContainsText())
                {
                    XtraMessageBox.Show(this, "Clipboard không có nội dung text để dán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                memoRawText.Text = Clipboard.GetText();
                memoRawText.Focus();
            }
            catch (Exception ex)
            {
                ShowError("Dán nội dung từ clipboard", ex);
            }
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            ParseRawText(true);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ParseRawText(false))
                    return;

                DialogResult confirm = XtraMessageBox.Show(this,
                    "Bạn có chắc muốn thêm thiết bị này vào whitelist và cho phép sử dụng phần mềm không?",
                    "Xác nhận cấp quyền thiết bị",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                DeviceWhitelistDTO saved = _bus.Save(_parsedDevice, GetCurrentUserName());
                if (saved == null || saved.DeviceWhiteId <= 0)
                {
                    XtraMessageBox.Show(this, "Lưu whitelist thiết bị không trả về dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SavedDeviceWhiteId = saved.DeviceWhiteId;
                XtraMessageBox.Show(this,
                    "Đã thêm thiết bị vào whitelist thành công. Máy được cấp quyền có thể mở lại phần mềm.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Lưu whitelist từ nội dung copy", ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ParseRawText(bool showSuccessMessage)
        {
            try
            {
                _parsedDevice = _bus.ParseDeviceInfoText(memoRawText.Text);
                memoPreview.Text = BuildPreviewText(_parsedDevice);

                if (showSuccessMessage)
                    XtraMessageBox.Show(this, "Phân tích dữ liệu thiết bị thành công. Vui lòng kiểm tra preview trước khi lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;
            }
            catch (Exception ex)
            {
                _parsedDevice = null;
                memoPreview.Text = string.Empty;
                ShowError("Phân tích nội dung thiết bị", ex);
                return false;
            }
        }

        private static string BuildPreviewText(DeviceWhitelistDTO dto)
        {
            if (dto == null)
                return string.Empty;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("DỮ LIỆU SẼ ĐƯỢC LƯU VÀO WHITELIST");
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine("DeviceKey: " + dto.DeviceKey);
            sb.AppendLine("MachineName: " + dto.MachineName);
            sb.AppendLine("DomainName: " + dto.DomainName);
            sb.AppendLine("WindowsUser: " + dto.WindowsUser);
            sb.AppendLine("OSVersion: " + dto.OSVersion);
            sb.AppendLine("MacAddresses: " + dto.MacAddresses);
            sb.AppendLine("BiosSerial: " + dto.BiosSerial);
            sb.AppendLine("BaseBoardSerial: " + dto.BaseBoardSerial);
            sb.AppendLine("CpuId: " + dto.CpuId);
            sb.AppendLine("SystemUuid: " + dto.SystemUuid);
            sb.AppendLine("AppVersion: " + dto.AppVersion);
            sb.AppendLine("IsActive: " + (dto.IsActive ? "1 - Cho phép sử dụng" : "0 - Khóa"));
            sb.AppendLine("DeviceNote: " + dto.DeviceNote);
            return sb.ToString();
        }

        private static string GetCurrentUserName()
        {
            return Environment.UserDomainName + @"\" + Environment.UserName;
        }

        private void ShowError(string actionName, Exception ex)
        {
            XtraMessageBox.Show(this,
                string.Format("{0} lỗi: {1}", actionName, ex.Message),
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
