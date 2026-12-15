using Center_Parcs.Data;
using Center_Parcs.Models;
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

namespace Center_Parcs
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Cottage> _cottages;
        List<Booking> _bookings = new();

        public MainWindow()
        {
            _cottages = ParkData.GetCottages();

            InitializeComponent();
            LoadGuests();
            LoadStayLengths();
            guestsComboBox.SelectedIndex = 1;

        }

        public void LoadGuests()
        {
            for (int i = 1; i <= 8; i++)
            {
                guestsComboBox.Items.Add(i);
            }
        }

        public void LoadStayLengths()
        {
            foreach (int nights in ParkData.GetStayLengths())
            {
                nightsComboBox.Items.Add(nights);
            }
        }

        public void FilterCottages()
        {
            Cottage selectedCottage = (Cottage)cottageComboBox.SelectedItem;

            cottageComboBox.Items.Clear();

            foreach (Cottage cottage in _cottages)
            {
                if (cottage.Capacity >= (int)guestsComboBox.SelectedItem)
                {
                    cottageComboBox.Items.Add(cottage);
                }
            }

            if (cottageComboBox.Items.Contains(selectedCottage))
            {
                cottageComboBox.SelectedItem = selectedCottage;
            }
        }


        private void guestsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterCottages();
            ShowPrice();
        }

        private void cottageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Cottage cottage = (Cottage)cottageComboBox.SelectedItem;

            if (cottageComboBox.SelectedIndex != -1)
            {
                cottageLabel.Content = $"Woning voor {cottage.Name}";
                cottageImage.Source = cottageImage.Source = new BitmapImage(new Uri($"images/{cottage.ImageFileName}", UriKind.Relative));
            }
            else
            {
                cottageLabel.Content = "Kies een type woning";
                cottageImage.Source = null;
            }

            ShowPrice();
        }

        public void ShowPrice()
        {
            Cottage cottage = (Cottage)cottageComboBox.SelectedItem;
            int nights = 0;

            if (nightsComboBox.SelectedIndex != -1)
            {
                nights = (int)nightsComboBox.SelectedItem;
            }

            if (nightsComboBox.SelectedIndex != -1 && cottageComboBox.SelectedIndex != -1)
            {
                priceTextBox.Text = $"€ {cottage.CalculatePrice(nights).ToString()}";
            }
        }

        private void nightsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowPrice();
        }

        private void bookButton_Click(object sender, RoutedEventArgs e)
        {
            isFormValid();

            Booking booking = new() { GuestName = guestNameTextBox.Text, Cottage = (Cottage)cottageComboBox.SelectedItem, Nights = (int)nightsComboBox.SelectedItem, NumberOfGuests = (int)guestsComboBox.SelectedItem };
            _bookings.Add(booking);

            ShowBookings();
            
        }

        public void isFormValid()
        {
            if (string.IsNullOrWhiteSpace(guestNameTextBox.Text))
            {
                MessageBox.Show("Vul een naam in");
                return;
            }
            if (guestsComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Geef het aantal gasten");
                return;
            }
            if (cottageComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Kies een woning");
                return;
            }
            if (nightsComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Kies het aantal nachten");
                return;
            }
        }

        public void ShowBookings()
        {
            bookingsListBox.Items.Clear();
            decimal revenue = 0;

            foreach (Booking bookings in _bookings)
            {
                bookingsListBox.Items.Add(bookings);
                revenue += bookings.CalculateTotalPrice();
            }
            revenueTextBlock.Text = $"Totale omzet: € {revenue:C}";
            ClearForm();
        }

        public void ClearForm()
        {
            guestNameTextBox.Text = "";
            guestsComboBox.SelectedIndex = 1;
            cottageComboBox.SelectedIndex = -1;
            nightsComboBox.SelectedIndex = -1;
        }

        private void bookingsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Booking booking = (Booking)bookingsListBox.SelectedItem;

            if(bookingsListBox.SelectedIndex != -1)
            {
                cancelButton.IsEnabled = true;
                bookingDetailsTextBlock.Text = $"Gast: {booking.GuestName}\nAantal gasten: {booking.NumberOfGuests}\nWoning: {booking.Cottage.Name}\nAantal nachten: {booking.Nights}\nTotaalprijs: € {booking.CalculateTotalPrice()}";
            }
            else
            {
                bookingDetailsTextBlock.Text = "";
                cancelButton.IsEnabled = false;
            }
        }

        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            Booking booking = (Booking)bookingsListBox.SelectedItem;

            MessageBoxResult result = MessageBox.Show("Wil je echt annuleren?", "Annulatie", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if(result == MessageBoxResult.Yes)
            {
                _bookings.Remove(booking);
                ShowBookings();
                ClearForm();
            }
        }
    }
}