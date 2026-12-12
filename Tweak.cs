using System.ComponentModel;

namespace SmartOptimizer
{
    public enum RiskLevel { Recommended, Limited, Advanced }
    public enum TweakType { RegistryDword, RegistryString, RegistryBinary, Command, Service, NetworkInterfaces }

    public class Tweak : INotifyPropertyChanged
    {
        public string Id { get; set; } = "";
        public string Category { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string TechnicalDetails { get; set; } = "";
        public RiskLevel Risk { get; set; }
        public TweakType Type { get; set; }

        public bool IsHKCU { get; set; }
        public string RegistryPath { get; set; } = "";
        public string ValueName { get; set; } = "";
        public object? RecommendedValue { get; set; }
        public object? DefaultValue { get; set; }

        public bool DeleteKeyOnRevert { get; set; }

        public string ServiceName { get; set; } = "";
        public string CommandApply { get; set; } = "";
        public string CommandRevert { get; set; } = "";

        public string CheckRegistryPath { get; set; } = "";
        public string CheckValueName { get; set; } = "";
        public object? CheckExpectedValue { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        private bool _isApplied;
        public bool IsApplied
        {
            get => _isApplied;
            set { _isApplied = value; OnPropertyChanged(nameof(IsApplied)); }
        }

        public string RiskText => Risk switch
        {
            RiskLevel.Recommended => "БЕЗОПАСНО",
            RiskLevel.Limited => "ОГРАНИЧЕННО",
            _ => "ОПАСНО"
        };

        public string RiskColor => Risk switch
        {
            RiskLevel.Recommended => "#00E676",
            RiskLevel.Limited => "#FFB300",
            _ => "#FF1744"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}