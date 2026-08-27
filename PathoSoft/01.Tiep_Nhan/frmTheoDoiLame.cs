using BUS;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb; // Added for reading MDB files
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq; // Added for filtering
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraCharts;

namespace PathoSoft
{
    public partial class frmTheoDoiLame : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public frmTheoDoiLame()
        {
            InitializeComponent();
            initControl(this);
            // Đăng ký sự kiện tô màu dòng
            griddsBenhNhan.RowCellStyle += griddsBenhNhan_RowCellStyle;
            // Đăng ký sự kiện click dòng để lọc theo StatusTraKQ
            griddsBenhNhan.RowClick += griddsBenhNhan_RowClick;
        }

        public frmTheoDoiLame(int sel)
        {
            InitializeComponent();
            initControl(this);
            select = sel;
            griddsBenhNhan.RowCellStyle += griddsBenhNhan_RowCellStyle;
            griddsBenhNhan.RowClick += griddsBenhNhan_RowClick;
        }
        private int select;
        private static string strPathHinh = "";
        private bool firtLoad = true;//flag danh dau lau dau tien load len
        private int[] dataRes = new int[3];
        int maxSoXanh;
        public static string _strConnectPK;
        SqlConnection conpk;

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

        private void initControl(Control ctrl)
        {
            // Bỏ qua điều kiểm trừ khi nó là TextBox.
            if (ctrl.Tag == "text")
            {
                ctrl.Text = ".";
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

        private DataTable getDSBenhNhan(int nLoaiBN, int bTinhTrang)
        {
            DataTable dtKQ = new DataTable();
            GetThongTinSearchDTO tt = new GetThongTinSearchDTO();
            tt.STuNgay = DateTime.Parse(datTuNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDenNgay = DateTime.Parse(datDenNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDichVu = ""; 
            tt.BTinhTrang = bTinhTrang;

            dtKQ = GetThongTinSearchBUS.getDataTheoDoiLame(tt.STuNgay, tt.SDenNgay, conpk);

            // Đảm bảo cột StatusTraKQ tồn tại (ẩn nếu cần)
            if (griddsBenhNhan.Columns["StatusTraKQ"] == null && dtKQ.Columns.Contains("StatusTraKQ"))
            {
                var colStatus = new DevExpress.XtraGrid.Columns.GridColumn()
                {
                    FieldName = "StatusTraKQ",
                    Name = "gridColumnStatusTraKQ",
                    Visible = false
                };
                griddsBenhNhan.Columns.Add(colStatus);
            }
            return dtKQ;
        }

        DataRow drForcus;

        public string Right(string value, int length)
        {
            return value.Substring(value.Length - length);
        }

        private NhanVienService_BUS bll = new NhanVienService_BUS();
        private void frmMain_Load(object sender, EventArgs e)
        {
            CnPKham();
            datTuNgay.DateTime = DateTime.Now.Date;
            datDenNgay.DateTime = DateTime.Now.Date;
            firtLoad = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string uriString = "";
        public string urlLogin = "";
        public string urlService = "";
        string UUID = "";
        private DataTable _data;

        private void btnTim_Click(object sender, EventArgs e)
        {
            _data = new DataTable();
            CnPKham();
            int loaiBenh =1; 
            int tinhTrang =2;
            _data = getDSBenhNhan(loaiBenh, tinhTrang);
            gridMain.DataSource = _data; // dữ liệu gốc

            // Xóa mọi lọc trước đó (nếu đã lọc bằng RowClick)
            if (_data.DefaultView != null)
                _data.DefaultView.RowFilter = string.Empty;

            ComputeMetrics();
        }

        private int SafeInt(DataRow r, string col)
        {
            if (!_data.Columns.Contains(col) || r[col] == DBNull.Value) return -999;
            int v; return int.TryParse(r[col].ToString(), out v) ? v : -999;
        }
        private void ComputeMetrics()
        {
            int tong = _data.Rows.Count;
            int chuaKQ = _data.AsEnumerable().Count(r => SafeInt(r, "bKetQua1") == 0);
            int daKQ = _data.AsEnumerable().Count(r => SafeInt(r, "bKetQua1") == 1);
            int quaHanChuaKQ = _data.AsEnumerable().Count(r => SafeInt(r, "StatusTraKQ") == 9); // quá hạn chưa trả
            int traTre = _data.AsEnumerable().Count(r => SafeInt(r, "StatusTraKQ") == 8); // đã trả trễ

            lblTongMau.Text = $"Tổng mẫu đã nhận: {tong}";
            lblChuaKQ.Text = $"Mẫu chưa có KQ: {chuaKQ}";
            lblDaKQ.Text = $"Mẫu đã có KQ: {daKQ}";
            lblQuaHanChuaKQ.Text = $"Mẫu quá hạn chưa KQ: {quaHanChuaKQ}";
            lblTraTre.Text = $"Mẫu trả KQ trễ: {traTre}";

            UpdateChart(tong, chuaKQ, daKQ, quaHanChuaKQ, traTre);
        }

        private void UpdateChart(int tong, int chuaKQ, int daKQ, int quaHanChuaKQ, int traTre)
        {
            if (chartTrangThai == null) return;
            chartTrangThai.Series.Clear();

            var seriesPie = new Series("Phân bố trạng thái", ViewType.Pie);
            seriesPie.Points.Add(new SeriesPoint("Chưa có KQ", chuaKQ));
            seriesPie.Points.Add(new SeriesPoint("Đã có KQ", daKQ));
            seriesPie.Points.Add(new SeriesPoint("Quá hạn chưa KQ", quaHanChuaKQ));
            seriesPie.Points.Add(new SeriesPoint("Trả KQ trễ", traTre));
            chartTrangThai.Series.Add(seriesPie);
            ((PieSeriesLabel)seriesPie.Label).TextPattern = "{A}: {VP:p0}";
            ((PieSeriesView)seriesPie.View).ExplodeMode = PieExplodeMode.MaxValue;

            chartTrangThai.Titles.Clear();
            chartTrangThai.Titles.Add(new ChartTitle() { Text = $"Tổng mẫu: {tong}" });

            // Bar chart
            chartBar.Series.Clear();
            var seriesBar = new Series("Số lượng", ViewType.Bar);
            seriesBar.Points.Add(new SeriesPoint("Chưa KQ", chuaKQ));
            seriesBar.Points.Add(new SeriesPoint("Đã KQ", daKQ));
            seriesBar.Points.Add(new SeriesPoint("Quá hạn chưa KQ", quaHanChuaKQ));
            seriesBar.Points.Add(new SeriesPoint("Trả KQ trễ", traTre));
            chartBar.Series.Add(seriesBar);
            chartBar.Titles.Clear();
            chartBar.Titles.Add(new ChartTitle() { Text = "Thống kê số lượng" });
            ((XYDiagram)chartBar.Diagram).AxisY.NumericScaleOptions.AutoGrid = false;
        }

        public static void DanhSoThuTu(RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator)
            {
                if (e.RowHandle <0)
                    e.Info.DisplayText = "";
                else
                    e.Info.DisplayText = (e.RowHandle +1).ToString();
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            string fileName = "";
            SaveFileDialog oSaveFileDialog = new SaveFileDialog();
            oSaveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
            if (oSaveFileDialog.ShowDialog() == DialogResult.OK)
            {
                fileName = oSaveFileDialog.FileName;
                gridMain.ExportToXlsx(fileName);
            }
        }

        private void gridMain_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                var view = griddsBenhNhan; // main view
                int rowHandle = view.FocusedRowHandle;
                if (rowHandle <0) return;

                // Lấy SoTieuBan & IDLoai từ datasource
                object soTieuBanObj = view.GetRowCellValue(rowHandle, "SoTieuBan");
                object idLoaiObj = view.GetRowCellValue(rowHandle, "IDLoai");
                if (soTieuBanObj == null || soTieuBanObj == DBNull.Value) return;
                string soTieuBan = soTieuBanObj.ToString();
                int idLoai =0;
                if (idLoaiObj != null && idLoaiObj != DBNull.Value)
                    int.TryParse(idLoaiObj.ToString(), out idLoai);

                // Mặc định nếu không lấy được IDLoai thì mở GPB
                Form frmKQ = null; // Khởi tạo null để tránh lỗi CS0165
                if (idLoai == hensu.PAP)
                {
                    frmKQ = new frmKQTeBaoPAP(soTieuBan);
                    
                }
                else if (idLoai == hensu.FNA)
                {
                    frmKQ = new frmKetQuaFNA(soTieuBan);
                    
                }
                else
                {
                    frmKQ = new frmKetQuaGPB(soTieuBan);
                    //((frmKetQuaGPB)frmKQ).LoadSoTieuBanAndGo(soTieuBan);
                }
                if (frmKQ != null)
                    frmKQ.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo");
            }
        }

        // Lọc danh sách theo StatusTraKQ khi click dòng
        private void griddsBenhNhan_RowClick(object sender, RowClickEventArgs e)
        {
            if (e.RowHandle <0) return;
            var view = sender as GridView;
            if (view == null) return;
            object val = view.GetRowCellValue(e.RowHandle, "StatusTraKQ");
            int status;
            if (val == null || val == DBNull.Value || !int.TryParse(val.ToString(), out status)) return;
            ApplyStatusFilter(status);
        }

        // Áp dụng lọc theo trạng thái
        private void ApplyStatusFilter(int status)
        {
            if (_data == null) return;
            // Nếu muốn hiển thị lại toàn bộ khi click vào trạng thái đang lọc, có thể toggle
            //Ở đây: luôn lọc theo trạng thái mới
            _data.DefaultView.RowFilter = $"StatusTraKQ = {status}";
            gridMain.DataSource = _data.DefaultView;
        }

        // Sự kiện tô màu theo StatusTraKQ
        private void griddsBenhNhan_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            var view = sender as GridView;
            if (view == null || e.RowHandle <0) return;
            if (view.Columns["StatusTraKQ"] == null) return; // cột chưa có

            object val = view.GetRowCellValue(e.RowHandle, "StatusTraKQ");
            if (val == null || val == DBNull.Value) return;
            int status;
            if (!int.TryParse(val.ToString(), out status)) return;

            // Mặc định không thay đổi cho status =1
            Color pastelOrange = Color.FromArgb(255,223,186); // cam nhạt
            Color pastelRed = Color.FromArgb(255,199,199); // đỏ nhạt
            Color grayBg = Color.FromArgb(224,224,224);

            switch (status)
            {
                case -1: // Chưa setting số ngày trả KQ
                    e.Appearance.BackColor = grayBg;
                    e.Appearance.ForeColor = Color.Black;
                    break;
                case 5: // Đã trả kết quả đúng hạn
                    e.Appearance.ForeColor = Color.Blue;
                    break;
                case 6: // Đã trả kết quả sớm
                    e.Appearance.ForeColor = Color.Green;
                    break;
                case 7: // Phải trả kết quả trong ngày hôm nay
                    e.Appearance.BackColor = pastelOrange;
                    e.Appearance.ForeColor = Color.Black;
                    break;
                case 8: // Đã trả kết quả trễ hạn
                    e.Appearance.BackColor = pastelRed;
                    e.Appearance.ForeColor = Color.Black;
                    break;
                case 9: // Trễ hạn trả kết quả
                    e.Appearance.BackColor = pastelRed;
                    e.Appearance.ForeColor = Color.Blue;
                    break;
                // case1: giữ nguyên
            }
        }
    }
}