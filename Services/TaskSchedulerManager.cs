using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
{
    public static class TaskSchedulerManager
    {
        public static async Task<List<ScheduledTaskItem>> GetTasksAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<ScheduledTaskItem>();
                try
                {
                    var psi = new ProcessStartInfo("schtasks.exe", "/query /fo CSV /v /nh")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        StandardOutputEncoding = Encoding.GetEncoding(866)
                    };

                    using var process = Process.Start(psi);
                    if (process != null)
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit();

                        var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var line in lines)
                        {
                            var parts = ParseCsvLine(line);
                            if (parts.Count < 9) continue;

                            string taskName = parts[1].Trim();
                            string taskPath = parts[0].Trim();
                            string status = parts[2].Trim();

                            if (string.IsNullOrEmpty(taskName) || taskName == "TaskName") continue;

                            if (IsWhitelisted(taskPath, taskName))
                            {
                                list.Add(new ScheduledTaskItem
                                {
                                    TaskName = taskName,
                                    TaskPath = taskPath,
                                    Status = status,
                                    IsEnabled = status != "Disabled",
                                    PublisherCategory = GetPublisher(taskName)
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log("TaskScheduler", "Scan failed: " + ex.Message, LogLevel.Error);
                }
                return list;
            });
        }

        private static List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();
            foreach (char c in line)
            {
                if (c == '"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else current.Append(c);
            }
            result.Add(current.ToString());
            return result;
        }

        private static bool IsWhitelisted(string path, string name)
        {
            if (path.StartsWith(@"\Microsoft\Windows\", StringComparison.OrdinalIgnoreCase))
            {
                string[] allowed = { "Customer Experience Improvement Program", "Application Experience", "Autochk", "DiskDiagnostic", "Feedback" };
                if (!allowed.Any(a => path.Contains(a, StringComparison.OrdinalIgnoreCase))) return false;
            }

            string[] publishers = { "Google", "Yandex", "MicrosoftEdge", "Adobe", "Steam", "Discord", "OneDrive", "Opera", "Brave", "Nvidia" };
            return publishers.Any(p => name.Contains(p, StringComparison.OrdinalIgnoreCase) || path.Contains(p, StringComparison.OrdinalIgnoreCase));
        }

        private static string GetPublisher(string name)
        {
            if (name.Contains("Google", StringComparison.OrdinalIgnoreCase)) return "Google";
            if (name.Contains("Yandex", StringComparison.OrdinalIgnoreCase)) return "Yandex";
            if (name.Contains("Edge", StringComparison.OrdinalIgnoreCase)) return "Microsoft";
            if (name.Contains("Adobe", StringComparison.OrdinalIgnoreCase)) return "Adobe";
            if (name.Contains("Steam", StringComparison.OrdinalIgnoreCase)) return "Steam";
            if (name.Contains("Discord", StringComparison.OrdinalIgnoreCase)) return "Discord";
            if (name.Contains("OneDrive", StringComparison.OrdinalIgnoreCase)) return "Microsoft";
            if (name.Contains("Opera", StringComparison.OrdinalIgnoreCase)) return "Opera";
            if (name.Contains("Brave", StringComparison.OrdinalIgnoreCase)) return "Brave";
            if (name.Contains("Nvidia", StringComparison.OrdinalIgnoreCase)) return "Nvidia";
            return "System";
        }

        public static async Task SetTaskStateAsync(string taskPath, bool enable)
        {
            await Task.Run(() =>
            {
                try
                {
                    string args = $"/change /tn \"{taskPath}\" {(enable ? "/enable" : "/disable")}";
                    var psi = new ProcessStartInfo("schtasks.exe", args)
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    using var process = Process.Start(psi);
                    process?.WaitForExit();

                    Logger.Log("TaskScheduler", $"Task {taskPath} set to {enable}", LogLevel.Info);
                }
                catch (Exception ex)
                {
                    Logger.Log("TaskScheduler", "Failed to change task state: " + ex.Message, LogLevel.Error);
                }
            });
        }
    }
}