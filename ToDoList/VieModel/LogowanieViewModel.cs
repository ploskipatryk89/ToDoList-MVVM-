using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.services;
using ToDoList.views;
using ToDoList.Views;

namespace ToDoList.VieModel
{
    public class LogowanieViewModel : INotifyPropertyChanged
    {
        private string _email;
        private string _haslo;
        private string _komunikat;
        private ICommand _zamknijCommand;
        private ICommand _otworzOknoRejestracjiCommand;
        private ICommand _zalogujCommand;
        private UzytkownikService _uzytkownikService;

        public LogowanieViewModel()
        {
            _zamknijCommand = new RelayCommand(Zamknij);
            _otworzOknoRejestracjiCommand = new RelayCommand(OtworzOknoRejestracji);
            _zalogujCommand = new RelayCommand(Zaloguj);
            _uzytkownikService = new UzytkownikService();
        }

 

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Email)));
            }
        }

        public string Haslo
        {
            get => _haslo;
            set
            {
                _haslo = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Haslo)));
            }
        }

        public string Komunikat
        {
            get => _komunikat;
            set
            {
                _komunikat = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Komunikat)));
            }
        }

        public ICommand ZamknijCommand => _zamknijCommand;
        public ICommand OtworzOknoRejestracjiCommand => _otworzOknoRejestracjiCommand;
        public ICommand ZalogujCommand => _zalogujCommand;
        private void Zamknij(object? parameter)
        {
            MessageBoxResult result = MessageBox.Show("Czy napewno zamknac aplikacje?" , "Potwierdzenie", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
        private void OtworzOknoRejestracji(object? parameter)
        {
            RejestracjaView rejestracjaView = new RejestracjaView();
            rejestracjaView.Show();
        }

        private void Zaloguj(object? parameter)
        {
            var uzytkownik = _uzytkownikService.Zaloguj(Email, Haslo);

            if (uzytkownik != null)
            {
                OknoGlowneView oknoGlowneView = new OknoGlowneView( uzytkownik);
                oknoGlowneView.Show();

                if (parameter is Window okno)
                    okno.Close();
                
            } else
            {
                Komunikat = "Niepoprawne dane logowania";
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
