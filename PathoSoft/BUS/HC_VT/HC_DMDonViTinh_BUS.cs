
using System;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace BUS
{  
    // Class xử lý logic nghiệp vụ cho danh mục đơn vị tính
    public class HC_DanhMucDonViTinh_BUS
    {
        private HC_DanhMucDonViTinh_DAO dao = new HC_DanhMucDonViTinh_DAO();

        /// <summary>
        /// Lấy danh sách đơn vị tính theo cấp và trạng thái.
        /// </summary>
        /// <param name="conpk">Kết nối SQL</param>
        /// <param name="capDonViTinh">Cấp đơn vị tính (1: Cấp 1, 2: Cấp nhỏ nhất, NULL: lấy tất cả)</param>
        /// <param name="trangThai">Trạng thái (0: Đang sử dụng, 1: Ngừng sử dụng, NULL: lấy tất cả)</param>
        /// <returns>DataTable chứa danh sách đơn vị tính</returns>
        public DataTable HC_GetDMDonViTinhByCapAndTrangThai_BUS(SqlConnection conpk, int? capDonViTinh, int? trangThai)
        {
            try
            {
                // Kiểm tra logic nghiệp vụ
                if (capDonViTinh.HasValue && capDonViTinh != 1 && capDonViTinh != 2)
                    throw new Exception("Cấp đơn vị tính chỉ được là 1 hoặc 2.");
                if (trangThai.HasValue && trangThai != 0 && trangThai != 1)
                    throw new Exception("Trạng thái chỉ được là 0 (Đang sử dụng) hoặc 1 (Ngừng sử dụng).");

                return dao.HC_GetDanhMucDonViTinhByCapAndTrangThai_DAO(conpk, capDonViTinh, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đơn vị tính theo cấp và trạng thái: " + ex.Message);
            }
        }

        // Lấy danh sách đơn vị tính
        public DataTable HC_GetDMDonViTinh_BUS(SqlConnection conpk, int? trangThai)
        {
            return dao.HC_GetDanhMucDonViTinh_DAO(conpk, trangThai);
        }

        // Thêm đơn vị tính
        public void HC_InsDMDonViTinh_BUS(SqlConnection conpk, HC_DanhMucDonViTinh_DTO dvt)
        {
            // Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(dvt.TenDonViTinh))
                throw new Exception("Tên đơn vị tính không được để trống.");
            if (dvt.CapDonViTinh != 1 && dvt.CapDonViTinh != 2)
                throw new Exception("Cấp đơn vị tính phải là 1 hoặc 2.");

            dao.HC_InsDMDonViTinh_DAO(conpk, dvt);
        }

        // Sửa đơn vị tính
        public void HC_UpdDMDonViTinh_BUS(SqlConnection conpk, HC_DanhMucDonViTinh_DTO dvt)
        {
            // Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(dvt.TenDonViTinh))
                throw new Exception("Tên đơn vị tính không được để trống.");
            if (dvt.CapDonViTinh != 1 && dvt.CapDonViTinh != 2)
                throw new Exception("Cấp đơn vị tính phải là 1 hoặc 2.");

            dao.HC_UpdDMDonViTinh_DAO(conpk, dvt);
        }

        // Xóa đơn vị tính
        public void HC_DelDMDonViTinh_BUS(SqlConnection conpk, string maDonViTinh)
        {
            dao.HC_DelDMDonViTinh_DAO(conpk, maDonViTinh);
        }

        // Tạo mã đơn vị tính tự động (DVT-xxxx)
        public string HC_GenerateMaDonViTinh_BUS(SqlConnection conpk)
        {
            string prefix = "DVT-";
            int maxNumber = 0;
            DataTable dt = dao.HC_GetDanhMucDonViTinh_DAO(conpk, null);
            foreach (DataRow row in dt.Rows)
            {
                string maDonViTinh = row["MaDonViTinh"].ToString();
                if (maDonViTinh.StartsWith(prefix))
                {
                    string numberPart = maDonViTinh.Substring(prefix.Length);
                    int number;
                    if (int.TryParse(numberPart, out number))
                    {
                        if (number > maxNumber) maxNumber = number;
                    }
                }
            }
            return prefix + (maxNumber + 1).ToString("D4");
        }
    }
}