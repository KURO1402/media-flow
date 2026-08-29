using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,TecnicoAV")]
    public class EquiposController : ControllerBase
    {
        private readonly IEquipoService _equipoService;

        public EquiposController(IEquipoService equipoService)
        {
            _equipoService = equipoService;
        }

        // GET: api/equipos  -> también lo puede leer Productor, para planificar recursos desde Web
        [HttpGet]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<List<EquipoResponseDto>>> GetAll()
        {
            return Ok(await _equipoService.GetAllAsync());
        }

        // GET: api/equipos/disponibles  -> el Productor la usa para asignar recursos a una escena
        [HttpGet("disponibles")]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<List<EquipoResponseDto>>> GetDisponibles()
        {
            return Ok(await _equipoService.GetDisponiblesAsync());
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<EquipoResponseDto>> GetById(int id)
        {
            var equipo = await _equipoService.GetByIdAsync(id);
            if (equipo is null) return NotFound();
            return Ok(equipo);
        }

        [HttpPost]
        public async Task<ActionResult<EquipoResponseDto>> Create([FromBody] EquipoCreateDto dto)
        {
            try
            {
                var creado = await _equipoService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EquipoUpdateDto dto)
        {
            var actualizado = await _equipoService.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _equipoService.DeleteAsync(id);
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
