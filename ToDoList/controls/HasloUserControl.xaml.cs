using System.Windows;
using System.Windows.Controls;

namespace ToDoList.controls
{
    public partial class HasloUserControl : UserControl
    {
        public HasloUserControl()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty HasloProperty =
            DependencyProperty.Register(
                nameof(Haslo),
                typeof(string),
                typeof(HasloUserControl),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnHasloChanged));

        public string Haslo
        {
            get => (string)GetValue(HasloProperty);
            set => SetValue(HasloProperty, value);
        }

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(
                nameof(Placeholder),
                typeof(string),
                typeof(HasloUserControl),
                new PropertyMetadata("Hasło"));

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }

        private static void OnHasloChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is HasloUserControl control)
            {
                var newValue = e.NewValue as string ?? string.Empty;

                if (control.passwordBox.Password != newValue)
                {
                    control.passwordBox.Password = newValue;
                    control.UpdatePlaceholderVisibility();
                }
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            Haslo = passwordBox.Password;
            UpdatePlaceholderVisibility();
        }

        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            PlaceholderText.Visibility = Visibility.Collapsed;
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdatePlaceholderVisibility();
        }

        private void UpdatePlaceholderVisibility()
        {
            PlaceholderText.Visibility = string.IsNullOrEmpty(passwordBox.Password) && !passwordBox.IsFocused
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
