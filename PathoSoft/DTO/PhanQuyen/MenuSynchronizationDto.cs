// File: DTO/PhanQuyen/MenuSynchronizationDto.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Transfer the complete menu/form/action snapshot and synchronization result.

using System.Collections.Generic;

namespace DTO
{
    public class MenuSyncNodeDto : SoftwareFunctionDto
    {
        public string NamespaceName { get; set; }
        public string HandlerName { get; set; }
        public string StatusText { get; set; }
        public int ActionCount { get; set; }
    }

    public class MenuSyncActionDto : FunctionActionDto
    {
        public string FunctionNodeKey { get; set; }
    }

    public class MenuSyncSnapshotDto
    {
        public List<MenuSyncNodeDto> Nodes { get; set; } = new List<MenuSyncNodeDto>();
        public List<MenuSyncActionDto> Actions { get; set; } = new List<MenuSyncActionDto>();
    }

    public class MenuSyncResultDto
    {
        public int MenuCount { get; set; }
        public int ActionCount { get; set; }
        public int SysAdminUserID { get; set; }
        public int MenuGrantCount { get; set; }
        public int ActionGrantCount { get; set; }
    }
}
