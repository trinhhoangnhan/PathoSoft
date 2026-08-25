using System;

namespace DTO
{
    public class CopyUserPermissionDto
    {
        public CopyUserPermissionDto()
        {
        }

        public int SourceUserID { get; set; }
        public int TargetUserID { get; set; }
        public bool CopyFunctionPermission { get; set; }
        public bool CopyActionPermission { get; set; }
        public bool ReplaceExistingPermission { get; set; }
        public string CreatedBy { get; set; }
    }
}
