using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class AddEditOrderWindow : Window
    {
        private EvacuaciaContext _context;
        private Order _order;
        private bool _isNewOrder;
        private List<OrderService> _orderServices;

        public AddEditOrderWindow(Order order = null)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _isNewOrder = (order == null);
            _order = order ?? new Order();
            _orderServices = new List<OrderService>();

            LoadData();
        }

        private void LoadData()
        {
            var requests = _context.EvacuationRequests
                .AsNoTracking()
                .Include(r => r.Client)
                .Include(r => r.Vehicle)
                .Include(r => r.RequestStatus)
                .ToList();

            List<dynamic> comboItems;

            if (_isNewOrder)
            {
                comboItems = requests
                    .Where(r => !_context.Orders.Any(o => o.RequestId == r.Id))
                    .Select(r => new
                    {
                        Id = r.Id,
                        RequestInfo = $"{r.RequestNumber} - {r.Client.FullName} ({r.Vehicle?.LicensePlate ?? "—"})"
                    })
                    .Cast<dynamic>()
                    .ToList();
            }
            else
            {
                var currentRequest = requests.FirstOrDefault(r => r.Id == _order.RequestId);
                comboItems = new List<dynamic>();
                if (currentRequest != null)
                {
                    comboItems.Add(new
                    {
                        Id = currentRequest.Id,
                        RequestInfo = $"{currentRequest.RequestNumber} - {currentRequest.Client.FullName} ({currentRequest.Vehicle?.LicensePlate ?? "—"})"
                    });
                }
            }

            RequestCombo.ItemsSource = comboItems;

            if (!_isNewOrder)
            {
                OrderNumberBox.Text = _order.OrderNumber;

                try
                {
                    if (_order.CreatedDate != default && _order.CreatedDate != null)
                    {
                        var createdDate = _order.CreatedDate;

                        if (createdDate.Kind == DateTimeKind.Unspecified)
                        {
                            createdDate = DateTime.SpecifyKind(createdDate, DateTimeKind.Utc);
                        }
                        else if (createdDate.Kind == DateTimeKind.Local)
                        {
                            createdDate = createdDate.ToUniversalTime();
                        }

                        CreatedDatePicker.SelectedDate = createdDate.Date;
                    }
                    else
                    {
                        CreatedDatePicker.SelectedDate = DateTime.Today;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке даты: {ex.Message}", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    CreatedDatePicker.SelectedDate = DateTime.Today;
                }

                if (!string.IsNullOrEmpty(_order.PaymentStatus))
                {
                    var statusItem = PaymentStatusCombo.Items.Cast<ComboBoxItem>()
                        .FirstOrDefault(i => i.Content.ToString() == _order.PaymentStatus);
                    if (statusItem != null)
                        PaymentStatusCombo.SelectedItem = statusItem;
                }

                try
                {
                    _orderServices = _context.OrderServices
                        .AsNoTracking()
                        .Include(os => os.Service)
                        .Where(os => os.OrderId == _order.Id)
                        .ToList();

                    foreach (var os in _orderServices)
                    {
                        if (os.Service == null)
                        {
                            os.Service = _context.Services
                                .AsNoTracking()
                                .FirstOrDefault(s => s.Id == os.ServiceId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    _orderServices = new List<OrderService>();
                }

                if (comboItems.Any())
                {
                    var requestItem = comboItems.FirstOrDefault(r => r.Id == _order.RequestId);
                    if (requestItem != null)
                        RequestCombo.SelectedItem = requestItem;
                }
            }
            else
            {
                CreatedDatePicker.SelectedDate = DateTime.Today;
                PaymentStatusCombo.SelectedIndex = 0;
            }

            UpdateServicesGrid();
            CalculateTotal();
        }
        private void RequestCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RequestCombo.SelectedItem != null && _isNewOrder)
            {
                dynamic selected = RequestCombo.SelectedItem;
                string year = DateTime.Today.Year.ToString();
                string prefix = $"ORD-{year}-";

                var ordersThisYear = _context.Orders
                    .Where(o => o.OrderNumber.StartsWith(prefix))
                    .ToList();

                int maxNum = ordersThisYear.Any()
                    ? ordersThisYear.Max(o => int.Parse(o.OrderNumber.Substring(prefix.Length)))
                    : 0;

                OrderNumberBox.Text = $"{prefix}{maxNum + 1:D3}";
            }
        }
        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            var servicesWindow = new SelectServiceWindow(_context);
            if (servicesWindow.ShowDialog() == true && servicesWindow.SelectedService != null)
            {
                var selectedService = servicesWindow.SelectedService;
                var fullService = _context.Services
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Id == selectedService.Id);

                if (fullService != null)
                {
                    var orderService = new OrderService
                    {
                        ServiceId = fullService.Id,
                        Quantity = 1,
                        PricePerUnit = fullService.Price
                    };

                    _orderServices.Add(orderService);
                    UpdateServicesGrid();
                    CalculateTotal();
                }
            }
        }
        private void RemoveService_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedItem = ServicesDataGrid.SelectedItem;

            if (selectedItem is OrderService selectedService)
            {
                _orderServices.Remove(selectedService);
            }
            else
            {
                var serviceIdProp = selectedItem.GetType().GetProperty("ServiceId");
                if (serviceIdProp != null)
                {
                    var serviceId = Convert.ToInt32(serviceIdProp.GetValue(selectedItem));
                    var orderService = _orderServices.FirstOrDefault(os => os.ServiceId == serviceId);
                    if (orderService != null)
                        _orderServices.Remove(orderService);
                }
            }

            UpdateServicesGrid();
            CalculateTotal();
        }
        private void UpdateServicesGrid()
        {
            var servicesForDisplay = new List<object>();

            foreach (var os in _orderServices)
            {
                var service = os.Service ?? _context.Services
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Id == os.ServiceId);

                servicesForDisplay.Add(new
                {
                    os.ServiceId,
                    os.OrderId,
                    os.Quantity,
                    os.PricePerUnit,
                    Total = os.Quantity * os.PricePerUnit,
                    ServiceName = service?.ServiceName ?? "Неизвестно"
                });
            }

            ServicesDataGrid.ItemsSource = null;
            ServicesDataGrid.ItemsSource = servicesForDisplay;
        }
        private void CalculateTotal()
        {
            decimal total = _orderServices.Sum(os => os.Quantity * os.PricePerUnit);
            TotalAmountText.Text = $"{total:N2} ₽";
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (RequestCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_orderServices.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну услугу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!CreatedDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                dynamic selectedRequest = RequestCombo.SelectedItem;
                int requestId = selectedRequest.Id;

                using var transaction = _context.Database.BeginTransaction();

                if (_isNewOrder)
                {
                    _order.OrderNumber = OrderNumberBox.Text; 
                    _order.CreatedDate = DateTime.SpecifyKind(
                        CreatedDatePicker.SelectedDate.Value.Date,
                        DateTimeKind.Utc);
                    _order.PaymentStatus = ((ComboBoxItem)PaymentStatusCombo.SelectedItem)?.Content.ToString() ?? "PENDING";
                    _order.TotalAmount = _orderServices.Sum(os => os.Quantity * os.PricePerUnit);
                    _order.RequestId = requestId;

                    _context.Orders.Add(_order);
                    _context.SaveChanges();

                    foreach (var os in _orderServices)
                    {
                        _context.OrderServices.Add(new OrderService
                        {
                            OrderId = _order.Id,
                            ServiceId = os.ServiceId,
                            Quantity = os.Quantity,
                            PricePerUnit = os.PricePerUnit
                        });
                    }
                    _context.SaveChanges();
                }
                else
                {
                    _order.CreatedDate = DateTime.SpecifyKind(
                        CreatedDatePicker.SelectedDate.Value.Date,
                        DateTimeKind.Utc);
                    _order.PaymentStatus = ((ComboBoxItem)PaymentStatusCombo.SelectedItem)?.Content.ToString() ?? "PENDING";
                    _order.TotalAmount = _orderServices.Sum(os => os.Quantity * os.PricePerUnit);

                    _context.Entry(_order).State = EntityState.Modified;
                    _context.SaveChanges();

                    var existingServices = _context.OrderServices
                        .Where(os => os.OrderId == _order.Id)
                        .ToList();
                    _context.OrderServices.RemoveRange(existingServices);
                    _context.SaveChanges();

                    foreach (var os in _orderServices)
                    {
                        _context.OrderServices.Add(new OrderService
                        {
                            OrderId = _order.Id,
                            ServiceId = os.ServiceId,
                            Quantity = os.Quantity,
                            PricePerUnit = os.PricePerUnit
                        });
                    }
                    _context.SaveChanges();
                }

                transaction.Commit();
                DialogResult = true;
                Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка БД: {dbEx.InnerException?.Message ?? dbEx.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}