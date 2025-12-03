using Microsoft.EntityFrameworkCore;

namespace WebApp5ByRohan.Models
{
    public class WebAppContext : DbContext
    {
        public WebAppContext(DbContextOptions<WebAppContext> options) : base(options) { }

        // Add DbSet for each model class
        public DbSet<Product> Products { get; set; }
        // Add more DbSets for other tables as needed
    }
}
