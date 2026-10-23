// File: DAO/UnsignedResultImageDeleteDAO.cs
// Version: v2026.10.22.3
// Updated: 2026-10-22
// Changes: Owned SQL access, short-lived result guard and managed image/cache deletion.
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using DTO;

namespace DAO
{
    /// <summary>Vòng đời khóa DB bảo vệ trạng thái ký/phát hành trong lúc xóa file.</summary>
    public interface IUnsignedResultImageDeleteScope : IDisposable
    {
        UnsignedResultImageDeleteStateDTO State { get; }
        void Complete();
    }

    /// <summary>Truy cập SQL/file dành riêng cho thao tác xóa mới; không sửa DAO/SP hiện có.</summary>
    public static class UnsignedResultImageDeleteDAO
    {
        /// <summary>Đọc trạng thái khi mở menu bằng kết nối riêng của worker.</summary>
        public static UnsignedResultImageDeleteStateDTO ReadState(UnsignedResultImageDeleteRequestDTO request)
        {
            using (var connection = new SqlConnection(PathoSoftDatabase.GetConnectionString()))
            {
                connection.Open();
                return ReadState(connection, null, request);
            }
        }

        /// <summary>
        /// Kiểm tra lại dưới transaction Serializable. Update cờ ký/phát hành của cùng kết quả
        /// phải chờ khóa hàng/range được nhả sau thao tác file; transaction không ghi dữ liệu DB.
        /// </summary>
        public static IUnsignedResultImageDeleteScope OpenScope(UnsignedResultImageDeleteRequestDTO request)
        { return new DeleteScope(request); }

        /// <summary>Giữ kết nối và transaction trên cùng worker; luôn giải phóng khi lỗi.</summary>
        private sealed class DeleteScope : IUnsignedResultImageDeleteScope
        {
            private SqlConnection connection;
            private SqlTransaction transaction;
            public UnsignedResultImageDeleteStateDTO State { get; private set; }

            /// <summary>Lấy trạng thái có khóa trước khi bất kỳ file nào bị xóa.</summary>
            internal DeleteScope(UnsignedResultImageDeleteRequestDTO request)
            {
                try
                {
                    connection = new SqlConnection(PathoSoftDatabase.GetConnectionString());
                    connection.Open();
                    transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                    State = ReadState(connection, transaction, request);
                }
                catch { Dispose(); throw; }
            }

            /// <summary>Kết thúc transaction chỉ đọc sau khi xử lý file thành công.</summary>
            public void Complete() { transaction.Commit(); }

            /// <summary>Rollback transaction chưa hoàn tất và nhả khóa/kết nối.</summary>
            public void Dispose()
            {
                try { if (transaction != null) transaction.Dispose(); }
                finally { if (connection != null) connection.Dispose(); }
                transaction = null; connection = null;
            }
        }

