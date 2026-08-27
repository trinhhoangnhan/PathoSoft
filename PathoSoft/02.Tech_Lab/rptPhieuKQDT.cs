using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using DevExpress.XtraReports.UI;

namespace PathoSoft
{
    public partial class rptPhieuKQDT : DevExpress.XtraReports.UI.XtraReport
    {
        public rptPhieuKQDT()
        {
            InitializeComponent();
            ConfigureReportDefaults();
        }

        public rptPhieuKQDT(DataTable reportData)
            : this()
        {
            BindReportData(reportData);
        }

        public rptPhieuKQDT(DataRow row)
            : this()
        {
            BindReportData(row);
        }

        /// <summary>
        /// Bind dữ liệu report đại thể vào đúng các control đã thiết kế trong rptPhieuKQDT.designer.cs.
        /// DataTable cần có tối thiểu các cột:
        /// SoTieuBan, SoTieuBanTam, HoTen, NamSinh, GioiTinh, ChatBenhPham,
        /// MoTaTongHop, SoLuongMau, SoLuongBlock, NhanVienCatLoc,
        /// NgayMoTa/NgayCatLoc, HinhIn1Path, HinhIn2Path.
        /// </summary>
        public void BindReportData(DataTable reportData)
        {
            if (reportData == null || reportData.Rows.Count == 0)
            {
                ClearReportData();
                return;
            }

            BindReportData(reportData.Rows[0]);
        }

        public void BindReportData(DataRow row)
        {
            if (row == null)
            {
                ClearReportData();
                return;
            }

            string soTieuBan = FirstNonEmpty(GetString(row, "SoTieuBan"), GetString(row, "SID"));
            string soTieuBanTam = FirstNonEmpty(GetString(row, "SoTieuBanTam"), GetString(row, "SoTam"));
            string hoTen = GetString(row, "HoTen");
            string namSinh = FirstNonEmpty(GetString(row, "NamSinh"), GetString(row, "Tuoi"));
            string gioiTinh = GetString(row, "GioiTinh");
            string chatBenhPham = FirstNonEmpty(GetString(row, "ChatBenhPham"), GetString(row, "ChatBP"));
            string moTaTongHop = FirstNonEmpty(GetString(row, "MoTaTongHop"), GetString(row, "MoTaDaiThe"));
            string soLuongMau = FirstNonEmpty(GetString(row, "SoLuongMau"), GetString(row, "SlgMau"));
            string soLuongBlock = FirstNonEmpty(GetString(row, "SoLuongBlock"), GetString(row, "SLgBlock"));
            string nguoiCatLoc = FirstNonEmpty(GetString(row, "NhanVienCatLoc"), GetString(row, "NguoiMoTa"), GetString(row, "NguoiCatLoc"));
            DateTime ngayCatLoc = GetDate(row, "NgayCatLoc", GetDate(row, "NgayMoTa", DateTime.Today));

            txtSoTieuBan.Text = soTieuBan;
            xrLabel6.Text = soTieuBanTam;
            txthoten.Text = hoTen;
            txttuoi.Text = namSinh;
            txtGioiTinh.Text = gioiTinh;
            txtchatBP.Text = chatBenhPham;
            txtdaithe.Text = moTaTongHop;
            txtSoMau.Text = soLuongMau;
            txtSoLam.Text = soLuongBlock;
            txtNguoiCatLoc.Text = nguoiCatLoc;
            txtNgayCat.Text = ngayCatLoc == DateTime.MinValue ? string.Empty : ngayCatLoc.ToString("dd/MM/yyyy");
            txtbsthuchien.Text = nguoiCatLoc;
            txtngaythang.Text = FormatVietnameseDate(ngayCatLoc == DateTime.MinValue ? DateTime.Today : ngayCatLoc);
            txtngaygioin.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Nếu không có số tạm thì ẩn cụm số tiêu bản tạm để report gọn hơn.
            bool hasTemp = !string.IsNullOrWhiteSpace(soTieuBanTam);
            xrLabel2.Visible = hasTemp;
            xrLabel6.Visible = hasTemp;

            SetPicture(picDT1, FirstNonEmpty(GetString(row, "HinhIn1Path"), GetString(row, "PicDT1Path")));
            SetPicture(picDT2, FirstNonEmpty(GetString(row, "HinhIn2Path"), GetString(row, "PicDT2Path")));

            bool hasAnyImage = picDT1.Image != null || picDT2.Image != null;
            GroupHeader4.Visible = hasAnyImage;

            // Nếu chỉ có 1 hình thì dùng vị trí trái, ẩn hình 2.
            if (picDT1.Image == null && picDT2.Image != null)
            {
                picDT1.Image = (Image)picDT2.Image.Clone();
                picDT2.Image = null;
            }
        }

