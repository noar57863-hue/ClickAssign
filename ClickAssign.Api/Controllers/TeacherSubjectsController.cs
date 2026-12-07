using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherSubjectsController : ControllerBase
    {
        private readonly ITeacherSubjectService _service;

        public TeacherSubjectsController(ITeacherSubjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{teacherId:int}/{subjectId:int}")]
        public async Task<ActionResult<TeacherSubjectDto>> GetByKey(int teacherId, int subjectId)
        {
            var item = await _service.GetAsync(teacherId, subjectId);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpGet("by-teacher/{teacherId:int}")]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await _service.GetByTeacherIdAsync(teacherId));
        }

        [HttpPost]
        public async Task<ActionResult<TeacherSubjectDto>> Post(TeacherSubjectPostDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetByKey),
                new { teacherId = created.TeacherId, subjectId = created.SubjectId },
                created);
        }
    }
}