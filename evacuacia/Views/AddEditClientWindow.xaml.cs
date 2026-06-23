using System;
using System.Windows;

namespace evacuacia
{
    public partial class AddEditClientWindow : Window
    {
        private EvacuaciaContext _context;
        private Client _client;

        public AddEditClientWindow(Client client = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _client = client;

            if (client != null)
            {
                Title = "Редактирование клиента";
                LastNameBox.Text = client.LastName;
                FirstNameBox.Text = client.FirstName;
                MiddleNameBox.Text = client.MiddleName;
                PhoneBox.Text = client.Phone;
                EmailBox.Text = client.Email;
                if (client.BirthDate.HasValue)
                    BirthDatePicker.SelectedDate = client.BirthDate.Value;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        { 
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля: фамилия, имя, телефон", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             
            string phone = PhoneBox.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+7[0-9]{10}$"))
            {
                MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX (10 цифр после +7)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             
            string email = EmailBox.Text?.Trim();
            if (!string.IsNullOrEmpty(email) && !email.Contains("@") && !email.Contains("."))
            {
                MessageBox.Show("Введите корректный email (например, name@domain.ru)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             
            DateTime? birthDate = BirthDatePicker.SelectedDate;
            if (birthDate.HasValue)
            {
                if (birthDate.Value > DateTime.Today)
                {
                    MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (birthDate.Value < DateTime.Today.AddYears(-120))
                {
                    MessageBox.Show("Некорректная дата рождения", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                if (_client == null)
                {
                    _client = new Client
                    {
                        LastName = LastNameBox.Text.Trim(),
                        FirstName = FirstNameBox.Text.Trim(),
                        MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim(),
                        Phone = phone,
                        Email = string.IsNullOrWhiteSpace(email) ? null : email,
                        BirthDate = birthDate
                    };
                    _context.Clients.Add(_client);
                }
                else
                {
                    _client.LastName = LastNameBox.Text.Trim();
                    _client.FirstName = FirstNameBox.Text.Trim();
                    _client.MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim();
                    _client.Phone = phone;
                    _client.Email = string.IsNullOrWhiteSpace(email) ? null : email;
                    _client.BirthDate = birthDate;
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