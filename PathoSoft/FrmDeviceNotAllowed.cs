using DevExpress.XtraEditors;
using DTO;
using System;
using System.Text;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class FrmDeviceNotAllowed : XtraForm
    {
        private readonly DeviceWhitelistDTO _device;
        private readonly DeviceCheckResultDTO _result;

        public FrmDeviceNotAllowed(DeviceWhitelistDTO device, DeviceCheckResultDTO result)
        {
            InitializeComponent();
            _device = device ?? new DeviceWhitelistDTO();
            _result = result ?? DeviceCheckResultDTO.Denied("DENIED", "Máy tính chưa được cấp quyền sử dụng phần mềm.");
        }

        private void FrmDeviceNotAllowed_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Máy tính chưa được cấp quyền sử dụng phần mềm";
            memoInfo.Text = BuildDeviceText();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(memoInfo.Text);
                XtraMessageBox.Show(this, "Đã copy thông tin thiết bị. Vui lòng gửi thông tin này cho quản trị hệ thống để được cấp quyền.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Copy thông tin thiết bị lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string BuildDeviceText()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TRẠNG THÁI: " + _result.StatusCode);
            sb.AppendLine("THÔNG BÁO: " + _result.Message);
            sb.AppendLine();
            sb.AppendLine("DeviceKey: " + _device.DeviceKey);
            sb.AppendLine("MachineName: " + _device.MachineName);
            sb.AppendLine("DomainName: " + _device.DomainName);
            sb.AppendLine("WindowsUser: " + _device.WindowsUser);
            sb.AppendLine("OSVersion: " + _device.OSVersion);
            sb.AppendLine("MacAddresses: " + _device.MacAddresses);
            sb.AppendLine("BiosSerial: " + _device.BiosSerial);
            sb.AppendLine("BaseBoardSerial: " + _device.BaseBoardSerial);
            sb.AppendLine("CpuId: " + _device.CpuId);
            sb.AppendLine("SystemUuid: " + _device.SystemUuid);
            sb.AppendLine("AppVersion: " + _device.AppVersion);
            return sb.ToString();
        }
    }
}
