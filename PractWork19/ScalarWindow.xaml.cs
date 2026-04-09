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
    /// Логика взаимодействия для ScalarWindow.xaml
    /// </summary>
    public partial class ScalarWindow : Window
    {
        public ScalarWindow()
        {
            InitializeComponent();
        }

        private void BtnExecuteScalar_Click(object sender, RoutedEventArgs e)
        {
            string input = TxtSql.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                TxtResult.Text = "Введите SQL-запрос.";
                return;
            }

            // Если ввели только имя табл - используем COUNT(*)
            string sql = input.IndexOf(' ') == -1 ? $"SELECT COUNT(*) FROM `{input}`;" : input;

            try
            {
                object res = DAL.ExecuteScalarValue(sql);
                if (res == null || res == DBNull.Value) TxtResult.Text = "Результат: NULL";
                else TxtResult.Text = $"Результат: {res}";
            }
            catch (MySqlException mex)
            {
                TxtResult.Text = $"MySQL ошибка ({mex.Number}): {mex.Message}";
            }
            catch (Exception ex)
            {
                TxtResult.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
