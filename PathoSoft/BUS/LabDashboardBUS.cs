using DAO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public static class LabDashboardBUS
    {
        public static DataSet GetDashboard(DateTime tuNgay, DateTime denNgay, int? idDoiTac, SqlConnection connection)
        {
            if (denNgay.Date < tuNgay.Date)
            {
                DateTime temp = tuNgay;
                tuNgay = denNgay;
                denNgay = temp;
            }

            return LabDashboardDAO.GetDashboard(tuNgay.Date, denNgay.Date, idDoiTac, connection);
        }

        public static DataTable GetPartners(SqlConnection connection)
        {
            return LabDashboardDAO.GetPartners(connection);
        }
    }
}
