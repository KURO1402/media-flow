using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class AsignacionEquipoService : IAsignacionEquipoService
    {
        private readonly MediaFlowDbContext _context;

        public AsignacionEquipoService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<AsignacionEquipoResponseDto>> GetAllAsync()
        {
            return await _context.AsignacionEquipos
                .Include(a => a.Escena)
                .Include(a => a.Equipo)
                .Select(a => MapToDto(a))
                .ToListAsync();
        }

        public async Task<List<AsignacionEquipoResponseDto>> GetByEscenaAsync(int escenaId)
        {
            return await _context.AsignacionEquipos
                .Include(a => a.Escena)
                .Include(a => a.Equipo)
                .Where(a => a.EscenaId == escenaId)
                .Select(a => MapToDto(a))
                .ToListAsync();
        }

        public async Task<AsignacionEquipoResponseDto> CreateAsync(AsignacionEquipoCreateDto dto)
        {
            var escena = await _context.Escenas.AnyAsync(e => e.Id == dto.EscenaId);
            if (!escena)
                throw new InvalidOperationException("La escena especificada no existe.");

            var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.Id == dto.EquipoId);
            if (equipo is null)
                throw new InvalidOperationException("El equipo especificado no existe.");

            if (equipo.Estado != EstadoEquipo.Disponible)
                throw new InvalidOperationException($"El equipo no está disponible (estado actual: {equipo.Estado}).");

            var asignacion = new AsignacionEquipo
            {
                EscenaId = dto.EscenaId,
                EquipoId = dto.EquipoId,
                Observaciones = dto.Observaciones,
                FechaAsignacion = DateTime.UtcNow
            };

            // Regla de sincronización: el equipo queda "Asignado" hasta que se devuelva.
            equipo.Estado = EstadoEquipo.Asignado;

            _context.AsignacionEquipos.Add(asignacion);
            await _context.SaveChangesAsync();

            await _context.Entry(asignacion).Reference(a => a.Escena).LoadAsync();
            await _context.Entry(asignacion).Reference(a => a.Equipo).LoadAsync();

            return MapToDto(asignacion);
        }

        public async Task<bool> DevolverAsync(int id, AsignacionEquipoDevolucionDto dto)
        {
            var asignacion = await _context.AsignacionEquipos
                .Include(a => a.Equipo)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asignacion is null || asignacion.Equipo is null) return false;

            asignacion.FechaDevolucion = dto.FechaDevolucion;
            asignacion.Observaciones = dto.Observaciones ?? asignacion.Observaciones;

            // El equipo vuelve a estar disponible para otra escena.
            asignacion.Equipo.Estado = EstadoEquipo.Disponible;

            await _context.SaveChangesAsync();
            return true;
        }

        private static AsignacionEquipoResponseDto MapToDto(AsignacionEquipo a) => new()
        {
            Id = a.Id,
            EscenaNumero = a.Escena?.NumeroEscena ?? string.Empty,
            EquipoNombre = a.Equipo?.Nombre ?? string.Empty,
            FechaAsignacion = a.FechaAsignacion,
            FechaDevolucion = a.FechaDevolucion,
            Observaciones = a.Observaciones
        };
    }
}
