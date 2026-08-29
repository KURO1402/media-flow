using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,EquipoProduccion,TecnicoAV")]
    public class IncidenciasController : ControllerBase
    {
        private readonly IIncidenciaService _incidenciaService;

        public IncidenciasController(IIncidenciaService incidenciaService)
        {
            _incidenciaService = incidenciaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<IncidenciaResponseDto>>> GetAll()
        {
            return Ok(await _incidenciaService.GetAllAsync());
        }

        [HttpGet("por-grabacion/{grabacionId:int}")]
        public async Task<ActionResult<List<IncidenciaResponseDto>>> GetByGrabacion(int grabacionId)
        {
            return Ok(await _incidenciaService.GetByGrabacionAsync(grabacionId));
        }

        // GET: api/incidencias/pendientes -> lo consulta el TecnicoAV desde Windows
        [HttpGet("pendientes")]
        [Authorize(Roles = "Administrador,TecnicoAV")]
        public async Task<ActionResult<List<IncidenciaResponseDto>>> GetPendientes()
        {
            return Ok(await _incidenciaService.GetPendientesAsync());
        }

        // POST: api/incidencias  -> lo reporta el equipo de producción desde el móvil
        [HttpPost]
        [Authorize(Roles = "Administrador,EquipoProduccion")]
        public async Task<ActionResult<IncidenciaResponseDto>> Create([FromBody] IncidenciaCreateDto dto)
        {
            try
            {
                var usuarioActualId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub")!);

                var creada = await _incidenciaService.CreateAsync(dto, usuarioActualId);
                return Ok(creada);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PATCH: api/incidencias/5/resolver -> lo confirma el TecnicoAV desde Windows
        [HttpPatch("{id:int}/resolver")]
        [Authorize(Roles = "Administrador,TecnicoAV")]
        public async Task<IActionResult> Resolver(int id, [FromBody] IncidenciaResolverDto dto)
        {
            var resuelto = await _incidenciaService.ResolverAsync(id, dto);
            if (!resuelto) return NotFound();
            return NoContent();
        }
    }
}
