using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class GrabacionService : IGrabacionService
    {
        private readonly MediaFlowDbContext _context;

        public GrabacionService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<GrabacionResponseDto>> GetAllAsync()
        {
            return await _context.Grabaciones
                .Include(g => g.Escena)
                .Include(g => g.Usuario)
                .Select(g => MapToDto(g))
                .ToListAsync();
        }

        public async Task<List<GrabacionResponseDto>> GetByEscenaAsync(int escenaId)
        {
            return await _context.Grabaciones
                .Include(g => g.Escena)
                .Include(g => g.Usuario)
                .Where(g => g.EscenaId == escenaId)
                .Select(g => MapToDto(g))
                .ToListAsync();
        }

        public async Task<GrabacionResponseDto?> GetByIdAsync(int id)
        {
            var grabacion = await _context.Grabaciones
                .Include(g => g.Escena)
                .Include(g => g.Usuario)
                .FirstOrDefaultAsync(g => g.Id == id);

            return grabacion is null ? null : MapToDto(grabacion);
        }

        // El equipo de producción llega a la locación y marca "Iniciar" en el móvil.
        public async Task<GrabacionResponseDto> IniciarAsync(int escenaId, int usuarioActualId)
        {
            var escena = await _context.Escenas.FirstOrDefaultAsync(e => e.Id == escenaId);
            if (escena is null)
                throw new InvalidOperationException("La escena especificada no existe.");

            var yaHayGrabacionEnCurso = await _context.Grabaciones
                .AnyAsync(g => g.EscenaId == escenaId && g.Estado == EstadoGrabacion.EnCurso);

            if (yaHayGrabacionEnCurso)
                throw new InvalidOperationException("Ya existe una grabación en curso para esta escena.");

            var grabacion = new Grabacion
            {
                EscenaId = escenaId,
                UsuarioId = usuarioActualId,
                FechaHoraInicio = DateTime.UtcNow,
                Estado = EstadoGrabacion.EnCurso
            };

            // Sincroniza el estado de la Escena con lo que pasa en campo.
            escena.Estado = EstadoEscena.EnGrabacion;

            _context.Grabaciones.Add(grabacion);
            await _context.SaveChangesAsync();

            await _context.Entry(grabacion).Reference(g => g.Escena).LoadAsync();
            await _context.Entry(grabacion).Reference(g => g.Usuario).LoadAsync();

            return MapToDto(grabacion);
        }

        // Al terminar de grabar la escena, se marca "Finalizar" en el móvil.
        public async Task<bool> FinalizarAsync(int id, GrabacionFinalizarDto dto)
        {
            var grabacion = await _context.Grabaciones
                .Include(g => g.Escena)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (grabacion is null) return false;

            grabacion.FechaHoraFin = DateTime.UtcNow;
            grabacion.Estado = EstadoGrabacion.Finalizada;
            grabacion.Observaciones = dto.Observaciones;

            if (grabacion.Escena is not null)
                grabacion.Escena.Estado = EstadoEscena.Grabada;

            await _context.SaveChangesAsync();
            return true;
        }

        private static GrabacionResponseDto MapToDto(Grabacion g) => new()
        {
            Id = g.Id,
            EscenaNumero = g.Escena?.NumeroEscena ?? string.Empty,
            UsuarioNombre = g.Usuario?.NombreCompleto ?? string.Empty,
            FechaHoraInicio = g.FechaHoraInicio,
            FechaHoraFin = g.FechaHoraFin,
            Estado = g.Estado.ToString(),
            Observaciones = g.Observaciones
        };
    }
}
