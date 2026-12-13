using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Win32;
using SmartOptimizer.Models;

namespace SmartOptimizer.Services
{
    public class TweakResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    public static class TweakEngine
    {
        private static bool _isBackupCreated = false;

        public static TweakResult CheckCurrentState(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                if (tweak.Type == TweakType.Command || tweak.Type == TweakType.CustomAction)
                {
                    if (tweak.Id == "NAGLE")
                    {
                        result.Success = CheckNagle();
                        return result;
                    }
                    if (tweak.Id == "ULTIMATE_POWER")
                    {
                        result.Success = CheckUltimatePower();
                        return result;
                    }
                    if (tweak.Id == "VBS")
                    {
                        result.Success = CheckVbs();
                        return result;
                    }
                    return result;
                }

                if (tweak.Type == TweakType.Service)
                {
                    using RegistryKey? key = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{tweak.ValueName}");
                    int startType = Convert.ToInt32(key?.GetValue("Start") ?? 3);
                    result.Success = startType == Convert.ToInt32(tweak.EnableValue ?? 0);
                    return result;
                }

                RegistryKey baseKey = tweak.Hive == Microsoft.Win32.RegistryHive.CurrentUser ? Registry.CurrentUser : Registry.LocalMachine;
                using RegistryKey? rKey = baseKey.OpenSubKey(tweak.SubKey);

                if (rKey == null) return result;

                object? currentVal = rKey.GetValue(tweak.ValueName);
                if (currentVal == null) return result;

                if (tweak.ValueKind == RegistryValueKind.Binary && currentVal is byte[] b && tweak.EnableValue is byte[] rb)
                {
                    result.Success = b.AsSpan().SequenceEqual(rb);
                    return result;
                }

                result.Success = currentVal.ToString() == tweak.EnableValue?.ToString();
            }
            catch (Exception ex) { result.ErrorMessage = ex.Message; }
            return result;
        }

        private static string GetRawValue(Tweak tweak)
        {
            try
            {
                if (tweak.Type == TweakType.Service || tweak.Type == TweakType.Command || tweak.Type == TweakType.CustomAction) return "N/A";
                RegistryKey baseKey = tweak.Hive == Microsoft.Win32.RegistryHive.CurrentUser ? Registry.CurrentUser : Registry.LocalMachine;
                using RegistryKey? rKey = baseKey.OpenSubKey(tweak.SubKey);
                return rKey?.GetValue(tweak.ValueName)?.ToString() ?? "Not Set";
            }
            catch { return "Error"; }
        }

