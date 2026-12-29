using HMS.DTOs;
using HMS.Models;

namespace HMS.REPOs.Interfaces
{
    public interface IStaffCustom : IGenericRepo<Staff>
    {
        Task<GetStaffDto> GetByDepartment(int id);
        Task AddByDepartment(PostStaffDto dto);
    }
}
