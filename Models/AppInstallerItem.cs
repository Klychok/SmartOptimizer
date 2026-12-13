using System.ComponentModel;

namespace SmartOptimizer.Models
{
    public class AppInstallerItem : LocalizedModel
    {
        public string WingetId { get; set; } = "";
        public string CategoryKey { get; set; } = "";
        public string CategoryName => string.IsNullOrEmpty(CategoryKey) ? "" : System.Windows.Application.Current.TryFindResource(CategoryKey) as string ?? "";

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        private bool _isInstalled;
        public bool IsInstalled
        {
            get => _isInstalled;
            set { _isInstalled = value; OnPropertyChanged(nameof(IsInstalled)); }
        }

        protected override string[] AdditionalDisplayProperties => new[] { nameof(CategoryName) };
    }
}