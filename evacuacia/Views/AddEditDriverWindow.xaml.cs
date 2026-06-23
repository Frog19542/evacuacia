using System;
using System.Linq;
using System.Windows;

namespace evacuacia
{
    public partial class AddEditDriverWindow : Window
    {
        private EvacuaciaContext _context;
        private Driver _driver;

        public AddEditDriverWindow(Driver driver = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _driver = driver;

            TowTruckCombo.ItemsSource = _context.TowTrucks.ToList();

            if (driver != null)
            {
                Title = "Редактирование водителя";
                LastNameBox.Text = driver.LastName;
                FirstNameBox.Text = driver.FirstName;
                MiddleNameBox.Text = driver.MiddleName;
                LicenseBox.Text = driver.DriverLicense;
                PhoneBox.Text = driver.Phone;
                TowTruckCombo.SelectedValue = driver.TowTruckId;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LicenseBox.Text) || string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                TowTruckCombo.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string phone = PhoneBox.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+7[0-9]{10}$"))
            {
                MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string license = LicenseBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(license) || license.Length > 20)
            {
                MessageBox.Show("Водительское удостоверение обязательно и не длиннее 20 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                if (_driver == null)
                {
                    _driver = new Driver
                    {
                        LastName = LastNameBox.Text.Trim(),
                        FirstName = FirstNameBox.Text.Trim(),
                        MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim(),
                        DriverLicense = LicenseBox.Text.Trim(),
                        Phone = PhoneBox.Text.Trim(),
                        TowTruckId = (int)TowTruckCombo.SelectedValue
                    };
                    _context.Drivers.Add(_driver);
                }
                else
                {
                    _driver.LastName = LastNameBox.Text.Trim();
                    _driver.FirstName = FirstNameBox.Text.Trim();
                    _driver.MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim();
                    _driver.DriverLicense = LicenseBox.Text.Trim();
                    _driver.Phone = PhoneBox.Text.Trim();
                    _driver.TowTruckId = (int)TowTruckCombo.SelectedValue; 
                }
                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}