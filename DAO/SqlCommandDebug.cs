using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

public static class SqlCommandDebug
{
    public static string ToExecutableSql(this SqlCommand cmd)
    {
        var sb = new StringBuilder();

        sb.Append("exec ");
        sb.Append(cmd.CommandText);
        sb.AppendLine();

        for (int i = 0; i < cmd.Parameters.Count; i++)
        {
            var p = cmd.Parameters[i];

            sb.Append("    ");
            sb.Append(p.ParameterName);
            sb.Append("=");

            sb.Append(FormatSqlValue(p.Value));

            if (i < cmd.Parameters.Count - 1)
                sb.AppendLine(",");
        }

        return sb.ToString();
    }

    private static string FormatSqlValue(object value)
    {
        if (value == null || value == DBNull.Value)
            return "NULL";

        switch (value)
        {
            case string s:
                return "N'" + s.Replace("'", "''") + "'";

            case DateTime dt:
                return "'" + dt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "'";

            case bool b:
                return b ? "1" : "0";

            case decimal d:
                return d.ToString(CultureInfo.InvariantCulture);

            case double db:
                return db.ToString(CultureInfo.InvariantCulture);

            case float f:
                return f.ToString(CultureInfo.InvariantCulture);

            default:
                return value.ToString();
        }
    }
}
