using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Web.Script.Serialization; // Thêm tham chiếu System.Web.Extensions
using System.Collections.Generic;
using System.Drawing; // Để sử dụng Color
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;

namespace PathoSoft
{
    public partial class LogHistoryForm : XtraForm
    {
        /// <summary>
        /// get thong tin ket noi den database phKham
        /// </summary>
        public void getConnectString()
        {
            connectionString = DTO.PathoSoftDatabase.GetConnectionString();
            //_strConnectPK = _sConnection;//axEnCrypt1.DeCrypt(_sConnection, Uit.it_Conn.getPasswordString());
        }

        private string connectionString = "Your_Connection_String"; // Thay bằng chuỗi kết nối của bạn
        private DataTable logDataTable;
        private DataTable currentDataTable;
        private TextEdit txtSoTieuBan;
        private ComboBoxEdit cmbActionType;
        private DateEdit dtpStartDate;
        private DateEdit dtpEndDate;
        private GridControl gridLogs;
        private GridControl gridCurrentData;
        private RichTextBox rtbDetails;

        public LogHistoryForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            getConnectString();
            this.Text = "Lịch sử thay đổi GPB_KETQUAGPB";
            this.Size = new System.Drawing.Size(1000, 800); // Tăng chiều cao để chứa dữ liệu hiện tại

            // GroupControl cho bộ lọc
            GroupControl filterGroup = new GroupControl();
            filterGroup.Text = "Bộ lọc";
            filterGroup.Location = new System.Drawing.Point(10, 10);
            filterGroup.Size = new System.Drawing.Size(960, 100);

            LabelControl lblSoTieuBan = new LabelControl();
            lblSoTieuBan.Text = "Số tiêu bản:";
            lblSoTieuBan.Location = new System.Drawing.Point(10, 30);
            lblSoTieuBan.Size = new System.Drawing.Size(80, 20);

            txtSoTieuBan = new TextEdit();
            txtSoTieuBan.Name = "txtSoTieuBan";
            txtSoTieuBan.Location = new System.Drawing.Point(90, 30);
            txtSoTieuBan.Size = new System.Drawing.Size(150, 20);

            LabelControl lblActionType = new LabelControl();
            lblActionType.Text = "Loại thao tác:";
            lblActionType.Location = new System.Drawing.Point(250, 30);
            lblActionType.Size = new System.Drawing.Size(80, 20);

            cmbActionType = new ComboBoxEdit();
            cmbActionType.Name = "cmbActionType";
            cmbActionType.Location = new System.Drawing.Point(330, 30);
            cmbActionType.Size = new System.Drawing.Size(150, 20);
            cmbActionType.Properties.Items.AddRange(new object[] { "", "UPDATE", "DELETE" });

            LabelControl lblStartDate = new LabelControl();
            lblStartDate.Text = "Từ ngày:";
            lblStartDate.Location = new System.Drawing.Point(490, 30);
            lblStartDate.Size = new System.Drawing.Size(80, 20);

            dtpStartDate = new DateEdit();
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Location = new System.Drawing.Point(570, 30);
            dtpStartDate.Size = new System.Drawing.Size(150, 20);
            dtpStartDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";

            LabelControl lblEndDate = new LabelControl();
            lblEndDate.Text = "Đến ngày:";
            lblEndDate.Location = new System.Drawing.Point(730, 30);
            lblEndDate.Size = new System.Drawing.Size(80, 20);

            dtpEndDate = new DateEdit();
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Location = new System.Drawing.Point(810, 30);
            dtpEndDate.Size = new System.Drawing.Size(150, 20);
            dtpEndDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";

            SimpleButton btnFilter = new SimpleButton();
            btnFilter.Text = "Lọc";
            btnFilter.Location = new System.Drawing.Point(810, 60);
            btnFilter.Size = new System.Drawing.Size(75, 25);

            SimpleButton btnClearFilter = new SimpleButton();
            btnClearFilter.Text = "Xóa lọc";
            btnClearFilter.Location = new System.Drawing.Point(890, 60);
            btnClearFilter.Size = new System.Drawing.Size(75, 25);

            // GroupControl cho dữ liệu hiện tại
            GroupControl currentDataGroup = new GroupControl();
            currentDataGroup.Text = "Dữ liệu hiện tại";
            currentDataGroup.Location = new System.Drawing.Point(10, 120);
            currentDataGroup.Size = new System.Drawing.Size(960, 150);

            gridCurrentData = new GridControl();
            gridCurrentData.Name = "gridCurrentData";
            gridCurrentData.Location = new System.Drawing.Point(10, 20);
            gridCurrentData.Size = new System.Drawing.Size(940, 120);
            GridView gridViewCurrentData = new GridView(gridCurrentData);
            gridViewCurrentData.OptionsSelection.MultiSelect = false;
            gridCurrentData.MainView = gridViewCurrentData;
            

