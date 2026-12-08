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

namespace Getallenreeks
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            maximumTextBox.Focus();
            maximumTextBox.SelectAll();
        }

        private void eraseList_Click(object sender, RoutedEventArgs e)
        {
            maximumTextBox.Clear();
            resultTextBox.Clear();
            maximumTextBox.Focus();
        }

        private void closeApplication_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void showList_Click(object sender, RoutedEventArgs e)
        {
            resultTextBox.Clear();
            
            bool isValid = int.TryParse(maximumTextBox.Text, out int numberToCalculate) && numberToCalculate > 1 && numberToCalculate < 100;
            
            if (!isValid)
            {
                MessageBox.Show("Geef een geheel getal in tussen 1 en 100", "Ongeldige waarde", MessageBoxButton.OK, MessageBoxImage.Stop);
                maximumTextBox.Clear();
                maximumTextBox.Focus();
            }
            else
            {
                int emptySpaces = (9 - (numberToCalculate % 10));

                for (int y = emptySpaces; y > 0; y--)
                {
                    resultTextBox.Text += "\t";
                }

                for (int i = numberToCalculate; i >= 1; i--)
                {

                    if (i % 10 == 0)
                    {
                        resultTextBox.Text += $"{i}\n";
                    }
                    else
                    {
                        resultTextBox.Text += $"{i}\t";
                    }
                }
            }
        }
    }
}