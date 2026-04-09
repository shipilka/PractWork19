using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Логика взаимодействия для AddBookWindow.xaml
    /// </summary>
    public partial class AddBookWindow : Window
    {
        public AddBookWindow()
        {
            InitializeComponent();
            CmbGenre.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string title = TxtTitle.Text.Trim();
            string genre = (CmbGenre.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "проза";
            string priceText = TxtPrice.Text.Trim();
            string weightText = TxtWeight.Text.Trim();
            string pagesText = TxtPages.Text.Trim();
            string yearText = TxtYear.Text.Trim();
            string authorIdText = TxtAuthorId.Text.Trim();
            string quantityText = TxtQuantity.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Название обязательно.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Неверный формат цены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(weightText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weight))
            {
                MessageBox.Show("Неверный формат веса.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ushort.TryParse(pagesText, out ushort pages))
            {
                MessageBox.Show("Неверный формат страниц.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            object yearParam = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(yearText))
            {
                if (int.TryParse(yearText, out int y) && y >= 0 && y <= 9999)
                    yearParam = y;
                else
                {
                    MessageBox.Show("Неверный год.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (!uint.TryParse(authorIdText, out uint authorId))
            {
                MessageBox.Show("Неверный authors_author_id.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!uint.TryParse(quantityText, out uint quantity))
            {
                MessageBox.Show("Неверный quantity.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int supplyId = 0; // по умолчанию

            string sql = @"INSERT INTO books
                        (title, genre, price, weight_kg, pages, year, authors_author_id, supply_book_id, quantity)
                        VALUES
                        (@title, @genre, @price, @weight, @pages, @year, @authorId, @supplyId, @quantity);";

            try
            {
                using (var conn = DAL.CreateConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@genre", genre);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@weight", weight);
                        cmd.Parameters.AddWithValue("@pages", pages);
                        cmd.Parameters.AddWithValue("@year", yearParam);
                        cmd.Parameters.AddWithValue("@authorId", authorId);
                        cmd.Parameters.AddWithValue("@supplyId", supplyId);
                        cmd.Parameters.AddWithValue("@quantity", quantity);

                        int affected = cmd.ExecuteNonQuery();
                        TxtResult.Text = $"Добавлено: {affected}";
                        if (affected > 0)
                        {
                            TxtTitle.Clear();
                            TxtPrice.Clear();
                            TxtWeight.Clear();
                            TxtPages.Clear();
                            TxtYear.Clear();
                            TxtAuthorId.Clear();
                            CmbGenre.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка выполнения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
