using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,TecnicoAV")]
    public class MantenimientosController : ControllerBase
    {
        private readonly IMantenimientoService _mantenimientoService;

        public MantenimientosController(IMantenimientoService mantenimientoService)
        {
            _mantenimientoService = mantenimientoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MantenimientoResponseDto>>> GetAll()
        {
            return Ok(await _mantenimientoService.GetAllAsync());
        }

        [HttpGet("por-equipo/{equipoId:int}")]
        public async Task<ActionResult<List<MantenimientoResponseDto>>> GetByEquipo(int equipoId)
        {
            return Ok(await _mantenimientoService.GetByEquipoAsync(equipoId));
        }

        [HttpPost]
        public async Task<ActionResult<MantenimientoResponseDto>> Create([FromBody] MantenimientoCreateDto dto)
        {
            try
            {
                var creado = await _mantenimientoService.CreateAsync(dto);
                return Ok(creado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // PATCH: api/mantenimientos/5/finalizar -> vuelve a poner el equipo como Disponible
        [HttpPatch("{id:int}/finalizar")]
        public async Task<IActionResult> Finalizar(int id)
        {
            var finalizado = await _mantenimientoService.FinalizarAsync(id);
            if (!finalizado) return NotFound();
            return NoContent();
        }
    }
}
