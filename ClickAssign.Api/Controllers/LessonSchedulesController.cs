using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LessonSchedulesController : ControllerBase
    {
        private readonly ILessonScheduleService _service;

        public LessonSchedulesController(ILessonScheduleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<LessonScheduleDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LessonScheduleDto>> GetById(int id)
        {
            var lesson = await _service.GetByIdAsync(id);
            if (lesson == null)
                return NotFound();
            return Ok(lesson);
        }

        [HttpGet("by-request/{requestId:int}")]
        public async Task<ActionResult<List<LessonScheduleDto>>> GetByRequest(int requestId)
        {
            return Ok(await _service.GetByRequestIdAsync(requestId));
        }

        [HttpPost]
        public async Task<ActionResult<LessonScheduleDto>> Post(LessonSchedulePostDto dto)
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
        }

        [HttpPut("{id:int}/complete")]
        public async Task<ActionResult<LessonScheduleDto>> Complete(int id, LessonScheduleCompleteDto dto)
        {
            try
            {
                var updated = await _service.CompleteAsync(id, dto);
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