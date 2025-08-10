using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.models;
using ToDoList.services;

namespace ToDoList.VieModel
{
    public class SzczegolyZadaniaViewModel : INotifyPropertyChanged
    {
        private string _tytul;
        private string _krotkiOpis;
        private string _szczegolowOpis;
        private DateTime _dataDodania;
        private DateTime _dataRealizacji;
        private Priorytet _priorytet;
        private Status _status;

        public event Action<int> ZadanieUsuniete;

        private readonly ZadanieService _zadanieService;
        private int _idZadania;  // ID zadania do usunięcia

        public SzczegolyZadaniaViewModel(ZadanieService zadanieService)
        {
            _zadanieService = zadanieService;
            UsunCommand = new RelayCommand(Usun);
        }

        private void Usun(object? obj)
        {
            if (IdZadania != null)
            {
                MessageBoxResult result = MessageBox.Show("Czy napewno usunac wybrane zadanie z listy zadan?", "Pytanie", MessageBoxButton.YesNoCancel);
                if (result == MessageBoxResult.Yes)
                {
                    _zadanieService.UsunZadanie(IdZadania);
                    ZadanieUsuniete?.Invoke(IdZadania); 
                }
            }
        }

        public ICommand UsunCommand { get; }

        public int IdZadania
        {
            get => _idZadania;
            set { _idZadania = value; OnPropertyChanged(); }
        }
        public string Tytul
        {
            get => _tytul;
            set { _tytul = value; OnPropertyChanged(); }
        }

        public string KrotkiOpis
        {
            get => _krotkiOpis;
            set { _krotkiOpis = value; OnPropertyChanged(); }
        }

        public string SzczegolowOpis
        {
            get => _szczegolowOpis;
            set { _szczegolowOpis = value; OnPropertyChanged(); }
        }

        public DateTime DataDodania
        {
            get => _dataDodania;
            set { _dataDodania = value; OnPropertyChanged(); }
        }

        public DateTime DataRealizacji
        {
            get => _dataRealizacji;
            set { _dataRealizacji = value; OnPropertyChanged(); }
        }

        public Priorytet Priorytet
        {
            get => _priorytet;
            set { _priorytet = value; OnPropertyChanged(); }
        }

        public Status Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string nazwaWlasciwosci = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwaWlasciwosci));
    }
}
