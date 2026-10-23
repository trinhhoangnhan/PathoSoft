// File: PathoSoft/01.0.TiepNhan/frmTiepNhan.cs
// Version: v2026.10.18.9
// Updated: 2026-10-18
// Changes: Split existing result cases into unsigned and signed lists after metadata loading; preserve receiving action and signed-record locks.

using BUS;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb; // Added for reading MDB files
using System.Globalization; // For diacritics normalization

namespace PathoSoft
{
    public partial class frmTiepNhan : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private const int DefaultDoiTacId = 100;
        private const string DefaultPPMo = "";
        private const int DefaultNhanVienSaleId = 0;
        private const int DefaultTyLeChietKhau = 0;
        private const int DefaultMoTangId = 0;
        private DataTable _dichVuConV2;
        private bool _dangGanDichVuConV2;
        private int _savedChildV2;
        private int _legacyNoiV2;
        private int _legacyKichThuocV2;
        private bool _dangApDungDanhMucMacDinh;
        private bool _dangTaiDanhSach;

        // track previous selected service code
        private string _previousDvCode = string.Empty;
        public frmTiepNhan()
        {
            InitializeComponent();
            initControl(this);
        }

        public frmTiepNhan(int sel)
        {
            InitializeComponent();
            initControl(this);
            select = sel;
        }
        private int select;
        private static string strPathHinh = "";
        private bool firtLoad = true;//flag danh dau lau dau tien load len
        private int[] dataRes = new int[3];
        int maxSoXanh;
        public static string _strConnectPK;
        SqlConnection conpk;

        // ID yêu cầu nguồn từ GPB_DSYEUCAUDVU khi đang chọn trạng thái "Chưa xác nhận".
        private int _selectedYeuCauId = 0;

        // Khóa duy nhất của chỉ định HIS đang chọn. Giá trị này được lưu cùng hồ sơ GPB
        // để xác nhận/phát hành có thể cập nhật đúng bản ghi bên HIS.
        private long _selectedHISChiDinhId = 0;
        private long _selectedHISOrderId = 0;
        private string _selectedCodeBenhPham = string.Empty;
        private int _selectedLoaiDichVuId = 0;
        private bool _dangGanDichVu;
        private string _selectedSoNhapVien = string.Empty;
        private int _selectedLoaiBenhNhan = 1;
        private string _selectedBacSiChiDinh = string.Empty;
        private DateTime? _selectedNgayChiDinh;

        public void getConnectStringPK()
        {
            string _sConnection = DTO.PathoSoftDatabase.GetConnectionString();
            _strConnectPK = _sConnection;
        }

