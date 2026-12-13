using System;
using System.ComponentModel;
using System.Windows;
using SmartOptimizer.Services;

namespace SmartOptimizer.Models
{
    public abstract class LocalizedModel : INotifyPropertyChanged
    {
        public string NameKey { get; set; } = "";
        public string DescriptionKey { get; set; } = "";

        public string DisplayName => Application.Current.TryFindResource(NameKey) as string ?? NameKey;
        public string DisplayDescription => Application.Current.TryFindResource(DescriptionKey) as string ?? DescriptionKey;

        protected LocalizedModel()
        {
            LanguageService.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(DisplayName));
            OnPropertyChanged(nameof(DisplayDescription));
            foreach (var prop in AdditionalDisplayProperties)
            {
                OnPropertyChanged(prop);
            }
        }

        protected virtual string[] AdditionalDisplayProperties => Array.Empty<string>();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}