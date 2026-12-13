using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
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
                new UwpAppItem { NameKey = "Uwp_News_Name", DescriptionKey = "Uwp_News_Desc", PackageName = "Microsoft.BingNews", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Weather_Name", DescriptionKey = "Uwp_Weather_Desc", PackageName = "Microsoft.BingWeather", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Cortana_Name", DescriptionKey = "Uwp_Cortana_Desc", PackageName = "Microsoft.549981C3F5F10", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Teams_Name", DescriptionKey = "Uwp_Teams_Desc", PackageName = "MicrosoftTeams", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Clipchamp_Name", DescriptionKey = "Uwp_Clipchamp_Desc", PackageName = "Clipchamp.Clipchamp", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Todo_Name", DescriptionKey = "Uwp_Todo_Desc", PackageName = "Microsoft.Todos", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Sticky_Name", DescriptionKey = "Uwp_Sticky_Desc", PackageName = "Microsoft.MicrosoftStickyNotes", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Tips_Name", DescriptionKey = "Uwp_Tips_Desc", PackageName = "Microsoft.Getstarted", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Help_Name", DescriptionKey = "Uwp_Help_Desc", PackageName = "Microsoft.GetHelp", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Maps_Name", DescriptionKey = "Uwp_Maps_Desc", PackageName = "Microsoft.WindowsMaps", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Mail_Name", DescriptionKey = "Uwp_Mail_Desc", PackageName = "microsoft.windowscommunicationsapps", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Outlook_Name", DescriptionKey = "Uwp_Outlook_Desc", PackageName = "Microsoft.OutlookForWindows", IsSafeToRemove = true },
                new UwpAppItem { NameKey = "Uwp_Xbox_Name", DescriptionKey = "Uwp_Xbox_Desc", PackageName = "Microsoft.GamingApp", IsSafeToRemove = false, WarningKey = "Uwp_Xbox_Warning" },
                new UwpAppItem { NameKey = "Uwp_XboxBar_Name", DescriptionKey = "Uwp_XboxBar_Desc", PackageName = "Microsoft.XboxGamingOverlay", IsSafeToRemove = false, WarningKey = "Uwp_Xbox_Warning" },
                new UwpAppItem { NameKey = "Uwp_OneDrive_Name", DescriptionKey = "Uwp_OneDrive_Desc", PackageName = "Microsoft.OneDriveSync", IsSafeToRemove = true }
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
                        Logger.Log("UWP", $"Removed: {app.NameKey}", LogLevel.Success);
                    }
                    catch (Exception ex) { Logger.Log("UWP", $"Failed to remove {app.NameKey}: {ex.Message}", LogLevel.Error); }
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