        private void ClearReportData()
        {
            txtSoTieuBan.Text = string.Empty;
            xrLabel6.Text = string.Empty;
            txthoten.Text = string.Empty;
            txttuoi.Text = string.Empty;
            txtGioiTinh.Text = string.Empty;
            txtchatBP.Text = string.Empty;
            txtdaithe.Text = string.Empty;
            txtSoMau.Text = string.Empty;
            txtSoLam.Text = string.Empty;
            txtNguoiCatLoc.Text = string.Empty;
            txtNgayCat.Text = string.Empty;
            txtbsthuchien.Text = string.Empty;
            picDT1.Image = null;
            picDT2.Image = null;
            GroupHeader4.Visible = false;
        }

        private void ConfigureReportDefaults()
        {
            // Giữ thiết kế layout của file designer, chỉ chuẩn hóa cách co giãn hình.
            picDT1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            picDT2.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            picDT1.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;
            picDT2.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;

            txtdaithe.Multiline = true;
            txtdaithe.CanGrow = true;
            txtdaithe.CanShrink = true;
        }

        private static string FirstNonEmpty(params string[] values)
        {
            if (values == null) return string.Empty;
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            }
            return string.Empty;
        }

        private static string GetString(DataRow row, string columnName)
        {
            if (row == null || row.Table == null || string.IsNullOrWhiteSpace(columnName)) return string.Empty;
            if (!row.Table.Columns.Contains(columnName)) return string.Empty;
            object value = row[columnName];
            if (value == null || value == DBNull.Value) return string.Empty;
            return Convert.ToString(value).Trim();
        }

        private static DateTime GetDate(DataRow row, string columnName, DateTime defaultValue)
        {
            string raw = GetString(row, columnName);
            if (string.IsNullOrWhiteSpace(raw)) return defaultValue;
            DateTime dt;
            return DateTime.TryParse(raw, out dt) ? dt : defaultValue;
        }

        private static string FormatVietnameseDate(DateTime date)
        {
            if (date == DateTime.MinValue) date = DateTime.Today;
            return string.Format("Ngày {0:00} tháng {1:00} năm {2:0000}", date.Day, date.Month, date.Year);
        }

        private static void SetPicture(DevExpress.XtraReports.UI.XRPictureBox pictureBox, string imagePath)
        {
            if (pictureBox == null) return;

            pictureBox.Image = null;
            pictureBox.Visible = false;

            if (string.IsNullOrWhiteSpace(imagePath)) return;
            if (!File.Exists(imagePath)) return;

            try
            {
                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(fs))
                {
                    pictureBox.Image = (Image)img.Clone();
                }
                pictureBox.Visible = true;
            }
            catch
            {
                pictureBox.Image = null;
                pictureBox.Visible = false;
            }
        }

        private void txtketluan2_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
        }

        private void txtketqualan_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
        }

        private void GroupHeader2_BeforePrint(object sender, CancelEventArgs e)
        {
        }

        private void logoFooter_BeforePrint(object sender, CancelEventArgs e)
        {
        }

        private void picLogo_BeforePrint(object sender, CancelEventArgs e)
        {
            // Giữ cách xử lý logo từ source gốc: logo zoom trong vùng control và chuẩn DPI 96.
            picLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            picLogo.ImageAlignment = DevExpress.XtraPrinting.ImageAlignment.MiddleCenter;

            try
            {
                var img = picLogo.Image;
                if (img == null) return;

                if (Math.Abs(img.HorizontalResolution - 96f) > 0.1f || Math.Abs(img.VerticalResolution - 96f) > 0.1f)
                {
                    using (var bmp = new Bitmap(img))
                    {
                        bmp.SetResolution(96f, 96f);
                        picLogo.Image = (Image)bmp.Clone();
                    }
                }
            }
            catch
            {
                // Không làm gián đoạn in nếu logo lỗi DPI/encode.
            }
        }
    }
}
