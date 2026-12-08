using LoginForm.Models;
using LoginForm.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Schema;

namespace LoginForm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UserManager userManager = new();
        int loginAttempts = 3;

        public MainWindow()
        {
            InitializeComponent();

        }

        private void ClearTextBlock_LostFocus(object sender, RoutedEventArgs e)
        {
            ShowInfo("", Brushes.Black);
        }

        private void UsernameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            ShowInfo("Geef je gebruikersnaam", Brushes.Gray);
        }

        private void PasswordPasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            ShowInfo("Geef je wachtwoord", Brushes.Gray);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            userManager.Register(UsernameTextBox.Text, PasswordPasswordBox.Password);
            ClearScreen();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Registration credentials = new(UsernameTextBox.Text, PasswordPasswordBox.Password);

            if (userManager.TryLogin(credentials))
            {

                ShowInfo("Login geslaagd", Brushes.Green);
            }
            else
            {
                loginAttempts--;
                ShowInfo($"Ongeldige gebruikersnaam of wachtwoord. Nog {loginAttempts} pogingen over.", Brushes.Red);

                if (loginAttempts == 0)
                {
                    LoginButton.IsEnabled = false;
                    ResetButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void ShowInfo(string text, Brush color)
        {
            StatusTextBlock.Foreground = color;
            StatusTextBlock.Text = text;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ClearScreen(true);
            ShowInfo("Reset gelukt. Probeer opnieuw.", Brushes.Green);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ClearScreen(bool resetCounter = false)
        {
            if (resetCounter)
            {
                loginAttempts = 3;
                LoginButton.IsEnabled = true;
                ResetButton.Visibility = Visibility.Hidden;
            }
            UsernameTextBox.Clear();
            PasswordPasswordBox.Clear();
            UsernameTextBox.Focus();
        }
    }
}