using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Models;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class MainViewModel : ObservableObject, IDisposable
    {
        private string _currentLanguage;
        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (SetProperty(ref _currentLanguage, value))
                {
                    LanguageService.CurrentLanguage = value;
                }
            }
        }

        private bool _hasUpdate;
        public bool HasUpdate { get => _hasUpdate; set => SetProperty(ref _hasUpdate, value); }

        private object? _currentViewModel;
        public object? CurrentViewModel { get => _currentViewModel; set => SetProperty(ref _currentViewModel, value); }

        private object? _overlayViewModel;
        public object? OverlayViewModel { get => _overlayViewModel; set => SetProperty(ref _overlayViewModel, value); }

        private bool _isOverlayOpen;
        public bool IsOverlayOpen { get => _isOverlayOpen; set => SetProperty(ref _isOverlayOpen, value); }

        private GameModeViewModel? _gameModeVm;
        private NetworkInspectorViewModel? _networkVm;

        public ICommand ToggleLanguageCommand { get; }
        public ICommand OpenUpdateCommand { get; }
        public ICommand ShowQuickStartCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand ShowStartupCommand { get; }
        public ICommand ShowAppsCommand { get; }
        public ICommand ShowSoftwareCommand { get; }
        public ICommand ShowToolsCommand { get; }
        public ICommand ShowGameEngineCommand { get; }
        public ICommand ShowHistoryCommand { get; }
        public ICommand ShowNetworkCommand { get; }
        public ICommand CloseOverlayCommand { get; }
        public ICommand CreateRestorePointCommand { get; }
        public ICommand ApplyFpsPresetCommand { get; }
        public ICommand SaveProfileCommand { get; }
        public ICommand LoadProfileCommand { get; }

        public MainViewModel()
        {
            _currentLanguage = LanguageService.CurrentLanguage;

            ToggleLanguageCommand = new RelayCommand(_ => CurrentLanguage = CurrentLanguage == "RU" ? "EN" : "RU");
            OpenUpdateCommand = new RelayCommand(_ => UpdateService.OpenDownloadPage());
            CloseOverlayCommand = new RelayCommand(_ => CloseOverlay());

            ShowQuickStartCommand = new RelayCommand(_ => Navigate(new QuickStartViewModel()));
            ShowSettingsCommand = new RelayCommand(_ => Navigate(new SettingsViewModel()));
            ShowStartupCommand = new RelayCommand(_ => Navigate(new StartupViewModel()));
            ShowAppsCommand = new RelayCommand(_ => Navigate(new AppsViewModel()));
            ShowSoftwareCommand = new RelayCommand(_ => Navigate(new SoftwareViewModel()));

            var toolsVm = new ToolsViewModel();
            toolsVm.HostsEditorRequested += () => ShowOverlay(new HostsEditorViewModel());
            ShowToolsCommand = new RelayCommand(_ => Navigate(toolsVm));

            ShowGameEngineCommand = new RelayCommand(_ =>
            {
                _gameModeVm ??= new GameModeViewModel();
                Navigate(_gameModeVm);
            });

            ShowHistoryCommand = new RelayCommand(_ => Navigate(new HistoryViewModel()));

            ShowNetworkCommand = new RelayCommand(_ =>
            {
                _networkVm ??= new NetworkInspectorViewModel();
                Navigate(_networkVm);
            });

            CreateRestorePointCommand = new AsyncRelayCommand(CreateRestorePointAsync);
            ApplyFpsPresetCommand = new AsyncRelayCommand(ApplyFpsPresetAsync);
            SaveProfileCommand = new AsyncRelayCommand(SaveProfileAsync);
            LoadProfileCommand = new AsyncRelayCommand(LoadProfileAsync);

            Navigate(new QuickStartViewModel());
            _ = CheckForUpdatesAsync();
        }

        private void Navigate(object vm) => CurrentViewModel = vm;

        private void ShowOverlay(object vm)
        {
            OverlayViewModel = vm;
            IsOverlayOpen = true;

            if (vm is HostsEditorViewModel hostsVm)
            {
                hostsVm.CloseRequested += CloseOverlay;
            }
        }

        private void CloseOverlay()
        {
            IsOverlayOpen = false;
            OverlayViewModel = null;
        }

        private async Task CheckForUpdatesAsync()
        {
            var (hasUpdate, _, _) = await UpdateService.CheckForUpdatesAsync();
            HasUpdate = hasUpdate;
        }

        private async Task CreateRestorePointAsync(object? parameter)
        {
            ToastService.Show("Toast_Success", "Создание точки восстановления...", false);
            var result = await TweakEngine.CreateRestorePointAsync();
            ToastService.Show("Toast_Success", result.Success ? "Точка восстановления создана." : result.ErrorMessage, !result.Success);
        }

        private async Task ApplyFpsPresetAsync(object? parameter)
        {
            string[] presetIds = { "VBS", "HAGS", "GAME_MODE", "NAGLE", "SYSMAIN", "ANIMATIONS", "ULTIMATE_POWER" };
            var allTweaks = TweakRepository.GetTweaks();
            int appliedCount = 0;

            foreach (var tweak in allTweaks)
            {
                if (presetIds.Contains(tweak.Id) && !tweak.IsApplied)
                {
                    var result = await TweakEngine.ApplyAsync(tweak);
                    if (result.Success) appliedCount++;
                }
            }

            ToastService.Show("Toast_Success", $"Применено твиков FPS: {appliedCount}", false);
        }

        private async Task SaveProfileAsync(object? parameter)
        {
            var allTweaks = TweakRepository.GetTweaks();
            var profile = new List<string>();
            foreach (var t in allTweaks)
            {
                if (t.IsSelected) profile.Add(t.Id);
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON Profile (*.json)|*.json", FileName = "Profile.json" };
            if (sfd.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(sfd.FileName, JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true }));
                    ToastService.Show("Toast_Success", "Профиль сохранён.");
                }
                catch (Exception ex)
                {
                    ToastService.Show("Toast_Error", ex.Message, true);
                }
            }
            await Task.CompletedTask;
        }

        private async Task LoadProfileAsync(object? parameter)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Profile (*.json)|*.json" };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    var enabledIds = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(ofd.FileName));
                    if (enabledIds != null)
                    {
                        var allTweaks = TweakRepository.GetTweaks();
                        int appliedCount = 0;
                        foreach (var tweak in allTweaks)
                        {
                            if (enabledIds.Contains(tweak.Id) && !tweak.IsApplied)
                            {
                                var result = await TweakEngine.ApplyAsync(tweak);
                                if (result.Success) appliedCount++;
                            }
                        }
                        ToastService.Show("Toast_Success", $"Загружено и применено: {appliedCount}");
                    }
                }
                catch (Exception ex)
                {
                    ToastService.Show("Toast_Error", ex.Message, true);
                }
            }
        }

        public void Dispose()
        {
            _gameModeVm?.Dispose();
            _networkVm?.Dispose();
        }
    }
}