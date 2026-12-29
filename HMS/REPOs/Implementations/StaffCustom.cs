using AutoMapper;
using HMS.DTOs;
using HMS.Models;
using HMS.REPOs.Interfaces;

namespace HMS.REPOs.Implementations
{
    public class StaffCustom : GenericRepo<Staff>, IStaffCustom
    {
        private readonly AppDbContext _context;
        private readonly IMapper mapper;
        public StaffCustom(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            this.mapper = mapper;
        }

        public async Task<GetStaffDto> GetByDepartment(int id)
        {
            var st = await _context.Staffs.FindAsync(id);
            GetStaffDto staff = new GetStaffDto()
            {
                Id = st.Id,
                Name = st.Name,
                Email = st.Email,
                DepartmentId = st.DepartmentId,
                Phone = st.Phone
            };
            var dep = await _context.Departments.FindAsync(staff.DepartmentId);
            staff.Department = new GetDepartmentDto
            {
                Id = dep.Id,
                Name = dep.Name,
                Description = dep.Description,
            };

            return staff;
        }
        public async Task AddByDepartment (PostStaffDto dto)
        {
            Staff staff = new Staff
            {
                Name = dto.Name,
                Email = dto.Email,
                DepartmentId = dto.DepartmentId,
                Phone = dto.Phone,
                Department =await  _context.Departments.FindAsync(dto.DepartmentId),
            };
            await _context.Staffs.AddAsync(staff);
            await _context.SaveChangesAsync();
        }
    }
}