        public static async Task<TweakResult> ApplyAsync(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                EnsureBackup();
                string oldValue = GetRawValue(tweak);

                await Task.Run(() =>
                {
                    if (tweak.Type == TweakType.Command) RunCmd(tweak.EnableValue?.ToString() ?? "");
                    else if (tweak.Type == TweakType.Service)
                    {
                        int val = Convert.ToInt32(tweak.EnableValue);
                        string startType = val == 4 ? "disabled" : (val == 2 ? "auto" : "demand");
                        RunCmd($@"sc config {tweak.ValueName} start= {startType}");
                        if (val == 4) RunCmd($"sc stop {tweak.ValueName}");
                        else RunCmd($"sc start {tweak.ValueName}");
                    }
                    else if (tweak.Type == TweakType.CustomAction) ApplyCustomAction(tweak);
                    else WriteRegistry(tweak, tweak.EnableValue);
                });

                string newValue = GetRawValue(tweak);
                TransactionService.Instance.Record(tweak.NameKey, tweak.SubKey, oldValue, newValue, tweak.Id);

                result.Success = true;
                Logger.Log("TweakEngine", $"Applied: {tweak.Id}", LogLevel.Success);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                Logger.Log("TweakEngine", $"Failed to apply {tweak.Id}: {ex.Message}", LogLevel.Error);
            }
            return result;
        }

        public static async Task<TweakResult> RevertAsync(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                string oldValue = GetRawValue(tweak);

                await Task.Run(() =>
                {
                    if (tweak.Type == TweakType.Command) RunCmd(tweak.DisableValue?.ToString() ?? "");
                    else if (tweak.Type == TweakType.Service)
                    {
                        int val = Convert.ToInt32(tweak.DisableValue);
                        string startType = val == 4 ? "disabled" : (val == 2 ? "auto" : "demand");
                        RunCmd($@"sc config {tweak.ValueName} start= {startType}");
                        if (val != 4) RunCmd($"sc start {tweak.ValueName}");
                    }
                    else if (tweak.Type == TweakType.CustomAction) RevertCustomAction(tweak);
                    else WriteRegistry(tweak, tweak.DisableValue);
                });

                string newValue = GetRawValue(tweak);
                TransactionService.Instance.Record(tweak.NameKey, tweak.SubKey, oldValue, newValue, tweak.Id);

                result.Success = true;
                Logger.Log("TweakEngine", $"Reverted: {tweak.Id}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                Logger.Log("TweakEngine", $"Failed to revert {tweak.Id}: {ex.Message}", LogLevel.Error);
            }
            return result;
        }

        private static bool CheckNagle()
        {
            try
            {
                using RegistryKey? interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces");
                if (interfacesKey == null) return false;
                foreach (var subKeyName in interfacesKey.GetSubKeyNames())
                {
                    using RegistryKey? subKey = interfacesKey.OpenSubKey(subKeyName);
                    if (subKey != null && (subKey.GetValue("DhcpIPAddress") != null || subKey.GetValue("IPAddress") != null))
                    {
                        var ack = subKey.GetValue("TcpAckFrequency");
                        var delay = subKey.GetValue("TCPNoDelay");
                        if (ack != null && Convert.ToInt32(ack) == 1 && delay != null && Convert.ToInt32(delay) == 1) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        private static bool CheckUltimatePower()
        {
            try
            {
                var psi = new ProcessStartInfo("powercfg", "/getactivescheme")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true
                };
                using var p = Process.Start(psi);
                if (p != null)
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    return output.Contains("e9a42b02-d5df-448d-aa00-03f14749eb61");
                }
            }
            catch { }
            return false;
        }

        private static bool CheckVbs()
        {
            try
            {
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\DeviceGuard");
                if (key != null)
                {
                    var val = key.GetValue("EnableVirtualizationBasedSecurity");
                    if (val != null) return Convert.ToInt32(val) == 0;
                }
            }
            catch { }
            return false;
        }

        private static void ApplyCustomAction(Tweak tweak)
        {
            if (tweak.Id == "NAGLE")
            {
                using RegistryKey? interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true);
                if (interfacesKey == null) return;
                foreach (var subKeyName in interfacesKey.GetSubKeyNames())
                {
                    using RegistryKey? subKey = interfacesKey.OpenSubKey(subKeyName, true);
                    if (subKey != null && (subKey.GetValue("DhcpIPAddress") != null || subKey.GetValue("IPAddress") != null))
                    {
                        subKey.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                        subKey.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                    }
                }
            }
        }

        private static void RevertCustomAction(Tweak tweak)
        {
            if (tweak.Id == "NAGLE")
            {
                using RegistryKey? interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true);
                if (interfacesKey == null) return;
                foreach (var subKeyName in interfacesKey.GetSubKeyNames())
                {
                    using RegistryKey? subKey = interfacesKey.OpenSubKey(subKeyName, true);
                    if (subKey != null)
                    {
                        subKey.DeleteValue("TcpAckFrequency", false);
                        subKey.DeleteValue("TCPNoDelay", false);
                    }
                }
            }
        }

        private static void WriteRegistry(Tweak tweak, object? value)
        {
            RegistryKey baseKey = tweak.Hive == Microsoft.Win32.RegistryHive.CurrentUser ? Registry.CurrentUser : Registry.LocalMachine;

            if (value == null && tweak.Id == "CONTEXT_MENU")
            {
                try { baseKey.DeleteSubKeyTree(tweak.SubKey, false); } catch { }
                return;
            }

            using RegistryKey? key = baseKey.CreateSubKey(tweak.SubKey, true);
            if (key == null) return;

            if (value == null)
            {
                key.DeleteValue(tweak.ValueName, false);
                return;
            }

            key.SetValue(tweak.ValueName, value, tweak.ValueKind);
        }

        public static void RunCmd(string cmd)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd)
                { CreateNoWindow = true, UseShellExecute = false };

                using var process = Process.Start(psi);
                process?.WaitForExit(15000);
            }
            catch { }
        }

        public static async Task<TweakResult> CreateRestorePointAsync()
        {
            return await Task.Run(() =>
            {
                var result = new TweakResult();
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("powershell", "-Command \"Checkpoint-Computer -Description 'SmartOptimizer Backup' -RestorePointType 'MODIFY_SETTINGS'\"")
                    { CreateNoWindow = true, UseShellExecute = false };

                    using var process = Process.Start(psi);
                    process?.WaitForExit(30000);

                    result.Success = process?.ExitCode == 0;
                    if (!result.Success) result.ErrorMessage = "Не удалось создать точку восстановления.";
                }
                catch (Exception ex) { result.ErrorMessage = ex.Message; }
                return result;
            });
        }

        private static void EnsureBackup()
        {
            if (_isBackupCreated) return;
            try
            {
                string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);

                string hkcuPath = Path.Combine(backupDir, "HKCU_Backup.reg");
                string hklmPath = Path.Combine(backupDir, "HKLM_Services_Backup.reg");

                if (!File.Exists(hkcuPath)) RunCmd($@"reg export HKCU ""{hkcuPath}"" /y");
                if (!File.Exists(hklmPath)) RunCmd($@"reg export HKLM\SYSTEM\CurrentControlSet\Services ""{hklmPath}"" /y");

                _isBackupCreated = true;
            }
            catch { }
        }
    }
}