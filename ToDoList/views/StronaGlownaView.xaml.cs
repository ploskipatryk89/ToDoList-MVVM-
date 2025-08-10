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
using ToDoList.repositories;
using ToDoList.services;
using ToDoList.VieModel;

namespace ToDoList.views
{
    /// <summary>
    /// Logika interakcji dla klasy StronaGlownaView.xaml
    /// </summary>
    public partial class StronaGlownaView : UserControl
    {
     
        private readonly Uzytkownik _uzytkownik;
      
        public StronaGlownaView(Uzytkownik uzytkownik)
        {
            InitializeComponent();
            _uzytkownik = uzytkownik;
            DataContext = new StronaGlownaViewModel(uzytkownik);
        }

   
    }
}
