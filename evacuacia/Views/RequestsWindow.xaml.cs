using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class RequestsWindow : Window
    {
        private EvacuaciaContext _context;

        public RequestsWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => LoadRequests();

        private void LoadRequests()
        {
            try
            {
                var requests = _context.EvacuationRequests
                    .Include(r => r.Client)
                    .Include(r => r.Vehicle)
                    .Include(r => r.RequestStatus)
                    .Include(r => r.EvacuationReason)
                    .Include(r => r.TowTruck)
                    .Include(r => r.StorageLocation)
                    .OrderByDescending(r => r.CreatedDatetime)
                    .ToList();

                RequestsDataGrid.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                LoadRequests();
                return;
            }

            try
            {
                var search = SearchTextBox.Text.ToLower();
                var requests = _context.EvacuationRequests
                    .Include(r => r.Client)
                    .Include(r => r.Vehicle)
                    .Include(r => r.RequestStatus)
                    .Include(r => r.TowTruck)
                    .Where(r => r.RequestNumber.ToLower().Contains(search) ||
                                r.Client.LastName.ToLower().Contains(search) ||
                                r.Client.Phone.Contains(search))
                    .OrderByDescending(r => r.CreatedDatetime)
                    .ToList();

                RequestsDataGrid.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddRequest_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditEvacuationRequestWindow();
            if (addWindow.ShowDialog() == true)
                LoadRequests();
        }

        private void RequestsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem is not EvacuationRequest selectedRequest)
            {
                MessageBox.Show("Выберите заявку для редактирования.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var editWindow = new AddEditEvacuationRequestWindow(selectedRequest.Id);

                if (editWindow.ShowDialog() == true)
                {
                    LoadRequests(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context = new EvacuaciaContext();
            LoadRequests();
        }

        private void DeleteRequest_Click(object sender, RoutedEventArgs e)
        {
            var selected = RequestsDataGrid.SelectedItem as EvacuationRequest;
            if (selected == null)
            {
                MessageBox.Show("Выберите заявку для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool hasOrder = _context.Orders.Any(o => o.RequestId == selected.Id);
            if (hasOrder)
            {
                MessageBox.Show("Нельзя удалить заявку, по которой уже создан заказ.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool hasHistory = _context.RequestHistories.Any(h => h.RequestId == selected.Id);
            if (hasHistory)
            {
                var res = MessageBox.Show("У заявки есть история изменений. Удалить вместе с историей?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res != MessageBoxResult.Yes) return;

                var historyToDelete = _context.RequestHistories.Where(h => h.RequestId == selected.Id);
                _context.RequestHistories.RemoveRange(historyToDelete);
            }

            var result = MessageBox.Show($"Удалить заявку №{selected.RequestNumber}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _context.EvacuationRequests.Remove(selected);
                _context.SaveChanges();
                LoadRequests();
                MessageBox.Show("Заявка удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.InnerException?.Message ?? ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem is not EvacuationRequest selectedRequest)
            {
                MessageBox.Show("Выберите заявку.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var order = _context.Orders.FirstOrDefault(o => o.RequestId == selectedRequest.Id);
            if (order != null)
            {
                var invoiceWindow = new InvoiceWindow(order.Id);
                invoiceWindow.Owner = this;
                invoiceWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Для данной заявки ещё не создан заказ.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}