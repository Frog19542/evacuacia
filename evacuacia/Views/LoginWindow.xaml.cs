using System;
using System.Linq;
using System.Windows;
using BCrypt.Net;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using evacuacia;

 
//admin admin 
//disp 123
//driver 123
//buh 123
namespace evacuacia
{
    public partial class LoginWindow : Window
    {
        private EvacuaciaContext _context;
        public LoginWindow()
        {
            InitializeComponent();
            _context = new EvacuaciaContext();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = UsernameBox.Text.Trim();
                string password = PasswordBox.Password;

                var user = _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == username && u.IsActive);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пользователь не активен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                UserSession.CurrentUser = user;
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}