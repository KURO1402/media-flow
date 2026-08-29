using Microsoft.EntityFrameworkCore;
using MediaFlow.API.Data;
using MediaFlow.API.DTOs;
using MediaFlow.API.Interfaces;
using MediaFlow.API.Models;

namespace MediaFlow.API.Services
{
    public class MaterialAudiovisualService : IMaterialAudiovisualService
    {
        private readonly MediaFlowDbContext _context;

        public MaterialAudiovisualService(MediaFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<MaterialAudiovisualResponseDto>> GetByGrabacionAsync(int grabacionId)
        {
            return await _context.MaterialesAudiovisuales
                .Where(m => m.GrabacionId == grabacionId)
                .Select(m => MapToDto(m))
                .ToListAsync();
        }

        public async Task<MaterialAudiovisualResponseDto> CreateAsync(MaterialAudiovisualCreateDto dto)
        {
            var existeGrabacion = await _context.Grabaciones.AnyAsync(g => g.Id == dto.GrabacionId);
            if (!existeGrabacion)
                throw new InvalidOperationException("La grabación especificada no existe.");

            var material = new MaterialAudiovisual
            {
                GrabacionId = dto.GrabacionId,
                TipoArchivo = dto.TipoArchivo,
                NombreArchivo = dto.NombreArchivo,
                RutaArchivo = dto.RutaArchivo, // URL del storage (Azure Blob/S3); el archivo en sí no pasa por la API
                TamanioMB = dto.TamanioMB,
                Duracion = dto.Duracion,
                FechaCarga = DateTime.UtcNow
            };

            _context.MaterialesAudiovisuales.Add(material);
            await _context.SaveChangesAsync();

            return MapToDto(material);
        }

        private static MaterialAudiovisualResponseDto MapToDto(MaterialAudiovisual m) => new()
        {
            Id = m.Id,
            TipoArchivo = m.TipoArchivo.ToString(),
            NombreArchivo = m.NombreArchivo,
            RutaArchivo = m.RutaArchivo,
            TamanioMB = m.TamanioMB,
            Duracion = m.Duracion,
            FechaCarga = m.FechaCarga
        };
    }
}
