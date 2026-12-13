using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SmartOptimizer.Services
{
    public class GameProfile
    {
        public string Name { get; set; } = "";
        public string Path { get; set; } = "";
    }

    public class GameModeService : IDisposable
    {
        private readonly string _profilesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "game_profiles.json");
        private readonly List<GameProfile> _profiles;
        private CancellationTokenSource? _cts;
        private bool _isRunning;
        private bool _isBoostActive;
        private string _activeGameName = "";

        public event Action<bool, string>? StateChanged;

        public bool AutoDetectEnabled { get; set; } = true;
        public bool SuspendBackgroundApps { get; set; } = true;
        public bool HighTimerResolution { get; set; } = true;
        public bool CleanStandbyRam { get; set; } = true;

        public GameModeService()
        {
            _profiles = new List<GameProfile>();
            LoadProfiles();
        }

        public void LoadProfiles()
        {
            _profiles.Clear();
            if (File.Exists(_profilesPath))
            {
                try
                {
                    var json = File.ReadAllText(_profilesPath);
                    var list = JsonSerializer.Deserialize<List<GameProfile>>(json);
                    if (list != null) _profiles.AddRange(list);
                }
                catch { }
            }
        }

        public void SaveProfiles()
        {
            File.WriteAllText(_profilesPath, JsonSerializer.Serialize(_profiles, new JsonSerializerOptions { WriteIndented = true }));
        }

        public void AddProfile(GameProfile profile)
        {
            if (_profiles.All(p => p.Path != profile.Path))
            {
                _profiles.Add(profile);
                SaveProfiles();
            }
        }

        public void RemoveProfile(string path)
        {
            _profiles.RemoveAll(p => p.Path == path);
            SaveProfiles();
        }

        public List<GameProfile> GetProfiles() => _profiles.ToList();

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            _cts = new CancellationTokenSource();
            Task.Run(() => MonitoringLoop(_cts.Token));
        }

        public void Stop()
        {
            _isRunning = false;
            _cts?.Cancel();
            if (_isBoostActive) DeactivateBoost();
        }

        private async Task MonitoringLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (AutoDetectEnabled)
                    {
                        if (WinApiNative.IsFullscreenGame())
                        {
                            if (!_isBoostActive)
                            {
                                uint pid = GetForegroundPid();
                                string name = Process.GetProcessById((int)pid).ProcessName;
                                ActivateBoost(name + ".exe", pid);
                            }
                        }
                        else if (_isBoostActive)
                        {
                            DeactivateBoost();
                        }
                    }
                    await Task.Delay(2000, token);
                }
                catch { await Task.Delay(2000, token); }
            }
        }

        private uint GetForegroundPid()
        {
            IntPtr hWnd = WinApiNative.GetForegroundWindow();
            WinApiNative.GetWindowThreadProcessId(hWnd, out uint pid);
            return pid;
        }

        private void ActivateBoost(string gameName, uint pid)
        {
            _isBoostActive = true;
            _activeGameName = gameName;

            if (HighTimerResolution) WinApiNative.NtSetTimerResolution(5000, true, out _);
            if (CleanStandbyRam) WinApiNative.ClearStandbyMemory();

            TweakEngine.RunCmd("powercfg /setactive e9a42b02-d5df-448d-aa00-03f14749eb61");

            try
            {
                var process = Process.GetProcessById((int)pid);
                process.PriorityClass = ProcessPriorityClass.High;
                int ioPriority = 3;
                WinApiNative.NtSetInformationProcess(process.Handle, 33, ref ioPriority, sizeof(int));

                if (SuspendBackgroundApps)
                {
                    string[] background = { "chrome", "msedge", "opera", "yandex", "EpicGamesLauncher", "Battle.net" };
                    foreach (var proc in Process.GetProcesses())
                    {
                        try
                        {
                            if (background.Contains(proc.ProcessName) && !proc.HasExited)
                            {
                                WinApiNative.NtSuspendProcess(proc.Handle);
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }

            StateChanged?.Invoke(true, _activeGameName);
        }

        private void DeactivateBoost()
        {
            _isBoostActive = false;
            _activeGameName = "";

            if (HighTimerResolution) WinApiNative.NtSetTimerResolution(5000, false, out _);
            TweakEngine.RunCmd("powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e");

            if (SuspendBackgroundApps)
            {
                string[] background = { "chrome", "msedge", "opera", "yandex", "EpicGamesLauncher", "Battle.net" };
                foreach (var proc in Process.GetProcesses())
                {
                    try
                    {
                        if (background.Contains(proc.ProcessName) && !proc.HasExited)
                        {
                            WinApiNative.NtResumeProcess(proc.Handle);
                        }
                    }
                    catch { }
                }
            }

            StateChanged?.Invoke(false, "");
        }

        public void Dispose()
        {
            Stop();
            _cts?.Dispose();
        }
    }
}