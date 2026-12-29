namespace HMS.DTOs
{
    public class PostDepartmentDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
    public class GetDepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
