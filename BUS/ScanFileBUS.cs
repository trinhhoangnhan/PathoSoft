using System;
using System.Collections.Generic;
using System.Text;
using DAO;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public class ScanFileBUS
    {
        /// <summary>
        /// C?p nh?t tr?ng thái isScanedFile trong b?ng GPB_NHANMAU
        /// </summary>
        /// <param name="soTieuBan">S? tiêu b?n</param>
        /// <param name="conpk">K?t n?i SqlConnection</param>
        /// <returns>True n?u c?p nh?t thành công, ng??c l?i là False</returns>
        public static Boolean UpdateScanFileStatus(string soTieuBan, SqlConnection conpk)
        {
            try
            {
                return ScanFileDAO.UpdateScanFileStatus(soTieuBan, conpk);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("L?i x? lý nghi?p v? c?p nh?t tr?ng thái file scan: " + ex.Message);
                throw;
            }
        }
        
        /// <summary>
        /// Reset tr?ng thái isScanedFile v? 0 trong b?ng GPB_NHANMAU
        /// </summary>
        /// <param name="soTieuBan">S? tiêu b?n</param>
        /// <param name="conpk">K?t n?i SqlConnection</param>
        /// <returns>True n?u reset thành công, ng??c l?i là False</returns>
        public static Boolean ResetScanFileStatus(string soTieuBan, SqlConnection conpk)
        {
            try
            {
                return ScanFileDAO.ResetScanFileStatus(soTieuBan, conpk);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("L?i x? lý nghi?p v? reset tr?ng thái file scan: " + ex.Message);
                throw;
            }
        }
    }
}