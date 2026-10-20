// File: PathoSoft/01.0.TiepNhan/frmImportDSNhanMau.cs
// Version: v2026.10.18.1
// Updated: 2026-10-18
// Changes: Load active HIS services for import without requiring configured partner prices.

using BUS;
using DevExpress.XtraEditors;
using DTO;
using PathoSoft.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmImportDSNhanMau : XtraForm
    {
        private string _connectionString;
        private SpreadsheetImportFile _importFile;
        private BindingList<GPBDSYeuCauDichVuImportRowDTO> _processedRows;

        // Danh mục dùng cho SearchLookUpEdit ở tab Dữ liệu tiền xử lý.
        // Giá trị thực tế lưu trên DTO là mã (DVuCode / MaDonVi / ptvid),
        // còn Grid hiển thị tên thông qua DisplayMember của RepositoryItemSearchLookUpEdit.
        private DataTable _lookupDichVu;
        private DataTable _lookupDonViGuiMau;
        private DataTable _lookupBacSiChiDinh;
        private bool _loadingLookupData;

        public frmImportDSNhanMau()
        {
            InitializeComponent();
        }

        public frmImportDSNhanMau(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
        }

        private void frmImportDSNhanMau_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureConnectionString();
                LoadDoiTac();
                if (_lookupDichVu == null || _lookupBacSiChiDinh == null)
                    LoadLookupData();
                SetInitialState();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Không thể khởi tạo màn hình import: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureConnectionString()
        {
            if (!string.IsNullOrWhiteSpace(_connectionString)) return;
            _connectionString = DTO.PathoSoftDatabase.GetConnectionString();
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Không lấy được chuỗi kết nối ConnectPhkham.");
        }

        private void LoadDoiTac()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(connection);
            }

            comDSDoiTac.Properties.DisplayMember = "TenDoiTac";
            comDSDoiTac.Properties.ValueMember = "IDDoiTac";
            comDSDoiTac.EditValue = 100;
        }

        private void LoadLookupData()
        {
            if (_loadingLookupData || string.IsNullOrWhiteSpace(_connectionString))
                return;

            _loadingLookupData = true;
            try
            {
                int idDoiTac = GetSelectedDoiTac() ?? 100;

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Dịch vụ: lấy đúng nguồn như comDichVu của frmTiepNhan.
                    _lookupDichVu = DichVuConV2BUS.GetDichVuGoc(idDoiTac, false, connection)
                        ?? new DataTable();

                    // Bác sĩ: lấy đúng nguồn như comPTV của frmTiepNhan.
                    _lookupBacSiChiDinh = GetThongTinSearchBUS.GetDsBSi_ALLBV(connection)
                        ?? new DataTable();

                    // Đơn vị gửi mẫu: lấy đúng nguồn và logic lọc như comDVGuiMau.
                    DataTable allDonVi = DonVi_BUS.GetDonViByDoiTac(idDoiTac, connection);
                    _lookupDonViGuiMau = BuildDonViGuiMauLookup(allDonVi);
                }

                repoDichVu.DataSource = _lookupDichVu;
                repoDonViGuiMau.DataSource = _lookupDonViGuiMau;
                repoBacSiChiDinh.DataSource = _lookupBacSiChiDinh;

                if (_processedRows != null && _processedRows.Count > 0)
                {
                    ResolveLookupSelections(_processedRows);
                    GPBDSYeuCauDichVuImportBUS.ValidateProcessedRows(_processedRows.ToList());
                    ApplyLookupValidation(_processedRows);
                    gridProcessed.RefreshDataSource();
                    viewProcessed.RefreshData();
                }
            }
            finally
            {
                _loadingLookupData = false;
            }
        }

        private static DataTable BuildDonViGuiMauLookup(DataTable source)
        {
            if (source == null)
                return new DataTable();

            if (!source.Columns.Contains("LoaiDV"))
                return source.Copy();

            // Giống frmTiepNhan:
            // - ưu tiên LoaiDV = 102 (đơn vị vừa chỉ định vừa gửi mẫu);
            // - nếu không có thì dùng LoaiDV = 100 (đơn vị gửi mẫu).
            DataRow[] rows = source.Select("LoaiDV = 102");
            if (rows.Length == 0)
                rows = source.Select("LoaiDV = 100");

            return rows.Length > 0 ? rows.CopyToDataTable() : source.Clone();
        }

        private void comDSDoiTac_EditValueChanged(object sender, EventArgs e)
        {
            if (_loadingLookupData)
                return;

            try
            {
                LoadLookupData();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Không thể tải lại danh mục dịch vụ/đơn vị gửi mẫu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Chuyển dữ liệu text đọc từ Excel/CSV sang đúng mã danh mục để các SearchLookUpEdit
        /// hiển thị được tên và khi import sử dụng chính mã đã chọn.
        /// </summary>
        private void ResolveLookupSelections(IEnumerable<GPBDSYeuCauDichVuImportRowDTO> rows)
        {
            if (rows == null)
                return;

            foreach (GPBDSYeuCauDichVuImportRowDTO item in rows)
            {
                item.ChiDinh = ResolveLookupValue(
                    _lookupDichVu,
                    item.ChiDinh,
                    "DVuCode",
                    "TenDVu",
                    "TenDVuFull");

                item.DonViGuiMau = ResolveLookupValue(
                    _lookupDonViGuiMau,
                    item.DonViGuiMau,
                    "MaDonVi",
                    "TenDonVi");

                item.BacSiChiDinh = ResolveLookupValue(
                    _lookupBacSiChiDinh,
                    item.BacSiChiDinh,
                    "ptvid",
                    "MaBSi",
                    "HoTen");
            }
        }

        private static string ResolveLookupValue(
            DataTable table,
            string input,
            string valueColumn,
            params string[] displayColumns)
        {
            if (string.IsNullOrWhiteSpace(input) || table == null || table.Rows.Count == 0)
                return string.IsNullOrWhiteSpace(input) ? null : input.Trim();

            string value = input.Trim();

            foreach (DataRow row in table.Rows)
            {
                if (table.Columns.Contains(valueColumn)
                    && string.Equals(
                        Convert.ToString(row[valueColumn]).Trim(),
                        value,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Convert.ToString(row[valueColumn]).Trim();
                }
            }

            foreach (DataRow row in table.Rows)
            {
                foreach (string displayColumn in displayColumns)
                {
                    if (!table.Columns.Contains(displayColumn))
                        continue;

                    string display = Convert.ToString(row[displayColumn]).Trim();
                    if (string.Equals(display, value, StringComparison.OrdinalIgnoreCase))
                        return Convert.ToString(row[valueColumn]).Trim();
                }
            }

            // Hỗ trợ dữ liệu dạng "MÃ - Tên" hoặc "MÃ: Tên" từ các file cũ.
            foreach (DataRow row in table.Rows)
            {
                string code = table.Columns.Contains(valueColumn)
                    ? Convert.ToString(row[valueColumn]).Trim()
                    : string.Empty;

                if (code.Length > 0
                    && (value.StartsWith(code + " - ", StringComparison.OrdinalIgnoreCase)
                        || value.StartsWith(code + ":", StringComparison.OrdinalIgnoreCase)))
                {
                    return code;
                }
            }

            return value;
        }

        private static bool LookupContains(DataTable table, string value, string valueColumn)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            if (table == null || table.Rows.Count == 0 || !table.Columns.Contains(valueColumn))
                return false;

            string search = value.Trim();
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(
                    Convert.ToString(row[valueColumn]).Trim(),
                    search,
                    StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static bool IsLookupValidationError(string error)
        {
            return string.Equals(error, "Dịch vụ chỉ định chưa được chọn đúng từ danh mục", StringComparison.OrdinalIgnoreCase)
                || string.Equals(error, "Đơn vị gửi mẫu chưa được chọn đúng từ danh mục", StringComparison.OrdinalIgnoreCase)
                || string.Equals(error, "Bác sĩ chỉ định chưa được chọn đúng từ danh mục", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyLookupValidation(IList<GPBDSYeuCauDichVuImportRowDTO> rows)
        {
            if (rows == null)
                return;

            foreach (GPBDSYeuCauDichVuImportRowDTO item in rows)
            {
                var errors = new List<string>();

                if (!string.IsNullOrWhiteSpace(item.TrangThaiTienXuLy))
                    errors.AddRange(item.TrangThaiTienXuLy
                        .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => x.Length > 0 && !IsLookupValidationError(x)));

                if (!string.IsNullOrWhiteSpace(item.ChiDinh)
                    && !LookupContains(_lookupDichVu, item.ChiDinh, "DVuCode"))
                {
                    errors.Add("Dịch vụ chỉ định chưa được chọn đúng từ danh mục");
                }

                if (!string.IsNullOrWhiteSpace(item.DonViGuiMau)
                    && !LookupContains(_lookupDonViGuiMau, item.DonViGuiMau, "MaDonVi"))
                {
                    errors.Add("Đơn vị gửi mẫu chưa được chọn đúng từ danh mục");
                }

                if (!string.IsNullOrWhiteSpace(item.BacSiChiDinh)
                    && !LookupContains(_lookupBacSiChiDinh, item.BacSiChiDinh, "ptvid"))
                {
                    errors.Add("Bác sĩ chỉ định chưa được chọn đúng từ danh mục");
                }

                // Dịch vụ là trường bắt buộc: ngoài kiểm tra BUS, bắt buộc phải là mã
                // nằm trong danh mục dịch vụ hiện hành của đối tác đang chọn.
                if (string.IsNullOrWhiteSpace(item.ChiDinh))
                {
                    if (!errors.Any(x => x.IndexOf("Thiếu dịch vụ", StringComparison.OrdinalIgnoreCase) >= 0))
                        errors.Add("Thiếu dịch vụ chỉ định/mã dịch vụ");
                }

                errors = errors.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                item.TrangThaiTienXuLy = errors.Count == 0
                    ? null
                    : string.Join("; ", errors.ToArray());
                item.TrangThaiImport = errors.Count == 0
                    ? "Sẵn sàng import"
                    : "Lỗi tiền xử lý: " + item.TrangThaiTienXuLy;
            }
        }

        private void SetInitialState()
        {
            btnTienXuLy.Enabled = false;
            btnImport.Enabled = false;
            lblDuongDan.Text = "Chưa chọn file";
            lblThongKe.Text = "Số dòng đã đọc: 0";
            gridFile.DataSource = null;
            gridProcessed.DataSource = null;
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn file Excel hoặc CSV";
                dialog.Filter = "Excel/CSV (*.xlsx;*.csv)|*.xlsx;*.csv|Excel (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    _importFile = SpreadsheetImportHelper.ReadFile(dialog.FileName);
                    gridFile.DataSource = _importFile.Data;
                    viewFile.BestFitColumns();
                    lblDuongDan.Text = dialog.FileName;
                    lblThongKe.Text = "Số dòng đã đọc: " + _importFile.Data.Rows.Count;

                    btnTienXuLy.Enabled = _importFile.Data.Rows.Count > 0;
                    btnImport.Enabled = false;
                    _processedRows = null;
                    gridProcessed.DataSource = null;
                    tabControl.SelectedTabPage = tabFile;

                    XtraMessageBox.Show(
                        string.Format("Đã đọc được {0} dòng dữ liệu.", _importFile.Data.Rows.Count),
                        "Đọc file thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _importFile = null;
                    _processedRows = null;
                    SetInitialState();
                    XtraMessageBox.Show("Lỗi đọc file: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnTienXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                RunPreprocess();
                tabControl.SelectedTabPage = tabProcessed;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi tiền xử lý dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RunPreprocess()
        {
            viewFile.PostEditor();
            viewFile.UpdateCurrentRow();

            DataTable rawData = GetRawGridDataTable();
            if (rawData == null || rawData.Rows.Count == 0)
            {
                _processedRows = null;
                gridProcessed.DataSource = null;
                btnImport.Enabled = false;
                return;
            }

            // Tiền xử lý luôn lấy dữ liệu hiện tại trên datasource của grid Nội dung file.
            // Vì vậy mọi chỉnh sửa trực tiếp trên grid đều được dùng để chuẩn hóa/validate.
            if (_importFile != null)
                _importFile.Data = rawData;

            List<GPBDSYeuCauDichVuImportRowDTO> rows =
                GPBDSYeuCauDichVuImportBUS.Preprocess(rawData);

            // Chuyển tên/mã đọc từ file sang mã danh mục thực tế.
            // Sau bước này các cột SearchLookUpEdit lưu DVuCode / MaDonVi / ptvid.
            ResolveLookupSelections(rows);
            ApplyLookupValidation(rows);

            _processedRows = new BindingList<GPBDSYeuCauDichVuImportRowDTO>(rows);
            gridProcessed.DataSource = _processedRows;
            viewProcessed.BestFitColumns();

            ApplyPreprocessStatusesToRaw(rows);
            btnImport.Enabled = rows.Count > 0;

            int valid = rows.Count(x => x.IsValid);
            int invalid = rows.Count - valid;
            lblThongKe.Text = string.Format("Đã đọc: {0} | Sẵn sàng: {1} | Lỗi tiền xử lý: {2}", rows.Count, valid, invalid);

            if (invalid > 0)
            {
                XtraMessageBox.Show(
                    BuildValidationMessage(rows, "Tiền xử lý phát hiện thông tin thiếu hoặc không hợp lệ"),
                    "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DataTable GetRawGridDataTable()
        {
            DataTable table = gridFile.DataSource as DataTable;
            if (table != null) return table;

            DataView view = gridFile.DataSource as DataView;
            return view == null ? null : view.Table;
        }

        private List<GPBDSYeuCauDichVuImportRowDTO> GetProcessedRowsFromGrid()
        {
            viewProcessed.PostEditor();
            viewProcessed.UpdateCurrentRow();

            IEnumerable<GPBDSYeuCauDichVuImportRowDTO> rows =
                gridProcessed.DataSource as IEnumerable<GPBDSYeuCauDichVuImportRowDTO>;

            return rows == null
                ? new List<GPBDSYeuCauDichVuImportRowDTO>()
                : rows.ToList();
        }

        private string BuildValidationMessage(
            IEnumerable<GPBDSYeuCauDichVuImportRowDTO> rows,
            string title)
        {
            List<GPBDSYeuCauDichVuImportRowDTO> invalidRows = rows
                .Where(x => !x.IsValid)
                .ToList();

            if (invalidRows.Count == 0)
                return title + ": không phát hiện lỗi.";

            var lines = new List<string>();
            lines.Add(title + ".");
            lines.Add(string.Format("Có {0} dòng cần kiểm tra:", invalidRows.Count));
            lines.Add(string.Empty);

            foreach (GPBDSYeuCauDichVuImportRowDTO row in invalidRows.Take(20))
            {
                lines.Add(string.Format("- Dòng file {0}: {1}",
                    row.SourceRowNumber, row.TrangThaiTienXuLy));
            }

            if (invalidRows.Count > 20)
                lines.Add(string.Format("... và {0} dòng khác.", invalidRows.Count - 20));

            lines.Add(string.Empty);
            lines.Add("Có thể sửa trực tiếp trên grid rồi thực hiện lại Tiền xử lý/Import.");
            return string.Join("\r\n", lines.ToArray());
        }

        private void ApplyPreprocessStatusesToRaw(IEnumerable<GPBDSYeuCauDichVuImportRowDTO> rows)
        {
            if (_importFile == null || _importFile.Data == null) return;
            Dictionary<int, string> statusBySourceRow = rows.ToDictionary(x => x.SourceRowNumber, x => x.TrangThaiImport);
            foreach (DataRow row in _importFile.Data.Rows)
            {
                int sourceRow = Convert.ToInt32(row[SpreadsheetImportHelper.SourceRowColumnName]);
                string status;
                if (statusBySourceRow.TryGetValue(sourceRow, out status))
                    row[SpreadsheetImportHelper.StatusColumnName] = status;
            }
            viewFile.RefreshData();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            List<GPBDSYeuCauDichVuImportRowDTO> rows = GetProcessedRowsFromGrid();
            if (rows.Count == 0)
            {
                XtraMessageBox.Show("Không có dữ liệu sau tiền xử lý để import.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Import bắt buộc lấy datasource hiện tại của grid Dữ liệu tiền xử lý
            // và validate lại vì người dùng được phép chỉnh trực tiếp trên grid.
            rows = GPBDSYeuCauDichVuImportBUS.ValidateProcessedRows(rows);

            // Giá trị trên 3 cột lookup chính là giá trị được chọn từ SearchLookUpEdit.
            // Chuẩn hóa và kiểm tra lại lần cuối trước khi gửi DAO.
            ResolveLookupSelections(rows);
            ApplyLookupValidation(rows);

            _processedRows = new BindingList<GPBDSYeuCauDichVuImportRowDTO>(rows);
            gridProcessed.DataSource = _processedRows;
            gridProcessed.RefreshDataSource();
            viewProcessed.RefreshData();

            int validCount = rows.Count(x => x.IsValid);
            int invalidCount = rows.Count - validCount;

            if (invalidCount > 0)
            {
                string warning = BuildValidationMessage(rows,
                    "Trước khi import phát hiện thông tin thiếu hoặc không hợp lệ");

                if (validCount == 0)
                {
                    XtraMessageBox.Show(warning + "\r\n\r\nKhông có dòng hợp lệ để import.",
                        "Không thể import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (XtraMessageBox.Show(
                        warning + string.Format(
                            "\r\n\r\nHệ thống sẽ import {0} dòng hợp lệ và bỏ qua {1} dòng lỗi. Tiếp tục?",
                            validCount, invalidCount),
                        "Xác nhận import", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }
            else
            {
                if (XtraMessageBox.Show(
                        string.Format("Hệ thống sẽ import {0} dòng từ grid Dữ liệu tiền xử lý. Tiếp tục?", validCount),
                        "Xác nhận import", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnImport.Enabled = false;

                int? idDoiTac = GetSelectedDoiTac();
                List<GPBDSYeuCauDichVuImportResultDTO> results =
                    GPBDSYeuCauDichVuImportBUS.ImportBatch(rows, _connectionString, idDoiTac);

                ApplyImportResults(results, rows);
                string resultFile = WriteResultsToSourceFile(results);

                int success = results.Count(x => x.Success);
                int failed = results.Count - success;
                lblThongKe.Text = string.Format("Tổng: {0} | Thành công: {1} | Lỗi/bỏ qua: {2}", results.Count, success, failed);
                tabControl.SelectedTabPage = tabProcessed;

                string message = string.Format(
                    "Import hoàn tất.\r\n- Thành công: {0}\r\n- Lỗi/bỏ qua: {1}\r\n- File kết quả: {2}",
                    success, failed, resultFile);
                XtraMessageBox.Show(message, "Kết quả import",
                    MessageBoxButtons.OK, failed > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi import dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnImport.Enabled = gridProcessed.DataSource != null;
                Cursor = Cursors.Default;
            }
        }

        private int? GetSelectedDoiTac()
        {
            if (comDSDoiTac.EditValue == null || comDSDoiTac.EditValue == DBNull.Value) return null;
            int value;
            return int.TryParse(Convert.ToString(comDSDoiTac.EditValue), out value) ? (int?)value : null;
        }

        private void ApplyImportResults(
            IList<GPBDSYeuCauDichVuImportResultDTO> results,
            IList<GPBDSYeuCauDichVuImportRowDTO> processedRows)
        {
            Dictionary<int, GPBDSYeuCauDichVuImportResultDTO> resultByRow =
                results.ToDictionary(x => x.RowNo, x => x);

            foreach (GPBDSYeuCauDichVuImportRowDTO row in processedRows)
            {
                GPBDSYeuCauDichVuImportResultDTO result;
                if (resultByRow.TryGetValue(row.RowNo, out result))
                    row.TrangThaiImport = result.StatusText;
            }

            Dictionary<int, string> statusBySourceRow = results.ToDictionary(x => x.SourceRowNumber, x => x.StatusText);
            foreach (DataRow row in _importFile.Data.Rows)
            {
                int sourceRow = Convert.ToInt32(row[SpreadsheetImportHelper.SourceRowColumnName]);
                string status;
                if (statusBySourceRow.TryGetValue(sourceRow, out status))
                    row[SpreadsheetImportHelper.StatusColumnName] = status;
            }

            gridProcessed.RefreshDataSource();
            viewProcessed.RefreshData();
            viewFile.RefreshData();
        }

        private string WriteResultsToSourceFile(IList<GPBDSYeuCauDichVuImportResultDTO> results)
        {
            Dictionary<int, string> statuses = results
                .GroupBy(x => x.SourceRowNumber)
                .ToDictionary(x => x.Key, x => x.Last().StatusText);
            return SpreadsheetImportHelper.WriteStatuses(_importFile, statuses);
        }


        private void btnTaiTemplate_Click(object sender, EventArgs e)
        {
            SaveTemplate(false);
        }

        private void btnTaiTemplateMau_Click(object sender, EventArgs e)
        {
            SaveTemplate(true);
        }

        /// <summary>
        /// Tạo và lưu template Excel ngay tại máy người dùng.
        /// Template thường: chỉ có cấu trúc + sheet hướng dẫn.
        /// Template mẫu: có thêm 5 dòng dữ liệu mẫu với mã dịch vụ TEST.
        /// </summary>
        private void SaveTemplate(bool includeSampleData)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = includeSampleData
                    ? "Lưu template import GPB có dữ liệu mẫu"
                    : "Lưu template import GPB";
                dialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                dialog.AddExtension = true;
                dialog.DefaultExt = "xlsx";
                dialog.OverwritePrompt = true;
                dialog.FileName = includeSampleData
                    ? "Template_Import_GPB_DuLieuMau.xlsx"
                    : "Template_Import_GPB.xlsx";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    ImportTemplateGenerator.Create(dialog.FileName, includeSampleData);

                    string message = includeSampleData
                        ? "Đã tạo template có 5 dòng dữ liệu mẫu. Mã dịch vụ mẫu: TEST.\r\n\r\nFile: " + dialog.FileName
                        : "Đã tạo template kèm sheet Hướng dẫn cho từng trường.\r\n\r\nFile: " + dialog.FileName;

                    XtraMessageBox.Show(message, "Tạo template thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Không thể tạo file template: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
