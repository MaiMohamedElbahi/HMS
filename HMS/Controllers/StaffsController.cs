using AutoMapper;
using HMS.DTOs;
using HMS.Models;
using HMS.REPOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffsController : ControllerBase
    {
        private readonly IStaffCustom _repo;
        private readonly IMapper _mapper;

        public StaffsController(IStaffCustom repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        // GET api/<StaffsController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _repo.GetByDepartment(id));
        }

        // POST api/<StaffsController>
        [HttpPost]
        public async Task<IActionResult> PostStaff(PostStaffDto dto)
        {
            await _repo.AddByDepartment(dto);
            return Ok(dto);
        }

    }
}
