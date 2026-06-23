using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using evacuacia.Windows;

namespace evacuacia
{
    public partial class MainWindow : Window
    {
        private bool _isPanelOpen = false;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                ApplyRoleVisibility();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в MainWindow: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            if (_isPanelOpen)
                CloseProfilePanel();
            else
                OpenProfilePanel();
        }

        private void Overlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (_isPanelOpen)
                CloseProfilePanel();
        }

        private void ClosePanelButton_Click(object sender, RoutedEventArgs e) => CloseProfilePanel();

        private void OpenProfilePanel()
        {
            if (UserSession.CurrentUser != null)
            {
                LblUsername.Text = UserSession.CurrentUser.Username;
                LblRole.Text = UserSession.GetRoleName();
            }

            ProfilePanel.Visibility = Visibility.Visible;
            PanelOverlay.Visibility = Visibility.Visible;
            _isPanelOpen = true;

            var animation = new DoubleAnimation
            {
                From = 320,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            ((TranslateTransform)ProfilePanel.RenderTransform).BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void CloseProfilePanel()
        {
            _isPanelOpen = false;

         
            var animation = new DoubleAnimation
            {
                From = 0,
                To = 320,
                Duration = TimeSpan.FromSeconds(0.25),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            animation.Completed += (s, e) =>
            {
                ProfilePanel.Visibility = Visibility.Collapsed;
                PanelOverlay.Visibility = Visibility.Collapsed;
            };

            ((TranslateTransform)ProfilePanel.RenderTransform).BeginAnimation(TranslateTransform.XProperty, animation);
        }
         
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            CloseProfilePanel();
             
            UserSession.CurrentUser = null;
             
            this.Close();
             
            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            { 
                var newMain = new MainWindow();
                Application.Current.MainWindow = newMain;
                newMain.Show();
            }
            else
            { 
                Application.Current.Shutdown();
            }
        }
         
        private void ApplyRoleVisibility()
        {
            if (!UserSession.IsAuthenticated) return;

            bool isAdmin = UserSession.IsAdmin;
            bool isDispatcher = UserSession.IsDispatcher;
            bool isDriver = UserSession.IsDriver;
            bool isAccountant = UserSession.IsAccountant;

            BtnRequests.Visibility = (isAdmin || isDispatcher || isDriver) ? Visibility.Visible : Visibility.Collapsed;
            BtnClients.Visibility = (isAdmin || isDispatcher || isAccountant) ? Visibility.Visible : Visibility.Collapsed;
            BtnVehicles.Visibility = (isAdmin || isDispatcher) ? Visibility.Visible : Visibility.Collapsed;
            BtnTowTrucks.Visibility = (isAdmin || isDispatcher) ? Visibility.Visible : Visibility.Collapsed;
            BtnStorage.Visibility = (isAdmin || isDispatcher) ? Visibility.Visible : Visibility.Collapsed;
            BtnOrders.Visibility = (isAdmin || isDispatcher || isAccountant) ? Visibility.Visible : Visibility.Collapsed;
            BtnReports.Visibility = (isAdmin || isAccountant) ? Visibility.Visible : Visibility.Collapsed; 
            BtnExit.Visibility = Visibility.Visible;
        }
         
        private void OpenRequestsWindow(object sender, RoutedEventArgs e) => OpenWindow<RequestsWindow>();
        private void OpenClientsWindow(object sender, RoutedEventArgs e) => OpenWindow<ClientsWindow>();
        private void OpenVehiclesWindow(object sender, RoutedEventArgs e) => OpenWindow<VehiclesWindow>();
        private void OpenStorageWindow(object sender, RoutedEventArgs e) => OpenWindow<StorageLocationsWindow>();
        private void OpenOrdersWindow(object sender, RoutedEventArgs e) => OpenWindow<OrdersWindow>();
        private void OpenTowTrucksWindow(object sender, RoutedEventArgs e) => OpenWindow<TowTrucksWindow>();
        private void OpenReportsWindow(object sender, RoutedEventArgs e) => OpenWindow<ReportsWindow>();

        private void OpenWindow<T>() where T : Window, new()
        {
            try
            {
                var window = new T { Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExitApplication(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }

        private void Settings_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Настройки системы (доступно только Администратору)", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}