using System;

namespace DTO
{
    public class UserPermissionTreeDto
    {
        public UserPermissionTreeDto()
        {
        }

        public int NodeID { get; set; }
        public int? ParentNodeID { get; set; }
        public string NodeCode { get; set; }
        public string NodeName { get; set; }
        public string NodeType { get; set; }
        public int? RefID { get; set; }
        public int? FunctionID { get; set; }
        public long? ActionID { get; set; }
        public int? UserID { get; set; }
        public bool IsChecked { get; set; }
        public bool IsExpanded { get; set; }
        public int SortOrder { get; set; }
        public bool HasChildren { get; set; }
    }
}
