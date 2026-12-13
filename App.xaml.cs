using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using SmartOptimizer.Services;

namespace SmartOptimizer
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

            LanguageService.Initialize();

            base.OnStartup(e);

            if (e.Args.Length >= 2 && e.Args[0] == "--silent")
            {
                string profilePath = e.Args[1];
                if (File.Exists(profilePath))
                {
                    try
                    {
                        var json = File.ReadAllText(profilePath);
                        var enabledIds = JsonSerializer.Deserialize<string[]>(json);
                        if (enabledIds != null)
                        {
                            var allTweaks = TweakRepository.GetTweaks();
                            foreach (var tweak in allTweaks)
                            {
                                if (Array.Exists(enabledIds, id => id == tweak.Id))
                                {
                                    TweakEngine.ApplyAsync(tweak).Wait();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log("SilentMode", ex.Message, Models.LogLevel.Error);
                    }
                }
                Shutdown();
                return;
            }

            var mainWindow = new MainWindow();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            HandleCrash(e.Exception);
            e.Handled = true;
        }

        private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex) HandleCrash(ex);
        }

        private void HandleCrash(Exception ex)
        {
            try
            {
                string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
                string logFile = Path.Combine(logDir, $"crash_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.log");
                File.WriteAllText(logFile, $"{DateTime.Now}\n{ex.Message}\n{ex.StackTrace}");
            }
            catch { }

            MessageBox.Show($"Критическая ошибка: {ex.Message}\nПодробности сохранены в папке Logs.", "SmartOptimizer", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}