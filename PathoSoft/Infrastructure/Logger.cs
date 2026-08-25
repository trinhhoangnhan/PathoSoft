using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace PathoSoft.Infrastructure
{
    public static class Logger
    {
        private static readonly object _lock = new object();
        private static string _logFile;
        public static void Initialize(string basePath)
        {
            try
            {
                if (string.IsNullOrEmpty(basePath)) basePath = AppDomain.CurrentDomain.BaseDirectory;
                var dir = Path.Combine(basePath, "Logs");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                _logFile = Path.Combine(dir, $"app_{DateTime.Now:yyyyMMdd}.log");
            }
            catch
            {
                _logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"app_{DateTime.Now:yyyyMMdd}.log");
            }
        }
        public static void Info(string message) => Write("INFO", message);
        public static void Warn(string message) => Write("WARN", message);
        public static void Error(string message, Exception ex = null)
        {
            var sb = new StringBuilder(message);
            if (ex != null)
            {
                sb.AppendLine();
                sb.AppendLine(ex.ToString());
            }
            Write("ERROR", sb.ToString());
        }
        private static void Write(string level, string message)
        {
            try
            {
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
                lock (_lock)
                {
                    if (string.IsNullOrEmpty(_logFile)) Initialize(AppDomain.CurrentDomain.BaseDirectory);
                    File.AppendAllText(_logFile, line + Environment.NewLine, Encoding.UTF8);
                }
                Debug.WriteLine(line);
            }
            catch
            {
            }
        }
    }
}
