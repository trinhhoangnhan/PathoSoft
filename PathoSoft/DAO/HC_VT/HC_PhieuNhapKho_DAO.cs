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
    public class HC_PhieuNhapKho_DAO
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

        // ===== GET LIST =====
        public DataTable GetList(DateTime? tuNgay, DateTime? denNgay, int? trangThai)
        {
            try
            {   
                DataTable dt = new DataTable();
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_GetList", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai ?? (object)DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return dt;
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

        public DataTable GetDetail(string maPhieuNhapKho)
        {
            try
            {
                EnsureConnection();
                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_GetDetail", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieuNhapKho", maPhieuNhapKho);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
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


        // ===== INSERT HEADER =====
        public bool Insert(HC_PhieuNhapKho_DTO dto)
        {
            try
            {   
            EnsureConnection();

            using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_Insert", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaPhieuNhapKho", dto.MaPhieuNhapKho);
                cmd.Parameters.AddWithValue("@MaDonDatHang", dto.MaDonDatHang);
                cmd.Parameters.AddWithValue("@NguoiTao", dto.NguoiTao);
                cmd.Parameters.AddWithValue("@NgayTao", dto.NgayTao);
                cmd.Parameters.AddWithValue("@MoTa", dto.MoTa ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GhiChu", dto.GhiChu ?? (object)DBNull.Value);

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

        /// <summary>
        /// Insert phiếu nhập kho (Header + Detail) bằng TVP
        /// Transaction xử lý trong SQL
        /// </summary>
        public string InsertFull(string maDonDatHang, string nguoiTao, 
                                    string moTa, string ghiChu, DataTable dtCT)
        {
            if (dtCT == null || dtCT.Rows.Count == 0)
                throw new ArgumentException("Danh sách chi tiết nhập kho rỗng.");
            try
            {
                EnsureConnection();
                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_Insert_Full", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ===== HEADER =====
                    cmd.Parameters.Add("@MaDonDatHang", SqlDbType.NVarChar, 50)
                        .Value = maDonDatHang;

                    cmd.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50)
                        .Value = nguoiTao;

                    cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500)
                        .Value = string.IsNullOrWhiteSpace(moTa)
                            ? (object)DBNull.Value
                            : moTa;

                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500)
                        .Value = string.IsNullOrWhiteSpace(ghiChu)
                            ? (object)DBNull.Value
                            : ghiChu;

                    // ===== DETAIL (TVP) =====
                    SqlParameter pCT = cmd.Parameters.AddWithValue("@CT", dtCT);
                    pCT.SqlDbType = SqlDbType.Structured;
                    pCT.TypeName = "dbo.TVP_HC_PHIEUNHAPKHO_CT";

                    // ===== OUTPUT =====
                    SqlParameter pOut =
                        new SqlParameter("@MaPhieuNhapKho", SqlDbType.NVarChar, 50);
                    pOut.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(pOut);

                    cmd.ExecuteNonQuery();

                    return pOut.Value.ToString();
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

        public bool Insert(HC_PhieuNhapKho_DTO dto, SqlConnection conn, SqlTransaction tran)
        {
            if (conn == null)
                throw new ArgumentNullException(nameof(conn));

            if (tran == null)
                throw new ArgumentNullException(nameof(tran));

            using (SqlCommand cmd =
                new SqlCommand("USP_HC_PNK_Insert", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ❗ KHÔNG DÙNG AddWithValue
                cmd.Parameters.Add("@MaPhieuNhapKho", SqlDbType.NVarChar, 50)
                    .Value = dto.MaPhieuNhapKho;

                cmd.Parameters.Add("@MaDonDatHang", SqlDbType.NVarChar, 50)
                    .Value = dto.MaDonDatHang;

                cmd.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50)
                    .Value = dto.NguoiTao;

                cmd.Parameters.Add("@NgayTao", SqlDbType.Date)
                    .Value = dto.NgayTao;

                cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500)
                    .Value = (object)dto.MoTa ?? DBNull.Value;

                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500)
                    .Value = (object)dto.GhiChu ?? DBNull.Value;

                string sql = cmd.ToExecutableSql();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public string GenerateMaPhieuNhapKho(SqlConnection conn, SqlTransaction tran)
        {
            using (SqlCommand cmd =
                new SqlCommand("USP_HC_PNK_GenerateMaPhieu", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter pOut = new SqlParameter(
                    "@MaPhieuNhapKho",
                    SqlDbType.NVarChar,
                    50
                );
                pOut.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(pOut);

                cmd.ExecuteNonQuery();

                return pOut.Value.ToString();
            }
        }

        // ===== UPDATE HEADER =====
        public bool Update(HC_PhieuNhapKho_DTO dto)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_Update", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieuNhapKho", dto.MaPhieuNhapKho);
                    cmd.Parameters.AddWithValue("@MoTa", dto.MoTa ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@GhiChu", dto.GhiChu ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
            
        }

        // ===== DELETE =====
        public bool Delete(string maPhieuNhapKho)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_Delete", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieuNhapKho", maPhieuNhapKho);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        // ===== UPDATE TRẠNG THÁI =====
        public bool UpdateTrangThai(string maPhieuNhapKho, int trangThai)
        {
            try
            {
                EnsureConnection();

                using (SqlCommand cmd = new SqlCommand("USP_HC_PNK_UpdateTrangThai", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieuNhapKho", maPhieuNhapKho);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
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
