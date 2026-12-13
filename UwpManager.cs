using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SmartOptimizer
{
    public static class UwpManager
    {
        public static async Task<List<UwpAppItem>> GetUwpAppsAsync()
        {
            var apps = GetHardcodedApps();
            var installedPackages = await GetInstalledPackagesAsync();

            foreach (var app in apps)
            {
                app.IsInstalled = installedPackages.Any(p => p.Contains(app.PackageName, StringComparison.OrdinalIgnoreCase));
                app.IsSelected = false;
            }

            return apps;
        }

        private static List<UwpAppItem> GetHardcodedApps()
        {
            return new List<UwpAppItem>
            {
                new UwpAppItem { DisplayName = "Новости", PackageName = "Microsoft.BingNews", Description = "Лента новостей от Microsoft.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Погода", PackageName = "Microsoft.BingWeather", Description = "Прогноз погоды.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Cortana", PackageName = "Microsoft.549981C3F5F10", Description = "Голосовой помощник.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Microsoft Teams (личный)", PackageName = "MicrosoftTeams", Description = "Мессенджер Teams.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Clipchamp", PackageName = "Clipchamp.Clipchamp", Description = "Видеоредактор.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "To Do", PackageName = "Microsoft.Todos", Description = "Список задач.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Записки", PackageName = "Microsoft.MicrosoftStickyNotes", Description = "Стикеры для заметок.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Советы", PackageName = "Microsoft.Getstarted", Description = "Приложение с советами по Windows.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Получить помощь", PackageName = "Microsoft.GetHelp", Description = "Служба поддержки.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Карты", PackageName = "Microsoft.WindowsMaps", Description = "Карты и навигация.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Почта и Календарь", PackageName = "microsoft.windowscommunicationsapps", Description = "Старый клиент почты.", IsSafeToRemove = true },
                new UwpAppItem { DisplayName = "Outlook (новый)", PackageName = "Microsoft.OutlookForWindows", Description = "Новый клиент Outlook.", IsSafeToRemove = true },

                new UwpAppItem { DisplayName = "Приложение Xbox", PackageName = "Microsoft.GamingApp", Description = "Лаунчер для игр Xbox Game Pass.", IsSafeToRemove = false, WarningText = "⚠️ Не удалять, если играете в игры из Xbox / Game Pass" },
                new UwpAppItem { DisplayName = "Xbox Game Bar", PackageName = "Microsoft.XboxGamingOverlay", Description = "Оверлей для записи экрана.", IsSafeToRemove = false, WarningText = "⚠️ Не удалять, если играете в игры из Xbox / Game Pass" },

                new UwpAppItem { DisplayName = "OneDrive", PackageName = "Microsoft.OneDriveSync", Description = "Облачное хранилище.", IsSafeToRemove = true }
            };
        }

        private static async Task<List<string>> GetInstalledPackagesAsync()
        {
            return await Task.Run(() =>
            {
                var result = new List<string>();
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("powershell", "-NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage | Select-Object -ExpandProperty Name\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardOutput = true
                    };

                    using var process = Process.Start(psi);
                    if (process != null)
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit(15000);
                        if (!process.HasExited) process.Kill();

                        foreach (var line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            result.Add(line.Trim());
                        }
                    }
                }
                catch { }
                return result;
            });
        }

        public static async Task RemovePackagesAsync(List<UwpAppItem> appsToRemove)
        {
            await Task.Run(() =>
            {
                foreach (var app in appsToRemove)
                {
                    if (!app.IsInstalled) continue;

                    try
                    {
                        string cmd1 = $"-NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage *{app.PackageName}* | Remove-AppxPackage\"";
                        RunPowerShell(cmd1);

                        string cmd2 = $"-NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxProvisionedPackage -Online | Where-Object {{$_.DisplayName -like '*{app.PackageName}*'}} | Remove-AppxProvisionedPackage -Online\"";
                        RunPowerShell(cmd2);

                        if (app.PackageName == "Microsoft.OneDriveSync")
                        {
                            string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                            string setup1 = Path.Combine(windowsDir, "System32", "OneDriveSetup.exe");
                            string setup2 = Path.Combine(windowsDir, "SysWOW64", "OneDriveSetup.exe");

                            string oneDriveSetup = File.Exists(setup1) ? setup1 : (File.Exists(setup2) ? setup2 : "");

                            if (!string.IsNullOrEmpty(oneDriveSetup))
                            {
                                Process.Start(new ProcessStartInfo(oneDriveSetup, "/uninstall") { CreateNoWindow = true })?.WaitForExit(10000);
                            }
                        }
                    }
                    catch { }
                }
            });
        }

        private static void RunPowerShell(string args)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("powershell", args)
                { CreateNoWindow = true, UseShellExecute = false };
                using var p = Process.Start(psi);
                p?.WaitForExit(15000);
            }
            catch { }
        }
    }
}