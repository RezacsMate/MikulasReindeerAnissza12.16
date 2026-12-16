using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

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
                OnPropertyChanged(nameof(ReindeerList));
            }
        }
        public ViewModel(Model model)
        {
            _model = model;
            _reindeerlist  = new ObservableCollection<string>(_model.LoadReindeers());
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
    }
}
