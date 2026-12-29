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
    public class DepartmentsController : ControllerBase
    {
        private readonly IGenericRepo<Department> _repo;
        private readonly IMapper _mapper;

        public DepartmentsController(IGenericRepo<Department> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // POST api/<DepartmentsController>
        [HttpPost]
        public async Task<IActionResult> PostDepartment(PostDepartmentDto dto)
        {
            var department = _mapper.Map<Department>(dto);
           await _repo.Add(department);
            return Ok();
        }
    }
}
