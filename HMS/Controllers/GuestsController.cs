using AutoMapper;
using HMS.DTOs;
using HMS.REPOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestRepo _repo;
        private readonly IMapper _mapper;

        public GuestsController(IGuestRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET: api/<GuestsController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _repo.GetGuests());
        }

        // POST api/<GuestsController>
        [HttpPost]
        public async Task<IActionResult> Post(PostGuestDto dto)
        {
            await _repo.AddGuest(dto);
            return Ok();
        }

        // PUT api/<GuestsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(PutGuestDto dto, int id)
        {
            await _repo.UpdateGuest(dto, id);
            return Ok();
        }

        // DELETE api/<GuestsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await _repo.GetById(id);await _repo.Delete(guest);
            return Ok();
        }
    }
}
