using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace SmartOptimizer.Services
{
    public class NetworkProcessInfo
    {
        public string ProcessName { get; set; } = "";
        public int Pid { get; set; }
        public string ExecutablePath { get; set; } = "";
        public int ConnectionCount { get; set; }
    }

    public static class NetworkInspectorService
    {
        public static List<NetworkProcessInfo> GetActiveConnections()
        {
            var connections = WinApiNative.GetTcpConnections();
            var grouped = connections.GroupBy(c => c.ProcessName).Select(g => new NetworkProcessInfo
            {
                ProcessName = g.Key,
                Pid = (int)g.First().Pid,
                ConnectionCount = g.Count(),
                ExecutablePath = GetProcessPath((int)g.First().Pid)
            }).Where(x => !string.IsNullOrEmpty(x.ExecutablePath)).ToList();

            return grouped;
        }

        private static string GetProcessPath(int pid)
        {
            try
            {
                return Process.GetProcessById(pid).MainModule?.FileName ?? "";
            }
            catch { return ""; }
        }

        public static void BlockProcess(string processName, string exePath)
        {
            string ruleName = $"SmartOptimizer_Block_{processName}";
            TweakEngine.RunCmd($"netsh advfirewall firewall add rule name=\"{ruleName}\" dir=out action=block program=\"{exePath}\" enable=yes");
        }

        public static void UnblockProcess(string processName)
        {
            string ruleName = $"SmartOptimizer_Block_{processName}";
            TweakEngine.RunCmd($"netsh advfirewall firewall delete rule name=\"{ruleName}\"");
        }
    }
}