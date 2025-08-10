using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

using ToDoList.helpers;
using ToDoList.models;
using ToDoList.repositories;
using ToDoList.services;
using ToDoList.views;

namespace ToDoList.VieModel
{
    class DodajZadanieViewModel :INotifyPropertyChanged
    {
        private Uzytkownik _uzytkownik;
        private ZadanieService _zadanieService;
        private ZadanieRepository _zadanieRepository;
        private ICommand _anulujCommand;
        private ICommand _zapiszCommand;
        private string _tytul;
        private DateTime _dataRealizacji;
        private Priorytet _priorytet;
        private string _krotkiOpis;
        private string _dlugiOpis;

        public event Action<int> ZadanieDodane;

        public DodajZadanieViewModel(ZadanieRepository repository, Uzytkownik uzytkownik)
        {
            _uzytkownik = uzytkownik;
            _anulujCommand = new RelayCommand(Anuluj);
            _zapiszCommand = new RelayCommand(Zapisz);
            _zadanieService = new ZadanieService(repository, _uzytkownik); //nie ma wartosci null w tym miejscu
        }

        private void Anuluj(object? obj)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is DodajZadanieView)
                {
                    MessageBoxResult wynik = MessageBox.Show("Napewno anulowac dodawanie zadania? Wszystkie niezapisane zmiany zostana utracone.", "Potwierdzenie", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                    if (wynik == MessageBoxResult.Yes)
                    {
                        window.Close();
                    }
                }
            }
        }

        private void Zapisz(object? obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Tytul))
                {
                    MessageBox.Show("Tytul jest wymagany");
                    return;
                }
                var nowoDodaneZadanie = _zadanieService.DodajZadanieUzytkownika(Tytul, TerminRealizacji, Priorytet, KrotkiOpis, SzczegolowyOpis, _uzytkownik.Id);

                // Przekaż ID nowo dodanego zadania (zakładam, że metoda zwraca obiekt lub ID)
                ZadanieDodane?.Invoke(nowoDodaneZadanie.Id);

                MessageBox.Show("Zadanie zostalo dodane");
              
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is DodajZadanieView)
                    {
                        window.Close();
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                File.WriteAllText("blad_zadania_log.txt",
                    $"[{DateTime.Now}]\n" +
                    $"Message: {ex.Message}\n\n" +
                    $"InnerException: {ex.InnerException?.Message}\n\n" +
                    $"StackTrace:\n{ex.StackTrace}");

                MessageBox.Show("Wystąpił błąd podczas zapisu zadania. Szczegóły zapisano w pliku 'blad_zadania_log.txt'.",
                                "Błąd",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        public string Tytul
        {
            get => _tytul;
          
            set
            {
                _tytul = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tytul)));
            }
        }

        public DateTime TerminRealizacji
        {
            get => _dataRealizacji;

            set
            {
                _dataRealizacji = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TerminRealizacji)));
            }
        }

        public Priorytet Priorytet
        {
            get => _priorytet;

            set
            {
                _priorytet = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Priorytet)));
            }
        }

        public bool IsPriorytetWysoki
        {
            get => Priorytet == Priorytet.WYSOKI;
            set
            {
                if (value) Priorytet = Priorytet.WYSOKI;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPriorytetWysoki)));
            }
        }

        public bool IsPriorytetSredni
        {
            get => Priorytet == Priorytet.SREDNI;
            set
            {
                if (value) Priorytet = Priorytet.SREDNI;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPriorytetSredni)));
            }
        }

        public bool IsPriorytetNiski
        {
            get => Priorytet == Priorytet.NISKI;
            set
            {
                if (value) Priorytet = Priorytet.NISKI;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPriorytetNiski)));
            }
        }

        public string KrotkiOpis
        {
            get => _krotkiOpis;

            set
            {
                _krotkiOpis = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(KrotkiOpis)));
            }
        }

        public string SzczegolowyOpis
        {
            get => _dlugiOpis;

            set
            {
                _dlugiOpis = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SzczegolowyOpis)));
            }
        }

        public ICommand AnulujCommand => _anulujCommand;
        public ICommand ZapiszCommand => _zapiszCommand;

       

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
