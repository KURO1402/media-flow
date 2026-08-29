using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class EscenaService : IEscenaService
    {
        private readonly MediaFlowDbContext _context;

        public EscenaService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<EscenaResponseDto>> GetAllAsync()
        {
            return await _context.Escenas
                .Include(e => e.Proyecto)
                .Include(e => e.Locacion)
                .Select(e => MapToDto(e))
                .ToListAsync();
        }

        public async Task<List<EscenaResponseDto>> GetByProyectoAsync(int proyectoId)
        {
            return await _context.Escenas
                .Include(e => e.Proyecto)
                .Include(e => e.Locacion)
                .Where(e => e.ProyectoId == proyectoId)
                .Select(e => MapToDto(e))
                .ToListAsync();
        }

        public async Task<EscenaResponseDto?> GetByIdAsync(int id)
        {
            var escena = await _context.Escenas
                .Include(e => e.Proyecto)
                .Include(e => e.Locacion)
                .FirstOrDefaultAsync(e => e.Id == id);

            return escena is null ? null : MapToDto(escena);
        }

        public async Task<EscenaResponseDto> CreateAsync(EscenaCreateDto dto)
        {
            var existeProyecto = await _context.Proyectos.AnyAsync(p => p.Id == dto.ProyectoId);
            if (!existeProyecto)
                throw new InvalidOperationException("El proyecto especificado no existe.");

            var existeLocacion = await _context.Locaciones.AnyAsync(l => l.Id == dto.LocacionId);
            if (!existeLocacion)
                throw new InvalidOperationException("La locación especificada no existe.");

            var escena = new Escena
            {
                NumeroEscena = dto.NumeroEscena,
                Descripcion = dto.Descripcion,
                FechaProgramada = dto.FechaProgramada,
                ProyectoId = dto.ProyectoId,
                LocacionId = dto.LocacionId,
                Estado = EstadoEscena.Programada
            };

            _context.Escenas.Add(escena);
            await _context.SaveChangesAsync();

            await _context.Entry(escena).Reference(e => e.Proyecto).LoadAsync();
            await _context.Entry(escena).Reference(e => e.Locacion).LoadAsync();

            return MapToDto(escena);
        }

        public async Task<bool> UpdateAsync(int id, EscenaUpdateDto dto)
        {
            var escena = await _context.Escenas.FirstOrDefaultAsync(e => e.Id == id);
            if (escena is null) return false;

            escena.NumeroEscena = dto.NumeroEscena;
            escena.Descripcion = dto.Descripcion;
            escena.FechaProgramada = dto.FechaProgramada;
            escena.ProyectoId = dto.ProyectoId;
            escena.LocacionId = dto.LocacionId;
            escena.Estado = dto.Estado;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var escena = await _context.Escenas.FirstOrDefaultAsync(e => e.Id == id);
            if (escena is null) return false;

            _context.Escenas.Remove(escena);
            await _context.SaveChangesAsync();
            return true;
        }

        private static EscenaResponseDto MapToDto(Escena e) => new()
        {
            Id = e.Id,
            NumeroEscena = e.NumeroEscena,
            Descripcion = e.Descripcion,
            FechaProgramada = e.FechaProgramada,
            Estado = e.Estado.ToString(),
            ProyectoNombre = e.Proyecto?.Nombre ?? string.Empty,
            LocacionNombre = e.Locacion?.Nombre ?? string.Empty
        };
    }
}
