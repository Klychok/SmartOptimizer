using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using SmartOptimizer.Infrastructure;
using SmartOptimizer.Models;
using SmartOptimizer.Services;

namespace SmartOptimizer.ViewModels
{
    public class SettingsViewModel : ObservableObject
    {
        private readonly ObservableCollection<Tweak> _allTweaks;
        private ICollectionView _filteredTweaks = null!;

        public ICollectionView FilteredTweaks
        {
            get => _filteredTweaks;
            private set => SetProperty(ref _filteredTweaks, value);
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilteredTweaks.Refresh();
                }
            }
        }

        private TweakCategory _selectedCategory = TweakCategory.All;
        public TweakCategory SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    FilteredTweaks.Refresh();
                }
            }
        }

        private int _appliedCount;
        public int AppliedCount
        {
            get => _appliedCount;
            set => SetProperty(ref _appliedCount, value);
        }

        private int _totalCount;
        public int TotalCount
        {
            get => _totalCount;
            set => SetProperty(ref _totalCount, value);
        }

        private bool _hasUnsavedChanges;
        public bool HasUnsavedChanges
        {
            get => _hasUnsavedChanges;
            set => SetProperty(ref _hasUnsavedChanges, value);
        }

        public ICommand ApplySelectedCommand { get; }
        public ICommand RevertAllCommand { get; }
        public ICommand FilterCommand { get; }

        public SettingsViewModel()
        {
            _allTweaks = TweakRepository.GetTweaks();

            foreach (var t in _allTweaks)
            {
                var state = TweakEngine.CheckCurrentState(t);
                t.IsApplied = state.Success;
                t.IsSelected = state.Success;
            }

            FilteredTweaks = CollectionViewSource.GetDefaultView(_allTweaks);
            FilteredTweaks.Filter = FilterTweak;

            ApplySelectedCommand = new AsyncRelayCommand(ApplySelectedAsync);
            RevertAllCommand = new AsyncRelayCommand(RevertAllAsync);
            FilterCommand = new RelayCommand(FilterByCategory);

            TotalCount = _allTweaks.Count;
            UpdateAppliedCount();
        }

        private bool FilterTweak(object item)
        {
            if (item is not Tweak t) return false;
            bool matchesSearch = string.IsNullOrEmpty(SearchText) ||
                                 t.DisplayName.ToLower().Contains(SearchText.ToLower()) ||
                                 t.DisplayDescription.ToLower().Contains(SearchText.ToLower());
            bool matchesCategory = SelectedCategory == TweakCategory.All || t.Category == SelectedCategory;
            return matchesSearch && matchesCategory;
        }

        private void FilterByCategory(object? parameter)
        {
            if (parameter is string cat && Enum.TryParse<TweakCategory>(cat, out var category))
            {
                SelectedCategory = category;
            }
        }

        private async Task ApplySelectedAsync(object? parameter)
        {
            int applied = 0, reverted = 0, errors = 0;
            foreach (var t in _allTweaks)
            {
                if (t.IsSelected && !t.IsApplied)
                {
                    var res = await TweakEngine.ApplyAsync(t);
                    if (res.Success) { t.IsApplied = true; applied++; }
                    else errors++;
                }
                else if (!t.IsSelected && t.IsApplied)
                {
                    var res = await TweakEngine.RevertAsync(t);
                    if (res.Success) { t.IsApplied = false; reverted++; }
                    else errors++;
                }
            }
            UpdateAppliedCount();
            HasUnsavedChanges = _allTweaks.Any(t => t.IsSelected != t.IsApplied);
            ToastService.Show("Toast_Success", $"Применено: {applied}, откачено: {reverted}, ошибок: {errors}", errors > 0);
        }

        private async Task RevertAllAsync(object? parameter)
        {
            foreach (var t in _allTweaks)
            {
                if (t.IsApplied) await TweakEngine.RevertAsync(t);
                t.IsApplied = false;
                t.IsSelected = false;
            }
            UpdateAppliedCount();
            HasUnsavedChanges = false;
            ToastService.Show("Toast_Success", "Все настройки откачены.", false);
        }

        private void UpdateAppliedCount()
        {
            AppliedCount = _allTweaks.Count(t => t.IsApplied);
        }
    }
}