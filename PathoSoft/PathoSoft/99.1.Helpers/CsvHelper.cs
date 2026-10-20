using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;

namespace PathoSoft
{
    public class CsvHelper
    {
        // Bảng thay thế cho các ký tự Latin mở rộng không tách được bằng FormD
        private static readonly Dictionary<char, string> _charReplacements = new Dictionary<char, string>
        {
            { 'Đ', "D" }, { 'đ', "d" },
            { 'Ł', "L" }, { 'ł', "l" },
            { 'Ø', "O" }, { 'ø', "o" },
            { 'Æ', "AE" },{ 'æ', "ae" },
            { 'Œ', "OE" },{ 'œ', "oe" },
            { 'ß', "ss" },
            { 'Þ', "Th" },{ 'þ', "th" },
            { 'Ç', "C" }, { 'ç', "c" },
            { 'Ñ', "N" }, { 'ñ', "n" },
            { 'Å', "A" }, { 'å', "a" },
            { 'Ŋ', "N" }, { 'ŋ', "n" },
            { 'Ŕ', "R" }, { 'ŕ', "r" },
            { 'Ť', "T" }, { 'ť', "t" },
            { 'Ŝ', "S" }, { 'ŝ', "s" },
            { 'Ň', "N" }, { 'ň', "n" },
            { 'Ů', "U" }, { 'ů', "u" },
            { 'Ŗ', "R" }, { 'ŗ', "r" }
            // Có thể bổ sung thêm nếu cần
        };

        /// <summary>
        /// Đọc CSV thành DataTable. Header được chuẩn hoá: bỏ dấu tiếng Việt, xoá khoảng trắng, bỏ ký tự không phải chữ số/chữ.
        /// Ví dụ: "Mã Khách Hàng" -> "MaKhachHang"
        /// </summary>
        public static DataTable ReadCsvToDataTable(string filePath)
        {
            var dt = new DataTable();

            using (var reader = new StreamReader(filePath, DetectEncoding(filePath)))
            {
                bool isHeader = true;

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] values = line.Split(',');

                    if (isHeader)
                    {
                        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        for (int i = 0; i < values.Length; i++)
                        {
                            string raw = values[i].Trim();
                            string normalized = NormalizeHeader(raw);

                            // Tránh trùng lặp tên cột sau chuẩn hoá
                            string finalName = normalized;
                            int suffix = 1;
                            while (usedNames.Contains(finalName) || dt.Columns.Contains(finalName))
                            {
                                finalName = normalized + "_" + suffix++;
                            }
                            usedNames.Add(finalName);

                            dt.Columns.Add(finalName);
                        }
                        isHeader = false;
                    }
                    else
                    {
                        var row = dt.NewRow();
                        for (int i = 0; i < values.Length && i < dt.Columns.Count; i++)
                        {
                            row[i] = values[i].Trim();
                        }
                        dt.Rows.Add(row);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Chuẩn hoá header:
        /// - Tách Unicode FormD và loại bỏ dấu (NonSpacingMark)
        /// - Thay thế ký tự Latin mở rộng không tách được (Đ, Ł, Ø, Æ, ...)
        /// - Loại bỏ khoảng trắng và ký tự không phải chữ/số
        /// </summary>
        private static string NormalizeHeader(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Col";

            // Chuẩn hoá và tách tổ hợp
            string formD = input.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc == UnicodeCategory.NonSpacingMark)
                    continue; // bỏ dấu

                // Nếu là chữ cái Latin mở rộng ngoài ASCII và có trong bảng thay thế
                if (_charReplacements.TryGetValue(ch, out string repl))
                {
                    sb.Append(repl);
                }
                else
                {
                    sb.Append(ch);
                }
            }

            string noDiacritics = sb.ToString().Normalize(NormalizationForm.FormC);

            // Xoá khoảng trắng
            noDiacritics = string.Concat(noDiacritics.Where(c => !char.IsWhiteSpace(c)));

            // Giữ chữ và số
            var clean = new string(noDiacritics.Where(c => char.IsLetterOrDigit(c)).ToArray());

            return string.IsNullOrEmpty(clean) ? "Col" : clean;
        }

        /// <summary>
        /// Thử phát hiện encoding cơ bản (UTF8 BOM / default)
        /// </summary>
        private static Encoding DetectEncoding(string filePath)
        {
            using (var fs = File.OpenRead(filePath))
            {
                var bom = new byte[4];
                fs.Read(bom, 0, 4);

                // UTF-8 BOM
                if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
                    return new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

                // Mặc định
                return new UTF8Encoding(false);
            }
        }
    }
}
