using Microsoft.EntityFrameworkCore;
using WebApp4ByRohan.Models;

namespace WebApp4ByRohan.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } // Ensure the DbSet for Product is present
    }
}
