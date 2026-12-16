using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using CommunityToolkit.Mvvm.Input;

namespace WpfApp1
{
    internal class ViewModel : ViewModelBase
    {
        private readonly Model _model;

        
        private ObservableCollection<string> _reindeerlist;
        public ObservableCollection<string> ReindeerList
        {
            get { return _reindeerlist; }
            set
            {
                _reindeerlist = value;
                ReindeerCount = value.Count;
                OnPropertyChanged(nameof(ReindeerList));
                ClearCommand?.NotifyCanExecuteChanged();
            }
        }
        public ViewModel(Model model)
        {
            _model = model;
            _reindeerlist  = new ObservableCollection<string>(_model.LoadReindeers());
            ReindeerCount = _reindeerlist.Count;
            SortReindeers();
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete, CanDelete);
            ClearCommand = new RelayCommand(Clear, CanClear);
        }
        private int _reindeerCount;
        public int ReindeerCount
        {
            get { return _reindeerCount; }
            set
            {
                _reindeerCount = value;
                OnPropertyChanged(nameof(ReindeerCount));
            }
        }

        private string _newItem;
        public string NewItem
        {
            get { return _newItem; }
            set
            {
                _newItem = value;
                OnPropertyChanged(nameof(NewItem));
            }
         }

        public RelayCommand AddCommand { get; private set; }
        public RelayCommand DeleteCommand { get; private set; }
        public RelayCommand ClearCommand { get; private set; }

        private string? _selectedItem = null;
        public string? SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                DeleteCommand?.NotifyCanExecuteChanged();
            }
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(NewItem))
            {
                return;
            }

            string newName = NewItem.Trim();
            if (ReindeerList.Contains(newName, StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            ReindeerList.Add(newName);
            SortReindeers();
            ReindeerCount = ReindeerList.Count;
            NewItem = string.Empty;
            ClearCommand.NotifyCanExecuteChanged();
            _model.SaveReindeers(ReindeerList.ToList());
        }

        private void Delete()
        {
            if (SelectedItem != null)
            {
                ReindeerList.Remove(SelectedItem);
                ReindeerCount = ReindeerList.Count;
                SelectedItem = null;
                ClearCommand.NotifyCanExecuteChanged();
                _model.SaveReindeers(ReindeerList.ToList());
            }
        }

        private bool CanDelete()
        {
            return SelectedItem != null;
        }

        private void Clear()
        {
            MessageBoxResult result = MessageBox.Show(
                "Biztosan törölni szeretnéd az összes rénszarvast?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            ReindeerList.Clear();
            ReindeerCount = ReindeerList.Count;
            SelectedItem = null;
            NewItem = string.Empty;
            ClearCommand.NotifyCanExecuteChanged();
            _model.SaveReindeers(ReindeerList.ToList());
        }

        private bool CanClear()
        {
            return ReindeerList.Count > 0;
        }

        private void SortReindeers()
        {
            ReindeerList = new ObservableCollection<string>(ReindeerList.OrderBy(name => name));
        }
    }
}
