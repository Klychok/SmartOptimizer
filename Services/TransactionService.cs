using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SmartOptimizer.Services
{
    public class TransactionRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string ActionNameKey { get; set; } = "";
        public string TargetPath { get; set; } = "";
        public string OldValue { get; set; } = "";
        public string NewValue { get; set; } = "";
        public string TweakId { get; set; } = "";
    }

    public class TransactionService
    {
        private static readonly object _lock = new object();
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups", "transactions.json");
        public static TransactionService Instance { get; } = new TransactionService();

        private TransactionService()
        {
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
        }

        public void Record(string actionNameKey, string targetPath, string oldValue, string newValue, string tweakId = "")
        {
            lock (_lock)
            {
                var list = GetAll();
                list.Add(new TransactionRecord
                {
                    ActionNameKey = actionNameKey,
                    TargetPath = targetPath,
                    OldValue = oldValue,
                    NewValue = newValue,
                    TweakId = tweakId
                });
                File.WriteAllText(_filePath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
        }

        public List<TransactionRecord> GetAll()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath)) return new List<TransactionRecord>();
                try
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<TransactionRecord>>(json) ?? new List<TransactionRecord>();
                }
                catch { return new List<TransactionRecord>(); }
            }
        }

        public void Remove(string id)
        {
            lock (_lock)
            {
                var list = GetAll();
                list.RemoveAll(x => x.Id == id);
                File.WriteAllText(_filePath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
        }
    }
}