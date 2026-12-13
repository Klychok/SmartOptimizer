using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class HistoryViewModel : ObservableObject
    {
        public ObservableCollection<TransactionRecord> Records { get; } = new();

        public ICommand RefreshCommand { get; }
        public ICommand RevertCommand { get; }

        public HistoryViewModel()
        {
            RefreshCommand = new RelayCommand(_ => LoadRecords());
            RevertCommand = new AsyncRelayCommand(RevertAsync);
            LoadRecords();
        }

        private void LoadRecords()
        {
            Records.Clear();
            var list = TransactionService.Instance.GetAll().OrderByDescending(x => x.Timestamp);
            foreach (var record in list) Records.Add(record);
        }

        private async Task RevertAsync(object? parameter)
        {
            if (parameter is not TransactionRecord record) return;

            await Task.Run(() =>
            {
                try
                {
                    if (record.TweakId == "HOSTS")
                    {
                        HostsManager.SaveHosts(record.OldValue);
                    }
                    else
                    {
                        var tweak = TweakRepository.GetTweaks().FirstOrDefault(t => t.Id == record.TweakId);
                        if (tweak != null)
                        {
                            TweakEngine.RevertAsync(tweak).Wait();
                        }
                    }

                    TransactionService.Instance.Remove(record.Id);
                    System.Windows.Application.Current.Dispatcher.Invoke(() => Records.Remove(record));
                    ToastService.Show("Toast_Success", "Изменение успешно откачено.");
                }
                catch (Exception ex)
                {
                    ToastService.Show("Toast_Error", ex.Message, true);
                }
            });
        }
    }
}