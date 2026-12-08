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

namespace WPFDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string _name = "PXL";
        string _password = "PXL123";

        public MainWindow()
        {
            InitializeComponent();
            userTextBox.Focus();
        }

        private void okButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userTextBox.Text) && string.IsNullOrWhiteSpace(passwordTextBox.Password))
            {

            }
            if (userTextBox.Text.Equals(_name) && passwordTextBox.Password.Equals(_password))
            {
                infoLabel.Content = "U bent ingelogd.";
            }
            else
            {
                infoLabel.Content = "Neen.";
                userTextBox.Clear();
                passwordTextBox.Clear();
                userTextBox.Focus();
                okButton.IsEnabled = false;
            }
        }

        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {

        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show("Bent u zeker dat u de applicatie wilt sluiten?", "Bevestiging", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void userTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            okButton.IsEnabled = EnableOKButton();

        }

        private void passwordTextBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            okButton.IsEnabled = EnableOKButton();
        }

        private bool EnableOKButton()
        {
            return !string.IsNullOrEmpty(userTextBox.Text) && !string.IsNullOrEmpty(passwordTextBox.Password);
        }
    }
}