using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class EquiposController : ControllerBase
    {
        private readonly IEquipoService _equipoService;

        public EquiposController(IEquipoService equipoService)
        {
            _equipoService = equipoService;
        }

        // GET: api/equipos -> Lectura general para planificación
        [HttpGet]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<List<EquipoResponseDto>>> GetAll()
        {
            return Ok(await _equipoService.GetAllAsync());
        }

        // GET: api/equipos/disponibles -> Asignación de recursos a escenas
        [HttpGet("disponibles")]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<List<EquipoResponseDto>>> GetDisponibles()
        {
            return Ok(await _equipoService.GetDisponiblesAsync());
        }

        // GET: api/equipos/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Administrador,TecnicoAV,Productor")]
        public async Task<ActionResult<EquipoResponseDto>> GetById(int id)
        {
            var equipo = await _equipoService.GetByIdAsync(id);
            if (equipo is null) return NotFound();
            return Ok(equipo);
        }

        // POST: api/equipos
        [HttpPost]
        [Authorize(Roles = "Administrador,TecnicoAV")]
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

        // PUT: api/equipos/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador,TecnicoAV")]
        public async Task<IActionResult> Update(int id, [FromBody] EquipoUpdateDto dto)
        {
            var actualizado = await _equipoService.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        // DELETE: api/equipos/5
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