// File: BUS/PhanQuyen/MenuSynchronizationBus.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Validate menu hierarchy and generate rerunnable screen registration scripts with SysAdmin grants.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DAO;
using DTO;

namespace BUS
{
    public class MenuSynchronizationBus
    {
        private readonly MenuSynchronizationDao _dao = new MenuSynchronizationDao();

        public List<SoftwareFunctionDto> GetCatalog()
        {
            return _dao.GetCatalog();
        }

        public MenuSyncResultDto Synchronize(MenuSyncSnapshotDto snapshot, string actor)
        {
            Validate(snapshot);
            return _dao.Synchronize(snapshot, actor);
        }

        public int SynchronizeActions(int functionId, List<FunctionActionDto> actions, string actor)
        {
            if (functionId <= 0) throw new ArgumentException("Chưa chọn chức năng đã lưu trong DB.");
            if (actions == null || actions.Count == 0) throw new ArgumentException("Chưa chọn action.");
            foreach (var action in actions) ValidateAction(action);
            return _dao.SynchronizeActions(functionId, actions, actor);
        }

        public string BuildRegistrationScript(MenuSyncSnapshotDto snapshot, string menuNodeKey = null)
        {
            Validate(snapshot);
            var selected = snapshot;
            if (!string.IsNullOrWhiteSpace(menuNodeKey))
            {
                var nodes = snapshot.Nodes.ToDictionary(n => n.NodeKey, StringComparer.OrdinalIgnoreCase);
                MenuSyncNodeDto node;
                if (!nodes.TryGetValue(menuNodeKey, out node) || node.FunctionType != "MenuItem")
                    throw new ArgumentException("Chọn một menu/màn hình để xuất script.");
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while (node != null && keys.Add(node.NodeKey))
                    node = string.IsNullOrEmpty(node.ParentNodeKey) ? null : nodes[node.ParentNodeKey];
                selected = new MenuSyncSnapshotDto
                {
                    Nodes = snapshot.Nodes.Where(n => keys.Contains(n.NodeKey)).ToList(),
                    Actions = snapshot.Actions.Where(a => string.Equals(a.FunctionNodeKey,
                        menuNodeKey, StringComparison.OrdinalIgnoreCase)).ToList()
                };
            }
            var sql = new StringBuilder();
            sql.AppendLine("-- Version: v2026.10.18.11");
            sql.AppendLine("-- Chạy trên DB GPB sau script 01_GPB_PQ_MenuSync_SysAdmin_v2026.10.18.11.sql.");
            sql.AppendLine("-- Đồng bộ bổ sung; giữ nguyên ID và quyền của các user khác. Tự cấp quyền SysAdmin.");
            sql.AppendLine("SET NOCOUNT ON;");
            sql.AppendLine("IF OBJECT_ID(N'dbo.usp_GPB_PQ_Menu_Synchronize_V11', N'P') IS NULL");
            sql.AppendLine("    THROW 51000, N'Chưa cài SP đồng bộ menu V11 trên DB GPB.', 1;");
            // Split long literals: SQL Server may truncate an nvarchar literal above 4,000 characters.
            sql.AppendLine("DECLARE @Text nvarchar(max) = CAST(N'' AS nvarchar(max));");
            // Split the XML before escaping so a doubled apostrophe is never split across literals.
            string raw = MenuSynchronizationDao.BuildPayload(selected);
            for (int offset = 0; offset < raw.Length; offset += 1800)
                sql.AppendLine("SET @Text += N'" + raw.Substring(offset, Math.Min(1800, raw.Length - offset))
                    .Replace("'", "''") + "';");
            sql.AppendLine("DECLARE @Payload xml = CONVERT(xml, @Text);");
            sql.AppendLine("EXEC dbo.usp_GPB_PQ_Menu_Synchronize_V11 @Payload=@Payload, @Actor=N'SCREEN_SCRIPT';");
            return sql.ToString();
        }

        public void Validate(MenuSyncSnapshotDto snapshot)
        {
            if (snapshot == null || !snapshot.Nodes.Any(n => n.FunctionType == "MenuItem"))
                throw new ArgumentException("Chưa quét được menu để đồng bộ.");
            var nodes = new Dictionary<string, MenuSyncNodeDto>(StringComparer.OrdinalIgnoreCase);
            foreach (var n in snapshot.Nodes)
            {
                Require(n.NodeKey, 450, "Khóa menu");
                Require(n.FunctionCode, 100, "Mã menu");
                Require(n.FunctionName, 255, "Tên menu");
                if (nodes.ContainsKey(n.NodeKey)) throw new ArgumentException("Trùng khóa menu: " + n.NodeKey);
                nodes.Add(n.NodeKey, n);
                if (!new[] { "Category", "Page", "Group", "MenuItem" }.Contains(n.FunctionType))
                    throw new ArgumentException("Loại menu không hợp lệ: " + n.FunctionType);
                foreach (string value in new[] { n.FormName, n.AssemblyName, n.ControlName, n.NamespaceName, n.HandlerName })
                    if ((value ?? "").Length > 255) throw new ArgumentException("Thông tin màn hình vượt 255 ký tự.");
            }
            foreach (var n in snapshot.Nodes)
            {
                string expected = n.FunctionType == "Page" ? "Category" : n.FunctionType == "Group" ? "Page" : "Group";
                MenuSyncNodeDto parent;
                if (n.FunctionType == "Category")
                {
                    if (!string.IsNullOrEmpty(n.ParentNodeKey)) throw new ArgumentException("Category phải là nút gốc.");
                }
                else if (string.IsNullOrEmpty(n.ParentNodeKey) || !nodes.TryGetValue(n.ParentNodeKey, out parent)
                    || parent.FunctionType != expected)
                    throw new ArgumentException("Sai menu cha của " + n.FunctionName);
            }
            foreach (var action in snapshot.Actions)
            {
                ValidateAction(action);
                MenuSyncNodeDto menu;
                if (!nodes.TryGetValue(action.FunctionNodeKey ?? "", out menu) || menu.FunctionType != "MenuItem")
                    throw new ArgumentException("Action chưa có menu tương ứng: " + action.ControlName);
            }
            if (snapshot.Actions.GroupBy(a => a.FunctionNodeKey + "|" + a.ActionCode + "|" + a.ControlName,
                StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                throw new ArgumentException("Trùng action trong cùng menu.");
        }

        private static void ValidateAction(FunctionActionDto action)
        {
            if (action == null) throw new ArgumentException("Action rỗng.");
            Require(action.ActionCode, 100, "Mã action");
            if (!string.Equals(action.ActionCode, "VIEW", StringComparison.OrdinalIgnoreCase))
            {
                Require(action.ControlName, 255, "Control action");
                Require(action.EventName, 255, "Sự kiện action");
            }
            Require(action.ActionName, 255, "Tên action");
        }

        private static void Require(string value, int max, string name)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > max)
                throw new ArgumentException(name + " phải có giá trị, tối đa " + max + " ký tự: " + value);
        }
    }
}
