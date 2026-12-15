using Charging_Station_2.Models;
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

namespace Charging_Station_2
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

            foreach (Customer customer in _customers)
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

        public void FillLicensePlateListBox()
        {
            licensePlateListBox.Items.Clear();

            Customer customer = (Customer)customerComboBox.SelectedItem;

            foreach (LicensePlate licensePlate in _licensePlates)
            {
                if (customer.Id == licensePlate.Customer.Id)
                {
                    licensePlateListBox.Items.Add(licensePlate);
                }
            }
        }

        public void customerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FillLicensePlateListBox();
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
            else
            {
                startButton.IsEnabled = false;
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
            mileageTextBox.IsEnabled = true;
            mileageTextBox.Clear();
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;

            if(licensePlateListBox.SelectedIndex != -1)
            {
                chargeSessionsTextBlock.Text = licensePlate.ShowChargeSessions();
            }
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;
            int index = licensePlateListBox.SelectedIndex;

            licensePlate.Mileage = Convert.ToInt32(mileageTextBox.Text);
            FillLicensePlateListBox();
            licensePlateListBox.SelectedIndex = index;

            startButton.IsEnabled = false;
            endButton.IsEnabled = true;
            chargingImage.Visibility = Visibility.Visible;
            customerComboBox.IsEnabled = false;
            licensePlateListBox.IsEnabled = false;
            mileageTextBox.IsEnabled = false;
        }

        private void endButton_Click(object sender, RoutedEventArgs e)
        {
            LicensePlate licensePlate = (LicensePlate)licensePlateListBox.SelectedItem;

            endButton.IsEnabled = false;
            chargingImage.Visibility = Visibility.Hidden;

            Random rnd = new();
            int consumption = rnd.Next(40, 71);
            float price = CalculatePrice();

            ChargeSession session = new(DateTime.Now, consumption, price);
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