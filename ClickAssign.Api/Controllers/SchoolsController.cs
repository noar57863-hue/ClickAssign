using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolsController : ControllerBase
    {
        private readonly ISchoolService _service;

        public SchoolsController(ISchoolService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SchoolDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SchoolDto>> GetById(int id)
        {
            var school = await _service.GetByIdAsync(id);
            if (school == null)
                return NotFound();
            return Ok(school);
        }

        [HttpGet("by-manager/{managerId:int}")]
        public async Task<ActionResult<List<SchoolDto>>> GetByManager(int managerId)
        {
            return Ok(await _service.GetByManagerIdAsync(managerId));
        }

        [HttpPost]
        public async Task<ActionResult<SchoolDto>> Post(SchoolPostDto dto)
        {
            try
            {
                var created = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}