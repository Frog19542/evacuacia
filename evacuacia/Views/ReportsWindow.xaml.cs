using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace evacuacia.Windows
{
    public partial class ReportsWindow : Window
    {
        private EvacuaciaContext _context;

        public ReportsWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                var activeRequests = _context.VActiveRequests.ToList();
                ActiveRequestsGrid.ItemsSource = activeRequests;

                var towTruckStats = _context.VTowTruckStats.ToList();
                TowTruckStatsGrid.ItemsSource = towTruckStats;

                var clientDetails = _context.VClientDetails.ToList();
                ClientDetailsGrid.ItemsSource = clientDetails;

               var financialReport = _context.VFinancialReports.ToList();
                FinancialReportGrid.ItemsSource = financialReport;

                var requestTimeline = _context.VRequestTimelines.ToList();
                RequestTimelineGrid.ItemsSource = requestTimeline;

                var storageOccupancy = _context.VStorageOccupancies.ToList();
                StorageOccupancyGrid.ItemsSource = storageOccupancy;

                var reasonStats = _context.VReasonStatistics.ToList();
                ReasonStatsGrid.ItemsSource = reasonStats;

                var dailyStats = _context.VDailyStatistics.ToList();
                DailyStatsGrid.ItemsSource = dailyStats;

                var driverPerformance = _context.VDriverPerformances.ToList();
                DriverPerformanceGrid.ItemsSource = driverPerformance;

                var servicePopularity = _context.VServicePopularities.ToList();
                ServicePopularityGrid.ItemsSource = servicePopularity;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчетов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}