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
using ToDoList.VieModel;
namespace ToDoList.Views
{
    /// <summary>
    /// Logika interakcji dla klasy LogowanieView.xaml
    /// </summary>
    public partial class LogowanieView : Window
    {
        public LogowanieView()
        {
           
            InitializeComponent();
            DataContext = new LogowanieViewModel();
           
        }

        private void EmailBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (PlaceHolderEmail.Text == "Adres email")
            {
                PlaceHolderEmail.Text = string.Empty;
            }
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(EmailBox.Text)){
                PlaceHolderEmail.Text = "Adres email";
            }
        }

  

      
    }
}
