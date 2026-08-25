using System;

namespace DTO
{
    public class FunctionActionDto
    {
        public FunctionActionDto()
        {
        }

        public long FunctionActionID { get; set; }
        public int FunctionID { get; set; }
        public int ActionID { get; set; }
        public string ActionCode { get; set; }
        public string ActionName { get; set; }
        public string ControlName { get; set; }
        public string EventName { get; set; }
        public string HandlerMethodName { get; set; }
        public int? PermissionID { get; set; }
        public int SortOrder { get; set; }
        public bool IsChecked { get; set; }
        public bool IsExistsInDB { get; set; }
        public bool IsActive { get; set; }
    }
}
