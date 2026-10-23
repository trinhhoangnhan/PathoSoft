// File: DAO/InsertKQDAO.cs
// Version: v2026.10.18.4
// Updated: 2026-10-18
// Changes: Save GPB/FNA/PAP result masters and the shared receiving note in one transaction.

using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class InsertKQDAO
    {
        private static bool ExecuteResultWithReceivingNote(SqlCommand command,
            string soTieuBan, string note, Action<SqlTransaction> afterSave = null,
            ResultClinicalInfoDTO info = null, string resultType = null, int resultLan = 0)
        {
            // Existing callers that do not supply a note retain their original behavior.
            if (note == null && info == null)
            {
                bool saved = command.ExecuteNonQuery() > 0;
                if (saved && afterSave != null) afterSave(null);
                return saved;
            }
            using (var transaction = command.Connection.BeginTransaction())
            {
                command.Transaction = transaction;
                try
                {
                    if (info != null)
                        ResultClinicalInfoDAO.GuardUnsigned(soTieuBan, resultType, resultLan, command.Connection, transaction);
                    if (command.ExecuteNonQuery() <= 0)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    if (afterSave != null) afterSave(transaction);
                    ResultClinicalInfoDAO.Save(soTieuBan, resultType, resultLan, info, command.Connection, transaction);
                    NhanMauBoSungDAO.SaveGhiChuNoiBo(soTieuBan, note, command.Connection, transaction);
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
            }
        }

        public static Boolean InsertKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }
                using (var cmd = new SqlCommand(
                    "exec usp_GPB_InsertKQ " +
                    "@SoBN,@Lan,@KQDaiThe,@KQViThe,@KetLuan,@UrlHinh1,@IDBacSiTH,@CDate,@SoTBan,@IDKTV,@LoaiKQ,@Host,@UserName,@SoLam,@IDNguoiCat,@NgayCat,@NgayLenLam,@IDPPNhuom,@SoLamHM,@SoMauCat,@GhiChu,@DoiTac,@KQDaiThe_ENG,@KQViThe_ENG,@KetLuan_ENG,@IDBacSiDuyet", conpk))
                {
                    cmd.Parameters.Add(new SqlParameter("@SoBN", SqlDbType.VarChar, 50) { Value = (object)tt.SoBN ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Lan", SqlDbType.Int) { Value = tt.Lan });
                    cmd.Parameters.Add(new SqlParameter("@KQDaiThe", SqlDbType.NVarChar, -1) { Value = (object)tt.KQDaiThe ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KQViThe", SqlDbType.NVarChar, -1) { Value = (object)tt.KQViThe ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KetLuan", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@UrlHinh1", SqlDbType.VarChar, 255) { Value = (object)tt.UrlHinh1 ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@IDBacSiTH", SqlDbType.VarChar, 50) { Value = (object)tt.IDBacSiTH ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@CDate", SqlDbType.DateTime) { Value = tt.CDate });
                    cmd.Parameters.Add(new SqlParameter("@SoTBan", SqlDbType.VarChar, 50) { Value = (object)tt.SoTBan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@IDKTV", SqlDbType.VarChar, 50) { Value = (object)tt.IDKTV ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@LoaiKQ", SqlDbType.Int) { Value = tt.LoaiKQ });
                    cmd.Parameters.Add(new SqlParameter("@Host", SqlDbType.VarChar, 128) { Value = (object)tt.Host ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 128) { Value = (object)tt.UserName ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SoLam", SqlDbType.Int) { Value = tt.SoLam });
                    cmd.Parameters.Add(new SqlParameter("@IDNguoiCat", SqlDbType.VarChar, 50) { Value = (object)tt.IDNguoiCat ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@NgayCat", SqlDbType.DateTime) { Value = tt.NgayCat });
                    cmd.Parameters.Add(new SqlParameter("@NgayLenLam", SqlDbType.DateTime) { Value = tt.NgayLenLam });
                    cmd.Parameters.Add(new SqlParameter("@IDPPNhuom", SqlDbType.VarChar, 50) { Value = (object)tt.IDPPNhuom ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SoLamHM", SqlDbType.Int) { Value = tt.SoLamHM });
                    cmd.Parameters.Add(new SqlParameter("@SoMauCat", SqlDbType.Int) { Value = tt.SoMauCat });
                    cmd.Parameters.Add(new SqlParameter("@GhiChu", SqlDbType.NVarChar, -1) { Value = (object)tt.GhiChu ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@DoiTac", SqlDbType.Int) { Value = tt.DoiTac });
                    cmd.Parameters.Add(new SqlParameter("@KQDaiThe_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KQDaiThe_ENG ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KQViThe_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KQViThe_ENG ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KetLuan_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan_ENG ?? DBNull.Value });

                    cmd.Parameters.Add("@IDBacSiDuyet", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(tt.IDBacSiDuyet) ? (object)DBNull.Value : tt.IDBacSiDuyet;
                    return ExecuteResultWithReceivingNote(cmd, tt.SoTBan, tt.GhiChuNoiBo,
                        info: tt.ClinicalInfo, resultType: tt.Lan == 3 ? "FNA" : "GPB", resultLan: tt.Lan);
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

        public static Boolean InsertKetQuaPAP(TTKetQuaPAPDTO tt, SqlConnection conpk)
        {
            // Use parameterized execution to avoid breaking on single quotes/RTF
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }
                using (var cmd = new SqlCommand("exec usp_GPB_InsertKQPAP @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@IDBacSiDuyet", conpk))
                {
                    cmd.Parameters.Add(new SqlParameter("@p0", SqlDbType.VarChar, 50) { Value = (object)tt.SoBN ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p1", SqlDbType.VarChar, 50) { Value = (object)tt.SoTBan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p2", SqlDbType.VarChar, 50) { Value = (object)tt.SoHS ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p3", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p4", SqlDbType.VarChar, 50) { Value = (object)tt.IDBacSiTH ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p5", SqlDbType.VarChar, 50) { Value = (object)tt.IDKTV ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p6", SqlDbType.Int) { Value = tt.LoaiBenhPham });
                    cmd.Parameters.Add(new SqlParameter("@p7", SqlDbType.VarChar, 128) { Value = (object)tt.Host ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p8", SqlDbType.VarChar, 128) { Value = (object)tt.UserName ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p9", SqlDbType.DateTime) { Value = tt.CDate });
                    cmd.Parameters.Add(new SqlParameter("@p10", SqlDbType.DateTime) { Value = tt.pDate });
                    cmd.Parameters.Add(new SqlParameter("@p11", SqlDbType.NVarChar, -1) { Value = (object)tt.GhiChu ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p12", SqlDbType.Int) { Value = tt.IDDoiTac });
                    cmd.Parameters.Add(new SqlParameter("@p13", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuanRtf ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p14", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan_ENG ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p15", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan_ENGRtf ?? DBNull.Value });
                    cmd.Parameters.Add("@IDBacSiDuyet", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(tt.IDBacSiDuyet) ? (object)DBNull.Value : tt.IDBacSiDuyet;
                    return ExecuteResultWithReceivingNote(cmd, tt.SoTBan, tt.GhiChuNoiBo,
                        transaction => UpdateChatLuongPhet(conpk, transaction, tt.SoTBan, tt.ChatLuongPhet),
                        tt.ClinicalInfo, "PAP", 0);
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

        public static Boolean InsertKetQuaPAP_dtl(string SoTieuBan, int IDBenh, int IDNhom, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_InsertKQPAP_dtl ";
            sp += String.Format("'{0}',{1},{2}",
                               SoTieuBan, IDBenh, IDNhom);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }

        public static Boolean ins_User(string UserID, string MatKhau, string TenUser, int tinhTrang, string ghiChu, SqlConnection conpk)
        {
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }

                const string sql = @"INSERT INTO dbo.GPB_PQ_User
                                    (
                                        LoginName,
                                        UserName,
                                        FullName,
                                        IsActive,
                                        CreatedDate,
                                        CreatedBy,
                                        Passwork
                                    )
                                    VALUES
                                    (
                                        @LoginName,
                                        @UserName,
                                        @FullName,
                                        @IsActive,
                                        GETDATE(),
                                        @CreatedBy,
                                        @Passwork
                                    )";

                using (SqlCommand cmd = new SqlCommand(sql, conpk))
                {
                    cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserID;
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = UserID;
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(TenUser) ? (object)DBNull.Value : TenUser;
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = tinhTrang == 0;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu;
                    cmd.Parameters.Add("@Passwork", SqlDbType.VarChar, 255).Value = (object)MatKhau ?? DBNull.Value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

        // Parameterized version of UpdateKetQua to avoid SQL injection / formatting issues
        public static Boolean UpdateKetQua(TTKetQuaDTO tt, SqlConnection conpk)
        {
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }

                // Order preserved from original concatenation:
                // SoBN, KQDaiThe, KQViThe, KetLuan, UrlHinh2, IDBacSiTH, CDate, SoTBan, Host, UserName,
                // Lan, SoLam, IDNguoiCat, NgayCat, NgayLenLam, IDPPNhuom, IDKTV, SoLamHM, SoMauCat,
                // GhiChu, DoiTac, KQDaiThe_ENG, KQViThe_ENG, KetLuan_ENG
                using (var cmd = new SqlCommand(
                    "exec usp_GPB_UpdateKQ " +
                    "@SoBN,@KQDaiThe,@KQViThe,@KetLuan,@UrlHinh2,@IDBacSiTH,@CDate,@SoTBan," +
                    "@Host,@UserName,@Lan,@SoLam,@IDNguoiCat,@NgayCat,@NgayLenLam,@IDPPNhuom,@IDKTV,@SoLamHM," +
                    "@SoMauCat,@GhiChu,@DoiTac,@KQDaiThe_ENG,@KQViThe_ENG,@KetLuan_ENG,@IDBacSiDuyet", conpk))
                {
                    cmd.Parameters.Add(new SqlParameter("@SoBN", SqlDbType.VarChar, 50) { Value = (object)tt.SoBN ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KQDaiThe", SqlDbType.NVarChar, -1) { Value = (object)tt.KQDaiThe ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KQViThe", SqlDbType.NVarChar, -1) { Value = (object)tt.KQViThe ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KetLuan", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@UrlHinh2", SqlDbType.VarChar, 255) { Value = (object)tt.UrlHinh2 ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@IDBacSiTH", SqlDbType.VarChar, 50) { Value = (object)tt.IDBacSiTH ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@CDate", SqlDbType.DateTime) { Value = tt.CDate });
                    cmd.Parameters.Add(new SqlParameter("@SoTBan", SqlDbType.VarChar, 50) { Value = (object)tt.SoTBan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Host", SqlDbType.VarChar, 128) { Value = (object)tt.Host ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 128) { Value = (object)tt.UserName ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@Lan", SqlDbType.Int) { Value = tt.Lan });
                    cmd.Parameters.Add(new SqlParameter("@SoLam", SqlDbType.Int) { Value = tt.SoLam });
                    cmd.Parameters.Add(new SqlParameter("@IDNguoiCat", SqlDbType.VarChar, 50) { Value = (object)tt.IDNguoiCat ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@NgayCat", SqlDbType.DateTime) { Value = tt.NgayCat });
                    cmd.Parameters.Add(new SqlParameter("@NgayLenLam", SqlDbType.DateTime) { Value = tt.NgayLenLam });
                    cmd.Parameters.Add(new SqlParameter("@IDPPNhuom", SqlDbType.VarChar, 50) { Value = (object)tt.IDPPNhuom ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@IDKTV", SqlDbType.VarChar, 50) { Value = (object)tt.IDKTV ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@SoLamHM", SqlDbType.Int) { Value = tt.SoLamHM });
                    cmd.Parameters.Add(new SqlParameter("@SoMauCat", SqlDbType.Int) { Value = tt.SoMauCat });
                    cmd.Parameters.Add(new SqlParameter("@GhiChu", SqlDbType.NVarChar, -1) { Value = (object)tt.GhiChu ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@DoiTac", SqlDbType.Int) { Value = tt.DoiTac });
                    cmd.Parameters.Add(new SqlParameter("@KQDaiThe_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KQDaiThe_ENG ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KQViThe_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KQViThe_ENG ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@KetLuan_ENG", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan_ENG ?? DBNull.Value });

                    cmd.Parameters.Add("@IDBacSiDuyet", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(tt.IDBacSiDuyet) ? (object)DBNull.Value : tt.IDBacSiDuyet;
                    return ExecuteResultWithReceivingNote(cmd, tt.SoTBan, tt.GhiChuNoiBo,
                        info: tt.ClinicalInfo, resultType: tt.Lan == 3 ? "FNA" : "GPB", resultLan: tt.Lan);
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

        public static Boolean UpdateKetQuaPAP(TTKetQuaPAPDTO tt, SqlConnection conpk)
        {
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }
                using (var cmd = new SqlCommand("exec usp_GPB_UpdateKQPAP @p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@IDBacSiDuyet", conpk))
                {
                    cmd.Parameters.Add(new SqlParameter("@p0", SqlDbType.VarChar, 50) { Value = (object)tt.SoTBan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p1", SqlDbType.NVarChar, -1) { Value = (object)tt.KetLuan ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p2", SqlDbType.VarChar, 50) { Value = (object)tt.IDBacSiTH ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p3", SqlDbType.VarChar, 50) { Value = (object)tt.IDKTV ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p4", SqlDbType.Int) { Value = tt.LoaiBenhPham });
                    cmd.Parameters.Add(new SqlParameter("@p5", SqlDbType.VarChar, 128) { Value = (object)tt.Host ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p6", SqlDbType.VarChar, 128) { Value = (object)tt.UserName ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p7", SqlDbType.DateTime) { Value = tt.pDate });
                    cmd.Parameters.Add(new SqlParameter("@p8", SqlDbType.NVarChar, -1) { Value = (object)tt.GhiChu ?? DBNull.Value });
                    cmd.Parameters.Add(new SqlParameter("@p9", SqlDbType.Int) { Value = tt.IDDoiTac });
                    cmd.Parameters.Add(new SqlParameter("@p10", SqlDbType.NVarChar, 4000) { Value = (object)tt.KetLuanRtf ?? DBNull.Value });
                    cmd.Parameters.Add("@IDBacSiDuyet", SqlDbType.VarChar, 50).Value =
                        string.IsNullOrWhiteSpace(tt.IDBacSiDuyet) ? (object)DBNull.Value : tt.IDBacSiDuyet;
                    return ExecuteResultWithReceivingNote(cmd, tt.SoTBan, tt.GhiChuNoiBo,
                        transaction => UpdateChatLuongPhet(conpk, transaction, tt.SoTBan, tt.ChatLuongPhet),
                        tt.ClinicalInfo, "PAP", 0);
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

        public static Boolean UpdateXacNhan(string SoBN, string stb, int lan, int TTrang, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_UpdateXN ";
            sp += String.Format(" '{0}','{1}',{2},{3}",
                                    SoBN, stb, lan, TTrang);
            ok = Uit.it_SQL.ExecuteNonQuery(sp,  conpk);

            return ok;
        }
        
        // Used only to replace the selected PAP disease details during a result update.
        public static Boolean DeleteKQPAP_dtl(string SoTieuBan, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_GPB_DeleteKQPAP_dtl ";
            sp += String.Format(" '{0}'", SoTieuBan);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);
            return ok;
        }

        public static DataTable GetKetQua(string SoBN, string SoHS, string SoTB, int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ ";
            sp += String.Format(" '{0}','{1}','{2}',{3}", SoBN, SoHS,SoTB,lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(string SoBN, string SoHS, string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQAll ";
            sp += String.Format(" '{0}','{1}','{2}'", SoBN, SoHS, SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(string SoTB, int lan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ_STB ";
            sp += String.Format(" '{0}',{1}", SoTB,lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQua(int lan, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQ_SHS ";
            sp += String.Format(" '{0}',{1}", SoHS, lan);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetKetQuaPAP(string SoBN, string SoHS, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQPAP ";
            sp += String.Format(" '{0}','{1}'", SoBN, SoHS);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            AppendChatLuongPhet(dtKQ, SoBN, conpk);

            return dtKQ;
        }
        
        public static DataTable GetKetQuaPAP_STB(string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQPAP_STB ";
            sp += String.Format(" '{0}'", SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);
            AppendChatLuongPhet(dtKQ, SoTB, conpk);

            return dtKQ;
        }

        private static void UpdateChatLuongPhet(SqlConnection connection,
            SqlTransaction transaction, string soTieuBan, int chatLuongPhet)
        {
            using (SqlCommand checkCommand = new SqlCommand(
                "SELECT COL_LENGTH('dbo.GPB_KQBENHPAP', 'ChatLuongPhet')",
                connection, transaction))
            {
                object columnLength = checkCommand.ExecuteScalar();
                if (columnLength == null || columnLength == DBNull.Value)
                    return;
            }

            using (SqlCommand updateCommand = new SqlCommand(
                "UPDATE dbo.GPB_KQBENHPAP SET ChatLuongPhet = @ChatLuongPhet WHERE SoTieuBan = @SoTieuBan",
                connection, transaction))
            {
                updateCommand.Parameters.Add("@ChatLuongPhet", SqlDbType.TinyInt).Value =
                    chatLuongPhet == 0 ? 0 : 1;
                updateCommand.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 50).Value =
                    (object)soTieuBan ?? string.Empty;
                updateCommand.ExecuteNonQuery();
            }
        }

        private static void AppendChatLuongPhet(DataTable table, string soTieuBan,
            SqlConnection connection)
        {
            if (table == null)
                return;

            if (!table.Columns.Contains("ChatLuongPhet"))
                table.Columns.Add("ChatLuongPhet", typeof(int));

            if (table.Rows.Count == 0)
                return;

            string specimenNumber = table.Columns.Contains("SoTieuBan")
                ? Convert.ToString(table.Rows[0]["SoTieuBan"])
                : soTieuBan;

            bool closeAfterRead = connection.State != ConnectionState.Open;
            try
            {
                if (closeAfterRead)
                    connection.Open();

                using (SqlCommand checkCommand = new SqlCommand(
                    "SELECT COL_LENGTH('dbo.GPB_KQBENHPAP', 'ChatLuongPhet')", connection))
                {
                    object columnLength = checkCommand.ExecuteScalar();
                    if (columnLength == null || columnLength == DBNull.Value)
                        return;
                }

                using (SqlCommand valueCommand = new SqlCommand(
                    "SELECT TOP (1) ChatLuongPhet FROM dbo.GPB_KQBENHPAP WHERE SoTieuBan = @SoTieuBan",
                    connection))
                {
                    valueCommand.Parameters.Add("@SoTieuBan", SqlDbType.VarChar, 50).Value =
                        (object)specimenNumber ?? string.Empty;
                    object value = valueCommand.ExecuteScalar();
                    int normalizedValue = value == null || value == DBNull.Value
                        ? 1
                        : (Convert.ToInt32(value) == 0 ? 0 : 1);

                    foreach (DataRow row in table.Rows)
                        row["ChatLuongPhet"] = normalizedValue;
                }
            }
            catch (SqlException)
            {
                foreach (DataRow row in table.Rows)
                    row["ChatLuongPhet"] = 1;
            }
            finally
            {
                if (closeAfterRead && connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public static DataTable GetKetQuaSTB(string SoTB, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            string sp = "usp_GPB_GetKQbySTB ";
            sp += String.Format(" '{0}'",SoTB);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static DataTable GetMax(int loai, int nam, int thang, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();
            string sp = "usp_GPB_GetSoMax ";
            sp += String.Format(" '{0}','{1}','{2}'", loai, nam, thang);
            dtKQ = Uit.it_SQL.getDataTable(sp, conpk);

            return dtKQ;
        }

        public static Boolean UpdateTraKQ(string SoHS, string SoBN,
                                string DVuCode, string SoTieuBan
                                , string NgayTraKQ, string traibenh, string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_NHANVATPHAM\n" +
                    "SET \t\t\t\t\t\t\t\t\t\n" +
                    "    NgayTraKQ = '" + NgayTraKQ+ "'\t\n" +
                    "    ,DVNhanKQ = '" + traibenh + "'\t\n" +
                    "    ,GhiChuTraKQ = N'" + GhiChu + "'\t\n" +   
                    "WHERE \t\t\t\t\t\t\t\t\t\n" +
                    "\t SoHS\t\t= '" + SoHS + "'\t\t\n" +
                    "\tAND SoBN\t\t= '" + SoBN + "'\t\t\n" +
                    "\tAND DVuCode\t= '" + DVuCode + "'\t\t\n" +
                    "\tAND SoTieuBan\t= '" + SoTieuBan + "'\t\n";
       
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean UpdateGhiChuTraKQ(string SoTieuBan, string SoBN,
                               string GhiChu, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_NHANMAU            \n" +
                    "SET \t\t\t\t\t\t\t\t\t\t            \n" +                   
                    "    GhiChuTraKQ = N'" + GhiChu + "'\t    \n" +
                    "WHERE \t\t\t\t\t\t\t\t\t\t                \n" +                   
                    "\tSoBN\t\t\t    = '" + SoBN + "'\t\t\n" +                    
                    "\tAND SoTieuBan\t= '" + SoTieuBan + "'\t\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean Upd_PhatHanh(string SoTieuBan, int TinhTrang, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "UPDATE dbo.GPB_KETQUAGPB           \n" +
                    "SET \t\t\t\t\t\t\t            \n" +
                    "    isPhatHanh = " + TinhTrang + "\t\n" +
                    "WHERE \t\t\t\t\t\t            \n" +                   
                    "\tSoTieuBan\t= '" + SoTieuBan + "'\t\n";

            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean ins_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok ;

            string sp = "usp_ins_User ";
            sp += String.Format("'{0}','{1}',N'{2}'",
                                UserID, MatKhau, TenUser);
            ok = (bool)Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static DataTable check_User(string UserID, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            const string sql = @"SELECT UserID, LoginName, UserName, FullName, IsActive, CreatedDate, Passwork
                                 FROM dbo.GPB_PQ_User
                                 WHERE LoginName = @LoginName";
            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            {
                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserID;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dtKQ);
                }
            }

            return dtKQ;
        }

        public static DataTable check_User_MK(string UserID, string MatKhau, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            const string sql = @"SELECT UserID, LoginName, UserName, FullName, IsActive
                                 FROM dbo.GPB_PQ_User
                                 WHERE LoginName = @LoginName
                                   AND Passwork = @Passwork
                                   AND IsActive = 1";
            using (SqlCommand cmd = new SqlCommand(sql, conpk))
            {
                cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserID;
                cmd.Parameters.Add("@Passwork", SqlDbType.VarChar, 255).Value = MatKhau;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dtKQ);
                }
            }

            return dtKQ;
        }

        public static Boolean upd_User(string UserID, string MatKhau, string TenUser, SqlConnection conpk)
        {
            bool ok = false;

            string sp = "usp_upd_User ";
            sp += String.Format("'{0}','{1}',N'{2}'",
                                UserID, MatKhau, TenUser);
            ok = Uit.it_SQL.ExecuteNonQuery(sp, conpk);

            return ok;
        }

        public static Boolean upd_User(string UserID, string MatKhau, string TenUser,  int tinhTrang, string ghiChu, SqlConnection conpk)
        {
            bool shouldClose = false;
            try
            {
                if (conpk.State != ConnectionState.Open)
                {
                    conpk.Open();
                    shouldClose = true;
                }

                const string sql = @"UPDATE dbo.GPB_PQ_User
                                     SET Passwork = @Passwork,
                                         FullName = @FullName,
                                         IsActive = @IsActive,
                                         UpdatedDate = GETDATE(),
                                         UpdatedBy = @UpdatedBy
                                     WHERE LoginName = @LoginName";

                using (SqlCommand cmd = new SqlCommand(sql, conpk))
                {
                    cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = UserID;
                    cmd.Parameters.Add("@Passwork", SqlDbType.VarChar, 255).Value = (object)MatKhau ?? DBNull.Value;
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 255).Value = string.IsNullOrWhiteSpace(TenUser) ? (object)DBNull.Value : TenUser;
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = tinhTrang == 0;
                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                if (shouldClose)
                {
                    try { conpk.Close(); } catch { }
                }
            }
        }

    }
}
