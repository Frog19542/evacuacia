using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class StorageLocationsWindow : Window
    {
        private EvacuaciaContext _context;

        public StorageLocationsWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                var storages = _context.StorageLocations.OrderBy(s => s.Id).ToList();
                StorageGrid.ItemsSource = storages;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddStorage_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditStorageLocationWindow();
            if (addWindow.ShowDialog() == true)
                LoadData();
        }

        private void StorageGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (StorageGrid.SelectedItem is StorageLocation selectedStorage)
            {
                var editWindow = new AddEditStorageLocationWindow(selectedStorage);
                if (editWindow.ShowDialog() == true)
                    LoadData();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context = new EvacuaciaContext();
            LoadData();
        }

        private void DeleteStorage_Click(object sender, RoutedEventArgs e)
        {
            var selected = StorageGrid.SelectedItem as StorageLocation;
            if (selected == null)
            {
                MessageBox.Show("Выберите стоянку для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool hasTowTrucks = _context.TowTrucks.Any(t => t.StorageLocationId == selected.Id);
            bool hasRequests = _context.EvacuationRequests.Any(r => r.StorageLocationId == selected.Id);

            if (hasTowTrucks || hasRequests)
            {
                MessageBox.Show("Стоянка используется эвакуаторами или заявками. Удаление невозможно.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить стоянку \"{selected.StorageName}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _context.StorageLocations.Remove(selected);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show("Стоянка удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

    }
}