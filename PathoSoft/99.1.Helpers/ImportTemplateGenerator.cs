using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PathoSoft.Helpers
{
    /// <summary>
    /// Sinh file template import GPB trực tiếp bằng OpenXML.
    /// Không cần phân phối file template vật lý cùng chương trình.
    /// </summary>
    public static class ImportTemplateGenerator
    {
        private sealed class FieldGuide
        {
            public string Name { get; set; }
            public bool Required { get; set; }
            public string Format { get; set; }
            public string Description { get; set; }
            public string Example { get; set; }
            public string Rule { get; set; }
        }

        private static readonly FieldGuide[] Guides = new[]
        {
            new FieldGuide { Name = "Họ tên", Required = true, Format = "Text", Description = "Họ và tên người bệnh.", Example = "Nguyễn Văn An", Rule = "Không để trống." },
            new FieldGuide { Name = "Địa chỉ", Required = false, Format = "Text", Description = "Địa chỉ liên hệ của người bệnh.", Example = "TP. Hồ Chí Minh", Rule = "Có thể để trống." },
            new FieldGuide { Name = "năm sinh", Required = true, Format = "Số nguyên YYYY", Description = "Năm sinh của người bệnh.", Example = "1985", Rule = "Từ 1900 đến năm hiện tại." },
            new FieldGuide { Name = "Giới tính", Required = true, Format = "Nam/Nữ/1/0", Description = "Giới tính người bệnh.", Example = "Nam", Rule = "Nam hoặc 1 = Nam; Nữ hoặc 0 = Nữ." },
            new FieldGuide { Name = "Số điện thoại", Required = false, Format = "Text", Description = "Số điện thoại liên hệ.", Example = "0901000001", Rule = "Nên định dạng Text để không mất số 0 đầu." },
            new FieldGuide { Name = "Mã HSKH", Required = true, Format = "Text", Description = "Mã hồ sơ/khách hàng dùng để nhận diện người bệnh.", Example = "TEST001", Rule = "Không để trống; nên duy nhất theo hồ sơ." },
            new FieldGuide { Name = "đơn vị gửi mẫu", Required = false, Format = "Text", Description = "Đơn vị gửi mẫu.", Example = "BVQT Carmel", Rule = "Hệ thống đối chiếu với danh mục GPB_DVGUIMAU." },
            new FieldGuide { Name = "Bs chỉ định", Required = false, Format = "Text", Description = "Tên bác sĩ chỉ định.", Example = "BS Nguyễn Minh", Rule = "Template hiện dùng tên bác sĩ; ID bác sĩ được xử lý riêng." },
            new FieldGuide { Name = "Chẩn đoán", Required = false, Format = "Text", Description = "Chẩn đoán lâm sàng.", Example = "Viêm dạ dày", Rule = "Có thể để trống." },
            new FieldGuide { Name = "Chỉ định", Required = true, Format = "Text", Description = "Dịch vụ giải phẫu bệnh cần thực hiện.", Example = "TEST", Rule = "Khuyến nghị nhập mã dịch vụ. Hệ thống có thể đối chiếu mã/tên dịch vụ." },
            new FieldGuide { Name = "Loại bệnh phẩm", Required = false, Format = "Text", Description = "Mô tả loại/chất bệnh phẩm.", Example = "Sinh thiết dạ dày", Rule = "Có thể để trống." },
            new FieldGuide { Name = "PARA", Required = false, Format = "Text", Description = "Thông tin PARA theo nghiệp vụ.", Example = "0", Rule = "Nhập theo quy ước nghiệp vụ hiện hành." },
            new FieldGuide { Name = "CCCD", Required = false, Format = "Text", Description = "Số CCCD/giấy tờ định danh.", Example = "079085000001", Rule = "Nên định dạng Text để giữ nguyên số." },
            new FieldGuide { Name = "Ngày gửi mẫu", Required = false, Format = "yyyy-MM-dd", Description = "Ngày đơn vị gửi mẫu chuyển/gửi mẫu đi.", Example = "2026-08-10", Rule = "Có thể nhập dd/MM/yyyy, yyyy-MM-dd, yyyyMMdd...; hệ thống chuẩn hóa về yyyy-MM-dd khi tiền xử lý." },
            new FieldGuide { Name = "Ngày nhận mẫu", Required = false, Format = "yyyy-MM-dd", Description = "Ngày LAB thực tế nhận mẫu.", Example = "2026-08-10", Rule = "Có thể nhập dd/MM/yyyy, yyyy-MM-dd, yyyyMMdd...; hệ thống chuẩn hóa về yyyy-MM-dd khi tiền xử lý." }
        };

        private static readonly string[][] SampleRows = new[]
        {
            new[] { "Nguyễn Văn An", "TP. Hồ Chí Minh", "1985", "Nam", "0901000001", "TEST001", "BVQT Carmel", "BS Nguyễn Minh", "Viêm dạ dày", "TEST", "Sinh thiết dạ dày", "0", "079085000001", "2026-08-09", "2026-08-10" },
            new[] { "Trần Thị Bình", "TP. Hồ Chí Minh", "1990", "Nữ", "0901000002", "TEST002", "BVQT Carmel", "BS Trần Anh", "Polyp đại tràng", "TEST", "Polyp đại tràng", "1", "079190000002", "09/08/2026", "10/08/2026" },
            new[] { "Lê Văn Cường", "Long An", "1978", "Nam", "0901000003", "TEST003", "BVQT Carmel", "BS Phạm Hùng", "U da vùng lưng", "TEST", "Mẫu mô da", "0", "080078000003", "20260809", "20260810" },
            new[] { "Phạm Thị Dung", "Bình Dương", "1995", "Nữ", "0901000004", "TEST004", "BVQT Carmel", "BS Lê Hương", "Nang tuyến giáp", "TEST", "Mô tuyến giáp", "0", "074195000004", "2026/08/09", "2026/08/10" },
            new[] { "Hoàng Văn Em", "Đồng Nai", "1988", "Nam", "0901000005", "TEST005", "BVQT Carmel", "BS Võ Nam", "Tổn thương đại tràng", "TEST", "Sinh thiết đại tràng", "1", "075088000005", "9-8-2026", "10-8-2026" }
        };

        public static void Create(string filePath, bool includeSampleData)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Đường dẫn lưu template không hợp lệ.", "filePath");

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (File.Exists(filePath))
                File.Delete(filePath);

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                // SheetView.WorkbookViewId = 0 bắt buộc phải tham chiếu tới
                // một WorkbookView tồn tại. Thiếu BookViews khiến Excel phải repair file.
                workbookPart.Workbook.Append(new BookViews(new WorkbookView()));

                WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylesPart.Stylesheet = CreateStylesheet();
                stylesPart.Stylesheet.Save();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                AddImportSheet(workbookPart, sheets, includeSampleData);
                AddGuideSheet(workbookPart, sheets);

                workbookPart.Workbook.Save();
            }

            // Kiểm tra cấu trúc OpenXML ngay sau khi sinh file.
            // Nếu có lỗi schema, không báo thành công rồi để Excel tự repair.
            ValidateWorkbook(filePath);
        }

        private static void ValidateWorkbook(string filePath)
        {
            using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, false))
            {
                OpenXmlValidator validator = new OpenXmlValidator();
                List<ValidationErrorInfo> errors = validator.Validate(document).Take(10).ToList();
                if (errors.Count == 0)
                    return;

                string message = string.Join(" | ", errors.Select(x => x.Description));
                throw new InvalidDataException("File template OpenXML không hợp lệ: " + message);
            }
        }

        private static void AddImportSheet(WorkbookPart workbookPart, Sheets sheets, bool includeSampleData)
        {
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            SheetData sheetData = new SheetData();
            Worksheet worksheet = new Worksheet();

            Columns columns = new Columns(
                NewColumn(2, 24), NewColumn(3, 28), NewColumn(4, 12), NewColumn(5, 12),
                NewColumn(6, 17), NewColumn(7, 16), NewColumn(8, 23), NewColumn(9, 22),
                NewColumn(10, 28), NewColumn(11, 18), NewColumn(12, 24), NewColumn(13, 12), NewColumn(14, 18),
                NewColumn(15, 15), NewColumn(16, 15));

            // Thứ tự child element của Worksheet phải đúng schema OpenXML:
            // SheetViews -> SheetFormatProperties -> Columns -> SheetData.
            // Bản cũ append Columns trước SheetViews nên Excel báo repair content.
            SheetView sheetView = new SheetView { WorkbookViewId = 0U };
            sheetView.Append(new Pane
            {
                HorizontalSplit = 3D,
                TopLeftCell = "A4",
                ActivePane = PaneValues.BottomLeft,
                State = PaneStateValues.Frozen
            });
            worksheet.Append(new SheetViews(sheetView));
            worksheet.Append(new SheetFormatProperties { DefaultRowHeight = 15D });
            worksheet.Append(columns);
            worksheet.Append(sheetData);

            Row titleRow = new Row { RowIndex = 1U, Height = 26D, CustomHeight = true };
            AddTextCell(titleRow, 2, "TEMPLATE IMPORT DANH SÁCH YÊU CẦU DỊCH VỤ GPB", 1U);
            sheetData.Append(titleRow);

            Row noteRow = new Row { RowIndex = 2U, Height = 32D, CustomHeight = true };
            AddTextCell(noteRow, 2, "Không đổi tên cột. Cột màu vàng là bắt buộc; màu xanh là tùy chọn. Xem sheet HuongDan trước khi nhập dữ liệu.", 2U);
            sheetData.Append(noteRow);

            Row headerRow = new Row { RowIndex = 3U, Height = 34D, CustomHeight = true };
            for (int i = 0; i < Guides.Length; i++)
                AddTextCell(headerRow, i + 2, Guides[i].Name, Guides[i].Required ? 3U : 4U);
            sheetData.Append(headerRow);

            if (includeSampleData)
            {
                for (int r = 0; r < SampleRows.Length; r++)
                {
                    Row row = new Row { RowIndex = (uint)(r + 4), Height = 22D, CustomHeight = true };
                    for (int c = 0; c < SampleRows[r].Length; c++)
                    {
                        // Năm sinh dùng style số; còn lại dùng Text để giữ số 0 đầu của điện thoại/CCCD.
                        if (c == 2)
                            AddNumberCell(row, c + 2, SampleRows[r][c], 6U);
                        else
                            AddTextCell(row, c + 2, SampleRows[r][c], 5U);
                    }
                    sheetData.Append(row);
                }
            }

            AutoFilter filter = new AutoFilter { Reference = "B3:P1000" };
            worksheet.Append(filter);

            MergeCells merges = new MergeCells();
            merges.Append(new MergeCell { Reference = "B1:P1" });
            merges.Append(new MergeCell { Reference = "B2:P2" });
            worksheet.Append(merges);
            worksheetPart.Worksheet = worksheet;
            worksheetPart.Worksheet.Save();

            uint sheetId = (uint)(sheets.Count() + 1);
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = sheetId,
                Name = "ImportData"
            });
        }

        private static void AddGuideSheet(WorkbookPart workbookPart, Sheets sheets)
        {
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            SheetData sheetData = new SheetData();
            Worksheet worksheet = new Worksheet();
            Columns columns = new Columns(
                NewColumn(1, 22), NewColumn(2, 12), NewColumn(3, 20),
                NewColumn(4, 34), NewColumn(5, 22), NewColumn(6, 50));

            SheetView sheetView = new SheetView { WorkbookViewId = 0U };
            sheetView.Append(new Pane
            {
                HorizontalSplit = 3D,
                TopLeftCell = "A4",
                ActivePane = PaneValues.BottomLeft,
                State = PaneStateValues.Frozen
            });
            worksheet.Append(new SheetViews(sheetView));
            worksheet.Append(new SheetFormatProperties { DefaultRowHeight = 15D });
            worksheet.Append(columns);
            worksheet.Append(sheetData);

            Row title = new Row { RowIndex = 1U, Height = 26D, CustomHeight = true };
            AddTextCell(title, 1, "HƯỚNG DẪN NHẬP DỮ LIỆU TEMPLATE GPB", 1U);
            sheetData.Append(title);

            Row header = new Row { RowIndex = 3U, Height = 28D, CustomHeight = true };
            string[] guideHeaders = { "Trường", "Bắt buộc", "Định dạng", "Ý nghĩa", "Ví dụ", "Quy tắc / lưu ý" };
            for (int i = 0; i < guideHeaders.Length; i++) AddTextCell(header, i + 1, guideHeaders[i], 7U);
            sheetData.Append(header);

            uint rowIndex = 4U;
            foreach (FieldGuide g in Guides)
            {
                Row row = new Row { RowIndex = rowIndex++, Height = 38D, CustomHeight = true };
                AddTextCell(row, 1, g.Name, 5U);
                AddTextCell(row, 2, g.Required ? "Có" : "Không", g.Required ? 8U : 5U);
                AddTextCell(row, 3, g.Format, 5U);
                AddTextCell(row, 4, g.Description, 5U);
                AddTextCell(row, 5, g.Example, 5U);
                AddTextCell(row, 6, g.Rule, 5U);
                sheetData.Append(row);
            }

            uint extraTitleRowIndex = (uint)(5 + Guides.Length);
            Row extraTitle = new Row { RowIndex = extraTitleRowIndex, Height = 24D, CustomHeight = true };
            AddTextCell(extraTitle, 1, "DỮ LIỆU HỆ THỐNG TỰ BỔ SUNG / ĐỐI CHIẾU", 9U);
            sheetData.Append(extraTitle);

            string[][] extras = new[]
            {
                new[] { "Số phiếu", "Tự sinh nếu file không có." },
                new[] { "Số lượng mẫu", "Mặc định 1 nếu không khai báo." },
                new[] { "Trạng thái", "Mặc định 0 = Chưa xác nhận / chờ tiếp nhận." },
                new[] { "Dịch vụ", "Đối chiếu từ cột Chỉ định với GPB_DICHVU." },
                new[] { "Đơn giá", "Ưu tiên bảng giá theo đối tác; nếu chưa có dùng đơn giá dịch vụ." },
                new[] { "Dung dịch cố định", "Lấy theo GPB_DICHVU.IDDDCoDinh và danh mục dung dịch cố định." }
            };

            for (int i = 0; i < extras.Length; i++)
            {
                Row row = new Row { RowIndex = extraTitleRowIndex + 1U + (uint)i, Height = 28D, CustomHeight = true };
                AddTextCell(row, 1, extras[i][0], 10U);
                AddTextCell(row, 2, extras[i][1], 5U);
                sheetData.Append(row);
            }

            MergeCells merges = new MergeCells();
            merges.Append(new MergeCell { Reference = "A1:F1" });
            merges.Append(new MergeCell { Reference = "A" + extraTitleRowIndex.ToString(CultureInfo.InvariantCulture)
                + ":F" + extraTitleRowIndex.ToString(CultureInfo.InvariantCulture) });
            worksheet.Append(merges);

            worksheetPart.Worksheet = worksheet;
            worksheetPart.Worksheet.Save();

            uint sheetId = (uint)(sheets.Count() + 1);
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = sheetId,
                Name = "HuongDan"
            });
        }

        private static Column NewColumn(uint index, double width)
        {
            return new Column { Min = index, Max = index, Width = width, CustomWidth = true };
        }

        private static void AddTextCell(Row row, int columnIndex, string text, uint styleIndex)
        {
            Cell cell = new Cell
            {
                CellReference = ColumnName(columnIndex) + row.RowIndex.Value.ToString(CultureInfo.InvariantCulture),
                DataType = CellValues.InlineString,
                StyleIndex = styleIndex,
                InlineString = new InlineString(new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve })
            };
            row.Append(cell);
        }

        private static void AddNumberCell(Row row, int columnIndex, string number, uint styleIndex)
        {
            Cell cell = new Cell
            {
                CellReference = ColumnName(columnIndex) + row.RowIndex.Value.ToString(CultureInfo.InvariantCulture),
                DataType = CellValues.Number,
                StyleIndex = styleIndex,
                CellValue = new CellValue(number ?? "0")
            };
            row.Append(cell);
        }

        private static string ColumnName(int index)
        {
            string name = string.Empty;
            while (index > 0)
            {
                index--;
                name = (char)('A' + (index % 26)) + name;
                index /= 26;
            }
            return name;
        }

        private static Stylesheet CreateStylesheet()
        {
            Fonts fonts = new Fonts(
                new Font(new FontSize { Val = 10D }, new FontName { Val = "Tahoma" }),
                new Font(new Bold(), new FontSize { Val = 14D }, new Color { Rgb = "FFFFFFFF" }, new FontName { Val = "Tahoma" }),
                new Font(new Italic(), new FontSize { Val = 10D }, new FontName { Val = "Tahoma" }),
                new Font(new Bold(), new FontSize { Val = 10D }, new FontName { Val = "Tahoma" }),
                new Font(new Bold(), new FontSize { Val = 10D }, new Color { Rgb = "FFFFFFFF" }, new FontName { Val = "Tahoma" })
            ) { Count = 5U };

            Fills fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                SolidFill("FF1F4E78"),
                SolidFill("FFD9EAF7"),
                SolidFill("FFFFD966"),
                SolidFill("FFC6E0B4"),
                SolidFill("FF5B9BD5"),
                SolidFill("FFFFE699"),
                SolidFill("FFE2F0D9")
            ) { Count = 9U };

            Borders borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin, Color = new Color { Rgb = "FFD9D9D9" } },
                    new RightBorder { Style = BorderStyleValues.Thin, Color = new Color { Rgb = "FFD9D9D9" } },
                    new TopBorder { Style = BorderStyleValues.Thin, Color = new Color { Rgb = "FFD9D9D9" } },
                    new BottomBorder { Style = BorderStyleValues.Thin, Color = new Color { Rgb = "FFD9D9D9" } },
                    new DiagonalBorder())
            ) { Count = 2U };

            CellFormats formats = new CellFormats(
                new CellFormat { FontId = 0U, FillId = 0U, BorderId = 0U }, // 0 default
                new CellFormat { FontId = 1U, FillId = 2U, BorderId = 0U, ApplyFont = true, ApplyFill = true, ApplyAlignment = true, Alignment = CenterAlignment(true) }, // 1 title
                new CellFormat { FontId = 2U, FillId = 3U, BorderId = 0U, ApplyFont = true, ApplyFill = true, ApplyAlignment = true, Alignment = WrapAlignment() }, // 2 note
                new CellFormat { FontId = 3U, FillId = 4U, BorderId = 1U, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true, Alignment = CenterAlignment(true) }, // 3 required header
                new CellFormat { FontId = 3U, FillId = 5U, BorderId = 1U, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true, Alignment = CenterAlignment(true) }, // 4 optional header
                new CellFormat { FontId = 0U, FillId = 0U, BorderId = 1U, ApplyBorder = true, ApplyAlignment = true, Alignment = WrapAlignment() }, // 5 data text
                new CellFormat { FontId = 0U, FillId = 0U, BorderId = 1U, ApplyBorder = true, NumberFormatId = 1U, ApplyNumberFormat = true, ApplyAlignment = true, Alignment = WrapAlignment() }, // 6 number
                new CellFormat { FontId = 4U, FillId = 6U, BorderId = 1U, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true, Alignment = CenterAlignment(true) }, // 7 guide header
                new CellFormat { FontId = 3U, FillId = 7U, BorderId = 1U, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true, Alignment = WrapAlignment() }, // 8 required flag
                new CellFormat { FontId = 3U, FillId = 8U, BorderId = 0U, ApplyFont = true, ApplyFill = true, ApplyAlignment = true, Alignment = WrapAlignment() }, // 9 extra title
                new CellFormat { FontId = 3U, FillId = 0U, BorderId = 1U, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true, Alignment = WrapAlignment() } // 10 bold text
            ) { Count = 11U };

            CellStyleFormats styleFormats = new CellStyleFormats(new CellFormat()) { Count = 1U };
            CellStyles cellStyles = new CellStyles(
                new CellStyle { Name = "Normal", FormatId = 0U, BuiltinId = 0U }) { Count = 1U };

            return new Stylesheet(fonts, fills, borders, styleFormats, formats, cellStyles);
        }

        private static Fill SolidFill(string rgb)
        {
            return new Fill(new PatternFill(new ForegroundColor { Rgb = rgb }) { PatternType = PatternValues.Solid });
        }

        private static Alignment WrapAlignment()
        {
            return new Alignment { WrapText = true, Vertical = VerticalAlignmentValues.Center };
        }

        private static Alignment CenterAlignment(bool wrap)
        {
            return new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = wrap
            };
        }
    }
}
