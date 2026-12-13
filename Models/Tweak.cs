using System.ComponentModel;
using Microsoft.Win32;

namespace SmartOptimizer.Models
{
    public enum RiskLevel { Recommended, Advanced, Caution }
    public enum TweakType { Registry, Service, Command, CustomAction }
    public enum TweakCategory { All, Privacy, Gaming, Network, Services, Interface, System }

    public class Tweak : LocalizedModel
    {
        public string Id { get; set; } = "";
        public TweakCategory Category { get; set; }
        public RiskLevel Risk { get; set; }
        public TweakType Type { get; set; }

        public Microsoft.Win32.RegistryHive Hive { get; set; }
        public string SubKey { get; set; } = "";
        public string ValueName { get; set; } = "";
        public object? EnableValue { get; set; } = 0;
        public object? DisableValue { get; set; } = 1;
        public RegistryValueKind ValueKind { get; set; } = RegistryValueKind.DWord;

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

        public string RiskTextKey => Risk switch
        {
            RiskLevel.Recommended => "Risk_Recommended",
            RiskLevel.Advanced => "Risk_Advanced",
            _ => "Risk_Caution"
        };

        public string RiskColor => Risk switch
        {
            RiskLevel.Recommended => "#00E676",
            RiskLevel.Advanced => "#FFB300",
            _ => "#FF1744"
        };

        protected override string[] AdditionalDisplayProperties => new[] { nameof(RiskTextKey) };
    }
}