using Microsoft.EntityFrameworkCore;
using WebApp5ByRohan.Models;

namespace WebApp5ByRohan.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor to pass the options to the base class DbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet for Products, this will map to the Products table in the database
        public DbSet<Product> Products { get; set; }
    }
}
