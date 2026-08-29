using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MediaFlow.API.Services
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpiraMinutos { get; set; } = 120;
    }
    public class AuthService : IAuthService
    {
        private readonly MediaFlowDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(MediaFlowDbContext context, IConfiguration configuration)
        {
            _context = context;

            // Lee la sección "Jwt" de appsettings.json
            _jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>()
                ?? throw new InvalidOperationException("No se encontró la configuración 'Jwt' en appsettings.json");
        }

        public async Task<TokenResponseDto> RegistrarAsync(RegistroUsuarioDto dto)
        {
            var existeEmail = await _context.Usuarios
                .AnyAsync(u => u.Email == dto.Email);

            if (existeEmail)
                throw new InvalidOperationException("Ya existe un usuario registrado con ese email.");

            var rolExiste = await _context.Roles.AnyAsync(r => r.Id == dto.RolId);
            if (!rolExiste)
                throw new InvalidOperationException("El rol especificado no existe.");

            var usuario = new Usuario
            {
                NombreCompleto = dto.NombreCompleto,
                Email = dto.Email,
                RolId = dto.RolId,
                Activo = true,
                FechaCreacion = DateTime.UtcNow
            };

            // Se hashea la contraseña con BCrypt; nunca se guarda en texto plano.
            // BCrypt.Net genera su propio salt internamente y lo incluye en el hash resultante.
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // Se vuelve a cargar con el Rol incluido para armar el token/respuesta
            await _context.Entry(usuario).Reference(u => u.Rol).LoadAsync();

            return GenerarToken(usuario);
        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario is null || !usuario.Activo)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var esValida = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash);

            if (!esValida)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            return GenerarToken(usuario);
        }

        // ---------------------------------------------------
        // Genera el JWT con los claims básicos: Id, Email, Rol
        // ---------------------------------------------------
        private TokenResponseDto GenerarToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                new Claim(ClaimTypes.Role, usuario.Rol?.Nombre ?? string.Empty)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expira = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiraMinutos);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expira,
                signingCredentials: credenciales
            );

            return new TokenResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expira = expira,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol?.Nombre ?? string.Empty
            };
        }
    }
}
