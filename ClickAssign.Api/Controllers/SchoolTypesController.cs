using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolTypesController : ControllerBase
    {
        private readonly ISchoolTypeService _service;

        public SchoolTypesController(ISchoolTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SchoolTypeDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SchoolTypeDto>> GetById(int id)
        {
            var schoolType = await _service.GetByIdAsync(id);
            if (schoolType == null)
                return NotFound();
            return Ok(schoolType);
        }

        [HttpPost]
        public async Task<ActionResult<SchoolTypeDto>> Post(SchoolTypePostDto dto)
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