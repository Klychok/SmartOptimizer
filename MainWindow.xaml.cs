using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SmartOptimizer
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Tweak> _allTweaks;
        private ICollectionView _tweaksView;
        private string _activeCategory = "Все";

        [DllImport("Shell32.dll")]
        static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        public MainWindow()
        {
            InitializeComponent();

            _allTweaks = TweakRepository.GetTweaks();
            _tweaksView = CollectionViewSource.GetDefaultView(_allTweaks);
            _tweaksView.Filter = FilterTweaks;

            foreach (var t in _allTweaks)
                t.PropertyChanged += Tweak_PropertyChanged;

            TweaksListView.ItemsSource = _tweaksView;
            CheckAllStates();
        }

        // --- ЛОГИКА ШАПКИ ---
        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            else if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        // --- НАВИГАЦИЯ ---
        private void UpdateNavButtons(string active)
        {
            BtnQuickStart.Background = active == "QuickStart" ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A24")) : Brushes.Transparent;
            BtnQuickStart.Foreground = active == "QuickStart" ? Brushes.White : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));

            BtnSettings.Background = active == "Settings" ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A24")) : Brushes.Transparent;
            BtnSettings.Foreground = active == "Settings" ? Brushes.White : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));

            BtnTools.Background = active == "Tools" ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A24")) : Brushes.Transparent;
            BtnTools.Foreground = active == "Tools" ? Brushes.White : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));
        }

        private void ShowQuickStart_Click(object sender, RoutedEventArgs e)
        {
            QuickStartPanel.Visibility = Visibility.Visible;
            SettingsPanel.Visibility = Visibility.Collapsed;
            ToolsPanel.Visibility = Visibility.Collapsed;
            UpdateNavButtons("QuickStart");
        }

        private void ShowSettings_Click(object sender, RoutedEventArgs e)
        {
            QuickStartPanel.Visibility = Visibility.Collapsed;
            SettingsPanel.Visibility = Visibility.Visible;
            ToolsPanel.Visibility = Visibility.Collapsed;
            UpdateNavButtons("Settings");
        }

        private void ShowTools_Click(object sender, RoutedEventArgs e)
        {
            QuickStartPanel.Visibility = Visibility.Collapsed;
            SettingsPanel.Visibility = Visibility.Collapsed;
            ToolsPanel.Visibility = Visibility.Visible;
            UpdateNavButtons("Tools");
        }

        // --- ДИНАМИЧЕСКАЯ ДУГА ПРОГРЕССА ---
        private void UpdateArc(double percent)
        {
            if (percent >= 100)
            {
                QuickProgressArc.Data = new EllipseGeometry(new Point(100, 100), 85, 85);
                return;
            }
            else if (percent <= 0)
            {
                QuickProgressArc.Data = Geometry.Empty;
                return;
            }

            double angle = 360 * (percent / 100.0);
            double rad = (angle - 90) * Math.PI / 180.0;

            double x = 100 + 85 * Math.Cos(rad);
            double y = 100 + 85 * Math.Sin(rad);

            PathFigure figure = new PathFigure { StartPoint = new Point(100, 15), IsClosed = false };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(x, y),
                Size = new Size(85, 85),
                SweepDirection = SweepDirection.Clockwise,
                IsLargeArc = angle > 180
            });
            QuickProgressArc.Data = new PathGeometry(new[] { figure });
        }

        // --- ЛОГИКА В 1 КЛИК ---
        private async void OneClickOptimize_Click(object sender, RoutedEventArgs e)
        {
            OneClickBtn.IsEnabled = false;
            QuickStatusText.Text = "Анализ и оптимизация...";
            QuickStatusText.Foreground = Brushes.Yellow;

            int appliedCount = 0;
            long freedMb = 0;
            string errors = "";

            await Task.Run(() =>
            {
                // 1. Применяем твики
                foreach (var t in _allTweaks)
                {
                    if (t.Risk == RiskLevel.Recommended && !t.IsApplied)
                    {
                        var res = TweakEngine.Apply(t);
                        if (res.Success)
                        {
                            t.IsApplied = true;
                            t.IsSelected = true;
                            appliedCount++;
                        }
                        else
                        {
                            errors += $"- {t.Name}: {res.ErrorMessage}\n";
                        }
                    }
                }

                // 2. Чистим Temp
                long size = 0;
                size += DeleteFolder(Path.GetTempPath());
                size += DeleteFolder(@"C:\Windows\Temp");
                freedMb = size / (1024 * 1024);
            });

            // 3. Чистим DNS и корзину
            TweakEngine.RunCmd("ipconfig /flushdns");
            try { SHEmptyRecycleBin(IntPtr.Zero, null, 0x00000007); } catch { }

            if (string.IsNullOrEmpty(errors))
            {
                QuickStatusText.Text = $"✅ Применено настроек: {appliedCount}\n🧹 Очищено: {freedMb} МБ";
                QuickStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00E676"));
            }
            else
            {
                QuickStatusText.Text = $"✅ Применено: {appliedCount}. Очищено: {freedMb} МБ\n⚠️ Некоторые твики заблокированы системой.";
                QuickStatusText.Foreground = Brushes.Orange;
            }

            UpdateCounter();
            CheckUnsavedChanges();

            MessageBox.Show($"Оптимизация завершена!\n\nПрименено: {appliedCount}\nОчищено: {freedMb} МБ\n{(string.IsNullOrEmpty(errors) ? "" : "Ошибки:\n" + errors)}", "Успех");
            OneClickBtn.IsEnabled = true;
        }

        // --- ЛОГИКА ФИЛЬТРОВ ---
        private void CategoryFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string cat)
            {
                _activeCategory = cat;
                _tweaksView.Refresh();

                var defaultBg = Brushes.Transparent;
                var defaultFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888899"));
                var activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A24"));
                var activeFg = Brushes.White;

                BtnCatAll.Background = defaultBg; BtnCatAll.Foreground = defaultFg;
                BtnCatPrivacy.Background = defaultBg; BtnCatPrivacy.Foreground = defaultFg;
                BtnCatGames.Background = defaultBg; BtnCatGames.Foreground = defaultFg;
                BtnCatNet.Background = defaultBg; BtnCatNet.Foreground = defaultFg;
                BtnCatServices.Background = defaultBg; BtnCatServices.Foreground = defaultFg;
                BtnCatUI.Background = defaultBg; BtnCatUI.Foreground = defaultFg;

                btn.Background = activeBg;
                btn.Foreground = activeFg;
            }
        }

        private bool FilterTweaks(object item)
        {
            if (item is not Tweak t) return false;

            string search = SearchBox.Text.ToLower();
            bool matchesSearch = string.IsNullOrEmpty(search) ||
                                 t.Name.ToLower().Contains(search) ||
                                 t.Description.ToLower().Contains(search);

            bool matchesCat = _activeCategory == "Все" || t.Category == _activeCategory;

            return matchesSearch && matchesCat;
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _tweaksView.Refresh();
            ClearSearchBtn.Visibility = string.IsNullOrEmpty(SearchBox.Text) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ClearSearchBtn_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
        }

        // --- ОБНОВЛЕНИЕ СОСТОЯНИЙ ---
        private void Tweak_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Tweak.IsSelected)) CheckUnsavedChanges();
        }

        private void CheckUnsavedChanges()
        {
            bool hasChanges = false;
            foreach (var t in _allTweaks)
            {
                if (t.IsSelected != t.IsApplied) { hasChanges = true; break; }
            }
            UnsavedText.Visibility = hasChanges ? Visibility.Visible : Visibility.Collapsed;

            if (hasChanges)
            {
                ApplyBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8A2BE2"));
                ApplyBtn.Foreground = Brushes.White;
                ApplyBtn.Effect = new DropShadowEffect { Color = (Color)ColorConverter.ConvertFromString("#8A2BE2"), BlurRadius = 15, ShadowDepth = 0, Opacity = 0.8 };
            }
            else
            {
                ApplyBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D2D3D"));
                ApplyBtn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC"));
                ApplyBtn.Effect = null;
            }
        }

        private void CheckAllStates()
        {
            foreach (var t in _allTweaks)
            {
                var res = TweakEngine.CheckCurrentState(t);
                t.IsApplied = res.Success;
                t.IsSelected = t.IsApplied;
            }
            UpdateCounter();
            CheckUnsavedChanges();
        }

        private void UpdateCounter()
        {
            int applied = 0;
            foreach (var t in _allTweaks) if (t.IsApplied) applied++;
            ActiveCounterText.Text = $"⚡ Применено: {applied} / {_allTweaks.Count}";

            double percent = (double)applied / _allTweaks.Count * 100;
            QuickPercentText.Text = $"{percent:F0}%";
            UpdateArc(percent);
        }

        private void ApplyBtn_Click(object sender, RoutedEventArgs e)
        {
            int appliedCount = 0, revertedCount = 0;
            bool needsRestart = false;
            string errors = "";

            foreach (var t in _allTweaks)
            {
                if (t.IsSelected && !t.IsApplied)
                {
                    var res = TweakEngine.Apply(t);
                    if (res.Success) { t.IsApplied = true; appliedCount++; }
                    else errors += $"{t.Name}: {res.ErrorMessage}\n";

                    if (t.Id == "VBS" || t.Id == "HAGS" || t.Type == TweakType.Service) needsRestart = true;
                }
                else if (!t.IsSelected && t.IsApplied)
                {
                    var res = TweakEngine.Revert(t);
                    if (res.Success) { t.IsApplied = false; revertedCount++; }
                    else errors += $"{t.Name}: {res.ErrorMessage}\n";

                    if (t.Id == "VBS" || t.Id == "HAGS" || t.Type == TweakType.Service) needsRestart = true;
                }
            }

            MessageBox.Show($"Применено: {appliedCount}\nОткачено: {revertedCount}\n{(string.IsNullOrEmpty(errors) ? "" : "Ошибки:\n" + errors)}", "Готово");
            UnsavedText.Visibility = Visibility.Collapsed;
            UpdateCounter();
            CheckUnsavedChanges();

            if (needsRestart) RestartBanner.Visibility = Visibility.Visible;
        }

        private void RevertBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var t in _allTweaks)
            {
                if (t.IsApplied) TweakEngine.Revert(t);
                t.IsApplied = false;
                t.IsSelected = false;
            }
            MessageBox.Show("Все настройки откачены.", "Готово");
            RestartBanner.Visibility = Visibility.Visible;
            CheckAllStates();
        }

        // --- ПРОФИЛИ ---
        private void ExportProfile_Click(object sender, RoutedEventArgs e)
        {
            var profile = new List<string>();
            foreach (var t in _allTweaks) if (t.IsSelected) profile.Add(t.Id);

            SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON Profile (*.json)|*.json", FileName = "Profile.json" };
            if (sfd.ShowDialog() == true)
            {
                try { File.WriteAllText(sfd.FileName, JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true })); MessageBox.Show("Сохранено!"); }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void ImportProfile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Profile (*.json)|*.json" };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    var enabledIds = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(ofd.FileName));
                    if (enabledIds != null)
                    {
                        foreach (var t in _allTweaks) t.IsSelected = enabledIds.Contains(t.Id);
                        CheckUnsavedChanges(); MessageBox.Show("Загружено! Нажмите 'Применить'.");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        // --- ИНСТРУМЕНТЫ ---
        private async void CleanTemp_Click(object sender, RoutedEventArgs e)
        {
            ToolStatusText.Text = "Очистка...";
            long freed = await Task.Run(() => DeleteFolder(Path.GetTempPath()) + DeleteFolder(@"C:\Windows\Temp"));
            try { SHEmptyRecycleBin(IntPtr.Zero, null, 0x00000007); } catch { }
            ToolStatusText.Text = $"✅ Очищено: {freed / (1024.0 * 1024.0):F1} МБ";
        }

        private void FlushDns_Click(object sender, RoutedEventArgs e) { TweakEngine.RunCmd("ipconfig /flushdns"); ToolStatusText.Text = "✅ DNS сброшен."; }
        private void ClearIconCache_Click(object sender, RoutedEventArgs e) { TweakEngine.RunCmd("ie4uinit.exe -show"); ToolStatusText.Text = "✅ Кэш иконок обновлен."; }

        private void RestartExplorer_Click(object sender, RoutedEventArgs e)
        {
            ToolStatusText.Text = "Перезапуск...";
            TweakEngine.RunCmd("taskkill /f /im explorer.exe");
            try { Process.Start("explorer.exe"); } catch { }
            ToolStatusText.Text = "✅ Проводник перезапущен.";
        }

        private async void ClearUpdateCache_Click(object sender, RoutedEventArgs e)
        {
            ToolStatusText.Text = "Очистка...";
            long freed = await Task.Run(() =>
            {
                TweakEngine.RunCmd("net stop wuauserv");
                long size = DeleteFolder(@"C:\Windows\SoftwareDistribution\Download");
                TweakEngine.RunCmd("net start wuauserv");
                return size;
            });
            ToolStatusText.Text = $"✅ Очищено: {freed / (1024.0 * 1024.0):F1} МБ";
        }

        private void SfcScan_Click(object sender, RoutedEventArgs e)
        {
            try { Process.Start(new ProcessStartInfo("cmd.exe", "/k sfc /scannow") { UseShellExecute = true }); }
            catch { MessageBox.Show("Ошибка запуска SFC."); }
        }

        private long DeleteFolder(string path)
        {
            long size = 0;
            if (!Directory.Exists(path)) return 0;
            DirectoryInfo dir = new DirectoryInfo(path);
            foreach (FileInfo file in dir.GetFiles()) { try { size += file.Length; file.Delete(); } catch { } }
            foreach (DirectoryInfo sub in dir.GetDirectories()) { try { sub.Delete(true); } catch { } }
            return size;
        }

        // --- ПРЕСЕТЫ И БЕЗОПАСНОСТЬ ---
        private void FpsPreset_Click(object sender, RoutedEventArgs e)
        {
            foreach (var t in _allTweaks) t.IsSelected = (t.Category == "Игры" || t.Category == "Сеть" || t.Category == "Службы") && t.Risk == RiskLevel.Recommended;
            CheckUnsavedChanges();
            ShowSettings_Click(this, new RoutedEventArgs()); // <-- Исправлено
        }

        private async void RestorePoint_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Создание точки восстановления...");
            var res = await TweakEngine.CreateRestorePointAsync();
            MessageBox.Show(res.Success ? "Точка создана!" : "Ошибка: " + res.ErrorMessage);
        }

        private void RestartNow_Click(object sender, RoutedEventArgs e) => TweakEngine.RunCmd("shutdown /r /t 0");
        private void RestartLater_Click(object sender, RoutedEventArgs e) => RestartBanner.Visibility = Visibility.Collapsed;
    }
}