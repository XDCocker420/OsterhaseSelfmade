using Osterhase.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Osterhase
{
    internal class Controller : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private ObservableCollection<PersonModel> _personCollection;
        public ObservableCollection<PersonModel> PersonCollection
        {
            get => _personCollection;
            set
            {
                _personCollection = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PersonCollection)));
            }
        }

        public Controller()
        {
            PersonCollection = new ObservableCollection<PersonModel>();
        }
    }
}
