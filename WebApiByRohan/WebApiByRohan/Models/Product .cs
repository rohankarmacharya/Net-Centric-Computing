using System.ComponentModel.DataAnnotations;

namespace WebApiByRohan.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; } // Identity column, auto-incremented by SQL Server

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
