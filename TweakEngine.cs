using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using System.Threading.Tasks;

namespace SmartOptimizer
{
    public class TweakResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    public static class TweakEngine
    {
        private static bool _isBackupCreated = false;

        // Автоматический бэкап реестра перед первыми изменениями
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

        public static TweakResult CheckCurrentState(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                if (tweak.Type == TweakType.Command)
                {
                    if (string.IsNullOrEmpty(tweak.CheckRegistryPath)) return result;
                    using RegistryKey? key = Registry.LocalMachine.OpenSubKey(tweak.CheckRegistryPath);
                    object? val = key?.GetValue(tweak.CheckValueName);
                    result.Success = val != null && val.ToString() == tweak.CheckExpectedValue?.ToString();
                    return result;
                }

                if (tweak.Type == TweakType.Service)
                {
                    using RegistryKey? key = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{tweak.ServiceName}");
                    int startType = Convert.ToInt32(key?.GetValue("Start") ?? 3);
                    result.Success = startType == Convert.ToInt32(tweak.RecommendedValue ?? 0);
                    return result;
                }

                if (tweak.Type == TweakType.NetworkInterfaces)
                {
                    using RegistryKey? interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces");
                    if (interfacesKey == null) return result;
                    foreach (var subKeyName in interfacesKey.GetSubKeyNames())
                    {
                        using RegistryKey? subKey = interfacesKey.OpenSubKey(subKeyName);
                        if (subKey != null && (subKey.GetValue("DhcpIPAddress") != null || subKey.GetValue("IPAddress") != null))
                        {
                            object? val = subKey.GetValue(tweak.ValueName);
                            if (val != null && Convert.ToInt32(val) == Convert.ToInt32(tweak.RecommendedValue))
                            {
                                result.Success = true;
                                return result;
                            }
                        }
                    }
                    return result;
                }

                RegistryKey baseKey = tweak.IsHKCU ? Registry.CurrentUser : Registry.LocalMachine;
                using RegistryKey? rKey = baseKey.OpenSubKey(tweak.RegistryPath);

                if (rKey == null) return result;

                object? currentVal = rKey.GetValue(tweak.ValueName);
                if (currentVal == null) return result;

                if (tweak.Type == TweakType.RegistryBinary && currentVal is byte[] b && tweak.RecommendedValue is byte[] rb)
                {
                    result.Success = b.AsSpan().SequenceEqual(rb);
                    return result;
                }

                result.Success = currentVal.ToString() == tweak.RecommendedValue?.ToString();
            }
            catch (Exception ex) { result.ErrorMessage = ex.Message; }
            return result;
        }

        public static TweakResult Apply(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                EnsureBackup(); // Создаем бэкап перед первым изменением

                if (tweak.Type == TweakType.Command) RunCmd(tweak.CommandApply);
                else if (tweak.Type == TweakType.Service)
                {
                    int val = Convert.ToInt32(tweak.RecommendedValue);
                    string startType = val == 4 ? "disabled" : (val == 2 ? "auto" : "demand");

                    RunCmd($@"sc config {tweak.ServiceName} start= {startType}");
                    if (val == 4) RunCmd($"sc stop {tweak.ServiceName}");
                    else RunCmd($"sc start {tweak.ServiceName}");
                }
                else if (tweak.Type == TweakType.NetworkInterfaces) ApplyNetworkTweak(tweak, true);
                else WriteRegistry(tweak, tweak.RecommendedValue);

                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Ошибка применения: {ex.Message}";
            }
            return result;
        }

        public static TweakResult Revert(Tweak tweak)
        {
            var result = new TweakResult();
            try
            {
                if (tweak.Type == TweakType.Command) RunCmd(tweak.CommandRevert);
                else if (tweak.Type == TweakType.Service)
                {
                    int val = Convert.ToInt32(tweak.DefaultValue);
                    string startType = val == 4 ? "disabled" : (val == 2 ? "auto" : "demand");

                    RunCmd($@"sc config {tweak.ServiceName} start= {startType}");
                    if (val != 4) RunCmd($"sc start {tweak.ServiceName}");
                }
                else if (tweak.Type == TweakType.NetworkInterfaces) ApplyNetworkTweak(tweak, false);
                else WriteRegistry(tweak, tweak.DefaultValue);

                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Ошибка отката: {ex.Message}";
            }
            return result;
        }

        private static void ApplyNetworkTweak(Tweak tweak, bool apply)
        {
            using RegistryKey? interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true);
            if (interfacesKey == null) return;

            foreach (var subKeyName in interfacesKey.GetSubKeyNames())
            {
                using RegistryKey? subKey = interfacesKey.OpenSubKey(subKeyName, true);
                if (subKey != null && (subKey.GetValue("DhcpIPAddress") != null || subKey.GetValue("IPAddress") != null))
                {
                    if (apply)
                    {
                        subKey.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                        subKey.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                    }
                    else
                    {
                        subKey.DeleteValue("TcpAckFrequency", false);
                        subKey.DeleteValue("TCPNoDelay", false);
                    }
                }
            }
        }

        private static void WriteRegistry(Tweak tweak, object? value)
        {
            RegistryKey baseKey = tweak.IsHKCU ? Registry.CurrentUser : Registry.LocalMachine;

            if (value == null && tweak.DeleteKeyOnRevert)
            {
                try { baseKey.DeleteSubKeyTree(tweak.RegistryPath, false); } catch { }
                return;
            }

            using RegistryKey? key = baseKey.CreateSubKey(tweak.RegistryPath, true);
            if (key == null) return;

            if (value == null)
            {
                key.DeleteValue(tweak.ValueName, false);
                return;
            }

            RegistryValueKind kind = tweak.Type switch
            {
                TweakType.RegistryString => RegistryValueKind.String,
                TweakType.RegistryBinary => RegistryValueKind.Binary,
                _ => RegistryValueKind.DWord
            };
            key.SetValue(tweak.ValueName, value, kind);
        }

        // Добавлен таймаут 15 секунд для предотвращения зависаний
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
                    process?.WaitForExit(30000); // Больше времени для точки восстановления

                    result.Success = process?.ExitCode == 0;
                    if (!result.Success) result.ErrorMessage = "Не удалось создать точку. Включена ли защита системы?";
                }
                catch (Exception ex) { result.ErrorMessage = ex.Message; }
                return result;
            });
        }
    }
}