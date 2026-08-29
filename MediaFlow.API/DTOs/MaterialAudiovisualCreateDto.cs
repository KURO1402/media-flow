using MediaFlow.API.Models;

namespace MediaFlow.API.DTOs
{
    public class MaterialAudiovisualCreateDto
    {
        public int GrabacionId { get; set; }
        public TipoArchivo TipoArchivo { get; set; }
        public string NombreArchivo { get; set; } = string.Empty;
        public string RutaArchivo { get; set; } = string.Empty;
        public decimal? TamanioMB { get; set; }
        public TimeSpan? Duracion { get; set; }
    }
}
