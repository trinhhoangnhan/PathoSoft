using BUS;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraReports.UI;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PathoSoft
{
    public partial class frmTech_1_MoTaDaiThe : Form
    {
        private SqlConnection conpk;
        public static string _strConnectPK;

        private DataTable _dtBlock;
        private DataTable _dtHinhAnh;
        private ImageList _imageListDaiThe;
        private string sThuGoc = string.Empty;
        private const int MaxDaiTheImageCount = 12;
        private const int MaxPrintImageCount = 2;
        private string _currentBlockId;
        private Dictionary<string, string> _currentOriginalBlockValues = new Dictionary<string, string>();
        private bool _isChangingBlock;
        private bool _isLoadingData;
        private bool _isParsingManualDescription;
        private long _currentMoTaDaiTheID;
        private string _soTieuBanTam;
        private DateTime _ngayNhanMau = DateTime.Today;
        private int _currentTrangThaiSoTieuBan = 0;
        private int _currentTrangThaiXuLy = 0;
        private bool _currentIsLocked = false;

        public frmTech_1_MoTaDaiThe()
        {
            InitializeComponent();
        }

        private void accordionControlElement1_Click(object sender, EventArgs e)
        {
        }

        private DataView dvVietTat = null;
        private void frmTech_1_MoTaDaiThe_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoadingData = true;
                CnPKham();
                getPathStrHinh(conpk);
                InitDefaultControlState();
                uct_AnomationCapture1.Dock = DockStyle.Fill;
                uct_AnomationCapture1.Enabled = true;

                dvVietTat = VietTatBUS.GetVietTatAll(conpk).DefaultView;
                dvVietTat.Sort = "ChuTat";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi load màn hình mô tả đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void InitDefaultControlState()
        {
            _currentMoTaDaiTheID = 0;
            _soTieuBanTam = string.Empty;
            _ngayNhanMau = DateTime.Today;
            _currentBlockId = string.Empty;
            _currentOriginalBlockValues.Clear();
            _currentTrangThaiSoTieuBan = 0;
            _currentTrangThaiXuLy = 0;
            _currentIsLocked = false;

            //EnsureTrangThaiRadioItems();
            //radTrangThaiSoTieuBan.EditValue = _currentTrangThaiXuLy;
            //radTrangThaiSoTieuBan.Enabled = false;

            // Bỏ phần nhập số lượng lam. Số lam nội bộ mặc định = số lượng block đúc.
            txtSoLuongLam.Visible = false;
            labelSoLuongLam.Visible = false;

            txtSoTieuBan.Enabled = true;
            txtSoTieuBan.Text = string.Empty;
            txtIDNguoiLamDaiThe.Enabled = true;
            txtSlgMau.Enabled = true;
            txtSLgBlock.Enabled = true;
            txtIDCassette.Enabled = true;

            txtSlgMau.Text = "1";
            txtSLgBlock.Text = "1";
            txtKichThuocTong.Text = string.Empty;
            txtViTriLayMau.Text = string.Empty;
            txtKichThuoc.Text = string.Empty;
            txtSoLuongManhMo.Text = string.Empty;
            txtSoLuongBlock.Text = "1";
            txtSoLuongLam.Text = "1";
            txtNoiDungDaiThe.Text = string.Empty;
            txtNoiDungDaiThe.Enabled = false;
            if (chkNhapTayMoTa != null)
                chkNhapTayMoTa.Checked = true; // mặc định: nhập tay, không tự sinh câu mô tả block
            listBlock.Enabled = true;

            SetThongTinHCEditable(true);
            ClearThongTinHC();
            InitListBlock();
            InitImageList();
            ClearBlockList();
            ClearImageList();

            SetButtonState(false);
        }

        /// <summary>
        /// Thiết lập trạng thái các nút thao tác theo việc ca mô tả đại thể đã được lưu hay chưa.
        /// hasSavedData = false: dữ liệu mới, chỉ cho Lưu.
        /// hasSavedData = true: đã có dữ liệu, cho Cập nhật / Xóa / In cassette / In đại thể.
        /// </summary>
        private void SetButtonState(bool hasSavedData)
        {
            btnLuu.Enabled = !hasSavedData;
            btnUpd.Enabled = hasSavedData;
            btnDel.Enabled = hasSavedData;
            btnInCassette.Enabled = hasSavedData;
            btnInKQDaiThe.Enabled = hasSavedData;
        }

        //private void EnsureTrangThaiRadioItems()
        //{
        //    // Từ phiên bản v4.18, RadioGroup này chỉ dùng để HIỂN THỊ
        //    // trạng thái xử lý GPB_TECH_MoTaDaiThe.TrangThaiXuLy.
        //    // Không còn dùng để chọn trạng thái cấp số tiêu bản.
        //    radTrangThaiSoTieuBan.Properties.Items.Clear();
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(0, "Mới tạo"));
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(1, "Đang mô tả"));
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(2, "Đã hoàn tất đại thể"));
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(3, "Đã chuyển nhập KQ"));
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(4, "Đã khóa/KQ GPB"));
        //    radTrangThaiSoTieuBan.Properties.Items.Add(new RadioGroupItem(9, "Hủy"));
        //    radTrangThaiSoTieuBan.Enabled = false;
        //}

        private void InitListBlock()
        {
            _dtBlock = new DataTable();
            _dtBlock.Columns.Add("MaBlock", typeof(string));
            _dtBlock.Columns.Add("ParentID", typeof(string));
            _dtBlock.Columns.Add("TenBlock", typeof(string));
            _dtBlock.Columns.Add("ViTriLayMau", typeof(string));
            _dtBlock.Columns.Add("KichThuoc", typeof(string));
            _dtBlock.Columns.Add("SoLuongManhMo", typeof(int));
            _dtBlock.Columns.Add("SoLuongBlock", typeof(int));
            _dtBlock.Columns.Add("SoLuongLam", typeof(int));
            _dtBlock.Columns.Add("MoTaBlock", typeof(string));
            _dtBlock.Columns.Add("ThuTu", typeof(int));

            listBlock.BeginUpdate();
            try
            {
                listBlock.DataSource = null;
                listBlock.Columns.Clear();
                listBlock.KeyFieldName = "MaBlock";
                listBlock.ParentFieldName = "ParentID";
                listBlock.OptionsBehavior.Editable = false; // v4.11: listBlock chỉ hiển thị, dữ liệu đồng bộ một chiều từ phần thông tin đại thể
                listBlock.OptionsView.ShowIndicator = false;
                listBlock.OptionsView.ShowColumns = true;
                listBlock.OptionsView.ShowHorzLines = true;
                listBlock.OptionsView.ShowVertLines = true;
                listBlock.OptionsBehavior.AutoPopulateColumns = false;

                AddTreeColumn("MaBlock", "Block", 130, 0);
                AddTreeColumn("ViTriLayMau", "Vị trí", 160, 1);
                AddTreeColumn("KichThuoc", "Kích thước", 110, 2);
                AddTreeColumn("SoLuongManhMo", "Mảnh", 60, 3);
                AddTreeColumn("SoLuongBlock", "Block", 60, 4);
                AddTreeColumn("MoTaBlock", "Mô tả", 320, 5);

                listBlock.DataSource = _dtBlock;
            }
            finally
            {
                listBlock.EndUpdate();
            }
        }

        private void ClearBlockList()
        {
            _currentBlockId = string.Empty;
            _currentOriginalBlockValues.Clear();
            if (_dtBlock != null)
                _dtBlock.Clear();

            listBlock.BeginUpdate();
            try
            {
                listBlock.DataSource = null;
                listBlock.DataSource = _dtBlock;
                listBlock.RefreshDataSource();
            }
            finally
            {
                listBlock.EndUpdate();
            }

            txtNoiDungDaiThe.Text = string.Empty;
        }

        private void InitImageList()
        {
            if (_dtHinhAnh == null)
            {
                _dtHinhAnh = new DataTable();
                _dtHinhAnh.Columns.Add("HinhAnhID", typeof(long));
                _dtHinhAnh.Columns.Add("MoTaDaiTheID", typeof(long));
                _dtHinhAnh.Columns.Add("SoTieuBan", typeof(string));
                _dtHinhAnh.Columns.Add("SoTieuBanTam", typeof(string));
                _dtHinhAnh.Columns.Add("LoaiHinh", typeof(string));
                _dtHinhAnh.Columns.Add("TenFile", typeof(string));
                _dtHinhAnh.Columns.Add("DuongDanFile", typeof(string));
                _dtHinhAnh.Columns.Add("MoTa", typeof(string));
                _dtHinhAnh.Columns.Add("ThuTu", typeof(int));
                _dtHinhAnh.Columns.Add("IsPrint", typeof(bool));
            }

            if (_imageListDaiThe == null)
            {
                _imageListDaiThe = new ImageList();
                _imageListDaiThe.ImageSize = new Size(96, 72);
                _imageListDaiThe.ColorDepth = ColorDepth.Depth32Bit;
            }

            ilbListImage.ImageList = _imageListDaiThe;
            ConfigureImageListHorizontalView();
        }

        private void ClearImageList()
        {
            if (_dtHinhAnh != null) _dtHinhAnh.Clear();
            if (_imageListDaiThe != null) _imageListDaiThe.Images.Clear();
            ilbListImage.Items.Clear();
        }

        private void AddTreeColumn(string fieldName, string caption, int width, int visibleIndex)
        {
            var col = listBlock.Columns.Add();
            col.FieldName = fieldName;
            col.Caption = caption;
            col.Visible = true;
            col.VisibleIndex = visibleIndex;
            col.Width = width;
            col.OptionsColumn.AllowEdit = fieldName != "MaBlock" && fieldName != "TenBlock";
            col.OptionsColumn.ReadOnly = fieldName == "MaBlock" || fieldName == "TenBlock";
        }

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
                conpk = Uit.it_Conn.getConnect(_strConnectPK);
            }
        }

        public void getPathStrHinh(SqlConnection con)
        {
            // Giữ đúng cách lấy đường dẫn gốc lưu hình như frmChupHinh_DSV2:
            // GetURLHinh(hensu.URLHINH_CONF) -> lấy cột GiaTri -> gán vào sThuGoc.
            string strPathHinh = string.Empty;
            DataTable dtUrl = GetThongTinSearchBUS.GetURLHinh(hensu.URLHINH_CONF, con);
            if (dtUrl != null && dtUrl.Rows.Count > 0)
            {
                strPathHinh = Convert.ToString(dtUrl.Rows[0]["GiaTri"]);
            }
            sThuGoc = strPathHinh;
        }

        private void uct_AnomationCapture1_Load(object sender, EventArgs e)
        {
        }

        private void txtSoTieuBan_EditValueChanged(object sender, EventArgs e)
        {
        }

        private void txtSoTieuBan_Leave(object sender, EventArgs e)
        {
            btngo_Click(sender, e);
        }

        private void btngo_Click(object sender, EventArgs e)
        {
            try
            {
                string soNhap = NormalizeSoTieuBan(txtSoTieuBan.Text);
                if (string.IsNullOrWhiteSpace(soNhap)) return;

                CnPKham();

                if (LoadMoTaDaiTheIfExists(soNhap))
                    return;

                DataTable dtNhanMau = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(soNhap, conpk);
                _isLoadingData = true;
                _currentMoTaDaiTheID = 0;
                _currentIsLocked = false;
                _currentTrangThaiXuLy = 0;
                //radTrangThaiSoTieuBan.EditValue = _currentTrangThaiXuLy;
                txtSoTieuBan.Text = soNhap;

                if (dtNhanMau != null && dtNhanMau.Rows.Count > 0)
                {
                    _currentTrangThaiSoTieuBan = 1; // Số tiêu bản đã tồn tại ở GPB_NHANMAU.
                    SetThongTinHCEditable(false);
                    FillThongTinHCFromNhanMau(dtNhanMau.Rows[0]);
                }
                else
                {
                    // Cho phép người dùng nhập số tiêu bản thủ công. Không tạo số tạm tự động.
                    _currentTrangThaiSoTieuBan = 0;
                    _ngayNhanMau = DateTime.Today;
                    SetThongTinHCEditable(true);
                    ClearThongTinHC();
                    txtHoTen.Focus();
                }

                txtSoLuongBlock.Text = string.IsNullOrWhiteSpace(txtSoLuongBlock.Text) ? "1" : txtSoLuongBlock.Text;
                txtSoLuongLam.Text = txtSoLuongBlock.Text;
                GenerateBlockList(ToInt(txtSLgBlock.Text, 1), true);
                SetButtonState(false);
                ApplyLockedState(false);
            }
            catch (Exception ex)
            {
                //XtraMessageBox.Show(this, "Lỗi tìm/load số tiêu bản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void txtSLgBlock_EditValueChanged(object sender, EventArgs e)
        {
            // Không tạo danh sách ngay khi đang gõ để tránh reset dữ liệu. Tạo ở txtSLgBlock_Leave.
        }

        private void txtSLgBlock_Leave(object sender, EventArgs e)
        {
            if (_isLoadingData) return;
            int count = ToInt(txtSLgBlock.Text, 1);
            if (count <= 0) count = 1;
            txtSLgBlock.Text = count.ToString();
            GenerateBlockList(count, true);
        }

        private void radTrangThaiSoTieuBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Từ v4.18 bỏ xử lý chọn trạng thái cấp số tiêu bản.
            // Control này chỉ hiển thị TrangThaiXuLy nên không xử lý event.
        }

        private void TaoVaGanSoTieuBanTamLenForm()
        {
            // Không còn tự tạo số tiêu bản tạm khi chọn trạng thái.
            // Số tiêu bản mới được tạo bằng nút btnTaoMoi_Click.
        }

        private void GenerateBlockList(int count, bool askBeforeReset)
        {
            if (count <= 0) count = 1;

            Dictionary<string, Dictionary<string, object>> oldRows = SnapshotBlockRows();
            bool hasOldData = oldRows.Values.Any(r => HasBlockDataSnapshot(r));

            if (askBeforeReset && hasOldData && _dtBlock != null && count != _dtBlock.Rows.Count)
            {
                DialogResult result = XtraMessageBox.Show(this,
                    "Danh sách block hiện tại đã có dữ liệu. Anh có muốn tạo lại danh sách block theo số lượng mới không?",
                    "Xác nhận tạo lại block",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;
            }

            string prefix = NormalizeSoTieuBan(txtSoTieuBan.Text);
            if (string.IsNullOrWhiteSpace(prefix))
            {
                ClearBlockList();
                txtNoiDungDaiThe.Enabled = false;
                XtraMessageBox.Show(this, "Chưa có số tiêu bản hoặc số tiêu bản tạm nên chưa thể tạo danh sách block.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string viTriMacDinh = FirstNonEmpty(txtViTriLayMau.Text, txtChatBP.Text);
            string kichThuocMacDinh = txtKichThuoc.Text;
            object soManhMacDinh = DbInt(txtSoLuongManhMo.Text);
            object soBlockMacDinh = DbInt(txtSoLuongBlock.Text);
            object soLamMacDinh = DbInt(txtSoLuongBlock.Text);

            _currentBlockId = string.Empty;
            _currentOriginalBlockValues.Clear();
            _dtBlock.Rows.Clear();

            for (int i = 1; i <= count; i++)
            {
                string maBlock = BuildBlockCode(prefix, i);
                DataRow row = _dtBlock.NewRow();
                row["MaBlock"] = maBlock;
                row["ParentID"] = DBNull.Value;
                row["TenBlock"] = maBlock;
                row["ViTriLayMau"] = viTriMacDinh;
                row["KichThuoc"] = string.IsNullOrWhiteSpace(kichThuocMacDinh) ? (object)DBNull.Value : kichThuocMacDinh;
                row["SoLuongManhMo"] = soManhMacDinh;
                row["SoLuongBlock"] = soBlockMacDinh == DBNull.Value ? 1 : soBlockMacDinh;
                row["SoLuongLam"] = row["SoLuongBlock"];
                row["ThuTu"] = i;

                if (oldRows.ContainsKey(maBlock))
                {
                    CopyBlockValues(oldRows[maBlock], row);
                }
                else
                {
                    row["MoTaBlock"] = BuildDefaultBlockDescription(row, count);
                }

                _dtBlock.Rows.Add(row);
            }

            listBlock.BeginUpdate();
            try
            {
                listBlock.DataSource = null;
                listBlock.DataSource = _dtBlock;
                listBlock.RefreshDataSource();
                listBlock.ForceInitialize();
                listBlock.ExpandAll();
            }
            finally
            {
                listBlock.EndUpdate();
            }

            listBlock.Enabled = true;
            txtNoiDungDaiThe.Enabled = !_currentIsLocked && count > 0;
            if (listBlock.Nodes.Count > 0)
            {
                listBlock.FocusedNode = listBlock.Nodes[0];
                LoadSelectedBlockToEditors(listBlock.FocusedNode);
            }
            else
            {
                LoadSelectedBlockToEditors(null);
            }
        }

        private string BuildBlockCode(string prefix, int index)
        {
            return prefix + GetAlphabetCode(index);
        }

        private string GetAlphabetCode(int index)
        {
            if (index <= 0) return string.Empty;
            string result = string.Empty;
            int value = index;
            while (value > 0)
            {
                value--;
                result = Convert.ToChar('A' + (value % 26)) + result;
                value /= 26;
            }
            return result;
        }

        private string BuildDefaultBlockDescription(DataRow row, int totalBlockCount)
        {
            if (row == null) return string.Empty;

            // Checked = nhập tay: không tự tạo/ghi đè câu mô tả block.
            if (IsNhapTayMoTa())
                return Convert.ToString(row["MoTaBlock"]);

            string maBlock = Convert.ToString(row["MaBlock"]).Trim();
            string viTri = Convert.ToString(row["ViTriLayMau"]).Trim();
            string kichThuoc = Convert.ToString(row["KichThuoc"]).Trim();
            string soManh = Convert.ToString(row["SoLuongManhMo"]).Trim();
            string soBlock = Convert.ToString(row["SoLuongBlock"]).Trim();

            if (string.IsNullOrWhiteSpace(viTri))
                viTri = txtChatBP.Text.Trim();

            return string.Format(
                "Block {0}: Cắt từ {1} của mẫu gửi có kích thước {2} với {3} mô, được đúc thành {4} block.",
                SafeText(maBlock),
                SafeText(viTri),
                SafeText(kichThuoc),
                SafeText(soManh),
                SafeText(soBlock)
            );
        }

        private bool IsNhapTayMoTa()
        {
            return chkNhapTayMoTa == null || chkNhapTayMoTa.Checked;
        }

        private string SafeText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "..." : value.Trim();
        }

        private void RefreshDefaultBlockDescription(DataRow row, bool overwriteIfBlankOnly)
        {
            if (row == null) return;

            // Nhập tay: tuyệt đối không tự sinh lại câu mô tả block.
            if (IsNhapTayMoTa()) return;

            string current = Convert.ToString(row["MoTaBlock"]);
            string generated = BuildDefaultBlockDescription(row, _dtBlock == null ? 1 : _dtBlock.Rows.Count);

            if (!overwriteIfBlankOnly || string.IsNullOrWhiteSpace(current) || current.Contains("...") || IsDefaultBlockDescription(current))
                row["MoTaBlock"] = generated;
        }

        private bool IsDefaultBlockDescription(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            string v = value.Trim().ToLower();
            return v.StartsWith("block ")
                && (v.Contains(" cắt từ ") || v.Contains(": từ "))
                && v.Contains(" kích thước ")
                && v.Contains(" đúc thành ");
        }

        private void listBlock_FocusedNodeChanged(object sender, FocusedNodeChangedEventArgs e)
        {
            if (_isChangingBlock || _isLoadingData) return;
            try
            {
                // v4.12: khi click/chọn một block trên listBlock thì đổ thông tin của dòng đó
                // lên các ô nhập liệu đại thể để người dùng xem hoặc chỉnh sửa tiếp.
                // Để tránh vòng lặp đồng bộ, LoadSelectedBlockToEditors sẽ bật _isLoadingData nội bộ.
                LoadSelectedBlockToEditors(e.Node);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi chọn block: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNoiDungDaiThe_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoadingData || string.IsNullOrWhiteSpace(_currentBlockId)) return;
            DataRow row = GetDataRowByBlock(_currentBlockId);
            if (row != null)
            {
                row["MoTaBlock"] = DbString(txtNoiDungDaiThe.Text);

                // Khi nhập tay, tự phân tích câu mẫu để lấy kích thước và số mảnh mô.
                // Ví dụ: "Mẫu mô d# 2mm, 01 mô trong 1 block - hết mẫu"
                if (IsNhapTayMoTa())
                    TryParseManualSampleDescriptionToEditors(txtNoiDungDaiThe.Text);

                listBlock.RefreshDataSource();
            }
        }

        private void listBlock_CellValueChanged(object sender, DevExpress.XtraTreeList.CellValueChangedEventArgs e)
        {
            // v4.12: listBlock vẫn không phải nơi nhập liệu chính.
            // Khi click chọn block thì thông tin được show lên editor; khi sửa thì sửa ở editor.
            // Handler này giữ rỗng để tránh đồng bộ ngược tự động khi TreeList phát sinh sự kiện nội bộ.
            return;
        }

        private void BlockEditor_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoadingData) return;
            try
            {
                ApplyDaiTheEditorToCurrentBlock(!IsNhapTayMoTa());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi đồng bộ thông tin đại thể vào block: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HeaderMoTa_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoadingData) return;
            try
            {
                // Kích thước tổng chỉ ảnh hưởng mô tả tổng hợp khi lưu/in.
                // Nếu chất bệnh phẩm thay đổi và vị trí lấy mẫu đang trống thì lấy chất bệnh phẩm làm vị trí mặc định.
                if (sender == txtChatBP && string.IsNullOrWhiteSpace(txtViTriLayMau.Text))
                {
                    txtViTriLayMau.Text = txtChatBP.Text;
                }

                ApplyDaiTheEditorToCurrentBlock(!IsNhapTayMoTa());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi đồng bộ thông tin đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void chkNhapTayMoTa_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoadingData) return;

            try
            {
                // Checked = nhập tay: giữ nguyên nội dung người dùng đang nhập.
                if (IsNhapTayMoTa()) return;

                // Unchecked = tự động: sinh lại câu mô tả cho block hiện tại theo các ô thông tin đại thể.
                ApplyDaiTheEditorToCurrentBlock(true);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi đổi phương pháp nhập mô tả: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class ParsedSampleDescription
        {
            public string KichThuoc { get; set; }
            public string SoLuongManhMo { get; set; }
            public bool HasValue
            {
                get
                {
                    return !string.IsNullOrWhiteSpace(KichThuoc)
                        || !string.IsNullOrWhiteSpace(SoLuongManhMo);
                }
            }
        }

        private ParsedSampleDescription ParseManualSampleDescription(string text)
        {
            ParsedSampleDescription result = new ParsedSampleDescription();
            if (string.IsNullOrWhiteSpace(text)) return result;

            // Lấy kích thước sau ký hiệu d#.
            // Ví dụ: d# 2mm, d#2 mm, D # 0.3cm.
            Match sizeMatch = Regex.Match(
                text,
                @"d\s*#\s*(?<size>\d+(?:[\.,]\d+)?\s*(?:mm|cm|m|µm|um)?)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (sizeMatch.Success)
            {
                result.KichThuoc = sizeMatch.Groups["size"].Value.Trim().Replace(',', '.');
            }

            // Lấy số đứng trước chữ "mô". Trường hợp "Mẫu mô" không có số đứng trước nên không match.
            // Ví dụ: "01 mô" => 1, "2 mô" => 2.
            Match tissueCountMatch = Regex.Match(
                text,
                @"(?<!\w)(?<qty>\d+)\s*mô\b",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (tissueCountMatch.Success)
            {
                int qty;
                if (int.TryParse(tissueCountMatch.Groups["qty"].Value, out qty))
                    result.SoLuongManhMo = qty.ToString();
            }

            return result;
        }

        private void TryParseManualSampleDescriptionToEditors(string text)
        {
            if (_isParsingManualDescription) return;

            ParsedSampleDescription parsed = ParseManualSampleDescription(text);
            if (parsed == null || !parsed.HasValue) return;

            bool oldLoading = _isLoadingData;
            try
            {
                _isParsingManualDescription = true;
                _isLoadingData = true;

                if (!string.IsNullOrWhiteSpace(parsed.KichThuoc) && txtKichThuoc.Text != parsed.KichThuoc)
                    txtKichThuoc.Text = parsed.KichThuoc;

                if (!string.IsNullOrWhiteSpace(parsed.SoLuongManhMo) && txtSoLuongManhMo.Text != parsed.SoLuongManhMo)
                    txtSoLuongManhMo.Text = parsed.SoLuongManhMo;
            }
            finally
            {
                _isLoadingData = oldLoading;
                _isParsingManualDescription = false;
            }

            // Đồng bộ lại các giá trị vừa parse vào dòng block hiện tại nhưng KHÔNG ghi đè MoTaBlock.
            ApplyDaiTheEditorToCurrentBlock(false);
        }

        private void frmTech_1_MoTaDaiThe_KeyUp(object sender, KeyEventArgs e)
        {
            if (e == null) return;

            switch (e.KeyCode)
            {
                case Keys.F1:
                    // F2: Chụp hình đại thể.
                    e.Handled = true;
                    CaptureDaiTheImage();
                    return;

                case Keys.F3:
                    // F3: Lưu mô tả đại thể.
                    e.Handled = true;
                    if (btnLuu != null && btnLuu.Enabled)
                        btnLuu_Click(btnLuu, EventArgs.Empty);
                    return;

                case Keys.F5:
                    // F5: Cập nhật mô tả đại thể.
                    e.Handled = true;
                    if (btnUpd != null && btnUpd.Enabled)
                        btnUpd_Click(btnUpd, EventArgs.Empty);
                    return;

                case Keys.F11:
                    // F11: Chuyển về số tiêu bản trước.
                    e.Handled = true;
                    if (btnPrevious != null && btnPrevious.Enabled)
                        btnPrevious_Click(btnPrevious, EventArgs.Empty);
                    return;

                case Keys.F12:
                    // F12: Chuyển sang số tiêu bản tiếp theo.
                    e.Handled = true;
                    if (btnNext != null && btnNext.Enabled)
                        btnNext_Click(btnNext, EventArgs.Empty);
                    return;
            }
        }

        private void CaptureDaiTheImage()
        {
            try
            {
                string so = NormalizeSoTieuBan(txtSoTieuBan.Text);
                if (string.IsNullOrWhiteSpace(so))
                {
                    XtraMessageBox.Show(this, "Vui lòng nhập hoặc tạo số tiêu bản trước khi chụp hình đại thể.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_dtHinhAnh == null) InitImageList();
                if (_dtHinhAnh.Rows.Count >= MaxDaiTheImageCount)
                {
                    XtraMessageBox.Show(this, "Chỉ được chụp tối đa 12 hình đại thể cho một số tiêu bản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Bitmap snapshot = uct_ChupHinh.CaptureImage();
                if (snapshot == null) return;

                string folder = GetDaiTheImageFolder(so);
                Directory.CreateDirectory(folder);
                int stt = GetNextImageIndex(so);
                string fileName = string.Format("DT{0}{1:00}.jpg", so, stt);
                string filePath = Path.Combine(folder, fileName);

                using (snapshot)
                {
                    SaveImageAsFullHD(snapshot, filePath);
                    AddImageRowAndListItem(fileName, fileName, stt, false, null);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi chụp/lưu hình đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SaveImageAsFullHD(Image source, string filePath)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));

            using (Bitmap resized = ResizeImageToFullHD(source))
            {
                SaveJpeg(resized, filePath, 90L);
            }
        }

        private Bitmap ResizeImageToFullHD(Image source)
        {
            const int maxWidth = 1920;
            const int maxHeight = 1080;

            int width = source.Width;
            int height = source.Height;
            if (width <= 0 || height <= 0)
                return new Bitmap(source);

            double ratio = Math.Min((double)maxWidth / width, (double)maxHeight / height);

            // Chỉ resize xuống Full HD, không phóng lớn ảnh nhỏ để tránh giảm chất lượng.
            if (ratio >= 1.0)
                return new Bitmap(source);

            int newWidth = Math.Max(1, (int)Math.Round(width * ratio));
            int newHeight = Math.Max(1, (int)Math.Round(height * ratio));

            Bitmap result = new Bitmap(newWidth, newHeight);
            result.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.DrawImage(source, 0, 0, newWidth, newHeight);
            }

            return result;
        }

        private void SaveJpeg(Image image, string filePath, long quality)
        {
            ImageCodecInfo jpgEncoder = ImageCodecInfo.GetImageEncoders()
                .FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);

            if (jpgEncoder == null)
            {
                image.Save(filePath, ImageFormat.Jpeg);
                return;
            }

            using (EncoderParameters encoderParams = new EncoderParameters(1))
            {
                encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                image.Save(filePath, jpgEncoder, encoderParams);
            }
        }

        private void ConfigureImageListHorizontalView()
        {
            // ImageListBoxControl tùy version DevExpress có thể có/không có các property này.
            // Dùng reflection để không làm lỗi compile khi project đang dùng version khác.
            SetControlPropertyIfExists(ilbListImage, "MultiColumn", true);
            SetControlPropertyIfExists(ilbListImage, "HorizontalScrollbar", true);
            SetControlPropertyIfExists(ilbListImage, "ColumnWidth", 125);
            SetControlPropertyIfExists(ilbListImage, "ItemHeight", 86);
        }

        private void SetControlPropertyIfExists(object control, string propertyName, object value)
        {
            if (control == null) return;
            var prop = control.GetType().GetProperty(propertyName);
            if (prop == null || !prop.CanWrite) return;
            try
            {
                prop.SetValue(control, value, null);
            }
            catch
            {
                // Bỏ qua nếu DevExpress version hiện tại không hỗ trợ gán property này.
            }
        }

        private string GetDaiTheImageFolder(string soTieuBan)
        {
            return GetDaiTheImageFolder(soTieuBan, _ngayNhanMau, true);
        }

        private string GetDaiTheImageFolder(string soTieuBan, DateTime ngayNhanOrMoTa, bool createIfMissing)
        {
            /*
                Làm theo nguyên tắc lưu hình của frmChupHinh_DSV2:
                1. sThuGoc được lấy từ getPathStrHinh() qua URLHINH_CONF.
                2. Tạo thư mục theo năm/tháng: {sThuGoc}\yyyy\yyMM.
                3. Hình đại thể tạo thêm thư mục con: DT{sotieuban}.

                Ví dụ:
                {sThuGoc}\2026\2606\DTB26-00001\DTB26-0000101.jpg
            */
            string root = sThuGoc;
            if (string.IsNullOrWhiteSpace(root))
                root = Path.Combine(Application.StartupPath, "PictureTemp");

            DateTime dt = ngayNhanOrMoTa == default(DateTime) ? DateTime.Today : ngayNhanOrMoTa;
            string namThang = string.Format("{0}{1:00}", dt.Year, dt.Month);
            string urlNam = Path.Combine(root, namThang.Substring(0, 4));
            string urlThang = Path.Combine(urlNam, namThang.Substring(2, 4));
            string urlDaiThe = Path.Combine(urlThang, "DT" + soTieuBan);

            if (createIfMissing)
            {
                Directory.CreateDirectory(urlNam);
                Directory.CreateDirectory(urlThang);
                Directory.CreateDirectory(urlDaiThe);
            }

            return urlDaiThe;
        }

        private IEnumerable<string> GetDaiTheImageFolderCandidates(string soTieuBan)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) yield break;

            // Đường dẫn chuẩn mới, theo năm/tháng giống frmChupHinh_DSV2.
            yield return GetDaiTheImageFolder(soTieuBan, _ngayNhanMau, false);

            // Trường hợp dữ liệu cũ đã từng lưu trực tiếp dưới sThuGoc\DT{sotieuban}.
            if (!string.IsNullOrWhiteSpace(sThuGoc))
                yield return Path.Combine(sThuGoc, "DT" + soTieuBan);

            // Fallback khi cấu hình hình chưa có hoặc chạy môi trường test.
            yield return Path.Combine(Application.StartupPath, "PictureTemp", "DT" + soTieuBan);
        }

        private int GetNextImageIndex(string soTieuBan)
        {
            int max = 0;
            if (_dtHinhAnh != null)
            {
                foreach (DataRow row in _dtHinhAnh.Rows)
                {
                    int thuTu = ToInt(Convert.ToString(row["ThuTu"]), 0);
                    if (thuTu > max) max = thuTu;
                }
            }
            return max + 1;
        }

        private void AddImageRowAndListItem(string storedFileName, string fileName, int thuTu, bool isPrint, string loaiHinh)
        {
            if (_dtHinhAnh == null) InitImageList();
            string so = NormalizeSoTieuBan(txtSoTieuBan.Text);
            bool isTemp = false;
            string onlyFileName = NormalizeImageFileName(storedFileName, fileName);

            DataRow row = _dtHinhAnh.NewRow();
            row["HinhAnhID"] = 0L;
            row["MoTaDaiTheID"] = _currentMoTaDaiTheID;
            row["SoTieuBan"] = isTemp ? (object)DBNull.Value : so;
            row["SoTieuBanTam"] = isTemp ? so : (object)DBNull.Value;
            row["LoaiHinh"] = string.IsNullOrWhiteSpace(loaiHinh) ? (object)DBNull.Value : loaiHinh;
            row["TenFile"] = onlyFileName;
            // Theo yêu cầu v4.4: DB chỉ lưu tên file, không lưu full path; C# tự lấy Path.GetFileName trước khi lưu DB.
            row["DuongDanFile"] = onlyFileName;
            row["MoTa"] = DBNull.Value;
            row["ThuTu"] = thuTu;
            row["IsPrint"] = isPrint;
            _dtHinhAnh.Rows.Add(row);

            AddImageListItemFromRow(row);
        }

        private string NormalizeImageFileName(string value, string fallback)
        {
            string raw = !string.IsNullOrWhiteSpace(value) ? value : fallback;
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            return Path.GetFileName(raw.Replace('/', Path.DirectorySeparatorChar));
        }

        private string GetDaiTheImageFilePath(DataRow row)
        {
            if (row == null) return string.Empty;

            string stored = Convert.ToString(row["DuongDanFile"]);
            string tenFile = Convert.ToString(row["TenFile"]);
            string fileName = NormalizeImageFileName(stored, tenFile);
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;

            // Tương thích dữ liệu cũ nếu DuongDanFile từng lưu full path.
            if (!string.IsNullOrWhiteSpace(stored) && Path.IsPathRooted(stored) && File.Exists(stored))
                return stored;

            string current = NormalizeSoTieuBan(txtSoTieuBan.Text);
            string soChinhThuc = Convert.ToString(row["SoTieuBan"]);
            string soTam = Convert.ToString(row["SoTieuBanTam"]);

            List<string> candidates = new List<string>();
            foreach (string so in new[] { soChinhThuc, soTam, current })
            {
                string normalized = NormalizeSoTieuBan(so);
                if (!string.IsNullOrWhiteSpace(normalized) && !candidates.Contains(normalized))
                    candidates.Add(normalized);
            }

            foreach (string so in candidates)
            {
                foreach (string folder in GetDaiTheImageFolderCandidates(so))
                {
                    string fullPath = Path.Combine(folder, fileName);
                    if (File.Exists(fullPath))
                        return fullPath;
                }
            }

            // Nếu file chưa tồn tại, trả về đường dẫn chuẩn đầu tiên để caller có nơi lưu/hiển thị.
            string firstSo = candidates.Count > 0 ? candidates[0] : current;
            return Path.Combine(GetDaiTheImageFolder(firstSo, _ngayNhanMau, false), fileName);
        }

        private void AddImageListItemFromRow(DataRow row)
        {
            string path = GetDaiTheImageFilePath(row);
            string fileName = NormalizeImageFileName(Convert.ToString(row["DuongDanFile"]), Convert.ToString(row["TenFile"]));
            Image thumb;
            if (File.Exists(path))
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(fs))
                {
                    thumb = new Bitmap(img);
                }
            }
            else
            {
                thumb = new Bitmap(96, 72);
            }
            _imageListDaiThe.Images.Add(thumb);
            int imageIndex = _imageListDaiThe.Images.Count - 1;
            var item = new ImageListBoxItem(row, fileName, imageIndex);
            ilbListImage.Items.Add(item);
        }

        private void RebuildImageListFromTable()
        {
            if (_dtHinhAnh == null) InitImageList();
            if (_imageListDaiThe != null) _imageListDaiThe.Images.Clear();
            ilbListImage.Items.Clear();

            if (_dtHinhAnh == null) return;

            foreach (DataRow row in _dtHinhAnh.Select("", "ThuTu ASC"))
            {
                if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                    continue;
                AddImageListItemFromRow(row);
            }

            ReIndexPrintImageLoaiHinh();
            ilbListImage.Refresh();
        }

        private void ilbListImage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                DeleteSelectedDaiTheImage();
            }
        }

        private void DeleteSelectedDaiTheImage()
        {
            try
            {
                ImageListBoxItem item = ilbListImage.SelectedItem as ImageListBoxItem;
                if (item == null) return;

                DataRow row = item.Value as DataRow;
                if (row == null) return;

                string tenFile = Convert.ToString(row["TenFile"]);
                string filePath = GetDaiTheImageFilePath(row);
                DialogResult confirm = XtraMessageBox.Show(this,
                    "Anh có chắc muốn xóa hình " + tenFile + " khỏi danh sách hình đại thể không?",
                    "Xác nhận xóa hình",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                long hinhAnhID = ToLong(row["HinhAnhID"]);
                string so = NormalizeSoTieuBan(txtSoTieuBan.Text);

                if (hinhAnhID > 0 || !string.IsNullOrWhiteSpace(tenFile))
                {
                    CnPKham();
                    MieuTaDaiTheBUS.DeleteImage(hinhAnhID, so, tenFile, conpk);
                }

                try
                {
                    if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
                        File.Delete(filePath);
                }
                catch (Exception fileEx)
                {
                    XtraMessageBox.Show(this,
                        "Đã xóa dữ liệu hình khỏi DB nhưng chưa xóa được file vật lý: " + fileEx.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                _dtHinhAnh.Rows.Remove(row);
                ReIndexPrintImageLoaiHinh();
                RebuildImageListFromTable();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi xóa hình đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void DeleteCurrentMoTaDaiThe()
        {
            try
            {
                string so = NormalizeSoTieuBan(txtSoTieuBan.Text);
                if (_currentMoTaDaiTheID <= 0 && string.IsNullOrWhiteSpace(so))
                {
                    XtraMessageBox.Show(this, "Chưa có dữ liệu mô tả đại thể để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = XtraMessageBox.Show(this,
                    "Anh có chắc muốn xóa toàn bộ thông tin mô tả đại thể, danh sách block và hình ảnh đã lưu của số tiêu bản này không?",
                    "Xác nhận xóa mô tả đại thể",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                List<string> imageFiles = GetCurrentImagePhysicalFiles();

                CnPKham();
                MieuTaDaiTheBUS.DeleteMoTaDaiThe(_currentMoTaDaiTheID, so, conpk);

                List<string> deleteErrors = new List<string>();
                foreach (string file in imageFiles.Distinct())
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(file) && File.Exists(file))
                            File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        deleteErrors.Add(Path.GetFileName(file) + ": " + ex.Message);
                    }
                }

                InitDefaultControlState();

                if (deleteErrors.Count > 0)
                {
                    XtraMessageBox.Show(this,
                        "Đã xóa dữ liệu đại thể trong DB, nhưng có một số file hình chưa xóa được:\n" + string.Join("\n", deleteErrors),
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    XtraMessageBox.Show(this, "Đã xóa thông tin mô tả đại thể và hình ảnh liên quan.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi xóa mô tả đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetCurrentImagePhysicalFiles()
        {
            List<string> files = new List<string>();
            if (_dtHinhAnh == null) return files;

            foreach (DataRow row in _dtHinhAnh.Rows)
            {
                if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached) continue;
                string path = GetDaiTheImageFilePath(row);
                if (!string.IsNullOrWhiteSpace(path)) files.Add(path);
            }
            return files;
        }

        private void ilbListImage_Click(object sender, EventArgs e)
        {
            TogglePrintImageSelection();
        }


        private void ilbListImage_DoubleClick(object sender, EventArgs e)
        {
            ShowSelectedDaiTheImagePopup();
        }

        private void ilbListImage_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            try
            {
                int index = ilbListImage.IndexFromPoint(e.Location);
                if (index < 0 || index >= ilbListImage.Items.Count) return;

                ilbListImage.SelectedIndex = index;
                ShowSelectedDaiTheImagePopup();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi mở hình đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSelectedDaiTheImagePopup()
        {
            try
            {
                ImageListBoxItem item = ilbListImage.SelectedItem as ImageListBoxItem;
                if (item == null) return;

                DataRow row = item.Value as DataRow;
                if (row == null) return;

                string filePath = GetDaiTheImageFilePath(row);
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                {
                    XtraMessageBox.Show(this, "Không tìm thấy file hình để xem: " + filePath, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                XtraForm frm = new XtraForm();
                frm.Text = Convert.ToString(row["TenFile"]);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.WindowState = FormWindowState.Maximized;
                frm.KeyPreview = true;
                frm.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        e.Handled = true;
                        frm.Close();
                    }
                };

                PictureEdit pic = new PictureEdit();
                pic.Dock = DockStyle.Fill;
                pic.Properties.ShowMenu = true;
                pic.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(fs))
                {
                    pic.Image = new Bitmap(img);
                }

                frm.Controls.Add(pic);
                frm.FormClosed += (s, args) =>
                {
                    if (pic.Image != null)
                    {
                        pic.Image.Dispose();
                        pic.Image = null;
                    }
                    pic.Dispose();
                    frm.Dispose();
                };
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi xem hình đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TogglePrintImageSelection()
        {
            if (ilbListImage.SelectedItem == null) return;
            ImageListBoxItem item = ilbListImage.SelectedItem as ImageListBoxItem;
            if (item == null) return;
            DataRow row = item.Value as DataRow;
            if (row == null) return;

            bool current = row["IsPrint"] != DBNull.Value && Convert.ToBoolean(row["IsPrint"]);
            if (!current && CountSelectedPrintImages() >= MaxPrintImageCount)
            {
                XtraMessageBox.Show(this, "Chỉ được chọn tối đa 2 hình để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            row["IsPrint"] = !current;
            ReIndexPrintImageLoaiHinh();
            ilbListImage.Refresh();
        }

        private int CountSelectedPrintImages()
        {
            if (_dtHinhAnh == null) return 0;
            int count = 0;
            foreach (DataRow row in _dtHinhAnh.Rows)
            {
                if (row["IsPrint"] != DBNull.Value && Convert.ToBoolean(row["IsPrint"])) count++;
            }
            return count;
        }

        private void ReIndexPrintImageLoaiHinh()
        {
            if (_dtHinhAnh == null) return;
            int index = 1;
            foreach (DataRow row in _dtHinhAnh.Select("", "ThuTu ASC"))
            {
                bool selected = row["IsPrint"] != DBNull.Value && Convert.ToBoolean(row["IsPrint"]);
                row["LoaiHinh"] = selected ? (object)("IN_DAI_THE_" + index++) : DBNull.Value;
            }
        }

        private void ilbListImage_DrawItem(object sender, DevExpress.XtraEditors.ListBoxDrawItemEventArgs e)
        {
            e.DefaultDraw();
            try
            {
                ImageListBoxItem item = ilbListImage.Items[e.Index] as ImageListBoxItem;
                DataRow row = item == null ? null : item.Value as DataRow;
                bool selectedPrint = row != null && row["IsPrint"] != DBNull.Value && Convert.ToBoolean(row["IsPrint"]);
                if (selectedPrint)
                {
                    using (Pen pen = new Pen(Color.Orange, 4))
                    {
                        Rectangle rc = e.Bounds;
                        rc.Inflate(-2, -2);
                        e.Graphics.DrawRectangle(pen, rc);
                    }
                }
            }
            catch { }
        }

        private bool ConfirmAndSaveCurrentBlock()
        {
            if (string.IsNullOrWhiteSpace(_currentBlockId)) return true;
            if (!CurrentBlockChanged()) return true;

            DialogResult result = XtraMessageBox.Show(this,
                "Thông tin mô tả đại thể của block đang chọn đã thay đổi nhưng chưa lưu vào block. Anh có muốn lưu thay đổi trước khi chuyển block không?",
                "Xác nhận lưu block",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes) SaveCurrentBlockToMemory();
            return true;
        }

        private bool CurrentBlockChanged()
        {
            // Phiên bản v3 cho nhập trực tiếp trên listBlock và tự đồng bộ txtNoiDungDaiThe vào DataTable.
            // Vì dữ liệu được ghi ngay vào _dtBlock nên không cần chặn chuyển block bằng cảnh báo chưa lưu.
            return false;
        }

        private string GetOriginalValue(string key)
        {
            return _currentOriginalBlockValues.ContainsKey(key) ? _currentOriginalBlockValues[key] : string.Empty;
        }

        private string GetEditorValue(string key)
        {
            switch (key)
            {
                case "ViTriLayMau": return txtViTriLayMau.Text.Trim();
                case "KichThuoc": return txtKichThuoc.Text.Trim();
                case "SoLuongManhMo": return txtSoLuongManhMo.Text.Trim();
                case "SoLuongBlock": return txtSoLuongBlock.Text.Trim();
                case "SoLuongLam": return txtSoLuongLam.Text.Trim();
                case "MoTaBlock": return txtNoiDungDaiThe.Text.Trim();
                default: return string.Empty;
            }
        }

        private void SaveCurrentBlockToMemory()
        {
            if (string.IsNullOrWhiteSpace(_currentBlockId) || _dtBlock == null) return;
            DataRow[] rows = _dtBlock.Select("MaBlock = '" + _currentBlockId.Replace("'", "''") + "'");
            if (rows.Length == 0) return;

            // Các trường vị trí mẫu/kích thước/số mảnh/số block/số lam được nhập trực tiếp trên listBlock.
            // Ở đây chỉ đồng bộ nội dung mô tả block đang hiển thị ở txtNoiDungDaiThe.
            rows[0]["MoTaBlock"] = DbString(txtNoiDungDaiThe.Text);
            StoreOriginalValuesFromRow(rows[0]);
            listBlock.RefreshDataSource();
        }

        private void LoadSelectedBlockToEditors(TreeListNode node)
        {
            bool oldLoading = _isLoadingData;
            try
            {
                // Khi đổ dữ liệu từ listBlock lên editor, không cho các event EditValueChanged
                // ghi ngược lại vào DataTable ngay lập tức. Người dùng sửa editor sau đó thì mới cập nhật block.
                _isLoadingData = true;

                if (node == null)
                {
                    _currentBlockId = string.Empty;
                    ClearBlockEditors();
                    txtNoiDungDaiThe.Enabled = false;
                    return;
                }

                _currentBlockId = Convert.ToString(node.GetValue("MaBlock"));
                DataRow row = GetDataRowByBlock(_currentBlockId);
                if (row == null)
                {
                    ClearBlockEditors();
                    txtNoiDungDaiThe.Enabled = false;
                    return;
                }

                txtViTriLayMau.Text = Convert.ToString(row["ViTriLayMau"]);
                txtKichThuoc.Text = Convert.ToString(row["KichThuoc"]);
                txtSoLuongManhMo.Text = Convert.ToString(row["SoLuongManhMo"]);
                txtSoLuongBlock.Text = Convert.ToString(row["SoLuongBlock"]);
                txtSoLuongLam.Text = string.IsNullOrWhiteSpace(Convert.ToString(row["SoLuongLam"])) ? Convert.ToString(row["SoLuongBlock"]) : Convert.ToString(row["SoLuongLam"]);
                txtNoiDungDaiThe.Text = Convert.ToString(row["MoTaBlock"]);
                txtNoiDungDaiThe.Enabled = !_currentIsLocked;
                listBlock.Enabled = true;
                StoreOriginalValuesFromRow(row);
            }
            finally
            {
                _isLoadingData = oldLoading;
            }
        }

        private void ShowSelectedBlockDescription(TreeListNode node)
        {
            bool oldLoading = _isLoadingData;
            try
            {
                _isLoadingData = true;
                if (node == null)
                {
                    txtNoiDungDaiThe.Text = string.Empty;
                    txtNoiDungDaiThe.Enabled = false;
                    return;
                }

                string maBlock = Convert.ToString(node.GetValue("MaBlock"));
                DataRow row = GetDataRowByBlock(maBlock);
                txtNoiDungDaiThe.Text = row == null ? string.Empty : Convert.ToString(row["MoTaBlock"]);
                txtNoiDungDaiThe.Enabled = !_currentIsLocked && row != null;
            }
            finally
            {
                _isLoadingData = oldLoading;
            }
        }

        private void ApplyDaiTheEditorToCurrentBlock(bool refreshDescription)
        {
            if (_dtBlock == null || _dtBlock.Rows.Count == 0) return;

            if (string.IsNullOrWhiteSpace(_currentBlockId))
            {
                if (listBlock.FocusedNode == null && listBlock.Nodes.Count > 0)
                    listBlock.FocusedNode = listBlock.Nodes[0];

                _currentBlockId = listBlock.FocusedNode == null
                    ? Convert.ToString(_dtBlock.Rows[0]["MaBlock"])
                    : Convert.ToString(listBlock.FocusedNode.GetValue("MaBlock"));
            }

            DataRow row = GetDataRowByBlock(_currentBlockId);
            if (row == null) return;

            row["ViTriLayMau"] = DbString(FirstNonEmpty(txtViTriLayMau.Text, txtChatBP.Text));
            row["KichThuoc"] = DbString(txtKichThuoc.Text);
            row["SoLuongManhMo"] = DbInt(txtSoLuongManhMo.Text);
            row["SoLuongBlock"] = DbInt(txtSoLuongBlock.Text);
            txtSoLuongLam.Text = txtSoLuongBlock.Text;
            row["SoLuongLam"] = DbInt(txtSoLuongBlock.Text);

            if (refreshDescription)
                RefreshDefaultBlockDescription(row, false);

            listBlock.RefreshDataSource();
            ShowSelectedBlockDescription(listBlock.FocusedNode);
        }

        private void ClearBlockEditors()
        {
            txtViTriLayMau.Text = string.Empty;
            txtKichThuoc.Text = string.Empty;
            txtSoLuongManhMo.Text = string.Empty;
            txtSoLuongBlock.Text = string.Empty;
            txtSoLuongLam.Text = "1";
            txtNoiDungDaiThe.Text = string.Empty;
            _currentOriginalBlockValues.Clear();
        }

        private DataRow GetDataRowByBlock(string maBlock)
        {
            if (_dtBlock == null || string.IsNullOrWhiteSpace(maBlock)) return null;
            DataRow[] rows = _dtBlock.Select("MaBlock = '" + maBlock.Replace("'", "''") + "'");
            return rows.Length > 0 ? rows[0] : null;
        }

        private void StoreOriginalValuesFromRow(DataRow row)
        {
            _currentOriginalBlockValues = new Dictionary<string, string>
            {
                ["ViTriLayMau"] = Convert.ToString(row["ViTriLayMau"]).Trim(),
                ["KichThuoc"] = Convert.ToString(row["KichThuoc"]).Trim(),
                ["SoLuongManhMo"] = Convert.ToString(row["SoLuongManhMo"]).Trim(),
                ["SoLuongBlock"] = Convert.ToString(row["SoLuongBlock"]).Trim(),
                ["SoLuongLam"] = Convert.ToString(row["SoLuongLam"]).Trim(),
                ["MoTaBlock"] = Convert.ToString(row["MoTaBlock"]).Trim()
            };
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            NavigateSoTieuBan(1);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            NavigateSoTieuBan(-1);
        }

        private void NavigateSoTieuBan(int step)
        {
            try
            {
                if (!ConfirmAndSaveCurrentBlock()) return;
                string current = NormalizeSoTieuBan(txtSoTieuBan.Text);
                string target = ShiftSoTieuBan(current, step);
                if (string.IsNullOrWhiteSpace(target))
                {
                    XtraMessageBox.Show(this, "Không xác định được số tiêu bản để chuyển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _isLoadingData = true;
                InitDefaultControlState();
                txtSoTieuBan.Text = target;
                _isLoadingData = false;

                if (LoadMoTaDaiTheIfExists(target)) return;

                CnPKham();
                DataTable dtNhanMau = GetThongTinSearchBUS.SearchDaXacNhanBySoTB(target, conpk);
                _isLoadingData = true;
                txtSoTieuBan.Text = target;
                _currentTrangThaiXuLy = 0;
                //radTrangThaiSoTieuBan.EditValue = _currentTrangThaiXuLy;
                if (dtNhanMau != null && dtNhanMau.Rows.Count > 0)
                {
                    _currentTrangThaiSoTieuBan = 1;
                    SetThongTinHCEditable(false);
                    FillThongTinHCFromNhanMau(dtNhanMau.Rows[0]);
                    GenerateBlockList(ToInt(txtSLgBlock.Text, 1), false);
                    //XtraMessageBox.Show(this, "Số tiêu bản " + target + " chưa có dữ liệu mô tả đại thể. Đã load thông tin hành chính từ nhận mẫu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _currentTrangThaiSoTieuBan = 0;
                    SetThongTinHCEditable(true);
                    GenerateBlockList(ToInt(txtSLgBlock.Text, 1), false);
                    UpdateDaiTheInputState();
                    //XtraMessageBox.Show(this, "Số tiêu bản " + target + " chưa có dữ liệu mô tả đại thể.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi chuyển số tiêu bản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private string ShiftSoTieuBan(string current, int step)
        {
            if (string.IsNullOrWhiteSpace(current)) return string.Empty;
            current = current.Trim().ToUpper();
            int lastDigit = current.Length - 1;
            while (lastDigit >= 0 && char.IsDigit(current[lastDigit])) lastDigit--;
            int startNum = lastDigit + 1;
            if (startNum >= current.Length) return string.Empty;

            string prefix = current.Substring(0, startNum);
            string numberPart = current.Substring(startNum);
            int number;
            if (!int.TryParse(numberPart, out number)) return string.Empty;
            number += step;
            if (number < 1) number = 1;
            return prefix + number.ToString(new string('0', numberPart.Length));
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateBeforeEditOrSave()) return;
                SaveCurrentBlockToMemory();
                NormalizeBlockCodesByCurrentSoTieuBan();
                MieuTaDaiTheDTO dto = BuildDtoFromForm();
                dto.NguoiTao = GetCurrentUser();
                dto.MayTao = Environment.MachineName;

                CnPKham();
                long id = MieuTaDaiTheBUS.Save(dto, conpk);
                _currentMoTaDaiTheID = id;
                MieuTaDaiTheBUS.CapNhatSoMaxLoai99(txtSoTieuBan.Text, conpk);
                SetButtonState(true);
                ReloadCurrentMoTaDaiTheAfterSave();
                XtraMessageBox.Show(this, "Đã lưu mô tả đại thể.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi lưu mô tả đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateBeforeEditOrSave()) return;
                SaveCurrentBlockToMemory();
                NormalizeBlockCodesByCurrentSoTieuBan();
                MieuTaDaiTheDTO dto = BuildDtoFromForm();
                dto.MoTaDaiTheID = _currentMoTaDaiTheID;
                dto.NguoiSua = GetCurrentUser();
                dto.MaySua = Environment.MachineName;

                CnPKham();
                if (dto.MoTaDaiTheID <= 0)
                {
                    dto.NguoiTao = dto.NguoiSua;
                    dto.MayTao = dto.MaySua;
                    _currentMoTaDaiTheID = MieuTaDaiTheBUS.Save(dto, conpk);
                    SetButtonState(true);
                }
                else
                {
                    MieuTaDaiTheBUS.Update(dto, conpk);
                }
                ReloadCurrentMoTaDaiTheAfterSave();
                XtraMessageBox.Show(this, "Đã cập nhật mô tả đại thể.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi cập nhật mô tả đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            DeleteCurrentMoTaDaiThe();
        }


        private void btnInKQDaiThe_Click(object sender, EventArgs e)
        {
            PrintDaiTheReport();
        }

        private void PrintDaiTheReport()
        {
            try
            {
                string so = NormalizeSoTieuBan(txtSoTieuBan.Text);
                if (string.IsNullOrWhiteSpace(so))
                {
                    XtraMessageBox.Show(this, "Vui lòng nhập số tiêu bản trước khi in kết quả đại thể.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoTieuBan.Focus();
                    return;
                }

                CnPKham();
                if (string.IsNullOrWhiteSpace(sThuGoc))
                    getPathStrHinh(conpk);

                DataTable dtReport = MieuTaDaiTheBUS.GetReportDaiThe(so, conpk);
                if (dtReport == null || dtReport.Rows.Count == 0)
                {
                    XtraMessageBox.Show(this, "Không tìm thấy dữ liệu mô tả đại thể đã lưu để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrepareReportImagePaths(dtReport);

                rptPhieuKQDT report = new rptPhieuKQDT(dtReport);
                ReportPrintTool tool = new ReportPrintTool(report);
                tool.ShowPreviewDialog();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi in kết quả đại thể: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrepareReportImagePaths(DataTable dtReport)
        {
            if (dtReport == null || dtReport.Rows.Count == 0) return;

            EnsureReportColumn(dtReport, "HinhIn1Path", typeof(string));
            EnsureReportColumn(dtReport, "HinhIn2Path", typeof(string));

            DataRow row = dtReport.Rows[0];
            string so = FirstNonEmpty(GetRowValue(row, "SoTieuBan"), GetRowValue(row, "SoTieuBanTam"), NormalizeSoTieuBan(txtSoTieuBan.Text));
            DateTime ngayNhan = GetDateValue(row, "NgayNhanMau", _ngayNhanMau == default(DateTime) ? DateTime.Today : _ngayNhanMau);
            string hinh1 = FirstNonEmpty(GetRowValue(row, "HinhIn1FileName"), GetRowValue(row, "HinhIn1"));
            string hinh2 = FirstNonEmpty(GetRowValue(row, "HinhIn2FileName"), GetRowValue(row, "HinhIn2"));

            row["HinhIn1Path"] = ResolveDaiTheImageFilePath(so, hinh1, ngayNhan);
            row["HinhIn2Path"] = ResolveDaiTheImageFilePath(so, hinh2, ngayNhan);
        }

        private void EnsureReportColumn(DataTable dt, string columnName, Type type)
        {
            if (dt == null) return;
            if (!dt.Columns.Contains(columnName)) dt.Columns.Add(columnName, type);
        }

        private string ResolveDaiTheImageFilePath(string soTieuBan, string storedFileName, DateTime ngayNhanOrMoTa)
        {
            string fileName = NormalizeImageFileName(storedFileName, storedFileName);
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;

            // Nếu dữ liệu cũ lỡ lưu full path thì ưu tiên kiểm tra trực tiếp trước.
            if (Path.IsPathRooted(storedFileName) && File.Exists(storedFileName))
                return storedFileName;

            foreach (string folder in GetDaiTheImageFolderCandidatesForReport(soTieuBan, ngayNhanOrMoTa))
            {
                if (string.IsNullOrWhiteSpace(folder)) continue;
                string path = Path.Combine(folder, fileName);
                if (File.Exists(path)) return path;
            }

            return string.Empty;
        }

        private IEnumerable<string> GetDaiTheImageFolderCandidatesForReport(string soTieuBan, DateTime ngayNhanOrMoTa)
        {
            if (string.IsNullOrWhiteSpace(soTieuBan)) yield break;

            yield return GetDaiTheImageFolder(soTieuBan, ngayNhanOrMoTa, false);

            if (!string.IsNullOrWhiteSpace(sThuGoc))
                yield return Path.Combine(sThuGoc, "DT" + soTieuBan);

            yield return Path.Combine(Application.StartupPath, "PictureTemp", "DT" + soTieuBan);
        }

        private void NormalizeBlockCodesByCurrentSoTieuBan()
        {
            if (_dtBlock == null) return;
            string prefix = NormalizeSoTieuBan(txtSoTieuBan.Text);
            if (string.IsNullOrWhiteSpace(prefix)) return;

            for (int i = 0; i < _dtBlock.Rows.Count; i++)
            {
                _dtBlock.Rows[i]["MaBlock"] = BuildBlockCode(prefix, i + 1);
                _dtBlock.Rows[i]["TenBlock"] = BuildBlockCode(prefix, i + 1);
                _dtBlock.Rows[i]["ThuTu"] = i + 1;
            }
            listBlock.RefreshDataSource();
        }

        private MieuTaDaiTheDTO BuildDtoFromForm()
        {
            int trangThaiSoTieuBan = _currentTrangThaiSoTieuBan;
            string soNhap = NormalizeSoTieuBan(txtSoTieuBan.Text);

            MieuTaDaiTheDTO dto = new MieuTaDaiTheDTO
            {
                SoTieuBan = soNhap,
                SoTieuBanTam = _soTieuBanTam,
                TrangThaiSoTieuBan = trangThaiSoTieuBan,
                HoTen = txtHoTen.Text,
                NamSinh = txtNamSinh.Text,
                GioiTinh = txtGioiTinh.Text,
                TenDichVu = txtTenDichVu.Text,
                ChatBenhPham = txtChatBP.Text,
                IDNguoiLamDaiThe = txtIDNguoiLamDaiThe.Text,
                TenNguoiLamDaiThe = lblTenNguoiLamDaiThe.Text,
                SlgMau = ToInt(txtSlgMau.Text, 1),
                SLgBlock = ToInt(txtSLgBlock.Text, 1),
                IDCassette = txtIDCassette.Text,
                TenCassette = lblTenCassette.Text,
                KichThuocTong = txtKichThuocTong.Text,
                IsNhapTayMoTa = IsNhapTayMoTa(),
                NgayNhanMau = _ngayNhanMau == default(DateTime) ? DateTime.Today : _ngayNhanMau,
                NgayMoTa = DateTime.Now,
                TrangThaiXuLy = 2
            };

            if (_dtBlock != null)
            {
                foreach (DataRow row in _dtBlock.Rows)
                {
                    dto.Blocks.Add(new MieuTaDaiTheBlockDTO
                    {
                        SoTieuBan = dto.SoTieuBan,
                        SoTieuBanTam = dto.SoTieuBanTam,
                        MaBlock = Convert.ToString(row["MaBlock"]),
                        TenBlock = Convert.ToString(row["TenBlock"]),
                        ViTriLayMau = Convert.ToString(row["ViTriLayMau"]),
                        KichThuoc = Convert.ToString(row["KichThuoc"]),
                        SoLuongManhMo = ToNullableInt(row["SoLuongManhMo"]),
                        SoLuongBlock = ToNullableInt(row["SoLuongBlock"]),
                        SoLuongLam = ToNullableInt(row["SoLuongBlock"]),
                        MoTaBlock = Convert.ToString(row["MoTaBlock"]),
                        ThuTu = ToInt(Convert.ToString(row["ThuTu"]), 0)
                    });
                }
            }

            if (_dtHinhAnh != null)
            {
                ReIndexPrintImageLoaiHinh();
                foreach (DataRow row in _dtHinhAnh.Rows)
                {
                    dto.Images.Add(new MieuTaDaiTheHinhAnhDTO
                    {
                        HinhAnhID = ToLong(row["HinhAnhID"]),
                        MoTaDaiTheID = _currentMoTaDaiTheID,
                        SoTieuBan = dto.SoTieuBan,
                        SoTieuBanTam = dto.SoTieuBanTam,
                        LoaiHinh = Convert.ToString(row["LoaiHinh"]),
                        TenFile = Convert.ToString(row["TenFile"]),
                        DuongDanFile = NormalizeImageFileName(Convert.ToString(row["DuongDanFile"]), Convert.ToString(row["TenFile"])),
                        MoTa = Convert.ToString(row["MoTa"]),
                        ThuTu = ToInt(Convert.ToString(row["ThuTu"]), 0)
                    });
                }
            }

            dto.MoTaTongHop = dto.BuildMoTaTongHop();
            return dto;
        }

        private void ReloadCurrentMoTaDaiTheAfterSave()
        {
            string so = NormalizeSoTieuBan(txtSoTieuBan.Text);
            if (string.IsNullOrWhiteSpace(so))
                return;

            bool oldLoading = _isLoadingData;
            try
            {
                _isLoadingData = true;
                LoadMoTaDaiTheIfExists(so);
            }
            finally
            {
                _isLoadingData = oldLoading;
            }
        }

        private bool LoadMoTaDaiTheIfExists(string soTieuBanOrTemp)
        {
            CnPKham();
            DataSet ds = MieuTaDaiTheBUS.GetBySoTieuBan(soTieuBanOrTemp, conpk);
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return false;

            _isLoadingData = true;
            try
            {
                DataRow h = ds.Tables[0].Rows[0];
                _currentMoTaDaiTheID = ToLong(h["MoTaDaiTheID"]);
                _soTieuBanTam = Convert.ToString(h["SoTieuBanTam"]);
                _currentTrangThaiSoTieuBan = ToInt(Convert.ToString(h["TrangThaiSoTieuBan"]), 0);
                _currentTrangThaiXuLy = ToInt(Convert.ToString(h["TrangThaiXuLy"]), 0);
                _currentIsLocked = ToInt(Convert.ToString(h["IsLocked"]), 0) == 1;
                _ngayNhanMau = GetDateValue(h, "NgayNhanMau", GetDateValue(h, "NgayMoTa", DateTime.Today));

                txtSoTieuBan.Properties.MaskSettings.Set("mask", string.Empty);
                txtSoTieuBan.Properties.Mask.UseMaskAsDisplayFormat = false;
                txtSoTieuBan.Text = !string.IsNullOrWhiteSpace(Convert.ToString(h["SoTieuBan"])) ? Convert.ToString(h["SoTieuBan"]) : Convert.ToString(h["SoTieuBanTam"]);
                //radTrangThaiSoTieuBan.EditValue = _currentTrangThaiXuLy;
                txtHoTen.Text = Convert.ToString(h["HoTen"]);
                txtNamSinh.Text = Convert.ToString(h["NamSinh"]);
                txtGioiTinh.Text = Convert.ToString(h["GioiTinh"]);
                txtTenDichVu.Text = Convert.ToString(h["TenDichVu"]);
                txtChatBP.Text = Convert.ToString(h["ChatBenhPham"]);
                txtIDNguoiLamDaiThe.Text = Convert.ToString(h["IDNguoiLamDaiThe"]);
                lblTenNguoiLamDaiThe.Text = Convert.ToString(h["TenNguoiLamDaiThe"]);
                txtSlgMau.Text = Convert.ToString(h["SlgMau"]);
                txtSLgBlock.Text = Convert.ToString(h["SLgBlock"]);
                txtIDCassette.Text = Convert.ToString(h["IDCassette"]);
                lblTenCassette.Text = Convert.ToString(h["TenCassette"]);
                txtKichThuocTong.Text = Convert.ToString(h["KichThuocTong"]);

                _dtBlock.Rows.Clear();
                if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow b in ds.Tables[1].Rows)
                    {
                        DataRow row = _dtBlock.NewRow();
                        row["MaBlock"] = Convert.ToString(b["MaBlock"]);
                        row["ParentID"] = DBNull.Value;
                        row["TenBlock"] = Convert.ToString(b["TenBlock"]);
                        row["ViTriLayMau"] = Convert.ToString(b["ViTriLayMau"]);
                        row["KichThuoc"] = Convert.ToString(b["KichThuoc"]);
                        row["SoLuongManhMo"] = ToDbInt(b["SoLuongManhMo"]);
                        row["SoLuongBlock"] = ToDbInt(b["SoLuongBlock"]);
                        row["SoLuongLam"] = ToDbInt(string.IsNullOrWhiteSpace(Convert.ToString(b["SoLuongLam"])) ? b["SoLuongBlock"] : b["SoLuongLam"]);
                        row["MoTaBlock"] = Convert.ToString(b["MoTaBlock"]);
                        row["ThuTu"] = ToInt(Convert.ToString(b["ThuTu"]), _dtBlock.Rows.Count + 1);
                        _dtBlock.Rows.Add(row);
                    }
                }
                else
                {
                    GenerateBlockList(ToInt(txtSLgBlock.Text, 1), false);
                }

                listBlock.DataSource = null;
                listBlock.DataSource = _dtBlock;
                listBlock.RefreshDataSource();
                listBlock.ForceInitialize();
                listBlock.ExpandAll();
                if (listBlock.Nodes.Count > 0) listBlock.FocusedNode = listBlock.Nodes[0];
                LoadSelectedBlockToEditors(listBlock.FocusedNode);
                if (ds.Tables.Count > 2) LoadImagesFromTable(ds.Tables[2]);

                bool chuaCap = _currentTrangThaiSoTieuBan == 0;
                SetThongTinHCEditable(chuaCap && !_currentIsLocked);
                SetButtonState(!_currentIsLocked);
                ApplyLockedState(_currentIsLocked);
                return true;
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void LoadImagesFromTable(DataTable dt)
        {
            ClearImageList();
            if (dt == null) return;
            foreach (DataRow r in dt.Rows)
            {
                DataRow row = _dtHinhAnh.NewRow();
                row["HinhAnhID"] = ToLong(r["HinhAnhID"]);
                row["MoTaDaiTheID"] = ToLong(r["MoTaDaiTheID"]);
                row["SoTieuBan"] = GetRowValue(r, "SoTieuBan");
                row["SoTieuBanTam"] = GetRowValue(r, "SoTieuBanTam");
                row["LoaiHinh"] = GetRowValue(r, "LoaiHinh");
                string storedName = NormalizeImageFileName(GetRowValue(r, "DuongDanFile"), GetRowValue(r, "TenFile"));
                row["TenFile"] = storedName;
                // Theo yêu cầu v4.4: chỉ giữ tên file trong DataTable/DB; full path được ghép khi hiển thị/lưu file.
                row["DuongDanFile"] = storedName;
                row["MoTa"] = GetRowValue(r, "MoTa");
                row["ThuTu"] = ToInt(GetRowValue(r, "ThuTu"), _dtHinhAnh.Rows.Count + 1);
                row["IsPrint"] = !string.IsNullOrWhiteSpace(GetRowValue(r, "LoaiHinh"));
                _dtHinhAnh.Rows.Add(row);
            }
            RebuildImageListFromTable();
        }

        private void FillThongTinHCFromNhanMau(DataRow row)
        {
            _ngayNhanMau = GetDateValue(row, "ngaynhan", DateTime.Today);
            txtHoTen.Text = GetRowValue(row, "HoTen");
            txtNamSinh.Text = GetRowValue(row, "namsinh");
            txtGioiTinh.Text = GetRowValue(row, "gioi");
            txtTenDichVu.Text = GetRowValue(row, "tendvu");
            txtChatBP.Text = FirstNonEmpty(GetRowValue(row, "ChatBenhPham"), GetRowValue(row, "chatbenhpham"), GetRowValue(row, "TenBenhPham"));
            txtViTriLayMau.Text = txtChatBP.Text;
            UpdateDaiTheInputState();
        }

        private string GetRowValue(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) ? Convert.ToString(row[column]) : string.Empty;
        }

        private DateTime GetDateValue(DataRow row, string column, DateTime defaultValue)
        {
            if (row == null || row.Table == null || !row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return defaultValue;

            DateTime result;
            return DateTime.TryParse(Convert.ToString(row[column]), out result) ? result : defaultValue;
        }

        private void SetThongTinHCEditable(bool editable)
        {
            txtHoTen.Enabled = editable;
            txtNamSinh.Enabled = editable;
            txtGioiTinh.Enabled = editable;
            txtTenDichVu.Enabled = editable;
            txtChatBP.Enabled = editable;
            UpdateDaiTheInputState();
        }

        private void ClearThongTinHC()
        {
            txtHoTen.Text = string.Empty;
            txtNamSinh.Text = string.Empty;
            txtGioiTinh.Text = string.Empty;
            txtTenDichVu.Text = string.Empty;
            txtChatBP.Text = string.Empty;
            UpdateDaiTheInputState();
        }

        private int GetTrangThaiSoTieuBan()
        {
            return _currentTrangThaiSoTieuBan;
        }

        private Dictionary<string, Dictionary<string, object>> SnapshotBlockRows()
        {
            Dictionary<string, Dictionary<string, object>> dic = new Dictionary<string, Dictionary<string, object>>();
            if (_dtBlock == null) return dic;

            foreach (DataRow row in _dtBlock.Rows)
            {
                if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached) continue;

                string key = Convert.ToString(row["MaBlock"]);
                if (string.IsNullOrWhiteSpace(key) || dic.ContainsKey(key)) continue;

                Dictionary<string, object> values = new Dictionary<string, object>();
                foreach (DataColumn col in _dtBlock.Columns)
                {
                    values[col.ColumnName] = row[col.ColumnName];
                }
                dic.Add(key, values);
            }
            return dic;
        }

        private bool HasBlockDataSnapshot(Dictionary<string, object> row)
        {
            if (row == null) return false;
            return !string.IsNullOrWhiteSpace(GetSnapshotValue(row, "ViTriLayMau"))
                || !string.IsNullOrWhiteSpace(GetSnapshotValue(row, "KichThuoc"))
                || !string.IsNullOrWhiteSpace(GetSnapshotValue(row, "SoLuongManhMo"))
                || !string.IsNullOrWhiteSpace(GetSnapshotValue(row, "MoTaBlock"));
        }

        private string GetSnapshotValue(Dictionary<string, object> row, string columnName)
        {
            if (row == null || !row.ContainsKey(columnName) || row[columnName] == null || row[columnName] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[columnName]);
        }

        private bool HasBlockData(DataRow row)
        {
            if (row == null || row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached) return false;
            return !string.IsNullOrWhiteSpace(Convert.ToString(row["ViTriLayMau"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(row["KichThuoc"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(row["SoLuongManhMo"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(row["MoTaBlock"]));
        }

        private void CopyBlockValues(Dictionary<string, object> from, DataRow to)
        {
            if (from == null || to == null) return;
            foreach (string col in new[] { "TenBlock", "ViTriLayMau", "KichThuoc", "SoLuongManhMo", "SoLuongBlock", "SoLuongLam", "MoTaBlock" })
            {
                if (from.ContainsKey(col))
                    to[col] = from[col] ?? DBNull.Value;
            }
        }

        private object DbString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private object DbInt(string value)
        {
            int v;
            return int.TryParse(value, out v) ? (object)v : DBNull.Value;
        }

        private object ToDbInt(object value)
        {
            if (value == null || value == DBNull.Value) return DBNull.Value;
            int v;
            return int.TryParse(Convert.ToString(value), out v) ? (object)v : DBNull.Value;
        }

        private int? ToNullableInt(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            int v;
            return int.TryParse(Convert.ToString(value), out v) ? (int?)v : null;
        }

        private int ToInt(string value, int defaultValue)
        {
            int result;
            return int.TryParse(value, out result) ? result : defaultValue;
        }

        private long ToLong(object value)
        {
            long result;
            return long.TryParse(Convert.ToString(value), out result) ? result : 0;
        }

        private string NormalizeSoTieuBan(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToUpper();
        }

        private bool IsTemporarySoTieuBan(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Trim().StartsWith("T", StringComparison.OrdinalIgnoreCase);
        }

        private string FirstNonEmpty(params string[] values)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
            return string.Empty;
        }

        /// <summary>
        /// v4.19: Không còn bắt buộc phải có đủ thông tin hành chính mới được nhập/lưu mô tả đại thể.
        /// Giữ hàm này để không phá vỡ các đoạn code cũ đang gọi, nhưng luôn trả về true.
        /// Nếu sau này cần cảnh báo thiếu hành chính thì chỉ nên cảnh báo mềm, không chặn nhập/lưu đại thể.
        /// </summary>
        private bool HasRequiredThongTinHC()
        {
            return true;
        }

        private void UpdateDaiTheInputState()
        {
            listBlock.Enabled = !_currentIsLocked;
            txtNoiDungDaiThe.Enabled = !_currentIsLocked && !string.IsNullOrWhiteSpace(_currentBlockId);
        }

        private bool ValidateBeforeEditOrSave()
        {
            if (_currentIsLocked)
            {
                XtraMessageBox.Show(this, "Mô tả đại thể của số tiêu bản này đã khóa do đã được dùng cho kết quả GPB. Không được phép sửa/lưu lại.", "Dữ liệu đã khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_dtBlock == null || _dtBlock.Rows.Count == 0)
            {
                XtraMessageBox.Show(this, "Vui lòng tạo danh sách block trước khi lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSLgBlock.Focus();
                return false;
            }
            return true;
        }

        private void ThongTinHC_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoadingData) return;
            UpdateDaiTheInputState();

            if (sender == txtChatBP && string.IsNullOrWhiteSpace(txtViTriLayMau.Text))
                txtViTriLayMau.Text = txtChatBP.Text;

            if (_dtBlock != null)
            {
                foreach (DataRow row in _dtBlock.Rows)
                {
                    if (string.IsNullOrWhiteSpace(Convert.ToString(row["ViTriLayMau"])))
                        row["ViTriLayMau"] = FirstNonEmpty(txtViTriLayMau.Text, txtChatBP.Text);
                    RefreshDefaultBlockDescription(row, true);
                }
                listBlock.RefreshDataSource();
                ShowSelectedBlockDescription(listBlock.FocusedNode);
            }
        }

        private void ApplyLockedState(bool locked)
        {
            _currentIsLocked = locked;
            bool allowEdit = !locked;

            txtSoTieuBan.Enabled = allowEdit;
            txtIDNguoiLamDaiThe.Enabled = allowEdit;
            txtSlgMau.Enabled = allowEdit;
            txtSLgBlock.Enabled = allowEdit;
            txtIDCassette.Enabled = allowEdit;
            txtKichThuocTong.Enabled = allowEdit;
            txtViTriLayMau.Enabled = allowEdit;
            txtKichThuoc.Enabled = allowEdit;
            txtSoLuongManhMo.Enabled = allowEdit;
            txtSoLuongBlock.Enabled = allowEdit;
            txtNoiDungDaiThe.Enabled = allowEdit && !string.IsNullOrWhiteSpace(_currentBlockId);
            listBlock.Enabled = allowEdit;
            btnLuu.Enabled = allowEdit && btnLuu.Enabled;
            btnUpd.Enabled = allowEdit && btnUpd.Enabled;
            btnDel.Enabled = allowEdit && btnDel.Enabled;
            btnInCassette.Enabled = _currentMoTaDaiTheID > 0;
            btnInKQDaiThe.Enabled = _currentMoTaDaiTheID > 0;
        }

        private string GetCurrentUser()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(UserDTO.Name)) return UserDTO.Name;
            }
            catch { }
            return Environment.UserName;
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            try
            {
                _isLoadingData = true;
                InitDefaultControlState();
                CnPKham();
                string soMoi = MieuTaDaiTheBUS.TaoSoTieuBanMoiTheoSomax(conpk);
                txtSoTieuBan.Properties.MaskSettings.Set("mask", string.Empty);
                txtSoTieuBan.Properties.Mask.UseMaskAsDisplayFormat = false;
                txtSoTieuBan.Text = soMoi;
                _currentTrangThaiSoTieuBan = 0;
                _currentTrangThaiXuLy = 0;
                //radTrangThaiSoTieuBan.EditValue = _currentTrangThaiXuLy;
                txtSoLuongBlock.Text = "1";
                txtSoLuongLam.Text = "1";
                SetThongTinHCEditable(true);
                GenerateBlockList(ToInt(txtSLgBlock.Text, 1), false);
                SetButtonState(false);
                ApplyLockedState(false);
                txtHoTen.Focus();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Lỗi tạo mới số tiêu bản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        public MemoEdit edit = new MemoEdit();
        private void txtNoiDungDaiThe_KeyUp(object sender, KeyEventArgs e)
        {
            edit = sender as MemoEdit;
            if (e.Control)
                return;
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Space:
                        {
                            string text = edit.Text;
                            int vt = edit.SelectionStart - 1;
                            if (text.TrimEnd().Length >= 2)
                            {
                                string tutat = TuVietTat(text, vt);
                                if (tutat.Length >= 2)
                                {
                                    LookUpAndReplace(ref edit);
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không gõ tắt được!");
            }
        }

        public string TuVietTat(string text, int vt)
        {
            try
            {
                text = text.Substring(0, vt);
                if (text.Length > 0)
                {
                    string[] a = text.Split(' ', '\n');
                    string word = a[a.Length - 1];

                    return word;
                }
                else
                    return "";
            }
            catch
            {
                return "";
            }
        }

        public void LookUpAndReplace(ref MemoEdit textBox)
        {
            textBox.AutoSizeInLayoutControl = true;

            string originalText, resultText, tempText;
            int head, tail;
            tail = textBox.SelectionStart - 2;
            head = tail;
            originalText = textBox.Text;
            while (head >= 0 && originalText.Substring(head, 1) != " " && originalText.Substring(head, 1) != "\n") head--;
            head++;
            if (tail >= head)
            {
                tempText = originalText.Substring(head, tail - head + 1);
                int id = dvVietTat.Find(tempText);
                if (id >= 0)
                {
                    string replaceText = "";
                    if (textBox.Tag == "vithe")
                    {
                        if (head == 0)
                        {
                            txtNoiDungDaiThe.Text = "";
                        }
                        txtNoiDungDaiThe.Text += dvVietTat[id]["NoiDung1_uni"].ToString() + Environment.NewLine;
                    }
                    replaceText = dvVietTat[id]["NoiDung1_uni"].ToString();

                    resultText = originalText.Substring(0, head) + replaceText + originalText.Substring(tail + 1);
                    textBox.Text = resultText;
                    textBox.SelectionStart = tail + 2 + replaceText.Length - tempText.Length;
                    edit.ScrollToCaret();
                }
            }
        }
    }
}
