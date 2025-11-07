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
    public class ProductService
    {
        // (Модуль 2) Получает список всех товаров для DataGridView
        public DataTable GetProductsDataTable()
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        p.ProductID, 
                        p.ProductName, 
                        p.Description,
                        c.CategoryName,
                        m.ManufacturerName,
                        s.SupplierName,
                        p.Price,
                        p.CurrentDiscount,
                        p.QuantityInStock,
                        p.ImagePath,
                        p.UnitOfMeasure
                    FROM Products p
                    JOIN Categories c ON p.CategoryID = c.CategoryID
                    JOIN Manufacturers m ON p.ManufacturerID = m.ManufacturerID
                    JOIN Suppliers s ON p.SupplierID = s.SupplierID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // (Модуль 3) Получает один товар по ID (Артикулу)
        public Product GetProductById(string productId)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Product
                            {
                                ProductID = reader["ProductID"].ToString(),
                                ProductName = reader["ProductName"].ToString(),
                                Description = reader["Description"].ToString(),
                                CategoryID = (int)reader["CategoryID"],
                                ManufacturerID = (int)reader["ManufacturerID"],
                                SupplierID = (int)reader["SupplierID"],
                                UnitOfMeasure = reader["UnitOfMeasure"].ToString(),
                                Price = (decimal)reader["Price"],
                                CurrentDiscount = (byte)reader["CurrentDiscount"],
                                QuantityInStock = (int)reader["QuantityInStock"],
                                ImagePath = reader["ImagePath"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        // (Модуль 3) Сохраняет (Insert/Update) товар
        public void SaveProduct(Product product, bool isNew)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query;

                if (isNew)
                {
                    query = @"INSERT INTO Products (ProductID, ProductName, Description, CategoryID, ManufacturerID, SupplierID, UnitOfMeasure, Price, CurrentDiscount, QuantityInStock, ImagePath) 
                              VALUES (@ProductID, @ProductName, @Description, @CategoryID, @ManufacturerID, @SupplierID, @UnitOfMeasure, @Price, @CurrentDiscount, @QuantityInStock, @ImagePath)";
                }
                else
                {
                    query = @"UPDATE Products SET 
                                ProductName = @ProductName, Description = @Description, CategoryID = @CategoryID, 
                                ManufacturerID = @ManufacturerID, SupplierID = @SupplierID, UnitOfMeasure = @UnitOfMeasure, 
                                Price = @Price, CurrentDiscount = @CurrentDiscount, QuantityInStock = @QuantityInStock, ImagePath = @ImagePath
                              WHERE ProductID = @ProductID";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                    cmd.Parameters.AddWithValue("@ManufacturerID", product.ManufacturerID);
                    cmd.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                    cmd.Parameters.AddWithValue("@UnitOfMeasure", product.UnitOfMeasure);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@CurrentDiscount", product.CurrentDiscount);
                    cmd.Parameters.AddWithValue("@QuantityInStock", product.QuantityInStock);
                    cmd.Parameters.AddWithValue("@ImagePath", (object)product.ImagePath ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // (Модуль 3) Проверяет, есть ли товар в заказах
        public bool IsProductInOrders(string productId)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM OrderProducts WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        // (Модуль 3) Удаляет товар
        public void DeleteProduct(string productId)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Products WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // (Модуль 3) Получает справочники для ComboBox'ов
        public DataTable GetComboBoxData(string tableName, string keyColumn, string valueColumn)
        {
            using (var conn = DatabaseService.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter($"SELECT {keyColumn}, {valueColumn} FROM {tableName}", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
