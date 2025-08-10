using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

public class MenuItemModel : INotifyPropertyChanged
{
    public string Text { get; set; }
    public string IconPath { get; set; }

    private bool _czyAktywny;
    public bool CzyAktywny
    {
        get => _czyAktywny;
        set
        {
            _czyAktywny = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CzyAktywny)));
        }
    }

    public ICommand ClickCommand { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;
}
