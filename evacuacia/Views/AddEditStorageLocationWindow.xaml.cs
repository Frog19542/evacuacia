using System;
using System.Windows;

namespace evacuacia
{
    public partial class AddEditStorageLocationWindow : Window
    {
        private EvacuaciaContext _context;
        private StorageLocation _storage;

        public AddEditStorageLocationWindow(StorageLocation storage = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _storage = storage;

            if (storage != null)
            {
                Title = "Редактирование штрафстоянки";
                NameBox.Text = storage.StorageName;
                AddressBox.Text = storage.Address;
                PhoneBox.Text = storage.Phone;
                PriceBox.Text = storage.StoragePricePerDay.ToString();
                CapacityBox.Text = storage.Capacity?.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(AddressBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text) || !decimal.TryParse(PriceBox.Text, out decimal price))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out price) || price < 0)
            {
                MessageBox.Show("Цена за сутки должна быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             
            string capacityText = CapacityBox.Text.Trim();
            if (!string.IsNullOrEmpty(capacityText))
            {
                if (!int.TryParse(capacityText, out int capacity) || capacity <= 0)
                {
                    MessageBox.Show("Вместимость должна быть положительным целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
             
            string phone = PhoneBox.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+7[0-9]{10}$"))
            {
                MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                if (_storage == null)
                {
                    _storage = new StorageLocation
                    {
                        StorageName = NameBox.Text.Trim(),
                        Address = AddressBox.Text.Trim(),
                        Phone = PhoneBox.Text.Trim(),
                        StoragePricePerDay = price,
                        Capacity = string.IsNullOrWhiteSpace(CapacityBox.Text) ? null : int.Parse(CapacityBox.Text)
                    };
                    _context.StorageLocations.Add(_storage);
                }
                else
                {
                    _storage.StorageName = NameBox.Text.Trim();
                    _storage.Address = AddressBox.Text.Trim();
                    _storage.Phone = PhoneBox.Text.Trim();
                    _storage.StoragePricePerDay = price;
                    _storage.Capacity = string.IsNullOrWhiteSpace(CapacityBox.Text) ? null : int.Parse(CapacityBox.Text); 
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