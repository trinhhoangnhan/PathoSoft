using System;
using System.Data;
using System.Data.SqlClient;
using DTO;
namespace DAO {
 public static class TechnicalCatalogDAO {
  public static DataTable List(string loai, bool all) {
   using(var cn=new SqlConnection(PathoSoftDatabase.GetConnectionString()))
   using(var cmd=new SqlCommand("dbo.usp_GPB_TechnicalCatalog_List",cn)) {
    cmd.CommandType=CommandType.StoredProcedure;
    cmd.Parameters.Add("@Loai",SqlDbType.VarChar,2).Value=loai;
    cmd.Parameters.Add("@All",SqlDbType.Bit).Value=all;
    var dt=new DataTable();using(var da=new SqlDataAdapter(cmd)) da.Fill(dt);return dt;
   }
  }
  public static int Save(TechnicalCatalogDTO item) {
   using(var cn=new SqlConnection(PathoSoftDatabase.GetConnectionString()))
   using(var cmd=new SqlCommand("dbo.usp_GPB_TechnicalCatalog_Save",cn)) {
    cmd.CommandType=CommandType.StoredProcedure;
    cmd.Parameters.Add("@ID",SqlDbType.Int).Value=item.ID;
    cmd.Parameters.Add("@Loai",SqlDbType.VarChar,2).Value=item.Loai;
    cmd.Parameters.Add("@Ma",SqlDbType.NVarChar,100).Value=item.Ma;
    cmd.Parameters.Add("@MaQuyetDinh",SqlDbType.NVarChar,100).Value=item.MaQuyetDinh??"";
    cmd.Parameters.Add("@Ten",SqlDbType.NVarChar,500).Value=item.Ten;
    cmd.Parameters.Add("@ViTri",SqlDbType.NVarChar,500).Value=item.ViTri??"";
    cmd.Parameters.Add("@Model",SqlDbType.NVarChar,200).Value=item.Model??"";
    cmd.Parameters.Add("@SoSerial",SqlDbType.NVarChar,200).Value=item.SoSerial??"";
    cmd.Parameters.Add("@GhiChu",SqlDbType.NVarChar,1000).Value=item.GhiChu??"";
    cmd.Parameters.Add("@NgungSuDung",SqlDbType.Bit).Value=item.NgungSuDung;
    cn.Open();return Convert.ToInt32(cmd.ExecuteScalar());
   }
  }
 }
}