        /// <summary>
        /// Dùng cùng quy tắc chọn kết quả của ResultDoctorAccess_Get: GPB ưu tiên Lan cao nhất
        /// trong 1/2, FNA Lan=3, PAP theo số tiêu bản. Kiểm tra cả isKySo và isPhatHanh.
        /// </summary>
        private static UnsignedResultImageDeleteStateDTO ReadState(SqlConnection connection,
            SqlTransaction transaction, UnsignedResultImageDeleteRequestDTO request)
        {
            string table, doctorColumn, filter, order;
            switch ((request.ResultType ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "GPB": table = "dbo.GPB_KETQUAGPB"; doctorColumn = "IDBacSiTH"; filter = " AND Lan IN (1,2)"; order = " ORDER BY Lan DESC"; break;
                case "FNA": table = "dbo.GPB_KETQUAGPB"; doctorColumn = "IDBacSiTH"; filter = " AND Lan=3"; order = " ORDER BY Lan DESC"; break;
                case "PAP": table = "dbo.GPB_KQBENHPAP"; doctorColumn = "BSTH"; filter = order = string.Empty; break;
                default: throw new ArgumentException("Loại kết quả không hợp lệ.");
            }
            // Tên bảng/cột chỉ đến từ whitelist; mọi giá trị người dùng đều là parameter.
            string sql = "SELECT TOP (1) ISNULL(isKySo,0), ISNULL(isPhatHanh,0), " +
                "CONVERT(nvarchar(100)," + doctorColumn + "), CONVERT(nvarchar(100),IDBacSiDuyet) FROM " + table +
                (transaction == null ? string.Empty : " WITH (UPDLOCK,HOLDLOCK)") +
                " WHERE SoTieuBan=@Specimen" + filter + order + ";";
            var state = new UnsignedResultImageDeleteStateDTO();
            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@Specimen", SqlDbType.NVarChar, 100).Value = request.Specimen;
                using (var reader = command.ExecuteReader())
                    if (reader.Read())
                    {
                        state.HasResult = true;
                        state.IsSigned = Convert.ToInt32(reader.GetValue(0)) != 0;
                        state.IsPublished = Convert.ToInt32(reader.GetValue(1)) != 0;
                        state.DoctorId = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        state.ReviewerId = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    }
            }
            // Mapping giống NhanVienGPBDAO.GetIDBacSiByLoginName; giữ transaction của thao tác mới.
            const string actorSql = @"SELECT TOP (1) CONVERT(nvarchar(100),b.IDBS)
FROM dbo.GPB_PQ_User AS u
JOIN dbo.GPB_DM_BACSI AS b ON b.IDBS=u.IDBS
WHERE u.LoginName=@LoginName AND u.IsActive=1 AND b.TinhTrang=0;";
            using (var command = new SqlCommand(actorSql, connection, transaction))
            {
                command.Parameters.Add("@LoginName", SqlDbType.NVarChar, 100).Value = request.LoginName;
                state.ActorDoctorId = Convert.ToString(command.ExecuteScalar());
            }
            return state;
        }

        /// <summary>
        /// Xóa cache trước file lưu trữ để reader không phục hồi ảnh sau khi xóa.
        /// Bên gọi phải giữ ImageStorageService.EnterImageWriteScope và scope DB.
        /// </summary>
        public static void DeleteFiles(UnsignedResultImageDeletePathsDTO paths)
        {
            if (paths == null) throw new ArgumentNullException("paths");
            string storage = RequireChildFile(paths.StorageRoot, paths.StorageFile);
            string cache = RequireChildFile(paths.CacheRoot, paths.CacheFile);
            if (!string.Equals(Path.GetFileName(storage), Path.GetFileName(cache), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("File lưu trữ và cache không cùng hình.");
            RequireDirectory(paths.StorageRoot); RequireDirectory(paths.CacheRoot);
            DeleteIfPresent(cache, paths.CacheRoot);
            DeleteIfPresent(storage, paths.StorageRoot);
        }

        /// <summary>Giới hạn đường dẫn trong gốc và chỉ cho phép file JPG vi thể x100/x400.</summary>
        private static string RequireChildFile(string root, string file)
        {
            string prefix = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(file), name = Path.GetFileName(full);
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                name.IndexOfAny("<>:\"/\\|?*".ToCharArray()) >= 0 || name.Length <= 9 ||
                (!name.StartsWith("x100_", StringComparison.OrdinalIgnoreCase) && !name.StartsWith("x400_", StringComparison.OrdinalIgnoreCase)) ||
                !name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Đường dẫn xóa hình không hợp lệ.");
            return full;
        }

        /// <summary>Không dùng File.Exists để che lỗi quyền/UNC, không tạo thư mục khi xóa.</summary>
        private static void RequireDirectory(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.Directory) == 0)
                throw new IOException("Gốc lưu trữ hình không phải thư mục.");
        }

        /// <summary>Thiếu file là đã xóa; thiếu gốc/quyền/kết nối là lỗi cần trả ra.</summary>
        private static void DeleteIfPresent(string file, string root)
        {
            try { File.Delete(file); }
            catch (FileNotFoundException) { RequireDirectory(root); }
            catch (DirectoryNotFoundException) { RequireDirectory(root); }
        }
    }
}
