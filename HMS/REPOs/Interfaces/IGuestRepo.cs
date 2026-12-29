using HMS.DTOs;
using HMS.Models;

namespace HMS.REPOs.Interfaces
{
    public interface IGuestRepo : IGenericRepo<Guest>
    {
        Task AddGuest(PostGuestDto guest);
        Task<List<GetGuestDto>> GetGuests();
        Task UpdateGuest(PutGuestDto guest, int id);
    }
}