        public void CnPKham()
        {
            if (conpk == null || conpk.State == ConnectionState.Closed)
            {
                getConnectStringPK();
                conpk = new SqlConnection();
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        public void getPathStrHinh()
        {
            string _sConnection = Uit.it_Conn.getConnectString("pathStrHinh");
            strPathHinh = _sConnection;
        }

        /// <summary>
        /// Chỉ giữ giá trị đã tích ở trạng thái Chưa xác nhận (0).
        /// Đã nhận (1) / Đã có kết quả (2) luôn nạp dữ liệu theo hồ sơ đang chọn.
        /// </summary>
        private bool CanLoadReceivingField(Control field)
        {
            if (GetTrangThaiGetData() != 0) return true;
            if (field == comBSCD) return !chkGiuNguoiLayMau.Checked;
            if (field == txtViTriLayMau) return !chkGiuViTriLayMau.Checked;
            if (field == comNguoiNhan) return !chkGiuNguoiNhanMau.Checked;
            if (field == chkOngPhong) return !chkGiuOngPhong.Checked;
            if (field == txtNguoiGuiMau) return !chkGiuNguoiGuiMau.Checked;
            if (field == comDDCoDinh) return !chkGiuDDCoDinh.Checked;
            if (field == comHoaChatNhuom) return !chkGiuHoaChatNhuom.Checked;
            return true;
        }

        private string _ongPhongRaw = string.Empty;
        private bool _ongPhongLoadedChecked;

        private void LoadGhiChuNoiBoNhanMau(string soTieuBan)
        {
            memoGhiChuNoiBo.Text = string.Empty;
            txtNguoiLayMau.Text = string.Empty;
            memoGhiChuNoiBo.Properties.ReadOnly = GetTrangThaiGetData() != 0;
            txtNguoiLayMau.Properties.ReadOnly = GetTrangThaiGetData() != 0;
            if (GetTrangThaiGetData() != 0 && !string.IsNullOrWhiteSpace(soTieuBan))
            {
                var info = NhanMauBoSungBUS.Get(soTieuBan);
                memoGhiChuNoiBo.Text = info.GhiChuNoiBo;
                txtNguoiLayMau.Text = info.NguoiLayMau;
            }
        }

        private void SetOngPhong(string value)
        {
            _ongPhongRaw = value ?? string.Empty;
            string normalized = _ongPhongRaw.Trim().ToLowerInvariant();
            _ongPhongLoadedChecked = normalized.Length > 0 && normalized != "0" &&
                normalized != "false" && normalized != "không" && normalized != "khong" &&
                normalized != "no" && normalized != "off";
            chkOngPhong.Checked = _ongPhongLoadedChecked;
        }

        private string GetOngPhongValue()
        {
            // Retain legacy descriptive values when the checkbox has not been changed.
            return chkOngPhong.Checked == _ongPhongLoadedChecked
                ? _ongPhongRaw : (chkOngPhong.Checked ? "1" : "0");
        }

        private void initControl(Control ctrl)
        {
            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl == chkOngPhong && CanLoadReceivingField(ctrl))
            {
                SetOngPhong(string.Empty);
            }
            else if (ctrl.Tag == "text" && CanLoadReceivingField(ctrl))
            {
                ctrl.Text = "";

            }

            // Xử lý các điều kiểm một cách đệ quy.
            // Điều này cần thiết khi có một điều kiểm chứa nhiều 
            // điều kiểm khác (ví dụ, khi bạn sử dụng Panel, 
            // GroupBox, hoặc điều kiểm container nào khác).
            foreach (Control ctrlChild in ctrl.Controls)
            {
                initControl(ctrlChild);
            }
        }

        /// <summary>
        /// Lấy danh sách theo trạng thái radio:
        /// 0 = Chưa xác nhận (GPB_DSYEUCAUDVU.TrangThai = 0)
        /// 1 = Đã nhận, chưa có KQ (GPB_NHANMAU.bKetQua1 = 0)
        /// 2 = Đã có KQ, chưa ký (bKetQua1 = 1, DaKySo = false)
        /// 3 = Đã ký (bKetQua1 = 1, DaKySo = true)
        /// </summary>
        private DataTable getDSBenhNhan(int nLoaiBN, int trangThai)
        {
            GetThongTinSearchDTO tt = new GetThongTinSearchDTO();
            tt.STuNgay = DateTime.Parse(datTuNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDenNgay = DateTime.Parse(datDenNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDichVu = string.Empty;
            tt.BTinhTrang = trangThai;

            switch (trangThai)
            {
                case 0:
                    using (SqlConnection conHis = HISDatabase.OpenConnection())
                    {
                        return HISIntegrationBUS.GetDanhSachChiDinh(
                            DateTime.Parse(datTuNgay.EditValue.ToString()),
                            DateTime.Parse(datDenNgay.EditValue.ToString()),
                            conHis,
                            conpk);
                    }

                case 2:
                case 3:
                    // Both modes use the existing result list; split by DaKySo after enrichment.
                    return GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay, nLoaiBN, 1, conpk);

                case 1:
                default:
                    return GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay, nLoaiBN, 0, conpk);
            }
        }

        // Cùng schema cho danh sách HIS chưa nhận và danh sách GPB đã nhận.
        private DataTable EnrichPatientList(DataTable table)
        {
            if (table == null) return null;
            foreach (string column in new[] { "SoPhieuYeuCau", "MaBenhNhan", "KetLuanKetQua", "BacSiDuyetKetQua" })
                if (!table.Columns.Contains(column)) table.Columns.Add(column, typeof(string));
            foreach (string column in new[] { "DaKySo", "DaCoKetLuan" })
                if (!table.Columns.Contains(column)) table.Columns.Add(column, typeof(bool));

            var flags = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            // Unreceived HIS orders have no GPB result metadata.
            if (GetTrangThaiGetData() != 0)
                foreach (DataRow state in NhanMauBoSungBUS.GetDanhSach(
                    datTuNgay.DateTime.Date, datDenNgay.DateTime.Date.AddDays(1)).Rows)
                    flags[Convert.ToString(state["SoTieuBan"])] = state;
            foreach (DataRow row in table.Rows)
            {
                string patient = Convert.ToString(row["MaBenhNhan"]);
                if (string.IsNullOrWhiteSpace(patient))
                    patient = table.Columns.Contains("sohs") ? Convert.ToString(row["sohs"]) : string.Empty;
                row["MaBenhNhan"] = patient;
                DataRow state;
                string specimen = table.Columns.Contains("SoTieuBan") ? Convert.ToString(row["SoTieuBan"]) : string.Empty;
                if (flags.TryGetValue(specimen, out state))
                {
                    row["SoPhieuYeuCau"] = Convert.ToString(state["SoPhieuYeuCau"]);
                    row["DaKySo"] = Convert.ToBoolean(state["DaKySo"]);
                    row["DaCoKetLuan"] = Convert.ToBoolean(state["DaCoKetLuan"]);
                    row["KetLuanKetQua"] = Convert.ToString(state["KetLuanKetQua"]);
                    row["BacSiDuyetKetQua"] = Convert.ToString(state["BacSiDuyetKetQua"]);
                }
                else
                {
                    row["DaKySo"] = false;
                    row["DaCoKetLuan"] = false;
                    row["KetLuanKetQua"] = string.Empty;
                    row["BacSiDuyetKetQua"] = string.Empty;
                }
            }
            int trangThai = GetTrangThaiGetData();
            if (trangThai == 2 || trangThai == 3)
            {
                // Filter only after the existing metadata SP has supplied the signed flag.
                // A fresh table retains the schema even when this status has no matching rows.
                using (DataView view = new DataView(table))
                {
                    view.RowFilter = trangThai == 3 ? "DaKySo = true" : "DaKySo = false";
                    return view.ToTable();
                }
            }
            return table;
        }

        private int GetTrangThaiGetData()
        {
            if (radTrangThaiGetData == null || radTrangThaiGetData.EditValue == null)
                return 0;

            return Uit.it_Parse.ToInteger(radTrangThaiGetData.EditValue);
        }

        private void LoadDanhSachTheoTrangThai()
        {
            CnPKham();
            const int loaiBenh = 1;
            int trangThai = GetTrangThaiGetData();
            colKetLuanKetQua.Visible = trangThai == 2 || trangThai == 3;
            colBacSiDuyetKetQua.Visible = trangThai == 2 || trangThai == 3;
            memoGhiChuNoiBo.Text = string.Empty;
            txtNguoiLayMau.Text = string.Empty;
            memoGhiChuNoiBo.Properties.ReadOnly = trangThai != 0;
            txtNguoiLayMau.Properties.ReadOnly = trangThai != 0;

            SetSelectedMarkersByIDString("2");
            _selectedYeuCauId = 0;
            _selectedHISChiDinhId = 0;
            _selectedHISOrderId = 0;
            _selectedCodeBenhPham = string.Empty;
            _selectedLoaiDichVuId = 0;
            _selectedSoNhapVien = string.Empty;
            _selectedLoaiBenhNhan = 1;
            _selectedBacSiChiDinh = string.Empty;
            _selectedNgayChiDinh = null;
            txtIDChiDinh.Text = string.Empty;
            txtIDChiTietChiDinh.Text = string.Empty;
            txtMaVaoVien.Text = string.Empty;
            txtSoPhieuYeuCau.Text = string.Empty;
            txtSoHS.Text = string.Empty;

            // Reset before binding; the selected row below determines the final button state.
            btnXacNhan.Enabled = false;
            btnUpdInf_BN.Enabled = false;
            btnHuyXacNhan.Enabled = false;
            txtSoTieuBan.Text = string.Empty;
            _dangTaiDanhSach = true;
            try
            {
                gridMain.DataSource = EnrichPatientList(getDSBenhNhan(loaiBenh, trangThai));
            }
            catch (Exception ex)
            {
                gridMain.DataSource = null;
                string nguon = trangThai == 0 ? "HIS" : "GPB";
                XtraMessageBox.Show(
                    "Không tải được danh sách từ " + nguon + ".\r\n\r\n" + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangTaiDanhSach = false;
            }

            if (trangThai != 0)
                gridMain_Click(gridMain, EventArgs.Empty);
        }

        DataRow drForcus;
        public TTXacNhanDTO setDataXacNhan()
        {
            TTXacNhanDTO xn = new TTXacNhanDTO();

            xn.IDChiTietChiDinh = _selectedHISChiDinhId > 0
                ? (long?)_selectedHISChiDinhId
                : null;
            xn.IDChiDinh = _selectedHISOrderId > 0 ? (long?)_selectedHISOrderId : null;
            xn.CodeBenhPham = _selectedCodeBenhPham;
            xn.SoPhieuYeuCau = txtSoPhieuYeuCau.Text.Trim();

            xn.SoHS = txtSoHS.Text;
            xn.SoBN =  "" ;
            xn.SoNV = _selectedSoNhapVien;
            xn.LoaiBN = _selectedLoaiBenhNhan.ToString();//1: ngoai tru; 2: noi tru; 3: mien giam; 4: chuong trinh; 5: ksk
            xn.HoTen =  txtHoTen.Text ;
            xn.NamSinh =  txtNS.Text;
            xn.Tuoi = txtTuoi.Text;
            xn.Gioi =  radGioiTinh.EditValue.ToString();
            xn.Nghe =  "-" ;
            xn.Diachi =  txtdiachi.Text ;

            xn.Slg =  txtSlgMau.Text;
            xn.NgayDongTien = Uit.it_Parse.ToDateTime(datNgayLayMau.EditValue).ToString("yyyy-MM-dd")  ;
            string date =  Uit.it_Parse.ToDateTime(datNgayLayMau.EditValue).ToString("yyyy-MM-dd") ;
            xn.NgayLayMau = Uit.it_Parse.ToDateTime(datNgayLayMau.EditValue).ToString("yyyy-MM-dd HH:mm:ss");
            date =  Uit.it_Parse.ToDateTime(datNgayNhanMau.EditValue).ToString("yyyy-MM-dd") ;
            xn.NgayNhan = Uit.it_Parse.ToDateTime(datNgayNhanMau.EditValue).ToString("yyyy-MM-dd HH:mm:ss");

            xn.ChuanDoan =  txtChuanDoan.Text ;

            xn.ChatBP = string.Empty;
            xn.ViTriLayMau = txtViTriLayMau.Text;
            xn.SlgLo = Uit.it_Parse.ToInteger(txtSlgLo.Text);
            xn.IDMoTang = DefaultMoTangId;
            xn.TenDViChiDinh =  comDVChiDinh.Text ;
            xn.DViChiDinh = comDVChiDinh.EditValue == null ? string.Empty : comDVChiDinh.EditValue.ToString();

            // Cùng mã bác sĩ đang chọn được ghi vào cả PTVien và BSiChiDinh.
            xn.PTVien = Convert.ToString(comBSCD.EditValue).Trim();
            xn.IDBacSiCD = xn.PTVien;

            xn.IDDViGuiMau = comDVGuiMau.EditValue == null ? string.Empty : comDVGuiMau.EditValue.ToString();

            // Use numeric DonGia instead of formatted label text
            int donGiaValue = GetDonGiaValue();
            xn.ThanhTien = donGiaValue;// *Uit.it_Parse.ToInteger(txtSlgMau.Text);

            xn.SoTieuBan =  txtSoTieuBan.Text ;
            xn.DVuCode = comDichVu.EditValue == null ? string.Empty : comDichVu.EditValue.ToString();// hensu.DVcode;
            xn.IDDviTHien =  hensu.DVThucHien ;
            xn.DienThoai =  txtSoDT.Text ;
            xn.NgayGioCDMau =  txtNgayGioCoDinh.Text ;
            xn.Para =  txtPara.Text ;

            if (txtSlgMau.Text != "")
            {
                xn.SlgMau = Uit.it_Parse.ToInteger(txtSlgMau.Text);
            }
            else
            {
                xn.SlgMau = 1;
            }

            if (comDDCoDinh.EditValue != null && comDDCoDinh.EditValue.ToString() != "")
            {
                xn.DDCoDinhMau = Uit.it_Parse.ToString(comDDCoDinh.EditValue);
            }
            else
            {
                xn.DDCoDinhMau = "0";
            }
            xn.PPMo = DefaultPPMo;
            xn.Slg = "1";
            xn.Lanmo = "1";
            xn.Nghe = "-";
            xn.NgayChiDinh = _selectedNgayChiDinh.HasValue
                ? _selectedNgayChiDinh.Value.ToString("yyyy-MM-dd HH:mm:ss")
                : "NULL";

            xn.DoiTuong = 1;//9: miễn phí,1: thu phí
            xn.DonGia = donGiaValue;
            xn.ThanhTien = donGiaValue;
            xn.IDDoiTac = DefaultDoiTacId;

            string ExecutablePath = Application.ExecutablePath.ToString();
            FileInfo oFileInfo = new FileInfo(ExecutablePath);
            xn.Ver = "Ver: " + oFileInfo.LastWriteTime.ToString("dd/MM/yyy HH:mm");
            xn.IDNhanVienSale = DefaultNhanVienSaleId;
            xn.TyleCK = DefaultTyLeChietKhau;
            xn.DienGiaiPPMo = string.Empty;
            xn.ListMarker = GetSelectedMarkerIDs();
            xn.IDDichVuConV2 = Uit.it_Parse.ToInteger(comDichVuConV2.EditValue);
            DataRow child = SelectedDichVuConV2();
            xn.MaDichVuConV2 = child == null ? string.Empty : Convert.ToString(child["MaDichVuCon"]);
            xn.IDLoaiDichVuV2 = child == null ? 0 : Uit.it_Parse.ToInteger(child["IDLoaiV2"]);
            // Preserve historic values without using them for V2 numbering.
            xn.IDNoiThucHien = _legacyNoiV2;
            xn.IDKichThuocMau = _legacyKichThuocV2;
            xn.NguoiNhan = Uit.it_Parse.ToString(comNguoiNhan.EditValue);
            xn.NguoiGuiMau = txtNguoiGuiMau.Text.Trim();
            xn.OngPhong = GetOngPhongValue();
            xn.GhiChuNoiBo = memoGhiChuNoiBo.Text;
            xn.NguoiLayMau = txtNguoiLayMau.Text;
            return xn;
        }

        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        public void TaoSo()
        {
            int nam = int.Parse(Right(DateTime.Today.Year.ToString(), 2));
            int thang = DateTime.Today.Month;
            string sox = "";
            DataTable dtMax = TTXacNhanBUS.GetMax(hensu.SoXanh, nam, thang, conpk);
            if (dtMax != null)
            {
                if (dtMax.Rows.Count > 0)
                {
                    maxSoXanh = int.Parse(dtMax.Rows[0]["SoMax"].ToString()) + 1;
                    sox = dtMax.Rows[0]["Thang"].ToString()
                    + "." + maxSoXanh.ToString("0000");
                }
                else
                {
                    maxSoXanh = 1;
                    sox = thang.ToString("00") + "." + maxSoXanh.ToString("0000");
                }
            }

        }

        /// <summary>
        /// frmMain_Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_Load(object sender, EventArgs e)
        {
            CnPKham();

            //set ngay thang nam
            datTuNgay.DateTime = DateTime.Now.Date;
            datDenNgay.DateTime = DateTime.Now.Date;
            radGioiTinh.EditValue = 0;
            radTrangThaiGetData.EditValue = 0; // Chưa xác nhận
            //DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            //comDVChiDinh.Properties.DataSource = dtDV;
            //comDVGuiMau.Properties.DataSource = dtDV;

            comDDCoDinh.Properties.DataSource = GetThongTinSearchBUS.GetMDDungDichCD(conpk);

            comBSCD.Properties.DataSource = GetThongTinSearchBUS.GetDsBSi_ALLBV(conpk);
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = DefaultDoiTacId;
            comDSDoiTac.Properties.ReadOnly = true;
            comDSDoiTac.TabStop = false;

            NapDanhSachDichVu(0);

            LoadDanhMucTiepNhan();

            datNgayLayMau.DateTime = DateTime.Now;
            datNgayNhanMau.DateTime = DateTime.Now;                

            LoadDanhSachMarker();
            SetSelectedMarkersByIDString("2");
            firtLoad = false;
            LoadDanhSachTheoTrangThai();
        }

        private void LoadDanhMucTiepNhan()
        {
            comNguoiNhan.Properties.DataSource = DanhMucTiepNhanBUS.GetNhanVienNhanMau(conpk);
            comNguoiNhan.Properties.ValueMember = "MaNhanVien";
            comNguoiNhan.Properties.DisplayMember = "HoTen";
            comDichVuConV2.Properties.PopupFilterMode = PopupFilterMode.Contains;
           
            txtSoTieuBan.Properties.ReadOnly = true;
            SetDefaultNguoiNhan();
        }

        private void SetDefaultNguoiNhan()
        {
            if (!CanLoadReceivingField(comNguoiNhan)) return;
            DataTable table = comNguoiNhan.Properties.DataSource as DataTable;
            if (table == null || !table.Columns.Contains("MaNhanVien"))
                return;

            string[] maCanTim =
            {
                DTO.UserDTO.LoginName ?? string.Empty,
                DTO.UserDTO.Id ?? string.Empty
            };

            foreach (string ma in maCanTim)
            {
                if (string.IsNullOrWhiteSpace(ma))
                    continue;

                DataRow row = table.AsEnumerable().FirstOrDefault(r =>
                    string.Equals(Convert.ToString(r["MaNhanVien"]).Trim(),
                        ma.Trim(), StringComparison.OrdinalIgnoreCase));
                if (row != null)
                {
                    comNguoiNhan.EditValue = Convert.ToString(row["MaNhanVien"]);
                    return;
                }
            }

            if (table.Columns.Contains("HoTen") &&
                !string.IsNullOrWhiteSpace(DTO.UserDTO.Name))
            {
                DataRow row = table.AsEnumerable().FirstOrDefault(r =>
                    string.Equals(Convert.ToString(r["HoTen"]).Trim(),
                        DTO.UserDTO.Name.Trim(), StringComparison.OrdinalIgnoreCase));
                if (row != null)
                {
                    comNguoiNhan.EditValue = Convert.ToString(row["MaNhanVien"]);
                    return;
                }
            }

            // Vẫn thể hiện đúng tài khoản đang đăng nhập nếu danh mục nhân viên
            // chưa được đồng bộ mã tương ứng.
            comNguoiNhan.EditValue = !string.IsNullOrWhiteSpace(DTO.UserDTO.LoginName)
                ? DTO.UserDTO.LoginName
                : DTO.UserDTO.Id;
        }

        private void NapDanhSachDichVu(int idLoaiDichVu)
        {
            // Price and V1 root classification are not prerequisites.
            comDichVu.Properties.DataSource = DichVuConV2BUS.GetDichVuGoc(
                DefaultDoiTacId, GetTrangThaiGetData() != 0, conpk);
        }







        /// <summary>
        /// Lọc dịch vụ con và áp dụng dung dịch cố định/hóa chất theo cấu hình tại khoa.
        /// Tôn trọng checkbox giữ giá trị; không nạp lại thông tin người nhận mẫu.
        /// </summary>
        private void ApplyServiceDefaults(DataRow service)
        {
            if (GetTrangThaiGetData() == 0) LoadDichVuConV2(null, true);
        }

        private DataRow SelectedDichVuConV2()
        {
            int id = Uit.it_Parse.ToInteger(comDichVuConV2.EditValue);
            if (_dichVuConV2 != null)
                foreach (DataRow row in _dichVuConV2.Rows)
                    if (Convert.ToInt32(row["IDDichVuConV2"]) == id) return row;
            return null;
        }

        private void LoadDichVuConV2(string savedSpecimen, bool applyDefaults)
        {
            _dangGanDichVuConV2 = true;
            try
            {
                _savedChildV2 = 0; _legacyNoiV2 = 0; _legacyKichThuocV2 = 0;
               
                string root = Convert.ToString(comDichVu.EditValue);
                _dichVuConV2 = string.IsNullOrWhiteSpace(root) ? new DataTable() :
                    DichVuConV2BUS.GetDichVuCon(root, !applyDefaults, false, conpk);
                comDichVuConV2.Properties.DataSource = _dichVuConV2;
                comDichVuConV2.EditValue = null;
                if (!applyDefaults && !string.IsNullOrWhiteSpace(savedSpecimen))
                {
                    DataTable saved = DichVuConV2BUS.GetNhanMau(savedSpecimen, conpk);
                    if (saved.Rows.Count > 0)
                    {
                        DataRow row = saved.Rows[0];
                        _savedChildV2 = Uit.it_Parse.ToInteger(row["IDDichVuConV2"]);
                        _legacyNoiV2 = Uit.it_Parse.ToInteger(row["IDNoiThucHien"]);
                        _legacyKichThuocV2 = Uit.it_Parse.ToInteger(row["IDKichThuocMau"]);
                        
                    }
                    if (_savedChildV2 > 0) comDichVuConV2.EditValue = _savedChildV2;
                }
                else if (applyDefaults && _dichVuConV2.Rows.Count > 0)
                {
                    // SQL orders by default first, then configured order/ID.
                    comDichVuConV2.EditValue = _dichVuConV2.Rows[0]["IDDichVuConV2"];
                }
                comDichVuConV2.Properties.ReadOnly = !applyDefaults;
                comDichVuConV2.Properties.NullText = applyDefaults ? "-- Chọn dịch vụ tại khoa --" : "Hồ sơ V1 / chưa có dịch vụ con";
                DataRow selected = SelectedDichVuConV2();
                if (selected != null && applyDefaults)
                {
                   
                    ApplyDichVuConDefaultsV2(selected);
                }
            }
            finally { _dangGanDichVuConV2 = false; }
        }

        private void ApplyDichVuConDefaultsV2(DataRow row)
        {
            bool previous = _dangApDungDanhMucMacDinh;
            _dangApDungDanhMucMacDinh = true;
            try
            {
                if (CanLoadReceivingField(comDDCoDinh))
                    comDDCoDinh.EditValue = row["IDDDCoDinh"] == DBNull.Value ? null : row["IDDDCoDinh"];
                SetSelectedMarkersByIDString(Convert.ToString(row["IDMarkerMacDinh"]));
            }
            finally { _dangApDungDanhMucMacDinh = previous; }
        }

        private void comDichVuConV2_EditValueChanged(object sender, EventArgs e)
        {
            if (_dangGanDichVuConV2 || _dangGanDichVu || firtLoad || reload || GetTrangThaiGetData() != 0) return;
            try
            {
                DataRow row = SelectedDichVuConV2();
                
                if (row != null) ApplyDichVuConDefaultsV2(row);
                CreSoTieuBan();
            }
            catch (Exception ex)
            {
                txtSoTieuBan.Text = string.Empty;
                Infrastructure.Logger.Error("Nạp dịch vụ con/cấp số dự kiến V2 thất bại.", ex);
                XtraMessageBox.Show(ex.Message, "Dịch vụ tại khoa V2", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        /// <summary>
        /// Khi chọn dịch vụ cho hồ sơ chưa xác nhận, tự chọn kích thước mẫu có
        /// MacDinh = 1 nếu người dùng chưa chọn. Không ghi đè lựa chọn thủ công
        /// hoặc dữ liệu đã lưu của hồ sơ đã xác nhận.
        /// </summary>




        void frm_thoatEven(object sender, object data)
        {
            dataRes = (int[])data;
            if ((int)dataRes[0] == 1)
            {
                lblKQ1.Text = "true";
            }
            else if ((int)dataRes[0] == 2)
            {
                lblKQ2.Text = "true";
            }
            else
            {
                lblKQ1.Text = "false";
                lblKQ2.Text = "false";
            }
            if ((int)dataRes[1] == 1)
            {
                lblReload.Text = "true";
                ReLoadForm(sender);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            //Uit.it_Conn.disConnect();
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachTheoTrangThai();
        }

        private bool KiemTraNgayNhanMau()
        {
            if (datNgayLayMau.EditValue == null ||
                datNgayNhanMau.EditValue == null)
            {
                XtraMessageBox.Show(
                    "Vui lòng nhập đầy đủ ngày lấy mẫu và ngày nhận mẫu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            DateTime ngayLayMau = datNgayLayMau.DateTime;
            DateTime ngayNhanMau = datNgayNhanMau.DateTime;
            if (ngayNhanMau < ngayLayMau)
            {
                dxErrorProvider1.SetError(datNgayNhanMau,
                    "Ngày nhận mẫu phải lớn hơn ngày lấy mẫu.");
                XtraMessageBox.Show(
                    "Ngày nhận mẫu phải lớn hơn ngày lấy mẫu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                datNgayNhanMau.Focus();
                return false;
            }

            dxErrorProvider1.SetError(datNgayNhanMau, null);
            return true;
        }

        bool checkXacNhan()
        {
            bool rs = true;
            //
            if (GetTrangThaiGetData() == 0 && SelectedDichVuConV2() == null)
            {
                dxErrorProvider1.SetError(comDichVuConV2, "Dịch vụ HIS chưa có dịch vụ con V2 được cấu hình; hãy chọn hoặc bổ sung danh mục.");
                return false;
            }
            if ((string)txtSoTieuBan.Text == "")
            {
                dxErrorProvider1.SetError(txtSoTieuBan, "Xin hãy chọn dịch vụ!");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            //if ((string)comDVGuiMau.EditValue == "")
            //{
            // dxErrorProvider1.SetError(comDVGuiMau, "Xin hãy chọn đơn vị gửi mẩu");
            // return false;
            //}
            //else
            //{
            // dxErrorProvider1.ClearErrors();
            // rs &= true;
            //}

            //if ((string)comDVChiDinh.EditValue == "")
            //{
            // dxErrorProvider1.SetError(comDVChiDinh, "Xin hãy chọn đơn vị chỉ dinh");
            // return false;
            //}
            //else
            //{
            // dxErrorProvider1.ClearErrors();
            // rs &= true;
            //}

            //if ((string)txtSoHS.Text == "")
            //{
            // dxErrorProvider1.SetError(txtSoHS, "Xin hãy nhập mã bệnh nhân");
            // return false;
            //}
            //else
            //{
            // dxErrorProvider1.ClearErrors();
            // rs &= true;
            //}

            //if ((string)txtSoBN.Text == "")
            //{
            // dxErrorProvider1.SetError(txtSoBN, "Xin hãy nhập số biên lai");
            // return false;
            //}
            //else
            //{
            // dxErrorProvider1.ClearErrors();
            // rs &= true;
            //}

            //if ((string)txtChuanDoan.Text == "")
            //{
            // dxErrorProvider1.SetError(txtChuanDoan, "Xin hãy nhập chẩn đoán");
            // return false;
            //}
            //else
            //{
            // dxErrorProvider1.ClearErrors();
            // rs &= true;
            //}

            if ((string)txtSlgMau.Text == "")
            {
                dxErrorProvider1.SetError(txtSlgMau, "Xin hãy nhập số lượng mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if ((string)comDichVu.EditValue == "")
            {
                dxErrorProvider1.SetError(comDichVu, "Xin hãy chọn dịch vụ");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if (Uit.it_Parse.ToString(comDDCoDinh.EditValue) == "")
            {
                dxErrorProvider1.SetError(comDDCoDinh, "Xin hãy chọn dung dịch cố định mẫu");
                return false;
            }
            else
            {
                dxErrorProvider1.ClearErrors();
                rs &= true;
            }

            if (!KiemTraNgayNhanMau())
                return false;

            return rs;
        }

        /// <summary>
        /// Lấy số dự kiến theo cấu hình DB. Số chính thức được cấp lại khi lưu nhận mẫu.
        /// </summary>


        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                string MaDonVi = DTO.UserDTO.MaDonVi;
                int LoaiBN = 1;
                bool isHIS = _selectedHISChiDinhId > 0 && GetTrangThaiGetData() == 0;
                bool insertedNow = false;

                // Khi lần trước đã ghi GPB nhưng kết nối HIS lỗi, dùng lại hồ sơ cũ để
                // retry xác nhận; tuyệt đối không sinh thêm số tiêu bản/bản ghi mới.
                if (isHIS)
                {
                    string soTieuBanDaNhan = HISIntegrationBUS.GetSoTieuBanDaTiepNhan(
                        _selectedHISChiDinhId, conpk);
                    if (!string.IsNullOrWhiteSpace(soTieuBanDaNhan))
                    {
                        txtSoTieuBan.Text = soTieuBanDaNhan;
                        xn.SoTieuBan = soTieuBanDaNhan;
                    }
                    else
                    {
                        insertedNow = LuuXacNhanMau(xn);
                        if (!insertedNow)
                            throw new InvalidOperationException("Không ghi được dữ liệu tiếp nhận. Số tiêu bản chưa được cập nhật.");
                    }
                }
                else
                {
                    insertedNow = LuuXacNhanMau(xn);
                    if (!insertedNow)
                        throw new InvalidOperationException("Không ghi được dữ liệu tiếp nhận. Số tiêu bản chưa được cập nhật.");
                }

                if (insertedNow)
                {
                    // Nếu nhận từ danh sách import thì loại khỏi trạng thái "Chưa xác nhận".
                    if (_selectedYeuCauId > 0 && GetTrangThaiGetData() == 0)
                    {
                        if (!TTXacNhanBUS.UpdateTrangThaiYeuCau(_selectedYeuCauId, 1, conpk))
                        {
                            XtraMessageBox.Show(
                                "Đã ghi dữ liệu vào GPB_NHANMAU nhưng chưa cập nhật được TrangThai của GPB_DSYEUCAUDVU.",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    // đánh dấu dòng CSV đã nhận nếu đang chọn từ comBNNgoai
                    try
                    {
                        var dt = comBNNgoai.Properties.DataSource as DataTable;
                        if (dt != null && comBNNgoai.EditValue != null)
                        {
                            var keyVal = comBNNgoai.EditValue.ToString();
                            string valMember = comBNNgoai.Properties.ValueMember;
                            if (dt.Columns.Contains(valMember))
                            {
                                DataRow[] rows = dt.Select(string.Format("[{0}] = '{1}'", valMember, keyVal.Replace("'", "''")));
                                if (rows != null && rows.Length > 0)
                                {
                                    rows[0]["_Status"] = "đã nhận";
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Chỉ cập nhật trạng thái HIS sau khi hồ sơ đã tồn tại trong GPB.
                // Nếu HIS lỗi, lần bấm sau sẽ đi qua nhánh retry ở trên.
                if (isHIS)
                {
                    using (SqlConnection conHis = HISDatabase.OpenConnection())
                    {
                        HISIntegrationBUS.XacNhanDichVu(
                            _selectedHISChiDinhId,
                            DTO.UserDTO.Id,
                            conHis);
                    }
                }

                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
                btnTaoMoi.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private bool LuuXacNhanMau(TTXacNhanDTO xn)
        {
            if (GetTrangThaiGetData() != 0)
                throw new InvalidOperationException("Hồ sơ đã nhận phải dùng Cập nhật; không cấp lại số.");
            if (xn.IDDichVuConV2 <= 0) throw new InvalidOperationException("Phải chọn dịch vụ tại khoa GPB.");
            bool saved = TTXacNhanBUS.XacNhanMauV2(xn, conpk);
            if (saved)
            {
                txtSoTieuBan.Text = xn.SoTieuBan;
                SoThuTuTieuBan = xn.SoThuTuCapSo;
                txtmaxTB.Text = xn.SoThuTuCapSo.ToString();
            }
            return saved;
        }

        bool reload = false;
        private void griddsBenhNhan_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (firtLoad || _dangTaiDanhSach || GetTrangThaiGetData() == 0)
                return;

            gridMain_Click(sender, EventArgs.Empty);
        }

        private void gridMain_Click(object sender, EventArgs e)
        {
            if (firtLoad || _dangTaiDanhSach)
                return;

            btnXacNhan.Enabled = false;
            btnUpdInf_BN.Enabled = false;
            btnHuyXacNhan.Enabled = false;
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr != null)
                {
                    bool isChuaXacNhan = GetTrangThaiGetData() == 0;
                    reload = !isChuaXacNhan;

                    _selectedYeuCauId = 0;
                    if (isChuaXacNhan && dr.Table.Columns.Contains("IDYeuCau"))
                        int.TryParse(Convert.ToString(dr["IDYeuCau"]), out _selectedYeuCauId);

                    _selectedHISChiDinhId = 0;
                    if (dr.Table.Columns.Contains("IDChiTietChiDinh"))
                        long.TryParse(Convert.ToString(dr["IDChiTietChiDinh"]), out _selectedHISChiDinhId);
                    _selectedHISOrderId = 0;
                    if (dr.Table.Columns.Contains("IDChiDinh"))
                        long.TryParse(Convert.ToString(dr["IDChiDinh"]), out _selectedHISOrderId);
                    _selectedCodeBenhPham = dr.Table.Columns.Contains("CodeBenhPhamHIS")
                        ? Convert.ToString(dr["CodeBenhPhamHIS"])
                        : string.Empty;

                    _selectedSoNhapVien = dr.Table.Columns.Contains("SoNhapVien")
                        ? Convert.ToString(dr["SoNhapVien"])
                        : (dr.Table.Columns.Contains("sonhapvien")
                            ? Convert.ToString(dr["sonhapvien"])
                            : string.Empty);

                    _selectedLoaiBenhNhan = 1;
                    if (dr.Table.Columns.Contains("LoaiBN"))
                    {
                        int loaiBenhNhan;
                        if (int.TryParse(Convert.ToString(dr["LoaiBN"]), out loaiBenhNhan) &&
                            loaiBenhNhan >= 1 && loaiBenhNhan <= 5)
                        {
                            _selectedLoaiBenhNhan = loaiBenhNhan;
                        }
                    }

                    _selectedBacSiChiDinh = dr.Table.Columns.Contains("ptvid")
                        ? Convert.ToString(dr["ptvid"])
                        : string.Empty;

                    _selectedNgayChiDinh = null;
                    string ngayChiDinhColumn = dr.Table.Columns.Contains("NgayChiDinhHIS")
                        ? "NgayChiDinhHIS"
                        : (dr.Table.Columns.Contains("NgayChiDInh") ? "NgayChiDInh" : null);
                    if (ngayChiDinhColumn != null)
                    {
                        DateTime ngayChiDinh;
                        if (DateTime.TryParse(Convert.ToString(dr[ngayChiDinhColumn]), out ngayChiDinh))
                            _selectedNgayChiDinh = ngayChiDinh;
                    }

                    //set value to information panel
                    // HIS MaBenhNhan được ánh xạ vào sohs; GPB_NHANMAU lưu ở SoHS.
                    string maBenhNhan = dr.Table.Columns.Contains("MaBenhNhan")
                        ? Convert.ToString(dr["MaBenhNhan"])
                        : string.Empty;
                    txtSoHS.Text = !string.IsNullOrWhiteSpace(maBenhNhan)
                        ? maBenhNhan
                        : (dr.Table.Columns.Contains("sohs")
                            ? Convert.ToString(dr["sohs"])
                            : string.Empty);
                    txtIDChiDinh.Text = _selectedHISOrderId > 0
                        ? _selectedHISOrderId.ToString()
                        : string.Empty;
                    txtIDChiTietChiDinh.Text = _selectedHISChiDinhId > 0
                        ? _selectedHISChiDinhId.ToString()
                        : string.Empty;
                    txtMaVaoVien.Text = _selectedSoNhapVien;
                    txtSoPhieuYeuCau.Text = dr.Table.Columns.Contains("SoPhieuYeuCau")
                        ? Convert.ToString(dr["SoPhieuYeuCau"]) : string.Empty;
                    
                    string dvcode = dr["dvucode"].ToString();
                    _selectedLoaiDichVuId = 0;
                    string loaiColumn = dr.Table.Columns.Contains("IDLoai")
                        ? "IDLoai"
                        : (dr.Table.Columns.Contains("IDLoaiDVu") ? "IDLoaiDVu" : null);
                    if (loaiColumn != null)
                        int.TryParse(Convert.ToString(dr[loaiColumn]), out _selectedLoaiDichVuId);
                    if (_selectedLoaiDichVuId <= 0 && !string.IsNullOrWhiteSpace(dvcode))
                    {
                        DataTable phanLoai = GetThongTinSearchBUS.SearchPhanLoaiDV(dvcode, conpk);
                        if (phanLoai != null && phanLoai.Rows.Count > 0 &&
                            phanLoai.Columns.Contains("IDLoai"))
                        {
                            int.TryParse(Convert.ToString(phanLoai.Rows[0]["IDLoai"]),
                                out _selectedLoaiDichVuId);
                        }
                    }
                    txtHoTen.Text = dr["hoten"].ToString();
                    txtNS.Text = dr["namsinh"].ToString();
                    txtTuoi.Text = dr["tuoi"].ToString();
                    txtTuoi.Text = dr["tuoi"].ToString();
                    txtSlgLo.Text = dr["SlgLo"].ToString();
                    lblGioi.Text = dr["gioi"].ToString();

                    txtSlgMau.Text = dr["SoluongBP"].ToString();

                    txtdiachi.Text = dr["diachi"].ToString();
                    if (CanLoadReceivingField(txtViTriLayMau))
                        txtViTriLayMau.Text = isChuaXacNhan
                            ? (dr.Table.Columns.Contains("ViTriLayMauHIS")
                                ? Convert.ToString(dr["ViTriLayMauHIS"])
                                : string.Empty)
                            : (dr.Table.Columns.Contains("ViTriLayMau")
                                ? Convert.ToString(dr["ViTriLayMau"])
                                : string.Empty);
                    txtPara.Text = dr["para"].ToString();
                    if (Uit.it_Parse.ToBoolean(dr["gioi"].ToString()) == true)
                    {
                        radGioiTinh.EditValue = 1;
                    }
                    else
                    {
                        radGioiTinh.EditValue = 0;
                    }
                    comDSDoiTac.EditValue = DefaultDoiTacId;

                    if (dr["ngaylaymau"].ToString() != ""
                    ) //&& DateTime.Parse(dr["ngaylaymau"].ToString()) > DateTime.MinValue)
                    {
                        datNgayLayMau.EditValue =
                        DateTime.Parse(dr["ngaylaymau"].ToString());//.ToString("yyyy-MM-dd HH:mm");
                    }
                    else
                    {
                        datNgayLayMau.EditValue = DateTime.Now;
                    }

                    if (dr["NgayNhan"].ToString() != ""
                    ) //&& DateTime.Parse(dr["NgayNhan"].ToString()) > DateTime.MinValue)
                    {
                        datNgayNhanMau.EditValue =
                        DateTime.Parse(dr["NgayNhan"].ToString());//.ToString("yyyy-MM-dd HH:mm");
                    }
                    else
                    {
                        datNgayNhanMau.EditValue = DateTime.Now;
                    }

                    txtSoDT.Text = dr["DienThoai"].ToString();
                    lblngaygui.Text = dr["ngaynhan"].ToString();
                    lblngaylay.Text = dr["ngaylaymau"].ToString();
                    comDVGuiMau.EditValue = dr["IDDViGuiMau"].ToString();
                    if (CanLoadReceivingField(comBSCD))
                    {
                        string doctorCode = !isChuaXacNhan && dr.Table.Columns.Contains("idbscd")
                            ? Convert.ToString(dr["idbscd"]).Trim() : string.Empty;
                        if (doctorCode.Length == 0 || doctorCode == "0")
                            doctorCode = Convert.ToString(dr["ptvid"]).Trim();
                        comBSCD.EditValue = doctorCode.Length == 0 ? null : (object)doctorCode;
                        if (isChuaXacNhan && dr.Table.Columns.Contains("TenBacSiChiDinh"))
                            TrySelectDoctorInComPTV(Convert.ToString(dr["TenBacSiChiDinh"]));
                    }

                    if (CanLoadReceivingField(comDDCoDinh))
                        comDDCoDinh.EditValue = dr["IDdungdichcd"].ToString();
                    txtSoTieuBan.Text = dr["SoTieuBan"].ToString();
                    comDVChiDinh.EditValue = dr["madonvi"].ToString();
                    txtChuanDoan.Text = dr["chandoan"].ToString();

                    _dangGanDichVu = true;
                    try
                    {
                        NapDanhSachDichVu(isChuaXacNhan ? 0 : _selectedLoaiDichVuId);
                        comDichVu.EditValue = dvcode;
                    }
                    finally
                    {
                        _dangGanDichVu = false;
                    }
                  
                    // update previous code when loading confirmed row
                    _previousDvCode = comDichVu.EditValue != null ? comDichVu.EditValue.ToString() : string.Empty;
                    

                    txtSlgMau.Text = dr["SlgMau"].ToString();
                    lblDonGia.Text = Uit.it_Parse.ToInteger(dr["DonGia"].ToString()).ToString("#,#");
                    LoadDichVuConV2(isChuaXacNhan ? null : Convert.ToString(dr["SoTieuBan"]), isChuaXacNhan);
                    if (CanLoadReceivingField(comNguoiNhan))
                        comNguoiNhan.EditValue = dr.Table.Columns.Contains("NguoiNhan")
                            ? Convert.ToString(dr["NguoiNhan"])
                            : string.Empty;
                    if (CanLoadReceivingField(txtNguoiGuiMau))
                        txtNguoiGuiMau.Text = dr.Table.Columns.Contains("NguoiGuiMau")
                            ? Convert.ToString(dr["NguoiGuiMau"]) : string.Empty;
                    if (CanLoadReceivingField(chkOngPhong))
                        SetOngPhong(dr.Table.Columns.Contains("OngPhong")
                            ? Convert.ToString(dr["OngPhong"]) : string.Empty);
                    LoadGhiChuNoiBoNhanMau(Convert.ToString(dr["SoTieuBan"]));
                    if (CanLoadReceivingField(comNguoiNhan) && isChuaXacNhan &&
                        string.IsNullOrWhiteSpace(Uit.it_Parse.ToString(comNguoiNhan.EditValue)))
                        SetDefaultNguoiNhan();
                    txtSoTieuBan.Text = dr["sotieuban"].ToString();

                    SetSelectedMarkersByIDString(Convert.ToString(dr["IDMarker"]));

                    if (isChuaXacNhan)
                    {
                        // Hồ sơ chưa xác nhận lấy mặc định dịch vụ trước khi resolve số dự kiến.
                        // Defaults already loaded from the selected child service.
                        // Dữ liệu import chưa có số tiêu bản; tạo số ngay sau khi chọn dòng.
                        txtSoTieuBan.Enabled = true;
                        CreSoTieuBan();
                        btnXacNhan.Enabled = true;
                        btnUpdInf_BN.Enabled = false;
                        btnHuyXacNhan.Enabled = false;
                    }
                    else
                    {
                        txtSoTieuBan.Enabled = false;
                        btnXacNhan.Enabled = false;
                        CapNhatTrangThaiNutTheoHoSo();
                    }

                    reload = !isChuaXacNhan;
                    isChonLaiDVu = false;
                }
                else
                {
                    txtSoTieuBan.Text = string.Empty;
                    txtSoPhieuYeuCau.Text = string.Empty;
                    memoGhiChuNoiBo.Text = string.Empty;
            txtNguoiLayMau.Text = string.Empty;
                    memoGhiChuNoiBo.Properties.ReadOnly = true;
            txtNguoiLayMau.Properties.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private TrangThaiTiepNhanDTO LayTrangThaiTiepNhanMoiNhat()
        {
            CnPKham();
            return TTXacNhanBUS.GetTrangThaiTiepNhan(
                (txtSoTieuBan.Text ?? string.Empty).Trim(), conpk);
        }

        private void CapNhatTrangThaiNutTheoHoSo()
        {
            btnUpdInf_BN.Enabled = false;
            btnHuyXacNhan.Enabled = false;
            memoGhiChuNoiBo.Properties.ReadOnly = GetTrangThaiGetData() != 0;
            txtNguoiLayMau.Properties.ReadOnly = GetTrangThaiGetData() != 0;
            if (GetTrangThaiGetData() == 0 ||
                string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                return;

            // DaPhatHanh also locks signed results even when isPhatHanh is still 0/NULL.
            TrangThaiTiepNhanDTO trangThai = LayTrangThaiTiepNhanMoiNhat();
            btnUpdInf_BN.Enabled = trangThai.TonTai && !trangThai.DaPhatHanh;
            memoGhiChuNoiBo.Properties.ReadOnly = !btnUpdInf_BN.Enabled;
            txtNguoiLayMau.Properties.ReadOnly = !btnUpdInf_BN.Enabled;
            btnHuyXacNhan.Enabled = !dangBoXacNhan && trangThai.TonTai &&
                !trangThai.CoKetQua && !trangThai.DaPhatHanh;
        }

        private void frmTiepNhan_Activated(object sender, EventArgs e)
        {
            if (firtLoad || _dangTaiDanhSach || dangBoXacNhan ||
                GetTrangThaiGetData() == 0 || string.IsNullOrWhiteSpace(txtSoTieuBan.Text))
                return;
            try { CapNhatTrangThaiNutTheoHoSo(); }
            catch (Exception ex)
            {
                btnUpdInf_BN.Enabled = false;
                btnHuyXacNhan.Enabled = false;
                Infrastructure.Logger.Error("Không đọc được trạng thái hồ sơ tiếp nhận khi quay lại màn hình.", ex);
            }
        }

        private void ReLoadForm(object sender)
        {
            EventArgs e = new EventArgs();
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_TextChanged(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        private void lblReload_Validated(object sender, EventArgs e)
        {
            if (lblReload.Text == "true")
            {
                btnTim_Click(sender, e);
            }
        }

        public static void DanhSoThuTu(RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle < 0)
                    e.Info.DisplayText = "";
                else
                    e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
            else
            {
                e.Info.DisplayText = "STT";
            }
            e.Info.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        }

        private void griddsBenhNhan_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            DanhSoThuTu(e);
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            txtSoTieuBan.Enabled = true;
        }

        private void btnNhapTin_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow dr;
                dr = griddsBenhNhan.GetDataRow(griddsBenhNhan.FocusedRowHandle);
                if (dr == null)
                {
                    return;
                }
                if (checkXacNhan() == false)
                    return;
                TTXacNhanDTO xn = new TTXacNhanDTO();
                xn = setDataXacNhan();
                if (LuuXacNhanMau(xn))
                {
                    ////update process
                    //int nLoaiBN = int.Parse(graLoaiBenhNhan.EditValue.ToString());
                    //TTXacNhanBUS.UpdateProcess(xn.SoBN, xn.SoHS, xnSoNV
                    // , xn.DVuCode, true, nLoaiBN, conpk, UserDTO.MaDonVi);

                }
                else
                {
                    throw new InvalidOperationException(
                        "Không ghi được dữ liệu tiếp nhận. Số tiêu bản chưa được cập nhật.");
                }
                txtSoTieuBan.Enabled = false;
                btnTim_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void btnNhapKetQua_Click(object sender, EventArgs e)
        {

        }
        long SoThuTuTieuBan = 0;



        void CreSoTieuBan()
        {
            if (GetTrangThaiGetData() != 0) return;
            txtmaxTB.Text = "0"; txtSoTieuBan.Text = string.Empty; SoThuTuTieuBan = 0;
            txtLoaiBenhPham.Text = string.Empty;
            DataRow child = SelectedDichVuConV2();
            if (child == null) return;
            DataTable preview = DichVuConV2BUS.GetDuKien(
                Convert.ToInt32(child["IDDichVuConV2"]), Convert.ToString(comDichVu.EditValue), conpk);
            if (preview.Rows.Count == 0) return;
            DataRow row = preview.Rows[0];
            SoThuTuTieuBan = Convert.ToInt64(row["SoTiepTheo"]);
            txtmaxTB.Text = SoThuTuTieuBan.ToString();
            txtSoTieuBan.Text = Convert.ToString(row["SoTieuBan"]);
          
            txtLoaiBenhPham.Text = Convert.ToString(row["IDLoaiV2"]);
        }



        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            CreSoTieuBan();
            btnXacNhan.Enabled = true;
            reload = false;
            
            initControl(this);
            _selectedHISOrderId = 0;
            _selectedHISChiDinhId = 0;
            _selectedSoNhapVien = string.Empty;
            _selectedCodeBenhPham = string.Empty;
            dxErrorProvider1.ClearErrors();
            if (CanLoadReceivingField(comNguoiNhan))
                comNguoiNhan.EditValue = string.Empty;
            SetDefaultNguoiNhan();
        }

        private void comDichVu_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var sle = sender as SearchLookUpEdit;
                if (sle == null || _dangGanDichVu)
                    return;

                // Determine new service code early
                string dvCodeNew = sle.EditValue != null ? Convert.ToString(sle.EditValue) : string.Empty;

                // Hồ sơ V2 giữ đúng dịch vụ con đã cấp số; V1 giữ ràng buộc loại cũ.
                if (reload && _savedChildV2 > 0 && !string.Equals(dvCodeNew, _previousDvCode, StringComparison.OrdinalIgnoreCase))
                {
                    _dangGanDichVu = true;
                    try { sle.EditValue = _previousDvCode; }
                    finally { _dangGanDichVu = false; }
                    XtraMessageBox.Show("Hồ sơ V2 đã nhận phải giữ dịch vụ HIS và dịch vụ con đã cấp số.", "Dịch vụ V2");
                    return;
                }
                if (reload)
                {
                    if (!string.IsNullOrWhiteSpace(dvCodeNew))
                    {
                        DataTable dtPLNew = GetThongTinSearchBUS.SearchPhanLoaiDV(dvCodeNew, conpk);
                        int newLoai = 0;
                        if (dtPLNew != null && dtPLNew.Rows.Count > 0)
                            int.TryParse(Convert.ToString(dtPLNew.Rows[0]["IDLoai"]), out newLoai);

                        int curLoai = _selectedLoaiDichVuId;
                        bool diffClass = newLoai > 0 && curLoai > 0 && newLoai != curLoai;
                        bool isPreviousDvCode = sle.EditValue != null &&
                            sle.EditValue.Equals(_previousDvCode);
                        if (diffClass && isChonLaiDVu && !isPreviousDvCode)
                        {
                            XtraMessageBox.Show("Không được phép chọn dịch vụ khác loại làm thay đổi số tiêu bản.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            sle.EditValue = _previousDvCode;
                            return;
                        }
                    }
                }

                DataRow service = FindServiceByCode(dvCodeNew);

                // Xác định mã dịch vụ (dvCode)
                string dvCode = dvCodeNew;
                lblDVCode.Text = dvCode ?? string.Empty;

                // Cập nhật đơn giá theo đối tác + mã DV
                if (service != null && service.Table.Columns.Contains("GiaDVu"))
                {
                    lblDonGia.Text = Uit.it_Parse.ToInteger(service["GiaDVu"]).ToString("#,#");
                }
                else
                {
                    lblDonGia.Text = string.Empty;
                }

                if (!firtLoad && !_dangTaiDanhSach)
                    ApplyServiceDefaults(service);

                // Cập nhật số dự kiến sau khi nơi thực hiện mặc định đã được áp dụng.
                if (GetTrangThaiGetData() == 0)
                {
                    if (!reload)
                        CreSoTieuBan();
                    else
                        CreSoTieuBan();
                }

                // update previous dv code after successful change
                _previousDvCode = dvCode;
            }
            catch (Exception ex)
            {
                lblDVCode.Text = string.Empty;
                Infrastructure.Logger.Error("Nạp mặc định dịch vụ | DVuCode=" +
                    Convert.ToString(comDichVu.EditValue), ex);
                XtraMessageBox.Show("Không thể nạp thông tin của dịch vụ vừa chọn." +
                    Environment.NewLine + ex.Message, "Thông tin dịch vụ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        int getDonGia(int IDDoiTac, string DVuCode)
        {

            int Dongia = -1;
            if (string.IsNullOrWhiteSpace(DVuCode)) return Dongia;
            DataTable dtgia = GetThongTinSearchBUS.GetDMGiaDichVu(IDDoiTac, DVuCode, conpk);

            if (dtgia != null)
            {
                if (dtgia.Rows.Count > 0)
                {
                    Dongia = Uit.it_Parse.ToInteger(dtgia.Rows[0]["GiaDVu"]);
                }
                else
                {
                    Dongia = -1;
                }
            }
            else
            {
                Dongia = -1;
            }
            return Dongia;
        }

        private bool LoadDViGui_CDbyIDDoiTac(int IDDoiTac)
        {
            DataTable dtDonVi = DonVi_BUS.GetDonViByDoiTac(IDDoiTac, conpk);

            // Tạo bảng con đơn vị tửi mẫu 
            // Lọc các dòng có Loai chỉ định =101


            // Tạo bảng con từ kết quả lọc đơn vị vừa chỉ định vừa gửi mẫu
            DataRow[] filteredRows = dtDonVi.Select("LoaiDV =102");
            if (filteredRows.Length > 0)
            {
                DataTable TableDVGuiMau = filteredRows.CopyToDataTable();

                comDVChiDinh.Properties.DataSource = TableDVGuiMau;
                //comDVChiDinh.EditValue = Uit.it_Parse.ToString(filteredRows[0]["MaDonVi"]);

                comDVGuiMau.Properties.DataSource = TableDVGuiMau;
                //comDVGuiMau.EditValue = Uit.it_Parse.ToString(filteredRows[0]["MaDonVi"]); 
            }
            else
            {
                filteredRows = null;
                filteredRows = dtDonVi.Select("LoaiDV =101");
                if (filteredRows.Length > 0)
                {
                    DataTable TableDVChiDinh = filteredRows.CopyToDataTable();
                    comDVChiDinh.Properties.DataSource = TableDVChiDinh;
                    comDVChiDinh.EditValue = Uit.it_Parse.ToString(filteredRows[0]["MaDonVi"]);
                }
                else
                {
                    comDVChiDinh.Properties.DataSource = null;
                    comDVChiDinh.EditValue = 0;
                }


                filteredRows = null;
                // Tạo bảng con từ kết quả lọc đơn vị gửi mẫu =100
                filteredRows = dtDonVi.Select("LoaiDV =100");
                if (filteredRows.Length > 0)
                {
                    DataTable TableDVGuiMau = filteredRows.CopyToDataTable();
                    comDVGuiMau.Properties.DataSource = TableDVGuiMau;
                    comDVGuiMau.EditValue = Uit.it_Parse.ToString(filteredRows[0]["MaDonVi"]);
                }
                else
                {
                    //comDVGuiMau.Enabled = false;
                    comDVGuiMau.Properties.DataSource = null;
                    comDVGuiMau.EditValue = 0;
                }
            }
            return true;
        }

        private void comDSDoiTac_EditValueChanged(object sender, EventArgs e)
        {           
            comDichVu.EditValue = null;
            lblDonGia.Text = string.Empty;
            txtSoTieuBan.Text = string.Empty;
            lblDVCode.Text = string.Empty;
            comDVChiDinh.EditValue = null;
            comDVChiDinh.EditValue = null;

            LoadDViGui_CDbyIDDoiTac(DefaultDoiTacId);

            NapDanhSachDichVu(GetTrangThaiGetData() == 0
                ? 0
                : _selectedLoaiDichVuId);

            //get lại giá theo đối tác mới và dịch vụ hiện tại
            int Dongia = getDonGia(DefaultDoiTacId,
                comDichVu.EditValue != null ? comDichVu.EditValue.ToString() : string.Empty);
            lblDonGia.Text = Dongia > -1 ? Dongia.ToString("#,#") : string.Empty;
        }         

        private void comHoaChatNhuom_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Cập nhật danh sách Marker được chọn nếu cần
                var selectedValues = GetSelectedMarkerIDs();
                // Có thể lưu selectedValues vào DTO khi xác nhận
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi xử lý lựa chọn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshDoiTac_Click(object sender, EventArgs e)
        {
            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = DefaultDoiTacId;
        }

        private void btnRefreshDVCD_Click(object sender, EventArgs e)
        {
            LoadDViGui_CDbyIDDoiTac(DefaultDoiTacId);
        }

        private void btnRefreshDVGM_Click(object sender, EventArgs e)
        {
            LoadDViGui_CDbyIDDoiTac(DefaultDoiTacId);
        }

        private void btnRefreshDvu_Click(object sender, EventArgs e)
        {
            object dichVuDangChon = comDichVu.EditValue;
            _dangGanDichVu = true;
            try
            {
                NapDanhSachDichVu(GetTrangThaiGetData() == 0
                    ? 0
                    : _selectedLoaiDichVuId);
                comDichVu.EditValue = dichVuDangChon;
            }
            finally
            {
                _dangGanDichVu = false;
            }
        }

        private void comDSDoiTac_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            // No-op: placeholder to satisfy designer wire
        }

        private void comDVChiDinh_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                SearchLookUpEdit selectedRows = (SearchLookUpEdit)sender;
                DataRowView dr = (DataRowView)selectedRows.Properties.View.GetRow(selectedRows.Properties.GetIndexByKeyValue(selectedRows.EditValue));
                if (dr != null)
                {
                    string MadonVi = dr["MaDonVi"].ToString();
                    DataTable dt = comDVGuiMau.Properties.DataSource as DataTable;
                    if (dt != null)
                    {
                        DataRow[] filteredRows = dt.Select("MadonVi = '" + MadonVi + "'");
                        if (filteredRows.Length > 0)
                        {
                            comDVGuiMau.EditValue = Uit.it_Parse.ToString(filteredRows[0]["MaDonVi"]);
                        }
                    }
                }
            }
            catch { }
        }

        private void ShowPopupCombo(object sender, EventArgs e)
        {
            //// Optional: auto show popup if control supports it
            //var sle = sender as SearchLookUpEdit;
            //if (sle != null)
            //{
            //    try { if (!sle.IsPopupOpen) sle.ShowPopup(); } catch { }
            //    return;
            //}
            //var le = sender as LookUpEdit;
            //if (le != null)
            //{
            //    try { le.ShowPopup(); } catch { }
            //}
        }

        private void LoadDanhSachMarker()
        {
            try
            {
                CnPKham(); // Mở kết nối
                using (SqlCommand cmd = new SqlCommand("USP_LayDanhSachMarker", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TinhTrang", 0);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        comHoaChatNhuom.Properties.DataSource = dt;
                        comHoaChatNhuom.Properties.DisplayMember = "TenMarker";
                        comHoaChatNhuom.Properties.ValueMember = "IDMarker";
                        comHoaChatNhuom.Properties.Items.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            string displayText = string.Format("{0} - {1} ({2})", row["IDMarker"], row["TenMarker"], row["MoTa"]);
                            comHoaChatNhuom.Properties.Items.Add(new CheckedListBoxItem(row["IDMarker"], displayText));
                        }
                        comHoaChatNhuom.Properties.NullText = "Chọn Marker";
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách Marker: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetSelectedMarkersByIDString(string idString)
        {
            if (!CanLoadReceivingField(comHoaChatNhuom)) return;
            try
            {
                var requested = new HashSet<string>(
                    (idString ?? string.Empty).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => id.Trim()), StringComparer.OrdinalIgnoreCase);
                var validIds = new List<string>();
                foreach (CheckedListBoxItem item in comHoaChatNhuom.Properties.Items)
                {
                    string id = Convert.ToString(item.Value);
                    if (requested.Contains(id)) validIds.Add(id);
                }
                // SetEditValue đồng bộ cả checklist và text, kể cả khi danh sách rỗng.
                comHoaChatNhuom.SetEditValue(string.Join(", ", validIds));
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi set giá trị Marker: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetSelectedMarkerIDs()
        {
            try
            {
                var items = comHoaChatNhuom.Properties.Items;
                var selectedIds = new List<string>();
                for (int i = 0; i < items.Count; i++)
                {
                    var itm = items[i];
                    if (itm.CheckState == CheckState.Checked && itm.Value != null)
                    {
                        selectedIds.Add(itm.Value.ToString());
                    }
                }
                return string.Join(",", selectedIds);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy danh sách IDMarker được chọn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void txtHoTen_Validated(object sender, EventArgs e)
        {
            txtHoTen.Text = (txtHoTen.Text ?? string.Empty).ToUpperInvariant();
        }

        private int GetDonGiaValue()
        {
            try
            {
                var text = (lblDonGia.Text ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(text)) return 0;
                var digits = new string(text.Where(char.IsDigit).ToArray());
                return Uit.it_Parse.ToInteger(digits);
            }
            catch { return 0; }
        }

        private void gridMain_DoubleClick(object sender, EventArgs e)
        {
            if (_dangTaiDanhSach || dangBoXacNhan || GetTrangThaiGetData() == 0)
                return;
            try
            {
                var view = griddsBenhNhan; // main view
                int rowHandle = view.FocusedRowHandle;
                if (rowHandle < 0) return;

                object soTieuBanObj = view.GetRowCellValue(rowHandle, "SoTieuBan");
                object idLoaiObj = view.GetRowCellValue(rowHandle, "IDLoai");
                if (soTieuBanObj == null || soTieuBanObj == DBNull.Value) return;
                string soTieuBan = soTieuBanObj.ToString().Trim();
                if (soTieuBan.Length == 0) return;
                int idLoai = 0;
                if (idLoaiObj != null && idLoaiObj != DBNull.Value)
                    int.TryParse(idLoaiObj.ToString(), out idLoai);

                CnPKham();
                TrangThaiTiepNhanDTO state = TTXacNhanBUS.GetTrangThaiTiepNhan(soTieuBan, conpk);
                if (!state.TonTai)
                {
                    XtraMessageBox.Show("Hồ sơ chưa được tiếp nhận hoặc đã bị bỏ xác nhận. Vui lòng tải lại danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string manHinhNhapKQ = DanhMucSoTieuBanBUS.GetManHinhNhapKetQua(
                    idLoai, conpk);
                Form frmKQ = KetQuaFormFactory.Create(
                    manHinhNhapKQ, idLoai, soTieuBan);
                if (frmKQ != null)
                    frmKQ.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        private void txtTuoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoDT_Validating(object sender, CancelEventArgs e)
        {
            dxErrorProvider1.SetError(txtSoDT, null);
            var raw = (txtSoDT.Text ?? string.Empty).Trim();
            if (raw.Length == 0)
            {
                return;
            }
            var digitsOnly = new string(raw.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length != raw.Replace(" ", "").Length)
            {
                dxErrorProvider1.SetError(txtSoDT, "Chỉ nhập số (không ký tự khác)");
                e.Cancel = true;
                return;
            }
            if (digitsOnly.Length < 9 || digitsOnly.Length > 11)
            {
                dxErrorProvider1.SetError(txtSoDT, "SĐT phải từ9 đến11 số");
                e.Cancel = true;
            }
        }

        private void txtTuoi_Validated(object sender, EventArgs e)
        {
            try
            {
                string ageStr = txtTuoi.Text.Trim();
                if (string.IsNullOrEmpty(ageStr))
                    return;
                int age;
                if (!int.TryParse(ageStr, out age))
                    return;
                if (age <= 0 || age > 150)
                    return;
                int year = DateTime.Now.Year - age;
                txtNS.Text = year.ToString();
            }
            catch { }
        }

        private void txtNS_Validating(object sender, CancelEventArgs e)
        {
            dxErrorProvider1.SetError(txtNS, null);
            var raw = (txtNS.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(raw))
            {
                dxErrorProvider1.SetError(txtNS, "Năm sinh không được rỗng");
                e.Cancel = true;
                return;
            }
            int year;
            if (!int.TryParse(raw, out year))
            {
                dxErrorProvider1.SetError(txtNS, "Năm sinh phải là số");
                e.Cancel = true;
                return;
            }
            int currentYear = DateTime.Now.Year;
            if (year < 1900 || year > currentYear)
            {
                dxErrorProvider1.SetError(txtNS, $"Năm sinh phải từ 1900 đến {currentYear}");
                e.Cancel = true;
                return;
            }
            dxErrorProvider1.SetError(txtNS, null);
        }

        private void txtNS_Validated(object sender, EventArgs e)
        {
            try
            {
                string yearStr = txtNS.Text.Trim();
                if (string.IsNullOrEmpty(yearStr))
                    return;
                int year;
                if (!int.TryParse(yearStr, out year))
                    return;
                int currentYear = DateTime.Now.Year;
                if (year < 1900 || year > currentYear)
                    return;
                int age = currentYear - year;
                txtTuoi.Text = age.ToString();
            }
            catch { }
        }

        private void comPTV_DragDrop(object sender, DragEventArgs e)
        {
            string bsy = comBSCD.Text;
            if (string.IsNullOrWhiteSpace(bsy)) return;

            var ptvView = comBSCD.Properties.View as GridView;
            if (ptvView != null)
            {
                ptvView.OptionsFind.AlwaysVisible = true;
                try { comBSCD.ShowPopup(); } catch { }
                ptvView.FindFilterText = bsy;
                comBSCD.Text = bsy;
            }
        }

        private void comBNNgoai_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var selected = sender as SearchLookUpEdit;
                if (selected == null) return;

                var idx = selected.Properties.GetIndexByKeyValue(selected.EditValue);
                if (idx < 0) return;
                var dr = selected.Properties.View.GetRow(idx) as DataRowView;
                if (dr == null) return;

                // chặn chọn nếu đã nhận
                if (dr.Row.Table.Columns.Contains("_Status") && string.Equals(Convert.ToString(dr["_Status"]), "đã nhận", StringComparison.OrdinalIgnoreCase))
                {
                    XtraMessageBox.Show("Dòng dữ liệu này đã nhận. Không được phép tiếp nhận lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    selected.EditValue = null; // hủy chọn
                    return;
                }

                btnTaoMoi_Click(sender, new EventArgs());
                // ...existing mapping assigns...
                SafeAssignText(dr, "tenbn", txtHoTen);
                SafeAssignText(dr, "para", txtPara);
                SafeAssignText(dr, "sohoso", txtSoHS);
                //SafeAssignText(dr, "idbn", txtSoBN);
                SafeAssignText(dr, "namsinh", txtNS);
                SafeAssignText(dr, "sodt", txtSoDT);
                SafeAssignText(dr, "chandoan", txtChuanDoan);

                string dc = SafeGet(dr, "diachi");
                if (string.IsNullOrWhiteSpace(dc)) dc = SafeGet(dr, "tenpk");
                if (txtdiachi != null) txtdiachi.Text = dc;

                try { if ((comDVGuiMau.EditValue ?? string.Empty).ToString().Length == 0) comDVGuiMau.EditValue = "BVMK"; } catch { }
                if (CanLoadReceivingField(comDDCoDinh))
                {
                    try { comDDCoDinh.EditValue = 6; } catch { }
                }
                try { comDichVu.EditValue = "PAP0003"; comDichVu_EditValueChanged(comDichVu, EventArgs.Empty); } catch { }

                var sLay = SafeGet(dr, "datelm");
                datNgayLayMau.EditValue = ConvertStringToDateTime(sLay);
                var sNhan = SafeGet(dr, "datenm");
                datNgayNhanMau.EditValue = ConvertStringToDateTime(sNhan);

                var bsy = SafeGet(dr, "bacsilm");
                if (string.IsNullOrWhiteSpace(bsy)) bsy = SafeGet(dr, "Bác sỹ CĐ");
                if (CanLoadReceivingField(comBSCD))
                    TrySelectDoctorInComPTV(bsy);

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi chọn dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdInf_BN_Click(object sender, EventArgs e)
        {
            try
            {
                if (GetTrangThaiGetData() == 0)
                {
                    XtraMessageBox.Show(
                        "Chỉ được cập nhật thông tin sau khi mẫu đã được xác nhận tiếp nhận.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                CnPKham();
                TrangThaiTiepNhanDTO trangThai = LayTrangThaiTiepNhanMoiNhat();
                if (!trangThai.TonTai)
                {
                    XtraMessageBox.Show(
                        "Không tìm thấy hồ sơ tiếp nhận cần cập nhật.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (trangThai.DaPhatHanh)
                {
                    btnUpdInf_BN.Enabled = false;
                    btnHuyXacNhan.Enabled = false;
                    XtraMessageBox.Show(
                        "Số tiêu bản đã ký số hoặc phát hành kết quả nên không được cập nhật thông tin.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!KiemTraNgayNhanMau())
                    return;

                string soTieuBan = txtSoTieuBan.Text;
                var xn = setDataXacNhan();
                if (TTXacNhanBUS.Upd_TT_BenhNhan(xn, conpk))
                {
                    MessageBox.Show("Update thành công", "Thông báo");
                    btnTim_Click(sender, e);
                    RefreshBenhNhanBySoTieuBan(soTieuBan);
                    CapNhatTrangThaiNutTheoHoSo();
                }
                else
                {
                    MessageBox.Show("Update không thành công", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool dangBoXacNhan;

        private async void btnHuyXacNhan_Click(object sender, EventArgs e)
        {
            if (dangBoXacNhan || GetTrangThaiGetData() == 0) return;
            string soTieuBan = (txtSoTieuBan.Text ?? string.Empty).Trim();
            if (soTieuBan.Length == 0) return;
            try
            {
                TrangThaiTiepNhanDTO state = LayTrangThaiTiepNhanMoiNhat();
                if (!state.TonTai)
                    throw new InvalidOperationException("Hồ sơ tiếp nhận không còn tồn tại.");
                if (state.CoKetQua || state.DaPhatHanh)
                    throw new InvalidOperationException("Số tiêu bản đã có kết quả, không được bỏ xác nhận.");
                if (XtraMessageBox.Show(this,
                    "Bỏ xác nhận số tiêu bản " + soTieuBan +
                    "?\r\nDữ liệu nhận mẫu, đại thể, block và hình ảnh liên quan sẽ bị xóa.",
                    "Xác nhận bỏ tiếp nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

                dangBoXacNhan = true;
                btnHuyXacNhan.Enabled = false;
                var result = await Infrastructure.ReceivingCancellation.CancelAsync(
                    soTieuBan, state.IDChiTietChiDinh ?? 0, UserDTO.Id);
                if (IsDisposed || Disposing) return;
                try
                {
                    initControl(this);
                            SetDefaultNguoiNhan();
                    if (GetTrangThaiGetData() != 0 || result.HisUpdated)
                        btnTim_Click(sender, e);
                }
                catch (Exception reloadError)
                {
                    Infrastructure.Logger.Error("Đã bỏ xác nhận GPB nhưng không tải lại màn hình. SoTieuBan=" + soTieuBan, reloadError);
                }
                XtraMessageBox.Show(this, result.Message, "Bỏ xác nhận",
                    MessageBoxButtons.OK, result.HasImageWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Infrastructure.Logger.Error("Bỏ xác nhận nhận mẫu | SoTieuBan=" + soTieuBan, ex);
                if (!IsDisposed && !Disposing)
                    XtraMessageBox.Show(this, ex.Message, "Không thể bỏ xác nhận",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangBoXacNhan = false;
                if (!IsDisposed && !Disposing)
                {
                    try { CapNhatTrangThaiNutTheoHoSo(); }
                    catch (Exception refreshError) { Infrastructure.Logger.Error("Không tải lại được nút bỏ xác nhận.", refreshError); }
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            frmImportDSNhanMau frm = new frmImportDSNhanMau(_strConnectPK);
            frm.ShowDialog();
        }

        private void btnDocFileCSV_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Title = "Chọn file CSV";
                    dlg.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    dlg.Multiselect = false;

                    if (dlg.ShowDialog(this) != DialogResult.OK)
                        return;

                    string filePath = dlg.FileName;
                    if (!File.Exists(filePath))
                    {
                        XtraMessageBox.Show("File không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Đọc tất cả dòng
                    string[] lines = File.ReadAllLines(filePath, DetectEncoding(filePath));
                    if (lines.Length == 0)
                    {
                        XtraMessageBox.Show("File CSV rỗng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Parse header
                    var headerCells = ParseCsvLine(lines[0]);
                    if (headerCells.Count == 0)
                    {
                        XtraMessageBox.Show("Không đọc được tiêu đề cột trong file CSV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Map header -> alias
                    var aliasByIndex = new string[headerCells.Count];
                    for (int i = 0; i < headerCells.Count; i++)
                    {
                        aliasByIndex[i] = MapHeaderToAlias(headerCells[i]);
                    }

                    // Khởi tạo bảng dữ liệu với các cột alias chuẩn
                    DataTable dtAlias = new DataTable();
                    string[] standardCols = new[] { "tenbn", "sohoso", "idbn", "gioitinh", "diachi", "sodt", "para",
 "chandoan", "namsinh", "bacsilm", "datelm", "datenm", "mapap" };
                    foreach (var col in standardCols)
                    {
                        if (!dtAlias.Columns.Contains(col))
                            dtAlias.Columns.Add(col, typeof(string));
                    }
                    // thêm cột trạng thái
                    if (!dtAlias.Columns.Contains("_Status")) dtAlias.Columns.Add("_Status", typeof(string));

                    // Đổ dữ liệu
                    for (int r = 1; r < lines.Length; r++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[r]))
                            continue;
                        var cells = ParseCsvLine(lines[r]);
                        if (cells.Count == 0)
                            continue;

                        var row = dtAlias.NewRow();
                        for (int c = 0; c < cells.Count && c < aliasByIndex.Length; c++)
                        {
                            var alias = aliasByIndex[c];
                            if (string.IsNullOrEmpty(alias))
                                continue; // cột không quan tâm

                            row[alias] = cells[c]?.Trim();
                        }

                        bool hasAny = standardCols.Any(col =>
                        dtAlias.Columns.Contains(col) && !string.IsNullOrWhiteSpace(Convert.ToString(row[col])));
                        if (!hasAny)
                            continue;

                        // mặc định chưa nhận
                        row["_Status"] = "chưa nhận";
                        dtAlias.Rows.Add(row);
                    }

                    // Đánh dấu đã nhận bằng kiểm tra DB
                    CnPKham();
                    foreach (DataRow row in dtAlias.Rows)
                    {
                        if (IsCsvRowReceived(row))
                        {
                            row["_Status"] = "đã nhận";
                        }
                    }

                    AddDisplayColumnForAlias(dtAlias);

                    if (comBNNgoai != null)
                    {
                        comBNNgoai.Properties.DataSource = dtAlias;
                        comBNNgoai.Properties.ValueMember = dtAlias.Columns.Contains("idbn") ? "idbn" : (dtAlias.Columns.Contains("sohoso") ? "sohoso" : dtAlias.Columns[0].ColumnName);
                        comBNNgoai.Properties.DisplayMember = dtAlias.Columns.Contains("_Display") ? "_Display" : comBNNgoai.Properties.ValueMember;
                        // Attach row style coloring
                        AttachComBNNgoaiRowStyle();
                        try
                        {
                            comBNNgoai.Properties.NullText = "Chọn bệnh nhân (CSV)";
                            comBNNgoai.Properties.ImmediatePopup = true;
                        }
                        catch { }
                        try
                        {
                            comBNNgoai.ShowPopup();
                            btnTaoMoi_Click(sender, e);
                        }
                        catch { }
                        XtraMessageBox.Show($"Đã nạp {dtAlias.Rows.Count} dòng từ file CSV.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        XtraMessageBox.Show("Control comBNNgoai không tồn tại trên form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Lỗi khi đọc file CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra dòng CSV đã nhận trong DB: trùng SoHS/MaPAP, SoBN/MaBN, DienThoai/DT, NgayNhan/Ngày nhận mẫu
        private bool IsCsvRowReceived(DataRow row)
        {
            try
            {
                string sohs = Convert.ToString(row["sohoso"]);
                string mapap = Convert.ToString(row["mapap"]);
                string sobn = Convert.ToString(row["sohoso"]); // nếu CSV có cột riêng cho số biên nhận, map lại ở MapHeaderToAlias
                string mabn = Convert.ToString(row["idbn"]);
                string dt = Convert.ToString(row["sodt"]);
                string ngayNhan = Convert.ToString(row["datenm"]);
                string ngayLay = Convert.ToString(row["datelm"]);

                using (SqlCommand cmd = new SqlCommand("USP_CheckNhanMauPap_FromCsv", conpk))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SoHS", (object)sohs ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaPAP", (object)mapap ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoBN", (object)sobn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaBN", (object)mabn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DienThoai", (object)dt ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayNhan", (object)ngayNhan ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgayNhanMau", (object)ngayLay ?? DBNull.Value);
                    var outParam = new SqlParameter("@IsReceived", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outParam);
                    if (conpk.State != ConnectionState.Open) conpk.Open();
                    cmd.ExecuteNonQuery();
                    bool isReceived = false;
                    if (outParam.Value != null && outParam.Value != DBNull.Value)
                        isReceived = Convert.ToBoolean(outParam.Value);
                    return isReceived;
                }
            }
            catch
            {
                return false;
            }
        }

        private void btnTim_Click_1(object sender, EventArgs e)
        {
            LoadDanhSachTheoTrangThai();
        }

        private void radTrangThaiGetData_EditValueChanged(object sender, EventArgs e)
        {
            if (firtLoad)
                return;

            LoadDanhSachTheoTrangThai();
        }

        // Attach row style for comBNNgoai to color rows with _Status = 'đã nhận'
        private void AttachComBNNgoaiRowStyle()
        {
            try
            {
                var view = comBNNgoai.Properties.View as GridView;
                if (view == null) return;
                // Avoid multiple subscriptions
                view.RowCellStyle -= ComBNNgoaiView_RowCellStyle;
                view.RowCellStyle += ComBNNgoaiView_RowCellStyle;
            }
            catch { }
        }

        private void ComBNNgoaiView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                var view = sender as GridView;
                if (view == null) return;
                var row = view.GetDataRow(e.RowHandle);
                if (row == null) return;
                if (row.Table.Columns.Contains("_Status"))
                {
                    string status = Convert.ToString(row["_Status"]).Trim().ToLowerInvariant();
                    if (status == "đã nhận" || status == "da nhan")
                    {
                        e.Appearance.ForeColor = Color.Red;
                        e.Appearance.BackColor = Color.LightBlue;
                    }
                }
            }
            catch { }
        }

        // MISSING HELPERS RE-INTRODUCED (single definitions)
        private string SafeGet(DataRowView drv, string col)
        {
            try
            {
                if (drv == null || drv.Row == null)
                    return string.Empty;
                return drv.Row.Table.Columns.Contains(col) && drv[col] != DBNull.Value ? Convert.ToString(drv[col]) : string.Empty;
            }
            catch { return string.Empty; }
        }

        private void SafeAssignText(DataRowView dr, string columnName, TextEdit target)
        {
            try
            {
                if (target == null || dr == null || dr.Row == null) return;
                if (dr.Row.Table.Columns.Contains(columnName))
                {
                    var val = dr[columnName];
                    target.Text = val == DBNull.Value ? string.Empty : Convert.ToString(val);
                }
            }
            catch { }
        }

        public DateTime ConvertStringToDateTime(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString)) return DateTime.Now;
            DateTime dt;
            if (DateTime.TryParseExact(dateString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;
            string[] fmts = new[] { "dd/MM/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };
            foreach (var f in fmts)
            {
                if (DateTime.TryParseExact(dateString, f, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    return dt;
            }
            DateTime.TryParse(dateString, out dt);
            return dt == default(DateTime) ? DateTime.Now : dt;
        }

        private void TrySelectDoctorInComPTV(string doctorName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(doctorName) || comBSCD == null)
                    return;

                var dt = comBSCD.Properties.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    comBSCD.Text = doctorName;
                    return;
                }
                string valueMember = comBSCD.Properties.ValueMember;
                string displayMember = comBSCD.Properties.DisplayMember;
                var candidates = new List<string>();
                if (!string.IsNullOrWhiteSpace(displayMember) && dt.Columns.Contains(displayMember))
                    candidates.Add(displayMember);
                string[] commonNameCols = { "TenBS", "TenBacSi", "HoTen", "TenPTV", "HOTEN", "BacSi", "TenBacSy", "Ten", "TenNV", "TenNhanVien" };
                candidates.AddRange(commonNameCols.Where(c => dt.Columns.Contains(c)));
                candidates = candidates.Distinct().ToList();
                string needle = RemoveDiacritics(doctorName).ToLowerInvariant().Trim();
                DataRow matchRow = null;
                foreach (DataRow row in dt.Rows)
                {
                    foreach (var col in candidates)
                    {
                        string cell = Convert.ToString(row[col]);
                        if (string.IsNullOrWhiteSpace(cell)) continue;
                        string normCell = RemoveDiacritics(cell).ToLowerInvariant();
                        if (normCell.Contains(needle) || needle.Contains(normCell)) { matchRow = row; break; }
                    }
                    if (matchRow != null) break;
                }
                if (matchRow != null)
                {
                    if (!string.IsNullOrEmpty(valueMember) && dt.Columns.Contains(valueMember)) comBSCD.EditValue = matchRow[valueMember];
                    else if (!string.IsNullOrEmpty(displayMember) && dt.Columns.Contains(displayMember)) comBSCD.Text = Convert.ToString(matchRow[displayMember]);
                    else { var col = candidates.FirstOrDefault(); if (!string.IsNullOrEmpty(col)) comBSCD.Text = Convert.ToString(matchRow[col]); }
                }
                else
                {
                    comBSCD.EditValue = null;
                    var view = comBSCD.Properties.View as GridView;
                    if (view != null) { view.OptionsFind.AlwaysVisible = true; try { comBSCD.ShowPopup(); } catch { } view.FindFilterText = doctorName; }
                }
            }
            catch { }
        }

        private Encoding DetectEncoding(string path)
        {
            using (var reader = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                if (reader.Length >= 3)
                {
                    byte[] bom = new byte[3];
                    reader.Read(bom, 0, 3);
                    if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
                        return new UTF8Encoding(true);
                }
            }
            return new UTF8Encoding(false);
        }

        private List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            if (line == null) return result;
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else { inQuotes = !inQuotes; }
                }
                else if (ch == ',' && !inQuotes)
                {
                    result.Add(sb.ToString()); sb.Clear();
                }
                else { sb.Append(ch); }
            }
            result.Add(sb.ToString());
            return result;
        }

        private string MapHeaderToAlias(string header)
        {
            if (string.IsNullOrWhiteSpace(header)) return null;
            string norm = NormalizeHeader(header);
            var map = new Dictionary<string, string>
            {
                { "tenbenhnhan", "tenbn" },
                { "mapap", "sohoso" },
                { "gioitinh", "gioitinh" },
                { "diachi", "diachi" },
                { "dt", "sodt" },
                { "para", "para" },
                { "chandoan", "chandoan" },
                { "ns", "namsinh" },
                { "mabn", "idbn" },
                { "bacsycd", "bacsilm" },
                { "bacsychidin", "bacsilm" },
                { "ngaylaymau", "datelm" },
                { "ngaynhanmau", "datenm" },
                { "bacsydinh", "bacsilm" }
            };
            if (map.ContainsKey(norm)) return map[norm];
            if (norm.Replace(" ", "") == "mathinprep") return "sohoso";
            if (norm.Replace(" ", "") == "mabn") return "idbn";
            if (norm.Replace(" ", "") == "bacsycd") return "bacsilm";
            return null;
        }

        private string NormalizeHeader(string s)
        {
            s = (s ?? string.Empty).Trim().ToLowerInvariant();
            s = RemoveDiacritics(s);
            s = s.Replace("-", string.Empty).Replace("_", string.Empty).Replace("/", string.Empty).Replace("\\", string.Empty).Replace(" ", string.Empty);
            return s;
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();
            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    if (c == 'đ') { stringBuilder.Append('d'); }
                    else if (c == 'Đ') { stringBuilder.Append('D'); }
                    else stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        private DataTable LoadTableFromMdb(string mdbPath, string tableName)
        {
            string[] providers = new[]
            {
                $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={mdbPath};Persist Security Info=False;",
                $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbPath};Persist Security Info=False;"
            };
            foreach (var connStr in providers)
            {
                try
                {
                    using (var conn = new OleDbConnection(connStr))
                    using (var cmd = new OleDbCommand($"SELECT * FROM [{tableName}]", conn))
                    using (var da = new OleDbDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        conn.Open();
                        da.Fill(dt);
                        if (dt.Columns.Count > 0) return dt;
                    }
                }
                catch (Exception ex) { Debug.WriteLine($"OleDb provider failed: {ex.Message}"); }
            }
            return null;
        }

        private void EnsureDisplayColumns(DataTable dt)
        {
            try
            {
                if (dt == null) return;
                if (!dt.Columns.Contains("_Display")) dt.Columns.Add("_Display", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    string hoTen = SafeGet(row, "tenbn");
                    string namSinh = SafeGet(row, "namsinh");
                    string soBN = SafeGet(row, "sohoso");
                    string soHS = SafeGet(row, "idbn");
                    string soTB = SafeGet(row, "SoTieuBan");
                    string display = hoTen;
                    if (!string.IsNullOrWhiteSpace(namSinh)) display += $" ({namSinh})";
                    if (!string.IsNullOrWhiteSpace(soBN)) display += $" - BN:{soBN}";
                    else if (!string.IsNullOrWhiteSpace(soHS)) display += $" - HS:{soHS}";
                    if (!string.IsNullOrWhiteSpace(soTB)) display += $" - STB:{soTB}";
                    if (string.IsNullOrWhiteSpace(display)) display = row[0]?.ToString() ?? string.Empty;
                    row["_Display"] = display;
                }
            }
            catch (Exception ex) { Debug.WriteLine($"EnsureDisplayColumns error: {ex.Message}"); }
        }

        private string SafeGet(DataRow row, string col)
        {
            return row.Table.Columns.Contains(col) && row[col] != DBNull.Value ? row[col].ToString() : string.Empty;
        }

        private string FirstExistingColumn(DataTable dt, IEnumerable<string> candidates)
        {
            foreach (var c in candidates) { if (dt.Columns.Contains(c)) return c; }
            return null;
        }

        private void AddDisplayColumnForAlias(DataTable dt)
        {
            if (dt == null) return;
            if (!dt.Columns.Contains("_Display")) dt.Columns.Add("_Display", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                string ten = dt.Columns.Contains("tenbn") ? Convert.ToString(row["tenbn"]) : string.Empty;
                string ns = dt.Columns.Contains("namsinh") ? Convert.ToString(row["namsinh"]) : string.Empty;
                string id = dt.Columns.Contains("idbn") ? Convert.ToString(row["idbn"]) : string.Empty;
                string sohoso = dt.Columns.Contains("sohoso") ? Convert.ToString(row["sohoso"]) : string.Empty;
                string disp = ten;
                if (!string.IsNullOrWhiteSpace(ns)) disp += $" ({ns})";
                if (!string.IsNullOrWhiteSpace(id)) disp += $" - Mã BN:{id}";
                if (!string.IsNullOrWhiteSpace(sohoso)) disp += $" - Mã HS:{sohoso}";
                if (string.IsNullOrWhiteSpace(disp)) disp = !string.IsNullOrWhiteSpace(id) ? id : sohoso;
                row["_Display"] = disp;
            }
        }

        private void RefreshBenhNhanBySoTieuBan(string soTieuBan)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan) || conpk == null) return;
            try
            {
                DataTable dt = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(soTieuBan, conpk);
                if (dt == null || dt.Rows.Count == 0) return;
                var dr = dt.Rows[0];
                txtSoHS.Text = dr["SoHS"].ToString();
                txtIDChiDinh.Text = dr.Table.Columns.Contains("IDChiDinh")
                    ? Convert.ToString(dr["IDChiDinh"])
                    : string.Empty;
                txtIDChiTietChiDinh.Text = dr.Table.Columns.Contains("IDChiTietChiDinh")
                    ? Convert.ToString(dr["IDChiTietChiDinh"])
                    : string.Empty;
                _selectedSoNhapVien = dr.Table.Columns.Contains("sonhapvien")
                    ? Convert.ToString(dr["sonhapvien"])
                    : string.Empty;
                txtMaVaoVien.Text = _selectedSoNhapVien;
                txtSoPhieuYeuCau.Text = dr.Table.Columns.Contains("SoPhieuYeuCau")
                    ? Convert.ToString(dr["SoPhieuYeuCau"]) : string.Empty;
              
                txtHoTen.Text = dr["HoTen"].ToString();
                txtNS.Text = dr["NamSinh"].ToString();
                txtTuoi.Text = dr.Table.Columns.Contains("Tuoi")
                    ? Convert.ToString(dr["Tuoi"])
                    : string.Empty;
                lblGioi.Text = dr["GioiTinh"].ToString();
                txtSlgMau.Text = dr["SlgMau"].ToString();
                txtdiachi.Text = dr["DiaChi"].ToString();
                if (CanLoadReceivingField(txtViTriLayMau))
                    txtViTriLayMau.Text = dr.Table.Columns.Contains("ViTriLayMau")
                        ? Convert.ToString(dr["ViTriLayMau"])
                        : string.Empty;
                txtPara.Text = dr["Para"].ToString();
                radGioiTinh.EditValue = Uit.it_Parse.ToBoolean(dr["GioiTinh"]) ? 1 : 0;
                comDSDoiTac.EditValue = DefaultDoiTacId;
                if (dr["NgayLayMau"].ToString() != "")
                    datNgayLayMau.EditValue = DateTime.Parse(dr["NgayLayMau"].ToString());
                if (dr["NgayNhan"].ToString() != "")
                    datNgayNhanMau.EditValue = DateTime.Parse(dr["NgayNhan"].ToString());
                txtSoDT.Text = dr["DienThoai"].ToString();
                comDVGuiMau.EditValue = dr["IDDViGuiMau"].ToString();
                if (CanLoadReceivingField(comBSCD))
                    comBSCD.EditValue = string.IsNullOrWhiteSpace(Convert.ToString(dr["MaBacSiChiDinh"]))
                        ? null : (object)Convert.ToString(dr["MaBacSiChiDinh"]).Trim();
                if (CanLoadReceivingField(comDDCoDinh))
                    comDDCoDinh.EditValue = dr["DDCoDinhMau"].ToString();
                txtSoTieuBan.Text = dr["SoTieuBan"].ToString();
                txtChuanDoan.Text = dr["ChuanDoan"].ToString();
                _selectedLoaiDichVuId = dr.Table.Columns.Contains("IDLoai")
                    ? Uit.it_Parse.ToInteger(dr["IDLoai"])
                    : 0;
                _dangGanDichVu = true;
                try
                {
                    NapDanhSachDichVu(_selectedLoaiDichVuId);
                    comDichVu.EditValue = dr["DVuCode"].ToString();
                }
                finally
                {
                    _dangGanDichVu = false;
                }
                _previousDvCode = Convert.ToString(comDichVu.EditValue);
                lblDonGia.Text = Uit.it_Parse.ToInteger(dr["DonGia"].ToString()).ToString("#,#");
                LoadDichVuConV2(Convert.ToString(dr["SoTieuBan"]), false);
                if (CanLoadReceivingField(comNguoiNhan))
                    comNguoiNhan.EditValue = dr.Table.Columns.Contains("NguoiNhan")
                        ? Convert.ToString(dr["NguoiNhan"])
                        : string.Empty;
                if (CanLoadReceivingField(txtNguoiGuiMau))
                    txtNguoiGuiMau.Text = dr.Table.Columns.Contains("NguoiGuiMau")
                        ? Convert.ToString(dr["NguoiGuiMau"]) : string.Empty;
                if (CanLoadReceivingField(chkOngPhong))
                    SetOngPhong(dr.Table.Columns.Contains("OngPhong")
                        ? Convert.ToString(dr["OngPhong"]) : string.Empty);
                LoadGhiChuNoiBoNhanMau(Convert.ToString(dr["SoTieuBan"]));
                txtSlgLo.Text = dr.Table.Columns.Contains("SlgLo")
                    ? Convert.ToString(dr["SlgLo"])
                    : "0";
                _selectedHISChiDinhId = dr.Table.Columns.Contains("IDChiTietChiDinh")
                    ? Convert.ToInt64(dr["IDChiTietChiDinh"] == DBNull.Value
                        ? 0L
                        : dr["IDChiTietChiDinh"])
                    : 0L;
                _selectedHISOrderId = dr.Table.Columns.Contains("IDChiDinh")
                    ? Convert.ToInt64(dr["IDChiDinh"] == DBNull.Value ? 0L : dr["IDChiDinh"])
                    : 0L;
                _selectedCodeBenhPham = dr.Table.Columns.Contains("CodeBenhPham")
                    ? Convert.ToString(dr["CodeBenhPham"])
                    : string.Empty;
                if (dr.Table.Columns.Contains("IDMarker"))
                    SetSelectedMarkersByIDString(Convert.ToString(dr["IDMarker"]));
                CapNhatTrangThaiNutTheoHoSo();
            }
            catch { }
        }

        private DataRow FindServiceByCode(string code)
        {
            var table = comDichVu.Properties.DataSource as DataTable;
            if (table == null || !table.Columns.Contains("DVuCode")) return null;
            return table.AsEnumerable().FirstOrDefault(row =>
                string.Equals(Convert.ToString(row["DVuCode"]), code,
                    StringComparison.OrdinalIgnoreCase));
        }

        private void DichVu_RowClick(object sender, RowClickEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.RowHandle < 0 || firtLoad || _dangTaiDanhSach || _dangGanDichVu)
                return;
            var view = sender as GridView;
            DataRow service = view == null ? null : view.GetDataRow(e.RowHandle);
            if (service == null) return;
            string code = Convert.ToString(service["DVuCode"]);
            bool sameService = string.Equals(code, Convert.ToString(comDichVu.EditValue),
                StringComparison.OrdinalIgnoreCase);
            isChonLaiDVu = true;
            // Thay đổi giá trị đi qua luồng kiểm tra loại dịch vụ hiện có.
            comDichVu.EditValue = code;
            // Chọn lại cùng mã vẫn nạp cấu hình mới nhất qua cùng luồng kiểm tra/lỗi.
            if (sameService)
                comDichVu_EditValueChanged(comDichVu, EventArgs.Empty);
        }

        bool isChonLaiDVu = false;
        private void comDichVu_Click(object sender, EventArgs e)
        {
            isChonLaiDVu =true;
        }

        private void btnImportNhanBenh_Click(object sender, EventArgs e)
        {

        }

        private void groupControl2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtIDChiDinh_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
