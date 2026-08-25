using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public static class LabDashboardDAO
    {
        public static DataSet GetDashboard(DateTime tuNgay, DateTime denNgay, int? idDoiTac, SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");

            DataSet ds = new DataSet("LabDashboard");

            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_Dashboard_Lab", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tuNgay.Date;
                cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = denNgay.Date;
                cmd.Parameters.Add("@IDDoiTac", SqlDbType.Int).Value = idDoiTac.HasValue && idDoiTac.Value > 0
                    ? (object)idDoiTac.Value
                    : DBNull.Value;

                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }

            string[] tableNames =
            {
                "KPI",
                "Trend",
                "ByService",
                "ByPartner",
                "Backlog",
                "Warnings"
            };

            for (int i = 0; i < ds.Tables.Count && i < tableNames.Length; i++)
                ds.Tables[i].TableName = tableNames[i];

            return ds;
        }

        public static DataTable GetPartners(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");

            DataTable dt = new DataTable("Partners");
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_Dashboard_GetDoiTac", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;

                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
