using System.ComponentModel.DataAnnotations;
using HMS.Models;

namespace HMS.DTOs
{
    public class GetStaffDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
        public GetDepartmentDto? Department { get; set; }
    }
    public class PostStaffDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
    }
}
