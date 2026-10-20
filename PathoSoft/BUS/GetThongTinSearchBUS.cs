using System;
using System.Collections.Generic;
using System.Text;
using DTO;
using DAO;
using System.Data;
using System.Data.SqlClient;
namespace BUS
{
    public class GetThongTinSearchBUS
    {

        public static DataTable GetSetting_SONGAYTRAKQ_LAME(int IDDoiTac, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetSetting_SONGAYTRAKQ_LAME(IDDoiTac, conpk);
        }

        /// <summary>
        /// Lấy dữ liệu theo dõi làm (LAMÊ) trong khoảng thời gian và gán trạng thái trả kết quả cho từng mẫu.
        /// </summary>
        /// <param name="tungay">Ngày bắt đầu (string, format ngày phù hợp SQL)</param>
        /// <param name="denngay">Ngày kết thúc</param>
        /// <param name="connName">SqlConnection đang mở</param>
        /// <returns>DataTable đã bổ sung cột StatusTraKQ (int) và TrangThaiTraKQ (string)</returns>
        /// <remarks>
        /// Các cột đầu vào được kỳ vọng tồn tại (nếu thiếu sẽ bỏ qua logic liên quan):
        /// - bKetQua1:0 = chưa có kết quả;1 = đã có kết quả.
        /// - NgayNhan: ngày nhận mẫu.
        /// - NgayKetQua: ngày có kết quả (có thể NULL khi chưa có KQ).
        /// - SoNgayTraKQ: số ngày quy định phải trả kết quả; nếu NULL hoặc =0 => chưa cấu hình.
        /// Logic xác định StatusTraKQ và TrangThaiTraKQ:
        ///1) Nếu SoNgayTraKQ NULL hoặc =0 => StatusTraKQ = -1, TrangThaiTraKQ = "Chưa setting số ngày trả KQ".
        ///2) Nếu bKetQua1 =0 hoặc NgayKetQua NULL:
        /// - diff = (Hôm nay - NgayNhan).Days
        /// - diff ==0 => StatusTraKQ =0, "Mới nhận - chưa KQ"
        /// -0 < diff < SoNgayTraKQ => StatusTraKQ =1, "Đã nhân - chờ KQ"
        /// - diff == SoNgayTraKQ => StatusTraKQ =7, "Phải trả kết quả trong ngày hôm nay"
        /// - diff > SoNgayTraKQ => StatusTraKQ =9, "Trễ hạn trả kết quả."
        ///3) Nếu bKetQua1 =1 và NgayKetQua có giá trị:
        /// - diffRes = (NgayKetQua - NgayNhan).Days
        /// - diffRes < SoNgayTraKQ => StatusTraKQ =6, "Đã trả kết quả sớm"
        /// - diffRes == SoNgayTraKQ => StatusTraKQ =5, "Đã trả kết quả đúng hạn"
        /// - diffRes > SoNgayTraKQ => StatusTraKQ =8, "Đã trả kết quả trễ hạn"
        /// Giá trị mặc định khi không đủ dữ liệu: StatusTraKQ =0, TrangThaiTraKQ = "Mới nhận - chưa KQ".
        /// </remarks>
        public static DataTable getDataTheoDoiLame(string tungay, string denngay, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();

            dtKQ = DAO.GetThongTinSearchDAO.getDataTheoDoiLame(tungay, denngay, connName);
            if (dtKQ != null)
            {
                // Đảm bảo có2 cột trạng thái nếu chưa tồn tại
                if (!dtKQ.Columns.Contains("StatusTraKQ"))
                    dtKQ.Columns.Add("StatusTraKQ", typeof(int));
                if (!dtKQ.Columns.Contains("TrangThaiTraKQ"))
                    dtKQ.Columns.Add("TrangThaiTraKQ", typeof(string));

                DateTime today = DateTime.Today;

                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    // Giới tính hiển thị
                    if (dtKQ.Columns.Contains("gioi") && dtKQ.Rows[i]["gioi"] != DBNull.Value && (Boolean)dtKQ.Rows[i]["gioi"])
                        dtKQ.Rows[i]["gioitinh"] = "Nam";
                    else
                        dtKQ.Rows[i]["gioitinh"] = "Nữ";

                    // Tuổi
                    if (dtKQ.Columns.Contains("namsinh") && dtKQ.Rows[i]["namsinh"] != DBNull.Value)
                    {
                        int namsinh;
                        if (int.TryParse(dtKQ.Rows[i]["namsinh"].ToString(), out namsinh) && namsinh > 1900 && namsinh <= today.Year)
                            dtKQ.Rows[i]["tuoi"] = today.Year - namsinh;
                    }

                    dtKQ.Rows[i]["tendvu"] = dtKQ.Rows[i]["tendvu"].ToString();

                    // Logic tính trạng thái trả KQ
                    int bKetQua1 = 0;
                    if (dtKQ.Columns.Contains("bKetQua1") && dtKQ.Rows[i]["bKetQua1"] != DBNull.Value)
                        int.TryParse(dtKQ.Rows[i]["bKetQua1"].ToString(), out bKetQua1);

                    DateTime? ngayNhan = null;
                    if (dtKQ.Columns.Contains("NgayNhan") && dtKQ.Rows[i]["NgayNhan"] != DBNull.Value)
                    {
                        DateTime tmp;
                        if (DateTime.TryParse(dtKQ.Rows[i]["NgayNhan"].ToString(), out tmp))
                            ngayNhan = tmp.Date;
                    }

                    DateTime? ngayKetQua = null;
                    if (dtKQ.Columns.Contains("NgayKetQua") && dtKQ.Rows[i]["NgayKetQua"] != DBNull.Value)
                    {
                        DateTime tmp;
                        if (DateTime.TryParse(dtKQ.Rows[i]["NgayKetQua"].ToString(), out tmp))
                            ngayKetQua = tmp.Date;
                    }

                    int soNgayTraKQ = 0;
                    bool coSoNgayTraKQ = dtKQ.Columns.Contains("SoNgayTraKQ") && dtKQ.Rows[i]["SoNgayTraKQ"] != DBNull.Value && int.TryParse(dtKQ.Rows[i]["SoNgayTraKQ"].ToString(), out soNgayTraKQ);

                    // Mặc định
                    int statusTraKQ = 0;
                    string trangThaiTraKQ = "Mới nhận - chưa KQ";

                    // Điều kiện mới: nếu SoNgayTraKQ =0 hoặc NULL (không có / parse không được)
                    if (!coSoNgayTraKQ || soNgayTraKQ == 0)
                    {
                        statusTraKQ = -1;
                        trangThaiTraKQ = "Chưa setting số ngày trả KQ";
                    }
                    else if (ngayNhan.HasValue)
                    {
                        if (bKetQua1 == 0 || !ngayKetQua.HasValue)
                        {
                            int diffDays = (today - ngayNhan.Value).Days;
                            if (diffDays > soNgayTraKQ)
                            {
                                statusTraKQ = 9;
                                trangThaiTraKQ = "Trễ hạn trả kết quả.";
                            }
                            else if (diffDays == soNgayTraKQ)
                            {
                                statusTraKQ = 7;
                                trangThaiTraKQ = "Phải trả kết quả trong ngày hôm nay";
                            }
                            else if (diffDays == 0)
                            {
                                statusTraKQ = 0;
                                trangThaiTraKQ = "Mới nhận - chưa KQ";
                            }
                            else if (diffDays > 0 && diffDays < soNgayTraKQ)
                            {
                                statusTraKQ = 1;
                                trangThaiTraKQ = "Đã nhân - chờ KQ";
                            }
                        }
                        else // bKetQua1 =1 và đã có NgayKetQua
                        {
                            int diffDaysResult = (ngayKetQua.Value - ngayNhan.Value).Days;
                            if (diffDaysResult > soNgayTraKQ)
                            {
                                statusTraKQ = 8;
                                trangThaiTraKQ = "Đã trả kết quả trễ hạn";
                            }
                            else if (diffDaysResult == soNgayTraKQ)
                            {
                                statusTraKQ = 5;
                                trangThaiTraKQ = "Đã trả kết quả đúng hạn";
                            }
                            else if (diffDaysResult < soNgayTraKQ)
                            {
                                statusTraKQ = 6;
                                trangThaiTraKQ = "Đã trả kết quả sớm";
                            }
                        }
                    }

                    dtKQ.Rows[i]["StatusTraKQ"] = statusTraKQ;
                    dtKQ.Rows[i]["TrangThaiTraKQ"] = trangThaiTraKQ;
                }
            }
            return dtKQ;
        }
        public static DataTable GetThongTinSearch(GetThongTinSearchDTO tt, int nLoaiBN, SqlConnection ConnName)
        {
            DataTable dtKQ = new DataTable();
            switch (nLoaiBN)
            {
                //case 1://ngoai tru -- THUNGAN
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchNgoaiTru(tt, ConnName);
                     
                //        break;
                //    }
                //case 2://noi tru -- phkham
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchNoiTru(tt, ConnName);
                       
                //        break;
                //    }
                //case 3://mien giam -- phkham
                //    {
                //        dtKQ = DAO.GetThongTinSearchDAO.SearchChuongTrinh(tt, ConnName, 1);
                //        break;
                //    }
                //case 4://chuong trinh -- phkham
                //    {
                //        dtKQ = DAO.GetThongTinSearchDAO.SearchChuongTrinh(tt, ConnName, 2);
                //        break;
                //    }
                //case 5://KSK -- phkham
                //    {
                //        dtKQ = GetThongTinSearchDAO.SearchKSK(tt, ConnName);
                       
                //        break;
                //    }
            } 
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    dtKQ.Rows[i]["tendvu"] =
                        Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());
                    if (nLoaiBN == 5)//KSK
                    {
                        dtKQ.Rows[i]["tendonvi"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendonvi"].ToString());
                    }
                    else if (nLoaiBN == 2 )//noi tru
                    {
                        dtKQ.Rows[i]["chandoan"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["chandoan"].ToString());
                        dtKQ.Rows[i]["PPMo"] =
                            Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["PPMo"].ToString());
                        dtKQ.Rows[i]["chatbp"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["chatbp"].ToString());
                    }
                    else
                    {
                        dtKQ.Rows[i]["chandoan"] = dtKQ.Rows[i]["chandoan"].ToString();
                        dtKQ.Rows[i]["tendonvi"] = dtKQ.Rows[i]["tendonvi"].ToString();
                        dtKQ.Rows[i]["chatbp"] = dtKQ.Rows[i]["chatbp"].ToString();
                    }