            // GroupControl cho danh sách log
            GroupControl logGroup = new GroupControl();
            logGroup.Text = "Danh sách log";
            logGroup.Location = new System.Drawing.Point(10, 280);
            logGroup.Size = new System.Drawing.Size(960, 200);

            gridLogs = new GridControl();
            gridLogs.Name = "gridLogs";
            gridLogs.Location = new System.Drawing.Point(10, 20);
            gridLogs.Size = new System.Drawing.Size(940, 170);
            GridView gridViewLogs = new GridView(gridLogs);
            gridViewLogs.OptionsSelection.MultiSelect = false;
            gridLogs.MainView = gridViewLogs;
            

            // GroupControl cho chi tiết thay đổi
            GroupControl detailsGroup = new GroupControl();
            detailsGroup.Text = "Chi tiết thay đổi";
            detailsGroup.Location = new System.Drawing.Point(10, 490);
            detailsGroup.Size = new System.Drawing.Size(960, 290);

            rtbDetails = new RichTextBox();
            rtbDetails.Name = "rtbDetails";
            rtbDetails.Location = new System.Drawing.Point(10, 20);
            rtbDetails.Size = new System.Drawing.Size(940, 260);
            rtbDetails.ReadOnly = true;

            // Thêm điều khiển
            filterGroup.Controls.AddRange(new Control[] { 
                lblSoTieuBan, txtSoTieuBan, lblActionType, cmbActionType, 
                lblStartDate, dtpStartDate, lblEndDate, dtpEndDate, 
                btnFilter, btnClearFilter 
            });
            currentDataGroup.Controls.Add(gridCurrentData);
            logGroup.Controls.Add(gridLogs);
            detailsGroup.Controls.Add(rtbDetails);
            this.Controls.AddRange(new Control[] { filterGroup, currentDataGroup, logGroup, detailsGroup });

            // Sự kiện
            btnFilter.Click += new EventHandler(BtnFilter_Click);
            btnClearFilter.Click += new EventHandler(BtnClearFilter_Click);
            gridViewLogs.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(GridViewLogs_FocusedRowChanged);
            this.Load += new EventHandler(LogHistoryForm_Load);
        }

        private void LogHistoryForm_Load(object sender, EventArgs e)
        {
            LoadCurrentData();
            LoadLogs();

        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadCurrentData();
            LoadLogs();
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            ClearFilter();
        }

