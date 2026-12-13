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
    public class SoftwareViewModel : ObservableObject
    {
        public ObservableCollection<AppInstallerItem> Apps { get; }

        private string _statusText = "";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand InstallSelectedCommand { get; }

        public SoftwareViewModel()
        {
            Apps = new ObservableCollection<AppInstallerItem>(WingetManager.GetApps());
            InstallSelectedCommand = new AsyncRelayCommand(InstallSelectedAsync);
        }

        private async Task InstallSelectedAsync(object? parameter)
        {
            var toInstall = Apps.Where(a => a.IsSelected).ToList();
            if (toInstall.Count == 0) return;

            StatusText = "Установка...";
            int successCount = 0;
            foreach (var app in toInstall)
            {
                var ok = await WingetManager.InstallAppAsync(app.WingetId, msg => StatusText = msg);
                if (ok) successCount++;
            }
            StatusText = $"Установлено: {successCount} из {toInstall.Count}";
            ToastService.Show("Toast_Success", $"Установлено: {successCount}", false);
        }
    }
}