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

namespace EuroConverter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        const decimal ExchangeRate = 40.3399m;

        public MainWindow()
        {
            InitializeComponent();
            euroTextBox.Focus();
            euroTextBox.SelectAll();
        }

        private void convertButton_Click(object sender, RoutedEventArgs e)
        {
            decimal.TryParse(euroTextBox.Text, out decimal euro);
            decimal outcome = euro * ExchangeRate;

            frankTextBox.Text = outcome.ToString();
        }

        private void clearButton_Click(object sender, RoutedEventArgs e)
        {
            euroTextBox.Clear();
            frankTextBox.Clear();
            euroTextBox.Focus();
        }

        private void euroTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(!decimal.TryParse(euroTextBox.Text, out decimal euro))
            {
                euroTextBox.Foreground = Brushes.Red;
            }
            else
            {
                euroTextBox.Foreground = Brushes.Black;
            }
        }
    }
}