using System;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartOptimizer.Services
{
    public static class UpdateService
    {
        public static async Task<(bool HasUpdate, string LatestVersion, string Changelog)> CheckForUpdatesAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("SmartOptimizer");
                var json = await client.GetStringAsync("https://api.github.com/repos/Klychok/SmartOptimizer/releases/latest");

                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("tag_name", out var tagElement))
                {
                    string latestTag = tagElement.GetString() ?? "";
                    string currentVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "5.0.0";

                    string cleanTag = latestTag.TrimStart('v', 'V');

                    if (Version.TryParse(cleanTag, out var remoteVersion) &&
                        Version.TryParse(currentVersion, out var localVersion))
                    {
                        if (remoteVersion > localVersion)
                        {
                            string changelog = doc.RootElement.TryGetProperty("body", out var body) ? body.GetString() ?? "" : "";
                            return (true, latestTag, changelog);
                        }
                    }
                }
            }
            catch { }

            return (false, "", "");
        }

        public static void OpenDownloadPage()
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://github.com/Klychok/SmartOptimizer/releases")
                {
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }
}