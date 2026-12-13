using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Models;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class AppsViewModel : ObservableObject
    {
        private ObservableCollection<UwpAppItem> _uwpApps = new();
        public ObservableCollection<UwpAppItem> UwpApps
        {
            get => _uwpApps;
            set => SetProperty(ref _uwpApps, value);
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private string _statusText = "";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand SelectJunkCommand { get; }
        public ICommand DeleteSelectedCommand { get; }

        public AppsViewModel()
        {
            RefreshCommand = new AsyncRelayCommand(async _ => await LoadAppsAsync());
            SelectJunkCommand = new RelayCommand(_ => SelectJunkApps());
            DeleteSelectedCommand = new AsyncRelayCommand(async _ => await DeleteSelectedAsync());
            _ = LoadAppsAsync();
        }

        public async Task LoadAppsAsync()
        {
            IsLoading = true;
            StatusText = "Сканирование...";
            var apps = await UwpManager.GetUwpAppsAsync();
            UwpApps.Clear();
            foreach (var app in apps) UwpApps.Add(app);
            IsLoading = false;
            StatusText = $"Найдено: {apps.Count}";
        }

        private void SelectJunkApps()
        {
            int count = 0;
            foreach (var app in UwpApps)
            {
                if (app.IsInstalled && app.IsSafeToRemove)
                {
                    app.IsSelected = true;
                    count++;
                }
            }
            ToastService.Show("Toast_Success", $"Выбрано: {count}", false);
        }

        private async Task DeleteSelectedAsync()
        {
            var toRemove = UwpApps.Where(a => a.IsSelected && a.IsInstalled).ToList();
            if (toRemove.Count == 0) return;

            StatusText = "Удаление...";
            await UwpManager.RemovePackagesAsync(toRemove);
            await LoadAppsAsync();
            ToastService.Show("Toast_Success", $"Удалено: {toRemove.Count}", false);
        }
    }
}