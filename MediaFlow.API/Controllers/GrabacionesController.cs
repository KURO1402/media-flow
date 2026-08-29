using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,EquipoProduccion,Productor")] // Productor puede consultar avance desde Web
    public class GrabacionesController : ControllerBase
    {
        private readonly IGrabacionService _grabacionService;

        public GrabacionesController(IGrabacionService grabacionService)
        {
            _grabacionService = grabacionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<GrabacionResponseDto>>> GetAll()
        {
            return Ok(await _grabacionService.GetAllAsync());
        }

        [HttpGet("por-escena/{escenaId:int}")]
        public async Task<ActionResult<List<GrabacionResponseDto>>> GetByEscena(int escenaId)
        {
            return Ok(await _grabacionService.GetByEscenaAsync(escenaId));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GrabacionResponseDto>> GetById(int id)
        {
            var grabacion = await _grabacionService.GetByIdAsync(id);
            if (grabacion is null) return NotFound();
            return Ok(grabacion);
        }

        // POST: api/grabaciones/iniciar/5  (5 = EscenaId)
        // Solo el equipo de producción en campo puede iniciar una grabación.
        [HttpPost("iniciar/{escenaId:int}")]
        [Authorize(Roles = "Administrador,EquipoProduccion")]
        public async Task<ActionResult<GrabacionResponseDto>> Iniciar(int escenaId)
        {
            try
            {
                var usuarioActualId = ObtenerUsuarioActualId();
                var grabacion = await _grabacionService.IniciarAsync(escenaId, usuarioActualId);
                return CreatedAtAction(nameof(GetById), new { id = grabacion.Id }, grabacion);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PATCH: api/grabaciones/5/finalizar
        [HttpPatch("{id:int}/finalizar")]
        [Authorize(Roles = "Administrador,EquipoProduccion")]
        public async Task<IActionResult> Finalizar(int id, [FromBody] GrabacionFinalizarDto dto)
        {
            var finalizada = await _grabacionService.FinalizarAsync(id, dto);
            if (!finalizada) return NotFound();
            return NoContent();
        }

        private int ObtenerUsuarioActualId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")!);
        }
    }
}
