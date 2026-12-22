using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _service;

        public TeachersController(ITeacherService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeacherDto>> GetById(int id)
        {
            var teacher = await _service.GetByIdAsync(id);
            if (teacher == null)
                return NotFound();
            return Ok(teacher);
        }

        [HttpGet("looking-for-work")]
        public async Task<ActionResult<List<TeacherDto>>> GetLookingForWork()
        {
            return Ok(await _service.GetLookingForWorkAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TeacherDto>> Post([FromForm] TeacherPostDto teacherDto)
        {
            try
            {
                var created = await _service.AddAsync(teacherDto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}