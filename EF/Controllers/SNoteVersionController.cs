using EF.Dtos;
using EF.Services;
using Microsoft.AspNetCore.Mvc;

namespace EF.Controllers
{
    // / <summary> ///
    [ApiController]
    [Route("api/[controller]")]
    public class SNoteVersionController : ControllerBase
    {
        private readonly SNoteVersionService _service;
        public SNoteVersionController(SNoteVersionService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SNoteVersionDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
        }

        [HttpPut]
        public async Task<IActionResult> Update(SNoteVersionDto dto)
        {
            await _service.UpdateAsync(dto);
            return NoContent();
        }
    }
}
