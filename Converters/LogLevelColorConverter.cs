using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using SmartOptimizer.Models;

namespace SmartOptimizer.Converters
{
    public class LogLevelColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is LogLevel level)
            {
                return level switch
                {
                    LogLevel.Success => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00E676")),
                    LogLevel.Warning => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB300")),
                    LogLevel.Error => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF1744")),
                    _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"))
                };
            }
            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}