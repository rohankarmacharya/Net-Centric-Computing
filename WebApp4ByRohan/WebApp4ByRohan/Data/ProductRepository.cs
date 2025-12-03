using System.Collections.Generic;
using Microsoft.Data.SqlClient; // Use Microsoft.Data.SqlClient
using WebApp4ByRohan.Models;  // Corrected to WebApp4ByRohan.Models

namespace WebApp4ByRohan.Data  // Corrected namespace to WebApp4ByRohan.Data
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        // Constructor to initialize connection string
        public ProductRepository()
        {
            // Use connection string with TrustServerCertificate to avoid SSL validation errors
            _connectionString = "Server=DESKTOP-2FKCS2V\\SQLEXPRESS;Database=WebApp4ByRohanDB;Integrated Security=True;TrustServerCertificate=True;";
        }

        // Get all products
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "SELECT ProductId, Name, Price FROM Products";
                using (var command = new SqlCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        });
                    }
                }
            }
            return products;
        }

        // Get product by ID
        public Product GetProductById(int id)
        {
            Product product = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "SELECT ProductId, Name, Price FROM Products WHERE ProductId = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        product = new Product
                        {
                            ProductId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        };
                    }
                }
            }
            return product;
        }

        // Add product
        public void AddProduct(Product product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Update product
        public void UpdateProduct(Product product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "UPDATE Products SET Name = @Name, Price = @Price WHERE ProductId = @ProductId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", product.ProductId);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Delete product
        public void DeleteProduct(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = "DELETE FROM Products WHERE ProductId = @ProductId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
