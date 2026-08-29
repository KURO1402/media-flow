using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Productor")]
    public class ProduccionesController : ControllerBase
    {
        private readonly IProduccionService _produccionService;

        public ProduccionesController(IProduccionService produccionService)
        {
            _produccionService = produccionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProduccionResponseDto>>> GetAll()
        {
            var producciones = await _produccionService.GetAllAsync();
            return Ok(producciones);
        }

        // GET: api/producciones/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProduccionResponseDto>> GetById(int id)
        {
            var produccion = await _produccionService.GetByIdAsync(id);
            if (produccion is null) return NotFound();
            return Ok(produccion);
        }

        // POST: api/producciones
        [HttpPost]
        public async Task<ActionResult<ProduccionResponseDto>> Create([FromBody] ProduccionCreateDto dto)
        {
            try
            {
                var (usuarioId, esAdministrador) = ObtenerUsuarioActual();
                var creada = await _produccionService.CreateAsync(dto, usuarioId, esAdministrador);
                return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PUT: api/producciones/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProduccionUpdateDto dto)
        {
            try
            {
                var (usuarioId, esAdministrador) = ObtenerUsuarioActual();
                var actualizado = await _produccionService.UpdateAsync(id, dto, usuarioId, esAdministrador);
                if (!actualizado) return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        // DELETE: api/producciones/5
        // Solo Administrador puede eliminar una producción completa (y en cascada sus proyectos/escenas).
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _produccionService.DeleteAsync(id);
            if (!eliminado) return NotFound();
            return NoContent();
        }

        // Extrae el Id de usuario y si es Administrador, a partir de los claims del JWT.
        private (int usuarioId, bool esAdministrador) ObtenerUsuarioActual()
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")!);
            var esAdministrador = User.IsInRole("Administrador");
            return (usuarioId, esAdministrador);
        }
    }
}
