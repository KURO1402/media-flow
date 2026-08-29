using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class ProyectoService : IProyectoService
    {
        private readonly MediaFlowDbContext _context;

        public ProyectoService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProyectoResponseDto>> GetAllAsync()
        {
            return await _context.Proyectos
                .Include(p => p.Produccion)
                .Include(p => p.Escenas)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<List<ProyectoResponseDto>> GetByProduccionAsync(int produccionId)
        {
            return await _context.Proyectos
                .Include(p => p.Produccion)
                .Include(p => p.Escenas)
                .Where(p => p.ProduccionId == produccionId)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProyectoResponseDto?> GetByIdAsync(int id)
        {
            var proyecto = await _context.Proyectos
                .Include(p => p.Produccion)
                .Include(p => p.Escenas)
                .FirstOrDefaultAsync(p => p.Id == id);

            return proyecto is null ? null : MapToDto(proyecto);
        }

        public async Task<ProyectoResponseDto> CreateAsync(ProyectoCreateDto dto)
        {
            var existeProduccion = await _context.Producciones.AnyAsync(pr => pr.Id == dto.ProduccionId);
            if (!existeProduccion)
                throw new InvalidOperationException("La producción especificada no existe.");

            var proyecto = new Proyecto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                ProduccionId = dto.ProduccionId,
                Estado = EstadoProyecto.Planificacion
            };

            _context.Proyectos.Add(proyecto);
            await _context.SaveChangesAsync();

            await _context.Entry(proyecto).Reference(p => p.Produccion).LoadAsync();

            return MapToDto(proyecto);
        }

        public async Task<bool> UpdateAsync(int id, ProyectoUpdateDto dto)
        {
            var proyecto = await _context.Proyectos.FirstOrDefaultAsync(p => p.Id == id);
            if (proyecto is null) return false;

            proyecto.Nombre = dto.Nombre;
            proyecto.Descripcion = dto.Descripcion;
            proyecto.FechaInicio = dto.FechaInicio;
            proyecto.FechaFin = dto.FechaFin;
            proyecto.Estado = dto.Estado;
            proyecto.ProduccionId = dto.ProduccionId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var proyecto = await _context.Proyectos.FirstOrDefaultAsync(p => p.Id == id);
            if (proyecto is null) return false;

            _context.Proyectos.Remove(proyecto);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ProyectoResponseDto MapToDto(Proyecto p) => new()
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            Estado = p.Estado.ToString(),
            FechaInicio = p.FechaInicio,
            FechaFin = p.FechaFin,
            ProduccionNombre = p.Produccion?.Nombre ?? string.Empty,
            CantidadEscenas = p.Escenas?.Count ?? 0
        };
    }
}
