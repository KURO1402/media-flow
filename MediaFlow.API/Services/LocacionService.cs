using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class LocacionService : ILocacionService
    {
        private readonly MediaFlowDbContext _context;

        public LocacionService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocacionResponseDto>> GetAllAsync()
        {
            return await _context.Locaciones
                .Select(l => MapToDto(l))
                .ToListAsync();
        }

        public async Task<LocacionResponseDto?> GetByIdAsync(int id)
        {
            var locacion = await _context.Locaciones.FirstOrDefaultAsync(l => l.Id == id);
            return locacion is null ? null : MapToDto(locacion);
        }

        public async Task<LocacionResponseDto> CreateAsync(LocacionCreateDto dto)
        {
            var locacion = new Locacion
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                Ciudad = dto.Ciudad,
                Contacto = dto.Contacto,
                TelefonoContacto = dto.TelefonoContacto
            };

            _context.Locaciones.Add(locacion);
            await _context.SaveChangesAsync();

            return MapToDto(locacion);
        }

        public async Task<bool> UpdateAsync(int id, LocacionUpdateDto dto)
        {
            var locacion = await _context.Locaciones.FirstOrDefaultAsync(l => l.Id == id);
            if (locacion is null) return false;

            locacion.Nombre = dto.Nombre;
            locacion.Direccion = dto.Direccion;
            locacion.Ciudad = dto.Ciudad;
            locacion.Contacto = dto.Contacto;
            locacion.TelefonoContacto = dto.TelefonoContacto;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var locacion = await _context.Locaciones.FirstOrDefaultAsync(l => l.Id == id);
            if (locacion is null) return false;

            var tieneEscenas = await _context.Escenas.AnyAsync(e => e.LocacionId == id);
            if (tieneEscenas)
                throw new InvalidOperationException("No se puede eliminar la locación: tiene escenas asociadas.");

            _context.Locaciones.Remove(locacion);
            await _context.SaveChangesAsync();
            return true;
        }

        private static LocacionResponseDto MapToDto(Locacion l) => new()
        {
            Id = l.Id,
            Nombre = l.Nombre,
            Direccion = l.Direccion,
            Ciudad = l.Ciudad,
            Contacto = l.Contacto,
            TelefonoContacto = l.TelefonoContacto
        };
    }
}
