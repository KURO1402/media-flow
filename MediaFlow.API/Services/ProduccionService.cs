using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class ProduccionService : IProduccionService
    {
        private readonly MediaFlowDbContext _context;

        public ProduccionService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProduccionResponseDto>> GetAllAsync()
        {
            return await _context.Producciones
                .Include(p => p.UsuarioResponsable)
                .Include(p => p.Proyectos)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProduccionResponseDto?> GetByIdAsync(int id)
        {
            var produccion = await _context.Producciones
                .Include(p => p.UsuarioResponsable)
                .Include(p => p.Proyectos)
                .FirstOrDefaultAsync(p => p.Id == id);

            return produccion is null ? null : MapToDto(produccion);
        }

        public async Task<ProduccionResponseDto> CreateAsync(ProduccionCreateDto dto, int usuarioActualId, bool esAdministrador)
        {
            // Regla de seguridad: un Productor solo puede crear producciones a su propio nombre.
            // Solo un Administrador puede asignar un responsable distinto.
            var responsableId = esAdministrador ? dto.UsuarioResponsableId : usuarioActualId;

            var existeResponsable = await _context.Usuarios.AnyAsync(u => u.Id == responsableId);
            if (!existeResponsable)
                throw new InvalidOperationException("El usuario responsable especificado no existe.");

            var produccion = new Produccion
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                UsuarioResponsableId = responsableId
            };

            _context.Producciones.Add(produccion);
            await _context.SaveChangesAsync();

            await _context.Entry(produccion).Reference(p => p.UsuarioResponsable).LoadAsync();

            return MapToDto(produccion);
        }

        public async Task<bool> UpdateAsync(int id, ProduccionUpdateDto dto, int usuarioActualId, bool esAdministrador)
        {
            var produccion = await _context.Producciones.FirstOrDefaultAsync(p => p.Id == id);
            if (produccion is null) return false;

            // Un Productor solo puede editar sus propias producciones.
            if (!esAdministrador && produccion.UsuarioResponsableId != usuarioActualId)
                throw new UnauthorizedAccessException("No tiene permisos para modificar esta producción.");

            produccion.Nombre = dto.Nombre;
            produccion.Descripcion = dto.Descripcion;
            produccion.FechaInicio = dto.FechaInicio;
            produccion.FechaFin = dto.FechaFin;

            if (esAdministrador)
                produccion.UsuarioResponsableId = dto.UsuarioResponsableId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produccion = await _context.Producciones.FirstOrDefaultAsync(p => p.Id == id);
            if (produccion is null) return false;

            _context.Producciones.Remove(produccion);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ProduccionResponseDto MapToDto(Produccion p) => new()
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            FechaInicio = p.FechaInicio,
            FechaFin = p.FechaFin,
            UsuarioResponsableNombre = p.UsuarioResponsable?.NombreCompleto ?? string.Empty,
            CantidadProyectos = p.Proyectos?.Count ?? 0
        };
    }
}
