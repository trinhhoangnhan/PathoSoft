using System;
using System.Collections.Generic;
using System.Linq;
using DAO;
using DTO;

namespace BUS
{
    public class SoftwareFunctionBus
    {
        private readonly SoftwareFunctionDao _dao;

        public SoftwareFunctionBus()
        {
            _dao = new SoftwareFunctionDao();
        }

        public List<SoftwareFunctionDto> GetAllFunctions()
        {
            return _dao.GetAllFunctions();
        }

        public List<SoftwareFunctionDto> MergeScannedFunctionsWithDb(List<SoftwareFunctionDto> scannedList)
        {
            if (scannedList == null)
            {
                return new List<SoftwareFunctionDto>();
            }

            List<SoftwareFunctionDto> dbList = GetAllFunctions();
            Dictionary<string, SoftwareFunctionDto> dbNodeMap = dbList
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.NodeKey))
                .GroupBy(x => x.NodeKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            foreach (SoftwareFunctionDto item in scannedList)
            {
                if (item == null)
                {
                    continue;
                }

                item.FunctionType = NormalizeFunctionType(item.FunctionType);
                item.FunctionCode = BuildCode(item.ControlName, item.FunctionCode, item.FunctionName);

                if (!string.IsNullOrWhiteSpace(item.NodeKey) && dbNodeMap.TryGetValue(item.NodeKey, out SoftwareFunctionDto dbItem))
                {
                    item.FunctionID = dbItem.FunctionID;
                    item.CategoryID = dbItem.CategoryID;
                    item.PageID = dbItem.PageID;
                    item.GroupID = dbItem.GroupID;
                    item.IsExistsInDB = true;
                    item.IsChecked = true;
                    item.IsActive = dbItem.IsActive;
                    item.FormName = string.IsNullOrWhiteSpace(item.FormName) ? dbItem.FormName : item.FormName;
                }
            }

            return scannedList;
        }

        public int SaveSelectedFunctions(List<SoftwareFunctionDto> dataSource)
        {
            if (dataSource == null || dataSource.Count == 0)
            {
                return 0;
            }

            Dictionary<string, SoftwareFunctionDto> nodeMap = dataSource
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.NodeKey))
                .GroupBy(x => x.NodeKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            List<SoftwareFunctionDto> toSave = new List<SoftwareFunctionDto>();
            HashSet<string> added = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (SoftwareFunctionDto item in dataSource.Where(x => x != null && x.IsChecked))
            {
                AddWithAncestors(item, nodeMap, toSave, added);
            }

            foreach (SoftwareFunctionDto item in toSave)
            {
                item.FunctionType = NormalizeFunctionType(item.FunctionType);
                item.FunctionCode = BuildCode(item.ControlName, item.FunctionCode, item.FunctionName);
                item.IsActive = true;
            }

            return _dao.SaveOrUpdateFunctions(toSave);
        }

        public int DeleteFunctionsByIds(List<int> functionIds)
        {
            return _dao.DeleteFunctionsByIds(functionIds);
        }

        public int DeleteAllFunctions()
        {
            return _dao.DeleteAllFunctions();
        }

        private void AddWithAncestors(SoftwareFunctionDto item,
            Dictionary<string, SoftwareFunctionDto> nodeMap,
            List<SoftwareFunctionDto> output,
            HashSet<string> added)
        {
            if (item == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(item.ParentNodeKey) && nodeMap.TryGetValue(item.ParentNodeKey, out SoftwareFunctionDto parent))
            {
                AddWithAncestors(parent, nodeMap, output, added);
            }

            string key = item.NodeKey ?? item.FunctionCode ?? item.FunctionName;
            if (string.IsNullOrWhiteSpace(key) || !added.Add(key))
            {
                return;
            }

            output.Add(item);
        }

        public string NormalizeFunctionType(string functionType)
        {
            return string.IsNullOrWhiteSpace(functionType)
                ? string.Empty
                : functionType.Trim();
        }

        private string BuildCode(string controlName, string functionCode, string fallback)
        {
            string value = !string.IsNullOrWhiteSpace(controlName)
                ? controlName
                : !string.IsNullOrWhiteSpace(functionCode) ? functionCode : fallback;

            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Trim().Replace(" ", string.Empty).Replace("|", string.Empty);
        }
    }
}
