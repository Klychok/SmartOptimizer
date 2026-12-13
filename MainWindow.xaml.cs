using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using SmartOptimizer.Services;
using SmartOptimizer.ViewModels;

namespace SmartOptimizer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var vm = new MainViewModel();
            DataContext = vm;

            ToastService.ToastRequested += OnToastRequested;
            Closed += (_, _) => ToastService.ToastRequested -= OnToastRequested;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            else if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void OnToastRequested(string titleKey, string messageKey, bool isError)
        {
            Dispatcher.Invoke(() =>
            {
                var title = Application.Current.TryFindResource(titleKey) as string ?? titleKey;
                var message = Application.Current.TryFindResource(messageKey) as string ?? messageKey;

                var toast = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#181824")),
                    CornerRadius = new CornerRadius(8),
                    Margin = new Thickness(0, 8, 0, 0),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D3F")),
                    BorderThickness = new Thickness(1),
                    Width = 340,
                    MinHeight = 70,
                    Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 20, ShadowDepth = 4, Opacity = 0.5 }
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var accentBar = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isError ? "#FF1744" : "#00E676")),
                    CornerRadius = new CornerRadius(8, 0, 0, 8)
                };
                grid.Children.Add(accentBar);

                var content = new StackPanel { Margin = new Thickness(12, 10, 12, 10) };
                content.Children.Add(new TextBlock
                {
                    Text = title,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.SemiBold,
                    FontSize = 13
                });
                content.Children.Add(new TextBlock
                {
                    Text = message,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A0A0B0")),
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 4, 0, 0)
                });
                Grid.SetColumn(content, 1);
                grid.Children.Add(content);

                toast.Child = grid;
                ToastContainer.Children.Add(toast);

                var translate = new TranslateTransform(400, 0);
                toast.RenderTransform = translate;
                translate.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(400, 0, TimeSpan.FromMilliseconds(300)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
                toast.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300)));

                var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
                timer.Tick += (_, _) =>
                {
                    timer.Stop();
                    var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
                    fadeOut.Completed += (_, _) => ToastContainer.Children.Remove(toast);
                    toast.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                };
                timer.Start();
            });
        }
    }
}