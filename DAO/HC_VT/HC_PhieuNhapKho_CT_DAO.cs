using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class HC_PhieuNhapKho_CT_DAO
    {
        private string _strConnectPK;
        private SqlConnection conpk;

        // ===== CONNECT =====
        private void getConnectStringPK()
        {
            _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
        }

        private void EnsureConnection()
        {
            if (conpk == null || conpk.State != ConnectionState.Open)
            {
                if (conpk != null)
                    conpk.Dispose();

                getConnectStringPK();
                conpk = new SqlConnection(_strConnectPK);
                conpk.Open();
            }
        }
        private void CloseConnection()
        {
            if (conpk != null && conpk.State == ConnectionState.Open)
            {
                conpk.Close();
            }
        }
        // ===== INSERT =====
        public bool Insert(HC_PhieuNhapKho_CT_DTO dto)
        {
            try
            {
                EnsureConnection();
                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_CT_Insert", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieuNhapKho", dto.MaPhieuNhapKho);
                    cmd.Parameters.AddWithValue("@MaHangHoa", dto.MaHangHoa);
                    cmd.Parameters.AddWithValue("@SoLuongNhap", dto.SoLuongNhap);
                    cmd.Parameters.AddWithValue("@LoHang", dto.LoHang ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayHetHan", dto.NgayHetHan ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DonGiaTruocThue", dto.DonGiaTruocThue);
                    cmd.Parameters.AddWithValue("@ThueSuat", dto.ThueSuat ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TienThue", dto.TienThue ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ThanhTienTruocThue", dto.ThanhTienTruocThue);
                    cmd.Parameters.AddWithValue("@ThanhTienSauThue", dto.ThanhTienSauThue);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }   
        }

        public bool Insert(HC_PhieuNhapKho_CT_DTO dto, SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_CT_Insert", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaPhieuNhapKho", dto.MaPhieuNhapKho);
                cmd.Parameters.AddWithValue("@MaHangHoa", dto.MaHangHoa);
                cmd.Parameters.AddWithValue("@SoLuongNhap", dto.SoLuongNhap);
                cmd.Parameters.AddWithValue("@LoHang", dto.LoHang ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayHetHan", dto.NgayHetHan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DonGiaTruocThue", dto.DonGiaTruocThue);
                cmd.Parameters.AddWithValue("@ThueSuat", dto.ThueSuat ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienThue", dto.TienThue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ThanhTienTruocThue", dto.ThanhTienTruocThue);
                cmd.Parameters.AddWithValue("@ThanhTienSauThue", dto.ThanhTienSauThue);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===== UPDATE =====
        public bool Update(HC_PhieuNhapKho_CT_DTO dto)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd =
                    new SqlCommand("USP_HC_PNK_CT_Update", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaPhieuNhapKho", SqlDbType.NVarChar, 50)
                        .Value = dto.MaPhieuNhapKho;

                    cmd.Parameters.Add("@MaHangHoa", SqlDbType.NVarChar, 50)
                        .Value = dto.MaHangHoa;

                    cmd.Parameters.Add("@SoLuongNhap", SqlDbType.Decimal)
                        .Value = dto.SoLuongNhap;

                    cmd.Parameters.Add("@DonGiaTruocThue", SqlDbType.Decimal)
                        .Value = dto.DonGiaTruocThue;

                    cmd.Parameters.Add("@ThueSuat", SqlDbType.Decimal)
                        .Value = dto.ThueSuat;

                    cmd.Parameters.Add("@TienThue", SqlDbType.Decimal)
                        .Value = dto.TienThue;

                    cmd.Parameters.Add("@ThanhTienTruocThue", SqlDbType.Decimal)
                        .Value = dto.ThanhTienTruocThue;

                    cmd.Parameters.Add("@ThanhTienSauThue", SqlDbType.Decimal)
                        .Value = dto.ThanhTienSauThue;

                    cmd.Parameters.Add("@LoHang", SqlDbType.NVarChar, 50)
                        .Value = (object)dto.LoHang ?? DBNull.Value;

                    cmd.Parameters.Add("@NgayHetHan", SqlDbType.VarChar, 10)
                        .Value = (object)dto.NgayHetHan ?? DBNull.Value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
        }


    }

}
