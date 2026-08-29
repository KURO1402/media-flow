using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly MediaFlowDbContext _context;

        public EquipoService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<EquipoResponseDto>> GetAllAsync()
        {
            return await _context.Equipos
                .Select(e => MapToDto(e))
                .ToListAsync();
        }

        public async Task<List<EquipoResponseDto>> GetDisponiblesAsync()
        {
            return await _context.Equipos
                .Where(e => e.Estado == EstadoEquipo.Disponible)
                .Select(e => MapToDto(e))
                .ToListAsync();
        }

        public async Task<EquipoResponseDto?> GetByIdAsync(int id)
        {
            var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.Id == id);
            return equipo is null ? null : MapToDto(equipo);
        }

        public async Task<EquipoResponseDto> CreateAsync(EquipoCreateDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.NumeroSerie))
            {
                var existeSerie = await _context.Equipos.AnyAsync(e => e.NumeroSerie == dto.NumeroSerie);
                if (existeSerie)
                    throw new InvalidOperationException("Ya existe un equipo con ese número de serie.");
            }

            var equipo = new Equipo
            {
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                NumeroSerie = dto.NumeroSerie,
                FechaAdquisicion = dto.FechaAdquisicion,
                Estado = EstadoEquipo.Disponible
            };

            _context.Equipos.Add(equipo);
            await _context.SaveChangesAsync();

            return MapToDto(equipo);
        }

        public async Task<bool> UpdateAsync(int id, EquipoUpdateDto dto)
        {
            var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.Id == id);
            if (equipo is null) return false;

            equipo.Nombre = dto.Nombre;
            equipo.Tipo = dto.Tipo;
            equipo.Marca = dto.Marca;
            equipo.Modelo = dto.Modelo;
            equipo.NumeroSerie = dto.NumeroSerie;
            equipo.FechaAdquisicion = dto.FechaAdquisicion;
            equipo.Estado = dto.Estado;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var equipo = await _context.Equipos.FirstOrDefaultAsync(e => e.Id == id);
            if (equipo is null) return false;

            var tieneHistorial = await _context.AsignacionEquipos.AnyAsync(a => a.EquipoId == id)
                || await _context.Mantenimientos.AnyAsync(m => m.EquipoId == id);

            if (tieneHistorial)
                throw new InvalidOperationException("No se puede eliminar el equipo: tiene historial de asignaciones o mantenimientos.");

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();
            return true;
        }

        private static EquipoResponseDto MapToDto(Equipo e) => new()
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Tipo = e.Tipo.ToString(),
            Marca = e.Marca,
            Modelo = e.Modelo,
            NumeroSerie = e.NumeroSerie,
            Estado = e.Estado.ToString(),
            FechaAdquisicion = e.FechaAdquisicion
        };
    }
}
