using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherSchoolTypesController : ControllerBase
    {
        private readonly ITeacherSchoolTypeService _service;

        public TeacherSchoolTypesController(ITeacherSchoolTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherSchoolTypeDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{teacherId:int}/{schoolTypeId:int}")]
        public async Task<ActionResult<TeacherSchoolTypeDto>> GetByKey(int teacherId, int schoolTypeId)
        {
            var item = await _service.GetAsync(teacherId, schoolTypeId);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpGet("by-teacher/{teacherId:int}")]
        public async Task<ActionResult<List<TeacherSchoolTypeDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await _service.GetByTeacherIdAsync(teacherId));
        }

        [HttpPost]
        public async Task<ActionResult<TeacherSchoolTypeDto>> Post(TeacherSchoolTypePostDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetByKey),
                new { teacherId = created.TeacherId, schoolTypeId = created.SchoolTypeId },
                created);
        }
    }
}