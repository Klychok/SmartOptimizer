using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace SmartOptimizer.Services
{
    public static class LanguageService
    {
        private static string _currentLanguage = "RU";
        public static event Action? LanguageChanged;

        public static string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage == value) return;
                _currentLanguage = value;
                ApplyLanguage();
                SaveSettings();
                LanguageChanged?.Invoke();
            }
        }

        public static void Initialize()
        {
            LoadSettings();
            ApplyLanguage();
        }

        private static void ApplyLanguage()
        {
            var dict = new ResourceDictionary();
            dict.Source = new Uri($"Resources/Strings.{CurrentLanguage.ToLower()}.xaml", UriKind.Relative);

            var mergedDicts = Application.Current.Resources.MergedDictionaries;
            for (int i = mergedDicts.Count - 1; i >= 0; i--)
            {
                if (mergedDicts[i].Source != null && mergedDicts[i].Source.OriginalString.Contains("Strings."))
                {
                    mergedDicts.RemoveAt(i);
                }
            }
            mergedDicts.Add(dict);
        }

        private static void LoadSettings()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                if (File.Exists(path))
                {
                    var settings = JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, string>>(File.ReadAllText(path));
                    if (settings != null && settings.TryGetValue("Language", out var lang))
                    {
                        _currentLanguage = lang;
                    }
                }
            }
            catch { }
        }

        private static void SaveSettings()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                var settings = new System.Collections.Generic.Dictionary<string, string> { { "Language", _currentLanguage } };
                File.WriteAllText(path, JsonSerializer.Serialize(settings));
            }
            catch { }
        }
    }
}