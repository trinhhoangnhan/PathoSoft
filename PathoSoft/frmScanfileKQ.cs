using BUS;
using DevExpress.XtraEditors;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmScanfileKQ : DevExpress.XtraEditors.XtraForm
    {
        public frmScanfileKQ()
        {
            InitializeComponent();
        }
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

        private void frmScanfileKQ_Load(object sender, EventArgs e)
        {
            CnPKham();
            datTuNgay.DateTime = DateTime.Now.Date;
            datDenNgay.DateTime = DateTime.Now.Date;

            comDSDoiTac.Properties.DataSource = GetThongTinSearchBUS.GetDSDoiTac(conpk);
            comDSDoiTac.EditValue = 100;

            DataTable dtDV = GetThongTinSearchBUS.SearchDonViGuiMau(conpk);
            comDVChiDinh.Properties.DataSource = dtDV;

            // Thiết lập sự kiện RowCellStyle để thay đổi màu sắc dòng
            viewDSBenhNhan.RowCellStyle += ViewDSBenhNhan_RowCellStyle;
        }

        /// <summary>
        /// Sự kiện thay đổi màu sắc dòng dựa vào giá trị isScanedFile
        /// </summary>
        private void ViewDSBenhNhan_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                // Lấy DataRow của dòng hiện tại
                if (e.RowHandle >= 0)
                {
                    DataRow row = viewDSBenhNhan.GetDataRow(e.RowHandle);
                    if (row != null && row.Table.Columns.Contains("isScanedFile"))
                    {
                        // Kiểm tra giá trị isScanedFile
                        int isScanedFile = 0;
                        if (!row.IsNull("isScanedFile"))
                        {
                            isScanedFile = Convert.ToInt32(row["isScanedFile"]);
                        }
                        
                        // Nếu isScanedFile = 1, thay đổi màu sắc thành màu xanh dương in đậm, nền vàng nhạt
                        if (isScanedFile == 1)
                        {
                            e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                            e.Appearance.ForeColor = Color.Blue;
                            e.Appearance.BackColor = Color.LightYellow;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khi tô màu dòng: " + ex.Message);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            DataTable dtKQ = new DataTable();
            CnPKham();

            int loaiBenh = 1;//(int)graLoaiBenhNhan.EditValue;
            int tinhTrang = 2;
            //get danh sach benh nhan          
            dtKQ = getDSBenhNhan(loaiBenh, tinhTrang);
            
            // Thêm cột ChonFile nếu chưa có
            if (!dtKQ.Columns.Contains("ChonFile"))
            {
                dtKQ.Columns.Add("ChonFile", typeof(int));
                
                // Mặc định là chưa chọn (giá trị 0)
                foreach (DataRow row in dtKQ.Rows)
                {
                    // Nếu đã upload file thì đặt mặc định là đã chọn
                    if (row.Table.Columns.Contains("isScanedFile") && !row.IsNull("isScanedFile") && Convert.ToInt32(row["isScanedFile"]) == 1)
                    {
                        row["ChonFile"] = 1;
                    }
                    else
                    {
                        row["ChonFile"] = 0;
                    }
                }
            }
            
            gridDSBenhNhan.DataSource = dtKQ;
            
            // Cấu hình cột checkbox
            viewDSBenhNhan.Columns["ChonFile"].OptionsColumn.AllowEdit = true;
            
            // Cho phép chọn nhiều dòng
            viewDSBenhNhan.OptionsSelection.MultiSelect = true;
            
            // Làm mới grid để áp dụng định dạng màu sắc
            viewDSBenhNhan.RefreshData();
        }

        /// <summary>
        /// Get danh sach benh nhan theo loai benh nhan 
        /// va tinh trang da xac nhan hay chua
        /// </summary>
        /// <param name="nLoaiBN">
        /// </param>
        /// <param name="bTinhTrang">1: da xac nhan; 2: chua xac nhan <param>
        /// <returns>dtKQ: sanh sach benh nhan</returns>
        private DataTable getDSBenhNhan(int nLoaiBN, int bTinhTrang)
        {
            DataTable dtKQ = new DataTable();
            GetThongTinSearchDTO tt = new GetThongTinSearchDTO();
            tt.STuNgay = DateTime.Parse(datTuNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDenNgay = DateTime.Parse(datDenNgay.EditValue.ToString()).ToString("yyyyMMdd");
            tt.SDichVu = "";//hensu.Dvcode;            
            tt.BTinhTrang = bTinhTrang;
            int tinhTrang = Uit.it_Parse.ToInteger(2);
            if (tinhTrang == 2)//da xac nhan
            {
                // Sử dụng store procedure để lấy thêm trường isScanedFile
                dtKQ = GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay
                                                            , nLoaiBN, 0, conpk);
            }
            else//da co kq
            {
                dtKQ = GetThongTinSearchBUS.GetDSDaXacNhan(tt.STuNgay, tt.SDenNgay
                                                            , nLoaiBN, 1, conpk);
            }
            return dtKQ;
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            try
            {
                // Đóng tài liệu PDF đang mở trong pdfViewer để giải phóng file
                try
                {
                    if (pdfViewer.DocumentFilePath != null)
                    {
                        pdfViewer.CloseDocument();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF: " + ex.Message);
                }

                // Dọn sạch thư mục TempFile
                CleanTempDirectory();

                // Đóng kết nối database
                if (conpk != null && conpk.State != ConnectionState.Closed)
                {
                    conpk.Close();
                    conpk.Dispose();
                    conpk = null;
                }

                // Giải phóng bộ nhớ cho các đối tượng DataTable, DataSource nếu có
                if (gridDSBenhNhan.DataSource != null)
                {
                    if (gridDSBenhNhan.DataSource is DataTable dt)
                    {
                        dt.Dispose();
                    }
                    gridDSBenhNhan.DataSource = null;
                }

                if (comDSDoiTac.Properties.DataSource != null)
                {
                    if (comDSDoiTac.Properties.DataSource is DataTable dtDoiTac)
                    {
                        dtDoiTac.Dispose();
                    }
                    comDSDoiTac.Properties.DataSource = null;
                }

                if (comDVChiDinh.Properties.DataSource != null)
                {
                    if (comDVChiDinh.Properties.DataSource is DataTable dtDV)
                    {
                        dtDV.Dispose();
                    }
                    comDVChiDinh.Properties.DataSource = null;
                }

                // Đóng form
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đóng form: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonFile_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar se há informações de paciente selecionadas
                if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtSoTieuBan.Text))
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân trước khi chọn file.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin bệnh nhân được chọn
                DataRow dr = viewDSBenhNhan.GetDataRow(viewDSBenhNhan.FocusedRowHandle);
                if (dr == null)
                {
                    MessageBox.Show("Không thể xác định thông tin bệnh nhân. Vui lòng chọn lại bệnh nhân.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mostrar hộp thoại chọn file
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                openFileDialog.Title = "Chọn file PDF";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;
                    
                    // Kiểm tra xem file đã chọn có tồn tại không
                    if (!File.Exists(selectedFilePath))
                    {
                        MessageBox.Show("Không tìm thấy file đã chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    // Đóng tài liệu PDF hiện tại nếu đang mở
                    try
                    {
                        if (pdfViewer.DocumentFilePath != null)
                        {
                            pdfViewer.CloseDocument();
                            System.Threading.Thread.Sleep(100); // Đợi một chút để đảm bảo tài liệu đóng hoàn toàn
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF hiện tại: " + ex.Message);
                    }
                    
                    // Tạo tên file mới theo định dạng yêu cầu
                    string namSinh = txtTuoi.Text;
                    if (namSinh.Contains("(") && namSinh.Contains(")"))
                    {
                        namSinh = txtTuoi.Text.Split('(')[0].Trim();
                    }
                    
                    string newFileName = GetFormattedFileName(txtHoTen.Text, namSinh, txtSoTieuBan.Text);
                    
                    // Tạo thư mục tạm nếu chưa tồn tại
                    string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                    if (!Directory.Exists(tempDirectory))
                    {
                        try
                        {
                            Directory.CreateDirectory(tempDirectory);
                            System.Diagnostics.Debug.WriteLine($"Đã tạo thư mục tạm: {tempDirectory}");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Không thể tạo thư mục tạm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    
                    // Tạo đường dẫn file tạm
                    string tempFilePath = Path.Combine(tempDirectory, newFileName);
                    
                    // Kiểm tra và xóa file cũ trong thư mục temp nếu tồn tại
                    if (File.Exists(tempFilePath))
                    {
                        try
                        {
                            File.Delete(tempFilePath);
                            System.Diagnostics.Debug.WriteLine($"Đã xóa file tạm cũ: {tempFilePath}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi xóa file tạm cũ: {ex.Message}");
                            // Thêm đuôi thời gian để tránh trùng tên file
                            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                            tempFilePath = Path.Combine(tempDirectory, Path.GetFileNameWithoutExtension(newFileName) + "_" + timestamp + Path.GetExtension(newFileName));
                        }
                    }
                    
                    // Copy file đã chọn vào thư mục tạm với tên mới
                    try
                    {
                        File.Copy(selectedFilePath, tempFilePath, true);
                        System.Diagnostics.Debug.WriteLine($"Đã copy file vào thư mục tạm: {tempFilePath}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi copy file vào thư mục tạm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    // Kiểm tra lại xem file đã được copy thành công vào thư mục tạm chưa
                    if (!File.Exists(tempFilePath))
                    {
                        MessageBox.Show("Không thể tạo file tạm. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    // Hiển thị file từ thư mục temp trước khi upload
                    ShowPdfInViewer(tempFilePath);
                    
                    // Lấy ngày nhận mẫu từ dữ liệu bệnh nhân
                    string receivedDate = Convert.ToDateTime(dr["ngaynhan"]).ToString("yyyyMMdd");
                    
                    // Upload file lên server và nhận đường dẫn đầy đủ
                    string serverFilePath = UploadPdfToServer(tempFilePath, receivedDate);
                    
                    if (string.IsNullOrEmpty(serverFilePath))
                    {
                        // Nếu upload lên server thất bại, vẫn hiển thị file tạm
                        lblURL.Text = $"File chưa được upload lên server. Đang xem file tạm: {tempFilePath}";
                    }
                    else
                    {
                        // Hiển thị đường dẫn file server
                        lblURL.Text = $"Đường dẫn file: {serverFilePath}";
                        MessageBox.Show("File PDF đã được lưu và hiển thị thành công.", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn file PDF: " + ex.Message, "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// Định dạng tên file theo yêu cầu: hoten_namsinh_sotieuban.pdf
        /// </summary>
        private string GetFormattedFileName(string hoTen, string namSinh, string soTieuBan)
        {
            // Loại bỏ dấu tiếng Việt và ký tự đặc biệt
            hoTen = RemoveVietnameseTone(hoTen);
            
            // Thay thế các ký tự đặc biệt hoặc không hợp lệ bằng dấu gạch dưới
            hoTen = ReplaceInvalidFileNameChars(hoTen);
            
            // Làm sạch các tham số
            namSinh = namSinh.Trim();
            soTieuBan = ReplaceInvalidFileNameChars(soTieuBan.Trim());
            
            return $"{hoTen}_{namSinh}_{soTieuBan}.pdf";
        }
        
        /// <summary>
        /// Thay thế các ký tự không hợp lệ trong tên file bằng dấu gạch dưới
        /// </summary>
        private string ReplaceInvalidFileNameChars(string fileName)
        {
            // Danh sách các ký tự không hợp lệ trong tên file
            char[] invalidChars = Path.GetInvalidFileNameChars();
            
            // Thay thế ký tự khoảng trắng bằng dấu gạch ngang
            fileName = fileName.Replace(" ", "-");
            
            // Thay thế các ký tự không hợp lệ bằng dấu gạch dưới
            foreach (char c in invalidChars)
            {
                fileName = fileName.Replace(c.ToString(), "_");
            }
            
            // Thay thế các ký tự đặc biệt khác có thể gây vấn đề
            fileName = fileName.Replace("\\", "_")
                             .Replace("/", "_")
                             .Replace(":", "_")
                             .Replace("*", "_")
                             .Replace("?", "_")
                             .Replace("\"", "_")
                             .Replace("<", "_")
                             .Replace(">", "_")
                             .Replace("|", "_");
            
            return fileName;
        }
        
        /// <summary>
        /// Loại bỏ dấu trong tiếng Việt
        /// </summary>
        private string RemoveVietnameseTone(string text)
        {
            string result = text.ToLower();
            result = result.Replace("à", "a").Replace("á", "a").Replace("ạ", "a").Replace("ả", "a").Replace("ã", "a")
                .Replace("â", "a").Replace("ầ", "a").Replace("ấ", "a").Replace("ậ", "a").Replace("̉", "a").Replace("ẫ", "a")
                .Replace("ă", "a").Replace("ằ", "a").Replace("ắ", "a").Replace("ặ", "a").Replace("ẳ", "a").Replace("ẵ", "a")
                .Replace("è", "e").Replace("é", "e").Replace("ẹ", "e").Replace("ẻ", "e").Replace("ẽ", "e")
                .Replace("ê", "e").Replace("ề", "e").Replace("ế", "e").Replace("ệ", "e").Replace("ể", "e").Replace("ễ", "e")
                .Replace("ì", "i").Replace("í", "i").Replace("ị", "i").Replace("ỉ", "i").Replace("ĩ", "i")
                .Replace("ò", "o").Replace("ó", "o").Replace("ọ", "o").Replace("ỏ", "o").Replace("õ", "o")
                .Replace("ô", "o").Replace("ồ", "o").Replace("ố", "o").Replace("ộ", "o").Replace("ổ", "o").Replace("ỗ", "o")
                .Replace("ơ", "o").Replace("ờ", "o").Replace("ớ", "o").Replace("ợ", "o").Replace("ở", "o").Replace("ỡ", "o")
                .Replace("ù", "u").Replace("ú", "u").Replace("ụ", "u").Replace("ủ", "u").Replace("ũ", "u")
                .Replace("ư", "u").Replace("ừ", "u").Replace("ứ", "u").Replace("ự", "u").Replace("ử", "u").Replace("ữ", "u")
                .Replace("ỳ", "y").Replace("ý", "y").Replace("ỵ", "y").Replace("ỷ", "y").Replace("ỹ", "y")
                .Replace("đ", "d");
                
            return result;
        }
        
        /// <summary>
        /// Lấy đường dẫn thư mục PDF từ cấu hình hệ thống
        /// </summary>
        private string GetPDFDirectory()
        {
            try
            {
                CnPKham();
                DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh("GPB_URLPDF", conpk);
                if (dtUrl != null && dtUrl.Rows.Count > 0)
                {
                    string pdfDirectory = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
                    if (!Directory.Exists(pdfDirectory))
                    {
                        Directory.CreateDirectory(pdfDirectory);
                    }
                    return pdfDirectory;
                }
                
                // Nếu không có cấu hình, tạo thư mục PDF trong thư mục hiện tại
                string defaultDir = Path.Combine(Application.StartupPath, "PDFFiles");
                if (!Directory.Exists(defaultDir))
                {
                    Directory.CreateDirectory(defaultDir);
                }
                return defaultDir;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thông tin thư mục PDF: " + ex.Message, "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Path.Combine(Application.StartupPath, "PDFFiles");
            }
        }
        
        /// <summary>
        /// Upload file PDF lên server và lưu vào thư mục con theo ngày nhận mẫu
        /// </summary>
        /// <param name="localFilePath">Đường dẫn file tạm cục bộ</param>
        /// <param name="receivedDate">Ngày nhận mẫu (định dạng yyyyMMdd)</param>
        /// <returns>Đường dẫn đầy đủ của file trên server</returns>
        private string UploadPdfToServer(string localFilePath, string receivedDate = "")
        {
            try
            {
                // Kiểm tra xem file tạm có tồn tại không trước khi tiến hành upload
                if (!File.Exists(localFilePath))
                {
                    MessageBox.Show($"Không tìm thấy file tạm: {localFilePath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return string.Empty;
                }

                // Lấy thư mục gốc lưu trữ PDF từ cấu hình
                string rootDirectory = GetPDFDirectory();
                
                // Nếu không có ngày nhận mẫu, sử dụng ngày hiện tại
                if (string.IsNullOrEmpty(receivedDate))
                {
                    receivedDate = DateTime.Now.ToString("yyyyMMdd");
                }
                
                // Tạo thư mục con theo định dạng ngày nhận mẫu
                string serverDirectory = Path.Combine(rootDirectory, receivedDate);
                
                // Tạo thư mục con nếu chưa tồn tại
                if (!Directory.Exists(serverDirectory))
                {
                    Directory.CreateDirectory(serverDirectory);
                }
                
                string fileName = Path.GetFileName(localFilePath);
                string serverFilePath = Path.Combine(serverDirectory, fileName);
                
                // Tạo bản sao tạm thời của file để tránh lỗi khi file đang được sử dụng
                string backupFilePath = localFilePath + ".backup";
                try
                {
                    File.Copy(localFilePath, backupFilePath, true);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Không thể tạo bản sao tạm thời: {ex.Message}");
                    backupFilePath = localFilePath; // Sử dụng file gốc nếu không thể tạo bản sao
                }
                
                // Xóa file cũ nếu tồn tại trên server
                if (File.Exists(serverFilePath))
                {
                    try
                    {
                        File.Delete(serverFilePath);
                        System.Diagnostics.Debug.WriteLine($"Đã xóa file cũ trên server: {serverFilePath}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Lỗi khi xóa file cũ trên server: {ex.Message}");
                    }
                }
                
                // Copy file lên server
                File.Copy(backupFilePath, serverFilePath, true);
                
                // Kiểm tra xem file đã được copy thành công lên server chưa
                if (!File.Exists(serverFilePath))
                {
                    MessageBox.Show($"Không thể upload file lên server. Vui lòng kiểm tra quyền truy cập thư mục {serverDirectory}", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    // Xóa file backup nếu đã tạo
                    if (backupFilePath != localFilePath && File.Exists(backupFilePath))
                    {
                        try
                        {
                            File.Delete(backupFilePath);
                        }
                        catch { /* Bỏ qua lỗi nếu có */ }
                    }
                    
                    return string.Empty;
                }
                
                // Cập nhật trạng thái isScanedFile trong bảng GPB_NHANMAU
                try
                {
                    // Lấy SoTieuBan từ tên file
                    string soTieuBan = txtSoTieuBan.Text.Trim();
                    
                    if (!string.IsNullOrEmpty(soTieuBan))
                    {
                        // Đảm bảo kết nối cơ sở dữ liệu đã được thiết lập
                        CnPKham();
                        
                        // Gọi phương thức BUS để cập nhật trạng thái
                        if (BUS.ScanFileBUS.UpdateScanFileStatus(soTieuBan, conpk))
                        {
                            System.Diagnostics.Debug.WriteLine($"Đã cập nhật trạng thái isScanedFile cho số tiêu bản {soTieuBan}");
                            
                            // Tự động đặt trạng thái ChonFile = 1 cho dòng hiện tại
                            int focusedRowHandle = viewDSBenhNhan.FocusedRowHandle;
                            if (focusedRowHandle >= 0)
                            {
                                DataRow dr = viewDSBenhNhan.GetDataRow(focusedRowHandle);
                                if (dr != null)
                                {
                                    // Cập nhật trường ChonFile và isScanedFile trong DataRow
                                    if (dr.Table.Columns.Contains("ChonFile"))
                                        dr["ChonFile"] = 1;
                                        
                                    if (dr.Table.Columns.Contains("isScanedFile"))
                                        dr["isScanedFile"] = 1;
                                    
                                    // Làm mới hiển thị dòng để cập nhật định dạng màu sắc
                                    viewDSBenhNhan.RefreshRow(focusedRowHandle);
                                }
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Không thể cập nhật trạng thái isScanedFile cho số tiêu bản {soTieuBan}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi khi cập nhật trạng thái, nhưng không hiển thị thông báo lỗi để không ảnh hưởng đến quá trình upload
                    System.Diagnostics.Debug.WriteLine("Lỗi khi cập nhật trạng thái isScanedFile: " + ex.Message);
                }
                
                // Xóa bản sao backup nếu đã tạo
                if (backupFilePath != localFilePath && File.Exists(backupFilePath))
                {
                    try
                    {
                        File.Delete(backupFilePath);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Không thể xóa file backup: {ex.Message}");
                    }
                }
                
                // Giữ lại file tạm gốc để hiển thị trong viewer - không xóa file tạm nữa
                // File tạm sẽ được xử lý ở các phương thức khác hoặc khi đóng form
                
                return serverFilePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi upload file PDF lên server: " + ex.Message, "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }
        
        /// <summary>
        /// Hiển thị file PDF trong viewer
        /// </summary>
        private void ShowPdfInViewer(string pdfFilePath)
        {
            try
            {
                // Kiểm tra xem file có tồn tại không
                if (!File.Exists(pdfFilePath))
                {
                    MessageBox.Show($"Không tìm thấy file PDF: {pdfFilePath}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                // Đóng tài liệu PDF hiện tại nếu đang mở
                try
                {
                    if (pdfViewer.DocumentFilePath != null)
                    {
                        pdfViewer.CloseDocument();
                        System.Threading.Thread.Sleep(100); // Đợi một chút để đảm bảo tài liệu đóng hoàn toàn
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF hiện tại: " + ex.Message);
                }
                
                // Thử đợi một chút nếu file đang được sử dụng bởi quá trình khác
                int retries = 3;
                while (retries > 0)
                {
                    try
                    {
                        // Thử mở file để kiểm tra xem có bị lock không
                        using (FileStream fs = File.Open(pdfFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            // File không bị lock, có thể đóng FileStream
                        }
                        
                        // Sử dụng control pdfViewer có sẵn
                        pdfViewer.LoadDocument(pdfFilePath);
                        break; // Thoát khỏi vòng lặp nếu load thành công
                    }
                    catch (IOException)
                    {
                        retries--;
                        if (retries == 0)
                        {
                            MessageBox.Show($"File PDF đang được sử dụng bởi chương trình khác. Vui lòng thử lại sau.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        System.Threading.Thread.Sleep(500); // Đợi 0.5s trước khi thử lại
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi hiển thị file PDF: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị file PDF: " + ex.Message, "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridDSBenhNhan_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow dr;
               
                dr = viewDSBenhNhan.GetDataRow(viewDSBenhNhan.FocusedRowHandle);
                if (dr != null)
                {
                    // Đóng tài liệu PDF hiện tại nếu đang mở
                    if (pdfViewer.DocumentFilePath != null)
                    {
                        try
                        {
                            pdfViewer.CloseDocument();
                            System.Threading.Thread.Sleep(100); // Đợi một chút để đảm bảo tài liệu đóng hoàn toàn
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF hiện tại: " + ex.Message);
                        }
                    }
                    
                    //set value to information panel
                    txtSoHS.Text = dr["sohs"].ToString();
                  
                    string dvcode = dr["dvucode"].ToString();
             
                    txtHoTen.Text = dr["hoten"].ToString();
                    txtTuoi.Text = dr["namsinh"].ToString()
                                        + "(" + dr["tuoi"].ToString() + " Tuổi)";          
                  
                    txtdiachi.Text = dr["diachi"].ToString();                
                    txtPara.Text = dr["para"].ToString();                  

                    if (Uit.it_Parse.ToBoolean(dr["gioi"].ToString()) == true)
                    {
                        radGioiTinh.EditValue = 1;
                    }
                    else
                    {
                        radGioiTinh.EditValue = 0;
                    }
                    txtSoTieuBan.Text = dr["SoTieuBan"].ToString();
                    txtSoDT.Text = dr["DienThoai"].ToString();                 
                    comDVChiDinh.EditValue = dr["madonvi"].ToString();                  
                    comDSDoiTac.EditValue = Uit.it_Parse.ToInteger(dr["IDDoiTac"].ToString());                
                  
                    // Tìm kiếm file PDF cho bệnh nhân
                    string namSinh = dr["namsinh"].ToString();
                    string pdfFileName = GetFormattedFileName(txtHoTen.Text, namSinh, dr["SoTieuBan"].ToString());
                    
                    // Xóa file tạm cũ (nếu có)
                    string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                    string tempFilePath = Path.Combine(tempDirectory, pdfFileName);
                    if (File.Exists(tempFilePath))
                    {
                        try
                        {
                            File.Delete(tempFilePath);
                            System.Diagnostics.Debug.WriteLine($"Đã xóa file tạm cũ: {tempFilePath}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi xóa file tạm cũ: {ex.Message}");
                            // Thêm đuôi thời gian để tránh trùng tên file
                            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                            tempFilePath = Path.Combine(tempDirectory, Path.GetFileNameWithoutExtension(pdfFileName) + "_" + timestamp + Path.GetExtension(pdfFileName));
                        }
                    }
                    
                    // Đảm bảo thư mục tạm tồn tại
                    if (!Directory.Exists(tempDirectory))
                    {
                        try
                        {
                            Directory.CreateDirectory(tempDirectory);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi tạo thư mục tạm: {ex.Message}");
                            MessageBox.Show($"Không thể tạo thư mục tạm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    
                    // Sử dụng ngày nhận mẫu từ dữ liệu bệnh nhân
                    string receivedDate = Convert.ToDateTime(dr["ngaynhan"]).ToString("yyyyMMdd");
                    string serverFilePath = FindPdfFile(pdfFileName, receivedDate);
                    
                    if (!string.IsNullOrEmpty(serverFilePath) && File.Exists(serverFilePath))
                    {
                        // Đã có file PDF trên server, tải về thư mục temp trước khi hiển thị
                        try
                        {
                            // Copy file từ server về thư mục temp
                            File.Copy(serverFilePath, tempFilePath, true);
                            System.Diagnostics.Debug.WriteLine($"Đã copy file từ server {serverFilePath} đến {tempFilePath}");
                            
                            // Kiểm tra file đã được copy thành công
                            if (File.Exists(tempFilePath))
                            {
                                // Hiển thị file từ thư mục temp
                                ShowPdfInViewer(tempFilePath);
                                
                                // Hiển thị đường dẫn file server để người dùng biết
                                lblURL.Text = $"Đường dẫn file: {serverFilePath}";
                            }
                            else
                            {
                                lblURL.Text = "Không thể tải file PDF từ server.";
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi copy file từ server: {ex.Message}");
                            lblURL.Text = "Không thể tải file PDF từ server.";
                        }
                    }
                    else
                    {
                        // Chưa có file PDF, reset giá trị
                        lblURL.Text = "Chưa có file PDF cho bệnh nhân này";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Thông Báo");
            }
        }

        private void gridDSBenhNhan_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                // Đóng tài liệu PDF hiện tại nếu đang mở
                if (pdfViewer.DocumentFilePath != null)
                {
                    try
                    {
                        pdfViewer.CloseDocument();
                        System.Threading.Thread.Sleep(100); // Đợi một chút để đảm bảo tài liệu đóng hoàn toàn
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF hiện tại: " + ex.Message);
                    }
                }
                
                // Lấy dòng được chọn
                DataRow dr = viewDSBenhNhan.GetDataRow(viewDSBenhNhan.FocusedRowHandle);
                if (dr != null)
                {
                    // Cập nhật thông tin bệnh nhân lên form
                    txtSoHS.Text = dr["sohs"].ToString();
                    string dvcode = dr["dvucode"].ToString();
                    txtHoTen.Text = dr["hoten"].ToString();
                    txtTuoi.Text = dr["namsinh"].ToString() + "(" + dr["tuoi"].ToString() + " Tuổi)";
                    txtdiachi.Text = dr["diachi"].ToString();
                    txtPara.Text = dr["para"].ToString();
                    txtSoTieuBan.Text = dr["SoTieuBan"].ToString();

                    if (Uit.it_Parse.ToBoolean(dr["gioi"].ToString()) == true)
                    {
                        radGioiTinh.EditValue = 1;
                    }
                    else
                    {
                        radGioiTinh.EditValue = 0;
                    }

                    txtSoDT.Text = dr["DienThoai"].ToString();
                    comDVChiDinh.EditValue = dr["madonvi"].ToString();
                    comDSDoiTac.EditValue = Uit.it_Parse.ToInteger(dr["IDDoiTac"].ToString());

                    // Tìm kiếm file PDF cho bệnh nhân
                    string pdfFileName = GetFormattedFileName(txtHoTen.Text, dr["namsinh"].ToString(), dr["SoTieuBan"].ToString());
                    
                    // Xóa file tạm cũ (nếu có)
                    string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                    string tempFilePath = Path.Combine(tempDirectory, pdfFileName);
                    if (File.Exists(tempFilePath))
                    {
                        try
                        {
                            File.Delete(tempFilePath);
                            System.Diagnostics.Debug.WriteLine($"Đã xóa file tạm cũ: {tempFilePath}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi xóa file tạm cũ: {ex.Message}");
                            // Thêm đuôi thời gian để tránh trùng tên file
                            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                            tempFilePath = Path.Combine(tempDirectory, Path.GetFileNameWithoutExtension(pdfFileName) + "_" + timestamp + Path.GetExtension(pdfFileName));
                        }
                    }
                    
                    // Đảm bảo thư mục tạm tồn tại
                    if (!Directory.Exists(tempDirectory))
                    {
                        try
                        {
                            Directory.CreateDirectory(tempDirectory);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi tạo thư mục tạm: {ex.Message}");
                            MessageBox.Show($"Không thể tạo thư mục tạm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    
                    // Sử dụng ngày nhận mẫu từ dữ liệu bệnh nhân
                    string receivedDate = Convert.ToDateTime(dr["ngaynhan"]).ToString("yyyyMMdd");
                    string serverFilePath = FindPdfFile(pdfFileName, receivedDate);

                    if (!string.IsNullOrEmpty(serverFilePath) && File.Exists(serverFilePath))
                    {
                        // Đã có file PDF trên server, tải về thư mục temp trước khi hiển thị
                        try
                        {
                            // Copy file từ server về thư mục temp
                            File.Copy(serverFilePath, tempFilePath, true);
                            System.Diagnostics.Debug.WriteLine($"Đã copy file từ server {serverFilePath} đến {tempFilePath}");
                            
                            // Kiểm tra file đã được copy thành công
                            if (File.Exists(tempFilePath))
                            {
                                // Hiển thị file từ thư mục temp
                                ShowPdfInViewer(tempFilePath);
                                
                                // Hiển thị đường dẫn file server để người dùng biết
                                lblURL.Text = $"Đường dẫn file: {serverFilePath}";
                            }
                            else
                            {
                                lblURL.Text = "Không thể tải file PDF từ server.";
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Lỗi khi copy file từ server: {ex.Message}");
                            lblURL.Text = "Không thể tải file PDF từ server.";
                        }
                    }
                    else
                    {
                        // Chưa có file PDF, reset giá trị
                        // Đóng tài liệu hiện tại nếu có
                        try
                        {
                            if (pdfViewer.DocumentFilePath != null)
                            {
                                pdfViewer.CloseDocument();
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF: " + ex.Message);
                        }
                        
                        lblURL.Text = "Chưa có file PDF cho bệnh nhân này";
                    }
                    // Không tự động gọi btnChonFile_Click nữa
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xử lý sự kiện double click: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Dọn dẹp thư mục TempFile, xóa tất cả các file tạm
        /// </summary>
        private void CleanTempDirectory()
        {
            try
            {
                // Đóng tài liệu PDF đang mở để giải phóng file trước khi xóa
                try
                {
                    if (pdfViewer.DocumentFilePath != null)
                    {
                        pdfViewer.CloseDocument();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF: " + ex.Message);
                }

                // Đợi một chút để đảm bảo tài liệu đã được đóng hoàn toàn
                System.Threading.Thread.Sleep(100);
                
                string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                if (Directory.Exists(tempDirectory))
                {
                    // Lấy danh sách tất cả các file trong thư mục TempFile
                    string[] tempFiles = Directory.GetFiles(tempDirectory);
                    
                    // Xóa từng file
                    foreach (string file in tempFiles)
                    {
                        try
                        {
                            File.Delete(file);
                            System.Diagnostics.Debug.WriteLine($"Đã xóa file tạm: {file}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Không thể xóa file {file}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khi dọn dẹp thư mục TempFile: " + ex.Message);
            }
        }

        private void frmScanfileKQ_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Đóng tài liệu PDF đang mở trong pdfViewer để giải phóng file
                try
                {
                    if (pdfViewer.DocumentFilePath != null)
                    {
                        pdfViewer.CloseDocument();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF: " + ex.Message);
                }

                // Dọn sạch thư mục TempFile
                CleanTempDirectory();

                // Đóng kết nối database
                if (conpk != null && conpk.State != ConnectionState.Closed)
                {
                    conpk.Close();
                    conpk.Dispose();
                    conpk = null;
                }

                // Giải phóng bộ nhớ cho các đối tượng DataTable, DataSource
                if (gridDSBenhNhan.DataSource != null)
                {
                    if (gridDSBenhNhan.DataSource is DataTable dt)
                    {
                        dt.Dispose();
                    }
                    gridDSBenhNhan.DataSource = null;
                }

                if (comDSDoiTac.Properties.DataSource != null)
                {
                    if (comDSDoiTac.Properties.DataSource is DataTable dtDoiTac)
                    {
                        dtDoiTac.Dispose();
                    }
                    comDSDoiTac.Properties.DataSource = null;
                }

                if (comDVChiDinh.Properties.DataSource != null)
                {
                    if (comDVChiDinh.Properties.DataSource is DataTable dtDV)
                    {
                        dtDV.Dispose();
                    }
                    comDVChiDinh.Properties.DataSource = null;
                }

                // Gọi GC.Collect để giải phóng bộ nhớ không sử dụng
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đóng form: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatFile_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dữ liệu bệnh nhân trong grid không
                if (gridDSBenhNhan.DataSource == null || !(gridDSBenhNhan.DataSource is DataTable) || 
                    ((DataTable)gridDSBenhNhan.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu bệnh nhân để xuất file.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Lấy các hàng được chọn thông qua checkbox
                List<DataRow> selectedRows = new List<DataRow>();
                DataTable dataTable = (DataTable)gridDSBenhNhan.DataSource;
                
                // Kiểm tra xem có cột ChonFile không
                if (dataTable.Columns.Contains("ChonFile"))
                {
                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (Convert.ToInt32(row["ChonFile"]) == 1)
                        {
                            selectedRows.Add(row);
                        }
                    }
                }
                
                // Nếu không có hàng nào được chọn, lấy hàng hiện tại
                if (selectedRows.Count == 0)
                {
                    DataRow currentRow = viewDSBenhNhan.GetDataRow(viewDSBenhNhan.FocusedRowHandle);
                    if (currentRow != null)
                    {
                        selectedRows.Add(currentRow);
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn ít nhất một bệnh nhân để xuất file.", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                
                // Hiển thị hộp thoại chọn thư mục đích
                FolderBrowserDialog folderDialog = new FolderBrowserDialog();
                folderDialog.Description = "Chọn thư mục lưu các file PDF";
                folderDialog.ShowNewFolderButton = true;
                
                if (folderDialog.ShowDialog() != DialogResult.OK)
                {
                    return; // Người dùng đã hủy thao tác
                }
                
                // Tạo thư mục con với tên là ngày hiện tại
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string exportDirectory = Path.Combine(folderDialog.SelectedPath, currentDate);
                
                // Tạo thư mục nếu chưa tồn tại
                if (!Directory.Exists(exportDirectory))
                {
                    Directory.CreateDirectory(exportDirectory);
                }
                
                // Biến đếm số file đã xuất và số file lỗi
                int successCount = 0;
                int errorCount = 0;
                StringBuilder errorMessages = new StringBuilder();
                
                // Đảm bảo kết nối cơ sở dữ liệu đã được thiết lập
                CnPKham();
                
                // Xuất từng file PDF của các bệnh nhân được chọn
                foreach (DataRow dr in selectedRows)
                {
                    try
                    {
                        // Lấy thông tin bệnh nhân
                        string hoTen = dr["hoten"].ToString();
                        string namSinh = dr["namsinh"].ToString();
                        string soTieuBan = dr["SoTieuBan"].ToString();
                        
                        // Tạo tên file
                        string pdfFileName = GetFormattedFileName(hoTen, namSinh, soTieuBan);
                        
                        // Lấy ngày nhận mẫu từ dữ liệu bệnh nhân
                        string receivedDate = Convert.ToDateTime(dr["ngaynhan"]).ToString("yyyyMMdd");
                        
                        // Tìm kiếm file PDF trong thư mục theo ngày nhận mẫu
                        string sourceFilePath = FindPdfFile(pdfFileName, receivedDate);
                        
                        if (!string.IsNullOrEmpty(sourceFilePath) && File.Exists(sourceFilePath))
                        {
                            // Tạo đường dẫn đích
                            string destFilePath = Path.Combine(exportDirectory, pdfFileName);
                            
                            // Sao chép file
                            File.Copy(sourceFilePath, destFilePath, true);
                            successCount++;
                            
                            // Cập nhật trạng thái isScanedFile trong bảng GPB_NHANMAU
                            try
                            {
                                // Gọi phương thức BUS để cập nhật trạng thái
                                if (BUS.ScanFileBUS.UpdateScanFileStatus(soTieuBan, conpk))
                                {
                                    System.Diagnostics.Debug.WriteLine($"Đã cập nhật trạng thái isScanedFile cho số tiêu bản {soTieuBan}");
                                }
                            }
                            catch (Exception ex)
                            {
                                // Ghi log lỗi khi cập nhật trạng thái, nhưng không hiển thị thông báo lỗi
                                System.Diagnostics.Debug.WriteLine($"Lỗi khi cập nhật trạng thái isScanedFile cho số tiêu bản {soTieuBan}: {ex.Message}");
                            }
                        }
                        else
                        {
                            errorCount++;
                            errorMessages.AppendLine($"- Không tìm thấy file PDF cho bệnh nhân: {hoTen} - {soTieuBan}");
                        }
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        errorMessages.AppendLine($"- Lỗi khi xuất file cho {dr["hoten"]}: {ex.Message}");
                    }
                }
                
                // Hiển thị thông báo kết quả
                if (successCount > 0)
                {
                    string message = $"Đã xuất thành công {successCount} file PDF vào thư mục:\n{exportDirectory}";
                    
                    if (errorCount > 0)
                    {
                        message += $"\n\nCó {errorCount} lỗi xảy ra:\n{errorMessages}";
                    }
                    
                    MessageBox.Show(message, "Kết quả xuất file", MessageBoxButtons.OK, 
                        errorCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                    
                    // Mở thư mục chứa các file đã xuất
                    System.Diagnostics.Process.Start("explorer.exe", exportDirectory);
                }
                else
                {
                    MessageBox.Show($"Không xuất được file PDF nào.\n\nLỗi:\n{errorMessages}", "Kết quả xuất file", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file PDF: {ex.Message}", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tìm kiếm file PDF trong thư mục theo ngày nhận mẫu
        /// </summary>
        /// <param name="fileName">Tên file cần tìm</param>
        /// <param name="receivedDate">Ngày nhận mẫu (định dạng yyyyMMdd), nếu null sẽ tìm theo datTuNgay</param>
        /// <returns>Đường dẫn đầy đủ đến file nếu tìm thấy, ngược lại trả về chuỗi rỗng</returns>
        private string FindPdfFile(string fileName, string receivedDate = null)
        {
            try
            {
                // Lấy thư mục gốc lưu trữ PDF từ cấu hình
                string rootDirectory = GetPDFDirectory();
                
                // Nếu có ngày nhận mẫu cụ thể
                if (!string.IsNullOrEmpty(receivedDate))
                {
                    // Kiểm tra trong thư mục con theo ngày nhận mẫu
                    string specificFolder = Path.Combine(rootDirectory, receivedDate);
                    if (Directory.Exists(specificFolder))
                    {
                        string filePath = Path.Combine(specificFolder, fileName);
                        if (File.Exists(filePath))
                        {
                            return filePath;
                        }
                    }
                }
                else
                {
                    // Nếu không có ngày nhận mẫu cụ thể, tìm trong khoảng từ datTuNgay đến datDenNgay
                    DateTime startDate = datTuNgay.DateTime;
                    DateTime endDate = datDenNgay.DateTime;
                    
                    for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        string dateFolder = date.ToString("yyyyMMdd");
                        string folderPath = Path.Combine(rootDirectory, dateFolder);
                        
                        if (Directory.Exists(folderPath))
                        {
                            string filePath = Path.Combine(folderPath, fileName);
                            if (File.Exists(filePath))
                            {
                                return filePath;
                            }
                        }
                    }
                }
                
                // Nếu không tìm thấy trong các thư mục ngày nhận mẫu, tìm trong thư mục gốc (cho các file cũ)
                string rootFilePath = Path.Combine(rootDirectory, fileName);
                if (File.Exists(rootFilePath))
                {
                    return rootFilePath;
                }
                
                // Cuối cùng, tìm trong thư mục TempFile
                string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                if (Directory.Exists(tempDirectory))
                {
                    string tempFilePath = Path.Combine(tempDirectory, fileName);
                    if (File.Exists(tempFilePath))
                    {
                        return tempFilePath;
                    }
                }
                
                // Không tìm thấy file
                return string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi tìm file PDF: {ex.Message}");
                return string.Empty;
            }
        }

        private void temChkChon_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // Lấy control đang được thay đổi
                DevExpress.XtraEditors.CheckEdit checkEdit = sender as DevExpress.XtraEditors.CheckEdit;
                if (checkEdit == null) return;

                // Lấy giá trị đã được chọn
                bool isChecked = checkEdit.Checked;
                
                // Hiển thị thông tin của bệnh nhân nếu được chọn
                if (isChecked)
                {
                    int focusedRowHandle = viewDSBenhNhan.FocusedRowHandle;
                    if (focusedRowHandle >= 0)
                    {
                        DataRow dr = viewDSBenhNhan.GetDataRow(focusedRowHandle);
                        if (dr != null)
                        {
                            // Cập nhật trường ChonFile trong DataRow nếu có
                            if (dr.Table.Columns.Contains("ChonFile"))
                            {
                                dr["ChonFile"] = 1;
                            }
                        }
                    }
                }
                else
                {
                    int focusedRowHandle = viewDSBenhNhan.FocusedRowHandle;
                    if (focusedRowHandle >= 0)
                    {
                        DataRow dr = viewDSBenhNhan.GetDataRow(focusedRowHandle);
                        if (dr != null)
                        {
                            // Cập nhật trường ChonFile trong DataRow nếu có
                            if (dr.Table.Columns.Contains("ChonFile"))
                            {
                                dr["ChonFile"] = 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi xử lý sự kiện CheckedChanged: {ex.Message}");
            }
        }

        private void btnXoaFile_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có bệnh nhân được chọn không
                if (string.IsNullOrEmpty(txtSoTieuBan.Text))
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân trước khi xóa file PDF.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin bệnh nhân được chọn
                DataRow dr = viewDSBenhNhan.GetDataRow(viewDSBenhNhan.FocusedRowHandle);
                if (dr == null)
                {
                    MessageBox.Show("Không thể xác định thông tin bệnh nhân. Vui lòng chọn lại bệnh nhân.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra xem đã có file PDF trên server chưa
                string namSinh = dr["namsinh"].ToString();
                string pdfFileName = GetFormattedFileName(txtHoTen.Text, namSinh, txtSoTieuBan.Text);
                string receivedDate = Convert.ToDateTime(dr["ngaynhan"]).ToString("yyyyMMdd");
                string serverFilePath = FindPdfFile(pdfFileName, receivedDate);

                // Tạo đường dẫn đến file tạm
                string tempDirectory = Path.Combine(Application.StartupPath, "TempFile");
                string tempFilePath = Path.Combine(tempDirectory, pdfFileName);

                bool hasServerFile = !string.IsNullOrEmpty(serverFilePath) && File.Exists(serverFilePath);
                bool hasTempFile = File.Exists(tempFilePath);
                
                if (!hasServerFile && !hasTempFile)
                {
                    MessageBox.Show("Không tìm thấy file PDF cho bệnh nhân này ở cả server và thư mục tạm.", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa file PDF của bệnh nhân {txtHoTen.Text} không?", 
                    "Xác nhận xóa", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Đóng tài liệu trước khi xóa
                    try
                    {
                        if (pdfViewer.DocumentFilePath != null)
                        {
                            pdfViewer.CloseDocument();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Lỗi khi đóng tài liệu PDF: " + ex.Message);
                    }

                    // Xóa file tạm nếu có
                    if (hasTempFile)
                    {
                        File.Delete(tempFilePath);
                        System.Diagnostics.Debug.WriteLine($"Đã xóa file tạm: {tempFilePath}");
                    }
                    
                    // Xóa file trên server nếu có
                    if (hasServerFile)
                    {
                        File.Delete(serverFilePath);
                        System.Diagnostics.Debug.WriteLine($"Đã xóa file trên server: {serverFilePath}");
                    }

                    // Reset trạng thái isScanedFile trong cơ sở dữ liệu
                    string soTieuBan = txtSoTieuBan.Text.Trim();
                    
                    // Đảm bảo kết nối cơ sở dữ liệu đã được thiết lập
                    CnPKham();
                    
                    if (BUS.ScanFileBUS.ResetScanFileStatus(soTieuBan, conpk))
                    {
                        // Cập nhật trạng thái trên DataRow
                        if (dr.Table.Columns.Contains("isScanedFile"))
                        {
                            dr["isScanedFile"] = 0;
                        }
                        
                        // Bỏ chọn checkbox
                        if (dr.Table.Columns.Contains("ChonFile"))
                        {
                            dr["ChonFile"] = 0;
                        }
                        
                        // Refresh dòng hiện tại để cập nhật định dạng màu sắc
                        viewDSBenhNhan.RefreshRow(viewDSBenhNhan.FocusedRowHandle);
                        
                        // Reset thông tin hiển thị
                        lblURL.Text = "Chưa có file PDF cho bệnh nhân này";
                        
                        MessageBox.Show("Đã xóa file PDF thành công.", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Đã xóa file PDF nhưng không thể cập nhật trạng thái trong cơ sở dữ liệu.", 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa file PDF: " + ex.Message, "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}