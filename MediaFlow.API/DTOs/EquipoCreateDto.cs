using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class EquipoCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
        public TipoEquipo Tipo { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? NumeroSerie { get; set; }
        public DateTime FechaAdquisicion { get; set; }
    }
}
