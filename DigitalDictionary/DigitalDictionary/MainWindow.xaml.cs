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

namespace DigitalDictionary
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Dictionary<string, string> _words = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "paard", "Een groot zoogdier met hoeven en manen waarop je kan rijden." },
            { "uil", "Een roofvogel met grote ogen die vooral 's nachts op jacht gaat." }
        };

        public MainWindow()
        {
            InitializeComponent();
            ShowWords();

        }

        public void ShowWords()
        {
            wordsListBox.Items.Clear();

            List<string> sortedWords = new List<string>(_words.Keys);
            sortedWords.Sort();

            foreach (string word in sortedWords)
            {
                wordsListBox.Items.Add(word);
            }

            
        }

        private void wordsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedWord = (string)wordsListBox.SelectedItem;
            
            if(wordsListBox.SelectedIndex != -1)
            {
                definitionTextBlock.Text = _words[selectedWord];
                removeButton.IsEnabled = true;
            }
            else
            {
                removeButton.IsEnabled = false;
                definitionTextBlock.Text = "";
            }
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(wordTextBox.Text))
            {
                wordTextBox.Background = Brushes.Red;
            }
            if(string.IsNullOrWhiteSpace(definitionTextBox.Text))
            {
                definitionTextBox.Background = Brushes.Red;
            }
            else
            {
                if (!_words.ContainsKey(wordTextBox.Text))
                {
                    _words.Add(wordTextBox.Text, definitionTextBox.Text);
                    ShowWords();
                    wordsListBox.SelectedItem = wordTextBox.Text;
                }
                else
                {
                    MessageBoxResult result = MessageBox.Show("Woord bestaat al. Wilt u de definitie vervangen?", "Bestaand woord", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if(result == MessageBoxResult.Yes)
                    {
                        _words[wordTextBox.Text] = definitionTextBox.Text;
                        ShowWords();
                        wordsListBox.SelectedItem = wordTextBox.Text;
                    }
                }
                wordTextBox.Clear();
                definitionTextBox.Clear();
                wordTextBox.Focus();
            }
        }

        private void InputTextBox_TextChanged(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            textBox.Background = Brushes.White;
        }

        private void removeButton_Click(object sender, RoutedEventArgs e)
        {
            string item = (string)wordsListBox.SelectedItem;
            _words.Remove(item);
            ShowWords();
        }
    }
}