using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.models;

namespace ToDoList.VieModel
{
    public class ZadaniePodgladViewModel : INotifyPropertyChanged
    {
        public int Id { get; set; }  // <-- Dodane ID

        public string Tytul { get; set; }
        public string KrotkiOpis { get; set; }
        public DateTime DataDodania { get; set; }
        public DateTime DataRealizacji { get; set; }

        public Priorytet Priorytet { get; set; }
        public Status Status { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }
    
        public ICommand EdytujCommand { get; }
        public ICommand UsunCommand { get; }

        public ZadaniePodgladViewModel()
        {
            
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
