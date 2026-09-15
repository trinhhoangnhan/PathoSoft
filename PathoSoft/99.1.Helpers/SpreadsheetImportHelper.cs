using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace PathoSoft.Helpers
{
    public class SpreadsheetImportFile
    {
        public string FilePath { get; set; }
        public string SheetName { get; set; }
        public uint HeaderRowNumber { get; set; }
        public int CsvHeaderRecordIndex { get; set; }
        public char CsvDelimiter { get; set; }
        public Encoding CsvEncoding { get; set; }
        public DataTable Data { get; set; }

        public bool IsCsv
        {
            get { return string.Equals(Path.GetExtension(FilePath), ".csv", StringComparison.OrdinalIgnoreCase); }
        }
    }

    public static class SpreadsheetImportHelper
    {
        public const string StatusColumnName = "TrangThaiImport";
        public const string StatusHeaderText = "Trạng thái import";
        public const string SourceRowColumnName = "__SourceRowNumber";

        private static readonly Dictionary<string, string> HeaderAliases =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "hoten", "HoTen" },
                { "hotenbenhnhan", "HoTen" },
                { "diachi", "DiaChi" },
                { "namsinh", "NamSinh" },
                { "gioitinh", "GioiTinh" },
                { "sodienthoai", "DienThoai" },
                { "dienthoai", "DienThoai" },
                { "mahskh", "MaHSKH" },
                { "mabenhnhan", "MaBenhNhan" },
                { "donviguimau", "DonViGuiMau" },
                { "bschidinh", "BacSiChiDinh" },
                { "bacsichidinh", "BacSiChiDinh" },
                { "chandoan", "ChanDoan" },
                { "chandoanlamsang", "ChanDoan" },
                { "chidinh", "ChiDinh" },
                { "madichvu", "IDDichVu" },
                { "iddichvu", "IDDichVu" },
                { "dvucode", "DVuCode" },
                { "loaibenhpham", "LoaiBenhPham" },
                { "mieutabenhpham", "MieuTaBenhPham" },
                { "para", "Para" },
                { "cccd", "CCCD" },
                { "sophieu", "SoPhieu" },
                { "mavaovien", "MaVaoVien" },
                { "soluongmau", "SoLuongMau" },
                { "ngaylaymau", "NgayLayMau" },
                { "ngayguimau", "NgayGuiMau" },
                { "ngaynhanmau", "NgayNhanMau" },
                { "ghichu", "GhiChu" },
                { "trangthaiimport", StatusColumnName },
                { "ketquaimport", StatusColumnName }
            };

        public static SpreadsheetImportFile ReadFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file import.", filePath);

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (extension == ".xlsx") return ReadXlsx(filePath);
            if (extension == ".csv") return ReadCsv(filePath);
            throw new NotSupportedException("Chỉ hỗ trợ file .xlsx và .csv.");
        }

        public static string WriteStatuses(SpreadsheetImportFile importFile, IDictionary<int, string> statuses)
        {
            if (importFile == null) throw new ArgumentNullException("importFile");
            if (statuses == null) throw new ArgumentNullException("statuses");

            try
            {
                WriteStatusesInternal(importFile, importFile.FilePath, statuses);
                return importFile.FilePath;
            }
            catch (IOException)
            {
                string resultPath = BuildResultPath(importFile.FilePath);
                File.Copy(importFile.FilePath, resultPath, true);
                WriteStatusesInternal(importFile, resultPath, statuses);
                return resultPath;
            }
            catch (UnauthorizedAccessException)
            {
                string resultPath = BuildResultPath(importFile.FilePath);
                File.Copy(importFile.FilePath, resultPath, true);
                WriteStatusesInternal(importFile, resultPath, statuses);
                return resultPath;
            }
        }

        private static void WriteStatusesInternal(SpreadsheetImportFile importFile, string targetPath, IDictionary<int, string> statuses)
        {
            if (importFile.IsCsv) WriteCsvStatuses(importFile, targetPath, statuses);
            else WriteXlsxStatuses(importFile, targetPath, statuses);
        }

        private static SpreadsheetImportFile ReadXlsx(string filePath)
        {
            using (SpreadsheetDocument document = SpreadsheetDocument.Open(filePath, false))
            {
                WorkbookPart workbookPart = document.WorkbookPart;
                if (workbookPart == null || workbookPart.Workbook == null)
                    throw new InvalidDataException("File Excel không có Workbook hợp lệ.");

                Sheet sheet = workbookPart.Workbook.Sheets.Elements<Sheet>().FirstOrDefault();
                if (sheet == null) throw new InvalidDataException("File Excel không có sheet dữ liệu.");

                WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id.Value);
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                if (sheetData == null) throw new InvalidDataException("Sheet Excel không có dữ liệu.");

                var rows = new List<ParsedRow>();
                foreach (Row row in sheetData.Elements<Row>())
                {
                    var values = new Dictionary<int, string>();
                    foreach (Cell cell in row.Elements<Cell>())
                    {
                        int columnIndex = GetColumnIndex(cell.CellReference == null ? null : cell.CellReference.Value);
                        if (columnIndex <= 0) continue;
                        values[columnIndex] = GetCellText(cell, workbookPart);
                    }
                    rows.Add(new ParsedRow { RowNumber = row.RowIndex == null ? 0U : row.RowIndex.Value, Values = values });
                }

                ParsedRow headerRow = FindHeaderRow(rows);
                if (headerRow == null) throw new InvalidDataException("Không xác định được dòng tiêu đề trong file Excel.");

                DataTable table = BuildDataTable(rows, headerRow, true);
                return new SpreadsheetImportFile
                {
                    FilePath = filePath,
                    SheetName = sheet.Name == null ? null : sheet.Name.Value,
                    HeaderRowNumber = headerRow.RowNumber,
                    Data = table
                };
            }
        }

        private static SpreadsheetImportFile ReadCsv(string filePath)
        {
            Encoding encoding = DetectEncoding(filePath);
            List<string> records = ReadCsvRecords(filePath, encoding);
            if (records.Count == 0) throw new InvalidDataException("File CSV rỗng.");

            int headerRecordIndex = FindCsvHeaderRecord(records);
            if (headerRecordIndex < 0) throw new InvalidDataException("Không xác định được dòng tiêu đề trong file CSV.");

            char delimiter = DetectDelimiter(records[headerRecordIndex]);
            var parsedRows = new List<ParsedRow>();
            for (int i = 0; i < records.Count; i++)
            {
                IList<string> cells = ParseCsvRecord(records[i], delimiter);
                var values = new Dictionary<int, string>();
                for (int c = 0; c < cells.Count; c++) values[c + 1] = cells[c];
                parsedRows.Add(new ParsedRow { RowNumber = (uint)(i + 1), Values = values });
            }

            ParsedRow headerRow = parsedRows[headerRecordIndex];
            DataTable table = BuildDataTable(parsedRows, headerRow, false);
            return new SpreadsheetImportFile
            {
                FilePath = filePath,
                CsvHeaderRecordIndex = headerRecordIndex,
                CsvDelimiter = delimiter,
                CsvEncoding = encoding,
                HeaderRowNumber = headerRow.RowNumber,
                Data = table
            };
        }

        private static DataTable BuildDataTable(IList<ParsedRow> rows, ParsedRow headerRow, bool isExcel)
        {
            var table = new DataTable("ImportData");
            var columnMap = new SortedDictionary<int, string>();
            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<int, string> header in headerRow.Values.OrderBy(x => x.Key))
            {
                if (string.IsNullOrWhiteSpace(header.Value)) continue;
                string name = ToCanonicalColumnName(header.Value, header.Key);
                string uniqueName = name;
                int suffix = 2;
                while (usedNames.Contains(uniqueName)) uniqueName = name + suffix++;
                usedNames.Add(uniqueName);
                columnMap[header.Key] = uniqueName;
                table.Columns.Add(uniqueName, typeof(string));
            }

            // Luôn bổ sung các cột nghiệp vụ chính để người dùng có thể sửa trực tiếp trên grid,
            // kể cả khi file cũ chưa có cột Ngày gửi mẫu/Ngày nhận mẫu.
            string[] editableColumns =
            {
                "HoTen", "DiaChi", "NamSinh", "GioiTinh", "DienThoai", "MaHSKH",
                "DonViGuiMau", "BacSiChiDinh", "ChanDoan", "ChiDinh", "LoaiBenhPham",
                "Para", "CCCD", "NgayLayMau", "NgayGuiMau", "NgayNhanMau"
            };
            foreach (string columnName in editableColumns)
                if (!table.Columns.Contains(columnName))
                    table.Columns.Add(columnName, typeof(string));

            if (!table.Columns.Contains(StatusColumnName))
                table.Columns.Add(StatusColumnName, typeof(string));
            if (!table.Columns.Contains(SourceRowColumnName))
                table.Columns.Add(SourceRowColumnName, typeof(int));

            foreach (ParsedRow parsed in rows.Where(x => x.RowNumber > headerRow.RowNumber))
            {
                bool hasBusinessData = columnMap.Any(x =>
                    !string.Equals(x.Value, StatusColumnName, StringComparison.OrdinalIgnoreCase)
                    && parsed.Values.ContainsKey(x.Key)
                    && !string.IsNullOrWhiteSpace(parsed.Values[x.Key]));
                if (!hasBusinessData) continue;

                DataRow row = table.NewRow();
                foreach (KeyValuePair<int, string> column in columnMap)
                {
                    string value;
                    row[column.Value] = parsed.Values.TryGetValue(column.Key, out value) ? (object)(value ?? string.Empty) : string.Empty;
                }

                if (string.IsNullOrWhiteSpace(Convert.ToString(row[StatusColumnName])))
                    row[StatusColumnName] = "Chưa import";
                row[SourceRowColumnName] = (int)parsed.RowNumber;
                table.Rows.Add(row);
            }

            return table;
        }

        private static ParsedRow FindHeaderRow(IList<ParsedRow> rows)
        {
            ParsedRow best = null;
            int bestScore = 0;
            foreach (ParsedRow row in rows.Take(30))
            {
                int score = row.Values.Values.Count(value => HeaderAliases.ContainsKey(NormalizeHeader(value)));
                if (score > bestScore)
                {
                    best = row;
                    bestScore = score;
                }
            }

            if (bestScore >= 3) return best;
            return rows.FirstOrDefault(x => x.Values.Values.Any(v => !string.IsNullOrWhiteSpace(v)));
        }

        private static int FindCsvHeaderRecord(IList<string> records)
        {
            int bestIndex = -1;
            int bestScore = 0;
            for (int i = 0; i < records.Count && i < 30; i++)
            {
                char delimiter = DetectDelimiter(records[i]);
                int score = ParseCsvRecord(records[i], delimiter)
                    .Count(value => HeaderAliases.ContainsKey(NormalizeHeader(value)));
                if (score > bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }
            if (bestScore >= 3) return bestIndex;
            for (int i = 0; i < records.Count; i++)
                if (!string.IsNullOrWhiteSpace(records[i])) return i;
            return -1;
        }

        private static void WriteXlsxStatuses(SpreadsheetImportFile importFile, string targetPath, IDictionary<int, string> statuses)
        {
            using (SpreadsheetDocument document = SpreadsheetDocument.Open(targetPath, true))
            {
                WorkbookPart workbookPart = document.WorkbookPart;
                Sheet sheet = workbookPart.Workbook.Sheets.Elements<Sheet>()
                    .FirstOrDefault(x => string.Equals(x.Name == null ? null : x.Name.Value, importFile.SheetName, StringComparison.OrdinalIgnoreCase))
                    ?? workbookPart.Workbook.Sheets.Elements<Sheet>().First();
                WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id.Value);
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                Row headerRow = GetOrCreateRow(sheetData, importFile.HeaderRowNumber);
                int statusColumnIndex = FindStatusColumnIndex(headerRow, workbookPart);
                if (statusColumnIndex <= 0)
                    statusColumnIndex = headerRow.Elements<Cell>()
                        .Select(c => GetColumnIndex(c.CellReference == null ? null : c.CellReference.Value))
                        .DefaultIfEmpty(0).Max() + 1;

                Cell statusHeaderCell = GetOrCreateCell(headerRow, statusColumnIndex);
                Cell previousHeaderCell = headerRow.Elements<Cell>()
                    .Where(c => GetColumnIndex(c.CellReference == null ? null : c.CellReference.Value) < statusColumnIndex)
                    .OrderByDescending(c => GetColumnIndex(c.CellReference == null ? null : c.CellReference.Value))
                    .FirstOrDefault();
                if (previousHeaderCell != null && previousHeaderCell.StyleIndex != null)
                    statusHeaderCell.StyleIndex = previousHeaderCell.StyleIndex;
                SetInlineString(statusHeaderCell, StatusHeaderText);

                foreach (KeyValuePair<int, string> status in statuses)
                {
                    Row row = GetOrCreateRow(sheetData, (uint)status.Key);
                    SetInlineString(GetOrCreateCell(row, statusColumnIndex), status.Value ?? string.Empty);
                }

                uint maxRow = statuses.Count == 0
                    ? importFile.HeaderRowNumber
                    : Math.Max(importFile.HeaderRowNumber, (uint)statuses.Keys.Max());
                UpdateSheetDimension(worksheetPart.Worksheet, statusColumnIndex, maxRow);
                worksheetPart.Worksheet.Save();
            }
        }

        private static void WriteCsvStatuses(SpreadsheetImportFile importFile, string targetPath, IDictionary<int, string> statuses)
        {
            Encoding encoding = importFile.CsvEncoding ?? new UTF8Encoding(false);
            List<string> records = ReadCsvRecords(targetPath, encoding);
            if (records.Count == 0) return;

            int headerIndex = Math.Max(0, Math.Min(importFile.CsvHeaderRecordIndex, records.Count - 1));
            char delimiter = importFile.CsvDelimiter == '\0' ? DetectDelimiter(records[headerIndex]) : importFile.CsvDelimiter;
            var parsed = records.Select(x => ParseCsvRecord(x, delimiter).ToList()).ToList();

            int statusIndex = parsed[headerIndex].FindIndex(x =>
                string.Equals(ToCanonicalColumnName(x, 0), StatusColumnName, StringComparison.OrdinalIgnoreCase));
            if (statusIndex < 0)
            {
                statusIndex = parsed[headerIndex].Count;
                parsed[headerIndex].Add(StatusHeaderText);
            }
            else
            {
                parsed[headerIndex][statusIndex] = StatusHeaderText;
            }

            foreach (KeyValuePair<int, string> status in statuses)
            {
                int recordIndex = status.Key - 1;
                if (recordIndex < 0 || recordIndex >= parsed.Count) continue;
                while (parsed[recordIndex].Count <= statusIndex) parsed[recordIndex].Add(string.Empty);
                parsed[recordIndex][statusIndex] = status.Value ?? string.Empty;
            }

            using (var writer = new StreamWriter(targetPath, false, encoding))
            {
                foreach (IList<string> record in parsed)
                    writer.WriteLine(string.Join(delimiter.ToString(), record.Select(x => EscapeCsv(x, delimiter)).ToArray()));
            }
        }

        private static int FindStatusColumnIndex(Row headerRow, WorkbookPart workbookPart)
        {
            foreach (Cell cell in headerRow.Elements<Cell>())
            {
                string value = GetCellText(cell, workbookPart);
                if (string.Equals(ToCanonicalColumnName(value, 0), StatusColumnName, StringComparison.OrdinalIgnoreCase))
                    return GetColumnIndex(cell.CellReference == null ? null : cell.CellReference.Value);
            }
            return 0;
        }

        private static void UpdateSheetDimension(Worksheet worksheet, int maxColumnIndex, uint maxRow)
        {
            SheetDimension dimension = worksheet.GetFirstChild<SheetDimension>();
            if (dimension == null)
            {
                dimension = new SheetDimension();
                worksheet.InsertAt(dimension, 0);
            }
            dimension.Reference = "A1:" + GetColumnName(maxColumnIndex) + maxRow.ToString(CultureInfo.InvariantCulture);
        }

        private static Row GetOrCreateRow(SheetData sheetData, uint rowIndex)
        {
            Row row = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex != null && r.RowIndex.Value == rowIndex);
            if (row != null) return row;

            row = new Row { RowIndex = rowIndex };
            Row reference = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex != null && r.RowIndex.Value > rowIndex);
            if (reference == null) sheetData.Append(row);
            else sheetData.InsertBefore(row, reference);
            return row;
        }

        private static Cell GetOrCreateCell(Row row, int columnIndex)
        {
            string cellReference = GetColumnName(columnIndex) + row.RowIndex.Value.ToString(CultureInfo.InvariantCulture);
            Cell existing = row.Elements<Cell>().FirstOrDefault(c =>
                string.Equals(c.CellReference == null ? null : c.CellReference.Value, cellReference, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing;

            Cell cell = new Cell { CellReference = cellReference };
            Cell nextCell = row.Elements<Cell>().FirstOrDefault(c =>
                GetColumnIndex(c.CellReference == null ? null : c.CellReference.Value) > columnIndex);
            if (nextCell == null) row.Append(cell);
            else row.InsertBefore(cell, nextCell);
            return cell;
        }

        private static void SetInlineString(Cell cell, string value)
        {
            cell.DataType = CellValues.InlineString;
            cell.InlineString = new InlineString(new Text(value ?? string.Empty));
            cell.CellValue = null;
        }

        private static string GetCellText(Cell cell, WorkbookPart workbookPart)
        {
            if (cell == null) return string.Empty;
            string raw = cell.CellValue == null ? string.Empty : cell.CellValue.InnerText;

            if (cell.DataType != null)
            {
                if (cell.DataType.Value == CellValues.SharedString)
                {
                    int index;
                    SharedStringTablePart part = workbookPart.SharedStringTablePart;
                    if (part != null && int.TryParse(raw, out index))
                    {
                        SharedStringItem item = part.SharedStringTable.Elements<SharedStringItem>().ElementAtOrDefault(index);
                        return item == null ? string.Empty : item.InnerText;
                    }
                }
                if (cell.DataType.Value == CellValues.InlineString)
                    return cell.InlineString == null ? string.Empty : cell.InlineString.InnerText;
                if (cell.DataType.Value == CellValues.Boolean)
                    return raw == "1" ? "TRUE" : "FALSE";
                return raw;
            }

            double numeric;
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out numeric)
                && IsDateCell(cell, workbookPart))
            {
                try { return DateTime.FromOADate(numeric).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
                catch { return raw; }
            }
            return raw;
        }

        private static bool IsDateCell(Cell cell, WorkbookPart workbookPart)
        {
            if (cell.StyleIndex == null || workbookPart.WorkbookStylesPart == null) return false;
            Stylesheet styleSheet = workbookPart.WorkbookStylesPart.Stylesheet;
            if (styleSheet == null || styleSheet.CellFormats == null) return false;

            CellFormat format = styleSheet.CellFormats.Elements<CellFormat>().ElementAtOrDefault((int)cell.StyleIndex.Value);
            if (format == null || format.NumberFormatId == null) return false;
            uint id = format.NumberFormatId.Value;
            if ((id >= 14 && id <= 22) || (id >= 45 && id <= 47)) return true;

            NumberingFormat custom = styleSheet.NumberingFormats == null ? null :
                styleSheet.NumberingFormats.Elements<NumberingFormat>().FirstOrDefault(x => x.NumberFormatId != null && x.NumberFormatId.Value == id);
            if (custom == null || custom.FormatCode == null) return false;
            string code = custom.FormatCode.Value.ToLowerInvariant();
            return code.Contains("yy") || code.Contains("dd") || code.Contains("mm") || code.Contains("hh") || code.Contains("ss");
        }

        private static string ToCanonicalColumnName(string header, int index)
        {
            string normalized = NormalizeHeader(header);
            string canonical;
            if (HeaderAliases.TryGetValue(normalized, out canonical)) return canonical;
            return string.IsNullOrWhiteSpace(normalized) ? "Cot" + index : "Cot_" + normalized;
        }

        private static string NormalizeHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header)) return string.Empty;
            string normalized = header.Trim().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (char c in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category == UnicodeCategory.NonSpacingMark) continue;
                char value = c == 'đ' ? 'd' : c == 'Đ' ? 'D' : c;
                if (char.IsLetterOrDigit(value)) builder.Append(char.ToLowerInvariant(value));
            }
            return builder.ToString();
        }

        private static int GetColumnIndex(string cellReference)
        {
            if (string.IsNullOrWhiteSpace(cellReference)) return 0;
            int result = 0;
            foreach (char c in cellReference)
            {
                if (!char.IsLetter(c)) break;
                result = result * 26 + (char.ToUpperInvariant(c) - 'A' + 1);
            }
            return result;
        }

        private static string GetColumnName(int columnIndex)
        {
            if (columnIndex <= 0) throw new ArgumentOutOfRangeException("columnIndex");
            var result = new StringBuilder();
            while (columnIndex > 0)
            {
                columnIndex--;
                result.Insert(0, (char)('A' + columnIndex % 26));
                columnIndex /= 26;
            }
            return result.ToString();
        }

        private static Encoding DetectEncoding(string filePath)
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                return new UTF8Encoding(true);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode;
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode;

            try
            {
                new UTF8Encoding(false, true).GetString(bytes);
                return new UTF8Encoding(false);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(1258);
            }
        }

        private static List<string> ReadCsvRecords(string filePath, Encoding encoding)
        {
            var records = new List<string>();
            using (var reader = new StreamReader(filePath, encoding, true))
            {
                var current = new StringBuilder();
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (current.Length > 0) current.AppendLine();
                    current.Append(line);
                    if (!IsCompleteCsvRecord(current.ToString())) continue;
                    records.Add(current.ToString());
                    current.Clear();
                }
                if (current.Length > 0) records.Add(current.ToString());
            }
            return records;
        }

        private static bool IsCompleteCsvRecord(string record)
        {
            bool inQuotes = false;
            for (int i = 0; i < record.Length; i++)
            {
                if (record[i] != '"') continue;
                if (inQuotes && i + 1 < record.Length && record[i + 1] == '"') { i++; continue; }
                inQuotes = !inQuotes;
            }
            return !inQuotes;
        }

        private static char DetectDelimiter(string record)
        {
            char[] candidates = { ',', ';', '\t' };
            char best = ',';
            int bestCount = 1;
            foreach (char candidate in candidates)
            {
                int count = ParseCsvRecord(record ?? string.Empty, candidate).Count;
                if (count > bestCount) { best = candidate; bestCount = count; }
            }
            return best;
        }

        private static IList<string> ParseCsvRecord(string record, char delimiter)
        {
            var values = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            record = record ?? string.Empty;

            for (int i = 0; i < record.Length; i++)
            {
                char c = record[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < record.Length && record[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else inQuotes = !inQuotes;
                }
                else if (c == delimiter && !inQuotes)
                {
                    values.Add(field.ToString());
                    field.Clear();
                }
                else field.Append(c);
            }
            values.Add(field.ToString());
            return values;
        }

        private static string EscapeCsv(string value, char delimiter)
        {
            value = value ?? string.Empty;
            if (value.IndexOfAny(new[] { delimiter, '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private static string BuildResultPath(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            string name = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            return Path.Combine(directory ?? string.Empty, name + "_ket_qua" + extension);
        }

        private class ParsedRow
        {
            public uint RowNumber { get; set; }
            public Dictionary<int, string> Values { get; set; }
        }
    }
}
