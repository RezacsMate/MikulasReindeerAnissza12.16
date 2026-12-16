using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace WpfApp1
{
    internal class ViewModelBase : INotifyPropertyChanged
    {

        // Készíts egy protected, void visszatérési típusú
        // OnPropertyChanged nevű metódust,
        // amely egy string típusú property paramétert kap!
        // A metódus a PropertyChanged esemény Invoke metódusával
        // értesítse a felületet a megváltozott property-ről!
        // Az Invoke első paramétere legyen this,
        // a második pedig egy PropertyChangedEventArgs objektum,
        // amelynek add át a property paramétert!
        protected void OnPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }

        public event PropertyChangedEventHandler PropertyChanged;

    }
}
