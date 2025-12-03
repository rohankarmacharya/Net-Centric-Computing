using Microsoft.EntityFrameworkCore;
using WebApiByRohan.Models;

namespace WebApiByRohan.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Define DbSet for Products table
        public DbSet<Product> Products { get; set; }
    }
}
