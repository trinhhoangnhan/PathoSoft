using System;

namespace DTO
{
    public class UserActionPermissionDto
    {
        public UserActionPermissionDto()
        {
        }

        public long UserActionPermissionID { get; set; }
        public int UserID { get; set; }
        public int FunctionID { get; set; }
        public long FunctionActionID { get; set; }
        public bool IsAllowed { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
    }
}
