// v2026.10.22.7 - Chỉ rút gọn tên trên title; không thay tên trong hồ sơ/report.
using System;
namespace PathoSoft
{
    internal static class PatientNameFormatter
    {
        public static string Abbreviate(string fullName)
        {
            string[] parts = (fullName ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return string.Empty;
            string given = parts[parts.Length - 1];
            given = System.Globalization.CultureInfo.GetCultureInfo("vi-VN").TextInfo.ToTitleCase(given.ToLowerInvariant());
            var initials = new System.Text.StringBuilder();
            for (int i = 0; i < parts.Length - 1; i++)
                initials.Append(System.Globalization.StringInfo.GetNextTextElement(parts[i]).ToUpperInvariant()).Append('.');
            return given + (initials.Length == 0 ? string.Empty : " " + initials);
        }
    }
}
