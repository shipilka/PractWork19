using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace PractWork19
{
    // Статический класс слоя доступа к данным (ститический - чтобы не создавать экземпляры при простом получении строки подключения)
    public static class DAL
    {
        public static string Server = "127.0.1.15";
        public static uint Port = 3306;
        public static string Database = "mydb";
        public static string UserID = "root";
        public static string Password = "root";

        // Откр. метод, возвращающий строку подключения
        public static string GetConnectionString()
        {
            // для корректной генерации строки подключения
            var stringBuilder = new MySqlConnectionStringBuilder();
            stringBuilder.Server = Server;
            stringBuilder.Port = Port;
            stringBuilder.UserID = UserID;
            stringBuilder.Password = Password;
            stringBuilder.Database = Database;
            return stringBuilder.ConnectionString;

        }

        //метод, возвращающий MySqlConnection.
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(GetConnectionString());
        }

        // ПРАКТИЧЕСКАЯ РАБОТА №20
        // задание 1
        // выполняет SQL-команду и возвращает результат как DataTable
        public static DataTable ExecuteQueryToTable(string sql)
        {
            var table = new DataTable();

            // using гарантирует закрытие соединения
            using (var connection = new MySqlConnection(GetConnectionString()))
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            return table;
        }

        // задание 2
        // Выполняет SQL и возвращает первое значение (первый столбец первой строки) как object.
        public static object ExecuteScalarValue(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL пустой", nameof(sql));

            using (var connection = new MySqlConnection(GetConnectionString()))
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                {
                    // возвращает null, если набор пуст или значение NULL
                    return command.ExecuteScalar();
                }
            }
        }

        //ПРАКТИЧЕСКАЯ РАБОТА №21
        // Выполняет SQL-команду (INSERT/UPDATE/DELETE/DDL) и возвращает количество изменённых строк
        public static int ExecuteNonQueryCommand(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL пустой", nameof(sql));

            using (var connection = new MySqlConnection(GetConnectionString()))
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                {
                    return command.ExecuteNonQuery();
                }
            }
        }
    }
}
