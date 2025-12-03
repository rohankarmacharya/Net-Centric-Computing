using System.ComponentModel.DataAnnotations;

namespace WebApp1ByRohan.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student ID is required.")]
        public int StdID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address can't be longer than 200 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Faculty is required.")]
        [StringLength(50, ErrorMessage = "Faculty can't be longer than 50 characters.")]
        public string Faculty { get; set; }
    }
}
