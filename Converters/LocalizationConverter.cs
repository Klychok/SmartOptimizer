using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SmartOptimizer.Converters
{
    public class LocalizationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is string key ? (Application.Current.TryFindResource(key) as string ?? key) : value;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}