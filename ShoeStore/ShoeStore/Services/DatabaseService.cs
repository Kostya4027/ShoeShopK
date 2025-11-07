using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoeStore.Services
{
    public static class DatabaseService
    {
        private const string ConnectionString = @"Data Source=adclg1;Initial Catalog=ShoeStoreDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            try
            {
                var conn = new SqlConnection(ConnectionString);
                conn.Open(); // Тестируем сразу
                conn.Close();
                return conn;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к БД. Проверьте:\n" +
                                $"- Сервер запущен (adclg1 или localhost)\n" +
                                $"- БД ShoeStoreDB существует\n" +
                                $"- Integrated Security (или добавьте User ID/Password)\n" +
                                $"Ошибка: {ex.Message}", "Ошибка БД",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Безопасно
            }
        }
    }
}
