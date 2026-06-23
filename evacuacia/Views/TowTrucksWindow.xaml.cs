using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using evacuacia.Models;

namespace evacuacia.Windows
{
    public partial class TowTrucksWindow : Window
    {
        private EvacuaciaContext _context;

        public TowTrucksWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                var towTrucks = _context.TowTrucks
                    .Include(t => t.StorageLocation)
                    .Include(t => t.Driver)
                    .Include(t => t.EvacuationRequests)
                    .ThenInclude(r => r.RequestStatus)
                    .ToList();

                var result = new List<TowTruckDisplay>();

                foreach (var t in towTrucks)
                {
                    string statusDisplay;
                    string statusColor;

                    if (t.Status == "AVAILABLE")
                    {
                        statusDisplay = "Свободен";
                        statusColor = "#27AE60";
                    }
                    else if (t.Status == "ON_MISSION")
                    {
                        statusDisplay = "В работе";
                        statusColor = "#E67E22";
                    }
                    else if (t.Status == "MAINTENANCE")
                    {
                        statusDisplay = "Ремонт";
                        statusColor = "#95A5A6";
                    }
                    else
                    {
                        statusDisplay = "Неизвестно";
                        statusColor = "#7F8C8D";
                    }

                    int missionCount = 0;
                    if (t.EvacuationRequests != null)
                    {
                        missionCount = t.EvacuationRequests.Count(r =>
                            r.RequestStatus != null &&
                            r.RequestStatus.StatusName != "Завершена" &&
                            r.RequestStatus.StatusName != "Отменена");
                    }

                    result.Add(new TowTruckDisplay
                    {
                        Id = t.Id,
                        Model = t.Model,
                        LicensePlate = t.LicensePlate,
                        CapacityKg = t.CapacityKg,
                        PlatformType = t.PlatformType,
                        Status = statusDisplay,
                        StatusColor = statusColor,
                        StorageName = t.StorageLocation?.StorageName ?? "—",
                        DriverName = t.Driver != null ? $"{t.Driver.LastName} {t.Driver.FirstName}" : "Нет водителя",
                        MissionCount = missionCount
                    });
                }

                TowTrucksDataGrid.ItemsSource = result.OrderBy(x => x.Model).ToList();
                LoadDrivers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDrivers()
        {
            try
            {
                var drivers = _context.Drivers
                    .Include(d => d.TowTruck)
                    .ToList();

                var result = new List<DriverDisplay>();

                foreach (var d in drivers)
                {
                    result.Add(new DriverDisplay
                    {
                        Id = d.Id,
                        LastName = d.LastName,
                        FirstName = d.FirstName,
                        MiddleName = d.MiddleName,
                        DriverLicense = d.DriverLicense,
                        Phone = d.Phone,
                        TowTruckModel = d.TowTruck?.Model ?? "Не назначен",
                        TowTruckPlate = d.TowTruck?.LicensePlate ?? "—"
                    });
                }

                DriversDataGrid.ItemsSource = result.OrderBy(x => x.LastName).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки водителей: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddTowTruck_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditTowTruckWindow();
            if (addWindow.ShowDialog() == true)
                LoadData();
        }

        private void TowTrucksDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TowTrucksDataGrid.SelectedItem is TowTruckDisplay selected)
            {
                var towTruck = _context.TowTrucks.Find(selected.Id);
                if (towTruck != null)
                {
                    var editWindow = new AddEditTowTruckWindow(towTruck);
                    if (editWindow.ShowDialog() == true)
                        LoadData();
                }
            }
        }

        private void DeleteTowTruck_Click(object sender, RoutedEventArgs e)
        {
            var selected = TowTrucksDataGrid.SelectedItem as TowTruckDisplay;
            if (selected == null)
            {
                MessageBox.Show("Выберите эвакуатор для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var towTruck = _context.TowTrucks.Find(selected.Id);
            if (towTruck == null) return;

            bool hasDriver = _context.Drivers.Any(d => d.TowTruckId == towTruck.Id);
            bool hasRequests = _context.EvacuationRequests.Any(r => r.TowTruckId == towTruck.Id);

            if (hasDriver || hasRequests)
            {
                MessageBox.Show("Нельзя удалить эвакуатор, к которому привязан водитель или есть активные заявки.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить эвакуатор {towTruck.Model} (госномер {towTruck.LicensePlate})?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _context.TowTrucks.Remove(towTruck);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show("Эвакуатор удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddDriver_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditDriverWindow();
            if (addWindow.ShowDialog() == true)
                LoadDrivers();
        }

        private void DriversDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is DriverDisplay selected)
            {
                var driver = _context.Drivers.Find(selected.Id);
                if (driver != null)
                {
                    var editWindow = new AddEditDriverWindow(driver);
                    if (editWindow.ShowDialog() == true)
                        LoadDrivers();
                }
            }
        }

        private void DeleteDriver_Click(object sender, RoutedEventArgs e)
        {
            var selected = DriversDataGrid.SelectedItem as DriverDisplay;
            if (selected == null)
            {
                MessageBox.Show("Выберите водителя для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var driver = _context.Drivers.Find(selected.Id);
            if (driver == null) return;

            bool hasActiveRequests = _context.EvacuationRequests
                .Include(r => r.RequestStatus)
                .Any(r => r.TowTruckId == driver.TowTruckId &&
                         r.RequestStatus != null &&
                         r.RequestStatus.StatusName != "Завершена" &&
                         r.RequestStatus.StatusName != "Отменена");

            if (hasActiveRequests)
            {
                MessageBox.Show("Нельзя удалить водителя, у которого есть активные заявки.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить водителя {driver.LastName} {driver.FirstName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                if (driver.TowTruckId != null)
                {
                    var towTruck = _context.TowTrucks.Find(driver.TowTruckId);
                    if (towTruck != null)
                    {
                        towTruck.Status = "AVAILABLE";
                    }
                }

                _context.Drivers.Remove(driver);
                _context.SaveChanges();
                LoadDrivers();
                LoadData();
                MessageBox.Show("Водитель удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context.SaveChanges();
            _context = new EvacuaciaContext();
            LoadData();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}