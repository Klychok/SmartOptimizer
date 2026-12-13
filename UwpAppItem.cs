using System.ComponentModel;

namespace SmartOptimizer
{
    public class UwpAppItem : INotifyPropertyChanged
    {
        public string DisplayName { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsSafeToRemove { get; set; } = true;
        public string WarningText { get; set; } = "";

        private bool _isInstalled;
        public bool IsInstalled
        {
            get => _isInstalled;
            set
            {
                _isInstalled = value;
                OnPropertyChanged(nameof(IsInstalled));
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public string StatusText => IsInstalled ? "Установлено" : "Удалено";
        public string StatusColor => IsInstalled ? "#00E676" : "#666680";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}