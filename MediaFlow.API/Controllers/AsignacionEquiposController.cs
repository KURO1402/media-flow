using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Productor,TecnicoAV")]
    public class AsignacionEquiposController : ControllerBase
    {
        private readonly IAsignacionEquipoService _asignacionService;

        public AsignacionEquiposController(IAsignacionEquipoService asignacionService)
        {
            _asignacionService = asignacionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AsignacionEquipoResponseDto>>> GetAll()
        {
            return Ok(await _asignacionService.GetAllAsync());
        }

        [HttpGet("por-escena/{escenaId:int}")]
        public async Task<ActionResult<List<AsignacionEquipoResponseDto>>> GetByEscena(int escenaId)
        {
            return Ok(await _asignacionService.GetByEscenaAsync(escenaId));
        }

        // POST: api/asignacionequipos  -> el Productor asigna el recurso desde Web
        [HttpPost]
        public async Task<ActionResult<AsignacionEquipoResponseDto>> Create([FromBody] AsignacionEquipoCreateDto dto)
        {
            try
            {
                var creada = await _asignacionService.CreateAsync(dto);
                return Ok(creada);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PATCH: api/asignacionequipos/5/devolver -> normalmente lo confirma el TecnicoAV desde Windows
        [HttpPatch("{id:int}/devolver")]
        [Authorize(Roles = "Administrador,TecnicoAV")]
        public async Task<IActionResult> Devolver(int id, [FromBody] AsignacionEquipoDevolucionDto dto)
        {
            var devuelto = await _asignacionService.DevolverAsync(id, dto);
            if (!devuelto) return NotFound();
            return NoContent();
        }
    }
}
