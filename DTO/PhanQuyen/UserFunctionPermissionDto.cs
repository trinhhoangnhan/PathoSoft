using System;

namespace DTO
{
    public class UserFunctionPermissionDto
    {
        public UserFunctionPermissionDto()
        {
        }

        public long UserFunctionPermissionID { get; set; }
        public int UserID { get; set; }
        public int FunctionID { get; set; }
        public bool IsAllowView { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
    }
}
