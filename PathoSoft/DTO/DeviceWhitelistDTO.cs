using System;

namespace DTO
{
    public class DeviceWhitelistDTO
    {
        public int DeviceWhiteId { get; set; }
        public string DeviceKey { get; set; }
        public string MachineName { get; set; }
        public string DomainName { get; set; }
        public string WindowsUser { get; set; }
        public string MacAddresses { get; set; }
        public string OSVersion { get; set; }
        public string BiosSerial { get; set; }
        public string BaseBoardSerial { get; set; }
        public string CpuId { get; set; }
        public string SystemUuid { get; set; }
        public string DeviceNote { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? LastCheckDate { get; set; }
        public string LastCheckUser { get; set; }
        public string LastCheckMachine { get; set; }
        public string AppVersion { get; set; }
    }
}
