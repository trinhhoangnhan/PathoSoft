using System;
using System.Data.SqlClient;

namespace DTO
{
    /// <summary>
    /// Cung cap chuoi ket noi SQL dung chung cho toan bo ung dung PathoSoft.
    /// Thong tin may chu/tai khoan van duoc giai ma boi Uit nhu he thong cu;
    /// chi ten database duoc chuan hoa thanh GPB_PathoSoft.
    /// </summary>
    public static class PathoSoftDatabase
    {
        public const string DatabaseName = "GPB_PathoSoft";

        public static string GetConnectionString()
        {
            string connectionString = Uit.it_Conn.getConnectString("ConnectPhkham");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Khong doc duoc chuoi ket noi ConnectPhkham trong cau hinh ung dung.");
            }

            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(connectionString);
            builder.InitialCatalog = DatabaseName;

            return builder.ConnectionString;
        }

        /// <summary>
        /// Chuoi ket noi rieng den HIS. Khong thay doi Initial Catalog vi database
        /// dich duoc cau hinh va ma hoa doc lap trong ConnectHIS.
        /// </summary>
        public static string GetHisConnectionString()
        {
            string connectionString = Uit.it_Conn.getConnectString("ConnectHIS");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Khong doc duoc chuoi ket noi ConnectHIS trong cau hinh ung dung.");
            }

            // Parse de phat hien som chuoi ket noi khong hop le sau khi giai ma.
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(connectionString);
            return builder.ConnectionString;
        }
    }
}
