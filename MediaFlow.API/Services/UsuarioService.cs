using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MediaFlow.API.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly MediaFlowDbContext _context;

        public UsuarioService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<UsuarioResponseDto>> GetAllUsuariosAsync()
        {
            return await _context.Usuarios
                .AsNoTracking()
                .Select((Usuario u) => new UsuarioResponseDto
                {
                    Id = u.Id,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email,
                    Activo = u.Activo,
                    RolNombre = u.Rol != null ? u.Rol.Nombre : string.Empty
                })
                .ToListAsync();
        }
    }
}