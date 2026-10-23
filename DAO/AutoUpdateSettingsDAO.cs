// Version: v2026.10.20.2
using System;
using System.Data;
using System.Data.SqlClient;
using DTO;
using PathoSoft.UpdateCore;

namespace DAO
{
    public static class AutoUpdateSettingsDAO
    {
        public static AutoUpdateSettingDTO Load(string exe) { return new AutoUpdateSettingDTO(UpdateConfiguration.Load(exe)); }
        public static void Save(string exe, UpdateSettings value) { UpdateConfiguration.Save(exe, value); }
        public static bool Authorize(string login, string menu, string control)
        {
            if (string.IsNullOrWhiteSpace(login)) return false;
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            using (var cmd = new SqlCommand("dbo.usp_GPB_AutoUpdate_Authorize", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure; cmd.CommandTimeout = 10;
                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = login;
                cmd.Parameters.Add("@ControlName", SqlDbType.NVarChar, 255).Value = menu;
                cmd.Parameters.Add("@ActionControl", SqlDbType.NVarChar, 255).Value = control ?? "";
                connection.Open(); return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }
    }
}
