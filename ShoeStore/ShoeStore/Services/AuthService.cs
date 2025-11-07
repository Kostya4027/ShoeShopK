using ShoeStore.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Services
{
    public class AuthService
    {
        public User Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return null;

            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT u.UserID, u.FullName, r.RoleName 
                    FROM Users u
                    JOIN Roles r ON u.RoleID = r.RoleID
                    WHERE u.Login = @Login AND u.Password = @Password"; // Сравнение в открытом виде

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = (int)reader["UserID"],
                                FullName = reader["FullName"].ToString(),
                                Role = reader["RoleName"].ToString()
                            };
                        }
                    }
                }
            }
            return null; // Пользователь не найден
        }
    }
}
