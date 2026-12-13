using System;

namespace SmartOptimizer.Models
{
    public enum LogLevel { Info, Success, Warning, Error }

    public class SystemLogEntry
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public LogLevel Level { get; set; } = LogLevel.Info;
        public string Module { get; set; } = "";
        public string Message { get; set; } = "";
    }
}