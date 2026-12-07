using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherDaysController : ControllerBase
    {
        private readonly ITeacherDayService _service;

        public TeacherDaysController(ITeacherDayService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherDayDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeacherDayDto>> GetById(int id)
        {
            var day = await _service.GetByIdAsync(id);
            if (day == null)
                return NotFound();
            return Ok(day);
        }

        [HttpGet("by-teacher/{teacherId:int}")]
        public async Task<ActionResult<List<TeacherDayDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await _service.GetByTeacherIdAsync(teacherId));
        }

        [HttpPost]
        public async Task<ActionResult<TeacherDayDto>> Post(TeacherDayPostDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}