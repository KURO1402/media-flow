using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace MediaFlow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/registro
        // Usado normalmente por un Administrador para dar de alta usuarios
        // (Productor, TecnicoAV, EquipoProduccion) desde la app Web.
        [HttpPost("registro")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenResponseDto>> Registro([FromBody] RegistroUsuarioDto dto)
        {
            try
            {
                var resultado = await _authService.RegistrarAsync(dto);
                return Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                // Ej: email duplicado, rol inexistente
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // POST: api/auth/login
        // Usado por las 3 aplicaciones (Web, Windows, Móvil) para autenticarse
        // contra la misma API y obtener el JWT.
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenResponseDto>> Login([FromBody] LoginDto dto)
        {
            try
            {
                var resultado = await _authService.LoginAsync(dto);
                return Ok(resultado);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
        }
    }
}