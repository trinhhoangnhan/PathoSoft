using System;
using System.Configuration;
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
            // Cau hinh duoc luu tu man hinh HIS la chuoi ket noi SQL chuan.
            // Uu tien doc truc tiep de thay doi co hieu luc ngay sau khi Save/RefreshSection.
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["ConnectHIS"];
            string normalizedConnectionString;
            if (settings != null &&
                TryNormalizeSqlConnectionString(settings.ConnectionString,
                    out normalizedConnectionString))
            {
                return normalizedConnectionString;
            }

            // Tuong thich voi ConnectHIS cu dang duoc Uit ma hoa.
            string legacyConnectionString = null;
            try
            {
                legacyConnectionString = Uit.it_Conn.getConnectString("ConnectHIS");
            }
            catch
            {
                // Bao loi thong nhat ben duoi neu ca hai dinh dang deu khong hop le.
            }

            if (TryNormalizeSqlConnectionString(legacyConnectionString,
                    out normalizedConnectionString))
            {
                return normalizedConnectionString;
            }

            throw new InvalidOperationException(
                "Khong doc duoc chuoi ket noi ConnectHIS trong PathoSoft.exe.config. " +
                "Vui long mo man hinh Cau hinh ket noi HIS de khai bao lai.");
        }

        private static bool TryNormalizeSqlConnectionString(
            string connectionString,
            out string normalizedConnectionString)
        {
            normalizedConnectionString = null;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return false;
            }

            try
            {
                SqlConnectionStringBuilder builder =
                    new SqlConnectionStringBuilder(connectionString);
                if (string.IsNullOrWhiteSpace(builder.DataSource) ||
                    string.IsNullOrWhiteSpace(builder.InitialCatalog))
                {
                    return false;
                }

                normalizedConnectionString = builder.ConnectionString;
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