        private void GridViewLogs_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DisplayChangeDetails();
        }

        private void LoadCurrentData()
        {
            try
            {
                currentDataTable = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_Get_GPB_KETQUAGPB_Current", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        string soTieuBan = string.IsNullOrEmpty(txtSoTieuBan.Text) ? null : txtSoTieuBan.Text.Trim();
                        cmd.Parameters.AddWithValue("@SoTieuBan", (object)soTieuBan ?? DBNull.Value);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(currentDataTable);
                        }

                        if (currentDataTable.Rows.Count == 0)
                        {
                            XtraMessageBox.Show("Không tìm thấy dữ liệu hiện tại với số tiêu bản: " + (soTieuBan ?? "Tất cả"), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                gridCurrentData.DataSource = null;
                gridCurrentData.DataSource = currentDataTable;

                GridView gridView = gridCurrentData.MainView as GridView;
                if (gridView != null)
                {
                    gridView.BestFitColumns();
                }
            }
            catch (SqlException sqlEx)
            {
                XtraMessageBox.Show("Lỗi SQL (Dữ liệu hiện tại): " + sqlEx.Message + "\nMã lỗi: " + sqlEx.Number, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tải dữ liệu hiện tại: " + ex.Message + "\nStackTrace: " + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLogs()
        {
            try
            {
                logDataTable = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_Get_GPB_KETQUAGPB_Log", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        string soTieuBan = string.IsNullOrEmpty(txtSoTieuBan.Text) ? null : txtSoTieuBan.Text.Trim();
                        string actionType = string.IsNullOrEmpty(cmbActionType.Text) ? null : cmbActionType.Text;
                        object startDate = dtpStartDate.EditValue == null ? DBNull.Value : (object)dtpStartDate.DateTime;
                        object endDate = dtpEndDate.EditValue == null ? DBNull.Value : (object)dtpEndDate.DateTime;

                        cmd.Parameters.AddWithValue("@SoTieuBan", (object)soTieuBan ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ActionType", (object)actionType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(logDataTable);
                        }

                        if (logDataTable.Rows.Count == 0)
                        {
                            XtraMessageBox.Show("Không tìm thấy dữ liệu log với bộ lọc hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                gridLogs.DataSource = null;
                gridLogs.DataSource = logDataTable;

                GridView gridView = gridLogs.MainView as GridView;
                if (gridView != null)
                {
                    gridView.BestFitColumns();
                }
            }
            catch (SqlException sqlEx)
            {
                XtraMessageBox.Show("Lỗi SQL (Log): " + sqlEx.Message + "\nMã lỗi: " + sqlEx.Number, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi tải dữ liệu log: " + ex.Message + "\nStackTrace: " + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFilter()
        {
            txtSoTieuBan.Text = "";
            cmbActionType.SelectedIndex = 0;
            dtpStartDate.EditValue = null;
            dtpEndDate.EditValue = null;
            LoadCurrentData();
            LoadLogs();
        }

        private void DisplayChangeDetails()
        {
            GridView gridView = gridLogs.MainView as GridView;
            if (gridView.FocusedRowHandle < 0) return;

            var row = gridView.GetRow(gridView.FocusedRowHandle) as DataRowView;
            if (row == null) return;

            string actionType = row["ActionType"].ToString();
            string soTieuBan = row["SoTieuBan"].ToString();
            string lan = row["Lan"].ToString();
            string dataOldJson = row["DataOld"].ToString();

            rtbDetails.Clear();

            try
            {
                var jss = new JavaScriptSerializer();
                var dataOld = jss.Deserialize<Dictionary<string, object>>(dataOldJson);

                if (actionType == "DELETE")
                {
                    rtbDetails.AppendText("Dữ liệu cũ (trước khi xóa):\n");
                    foreach (var kvp in dataOld)
                    {
                        // Tên trường màu xanh dương
                        rtbDetails.SelectionFont = new Font(rtbDetails.Font, FontStyle.Regular);
                        rtbDetails.SelectionColor = Color.Blue;
                        rtbDetails.AppendText("[" + kvp.Key + "]");

                        // Giá trị cũ màu đỏ cam
                        rtbDetails.SelectionFont = new Font(rtbDetails.Font, FontStyle.Regular);
                        rtbDetails.SelectionColor = Color.OrangeRed;
                        rtbDetails.AppendText(": " + (kvp.Value != null ? kvp.Value.ToString() : "NULL") + "\n");
                    }
                }
                else if (actionType == "UPDATE")
                {
                    Dictionary<string, object> dataCurrent = GetCurrentData(soTieuBan, lan);
                    rtbDetails.AppendText("So sánh dữ liệu (đỏ và đậm là các trường thay đổi):\n");

                    foreach (var kvp in dataOld)
                    {
                        string field = kvp.Key;
                        string oldValue = kvp.Value != null ? kvp.Value.ToString() : "NULL";
                        string currentValue = dataCurrent.ContainsKey(field) ? (dataCurrent[field] != null ? dataCurrent[field].ToString() : "NULL") : "Không tồn tại";

                        bool isChanged = oldValue != currentValue;
                        if (isChanged)
                        {
                            FontStyle fontStyle = isChanged ? FontStyle.Bold : FontStyle.Regular;

                            // Tên trường màu xanh dương
                            rtbDetails.SelectionFont = new Font(rtbDetails.Font, fontStyle);
                            rtbDetails.SelectionColor = Color.Blue;
                            rtbDetails.AppendText("[" + field + "]\n");

                            // Giá trị cũ màu đỏ cam
                            rtbDetails.SelectionFont = new Font(rtbDetails.Font, fontStyle);
                            rtbDetails.SelectionColor = Color.OrangeRed;
                            rtbDetails.AppendText(" Cũ: " + oldValue);

                            // Giá trị hiện tại màu xanh lá
                            rtbDetails.SelectionFont = new Font(rtbDetails.Font, fontStyle);
                            rtbDetails.SelectionColor = Color.Green;
                            rtbDetails.AppendText(" \n| Hiện tại: " + currentValue + "\n");
                        }
                    }

                    foreach (var kvp in dataCurrent)
                    {
                        if (!dataOld.ContainsKey(kvp.Key))
                        {
                            rtbDetails.SelectionFont = new Font(rtbDetails.Font, FontStyle.Bold);
                            rtbDetails.SelectionColor = Color.Red;
                            rtbDetails.AppendText("[" + kvp.Key + "] Cũ: Không tồn tại | Hiện tại: " + (kvp.Value != null ? kvp.Value.ToString() : "NULL") + "\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                rtbDetails.SelectionFont = new Font(rtbDetails.Font, FontStyle.Regular);
                rtbDetails.SelectionColor = Color.Black;
                rtbDetails.AppendText("Lỗi khi hiển thị chi tiết: " + ex.Message);
            }
        }

        private Dictionary<string, object> GetCurrentData(string soTieuBan, string lan)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM [dbo].[GPB_KETQUAGPB] WHERE [SoTieuBan] = @SoTieuBan AND [Lan] = @Lan";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SoTieuBan", soTieuBan);
                        cmd.Parameters.AddWithValue("@Lan", lan);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    result[reader.GetName(i)] = reader.GetValue(i);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi khi lấy dữ liệu hiện tại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return result;
        }
    }
}