using System;

namespace DTO
{
    public class SoftwareFunctionDto
    {
        public SoftwareFunctionDto()
        {
        }

        public int FunctionID { get; set; }
        public int CategoryID { get; set; }
        public int PageID { get; set; }
        public int GroupID { get; set; }
        public string FunctionCode { get; set; }
        public string FunctionName { get; set; }
        public int? ParentFunctionID { get; set; }
        public string ParentFunctionCode { get; set; }
        public string FunctionType { get; set; }
        public string FormName { get; set; }
        public string AssemblyName { get; set; }
        public string ControlName { get; set; }
        public string DevExpressControlType { get; set; }
        public int SortOrder { get; set; }
        public bool IsChecked { get; set; }
        public bool IsExistsInDB { get; set; }
        public bool IsActive { get; set; }

        public string DisplayName { get; set; }
        public string NodeKey { get; set; }
        public string ParentNodeKey { get; set; }
        public string CategoryName { get; set; }
        public string PageName { get; set; }
        public string GroupName { get; set; }
    }
}
