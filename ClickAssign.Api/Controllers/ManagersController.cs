using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClickAssign.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManagersController : ControllerBase
    {
        private readonly IManagerService _service;

        public ManagersController(IManagerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ManagerDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ManagerDto>> GetById(int id)
        {
            var manager = await _service.GetByIdAsync(id);
            if (manager == null)
                return NotFound();
            return Ok(manager);
        }

        [HttpPost]
        public async Task<ActionResult<ManagerDto>> Post(ManagerPostDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}