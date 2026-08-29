using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Productor")]
    public class ProyectosController : ControllerBase
    {
        private readonly IProyectoService _proyectoService;

        public ProyectosController(IProyectoService proyectoService)
        {
            _proyectoService = proyectoService;
        }

        // GET: api/proyectos
        [HttpGet]
        public async Task<ActionResult<List<ProyectoResponseDto>>> GetAll()
        {
            return Ok(await _proyectoService.GetAllAsync());
        }

        // GET: api/proyectos/por-produccion/3
        [HttpGet("por-produccion/{produccionId:int}")]
        public async Task<ActionResult<List<ProyectoResponseDto>>> GetByProduccion(int produccionId)
        {
            return Ok(await _proyectoService.GetByProduccionAsync(produccionId));
        }

        // GET: api/proyectos/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProyectoResponseDto>> GetById(int id)
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            if (proyecto is null) return NotFound();
            return Ok(proyecto);
        }

        // POST: api/proyectos
        [HttpPost]
        public async Task<ActionResult<ProyectoResponseDto>> Create([FromBody] ProyectoCreateDto dto)
        {
            try
            {
                var creado = await _proyectoService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT: api/proyectos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProyectoUpdateDto dto)
        {
            var actualizado = await _proyectoService.UpdateAsync(id, dto);
            if (!actualizado) return NotFound();
            return NoContent();
        }

        // DELETE: api/proyectos/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _proyectoService.DeleteAsync(id);
            if (!eliminado) return NotFound();
            return NoContent();
        }
    }
}