                    //if (dtKQ.Rows[i]["Ngaycdmau"].ToString()== "")//KSK
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = "";
                    //}
                    //else if (dtKQ.Rows[i]["gioCDBP"].ToString() == "")//KSK
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = dtKQ.Rows[i]["Ngaycdmau"].ToString();
                    //}
                    //else
                    //{
                    //    dtKQ.Rows[i]["NgGioCoDinh"] = 
                    //        Convert.ToDateTime(dtKQ.Rows[i]["Ngaycdmau"].ToString()).ToString("yyyy-MM-dd")
                    //        + " "+dtKQ.Rows[i]["gioCDBP"].ToString();
                    //}

                    if ((Boolean)dtKQ.Rows[i]["gioi"])
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nữ";
                    }
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);

                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["Nghe"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["Nghe"].ToString());
                    
                }
            }        
           
            return dtKQ;
        }

        public static DataTable getDSMarker(int TinhTrang, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.getDSMarker(TinhTrang, conpk);
        }
        public static DataTable GetMDDungDichCD(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetMDDungDichCD(conpk);
        }

      
        public static DataTable GetDSDaXacNhan(string tungay, string denngay,
                                                int nLoaiBN, int kq, SqlConnection connName)
        {
            DataTable dtKQ = new DataTable();
                       
            dtKQ = DAO.GetThongTinSearchDAO.SearchDaXacNhan(tungay, denngay,
                                                            nLoaiBN, kq, connName );
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    if ((Boolean)dtKQ.Rows[i]["gioi"])
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioitinh"] = "Nữ";
                    }
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);
                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());

                }
            }
            return dtKQ;
        }

        /// <summary>
        /// Lấy danh sách yêu cầu dịch vụ chưa xác nhận từ GPB_DSYEUCAUDVU.
        /// Cấu trúc DataTable được SP chuẩn hóa giống danh sách đã nhận để UI dùng chung GridView.
        /// </summary>
        public static DataTable GetDSChuaXacNhan(string tungay, string denngay,
                                                  int nLoaiBN, SqlConnection connName)
        {
            DataTable dtKQ = DAO.GetThongTinSearchDAO.SearchChuaXacNhan(
                tungay, denngay, nLoaiBN, connName);

            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    bool gioi = false;
                    if (dtKQ.Columns.Contains("gioi") && dtKQ.Rows[i]["gioi"] != DBNull.Value)
                        gioi = Convert.ToBoolean(dtKQ.Rows[i]["gioi"]);

                    if (dtKQ.Columns.Contains("gioitinh"))
                        dtKQ.Rows[i]["gioitinh"] = gioi ? "Nam" : "Nữ";

                    int namsinh;
                    if (dtKQ.Columns.Contains("namsinh") &&
                        int.TryParse(Convert.ToString(dtKQ.Rows[i]["namsinh"]), out namsinh) &&
                        dtKQ.Columns.Contains("tuoi"))
                    {
                        dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    }

                    if (dtKQ.Columns.Contains("tendvu") && dtKQ.Rows[i]["tendvu"] != DBNull.Value)
                        dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());
                }
            }

            return dtKQ;
        }

        public static DataTable SearchDaXacNhanBySoTB(string SoTieuBan, SqlConnection conpk)
        {
            DataTable dtKQ = new DataTable();

            dtKQ = DAO.GetThongTinSearchDAO.SearchDaXacNhanBySoTB(SoTieuBan, conpk);
            if (dtKQ != null)
            {
                for (int i = 0; i < dtKQ.Rows.Count; i++)
                {
                    if ((Boolean)dtKQ.Rows[i]["GioiTinh"])
                    {
                        dtKQ.Rows[i]["gioi"] = "Nam";
                    }
                    else
                    {
                        dtKQ.Rows[i]["gioi"] = "Nữ";
                    }
                    int namsinh = Convert.ToInt32(dtKQ.Rows[i]["namsinh"]);
                    dtKQ.Rows[i]["tuoi"] = DateTime.Today.Year - namsinh;
                    dtKQ.Rows[i]["tendvu"] = Uit.it_Font.VNIToUnicode(dtKQ.Rows[i]["tendvu"].ToString());
                }
            }
            return dtKQ;
        }

        public static DataTable GetDSPPNhuom( SqlConnection conpk)
        {
            return DAO.GetThongTinSearchDAO.GetDSPPNhuom(conpk);
        }

        public static DataTable SearchPhanLoaiDV(string DVuCode, SqlConnection conpk)
        {
            return DAO.GetThongTinSearchDAO.SearchPhanLoaiDV( DVuCode,conpk);
        }

        public static DataTable SearchPhanLoaiDV(string DVuCode,
            int? idNoiThucHien, int? idKichThuocMau, SqlConnection conpk)
        {
            return DAO.GetThongTinSearchDAO.SearchPhanLoaiDV(
                DVuCode, idNoiThucHien, idKichThuocMau, conpk);
        }
        
        public static DataTable GetGPBPersonnelByRole(bool doctors, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetGPBPersonnelByRole(doctors, conpk);
        }

        public static DataTable SearchDSBacSi(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSBacSi(conpk);
        }

        public static DataTable SearchDSBacSi_ID(string IDBS, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSBacSi_ID(IDBS, conpk);
        }

        public static DataTable SearchDSNguoiCatLoc(SqlConnection conpk)
        {
            DataTable dtrs =  GetThongTinSearchDAO.SearchDSBacSi(conpk);
            DataTable dtktv = GetThongTinSearchDAO.SearchDSKTV(conpk);
            dtrs.Merge(dtktv);
            return dtrs;
        }

        public static DataTable SearchDSBacSiCD(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSBacSiCD(conpk);
        }

        public static DataTable GetDsBSi_ALLBV(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDsBSi_ALLBV(conpk);
        }

        public static DataTable SearchDSKTV(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.SearchDSKTV(conpk);
        }

        public static DataTable GetDSDoiTac(SqlConnection conpk)
        {
            DataTable dt = GetThongTinSearchDAO.GetDSDoiTac(conpk);
           
            return dt;
        }

        public static DataTable GetDSDoiTac_ID(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dt = GetThongTinSearchDAO.GetDSDoiTac_ID(IDDoiTac, conpk);

            return dt;
        }

        public static DataTable GetDsDVuCoGia(int IDDoiTac, SqlConnection conpk)
        {
            DataTable dt = GetThongTinSearchDAO.GetDsDVuCoGia(IDDoiTac, conpk);

            return dt;
        }

        public static DataTable SearchPPMo(SqlConnection conpk)
        {
            DataTable dt = GetThongTinSearchDAO.SearchPPMo(conpk);

            return dt;
        }

        public static DataTable SearchDonViGuiMau(SqlConnection conpk)
        {           
            return GetThongTinSearchDAO.SearchDonViGuiMau(conpk);
        }

       

        public static DataTable GetDsBenhPAP(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDsBenhPAP(conpk);
        }

        public static DataTable GetURLHinh(string MaThamSo, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetURLHinh( MaThamSo ,conpk);
        }

        public static DataTable GetSetting(int MaThamSo, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetSetting(MaThamSo, conpk);
        }

        public static DataTable GetDMDichVu( SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMDichVu(conpk);
        }

        public static DataTable GetDMGiaDichVu(int IDDoiTac, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMGiaDichVu(IDDoiTac, conpk);
        }

        public static DataTable GetDMGiaDichVu(int IDDoiTac,string DVuCode, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMGiaDichVu(IDDoiTac, DVuCode, conpk);
        }


        public static DataTable GetDMDichVu_ByMa(string DVuCode, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetDMDichVu_ByMa( DVuCode, conpk);
        }

        public static DataTable GetAllLoai(SqlConnection conpk)
        {
            return GetThongTinSearchDAO.GetAllLoai(conpk);
        }

        public static bool InsertPhanLoaiDV(PhanLoaiDVUDTO dto, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.InsertPhanLoaiDVU(dto, conpk);
        }

        public static bool UpdatePhanLoaiDV(PhanLoaiDVUDTO dto, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.UpdatePhanLoaiDVU(dto, conpk);
        }

        public static bool DeletePhanLoaiDV(string dvucode, SqlConnection conpk)
        {
            return GetThongTinSearchDAO.DeletePhanLoaiDVU(dvucode, conpk);
        }
    }
}
