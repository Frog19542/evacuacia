using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{ 
    public class InvoiceServiceItem
    {
        public string ServiceName { get; set; }
        public decimal Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal Total { get; set; }
    }

    public partial class InvoiceWindow : Window
    {
        private EvacuaciaContext _context;
        private int _orderId;
        private Order _order;

        public InvoiceWindow(int orderId)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _orderId = orderId;
            LoadInvoice();
        }

        private void LoadInvoice()
        {
            try
            {
                _order = _context.Orders
                    .Include(o => o.EvacuationRequest)
                        .ThenInclude(er => er.Client)
                    .Include(o => o.EvacuationRequest)
                        .ThenInclude(er => er.Vehicle)
                    .Include(o => o.EvacuationRequest)
                        .ThenInclude(er => er.EvacuationReason)
                    .Include(o => o.OrderServices)
                        .ThenInclude(os => os.Service)
                    .FirstOrDefault(o => o.Id == _orderId);

                if (_order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                var request = _order.EvacuationRequest; 

                InvoiceNumberText.Text = _order.OrderNumber;
                InvoiceDateText.Text = _order.CreatedDate.ToString("dd.MM.yyyy");

                ClientInfoText.Text = $"{request.Client.LastName} {request.Client.FirstName} {request.Client.MiddleName}".Trim();
                ClientPhoneText.Text = request.Client.Phone;

                VehicleInfoText.Text = $"{request.Vehicle.Brand} {request.Vehicle.Model}";
                LicensePlateText.Text = request.Vehicle.LicensePlate;

                RequestNumberText.Text = request.RequestNumber;
                RequestDateText.Text = request.CreatedDatetime.ToString("dd.MM.yyyy HH:mm");
                ReasonText.Text = request.EvacuationReason?.ReasonName;
                PickupAddressText.Text = request.PickupAddress;
                DeliveryAddressText.Text = request.DeliveryAddress;

                var servicesList = _order.OrderServices.Select(os => new InvoiceServiceItem
                {
                    ServiceName = os.Service.ServiceName,
                    Quantity = os.Quantity,
                    PricePerUnit = os.PricePerUnit,
                    Total = os.Total
                }).ToList();

                ServicesGrid.ItemsSource = servicesList;

                decimal computedTotal = servicesList.Sum(s => s.Total);
                TotalAmountText.Text = computedTotal.ToString("C", CultureInfo.GetCultureInfo("ru-RU"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки счёта: {ex.Message}\n\nВнутренняя ошибка: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
         
        private void Print_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(InvoiceContent, "Счёт на оплату");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}