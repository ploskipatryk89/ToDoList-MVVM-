using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.services;
using ToDoList.Views;

public class RejestracjaViewModel : INotifyPropertyChanged
{
    private string _email;
    private string _imie;
    private string _nazwisko;
    private string _haslo;
    private string _powtorzoneHaslo;
    private string _komunikat;

    private readonly UzytkownikService _service;

    public RejestracjaViewModel()
    {
        _service = new UzytkownikService();
        ZarejestrujCommand = new RelayCommand(Zarejestruj);
        ZamknijCommand = new RelayCommand(Zamknij);
        OtworzOknoLogowaniaCommand = new RelayCommand(OtworzOknoLogowania);
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    public string Imie
    {
        get => _imie;
        set
        {
            _imie = value;
            OnPropertyChanged(nameof(Imie));
        }
    }

    public string Nazwisko
    {
        get => _nazwisko;
        set
        {
            _nazwisko = value;
            OnPropertyChanged(nameof(Nazwisko));
        }
    }

    public string Haslo
    {
        get => _haslo;
        set
        {
            _haslo = value;
            OnPropertyChanged(nameof(Haslo));
        }
    }

    public string PowtorzoneHaslo
    {
        get => _powtorzoneHaslo;
        set
        {
            _powtorzoneHaslo = value;
            OnPropertyChanged(nameof(PowtorzoneHaslo));
        }
    }

    public string Komunikat
    {
        get => _komunikat;
        set
        {
            _komunikat = value;
            OnPropertyChanged(nameof(Komunikat));
        }
    }

    public ICommand ZarejestrujCommand { get; }
    public ICommand ZamknijCommand { get; }
    public ICommand OtworzOknoLogowaniaCommand { get; }

    private void Zarejestruj(object? parameter)
    {
        if (string.IsNullOrWhiteSpace(Imie) ||
            string.IsNullOrWhiteSpace(Nazwisko) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Haslo) ||
            string.IsNullOrWhiteSpace(PowtorzoneHaslo))
        {
            Komunikat = "Wszystkie pola muszą być wypełnione";
            return;
        }

        if (Haslo != PowtorzoneHaslo)
        {
            Komunikat = "Hasła muszą być identyczne";
            Haslo = string.Empty;
            PowtorzoneHaslo = string.Empty;
            return;
        }

        Komunikat = _service.Zarejestruj(Imie, Nazwisko, Email, Haslo);
    }



    private void Zamknij(object? parameter)
    {
        MessageBoxResult result = MessageBox.Show("Czy na pewno zamknąć aplikację?", "Potwierdzenie", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            Application.Current.Shutdown();
        }
    }

    private void OtworzOknoLogowania(object? parameter)
    {
        LogowanieView logowanieView = new LogowanieView();
        logowanieView.Show();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
