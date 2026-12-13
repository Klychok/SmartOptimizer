using System;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace SmartOptimizer.Services
{
    public static class HardwareInfo
    {
        public static string GetSummary()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                using (var cpuKey = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (cpuKey != null)
                    {
                        var cpuName = cpuKey.GetValue("ProcessorNameString")?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(cpuName)) sb.AppendLine($"CPU: {cpuName}");
                    }
                }

                using (var gpuKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000"))
                {
                    if (gpuKey != null)
                    {
                        var gpuName = gpuKey.GetValue("DriverDesc")?.ToString();
                        if (!string.IsNullOrEmpty(gpuName)) sb.AppendLine($"GPU: {gpuName}");
                    }
                }

                ulong totalMemory = (ulong)GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
                sb.AppendLine($"RAM: {Math.Round((double)totalMemory / (1024 * 1024 * 1024), 1)} GB");
                sb.AppendLine($"OS: {Environment.OSVersion}");

                var drive = new DriveInfo("C");
                if (drive.IsReady)
                {
                    sb.AppendLine($"Disk C: {Math.Round((double)drive.AvailableFreeSpace / (1024 * 1024 * 1024), 1)} GB free");
                }
            }
            catch { }
            return sb.ToString().Trim();
        }
    }
}