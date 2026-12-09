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

namespace Eventplanner
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void closeApplication_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {

            if (typeEvent.SelectedIndex == -1)
            {
                MessageBox.Show("Kies een event");
                return;
            }
            if (string.IsNullOrWhiteSpace(eventName.Text))
            {
                MessageBox.Show("Geef een naam in");
                return;
            }
            if (!int.TryParse(amountVisitors.Text, out int parsed) || parsed <= 0)
            {
                MessageBox.Show("Geef een geldig getal in");
                return;
            }
            string type = ((ComboBoxItem)typeEvent.SelectedItem).Content.ToString();
            string name = eventName.Text;
            string visitors = parsed.ToString();
            string totalEvent = $"{type} - {name}: {visitors}";
            EventsListBox.Items.Add(totalEvent);
            typeEvent.SelectedIndex = -1;
            eventName.Clear();
            amountVisitors.Clear();

        }

        private void DeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            EventsListBox.Items.Remove(EventsListBox.SelectedItem);
        }

        private void deleteAllEvents_Click(object sender, RoutedEventArgs e)
        {
            EventsListBox.Items.Clear();
        }

        private void createEvent_Click(object sender, RoutedEventArgs e)
        {
            EventsListBox.Items.Add("Orkest - Jaarlijks optreden: 100");
        }
    }
}