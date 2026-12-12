using Registratie.Models;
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

namespace Registratie
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitScreen();
            LoadOlodsInListBox();
        }

        private List<Olod> CreateOlodList()
        {
            return new List<Olod>()
    {
        new Olod() {
            Name = "C# Essentials",
            Credits = 7
        },
        new Olod() {
            Name = "C# Advanced",
            Credits = 6
        },
        new Olod() {
            Name = "C# Web1",
            Credits = 7
        },
        new Olod() {
            Name = "C# Mobile",
            Credits = 6
        },
        new Olod() {
            Name = "C# Web2",
            Credits = 4
        },
    };
        }

        private void LoadOlodsInListBox()
        {
            List<Olod> olods = CreateOlodList();

            foreach (Olod olod in olods)
            {
                olodListBox.Items.Add(olod);
            }

        }

        private void olodListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int totalCredits = 0;
            foreach(Olod item in olodListBox.SelectedItems)
            {
                totalCredits += item.Credits;
            }
            creditsTextBlock.Text = totalCredits.ToString();
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Voer een naam in");
                return;
            }
            if(birthdayPicker.SelectedDate == null)
            {
                MessageBox.Show("Geef een geboortedatum in");
                return;
            }
            if(mRadioButton.IsChecked == false && vRadioButton.IsChecked == false && xRadioButton.IsChecked == false)
            {
                MessageBox.Show("Kies een geslacht");
                return;
            }
            if(secundaryCheckBox.IsChecked == false && higherCheckBox.IsChecked == false)
            {
                MessageBox.Show("Vink een diploma aan");
                return;
            }
            if(olodListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Selecteer minstens 1 OLOD");
                return;
            }

            string name = nameTextBox.Text;
            DateTime birthDate = (DateTime)birthdayPicker.SelectedDate;
            char sex;
            
            if(mRadioButton.IsChecked == true)
            {
                sex = 'M';
            }
            else if(vRadioButton.IsChecked == true)
            {
                sex = 'V';
            }
            else
            {
                sex = 'X';
            }

            Student student = new Student() { Name = name, BirthDate = birthDate, Sex = sex };

            foreach(Olod olod in olodListBox.SelectedItems)
            {
                student.SubscribeTo(olod);
            }

            studentComboBox.Items.Add(student);
            InitScreen();
        }

        private void studentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (studentComboBox.SelectedIndex != -1)
            {
                Student student = (Student)studentComboBox.SelectedItem;
                string name = student.Name;
                DateTime birthDate = student.BirthDate;
                char sex = student.Sex;
                string olods = student.GetOlodSummary();

                studentTextBlock.Text = $"Naam: {name}\nGeboortedatum: {birthDate.ToLongDateString()}\nSex: {sex}\nOlods: {olods}";
            }
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (studentComboBox.SelectedIndex != -1)
            {
                studentComboBox.Items.Remove(studentComboBox.SelectedItem);
                InitScreen();
                studentTextBlock.Text = "";
            }
            else
            {
                MessageBox.Show("Selecteer een student om te verwijderen.");
            }

        }

        private void InitScreen()
        {
            nameTextBox.Clear();
            birthdayPicker.SelectedDate = null;
            mRadioButton.IsChecked = false;
            vRadioButton.IsChecked = false;
            xRadioButton.IsChecked = false;
            secundaryCheckBox.IsChecked = false;
            higherCheckBox.IsChecked = false;
            olodListBox.SelectedIndex = -1;
            nameTextBox.Focus();
        }
    }
}