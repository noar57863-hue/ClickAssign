using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubstitutionRequestsController : ControllerBase
    {
        private readonly ISubstitutionRequestService _service;

        public SubstitutionRequestsController(ISubstitutionRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SubstitutionRequestDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SubstitutionRequestDto>> GetById(int id)
        {
            var request = await _service.GetByIdAsync(id);
            if (request == null)
                return NotFound();
            return Ok(request);
        }

        [HttpGet("by-school/{schoolId:int}")]
        public async Task<ActionResult<List<SubstitutionRequestDto>>> GetBySchool(int schoolId)
        {
            return Ok(await _service.GetBySchoolIdAsync(schoolId));
        }

        [HttpGet("by-manager/{managerId:int}")]
        public async Task<ActionResult<List<SubstitutionRequestDto>>> GetByManager(int managerId)
        {
            return Ok(await _service.GetByManagerIdAsync(managerId));
        }

        [HttpPost]
        public async Task<ActionResult<SubstitutionRequestDto>> Post(SubstitutionRequestPostDto dto)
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

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SubstitutionRequestDto>> Put(int id, SubstitutionRequestUpdateDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);
                if (updated == null)
                    return NotFound();
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}/status")]
        public async Task<ActionResult<SubstitutionRequestDto>> UpdateStatus(int id, SubstitutionRequestStatusDto dto)
        {
            try
            {
                var updated = await _service.UpdateStatusAsync(id, dto);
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