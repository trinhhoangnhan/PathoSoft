using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace BUS
{
    public class DeviceWhitelistBUS
    {
        private readonly DeviceWhitelistDAO _dao;

        public DeviceWhitelistBUS()
            : this(DTO.PathoSoftDatabase.GetConnectionString())
        {
        }

        public DeviceWhitelistBUS(string connectionString)
        {
            _dao = new DeviceWhitelistDAO(connectionString);
        }

        public DeviceCheckResultDTO CheckCurrentDevice()
        {
            return CheckDevice(BuildCurrentDeviceInfo());
        }

        public DeviceCheckResultDTO CheckDevice(DeviceWhitelistDTO device)
        {
            if (device == null)
                throw new ArgumentNullException("device");

            if (string.IsNullOrWhiteSpace(device.DeviceKey))
                throw new InvalidOperationException("Không tạo được DeviceKey cho máy hiện tại.");

            return _dao.CheckDevice(device);
        }

        public DataTable GetList(string keyword)
        {
            return _dao.GetList(keyword);
        }

        public DeviceWhitelistDTO SetActive(int deviceWhiteId, bool isActive, string updatedBy)
        {
            if (deviceWhiteId <= 0)
                throw new ArgumentException("Chưa chọn thiết bị cần cập nhật trạng thái.", "deviceWhiteId");

            return _dao.SetActive(deviceWhiteId, isActive, updatedBy);
        }

        public static DeviceWhitelistDTO GetCurrentDeviceInfoSafe()
        {
            try
            {
                return BuildCurrentDeviceInfo();
            }
            catch
            {
                return new DeviceWhitelistDTO
                {
                    DeviceKey = string.Empty,
                    MachineName = Environment.MachineName,
                    DomainName = Environment.UserDomainName,
                    WindowsUser = Environment.UserDomainName + @"\" + Environment.UserName,
                    OSVersion = Environment.OSVersion.ToString(),
                    IsActive = false,
                    AppVersion = GetAppVersionSafe()
                };
            }
        }

        private static DeviceWhitelistDTO BuildCurrentDeviceInfo()
        {
            string biosSerial = NormalizeHardwareValue(GetWmiValue("Win32_BIOS", "SerialNumber"));
            string baseBoardSerial = NormalizeHardwareValue(GetWmiValue("Win32_BaseBoard", "SerialNumber"));
            string cpuId = NormalizeHardwareValue(GetWmiValue("Win32_Processor", "ProcessorId"));
            string systemUuid = NormalizeHardwareValue(GetWmiValue("Win32_ComputerSystemProduct", "UUID"));
            string macAddresses = GetMacAddresses();
            string firstMac = macAddresses.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            List<string> keyParts = new List<string>();
            AddIfNotEmpty(keyParts, systemUuid);
            AddIfNotEmpty(keyParts, biosSerial);
            AddIfNotEmpty(keyParts, baseBoardSerial);
            AddIfNotEmpty(keyParts, cpuId);
            AddIfNotEmpty(keyParts, firstMac);

            if (keyParts.Count == 0)
            {
                AddIfNotEmpty(keyParts, Environment.UserDomainName);
                AddIfNotEmpty(keyParts, Environment.MachineName);
            }

            string keySource = string.Join("|", keyParts.ToArray()).ToUpperInvariant();

            return new DeviceWhitelistDTO
            {
                DeviceKey = ComputeSha256(keySource),
                MachineName = Environment.MachineName,
                DomainName = Environment.UserDomainName,
                WindowsUser = Environment.UserDomainName + @"\" + Environment.UserName,
                MacAddresses = macAddresses,
                OSVersion = Environment.OSVersion.ToString(),
                BiosSerial = biosSerial,
                BaseBoardSerial = baseBoardSerial,
                CpuId = cpuId,
                SystemUuid = systemUuid,
                IsActive = true,
                AppVersion = GetAppVersionSafe()
            };
        }

        private static string GetWmiValue(string className, string propertyName)
        {
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT " + propertyName + " FROM " + className))
                using (ManagementObjectCollection items = searcher.Get())
                {
                    foreach (ManagementObject item in items)
                    {
                        object value = item[propertyName];
                        if (value != null)
                            return Convert.ToString(value);
                    }
                }
            }
            catch
            {
                // Không throw để tránh lỗi WMI làm phần mềm không tạo được thông tin thiết bị.
            }

            return string.Empty;
        }

        private static string GetMacAddresses()
        {
            try
            {
                return string.Join(";", NetworkInterface.GetAllNetworkInterfaces()
                    .Where(x => x != null
                        && x.OperationalStatus == OperationalStatus.Up
                        && x.NetworkInterfaceType != NetworkInterfaceType.Loopback
                        && x.NetworkInterfaceType != NetworkInterfaceType.Tunnel
                        && x.GetPhysicalAddress() != null
                        && x.GetPhysicalAddress().GetAddressBytes().Length > 0)
                    .Select(x => FormatMac(x.GetPhysicalAddress().ToString()))
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToArray());
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string FormatMac(string rawMac)
        {
            if (string.IsNullOrWhiteSpace(rawMac))
                return string.Empty;

            rawMac = rawMac.Replace(":", string.Empty).Replace("-", string.Empty).Trim().ToUpperInvariant();
            if (rawMac.Length != 12)
                return rawMac;

            return string.Join("-", Enumerable.Range(0, 6).Select(i => rawMac.Substring(i * 2, 2)).ToArray());
        }

        private static string NormalizeHardwareValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();
            string upper = value.ToUpperInvariant();

            string[] invalidValues =
            {
                "TO BE FILLED BY O.E.M.",
                "TO BE FILLED BY OEM",
                "SYSTEM SERIAL NUMBER",
                "DEFAULT STRING",
                "NONE",
                "UNKNOWN",
                "N/A",
                "NULL",
                "0",
                "00000000-0000-0000-0000-000000000000"
            };

            return invalidValues.Contains(upper) ? string.Empty : value;
        }

        private static void AddIfNotEmpty(List<string> values, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                values.Add(value.Trim());
        }

        private static string ComputeSha256(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        private static string GetAppVersionSafe()
        {
            try
            {
                string path = Assembly.GetEntryAssembly() != null ? Assembly.GetEntryAssembly().Location : string.Empty;
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    return new FileInfo(path).LastWriteTime.ToString("dd/MM/yyyy HH:mm");
                }
            }
            catch
            {
            }

            return string.Empty;
        }
    }
}
