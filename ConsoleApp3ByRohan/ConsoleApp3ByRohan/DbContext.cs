// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using ConsoleApp3ByRohan.Models;

namespace ConsoleApp3ByRohan.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Corrected connection string
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-2FKCS2V\SQLEXPRESS;Database=Rohan;Integrated Security=True;TrustServerCertificate=True;");
        }
    }
}
