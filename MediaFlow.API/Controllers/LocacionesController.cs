using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Productor")]
    public class LocacionesController : ControllerBase
    {
        private readonly ILocacionService _locacionService;

        public LocacionesController(ILocacionService locacionService)
        {
            _locacionService = locacionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocacionResponseDto>>> GetAll()
        {
            return Ok(await _locacionService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LocacionResponseDto>> GetById(int id)
        {
            var locacion = await _locacionService.GetByIdAsync(id);
            if (locacion is null) return NotFound();
            return Ok(locacion);
        }

        [HttpPost]
        public async Task<ActionResult<LocacionResponseDto>> Create([FromBody] LocacionCreateDto dto)
        {
            var creada = await _locacionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LocacionUpdateDto dto)
        {
            var actualizado = await _locacionService.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _locacionService.DeleteAsync(id);
                if (!eliminado) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }
    }
}
