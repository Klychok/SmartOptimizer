namespace SmartOptimizer.Models
{
    public class ScheduledTaskItem
    {
        public string TaskName { get; set; } = "";
        public string TaskPath { get; set; } = "";
        public string Status { get; set; } = "";
        public string PublisherCategory { get; set; } = "";
        public bool IsEnabled { get; set; }
    }
}