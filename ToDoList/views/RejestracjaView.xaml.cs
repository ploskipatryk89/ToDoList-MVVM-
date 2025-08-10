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
    /// Logika interakcji dla klasy RejestracjaView.xaml
    /// </summary>
    public partial class RejestracjaView : Window
    {
        public RejestracjaView()
        {
            InitializeComponent();
            DataContext = new RejestracjaViewModel();
        }



        private void EmailBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (PlaceholderText.Text == "Adres email")
            {
                PlaceholderText.Visibility = Visibility.Collapsed;
            }
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(EmailBox.Text))
            {
                PlaceholderText.Visibility = Visibility.Visible;
            }
        }

        private void ImieBox_GotFocus(object sender, RoutedEventArgs e)
        {
           if (PlaceHolderTextImie.Text == "Imie")
            {
                PlaceHolderTextImie.Visibility = Visibility.Collapsed;
            }
        }

        private void ImieBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(ImieBox.Text))
            {
                PlaceHolderTextImie.Visibility = Visibility.Visible;
            }
        }

        private void NazwiskoBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (PlaceHolderTextNazwisko.Text == "Nazwisko")
            {
                PlaceHolderTextNazwisko.Visibility = Visibility.Collapsed;
            }
        }

        private void NazwiskoBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(NazwiskoBox.Text))
            {
                PlaceHolderTextNazwisko.Visibility = Visibility.Visible;
            }
        }

      

       
    }
}
