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
    /// Логика взаимодействия для DeleteBookWindow.xaml
    /// </summary>
    public partial class DeleteBookWindow : Window
    {
        public DeleteBookWindow()
        {
            InitializeComponent();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBookId.Text))
            {
                MessageBox.Show("Введите код книги.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtBookId.Text.Trim(), out int bookId))
            {
                MessageBox.Show("Код книги должен быть целым числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string sql = $"DELETE FROM books WHERE book_id = {bookId};";

            try
            {
                int affected = DAL.ExecuteNonQueryCommand(sql);
                TxtResult.Text = $"Удалено строк: {affected}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
