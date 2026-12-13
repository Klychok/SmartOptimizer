using System.Collections.Generic;
using Microsoft.Win32;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
{
    public static class StartupManager
    {
        public static List<StartupItem> GetStartupItems()
        {
            var list = new List<StartupItem>();
            ReadRunKey(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "HKCU", true, list);
            ReadRunKey(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "HKLM", false, list);
            return list;
        }

        private static void ReadRunKey(RegistryKey root, string path, string source, bool isHKCU, List<StartupItem> list)
        {
            using var key = root.OpenSubKey(path);
            if (key == null) return;
            using var approvedKey = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run");

            foreach (var name in key.GetValueNames())
            {
                var raw = key.GetValue(name)?.ToString() ?? "";
                int nullIdx = raw.IndexOf('\0');
                if (nullIdx >= 0) raw = raw[..nullIdx];
                raw = raw.Trim();

                var item = new StartupItem { Name = name, Path = raw, Source = source, IsHKCU = isHKCU, IsEnabled = true };

                if (approvedKey != null)
                {
                    var approved = approvedKey.GetValue(name) as byte[];
                    if (approved != null && approved.Length > 0)
                    {
                        item.IsEnabled = approved[0] == 2 || approved[0] == 6;
                    }
                }
                list.Add(item);
            }
        }

        public static void ToggleStartup(StartupItem item)
        {
            var root = item.IsHKCU ? Registry.CurrentUser : Registry.LocalMachine;
            using var key = root.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", true);
            if (key != null)
            {
                var val = new byte[12];
                val[0] = item.IsEnabled ? (byte)2 : (byte)3;
                key.SetValue(item.Name, val, RegistryValueKind.Binary);
            }
        }

        public static void RemoveStartup(StartupItem item)
        {
            var root = item.IsHKCU ? Registry.CurrentUser : Registry.LocalMachine;
            using var runKey = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
            runKey?.DeleteValue(item.Name, false);
            using var approvedKey = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", true);
            approvedKey?.DeleteValue(item.Name, false);
        }
    }
}