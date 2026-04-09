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
    /// Логика взаимодействия для ExecuteNonQueryWindow.xaml
    /// </summary>
    public partial class ExecuteNonQueryWindow : Window
    {
        public ExecuteNonQueryWindow()
        {
            InitializeComponent();
        }

        private void BtnExecute_Click(object sender, RoutedEventArgs e)
        {
            string sql = TxtSql.Text;
            try
            {
                int affected = DAL.ExecuteNonQueryCommand(sql);
                TxtResult.Text = $"Затронуто строк: {affected}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
