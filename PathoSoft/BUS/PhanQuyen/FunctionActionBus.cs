// File: BUS/PhanQuyen/FunctionActionBus.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Save action batches through the GPB synchronization SP and grant SysAdmin in the same transaction.

using System;
using System.Collections.Generic;
using System.Linq;
using DAO;
using DTO;

namespace BUS
{
    public class FunctionActionBus
    {
        private readonly FunctionActionDao _dao;

        public FunctionActionBus()
        {
            _dao = new FunctionActionDao();
        }

        public List<FunctionActionDto> GetActionsByFunctionId(int functionId)
        {
            try
            {
                return _dao.GetActionsByFunctionId(functionId);
            }
            catch
            {
                throw;
            }
        }

        public List<FunctionActionDto> MergeScannedActionsWithDb(int functionId, List<FunctionActionDto> scannedList)
        {
            if (scannedList == null)
            {
                return new List<FunctionActionDto>();
            }

            List<FunctionActionDto> dbList = GetActionsByFunctionId(functionId);
            Dictionary<string, FunctionActionDto> dbMap = dbList
                .Where(x => !string.IsNullOrWhiteSpace(x.ActionCode))
                .GroupBy(x => x.ActionCode, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            foreach (FunctionActionDto item in scannedList)
            {
                if (item == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.ActionCode))
                {
                    continue;
                }

                if (dbMap.TryGetValue(item.ActionCode, out FunctionActionDto dbItem))
                {
                    item.FunctionActionID = dbItem.FunctionActionID;
                    item.FunctionID = dbItem.FunctionID;
                    item.IsExistsInDB = true;
                    item.IsChecked = true;
                    item.IsActive = dbItem.IsActive;
                }
            }

            return scannedList;
        }

        public int SaveSelectedActions(int functionId, List<FunctionActionDto> selectedList)
        {
            if (selectedList == null || selectedList.Count == 0)
            {
                return 0;
            }

            List<FunctionActionDto> toSave = selectedList
                .Where(x => x != null && x.IsChecked)
                .ToList();

            foreach (FunctionActionDto item in toSave)
            {
                item.FunctionID = functionId;
            }

            try
            {
                return toSave.Count == 0 ? 0 : new MenuSynchronizationBus().SynchronizeActions(functionId, toSave, UserDTO.LoginName);
            }
            catch
            {
                throw;
            }
        }

        public int DeleteFunctionActionsByIds(List<long> functionActionIds)
        {
            return _dao.DeleteFunctionActionsByIds(functionActionIds);
        }

        public int DeleteAllFunctionActions()
        {
            return _dao.DeleteAllFunctionActions();
        }
    }
}
