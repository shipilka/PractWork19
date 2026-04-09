using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PractWork19
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // показать строку подключения при запуске
            // TxtConnString.Text = DAL.GetConnectionString();
        }

        private void BtnShowConnString_Click(object sender, RoutedEventArgs e)
        {
            // Вызов метода слоя доступа к данным и вывод результата
            string conn = DAL.GetConnectionString();
            TxtConnString.Text = conn;
        }

        private void BtnOpenLogin_Click(object sender, RoutedEventArgs e)
        {
            // Создаем окно авторизации и назначаем владельца для центрирования
            var loginWindow = new LoginWindow { Owner = this };

            // Показываем модально; ShowDialog вернёт true, если в LoginWindow установлено DialogResult = true
            bool? dialogResult = loginWindow.ShowDialog();

            if (dialogResult == true)
            {
                // Пользователь успешно вошёл — DAL.UserID и DAL.Password уже обновлены в LoginWindow
                MessageBox.Show($"Пользователь {loginWindow.Username} вошёл.", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Отмена или неудачная авторизация
                // MessageBox.Show("Авторизация не выполнена.");
            }
        }

        private void BtnOpenTableWindow_Click(object sender, RoutedEventArgs e)
        {
            var tableWin = new TableWindow { Owner = this };
            tableWin.Show();
        }

        private void BtnOpenScalarWindow_Click(object sender, RoutedEventArgs e)
        {
            var scalarWin = new ScalarWindow { Owner = this };
            scalarWin.Show();
        }

        private void BtnOpenNonQueryWindow_Click(object sender, RoutedEventArgs e)
        {
            var win = new ExecuteNonQueryWindow { Owner = this };
            win.Show();
        }

        private void BtnOpenDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            var win = new DeleteBookWindow { Owner = this };
            win.Show();
        }

        private void BtnOpenAddBook_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddBookWindow { Owner = this };
            win.Show();
        }
    }
}