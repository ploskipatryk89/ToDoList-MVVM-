using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ToDoList.models;
using ToDoList.services;
using ToDoList.VieModel;

namespace ToDoList.views
{
    /// <summary>
    /// Logika interakcji dla klasy MojeZadaniaView.xaml
    /// </summary>
    public partial class MojeZadaniaView : UserControl
    {
        private readonly ZadanieService _zadanieService;
        private readonly Uzytkownik _uzytkownik;
        public MojeZadaniaView(Uzytkownik uzytkownik)
        {
            InitializeComponent();
            _uzytkownik = uzytkownik;
            DataContext = new MojeZadaniaViewModel(uzytkownik);

        }
    }
}
