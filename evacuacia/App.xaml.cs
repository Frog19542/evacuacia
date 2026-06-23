using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace evacuacia
{
    public partial class App : Application
    {
        public App()
        { 
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var culture = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;

        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                System.Diagnostics.Debug.WriteLine("[APP] OnStartup начался");

                var login = new LoginWindow();
                bool? result = login.ShowDialog();

                System.Diagnostics.Debug.WriteLine($"[APP] Результат логина: {result}");

                if (result == true)
                {
                    System.Diagnostics.Debug.WriteLine("[APP] Создаём MainWindow");

                    var main = new MainWindow();
                    Application.Current.MainWindow = main;

                    main.Closed += (s, args) =>
                    {
                        System.Diagnostics.Debug.WriteLine("[APP] MainWindow закрыто");
                        Shutdown();
                    };

                    System.Diagnostics.Debug.WriteLine("[APP] Показываем MainWindow");
                    main.Show();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[APP] Логин отменён");
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка:\n{ex.Message}\n\n{ex.InnerException?.Message}\n\n{ex.StackTrace}",
                    "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Необработанное исключение:\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
            Shutdown(1);
        }

        private void App_Exit(object sender, ExitEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[APP] Приложение завершено с кодом: {e.ApplicationExitCode}");
        }
    }
}