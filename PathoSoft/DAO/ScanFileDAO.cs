using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class ScanFileDAO
    {
        /// <summary>
        /// Cập nhật trạng thái isScanedFile trong bảng GPB_NHANMAU
        /// </summary>
        /// <param name="soTieuBan">Số tiêu bản</param>
        /// <param name="conpk">Kết nối SqlConnection</param>
        /// <returns>True nếu cập nhật thành công, ngược lại là False</returns>
        public static Boolean UpdateScanFileStatus(string soTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sql = @"UPDATE dbo.GPB_NHANMAU
                          SET isScanedFile = 1, 
                              UpdDate = GETDATE(),
                              UpdHost = HOST_NAME() 
                          WHERE SoTieuBan = @SoTieuBan";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conpk))
                {
                    cmd.Parameters.AddWithValue("@SoTieuBan", soTieuBan);
                    int result = cmd.ExecuteNonQuery();
                    ok = (result > 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khi cập nhật trạng thái file scan: " + ex.Message);
                throw;
            }

            return ok;
        }
        
        /// <summary>
        /// Reset trạng thái isScanedFile về 0 trong bảng GPB_NHANMAU
        /// </summary>
        /// <param name="soTieuBan">Số tiêu bản</param>
        /// <param name="conpk">Kết nối SqlConnection</param>
        /// <returns>True nếu cập nhật thành công, ngược lại là False</returns>
        public static Boolean ResetScanFileStatus(string soTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sql = @"UPDATE dbo.GPB_NHANMAU
                          SET isScanedFile = 0, 
                              UpdDate = GETDATE(),
                              UpdHost = HOST_NAME() 
                          WHERE SoTieuBan = @SoTieuBan";

            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conpk))
                {
                    cmd.Parameters.AddWithValue("@SoTieuBan", soTieuBan);
                    int result = cmd.ExecuteNonQuery();
                    ok = (result > 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khi reset trạng thái file scan: " + ex.Message);
                throw;
            }

            return ok;
        }
    }
}