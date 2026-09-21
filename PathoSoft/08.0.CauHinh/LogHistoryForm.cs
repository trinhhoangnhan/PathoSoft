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
        public LogHistoryForm()
        {
            InitializeComponent();
            getConnectString();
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
