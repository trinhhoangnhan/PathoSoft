// File: DAO/PhanQuyen/MenuSynchronizationDao.cs
// Version: v2026.10.18.11
// Updated: 2026-10-18
// Changes: Send parameterized XML batches to GPB stored procedures; export the identical registration payload.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using DTO;

namespace DAO
{
    public class MenuSynchronizationDao
    {
        public List<SoftwareFunctionDto> GetCatalog()
        {
            var result = new List<SoftwareFunctionDto>();
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_PQ_Menu_Catalog_V11", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read()) result.Add(new SoftwareFunctionDto
                    {
                        NodeKey = Convert.ToString(reader["NodeKey"]),
                        FunctionID = Convert.ToInt32(reader["FunctionID"]),
                        FunctionType = Convert.ToString(reader["FunctionType"]),
                        FunctionCode = Convert.ToString(reader["FunctionCode"]),
                        FunctionName = Convert.ToString(reader["FunctionName"]),
                        FormName = Convert.ToString(reader["FormName"]),
                        AssemblyName = Convert.ToString(reader["AssemblyName"]), IsExistsInDB = true
                    });
                }
            }
            return result;
        }

        public MenuSyncResultDto Synchronize(MenuSyncSnapshotDto snapshot, string actor)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_PQ_Menu_Synchronize_V11", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                command.Parameters.Add("@Payload", SqlDbType.Xml).Value = BuildPayload(snapshot);
                command.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = Actor(actor);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("DB chưa trả kết quả đồng bộ.");
                    return new MenuSyncResultDto
                    {
                        MenuCount = Convert.ToInt32(reader["MenuCount"]),
                        ActionCount = Convert.ToInt32(reader["ActionCount"]),
                        SysAdminUserID = Convert.ToInt32(reader["SysAdminUserID"]),
                        MenuGrantCount = Convert.ToInt32(reader["MenuGrantCount"]),
                        ActionGrantCount = Convert.ToInt32(reader["ActionGrantCount"])
                    };
                }
            }
        }

        public int SynchronizeActions(int functionId, List<FunctionActionDto> actions, string actor)
        {
            var xml = new XElement("MenuSync", new XElement("Nodes"),
                new XElement("Actions", actions.Select((a, index) => ActionElement(a, index, null))));
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var command = new SqlCommand("dbo.usp_GPB_PQ_Menu_Synchronize_V11", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                command.Parameters.Add("@FunctionID", SqlDbType.Int).Value = functionId;
                command.Parameters.Add("@Payload", SqlDbType.Xml).Value = xml.ToString(SaveOptions.DisableFormatting);
                command.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = Actor(actor);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("DB chưa trả kết quả đồng bộ action.");
                    return Convert.ToInt32(reader["ActionCount"]);
                }
            }
        }

        public static string BuildPayload(MenuSyncSnapshotDto snapshot)
        {
            return new XElement("MenuSync", new XAttribute("version", "v2026.10.18.11"),
                new XElement("Nodes", snapshot.Nodes.Select(n => new XElement("Node",
                    new XAttribute("key", n.NodeKey ?? ""),
                    new XAttribute("parent", n.ParentNodeKey ?? ""),
                    new XAttribute("kind", n.FunctionType ?? ""),
                    new XAttribute("code", n.FunctionCode ?? ""),
                    new XAttribute("name", n.FunctionName ?? ""),
                    new XAttribute("control", n.ControlName ?? ""),
                    new XAttribute("form", n.FormName ?? ""),
                    new XAttribute("assembly", n.AssemblyName ?? ""),
                    new XAttribute("ns", n.NamespaceName ?? ""),
                    new XAttribute("handler", n.HandlerName ?? ""),
                    new XAttribute("order", n.SortOrder)))),
                new XElement("Actions", snapshot.Actions.Select((a, index) =>
                    ActionElement(a, index, a.FunctionNodeKey))))
                .ToString(SaveOptions.DisableFormatting);
        }

        private static XElement ActionElement(FunctionActionDto action, int index, string functionKey)
        {
            return new XElement("Action", new XAttribute("function", functionKey ?? ""),
                new XAttribute("code", action.ActionCode ?? ""),
                new XAttribute("name", action.ActionName ?? action.ControlName ?? ""),
                new XAttribute("control", action.ControlName ?? ""),
                new XAttribute("event", action.EventName ?? ""), new XAttribute("order", index));
        }

        private static string Actor(string actor)
        {
            string value = string.IsNullOrWhiteSpace(actor) ? Environment.UserName : actor.Trim();
            return value.Length <= 100 ? value : value.Substring(0, 100);
        }
    }
}
