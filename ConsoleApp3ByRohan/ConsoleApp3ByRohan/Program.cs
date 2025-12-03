// Program.cs
using ConsoleApp3ByRohan.Data;
using ConsoleApp3ByRohan.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ConsoleApp3ByRohan
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var dbContext = new AppDbContext())
            {
                // Ensure the database is created
                dbContext.Database.EnsureCreated();

                // Insert operation (Create)
                InsertProduct(dbContext);

                // Read operation (Read)
                ReadProducts(dbContext);

                // Update operation
                UpdateProduct(dbContext);

                // Delete operation
                DeleteProduct(dbContext);
            }
        }

        // Create: Insert new product into the database
        static void InsertProduct(AppDbContext dbContext)
        {
            var newProduct = new Product
            {
                Name = "Laptop",
                Price = 1200.00m
            };

            dbContext.Products.Add(newProduct);
            dbContext.SaveChanges();
            Console.WriteLine($"Product '{newProduct.Name}' added to the database.");
        }

        // Read: Read all products from the database
        static void ReadProducts(AppDbContext dbContext)
        {
            var products = dbContext.Products.ToList();

            Console.WriteLine("\nProducts in Database:");
            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.ProductId}, Name: {product.Name}, Price: {product.Price}");
            }
        }

        // Update: Update an existing product in the database
        static void UpdateProduct(AppDbContext dbContext)
        {
            // Let's assume we're updating the first product
            var productToUpdate = dbContext.Products.FirstOrDefault();
            if (productToUpdate != null)
            {
                productToUpdate.Price = 1100.00m;
                dbContext.SaveChanges();
                Console.WriteLine($"\nProduct '{productToUpdate.Name}' updated with new price: {productToUpdate.Price}");
            }
        }

        // Delete: Delete a product from the database
        static void DeleteProduct(AppDbContext dbContext)
        {
            // Let's assume we're deleting the first product
            var productToDelete = dbContext.Products.FirstOrDefault();
            if (productToDelete != null)
            {
                dbContext.Products.Remove(productToDelete);
                dbContext.SaveChanges();
                Console.WriteLine($"\nProduct '{productToDelete.Name}' deleted from the database.");
            }
        }
    }
}


//Insert and Read
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Linq;
//using ConsoleApp3ByRohan.Data;  // Update with your actual namespace for AppDbContext
//using ConsoleApp3ByRohan.Models;  // Update with your actual namespace for Product model

//namespace ConsoleApp3ByRohan
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // Insert Data
//            using (var context = new AppDbContext())
//            {
//                var product = new Product
//                {
//                    Name = "Laptop",
//                    Price = 1000
//                };

//                // Insert the product into the database
//                context.Products.Add(product);
//                context.SaveChanges(); // Commit changes to the database

//                Console.WriteLine("Product inserted successfully!");
//            }

//            // Read Data
//            using (var context = new AppDbContext())
//            {
//                // Read all products from the database
//                var products = context.Products.ToList();

//                Console.WriteLine("Products in database:");
//                foreach (var product in products)
//                {
//                    Console.WriteLine($"Product ID: {product.ProductId}, Name: {product.Name}, Price: {product.Price}");
//                }
//            }
//        }
//    }
//}
