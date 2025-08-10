using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToDoList.helpers;
using ToDoList.models;
using ToDoList.views;
using ToDoList.Views;

public class OknoGlowneViewModel : INotifyPropertyChanged
{
    private readonly Uzytkownik _uzytkownik;
    public ObservableCollection<MenuItemModel> MenuItems { get; set; }

    private UserControl _aktualnyWidok;
    public OknoGlowneViewModel(Uzytkownik uzytkownik)
    {
        _uzytkownik = uzytkownik;
        AktualnyWidok = new StronaGlownaView(uzytkownik);
        _data = DateTime.Now;
        DzienTygodniaTekst = _data.ToString("dddd", new System.Globalization.CultureInfo("pl-PL"));
        DataTekst = _data.ToString("dd.MM.yyyy");
        WylogujCommand = new RelayCommand(Wyloguj);

        MenuItems = new ObservableCollection<MenuItemModel>
        {
            new MenuItemModel { Text = "Strona główna", IconPath = "/image/dashboard.png" },
        new MenuItemModel { Text = "Moje zadania", IconPath = "/image/mojezadania.png" },
        new MenuItemModel { Text = "Ustawienia", IconPath = "/image/ustawienia.png" },
        new MenuItemModel { Text = "Pomoc", IconPath = "/image/pomoc.png" },
        };

        foreach (var item in MenuItems)
        {
            var currentItem = item; // potrzebne, by zamrozić kontekst w pętli
            currentItem.ClickCommand = new RelayCommand(_ => ActivateMenu(currentItem));
        }

       
    // Domyślnie aktywuj pierwszy
    MenuItems[0].CzyAktywny = true;
    }

    public UserControl AktualnyWidok
    {
        get => _aktualnyWidok;
        set
        {
            _aktualnyWidok = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AktualnyWidok)));
        }
    }
    public ICommand WylogujCommand { get; }
    private void ActivateMenu(MenuItemModel selectedItem)
    {
        foreach (var item in MenuItems)
            item.CzyAktywny = false;

        selectedItem.CzyAktywny = true;

        switch (selectedItem.Text)
        {
            case "Strona główna":
                AktualnyWidok = new StronaGlownaView(_uzytkownik);
              
                break;
            case "Moje zadania":
                AktualnyWidok = new MojeZadaniaView(_uzytkownik);
                break;
        }
    }

    private void Wyloguj(object? parameter)
    {
        MessageBoxResult result = MessageBox.Show("Czy na pewno chcesz się wylogować?", "Potwierdzenie", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            // Zamknij aktualne główne okno
            foreach (Window window in Application.Current.Windows)
            {
                if (window is ToDoList.views.OknoGlowneView)
                {
                    
                    LogowanieView logowanieView = new LogowanieView();
                    logowanieView.Show();
                    window.Close();
                    break;
                }
            }

            
          
        }
    }


    private DateTime _data;

    public string DzienTygodniaTekst { get; }
    public string DataTekst { get; }

    public string PelnaNazwa => $"{_uzytkownik.Imie} {_uzytkownik.Nazwisko}";
    public string Email => _uzytkownik.AdresEmail;

    public event PropertyChangedEventHandler? PropertyChanged;
}
