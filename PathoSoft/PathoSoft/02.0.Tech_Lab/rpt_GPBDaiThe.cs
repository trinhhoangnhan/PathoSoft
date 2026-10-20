using DevExpress.XtraReports.UI;
using System;
using System.Data;
using System.Drawing;
using System.IO;

namespace PathoSoft
{
    /// <summary>
    /// Report in kết quả mô tả đại thể.
    /// Dùng DataTable một dòng với các cột:
    /// SoTieuBan, SoTieuBanTam, HoTen, NamSinh, GioiTinh, ChatBenhPham,
    /// MoTaTongHop, SlgMau, SLgBlock, NhanVienCatLoc/TenNguoiLamDaiThe,
    /// HinhIn1Path, HinhIn2Path.
    /// Nếu anh đã có file report .repx riêng, có thể giữ SP/DAO/BUS và thay class này bằng report thật.
    /// </summary>
    public class rpt_GPBDaiThe : XtraReport
    {
        private readonly DataRow _row;

        public rpt_GPBDaiThe(DataTable data)
        {
            if (data == null || data.Rows.Count == 0)
                throw new ArgumentException("Không có dữ liệu để in report đại thể.");

            _row = data.Rows[0];
            BuildReport();
        }

        private void BuildReport()
        {
            PaperKind = System.Drawing.Printing.PaperKind.A4;
            Margins = new System.Drawing.Printing.Margins(40, 40, 35, 35);
            Font = new Font("Times New Roman", 11F);

            TopMarginBand top = new TopMarginBand { HeightF = 35F };
            DetailBand detail = new DetailBand { HeightF = 1000F };
            BottomMarginBand bottom = new BottomMarginBand { HeightF = 35F };
            Bands.AddRange(new Band[] { top, detail, bottom });

            float x = 0;
            float y = 0;
            float pageWidth = PageWidth - Margins.Left - Margins.Right;

            XRLabel title = Label("KẾT QUẢ MÔ TẢ ĐẠI THỂ", x, y, pageWidth, 32, 16, FontStyle.Bold);
            title.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            detail.Controls.Add(title);
            y += 42;

            float labelW = 120;
            float valueW = (pageWidth - labelW * 2) / 2;
            AddInfoLine(detail, ref y, "Số tiêu bản:", Get("SoTieuBan"), "Số tạm:", Get("SoTieuBanTam"), labelW, valueW, pageWidth);
            AddInfoLine(detail, ref y, "Họ tên:", Get("HoTen"), "Năm sinh:", Get("NamSinh"), labelW, valueW, pageWidth);
            AddInfoLine(detail, ref y, "Giới tính:", Get("GioiTinh"), "Số mẫu/block:", string.Format("{0} mẫu / {1} block", Get("SlgMau"), Get("SLgBlock")), labelW, valueW, pageWidth);
            AddInfoLine(detail, ref y, "Nhân viên cắt lọc:", FirstNonEmpty(Get("NhanVienCatLoc"), Get("TenNguoiLamDaiThe"), Get("IDNguoiLamDaiThe")), "", "", labelW, valueW, pageWidth);

            AddSectionTitle(detail, ref y, "CHẤT BỆNH PHẨM", pageWidth);
            XRLabel chatBP = Label(FirstNonEmpty(Get("ChatBenhPham"), " "), x, y, pageWidth, 42, 11, FontStyle.Regular);
            chatBP.Multiline = true;
            chatBP.CanGrow = true;
            detail.Controls.Add(chatBP);
            y += 55;

            AddSectionTitle(detail, ref y, "MÔ TẢ ĐẠI THỂ", pageWidth);
            XRLabel moTa = Label(FirstNonEmpty(Get("MoTaTongHop"), " "), x, y, pageWidth, 220, 11, FontStyle.Regular);
            moTa.Multiline = true;
            moTa.CanGrow = true;
            detail.Controls.Add(moTa);
            y += 235;

            string img1 = Get("HinhIn1Path");
            string img2 = Get("HinhIn2Path");
            if (File.Exists(img1) || File.Exists(img2))
            {
                AddSectionTitle(detail, ref y, "HÌNH ẢNH ĐẠI THỂ ĐƯỢC CHỌN IN", pageWidth);
                float imageW = (pageWidth - 15) / 2;
                AddPicture(detail, img1, x, y, imageW, 210);
                AddPicture(detail, img2, x + imageW + 15, y, imageW, 210);
                y += 225;
            }
        }

        private void AddInfoLine(DetailBand detail, ref float y, string label1, string value1, string label2, string value2, float labelW, float valueW, float pageW)
        {
            float h = 24;
            detail.Controls.Add(Label(label1, 0, y, labelW, h, 11, FontStyle.Bold));
            detail.Controls.Add(Label(FirstNonEmpty(value1, " "), labelW, y, valueW, h, 11, FontStyle.Regular));

            if (!string.IsNullOrWhiteSpace(label2))
            {
                detail.Controls.Add(Label(label2, labelW + valueW, y, labelW, h, 11, FontStyle.Bold));
                detail.Controls.Add(Label(FirstNonEmpty(value2, " "), labelW * 2 + valueW, y, valueW, h, 11, FontStyle.Regular));
            }
            y += h + 3;
        }

        private void AddSectionTitle(DetailBand detail, ref float y, string text, float pageW)
        {
            XRLabel lbl = Label(text, 0, y, pageW, 24, 11, FontStyle.Bold);
            lbl.BackColor = Color.Gainsboro;
            lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            detail.Controls.Add(lbl);
            y += 30;
        }

        private void AddPicture(DetailBand detail, string path, float x, float y, float w, float h)
        {
            XRPictureBox pic = new XRPictureBox
            {
                BoundsF = new RectangleF(x, y, w, h),
                Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage,
                Borders = DevExpress.XtraPrinting.BorderSide.All,
                BorderWidth = 1
            };

            if (File.Exists(path))
                pic.Image = LoadImageNoLock(path);

            detail.Controls.Add(pic);
        }

        private XRLabel Label(string text, float x, float y, float w, float h, float size, FontStyle style)
        {
            return new XRLabel
            {
                Text = text ?? string.Empty,
                BoundsF = new RectangleF(x, y, w, h),
                Font = new Font("Times New Roman", size, style),
                Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 0, 0),
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
            };
        }

        private string Get(string column)
        {
            if (_row == null || _row.Table == null || !_row.Table.Columns.Contains(column) || _row[column] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(_row[column]);
        }

        private string FirstNonEmpty(params string[] values)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
            return string.Empty;
        }

        private Image LoadImageNoLock(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (Image img = Image.FromStream(fs))
            {
                return new Bitmap(img);
            }
        }
    }
}
