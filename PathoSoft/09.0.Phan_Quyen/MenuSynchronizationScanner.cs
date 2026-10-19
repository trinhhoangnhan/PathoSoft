// File: PathoSoft/09.0.Phan_Quyen/MenuSynchronizationScanner.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Build one preview of all Ribbon menus, target forms and commands, including menus hidden by permissions.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PathoSoft
{
    internal sealed class MenuSynchronizationScanner
    {
        private readonly FormActionScanner _actions = new FormActionScanner();
        internal string DatabaseWarning { get; private set; }
        internal List<Type> FormTypes { get; private set; }

        internal MenuSyncSnapshotDto Scan(Form main)
        {
            DatabaseWarning = null;
            FormTypes = main.GetType().Assembly.GetTypes()
                .Where(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract && !t.ContainsGenericParameters
                    && !typeof(DevExpress.XtraWaitForm.WaitForm).IsAssignableFrom(t))
                .OrderBy(t => t.FullName).ToList();
            var scanned = new FormMainScanner().ScanFromMainForm(main);
            var snapshot = new MenuSyncSnapshotDto();
            var db = new List<SoftwareFunctionDto>();
            try { db = new MenuSynchronizationBus().GetCatalog(); }
            catch (Exception ex) { DatabaseWarning = "Chưa đọc được trạng thái DB: " + ex.Message; }
            var dbByKey = db.Where(n => !string.IsNullOrEmpty(n.NodeKey))
                .GroupBy(n => n.NodeKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            foreach (var source in scanned)
            {
                SoftwareFunctionDto existing;
                dbByKey.TryGetValue(source.NodeKey, out existing);
                var node = new MenuSyncNodeDto
                {
                    FunctionID = existing == null ? 0 : existing.FunctionID,
                    FunctionType = source.FunctionType, FunctionCode = source.FunctionCode,
                    FunctionName = source.FunctionName, ControlName = source.ControlName,
                    NodeKey = source.NodeKey, ParentNodeKey = source.ParentNodeKey,
                    SortOrder = source.SortOrder, FormName = source.FormName, AssemblyName = source.AssemblyName,
                    IsExistsInDB = existing != null, IsActive = true, IsChecked = true,
                    StatusText = existing == null ? "Mới" : "Đã có trong DB"
                };
                // Preserve an explicit mapping previously saved for a handler that cannot be inferred.
                if (string.IsNullOrWhiteSpace(node.FormName) && existing != null)
                    node.FormName = existing.FormName;
                snapshot.Nodes.Add(node);
            }
            var byKey = snapshot.Nodes.ToDictionary(n => n.NodeKey, StringComparer.OrdinalIgnoreCase);
            var metadata = FormCommandMetadata.Read(main.GetType());
            foreach (var node in snapshot.Nodes)
            {
                var current = node;
                while (current != null)
                {
                    if (current.FunctionType == "Category") node.CategoryName = current.FunctionName;
                    if (current.FunctionType == "Page") node.PageName = current.FunctionName;
                    if (current.FunctionType == "Group") node.GroupName = current.FunctionName;
                    current = !string.IsNullOrEmpty(current.ParentNodeKey) ? byKey[current.ParentNodeKey] : null;
                }
                node.DisplayName = string.Join(" / ", new[] { node.CategoryName, node.PageName, node.GroupName,
                    node.FunctionType == "MenuItem" ? node.FunctionName : null }.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct());
                if (node.FunctionType != "MenuItem") continue;
                System.Reflection.MethodInfo handler;
                metadata.Handlers.TryGetValue(node.ControlName + ".ItemClick", out handler);
                node.HandlerName = handler == null ? null : handler.Name;
                AssignForm(snapshot, node, ResolveForm(node.FormName));
            }
            return snapshot;
        }

        internal Type ResolveForm(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || FormTypes == null) return null;
            var matches = FormTypes.Where(t => string.Equals(t.FullName, name, StringComparison.OrdinalIgnoreCase)
                || string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
            return matches.Count == 1 ? matches[0] : null;
        }

        internal void AssignForm(MenuSyncSnapshotDto snapshot, MenuSyncNodeDto node, Type target)
        {
            var scannedActions = target == null ? new List<FunctionActionDto>() : _actions.ScanActions(target);
            var replacement = new List<MenuSyncActionDto>();
            replacement.Add(new MenuSyncActionDto
            {
                FunctionNodeKey = node.NodeKey, ActionCode = "VIEW", ActionName = "Xem / truy cập màn hình",
                ControlName = "", EventName = "", IsActive = true, IsChecked = true
            });
            if (target != null)
            {
                node.FormName = target.Name;
                node.NamespaceName = target.Namespace;
                node.AssemblyName = target.Assembly.GetName().Name;
                foreach (var action in scannedActions)
                    replacement.Add(new MenuSyncActionDto
                    {
                        FunctionNodeKey = node.NodeKey, ActionCode = action.ActionCode, ActionName = action.ActionName,
                        ControlName = action.ControlName, EventName = action.EventName,
                        HandlerMethodName = action.HandlerMethodName, IsActive = true, IsChecked = true
                    });
            }
            else
            {
                node.FormName = null;
                node.NamespaceName = null;
                node.AssemblyName = null;
            }
            snapshot.Actions.RemoveAll(a => a.FunctionNodeKey == node.NodeKey);
            snapshot.Actions.AddRange(replacement);
            node.ActionCount = replacement.Count;
            node.StatusText = (node.IsExistsInDB ? "Đã có trong DB" : "Mới")
                + (target == null ? " — menu chưa gán form / tác vụ" : " — có form");
        }
    }
}
