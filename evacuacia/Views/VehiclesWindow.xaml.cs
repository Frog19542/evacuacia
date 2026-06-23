using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using evacuacia.Models;

namespace evacuacia
{
    public partial class VehiclesWindow : Window
    {
        private EvacuaciaContext _context;

        public VehiclesWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => LoadVehicles();

        private void LoadVehicles()
        {
            try
            {
                var vehicles = _context.Vehicles
                    .Include(v => v.VehicleType)
                    .Include(v => v.Client)
                    .ToList();

                var result = new List<VehicleDisplay>();

                foreach (var v in vehicles)
                {
                    var activeRequest = _context.EvacuationRequests
                        .Include(r => r.RequestStatus)
                        .Include(r => r.StorageLocation)  
                        .FirstOrDefault(r => r.VehicleId == v.Id &&
                                           r.RequestStatus.StatusName != "Завершена" &&
                                           r.RequestStatus.StatusName != "Отменена");

                    result.Add(new VehicleDisplay
                    {
                        Id = v.Id,
                        Brand = v.Brand,
                        Model = v.Model,
                        Vin = v.Vin,
                        LicensePlate = v.LicensePlate,
                        Color = v.Color,
                        VehicleTypeName = v.VehicleType?.TypeName ?? "—",
                        ClientName = v.Client?.FullName ?? "—",
                        ClientPhone = v.Client?.Phone ?? "—",

                        CurrentStorageName = activeRequest?.StorageLocation?.StorageName ?? "Не на штрафстоянке",
                        StorageAddress = activeRequest?.StorageLocation?.Address ?? "—",
                        RequestStatus = activeRequest?.RequestStatus?.StatusName ?? "Свободен"
                    });
                }

                VehiclesDataGrid.ItemsSource = result.OrderBy(x => x.Brand).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                LoadVehicles();
                return;
            }
            try
            {
                var search = SearchTextBox.Text.ToLower();
                var vehicles = _context.Vehicles
                    .Include(v => v.VehicleType)
                    .Include(v => v.Client)
                    .Where(v => v.LicensePlate.ToLower().Contains(search) ||
                                v.Brand.ToLower().Contains(search) ||
                                v.Model.ToLower().Contains(search))
                    .ToList();

                var result = new List<VehicleDisplay>();
                foreach (var v in vehicles)
                {
                    var activeRequest = _context.EvacuationRequests
                        .Include(r => r.RequestStatus)
                        .Include(r => r.StorageLocation)
                        .FirstOrDefault(r => r.VehicleId == v.Id &&
                                           r.RequestStatus.StatusName != "Завершена" &&
                                           r.RequestStatus.StatusName != "Отменена");

                    result.Add(new VehicleDisplay
                    {
                        Id = v.Id,
                        Brand = v.Brand,
                        Model = v.Model,
                        Vin = v.Vin,
                        LicensePlate = v.LicensePlate,
                        Color = v.Color,
                        VehicleTypeName = v.VehicleType?.TypeName ?? "—",
                        ClientName = v.Client?.FullName ?? "—",
                        ClientPhone = v.Client?.Phone ?? "—",
                        CurrentStorageName = activeRequest?.StorageLocation?.StorageName ?? "Не на штрафстоянке",
                        StorageAddress = activeRequest?.StorageLocation?.Address ?? "—",
                        RequestStatus = activeRequest?.RequestStatus?.StatusName ?? "Свободен"
                    });
                }

                VehiclesDataGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddVehicle_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditVehicleWindow();
            if (addWindow.ShowDialog() == true)
                LoadVehicles();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context = new EvacuaciaContext();
            LoadVehicles();
        }

        private void VehiclesDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem is VehicleDisplay selected)
            {
                var vehicle = _context.Vehicles.Find(selected.Id);
                if (vehicle != null)
                {
                    var editWindow = new AddEditVehicleWindow(vehicle);
                    if (editWindow.ShowDialog() == true)
                        LoadVehicles();
                }
            }
        }

        private void DeleteVehicle_Click(object sender, RoutedEventArgs e)
        {
            var selected = VehiclesDataGrid.SelectedItem as VehicleDisplay;
            if (selected == null)
            {
                MessageBox.Show("Выберите ТС для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var vehicle = _context.Vehicles.Find(selected.Id);
            if (vehicle == null) return;

            bool hasRequests = _context.EvacuationRequests.Any(r => r.VehicleId == vehicle.Id);
            if (hasRequests)
            {
                MessageBox.Show("Нельзя удалить ТС, которое участвует в заявках.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить {vehicle.Brand} {vehicle.Model} (госномер {vehicle.LicensePlate})?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _context.Vehicles.Remove(vehicle);
                _context.SaveChanges();
                LoadVehicles();
                MessageBox.Show("ТС удалено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        } 

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}