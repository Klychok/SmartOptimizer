using System;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class HostsEditorViewModel : ObservableObject
    {
        private string _content = "";
        public string Content
        {
            get => _content;
            set => SetProperty(ref _content, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand RestoreCommand { get; }
        public ICommand CloseCommand { get; }

        public event Action? CloseRequested;

        public HostsEditorViewModel()
        {
            Content = HostsManager.ReadHosts();
            SaveCommand = new RelayCommand(_ => Save());
            RestoreCommand = new RelayCommand(_ => Restore());
            CloseCommand = new RelayCommand(_ => CloseRequested?.Invoke());
        }

        private void Save()
        {
            if (HostsManager.SaveHosts(Content))
            {
                TweakEngine.RunCmd("ipconfig /flushdns");
                ToastService.Show("Toast_Success", "Hosts_Saved");
                CloseRequested?.Invoke();
            }
            else
            {
                ToastService.Show("Toast_Error", "Hosts_Error", true);
            }
        }

        private void Restore()
        {
            HostsManager.RestoreDefault();
            Content = HostsManager.ReadHosts();
            TweakEngine.RunCmd("ipconfig /flushdns");
            ToastService.Show("Toast_Success", "Hosts_Restored");
        }
    }
}