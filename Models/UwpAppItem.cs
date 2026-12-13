using System.ComponentModel;

namespace SmartOptimizer.Models
{
    public class UwpAppItem : LocalizedModel
    {
        public string PackageName { get; set; } = "";
        public bool IsSafeToRemove { get; set; } = true;
        public string WarningKey { get; set; } = "";
        public string WarningText => string.IsNullOrEmpty(WarningKey) ? "" : System.Windows.Application.Current.TryFindResource(WarningKey) as string ?? "";

        private bool _isInstalled;
        public bool IsInstalled
        {
            get => _isInstalled;
            set
            {
                _isInstalled = value;
                OnPropertyChanged(nameof(IsInstalled));
                OnPropertyChanged(nameof(StatusTextKey));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public string StatusTextKey => IsInstalled ? "App_Installed" : "App_Removed";
        public string StatusColor => IsInstalled ? "#00E676" : "#666680";

        protected override string[] AdditionalDisplayProperties => new[] { nameof(StatusTextKey), nameof(WarningText) };
    }
}