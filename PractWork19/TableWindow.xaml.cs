using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для TableWindow.xaml
    /// </summary>
    public partial class TableWindow : Window
    {
        public TableWindow()
        {
            InitializeComponent();
        }

        private void BtnShowTable_Click(object sender, RoutedEventArgs e)
        {
            string input = TxtSql.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                TxtStatus.Text = "Введите SQL-запрос или имя таблицы.";
                return;
            }

            // Если введено только имя таблицы — формируем SELECT
            string sql = input.IndexOf(' ') == -1 ? $"SELECT * FROM `{input}`;" : input;

            try
            {
                DataTable result = DAL.ExecuteQueryToTable(sql);
                DataGridResult.ItemsSource = result.DefaultView;
                TxtStatus.Text = $"Строк: {result.Rows.Count}";
            }
            catch (MySqlException mex)
            {
                TxtStatus.Text = $"MySQL ошибка ({mex.Number}): {mex.Message}";
            }
            catch (Exception ex)
            {
                TxtStatus.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
