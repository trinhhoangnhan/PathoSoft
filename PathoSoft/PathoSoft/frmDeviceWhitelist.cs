using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Data;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmDeviceWhitelist : XtraForm
    {
        private readonly DeviceWhitelistBUS _bus;
        private bool _isBinding;

        public frmDeviceWhitelist()
        {
            InitializeComponent();
            _bus = new DeviceWhitelistBUS();
        }

        private void frmDeviceWhitelist_Load(object sender, EventArgs e)
        {
            ClearInput();
            LoadData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            LoadData();
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            SetActiveSelected(false);
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            SetActiveSelected(true);
        }

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadData();
            }
        }

        private void gvDevice_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (_isBinding)
                return;

            DataRow row = gvDevice.GetFocusedDataRow();
            if (row == null)
                return;

            BindInput(RowToDto(row));
        }

        private void gvDevice_DoubleClick(object sender, EventArgs e)
        {
            DataRow row = gvDevice.GetFocusedDataRow();
            if (row == null)
                return;

            BindInput(RowToDto(row));
            xtraTabControl1.SelectedTabPage = tabDetail;
        }

        private void LoadData()
        {
            try
            {
                _isBinding = true;
                DataTable dt = _bus.GetList(txtKeyword.Text.Trim());
                gcDevice.DataSource = dt;
                gvDevice.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowError("Tải danh sách whitelist thiết bị", ex);
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void SetActiveSelected(bool isActive)
        {
            try
            {
                int id = ToInt(txtDeviceWhiteId.Text);
                if (id <= 0)
                {
                    XtraMessageBox.Show(this, "Vui lòng chọn thiết bị cần cập nhật trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string action = isActive ? "mở khóa" : "khóa";
                DialogResult confirm = XtraMessageBox.Show(this,
                    string.Format("Bạn có chắc muốn {0} thiết bị này không?", action),
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                DeviceWhitelistDTO saved = _bus.SetActive(id, isActive, GetCurrentUserName());
                XtraMessageBox.Show(this, string.Format("Đã {0} thiết bị thành công.", action), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();

                if (saved != null)
                    SelectRowById(saved.DeviceWhiteId);
            }
            catch (Exception ex)
            {
                ShowError("Cập nhật trạng thái thiết bị", ex);
            }
        }

        private void BindInput(DeviceWhitelistDTO dto)
        {
            if (dto == null)
                return;

            txtDeviceWhiteId.Text = dto.DeviceWhiteId > 0 ? dto.DeviceWhiteId.ToString() : string.Empty;
            txtDeviceKey.Text = dto.DeviceKey;
            txtMachineName.Text = dto.MachineName;
            txtDomainName.Text = dto.DomainName;
            txtWindowsUser.Text = dto.WindowsUser;
            memoMacAddresses.Text = dto.MacAddresses;
            txtOSVersion.Text = dto.OSVersion;
            txtBiosSerial.Text = dto.BiosSerial;
            txtBaseBoardSerial.Text = dto.BaseBoardSerial;
            txtCpuId.Text = dto.CpuId;
            txtSystemUuid.Text = dto.SystemUuid;
            memoDeviceNote.Text = dto.DeviceNote;
            chkIsActive.Checked = dto.IsActive;
        }

        private void ClearInput()
        {
            txtDeviceWhiteId.Text = string.Empty;
            txtDeviceKey.Text = string.Empty;
            txtMachineName.Text = string.Empty;
            txtDomainName.Text = string.Empty;
            txtWindowsUser.Text = string.Empty;
            memoMacAddresses.Text = string.Empty;
            txtOSVersion.Text = string.Empty;
            txtBiosSerial.Text = string.Empty;
            txtBaseBoardSerial.Text = string.Empty;
            txtCpuId.Text = string.Empty;
            txtSystemUuid.Text = string.Empty;
            memoDeviceNote.Text = string.Empty;
            chkIsActive.Checked = true;
        }

        private DeviceWhitelistDTO RowToDto(DataRow row)
        {
            return new DeviceWhitelistDTO
            {
                DeviceWhiteId = ToInt(row["DeviceWhiteId"]),
                DeviceKey = Convert.ToString(row["DeviceKey"]),
                MachineName = Convert.ToString(row["MachineName"]),
                DomainName = Convert.ToString(row["DomainName"]),
                WindowsUser = Convert.ToString(row["WindowsUser"]),
                MacAddresses = Convert.ToString(row["MacAddresses"]),
                OSVersion = Convert.ToString(row["OSVersion"]),
                BiosSerial = Convert.ToString(row["BiosSerial"]),
                BaseBoardSerial = Convert.ToString(row["BaseBoardSerial"]),
                CpuId = Convert.ToString(row["CpuId"]),
                SystemUuid = Convert.ToString(row["SystemUuid"]),
                DeviceNote = Convert.ToString(row["DeviceNote"]),
                IsActive = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"])
            };
        }

        private void SelectRowById(int deviceWhiteId)
        {
            for (int i = 0; i < gvDevice.RowCount; i++)
            {
                object value = gvDevice.GetRowCellValue(i, "DeviceWhiteId");
                if (value != null && value != DBNull.Value && Convert.ToInt32(value) == deviceWhiteId)
                {
                    gvDevice.FocusedRowHandle = i;
                    BindInput(RowToDto(gvDevice.GetDataRow(i)));
                    return;
                }
            }
        }

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            int result;
            return int.TryParse(Convert.ToString(value), out result) ? result : 0;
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
