using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
{
    public static class Logger
    {
        private static readonly object _lock = new object();
        private static readonly string LogDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        public static ObservableCollection<SystemLogEntry> Entries { get; } = new ObservableCollection<SystemLogEntry>();

        static Logger()
        {
            if (!Directory.Exists(LogDir)) Directory.CreateDirectory(LogDir);
            CleanOldLogs();
        }

        public static void Log(string module, string message, LogLevel level = LogLevel.Info)
        {
            var entry = new SystemLogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Module = module,
                Message = message
            };

            lock (_lock)
            {
                try
                {
                    string logFile = Path.Combine(LogDir, $"SmartOptimizer_{DateTime.Now:yyyy-MM-dd}.log");
                    string line = $"[{entry.Timestamp:HH:mm:ss}] [{level}] [{module}] {message}";
                    File.AppendAllText(logFile, line + Environment.NewLine);
                }
                catch { }
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                Entries.Add(entry);
                if (Entries.Count > 200) Entries.RemoveAt(0);
            });
        }

        private static void CleanOldLogs()
        {
            try
            {
                var files = Directory.GetFiles(LogDir, "SmartOptimizer_*.log");
                foreach (var file in files)
                {
                    if (File.GetCreationTime(file) < DateTime.Now.AddDays(-14))
                    {
                        File.Delete(file);
                    }
                }
            }
            catch { }
        }
    }
}