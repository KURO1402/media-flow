using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class IncidenciaService : IIncidenciaService
    {
        private readonly MediaFlowDbContext _context;

        public IncidenciaService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<IncidenciaResponseDto>> GetAllAsync()
        {
            return await _context.Incidencias
                .Include(i => i.UsuarioReporta)
                .Select(i => MapToDto(i))
                .ToListAsync();
        }

        public async Task<List<IncidenciaResponseDto>> GetByGrabacionAsync(int grabacionId)
        {
            return await _context.Incidencias
                .Include(i => i.UsuarioReporta)
                .Where(i => i.GrabacionId == grabacionId)
                .Select(i => MapToDto(i))
                .ToListAsync();
        }

        // El TecnicoAV usa esto en Windows para ver qué incidencias reportadas desde
        // el móvil siguen sin resolver (otro punto de integración Móvil -> Windows).
        public async Task<List<IncidenciaResponseDto>> GetPendientesAsync()
        {
            return await _context.Incidencias
                .Include(i => i.UsuarioReporta)
                .Where(i => !i.Resuelta)
                .Select(i => MapToDto(i))
                .ToListAsync();
        }

        public async Task<IncidenciaResponseDto> CreateAsync(IncidenciaCreateDto dto, int usuarioActualId)
        {
            var existeGrabacion = await _context.Grabaciones.AnyAsync(g => g.Id == dto.GrabacionId);
            if (!existeGrabacion)
                throw new InvalidOperationException("La grabación especificada no existe.");

            var incidencia = new Incidencia
            {
                GrabacionId = dto.GrabacionId,
                Tipo = dto.Tipo,
                Gravedad = dto.Gravedad,
                Descripcion = dto.Descripcion,
                UsuarioReportaId = usuarioActualId, // se toma del token, no del body
                FechaReporte = DateTime.UtcNow,
                Resuelta = false
            };

            _context.Incidencias.Add(incidencia);
            await _context.SaveChangesAsync();

            await _context.Entry(incidencia).Reference(i => i.UsuarioReporta).LoadAsync();

            return MapToDto(incidencia);
        }

        // Normalmente la resuelve el TecnicoAV desde Windows (ej: incidencia técnica de cámara).
        public async Task<bool> ResolverAsync(int id, IncidenciaResolverDto dto)
        {
            var incidencia = await _context.Incidencias.FirstOrDefaultAsync(i => i.Id == id);
            if (incidencia is null) return false;

            incidencia.Resuelta = dto.Resuelta;
            await _context.SaveChangesAsync();
            return true;
        }

        private static IncidenciaResponseDto MapToDto(Incidencia i) => new()
        {
            Id = i.Id,
            Tipo = i.Tipo.ToString(),
            Gravedad = i.Gravedad.ToString(),
            Descripcion = i.Descripcion,
            FechaReporte = i.FechaReporte,
            Resuelta = i.Resuelta,
            UsuarioReportaNombre = i.UsuarioReporta?.NombreCompleto ?? string.Empty
        };
    }
}
