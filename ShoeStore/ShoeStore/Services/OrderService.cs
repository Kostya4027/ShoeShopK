using ShoeStore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Services
{
    public class OrderService
    {
        public DataTable GetOrdersDataTable()
        {
            using (var conn = DatabaseService.GetConnection())
            {
                // JOIN с Пунктами выдачи
                string query = @"
                    SELECT 
                        o.OrderID, 
                        o.OrderDate, 
                        o.DeliveryDate, 
                        p.Address AS PickupPointAddress, 
                        o.UserFullName, 
                        o.PickupCode, 
                        o.OrderStatus
                    FROM Orders o
                    LEFT JOIN PickupPoints p ON o.PickupPointID = p.PickupPointID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public Order GetOrderById(int orderId)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                // Получаем Articul из старого ТЗ, но в БД его нет, поэтому берем другие поля
                string query = "SELECT OrderID, OrderStatus, OrderDate, DeliveryDate, PickupPointID, PickupCode, UserFullName FROM Orders WHERE OrderID = @OrderID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order
                            {
                                OrderID = (int)reader["OrderID"],
                                // Articul = "", // В БД нет "Артикула заказа" из ТЗ Модуля 4.
                                OrderStatus = reader["OrderStatus"].ToString(),
                                OrderDate = (DateTime)reader["OrderDate"],
                                DeliveryDate = (DateTime)reader["DeliveryDate"],
                                PickupPointID = (int)reader["PickupPointID"],
                                PickupCode = reader["PickupCode"].ToString(),
                                UserFullName = reader["UserFullName"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        // Сохранение заказа
        public void SaveOrder(Order order, bool isNew)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query;

                if (isNew)
                {
                    // Articul (из ТЗ) не используется, так как его нет в БД
                    query = @"INSERT INTO Orders (OrderStatus, OrderDate, DeliveryDate, PickupPointID, PickupCode, UserFullName) 
                              VALUES (@OrderStatus, @OrderDate, @DeliveryDate, @PickupPointID, @PickupCode, @UserFullName)";
                }
                else
                {
                    query = @"UPDATE Orders SET 
                                OrderStatus = @OrderStatus, OrderDate = @OrderDate, DeliveryDate = @DeliveryDate, 
                                PickupPointID = @PickupPointID, PickupCode = @PickupCode, UserFullName = @UserFullName
                              WHERE OrderID = @OrderID";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderStatus", order.OrderStatus);
                    cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                    cmd.Parameters.AddWithValue("@DeliveryDate", order.DeliveryDate);
                    cmd.Parameters.AddWithValue("@PickupPointID", order.PickupPointID);
                    cmd.Parameters.AddWithValue("@PickupCode", order.PickupCode);
                    cmd.Parameters.AddWithValue("@UserFullName", (object)order.UserFullName ?? DBNull.Value);

                    if (!isNew)
                    {
                        cmd.Parameters.AddWithValue("@OrderID", order.OrderID);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удаление заказа (Модуль 4)
        public void DeleteOrder(int orderId)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                // Сначала удаляем связанные товары (M:M)
                using (SqlCommand cmdItems = new SqlCommand("DELETE FROM OrderProducts WHERE OrderID = @OrderID", conn))
                {
                    cmdItems.Parameters.AddWithValue("@OrderID", orderId);
                    cmdItems.ExecuteNonQuery();
                }

                // Потом сам заказ
                using (SqlCommand cmdOrder = new SqlCommand("DELETE FROM Orders WHERE OrderID = @OrderID", conn))
                {
                    cmdOrder.Parameters.AddWithValue("@OrderID", orderId);
                    cmdOrder.ExecuteNonQuery();
                }
            }
        }

        // (Модуль 4) Получение Пунктов Выдачи для ComboBox
        public DataTable GetPickupPoints()
        {
            using (var conn = DatabaseService.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT PickupPointID, Address FROM PickupPoints", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
