using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // cualquier usuario autenticado, sin importar el rol, puede consultar
    public class EscenasController : ControllerBase
    {
        private readonly IEscenaService _escenaService;

        public EscenasController(IEscenaService escenaService)
        {
            _escenaService = escenaService;
        }

        // GET: api/escenas  -> accesible para Productor, TecnicoAV y EquipoProduccion
        [HttpGet]
        public async Task<ActionResult<List<EscenaResponseDto>>> GetAll()
        {
            return Ok(await _escenaService.GetAllAsync());
        }

        // GET: api/escenas/por-proyecto/3
        [HttpGet("por-proyecto/{proyectoId:int}")]
        public async Task<ActionResult<List<EscenaResponseDto>>> GetByProyecto(int proyectoId)
        {
            return Ok(await _escenaService.GetByProyectoAsync(proyectoId));
        }

        // GET: api/escenas/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EscenaResponseDto>> GetById(int id)
        {
            var escena = await _escenaService.GetByIdAsync(id);
            if (escena is null) return NotFound();
            return Ok(escena);
        }

        // POST: api/escenas  -> solo quien planifica (Productor/Administrador)
        [HttpPost]
        [Authorize(Roles = "Administrador,Productor")]
        public async Task<ActionResult<EscenaResponseDto>> Create([FromBody] EscenaCreateDto dto)
        {
            try
            {
                var creada = await _escenaService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT: api/escenas/5  -> solo Productor/Administrador (móvil actualiza el Estado
        // indirectamente a través del endpoint de Grabaciones, no aquí)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador,Productor")]
        public async Task<IActionResult> Update(int id, [FromBody] EscenaUpdateDto dto)
        {
            var actualizado = await _escenaService.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        // DELETE: api/escenas/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _escenaService.DeleteAsync(id);
            if (!eliminado) return NotFound();
            return NoContent();
        }
    }
}
