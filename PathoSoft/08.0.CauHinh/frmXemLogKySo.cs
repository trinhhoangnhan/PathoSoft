// File: PathoSoft/08.0.CauHinh/frmXemLogKySo.cs
// Version: v2026.10.18.5
// Updated: 2026-10-18
// Changes: Read-only date-range history viewer with server search, paging and stale-detail cancellation.

using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace PathoSoft
{
    public partial class frmXemLogKySo : XtraForm
    {
        private bool loading;
        private bool closing;
        private NhatKyKySoSearchDTO lastQuery;
        private NhatKyKySoPageDTO currentPage;
        private long? selectedLogId;
        private CancellationTokenSource searchCancellation;
        private CancellationTokenSource detailCancellation;

        public frmXemLogKySo() { InitializeComponent(); }

        private async void frmXemLogKySo_Shown(object sender, EventArgs e)
        {
            datTuNgay.DateTime = DateTime.Today;
            datDenNgay.DateTime = DateTime.Today;
            comThoiDiem.EditValue = 0;
            comLoaiKetQua.EditValue = string.Empty;
            await LoadPageAsync(1, true);
        }

        private NhatKyKySoSearchDTO ReadQuery()
        {
            if (datTuNgay.EditValue == null || datDenNgay.EditValue == null)
                throw new ArgumentException("Vui lòng chọn đủ Từ ngày và Đến ngày.");
            return new NhatKyKySoSearchDTO
            {
                TuNgay = datTuNgay.DateTime.Date, DenNgay = datDenNgay.DateTime.Date,
                DateBasis = Convert.ToInt32(comThoiDiem.EditValue),
                LoaiKetQua = Convert.ToString(comLoaiKetQua.EditValue),
                SearchText = txtTimKiem.Text, PageNumber = 1, PageSize = 200
            };
        }

        private async Task LoadPageAsync(int pageNumber, bool newSearch)
        {
            if (loading || closing) return;
            NhatKyKySoSearchDTO query;
            try
            {
                query = newSearch || lastQuery == null ? ReadQuery() : lastQuery.Copy(pageNumber);
                NhatKyKySoBUS.Validate(query);
            }
            catch (Exception ex) { ShowError("Khoảng tra cứu không hợp lệ", ex); return; }

            CancelDetail();
            ClearDetail("Chọn một lượt ký để xem chi tiết.");
            var cancellation = new CancellationTokenSource();
            searchCancellation = cancellation;
            bool loaded = false;
            SetLoading(true);
            currentPage = null;
            grdLog.DataSource = null;
            lblPhanTrang.Text = "Đang tải dữ liệu...";
            try
            {
                var result = await NhatKyKySoBUS.SearchAsync(query, cancellation.Token);
                if (closing || IsDisposed || cancellation.IsCancellationRequested) return;
                currentPage = result;
                lastQuery = query.Copy(result.PageNumber);
                grdLog.DataSource = result.Rows;
                lblPhanTrang.Text = result.TotalRows == 0 ? "Không có log trong khoảng tra cứu."
                    : string.Format("Trang {0:N0}/{1:N0} · {2:N0} lượt ký · {3}–{4}",
                        result.PageNumber, result.TotalPages, result.TotalRows,
                        query.TuNgay.ToString("dd/MM/yyyy"), query.DenNgay.ToString("dd/MM/yyyy"));
                if (result.Rows.Rows.Count > 0) gvLog.FocusedRowHandle = 0;
                loaded = true;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!closing && !cancellation.IsCancellationRequested)
                {
                    lblPhanTrang.Text = "Không tải được log. Chọn Tìm kiếm để thử lại.";
                    ShowError("Không tải được log ký số", ex);
                }
            }
            finally
            {
                if (ReferenceEquals(searchCancellation, cancellation)) searchCancellation = null;
                cancellation.Dispose();
                if (!closing && !IsDisposed) SetLoading(false);
            }
            if (loaded && !closing) await LoadFocusedDetailAsync();
        }

        private void SetLoading(bool value)
        {
            loading = value;
            UseWaitCursor = value;
            datTuNgay.Enabled = !value;
            datDenNgay.Enabled = !value;
            comThoiDiem.Enabled = !value;
            comLoaiKetQua.Enabled = !value;
            txtTimKiem.Enabled = !value;
            btnTim.Enabled = !value;
            btnBoLoc.Enabled = !value;
            btnTruoc.Enabled = !value && currentPage != null && currentPage.PageNumber > 1;
            btnSau.Enabled = !value && currentPage != null && currentPage.PageNumber < currentPage.TotalPages;
        }

        private async Task LoadFocusedDetailAsync()
        {
            if (loading || closing || IsDisposed) return;
            DataRow row = gvLog.GetFocusedDataRow();
            CancelDetail();
            if (row == null) { ClearDetail("Chọn một lượt ký để xem chi tiết."); return; }
            long logId = Convert.ToInt64(row["LogID"]);
            selectedLogId = logId;
            ClearDetail("Đang tải chi tiết lượt ký #" + logId + "...");
            var cancellation = new CancellationTokenSource();
            detailCancellation = cancellation;
            try
            {
                var detail = await NhatKyKySoBUS.GetDetailAsync(logId, cancellation.Token);
                if (closing || IsDisposed || cancellation.IsCancellationRequested || selectedLogId != logId) return;
                if (detail == null) { ClearDetail("Lượt ký không còn trong database. Hãy tải lại danh sách."); return; }
                ShowDetail(detail);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!closing && !IsDisposed && !cancellation.IsCancellationRequested && selectedLogId == logId)
                {
                    ClearDetail("Không tải được chi tiết: " + ex.Message);
                    Infrastructure.Logger.Error("Không đọc được chi tiết log ký số, LogID=" + logId, ex);
                }
            }
            finally
            {
                if (ReferenceEquals(detailCancellation, cancellation)) detailCancellation = null;
                cancellation.Dispose();
            }
        }

        private void ShowDetail(NhatKyKySoChiTietDTO d)
        {
            var summary = new StringBuilder();
            Line(summary, "Mã lượt ký", d.LogID);
            Line(summary, "Số tiêu bản / loại kết quả", d.SoTieuBan + " / " + d.LoaiKetQua);
            Line(summary, "Bệnh nhân", d.HoTen);
            Line(summary, "Mã bệnh nhân / số hồ sơ", d.SoHS + " / " + d.SoBN);
            Line(summary, "Ngày ghi nhận ký", FormatDate(d.CreatedDate));
            Line(summary, "Tài khoản thao tác / họ tên", d.CreatedBy + " / " + d.TenNguoiThucHien);
            Line(summary, "Kết quả ký", NhatKyKySoBUS.SigningText(d.IsSignedSuccess));
            Line(summary, "Trạng thái HIS", NhatKyKySoBUS.HisText(d.IDChiTietChiDinh, d.HisCompleted, d.CancelStage));
            Line(summary, "ID chi tiết chỉ định HIS", d.IDChiTietChiDinh);
            Line(summary, "Mã phản hồi ký", d.ResponseCode);
            Line(summary, "Tiến độ hủy ký", NhatKyKySoBUS.CancellationText(d.CancelStage));
            Line(summary, "HSM hủy chữ ký", NhatKyKySoBUS.HsmCancellationText(d.CancelStage, d.HsmCancelSucceeded));
            Line(summary, "Ngày hủy hoàn tất", FormatDate(d.CancelledDate));
            Line(summary, "Người hủy", d.CancelledBy);
            Line(summary, "SignedUUID", d.SignedUUID);
            Line(summary, "SignedFileUUID", d.SignedFileUUID);
            Line(summary, "Loại chữ ký", d.SignatureType);
            Line(summary, "Mã / ngày hồ sơ ký", d.BillCode + " / " + FormatDate(d.BillDate));
            Line(summary, "PDF chưa ký", d.UnsignedPdfPath);
            Line(summary, "PDF đã ký tạm", d.SignedPdfPath);
            Line(summary, "PDF lưu trữ", d.ArchivedPdfPath);
            memoThongTin.Text = summary.ToString();
            memoPhanHoiKy.Text = EmptyText(d.ResponseMessage);
            memoHis.Text = EmptyText(d.HisMessage);
            var cancellation = new StringBuilder();
            Line(cancellation, "Tiến độ hủy ký", NhatKyKySoBUS.CancellationText(d.CancelStage));
            Line(cancellation, "Ngày / người hủy", FormatDate(d.CancelledDate) + " / " + d.CancelledBy);
            Line(cancellation, "Kết quả HSM", NhatKyKySoBUS.HsmCancellationText(d.CancelStage, d.HsmCancelSucceeded));
            Line(cancellation, "Phản hồi HSM", d.HsmCancelMessage);
            cancellation.AppendLine();
            if (d.CancelStage == 0 && string.IsNullOrWhiteSpace(d.LyDoTiepQuan))
                cancellation.AppendLine("Lượt ký này chưa có thao tác hủy được ghi nhận.");
            else if (string.IsNullOrWhiteSpace(d.LyDoTiepQuan))
                cancellation.AppendLine("Chưa có lý do hủy ký được lưu trong DB. Luồng hủy thông thường hiện ghi lý do vào file log ứng dụng.");
            else
            {
                Line(cancellation, "Lý do từ nhật ký tiếp quản", d.LyDoTiepQuan);
                Line(cancellation, "Người / ngày tiếp quản", d.NguoiTiepQuan + " / " + FormatDate(d.NgayTiepQuan));
            }
            memoHuyKy.Text = cancellation.ToString();
            memoChungThu.Text = EmptyText(d.Certificate);
        }

        private static void Line(StringBuilder text, string title, object value)
        { text.Append(title).Append(": ").AppendLine(EmptyText(Convert.ToString(value, CultureInfo.CurrentCulture))); }
        private static string EmptyText(string value) { return string.IsNullOrWhiteSpace(value) ? "(Chưa ghi nhận)" : value; }
        private static string FormatDate(DateTime? value) { return value.HasValue ? value.Value.ToString("dd/MM/yyyy HH:mm:ss") : "(Chưa ghi nhận)"; }
        private void ClearDetail(string message)
        {
            memoThongTin.Text = message;
            memoPhanHoiKy.Text = string.Empty;
            memoHis.Text = string.Empty;
            memoHuyKy.Text = string.Empty;
            memoChungThu.Text = string.Empty;
        }
        private void CancelDetail()
        {
            selectedLogId = null;
            if (detailCancellation != null) detailCancellation.Cancel();
        }
        private void CancelPendingRequests()
        {
            closing = true;
            CancelDetail();
            if (searchCancellation != null) searchCancellation.Cancel();
        }
        private void ShowError(string title, Exception ex)
        {
            if (closing || IsDisposed) return;
            Infrastructure.Logger.Error(title, ex);
            XtraMessageBox.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void btnTim_Click(object sender, EventArgs e) { await LoadPageAsync(1, true); }
        private async void btnBoLoc_Click(object sender, EventArgs e)
        {
            if (loading) return;
            txtTimKiem.Text = string.Empty;
            comLoaiKetQua.EditValue = string.Empty;
            await LoadPageAsync(1, true);
        }
        private async void btnTruoc_Click(object sender, EventArgs e)
        { if (currentPage != null) await LoadPageAsync(currentPage.PageNumber - 1, false); }
        private async void btnSau_Click(object sender, EventArgs e)
        { if (currentPage != null) await LoadPageAsync(currentPage.PageNumber + 1, false); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }
        private async void gvLog_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        { await LoadFocusedDetailAsync(); }
        private async void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await LoadPageAsync(1, true);
        }
        private void frmXemLogKySo_FormClosing(object sender, FormClosingEventArgs e) { CancelPendingRequests(); }

        private void frmXemLogKySo_SizeChanged(object sender, EventArgs e)
        {
            if (pnlNoiDung == null || pnlChiTiet == null || pnlNoiDung.ClientSize.Height <= 0) return;
            int listHeight = Math.Max(160, Font.Height * 12);
            int minimumDetail = Math.Max(110, Font.Height * 6);
            int available = Math.Max(minimumDetail, pnlNoiDung.ClientSize.Height - listHeight);
            int height = Math.Min(Math.Max(minimumDetail, pnlChiTiet.MaximumSize.Height), available);
            if (pnlChiTiet.Height != height) pnlChiTiet.Height = height;
        }
    }
}
