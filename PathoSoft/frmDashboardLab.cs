using BUS;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmDashboardLab : XtraForm
    {
        public static string _strConnectPK;
        private SqlConnection conpk;
        private readonly Timer _refreshTimer = new Timer();
        private DataSet _dashboardData;

        public frmDashboardLab()
        {
            InitializeComponent();

            _refreshTimer.Interval = 60000;
            _refreshTimer.Tick += refreshTimer_Tick;
        }

        private void frmDashboardLab_Load(object sender, EventArgs e)
        {
            try
            {
                datTuNgay.EditValue = DateTime.Today;
                datDenNgay.EditValue = DateTime.Today;
                GetConnectStringPK();
                CnPKham();
                LoadPartners();
                chkAutoRefresh.Checked = true;
                _refreshTimer.Start();
                LoadDashboard();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Không tải được Dashboard LAB: " + ex.Message,
                    "Dashboard LAB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmDashboardLab_FormClosed(object sender, FormClosedEventArgs e)
        {
            _refreshTimer.Stop();
            _refreshTimer.Dispose();
            if (conpk != null)
            {
                try { conpk.Close(); } catch { }
                conpk.Dispose();
            }
        }

        private void GetConnectStringPK()
        {
            _strConnectPK = DTO.PathoSoftDatabase.GetConnectionString();
        }

        private void CnPKham()
        {
            if (string.IsNullOrWhiteSpace(_strConnectPK))
                GetConnectStringPK();

            if (conpk == null)
                conpk = Uit.it_Conn.getConnect(_strConnectPK);

            if (conpk.State == ConnectionState.Closed)
                conpk.Open();
        }

        private void LoadPartners()
        {
            CnPKham();
            DataTable dt = LabDashboardBUS.GetPartners(conpk);
            cboDoiTac.Properties.DataSource = dt;
            cboDoiTac.Properties.ValueMember = "IDDoiTac";
            cboDoiTac.Properties.DisplayMember = "TenDoiTac";
            cboDoiTac.Properties.NullText = "Tất cả đối tác";
            cboDoiTac.EditValue = 0;
        }

        private int? GetSelectedPartner()
        {
            int id;
            if (cboDoiTac.EditValue == null || !int.TryParse(cboDoiTac.EditValue.ToString(), out id) || id <= 0)
                return null;
            return id;
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            datTuNgay.EditValue = DateTime.Today;
            datDenNgay.EditValue = DateTime.Today;
            LoadDashboard();
        }

        private void btn7Ngay_Click(object sender, EventArgs e)
        {
            datTuNgay.EditValue = DateTime.Today.AddDays(-6);
            datDenNgay.EditValue = DateTime.Today;
            LoadDashboard();
        }

        private void cboDoiTac_EditValueChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && datTuNgay.EditValue != null && datDenNgay.EditValue != null)
                LoadDashboard();
        }

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked)
                _refreshTimer.Start();
            else
                _refreshTimer.Stop();
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked && btnTaiDuLieu.Enabled)
                LoadDashboard(false);
        }

        private void LoadDashboard(bool showError = true)
        {
            try
            {
                if (datTuNgay.EditValue == null || datDenNgay.EditValue == null)
                    return;

                DateTime tuNgay = Convert.ToDateTime(datTuNgay.EditValue).Date;
                DateTime denNgay = Convert.ToDateTime(datDenNgay.EditValue).Date;

                btnTaiDuLieu.Enabled = false;
                Cursor = Cursors.WaitCursor;
                CnPKham();

                _dashboardData = LabDashboardBUS.GetDashboard(tuNgay, denNgay, GetSelectedPartner(), conpk);
                BindDashboard(_dashboardData);
                lblCapNhat.Text = "Cập nhật lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                lblCapNhat.Text = "Cập nhật lỗi: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                if (showError)
                {
                    XtraMessageBox.Show("Lỗi tải Dashboard LAB: " + ex.Message,
                        "Dashboard LAB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                Cursor = Cursors.Default;
                btnTaiDuLieu.Enabled = true;
            }
        }

        private void BindDashboard(DataSet ds)
        {
            if (ds == null || ds.Tables.Count < 6)
                throw new InvalidOperationException("Stored procedure Dashboard không trả đủ 6 result set.");

            DataTable kpi = ds.Tables[0];
            DataRow row = kpi.Rows.Count > 0 ? kpi.Rows[0] : null;

            SetKpi(lblKpiChuaXacNhan, row, "ChuaXacNhan", "0");
            SetKpi(lblKpiNhanMau, row, "TongNhanMau", "0");
            SetKpi(lblKpiDaNhapKQ, row, "DaNhapKetQua", "0");
            SetKpi(lblKpiDaKetLuan, row, "DaKetLuan", "0");
            SetKpi(lblKpiDaPhatHanh, row, "DaPhatHanh", "0");
            SetKpi(lblKpiChuaKetLuan, row, "ChuaKetLuan", "0");
            SetKpi(lblKpiQuaHan, row, "QuaHan", "0");
            SetKpi(lblKpiTyLeKetLuan, row, "TyLeKetLuan", "0", "%");
            SetKpi(lblKpiTAT, row, "TATTrungBinhNgay", "0", " ngày");
            SetKpi(lblKpiDaiThe, row, "DaMoTaDaiThe", "0");
            SetKpi(lblKpiBlock, row, "TongBlock", "0");
            SetKpi(lblKpiSLA, row, "ChuaCauHinhSLA", "0");

            int warningCount = 0;
            if (ds.Tables[5] != null)
                warningCount = ds.Tables[5].Rows.Count;
            tabCanhBao.Text = string.Format("Cảnh báo dữ liệu ({0:N0})", warningCount);

            gridBacklog.DataSource = ds.Tables[4];
            gridDichVu.DataSource = ds.Tables[2];
            gridDoiTac.DataSource = ds.Tables[3];
            gridCanhBao.DataSource = ds.Tables[5];

            gvBacklog.BestFitColumns();
            gvDichVu.BestFitColumns();
            gvDoiTac.BestFitColumns();
            gvCanhBao.BestFitColumns();

            BuildTrendChart(ds.Tables[1]);
            BuildStatusChart(row);
        }

        private static void SetKpi(LabelControl label, DataRow row, string columnName, string defaultValue, string suffix = "")
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                label.Text = defaultValue + suffix;
                return;
            }

            object value = row[columnName];
            decimal d;
            if (decimal.TryParse(Convert.ToString(value), out d))
            {
                string format = (d == Math.Truncate(d)) ? "N0" : "N2";
                label.Text = d.ToString(format) + suffix;
            }
            else
            {
                label.Text = Convert.ToString(value) + suffix;
            }
        }

        private void BuildTrendChart(DataTable dt)
        {
            chartXuHuong.Series.Clear();
            chartXuHuong.Titles.Clear();
            chartXuHuong.Titles.Add(new ChartTitle { Text = "Xu hướng theo ngày nhận mẫu" });

            Series sNhan = CreateLineSeries("Nhận mẫu", ViewType.Line);
            Series sKQ = CreateLineSeries("Đã nhập KQ", ViewType.Line);
            Series sKL = CreateLineSeries("Đã kết luận", ViewType.Line);
            Series sQH = CreateLineSeries("Quá hạn", ViewType.Line);

            foreach (DataRow r in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(r["Ngay"]);
                sNhan.Points.Add(new SeriesPoint(ngay, Convert.ToDouble(r["NhanMau"])));
                sKQ.Points.Add(new SeriesPoint(ngay, Convert.ToDouble(r["DaNhapKetQua"])));
                sKL.Points.Add(new SeriesPoint(ngay, Convert.ToDouble(r["DaKetLuan"])));
                sQH.Points.Add(new SeriesPoint(ngay, Convert.ToDouble(r["QuaHan"])));
            }

            chartXuHuong.Series.AddRange(new[] { sNhan, sKQ, sKL, sQH });
            chartXuHuong.Legend.Visibility = DefaultBoolean.True;

            XYDiagram diagram = chartXuHuong.Diagram as XYDiagram;
            if (diagram != null)
            {
                diagram.AxisX.Label.TextPattern = "{A:dd/MM}";
                diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
                diagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
            }
        }

        private static Series CreateLineSeries(string name, ViewType viewType)
        {
            Series s = new Series(name, viewType);
            s.ArgumentScaleType = ScaleType.DateTime;
            s.LabelsVisibility = DefaultBoolean.False;
            return s;
        }

        private void BuildStatusChart(DataRow kpi)
        {
            chartTrangThai.Series.Clear();
            chartTrangThai.Titles.Clear();
            chartTrangThai.Titles.Add(new ChartTitle { Text = "Cơ cấu trạng thái ca nhận" });

            int total = GetInt(kpi, "TongNhanMau");
            int published = GetInt(kpi, "DaPhatHanh");
            int concluded = GetInt(kpi, "DaKetLuan");
            int result = GetInt(kpi, "DaNhapKetQua");

            int daPhatHanh = published;
            int ketLuanChuaPH = Math.Max(0, concluded - published);
            int kqChuaKL = Math.Max(0, result - concluded);
            int chuaKQ = Math.Max(0, total - result);

            Series s = new Series("Trạng thái", ViewType.Doughnut);
            s.Points.Add(new SeriesPoint("Chưa nhập KQ", chuaKQ));
            s.Points.Add(new SeriesPoint("KQ chưa kết luận", kqChuaKL));
            s.Points.Add(new SeriesPoint("Kết luận chưa PH", ketLuanChuaPH));
            s.Points.Add(new SeriesPoint("Đã phát hành", daPhatHanh));
            s.Label.TextPattern = "{A}: {V:N0}";
            s.LegendTextPattern = "{A}: {V:N0}";
            chartTrangThai.Series.Add(s);
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0;
            int n;
            return int.TryParse(Convert.ToString(row[columnName]), out n) ? n : 0;
        }

        private void gvBacklog_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;
            GridView view = sender as GridView;
            if (view == null) return;

            int isOverdue = ConvertToInt(view.GetRowCellValue(e.RowHandle, "IsOverdue"));
            int hasResult = ConvertToInt(view.GetRowCellValue(e.RowHandle, "HasResult"));

            if (isOverdue == 1)
            {
                e.Appearance.BackColor = Color.MistyRose;
                e.Appearance.ForeColor = Color.DarkRed;
                e.HighPriority = true;
            }
            else if (hasResult == 1)
            {
                e.Appearance.BackColor = Color.LemonChiffon;
                e.HighPriority = true;
            }
        }

        private static int ConvertToInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            int n;
            return int.TryParse(Convert.ToString(value), out n) ? n : 0;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            GridView view = GetActiveGridView();
            if (view == null)
            {
                XtraMessageBox.Show("Tab hiện tại không có dữ liệu dạng lưới để xuất.", "Dashboard LAB");
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                dlg.FileName = "Dashboard_LAB_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                view.GridControl.ExportToXlsx(dlg.FileName);
                XtraMessageBox.Show("Đã xuất: " + dlg.FileName, "Dashboard LAB");
            }
        }

        private GridView GetActiveGridView()
        {
            if (tabChiTiet.SelectedTabPage == tabTonDong) return gvBacklog;
            if (tabChiTiet.SelectedTabPage == tabDichVu) return gvDichVu;
            if (tabChiTiet.SelectedTabPage == tabDoiTac) return gvDoiTac;
            if (tabChiTiet.SelectedTabPage == tabCanhBao) return gvCanhBao;
            return null;
        }
    }
}
