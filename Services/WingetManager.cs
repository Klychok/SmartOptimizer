using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
{
    public static class WingetManager
    {
        public static List<AppInstallerItem> GetApps()
        {
            return new List<AppInstallerItem>
            {
                new AppInstallerItem { NameKey = "Winget_Chrome_Name", DescriptionKey = "Winget_Chrome_Desc", WingetId = "Google.Chrome", CategoryKey = "Cat_Browsers" },
                new AppInstallerItem { NameKey = "Winget_Firefox_Name", DescriptionKey = "Winget_Firefox_Desc", WingetId = "Mozilla.Firefox", CategoryKey = "Cat_Browsers" },
                new AppInstallerItem { NameKey = "Winget_7zip_Name", DescriptionKey = "Winget_7zip_Desc", WingetId = "7zip.7zip", CategoryKey = "Cat_Utils" },
                new AppInstallerItem { NameKey = "Winget_Everything_Name", DescriptionKey = "Winget_Everything_Desc", WingetId = "voidtools.Everything", CategoryKey = "Cat_Utils" },
                new AppInstallerItem { NameKey = "Winget_Notepad_Name", DescriptionKey = "Winget_Notepad_Desc", WingetId = "Notepad++.Notepad++", CategoryKey = "Cat_Utils" },
                new AppInstallerItem { NameKey = "Winget_VLC_Name", DescriptionKey = "Winget_VLC_Desc", WingetId = "VideoLAN.VLC", CategoryKey = "Cat_Media" },
                new AppInstallerItem { NameKey = "Winget_ShareX_Name", DescriptionKey = "Winget_ShareX_Desc", WingetId = "ShareX.ShareX", CategoryKey = "Cat_Media" },
                new AppInstallerItem { NameKey = "Winget_Discord_Name", DescriptionKey = "Winget_Discord_Desc", WingetId = "Discord.Discord", CategoryKey = "Cat_Games" },
                new AppInstallerItem { NameKey = "Winget_Steam_Name", DescriptionKey = "Winget_Steam_Desc", WingetId = "Valve.Steam", CategoryKey = "Cat_Games" },
                new AppInstallerItem { NameKey = "Winget_Telegram_Name", DescriptionKey = "Winget_Telegram_Desc", WingetId = "Telegram.TelegramDesktop", CategoryKey = "Cat_Communication" },
                new AppInstallerItem { NameKey = "Winget_DirectX_Name", DescriptionKey = "Winget_DirectX_Desc", WingetId = "Microsoft.DirectX", CategoryKey = "Cat_Libs" },
                new AppInstallerItem { NameKey = "Winget_VCRedist_Name", DescriptionKey = "Winget_VCRedist_Desc", WingetId = "Microsoft.VCRedist.2015+.x64", CategoryKey = "Cat_Libs" }
            };
        }

        public static async Task<bool> InstallAppAsync(string wingetId, Action<string> progressCallback)
        {
            return await Task.Run(async () =>
            {
                try
                {
                    progressCallback?.Invoke($"Installing {wingetId}...");
                    ProcessStartInfo psi = new ProcessStartInfo("winget", $"install --id {wingetId} -e --silent --accept-package-agreements --accept-source-agreements")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardOutput = true
                    };

                    using var process = Process.Start(psi);
                    if (process != null)
                    {
                        process.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) progressCallback?.Invoke(e.Data); };
                        process.BeginOutputReadLine();
                        await process.WaitForExitAsync();
                        return process.ExitCode == 0;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    Logger.Log("Winget", $"Install failed: {ex.Message}", LogLevel.Error);
                    return false;
                }
            });
        }
    }
}