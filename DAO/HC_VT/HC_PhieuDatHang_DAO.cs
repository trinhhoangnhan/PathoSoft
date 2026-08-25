// DAO: HC_PhieuDatHang_DAO (updated)
// Mô tả: Cung cấp các thao tác dữ liệu cho phiếu đặt hàng.
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

public class HC_PhieuDatHang_DAO
{
    private string _strConnectPK;
    private SqlConnection conpk;

    private void getConnectStringPK()
    {
        _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
    }

    private void EnsureConnection()
    {
        if (conpk == null || conpk.State != ConnectionState.Open)
        {
            if (conpk != null)
            {
                conpk.Dispose();
            }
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

    public string SinhMaPhieuDatHang()
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("USP_HC_SinhMaPhieuDatHang", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaDonDatHang", SqlDbType.NVarChar, 20).Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                return cmd.Parameters["@MaDonDatHang"].Value.ToString();
            }
        }
        finally { CloseConnection(); }
    }

    public void ThemPhieuDatHang(HC_PhieuDatHang_DTO dto)
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDatHang", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonDatHang", dto.MaDonDatHang);
                cmd.Parameters.AddWithValue("@MaNhaCungCap", dto.MaNhaCungCap);
                cmd.Parameters.AddWithValue("@NgayDatHang", dto.NgayDatHang);
                cmd.Parameters.AddWithValue("@NgayGiaoHangDuKien", dto.NgayGiaoHangDuKien);
                cmd.Parameters.AddWithValue("@NguoiTao", dto.NguoiTao);
                cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai);
                cmd.ExecuteNonQuery();
            }
        }
        finally { CloseConnection(); }
    }

    public void ThemChiTietPhieuDatHang(HC_PhieuDatHangCT_DTO dto, SqlTransaction tran)
    {
        using (SqlCommand cmd = new SqlCommand("USP_HC_ThemChiTietPhieuDatHang", conpk, tran))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaDonDatHang", dto.MaDonDatHang);
            cmd.Parameters.AddWithValue("@MaHangHoa", dto.MaHangHoa);
            cmd.Parameters.AddWithValue("@MaPhieuDeXuat", (object)dto.MaPhieuDeXuat ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoLuong", dto.SoLuong);
            cmd.Parameters.AddWithValue("@DonGia", dto.DonGia);
            cmd.Parameters.AddWithValue("@ThanhTien", dto.ThanhTien);
            cmd.Parameters.AddWithValue("@NguoiThucHien", Environment.UserName);
            cmd.ExecuteNonQuery();
        }
    }

    public void CapNhatTrangThaiPhieuDeXuat(string maPhieuDeXuat, int trangThai, SqlTransaction tran)
    {
        using (SqlCommand cmd = new SqlCommand("USP_HC_CapNhatTrangThaiPhieuDeXuat", conpk, tran))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaPhieuDeXuat", maPhieuDeXuat);
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            cmd.Parameters.AddWithValue("@NguoiThucHien", Environment.UserName);
            cmd.ExecuteNonQuery();
        }
    }

    public DataTable GetPhieuDatHangByMa(string maDonDatHang)
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM GPB_HC_DONDATHANG WHERE MaDonDatHang = @MaDonDatHang", conpk))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                DataTable dt = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
                return dt;
            }
        }
        finally { CloseConnection(); }
    }

    public void XoaPhieuDatHang(string maDonDatHang)
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("USP_HC_XoaPhieuDatHang", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                cmd.Parameters.AddWithValue("@NguoiThucHien", Environment.UserName);
                cmd.ExecuteNonQuery();
            }
        }
        finally { CloseConnection(); }
    }

    // NEW unified method for date range retrieval via provided SP.
    public DataTable GetDonDatHang_ByDate(DateTime? fromDate, DateTime? toDate)
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("USP_HC_GetDonDatHang_ByDate", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);

                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }
        finally { CloseConnection(); }
    }

    // Transactional bulk save (master + merged details + update PR status)
    public void SavePhieuDatHangWithDetails(HC_PhieuDatHang_DTO master, IEnumerable<HC_PhieuDatHangCT_DTO> details, IEnumerable<string> maPhieuDeXuatCanCapNhat)
    {
        EnsureConnection();
        SqlTransaction tran = conpk.BeginTransaction();
        try
        {
            // Insert master
            using (SqlCommand cmd = new SqlCommand("USP_HC_ThemPhieuDatHang", conpk, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonDatHang", master.MaDonDatHang);
                cmd.Parameters.AddWithValue("@MaNhaCungCap", master.MaNhaCungCap);
                cmd.Parameters.AddWithValue("@NgayDatHang", master.NgayDatHang);
                cmd.Parameters.AddWithValue("@NgayGiaoHangDuKien", master.NgayGiaoHangDuKien);
                cmd.Parameters.AddWithValue("@GhiChu", master.GhiChu);
                cmd.Parameters.AddWithValue("@MoTa", master.MoTa);
                cmd.Parameters.AddWithValue("@NguoiTao", master.NguoiTao);
                cmd.Parameters.AddWithValue("@TrangThai", master.TrangThai);
                cmd.ExecuteNonQuery();
            }

            // Insert details
            foreach (var ct in details)
            {
                ThemChiTietPhieuDatHang(ct, tran);
            }

            // Update related PR status -> 3 (Đã đặt hàng)
            foreach (var ma in maPhieuDeXuatCanCapNhat)
            {
                if (!string.IsNullOrWhiteSpace(ma))
                    CapNhatTrangThaiPhieuDeXuat(ma, 3, tran);
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
        finally
        {
            CloseConnection();
        }
    }

    public DataTable GetChiTietDonDatHang(string maDonDatHang)
    {
        try
        {
            EnsureConnection();
            using (SqlCommand cmd = new SqlCommand("USP_HC_GetChiTietDonDatHang", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }
        finally
        {
            CloseConnection();
        }
    }

    /// <summary>
    /// Kiểm tra tồn tại đơn đặt hàng
    /// </summary>
    public bool CheckExists(string maDonDatHang)
    {
        try
        {
            EnsureConnection();

            using (SqlCommand cmd = new SqlCommand("usp_DonDatHang_CheckExists", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);

                SqlParameter outParam = new SqlParameter("@IsExists", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cmd.ExecuteNonQuery();

                return Convert.ToBoolean(outParam.Value);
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
    /// Cập nhật trạng thái đơn đặt hàng
    /// </summary>
    public int UpdateTrangThai(string maDonDatHang, int trangThaiMoi, string nguoiThucHien)
    {
        try
        {
            EnsureConnection();

            using (SqlCommand cmd = new SqlCommand("usp_DonDatHang_UpdateTrangThai", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaDonDatHang", maDonDatHang);
                cmd.Parameters.AddWithValue("@TrangThaiMoi", trangThaiMoi);
                cmd.Parameters.AddWithValue("@NguoiThucHien", nguoiThucHien);

                SqlParameter outParam = new SqlParameter("@ResultCode", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cmd.ExecuteNonQuery();

                return Convert.ToInt32(outParam.Value);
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
    /// Lay danh sach don dat hang theo ngay và trạng thái
    /// </summary>
    /// <param name="tuNgay"></param>
    /// <param name="denNgay"></param>
    /// <param name="trangThai"></param>
    /// <returns></returns>
    public DataTable GetDanhSachDonDatHang_ByDate_TrangThai(
    DateTime? tuNgay,
    DateTime? denNgay,
    int? trangThai)
    {
        DataTable dt = new DataTable();

        try
        {
            EnsureConnection();

            using (SqlCommand cmd =
                new SqlCommand("USP_HC_GetDanhSachDonDatHang_ByDate_TrangThai", conpk))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TuNgay",
                    tuNgay.HasValue ? tuNgay.Value.Date : (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@DenNgay",
                    denNgay.HasValue ? denNgay.Value.Date : (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@TrangThai",
                    trangThai.HasValue ? trangThai.Value : (object)DBNull.Value);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        catch
        {
            throw;
        }

        return dt;
    }

}