using System;
using System.Data.SqlClient;

namespace DTO
{
    /// <summary>
    /// Tao ket noi doc lap den HIS tu khoa ConnectHIS trong app.config.
    /// Ket noi nay khong duoc dung thay cho ket noi GPB (ConnectPhkham).
    /// </summary>
    public static class HISDatabase
    {
        public static SqlConnection OpenConnection()
        {
            SqlConnection connection =
                new SqlConnection(PathoSoftDatabase.GetHisConnectionString());

            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
