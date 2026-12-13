using System;
using System.IO;

namespace SmartOptimizer.Services
{
    public static class HostsManager
    {
        private static readonly string HostsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"drivers\etc\hosts");
        private static readonly string BackupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
        private static readonly string BackupPath = Path.Combine(BackupDir, "hosts.bak");

        public static string ReadHosts()
        {
            try
            {
                if (!File.Exists(HostsPath)) return "";
                return File.ReadAllText(HostsPath, System.Text.Encoding.UTF8);
            }
            catch { return ""; }
        }

        public static bool SaveHosts(string content)
        {
            try
            {
                if (!Directory.Exists(BackupDir)) Directory.CreateDirectory(BackupDir);
                if (!File.Exists(BackupPath) && File.Exists(HostsPath))
                {
                    File.Copy(HostsPath, BackupPath, true);
                }

                if (File.Exists(HostsPath))
                {
                    var attributes = File.GetAttributes(HostsPath);
                    if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        File.SetAttributes(HostsPath, attributes & ~FileAttributes.ReadOnly);
                    }
                }

                string oldContent = ReadHosts();
                File.WriteAllText(HostsPath, content, System.Text.Encoding.UTF8);
                TransactionService.Instance.Record("Hosts_Saved", HostsPath, oldContent, content, "HOSTS");
                return true;
            }
            catch { return false; }
        }

        public static void RestoreDefault()
        {
            string defaultContent = "# Copyright (c) 1993-2009 Microsoft Corp.\n#\n# This is a sample HOSTS file used by Microsoft TCP/IP for Windows.\n#\n# This file contains the mappings of IP addresses to host names. Each\n# entry should be kept on an individual line. The IP address should\n# be placed in the first column followed by the corresponding host name.\n# The IP address and the host name should be separated by at least one\n# space.\n#\n# Additionally, comments (such as these) may be inserted on individual\n# lines or following the machine name denoted by a '#' symbol.\n#\n# For example:\n#\n#      102.54.94.97     rhino.acme.com          # source server\n#       38.25.63.10     x.acme.com              # x client host\n\n# localhost name resolution is handled within DNS itself.\n#\t127.0.0.1       localhost\n#\t::1             localhost\n";
            SaveHosts(defaultContent);
        }
    }
}