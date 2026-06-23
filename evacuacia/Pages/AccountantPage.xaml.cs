using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace evacuacia.Pages
{
    public partial class AccountantPage : Page
    {
        public AccountantPage()
        {
            InitializeComponent();
            LoadAccountingData();
        }

        private void LoadAccountingData()
        {
            try
            { 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
                MessageBox.Show("Фильтры применены", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAccountingData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkAsPaid_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgUnpaidOrders.SelectedItem != null)
                {
                    var result = MessageBox.Show("Отметить счет как оплаченный?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    { 
                        MessageBox.Show("Счет отмечен как оплаченный", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAccountingData();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите счет для оплаты", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgUnpaidOrders.SelectedItem != null)
                {
                    MessageBox.Show("Печать счета/накладной", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportPeriod_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx|CSV Files|*.csv|All Files|*.*",
                    Title = "Экспорт данных за период"
                };

                if (dialog.ShowDialog() == true)
                { 
                    MessageBox.Show($"Данные экспортированы в:\n{dialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IncomeAnalysis_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("Анализ доходов\n(Графики и диаграммы)",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PaymentHistory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("История платежей", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TaxReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf|All Files|*.*",
                    Title = "Сохранить налоговый отчет"
                };

                if (dialog.ShowDialog() == true)
                {
                    MessageBox.Show($"Налоговый отчет сохранен:\n{dialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}