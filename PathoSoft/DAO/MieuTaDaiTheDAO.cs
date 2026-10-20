// File: DAO/MieuTaDaiTheDAO.cs
// Version: v2026.10.18.2
// Updated: 2026-10-18
// Changes: Use the V2 specimen reader shared with GPB results; retain existing save/update/delete/report/numbering SQL.

using DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class MieuTaDaiTheDAO
    {
        public static long Save(MieuTaDaiTheDTO dto, SqlConnection con)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_Save", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddCommonParameters(cmd, dto, isUpdate: false);
                SqlParameter blocks = cmd.Parameters.Add("@Blocks", SqlDbType.Structured);
                blocks.TypeName = "dbo.GPB_TECH_MoTaDaiThe_BlockTVP";
                blocks.Value = dto.ToBlockDataTable();
                SqlParameter images = cmd.Parameters.Add("@Images", SqlDbType.Structured);
                images.TypeName = "dbo.GPB_TECH_MoTaDaiThe_HinhAnhTVP";
                images.Value = dto.ToImageDataTable();
                SqlParameter output = cmd.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt);
                output.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                return Convert.ToInt64(output.Value);
            }
        }

        public static void Update(MieuTaDaiTheDTO dto, SqlConnection con)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.MoTaDaiTheID <= 0) throw new ArgumentException("MoTaDaiTheID không hợp lệ khi cập nhật.");
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_Update", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = dto.MoTaDaiTheID;
                AddCommonParameters(cmd, dto, isUpdate: true);
                SqlParameter blocks = cmd.Parameters.Add("@Blocks", SqlDbType.Structured);
                blocks.TypeName = "dbo.GPB_TECH_MoTaDaiThe_BlockTVP";
                blocks.Value = dto.ToBlockDataTable();
                SqlParameter images = cmd.Parameters.Add("@Images", SqlDbType.Structured);
                images.TypeName = "dbo.GPB_TECH_MoTaDaiThe_HinhAnhTVP";
                images.Value = dto.ToImageDataTable();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataSet GetBySoTieuBan(string soTieuBan, SqlConnection con)
        {
            EnsureOpen(con);
            // V2 selects one gross case by the exact specimen number before using a legacy temporary number.
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_GetBySoTieuBan_V2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(soTieuBan);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }


        public static DataTable GetReportDaiThe(string soTieuBan, SqlConnection con)
        {
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_Report", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(soTieuBan);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable("ReportDaiThe");
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static string TaoSoTieuBanTam(string nguoiTao, SqlConnection con)
        {
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_TaoSoTieuBanTam", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50).Value = Db(nguoiTao);
                SqlParameter output = cmd.Parameters.Add("@SoTieuBanTam", SqlDbType.NVarChar, 50);
                output.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                return Convert.ToString(output.Value);
            }
        }


        public static string TaoSoTieuBanMoiTheoSomax(SqlConnection con)
        {
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_TaoSoTieuBanMoiTheoSomax", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter output = cmd.Parameters.Add("@SoTieuBanMoi", SqlDbType.NVarChar, 50);
                output.Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                return Convert.ToString(output.Value);
            }
        }

        public static void CapNhatSoMaxLoai99(string soTieuBan, SqlConnection con)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) return;
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_CapNhatSoMaxLoai99", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(soTieuBan);
                cmd.ExecuteNonQuery();
            }
        }


        public static void DeleteImage(long hinhAnhID, string soTieuBan, string tenFile, SqlConnection con)
        {
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_HinhAnh_Delete", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HinhAnhID", SqlDbType.BigInt).Value = hinhAnhID > 0 ? (object)hinhAnhID : DBNull.Value;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(soTieuBan);
                cmd.Parameters.Add("@TenFile", SqlDbType.NVarChar, 255).Value = Db(tenFile);
                cmd.ExecuteNonQuery();
            }
        }



        public static void DeleteMoTaDaiThe(long moTaDaiTheID, string soTieuBan, SqlConnection con)
        {
            EnsureOpen(con);
            using (SqlCommand cmd = new SqlCommand("dbo.usp_GPB_TECH_MoTaDaiThe_Delete", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MoTaDaiTheID", SqlDbType.BigInt).Value = moTaDaiTheID > 0 ? (object)moTaDaiTheID : DBNull.Value;
                cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(soTieuBan);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddCommonParameters(SqlCommand cmd, MieuTaDaiTheDTO dto, bool isUpdate)
        {
            cmd.Parameters.Add("@SoTieuBan", SqlDbType.NVarChar, 50).Value = Db(dto.SoTieuBan);
            cmd.Parameters.Add("@SoTieuBanTam", SqlDbType.NVarChar, 50).Value = Db(dto.SoTieuBanTam);
            cmd.Parameters.Add("@TrangThaiSoTieuBan", SqlDbType.Int).Value = dto.TrangThaiSoTieuBan;
            cmd.Parameters.Add("@SoHS", SqlDbType.NVarChar, 50).Value = Db(dto.SoHS);
            cmd.Parameters.Add("@SoBN", SqlDbType.NVarChar, 50).Value = Db(dto.SoBN);
            cmd.Parameters.Add("@SoPhieu", SqlDbType.NVarChar, 50).Value = Db(dto.SoPhieu);
            cmd.Parameters.Add("@DVuCode", SqlDbType.NVarChar, 50).Value = Db(dto.DVuCode);
            cmd.Parameters.Add("@TenDichVu", SqlDbType.NVarChar, 500).Value = Db(dto.TenDichVu);
            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 250).Value = Db(dto.HoTen);
            cmd.Parameters.Add("@NamSinh", SqlDbType.NVarChar, 20).Value = Db(dto.NamSinh);
            cmd.Parameters.Add("@Tuoi", SqlDbType.NVarChar, 50).Value = Db(dto.Tuoi);
            cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 20).Value = Db(dto.GioiTinh);
            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 500).Value = Db(dto.DiaChi);
            cmd.Parameters.Add("@ChatBenhPham", SqlDbType.NVarChar).Value = Db(dto.ChatBenhPham);
            cmd.Parameters.Add("@IDNguoiLamDaiThe", SqlDbType.NVarChar, 50).Value = Db(dto.IDNguoiLamDaiThe);
            cmd.Parameters.Add("@TenNguoiLamDaiThe", SqlDbType.NVarChar, 250).Value = Db(dto.TenNguoiLamDaiThe);
            cmd.Parameters.Add("@SlgMau", SqlDbType.Int).Value = dto.SlgMau <= 0 ? 1 : dto.SlgMau;
            cmd.Parameters.Add("@SLgBlock", SqlDbType.Int).Value = dto.SLgBlock <= 0 ? 1 : dto.SLgBlock;
            cmd.Parameters.Add("@IDCassette", SqlDbType.NVarChar, 50).Value = Db(dto.IDCassette);
            cmd.Parameters.Add("@TenCassette", SqlDbType.NVarChar, 250).Value = Db(dto.TenCassette);
            cmd.Parameters.Add("@KichThuocTong", SqlDbType.NVarChar, 250).Value = Db(dto.KichThuocTong);
            cmd.Parameters.Add("@NgayNhanMau", SqlDbType.DateTime).Value = dto.NgayNhanMau.HasValue ? (object)dto.NgayNhanMau.Value : DBNull.Value;
            cmd.Parameters.Add("@NgayMoTa", SqlDbType.DateTime).Value = dto.NgayMoTa.HasValue ? (object)dto.NgayMoTa.Value : DBNull.Value;
            cmd.Parameters.Add("@MoTaTongHop", SqlDbType.NVarChar).Value = Db(dto.MoTaTongHop);
            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar).Value = Db(dto.GhiChu);
            cmd.Parameters.Add("@TrangThaiXuLy", SqlDbType.Int).Value = dto.TrangThaiXuLy;

            if (isUpdate)
            {
                cmd.Parameters.Add("@NguoiSua", SqlDbType.NVarChar, 50).Value = Db(dto.NguoiSua);
                cmd.Parameters.Add("@MaySua", SqlDbType.NVarChar, 250).Value = Db(dto.MaySua);
            }
            else
            {
                cmd.Parameters.Add("@NguoiTao", SqlDbType.NVarChar, 50).Value = Db(dto.NguoiTao);
                cmd.Parameters.Add("@MayTao", SqlDbType.NVarChar, 250).Value = Db(dto.MayTao);
            }
        }

        private static object Db(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static void EnsureOpen(SqlConnection con)
        {
            if (con == null) throw new ArgumentNullException(nameof(con));
            if (con.State != ConnectionState.Open) con.Open();
        }
    }
}
