using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,EquipoProduccion,Productor")]
    public class MaterialAudiovisualController : ControllerBase
    {
        private readonly IMaterialAudiovisualService _materialService;

        public MaterialAudiovisualController(IMaterialAudiovisualService materialService)
        {
            _materialService = materialService;
        }

        [HttpGet("por-grabacion/{grabacionId:int}")]
        public async Task<ActionResult<List<MaterialAudiovisualResponseDto>>> GetByGrabacion(int grabacionId)
        {
            return Ok(await _materialService.GetByGrabacionAsync(grabacionId));
        }

        // POST: api/materialaudiovisual  -> lo sube el móvil al finalizar, o el Productor desde Web
        [HttpPost]
        public async Task<ActionResult<MaterialAudiovisualResponseDto>> Create([FromBody] MaterialAudiovisualCreateDto dto)
        {
            try
            {
                var creado = await _materialService.CreateAsync(dto);
                return Ok(creado);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
