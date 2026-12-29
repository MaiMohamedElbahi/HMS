using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{

    //    • Id: Integer(PK)
    //• Name: String(Required, Max 100)
    //• Email: String(Required, Valid)
    public class Guest
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }
        public List<Serve> serves { get; set; } = new List<Serve>();
    }
}
