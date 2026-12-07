using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly IMatchService _service;

        public MatchesController(IMatchService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<MatchDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MatchDto>> GetById(int id)
        {
            var match = await _service.GetByIdAsync(id);
            if (match == null)
                return NotFound();
            return Ok(match);
        }

        [HttpGet("by-request/{requestId:int}")]
        public async Task<ActionResult<List<MatchDto>>> GetByRequest(int requestId)
        {
            return Ok(await _service.GetByRequestIdAsync(requestId));
        }

        [HttpGet("by-teacher/{teacherId:int}")]
        public async Task<ActionResult<List<MatchDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await _service.GetByTeacherIdAsync(teacherId));
        }

        [HttpPost]
        public async Task<ActionResult<MatchDto>> Post(MatchPostDto dto)
        {
            try
            {
                var created = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut("{id:int}/response")]
        public async Task<ActionResult<MatchDto>> Respond(int id, MatchRespondDto dto)
        {
            try
            {
                var updated = await _service.RespondAsync(id, dto);
                if (updated == null)
                    return NotFound();
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}