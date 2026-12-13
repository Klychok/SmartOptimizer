using System;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Models;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class QuickStartViewModel : ObservableObject, IDisposable
    {
        private readonly DispatcherTimer _timer;
        private ulong _prevIdle;
        private ulong _prevKernel;
        private ulong _prevUser;

        private string _cpuName = "";
        public string CpuName { get => _cpuName; set => SetProperty(ref _cpuName, value); }

        private string _gpuName = "";
        public string GpuName { get => _gpuName; set => SetProperty(ref _gpuName, value); }

        private string _ramAmount = "";
        public string RamAmount { get => _ramAmount; set => SetProperty(ref _ramAmount, value); }

        private string _osVersion = "";
        public string OsVersion { get => _osVersion; set => SetProperty(ref _osVersion, value); }

        private string _diskFree = "";
        public string DiskFree { get => _diskFree; set => SetProperty(ref _diskFree, value); }

        private double _cpuLoad;
        public double CpuLoad { get => _cpuLoad; set => SetProperty(ref _cpuLoad, value); }

        private string _ramText = "";
        public string RamText { get => _ramText; set => SetProperty(ref _ramText, value); }

        private string _timerText = "";
        public string TimerText { get => _timerText; set => SetProperty(ref _timerText, value); }

        private string _pingText = "";
        public string PingText { get => _pingText; set => SetProperty(ref _pingText, value); }

        private double _optimizationPercent;
        public double OptimizationPercent { get => _optimizationPercent; set => SetProperty(ref _optimizationPercent, value); }

        private string _statusMessage = "";
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        public ICommand OptimizeAllCommand { get; }
        public ICommand ClearStandbyCommand { get; }
        public ICommand SetHighTimerCommand { get; }
        public ICommand SetDefaultTimerCommand { get; }

        public QuickStartViewModel()
        {
            LoadHardware();

            OptimizeAllCommand = new AsyncRelayCommand(OptimizeAllAsync);
            ClearStandbyCommand = new AsyncRelayCommand(ClearStandbyAsync);
            SetHighTimerCommand = new RelayCommand(_ => SetTimer(5000));
            SetDefaultTimerCommand = new RelayCommand(_ => SetTimer(156250));

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += (_, _) => UpdateTelemetry();
            _timer.Start();

            _ = UpdatePingAsync();
        }

        private void LoadHardware()
        {
            var summary = HardwareInfo.GetSummary();
            foreach (var line in summary.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var t = line.Trim();
                if (t.StartsWith("CPU:")) CpuName = t[4..].Trim();
                else if (t.StartsWith("GPU:")) GpuName = t[4..].Trim();
                else if (t.StartsWith("RAM:")) RamAmount = t[4..].Trim();
                else if (t.StartsWith("OS:")) OsVersion = t[3..].Trim();
                else if (t.StartsWith("Disk C:")) DiskFree = t[7..].Trim();
            }
        }

        private void UpdateTelemetry()
        {
            var (idle, kernel, user) = WinApiNative.GetSystemTimesRaw();
            ulong idleDiff = idle - _prevIdle;
            ulong kernelDiff = kernel - _prevKernel;
            ulong userDiff = user - _prevUser;

            ulong sysTotal = kernelDiff + userDiff;
            if (sysTotal > 0)
            {
                CpuLoad = Math.Round((1.0 - (double)idleDiff / sysTotal) * 100, 1);
            }
            _prevIdle = idle;
            _prevKernel = kernel;
            _prevUser = user;

            var (total, available) = WinApiNative.GetMemoryInfo();
            ulong usedGb = (total - available) / (1024 * 1024 * 1024);
            ulong totalGb = total / (1024 * 1024 * 1024);
            RamText = $"{usedGb} / {totalGb} ГБ";

            WinApiNative.NtQueryTimerResolution(out _, out _, out uint current);
            double ms = current / 10000.0;
            TimerText = $"{ms:F3} ms";
        }

        private void SetTimer(uint resolution)
        {
            WinApiNative.NtSetTimerResolution(resolution, true, out _);
            ToastService.Show("Toast_Success", "Таймер изменен.");
        }

        private async Task ClearStandbyAsync(object? parameter)
        {
            await Task.Run(() => WinApiNative.ClearStandbyMemory());
            ToastService.Show("Toast_Success", "Standby RAM очищена.");
        }

        private async Task UpdatePingAsync()
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync("1.1.1.1", 2000);
                if (reply.Status == IPStatus.Success) PingText = $"{reply.RoundtripTime} ms";
                else PingText = "N/A";
            }
            catch { PingText = "N/A"; }
        }

        private async Task OptimizeAllAsync(object? parameter)
        {
            StatusMessage = "Оптимизация...";
            int applied = 0, errors = 0;

            foreach (var tweak in TweakRepository.GetTweaks())
            {
                if (tweak.Risk == RiskLevel.Recommended && !tweak.IsApplied)
                {
                    var result = await TweakEngine.ApplyAsync(tweak);
                    if (result.Success) { tweak.IsApplied = true; applied++; }
                    else errors++;
                }
            }

            var total = TweakRepository.GetTweaks().Count;
            OptimizationPercent = (double)applied / total * 100;
            StatusMessage = $"Применено: {applied}, ошибок: {errors}";
            ToastService.Show("Toast_Success", "Оптимизация завершена.", errors > 0);
        }

        public void Dispose()
        {
            _timer.Stop();
        }
    }
}