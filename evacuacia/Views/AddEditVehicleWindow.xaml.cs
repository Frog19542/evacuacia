using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class AddEditVehicleWindow : Window
    {
        private EvacuaciaContext _context;
        private Vehicle _vehicle;
        private bool _isNewVehicle;

        public AddEditVehicleWindow(Vehicle vehicle = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();

            // Определяем режим: создание нового или редактирование существующего
            _isNewVehicle = (vehicle == null);

            if (_isNewVehicle)
            {
                _vehicle = new Vehicle();
                Title = "Добавление транспортного средства";
            }
            else
            {
                _vehicle = vehicle;
                Title = "Редактирование транспортного средства";
            }

            LoadComboBoxes();
            LoadDataToForm();
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Загружаем типы ТС
                VehicleTypeCombo.ItemsSource = _context.VehicleTypes
                    .OrderBy(t => t.TypeName)
                    .ToList();

                // Загружаем клиентов
                ClientCombo.ItemsSource = _context.Clients
                    .OrderBy(c => c.LastName)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDataToForm()
        {
            if (_vehicle == null) return;

            // Заполняем текстовые поля
            BrandBox.Text = _vehicle.Brand;
            ModelBox.Text = _vehicle.Model;
            VinBox.Text = _vehicle.Vin;
            LicensePlateBox.Text = _vehicle.LicensePlate;
            ColorBox.Text = _vehicle.Color;

            // Выбираем значения в ComboBox
            // Важно: ItemsSource должен быть загружен перед этим
            if (VehicleTypeCombo.ItemsSource != null)
            {
                var selectedType = ((System.Collections.IEnumerable)VehicleTypeCombo.ItemsSource)
                    .Cast<VehicleType>()
                    .FirstOrDefault(t => t.Id == _vehicle.VehicleTypeId);

                if (selectedType != null)
                    VehicleTypeCombo.SelectedItem = selectedType;
            }

            if (ClientCombo.ItemsSource != null)
            {
                var selectedClient = ((System.Collections.IEnumerable)ClientCombo.ItemsSource)
                    .Cast<Client>()
                    .FirstOrDefault(c => c.Id == _vehicle.ClientId);

                if (selectedClient != null)
                    ClientCombo.SelectedItem = selectedClient;
            }
        }

        private void LicensePlateBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Автоматически переводим в верхний регистр при вводе
            if (LicensePlateBox.Text.Length > 0)
            {
                int caretIndex = LicensePlateBox.SelectionStart;
                string upperText = LicensePlateBox.Text.ToUpper();

                if (LicensePlateBox.Text != upperText)
                {
                    LicensePlateBox.Text = upperText;
                    LicensePlateBox.SelectionStart = caretIndex; // Сохраняем позицию курсора
                }
            }
        }
        
        private bool IsValidLicensePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return false;
            return Regex.IsMatch(plate, @"^[АВЕКМНОРСТУХ]\d{3}[АВЕКМНОРСТУХ]{2}\d{2,3}$");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // 1. Базовая валидация
            if (string.IsNullOrWhiteSpace(BrandBox.Text) ||
                string.IsNullOrWhiteSpace(ModelBox.Text) ||
                string.IsNullOrWhiteSpace(LicensePlateBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Марка, Модель, Госномер.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (VehicleTypeCombo.SelectedItem == null || ClientCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите Тип ТС и Клиента из списков.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Форматирование и проверка госномера
            string rawPlate = LicensePlateBox.Text.Trim();
            if (!IsValidLicensePlate(rawPlate))
            {
                MessageBox.Show("Неверный формат госномера!\nПример: А123ВС77", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string plate = rawPlate.ToUpper();

            // 3. Проверка на дубликат (игнорируем текущую машину при редактировании)
            bool isDuplicate = _context.Vehicles.Any(v =>
                v.LicensePlate == plate &&
                v.Id != _vehicle.Id);

            if (isDuplicate)
            {
                MessageBox.Show($"ТС с госномером {plate} уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 4. Заполнение объекта данными
            _vehicle.Brand = BrandBox.Text.Trim();
            _vehicle.Model = ModelBox.Text.Trim();
            _vehicle.Vin = string.IsNullOrWhiteSpace(VinBox.Text) ? null : VinBox.Text.Trim();
            _vehicle.LicensePlate = plate;
            _vehicle.Color = string.IsNullOrWhiteSpace(ColorBox.Text) ? null : ColorBox.Text.Trim();

            // Устанавливаем ID из выбранных элементов
            _vehicle.VehicleTypeId = (VehicleTypeCombo.SelectedItem as VehicleType)?.Id ?? 0;
            _vehicle.ClientId = (ClientCombo.SelectedItem as Client)?.Id ?? 0;

            try
            {
                if (_isNewVehicle)
                {
                    _context.Vehicles.Add(_vehicle);
                }
                else
                {
                    _context.Vehicles.Update(_vehicle);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка БД: {dbEx.InnerException?.Message ?? dbEx.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}