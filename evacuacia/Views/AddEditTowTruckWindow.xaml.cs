using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace evacuacia
{
    public partial class AddEditTowTruckWindow : Window
    {
        private EvacuaciaContext _context;
        private TowTruck _towTruck;

        public AddEditTowTruckWindow(TowTruck towTruck = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _towTruck = towTruck;

            StorageLocationCombo.ItemsSource = _context.StorageLocations.ToList();

            if (towTruck != null)
            {
                Title = "Редактирование эвакуатора";
                ModelBox.Text = towTruck.Model;
                CapacityBox.Text = towTruck.CapacityKg.ToString();
                PlatformTypeCombo.SelectedItem = PlatformTypeCombo.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == towTruck.PlatformType);
                LicensePlateBox.Text = towTruck.LicensePlate;
                StatusCombo.SelectedItem = StatusCombo.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == towTruck.Status);
                StorageLocationCombo.SelectedValue = towTruck.StorageLocationId;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ModelBox.Text) || !int.TryParse(CapacityBox.Text, out int capacity) ||
                PlatformTypeCombo.SelectedItem == null || string.IsNullOrWhiteSpace(LicensePlateBox.Text) ||
                StatusCombo.SelectedItem == null || StorageLocationCombo.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля корректно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CapacityBox.Text, out capacity) || capacity <= 0)
            {
                MessageBox.Show("Грузоподъемность должна быть положительным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             
            string licensePlate = LicensePlateBox.Text.Trim();
            if (licensePlate.Length > 15)
            {
                MessageBox.Show("Госномер не может быть длиннее 15 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                if (_towTruck == null)
                {
                    _towTruck = new TowTruck
                    {
                        Model = ModelBox.Text.Trim(),
                        CapacityKg = capacity,
                        PlatformType = ((ComboBoxItem)PlatformTypeCombo.SelectedItem).Content.ToString(),
                        LicensePlate = LicensePlateBox.Text.Trim(),
                        Status = ((ComboBoxItem)StatusCombo.SelectedItem).Content.ToString(),
                        StorageLocationId = (int)StorageLocationCombo.SelectedValue
                    };
                    _context.TowTrucks.Add(_towTruck);
                }
                else
                {
                    _towTruck.Model = ModelBox.Text.Trim();
                    _towTruck.CapacityKg = capacity;
                    _towTruck.PlatformType = ((ComboBoxItem)PlatformTypeCombo.SelectedItem).Content.ToString();
                    _towTruck.LicensePlate = LicensePlateBox.Text.Trim();
                    _towTruck.Status = ((ComboBoxItem)StatusCombo.SelectedItem).Content.ToString();
                    _towTruck.StorageLocationId = (int)StorageLocationCombo.SelectedValue; 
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