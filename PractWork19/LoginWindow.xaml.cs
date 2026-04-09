using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace PractWork19
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public bool IsAuthenticated { get; private set; } = false;
        public string Username { get; private set; }
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdBox.Password;

            // Обновляем DAL поля
            DAL.UserID = login;
            DAL.Password = password;

            try
            {
                using (var conn = DAL.CreateConnection())
                {
                    conn.Open();
                    IsAuthenticated = true;
                    Username = login;
                    MessageBox.Show($"Здравствуйте, {login}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true; // закроет окно при ShowDialog()
                    return;
                }
            }
            catch (MySqlException mex)
            {
                MessageBox.Show($"Ошибка подключения: {mex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
