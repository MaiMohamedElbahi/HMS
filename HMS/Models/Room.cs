using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HMS.Models
{
    //    • Id: Integer(PK)
    //• RoomNumber: String(Required, Unique)
    //• Type: String(Required, Max 50)
    [Index(nameof(RoomNumber),IsUnique =true)]
    public class Room
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string Type { get; set; }

        public Guest Guest { get; set; }
    }
}
