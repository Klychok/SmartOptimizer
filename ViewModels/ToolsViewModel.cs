using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class ToolsViewModel : ObservableObject
    {
        private string _statusText = "";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand OpenHostsEditorCommand { get; }
        public ICommand CheckPingCommand { get; }
        public ICommand CleanTempCommand { get; }
        public ICommand ClearIconCacheCommand { get; }
        public ICommand RestartExplorerCommand { get; }
        public ICommand ClearUpdateCacheCommand { get; }
        public ICommand SfcScanCommand { get; }
        public ICommand ChangeDnsCommand { get; }
        public ICommand OpenLogsFolderCommand { get; }

        public event Action? HostsEditorRequested;

        public ToolsViewModel()
        {
            OpenHostsEditorCommand = new RelayCommand(_ => HostsEditorRequested?.Invoke());
            CheckPingCommand = new AsyncRelayCommand(CheckPingAsync);
            CleanTempCommand = new AsyncRelayCommand(CleanTempAsync);
            ClearIconCacheCommand = new RelayCommand(_ => { TweakEngine.RunCmd("ie4uinit.exe -show"); StatusText = "Icon cache cleared."; });
            RestartExplorerCommand = new RelayCommand(_ => { TweakEngine.RunCmd("taskkill /f /im explorer.exe"); try { Process.Start("explorer.exe"); } catch { } StatusText = "Explorer restarted."; });
            ClearUpdateCacheCommand = new AsyncRelayCommand(ClearUpdateCacheAsync);
            SfcScanCommand = new RelayCommand(_ => { try { Process.Start(new ProcessStartInfo("cmd.exe", "/k sfc /scannow") { UseShellExecute = true }); } catch { } });
            ChangeDnsCommand = new AsyncRelayCommand(ChangeDnsAsync);
            OpenLogsFolderCommand = new RelayCommand(_ =>
            {
                try
                {
                    string logsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                    if (!Directory.Exists(logsPath)) Directory.CreateDirectory(logsPath);
                    Process.Start(new ProcessStartInfo("explorer.exe", logsPath) { UseShellExecute = true });
                }
                catch { }
            });
        }

        private async Task CheckPingAsync(object? parameter)
        {
            try
            {
                using var ping = new Ping();
                long total = 0; int count = 0;
                foreach (var target in new[] { "1.1.1.1", "8.8.8.8" })
                    for (int i = 0; i < 3; i++)
                    {
                        var reply = await ping.SendPingAsync(target, 2000);
                        if (reply.Status == IPStatus.Success) { total += reply.RoundtripTime; count++; }
                    }
                StatusText = count > 0 ? $"Average ping: {total / count} ms." : "Servers unreachable.";
                ToastService.Show("Toast_Success", StatusText);
            }
            catch (Exception ex) { ToastService.Show("Toast_Error", ex.Message, true); }
        }

        private async Task CleanTempAsync(object? parameter)
        {
            StatusText = "Cleaning...";
            long freed = await Task.Run(() => DeleteFolder(Path.GetTempPath()) + DeleteFolder(@"C:\Windows\Temp"));
            StatusText = $"Freed: {freed / (1024.0 * 1024.0):F1} MB";
            ToastService.Show("Toast_Success", StatusText);
        }

        private async Task ClearUpdateCacheAsync(object? parameter)
        {
            StatusText = "Cleaning...";
            long freed = await Task.Run(() =>
            {
                TweakEngine.RunCmd("net stop wuauserv");
                long size = DeleteFolder(@"C:\Windows\SoftwareDistribution\Download");
                TweakEngine.RunCmd("net start wuauserv");
                return size;
            });
            StatusText = $"Freed: {freed / (1024.0 * 1024.0):F1} MB";
            ToastService.Show("Toast_Success", StatusText);
        }

        private async Task ChangeDnsAsync(object? parameter)
        {
            if (parameter is not string dnsType) return;
            try
            {
                var activeAdapter = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                          ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                          ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel);

                if (activeAdapter == null) { ToastService.Show("Toast_Error", "Adapter not found.", true); return; }

                string adapterName = activeAdapter.Name;
                if (dnsType == "Auto")
                {
                    TweakEngine.RunCmd($@"netsh interface ipv4 set dns name=""{adapterName}"" source=dhcp");
                }
                else
                {
                    string primary = "", secondary = "";
                    if (dnsType == "Cloudflare") { primary = "1.1.1.1"; secondary = "1.0.0.1"; }
                    else if (dnsType == "Google") { primary = "8.8.8.8"; secondary = "8.8.4.4"; }
                    else if (dnsType == "AdGuard") { primary = "94.140.14.14"; secondary = "94.140.15.15"; }

                    TweakEngine.RunCmd($@"netsh interface ipv4 set dns name=""{adapterName}"" static {primary} primary");
                    TweakEngine.RunCmd($@"netsh interface ipv4 add dns name=""{adapterName}"" {secondary} index=2");
                }
                TweakEngine.RunCmd("ipconfig /flushdns");
                StatusText = $"DNS set to {dnsType}.";
                ToastService.Show("Toast_Success", StatusText);
            }
            catch (Exception ex) { ToastService.Show("Toast_Error", ex.Message, true); }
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
    }
}