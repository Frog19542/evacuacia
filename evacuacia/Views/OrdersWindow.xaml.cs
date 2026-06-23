using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class OrdersWindow : Window
    {
        private EvacuaciaContext _context;

        public OrdersWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => LoadOrders();

        private void LoadOrders()
        {
            try
            {
                var orders = _context.Orders
                    .Include(o => o.EvacuationRequest)
                        .ThenInclude(er => er.Client)
                    .Include(o => o.EvacuationRequest)
                        .ThenInclude(er => er.Vehicle)
                    .OrderByDescending(o => o.CreatedDate)
                    .ToList();
                OrdersDataGrid.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditOrderWindow();
            if (addWindow.ShowDialog() == true)
                LoadOrders();
        }

        private void OrdersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                var editWindow = new AddEditOrderWindow(selectedOrder);
                if (editWindow.ShowDialog() == true)
                    LoadOrders();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _context = new EvacuaciaContext();
            LoadOrders();
        }

        private void ShowInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                var invoiceWindow = new InvoiceWindow(selectedOrder.Id);
                invoiceWindow.Owner = this;
                invoiceWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заказ.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersDataGrid.SelectedItem as Order;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить заказ №{selected.OrderNumber}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                var orderServices = _context.OrderServices.Where(os => os.OrderId == selected.Id).ToList();
                if (orderServices.Any())
                {
                    _context.OrderServices.RemoveRange(orderServices);
                    _context.SaveChanges();
                }

                _context.Orders.Remove(selected);
                _context.SaveChanges();
                LoadOrders();
                MessageBox.Show("Заказ удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}