// File: DAO/ImageStorageSettingDAO.cs
// Version: v2026.10.19.10
// Updated: 2026-10-19
// Changes: Add an owned GPB connection overload for background image-storage settings reads.

using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public static class ImageStorageSettingDAO
    {
        // Background operations own their connection; never borrow a WinForms connection.
        public static ImageStorageSettingDTO Get()
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                connection.Open();
                return Get(connection);
            }
        }

        public static ImageStorageSettingDTO Get(SqlConnection connection)
        {
            if (connection == null) throw new ArgumentNullException("connection");

            const string sql = @"
SELECT TOP (1)
       GiaTri,
       BK,
       BK1,
       MoTa
FROM dbo.utb_SYS_ThamSo
WHERE MaThamSo = @MaThamSo
ORDER BY CASE WHEN IDDoiTac = 0 THEN 0 ELSE 1 END, IDDoiTac;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaThamSo", SqlDbType.VarChar, 50).Value =
                    ImageStorageSettingDTO.ParameterCode;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return new ImageStorageSettingDTO();
                    return new ImageStorageSettingDTO
                    {
                        RootPath = GetString(reader, "GiaTri"),
                        WindowsUserName = GetString(reader, "BK"),
                        WindowsPassword = GetString(reader, "BK1"),
                        Description = GetString(reader, "MoTa")
                    };
                }
            }
        }

        public static void Save(ImageStorageSettingDTO item, SqlConnection connection)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (connection == null) throw new ArgumentNullException("connection");

            const string sql = @"
MERGE dbo.utb_SYS_ThamSo WITH (HOLDLOCK) AS target
USING (SELECT @MaThamSo AS MaThamSo, 0 AS IDDoiTac) AS source
   ON target.MaThamSo = source.MaThamSo
  AND target.IDDoiTac = source.IDDoiTac
WHEN MATCHED THEN
    UPDATE SET MoTa = @MoTa,
               GiaTri = @GiaTri,
               ChuongTrinh = 'PathoSoft',
               GhiChu = @GhiChu,
               BK = @BK,
               BK1 = @BK1
WHEN NOT MATCHED THEN
    INSERT (MaThamSo, IDDoiTac, MoTa, GiaTri, ChuongTrinh, GhiChu, BK, BK1)
    VALUES (@MaThamSo, 0, @MoTa, @GiaTri, 'PathoSoft', @GhiChu, @BK, @BK1);";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaThamSo", SqlDbType.VarChar, 50).Value =
                    ImageStorageSettingDTO.ParameterCode;
                command.Parameters.Add("@MoTa", SqlDbType.NVarChar, 200).Value =
                    (object)item.Description ?? DBNull.Value;
                command.Parameters.Add("@GiaTri", SqlDbType.NVarChar, 400).Value = item.RootPath;
                command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 50).Value =
                    @"yyyy\yyMM\{Tên file}";
                command.Parameters.Add("@BK", SqlDbType.NVarChar, 100).Value = item.WindowsUserName;
                command.Parameters.Add("@BK1", SqlDbType.NVarChar, 100).Value = item.WindowsPassword;
                command.ExecuteNonQuery();
            }
        }

        private static string GetString(IDataRecord record, string columnName)
        {
            int ordinal = record.GetOrdinal(columnName);
            return record.IsDBNull(ordinal) ? string.Empty : Convert.ToString(record.GetValue(ordinal));
        }
    }
}
