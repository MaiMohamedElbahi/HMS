using AutoMapper;
using HMS.Models;

namespace HMS.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Staff, GetStaffDto>().ReverseMap();
            CreateMap<Staff, PostStaffDto>().ReverseMap();

            CreateMap<Department, PostDepartmentDto>().ReverseMap();

            CreateMap<Guest, GetGuestDto>().ReverseMap();
            CreateMap<Guest, PostGuestDto>().ReverseMap();
            CreateMap<Guest, PutGuestDto>().ReverseMap();
        }
    }
}
