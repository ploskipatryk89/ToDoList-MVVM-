using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.models;
using ToDoList.repositories;
using ToDoList.services;
using System.Windows;

namespace ToDoList.VieModel
{
    public class MojeZadaniaViewModel : INotifyPropertyChanged
    {
        private readonly Uzytkownik _uzytkownik;
        private readonly ZadanieService _zadanieService;
        private readonly ZadanieRepository _zadanieRepository;
        private SzczegolyZadaniaViewModel _szczegolyZadania;
        private Visibility _szczegolyVisibility = Visibility.Collapsed; 

        private ZadaniePodgladViewModel _wybraneZadanie;

        public ObservableCollection<ZadaniePodgladViewModel> Zadania { get; set; } = new ObservableCollection<ZadaniePodgladViewModel>();

        public ZadaniePodgladViewModel WybraneZadanie
        {
            get => _wybraneZadanie;
            set
            {
                if (_wybraneZadanie != value)
                {
                    if (_wybraneZadanie != null)
                        _wybraneZadanie.IsSelected = false;

                    _wybraneZadanie = value;

                    if (_wybraneZadanie != null)
                        _wybraneZadanie.IsSelected = true;

                    Debug.WriteLine("WybraneZadanie changed: " + (_wybraneZadanie?.Tytul ?? "null"));

                    OnPropertyChanged();

                    // Załaduj szczegóły dla wybranego zadania
                    LoadSzczegolyZadania();
                    AktualizujWidocznoscSzczegolow();
                }
            }
        }

        public Visibility SzczegolyVisibility
        {
            get => _szczegolyVisibility;
            set
            {
                if (_szczegolyVisibility != value)
                {
                    _szczegolyVisibility = value;
                    OnPropertyChanged();
                }
            }
        }

        public SzczegolyZadaniaViewModel SzczegolyZadania
        {
            get => _szczegolyZadania;
            set
            {
                if (_szczegolyZadania != value)
                {
                    _szczegolyZadania = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand OtworzOknoDodawaniaZadaniaCommand { get; }

        public MojeZadaniaViewModel(Uzytkownik uzytkownik)
        {
            _uzytkownik = uzytkownik;
            _zadanieRepository = new ZadanieRepository();
            _zadanieService = new ZadanieService(_zadanieRepository, _uzytkownik);

            var zadania = _zadanieRepository.PobierzWszystkieZadaniaUzytkownika(_uzytkownik.Id);

            foreach (var zad in zadania)
            {
                var vm = new ZadaniePodgladViewModel
                {
                    Id = zad.Id,  // <-- ważne
                    Tytul = zad.Tytul,
                    KrotkiOpis = zad.KrotkiOpis,
                    DataDodania = zad.DataDodania,
                    DataRealizacji = zad.TerminRealizacji,
                    Priorytet = zad.Priorytet,
                    Status = zad.Status
                };

                Zadania.Add(vm);
            }

            if (Zadania.Count > 0)
                WybraneZadanie = Zadania[0];  // domyślnie zaznacz pierwsze

            OtworzOknoDodawaniaZadaniaCommand = new RelayCommand(OtworzOknoDodawaniaZadania);
        }
        private void AktualizujWidocznoscSzczegolow()
        {
            SzczegolyVisibility = (Zadania.Count > 0 && WybraneZadanie != null)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void LoadSzczegolyZadania()
        {
            if (WybraneZadanie == null)
            {
                SzczegolyZadania = null;
                return;
            }

            var zadaniePelne = _zadanieRepository.PobierzPoId(WybraneZadanie.Id);
            if (zadaniePelne != null)
            {
                SzczegolyZadania = new SzczegolyZadaniaViewModel(_zadanieService)
                {
                    IdZadania = zadaniePelne.Id,
                    Tytul = zadaniePelne.Tytul,
                    KrotkiOpis = zadaniePelne.KrotkiOpis,
                    SzczegolowOpis = zadaniePelne.SzczegolowyOpis, // upewnij się, że jest takie pole w modelu Zadanie
                    DataDodania = zadaniePelne.DataDodania,
                    DataRealizacji = zadaniePelne.TerminRealizacji,
                    Priorytet = zadaniePelne.Priorytet,
                    Status = zadaniePelne.Status
                };
                SzczegolyZadania.ZadanieUsuniete += OnZadanieUsuniete;
            }
            else
            {
                SzczegolyZadania = null;
            }
        }
        private void OnZadanieUsuniete(int idZadania)
        {
            var zadanieDoUsuniecia = Zadania.FirstOrDefault(z => z.Id == idZadania);
            if (zadanieDoUsuniecia != null)
            {
                Zadania.Remove(zadanieDoUsuniecia);
            }

            // Wyczyść szczegóły, jeśli właśnie to zadanie było wybrane
            if (WybraneZadanie?.Id == idZadania)
            {
                WybraneZadanie = null;
                SzczegolyZadania = null;
                SzczegolyVisibility = Visibility.Collapsed;
            }
        }
        private void OnZadanieDodane(int idNowegoZadania)
        {
            var zadaniePelne = _zadanieRepository.PobierzPoId(idNowegoZadania);
            if (zadaniePelne != null)
            {
                var vm = new ZadaniePodgladViewModel
                {
                    Id = zadaniePelne.Id,
                    Tytul = zadaniePelne.Tytul,
                    KrotkiOpis = zadaniePelne.KrotkiOpis,
                    DataDodania = zadaniePelne.DataDodania,
                    DataRealizacji = zadaniePelne.TerminRealizacji,
                    Priorytet = zadaniePelne.Priorytet,
                    Status = zadaniePelne.Status
                };

                App.Current.Dispatcher.Invoke(() => // żeby mieć pewność, że dodanie jest w UI thread
                {
                    Zadania.Add(vm);
                    WybraneZadanie = vm;
                    AktualizujWidocznoscSzczegolow();
                });
            }
        }

        private void OtworzOknoDodawaniaZadania(object obj)
        {
            var dodajZadanieView = new ToDoList.views.DodajZadanieView(_uzytkownik);

            if (dodajZadanieView.DataContext is DodajZadanieViewModel vm)
            {
                vm.ZadanieDodane += OnZadanieDodane;
            }
            dodajZadanieView.Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
