using System.ComponentModel;

namespace SmartOptimizer.Models
{
    public class StartupItem
    {
        public string Name { get; set; } = "";
        public string Path { get; set; } = "";
        public string Source { get; set; } = "";
        public bool IsHKCU { get; set; }
        public bool IsEnabled { get; set; }
    }
}