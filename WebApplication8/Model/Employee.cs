using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Model
{
    public class Employee
    {
        [Key] 
        public int ID { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string Email { get; set; }
        [Required]
        public long Phone { get; set; }
        [Required]
        [MaxLength(50)]
        public string Role { get; set; }
    }
}
