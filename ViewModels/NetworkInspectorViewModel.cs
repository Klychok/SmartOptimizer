using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class NetworkInspectorViewModel : ObservableObject, IDisposable
    {
        private readonly DispatcherTimer _timer;
        public ObservableCollection<NetworkProcessInfo> Processes { get; } = new();

        private string _statusText = "";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand BlockCommand { get; }
        public ICommand UnblockCommand { get; }

        public NetworkInspectorViewModel()
        {
            RefreshCommand = new RelayCommand(_ => Refresh());
            BlockCommand = new RelayCommand(p => Block(p as NetworkProcessInfo));
            UnblockCommand = new RelayCommand(p => Unblock(p as NetworkProcessInfo));

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();

            Refresh();
        }

        private void Refresh()
        {
            Processes.Clear();
            var list = NetworkInspectorService.GetActiveConnections();
            foreach (var proc in list) Processes.Add(proc);
            StatusText = $"Активных процессов: {Processes.Count}";
        }

        private void Block(NetworkProcessInfo? proc)
        {
            if (proc == null) return;
            NetworkInspectorService.BlockProcess(proc.ProcessName, proc.ExecutablePath);
            ToastService.Show("Toast_Success", $"Сеть заблокирована для {proc.ProcessName}");
        }

        private void Unblock(NetworkProcessInfo? proc)
        {
            if (proc == null) return;
            NetworkInspectorService.UnblockProcess(proc.ProcessName);
            ToastService.Show("Toast_Success", $"Сеть разблокирована для {proc.ProcessName}");
        }

        public void Dispose()
        {
            _timer.Stop();
        }
    }
}