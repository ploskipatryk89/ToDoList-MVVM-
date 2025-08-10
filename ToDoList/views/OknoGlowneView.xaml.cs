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
using System.Windows.Shapes;
using ToDoList.models;
using ToDoList.VieModel;

namespace ToDoList.views
{
    /// <summary>
    /// Logika interakcji dla klasy OknoGlowneView.xaml
    /// </summary>
    public partial class OknoGlowneView : Window
    {
        private Uzytkownik _uzytkownik;

        public OknoGlowneView(Uzytkownik uzytkownik)
        {
            InitializeComponent();
            _uzytkownik = uzytkownik;
            DataContext = new OknoGlowneViewModel(uzytkownik);
        }
    }
}
