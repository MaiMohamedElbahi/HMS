using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace HMS.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? Phone {  get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<Serve> serves { get; set; } = new List<Serve>();
    }
}
