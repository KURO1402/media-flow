using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class MantenimientoService : IMantenimientoService
    {
        private readonly MediaFlowDbContext _context;

        public MantenimientoService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<MantenimientoResponseDto>> GetAllAsync()
        {
            return await _context.Mantenimientos
                .Include(m => m.Equipo)
                .Include(m => m.TecnicoResponsable)
                .Select(m => MapToDto(m))
                .ToListAsync();
        }

        public async Task<List<MantenimientoResponseDto>> GetByEquipoAsync(int equipoId)
        {
            return await _context.Mantenimientos
                .Include(m => m.Equipo)
                .Include(m => m.TecnicoResponsable)
                .Where(m => m.EquipoId == equipoId)
                .Select(m => MapToDto(m))
                .ToListAsync();
        }

        public async Task<MantenimientoResponseDto> CreateAsync(MantenimientoCreateDto dto)
        {
            var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.Id == dto.EquipoId);
            if (equipo is null)
                throw new InvalidOperationException("El equipo especificado no existe.");

            if (equipo.Estado == EstadoEquipo.Asignado)
                throw new InvalidOperationException("No se puede enviar a mantenimiento un equipo que está asignado a una escena.");

            var mantenimiento = new Mantenimiento
            {
                EquipoId = dto.EquipoId,
                FechaMantenimiento = dto.FechaMantenimiento,
                Descripcion = dto.Descripcion,
                Costo = dto.Costo,
                TecnicoResponsableId = dto.TecnicoResponsableId,
                ProximoMantenimiento = dto.ProximoMantenimiento
            };

            // Regla de sincronización: al entrar a mantenimiento, el equipo deja de estar disponible.
            equipo.Estado = EstadoEquipo.EnMantenimiento;

            _context.Mantenimientos.Add(mantenimiento);
            await _context.SaveChangesAsync();

            await _context.Entry(mantenimiento).Reference(m => m.Equipo).LoadAsync();
            await _context.Entry(mantenimiento).Reference(m => m.TecnicoResponsable).LoadAsync();

            return MapToDto(mantenimiento);
        }

        // Marca el equipo como disponible de nuevo al terminar el mantenimiento.
        public async Task<bool> FinalizarAsync(int id)
        {
            var mantenimiento = await _context.Mantenimientos
                .Include(m => m.Equipo)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mantenimiento is null || mantenimiento.Equipo is null) return false;

            mantenimiento.Equipo.Estado = EstadoEquipo.Disponible;
            await _context.SaveChangesAsync();
            return true;
        }

        private static MantenimientoResponseDto MapToDto(Mantenimiento m) => new()
        {
            Id = m.Id,
            EquipoNombre = m.Equipo?.Nombre ?? string.Empty,
            FechaMantenimiento = m.FechaMantenimiento,
            Descripcion = m.Descripcion,
            Costo = m.Costo,
            TecnicoResponsableNombre = m.TecnicoResponsable?.NombreCompleto,
            ProximoMantenimiento = m.ProximoMantenimiento
        };
    }
}
