using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Models;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class StartupViewModel : ObservableObject
    {
        private ObservableCollection<StartupItem> _startupItems = new();
        public ObservableCollection<StartupItem> StartupItems
        {
            get => _startupItems;
            set => SetProperty(ref _startupItems, value);
        }

        private ObservableCollection<ScheduledTaskItem> _taskItems = new();
        public ObservableCollection<ScheduledTaskItem> TaskItems
        {
            get => _taskItems;
            set => SetProperty(ref _taskItems, value);
        }

        private bool _isRunMode = true;
        public bool IsRunMode
        {
            get => _isRunMode;
            set
            {
                if (SetProperty(ref _isRunMode, value))
                {
                    OnPropertyChanged(nameof(IsTaskMode));
                }
            }
        }

        public bool IsTaskMode => !IsRunMode;

        public ICommand SwitchToRunModeCommand { get; }
        public ICommand SwitchToTaskModeCommand { get; }
        public ICommand ToggleStartupCommand { get; }
        public ICommand RemoveStartupCommand { get; }
        public ICommand ToggleTaskCommand { get; }

        public StartupViewModel()
        {
            SwitchToRunModeCommand = new RelayCommand(_ => IsRunMode = true);
            SwitchToTaskModeCommand = new AsyncRelayCommand(async _ => await LoadTasksAsync());
            ToggleStartupCommand = new RelayCommand(ToggleStartup);
            RemoveStartupCommand = new RelayCommand(RemoveStartup);
            ToggleTaskCommand = new AsyncRelayCommand(ToggleTaskAsync);

            LoadStartupItems();
        }

        private void LoadStartupItems()
        {
            StartupItems.Clear();
            foreach (var item in StartupManager.GetStartupItems())
            {
                StartupItems.Add(item);
            }
        }

        private async Task LoadTasksAsync()
        {
            IsRunMode = false;
            TaskItems.Clear();
            var tasks = await TaskSchedulerManager.GetTasksAsync();
            foreach (var task in tasks) TaskItems.Add(task);
            OnPropertyChanged(nameof(TaskItems));
        }

        private void ToggleStartup(object? parameter)
        {
            if (parameter is StartupItem item)
            {
                item.IsEnabled = !item.IsEnabled;
                StartupManager.ToggleStartup(item);
            }
        }

        private void RemoveStartup(object? parameter)
        {
            if (parameter is StartupItem item)
            {
                StartupManager.RemoveStartup(item);
                StartupItems.Remove(item);
                ToastService.Show("Toast_Success", "Элемент удалён из автозагрузки.", false);
            }
        }

        private async Task ToggleTaskAsync(object? parameter)
        {
            if (parameter is ScheduledTaskItem task)
            {
                task.IsEnabled = !task.IsEnabled;
                await TaskSchedulerManager.SetTaskStateAsync(task.TaskPath, task.IsEnabled);
            }
        }
    }
}