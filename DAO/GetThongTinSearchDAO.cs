// File: DAO/GetThongTinSearchDAO.cs
// Version: v2026.10.18.1
// Updated: 2026-10-18
// Changes: Read receiving records through the V2 clone so an unclassified HIS root cannot hide a V2 result.

using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using DTO;
using System.Data.SqlClient;
namespace DAO
{
    public class GetThongTinSearchDAO
    {


        public static DataTable GetSetting_SONGAYTRAKQ_LAME(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT sng.*, dv.TenDVu , dv.TenDV_Short				\n"
                        + "FROM 								\n"
                        + "	dbo.GPB_Setting_SONGAYTRAKQ_LAME sng			    \n"
                        + "	INNER JOIN dbo.GPB_DICHVU dv	    \n"
                        + "		ON dv.DVuCode = sng.dvucode		\n"
                        + "WHERE 								\n"
                        + "	 sng.ApDung = 1						\n"
                        + "	 and sng.IDDoiTac = " + IDDoiTac + "	\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        /// <summary>
        /// Get DS da xac nhan Lame
        /// </summary>
        /// <param name="tungay"></param>
        /// <param name="denngay"></param>
        /// <param name="connName"></param>
        /// <returns></returns>
        public static DataTable getDataTheoDoiLame(string tungay, string denngay, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_DataTheoDoiLame ";
            sp += String.Format(" '{0}','{1}'", tungay, denngay);
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }


        public static DataTable SearchNgoaiTru(GetThongTinSearchDTO tt, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBenhNhanNgTru ";
            sp += String.Format(" '{0}','{1}'",
                                tt.STuNgay, tt.SDenNgay);
            dtKQ = Uit.it_SQL.getDataTable(sp,conpk);
            return dtKQ;
        }

        public static DataTable GetMDDungDichCD(SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "GetMDDungDichCD ";
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="TinhTrang"></param>
        /// <param name="connName"></param>
        /// <returns></returns>
        public static DataTable getDSMarker(int TinhTrang, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "USP_LayDanhSachMarker ";
            sp += String.Format(" {0}", TinhTrang);
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }

        /// <summary>
        /// Get DS da xac nhan
        /// </summary>
        /// <param name="tungay">tu ngay</param>
        /// <param name="denngay">den ngay</param>
        /// <param name="nLoaiBN">loai benh nhan</param>
        /// <param name="kq">0: chua co kq; 1: da co kq</param>        
        /// <returns></returns>
        public static DataTable SearchDaXacNhan(string tungay, string denngay,
                                                int nLoaiBN, int kq, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsDaNhan ";
            sp += String.Format(" '{0}','{1}',{2},{3}",
                                tungay, denngay, nLoaiBN,kq);
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }

        /// <summary>
        /// Lấy danh sách yêu cầu GPB đã import nhưng chưa được xác nhận tiếp nhận.
        /// Kết quả trả về có cấu trúc tương thích usp_GPB_GetDsDaNhan để bind chung GridView.
        /// </summary>
        public static DataTable SearchChuaXacNhan(string tungay, string denngay,
                                                   int nLoaiBN, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsChuaXacNhan ";
            sp += String.Format(" '{0}','{1}',{2}",
                                tungay, denngay, nLoaiBN);
            dtKQ = Uit.it_SQL.getDataTable(sp, connName);
            return dtKQ;
        }

        public static DataTable SearchDaXacNhanBySoTB(string SoTieuBan, SqlConnection conpk)
        {
            using (SqlCommand command = new SqlCommand("dbo.usp_GPB_GetDsDaNhanBySoTB_V2", conpk))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, -1).Value =
                    (object)(SoTieuBan ?? string.Empty);

                DataTable result = new DataTable();
                adapter.Fill(result);

                if (!result.Columns.Contains("ViTriLayMau"))
                    result.Columns.Add("ViTriLayMau", typeof(string));
                if (!result.Columns.Contains("IDChiDinh"))
                    result.Columns.Add("IDChiDinh", typeof(long));
                if (!result.Columns.Contains("IDChiTietChiDinh"))
                    result.Columns.Add("IDChiTietChiDinh", typeof(long));
                if (!result.Columns.Contains("SoPhieuYeuCau"))
                    result.Columns.Add("SoPhieuYeuCau", typeof(string));
                if (!result.Columns.Contains("MaVaoVien"))
                    result.Columns.Add("MaVaoVien", typeof(string));
                if (!result.Columns.Contains("SlgMau"))
                    result.Columns.Add("SlgMau", typeof(int));

                if (!result.Columns.Contains("MaBacSiChiDinh"))
                    result.Columns.Add("MaBacSiChiDinh", typeof(string));
                if (!result.Columns.Contains("TenBacSiChiDinhNhanMau"))
                    result.Columns.Add("TenBacSiChiDinhNhanMau", typeof(string));
                foreach (DataRow row in result.Rows)
                {
                    string code = result.Columns.Contains("BSiChiDinh") ? Convert.ToString(row["BSiChiDinh"]).Trim()
                        : (result.Columns.Contains("idbscd") ? Convert.ToString(row["idbscd"]).Trim() : string.Empty);
                    if (code.Length == 0 || code == "0")
                        code = result.Columns.Contains("ptvid") ? Convert.ToString(row["ptvid"]).Trim() : string.Empty;
                    row["MaBacSiChiDinh"] = code;
                    row["TenBacSiChiDinhNhanMau"] = string.Empty;
                }

                if (result.Rows.Count > 0)
                {
                    bool closeAfterRead = conpk.State != ConnectionState.Open;
                    try
                    {
                        if (closeAfterRead)
                            conpk.Open();

                        using (SqlCommand thongTinCommand = new SqlCommand(@"
SELECT TOP (1)
       nm.ViTriLayMau,
       nm.IDChiDinh,
       nm.IDChiTietChiDinh,
       nm.SoNhapVien AS MaVaoVien,
       nm.SoPhieuYeuCau,
       nm.SlgMau,
       bs.MaBacSiChiDinh,
       b.TenBacSi AS TenBacSiChiDinhNhanMau
FROM dbo.GPB_NHANMAU AS nm
OUTER APPLY (SELECT COALESCE(
    NULLIF(NULLIF(LTRIM(RTRIM(nm.BSiChiDinh)), N''), N'0'),
    NULLIF(LTRIM(RTRIM(nm.PTVien)), N'')) AS MaBacSiChiDinh) AS bs
LEFT JOIN dbo.utb_DM_BacSi_BV AS b ON b.MaBSi = bs.MaBacSiChiDinh
WHERE nm.SoTieuBan = @SoTieuBan;",
                            conpk))
                        {
                            thongTinCommand.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 50).Value =
                                (object)(SoTieuBan ?? string.Empty);
                            using (SqlDataReader reader = thongTinCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    result.Rows[0]["ViTriLayMau"] = DbValue(reader, "ViTriLayMau", string.Empty);
                                    result.Rows[0]["IDChiDinh"] = DbValue(reader, "IDChiDinh", DBNull.Value);
                                    result.Rows[0]["IDChiTietChiDinh"] = DbValue(reader, "IDChiTietChiDinh", DBNull.Value);
                                    result.Rows[0]["SoPhieuYeuCau"] = DbValue(reader, "SoPhieuYeuCau", string.Empty);
                                    result.Rows[0]["MaVaoVien"] = DbValue(reader, "MaVaoVien", string.Empty);
                                    result.Rows[0]["SlgMau"] = DbValue(reader, "SlgMau", 1);
                                    result.Rows[0]["MaBacSiChiDinh"] = DbValue(reader, "MaBacSiChiDinh", string.Empty);
                                    result.Rows[0]["TenBacSiChiDinhNhanMau"] = DbValue(reader, "TenBacSiChiDinhNhanMau", string.Empty);
                                }
                            }
                        }
                    }
                    catch (SqlException)
                    {
                        // Tương thích với cơ sở dữ liệu cũ trong thời gian chưa cập nhật đủ cột HIS.
                        result.Rows[0]["ViTriLayMau"] = string.Empty;
                    }
                    finally
                    {
                        if (closeAfterRead && conpk.State == ConnectionState.Open)
                            conpk.Close();
                    }
                }
                return result;
            }
        }

        private static object DbValue(IDataRecord reader, string columnName, object defaultValue)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? defaultValue : reader.GetValue(ordinal);
        }
        public static DataTable GetDSPPNhuom(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT [IDPPNhuom]				   \n"
                        + "      ,[TenPPNhuom]				   \n"
                        + "FROM [dbo].[GPB_DM_PPNHUOM]		   \n"
                        + "WHERE [TinhTrang] = 0 \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }



        public static DataTable SearchPhanLoaiDV(string DVuCode, SqlConnection conpk)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_GetByDichVu", conpk))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 100).Value =
                    DVuCode ?? string.Empty;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable SearchPhanLoaiDV(string DVuCode,
            int? idNoiThucHien, int? idKichThuocMau, SqlConnection conpk)
        {
            using (SqlCommand command = new SqlCommand(
                "dbo.usp_GPB_LOAI_Resolve", conpk))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@DVuCode", SqlDbType.VarChar, 100).Value = DVuCode ?? string.Empty;
                command.Parameters.Add("@IDNoiThucHien", SqlDbType.Int).Value =
                    idNoiThucHien.HasValue && idNoiThucHien.Value > 0
                        ? (object)idNoiThucHien.Value
                        : DBNull.Value;
                command.Parameters.Add("@IDKichThuocMau", SqlDbType.Int).Value =
                    idKichThuocMau.HasValue && idKichThuocMau.Value > 0
                        ? (object)idKichThuocMau.Value
                        : DBNull.Value;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable GetGPBPersonnelByRole(bool doctors, SqlConnection connection)
        {
            const string sql = @"SELECT b.IDBS AS IDNhanVien,
              COALESCE(NULLIF(b.MaNhanVien,''),b.IDBS) AS MaNhanVien,
              LTRIM(RTRIM(COALESCE(NULLIF(b.ChucDanh,N'')+N' ',N'')+b.HoTen)) AS HoTen
              FROM dbo.GPB_DM_BACSI b
              JOIN dbo.GPB_DM_PHANLOAINHANVIEN p
                ON p.IDPhanLoaiNhanVien=b.IDPhanLoaiNhanVien
              WHERE b.TinhTrang=0 AND p.TinhTrang=0
                AND ((@Doctor=1 AND p.MaPhanLoai IN ('BACSI','BACSI_TRUONGKHOA'))
                  OR (@Doctor=0 AND p.MaPhanLoai IN ('KYTHUATVIEN','NHANVIEN')))
              ORDER BY b.HoTen";
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Doctor", SqlDbType.Bit).Value = doctors;
                if (connection.State != ConnectionState.Open) connection.Open();
                DataTable result = new DataTable();
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(result);
                return result;
            }
        }

        public static DataTable SearchDSBacSi(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSi ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchDSBacSi_ID(string IDBS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSi_ID ";
            sp += String.Format(" '{0}'", IDBS);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }
        
        public static DataTable SearchDSBacSiCD(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSiCD ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDsBSi_ALLBV(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBSi_ALLBV ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchDSKTV(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsKTV ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable SearchPPMo(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetPPMo ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDSDoiTac(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDSDoiTac ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDSDoiTac_ID(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDoiTac_ID ";
            sp += String.Format(" '{0}'", IDDoiTac);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDsDVuCoGia(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsDVuCoGia ";
            sp += String.Format(" {0}", IDDoiTac);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }


        public static DataTable SearchDonViGuiMau(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_DonViGuiMau ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDsBenhPAP(SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetDsBenhPAP ";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetURLHinh(string MaThamSo, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            const string sql = @"
SELECT TOP (1)
       MaThamSo,
       MoTa,
       GiaTri,
       ChuongTrinh,
       GhiChu,
       BK,
       BK1
FROM dbo.utb_SYS_ThamSo
WHERE MaThamSo = @MaThamSo
ORDER BY CASE WHEN IDDoiTac = 0 THEN 0 ELSE 1 END, IDDoiTac;";
            using (SqlCommand command = new SqlCommand(sql, conpk))
            {
                command.Parameters.Add("@MaThamSo", SqlDbType.VarChar, 50).Value = MaThamSo;
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dtKQ);
                }
            }
            return dtKQ;
        }

        public static DataTable GetSetting(int  MaThamSo, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT                        \n"
                        + "	[MaThamSo]                  \n"
                        + "    ,[MoTa]                   \n"
                        + "    ,[GiaTri]                 \n"
                        + "    ,[ChuongTrinh]            \n"
                        + "    ,[GhiChu]                 \n"
                        + "FROM                          \n"
                        + "	[dbo].[utb_SYS_ThamSo]      \n"
                        + "WHERE                         \n"
                        + "	IDDoiTac =" + MaThamSo + " \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDMDichVu(SqlConnection conpk)
        {
            const string sql = @"
SELECT dv.DVuCode, dv.TenDVu AS TenDVuFull, dv.TenDV_Short AS TenDVu,
       dv.DonGia, dv.IDDDCoDinh, dv.IDLoaiDVu,
       dv.MaNhomDichVu, dv.TenNhomDichVu, dv.DonViTinh, dv.TrangThaiHIS,
       dv.NgayCapNhatHIS, dv.NgayDongBoHIS,
       dv.IDNoiThucHien, dv.IDMarkerMacDinh, dv.IDKichThuocMauMacDinh,
       nth.TenNoiThucHien AS TenNoiThucHienMacDinh,
       dd.TenDungDichCD AS TenDDCoDinhMacDinh,
       kt.TenKichThuocMau AS TenKichThuocMauMacDinh
FROM dbo.GPB_DICHVU dv
LEFT JOIN dbo.GPB_DM_NOITHUCHIEN nth ON nth.IDNoiThucHien = dv.IDNoiThucHien
LEFT JOIN dbo.utb_DM_GPB_DungDichCD dd ON dd.IDDungDichCD = dv.IDDDCoDinh
LEFT JOIN dbo.GPB_DM_KICHTHUOCMAU kt ON kt.IDKichThuocMau = dv.IDKichThuocMauMacDinh
WHERE dv.Xoa = 0;";
            return Uit.it_SQL.getDataTable(sql, conpk);
        }

        public static DataTable GetDMGiaDichVu(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT gia.*, dv.TenDVu , dv.TenDV_Short				\n"                       
                        + "FROM 								\n"
                        + "	dbo.GPB_BANGGIADVU gia			    \n"
                        + "	INNER JOIN dbo.GPB_DICHVU dv	    \n"
                        + "		ON dv.DVuCode = gia.dvucode		\n"
                        + "WHERE 								\n"
                        + "	 gia.ApDung = 1						\n"
                        + "	 and gia.IDDoiTac = " + IDDoiTac + "	\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDMGiaDichVu(int IDDoiTac,string DVuCode, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT gia.*, dv.TenDVu 				\n"
                        + "FROM 								\n"
                        + "	dbo.GPB_BANGGIADVU gia			    \n"
                        + "	INNER JOIN dbo.GPB_DICHVU dv	    \n"
                        + "		ON dv.DVuCode = gia.dvucode		\n"
                        + "WHERE 								\n"
                        + "	 gia.ApDung = 1						\n"
                        + "	 and gia.IDDoiTac = " + IDDoiTac + "	\n"
                        + "	 and gia.DVuCode = '" + DVuCode + "'	\n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetDMDichVu_ByMa(string DVuCode, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "SELECT 								\n"
                        + "	dv.DVuCode,							\n"
                        + "	dv.TenDVu,							\n"
                        + "	dv.DonGia							\n"
                        + "FROM 								\n"
                        + "	dbo.GPB_DICHVU dv			        \n"
                        + "WHERE 								\n"
                        + "	 dv.Xoa =0						    \n"
                        + "	 AND dv.DVuCode = '"+ DVuCode + "'    \n";
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            return dtKQ;
        }

        public static DataTable GetAllLoai(SqlConnection conpk)
        {
            string query = "SELECT IDLoai, TenLoai, GhiChu, MaSo, LengSTB, FormatSTB, TableKetQua FROM dbo.GPB_LOAI where TrangThai =0";

           
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conpk))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }


        public static bool InsertPhanLoaiDVU(PhanLoaiDVUDTO dto, SqlConnection conpk)
        {
            string query = "UPDATE dbo.GPB_DICHVU SET IDLoaiDVu = @IDLoai WHERE DVuCode = @dvucode";

            using (SqlCommand cmd = new SqlCommand(query, conpk))
            {
                cmd.Parameters.AddWithValue("@dvucode", dto.DvuCode);
                cmd.Parameters.AddWithValue("@IDLoai", dto.IDLoai);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool UpdatePhanLoaiDVU(PhanLoaiDVUDTO dto, SqlConnection conpk)
        {
            string query = "UPDATE dbo.GPB_DICHVU SET IDLoaiDVu = @IDLoai WHERE DVuCode = @dvucode";


            using (SqlCommand cmd = new SqlCommand(query, conpk))
            {
                cmd.Parameters.AddWithValue("@dvucode", dto.DvuCode);
                cmd.Parameters.AddWithValue("@IDLoai", dto.IDLoai);
              
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeletePhanLoaiDVU(string dvucode, SqlConnection conpk)
        {
            string query = "UPDATE dbo.GPB_DICHVU SET IDLoaiDVu = NULL WHERE DVuCode = @dvucode";
            
            using (SqlCommand cmd = new SqlCommand(query, conpk))
            {
                cmd.Parameters.AddWithValue("@dvucode", dvucode);
               
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
