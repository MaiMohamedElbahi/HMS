using System.ComponentModel.DataAnnotations;
using HMS.Models;

namespace HMS.DTOs
{
    public class GetGuestDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public RoomDto Room { get; set; }
        public List<GetStaffDto> staffs { get; set; } = new List<GetStaffDto>();
    }
    public class RoomDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; }
    }
    public class PostGuestDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int? RoomId { get; set; }
        public int? StaffId { get; set; }

    }
    public class PutGuestDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int? RoomId { get; set; }                           
        public string? RoomNumber { get; set; }
        public string? RoomType { get; set; }
        public int? StaffId { get; set; }
        public string? StaffName { get; set; }
        public string? StaffEmail { get; set; }
        public string? StaffPhone { get; set; }
        public int? StaffDepartmentId { get; set; }
    }
}
