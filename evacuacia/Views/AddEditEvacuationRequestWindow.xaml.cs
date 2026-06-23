using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace evacuacia
{
    public partial class AddEditEvacuationRequestWindow : Window
    {
        private EvacuaciaContext _context;
        private EvacuationRequest _request;
        private int _requestId;

        public AddEditEvacuationRequestWindow(int requestId = 0)
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
            _requestId = requestId;

            LoadComboBoxes();

            if (requestId > 0)
            {
                Title = "Редактирование заявки";
                LoadRequestData();
            }
            else
            {
                Title = "Новая заявка";
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                ClientCombo.ItemsSource = _context.Clients.ToList();
                VehicleCombo.ItemsSource = _context.Vehicles.Include(v => v.Client).ToList();
                ReasonCombo.ItemsSource = _context.EvacuationReasons.ToList();
                StatusCombo.ItemsSource = _context.RequestStatuses.ToList();
                TowTruckCombo.ItemsSource = _context.TowTrucks.Include(t => t.Driver).ToList();
                StorageCombo.ItemsSource = _context.StorageLocations.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}");
            }
        }

        private void LoadRequestData()
        {
            try
            {
                _request = _context.EvacuationRequests
                    .Include(r => r.Client)
                    .Include(r => r.Vehicle)
                    .Include(r => r.EvacuationReason)
                    .Include(r => r.RequestStatus)
                    .Include(r => r.TowTruck)
                    .Include(r => r.StorageLocation)
                    .FirstOrDefault(r => r.Id == _requestId);

                if (_request == null)
                {
                    MessageBox.Show("Заявка не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                ClientCombo.SelectedValue = _request.ClientId;
                VehicleCombo.SelectedValue = _request.VehicleId;
                ReasonCombo.SelectedValue = _request.ReasonId;
                StatusCombo.SelectedValue = _request.StatusId;
                TowTruckCombo.SelectedValue = _request.TowTruckId;
                StorageCombo.SelectedValue = _request.StorageLocationId;
                PickupBox.Text = _request.PickupAddress;
                DeliveryBox.Text = _request.DeliveryAddress;
                DistanceBox.Text = _request.DistanceKm?.ToString();
                PriorityCombo.SelectedItem = PriorityCombo.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == _request.Priority);
                NotesBox.Text = _request.Notes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заявки: {ex.Message}");
                Close();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ClientCombo.SelectedValue == null || VehicleCombo.SelectedValue == null ||
                ReasonCombo.SelectedValue == null || StatusCombo.SelectedValue == null ||
                string.IsNullOrWhiteSpace(PickupBox.Text) || string.IsNullOrWhiteSpace(DeliveryBox.Text) ||
                PriorityCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal? distance = null;
            if (!string.IsNullOrWhiteSpace(DistanceBox.Text))
            {
                if (!decimal.TryParse(DistanceBox.Text, out decimal d) || d <= 0)
                {
                    MessageBox.Show("Расстояние должно быть положительным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                distance = d;
            }

            try
            {
                if (_request == null) 
                {
                    _request = new EvacuationRequest
                    {
                        RequestNumber = GenerateRequestNumber(),
                        CreatedDatetime = DateTime.UtcNow,
                        ClientId = (int)ClientCombo.SelectedValue,
                        VehicleId = (int)VehicleCombo.SelectedValue,
                        ReasonId = (int)ReasonCombo.SelectedValue,
                        StatusId = (int)StatusCombo.SelectedValue,
                        TowTruckId = TowTruckCombo.SelectedValue as int?,
                        StorageLocationId = StorageCombo.SelectedValue as int?,
                        PickupAddress = PickupBox.Text.Trim(),
                        DeliveryAddress = DeliveryBox.Text.Trim(),
                        DistanceKm = distance,
                        Priority = ((ComboBoxItem)PriorityCombo.SelectedItem).Content.ToString(),
                        Notes = string.IsNullOrWhiteSpace(NotesBox.Text) ? null : NotesBox.Text.Trim()
                    };
                    _context.EvacuationRequests.Add(_request);
                }
                else 
                {
                    _request.ClientId = (int)ClientCombo.SelectedValue;
                    _request.VehicleId = (int)VehicleCombo.SelectedValue;
                    _request.ReasonId = (int)ReasonCombo.SelectedValue;
                    _request.StatusId = (int)StatusCombo.SelectedValue;
                    _request.TowTruckId = TowTruckCombo.SelectedValue as int?;
                    _request.StorageLocationId = StorageCombo.SelectedValue as int?;
                    _request.PickupAddress = PickupBox.Text.Trim();
                    _request.DeliveryAddress = DeliveryBox.Text.Trim();
                    _request.DistanceKm = distance;
                    _request.Priority = ((ComboBoxItem)PriorityCombo.SelectedItem).Content.ToString();
                    _request.Notes = string.IsNullOrWhiteSpace(NotesBox.Text) ? null : NotesBox.Text.Trim();
                    
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GenerateRequestNumber()
        {
            var year = DateTime.UtcNow.Year;
            var maxNum = _context.EvacuationRequests
                .Where(r => r.RequestNumber.StartsWith($"REQ-{year}"))
                .ToList()
                .Select(r => int.TryParse(r.RequestNumber.Split('-').Last(), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"REQ-{year}-{(maxNum + 1):D3}";
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}