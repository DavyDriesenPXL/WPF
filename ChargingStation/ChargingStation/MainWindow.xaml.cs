using ChargingStation.Models;
using System.Windows;
using System.Windows.Controls;

namespace ChargingStation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Customer> _customers;
        List<LicensePlate> _licensePlates;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();

            foreach(Customer customer in _customers)
            {
                customerComboBox.Items.Add(customer);
            }    
        }

        private void LoadData()
        {
            _customers = new List<Customer>();
            _licensePlates = new List<LicensePlate>();
            Customer customer;
            LicensePlate plate;

            customer = new Customer() { Id = 1, Name = "John Doe" };
            _customers.Add(customer);
            plate = new LicensePlate() { Customer = customer, Plate = "2-ABC-123", Mileage = 12514 };
            _licensePlates.Add(plate);

            customer = new Customer() { Id = 2, Name = "Marcha Uber" };
            _customers.Add(customer);
            plate = new LicensePlate() { Customer = customer, Plate = "1-SFR-854", Mileage = 64258 };
            _licensePlates.Add(plate);

            customer = new Customer() { Id = 3, Name = "Stefanie Rovers" };
            _customers.Add(customer);
            plate = new LicensePlate() { Customer = customer, Plate = "2-HTB-487", Mileage = 458 };
            _licensePlates.Add(plate);
            plate = new LicensePlate() { Customer = customer, Plate = "ROVERS", Mileage = 43125 };
            _licensePlates.Add(plate);
            plate = new LicensePlate() { Customer = customer, Plate = "911-TURBO", Mileage = 8468 };
            _licensePlates.Add(plate);

            customer = new Customer() { Id = 4, Name = "Alex DeWitt" };
            _customers.Add(customer);
            plate = new LicensePlate() { Customer = customer, Plate = "2-KOZ-527", Mileage = 125658 };
            _licensePlates.Add(plate);
        }

        private void customerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Customer customer = (Customer)customerComboBox.SelectedItem;

            FillLicensePlateListBox(customer);
        }

        public void FillLicensePlateListBox(Customer customer)
        {
            licensePlateListBox.Items.Clear();
                        
            foreach(LicensePlate licensePlate in _licensePlates)
            {
                if (customer.Id == licensePlate.Customer.Id)
                {
                    licensePlateListBox.Items.Add(licensePlate);
                }
            }
        }

        public void EnableStartButton()
        {
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;
            int.TryParse(mileageTextBox.Text, out int mileage);

            if (licensePlateListBox.SelectedIndex != -1)
            {
                if (mileage > licensePlate.Mileage && (defaultRadioButton.IsChecked == true || fastRadioButton.IsChecked == true || superRadioButton.IsChecked == true))
                {
                    startButton.IsEnabled = true;
                }
                else
                {
                    startButton.IsEnabled = false;
                }
            }
        }

        private void mileageTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            EnableStartButton();
        }

        private void defaultRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            EnableStartButton();
        }

        private void fastRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            EnableStartButton();
        }

        private void superRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            EnableStartButton();
        }

        private void licensePlateListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;
            if (licensePlateListBox.SelectedIndex != -1)
            {
                chargeSessionsTextBlock.Text = licensePlate.ShowChargeSessions();
                mileageTextBox.Clear();
            }
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;
            Customer customer = (Customer)customerComboBox.SelectedItem;
            int.TryParse(mileageTextBox.Text, out int mileage);

            licensePlate.Mileage = mileage;

            int index = licensePlateListBox.SelectedIndex;

            FillLicensePlateListBox(customer);
            licensePlateListBox.SelectedIndex = index;

            startButton.IsEnabled = false;
            stopButton.IsEnabled = true;
            chargingImage.Visibility = Visibility.Visible;
            customerComboBox.IsEnabled = false;
            licensePlateListBox.IsEnabled = false;
            mileageTextBox.IsEnabled = false;
        }

        private void stopButton_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new();
            stopButton.IsEnabled = false;
            chargingImage.Visibility = Visibility.Hidden;
            int consumption = rnd.Next(40, 71);
            float price = CalculatePrice();

            ChargeSession session = new(DateTime.Now, consumption, price);
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;
            licensePlate.ChargeSessions.Add(session);
            chargeSessionsTextBlock.Text = licensePlate.ShowChargeSessions();
            customerComboBox.IsEnabled = true;
            licensePlateListBox.IsEnabled = true;
            mileageTextBox.IsEnabled = true;

        }

        public float CalculatePrice()
        {
            float price = 0;

            if(defaultRadioButton.IsChecked == true)
            {
                price = 0.40f;
            }
            else if(fastRadioButton.IsChecked == true)
            {
                price = 0.60f;
            }
            else if(superRadioButton.IsChecked == true)
            {
                price = 0.90f;
            }

            return price;
        }
    }
}