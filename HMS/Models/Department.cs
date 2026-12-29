using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace HMS.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        public string? Description { get; set; }

        public List<Staff> Staffs { get; set; } = new List<Staff>();
    }
}
