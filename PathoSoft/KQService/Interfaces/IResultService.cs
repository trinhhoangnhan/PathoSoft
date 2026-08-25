using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace PathoSoft.Services.Interfaces
{
    public interface IResultService
    {
        // Sync
        DataTable GetMDDungDichCD(SqlConnection conpk);
        DataTable GetDMDichVu(SqlConnection conpk);
        DataTable GetDSDoiTac(SqlConnection conpk);
        DataTable GetDSDaXacNhan(string tu, string den, int loaiBenh, int kq, SqlConnection conpk);

        // Async
        Task<DataTable> GetMDDungDichCDAsync(SqlConnection conpk);
        Task<DataTable> GetDMDichVuAsync(SqlConnection conpk);
        Task<DataTable> GetDSDoiTacAsync(SqlConnection conpk);
        Task<DataTable> GetDsBSiAllAsync(SqlConnection conpk);
        Task<DataTable> GetDSDaXacNhanAsync(string tu, string den, int loaiBenh, int kq, SqlConnection conpk);
    }
}
