using AutoMapper;
using HMS.DTOs;
using HMS.Models;
using HMS.REPOs.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMS.REPOs.Implementations
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        private readonly AppDbContext _context;
        private readonly IMapper mapper;

        public GuestRepo(AppDbContext context, IMapper mapper) :base(context) 
        {
            _context = context;
            this.mapper = mapper;
        }

        public async Task AddGuest(PostGuestDto guest)
        {
            Guest newguest = new Guest();
            newguest.Email = guest.Email;
            newguest.Name = guest.Name;
            if (guest.RoomId != null || guest.RoomId.HasValue)
            {
                newguest.RoomId = guest.RoomId.Value;
            }
            else
            {
                Room room = new Room();
                Room lastroom = await _context.Rooms.OrderByDescending(r => r.Id).FirstOrDefaultAsync();
                int newnum;
                if (lastroom != null)
                {
                    newnum = int.Parse(lastroom.RoomNumber) + 1;
                }
                else
                {
                    newnum = 501;
                }
                room.RoomNumber = newnum.ToString();
                room.Type = "Single";
               await _context.Rooms.AddAsync(room);
               await _context.SaveChangesAsync();
                newguest.RoomId = room.Id;
            }
           await _context.Guests.AddAsync(newguest);
           await _context.SaveChangesAsync();
            if (guest.StaffId != null || guest.StaffId.HasValue)
            {
                Serve serve = new Serve();
                serve.StaffId = guest.StaffId.Value;
                serve.GuestId = newguest.Id;
                await _context.Serves.AddAsync(serve);
               await _context.SaveChangesAsync();
            }
        }

        public async Task<List<GetGuestDto>> GetGuests()
        {
            var guest = await _context.Guests.Select( g => new GetGuestDto
            {
                Email = g.Email,
                Name = g.Name,
                Id = g.Id,
                Room = new RoomDto
                {
                    RoomId = g.RoomId,
                    RoomNumber = g.Room.RoomNumber,
                    Type = g.Room.Type
                },
                staffs = _context.Serves.Where(e => e.GuestId == g.Id).Select( e => new GetStaffDto
                {
                    Id = e.Id,
                    Department =  new GetDepartmentDto
                    {
                        Id = e.Staff.Department.Id,
                        Name = e.Staff.Department.Name,
                        Description = e.Staff.Department.Description
                    },
                    DepartmentId = e.Staff.DepartmentId,
                    Name = e.Staff.Name,
                    Email = e.Staff.Email,
                    Phone = e.Staff.Phone
                }).ToList()
            }).ToListAsync();
            return guest;
        }

        public async Task UpdateGuest(PutGuestDto guest, int id)
        {
            Guest neguest = await _context.Guests.FindAsync(id);
            neguest.Name = guest.Name;
            neguest.Email = guest.Email;

            _context.Guests.Update(neguest);
           await _context.SaveChangesAsync();
            if (guest.RoomId != null && guest.RoomId.HasValue)
            {
                Room room = await _context.Rooms.FindAsync(guest.RoomId);
                if (guest.RoomNumber != null && guest.RoomNumber != room.RoomNumber)
                {
                    room.RoomNumber = guest.RoomNumber;
                }
                if (guest.RoomType != null && guest.RoomType != room.Type)
                {
                    room.Type = guest.RoomType;
                }

                _context.Rooms.Update(room);
               await _context.SaveChangesAsync();
            }
            if (guest.StaffId != null && guest.StaffId.HasValue)
            {
                Staff staff = await _context.Staffs.FindAsync(guest.StaffId);
                if (guest.StaffName != null && guest.StaffName != staff.Name)
                {
                    staff.Name = guest.StaffName;

                }
                if (guest.StaffPhone != null && guest.StaffPhone != staff.Phone)
                {
                    staff.Phone = guest.StaffPhone;
                }
                if (guest.StaffEmail != null && guest.StaffEmail != staff.Email)
                {
                    staff.Email = guest.StaffEmail;
                }
                if (guest.StaffDepartmentId != null && guest.StaffDepartmentId.HasValue)
                {
                    staff.DepartmentId = guest.StaffDepartmentId.Value;
                }


                _context.Staffs.Update(staff);
               await _context.SaveChangesAsync();
            }
            }

    }
}
