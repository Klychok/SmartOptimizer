using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class GameModeViewModel : ObservableObject, IDisposable
    {
        private readonly GameModeService _service;
        private bool _isBoostActive;
        private string _activeGame = "";

        public ObservableCollection<GameProfile> Games { get; }

        public bool IsBoostActive
        {
            get => _isBoostActive;
            set => SetProperty(ref _isBoostActive, value);
        }

        public string ActiveGame
        {
            get => _activeGame;
            set => SetProperty(ref _activeGame, value);
        }

        public bool AutoDetect
        {
            get => _service.AutoDetectEnabled;
            set { _service.AutoDetectEnabled = value; OnPropertyChanged(); }
        }

        public bool SuspendBackground
        {
            get => _service.SuspendBackgroundApps;
            set { _service.SuspendBackgroundApps = value; OnPropertyChanged(); }
        }

        public bool HighTimer
        {
            get => _service.HighTimerResolution;
            set { _service.HighTimerResolution = value; OnPropertyChanged(); }
        }

        public bool CleanRam
        {
            get => _service.CleanStandbyRam;
            set { _service.CleanStandbyRam = value; OnPropertyChanged(); }
        }

        public ICommand AddGameCommand { get; }
        public ICommand RemoveGameCommand { get; }

        public GameModeViewModel()
        {
            _service = new GameModeService();
            Games = new ObservableCollection<GameProfile>(_service.GetProfiles());

            _service.StateChanged += (active, game) =>
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    IsBoostActive = active;
                    ActiveGame = game;
                });
            };

            AddGameCommand = new RelayCommand(_ => AddGame());
            RemoveGameCommand = new RelayCommand(param => RemoveGame(param as GameProfile));

            _service.Start();
        }

        private void AddGame()
        {
            var ofd = new OpenFileDialog { Filter = "Исполняемые файлы (*.exe)|*.exe" };
            if (ofd.ShowDialog() == true)
            {
                var profile = new GameProfile
                {
                    Name = System.IO.Path.GetFileNameWithoutExtension(ofd.FileName),
                    Path = ofd.FileName
                };
                _service.AddProfile(profile);
                Games.Add(profile);
                ToastService.Show("Toast_Success", $"Добавлена игра: {profile.Name}");
            }
        }

        private void RemoveGame(GameProfile? profile)
        {
            if (profile == null) return;
            _service.RemoveProfile(profile.Path);
            Games.Remove(profile);
            ToastService.Show("Toast_Success", $"Удалена игра: {profile.Name}");
        }

        public void Dispose()
        {
            _service.Dispose();
        }
    }
}