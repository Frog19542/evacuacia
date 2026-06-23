using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace evacuacia.Windows
{
    public partial class ClientsWindow : Window
    {
        private EvacuaciaContext _context;

        public ClientsWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {

                var clients = _context.Clients
                    .Include(c => c.Vehicles)
                    .Include(c => c.EvacuationRequests)
                    .OrderBy(c => c.LastName)
                    .ToList();

                ClientsDataGrid.ItemsSource = clients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditClientWindow();
            if (addWindow.ShowDialog() == true)
                LoadClients();  
        }

        private void ClientsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client selected)
            {
                var editWindow = new AddEditClientWindow(selected);
                if (editWindow.ShowDialog() == true)
                    LoadClients();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context.SaveChanges();
            _context = new EvacuaciaContext();
            LoadClients();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var selected = ClientsDataGrid.SelectedItem as Client;
            if (selected == null)
            {
                MessageBox.Show("Выберите клиента для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool hasVehicles = _context.Vehicles.Any(v => v.ClientId == selected.Id);
            bool hasRequests = _context.EvacuationRequests.Any(r => r.ClientId == selected.Id);
            if (hasVehicles || hasRequests)
            {
                MessageBox.Show("Нельзя удалить клиента, у которого есть транспортные средства или заявки.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить клиента {selected.FullName}?\nЭто действие необратимо.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _context.Clients.Remove(selected);
                _context.SaveChanges();
                LoadClients();
                MessageBox.Show("Клиент удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}